using HGICtrlGeneral.Administrativo;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Interfaz
{
    public class ArchivosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.AdminArchivos;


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
                    CodigoOpcion = CodigosPermisos.NomArchivos;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.AdminArchivos; //Permiso administrativo
                    break;
                case 24:
                    CodigoOpcion = CodigosPermisos.ConArchivos; //Permiso Contabilidad
                    break;
            }
        }
        #endregion

        //#region ObtenerRuta
        //[JwtAuthentication]
        //[HttpPost]
        //[Route("api/Archivos/RutaArchivo")]
        //public HttpResponseMessage RutaArchivo(string Archivo)
        //{
        //    try
        //    {
        //        ActualizarPermisoAplicacion();

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

        //        var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

        //        HGICtrlGeneral.Interfaz.Ctrl_Archivos _archivos = new HGICtrlGeneral.Interfaz.Ctrl_Archivos(auth);

        //        Guid IdSeguridad = Guid.NewGuid();



        //        var archivos = _archivos.GuardarArchivo(Archivo, file, IdSeguridad);

        //        //Respuesta correcta
        //        return Request.CreateResponse(archivos);

        //    }
        //    catch (ExcepcionHgi)
        //    {
        //        var MensajeResultado = "Debe seleccionar el archivo";

        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, MensajeResultado);
        //    }
        //    catch (Exception e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }
        //}
        //#endregion

        #region ImportarArchivos
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Archivos/Importar")]
        public HttpResponseMessage Importar(ObjGenerar obj_generar)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);

                string Mensaje = string.Empty;
                HGICtrlGeneral.Interfaz.Ctrl_Archivos _archivos = new HGICtrlGeneral.Interfaz.Ctrl_Archivos(auth);
                var archivos = _archivos.GuardarArchivo(obj_generar.tabla_afectar, obj_generar.ruta_archivo, Guid.NewGuid());

                proceso_admin.ImportarMaestros(obj_generar.Actualiza, obj_generar.tabla_afectar, archivos, ref Mensaje);

                //Eliminar Archivo
                try
                {

                }
                catch (Exception)
                {
                }
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, "Documento Activado");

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

        public class ObjGenerar
        {
            public bool Actualiza { get; set; }
            public string tabla_afectar { get; set; }
            public string ruta_archivo { get; set; }
        }


        #endregion


    }
}
