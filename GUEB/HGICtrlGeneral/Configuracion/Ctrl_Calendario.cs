using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_Calendario : BaseObject<TblCalendarioAdm>
	{
		#region Constructores 
		public Ctrl_Calendario(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCalendarioAdm Insertar(TblCalendarioAdm objeto)
		{
			TblCalendarioAdm objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (objeto.DatFechaInicial.HasValue)
					objeto.DatFechaInicial = objeto.DatFechaInicial.Value.Date;

				if (objeto.DatFechaFinal.HasValue)
					objeto.DatFechaFinal = objeto.DatFechaFinal.Value.Date;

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
		public TblCalendarioAdm Actualizar(TblCalendarioAdm objeto, short anyo, short periodo)
		{
			TblCalendarioAdm objeto_retorno = new TblCalendarioAdm();

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (anyo == null)
					anyo = objeto.IntAno;

				if (periodo == null)
					periodo = objeto.IntPeriodo;

				if (objeto.DatFechaInicial.HasValue)
					objeto.DatFechaInicial = objeto.DatFechaInicial.Value.Date;

				if (objeto.DatFechaFinal.HasValue)
					objeto.DatFechaFinal = objeto.DatFechaFinal.Value.Date;

				objeto_retorno.DatFechaFinal = (objeto.DatFechaFinal.HasValue) ? objeto.DatFechaFinal.Value : new DateTime();
				objeto_retorno.DatFechaInicial = (objeto.DatFechaInicial.HasValue) ? objeto.DatFechaInicial.Value : new DateTime();
				objeto_retorno.IntAno = objeto.IntAno;
				objeto_retorno.IntCambio = objeto.IntCambio;
				objeto_retorno.IntDias = objeto.IntDias;
				objeto_retorno.IntFestivos = objeto.IntFestivos;
				objeto_retorno.IntMes = objeto.IntMes;
				objeto_retorno.IntPaaG = objeto.IntPaaG;
				objeto_retorno.IntPer = objeto.IntPer;
				objeto_retorno.IntPeriodo = objeto.IntPeriodo;
				objeto_retorno.IntTasa = objeto.IntTasa;
				objeto_retorno.StrTexto1 = objeto.StrTexto1;
				objeto_retorno.StrTexto2 = objeto.StrTexto2;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
		public TblCalendarioAdm Eliminar(TblCalendarioAdm objeto)
		{
			TblCalendarioAdm objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_Usuarios usuarios = new Ctrl_Usuarios(autenticacion);
				int list_usuarios = usuarios.ConsultarPorCalendario(objeto.IntAno, objeto.IntPeriodo).Count();

				if (list_usuarios > 0)
					throw new ApplicationException("No es posible eliminar el registro, se encontraron usuarios en este periodo. Por favor valide e intente de nuevo");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblCalendarioAdm> Consultar()
		{
			var datos = (from item in context.TblCalendarioAdm
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public List<TblCalendarioAdm> Consultar(short anyo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el anyo.");

			var datos = (from item in context.TblCalendarioAdm
						 where item.IntAno == anyo
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblCalendarioAdm Consultar(short anyo, short periodo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el anyo.");
			if (periodo == null || periodo == 0)
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblCalendarioAdm
						 where item.IntAno == anyo
						 && item.IntPeriodo == periodo
						 select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// Valida si es un dia sin IVA
        /// </summary>
        /// <param name="fecha">Día que se quiere validar</param>
        /// <returns>objetos</returns>
        public bool ConsultarDiasSinIvas(DateTime fecha)
		{
			bool respuesta = false;

			var datos = (from item in context.TblDiasSinIva
						 where item.DatFecha == fecha
						 select item).FirstOrDefault();

			if (datos != null)
				respuesta = true;

			return respuesta;
		}

		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
		{
			try
			{
				loadOptions.Select = new[] { "IntAno" };

				if (loadOptions.Filter != null) {
					loadOptions.Filter[0] = "IntAno";
				}

				loadOptions.Group = new[] {
					new GroupingInfo {
						Selector = "IntAno", IsExpanded = false
					}
				};

				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;

				try
				{
					resultado = DataSourceLoader.Load(context.TblCalendarioAdm, loadOptions);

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

		public LoadResult Obtener(DataSourceLoadOptions loadOptions, int anyo)
		{
			try
			{
				var internalFilter = new JArray(loadOptions.Filter);
				JArray customFilter = new JArray(new object[] { "IntAno", "=", anyo });
				JArray combinedFilter = new JArray();
				if (loadOptions.Filter != null)
				{
					combinedFilter.Add(internalFilter);
					combinedFilter.Add("and");
				}
				combinedFilter.Add(customFilter);
				loadOptions.Filter = combinedFilter;

				loadOptions.Select = new[] { "IntPeriodo" };

				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;

				try
				{
					resultado = DataSourceLoader.Load(context.TblCalendarioAdm, loadOptions);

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

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene si el Periodo está Guardado (bloqueado) o no
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="anyo">anyo</param>
        /// <param name="periodo">periodo</param>
        /// <param name="codigo_aplicativo">codigo_aplicativo</param>
        /// <returns>Guardado (true)</returns>
        public bool PeriodoGuardado(int codigo_empresa, short anyo, short periodo, short codigo_aplicativo)
        {
            try
            {
                Ctrl_CalendarioEstado ctrl_CalendarioEstado = new Ctrl_CalendarioEstado(autenticacion);
                TblCalendarioEstado _calendario = ctrl_CalendarioEstado.Obtener(codigo_empresa, anyo, periodo, codigo_aplicativo);

                if (_calendario != null)
                {
                    if (_calendario.IntCerrado.Value == 1)
                        return true;
                }

                return false;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion


    }
}
