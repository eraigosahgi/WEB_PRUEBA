using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlPos;

namespace HGIWebApi.ApiControllers
{
    [Route("api/MovimientosCaja/{action}")]
    public class MovimientosCajaApiController : ApiController
    {

        //CODIGO DE PERMISO
        private string CodigoOpcion = CodigosPermisos.PosMovimientosCaja;

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblMovimientosCaja Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);


                //Guardamos registro
                TblMovimientosCaja tabla = _ctrl.Insertar(Objeto);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblMovimientosCaja Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);

                TblMovimientosCaja tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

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
        public HttpResponseMessage ActualizarRetiro(TblMovimientosCaja Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);

                TblMovimientosCaja tabla = _ctrl.ActualizarRetiro(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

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
        public HttpResponseMessage ActualizarVenta(ObjVenta Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                //ACTUALIZA EL MOVIMIENTO DE CAJA
                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);
                Ctrl_DocumentosPago obj_DocumentosPago = new Ctrl_DocumentosPago(auth);
                Ctrl_DocPagos ctrlDocPago = new Ctrl_DocPagos(auth);
                var movcaja = _ctrl.Consultar(Objeto.StrIdCaja);

                if (movcaja == null)
                    throw new ApplicationException("Registro No encontrado(Mov Caja), La caja esta cerrada");

                movcaja.StrIdCaja = Objeto.StrIdCaja;
                movcaja.IntVentas = movcaja.IntVentas + Objeto.IntVentas;
                movcaja.IntSaldo = movcaja.IntSaldo + Objeto.IntVentas;

                TblMovimientosCaja tabla = _ctrl.ActualizarVenta(movcaja);

                //ACTUALIZA LA CAJA
                Ctrl_Cajas _ctrl_cajas = new Ctrl_Cajas(auth);
                var caja = _ctrl_cajas.Consultar(Objeto.StrIdCaja);

                if (caja == null)
                    throw new ApplicationException("Registro No encontrado(Caja), La caja esta cerrada");

                caja.IntVentas = caja.IntVentas + Objeto.IntVentas;
                caja.IntSaldo = caja.IntSaldo + Objeto.IntVentas;

                _ctrl_cajas.ActualizarEstadoV(caja);

                //ACTUALIZA DOCUMENTO
                Ctrl_Documentos _ctrl_doc = new Ctrl_Documentos(auth);
                var documento = _ctrl_doc.ConsultarPorCodigo(Objeto.IntTransaccion, Objeto.IntDocumento);

                if (documento == null)
                    throw new ApplicationException("Registro No encontrado. Documento");

                documento.IntPago = Objeto.IntPago;
                documento.IntCambio = Objeto.IntCambio;
                documento.IntTurno = caja.Intturno.Value;
                documento.Impresiones = 1;

                _ctrl_doc.ActualizarPagoPuntoVenta(documento);


                ///Proceso para pasar de documento Temporal a Documento Real                              
                TblDocumentos result = _ctrl_doc.ConvertirTempAConsecutivo(documento);

                ctrlDocPago.ValidarDetallePago(Objeto.IntTransaccion, result.IntDocumento);
                //obj_DocumentosPago.GeneraCarteraFPago(Objeto.IntTransaccion, result.IntDocumento,"0",5);

                TblFacturaE facturae = new TblFacturaE();

                if (result.TblFacturaE != null)
                {
                    facturae = result.TblFacturaE;
                }

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla),
                    // documento = Ctrl_Documentos.ConvertirResult(result, string.Empty, auth, true)
                    documento = new
                    {
                        facturae.StrRutaPDF,
                        facturae.Strmensaje,
                        result.IntDocumento,
                        result.IdSeguridad,
                        Enviado = (facturae.IntProceso > 7 && facturae.IntProceso < 92 || facturae.IntEstado > EstadoFacturaE.Recibido.GetHashCode()) ? true : false,
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        public class ObjVenta
        {
            public decimal IntVentas { get; set; }
            public string StrIdCaja { get; set; }
            public int IntDocumento { get; set; }
            public string IntTransaccion { get; set; }
            public decimal IntPago { get; set; }
            public decimal IntCambio { get; set; }
        }


        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(int codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);

                TblMovimientosCaja tabla = _ctrl.Consultar(codigo_ctrl);

                tabla = _ctrl.Eliminar(tabla);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);

                List<TblMovimientosCaja> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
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
        public HttpResponseMessage ConsultarFiltrado(string caja, string usuario, DateTime fechaInicio, DateTime fechaFin, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_MovimientosCaja _ctrl = new Ctrl_MovimientosCaja(auth);

                List<TblMovimientosCaja> datos = _ctrl.ConsultarFiltrado(caja, usuario, fechaInicio, fechaFin);

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_MovimientosCaja _objeto = new Ctrl_MovimientosCaja(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_MovimientosCaja _objeto = new Ctrl_MovimientosCaja(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblMovimientosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblMovimientosCaja> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdRegistroCaja,
                res.StrIdCaja,
                res.DatFechaA,
                res.StrIdUsuarioA,
                res.DatFechaC,
                res.StrIdUsuarioC,
                res.IntBase,
                res.IntVentas,
                res.IntRecaudos,
                res.IntRetiros,
                res.IntSaldo,
                res.IntEstado,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblMovimientosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblMovimientosCaja res)
        {

            object resultado = new
            {
                res.IntIdRegistroCaja,
                res.StrIdCaja,
                res.DatFechaA,
                res.StrIdUsuarioA,
                res.DatFechaC,
                res.StrIdUsuarioC,
                res.IntBase,
                res.IntVentas,
                res.IntRecaudos,
                res.IntRetiros,
                res.IntSaldo,
                res.IntEstado,
                res.IdSeguridad,
            };

            return resultado;
        }
        #endregion		
    }

}
