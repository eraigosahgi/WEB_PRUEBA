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
using HGICtrlGeneral;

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
					//Obtenemos el modo de la empresa
					Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
					TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

					objeto = Convertir(objeto, datos_empresa.IntModoGral);
					//objeto = CalcularValores(objeto);
					objeto.IdSeguridad = Guid.NewGuid();

					objeto_retorno = this.Add(objeto);
				}

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				/*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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

				/*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// agrega el detalle de un comprobante a otro
		/// </summary>
		/// <returns>objetos</returns>
		public TblConDocumentos DuplicarComprobante(string codigo_comprobante, int documento_real, string comprobante_referencia, int documento_referencia)
		{

			//Consulto los detalles
			var datos = (from item in context.TblConDetalleDocumentos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.StrComprobante.Equals(comprobante_referencia)
							&& item.IntDocumento == documento_referencia
						 select item).ToList();


			Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);

			TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
			

			//Se agregan los detalles al documento real
			foreach (var item in datos)
			{

				try
				{
					TblConDetalleDocumentos detalle = new TblConDetalleDocumentos();
					detalle.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;
					detalle.IntDocumento = documento_real;
					detalle.StrComprobante = codigo_comprobante;
					detalle.StrCuentaNIIF = item.StrCuentaNIIF;
					detalle.StrCuentaPCGA = item.StrCuentaPCGA;
					detalle.StrDetalle = item.StrDetalle;
					detalle.StrReferencia = item.StrReferencia;
					detalle.StrTercero = item.StrTercero;
					detalle.IntDebito = item.IntDebito;
					detalle.IntCredito = item.IntCredito;
					detalle.IntBase = item.IntBase;

					detalle = Convertir(detalle, datos_empresa.IntModoGral);
					//HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(autenticacion);

					//if (_documento.Validar(detalle, 0, 1) == true)
					//{
					//	objeto_retorno = this.Add(objeto);
					//}

					Insertar(detalle);
				}
				catch (Exception e)
				{
					Cl_RegistroLog.Guardar(string.Format("codigo_comprobante: {0}- codigo_comprobante: {1}- documento_referencia: {2}", codigo_comprobante, documento_real, documento_referencia), "Duplicar Comprobante", e.Message, e.InnerException.Message);
				}
			}

			//Se consulta nuevamente el documento, ya con los detalles agregados
			var resultado = (from item in context.TblConDocumentos.Include("TblConDetalleDocumentos").Include("TblComprobantes")
							 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
								&& item.StrComprobante.Equals(codigo_comprobante)
								&& item.IntDocumento == documento_real
							 select item).FirstOrDefault();

			return resultado;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="detalle">Tabla</param>
		/// <param name="modo_operacion_empresa">Indica el Modo general: 0 - Solo PCGA, 1 - Solo NIIF, 2 - Mixto</param>
		/// <returns></returns>
		public TblConDetalleDocumentos Convertir(TblConDetalleDocumentos detalle, int modo_operacion_empresa)
		{
			//Va indicar que plan de cuenta buscar llenado primero por la empresa si no por el usuario
			int modo_operacion_usuario = 0;

			TblConDetalleDocumentos objeto = new TblConDetalleDocumentos();

			try
			{
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");

				string cuenta_doc = string.Empty;
				if (modo_operacion_empresa == 0)
				{
					if (string.IsNullOrEmpty(detalle.StrCuentaPCGA))
						throw new ApplicationException("No se encontró cuenta.");

					cuenta_doc = detalle.StrCuentaPCGA;
				}
				else if (modo_operacion_empresa == 1)
				{
					if (string.IsNullOrEmpty(detalle.StrCuentaNIIF))
						throw new ApplicationException("No se encontró cuenta.");

					cuenta_doc = detalle.StrCuentaNIIF;
					modo_operacion_usuario = modo_operacion_empresa;
				}
				else
				{
					if (autenticacion.App_Parametros.UsuarioModoContable == 0)
					{
						if (string.IsNullOrEmpty(detalle.StrCuentaPCGA))
							throw new ApplicationException("No se encontró cuenta.");

						cuenta_doc = detalle.StrCuentaPCGA;
						modo_operacion_usuario = autenticacion.App_Parametros.UsuarioModoContable;
					}
					else
					{
						if (string.IsNullOrEmpty(detalle.StrCuentaNIIF))
							throw new ApplicationException("No se encontró cuenta.");

						cuenta_doc = detalle.StrCuentaNIIF;
						modo_operacion_usuario = autenticacion.App_Parametros.UsuarioModoContable;
					}

				}

				objeto = detalle;

				//***** obtener la cuenta del plan contable y validar si tiene base marcado y el porcentaje es mayor a 0
				Ctrl_PlanContable _cuenta = new Ctrl_PlanContable(autenticacion);
				PlanContable cuenta = _cuenta.Consultar(cuenta_doc, modo_operacion_usuario);

				if (cuenta.Base > 0 && cuenta.Porcentaje > 0)
					objeto.IntBase = (objeto.IntCredito > 0) ? (objeto.IntCredito / cuenta.Porcentaje) : (objeto.IntDebito / cuenta.Porcentaje);

				//***** se hace validacion primero por empresa y luego por usuario 
				if (modo_operacion_empresa == 2)
				{
					if (modo_operacion_usuario == 1 && string.IsNullOrEmpty(objeto.StrCuentaPCGA) && !string.IsNullOrEmpty(cuenta.CuentaEQ))
					{
						objeto.StrCuentaPCGA = cuenta.CuentaEQ;
					}
					else if (string.IsNullOrEmpty(objeto.StrCuentaPCGA))
					{
						objeto.StrCuentaPCGA = "0";
					}

					if (modo_operacion_usuario == 0 && string.IsNullOrEmpty(objeto.StrCuentaNIIF) && !string.IsNullOrEmpty(cuenta.CuentaEQ))
					{
						objeto.StrCuentaNIIF = cuenta.CuentaEQ;
					}
					else if (string.IsNullOrEmpty(objeto.StrCuentaPCGA))
					{
						objeto.StrCuentaNIIF = "0";
					}
				}
				else
				{
					if (modo_operacion_empresa == 1)
					{
						objeto.StrCuentaPCGA = "0";
					}

					if (modo_operacion_empresa == 0)
					{
						objeto.StrCuentaNIIF = "0";
					}
				}

				

				//Estos campos no estan activos para happgi
				objeto.StrTercero2 = "0";
				objeto.StrSucursal = "0";
				objeto.StrCCosto = "0";
				objeto.StrSubCCosto = "0";
				objeto.StrActivo = "0";
				objeto.IntBase2 = 0;
				objeto.IntSaldoAnt = 0;

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				/*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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

					//Obtenemos el modo de la empresa
					Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
					TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

					objeto = Convertir(objeto, datos_empresa.IntModoGral);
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
					objeto_bd.IntSaldoAnt = 0;

					objeto_bd = this.Edit(objeto_bd);

				

				}

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				/*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
				if (objeto != null)
					mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
