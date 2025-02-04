using HGICtrlAdministrativo.Movimientos;
using HGICtrlCrm.Servicio;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi
{
    public class DocumentosGestionApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

        // Consultar Documento Gestion 

        #region Consultar
        // GET: api/DetallePago
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentoGestion/ConsultarDocumentosGestion")]

        public HttpResponseMessage ConsultarDocumentosGestion(string codigo_transaccion, int? codigo_documento, bool valida_permiso = true)

        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DocumentosGestion _detalleDocumentoGestion = new Ctrl_DocumentosGestion(auth);


                List<TblDocumentosGestion> detalleDocumentoGestion = _detalleDocumentoGestion.ConsultarDocumentosGestion(codigo_transaccion, codigo_documento);

                object resultado;
                //Resultado de validación con permisos


                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(detalleDocumentoGestion)
                };


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            #endregion
        }

        // Lista de  Objetos 
        private static object Convertir(List<TblDocumentosGestion> result)
        {
            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
                res.IntTransaccion,
                res.IntDocumento,
                res.DatFecha,
                res.StrUsuario,
                res.StrDetalle,
                res.IntCodigoCita,
                res.IdSeguridad
            });

            return resultado;
        }


        private static object Convertir1(TblDocumentosGestion result)
        {
            var resultado = new
            {
                result.IntEmpresa,
                result.IntTransaccion,
                result.IntDocumento,
                result.DatFecha,
                result.StrUsuario,
                result.StrDetalle,
                result.IntCodigoCita,
                result.IdSeguridad
            };

            return resultado;
        }

        // Insertar Documentos Gestion 
        #region Insertar 
        // POST  api/DocumentoGestion/InsertarDocumentoGestion
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentoGestion/InsertarDocumentoGestion")]
        public HttpResponseMessage InsertarDocumentosGestion(TblDocumentosGestion documentosGestion, bool valida_permiso = false)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DocumentosGestion _detalleDocumentoGestion = new Ctrl_DocumentosGestion(auth);

                _detalleDocumentoGestion.InsertarDocumentosGestion(documentosGestion);

            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            return Request.CreateResponse(HttpStatusCode.OK, true);

        }
        #endregion

        // Actualizar  Documentos Gestion  
        #region Actualizar 
        // PUT api/DocumentoGestion/ActualizarDocumentoGestion
        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentoGestion/ActualizarDocumentoGestion")]
        public HttpResponseMessage ActualizarDocumentosGestion([FromBody] TblDocumentosGestion objeto, bool valida_permiso = false)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);


                Ctrl_DocumentosGestion _detalleDocumentosGestion = new Ctrl_DocumentosGestion(auth);


                _detalleDocumentosGestion.ActualizarDocumentosGestione(objeto);


                return Request.CreateResponse(HttpStatusCode.OK, "El campo Detalle fue actualizado correctamente.");
            }
            catch (Exception e)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, "Error al actualizar el campo StrDetalle: " + e.Message);
            }
        }
        #endregion

        #region Eliminar
        // DELETE api/DocumentoGestion/EliminarDocumentoGestion/{idSeguridad}
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DocumentoGestion/EliminarDocumentoGestion")]
        public HttpResponseMessage EliminarDocumentoGestion(Guid idSeguridad, bool valida_permiso = false)
        {
            try
            {
              
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Eliminar, User);

                Ctrl_DocumentosGestion _detalleDocumentosGestion = new Ctrl_DocumentosGestion(auth);

             
                TblDocumentosGestion tabla = _detalleDocumentosGestion.ConsultarPorIdSeguridad(idSeguridad);

             
                tabla = _detalleDocumentosGestion.Eliminar(tabla);

             
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir1(tabla)
                };

            
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "Error al eliminar el documento: " + e.Message);
            }
        }
        #endregion Eliminar





    }

}