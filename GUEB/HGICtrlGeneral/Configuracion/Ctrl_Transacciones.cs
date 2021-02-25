using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using System.Data.SqlClient;
using HGICtrlUtilidades.Funciones;
using HGInetFeAPI.ServicioResolucion;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_Transacciones : BaseObject<TblTransacciones>
	{


		#region Constructores 

		public Ctrl_Transacciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTransacciones Insertar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Completar(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{


				if (e.InnerException.InnerException.Message.Contains("PK_TblRetRegimen"))
				{
					throw new ApplicationException("Impuesto duplicado");
				}
				else
				{
					string mensaje_adicional = string.Empty;

					if (objeto != null)
						mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

					ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				}
			}

			return objeto_retorno;
		}


		public TblTransacciones Actualizar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IntIdTransaccion);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				//General
				objeto_retorno.IntEmpresa = objeto.IntEmpresa;
				objeto_retorno.IntIdTransaccion = objeto.IntIdTransaccion;
				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.IntPuntoVenta = objeto.IntPuntoVenta;
				objeto_retorno.IntCausacion = objeto_retorno.IntCausacion;
				objeto_retorno.IntCuadre = objeto.IntCuadre;
				objeto_retorno.IntOperacionDoc = objeto.IntOperacionDoc;
				objeto_retorno.IntTipoDocumentoElectronico = objeto.IntTipoDocumentoElectronico;
				objeto_retorno.IntEstado = objeto.IntEstado;
				objeto_retorno.IntManConsecutivo = objeto.IntManConsecutivo;
				objeto_retorno.IntVisible = objeto.IntVisible;

				//Documentos
				objeto_retorno.IntDctoRef = objeto.IntDctoRef;
				objeto_retorno.IntManMoneda = objeto.IntManMoneda;
				objeto_retorno.IntConceptoDocAdicional = objeto.IntConceptoDocAdicional;
				objeto_retorno.IntForPagoDIAN = objeto.IntForPagoDIAN;
				objeto_retorno.IntGratis = objeto.IntGratis;

				objeto_retorno.IntIvaIncluido = objeto.IntIvaIncluido;
				objeto_retorno.IntManImpuesto1 = objeto.IntManImpuesto1;

				objeto_retorno.IntIva = objeto.IntIva;
				objeto_retorno.IntFactura = objeto.IntFactura;
				objeto_retorno.IntDecimalesDet = objeto.IntDecimalesDet;
				objeto_retorno.IntDecimalesCartera = objeto.IntDecimalesCartera;
				objeto_retorno.IntDecimalesTotales = objeto.IntDecimalesTotales;
				objeto_retorno.IntPlazoDoc = objeto.IntPlazoDoc;
				objeto_retorno.IntUtilidad = objeto.IntUtilidad;
				objeto_retorno.IntActualizaConsecutivo = objeto.IntActualizaConsecutivo;
				objeto_retorno.StrObservaciones = objeto.StrObservaciones;

				objeto_retorno.IntDescuento = objeto.IntDescuento;
				objeto_retorno.IntCapPorDescuento = objeto.IntCapPorDescuento;
				objeto_retorno.IntCapturaDescuento = objeto.IntCapturaDescuento;

				//Inventarios
				objeto_retorno.StrFactorTexto = (!string.IsNullOrWhiteSpace(objeto.StrFactorTexto)) ? objeto.StrFactorTexto : "Factor";

				//Dian
				objeto_retorno.StrNumResolucion = objeto.StrNumResolucion;
				objeto_retorno.StrPrefijo = objeto.StrPrefijo;
				objeto_retorno.DatFechaIniResol = objeto.DatFechaIniResol;
				objeto_retorno.DatFechaResol = objeto.DatFechaResol;
				objeto_retorno.DatFechaAprob = objeto.DatFechaAprob;
				objeto_retorno.IntDocI = objeto.IntDocI;
				objeto_retorno.IntDocF = objeto.IntDocF;
				objeto_retorno.StrClaveTecnicaDIAN = objeto.StrClaveTecnicaDIAN;
				objeto_retorno.IntAvisoRango = objeto.IntAvisoRango;
				objeto_retorno.IntAvisoRangoDias = objeto.IntAvisoRangoDias;
				objeto_retorno.IntEstadoFacturaE = objeto.IntEstadoFacturaE;
				objeto_retorno.StrIdSetDian = objeto.StrIdSetDian;
				objeto_retorno.StrResolucion = objeto.StrResolucion;
				objeto_retorno.IntFormatoFactura = objeto.IntFormatoFactura;
				objeto_retorno.IntDocRefDian = objeto.IntDocRefDian;

				//Parámetros
				objeto_retorno.IntManReferencia1 = objeto.IntManReferencia1;
				objeto_retorno.StrTextoReferencia1 = objeto.StrTextoReferencia1;
				objeto_retorno.IntAlfaRef1 = objeto.IntAlfaRef1;

				//Impuestos
				objeto_retorno.IntBaseReteFteXTercero = objeto.IntBaseReteFteXTercero;
				objeto_retorno.IntBaseReteIvaXTercero = objeto.IntBaseReteIvaXTercero;
				objeto_retorno.IntBaseReteCreeAIU = objeto.IntBaseReteCreeAIU;

				//Defecto
				objeto_retorno.StrConceptoDocAdicionalDef = objeto.StrConceptoDocAdicionalDef;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTransacciones Eliminar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}




		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTransacciones> Consultar()
		{
			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && !item.IntCausacion.Equals(2) && !item.IntCausacion.Equals(3)
						 select item).ToList();

			return datos;
		}

		public List<TblTransacciones> ConsultarMaestro()
		{
			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTransacciones Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntIdTransaccion.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}


		/// <summary>
		/// Obtiene la transacción según el comprobante
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTransacciones ConsultarPorComprobante(string codigo_comprobante)
		{
			if (string.IsNullOrEmpty(codigo_comprobante))
				throw new ApplicationException("No se encontró el código del comprobante.");

			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.StrComprobante.Equals(codigo_comprobante)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene la transacción según el comprobante
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public string ConsultarTransaccionPorComprobante(string codigo_comprobante)
		{
			if (string.IsNullOrEmpty(codigo_comprobante))
				throw new ApplicationException("No se encontró el código del comprobante.");

			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.StrComprobante.Equals(codigo_comprobante)
						 select item).FirstOrDefault();

			if (datos != null)
			{
				return datos.IntIdTransaccion;
			}
			else
			{
				return "";
			}
		}





		#endregion


		#region Convertir


		public TblTransacciones Completar(TblTransacciones objeto)
		{
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//General
				objeto.IntCausacion = 1;
				objeto.IntPrecioUnitario = 1;
				objeto.IntImprimeCant0 = 1;

				//Documentos
				objeto.IntCasos = 0;
				objeto.IntParametro1 = 0;
				objeto.IntOpControlReferencia = 0;
				objeto.IntPagos = 0;
				objeto.IntConceptoDocAdicional = 0;
				objeto.IntGratis = 0;
				objeto.IntVlrBaseImpto = 0;
				objeto.IntTalla = 0;
				objeto.IntColor = 0;
				objeto.IntLote = 0;
				objeto.StrTerceroDef = "0";
				objeto.StrClaseDef = "0";
				objeto.StrFPAnticiposDef = "0";
				objeto.StrValParametro1 = "Valor 1";
				objeto.StrValParametro2 = "Valor 2";
				objeto.StrValParametro3 = "Valor 3";
				objeto.StrValParametro4 = "Valor 4";
				objeto.IntEditableValor1 = 0;
				objeto.IntEditableValor2 = 0;
				objeto.IntEditableValor3 = 0;
				objeto.IntEditableValor4 = 0;
				objeto.IntManPresupuesto = 0;

				//Cartera
				objeto.IntDefaultCartera = 1;
				objeto.IntDescuentoFinProd = 0;
				objeto.IntTipoReciboPago = "0";

				//Inventarios
				objeto.StrFactorTexto = "Factor";
				objeto.IntTipoTransaccion = 3;
				objeto.IntTipoCosteo = 1;
				objeto.IntIncrementaSerie = 1;
				objeto.IntTrEnsamble = "0";
				objeto.StrBodegaDef = "0";
				objeto.StrBodegaDDef = "0";
				objeto.StrCCostoDef = "0";
				objeto.StrSubCCostoDef = "0";
				objeto.StrSucursalesDef = "0";
				objeto.IntCambiaVrUnitario = 0;
				objeto.IntRegrabaDoc = 0;

				//Pedidos
				objeto.IntTransaccionPedido = "0";
				objeto.IntTipoComprobante = "0";
				objeto.IntTransaccionGenDocumento = "0";

				//Dian
				objeto.IntVersionFe = 1;
				//objeto.IntDocRefDian = 0;
				objeto.InDespatchReference = 0;
				objeto.IntAdditionalReference = 0;
				objeto.IntFechaAdditionalReference = 0;
				objeto.IntReceiptDocument = 0;

				//Parametros
				objeto.StrTipoTerceroRef = "*";
				objeto.StrMonedaDocAux = "0";
				objeto.IntAplicaValParametro1 = 0;
				objeto.IntAplicaValParametro2 = 0;
				objeto.IntAplicaValParametro3 = 0;
				objeto.IntAplicaValParametro4 = 0;


				//Pagos
				objeto.StrConceptoPago = "0";
				objeto.StrTipoCarteraDiferencia = "0";
				objeto.IntTipoReciboAux = "0";

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transacción '{0}'", objeto.IntIdTransaccion);

				Cl_RegistroLog.Guardar(objeto.IntIdTransaccion, "transacciones", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}

		#endregion







		#region Comprobantes

		/// <summary>
		/// Actualizar Comprobante en la tabla de transacciones
		/// </summary>
		/// <param name="codigo_comprobante">codigo de comprobante</param>
		/// <param name="codigo_transaccion"> codigo de transacción</param>
		/// <returns>true si se ejecuto con exito</returns>
		public bool ActualizarComprobante(string codigo_comprobante, string codigo_transaccion)
		{
			try
			{
				if (string.IsNullOrEmpty(codigo_comprobante))
					throw new ApplicationException("No se encontró el código del comprobante.");

				if (string.IsNullOrEmpty(codigo_transaccion))
					throw new ApplicationException("No se encontró el código de la transacción.");


				//Consultamos la transacción
				TblTransacciones transaccion = (from item in context.TblTransacciones
												where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
												   && item.IntIdTransaccion.Equals(codigo_transaccion)
												select item).FirstOrDefault();


				//Si la transacción no existe, retornamos un false ya que no se puede hacer mas nada.
				if (transaccion != null)
				{
					//Si la transacción existe, entonces validamos que realmente tenga el comprobante que se esta enviando.
					if (transaccion.StrComprobante != codigo_comprobante)
					{
						transaccion.StrComprobante = codigo_comprobante;

						this.Edit(transaccion);

					}

					//Luego necesitamos buscar todas las transacciones que tienen este comprobante para quitarlo ya que  debe estar este comprobante, solo en la transacción indicada
					List<TblTransacciones> transacciones = (from item in context.TblTransacciones
															where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
															&& item.StrComprobante.Equals(codigo_comprobante)
															&& item.IntIdTransaccion != codigo_transaccion
															select item).ToList();

					//Recorro todas las transacciones que tienen el mismo comprobante y les asigno un string.empty
					foreach (var item in transacciones)
					{
						item.StrComprobante = string.Empty;
						this.Edit(item);
					}

					return true;
				}
				else
				{
					return false;
				}
			}
			catch (Exception e)
			{
				Cl_RegistroLog.Guardar(codigo_transaccion, "codigo_transaccion", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.NINGUNO, e.Message);
				throw e;
			}
		}


		/// <summary>
		/// Limpia el Comprobante en las transacciones
		/// </summary>
		/// <param name="codigo_comprobante">codigo de comprobante</param>
		/// <param name="codigo_transaccion"> codigo de transacción</param>
		/// <returns>true si se ejecuto con exito</returns>
		public bool limpiarComprobante(string codigo_comprobante)
		{
			try
			{
				if (string.IsNullOrEmpty(codigo_comprobante))
					throw new ApplicationException("No se encontró el código del comprobante.");

				//Luego necesitamos buscar todas las transacciones que tienen este comprobante para quitarlo 
				List<TblTransacciones> transacciones = (from item in context.TblTransacciones
														where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
														&& item.StrComprobante.Equals(codigo_comprobante)
														select item).ToList();

				//Recorro todas las transacciones que tienen el mismo comprobante y les asigno un string.empty
				foreach (var item in transacciones)
				{
					item.StrComprobante = string.Empty;
					this.Edit(item);
				}

				return true;

			}
			catch (Exception e)
			{
				Cl_RegistroLog.Guardar(codigo_comprobante, "codigo_comprobante", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.NINGUNO, e.Message);
				throw e;
			}
		}


		#endregion


	}
}
