using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlGeneral.HGIErp_Funciones;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ITerceros
	{

		public XtraReport ImprimirPuntosTercero(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
		{
			try
			{
				int Destino;

				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(auth);
				TblEmpresas parametros_generales = ctrl_empresas.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(auth);
				TblFormatosNet datos_formato = ctrl_formatos.Consultar(parametros_generales.IntFormatoTerceroPuntos);
			
				if (datos_formato != null)
				{
					Destino = (datos_formato.IntDestino.HasValue) ? datos_formato.IntDestino.Value : 0;

					if (datos_formato.ByteFormatoWeb == null)
						throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", parametros_generales.IntFormatoRetiroPos));

					MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

					//asigna el diseño y datos al reporte.
					Inf.LoadLayoutFromXml(formato);
				}
				else
					throw new ApplicationException("No se encontró el formato solicitado.");

				Cl_Informes Informe = new Cl_Informes(Inf, auth);

				Cl_FuncionesBDErp ctrl_funcionesbd = new Cl_FuncionesBDErp(auth);

				string Strsql = ctrl_funcionesbd.GetSqlTercero(PGrupoReporte.IdentificacionTercero, "");

				Informe.ImprimeDato(Strsql, ref Inf, Destino, auth);

				return Inf;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


	}
}
