using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ApiFE
{
	public class Ctrl_FEListas : BaseObject<TblEmpresas>
	{
		public Ctrl_FEListas(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}

		public List<HGInetFeAPI.ServicioListaFe.ListaFE> Consultar(string ruta_plataforma_servicios, string codigo_lista)
		{
			List<HGInetFeAPI.ServicioListaFe.ListaFE> datos_respuesta = null;
			string url_plataforma = string.Empty;

			try
			{
				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, AmbientesUrl.HGInetFacturaEProduccion, 1);

				if (string.IsNullOrWhiteSpace(url_plataforma))
					throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

				Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas empresa = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				if (empresa == null)
					throw new ApplicationException("No se encontraron los datos de la empresa.");

				if (string.IsNullOrWhiteSpace(empresa.StrSerialFacturaE))
					throw new ApplicationException("No se encontró el serial de facturación electrónica en la empresa.");

				datos_respuesta = HGInetFeAPI.Ctl_ListaFe.Obtener(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, codigo_lista);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
			return datos_respuesta;
		}

	}
}
