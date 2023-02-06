using HGICtrlGeneral.Movimientos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using Newtonsoft.Json.Linq;
using DevExpress.DataProcessing;
using DevExpress.Utils.Extensions;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocumentosAnexosApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Documentos;

        #region Archivo físico
        // Obtener peso
        private int GetOriginalLengthInBytes(string base64string)
        {
            if (string.IsNullOrEmpty(base64string)) { return 0; }

            var characterCount = base64string.Length;
            var paddingCount = base64string.Substring(characterCount - 2, 2).Count(c => c == '=');
            return (3 * (characterCount / 4)) - paddingCount;
        }

        // Convertir bytes a megabytes
        static double ConvertBytesToMegabytes(long bytes)
        {
            return (bytes / 1024f) / 1024f;
        }

        // Convertir kilobytes a megabytes
        static double ConvertKilobytesToMegabytes(long kilobytes)
        {
            return kilobytes / 1024f;
        }
        #endregion

        #region Cargar anexo
        // POST: api/DocumentosAnexos
        [JwtAuthentication]
		[HttpPost]
		[Route("api/DocumentosAnexos/SubirAnexo")]
		public HttpResponseMessage SubirAnexo(string transaccion, int documento, string descripcion)
		{
			try
			{

				if (string.IsNullOrEmpty(descripcion))
				{
					throw new ApplicationException("Debe colocar la descripcion del anexo");
				}

				////ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				var idempresa = auth.App_Parametros.UsuarioCodigoEmpresa;


				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");



				//if (id_anexo == 0)
				//{
				//    throw new ApplicationException("Debe seleccionar el archivo");
				//}

				Ctrl_DocumentosAnexos _Ctrl = new Ctrl_DocumentosAnexos(auth);

				var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

				string ruta_final = string.Format("{0}\\Anexos\\{1}", ruta_fisica, file.FileName);
				if (file != null && file.ContentLength > 0)
				{

					TblDocumentosAnexos docanex = new TblDocumentosAnexos();

					docanex.IntEmpresa = idempresa;
					docanex.IntTransaccion = transaccion;
					docanex.IntDocumento = documento;
					docanex.StrDescripcion = descripcion;
					docanex.IdSeguridad = Guid.NewGuid();
					docanex.StrArchivo = file.FileName;

					try
					{
						_Ctrl.Add(docanex);
					}
					catch (Exception)
					{
						throw new ApplicationException("Archivo ya existe");
					}

					file.SaveAs(ruta_final);

				}
				else
				{
					throw new ApplicationException("Debe seleccionar el archivo");
				}

				return Request.CreateResponse(HttpStatusCode.OK, "");
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}
		#endregion

		#region Consultar
		// GET: api/DocumentosAnexos
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosAnexos/Consultar")]
		public HttpResponseMessage Consultar(string transaccion, int documento, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_DocumentosAnexos _ctrl = new Ctrl_DocumentosAnexos(auth);

				List<TblDocumentosAnexos> listaAnexos = _ctrl.Consultar(transaccion, documento);

				string ruta_servicio = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublicaServicios");

				var resultado = listaAnexos.Select(item => new
				{
					item.IdSeguridad,
					item.IntEmpresa,
					item.IntTransaccion,
					item.IntDocumento,
					item.StrDescripcion,
					StrArchivo = string.Format("{0}/Anexos/{1}", ruta_servicio, item.StrArchivo),
					nombre_archivo = item.StrArchivo
				});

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
		#endregion

		//// GET: api/LineaApi
		//[JwtAuthentication]
		//[HttpGet]
		//[Route("api/MovimientoBancario/ConsultarPorCodigo")]
		//public HttpResponseMessage ConsultarPorCodigo(string codigo)
		//{
		//	try
		//	{
		//		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

		//		Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

		//		TblForPagos MovimientoBancario = _MovimientoBancario.Consultar(codigo);

		//		var resultado = new
		//		{
		//			auth.App_Opcion_Usuario.Ingresar,
		//			auth.App_Opcion_Usuario.Editar,
		//			auth.App_Opcion_Usuario.Eliminar,
		//			auth.App_Opcion_Usuario.Imprimir,
		//			Datos = Convertir(MovimientoBancario)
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
		//#endregion

		#region Insertar
		[JwtAuthentication]
		[Route("api/DocumentosAnexos/Insertar")]
		[HttpPost]
		public HttpResponseMessage Insertar(FormDataCollection form)
		{
			var values = form.Get("values");

            // Obtener datos formulario 
            string IntTransaccion = JObject.Parse(values)["IntTransaccion"].ToString();
            string IntDocumento = JObject.Parse(values)["IntDocumento"].ToString();
            string StrDescripcion = JObject.Parse(values)["StrDescripcion"].ToString();
            string StrArchivo = JObject.Parse(values)["StrArchivo"].ToString();

            string StrNombreArchivo = JObject.Parse(values)["StrNombreArchivo"].ToString();
            string StrTipoArchivo = JObject.Parse(values)["StrTipoArchivo"].ToString();

            /**
             * Validar datos vacíos
             */
            // La Transacción
            if (string.IsNullOrEmpty(IntTransaccion))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo anexar el archivo porque no envió la transacción.");
            }

            // El Documento
            if (string.IsNullOrEmpty(IntDocumento))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo anexar el archivo porque no envió el documento.");
            }

            // La Descripción
            if (string.IsNullOrEmpty(StrDescripcion))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo anexar el archivo porque no le agregó una descripción.");
            }

            // El Archivo
            //if (file != null && file.ContentLength > 0){}
            if (string.IsNullOrEmpty(StrArchivo))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo anexar el archivo porque no envió ningún archivo.");
            }

            /**
             * Validar tipo de archivo
             */
            // Formatos aceptados: Words, PDF e impagenes.
            if ( !StrTipoArchivo.Equals("image/png") && !StrTipoArchivo.Equals("image/jpeg") && !StrTipoArchivo.Equals("application/msword") && !StrTipoArchivo.Equals("application/pdf"))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "Tipo de archivo no permitido.");
            }

            /**
             * Validar peso archivo
             * Peso máximo permitido: 2MB
             */
            // Obtener peso archivo
            var base64String = StrArchivo.Split(',');
            var pesoArchivoBytes = GetOriginalLengthInBytes(base64String[1].ToString());

            // Convertir peso archivo de bytes a megabytes.
            double pesoArchivoMega = ConvertBytesToMegabytes(pesoArchivoBytes);

            // Validar peso archivo
            if (pesoArchivoMega > 2)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "El archivo supera el peso máximo permitido.");
            }

            // 
            var newDocumentosAnexos = new TblDocumentosAnexos();
			JsonConvert.PopulateObject(values, newDocumentosAnexos);

            // Validar permisos
			ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

            // Obtener ruta física anexos
			string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
			string ruta_final = string.Format("{0}\\Anexos\\{1}", ruta_fisica, "");

            // Instanciar objeto Anexo
            Ctrl_DocumentosAnexos _Ctrl = new Ctrl_DocumentosAnexos(auth);

			newDocumentosAnexos.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
			newDocumentosAnexos.IdSeguridad = Guid.NewGuid();

			var datos = newDocumentosAnexos.StrArchivo.Split(',');

			byte[] bytes = Convert.FromBase64String(datos[1]);

            // Anexar archivo documento + transacción
            try
            {
                // Crear archivo físicamente en el servidor
                //System.IO.FileStream stream = new FileStream(string.Format(@"{0}\{1}.pdf", ruta_final,newDocumentosAnexos.StrDescripcion.Trim()), FileMode.CreateNew);
                System.IO.FileStream stream = new FileStream(string.Format(@"{0}\{1}", ruta_final, StrNombreArchivo.Trim()), FileMode.CreateNew);

                System.IO.BinaryWriter writer = new BinaryWriter(stream);
                writer.Write(bytes, 0, bytes.Length);
                writer.Close();

                //newDocumentosAnexos.StrArchivo = string.Format("{0}.pdf", newDocumentosAnexos.StrDescripcion.Trim());
                newDocumentosAnexos.StrArchivo = string.Format("{0}", StrNombreArchivo.Trim());

                // Registrar info archivo en la BD
                _Ctrl.Add(newDocumentosAnexos);
            } catch (Exception ex) {
                string x = ex.Message;

                //return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, string.Format("El archivo '{0}' ya existe.", StrNombreArchivo.Trim()));
            }

            return Request.CreateResponse(HttpStatusCode.Created);
            //return Request.CreateResponse(HttpStatusCode.OK, string.Format("Archivo {0} anexado corretamente al documento {2} de la transacción {1}.", StrNombreArchivo.Trim(), IntTransaccion.Trim(), IntDocumento.Trim()));
        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosAnexos/Actualizar")]
        public HttpResponseMessage Actualizar(FormDataCollection form)
        {

            // Obtener ID de seguridad anexo
            var IdSeguridad = form.Get("key");

            // Obtener datos formulario
            var data_form = form.Get("values");
            string IntTransaccion = JObject.Parse(data_form)["IntTransaccion"].ToString();
            string IntDocumento = JObject.Parse(data_form)["IntDocumento"].ToString();
            string StrDescripcion = JObject.Parse(data_form)["StrDescripcion"].ToString();
            string StrArchivo = JObject.Parse(data_form)["StrArchivo"].ToString();

            string StrNombreArchivo = JObject.Parse(data_form)["StrNombreArchivo"].ToString();
            string StrTipoArchivo = JObject.Parse(data_form)["StrTipoArchivo"].ToString();

            /**
             * Validar datos vacíos
             */
            // La Transacción
            if (string.IsNullOrEmpty(IntTransaccion))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La transacción es requerida.");
            }

            // El Documento
            if (string.IsNullOrEmpty(IntDocumento))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "El documento es requerido.");
            }

            // La Descripción
            if (string.IsNullOrEmpty(StrDescripcion))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La descripción es requerida.");
            }

            // El Archivo
            //if (file != null && file.ContentLength > 0){}
            if (string.IsNullOrEmpty(StrArchivo))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "El archivo es requerido.");
            }

            /**
             * Validar tipo de archivo
             */
            // Formatos aceptados: Words, PDF e impagenes.
            if (!StrTipoArchivo.Equals("image/png") && !StrTipoArchivo.Equals("image/jpeg") && !StrTipoArchivo.Equals("application/msword") && !StrTipoArchivo.Equals("application/pdf"))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "Tipo de archivo no permitido.");
            }

            /**
             * Validar peso archivo
             * Peso máximo permitido: 2MB
             */
            // Obtener peso archivo
            var base64String = StrArchivo.Split(',');
            var pesoArchivoBytes = GetOriginalLengthInBytes(base64String[1].ToString());

            // Convertir peso archivo de bytes a megabytes.
            double pesoArchivoMega = ConvertBytesToMegabytes(pesoArchivoBytes);

            // Validar peso archivo
            if (pesoArchivoMega > 2)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "El archivo supera el máximo peso permitido.");
            }

            /**
             * Validar si archivo existe
             */
            // Obtener ruta física anexo
            string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
            string ruta_final = string.Format("{0}Anexos\\{1}", ruta_fisica, "");
            var filePath = string.Format(@"{0}{1}", ruta_final, StrNombreArchivo);

            // Detener ejecución si el archivo existe
            if (File.Exists(filePath))  // Validar si el archivo existe
            {
                // Retornar mensaje
                return Request.CreateResponse(HttpStatusCode.InternalServerError, string.Format("El archivo '{0}' ya existe.", StrNombreArchivo));
            }

            // Actualizar anexo
            try
            {
                // Invocar método para eliminar anexo
                Eliminar(form);

                // Invocar método para insertar nuevo anexo
                Insertar(form);

                // Validar permisos
                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                // Instanciar objeto Anexo
                //Ctrl_DocumentosAnexos _documentoAnexo = new Ctrl_DocumentosAnexos(auth);

                // Consultar anexo por medio del ID de seguridad
                //TblDocumentosAnexos documentoAnexo = _documentoAnexo.ConsultarPorIdSeguridad(Guid.Parse(IdSeguridad));

                // Obtener ruta física anexo
                //string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
                //string ruta_final = string.Format("{0}Anexos\\{1}", ruta_fisica, "");
                //var filePath = string.Format(@"{0}{1}", ruta_final, documentoAnexo.StrArchivo.Trim());

                // Eliminar archivo físico anexo si existe
                //if (File.Exists(filePath))  // Validar si el archivo existe
                //{
                //    // Eliminar archivo
                //    File.Delete(filePath);
                //}

                // Crear archivo físico en el servidor del nuevo anexo
                //System.IO.FileStream stream = new FileStream(string.Format(@"{0}\{1}", ruta_final, StrNombreArchivo.Trim()), FileMode.CreateNew);

                // Convertir archivo en base64 a arreglo de bytes
                //byte[] anexoBytes = Convert.FromBase64String(base64String[1]);

                //System.IO.BinaryWriter writer = new BinaryWriter(stream);
                //writer.Write(anexoBytes, 0, anexoBytes.Length);
                //writer.Close();

                // Actualizar instancia anexo con los nuevos datos
                //documentoAnexo.StrDescripcion = StrDescripcion;
                //documentoAnexo.StrArchivo = string.Format("{0}", StrNombreArchivo.Trim());

                // Invocar método para actualizar datos anexo en BD
                // _documentoAnexo.Actualizar(documentoAnexo);

                //Respuesta correcta
                //return Request.CreateResponse(HttpStatusCode.OK, IdSeguridad);
                return Request.CreateResponse(HttpStatusCode.OK);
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
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DocumentosAnexos/Eliminar")]
        //public HttpResponseMessage Eliminar(Guid IdSeguridad)
        public HttpResponseMessage Eliminar(FormDataCollection form)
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

                // Instanciar objeto Anexo
                Ctrl_DocumentosAnexos _documentoAnexo = new Ctrl_DocumentosAnexos(auth);

                // Consultar anexo por medio del ID de seguridad
                TblDocumentosAnexos documentoAnexo = _documentoAnexo.ConsultarPorIdSeguridad(Guid.Parse(IdSeguridad));

                // Obtener ruta física anexo
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
                string ruta_final = string.Format("{0}Anexos\\{1}", ruta_fisica, "");
                var filePath = string.Format(@"{0}{1}", ruta_final, documentoAnexo.StrArchivo.Trim());

                // Eliminar archivo físico anexo
                if (File.Exists(filePath))  // Validar si el archivo existe
                {
                    // Eliminar archivo
                    File.Delete(filePath);
                }

                // Invocar método para eliminar anexo en BD
                _documentoAnexo.Eliminar(documentoAnexo);

                return Request.CreateResponse(HttpStatusCode.OK, "OK");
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
        #endregion

        //#region Convertir
        //private static object Convertir(TblForPagos d)
        //{

        //	object resultado = new
        //	{
        //		d.IntTipoRecibo,
        //		d.IntRecibo,
        //		d.IntRegistro,
        //		d.IntForPago,
        //		d.StrBanco,
        //		d.StrDocumento,
        //		d.IntValor,
        //		d.IntSaldo,
        //		d.IntConciliado,
        //		d.IntNaturaleza,
        //		d.StrCaja,
        //		d.IntTurno

        //	};
        //	return resultado;
        //}
        //#endregion
    }
}