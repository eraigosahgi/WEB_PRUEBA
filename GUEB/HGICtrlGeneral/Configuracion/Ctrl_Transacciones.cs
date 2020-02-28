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

				objeto = Convertir(objeto);

				objeto_retorno = this.Add(objeto);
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
				objeto_retorno.IntIva = objeto.IntIva;
				objeto_retorno.IntFactura = objeto.IntFactura;
				objeto_retorno.IntDecimalesDet = objeto.IntDecimalesDet;
				objeto_retorno.IntDecimalesCartera = objeto.IntDecimalesCartera;
				objeto_retorno.IntDecimalesTotales = objeto.IntDecimalesTotales;
				objeto_retorno.IntPlazoDoc = objeto.IntPlazoDoc;
				objeto_retorno.IntUtilidad = objeto.IntUtilidad;
				objeto_retorno.IntActualizaConsecutivo = objeto.IntActualizaConsecutivo;
				objeto_retorno.StrObservaciones = objeto.StrObservaciones;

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

				//Impuestos
				objeto_retorno.IntBaseReteFteXTercero = objeto.IntBaseReteFteXTercero;
				objeto_retorno.IntBaseReteIvaXTercero = objeto.IntBaseReteIvaXTercero;
				objeto_retorno.IntBaseReteCreeAIU = objeto.IntBaseReteCreeAIU;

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
		/// Obtiene la resolución configurada en la plataforma de factura electrónica
		/// </summary>
		/// <param name="ruta_plataforma_servicios">ruta de plataforma de servicios, para obtener la ruta de factura electrónica</param>
		/// <param name="codigo_transaccion"></param>
		/// <param name="datos_transaccion">objeto de tipo TblTransaccion</param>
		/// <returns></returns>
		public Resolucion ConsultarResolucionPlataforma(string ruta_plataforma_servicios, TblTransacciones datos_transaccion)
		{
			Resolucion datos_respuesta = null;

			string url_plataforma = string.Empty;

			try
			{
				bool AsignoResolucion = false;
				List<Resolucion> DatosResolucion = new List<Resolucion>();

				AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(datos_transaccion.IntEstadoFacturaE);

				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);

				if (string.IsNullOrWhiteSpace(url_plataforma))
					throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

				// se valida si el documento es de tipo factura , exportacion o contingencia para consultar resolucion de factura.
				List<int> lista_tipo_doc_e = new List<int> { 1, 4, 5 };

				if (!lista_tipo_doc_e.Contains(datos_transaccion.IntTipoDocumentoElectronico))
					throw new Exception("La Transacción no requiere proceso de Resolución.");


				Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = clase_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);


				if (datos_transaccion.IntEstadoFacturaE == 1)
				{
					if (!string.IsNullOrWhiteSpace(datos_transaccion.StrNumResolucion))
					{
						try
						{
							if (datos_empresa == null)
								throw new ApplicationException("No se encontraron los datos de la empresa.");

							if (string.IsNullOrWhiteSpace(datos_empresa.StrSerialFacturaE))
								throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

							DatosResolucion = HGInetFeAPI.Ctl_Resolucion.Obtener(url_plataforma, datos_empresa.StrSerialFacturaE, datos_empresa.StrNit);

							foreach (Resolucion item in DatosResolucion)
							{
								if (item.NumeroResolucion.Equals(datos_transaccion.StrNumResolucion) && item.Prefijo.Equals(datos_transaccion.StrPrefijo))
								{
									return item;
								}
							}
						}
						catch (Exception ex)
						{
							throw new ApplicationException(ex.Message, ex.InnerException);
						}
					}
					else
					{
						throw new ApplicationException("No tiene número de resolución.");
					}
				}
				else if (!string.IsNullOrWhiteSpace(datos_transaccion.StrNumResolucion))
				{
					try
					{
						Resolucion resolucion_ing = new Resolucion();

						if (!string.IsNullOrEmpty(datos_transaccion.StrNumResolucion))
							resolucion_ing.NumeroResolucion = datos_transaccion.StrNumResolucion;
						else
							throw new ApplicationException("Número de Resolución vacío.");


						if (!Convert.IsDBNull(datos_transaccion.DatFechaIniResol))
							resolucion_ing.FechaVigenciaInicial = Convert.ToDateTime(datos_transaccion.DatFechaIniResol);
						else
							throw new ApplicationException("Fecha Inicial de Resolución vacía.");


						if (!Convert.IsDBNull(datos_transaccion.DatFechaResol))
							resolucion_ing.FechaVigenciaInicial = Convert.ToDateTime(datos_transaccion.DatFechaResol);
						else
							throw new ApplicationException("Fecha Final de Resolución vacía.");


						if (!Convert.IsDBNull(datos_transaccion.DatFechaAprob))
							resolucion_ing.FechaVigenciaInicial = Convert.ToDateTime(datos_transaccion.DatFechaAprob);
						else
							throw new ApplicationException("Fecha de Resolución vacía.");


						if (datos_transaccion.IntDocI > 0)
							resolucion_ing.RangoInicial = datos_transaccion.IntDocI;
						else
							throw new ApplicationException("Rango Inicio de Resolución vacío");


						if (datos_transaccion.IntDocF > 0)
							resolucion_ing.RangoInicial = datos_transaccion.IntDocF;
						else
							throw new ApplicationException("Rango Final de Resolución vacío");


						if (!string.IsNullOrEmpty(datos_transaccion.StrClaveTecnicaDIAN))
							resolucion_ing.ClaveTecnica = datos_transaccion.StrClaveTecnicaDIAN;
						else
							throw new ApplicationException("Clave técnica vacía");


						if (!string.IsNullOrEmpty(datos_transaccion.StrIdSetDian))
							resolucion_ing.SetIdDian = datos_transaccion.StrIdSetDian;
						else
							throw new ApplicationException("Id Set Dian vacío");


						resolucion_ing.Prefijo = datos_transaccion.StrPrefijo;

						if (datos_empresa == null)
							throw new ApplicationException("No se encontraron los datos de la empresa.");

						if (string.IsNullOrWhiteSpace(datos_empresa.StrSerialFacturaE))
							throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

						resolucion_ing.Identificacion = datos_empresa.StrNit;

						DatosResolucion = HGInetFeAPI.Ctl_Resolucion.ObtenerResHab(url_plataforma, datos_empresa.StrSerialFacturaE, resolucion_ing.Identificacion, resolucion_ing);

						foreach (Resolucion item in DatosResolucion)
						{

							if (item.NumeroResolucion.Equals(datos_transaccion.StrNumResolucion) && item.Prefijo.Equals(datos_transaccion.StrPrefijo))
								AsignoResolucion = true;
						}
					}
					catch (Exception ex)
					{
						throw new ApplicationException(ex.Message, ex.InnerException);
					}
				}
				if (AsignoResolucion == false)
					throw new ApplicationException("No se encontraron datos asociados a la resolución ingresada.");
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
			return datos_respuesta;

		}



		#endregion


		#region Convertir


		public TblTransacciones Convertir(TblTransacciones objeto)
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
				objeto.IntForPagoDIAN = 0;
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
				objeto.IntDocRefDian = 0;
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


	}
}
