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
    public class MovimientoApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.AdminMovimiento;


        #region ImportarMovimiento
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Movimiento/Importar")]
        public HttpResponseMessage Importar(ObjGenerar obj_generar)
        {
            try
            {


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);

                string Mensaje = string.Empty;

                HGICtrlGeneral.Interfaz.Ctrl_Movimiento _Movimiento = new HGICtrlGeneral.Interfaz.Ctrl_Movimiento(auth);

                var Movimiento = _Movimiento.GuardarArchivo(obj_generar.archivo, obj_generar.opciones, Guid.NewGuid());

                ////Eliminar Archivo txt
                //var localFilePath = _Movimiento.ArchivoLog();


                //proceso_admin.ImportarMaestros(obj_generar.Actualiza, obj_generar.tabla_afectar, Movimiento, ref Mensaje);


                //Recomendacion: eliminar el archivo excel que se guardo en el server para el proceso de importacion, para que el server no se llene de Movimiento
                //Proceso realizado exitoso o no en la importacion, el archivo se elimina del servidor


                //Eliminar Archivo Excel
                //try
                //{
                //    FileInfo file = new FileInfo(Movimiento);
                //    file.Delete();
                //}
                //catch (Exception)
                //{

                //    throw new ApplicationException("No se pudo eliminar el archivo");

                //}


                ////Se obtiene ruta del log con el resultado de los registros que se importaron
                //string directorio = Path.GetDirectoryName(Movimiento);
                //string archivo_log = string.Format(@"{0}log.txt", auth.App_Usuario);
                //string ruta_log = string.Format(@"{0}\{1}", directorio, archivo_log);

                //if (File.Exists(ruta_log))
                //{

                //    var Movimientos = _Movimiento.RutaPublica();

                //    //Ademas se debe mostrar el mensaje(Mensaje) que retorna el proceso


                //    var ArchivoTxt = File.ReadAllText(localFilePath);

                //    ArchivoTxt.ToString();

                //    var TextoArchivo = "Importación exitosa";

                //    if (ArchivoTxt == "")
                //    {

                //        TextWriter Escribir = new StreamWriter(localFilePath);
                //        Escribir.WriteLineAsync(TextoArchivo);
                //        Escribir.Close();

                //    }

                //    return Request.CreateResponse(HttpStatusCode.OK, Mensaje);

                //}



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
            public string archivo { get; set; }
            public string opciones { get; set; }

        }


        #endregion

        //#region DescargarArchivo
        //[JwtAuthentication]
        //[HttpGet]
        //[Route("api/Movimiento/getfile")]
        //public HttpResponseMessage getfile()
        //{

        //    HttpResponseMessage result = null;
        //    //var localFilePath = HttpContext.Current.Server.MapPath("~/nmarinLog.txt");
        //    //var localFilePath = @"E:\Desarrollo\nmarin\TroncoHappgiParaMergeNatalia\HGIWebApi\Importar\1001244769\nmarinLog.txt";

        //    ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

        //    //HGICtrlGeneral.Interfaz.Ctrl_Movimiento _Movimiento = new HGICtrlGeneral.Interfaz.Ctrl_Movimiento(auth);

        //    //var localFilePath = _Movimiento.Descarga_ArchivoExcel();


        //    //if (!File.Exists(localFilePath))
        //    //{
        //    //    result = Request.CreateResponse(HttpStatusCode.Gone);
        //    //}
        //    //else
        //    //{
        //    //    // Serve the file to the client
        //    //    result = Request.CreateResponse(HttpStatusCode.OK);
        //    //    result.Content = new StreamContent(new FileStream(localFilePath, FileMode.Open, FileAccess.Read));
        //    //    result.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");

        //    //    var Archivo = string.Format("{0}Log.txt", auth.App_Usuario);

        //    //    result.Content.Headers.ContentDisposition.FileName = Archivo;
        //    //}

        //    //return result;
        //}







        //#endregion

    }
}
