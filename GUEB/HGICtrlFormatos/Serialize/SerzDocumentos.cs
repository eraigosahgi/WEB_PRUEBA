using DevExpress.XtraReports.Native;
using HGIData.Modelo;
using HGIData.Objetos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
	public partial class SerializeReport : IDataSerializer
	{
		private void ColumnasDocumento(ref DataSet ds, ref DataColumn documento, string nombre_obj, TblFormatosNet datos_formato, Documento datos = null)
		{
			try
			{
				DataTable DtPrincipal = new DataTable(nombre_obj);
				DtPrincipal.TableName = nombre_obj;

				List<string> lista_excepciones = new List<string>() { "Detalles", "AnexoPago" };

				foreach (PropertyInfo info in typeof(Documento).GetProperties())
				{
					if (!lista_excepciones.Contains(info.Name))
					{
						DtPrincipal.Columns.Add(info.Name.ToString());
					}
				}

				//Agrega la tabla principal al dataset
				ds.Tables.Add(DtPrincipal);
				documento = ds.Tables[nombre_obj].Columns["Numero"];
				DataMember = nombre_obj;

				//Agrega la relación de Detalles con Documento
				#region Detalles
				DataTable DatosDetalle = new DataTable("Detalles");
				DatosDetalle.TableName = "Detalles";

				foreach (PropertyInfo info in typeof(DocumentoDetalle).GetProperties())
				{
					if (!lista_excepciones.Contains(info.Name))
						DatosDetalle.Columns.Add(info.Name.ToString());
				}

				ds.Tables.Add(DatosDetalle);
				DataColumn detalles = ds.Tables["Detalles"].Columns["Id"];
				DataRelation relation_detalles = new DataRelation("Detalles", documento, detalles);
				relation_detalles.Nested = true;
				ds.Tables["Detalles"].ParentRelations.Add(relation_detalles);
				#endregion

				#region Anexo
				SerzGeneral clase_general = new SerzGeneral();
				clase_general.AnexoFormato(ref ds, ref documento, datos_formato);
				#endregion

			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}
	}
}
