using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Novedades
{

	public class Ctrl_NovedadesP : BaseObject<TblNovedadesP>
	{

		#region Constructores 

		public Ctrl_NovedadesP(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Consultar
		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblNovedadesP> ConsultarPorEmpleado(string empleado)
		{
			context.Configuration.LazyLoadingEnabled = false;

			List<TblNovedadesP> lista_novedades = new List<TblNovedadesP>();


			lista_novedades = (from item in context.TblNovedadesP.AsNoTracking()
							   where item.StrEmpleado == empleado
							   && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
							   && item.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
							   select item).ToList();

			return lista_novedades;
		}

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblNovedadesP> ConsultarPorConcepto(string concepto)
		{
			context.Configuration.LazyLoadingEnabled = false;

			List<TblNovedadesP> lista_novedades = new List<TblNovedadesP>();


			lista_novedades = (from item in context.TblNovedadesP.AsNoTracking()
							   where item.StrConcepto == concepto
							   && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
							   && item.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
							   select item).ToList();

			return lista_novedades;
		}

		/// <summary>
		/// Obtener una novedad en el periodo
		/// </summary>
		/// <param name="idseguridad">Id de Seguridad</param>
		/// <returns>TblNovedadesP</returns>
		public TblNovedadesP Consultar(Guid idseguridad)
		{
			context.Configuration.LazyLoadingEnabled = false;

			var novedad = (from item in context.TblNovedadesP.AsNoTracking()
						   where item.IdSeguridad == idseguridad
						   select item).FirstOrDefault();

			return novedad;
		}

		#endregion


		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblNovedadesP Insertar(TblNovedadesP objeto)
		{
			TblNovedadesP objeto_retorno = null;
			//objeto_retorno = Convertir(objeto);


			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.DatFecha = Cl_Fecha.GetFecha();
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.IntAno = autenticacion.App_Parametros.UsuarioAnyo;
				objeto.IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;
				objeto.IntNomina = 1;
				objeto.StrCCosto = "0";
				objeto.StrSubCCosto = "0";
				objeto.StrSucursal = "0";

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
		public TblNovedadesP Actualizar(TblNovedadesP objeto)
		{
			TblNovedadesP objeto_retorno = new TblNovedadesP();
			//objeto_retorno = objeto;// Convertir(objeto);

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");


				this.Delete(objeto_retorno);

				objeto_retorno.StrConcepto = objeto.StrConcepto;
				objeto_retorno.IntContrato = objeto.IntContrato;
				objeto_retorno.IntDocumento = objeto.IntDocumento;
				objeto_retorno.StrEmpleado = objeto.StrEmpleado;
				objeto_retorno.IntValor = objeto.IntValor;
				objeto_retorno.IntHoras = objeto.IntHoras;
				objeto_retorno.DatFechaInicial = objeto.DatFechaInicial;
				objeto_retorno.DatFechaFinal = objeto.DatFechaFinal;
				objeto_retorno.StrObservaciones = objeto.StrObservaciones;

				objeto_retorno = this.Add(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion Actualizar

		#region Eliminar
		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblNovedadesP Eliminar(TblNovedadesP objeto)
		{
			TblNovedadesP objeto_retorno = null;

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
					mensaje_adicional = string.Format("Codigo '{0}'", objeto.IdSeguridad);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion Eliminar

	}
}

