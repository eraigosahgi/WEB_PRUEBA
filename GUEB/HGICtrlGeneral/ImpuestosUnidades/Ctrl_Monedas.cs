using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_Monedas : BaseObject<TblMonedas>
	{
		#region Constructores 

		public Ctrl_Monedas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblMonedas> Consultar()
		{
			var datos = (from item in context.TblMonedas
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblMonedas Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblMonedas
						 where item.StrIdMoneda.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblMonedas Insertar(TblMonedas objeto)
		{
			TblMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblMonedas Actualizar(TblMonedas objeto, string codigo)
		{
			TblMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.StrIdMoneda;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@StrIdMoneda", objeto.StrIdMoneda),
					new SqlParameter("@StrDescripcion",Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
					new SqlParameter("@StrCodigoMonedaIso",Cl_FuncionesBD.ValidarDato(objeto.StrCodigoMonedaIso)),
				};

				string cambio_codigo = (codigo != objeto.StrIdMoneda) ? "StrIdMoneda = @StrIdMoneda," : string.Empty;

				string sql_script = string.Format("UPDATE TblMonedas set {0} StrDescripcion = @StrDescripcion, StrCodigoMonedaIso = @StrCodigoMonedaIso WHERE StrIdMoneda = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrIdMoneda);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblMonedas Eliminar(TblMonedas objeto)
		{
			TblMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Obtiene la lista de monedas ISO
		/// </summary>
		/// <param name="ruta_plataforma_servicios">url de la plataforma de servicios</param>
		/// <returns>lista de monedas ISO</returns>
		public List<HGInetFeAPI.ServicioListaFe.ListaFE> ObtenerISOFE(string ruta_plataforma_servicios)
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
					throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");
				
				datos_respuesta = HGInetFeAPI.Ctl_ListaFe.Obtener(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, "7");

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
			return datos_respuesta;
			

		}
	}
}
