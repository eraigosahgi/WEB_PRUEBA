using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Contable;
using HGIData.Objetos;

namespace HGICtrlContable.Movimientos
{
	public class Ctrl_ConDocumentosDetalle : BaseObject<TblConDetalleDocumentos>
	{

		#region Constructores 

		public Ctrl_ConDocumentosDetalle(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblConDetalleDocumentos Insertar(TblConDetalleDocumentos objeto)
		{
			TblConDetalleDocumentos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");
				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(autenticacion);
				TblConDocumentos documento = _documento.ConsultarPorCodigo(objeto.StrComprobante, objeto.IntDocumento);

				if (_documento.Validar(documento, 0, 2) == true)
				{
					objeto = Convertir(objeto, autenticacion.App_Parametros.UsuarioModoContable);
					//objeto = CalcularValores(objeto);
					objeto.IdSeguridad = Guid.NewGuid();

					objeto_retorno = this.Add(objeto);
				}

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblConDetalleDocumentos Eliminar(TblConDetalleDocumentos objeto)
		{
			TblConDetalleDocumentos objeto_retorno = null;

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

				if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		public TblConDetalleDocumentos Convertir(TblConDetalleDocumentos detalle, int modo_operacion)
		{

			TblConDetalleDocumentos objeto = new TblConDetalleDocumentos();

			try
			{
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");

				string cuenta_doc = string.Empty;
				if (modo_operacion == 0)
				{
					if (string.IsNullOrEmpty(detalle.StrCuentaPCGA))
						throw new ApplicationException("No se encontró cuenta.");

					cuenta_doc = detalle.StrCuentaPCGA;
				}
				else
				{
					if (string.IsNullOrEmpty(detalle.StrCuentaNIIF))
						throw new ApplicationException("No se encontró cuenta.");

					cuenta_doc = detalle.StrCuentaNIIF;
				}

				objeto = detalle;

				//***** obtener la cuenta del plan contable y validar si tiene base marcado y el porcentaje es mayor a 0
				Ctrl_PlanContable _cuenta = new Ctrl_PlanContable(autenticacion);
				PlanContable cuenta = _cuenta.Consultar(cuenta_doc, modo_operacion);

				if (cuenta.Base > 0 && cuenta.Porcentaje > 0)
					objeto.IntBase = (objeto.IntCredito > 0) ? (objeto.IntCredito * cuenta.Porcentaje) : (objeto.IntDebito * cuenta.Porcentaje);

				//*****Se debe validar mas adelante con el equipo para validar este proceso*****//

				//if (modo_operacion == 1 && string.IsNullOrEmpty(objeto.StrCuentaPCGA) && !string.IsNullOrEmpty(cuenta.CuentaEQ))
				//{
				//	objeto.StrCuentaPCGA = cuenta.CuentaEQ;
				//}
				//else if (string.IsNullOrEmpty(objeto.StrCuentaPCGA))
				//{
				//	objeto.StrCuentaPCGA = "0";
				//}

				//if (modo_operacion == 0 && string.IsNullOrEmpty(objeto.StrCuentaNIIF) && !string.IsNullOrEmpty(cuenta.CuentaEQ))
				//{
				//	objeto.StrCuentaNIIF = cuenta.CuentaEQ;
				//}
				//else if (string.IsNullOrEmpty(objeto.StrCuentaPCGA))
				//{
				//	objeto.StrCuentaNIIF = "0";
				//}


				//*****Se debe validar mas adelante con el equipo para validar este proceso*****//
				if (modo_operacion == 1)
				{
					objeto.StrCuentaPCGA = "0";
				}

				if (modo_operacion == 0)
				{
					objeto.StrCuentaNIIF = "0";
				}


				//Estos campos no estan activos para happgi
				objeto.StrTercero2 = "0";
				objeto.StrSucursal = "0";
				objeto.StrCCosto = "0";
				objeto.StrSubCCosto = "0";
				objeto.StrActivo = "0";
				objeto.IntBase2 = 0;

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}

		/// <summary>
		/// Actualiza el detalle y los totales del documento
		/// </summary>
		/// <param name="objeto">Objeto Tbl del detalle que tiene modificacion</param>
		/// <returns>Objeto Tbl del documento con totales Actualizados</returns>
		public TblConDocumentos ActualizarDocumentoDet(TblConDetalleDocumentos objeto)
		{

			TblConDocumentos documento = new TblConDocumentos();

			try
			{
				Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(autenticacion);
				documento = _documento.ConsultarPorCodigo(objeto.StrComprobante, objeto.IntDocumento);

				if (_documento.Validar(documento, 1, 2) == true)
				{


					if (objeto == null)
						throw new ApplicationException("No se encontraron datos para actualizar.");

					//Eliminar(objeto_bd);

					////*******Se debe tomar el modo contable de la autenticacion del usuario
					objeto = Convertir(objeto, autenticacion.App_Parametros.UsuarioModoContable);
					TblConDetalleDocumentos objeto_bd = new TblConDetalleDocumentos();

					objeto_bd = ConsultarPorCodigo(objeto.IdSeguridad);

					objeto_bd.StrCuentaNIIF = objeto.StrCuentaNIIF;
					objeto_bd.StrCuentaPCGA = objeto.StrCuentaPCGA;
					objeto_bd.StrDetalle = objeto.StrDetalle;
					objeto_bd.StrTercero = objeto.StrTercero;
					objeto_bd.StrReferencia = objeto.StrReferencia;
					objeto_bd.IntDebito = objeto.IntDebito;
					objeto_bd.IntCredito = objeto.IntCredito;
					objeto_bd.IntBase = objeto.IntBase;

					objeto_bd = this.Edit(objeto_bd);

				

				}

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return documento;

		}



		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblConDetalleDocumentos> Consultar(string codigo_comprobante, int codigo_documento)
		{
			var datos = (from item in context.TblConDetalleDocumentos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.StrComprobante.Equals(codigo_comprobante)
							   && item.IntDocumento == codigo_documento
						 select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblConDetalleDocumentos ConsultarPorCodigo(Guid id_seguridad)
		{
			var datos = (from item in context.TblConDetalleDocumentos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}


	}
}
