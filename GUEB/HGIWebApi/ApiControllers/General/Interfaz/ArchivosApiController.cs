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

        #region ObtenerRuta
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Archivos/RutaArchivo")]
        public HttpResponseMessage RutaArchivo(string Archivo)
        {
            try
            {
                //ActualizarPermisoAplicacion();

                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                //var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

                //HGICtrlGeneral.Interfaz.Ctrl_Archivos _archivos = new HGICtrlGeneral.Interfaz.Ctrl_Archivos(auth);

                //Guid IdSeguridad = Guid.NewGuid();



                //var archivos = _archivos.GuardarArchivo(Archivo, file, IdSeguridad);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (ExcepcionHgi)
            {
                var MensajeResultado = "Debe seleccionar el archivo";

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        #region ImportarArchivos
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Archivos/Importar")]
        public HttpResponseMessage Importar(ObjGenerar obj_generar)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);

                string Mensaje = string.Empty;
                HGICtrlGeneral.Interfaz.Ctrl_Archivos _archivos = new HGICtrlGeneral.Interfaz.Ctrl_Archivos(auth);

                var archivos = _archivos.GuardarArchivo(obj_generar.tabla_afectar, obj_generar.ruta_archivo, Guid.NewGuid());

                proceso_admin.ImportarMaestros(obj_generar.Actualiza, obj_generar.tabla_afectar, archivos, ref Mensaje);


                //Recomendacion: eliminar el archivo excel que se guardo en el server para el proceso de importacion, para que el server no se llene de archivos
                //Proceso realizado exitoso o no en la importacion, el archivo se elimina del servidor
                //Eliminar Archivo
                try
                {
                    FileInfo file = new FileInfo(archivos);
                    file.Delete();
                }
                catch (Exception)
                {

                    throw new ApplicationException("No se pudo eliminar el archivo");

                }


                //Se obtiene ruta del log con el resultado de los registros que se importaron
                string directorio = Path.GetDirectoryName(archivos);
                string archivo_log = string.Format(@"{0}log.txt", auth.App_Usuario);
                string ruta_log = string.Format(@"{0}\{1}", directorio, archivo_log);

                if (File.Exists(ruta_log))
                {


                    //Se debe pasar el archivo txt que esta en el server a la ruta que tiene el cliente el excel original

                    var archivosTxt = _archivos.GuardarArchivoTXT(archivo_log);

                    string directorios = Path.GetDirectoryName(archivosTxt);
                    string archivo_logs = string.Format(@"{0}log.txt", auth.App_Usuario);
                    string ruta_logs = string.Format(@"{0}\{1}", directorios, archivo_logs);

                    //Retornar la ruta




                    var  archivoss = _archivos.RutaPublica();



                    //Ademas se debe mostrar el mensaje(Mensaje) que retorna el proceso
                    return Request.CreateResponse(HttpStatusCode.OK, Mensaje);


                    //Luego de ese mensaje, debe salir otra ventana diciendo al usuario que si quiere ver el archivo log(que se descargo en la ruta donde esta el excel original)
                }



                return Request.CreateResponse(HttpStatusCode.OK, Mensaje);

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


        public class ObjRespuesta
        {
            public string Archivoss { get; set; }
            public string Mensaje { get; set; }

        }




        #endregion

        #region DescargarArchivo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Archivos/getfile")]
        public HttpResponseMessage getfile()
        {
            ActualizarPermisoAplicacion();

            HttpResponseMessage result = null;
            //var localFilePath = HttpContext.Current.Server.MapPath("~/nmarinLog.txt");
            //var localFilePath = @"E:\Desarrollo\nmarin\TroncoHappgiParaMergeNatalia\HGIWebApi\Importar\1001244769\nmarinLog.txt";

            ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

            HGICtrlGeneral.Interfaz.Ctrl_Archivos _archivos = new HGICtrlGeneral.Interfaz.Ctrl_Archivos(auth);

            var localFilePath = _archivos.Descarga_ArchivoExcel();


            if (!File.Exists(localFilePath))
            {
                result = Request.CreateResponse(HttpStatusCode.Gone);
            }
            else
            {
                // Serve the file to the client
                result = Request.CreateResponse(HttpStatusCode.OK);
                result.Content = new StreamContent(new FileStream(localFilePath, FileMode.Open, FileAccess.Read));
                result.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");

                var Archivo = string.Format("{0}Log.txt", auth.App_Usuario);

                result.Content.Headers.ContentDisposition.FileName = Archivo;
            }

            return result;
        }







        #endregion

    }
}
