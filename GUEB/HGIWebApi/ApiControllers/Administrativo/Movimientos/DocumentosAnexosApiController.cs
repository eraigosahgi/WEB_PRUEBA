using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocumentosAnexosApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Documentos;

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

                List<TblDocumentosAnexos> lista = _ctrl.Consultar(transaccion, documento);

                string ruta_servicio = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublicaServicios");

                var resultado = lista.Select(item => new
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

        //#region Insertar
        //[JwtAuthentication]
        //[HttpPost]
        //[Route("api/DocumentosAnexos/Insertar")]
        //public HttpResponseMessage Insertar(TblForPagos TblForPagos)
        //{

        //    try
        //    {
        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

        //        Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

        //        TblForPagos.IntRegistro = _MovimientoBancario.ConsultarConsecutivo(TblForPagos.IntTipoRecibo, TblForPagos.IntRecibo) + 1;

        //        //Guardamos registro
        //        TblForPagos TblForPago = _MovimientoBancario.Insertar(TblForPagos);

        //        Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
        //        TblDocPagos pago = _Pago.ConsultarPorCodigo(TblForPagos.IntTipoRecibo, TblForPagos.IntRecibo);

        //        try
        //        {
        //            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
        //            proceso_admin.ConexionBD(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

        //            pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));

        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }

        //        pago = _Pago.Actualizar(pago);

        //        //Generamos respuesta de la petición
        //        var resultado = DocPagosApiController.Convertir(pago, "", auth, true);
        //        //Respuesta correcta
        //        return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //    }
        //    catch (ExcepcionHgi e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //    }
        //    catch (Exception e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }

        //}
        //#endregion

        #region Insertar
        [JwtAuthentication]
        [Route("api/DocumentosAnexos/Insertar")]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form)
        {
            var values = form.Get("values");

            //var newEmployee = new Employee();
            //JsonConvert.PopulateObject(values, newEmployee);

            //Validate(newEmployee);
            //if (!ModelState.IsValid)
            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState.GetFullErrorMessage());

            //db.Employees.Add(newEmployee);
            //db.SaveChanges();

            return Request.CreateResponse(HttpStatusCode.Created);
        }
        #endregion


        //#region Actualizar
        //[JwtAuthentication]
        //[HttpPut]
        //[Route("api/MovimientoBancario/Actualizar")]
        //public HttpResponseMessage Actualizar(TblForPagos banco_pago)
        //{

        //	try
        //	{
        //		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

        //		Ctrl_MovimientoBancario _documento = new Ctrl_MovimientoBancario(auth);

        //		banco_pago.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

        //		TblForPagos detalle = _documento.ConsultarPorIdSeguridad(banco_pago.IdSeguridad);

        //		//Guardamos registro
        //		TblForPagos documento = _documento.Eliminar(detalle);

        //		detalle.IntTipoRecibo = banco_pago.IntTipoRecibo;
        //		detalle.IntRecibo = banco_pago.IntRecibo;
        //		detalle.IntForPago = banco_pago.IntForPago;
        //		detalle.StrBanco = banco_pago.StrBanco;
        //		detalle.StrDocumento = banco_pago.StrDocumento;
        //		detalle.IntValor = banco_pago.IntValor;
        //		detalle.IntSaldo = banco_pago.IntSaldo;
        //		detalle.IntConciliado = banco_pago.IntConciliado;
        //		detalle.IntNaturaleza = banco_pago.IntNaturaleza;
        //		detalle.StrCaja = banco_pago.StrCaja;
        //		detalle.IntTurno = banco_pago.IntTurno;
        //		detalle.IntRegistro = banco_pago.IntRegistro;
        //		//objeto.IntRegistro = ConsultarConsecutivo(objeto.IntTipoRecibo, objeto.IntRecibo) + 1;
        //		TblForPagos nuevo_pago = _documento.Insertar(detalle);

        //		Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
        //		TblDocPagos pago = _Pago.ConsultarPorCodigo(detalle.IntTipoRecibo, detalle.IntRecibo);

        //		try
        //		{
        //			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
        //			proceso_admin.ConexionBD(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");


        //			pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));

        //		}
        //		catch (Exception ex)
        //		{
        //			throw ex;
        //		}

        //		pago = _Pago.Actualizar(pago);

        //		var resultado = DocPagosApiController.Convertir(pago, "", auth, true);
        //		//Respuesta correcta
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

        //#region Eliminar
        //[JwtAuthentication]
        //[HttpDelete]
        //[Route("api/DocumentosAnexos/Eliminar")]
        //public HttpResponseMessage Eliminar(Guid codigo)
        //{
        //try
        //{

        //    ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

        //    Ctrl_MovimientoBancario _TblForPagos = new Ctrl_MovimientoBancario(auth);

        //    TblForPagos TblForPagos = _TblForPagos.ConsultarPorIdSeguridad(codigo);

        //    TblForPagos = _TblForPagos.Eliminar(TblForPagos);

        //    Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
        //    TblDocPagos pago = _Pago.ConsultarPorCodigo(TblForPagos.IntTipoRecibo, TblForPagos.IntRecibo);

        //    //Generamos respuesta de la petición
        //    var resultado = DocPagosApiController.Convertir(pago, "", auth, true);
        //    //Respuesta correcta
        //    return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //}
        //catch (ExcepcionHgi e)
        //{
        //    //Aqui debemos colocar el objeto con el que se va a responder
        //    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //}
        //catch (Exception e)
        //{
        //    //Aqui debemos colocar el objeto con el que se va a responder
        //    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //}

        //}
        //#endregion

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