using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocumentosDetalleApiController : ApiController
    {
        // Obtener código permiso
        private string CodigoOpcion = CodigosPermisos.Documentos;

        /// <summary>
        /// Método para actualizr el permiso según aplicativo
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosDocumentos; // POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Documentos; // Administrativo
                    break;
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosDetalle/InsertarPedidoDetalle")]
        public HttpResponseMessage InsertarPedidoDetalle(TblDetalleDocumentos TblDocumentosDetalle)
        {

            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = null;
                try
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                }
                catch (Exception)
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
                }

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

                //Guardamos registro
                TblDocumentosDetalle.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                //TblDetalleDocumentos detalle = _detalle.Insertar(TblDocumentosDetalle);
                _detalle.Insertar(TblDocumentosDetalle, false, false);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                TblDocumentos documento = _documento.ConsultarPorCodigo(TblDocumentosDetalle.IntTransaccion, TblDocumentosDetalle.IntDocumento);

                //Proceso que hace ERP
                _documento.TotalesDocumento(ref documento);

                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

                var resultado = DocumentosApiController.Convertir(documento, "", auth, habilitar_documento);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosDetalle/Insertar")]
        public HttpResponseMessage Insertar(TblDetalleDocumentos TblDocumentosDetalle, bool obtiene_detalle = true, bool totalizar_documento = true)
        {

            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = null;
                string mensaje = "";
                try
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                }
                catch (Exception)
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
                }

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

                //Guardamos registro
                TblDocumentosDetalle.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                try
                {
                    _detalle.Insertar(TblDocumentosDetalle, obtiene_detalle, false);
                }
                catch (Exception e)
                {
                    if (e.Message != null)
                    {
                        if (e.Message.Contains("Saldo inexistente en componentes del ensamble"))
                        {
                            mensaje = e.Message;
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                        }
                    }
                }

                //_detalle.ConsultarPorCodigo();

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                TblDocumentos documento = _documento.ConsultarPorCodigo(TblDocumentosDetalle.IntTransaccion, TblDocumentosDetalle.IntDocumento);
                
                //Si esta variable viene en true, entonces totaliza el documento, esto se usa para poder agilizar el proceso desde el POS                
                if (totalizar_documento) 
                {
                    _documento.TotalesDocumento(ref documento);
                }
                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

                var resultado = DocumentosApiController.Convertir(documento, mensaje, auth, habilitar_documento);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosDetalle/Actualizar")]
        public HttpResponseMessage Actualizar(TblDetalleDocumentos TblDocumentosDetalle)

        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = null;
                try
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
                }
                catch (Exception)
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                }

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

                //Guardamos registro
                TblDocumentosDetalle.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;


                _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);
                TblDocumentos documento = _detalle.ActualizarDocumentoDet(TblDocumentosDetalle);

                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


                //Generamos respuesta de la petición
                //var resultado = new
                //{
                //	habilitar_documento,
                //	documento.IntTransaccion,
                //	documento.IntDocumento,
                //	documento.StrTercero,
                //	documento.DatFecha,
                //	documento.IntTranAux,
                //	documento.IntDocRef,
                //	documento.DatVencimiento,
                //	documento.StrPlazo,
                //	documento.StrFormaDePagoDian,
                //	documento.IntPorDescuento,
                //	documento.IntValor,
                //	documento.IntSubtotal,
                //	documento.IntDDescuento,
                //	documento.IntIva,
                //	documento.IntVrImpuesto1,
                //	documento.IntTotal,
                //	documento.IntRetFte,
                //	documento.IntRetIva,
                //	documento.IntRetCree,
                //	documento.IntRetIca,
                //	documento.IntNeto,
                //	documento.IdSeguridad,
                //	documento.StrObservaciones,
                //	documento.StrMoneda,
                //	documento.IntConceptoNotasDian,
                //	documento.StrConceptoDocAdicional,
                //	documento.DatFecha1,
                //	documento.DatFecha2,
                //	documento.DatFecha3,
                //	documento.DatFecha4,
                //	detalles = documento.TblDetalleDocumentos.Select(det => new
                //	{
                //		det.IntTransaccion,
                //		det.IntDocumento,
                //		det.StrProducto,
                //		det.TblProductos.StrDescripcion,
                //		det.IntGratis,
                //		det.IntBienCubierto,
                //		det.IntCantidad,
                //		det.IntValorUnitario,
                //		det.IntValorIva,
                //		det.IntValorTotal,
                //		IntPorDescuento = det.IntPorDescuento,
                //		det.IntValorDescuento,
                //		det.IntVrImpuesto1,
                //		det.IntValorCosto,
                //		det.IntVlrBaseImpto,
                //		det.IdSeguridad,
                //		det.IntId
                //	}).OrderBy(d => d.IntId),
                //	facturae = new
                //	{
                //		IntEstado = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntEstado : 0,
                //		descripcion_estado = (documento.TblFacturaE != null) ? (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)documento.TblFacturaE.IntEstado))) : string.Empty,
                //		StrRutaXML = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrRutaXML : string.Empty,
                //		StrRutaPDF = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrRutaPDF : string.Empty,
                //		IntProcesoFinalizado = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntProcesoFinalizado : 0,
                //		IntAceptacionAdquiriente = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntAceptacionAdquiriente : 0,
                //		StrMotivoRechazo = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrMotivoRechazo : string.Empty,
                //		StrUrlAuditoria = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrUrlAuditoria : string.Empty,
                //	},
                //	Permiso = new
                //	{
                //		auth.App_Opcion_Usuario.Ingresar,
                //		auth.App_Opcion_Usuario.Editar,
                //		auth.App_Opcion_Usuario.Eliminar,
                //		auth.App_Opcion_Usuario.Imprimir,
                //	}
                //};
                var resultado = DocumentosApiController.Convertir(documento, "", auth, habilitar_documento);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DocumentosDetalle/Eliminar")]
        public HttpResponseMessage Eliminar(Guid IdSeguridad)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = null;
                try
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
                }
                catch (Exception)
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                }

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                //Guardamos registro				
                TblDetalleDocumentos detalle = _detalle.ConsultarPorCodigo(IdSeguridad);

                TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

                if (_documento.Validaciones_documento(documento, documento.IntTransaccion, 2, 2) == true)
                {
                    _detalle.Eliminar(detalle);

                    //Proceso que hace ERP
                    _documento.TotalesDocumento(ref documento);

                    //Proceso Inventario
                    HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin proceso_admin = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);
                    Task envio = proceso_admin.ProcesosInventario(detalle.StrProducto, documento);
                }

                //Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
                //**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
                //Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
                var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


                //Generamos respuesta de la petición
                //var resultado = new
                //{
                //	habilitar_documento,
                //	documento.IntTransaccion,
                //	documento.IntDocumento,
                //	documento.StrTercero,
                //	documento.DatFecha,
                //	documento.IntTranAux,
                //	documento.IntDocRef,
                //	documento.DatVencimiento,
                //	documento.StrPlazo,
                //	documento.StrFormaDePagoDian,
                //	documento.IntPorDescuento,
                //	documento.IntValor,
                //	documento.IntSubtotal,
                //	documento.IntDDescuento,
                //	documento.IntIva,
                //	documento.IntVrImpuesto1,
                //	documento.IntTotal,
                //	documento.IntRetFte,
                //	documento.IntRetIva,
                //	documento.IntRetCree,
                //	documento.IntRetIca,
                //	documento.IntNeto,
                //	documento.IdSeguridad,
                //	documento.StrObservaciones,
                //	documento.StrMoneda,
                //	documento.IntConceptoNotasDian,
                //	documento.StrConceptoDocAdicional,
                //	documento.DatFecha1,
                //	documento.DatFecha2,
                //	documento.DatFecha3,
                //	documento.DatFecha4,
                //	detalles = documento.TblDetalleDocumentos.Select(det => new
                //	{
                //		det.IntTransaccion,
                //		det.IntDocumento,
                //		det.StrProducto,
                //		det.TblProductos.StrDescripcion,
                //		det.IntGratis,
                //		det.IntBienCubierto,
                //		det.IntCantidad,
                //		det.IntValorUnitario,
                //		det.IntValorIva,
                //		det.IntValorTotal,
                //		IntPorDescuento = det.IntPorDescuento,
                //		det.IntValorDescuento,
                //		det.IntVrImpuesto1,
                //		det.IntValorCosto,
                //		det.IntVlrBaseImpto,
                //		det.IdSeguridad,
                //		det.IntId
                //	}).OrderBy(d => d.IntId),
                //	facturae = new
                //	{
                //		IntEstado = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntEstado : 0,
                //		descripcion_estado = (documento.TblFacturaE != null) ? (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)documento.TblFacturaE.IntEstado))) : string.Empty,
                //		StrRutaXML = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrRutaXML : string.Empty,
                //		StrRutaPDF = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrRutaPDF : string.Empty,
                //		IntProcesoFinalizado = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntProcesoFinalizado : 0,
                //		IntAceptacionAdquiriente = (documento.TblFacturaE != null) ? documento.TblFacturaE.IntAceptacionAdquiriente : 0,
                //		StrMotivoRechazo = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrMotivoRechazo : string.Empty,
                //		StrUrlAuditoria = (documento.TblFacturaE != null) ? documento.TblFacturaE.StrUrlAuditoria : string.Empty,
                //	},
                //	Permiso = new
                //	{
                //		auth.App_Opcion_Usuario.Ingresar,
                //		auth.App_Opcion_Usuario.Editar,
                //		auth.App_Opcion_Usuario.Eliminar,
                //		auth.App_Opcion_Usuario.Imprimir,
                //	}
                //};
                var resultado = DocumentosApiController.Convertir(documento, "", auth, habilitar_documento);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosDetalle/ConsultarUltimaSerie")]
        public HttpResponseMessage ConsultarUltimaSerie(string codigo_transaccion, int codigo_documento, bool valida_permiso = false)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DocumentosDetalle _ctrl = new Ctrl_DocumentosDetalle(auth);

                int result = 0;
                try
                {
                    result = _ctrl.UltimaSerie(codigo_transaccion, codigo_documento);
                }
                catch (Exception)
                {

                }
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosDetalle/ValidaVlrUnitario")]
        public HttpResponseMessage ValidaVlrUnitario(string transaccion, string producto, string bodega, string tercero, DateTime fecha, decimal valor_unitario)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ProcesosAdmin _controlador = new Ctrl_ProcesosAdmin(auth);

                string Mensaje = "Precio por debajo del costo";// string.Empty;
                int result = 0;
                try
                {
                    result = _controlador.ValidaVlrUnitario(producto, bodega, transaccion, tercero, fecha, valor_unitario, ref Mensaje);
                }
                catch (Exception)
                {
                    //Validar Error					
                }

                object resultado = new
                {
                    Resultado = result,
                    Mensaje = (result == 0) ? "" : Mensaje
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosDetalle/ValidarCantidad")]
        public HttpResponseMessage ValidarCantidad(string transaccion, string producto, string bodega, string lote, string talla, string color, decimal cantidad)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Transacciones _trans = new Ctrl_Transacciones(auth);
                Ctrl_Productos _prod = new Ctrl_Productos(auth);
                Cl_FuncionesDocErp _doc = new Cl_FuncionesDocErp(auth);

                ObjValidaCantidad resultado;
                int Respuesta = 0;
                string Pmensaje = "";

                TblTransacciones TransaccionG = _trans.Consultar(transaccion);
                TblProductos ProductoG = _prod.Consultar(producto);

                resultado = _doc.ValidaCantidad(transaccion, TransaccionG.IntMensajeMAx, TransaccionG.IntMensajeMin, TransaccionG.IntTipoTransaccion, TransaccionG.IntControlExistencias, TransaccionG.IntManEnsamble, producto, ProductoG.StrUnidad, lote, talla, color, bodega, ref Respuesta, ref Pmensaje, ref cantidad, Convert.ToDouble(TransaccionG.IntCantidadMinima), "0");

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        #region Pedidos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosDetalle/CargarPedido")]
        public HttpResponseMessage CargarPedido(string transaccion_pedido, string pedido, string key_code, string transaccion, int documento, string tercero, string bodega)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin _controlador = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);

                //Se deben validar estas variables
                short transaccion_tipo_pedido = 1;
                bool transaccion_facturaE = true;

                //Cargamos el pedido usando las librerias del ERP
                var result_pedido = _controlador.CargarPedido_Compartido(transaccion_pedido, Convert.ToInt32(pedido), key_code, transaccion_tipo_pedido, transaccion, documento.ToString(), tercero, transaccion_facturaE, bodega);

                //Consultamos el documento
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                TblDocumentos tdocumento = _documento.ConsultarPorCodigo(transaccion, documento);

                //Proceso que hace ERP
                _documento.RecalcularValores(tdocumento);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "Pedido Cargado");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion


        #region NotaCredito
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosDetalle/CargarNotaCredito")]
        public HttpResponseMessage CargarNotaCredito(string transaccion, int documento, string tercero, string transaccion_ref, int documento_ref, string caja)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                //Consultamos el documento
                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);
                TblDocumentos tdocumento = _documento.ConsultarPorCodigo(transaccion_ref, documento_ref);

                if (tdocumento != null)
                {
                    Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(auth);

                    foreach (TblDetalleDocumentos item in tdocumento.TblDetalleDocumentos.OrderBy(x => x.IntId))
                    {
                        TblDetalleDocumentos det_nota = new TblDetalleDocumentos();

                        //
                        det_nota.IntTransaccion = transaccion;
                        det_nota.IntDocumento = documento;
                        det_nota.IdSeguridad = Guid.NewGuid();
                        //
                        det_nota.DatFecha1 = item.DatFecha1;
                        det_nota.DatFecha2 = item.DatFecha2;
                        det_nota.IntBienCubierto = item.IntBienCubierto;
                        det_nota.IntBodega = item.IntBodega;
                        det_nota.IntCantidad = item.IntCantidad;
                        det_nota.IntCantidadDoc = item.IntCantidadDoc;
                        det_nota.IntCostoAgregado = item.IntCostoAgregado;
                        det_nota.IntDocRefD = item.IntDocRefD;

                        det_nota.IntEmpresa = item.IntEmpresa;
                        det_nota.IntFactor = item.IntFactor;

                        det_nota.IntGratis = item.IntGratis;
                        det_nota.IntId = item.IntId;

                        det_nota.IntImpresion = item.IntImpresion;
                        det_nota.IntPorDescuento = item.IntPorDescuento;
                        det_nota.IntRegistroTransporte = item.IntRegistroTransporte;

                        det_nota.IntReteFte = item.IntReteFte;
                        det_nota.IntSaldoF = item.IntSaldoF;
                        det_nota.IntSaldoI = item.IntSaldoI;
                        det_nota.IntTipo = item.IntTipo;

                        det_nota.IntValorCosto = item.IntValorCosto;
                        det_nota.IntValorDescuento = item.IntValorDescuento;
                        det_nota.IntValorImpPlastico = item.IntValorImpPlastico;
                        det_nota.IntValorIva = item.IntValorIva;
                        det_nota.IntValorTotal = item.IntValorTotal;
                        det_nota.IntValorUnitario = item.IntValorUnitario;
                        det_nota.IntValorUnitarioW = item.IntValorUnitarioW;
                        det_nota.IntVlrBaseImpto = item.IntVlrBaseImpto;
                        det_nota.IntVrImpuesto1 = item.IntVrImpuesto1;
                        det_nota.IntVrImpuesto2 = item.IntVrImpuesto2;
                        det_nota.IntVUSaldoF = item.IntVUSaldoF;
                        det_nota.IntVUSaldoI = item.IntVUSaldoI;
                        det_nota.StrActivoFijo = item.StrActivoFijo;
                        det_nota.StrCCosto = item.StrCCosto;
                        det_nota.StrColor = item.StrColor;
                        det_nota.StrDescripcion1 = item.StrDescripcion1;
                        det_nota.StrLote = item.StrLote;
                        det_nota.StrProducto = item.StrProducto;
                        det_nota.StrSerie = item.StrSerie;
                        det_nota.StrSerie1 = item.StrSerie1;
                        det_nota.StrSerie2 = item.StrSerie2;
                        det_nota.StrSerie3 = item.StrSerie3;
                        det_nota.StrSubCCosto = item.StrSubCCosto;
                        det_nota.StrSucursal = item.StrSucursal;
                        det_nota.StrTalla = item.StrTalla;
                        det_nota.StrTercero = item.StrTercero;
                        det_nota.StrUbicacion = item.StrUbicacion;
                        det_nota.StrUnidad = item.StrUnidad;
                        det_nota.StrVendedor = item.StrVendedor;
                        det_nota.StrVinculado = item.StrVinculado;
                        det_nota.IdProductoPpal = item.IdProductoPpal;

                        _detalle.Insertar(det_nota, false, true);
                    }

                    TblDocumentos Nota_documento = _documento.ConsultarPorCodigo(transaccion, documento);

                    var habilitar_documento = (Nota_documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo || Nota_documento.DatFecha.Year != auth.App_Parametros.UsuarioAnyo) ? false : true;

                    var resultado = DocumentosApiController.Convertir(Nota_documento, "", auth, habilitar_documento);

                    return Request.CreateResponse(HttpStatusCode.OK, resultado);
                }
                else
                {
                    throw new ApplicationException("No se encontraron datos.");
                }
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosDetalle/ConsultarDetalleDocumento")]
        public HttpResponseMessage ConsultarDetalleDocumento(string codigo_transaccion, int codigo_documento)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(auth);
                List<TblDetalleDocumentos> lista_detalle = new List<TblDetalleDocumentos>();
                lista_detalle = _detalle.Consultar(codigo_transaccion, codigo_documento);
                Ctrl_Productos _producto = new Ctrl_Productos(auth);

                //bool existencia = true;
                //Ctrl_Transacciones _trans = new Ctrl_Transacciones(auth);
                //existencia = _trans.Consultar(codigo_transaccion);

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(auth);

                var result = lista_detalle.Select(det => new
                {
                    det.IntTransaccion,
                    det.IntDocumento,
                    det.StrProducto,
                    StrDescripcion = _producto.Consultar(det.StrProducto).StrDescripcion,
                    det.IntGratis,
                    det.IntBienCubierto,
                    det.IntBodega,
                    det.IntCantidad,
                    existencia = ctrl_inventarios.ConsultarXProducto(det.StrProducto, det.IntBodega, det.StrLote, det.StrTalla, det.StrColor),
                    det.IntValorUnitario,
                    det.IntValorIva,
                    det.IntValorTotal,
                    IntPorDescuento = det.IntPorDescuento,
                    det.IntValorDescuento,
                    det.IntVrImpuesto1,
                    det.IntVrImpuesto2,
                    det.IntValorCosto,
                    det.IntVlrBaseImpto,
                    det.IdSeguridad,
                    det.IntId,
                    det.StrSucursal,
                    det.StrCCosto,
                    det.StrSubCCosto,
                    det.IntValorImpPlastico,
                    det.StrLote,
                    det.StrTalla,
                    det.StrColor,
                    det.IntFactor,
                    det.StrSerie,
                    det.StrSerie1,
                    det.StrSerie2,
                    det.StrSerie3,
                    det.IntCantidadDoc,
                    det.StrUbicacion,
                    det.DatFecha1,
                    det.DatFecha2,
                    det.IntDocRefD,
                    det.StrDescripcion1,
                    det.IdProductoPpal,
                    IntTotal = (det.IntValorTotal) + (det.IntValorIva + det.IntVrImpuesto1 + det.IntVrImpuesto2) - det.IntValorDescuento
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpPut]
        [Route("api/WMS/ActualizarBodegaDetalle")]
        public HttpResponseMessage ActualizarBodegaDetalle(TblDetalleDocumentos DocumentosDetalle)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = null;

                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);


                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

                var datos = _detalle.ConsultarporProducto(DocumentosDetalle.IntTransaccion, DocumentosDetalle.IntDocumento, DocumentosDetalle.StrProducto);

                foreach (var item in datos)
                {
                    item.IntCantidadDoc = DocumentosDetalle.IntCantidadDoc;
                    item.StrUbicacion = DocumentosDetalle.StrUbicacion;
                    _detalle.ActualizarBodegaDetalle(item, DocumentosDetalle.IntBodega);
                }

                return Request.CreateResponse(HttpStatusCode.OK, "");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


    }
}