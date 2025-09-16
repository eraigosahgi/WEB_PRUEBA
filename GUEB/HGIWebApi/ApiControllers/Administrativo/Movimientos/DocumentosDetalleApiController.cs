using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIData.Objetos;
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
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocumentosDetalleApiController : ApiController
    {
        // Obtener código permiso
        private string CodigoOpcion = CodigosPermisos.Documentos;
        IEnumerable<string> vals;
        private string contexto = "admin"; // valor por defecto admin
        /// <summary>
        /// Método para actualizr el permiso según aplicativo
        /// </summary>
        private void ActualizarPermisoAplicacion(bool PV = false)
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    if (PV)
                    {
                        CodigoOpcion = CodigosPermisos.PosDocumentoPVDetalle; // POS
                        break;
                    }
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
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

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

                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = null;
                string mensaje = "";
                //try
                //{
                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                //}
                //catch (Exception)
                //{
                //    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
                //}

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
                            if (e.Message.Contains("Advertencia"))
                            {
                                mensaje = e.Message;
                            }
                            else
                            {
                                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                            }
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
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = null;
                //try
                //{
                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
                //}
                //catch (Exception)
                //{
                //    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                //}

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
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = null;
                //try
                //{
                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);
                //}
                //catch (Exception)
                //{
                //    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                //}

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
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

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
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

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
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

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
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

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
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                string StrSql = string.Empty;

                StrSql += "Insert Into dbo.TblDetalleDocumentos (" + Environment.NewLine;
                StrSql += "IntEmpresa," + Environment.NewLine;
                StrSql += "IntTransaccion," + Environment.NewLine;
                StrSql += "IntDocumento," + Environment.NewLine;
                StrSql += "StrProducto," + Environment.NewLine;
                StrSql += "StrLote," + Environment.NewLine;
                StrSql += "StrTalla," + Environment.NewLine;
                StrSql += "StrColor," + Environment.NewLine;
                StrSql += "IntBodega," + Environment.NewLine;
                StrSql += "StrSerie," + Environment.NewLine;
                StrSql += "StrSerie1," + Environment.NewLine;
                StrSql += "StrSerie2," + Environment.NewLine;
                StrSql += "StrSerie3," + Environment.NewLine;
                StrSql += "IntCantidadDoc," + Environment.NewLine;
                StrSql += "IntCantidad," + Environment.NewLine;
                StrSql += "StrUnidad," + Environment.NewLine;
                StrSql += "IntFactor," + Environment.NewLine;
                StrSql += "IntValorUnitario," + Environment.NewLine;
                StrSql += "IntValorTotal," + Environment.NewLine;
                StrSql += "IntPorDescuento," + Environment.NewLine;
                StrSql += "IntValorDescuento," + Environment.NewLine;
                StrSql += "IntValorIva," + Environment.NewLine;
                StrSql += "IntVrImpuesto1," + Environment.NewLine;
                StrSql += "IntValorCosto," + Environment.NewLine;
                StrSql += "IntValorUnitarioW," + Environment.NewLine;
                StrSql += "IntDocRefD," + Environment.NewLine;
                StrSql += "IntCostoAgregado," + Environment.NewLine;
                StrSql += "IntReteFte," + Environment.NewLine;
                StrSql += "IntSaldoI," + Environment.NewLine;
                StrSql += "IntVUSaldoI," + Environment.NewLine;
                StrSql += "IntSaldoF," + Environment.NewLine;
                StrSql += "IntVUSaldoF," + Environment.NewLine;
                StrSql += "DatFecha1," + Environment.NewLine;
                StrSql += "DatFecha2," + Environment.NewLine;
                StrSql += "StrSucursal," + Environment.NewLine;
                StrSql += "StrCCosto," + Environment.NewLine;
                StrSql += "StrSubCCosto," + Environment.NewLine;
                StrSql += "StrDescripcion1," + Environment.NewLine;
                StrSql += "StrTercero," + Environment.NewLine;
                StrSql += "StrVinculado," + Environment.NewLine;
                StrSql += "StrVendedor," + Environment.NewLine;
                StrSql += "IntTipo," + Environment.NewLine;
                StrSql += "IntImpresion," + Environment.NewLine;
                StrSql += "IdSeguridad," + Environment.NewLine;
                StrSql += "IntGratis," + Environment.NewLine;
                StrSql += "IntVlrBaseImpto," + Environment.NewLine;
                StrSql += "IntBienCubierto," + Environment.NewLine;
                StrSql += "StrUbicacion," + Environment.NewLine;
                StrSql += "StrActivoFijo," + Environment.NewLine;
                StrSql += "IntRegistroTransporte," + Environment.NewLine;
                StrSql += "IntValorImpPlastico," + Environment.NewLine;
                StrSql += "IntVrImpuesto2," + Environment.NewLine;
                StrSql += "IntPeso," + Environment.NewLine;
                StrSql += "IdProductoPpal" + Environment.NewLine;
                StrSql += ") " + Environment.NewLine;

                StrSql += "Select" + Environment.NewLine;
                StrSql += "d.IntEmpresa," + Environment.NewLine;
                StrSql += "'" + transaccion + "' As IntTransaccion," + Environment.NewLine;
                StrSql += "" + documento + "  As IntDocumento," + Environment.NewLine;
                StrSql += "d.StrProducto," + Environment.NewLine;
                StrSql += "d.StrLote," + Environment.NewLine;
                StrSql += "d.StrTalla," + Environment.NewLine;
                StrSql += "d.StrColor," + Environment.NewLine;
                StrSql += "d.IntBodega," + Environment.NewLine;
                StrSql += "d.StrSerie," + Environment.NewLine;
                StrSql += "d.StrSerie1," + Environment.NewLine;
                StrSql += "d.StrSerie2," + Environment.NewLine;
                StrSql += "d.StrSerie3," + Environment.NewLine;
                StrSql += "d.IntCantidadDoc," + Environment.NewLine;
                StrSql += "d.IntCantidad," + Environment.NewLine;
                StrSql += "d.StrUnidad," + Environment.NewLine;
                StrSql += "d.IntFactor," + Environment.NewLine;
                StrSql += "d.IntValorUnitario," + Environment.NewLine;
                StrSql += "d.IntValorTotal," + Environment.NewLine;
                StrSql += "d.IntPorDescuento," + Environment.NewLine;
                StrSql += "d.IntValorDescuento," + Environment.NewLine;
                StrSql += "d.IntValorIva," + Environment.NewLine;
                StrSql += "d.IntVrImpuesto1," + Environment.NewLine;
                StrSql += "d.IntValorCosto," + Environment.NewLine;
                StrSql += "d.IntValorUnitarioW," + Environment.NewLine;
                StrSql += "d.IntDocRefD," + Environment.NewLine;
                StrSql += "d.IntCostoAgregado," + Environment.NewLine;
                StrSql += "d.IntReteFte," + Environment.NewLine;
                StrSql += "d.IntSaldoI," + Environment.NewLine;
                StrSql += "d.IntVUSaldoI," + Environment.NewLine;
                StrSql += "d.IntSaldoF," + Environment.NewLine;
                StrSql += "d.IntVUSaldoF," + Environment.NewLine;
                StrSql += "d.DatFecha1," + Environment.NewLine;
                StrSql += "d.DatFecha2," + Environment.NewLine;
                StrSql += "d.StrSucursal," + Environment.NewLine;
                StrSql += "d.StrCCosto," + Environment.NewLine;
                StrSql += "d.StrSubCCosto," + Environment.NewLine;
                StrSql += "d.StrDescripcion1," + Environment.NewLine;
                StrSql += "d.StrTercero," + Environment.NewLine;
                StrSql += "d.StrVinculado," + Environment.NewLine;
                StrSql += "d.StrVendedor," + Environment.NewLine;
                StrSql += "d.IntTipo," + Environment.NewLine;
                StrSql += "d.IntImpresion," + Environment.NewLine;
                StrSql += "d.IdSeguridad," + Environment.NewLine;
                StrSql += "d.IntGratis," + Environment.NewLine;
                StrSql += "d.IntVlrBaseImpto," + Environment.NewLine;
                StrSql += "d.IntBienCubierto," + Environment.NewLine;
                StrSql += "d.StrUbicacion," + Environment.NewLine;
                StrSql += "d.StrActivoFijo," + Environment.NewLine;
                StrSql += "d.IntRegistroTransporte," + Environment.NewLine;
                StrSql += "d.IntValorImpPlastico," + Environment.NewLine;
                StrSql += "d.IntVrImpuesto2," + Environment.NewLine;
                StrSql += "d.IntPeso," + Environment.NewLine;
                StrSql += "d.IdProductoPpal" + Environment.NewLine;

                StrSql += "From dbo.TblDetalleDocumentos d With (ReadUncommitted)" + Environment.NewLine;
                StrSql += "Where d.IntEmpresa     = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                StrSql += "  And d.IntTransaccion = '" + transaccion_ref + "'" + Environment.NewLine;
                StrSql += "  And d.IntDocumento   = " + documento_ref + Environment.NewLine;

                StrSql += "  And Not Exists (" + Environment.NewLine;
                StrSql += "      Select 1" + Environment.NewLine;
                StrSql += "      From dbo.TblDetalleDocumentos x With (ReadUncommitted)" + Environment.NewLine;
                StrSql += "      Where x.IntEmpresa     = d.IntEmpresa" + Environment.NewLine;
                StrSql += "        And x.IntTransaccion = '" + transaccion + "'" + Environment.NewLine;
                StrSql += "        And x.IntDocumento   = " + documento + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrProducto,'')         = ISNULL(d.StrProducto,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrLote,'')             = ISNULL(d.StrLote,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrTalla,'')            = ISNULL(d.StrTalla,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrColor,'')            = ISNULL(d.StrColor,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntBodega,0)            = ISNULL(d.IntBodega,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrSerie,'')            = ISNULL(d.StrSerie,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrSerie1,'')           = ISNULL(d.StrSerie1,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrSerie2,'')           = ISNULL(d.StrSerie2,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrSerie3,'')           = ISNULL(d.StrSerie3,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntCantidadDoc,0)       = ISNULL(d.IntCantidadDoc,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntCantidad,0)          = ISNULL(d.IntCantidad,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrUnidad,'')           = ISNULL(d.StrUnidad,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntFactor,0)            = ISNULL(d.IntFactor,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorUnitario,0)     = ISNULL(d.IntValorUnitario,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorTotal,0)        = ISNULL(d.IntValorTotal,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntPorDescuento,0)      = ISNULL(d.IntPorDescuento,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorDescuento,0)    = ISNULL(d.IntValorDescuento,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorIva,0)          = ISNULL(d.IntValorIva,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntVrImpuesto1,0)       = ISNULL(d.IntVrImpuesto1,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorCosto,0)        = ISNULL(d.IntValorCosto,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorUnitarioW,0)    = ISNULL(d.IntValorUnitarioW,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntDocRefD,0)           = ISNULL(d.IntDocRefD,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntCostoAgregado,0)     = ISNULL(d.IntCostoAgregado,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntReteFte,0)           = ISNULL(d.IntReteFte,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntSaldoI,0)            = ISNULL(d.IntSaldoI,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntVUSaldoI,0)          = ISNULL(d.IntVUSaldoI,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntSaldoF,0)            = ISNULL(d.IntSaldoF,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntVUSaldoF,0)          = ISNULL(d.IntVUSaldoF,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.DatFecha1,'19000101')   = ISNULL(d.DatFecha1,'19000101')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.DatFecha2,'19000101')   = ISNULL(d.DatFecha2,'19000101')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrSucursal,'')         = ISNULL(d.StrSucursal,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrCCosto,'')           = ISNULL(d.StrCCosto,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrSubCCosto,'')        = ISNULL(d.StrSubCCosto,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrDescripcion1,'')     = ISNULL(d.StrDescripcion1,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrTercero,'')          = ISNULL(d.StrTercero,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrVinculado,'')        = ISNULL(d.StrVinculado,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrVendedor,'')         = ISNULL(d.StrVendedor,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntTipo,0)              = ISNULL(d.IntTipo,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntImpresion,0)         = ISNULL(d.IntImpresion,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntGratis,0)            = ISNULL(d.IntGratis,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntVlrBaseImpto,0)      = ISNULL(d.IntVlrBaseImpto,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntBienCubierto,0)      = ISNULL(d.IntBienCubierto,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrUbicacion,'')        = ISNULL(d.StrUbicacion,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.StrActivoFijo,'')       = ISNULL(d.StrActivoFijo,'')" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntRegistroTransporte,0)= ISNULL(d.IntRegistroTransporte,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntValorImpPlastico,0)  = ISNULL(d.IntValorImpPlastico,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntVrImpuesto2,0)       = ISNULL(d.IntVrImpuesto2,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IntPeso,0)              = ISNULL(d.IntPeso,0)" + Environment.NewLine;
                StrSql += "        And ISNULL(x.IdProductoPpal,'00000000-0000-0000-0000-000000000000')       = ISNULL(d.IdSeguridad,'00000000-0000-0000-0000-000000000000')" + Environment.NewLine;
                StrSql += "  ) order by IntId" + Environment.NewLine;

                StrSql += ";" + Environment.NewLine;

                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);
                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);


                StrSql = string.Format(@"
                            DECLARE @Emp  int        = {0};
                            DECLARE @Tran varchar(50) = '{1}';
                            DECLARE @Doc  int        = {2};

                            BEGIN TRAN;

                            -- 1) Mapear los PRINCIPALES del documento a un nuevo GUID
                            IF OBJECT_ID('tempdb..#map') IS NOT NULL DROP TABLE #map;
                            SELECT
                              d.IntEmpresa, d.IntTransaccion, d.IntDocumento,
                              d.IdSeguridad AS OldPrincipalId,
                              NEWID()       AS NewPrincipalId
                            INTO #map
                            FROM dbo.TblDetalleDocumentos d
                            WHERE d.IntEmpresa = @Emp AND d.IntTransaccion = @Tran AND d.IntDocumento = @Doc
                              AND (d.IdProductoPpal IS NULL OR d.IdProductoPpal = '00000000-0000-0000-0000-000000000000');

                            -- 2) Cambiar el IdSeguridad de los PRINCIPALES
                            UPDATE d
                            SET d.IdSeguridad = m.NewPrincipalId
                            FROM dbo.TblDetalleDocumentos d
                            JOIN #map m
                              ON m.IntEmpresa=d.IntEmpresa AND m.IntTransaccion=d.IntTransaccion AND m.IntDocumento=d.IntDocumento
                             AND m.OldPrincipalId=d.IdSeguridad;

                            -- 3) Actualizar a los HIJOS para que apunten al nuevo principal
                            UPDATE d
                            SET d.IdProductoPpal = m.NewPrincipalId
                            FROM dbo.TblDetalleDocumentos d
                            JOIN #map m
                              ON m.IntEmpresa=d.IntEmpresa AND m.IntTransaccion=d.IntTransaccion AND m.IntDocumento=d.IntDocumento
                             AND d.IdProductoPpal = m.OldPrincipalId;

                            -- 4) (Opcional pero recomendado) generar NUEVOS IdSeguridad para TODOS los HIJOS
                            UPDATE d
                            SET d.IdSeguridad = NEWID()
                            FROM dbo.TblDetalleDocumentos d
                            WHERE d.IntEmpresa=@Emp AND d.IntTransaccion=@Tran AND d.IntDocumento=@Doc
                              AND NOT (d.IdProductoPpal IS NULL OR d.IdProductoPpal='00000000-0000-0000-0000-000000000000');

                            COMMIT TRAN;
                            ", auth.App_Parametros.UsuarioCodigoEmpresa, transaccion, documento);
                //Se actualizan los ids de seguridad cuando se maneja ensamble
                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);


                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                TblDocumentos Nota_documento = _documento.ConsultarPorCodigo(transaccion, documento);

                var habilitar_documento = (Nota_documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo || Nota_documento.DatFecha.Year != auth.App_Parametros.UsuarioAnyo) ? false : true;

                var resultado = DocumentosApiController.Convertir(Nota_documento, "", auth, habilitar_documento);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
        [HttpGet]
        [Route("api/DocumentosDetalle/ConsultarDetalleEnsamble")]
        public HttpResponseMessage ConsultarDetalleEnsamble(string codigo_transaccion, int codigo_documento, string codigo_producto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(auth);
                Ctrl_Productos _producto = new Ctrl_Productos(auth);
                List<TblDetalleDocumentos> TblDetalleDocumentos = new List<TblDetalleDocumentos>();

                TblDetalleDocumentos = _detalle.ConsultarporProductoPrincipalEnsamble(codigo_transaccion, codigo_documento, Guid.Parse(codigo_producto));

                var result = TblDetalleDocumentos.Select(det => new
                {
                    det.IntTransaccion,
                    det.IntDocumento,
                    det.StrProducto,
                    StrDescripcion = _producto.ConsultarDescripcion(det.StrProducto),
                    det.IntGratis,
                    det.IntBienCubierto,
                    det.IntCantidad,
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
                    det.DatFecha1,
                    det.DatFecha2,
                    det.IntDocRefD,
                    det.IdProductoPpal,
                    IntTotal = (det.IntValorTotal) + (det.IntValorIva + det.IntVrImpuesto1 + det.IntVrImpuesto2) - det.IntValorDescuento
                }).OrderBy(d => d.IntId);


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