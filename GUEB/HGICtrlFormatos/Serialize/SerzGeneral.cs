using HGICtrlUtilidades;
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
	public class SerzGeneral
	{
		public void AnexoFormato(ref DataSet ds, ref DataColumn principal, TblFormatosNet datos_formato)
		{
			try
			{
				if (datos_formato != null) {
					if (datos_formato.BitImprimeCartera)
					{
						TipoAnexoFormato tipo_doc = Cl_Enumeracion.GetEnumObjectByValue<TipoAnexoFormato>(Convert.ToInt32(datos_formato.IntTipoCartera));

						switch (tipo_doc)
						{
							case TipoAnexoFormato.Pago:
								DataTable DatosAnexo = new DataTable("AnexoPago");
								DatosAnexo.TableName = "AnexoPago";
								foreach (PropertyInfo info in typeof(AnexoPago).GetProperties())
								{
									DatosAnexo.Columns.Add(info.Name.ToString());
								}

								ds.Tables.Add(DatosAnexo);

								DataColumn anexo = ds.Tables["AnexoPago"].Columns["ForPagoCod"];
								DataRelation relation_anexo = new DataRelation("AnexoPago", principal, anexo);
								relation_anexo.Nested = true;
								ds.Tables["AnexoPago"].ParentRelations.Add(relation_anexo);
								break;
						}
					}
				}
				

			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}
	}
}
