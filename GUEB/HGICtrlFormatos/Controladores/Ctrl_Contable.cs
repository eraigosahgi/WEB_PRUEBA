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
	public class Ctrl_Contable : BaseObject<TblEmpresas>
	{
		public Ctrl_Contable(ModeloAutenticacion autenticacion) : base(autenticacion)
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
					case TipoFormato.Comprobante:
						//Para comprobantes, se captura el formato de: Parámetros / Contable / Formato Docs
						cod_formato = (parametros_generales.IntFormatoDocumentoCon != 0) ? parametros_generales.IntFormatoDocumentoCon : -1;
						break;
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
