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
		private void ColumnasPago(ref DataSet ds, ref DataColumn pago, string nombre_obj, TblFormatosNet datos_formato, DocPago datos = null)
		{
			try
			{
				DataTable DtPrincipal = new DataTable(nombre_obj);
				DtPrincipal.TableName = nombre_obj;

				List<string> lista_excepciones = new List<string>() { };

				foreach (PropertyInfo info in typeof(DocPago).GetProperties())
				{
					if (!lista_excepciones.Contains(info.Name))
					{
						DtPrincipal.Columns.Add(info.Name.ToString());
					}
				}

				//Agrega la tabla principal al dataset
				ds.Tables.Add(DtPrincipal);
				pago = ds.Tables[nombre_obj].Columns["NumeroPago"];
				DataMember = nombre_obj;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

	}
}
