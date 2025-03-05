using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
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
	public class Ctrl_FormasPago : BaseObject<TblFormasdePago>
	{

		#region Constructores		
		public Ctrl_FormasPago(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblFormasdePago> Consultar()
		{
			var datos = (from item in context.TblFormasdePago
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene la lista de las Formas de Pago.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblFormasdePago, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFormasdePago Consultar(short codigo)
		{
			if (codigo == null)
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblFormasdePago
						 where item.IntIdFormaPago == codigo
						 select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las formas de pago o uno especifico por código
        /// </summary>
        /// <param name="codigo">código del concepto de pago</param>
        /// <returns>Lista de tipo TblFormasdePago </returns>
        public List<TblFormasdePago> Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            short codigo_new = 0;

            short.TryParse(codigo, out codigo_new);

            var datos = (from item in context.TblFormasdePago
                         where (item.IntIdFormaPago == codigo_new || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFormasdePago ConsultarActivas(short codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblFormasdePago
                         where item.IntIdFormaPago == codigo
                         && item.IntConsulta == 1
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFormasdePago Insertar(TblFormasdePago objeto)
		{
			TblFormasdePago objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblFormasdePago Actualizar(TblFormasdePago objeto, short codigo)
		{
			TblFormasdePago objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (codigo == null)
					codigo = objeto.IntIdFormaPago;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@IntIdFormaPago", objeto.IntIdFormaPago),
					new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
					new SqlParameter("@IntFpGrupo", objeto.IntFpGrupo),
					new SqlParameter("@IntFpPuntosColombia", objeto.IntFpPuntosColombia ?? (object)DBNull.Value),
					new SqlParameter("@IntComision", objeto.IntComision),
					new SqlParameter("@IntRetencion", objeto.IntRetencion),
					new SqlParameter("@IntConsulta", objeto.IntConsulta),
					new SqlParameter("@IntPos", objeto.IntPos),
					new SqlParameter("@StrCodigoDIAN", objeto.StrCodigoDIAN)
				};

				string cambio_codigo = (codigo != objeto.IntIdFormaPago) ? "IntIdFormaPago = @IntIdFormaPago," : string.Empty;

				string sql_script = string.Format("UPDATE TblFormasdePago set {0}"
					+ "StrDescripcion = @StrDescripcion,"
					+ "IntFpGrupo = @IntFpGrupo,"
					+ "IntFpPuntosColombia = @IntFpPuntosColombia,"
					+ "IntComision = @IntComision,"
					+ "IntRetencion = @IntRetencion,"
					+ "IntConsulta = @IntConsulta,"
					+ "IntPos = @IntPos,"
					+ "StrCodigoDIAN = @StrCodigoDIAN "
					+ "WHERE IntIdFormaPago = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.IntIdFormaPago);
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}


		#endregion

		#region Eliminar

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblFormasdePago Eliminar(TblFormasdePago objeto)
		{
			TblFormasdePago objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}

		#endregion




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
