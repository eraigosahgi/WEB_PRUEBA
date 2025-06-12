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
using HGICtrlCrm;
using HGICtrlCrm.Gestion_Documental;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers.Crm.Gestion_Documental
{
    [Route("api/ClasesDoc/{action}")]
    public class ClasesDocApiController: ApiController
    {
        private string CodigoOpcion = CodigosPermisos.CrmClasesDocumentos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_ClasesGestionDocumental, CodigosPermisosWS.Nomina_ClasesGestionDocumental};

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblClasesDoc Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ClasesDoc _ctrl = new Ctrl_ClasesDoc(auth);


                //Guardamos registro
                TblClasesDoc tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblClasesDoc Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ClasesDoc _ctrl = new Ctrl_ClasesDoc(auth);

                TblClasesDoc tabla = _ctrl.Actualizar(Objeto);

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

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ClasesDoc _ctrl = new Ctrl_ClasesDoc(auth);

                TblClasesDoc tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_ClasesDoc _ctrl = new Ctrl_ClasesDoc(auth);

                List<TblClasesDoc> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ClasesDoc _objeto = new Ctrl_ClasesDoc(auth);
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ClasesDoc _objeto = new Ctrl_ClasesDoc(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblReferenciaMarca</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblClasesDoc> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdClaseDoc,
                res.StrDescripcion,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblReferenciaMarca</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblClasesDoc res)
        {

            object resultado = new
            {
                res.StrIdClaseDoc,
                res.StrDescripcion,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ClaseDocumentos/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);
                
                Ctrl_ClasesDoc ctrl_ClasesDoc = new Ctrl_ClasesDoc(auth);
                List<TblClasesDoc> _clase = ctrl_ClasesDoc.Obtener(codigo);

                ClasesDocumento clases_documento = new ClasesDocumento();
                List<ClasesDocumento> lista_clases = (from clase in _clase select clases_documento.Convertir(clase)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_clases);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
    }
}