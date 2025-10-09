using FworkHgi;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIDataMigraciones;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGICtrlGeneral.HGIErp_Funciones.Cl_FuncionesBDErp;
using static HGIDataMigraciones.Migracion;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_ProcesosAdmin : BaseObject<TblDetalleDocumentos>
	{
		#region Constructores 

		public Ctrl_ProcesosAdmin(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		public async Task ProcesosInventario(string codigo_Producto, TblDocumentos documento, ObjVariablesGlobales obj_variables_globales = null)
		{
			var Tarea = TareaProcesosInventario(codigo_Producto, documento, obj_variables_globales);
			await Task.WhenAny(Tarea);
		}

		/// <summary>
		/// Codigo_Producto se valida con procesobtnhgi para verificar si viene del boton guardar encaebzado documentos.
		/// </summary>
		/// <param name="codigo_Producto"></param>
		/// <param name="documento"></param>
		/// <param name="obj_variables_globales"></param>
		/// <returns></returns>
		public async Task TareaProcesosInventario(string codigo_Producto, TblDocumentos documento, ObjVariablesGlobales obj_variables_globales = null)
		{

			await Task.Factory.StartNew(() =>
			{
                Ctrl_Empresas _emp = new Ctrl_Empresas(autenticacion);
                int costeo = _emp.ConsultarKardexAut(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				if (costeo != 0)
				{
					Ctrl_Transacciones _ctrl_trx = new Ctrl_Transacciones(autenticacion);

					short tipo_mvto = _ctrl_trx.ConsultarTipo(documento.IntTransaccion);

					if (tipo_mvto == 1 || tipo_mvto == 4) //Si es una entrada o un traslado debe ejecutar el proceso de costeo, de lo contrario no ya que el costo solo cambia en la entrada.
					{

						if (costeo == 1 && codigo_Producto != "procesobtnhgi")
						{
                            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

                            if (obj_variables_globales == null)
                            {
                                obj_variables_globales = new ObjVariablesGlobales();
                                obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
                            }

                            byte origen = 0;

                            FworkHgi.Cl_Versiones.EstablecerConfiguracionRegional();

                            proceso_admin.GeneraInventarioPeriodo(documento.IntAno, documento.IntPeriodo, codigo_Producto, origen, 0, 0, documento.DatFecha, documento.IntTransaccion, documento.IntDocumento, false, 0, 0, ref obj_variables_globales);
                        }
						else if (costeo == 2 && codigo_Producto.Equals("procesobtnhgi"))
						{
                            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

                            if (obj_variables_globales == null)
                            {
                                obj_variables_globales = new ObjVariablesGlobales();
                                obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
                            }

                            byte origen = 2;

                            FworkHgi.Cl_Versiones.EstablecerConfiguracionRegional();

                            proceso_admin.GeneraInventarioPeriodo(documento.IntAno, documento.IntPeriodo, codigo_Producto, origen, 0, 0, documento.DatFecha, documento.IntTransaccion, documento.IntDocumento, false, 0, 0, ref obj_variables_globales);
                        }

					}
					else // Si es una salida ejecutamos el proceso unicamente si el costeo esta por documento y viene del boton guardar
					{

						if (codigo_Producto.Equals("procesobtnhgi") && costeo == 2)
						{
							byte origen = 0;
							origen = 2;

							HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

							if (obj_variables_globales == null)
							{
								obj_variables_globales = new ObjVariablesGlobales();
								obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
							}

							FworkHgi.Cl_Versiones.EstablecerConfiguracionRegional();

							proceso_admin.GeneraInventarioPeriodo(documento.IntAno, documento.IntPeriodo, codigo_Producto, origen, 0, 0, documento.DatFecha, documento.IntTransaccion, documento.IntDocumento, false, 0, 0, ref obj_variables_globales);
						}
					} 
				}
			});
		}

		public int ValidaCantidad(string codigo_transaccion, byte valida_maximo, byte valida_minimo, byte MintTipoTransaccion, byte MintControlExistencias, byte MBytManejaEnsamble, string PProducto, string PUnidad, string PLote, string PTalla, string PColor, string PBodega, string PCantidad, int PCantidadMinima, string PstrUbicacion, ref string Mensaje)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			int respuesta = 0;

			respuesta = proceso_admin.ValidaCantidad(codigo_transaccion, valida_maximo, valida_minimo, MintTipoTransaccion, MintControlExistencias, MBytManejaEnsamble, PProducto, PUnidad, PLote, PTalla, PColor, ref PBodega, ref PCantidad, PCantidadMinima, PstrUbicacion, ref Mensaje, ref obj_variables_globales);


			return respuesta;

		}

		/// <summary>
		/// Proceso que valida el valor unitario que se tiene en el detalle segun parametrizacion de la transaccion
		/// </summary>
		/// <param name="PProducto">Codigo del Producto</param>
		/// <param name="PBodega">Codigo de la bodega</param>
		/// <param name="PTransaccion">Codigo de la transaccion</param>
		/// <param name="PTercero">Identificacion del cliente</param>
		/// <param name="PFecha">Fecha del documento</param>
		/// <param name="Pvalor">Valor Unitario ingresado</param>
		/// <param name="Mensaje">Mensaje de Validacion</param>
		/// <returns>Respuesta: 1 - Alerta, 2 - Bloqueo</returns>
		public int ValidaVlrUnitario(string PProducto, string PBodega, string PTransaccion, string PTercero, DateTime PFecha, decimal Pvalor, ref string Mensaje)
		{

			int Respuesta = 0;
			byte resp = 0;

			TblTransacciones Transaccion = new TblTransacciones();
			Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
			Transaccion = _transaccion.Consultar(PTransaccion);

			string PLote = "0";
			string PVinvulado = "0";
			bool IvaIncluido = Transaccion.IntIvaIncluido == 1 ? true : false;

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//Respuesta = proceso_admin.ValidaVrUnitario(PProducto, PBodega, PLote, Transaccion.IntIdTransaccion, PTercero, PVinvulado, PFecha, Pvalor, (byte)Transaccion.IntValidaCosto, (byte)Transaccion.IntValidaPrecio1, (byte)Transaccion.IntListaPreciosMinimo, IvaIncluido, ref Mensaje, ref obj_variables_globales);

			Cl_FuncionesDocErp _ctrl_funcionesDocErp = new Cl_FuncionesDocErp(autenticacion);
			Respuesta = _ctrl_funcionesDocErp.ValidaVrUnitario(PProducto, PBodega, PLote, Transaccion.IntIdTransaccion, PTercero, PVinvulado, PFecha, Pvalor, (byte)Transaccion.IntValidaCosto, (byte)Transaccion.IntValidaPrecio1, (byte)Transaccion.IntListaPreciosMinimo, ref resp, ref Mensaje, IvaIncluido, true, 0, 0, 0);

			return Respuesta;
		}


		public decimal ObtenerCostoProducto(string PProducto, string PLote, string PBodega)
		{
			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//double Respuesta = HGIErp.Ctrl_Administrativo.ObtenerCostoProducto(PProducto, PLote, PBodega, ref obj_variables_globales);

			Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
			decimal Respuesta = _ctrl.GetInventarioCostoProducto(PProducto, PLote, PBodega);

			return Respuesta;
		}



		///<summary>
		///crea el detalle del documento realizando las validaciones
		///</summary>
		///<param name="PTransaccion"></param>
		///<param name="PDocumento"></param>
		///<param name="PProducto"></param>
		///<param name="PStrUnidad"></param>
		///<param name="PLote"></param>
		///<param name="PTalla"></param>
		///<param name="PColor"></param>
		///<param name="PstrDocRefD"></param>
		///<param name="PstrTercero1"></param>
		///<param name="PintCantidad"></param>
		///<param name="PintCantidadInv"></param>
		///<param name="PintPrecio1"></param>
		///<param name="PstrSerie"></param>
		///<param name="PstrSerie1"></param>
		///<param name="PstrSerie2"></param>
		///<param name="PstrSerie3"></param>
		///<param name="PintFactor"></param>
		///<param name="PDatFecha1"></param>
		///<param name="PDatFecha2"></param>
		///<param name="PstrBodega"></param>
		///<param name="PDescuentoTercero"></param>
		///<param name="PDescuentoU"></param>
		///<param name="PPorDescuento"></param>
		///<param name="PStrDependencia"></param>
		///<param name="PVendedor"></param>
		///<param name="PSucursal"></param>
		///<param name="PCCosto"></param>
		///<param name="PSubCCosto"></param>
		///<param name="PTipo"></param>
		///<param name="PintValorCosto"></param>
		///<param name="PDescripcion1"></param>
		///<param name="PActualizaPrecio0"></param>
		///<param name="PMensaje"></param>
		///<param name="PmensajeRet"></param>
		///<param name="PPedido">Indica si el detale que se esta insertando es desde el pedido</param>
		///<returns></returns>
		public bool InsertarPedidoDetalle(string PTransaccion, long PDocumento, string PProducto, string PStrUnidad, string PLote, string PTalla, string PColor, string PstrDocRefD, string PstrTercero1, double PintCantidad, double PintCantidadInv, double PintPrecio1, string PstrSerie, string PstrSerie1, string PstrSerie2, string PstrSerie3, double PintFactor, DateTime PDatFecha1, DateTime PDatFecha2, string PstrBodega, bool PDescuentoTercero, double PDescuentoU, double PPorDescuento, string PStrDependencia, string PVendedor, string PSucursal, string PCCosto, string PSubCCosto, byte PTipo, double PintValorCosto, string PDescripcion1, bool PActualizaPrecio0, byte PMensaje, ref string PmensajeRet, bool PPedido = false, bool PGratis = false, double PValorBaseImpuesto = 0, double IntValRteFuente = 0, double StrUbicacion = 0, string IdSeguridadDet = "")
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			HGIFe.Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, PProducto, PStrUnidad, PLote, PTalla, PColor, PstrDocRefD, PstrTercero1, PintCantidad, PintCantidadInv, PintPrecio1, PstrSerie, PstrSerie1, PstrSerie2, PstrSerie3, PintFactor, PDatFecha1, PDatFecha2, PstrBodega, PDescuentoTercero, PDescuentoU, PPorDescuento, PStrDependencia, PVendedor, PSucursal, PCCosto, PSubCCosto, PTipo, PintValorCosto, PDescripcion1, PActualizaPrecio0, PMensaje, ref PmensajeRet, PPedido, PGratis, PValorBaseImpuesto, IntValRteFuente, StrUbicacion.ToString(), false, 1, null, false, ref obj_variables_globales, IdSeguridadDet);

			return true;
		}


		public bool CreaDetalleDocumentos(string PTransaccion, long PDocumento, string PProducto, string PStrUnidad, string PLote, string PTalla, string PColor, string PstrDocRefD, string PstrTercero1, double PintCantidad, double PintCantidadInv, double PintPrecio1, string PstrSerie, string PstrSerie1, string PstrSerie2, string PstrSerie3, double PintFactor, DateTime PDatFecha1, DateTime PDatFecha2, string PstrBodega, bool PDescuentoTercero, double PDescuentoU, double PPorDescuento, string PStrDependencia, string PVendedor, string PSucursal, string PCCosto, string PSubCCosto, byte PTipo, double PintValorCosto, string PDescripcion1, bool PActualizaPrecio0, byte PMensaje, ref string PmensajeRet, bool PPedido = false, bool PGratis = false, double PValorBaseImpuesto = 0, double IntValRteFuente = 0, double StrUbicacion = 0, string IdSeguridadDet = "")
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			HGIFe.Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, PProducto, PStrUnidad, PLote, PTalla, PColor, PstrDocRefD, PstrTercero1, PintCantidad, PintCantidadInv, PintPrecio1, PstrSerie, PstrSerie1, PstrSerie2, PstrSerie3, PintFactor, PDatFecha1, PDatFecha2, PstrBodega, PDescuentoTercero, PDescuentoU, PPorDescuento, PStrDependencia, PVendedor, PSucursal, PCCosto, PSubCCosto, PTipo, PintValorCosto, PDescripcion1, PActualizaPrecio0, PMensaje, ref PmensajeRet, PPedido, PGratis, PValorBaseImpuesto, IntValRteFuente, StrUbicacion.ToString(), false, 1, null, false, ref obj_variables_globales, IdSeguridadDet);

			return true;
		}

		/// <summary>
		/// Cargar el detalle de un pedido usando la libreria del ERP
		/// </summary>
		/// <param name="TransaccionPedido"></param>
		/// <param name="Pedido"></param>
		/// <param name="KeyCode"></param>
		/// <param name="Transaccion_TipoPedido"></param>
		/// <param name="Transaccion"></param>
		/// <param name="Documento"></param>
		/// <param name="Tercero"></param>
		/// <param name="TransaccionFacturaE"></param>
		/// <param name="Bodega"></param>
		/// <returns></returns>
		public bool CargarPedido_Compartido(string TransaccionPedido, int Pedido, string KeyCode, short Transaccion_TipoPedido, string Transaccion, string Documento, string Tercero, bool TransaccionFacturaE, string Bodega)
		{
			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			HGIErp.Ctrl_Administrativo.Pedido_Compartido_KeyDown(false, TransaccionPedido, Pedido.ToString(), KeyCode, Transaccion_TipoPedido, Transaccion, Documento, Tercero, TransaccionFacturaE, Bodega, ref obj_variables_globales);

			return true;
		}


		/// <summary>
		/// Cargar el encabezado y detalle del pedido usando la libreria del ERP
		/// </summary>
		/// <param name="TransaccionPedido"></param>
		/// <param name="Pedido"></param>
		/// <param name="KeyCode"></param>
		/// <param name="Transaccion_TipoPedido"></param>
		/// <param name="Transaccion"></param>
		/// <param name="Documento"></param>
		/// <param name="Tercero"></param>
		/// <param name="TransaccionFacturaE"></param>
		/// <param name="Bodega"></param>
		/// <returns></returns>
		public string CargarPedido_Encabezado(string TransaccionPedido, int Pedido, string KeyCode, short Transaccion_TipoPedido, string Transaccion, ref string Documento, string Tercero, bool TransaccionFacturaE, string Bodega, ref string Mensaje)
		{
			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			int App_Codigo = (autenticacion.App_Codigo == 28 ? 23 : autenticacion.App_Codigo);

			obj_variables_globales = proceso_admin.EstablecerConexion(App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//obj_variables_globales.PuertoBalanza.Puerto = ""; 
			string documento_nuevo = HGIErp.Ctrl_Administrativo.Pedido_Compartido(false, TransaccionPedido, Pedido.ToString(), KeyCode, Transaccion_TipoPedido, Transaccion, ref Documento, Tercero, TransaccionFacturaE, Bodega, ref Mensaje, ref obj_variables_globales);


			if (!string.IsNullOrEmpty(obj_variables_globales.MensajeHappgi))
			{
				Mensaje += obj_variables_globales.MensajeHappgi;
			}


			return documento_nuevo;
		}


		public bool CargarDocumentoF8(string Transaccion, string Documento_nuevo, string transaccion_cargar, long Documento_cargar, ref string Mensaje, ObjVariablesGlobales obj_variables_globales = null)
		{
			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

			if (obj_variables_globales == null)
			{
				obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
			}

			Mensaje = HGIErp.Ctrl_Administrativo.Cargar_DocumentoF8(Transaccion, Documento_nuevo, transaccion_cargar, Documento_cargar, ref obj_variables_globales);

			if (string.IsNullOrEmpty(Mensaje))
			{
				return true;
			}
			else
			{
				return false;
			}
		}

		/// <summary>
		/// Proceso para grabar el encabzado del documento de pago por medio del proceso de ERP
		/// </summary>
		/// <param name="doc_pago">TblDocPagos del pago a insertar</param>
		/// <param name="transaccion_pago">TblTransacciones del pago a insertar</param>
		/// <returns></returns>
		public bool GuardarPago(TblDocPagos doc_pago, ObjVariablesGlobales obj_variables_globales = null)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

			if (obj_variables_globales == null)
			{
				obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
			}

			//Proceso de Convertir
			doc_pago.StrVendedor = (string.IsNullOrEmpty(doc_pago.StrVendedor)) ? "0" : doc_pago.StrVendedor;
			doc_pago.StrParametroDoc = (string.IsNullOrEmpty(doc_pago.StrParametroDoc)) ? "0" : doc_pago.StrParametroDoc;

			var json_doc = JsonConvert.SerializeObject(doc_pago);

			HGIErp.Ctrl_Administrativo.CrearDocPagos(json_doc, ref obj_variables_globales);

			return true;
		}

		/// <summary>
		/// Proceso que obtiene la Cartera del Tercero a quien se le va hacer un Pago
		/// </summary>
		/// <param name="transaccion_pago">TblTransacciones del pago</param>
		/// <param name="Tercero">Identificacion del tercero</param>
		/// <returns></returns>
		public List<ResumenCartera> ObtenerCarteraPago(ModeloAutenticacion autenticacion, TblTransacciones transaccion_pago, string Tercero, byte POrigen)
		{

			ObjAutenticacion auth = new ObjAutenticacion();
			auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
			auth.bd_servidor = autenticacion.BD_Servidor;
			auth.bd_nombre = autenticacion.BD_Nombre;
			auth.bd_usuario = autenticacion.BD_Usuario;
			auth.bd_clave = autenticacion.BD_Clave;
			auth.app_codigo = autenticacion.App_Codigo;
			auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
			auth.app_usuario = autenticacion.App_Usuario;
			auth.modo_control_serial = 0;

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//datos_json = HGIErp.Ctrl_Administrativo.ObtenerCartera(Tercero, "0", transaccion_pago.IntIdTransaccion, (byte)transaccion_pago.IntTipoPago, ref obj_variables_globales);


			Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);

			GestionVistas.QryCarteraEdad(auth, DateTime.Now);
			List<ResumenCartera> StrSql = _ctrl.GetCartera(Tercero, "0", transaccion_pago.IntIdTransaccion, (byte)transaccion_pago.IntTipoPago, POrigen);

			return StrSql;
		}

		/// <summary>
		/// Proceso de nota credito que afecta la cartera
		/// </summary>
		/// <param name="Documento">TblDocumentos de la nota credito generada</param>
		/// <returns></returns>
		public async Task ProcesoReversaCartera(TblDocumentos Documento, bool elimina_documento)
		{
			var Tarea = TareaProcesoReversaCartera(Documento, elimina_documento);
			await Task.WhenAny(Tarea);
		}

		public async Task TareaProcesoReversaCartera(TblDocumentos Documento, bool elimina_documento)
		{

			await Task.Factory.StartNew(() =>
			{
				TblTransacciones Transaccion = new TblTransacciones();
				Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
				Transaccion = _transaccion.Consultar(Documento.IntTransaccion);

				if (Transaccion.IntRevCartera == 1 && Documento.IntCartera == 1)
				{
					//Se consulta de nuevo para que no traiga relaciones de otras tablas y se permita la serializacion
					TblDocumentos doc = new TblDocumentos();
					Ctrl_Documentos _doc = new Ctrl_Documentos(autenticacion);
					doc = _doc.ConsultarPorCodigoEcommerce(Documento.IntTransaccion, Documento.IntDocumento, false);

					var json_doc = JsonConvert.SerializeObject(doc);

					HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
					ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
					obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

					HGIErp.Ctrl_Administrativo.ReversaCartera(json_doc, elimina_documento, ref obj_variables_globales);
				}
			});
		}


		public async Task ProcesosPedidos(int anyo, int mes)
		{
			var Tarea = TareaProcesosPedidos(anyo, mes);
			await Task.WhenAny(Tarea);
		}

		public async Task TareaProcesosPedidos(int anyo, int mes)
		{

			await Task.Factory.StartNew(() =>
			{
				//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
				//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//proceso_admin.GeneraSaldoPedidos(anyo, mes, ref obj_variables_globales);

				Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
				_ctrl.GeneraSaldosPedido("0", anyo, mes, 0, 0, true);

			});
		}

		public async Task ProcesosCartera(int anyo, int mes)
		{
			var Tarea = TareaProcesosCartera(anyo, mes);
			await Task.WhenAny(Tarea);
		}

		public async Task TareaProcesosCartera(int anyo, int mes)
		{

			await Task.Factory.StartNew(() =>
			{
				HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				proceso_admin.GeneraCartera(anyo, mes, ref obj_variables_globales);
			});
		}

		public double ObtenerListaPrecioP(string PProducto, string tercero, string PBodega, string vinculado)
		{
			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//double Respuesta = proceso_admin.ObtenerListaPrecioProducto(PBodega, tercero, PProducto, vinculado, ref obj_variables_globales);

			Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
			decimal res = _ctrl.GetListaPrecioProducto(PBodega, tercero, PProducto, vinculado);
			double Respuesta = Convert.ToDouble(res);

			return Respuesta;
		}


		public bool InsertarAjusteDetalle(string PTransaccion, long PDocumento, string PstrBodega, int PIntTipoTransaccion)
		{

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//bool respuesta = proceso_admin.CreaDetalleDocumentoAjuste(PTransaccion, PDocumento, PstrBodega, PIntTipoTransaccion, ref obj_variables_globales);

			Ctrl_DocumentosDetalle _ctrl = new Ctrl_DocumentosDetalle(autenticacion);
			_ctrl.CreaDetalleDocumentosAjuste(PTransaccion, PDocumento, PstrBodega, PIntTipoTransaccion);


			return true;
		}

		public bool CrearDocumentoAuxiliar(string PTransaccion, long PDocumento, int PIntAnyoCartera, int PIntPeriodoCartera, bool IntVrUnitarioProduccion, ObjVariablesGlobales obj_variables_globales = null)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

			if (obj_variables_globales == null)
			{
				obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
			}

			bool respuesta = proceso_admin.CrearDocumentoAuxiliar(PTransaccion, PDocumento, PIntAnyoCartera, PIntPeriodoCartera, IntVrUnitarioProduccion, ref obj_variables_globales);

			return respuesta;
		}

		public long ValidaDocumentoReferencia(string Transaccion, long Documento, string Tercero, string DocumentoRef)
		{

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//long respuesta = proceso_admin.ValidaDocumentoReferencia(Transaccion, Tercero, Documento, DocumentoRef, ref obj_variables_globales);

			Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
			long respuesta = _ctrl.ValidaDocumentoReferencia(Transaccion, Tercero, Documento, DocumentoRef);

			return respuesta;
		}

		public bool CrearPagoxFormaPago(TblDocumentos documento, TblTransacciones transaccion, int ManejaTipoCartera, short grupo_Fpago, int operacion, TblDocumentosPago obj_pagos, TblDocumentosPago objetoBD)
		{

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//HGIErp.Ctrl_Administrativo.CrearPagoxFormaPago(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.DatFecha, documento.StrDVendedor, ref obj_variables_globales);

			Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
			_ctrl.GrabaPagoxFormaPago(documento,documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.DatFecha, documento.StrDVendedor, documento.IntCaja, transaccion, documento.IntTranAux, documento.IntDocRef, ManejaTipoCartera,grupo_Fpago, documento.StrTerceroAux, operacion, obj_pagos, objetoBD);

			return true;
		}

		public object LoteProximoVencer(string Producto, string Bodega, int TipoConsulta)
		{

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//object lote = FworkHgi.Cl_FuncionesBD.LoteProximoVencer(Producto, Bodega, TipoConsulta, ref obj_variables_globales);

			Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
			object lote = _ctrl.LoteProximoVencer(Producto, Bodega, TipoConsulta);

			return lote;
		}


		public string GetDirectoresProyecto(string PTercero, string PReferencia, int PCantidad)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			string resultado = FworkHgi.Cl_FuncionesBD.GetDirectoresProyecto(PTercero, PReferencia, PCantidad, ref obj_variables_globales);

			return resultado;
		}


		public bool TerceroReferenciaValida(string PStrCodTercero, string PstrReferencia, DateTime PdatFecha)
		{
			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			FworkHgi.Cl_Versiones.EstablecerConfiguracionRegional();

			bool resultado = FworkHgi.Cl_FuncionesBD.TerceroReferenciaValida(PStrCodTercero, PstrReferencia, PdatFecha, ref obj_variables_globales);

			return resultado;
		}
	}
}
