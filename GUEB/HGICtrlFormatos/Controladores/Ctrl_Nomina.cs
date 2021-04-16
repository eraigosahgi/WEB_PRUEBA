using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos
{
	public class Ctrl_Nomina : BaseObject<TblEmpresas>
	{
		public Ctrl_Nomina(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}

		public XtraReport Formato(TipoFormato tipoFormato)
		{
			XtraReport report = new XtraReport();
			try
			{

				int cod_formato = -1;

				//Obtener código del formato
				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);
				TblEmpresas parametros_generales = ctrl_empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				switch (tipoFormato)
				{
					case TipoFormato.Planilla:
						// Se captura el formato de: Parámetros / Nómina / Planilla Pago
						cod_formato = (parametros_generales.IntFormatoDocumentoNom != 0) ? parametros_generales.IntFormatoDocumentoNom : -1;
						break;
					/*case TipoFormato.Cesantias:
						// Se captura el formato de: Parámetros / Nómina / Cesantias 
						cod_formato = (parametros_generales.IntFormatoCesantias != 0) ? parametros_generales.IntFormatoCesantias : -1;
						break;
					case TipoFormato.CesantiasAnt:
						// Se captura el formato de: Parámetros / Nómina / Cesantias Ant 
						cod_formato = (parametros_generales.IntFormatoCesantias != 0) ? parametros_generales.IntFormatoCesantias : -1;
						break;
					case TipoFormato.Prima:
						// Se captura el formato de: Parámetros / Nómina / Prima 
						cod_formato = (parametros_generales.IntFormatoPrima != 0) ? parametros_generales.IntFormatoPrima : -1;
						break;
					case TipoFormato.LiquidacionDef:
						// Se captura el formato de: Parámetros / Nómina / Liquidacion Def.
						cod_formato = (parametros_generales.IntFormatoLiquidacionDef != 0) ? parametros_generales.IntFormatoLiquidacionDef : -1;
						break;
					case TipoFormato.CertificadoLaboral:
						// Se captura el formato de: Parámetros / Nómina / Certificado Lab.
						cod_formato = (parametros_generales.IntFormatoCertificadoLab != 0) ? parametros_generales.IntFormatoCertificadoLab : -1;
						break;
					case TipoFormato.SaldoContable:
						// Se captura el formato de: Parámetros / Nómina / SaldoContable 
						cod_formato = (parametros_generales.IntFormatoSaldoContable != 0) ? parametros_generales.IntFormatoSaldoContable : -1;
						break;*/
					default:
						break;
				}

				if (cod_formato == -1)
					throw new ApplicationException("No se encontró un formato configurado para documentos contables.");

				//Obtener diseño de formato.
				Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
				TblFormatosNet datos_formato = ctrl_formatos.Consultar(cod_formato);

				if (datos_formato != null)
				{
					if (datos_formato.ByteFormatoWeb == null)
						throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", cod_formato));

					MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

					//asigna el diseño y datos al reporte.
					report.LoadLayoutFromXml(formato);
				}
				else
					throw new ApplicationException("No se encontró el formato solicitado.");


			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return report;
		}

	}
}
