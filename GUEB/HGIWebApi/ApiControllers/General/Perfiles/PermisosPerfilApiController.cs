using HGICtrlGeneral.Perfiles;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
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

namespace HGIWebApi.ApiControllers.General.Perfiles
{

    [Route("api/PermisosPorPerfil/{accion}")]
    public class PermisosPerfilApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.PermisosxPerfil;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Permisos };
        
        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConPermisosxPerfil; //Permiso Contabilidad
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomPermisosxPerfil;//Permiso Nomina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosPermisosxPerfil;//Permiso POS
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmPermisosxPerfil;//Permiso CRM
                    break;
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsPermisosxPerfil;//Permiso WMS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.PermisosxPerfil; //Permiso administrativo
                    break;

            }
        }
        #endregion

        #region Obtener
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Obtener(string perfil)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);


                Ctrl_PermisosPerfil _opciones = new Ctrl_PermisosPerfil(auth);

                var Lista_Opciones = _opciones.Consultar(perfil);


                if (Lista_Opciones == null)
                {
                    Lista_Opciones = _opciones.ConsultarOpcionesPorDefecto(perfil);
                }

                return Request.CreateResponse(HttpStatusCode.OK, Lista_Opciones);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion

        #region GestionarOpciones
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage GestionarOpciones(string Perfil, List<TblOpcXPerfil> opciones_Perfil)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);


                Ctrl_PermisosPerfil _opciones = new Ctrl_PermisosPerfil(auth);

                var Lista_Opciones = _opciones.GestionarOpciones(opciones_Perfil, Perfil);

                return Request.CreateResponse(HttpStatusCode.OK, Lista_Opciones);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Permisos/ObtenerPorPerfil")]
        public HttpResponseMessage ObtenerPorPerfil(string perfil, string opcion, string codigo_aplicativo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                List<string> opciones = new List<string>();
                opciones.Add(opcion);

                Ctrl_PermisosPerfil ctrl_PermisosPerfil = new Ctrl_PermisosPerfil(auth);
                List<PermisoPerfil> lista_permisos = ctrl_PermisosPerfil.ObtenerPorPerfil(perfil, opciones, codigo_aplicativo);

                return Request.CreateResponse(HttpStatusCode.OK, lista_permisos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Permisos/ObtenerPorUsuario")]
        public HttpResponseMessage ObtenerPorUsuario(string opcion_permiso, string codigo_aplicativo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                List<string> opciones = new List<string>();
                opciones.Add(opcion_permiso);

                Ctrl_Permisos ctrl_Permisos = new Ctrl_Permisos(auth);
                    List<PermisoUsuario> lista_permisos = ctrl_Permisos.ObtenerPorUsuario(auth.App_Usuario, opciones, false, codigo_aplicativo);

                return Request.CreateResponse(HttpStatusCode.OK, lista_permisos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

    }
}
