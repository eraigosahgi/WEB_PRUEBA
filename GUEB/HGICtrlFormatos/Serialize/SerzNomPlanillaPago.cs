using DevExpress.XtraReports.Native;
using HGIData.Modelo;
using HGIData.Objetos.Nomina;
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
		private void ColumnasNomPlanillaPago(ref DataSet ds, ref DataColumn principal, string nombre_obj, TblFormatosNet datos_formato, Planilla datos = null)
		{
			try
			{
				DataTable DtPrincipal = new DataTable(nombre_obj);
				DtPrincipal.TableName = nombre_obj;

				List<string> lista_excepciones = new List<string>() { };

				foreach (PropertyInfo info in typeof(Planilla).GetProperties())
				{
					if (!lista_excepciones.Contains(info.Name))
					{
						DtPrincipal.Columns.Add(info.Name.ToString());
					}
				}

				//Agrega la tabla principal al dataset
				ds.Tables.Add(DtPrincipal);
				principal = ds.Tables[nombre_obj].Columns["Planilla"];
				DataMember = nombre_obj;
			}
			catch (Exception excepcion)
			{
				throw excepcion;
			}
		}


	}
}
