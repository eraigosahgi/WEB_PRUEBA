using DevExpress.XtraReports.Native;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
	public partial class SerializeReport : IDataSerializer
	{
		public const string Name = "DataSerializer";
		private TipoFormato TipoFormato { get; set; }
		public string DataMember { get; set; }
		public TblFormatosNet DatosFormato { get; set; }

		public SerializeReport()
		{
		}

		public SerializeReport(TipoFormato tipo_formato, TblFormatosNet datos_formato)
		{
			this.TipoFormato = tipo_formato;
			this.DatosFormato = datos_formato;
		}

		public bool CanDeserialize(string value, string typeName, object extensionProvider)
		{
			return value == "DataSetReport";
		}

		public bool CanSerialize(object data, object extensionProvider)
		{
			return data is DataSet;
		}

		public object Deserialize(string value, string typeName, object extensionProvider)
		{
			if (value == "DataSetReport")
			{
				return GenerarColumnas(DatosFormato);
			}
			return null;
		}

		public string Serialize(object data, object extensionProvider)
		{
			var ds = (DataSet)data;
			return ds.DataSetName;
		}

		public DataSet GenerarColumnas(TblFormatosNet datos_formato)
		{
			DataSet dataSet = new DataSet();
			dataSet.DataSetName = "DataSetReport";

			DataTable DtPrincipal = new DataTable();
			DataColumn principal = new DataColumn();
			string nombre_tipo = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoFormato>(this.TipoFormato.GetHashCode()));


			switch (this.TipoFormato)
			{
				case TipoFormato.Documentos:
					this.ColumnasDocumento(ref dataSet, ref principal, nombre_tipo, datos_formato);
					break;

				case TipoFormato.Pagos:
					this.ColumnasPago(ref dataSet, ref principal, nombre_tipo, datos_formato);					
					break;

				/*case TipoFormato.Causaciones:
					break;*/

				case TipoFormato.Comprobante:
					this.ColumnasConDocumento(ref dataSet, ref principal, nombre_tipo, datos_formato);
					break;

				case TipoFormato.Planilla:
					this.ColumnasNomPlanillaPago(ref dataSet, ref principal, nombre_tipo, datos_formato);
					break;

                case TipoFormato.Recaudos:
                    this.ColumnasRecaudos(ref dataSet, ref principal, nombre_tipo, datos_formato);
                    break;

				case TipoFormato.Terceros:
					this.ColumnasTercero(ref dataSet, ref principal, nombre_tipo, datos_formato);
					break;

				case TipoFormato.Productos:
					this.ColumnasProducto(ref dataSet, ref principal, nombre_tipo, datos_formato);
					break;

				/*case TipoFormato.Caso:
					break;
				case TipoFormato.Asamblea:
					break;

				case TipoFormato.Cesantias:
					//this.ColumnasPlanillaPago(ref dataSet, ref principal, nombre_tipo);
					break;

				case TipoFormato.LiquidacionDef:
					//this.ColumnasPlanillaPago(ref dataSet, ref principal, nombre_tipo);
					break;

				case TipoFormato.Prima:
					//this.ColumnasPlanillaPago(ref dataSet, ref principal, nombre_tipo);
					break;

				case TipoFormato.CesantiasAnt:
					//this.ColumnasPlanillaPago(ref dataSet, ref principal, nombre_tipo);
					break;

				case TipoFormato.ListaChequeo:
					break;

				case TipoFormato.CertificadoLaboral:
					//this.ColumnasPlanillaPago(ref dataSet, ref principal, nombre_tipo);
					break;

				case TipoFormato.SaldoContable:
					//this.ColumnasPlanillaPago(ref dataSet, ref principal, nombre_tipo);
					break;

				case TipoFormato.PagosConAnexo:
					break;

				case TipoFormato.Ven_Contratos:
					break;
					*/
				default:
					break;
			}

			return dataSet;
		}

	}
}
