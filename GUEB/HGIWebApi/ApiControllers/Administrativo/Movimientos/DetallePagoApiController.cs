using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.ImpuestosUnidades;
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
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DetallePagoApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosDocumentos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.DocumentosPagos; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/DetallePago
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DetallePago/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DetallePago _detallePago = new Ctrl_DetallePago(auth);

                List<TblDetallePagos> detallePago = _detallePago.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,

                    };
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        /// <summary>
        /// consultar  pagos de gestion de  terceros 
        /// </summary>
        /// <param name="codigo_transaccion"></param>
        /// <param name="codigo_documento"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PagoGestionTerceros/ConsultarPagosGestionTerceros")]
        public HttpResponseMessage ConsultarPagosGestionTerceros(string codigo_transaccion, int codigo_documento, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DetallePago _detallePago = new Ctrl_DetallePago(auth);
                var Datos = _detallePago.ConsultarPagosGestionTerceros(codigo_transaccion, codigo_documento);

                // Crear el resultado de la respuesta
                object resultado;

                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
                        Datos
                    };
                }
                else
                {
                    resultado = new
                    {
                        Datos
                    };
                }

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        // GET: api/LineaApi
        //[JwtAuthentication]
        //[HttpGet]
        //[Route("api/DetallePago/ConsultarPorCodigo")]
        //public HttpResponseMessage ConsultarPorCodigo(string codigo)
        //{
        //	try
        //	{
        //		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

        //		Ctrl_DetallePago _detallePago = new Ctrl_DetallePago(auth);

        //		TblDetallePagos detallePago = _detallePago.Consultar(codigo);

        //		var resultado = new
        //		{
        //			auth.App_Opcion_Usuario.Ingresar,
        //			auth.App_Opcion_Usuario.Editar,
        //			auth.App_Opcion_Usuario.Eliminar,
        //			auth.App_Opcion_Usuario.Imprimir,
        //			Datos = Convertir(detallePago)
        //		};

        //		//Respuesta exitosa
        //		return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //	}
        //	catch (ExcepcionHgi e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //	}
        //	catch (Exception e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //	}
        //}

        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DetallePago/Insertar")]
        public HttpResponseMessage Insertar(TblDetallePagos DetallePagos)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_DetallePago _DetallePago = new Ctrl_DetallePago(auth);


                DetallePagos.IntRegistro = _DetallePago.ConsultarConsecutivo(DetallePagos.IntTipoRecibo, DetallePagos.IntRecibo) + 1;
                //Guardamos registro
                TblDetallePagos TblDetallePagos = _DetallePago.Insertar(DetallePagos);

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(DetallePagos.IntTipoRecibo, DetallePagos.IntRecibo);

                //Generamos respuesta de la petición
                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, null);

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
        [Route("api/DetallePago/InsertarLista")]
        public HttpResponseMessage InsertarLista(List<TblDetallePagos> lista_detalle_pagos)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_DetallePago _DetallePago = new Ctrl_DetallePago(auth);

                //Guardamos registro
                foreach (var detalle_pago in lista_detalle_pagos)
                {
                    detalle_pago.IntRegistro = _DetallePago.ConsultarConsecutivo(detalle_pago.IntTipoRecibo, detalle_pago.IntRecibo) + 1;

                    TblDetallePagos TblDetallePagos = _DetallePago.Insertar(detalle_pago, true);
                }

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(lista_detalle_pagos.FirstOrDefault().IntTipoRecibo, lista_detalle_pagos.FirstOrDefault().IntRecibo);

                //Generamos respuesta de la petición
                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, null);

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


        [JwtAuthentication]
        [HttpPut]
        [Route("api/DetallePago/Actualizar")]
        public HttpResponseMessage Actualizar(TblDetallePagos detalle_pago)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_DetallePago _documento = new Ctrl_DetallePago(auth);

                detalle_pago.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                TblDetallePagos detalle = _documento.ConsultarIdSeguridad(detalle_pago.IdSeguridad);

                //Guardamos registro
                TblDetallePagos documento = _documento.Eliminar(detalle);

                detalle.IntTipoRecibo = detalle_pago.IntTipoRecibo;
                detalle.IntRecibo = detalle_pago.IntRecibo;
                detalle.IntDocumento = detalle_pago.IntDocumento;
                detalle.IntRegistro = detalle_pago.IntRegistro;
                detalle.StrConcepto = detalle_pago.StrConcepto;
                detalle.StrCuentaNIIF = detalle_pago.StrCuentaNIIF;
                detalle.StrCuentaPCGA = detalle_pago.StrCuentaPCGA;
                detalle.StrTercero = detalle_pago.StrTercero;
                detalle.IntDocRef = detalle_pago.IntDocRef;
                detalle.IntPago = detalle_pago.IntPago;
                detalle.IntBase = detalle_pago.IntBase;
                detalle.IntBase2 = detalle_pago.IntBase2;
                detalle.StrDetalle = detalle_pago.StrDetalle;
                detalle.IntTransaccion = detalle_pago.IntTransaccion;
                detalle.IntNaturaleza = detalle_pago.IntNaturaleza;
                detalle.IntRegistro = detalle_pago.IntRegistro;
                detalle.IdSeguridad = detalle_pago.IdSeguridad;

                TblDetallePagos nuevo_pago = _documento.Insertar(detalle);

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(detalle.IntTipoRecibo, detalle.IntRecibo);

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                try
                {
                    //pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo, ref obj_variables_globales));
                    pago.IntPago = Convert.ToDecimal(_Pago.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                pago = _Pago.Actualizar(pago);


                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, obj_variables_globales);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DetallePago/Eliminar")]
        public HttpResponseMessage Eliminar(Guid codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_DetallePago _TblDetallePago = new Ctrl_DetallePago(auth);

                TblDetallePagos detalle_pago = _TblDetallePago.ConsultarPorIdSeguridad(codigo);

                detalle_pago = _TblDetallePago.Eliminar(detalle_pago);

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(detalle_pago.IntTipoRecibo, detalle_pago.IntRecibo);

                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, null);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion


    }
}
