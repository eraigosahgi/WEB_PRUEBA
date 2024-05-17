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
using System.Net.Http.Formatting;
using HGICtrlGeneral.Terceros;

namespace HGIWebApi.ApiControllers.General.Terceros
{
    [Route("api/Profesiones/{action}")]
    public class ProfesionesApiController: ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Terceros;

        #region Actualizar Permisos
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTerceros;//Permiso POS
                    break;

                case 25:
                    CodigoOpcion = CodigosPermisos.NomEmpresas;//Permiso Nómina
                    break;

                case 24:
                    CodigoOpcion = CodigosPermisos.ConTerceros;//Permiso Contable
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmTerceros;//Permiso CRM
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Terceros; //Permiso administrativo
                    break;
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

                Ctrl_Profesiones _ctrl = new Ctrl_Profesiones(auth);

                List<TblProfesiones> datos = _ctrl.Consultar();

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
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Profesiones _objeto = new Ctrl_Profesiones(auth);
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
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Profesiones _objeto = new Ctrl_Profesiones(auth);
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
        /// <param name="result">Lista de TblUsuariosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblProfesiones> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdProfesion,
                res.Strnombre,
                res.IntEducacion,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblUsuariosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblProfesiones res)
        {

            object resultado = new
            {
                res.IntIdProfesion,
                res.Strnombre,
                res.IntEducacion,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion
    }
}