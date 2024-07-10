using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Configuracion
{
	public class Ctrl_CalendarioNom : BaseObject<TblCalendarioNom>
	{

		#region Constructores 

		public Ctrl_CalendarioNom(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Consultar
		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblCalendarioNom> Consultar()
		{
			var datos = (from item in context.TblCalendarioNom
						 select item).ToList();

			return datos;
		}

		#region ConsultarAño
		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public List<TblCalendarioNom> Consultar(short anyo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el año.");

			var datos = (from item in context.TblCalendarioNom
						 where item.IntAno == anyo
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}
		#endregion


		#region ConsultarAñoYPeriodo
		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblCalendarioNom Consultar(short anyo, short periodo)
		{
			if (anyo == 0)
				throw new ApplicationException("No se encontró el año.");
			if (periodo == 0)
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblCalendarioNom
						 where item.IntAno == anyo
						 && item.IntPeriodo == periodo
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).FirstOrDefault();

			return datos;
			#endregion

		}

		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
		{
			try
			{
				JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
				JArray combinedFilter = new JArray();

				if (loadOptions.Filter != null)
				{
					loadOptions.Filter[0] = "IntAno";
					var internalFilter = new JArray(loadOptions.Filter);

					combinedFilter.Add(internalFilter);
					combinedFilter.Add("and");
				}

				combinedFilter.Add(customFilter);
				loadOptions.Filter = combinedFilter;

				loadOptions.Select = new[] { "IntAno" };

				loadOptions.Group = new[] {
					new GroupingInfo {
						Selector = "IntAno", IsExpanded = false
					}
				};

				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;

				try
				{
					resultado = DataSourceLoader.Load(context.TblCalendarioNom, loadOptions);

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
				JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
				JArray customFilterAnyo = new JArray(new object[] { "IntAno", "=", anyo });

				JArray combinedFilter = new JArray();
				if (loadOptions.Filter != null)
				{
					combinedFilter.Add(internalFilter);
					combinedFilter.Add("and");
				}

				combinedFilter.Add(customFilter);
				combinedFilter.Add(customFilterAnyo);
				loadOptions.Filter = combinedFilter;

				loadOptions.Select = new[] { "IntPeriodo" };

				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;

				try
				{
					resultado = DataSourceLoader.Load(context.TblCalendarioNom, loadOptions);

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

		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCalendarioNom Insertar(TblCalendarioNom objeto)
		{
			TblCalendarioNom objeto_retorno = null;

			objeto_retorno = Convertir(objeto);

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
				string mensaje_adicional = string.Empty;

				if (objeto != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PRIMARY KEY"))
                    {
                        mensaje_adicional = string.Format("Ya existe un registro con periodo {1} y año {0}", objeto.IntAno, objeto.IntPeriodo);
                    }
                    else
                    {
                        mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);
                    }
                }

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
		public TblCalendarioNom Actualizar(TblCalendarioNom objeto, short anyo, short periodo)
		{
			TblCalendarioNom objeto_retorno = new TblCalendarioNom();

			objeto_retorno = Convertir(objeto);

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (anyo == 0)
					anyo = objeto.IntAno;

				if (periodo == 0)
					periodo = objeto.IntPeriodo;

				if (objeto.DatFechaInicial.HasValue)
					objeto.DatFechaInicial = objeto.DatFechaInicial.Value.Date;

				if (objeto.DatFechaFinal.HasValue)
					objeto.DatFechaFinal = objeto.DatFechaFinal.Value.Date;


				objeto_retorno.IntAno = objeto.IntAno;
				objeto_retorno.IntPeriodo = objeto.IntPeriodo;
				objeto_retorno.DatFechaInicial = (objeto.DatFechaInicial.HasValue) ? objeto.DatFechaInicial.Value : new DateTime();
				objeto_retorno.DatFechaFinal = (objeto.DatFechaFinal.HasValue) ? objeto.DatFechaFinal.Value : new DateTime();
				objeto_retorno.IntHoras = objeto.IntHoras;
				objeto_retorno.IntMes = objeto.IntMes;
				objeto_retorno.IntEvento = objeto.IntEvento;
				objeto_retorno.IntDias = objeto.IntDias;
				objeto_retorno.IntFestivos = objeto.IntFestivos;
				objeto_retorno.StrTexto1 = objeto.StrTexto1;
				objeto_retorno.IntNovedadesP = objeto.IntNovedadesP;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
		public TblCalendarioNom Eliminar(TblCalendarioNom objeto)
		{
			TblCalendarioNom objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_Usuarios usuarios = new Ctrl_Usuarios(autenticacion);
				int list_usuarios = usuarios.Consultar().Where(x => x.IntPeriodoNo == objeto.IntPeriodo && x.IntAnoNo == objeto.IntAno).Count();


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

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Convertir
		public TblCalendarioNom Convertir(TblCalendarioNom objeto)
		{
			TblCalendarioNom objeto_retorno = new TblCalendarioNom();

			objeto_retorno = objeto;

			try
			{

				objeto_retorno.IntHorasBaseTL = 0;
				objeto_retorno.IntFestivosTL = 0;
				objeto_retorno.StrTexto2 = "0";
				objeto_retorno.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

			}

			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}-{1}'", objeto.IntAno, objeto.IntPeriodo);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;

		}
		#endregion

	}
}
