using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_Documentos : BaseObject<TblDocumentos>
	{

		#region Constructores 

		public Ctrl_Documentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDocumentos Insertar(TblDocumentos objeto)
		{
			TblDocumentos objeto_retorno = null;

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
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		public TblDocumentos Convertir(TblDocumentos objeto)
		{			

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntEmpresa = 1;
				objeto.IntBodega = "0";
				objeto.IntVinculado = "0";
				objeto.StrTerceroAux = "0";
				objeto.StrProductoP = "0";
				objeto.StrLoteP = "0";				
				objeto.StrUsuarioGra = this.autenticacion.App_Usuario;
				objeto.StrTipoCartera = "0";
				objeto.DatFechaGra = Cl_Fecha.GetFecha();				
				objeto.DatFeclDescuentoFin = objeto.DatFecha;
				objeto.StrOportunidad = "0";
				objeto.StrDVendedor = "0";
				objeto.StrTransportador = "0";
				objeto.IntBodegaDes = "0";
				objeto.IntCaja = "0";
				objeto.StrCCosto = "0";
				objeto.StrSubCCosto = "0";
				objeto.StrSucursal = "0";
				objeto.StrCampo1 = "0";
				objeto.StrClase = "0";
				objeto.StrLocal = "0";
				objeto.StrMoneda = "0";
				objeto.IntFormaPago1 = 0;
				objeto.IntHAceRet1 = 0;
				objeto.StrFacturaECufe = "0";
				objeto.IntPasoCupo = 0;
				objeto.StrFormaDePagoDian = "1";				
				objeto.StrParametroDoc = "0";
				objeto.StrTipoEvento = "0";
				objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
				objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;
				objeto.IntPeriodoCartera = 1;
				objeto.IdSeguridad = Guid.NewGuid();

				//objeto.IntTranAux = "0";
				//objeto.DatVencimiento = objeto.DatFecha;
				//objeto.IntConceptoNotasDian = 0;
				objeto.StrReferencia = "0";



				objeto.IntDocumento = ConsultarDocumentoConsecutivo(objeto.IntTransaccion) + 1;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDocumentos Actualizar(TblDocumentos objeto)
		{

			TblDocumentos objeto_bd = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_bd.StrTercero = objeto.StrTercero;
				objeto_bd.IntTranAux = objeto.IntTranAux;
				objeto_bd.IntDocRef = objeto.IntDocRef;
				objeto_bd.DatFecha = objeto.DatFecha;								
				objeto_bd.DatVencimiento = objeto.DatVencimiento;
				objeto_bd.StrPlazo = objeto.StrPlazo;
				objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
				objeto_bd.IntConceptoNotasDian = objeto.IntConceptoNotasDian;
				objeto_bd.StrConceptoDocAdicional = (objeto.StrConceptoDocAdicional=="")?"0": objeto.StrConceptoDocAdicional;
				objeto_bd.DatFecha1 = objeto.DatFecha1;
				objeto_bd.DatFecha2 = objeto.DatFecha2;
				objeto_bd.DatFecha3 = objeto.DatFecha3;
				objeto_bd.DatFecha4 = objeto.DatFecha4;
				objeto_bd.StrObservaciones = objeto.StrObservaciones;
				objeto_bd.IntVrImpuesto1 = objeto.IntVrImpuesto1;

				objeto_bd = this.Edit(objeto_bd);



			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_bd;
		}


		//Public Shared Sub GetTotalesDocumento(ByVal PTransaccion As TblTransacciones, ByVal PDocumento As Long, ByVal PStrTercero As String, ByVal PstrTerceroAux As String, ByVal PStrTransportador As String, ByVal PstrSucursal As String, ByVal PDatFechaDoc As Date, ByVal PDatFechaVen As Date, ByVal PCuotas As Integer, ByVal PIntervaloCuotas As Byte, ByVal PEncabezado As Byte, ByRef PValor As Double, ByRef PDescuento As Double, ByRef PSubtotal As Double, ByRef PIva As Double, ByRef PImpuesto1 As Double, ByRef PFletes As Double, ByRef PValInteres As Long, ByRef PTotal As Double, ByRef PPorDesFin As Double, ByRef PValDesFin As Long, ByVal PTotalesManual As Integer, ByRef PRetFte As Double, ByRef PRetCree As Double, ByRef PRetIva As Double, ByRef PRetIca As Double, ByRef PNeto As Double, ByRef PCosto As Double, ByRef PValorPar1 As Double, ByRef PValorPar2 As Double, ByRef PValorPar3 As Double, ByRef PValorPar4 As Double, ByRef PPlazo As String, ByRef PRegistros As Integer, ByVal PTasaDoc As Double, Optional ByVal PGintAjuste As Byte = 0)
		/*public void TotalesDocumento(TblTransacciones transaccion, int documento, string codigo_tercero, string codigo_terceroAux, string codigo_transportador,string codigo_sucursal, DateTime fecha_doc, DateTime fecha_vence_doc, int cuotas, byte intervalo_cuotas, byte encabezado,ref double valor,ref double valor_descuento,ref double valor_subtotal,ref double valor_iva,ref double valor_impconsumo,ref double fletes,ref long valor_intereses,ref double valor_total,ref double por_desc_financiero,ref double valor_desc_financiero, int totales_manuales,ref double valor_retefuente,ref double valor_retecree,ref double valor_reteiva,ref double valor_reteica,ref double valor_neto,ref double valor_costo_agregado,ref double valor_par1,ref double valor_par2, ref double valor_par3, ref double valor_par4, ref string plazo, ref int registros, double valor_tasa_doc, byte permite_ajuste = 0, bool erp = false)
		{
		}*/

		public void TotalesDocumento(ref TblDocumentos documento)
		{

			TblDocumentos objeto = documento;
			TblTransacciones transaccion = new TblTransacciones();
			transaccion = (from item in context.TblTransacciones where item.IntIdTransaccion.Equals(objeto.IntTransaccion) && item.IntEmpresa.Equals(objeto.IntEmpresa) select item).FirstOrDefault();

			int decimales_totales = transaccion.IntDecimalesTotales;
			int decimales_cartera = transaccion.IntDecimalesCartera;

			//Obtengo los detalles que se tienen del documento para generar los calculos de los totales
			List<TblDetalleDocumentos> detalles = (from item in context.TblDetalleDocumentos where item.IntTransaccion.Equals(objeto.IntTransaccion) && item.IntEmpresa.Equals(objeto.IntEmpresa) && item.IntDocumento.Equals(objeto.IntDocumento) select item).ToList();


			documento.IntValor = decimal.Round(detalles.Sum(v => v.IntValorTotal), decimales_totales, MidpointRounding.AwayFromZero);
			documento.IntDDescuento = decimal.Round(detalles.Sum(v => v.IntValorDescuento), decimales_totales, MidpointRounding.AwayFromZero);
			documento.IntSubtotal = decimal.Round(detalles.Sum(v => v.IntVlrBaseImpto), decimales_totales, MidpointRounding.AwayFromZero);
			if ((documento.IntValor - documento.IntDDescuento) != documento.IntSubtotal)
				documento.IntSubtotal = documento.IntValor - documento.IntDDescuento;

			documento.IntIva = decimal.Round(detalles.Sum(v => v.IntValorIva), decimales_totales, MidpointRounding.AwayFromZero);
			documento.IntVrImpuesto1 = decimal.Round(detalles.Sum(v => v.IntVrImpuesto1), decimales_totales, MidpointRounding.AwayFromZero);
			documento.IntTotal = documento.IntSubtotal + documento.IntIva + documento.IntVrImpuesto1;
			documento.IntTotal = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);

			//Falta por agregar las demas validaciones con respecto al calculo de la Rete Fte
			var det = detalles.Where(r => (r.TblProductos.TblRetencionFte.IntPorcentaje > 0 || r.TblProductos.TblRetencionFte.IntPorcentajePn > 0) && (r.TblProductos.TblRetencionFte.IntBase > 0)).FirstOrDefault();
			if (det != null)
			{

				int tipo_persona = documento.TblTerceros.IntTipoPersona;
				int resp05 = documento.TblTerceros.IntResp05;
				decimal por_retfte = (tipo_persona == 2) ? det.TblProductos.TblRetencionFte.IntPorcentaje : ((resp05 == 1) ? det.TblProductos.TblRetencionFte.IntPorcentaje : det.TblProductos.TblRetencionFte.IntPorcentajePn);
				decimal rete_fte = 0;
				if (documento.IntSubtotal > det.TblProductos.TblRetencionFte.IntBase)
					rete_fte = documento.IntSubtotal * por_retfte;

				if(documento.IntRetFte != rete_fte)
					documento.IntRetFte = decimal.Round(rete_fte, decimales_totales, MidpointRounding.AwayFromZero);
			}

			
			documento.IntNeto = documento.IntTotal - documento.IntRetFte;
			documento.IntNeto = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);


			//Se hace cambio para que solo calcule segun la sumatoria del detalle
			#region MyRegion
			//decimal.Round(documento.IntTotal, decimales_totales, MidpointRounding.AwayFromZero);

			//if (!eliminar_detalle)
			//{
			//	documento.IntValor += decimal.Round(detalle.IntValorTotal, decimales_totales, MidpointRounding.AwayFromZero);
			//	documento.IntDDescuento += decimal.Round(detalle.IntValorDescuento, decimales_totales, MidpointRounding.AwayFromZero);
			//	if (detalle.IntGratis == false)
			//		documento.IntSubtotal += decimal.Round(detalle.IntVlrBaseImpto, decimales_totales, MidpointRounding.AwayFromZero);
			//	else
			//		documento.IntSubtotal = documento.IntValor - documento.IntDDescuento;
			//	documento.IntIva += decimal.Round(detalle.IntValorIva, decimales_totales, MidpointRounding.AwayFromZero);
			//	documento.IntVrImpuesto1 += decimal.Round(detalle.IntVrImpuesto1, decimales_totales, MidpointRounding.AwayFromZero);
			//	documento.IntTotal = documento.IntSubtotal + documento.IntIva + documento.IntVrImpuesto1;
			//	documento.IntTotal = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);
			//	if (documento.IntSubtotal > detalle.TblProductos.TblRetencionFte.IntBase)
			//		documento.IntRetFte += decimal.Round(detalle.IntReteFte, decimales_totales, MidpointRounding.AwayFromZero);
			//	else
			//		documento.IntRetFte = 0;
			//	documento.IntNeto = documento.IntTotal - documento.IntRetFte;
			//	documento.IntNeto = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);
			//}
			//else
			//{
			//	documento.IntValor -= decimal.Round(detalle.IntValorTotal, decimales_totales, MidpointRounding.AwayFromZero);
			//	documento.IntDDescuento -= decimal.Round(detalle.IntValorDescuento, decimales_totales, MidpointRounding.AwayFromZero);

			//	if (detalle.IntGratis == false)
			//		documento.IntSubtotal -= decimal.Round(detalle.IntValorTotal, decimales_totales, MidpointRounding.AwayFromZero) - detalle.IntValorDescuento;

			//	documento.IntIva -= decimal.Round(detalle.IntValorIva, decimales_totales, MidpointRounding.AwayFromZero);
			//	documento.IntVrImpuesto1 -= decimal.Round(detalle.IntVrImpuesto1, decimales_totales, MidpointRounding.AwayFromZero);
			//	documento.IntTotal = documento.IntSubtotal + documento.IntIva + documento.IntVrImpuesto1;
			//	documento.IntTotal = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);
			//	if (documento.IntSubtotal > detalle.TblProductos.TblRetencionFte.IntBase)
			//		documento.IntRetFte -= decimal.Round(detalle.IntReteFte, decimales_totales, MidpointRounding.AwayFromZero);
			//	else
			//		documento.IntRetFte = 0;
			//	documento.IntNeto = documento.IntTotal - documento.IntRetFte;
			//	documento.IntNeto = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);
			//} 
			#endregion

			this.Edit(documento);

		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblDocumentos> Consultar(string codigo_transaccion)
		{
			var datos = (from item in context.TblDocumentos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntTransaccion.Equals(codigo_transaccion)
				select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblDocumentos ConsultarPorCodigo(string codigo_transaccion, int documento)
		{
			var datos = (from item in context.TblDocumentos
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion.Equals(codigo_transaccion)
					  && item.IntDocumento == documento
				select item).FirstOrDefault();

			return datos;
		}

		public int ConsultarDocumentoConsecutivo(string codigo_transaccion)
		{

				var datos = (from item in context.TblDocumentos
							 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
								   && item.IntTransaccion.Equals(codigo_transaccion)
							 select item).OrderByDescending(x => x.IntDocumento).Take(1).FirstOrDefault();

				if (datos != null)
				{
					return datos.IntDocumento;
				}
				else
				{
					return 0;
				}

		}

		



	}
}
