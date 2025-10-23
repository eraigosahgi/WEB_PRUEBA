using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Configuracion;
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
using HGICtrlUtilidades.Enumerables.DatosFijos;
using WebApi.Jwt.Filters;
using System.Drawing;
using HGICtrlUtilidades.Objetos.Generales;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral;
using System.Data;
using System.IO;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocumentosElectronicosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.FacturaE;
		private string CodigoOpcionAdquiriente = CodigosPermisos.AdquirienteFE;
        private string CodigoOpcionDIAN = CodigosPermisos.DIAN;


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{

				case 26:
					CodigoOpcion = CodigosPermisos.PosFacturaE;//Permiso POS
					CodigoOpcionAdquiriente = CodigosPermisos.PosAdquirienteFE;//Permiso POS
                    CodigoOpcionDIAN = CodigosPermisos.PosDian;//Permiso POS
                    break;
				default:
					CodigoOpcion = CodigosPermisos.FacturaE; //Permiso administrativo
					CodigoOpcionAdquiriente = CodigosPermisos.AdquirienteFE;
                    CodigoOpcionDIAN = CodigosPermisos.DIAN;

                    break;
			}
		}


		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ConsultarPendientes")]
		public HttpResponseMessage ConsultarPendientes(string codigo_transaccion)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<TblFacturaE> documentos = _documento.ConsultarPendientes(codigo_transaccion);

				object resultado;
				//Resultado de validación con permisos
				resultado = documentos.Select(d => new
				{
					d.IntEnviar,
					d.IntTransaccion,
					d.IntDocumento,
					d.TblDocumentos.DatFecha,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.TblDocumentos.TblTerceros.StrMailFE,
					Strmensaje = (string.IsNullOrEmpty(d.Strmensaje)) ? string.Empty : d.Strmensaje,
					d.TblDocumentos.IntNeto,
					d.IdSeguridad,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});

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
		[HttpPut]
		[Route("api/DocumentosElectronicos/Enviar_List_FE")]
		public HttpResponseMessage Enviar_List_FE(string id_transaccion, List<Guid> list_doc_idSeguridad)
		{

			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<TblFacturaE> documentos = _documento.Enviar_FE(list_doc_idSeguridad, id_transaccion);


				//Generamos respuesta de la petición
				//Resultado de validación con permisos
				var resultado = documentos.Select(d => new
				{
					d.IntEnviar,
					d.IntTransaccion,
					d.IntDocumento,
					d.TblDocumentos.DatFecha,
					d.DatFechaProceso,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.TblDocumentos.TblTerceros.StrMailFE,
					d.Strmensaje,
					d.TblDocumentos.IntNeto,
					d.IdSeguridad,
					d.IntProceso,
					d.IntEstado,
					descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
					d.StrRutaPDF,
					d.StrRutaXML,
					d.StrUrlAuditoria,
					Enviado = (d.IntProceso > 7 && d.IntProceso < 92 || d.IntEstado > EstadoFacturaE.Recibido.GetHashCode()) ? true : false,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		/// <summary>
		/// Proceso de envio manual para documento aplicativos 23 y 26
		/// </summary>
		/// <param name="id_transaccion"></param>
		/// <param name="list_doc_idSeguridad"></param>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosElectronicos/Enviar_List_FE_Doc")]
        public HttpResponseMessage Enviar_List_FE_Doc(string id_transaccion, List<Guid> list_doc_idSeguridad)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionDIAN, true, Crud.Consultar, User);

                Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

                List<TblFacturaE> documentos = _documento.Enviar_FE(list_doc_idSeguridad, id_transaccion);


                //Generamos respuesta de la petición
                //Resultado de validación con permisos
                var resultado = documentos.Select(d => new
                {
                    d.IntEnviar,
                    d.IntTransaccion,
                    d.IntDocumento,
                    d.TblDocumentos.DatFecha,
                    d.DatFechaProceso,
                    d.DatFechaEnvio,
                    d.TblDocumentos.StrTercero,
                    d.TblDocumentos.TblTerceros.StrNombre,
                    d.TblDocumentos.TblTerceros.StrMailFE,
                    d.Strmensaje,
                    d.TblDocumentos.IntNeto,
                    d.IdSeguridad,
                    d.IntProceso,
                    d.IntEstado,
                    descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
                    d.StrRutaPDF,
                    d.StrRutaXML,
                    d.StrUrlAuditoria,
                    Enviado = (d.IntProceso > 7 && d.IntProceso < 92 || d.IntEstado > EstadoFacturaE.Recibido.GetHashCode()) ? true : false,
                    Permiso = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                    }
                });
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        /// <summary>
        /// Proceso de envio manual a la dian para punto de venta
        /// </summary>
        /// <param name="id_transaccion"></param>
        /// <param name="list_doc_idSeguridad"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosElectronicos/Enviar_List_FE_Pos")]
        public HttpResponseMessage Enviar_List_FE_Pos(string id_transaccion, List<Guid> list_doc_idSeguridad)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.PosDianPuntoVenta, true, Crud.Consultar, User);

                Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

                List<TblFacturaE> documentos = _documento.Enviar_FE(list_doc_idSeguridad, id_transaccion);


                //Generamos respuesta de la petición
                //Resultado de validación con permisos
                var resultado = documentos.Select(d => new
                {
                    d.IntEnviar,
                    d.IntTransaccion,
                    d.IntDocumento,
                    d.TblDocumentos.DatFecha,
                    d.DatFechaProceso,
                    d.DatFechaEnvio,
                    d.TblDocumentos.StrTercero,
                    d.TblDocumentos.TblTerceros.StrNombre,
                    d.TblDocumentos.TblTerceros.StrMailFE,
                    d.Strmensaje,
                    d.TblDocumentos.IntNeto,
                    d.IdSeguridad,
                    d.IntProceso,
                    d.IntEstado,
                    descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
                    d.StrRutaPDF,
                    d.StrRutaXML,
                    d.StrUrlAuditoria,
                    Enviado = (d.IntProceso > 7 && d.IntProceso < 92 || d.IntEstado > EstadoFacturaE.Recibido.GetHashCode()) ? true : false,
                    Permiso = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                    }
                });
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        /// <summary>
        /// Método para envió de documentos a facturación electronica, con validación de tipo de documento electrónico
        /// </summary>
        /// <param name="id_transaccion">código de la transacción del documento</param>
        /// <param name="doc_idSeguridad">id de seguridad del documento</param>
        /// <returns></returns>
        [JwtAuthentication]
		[HttpPut]
		[Route("api/DocumentosElectronicos/Enviar_FE")]
		public HttpResponseMessage Enviar_List_FE(string id_transaccion, string doc_idSeguridad, int formato_FE = 0)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<Guid> list_doc_idSeguridad = new List<Guid>();
				list_doc_idSeguridad.Add(new Guid(doc_idSeguridad));

				List<TblFacturaE> documentos = _documento.Enviar_FE(list_doc_idSeguridad, id_transaccion, true, formato_FE);

				var resultado = documentos.Select(d => new
				{
					d.IntEnviar,
					d.IntTransaccion,
					d.IntDocumento,
					d.TblDocumentos.DatFecha,
					d.DatFechaProceso,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.TblDocumentos.TblTerceros.StrMailFE,
					d.Strmensaje,
					d.TblDocumentos.IntNeto,
					d.IdSeguridad,
					d.IntProceso,
					d.IntEstado,
					descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
					d.StrRutaPDF,
					d.StrRutaXML,
					d.StrUrlAuditoria,
					Enviado = (d.IntProceso > 7 && d.IntProceso < 92 || d.IntEstado > EstadoFacturaE.Recibido.GetHashCode()) ? true : false,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}




		//[JwtAuthentication]
		//[HttpGet]
		//[Route("api/DocumentosElectronicos/ObtenerDocumento")]
		//public HttpResponseMessage ObtenerDocumento(Guid id_documento, string id_transaccion)
		//{

		//	try
		//	{
		//		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

		//		Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

		//		Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);
		//		TblTransacciones transaccion = _transaccion.Consultar(id_transaccion);

		//		string ruta_plataforma = string.Empty;
		//		var resultado = _documento.ObtenerDocumentoVistaPrevia(id_documento, transaccion, out ruta_plataforma);

		//		ObjetoVistaPrevia Config = new ObjetoVistaPrevia();

		//		Config.color = Color.Red;
		//		Config.texto = "DOCUMENTO SIN VALIDAR POR LA DIAN";
		//		Config.codigo_formato = 1;
		//		Config.marca_de_agua = true;
		//		Config.tipo_documento = (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaCredito.GetHashCode() && transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaDebito.GetHashCode()) ? TipoDocumentoElectronico.Factura.GetHashCode() : transaccion.IntTipoDocumentoElectronico;

		//		var Resultado = new { Documento = Cl_Seguridad.EncriptarObjeto(JsonConvert.SerializeObject(resultado)), Configuracion = Cl_Seguridad.EncriptarObjeto(JsonConvert.SerializeObject(Config)), Ruta_Plataforma = ruta_plataforma };

		//		//Respuesta correcta
		//		return Request.CreateResponse(HttpStatusCode.OK, Resultado);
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




		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ObtenerDocumento")]
		public HttpResponseMessage ObtenerDocumento(Guid id_documento, string id_transaccion, string token, string ruta_servicio)
		{

			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

				Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);
				TblTransacciones transaccion = _transaccion.Consultar(id_transaccion);

				Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
				TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_Terceros _obligado = new Ctrl_Terceros(auth);
				TblTerceros obligado = _obligado.Consultar(empresa.StrNit);

				if (obligado == null)
				{
					throw new Exception(string.Format("No se encontró información del obligado a Facturar con la identificacion: {0}", empresa.StrNit));
				}

				PeticionVistaPrevia Config = new PeticionVistaPrevia();

				Config.documento = id_documento;
				Config.id_transaccion = id_transaccion;
				Config.token = token;
				Config.ruta_servicio = ruta_servicio;
				Config.tipo_documento = (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaCredito.GetHashCode() && transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaDebito.GetHashCode()) ? TipoDocumentoElectronico.Factura.GetHashCode() : transaccion.IntTipoDocumentoElectronico;
				Config.color = Color.Red;
				Config.texto = "DOCUMENTO SIN VALIDAR POR LA DIAN";
				Config.codigo_formato = transaccion.IntFormatoFactura;
				Config.marca_de_agua = true;

				//Se valida que el documento tenga detalles para no enviar la petición a la plataforma de vista previa
				var documentos = _documento.ConsultarPorCodigo(id_documento);
				if (documentos.TblDetalleDocumentos.Count() == 0)
					throw new Exception("No se encontraron datos en el detalle.");

				var Resultado = new { Documento = Cl_Seguridad.EncriptarObjeto(JsonConvert.SerializeObject(Config)), Ruta_Plataforma = _documento.ObtenerRutaVistaPrevia(transaccion) };

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, Resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		public class PeticionVistaPrevia
		{
			public Guid documento { get; set; }
			public string id_transaccion { get; set; }
			public string token { get; set; }
			public string ruta_servicio { get; set; }
			public int tipo_documento { get; set; }
			public Color color { get; set; }
			public string texto { get; set; }
			public int codigo_formato { get; set; }
			public bool marca_de_agua { get; set; }


		}



		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ObtenerDocumentoPI")]
		public HttpResponseMessage ObtenerDocumentoPI(Guid id_documento, string id_transaccion)
		{

			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

				Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);
				TblTransacciones transaccion = _transaccion.Consultar(id_transaccion);

				string ruta_plataforma = string.Empty;

				int tipo_documento = transaccion.IntTipoDocumentoElectronico;

				switch (tipo_documento)
				{
					case 1:
					case 4:
					case 5:
					case 7:
						HGInetFeAPI.ServicioFactura.Factura factura = _documento.ObtenerDocumentoVistaPrevia(id_documento, transaccion, out ruta_plataforma);
						return Request.CreateResponse(HttpStatusCode.OK, factura);
					case 2:
						HGInetFeAPI.ServicioNotaDebito.NotaDebito nota_debito = _documento.ObtenerDocumentoVistaPrevia(id_documento, transaccion, out ruta_plataforma);
						return Request.CreateResponse(HttpStatusCode.OK, nota_debito);
					case 3:
					case 8:
						HGInetFeAPI.ServicioNotaCredito.NotaCredito nota_credito = _documento.ObtenerDocumentoVistaPrevia(id_documento, transaccion, out ruta_plataforma);
						return Request.CreateResponse(HttpStatusCode.OK, nota_credito);

					default:
						factura = _documento.ObtenerDocumentoVistaPrevia(id_documento, transaccion, out ruta_plataforma);
						return Request.CreateResponse(HttpStatusCode.OK, factura);
				}

			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}




		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ConsultarPorFechas")]
		public HttpResponseMessage ConsultarPorFechas(string codigo_transaccion, DateTime fecha_ini, DateTime fecha_fin)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<TblFacturaE> documentos = _documento.ConsultarPorFechas(codigo_transaccion, fecha_ini, fecha_fin);

				object resultado;
				//Resultado de validación con permisos
				resultado = documentos.Select(d => new
				{
					d.IntTransaccion,
					d.IntDocumento,
					d.IntProceso,
					d.IntEstado,
					d.TblDocumentos.DatFecha,
					d.DatFechaProceso,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.TblDocumentos.TblTerceros.StrMailFE,
					descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
					IntAceptacionAdquiriente = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AceptacionAdquiriente>((int)d.IntAceptacionAdquiriente)),
					d.StrMotivoRechazo,
					d.StrRutaPDF,
					d.StrRutaXML,
					d.StrUrlAuditoria,
					d.IdSeguridad,
					d.StrFacturaEGuid,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});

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
		[HttpPut]
		[Route("api/DocumentosElectronicos/ActualizarEstados")]
		public HttpResponseMessage ActualizarEstados(string id_transaccion, List<Guid> list_doc_idSeguridad)
		{

			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<TblFacturaE> documentos = _documento.ActualizarEstadoDocumento(list_doc_idSeguridad, id_transaccion);


				//Generamos respuesta de la petición
				//Resultado de validación con permisos
				var resultado = documentos.Select(d => new
				{
					d.IntTransaccion,
					d.IntDocumento,
					d.IntProceso,
					d.IntEstado,
					d.TblDocumentos.DatFecha,
					d.DatFechaProceso,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.TblDocumentos.TblTerceros.StrMailFE,
					descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
					IntAceptacionAdquiriente = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AceptacionAdquiriente>((int)d.IntAceptacionAdquiriente)),
					d.StrMotivoRechazo,
					d.StrRutaPDF,
					d.StrRutaXML,
					d.StrUrlAuditoria,
					d.IdSeguridad,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});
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
		[Route("api/DocumentosElectronicos/ObtenerURLArchivo")]
		public HttpResponseMessage ObtenerURLArchivo(objurl_archivo obj)
		{

			try
			{
				string ruta_archivo = string.Empty;

				try
				{
					if (obj.url_archivo.Contains("mifacturaenlinea") || obj.url_archivo.Contains("files.hgidocs"))
					{
						throw new ApplicationException("Ir a actualizar HGIDocs");
					}

					HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format(obj.url_archivo));

					request.Method = "GET";
					//request.ContentType = "application/json; charset=utf-8";
					//request.Accept = "application/json; charset=utf-8";

					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

					HttpWebResponse response = request.GetResponse() as HttpWebResponse;

					using (StreamReader reader = new StreamReader(response.GetResponseStream()))
					{
						ruta_archivo = obj.url_archivo;
						return Request.CreateResponse(HttpStatusCode.OK, ruta_archivo);
					}
				}
				catch (Exception ex)
				{
					//Metodo para actualizar el permiso según la aplicación
					ActualizarPermisoAplicacion();

					ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

					Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

					List<Guid> list_doc_idSeguridad = new List<Guid>();
					list_doc_idSeguridad.Add(obj.doc_idSeguridad);

					List<TblFacturaE> documentos = _documento.ActualizarEstadoDocumento(list_doc_idSeguridad, obj.id_transaccion, true);

					///Retornamos ruta pdf
					if (obj.tipo == 0)
					{
						ruta_archivo = documentos.FirstOrDefault().StrRutaPDF;
					}
					///Retornamos ruta xml
					if (obj.tipo == 1)
					{
						ruta_archivo = documentos.FirstOrDefault().StrRutaXML;
					}
					//Respuesta correcta
					return Request.CreateResponse(HttpStatusCode.OK, ruta_archivo);

				}

			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		public class objurl_archivo
		{
			public string id_transaccion { get; set; }
			public Guid doc_idSeguridad { get; set; }
			public string url_archivo { get; set; }
			public int tipo { get; set; }//0 PDF 1 XML


		}

		public class objurl_archivocompra
		{
			public int IntDocumento { get; set; }
			public string IntDocRef { get; set; }
			public string StrTercero { get; set; }
			public string IntTransaccion { get; set; }

		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/DocumentosElectronicos/ObtenerRutaAdquriente")]
		public HttpResponseMessage ObtenerRutaAdquriente(objurl_archivocompra obj)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, false, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _doc_elec = new Ctrl_DocumentosElectronicos(auth);
				string ruta_archivo =  _doc_elec.ConsultarRutaAdquriente(obj.IntDocumento, obj.IntDocRef, obj.StrTercero, obj.IntTransaccion);

				return Request.CreateResponse(HttpStatusCode.OK, ruta_archivo);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/Adquiriente")]
		public HttpResponseMessage Adquiriente(int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado, string url_fe)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(auth);
				DataTable dt = ctrl_documento.Adquiriente(tipo_documento, fecha_inicio, fecha_fin, estado, url_fe);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, dt);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ConsultaDocAdquiriente")]
		public HttpResponseMessage ConsultaDocAdquiriente(int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, true, Crud.Consultar, User);

				//Consulta
				Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(auth);
				DataTable dt = ctrl_documento.ConsultaDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin, estado);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, dt);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ConsultaGestionDocAdquiriente")]
		public HttpResponseMessage ConsultaGestionDocAdquiriente(int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, true, Crud.Consultar, User);

				//Consulta
				Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(auth);
				DataTable dt = ctrl_documento.ConsultaGestionDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin, estado);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, dt);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/DocumentosElectronicos/EliminarConsultadosAdquiriente")]
		public HttpResponseMessage EliminarConsultadosAdquiriente(DataTable datos, int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, true, Crud.Eliminar, User);

				Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(auth);

				ctrl_documento.EliminarConsultadosAdquiriente(datos);

				DataTable dt = ctrl_documento.ConsultaDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin, estado);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, dt);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosElectronicos/MarcarDocsProcesadosAdquiriente")]
        public HttpResponseMessage MarcarDocsProcesadosAdquiriente(DataTable datos, int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, true, Crud.Actualizar, User);

				Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(auth);
				DataTable dt = ctrl_documento.MarcarDocsProcesadosAdquiriente(datos, tipo_documento, fecha_inicio, fecha_fin);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, dt);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/DocumentosElectronicos/ProcesarDocumentosAdquiriente")]
		public HttpResponseMessage ProcesarDocumentosAdquiriente(DataTable datos, string codigo_transaccion)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcionAdquiriente, true, Crud.Insertar, User);

				Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(auth);
				bool respuesta = ctrl_documento.ProcesarDocumentosAdquiriente(datos, codigo_transaccion);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

	}
}