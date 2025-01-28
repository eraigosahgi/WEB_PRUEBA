using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGIData.Modelo;
using HGICtrlUtilidades;
using FworkHgi;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DocumentosDetalleGastos : BaseObject<TblDetalleDocumentosGastos>
	{
		#region Constructores 

		public Ctrl_DocumentosDetalleGastos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentosGastos Insertar(TblDetalleDocumentosGastos objeto)
		{
			TblDetalleDocumentosGastos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");
				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
				TblDocumentos documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

				if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 0, 2) == true)
				{
					objeto = Convertir(objeto);					
					objeto.IdSeguridad = Guid.NewGuid();
					objeto_retorno = this.Add(objeto);
										
					try
					{
                        //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                        //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                        //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                        //FworkHgi.Cl_FuncionesBD.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", documento.IntTotalesManual, documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2,null, ref obj_variables_globales);

                        decimal valor1 = 0;
						decimal valor2 = 0;

                        Ctrl_Documentos _ctrl_doc = new Ctrl_Documentos(autenticacion);
                        _ctrl_doc.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", Convert.ToByte(documento.IntTotalesManual), documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null);

                    }
                    catch (Exception)
					{

					}
				}

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				/*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/
				mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}

		public TblDetalleDocumentosGastos Convertir(TblDetalleDocumentosGastos detalle)
		{

			TblDetalleDocumentosGastos objeto = new TblDetalleDocumentosGastos();

			try
			{
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto = detalle;


				Ctrl_Documentos _doc = new Ctrl_Documentos(autenticacion);
				TblDocumentos documento = _doc.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				objeto.IntRegistro = ConsultarRegistroConsecutivo(detalle.IntTransaccion, detalle.IntDocumento);
				objeto.StrCuentaNIIF = (string.IsNullOrEmpty(detalle.StrCuentaNIIF) ? "0" : detalle.StrCuentaNIIF);
				objeto.StrCuentaPCGA = (string.IsNullOrEmpty(detalle.StrCuentaPCGA) ? "0" : detalle.StrCuentaPCGA);
				objeto.StrSucursal = (string.IsNullOrEmpty(detalle.StrSucursal) ? "0" : detalle.StrSucursal);
				objeto.StrCcosto = (string.IsNullOrEmpty(detalle.StrCcosto) ? "0" : detalle.StrCcosto);
				objeto.StrSubCcosto = (string.IsNullOrEmpty(detalle.StrSubCcosto) ? "0" : detalle.StrSubCcosto);
				objeto.StrTercero = (string.IsNullOrEmpty(detalle.StrTercero) ? "0" : detalle.StrTercero);
				objeto.StrTercero2 = (string.IsNullOrEmpty(detalle.StrTercero2) ? "0" : detalle.StrTercero2);

				objeto.StrActivo = (string.IsNullOrEmpty(detalle.StrActivo) ? "0" : detalle.StrActivo);
				objeto.StrReferencia = (string.IsNullOrEmpty(detalle.StrReferencia) ? "0" : detalle.StrReferencia);
				objeto.IntTRet = (string.IsNullOrEmpty(detalle.IntTRet) ? "0" : detalle.IntTRet);
				objeto.IntTIva = (string.IsNullOrEmpty(detalle.IntTIva) ? "0" : detalle.IntTIva);
				objeto.IntTRIva = (string.IsNullOrEmpty(detalle.IntTRIva) ? "0" : detalle.IntTRIva);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentosGastos Actualizar(TblDetalleDocumentosGastos objeto)
		{

			TblDetalleDocumentosGastos objeto_bd = new TblDetalleDocumentosGastos();

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");


				Eliminar(objeto_bd);

				Ctrl_Transacciones ctrl = new Ctrl_Transacciones(autenticacion);
				TblTransacciones transaccion = ctrl.Consultar(objeto_bd.IntTransaccion);

				objeto_bd = Convertir(objeto);

				//objeto_bd = CalcularValores(objeto_bd);

				objeto_bd = this.Add(objeto_bd);


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_bd;
		}


		/// <summary>
		/// Actualiza el detalle y los totales del documento
		/// </summary>
		/// <param name="objeto">Objeto Tbl del detalle que tiene modificacion</param>
		/// <returns>Objeto Tbl del documento con totales Actualizados</returns>
		public TblDocumentos ActualizarDocumentoDet(TblDetalleDocumentosGastos objeto)
		{

			TblDocumentos documento = new TblDocumentos();
			try
			{

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
				documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

				if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 1, 2) == true)
				{
					TblDetalleDocumentosGastos detalle = new TblDetalleDocumentosGastos();
					detalle = Actualizar(objeto);

					////Proceso que hace ERP
					try
					{
                        //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                        //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                        //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                        //FworkHgi.Cl_FuncionesBD.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", documento.IntTotalesManual, documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null, ref obj_variables_globales);

                        decimal valor1 = 0;
						decimal valor2 = 0;

                        Ctrl_Documentos _ctrl_doc = new Ctrl_Documentos(autenticacion);
                        _ctrl_doc.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", Convert.ToByte(documento.IntTotalesManual), documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null);



                    }
                    catch (Exception)
					{

					}

					////Proceso Inventario
					//Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
					//Task envio = proceso_admin.ProcesosInventario(objeto.StrProducto, documento);

				}

			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				//if (objeto != null)
				//	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				/*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

				mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return documento;

		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentosGastos Eliminar(TblDetalleDocumentosGastos objeto)
		{
			TblDetalleDocumentosGastos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				//if (objeto != null)
				//	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}

				mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}



		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblDetalleDocumentosGastos> Consultar(string codigo_transaccion, int codigo_documento)
		{
			var datos = (from item in context.TblDetalleDocumentosGastos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntTransaccion.Equals(codigo_transaccion)
							   && item.IntDocumento == codigo_documento
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Retorna lista de productos de un mismo documento
		/// </summary>
		/// <param name="codigo_transaccion">Transacción</param>
		/// <param name="codigo_documento">Documnento</param>
		/// <param name="codigo_producto">Producto</param>
		/// <returns>Lista de Detalles</returns>
		public List<TblDetalleDocumentosGastos> ConsultarporProducto(string codigo_transaccion, int codigo_documento, int registro)
		{
			var datos = (from item in context.TblDetalleDocumentosGastos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntTransaccion.Equals(codigo_transaccion)
							   && item.IntDocumento == codigo_documento
							   && item.IntRegistro == registro
						 select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblDetalleDocumentosGastos ConsultarPorCodigo(Guid id_seguridad)
		{
			var datos = (from item in context.TblDetalleDocumentosGastos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene el Registro que corresponde al registro que se desea insertar
		/// </summary>
		/// <param name="codigo_transaccion"></param>
		/// <param name="codigo_documento"></param>
		/// <returns></returns>
		public int ConsultarRegistroConsecutivo(string codigo_transaccion, int codigo_documento)
		{
			try
			{
				var registro = (from item in context.TblDetalleDocumentosGastos
								where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
									  && item.IntTransaccion.Equals(codigo_transaccion)
									  && item.IntDocumento == codigo_documento
								select item.IntRegistro).Max();

				return registro + 1;
			}
			catch (Exception)
			{
				return 1;
			}
		}



		public TblDetalleDocumentosGastos CalcularValores(TblDetalleDocumentosGastos detalle)
		{
			TblDetalleDocumentosGastos objeto = new TblDetalleDocumentosGastos();

			try
			{

				//objeto = detalle;
				//TblProductos producto = new TblProductos();

				////producto = (from item in context.TblProductos where item.StrIdProducto.Equals(objeto.StrProducto) select item).FirstOrDefault();
				////decimal iva = producto.TblIvas.intValor;
				//Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
				//producto = _producto.Consultar(objeto.StrProducto);

				//TblTransacciones transaccion = new TblTransacciones();
				////transaccion = (from item in context.TblTransacciones where item.IntIdTransaccion.Equals(objeto.IntTransaccion) && item.IntEmpresa.Equals(objeto.IntEmpresa) select item).FirstOrDefault();
				//Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
				//transaccion = _transaccion.Consultar(objeto.IntTransaccion);

				//Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
				//TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				////Tercero encabezado
				////TblTerceros tercero = new TblTerceros();
				////Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);
				////tercero = _tercero.Consultar(detalle.TblDocumentos.StrTercero);

				//int decimales_detalle = transaccion.IntDecimalesDet;

				//if (!transaccion.IntTipoDocumentoElectronico.Equals(6))
				//{
				//	decimal iva_calculado = 0;


				//	#region Calculo de Cantidad(Factor - Unidades)
				//	//decimal cantidad_calculada = 0;
				//	//Validar el calculo de la Cantidad
				//	//if (transaccion.IntManFactor == 0)
				//	//{

				//	//} 
				//	#endregion


				//	#region Calculo Total
				//	//Valida como se calcula el total del detalle
				//	if (transaccion.IntIvaIncluido == 0)
				//	{
				//		objeto.IntValorTotal = decimal.Round((objeto.IntCantidad * objeto.IntValorUnitario), decimales_detalle, MidpointRounding.AwayFromZero);
				//	}
				//	else
				//	{
				//		decimal resta_procentaje = 0;
				//		decimal resta_valor = 0;
				//		decimal val_unit_siniva = 0;
				//		if (producto.TblIvas.intValor.Value > 0)
				//		{
				//			resta_procentaje += producto.TblIvas.intValor.Value;
				//		}

				//		if (producto.TblImpuesto1.intValor.Value > 0 && transaccion.IntManImpuesto1 == 1)
				//		{
				//			resta_procentaje += producto.TblImpuesto1.intValor.Value;
				//		}
				//		else if (producto.IntImpConsumo > 0 && transaccion.IntManImpuesto1 == 1)
				//		{
				//			resta_valor = producto.IntImpConsumo * objeto.IntCantidad;
				//		}
				//		objeto.IntValorTotal = ((objeto.IntCantidad * objeto.IntValorUnitario) - resta_valor) / (1 + resta_procentaje);
				//		val_unit_siniva = objeto.IntValorTotal / objeto.IntCantidad;
				//		val_unit_siniva = decimal.Round(val_unit_siniva, decimales_detalle, MidpointRounding.AwayFromZero);
				//		objeto.IntValorTotal = val_unit_siniva * objeto.IntCantidad;
				//		objeto.IntValorTotal = decimal.Round(objeto.IntValorTotal, decimales_detalle, MidpointRounding.AwayFromZero);
				//	}
				//	#endregion

				//	#region Calculo del Procentaje y valor del Descuento
				//	objeto.IntPorDescuento = (objeto.IntPorDescuento == 0) && (objeto.IntValorDescuento > 0) ? decimal.Round((objeto.IntValorDescuento / objeto.IntValorTotal), 8, MidpointRounding.AwayFromZero) : objeto.IntPorDescuento;
				//	objeto.IntValorDescuento = (objeto.IntPorDescuento > 0) && (objeto.IntValorDescuento == 0) ? decimal.Round((objeto.IntValorTotal * (objeto.IntPorDescuento)), decimales_detalle, MidpointRounding.AwayFromZero) : objeto.IntValorDescuento;

				//	#endregion

				//	//Validacion Calculo de IVA para happgi solo aplica 0 - 1
				//	switch (transaccion.IntIva)
				//	{
				//		//No Aplica IVA
				//		case 0:
				//			objeto.IntValorIva = decimal.Round(0, decimales_detalle, MidpointRounding.AwayFromZero);
				//			break;
				//		//Iva es calculado del detalle
				//		case 1:
				//			iva_calculado = CalculaIva(transaccion, producto, objeto, documento.TblTerceros);
				//			objeto.IntValorIva = decimal.Round(iva_calculado, decimales_detalle, MidpointRounding.AwayFromZero);
				//			break;
				//		//IVA es Calculado del Subtotal tomando la tarifa general
				//		case 2:
				//			objeto.IntValorIva = decimal.Round(0, decimales_detalle, MidpointRounding.AwayFromZero);
				//			break;
				//		//IVA es Calculado del Valor1 tomando la tarifa general
				//		case 3:
				//			objeto.IntValorIva = decimal.Round(0, decimales_detalle, MidpointRounding.AwayFromZero);
				//			break;

				//	}


				//	//este calculo tiene su proceso
				//	//objeto.IntValorTotal = decimal.Round((objeto.IntCantidad * objeto.IntValorUnitario), decimales_detalle, MidpointRounding.AwayFromZero);

				//	#region Calcula Impuesto al consumo
				//	if (transaccion.IntManImpuesto1 == 1)
				//	{
				//		if (producto.TblImpuesto1.intValor.Value > 0)
				//			objeto.IntVrImpuesto1 = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblImpuesto1.intValor.Value), decimales_detalle, MidpointRounding.AwayFromZero);
				//		else if (producto.IntImpConsumo > 0)
				//			objeto.IntVrImpuesto1 = decimal.Round((objeto.IntCantidad * producto.IntImpConsumo), decimales_detalle, MidpointRounding.AwayFromZero);
				//	}
				//	#endregion

				//	objeto.IntVlrBaseImpto = decimal.Round((objeto.IntValorTotal - objeto.IntValorDescuento), decimales_detalle, MidpointRounding.AwayFromZero);

				//	if (objeto.IntGratis == true)
				//		objeto.IntValorTotal = 0;

				//	//Se valida que selecciono bien cubierto el documento tenga la fecha igual al dia de esta normatividad
				//	if (objeto.IntBienCubierto == 1)
				//	{
				//		Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
				//		bool dias_siniva = _calendario.ConsultarDiasSinIvas(documento.DatFecha);
				//		if (dias_siniva == true)
				//		{
				//			objeto.IntValorIva = 0;
				//		}
				//		else
				//		{
				//			objeto.IntBienCubierto = 0;
				//		}
				//	}
				//}

				//#region Asignacion segun el manejo de unidad(Presentacion)
				//objeto.StrUnidad = producto.StrUnidad;
				//#endregion

				//#region Calcula ReteFte

				//decimal rete_fte_det_calc = 0;
				//if (producto.TblRetencionFte.IntPorcentaje > 0 || producto.TblRetencionFte.IntPorcentajePn > 0)
				//{
				//	if (documento.TblTerceros.IntResp05 == 1)
				//	{
				//		rete_fte_det_calc = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblRetencionFte.IntPorcentaje), decimales_detalle, MidpointRounding.AwayFromZero);
				//	}
				//	else
				//	{
				//		rete_fte_det_calc = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblRetencionFte.IntPorcentajePn), decimales_detalle, MidpointRounding.AwayFromZero);
				//	}
				//}
				//objeto.IntReteFte = decimal.Round(rete_fte_det_calc, decimales_detalle, MidpointRounding.AwayFromZero);

				//#endregion


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto;

		}

		/// <summary>
		/// Proceso para calcular IVA del detalle
		/// </summary>
		/// <param name="transaccion"></param>
		/// <param name="producto"></param>
		/// <param name="detalle"></param>
		/// <param name="tercero"></param>
		/// <returns></returns>
		public decimal CalculaIva(TblTransacciones transaccion, TblProductos producto, TblDetalleDocumentosGastos detalle, TblTerceros tercero)
		{
			decimal iva = 0;

			//if (transaccion.IntFactura == 0)
			//{
			//	if (producto.TblIvas.intValor > 0)
			//	{
			//		Ctrl_RetRegimen _perfil = new Ctrl_RetRegimen(autenticacion);
			//		TblRetRegimen perfil_trib_iva = _perfil.ObtenerImptosTransacion(transaccion, tercero);

			//		if (perfil_trib_iva != null)
			//		{
			//			if (perfil_trib_iva.IntIva == true)
			//			{
			//				iva = ((detalle.IntValorTotal - detalle.IntValorDescuento) * producto.TblIvas.intValor.Value);
			//			}
			//		}
			//	}
			//}
			//else
			//{
			//	if (producto.TblIvas.intValor > 0)
			//		iva = ((detalle.IntValorTotal - detalle.IntValorDescuento) * producto.TblIvas.intValor.Value);
			//}



			return iva;
		}



		public int ValidarCantidad(TblTransacciones transaccion, TblProductos producto, string cantidad_doc, string lote, string talla, string color, string bodega, string ubicacion, ref string Mensaje)
		{

			//Si se quiere hacer con logica directa en happgi
			//Sp_SaldosProductos_Result respuesta = new Sp_SaldosProductos_Result();

			int cantidad = 0;

			//Proceso Inventario
			Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
			cantidad = proceso_admin.ValidaCantidad(transaccion.IntIdTransaccion, (byte)transaccion.IntMensajeMAx, (byte)transaccion.IntMensajeMin, (byte)transaccion.IntTipoTransaccion, (byte)transaccion.IntControlExistencias, (byte)transaccion.IntManEnsamble, producto.StrIdProducto, producto.StrUnidad, lote, talla, color, bodega, cantidad_doc, Convert.ToInt32(transaccion.IntCantidadMinima), ubicacion, ref Mensaje);

			return cantidad;

		}


		//Se comenta por si se cambia la forma de Calcular el detalle y los totales del documento
		/*
		public TblDetalleDocumentosGastos CalcularDetalleAct(TblDetalleDocumentosGastos detalle)
		{

			TblDetalleDocumentosGastos objeto = new TblDetalleDocumentosGastos();

			try
			{
				
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = detalle;


				TblDetalleDocumentosGastos objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntCantidad = objeto.IntCantidad.Equals(objeto_bd.IntCantidad) ? objeto_bd.IntCantidad : objeto_bd.IntCantidad + (objeto.IntCantidad * -1);
				objeto.IntValorUnitario = objeto.IntValorUnitario.Equals(objeto_bd.IntValorUnitario) ? objeto_bd.IntValorUnitario : (objeto_bd.IntValorUnitario - objeto.IntValorUnitario) * -1;
				objeto.IntPorDescuento = objeto.IntPorDescuento.Equals(objeto_bd.IntPorDescuento) ? objeto_bd.IntPorDescuento : (objeto_bd.IntPorDescuento - objeto.IntPorDescuento) * -1;
				
				decimal val_descuento = (objeto.IntCantidad * (objeto_bd.IntValorUnitario + objeto.IntValorUnitario)) * objeto.IntPorDescuento;
				objeto.IntValorDescuento = objeto.IntValorDescuento.Equals(val_descuento) ? objeto_bd.IntValorDescuento : (objeto_bd.IntValorDescuento - val_descuento) * -1;

				

				objeto = Convertir(objeto);
				objeto = CalcularValores(objeto);


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;

		}*/


	}
}
