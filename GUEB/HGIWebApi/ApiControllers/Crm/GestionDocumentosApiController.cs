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
using System.IO;
using Newtonsoft.Json.Linq;

namespace HGIWebApi.ApiControllers
{
    [Route("api/GestionDocumentos/{action}")]
    public class GestionDocumentosApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmCasos;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblGestionDocumentos Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);


                //Guardamos registro
                TblGestionDocumentos tabla = _ctrl.Insertar(Objeto);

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

        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage InsertarNew(FormDataCollection form, int evento, string tercero, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);

                var values = form.Get("values");

                // Obtener datos formulario 
                string Archivo = JObject.Parse(values)["StrArchivo"].ToString();
                string NombreArchivo = JObject.Parse(values)["NombreArchivo"].ToString();

                var newRegistro = new TblGestionDocumentos();

                newRegistro.IntEvento = evento;
                newRegistro.StrTercero = tercero;
                newRegistro.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                newRegistro.IdSeguridad = Guid.NewGuid();

                JsonConvert.PopulateObject(values, newRegistro);

                string nombre_unico;

                if (Archivo == "data:application/octet-stream;base64,")
                {
                    nombre_unico = NombreArchivo;
                }
                else
                {
                    nombre_unico = newRegistro.IdSeguridad.ToString() + '_' + NombreArchivo;
                }

                ///Ruta del archivo debe ser en el servidor
                string RutaFisicaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
                RutaFisicaServicios = string.Format(@"{0}\files\casos\{1}\{2}", RutaFisicaServicios, tercero, evento);

                Cl_Directorio.CrearDirectorio(RutaFisicaServicios);

                var datos = newRegistro.StrArchivo.Split(',');

                byte[] bytes = Convert.FromBase64String(datos[1]);

                // Anexar archivo documento + transacción
                try
                {
                    // Crear archivo físicamente en el servidor
                    System.IO.FileStream stream = new FileStream(string.Format(@"{0}\{1}", RutaFisicaServicios, nombre_unico.Trim()), FileMode.CreateNew);

                    System.IO.BinaryWriter writer = new BinaryWriter(stream);
                    writer.Write(bytes, 0, bytes.Length);
                    writer.Close();

                    string RutaPublicaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublicaServicios");
                    RutaPublicaServicios = Path.Combine(RutaPublicaServicios, "files", "casos", tercero, evento.ToString(), nombre_unico.Trim()).Replace("\\", "/");

                    newRegistro.StrArchivo = string.Format("{0}", RutaPublicaServicios);

                    // Registrar info archivo en la BD
                    _ctrl.Add(newRegistro);

                    return Request.CreateResponse(HttpStatusCode.OK);
                }
                catch (Exception ex)
                {
                    string x = ex.Message;

                    //return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, string.Format("El archivo '{0}' ya existe.", NombreArchivo.Trim()));
                }
             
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
        public HttpResponseMessage Actualizar(TblGestionDocumentos Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);

                TblGestionDocumentos tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage ActualizarNew(FormDataCollection form, int evento, string tercero, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);


                var IdSeguridad = form.Get("key");

                var values = form.Get("values");

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);

                // Consultar archivo por medio del ID de seguridad
                TblGestionDocumentos archivo = _ctrl.ConsultarPorIdSeguridad(Guid.Parse(IdSeguridad));

                if (archivo == null)
                {
                    throw new ApplicationException("No se encontro registro");
                }

                JsonConvert.PopulateObject(values, archivo);

                try
                {
                    // Invocar método para eliminar anexo
                    EliminarNew(form, tercero, evento);

                    // Invocar método para insertar nuevo anexo
                    InsertarNew(form, evento, tercero);
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                }

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage Eliminar(int codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);

                TblGestionDocumentos tabla = _ctrl.Consultar(codigo_ctrl);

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

        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage EliminarNew(FormDataCollection form, string tercero, int evento)
        {
            // Obtener ID de seguridad anexo
            var IdSeguridad = form.Get("key");

            // Validar datos vacíos
            if (string.IsNullOrEmpty(IdSeguridad))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el archivo porque no se recibió el ID del anexo.");
            }

            try
            {
                // Validar permisos
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                // Instanciar objeto
                Ctrl_GestionDocumentos _archivo = new Ctrl_GestionDocumentos(auth);

                // Consultar archivo por medio del ID de seguridad
                TblGestionDocumentos archivo = _archivo.ConsultarPorIdSeguridad(Guid.Parse(IdSeguridad));

                //Ruta del archivo debe ser en el servidor
                string RutaFisicaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
                RutaFisicaServicios = string.Format(@"{0}\files\casos\{1}\{2}", RutaFisicaServicios, tercero, evento);

                string url = archivo.StrArchivo;

                // Crear un objeto Uri para manejar la URL
                Uri uri = new Uri(url);

                // Obtener el pathname (la parte de la ruta) de la URL
                string path = uri.AbsolutePath;

                // Decodificar la ruta para manejar caracteres especiales y espacios
                string decodedPath = Uri.UnescapeDataString(path);

                // Extraer el nombre del archivo usando System.IO.Path
                string nombreArchivo = System.IO.Path.GetFileName(decodedPath);

                var filePath = string.Format(@"{0}\{1}", RutaFisicaServicios, nombreArchivo.Trim(), IdSeguridad);


                // Eliminar archivo físico anexo
                if (File.Exists(filePath))  // Validar si el archivo existe
                {
                    // Eliminar archivo
                    File.Delete(filePath);
                }

                // Invocar método para eliminar en BD
                _archivo.Eliminar(archivo);

                return Request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception e)
            {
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

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);

                List<TblGestionDocumentos> datos = _ctrl.Consultar();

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

        private static string GetMimeType(string extension)
        {
            switch (extension.ToLower())
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".bmp":
                    return "image/bmp";
                case ".pdf":
                    return "application/pdf";
                case ".doc":
                case ".docx":
                    return "application/msword";
                case ".xls":
                case ".xlsx":
                    return "application/vnd.ms-excel";
                case ".txt":
                    return "text/plain";
                // Añade más casos según sea necesario
                default:
                    return "application/octet-stream"; // Tipo por defecto si no se encuentra una coincidencia
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarSeguridad(Guid IdSeguridad, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_GestionDocumentos _ctrl = new Ctrl_GestionDocumentos(auth);

                TblGestionDocumentos datos = _ctrl.ConsultarSeguridad(IdSeguridad);

                string url = datos.StrArchivo;

                // Crear un objeto Uri para manejar la URL
                Uri uri = new Uri(url);

                // Obtener el pathname (la parte de la ruta) de la URL
                string path = uri.AbsolutePath;

                // Decodificar la ruta para manejar caracteres especiales y espacios
                string decodedPath = Uri.UnescapeDataString(path);

                // Extraer el nombre del archivo usando System.IO.Path
                string nombreArchivo = System.IO.Path.GetFileName(decodedPath);

                // Extraer la extensión del archivo usando System.IO.Path
                string extensionArchivo = System.IO.Path.GetExtension(decodedPath);

                // Determinar el tipo de archivo basado en la extensión
                string tipoArchivo = GetMimeType(extensionArchivo);

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    StrArchivo = nombreArchivo,
                    tipoArchivo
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int evento, string tercero, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_GestionDocumentos _objeto = new Ctrl_GestionDocumentos(auth);
                var resultado = _objeto.Obtener(loadOptions, evento, tercero);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int evento, string tercero, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_GestionDocumentos _objeto = new Ctrl_GestionDocumentos(auth);
                var resultado = _objeto.Obtener(loadOptions, evento, tercero);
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
        /// <param name="result">Lista de TblGestionDocumentos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblGestionDocumentos> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntId,
                res.IntEmpresa,
                res.StrDocumento,
                res.DatFecha,
                res.StrClaseDoc,
                res.StrTipoDoc,
                res.StrTercero,
                res.StrProducto,
                res.StrEmpleado,
                res.StrArchivo,
                res.IdSeguridad,
                res.IntEvento,
                res.IntTransaccion,
                res.IntDocumento,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblGestionDocumentos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblGestionDocumentos res)
        {

            object resultado = new
            {
                res.IntId,
                res.IntEmpresa,
                res.StrDocumento,
                res.DatFecha,
                res.StrClaseDoc,
                res.StrTipoDoc,
                res.StrTercero,
                res.StrProducto,
                res.StrEmpleado,
                res.StrArchivo,
                res.IdSeguridad,
                res.IntEvento,
                res.IntTransaccion,
                res.IntDocumento,
            };

            return resultado;
        }

        #endregion



    }

}
