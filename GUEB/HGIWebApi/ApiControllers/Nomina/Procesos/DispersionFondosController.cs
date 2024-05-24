

using FworkHgi;
using HGICtrlGeneral.Configuracion;
using HGICtrlNomina.Movimientos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.Procesos
{
	public class DispersionFondosController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.AdmDispersionFondos;

		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 25:
					CodigoOpcion = CodigosPermisos.NomDispersionFondos;//Permiso Nómina
					break;
				default:
					CodigoOpcion = CodigosPermisos.AdmDispersionFondos; //Permiso administrativo
					break;
			}
		}


		#region Dispersión de Fondo
		#region Consultar 
		/// <summary>
		/// Método para consultar la dispersión de fondos (consignaciones electrónicas).
		/// </summary>
		/// <param name="obj_consultar_dispersion_fondos"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("api/DispersionFondos/Consultar")]
		public HttpResponseMessage Consultar(ObjConsultarDispersionFondos obj_consultar_dispersion_fondos)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//Ejecutamos el proceso de generar Consignacion del ERP
				nomina_erp.GenerarConsignacion(obj_consultar_dispersion_fondos.Origen, obj_consultar_dispersion_fondos.Banco, obj_consultar_dispersion_fondos.Entidad, obj_consultar_dispersion_fondos.Tercero, obj_consultar_dispersion_fondos.Sucursal, obj_consultar_dispersion_fondos.CCosto, obj_consultar_dispersion_fondos.SubCCosto, obj_consultar_dispersion_fondos.Transaccion, obj_consultar_dispersion_fondos.PintForPago, obj_consultar_dispersion_fondos.DatFechaI.Date, obj_consultar_dispersion_fondos.FechaF.Date, obj_consultar_dispersion_fondos.PintDoci, obj_consultar_dispersion_fondos.PintDocf, obj_consultar_dispersion_fondos.PGeneral, obj_consultar_dispersion_fondos.PVacaciones, obj_consultar_dispersion_fondos.PRetirados, obj_consultar_dispersion_fondos.PStrNomina, obj_consultar_dispersion_fondos.PParametro1, ref obj_variables_globales);

				Ctrl_Consignacion ctrl = new Ctrl_Consignacion(autenticacion);

				//Consultamos la tabla de consignacion del usuarios actual
				var consignacion = ctrl.ConsultarDispersionFondos(obj_consultar_dispersion_fondos.Origen, "*", "*");

				var Datos = consignacion.Select(fondo => new
				{
					fondo.IdSeguridad,
					fondo.IntId,
					fondo.StrUsuario,
					fondo.StrTercero,
					fondo.StrNombre,
					fondo.StrEntidad,
					fondo.IntTipoCuenta,
					fondo.StrCuenta,
					fondo.IntValor,
					fondo.StrDocumento,
					fondo.StrObservaciones,
					fondo.StrTransaccion,
					fondo.IntDocumento,
					fondo.IntEmpresa,
					fondo.IntOrigen,
					fondo.StrArchivo,
				});

				//Proceso de liquidar periodo
				return Request.CreateResponse(HttpStatusCode.OK, Datos);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{

				string datos = e.Message.Replace("\r\n", "<br>");
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
			}

		}

		/// <summary>
		/// Método para consultar la dispersión de fondos (consignaciones electrónicas) por código.
		/// </summary>
		/// <param name="IntIdPago">Código del pago a consultar.</param>
		/// <returns></returns>
		/// <author>Walter Rodriguez Castro</author>
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DispersionFondos/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(int IntIdPago)
		{
			try
			{
				if (String.IsNullOrEmpty(IntIdPago.ToString()))
				{
					throw new ApplicationException("No se recibió el ID del pago a actualizar.");
				}

				ActualizarPermisoAplicacion();

				// Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Consignacion _pago = new Ctrl_Consignacion(auth);
				//List<TblConsignacion> pagoDispersionFondo = _pago.ConsultarDispersionFondoCodigo(IntIdPago);
				TblConsignacion pago = _pago.ConsultarDispersionFondoCodigo(IntIdPago);

				////Consultamos la tabla de consignacion del usuarios actual
				//var pagoDispersionFondo = _pago.ConsultarDispersionFondoCodigo(IntIdPago);

				object resultado;

				//Datos respuesta con permisos
				resultado = new
				{
					pago.IdSeguridad,
					pago.IntId,
					pago.StrUsuario,
					pago.StrTercero,
					pago.StrNombre,
					pago.StrEntidad,
					pago.IntTipoCuenta,
					pago.StrCuenta,
					pago.IntValor,
					pago.StrDocumento,
					pago.StrObservaciones,
					pago.StrTransaccion,
					pago.IntDocumento,
					pago.IntEmpresa,
					pago.IntOrigen,
					pago.StrArchivo,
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
		[Route("api/DispersionFondos/ConsultarTablaActual")]
		public HttpResponseMessage ConsultarTablaActual(byte origen, string id_registro, string codigo_banco)
		{
			try
			{
				ActualizarPermisoAplicacion();

				//Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_Consignacion _pago = new Ctrl_Consignacion(auth);
				List<TblConsignacion> datos = _pago.ConsultarDispersionFondos(origen, id_registro, codigo_banco);

				var result = datos.Select(item => new
				{
					item.IdSeguridad,
					item.IntId,
					item.StrUsuario,
					item.StrTercero,
					item.StrNombre,
					item.StrEntidad,
					item.IntTipoCuenta,
					item.StrCuenta,
					item.IntValor,
					item.StrDocumento,
					item.StrObservaciones,
					item.StrTransaccion,
					item.IntDocumento,
					item.IntEmpresa,
					item.IntOrigen,
					item.StrArchivo,
				});

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, result);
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
		[Route("api/DispersionFondos/GetPagoDocI")]
		public HttpResponseMessage GetPagoDocI(string PTransaccion, DateTime PFecha)
		{
			try
			{
				ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				Cl_Version.EstablecerConfiguracionRegional();

				DateTime fecha_actual = Convert.ToDateTime(PFecha.ToString(Cl_Fecha.formato_fecha_hginet));

				long numero_doc = Cl_FuncionesBD.GetPagoDocI(PTransaccion, fecha_actual, ref obj_variables_globales);

				return Request.CreateResponse(HttpStatusCode.OK, numero_doc);
			}
			catch (ExcepcionHgi e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				string datos = e.Message.Replace("\r\n", "<br>");
				return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DispersionFondos/GetPagoDocF")]
		public HttpResponseMessage GetPagoDocF(string PTransaccion, DateTime PFecha)
		{
			try
			{
				ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				Cl_Version.EstablecerConfiguracionRegional();

				DateTime fecha_actual = Convert.ToDateTime(PFecha.ToString(Cl_Fecha.formato_fecha_hginet));

				long numero_doc = Cl_FuncionesBD.GetPagoDocF(PTransaccion, fecha_actual, ref obj_variables_globales);

				return Request.CreateResponse(HttpStatusCode.OK, numero_doc);
			}
			catch (ExcepcionHgi e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				string datos = e.Message.Replace("\r\n", "<br>");
				return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
			}
		}


		// "UTPagos" Origen =1
		// "UPagosElectronicos" Origen=2
		#endregion

		#region Insertar
		/// <summary>
		/// Método para agregar pagos a la dispersión de fondos (consignaciones electrónicas).
		/// </summary>
		/// <param name="objPagoNuevo"></param>
		/// <returns></returns>
		/// <author>Walter Rodriguez Castro</author>
		[JwtAuthentication]
		[HttpPost]
		[Route("api/DispersionFondos/Insertar")]
		public HttpResponseMessage Insertar(TblConsignacion objPagoNuevo)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);

				Ctrl_Consignacion _pagoDispersionFondo = new Ctrl_Consignacion(auth);

				// Agregar usuario al objeto
				objPagoNuevo.StrUsuario = auth.App_Usuario;

				// Agregar empresa al objeto
				objPagoNuevo.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

				// Guardar registro
				TblConsignacion pagoAgregado = _pagoDispersionFondo.Insertar(objPagoNuevo);

				// Generamos respuesta petición
				var resultado = new
				{
					pagoAgregado.IntId,
					pagoAgregado.StrUsuario,
					pagoAgregado.StrTercero,
					pagoAgregado.StrNombre,
					pagoAgregado.StrEntidad,
					pagoAgregado.IntTipoCuenta,
					pagoAgregado.StrCuenta,
					pagoAgregado.IntValor,
					pagoAgregado.StrDocumento,
					pagoAgregado.StrObservaciones,
					pagoAgregado.StrTransaccion,
					pagoAgregado.IntDocumento,
					pagoAgregado.IntEmpresa,
					pagoAgregado.IntOrigen,
					pagoAgregado.StrArchivo,
					pagoAgregado.IdSeguridad,
				};

				//Respuesta correcta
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

		#region Actualizar
		/// <summary>
		/// Método para actualizar pagos (consignaciones electrónicas) por medio del código.
		/// </summary>
		/// <param name="intIdPago">Código del pago a actualizar.</param>
		/// <param name="objPago">Objeto con los datos con los que se actualizará el pago.</param>
		/// <returns>objeto</returns>
		/// <author>Walter Rodriguez Castro</author>
		[JwtAuthentication]
		[HttpPut]
		[Route("api/DispersionFondos/Actualizar")]
		public HttpResponseMessage Actualizar(TblConsignacion TblConsignacion, int intIdPago)
		{
			try
			{
				ActualizarPermisoAplicacion();

				// Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				// Instanciar objeto consignación
				Ctrl_Consignacion _TblConsignacionPagos = new Ctrl_Consignacion(auth);

				// Invocar función para actualizar el pago
				TblConsignacion pago = _TblConsignacionPagos.Actualizar(TblConsignacion, intIdPago);

				// Armar objeto respuesta
				var resultado = new
				{
					pago.IdSeguridad,
					pago.IntId,
					pago.StrUsuario,
					pago.StrTercero,
					pago.StrNombre,
					pago.StrEntidad,
					pago.IntTipoCuenta,
					pago.StrCuenta,
					pago.IntValor,
					pago.StrDocumento,
					pago.StrObservaciones,
					pago.StrTransaccion,
					pago.IntDocumento,
					pago.IntEmpresa,
					pago.IntOrigen,
					pago.StrArchivo,
				};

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

		#region Eliminar
		/// <summary>
		/// Método para eliminar pagos de la dispersión de fondos (consignaciones electrónicas).
		/// </summary>
		/// <param name="intIdPago">Código del pago a eliminar.</param>
		/// <returns></returns>
		/// <author>Walter Rodriguez Castro</author>
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/DispersionFondos/Eliminar")]
		public HttpResponseMessage Eliminar(int intIdPago)
		{
			try
			{
				ActualizarPermisoAplicacion();

				// Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				// Instanciar objeto consignación
				Ctrl_Consignacion _TblConsignacionPagos = new Ctrl_Consignacion(auth);

				// Consultar pago
				TblConsignacion pago = _TblConsignacionPagos.ConsultarDispersionFondoCodigo(intIdPago);

				// Eliminar pago
				pago = _TblConsignacionPagos.Eliminar(pago);

				// Armar objeto respuesta
				var resultado = new
				{
					pago.IdSeguridad,
					pago.IntId,
					pago.StrUsuario,
					pago.StrTercero,
					pago.StrNombre,
					pago.StrEntidad,
					pago.IntTipoCuenta,
					pago.StrCuenta,
					pago.IntValor,
					pago.StrDocumento,
					pago.StrObservaciones,
					pago.StrTransaccion,
					pago.IntDocumento,
					pago.IntEmpresa,
					pago.IntOrigen,
					pago.StrArchivo,
				};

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

		/// <summary>
		/// Método para eliminar pagos de la dispersión de fondos (consignaciones electrónicas).
		/// </summary>
		/// <param name="intIdPago">Código del pago a eliminar.</param>
		/// <returns></returns>
		/// <author>Walter Rodriguez Castro</author>
		[JwtAuthentication]
		[HttpPut]
		[Route("api/DispersionFondos/EliminarCodigos")]
		public HttpResponseMessage EliminarCodigos(List<int> lista_codigos)
		{
			try
			{
				ActualizarPermisoAplicacion();

				// Validar permisos
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				// Instanciar objeto consignación
				Ctrl_Consignacion ctrl_consignacion = new Ctrl_Consignacion(auth);
				List<TblConsignacion> datos = ctrl_consignacion.Eliminar(lista_codigos);

				// Armar objeto respuesta
				var result = datos.Select(fondo => new
				{
					fondo.IdSeguridad,
					fondo.IntId,
					fondo.StrUsuario,
					fondo.StrTercero,
					fondo.StrNombre,
					fondo.StrEntidad,
					fondo.IntTipoCuenta,
					fondo.StrCuenta,
					fondo.IntValor,
					fondo.StrDocumento,
					fondo.StrObservaciones,
					fondo.StrTransaccion,
					fondo.IntDocumento,
					fondo.IntEmpresa,
					fondo.IntOrigen,
					fondo.StrArchivo,
				});

				return Request.CreateResponse(HttpStatusCode.OK, result);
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

		/// <summary>
		/// Objeto para la consulta de grid para dispersion de fondos
		/// </summary>
		public class ObjConsultarDispersionFondos
		{
			public byte Origen { get; set; }
			public string Banco { get; set; }
			public string Entidad { get; set; }
			public string Tercero { get; set; }
			public string Sucursal { get; set; }
			public string CCosto { get; set; }
			public string SubCCosto { get; set; }
			public string Transaccion { get; set; }
			public byte PintForPago { get; set; }
			public DateTime DatFechaI { get; set; }
			public DateTime FechaF { get; set; }
			public long PintDoci { get; set; }
			public long PintDocf { get; set; }
			public byte PGeneral { get; set; }
			public byte PVacaciones { get; set; }
			public byte PRetirados { get; set; }
			public string PStrNomina { get; set; }
			public string PParametro1 { get; set; }
		}
		#endregion

		#region Archivo Plano

		#region Generar Plano

		/// <summary>
		/// Método para generar archivo plano para la Dispersión de Fondo
		/// </summary>
		/// <param name="obj_generar_plano"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("api/DispersionFondos/GenerarArchivoPlano")]
		public HttpResponseMessage GeneraArchivoPlano(ObjArchivoPlano obj_generar_plano)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				///Ruta del archivo debe ser en el servidor
				string RutaFisicaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
				RutaFisicaServicios = string.Format(@"{0}\files\nomina\{1}", RutaFisicaServicios, autenticacion.Empresa_Identificacion);

				//Crea el directorio para guardar el archivo de dispersion de fondos, en la carpeta del cliente.
				Cl_Directorio.CrearDirectorio(RutaFisicaServicios);

				string fecha_txt = DateTime.Now.ToString(Cl_Fecha.formato_fecha_hora_archivo);
				RutaFisicaServicios = string.Format(@"{0}\{1}_{2}_{3}_{4}.txt", RutaFisicaServicios, obj_generar_plano.Banco, autenticacion.Empresa_Identificacion, autenticacion.App_Usuario, fecha_txt);
				obj_generar_plano.PArchivo = RutaFisicaServicios;

				FworkHgi.Cl_Versiones.EstablecerConfiguracionRegional();

				//Ejecutamos el proceso de generar Consignacion del ERP               
				nomina_erp.GeneraPlano(obj_generar_plano.Banco, obj_generar_plano.POrigen, obj_generar_plano.Banco, obj_generar_plano.PbolMatricula, obj_generar_plano.PEditar, obj_generar_plano.PArchivo, obj_generar_plano.PFechaElab, obj_generar_plano.PFechaApl, ref obj_variables_globales);

				//Retornamos la ruta del archivo, obteniendo la ruta publica de los servicios
				//El archivo se va a crear con el nit de la empresa, 
				string RutaPublicaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublicaServicios");
				RutaPublicaServicios = string.Format(@"{0}/files/nomina/{2}/{1}_{2}_{3}_{4}.txt", RutaPublicaServicios, obj_generar_plano.Banco, autenticacion.Empresa_Identificacion, autenticacion.App_Usuario, fecha_txt);

				//Proceso de liquidar periodo
				return Request.CreateResponse(HttpStatusCode.OK, RutaPublicaServicios);

			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{

				string datos = e.Message.Replace("\r\n", "<br>");
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
			}
		}

		/// <summary>
		/// Método para generar archivo plano para la Dispersión de Fondo
		/// </summary>
		/// <param name="obj_generar_plano"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("api/DispersionFondos/GestionarAnexo")]
		public HttpResponseMessage GestionarAnexo(int id_registro, short origen)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				byte[] bytes = null;
				var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

				if (file != null && file.ContentLength > 0)
				{
					//Ruta del archivo debe ser en el servidor
					string ruta_archivo_anexo = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
					ruta_archivo_anexo = string.Format(@"{0}\files\nomina\{1}", ruta_archivo_anexo, autenticacion.Empresa_Identificacion);

					//Crea el directorio para guardar el archivo de dispersion de fondos, en la carpeta del cliente.
					Cl_Directorio.CrearDirectorio(ruta_archivo_anexo);

					ruta_archivo_anexo = string.Format(@"{0}\{1}", ruta_archivo_anexo, file.FileName);

					using (var stream = new MemoryStream())
					{
						file.InputStream.CopyTo(stream);
						bytes = stream.ToArray();

						BinaryWriter writer = new BinaryWriter(File.OpenWrite(ruta_archivo_anexo));
						writer.Write(bytes, 0, bytes.Length);
						writer.Close();
					}

					Ctrl_Consignacion ctrl_consignacion = new Ctrl_Consignacion(autenticacion);

					bool actualiza_todos = (id_registro == -1) ? true : false;
					ctrl_consignacion.ActualizarAnexo(id_registro, ruta_archivo_anexo, origen, actualiza_todos);
				}

				//Proceso de liquidar periodo
				return Request.CreateResponse(HttpStatusCode.OK, true);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				string datos = e.Message.Replace("\r\n", "<br>");
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
			}
		}

		#endregion

		/// <summary>
		/// Objeto de datos para el archivo plano
		/// </summary>        
		public class ObjArchivoPlano
		{
			public string Banco { get; set; }
			public byte POrigen { get; set; }
			public string PBanco { get; set; }
			public bool PbolMatricula { get; set; }
			public bool PEditar { get; set; }
			public string PArchivo { get; set; }
			public DateTime PFechaElab { get; set; }
			public DateTime PFechaApl { get; set; }
		}

		#endregion

		#region Correos
		#region Envio Mails

		[JwtAuthentication]
		[HttpPost]
		[Route("api/DispersionFondos/EnvioMails")]
		public HttpResponseMessage EnvioMails(ObjArchivoPlano obj_envio_mails)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				/*string RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
				obj_variables_globales.StrUrlRutaCloudServices = RutaPlataformaServicios;

				string RutaFisicaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");
				obj_variables_globales.RutaDocumentos = RutaFisicaServicios;*/

				int Cod_envio = 0;

				//Ejecutamos el proceso de generar Consignacion del ERP
				nomina_erp.EnvioMails(obj_envio_mails.POrigen, obj_envio_mails.PBanco, obj_envio_mails.PbolMatricula, obj_envio_mails.PEditar, obj_envio_mails.PArchivo, obj_envio_mails.PFechaElab, obj_envio_mails.PFechaApl, ref obj_variables_globales, ref Cod_envio);

				Ctrl_CorreosEnviados ctrl_correos = new Ctrl_CorreosEnviados(autenticacion);
				List<TblCorreosEnviados> datos = ctrl_correos.Consultar(Cod_envio);

				if (datos.Count == 0)
					throw new ApplicationException("Ocurrió un error en el envío de correos.");

				var result = datos.Select(item => new
				{
					item.DatFecha,
					item.Id,
					item.IdSeguridad,
					item.IntAplicativo,
					item.IntEnvio,
					item.StrAdjunto,
					item.StrAsunto,
					item.StrEstacion,
					item.StrIdServidor,
					item.StrMail,
					item.StrResultado,
					item.StrTercero,
					item.StrUsuario
				});

				//Proceso de liquidar periodo
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (ExcepcionHgi e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				string datos = e.Message.Replace("\r\n", "<br>");
				return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
			}
		}

		#endregion
		#endregion

	}
}