using HGICtrlContable.Movimientos;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.Procesos
{
	public class Ctrl_ParCierreAnual : BaseObject<TblParCierreAnual>
	{
		#region Constructores 
		public Ctrl_ParCierreAnual(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParCierreAnual Insertar(TblParCierreAnual objeto)
		{
			TblParCierreAnual objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.IntModo = autenticacion.App_Parametros.UsuarioModoContable;
				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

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
		public TblParCierreAnual Actualizar(TblParCierreAnual objeto)
		{
			TblParCierreAnual objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntModo = autenticacion.App_Parametros.UsuarioModoContable;
				objeto_retorno = this.Edit(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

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
		public TblParCierreAnual Eliminar(Guid IdSeguridad)
		{
			TblParCierreAnual objeto_retorno = null;

			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (IdSeguridad != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar


		/// <summary>
		/// Obtiene la lista de CierreAnual.
		/// </summary>
		/// <returns></returns>
		public List<TblParCierreAnual> Consultar()
		{
			try
			{
				var datos = (from item in context.TblParCierreAnual
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		public List<TblParCierreAnual> Consultar(int grupo)
		{
			try
			{
				var datos = (from item in context.TblParCierreAnual
							 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 && item.IntGrupo == grupo
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		/// <summary>
		/// Obtiene el grupo contable de base de datos por id de seguridad.
		/// </summary>
		/// <param name="idSeguridad"></param>
		/// <returns></returns>
		public TblParCierreAnual Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblParCierreAnual
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		#endregion


		public string Procesar(string grupo, string comprobante, int documento, DateTime fecha, bool detalle, string tercero, string detalle_descripcion)
		{
			string respuesta = String.Empty;

			try
			{
				//valida que el documento no exista
				Ctrl_ConDocumentos ctrlcondocumentos = new Ctrl_ConDocumentos(autenticacion);
				//Consultamos el documento contable
				TblConDocumentos objeto_bd = ctrlcondocumentos.ConsultarPorCodigo(comprobante, documento);

				if (objeto_bd != null)
					throw new ApplicationException("Documento ya existe ");

				//valida si el periodo esta guardado
				Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(autenticacion);
				TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Codigo);
				if (calendarioestado != null)
				{
					if (calendarioestado.IntCerrado == 1)
						throw new ApplicationException("El periodo se encuentra cerrado");
				}

				//Valida que la fecha del documento este en el periodo del usuario
				Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
				TblCalendarioAdm calendario = _calendario.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);
				if (fecha.Month != Convert.ToDateTime(calendario.DatFechaFinal).Month)
				{
					throw new ApplicationException("Fecha del documento no pertenece al periodo");
				}

				Ctrl_ProcesosContable controlador_contable = new Ctrl_ProcesosContable(autenticacion);

				controlador_contable.Cierre_Anual(grupo, comprobante, documento, fecha.Date, detalle, tercero, detalle_descripcion);

				respuesta = "Proceso Concluido";

				//Se guarda el encabezado del documento
				//objeto_bd.StrComprobante = comprobante;
				//objeto_bd.IntDocumento = documento;
				//objeto_bd.DatFecha = fecha;

				//try
				//{
				//	objeto_bd = ctrlcondocumentos.Insertar(objeto_bd);
				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("Se presentó inconvenientes guardando el documento. Detalle: {0}", e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				////Generar proceso para insertar informacion en el detalle
				//List<TblParCierreAnual> parametros_cierre = Consultar();

				//foreach (TblParCierreAnual item in parametros_cierre)
				//{

				//}



			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return respuesta;
		}


		public void CuentasAplicar( string CuentaIni, string CuentaFin, string CuentaDestino, int Tipo , string Tercero1)
		{
			string Strsql;

			Strsql = "SELECT Sum(tblConSaldos.IntSaldo) AS SumaDeIntSaldo" + Environment.NewLine;

			if (autenticacion.App_Parametros.UsuarioModoContable == 1)
				Strsql += "From QryConsaldosNIIF as TblConsaldos" + Environment.NewLine;
			else
				Strsql += "From QryConsaldosPCGA as TblConsaldos" + Environment.NewLine;


			Strsql += "Where tblConSaldos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

			Strsql += "AND tblConSaldos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo;

			Strsql += "AND tblConSaldos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo;

			Strsql += "AND tblConSaldos.StrCuenta >='" + CuentaIni + "'" + Environment.NewLine;

			Strsql += "And tblConSaldos.StrCuenta <='" + CuentaFin + "'" + Environment.NewLine;


		}


	}
}
