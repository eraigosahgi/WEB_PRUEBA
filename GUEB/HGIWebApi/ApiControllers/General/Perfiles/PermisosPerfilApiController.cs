using HGICtrlGeneral.Perfiles;
using HGICtrlGeneral.Usuarios;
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

namespace HGIWebApi.ApiControllers.General.Perfiles
{

    [Route("api/PermisosPorPerfil/{accion}")]
    public class PermisosPerfilApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.PermisosxPerfil;

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 25:
                    CodigoOpcion = CodigosPermisos.NomPermisosxPerfil;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.PermisosxPerfil; //Permiso administrativo
                    break;
                case 24:
                    CodigoOpcion = CodigosPermisos.ConPermisosxPerfil; //Permiso Contabilidad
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

                var Lista_Opciones = _opciones.ObtenerPorPerfil(perfil);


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
        public HttpResponseMessage GestionarOpciones( string perfil, List<TblOpcXPerfil> opciones_Perfil)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);


                Ctrl_PermisosPerfil _opciones = new Ctrl_PermisosPerfil(auth);

                var Lista_Opciones = _opciones.CrearOpciones(perfil, opciones_Perfil);

                return Request.CreateResponse(HttpStatusCode.OK, Lista_Opciones);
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
