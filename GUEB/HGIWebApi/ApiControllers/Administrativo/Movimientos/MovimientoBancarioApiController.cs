using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.HGIErp_Funciones;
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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class MovimientoBancarioApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosDocumentos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.DocumentosPagos; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/MovimientoBancario
        [JwtAuthentication]
        [HttpGet]
        [Route("api/MovimientoBancario/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

                List<TblForPagos> MovimientoBancario = _MovimientoBancario.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,

                    };
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }


        // GET: api/LineaApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/MovimientoBancario/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

                TblForPagos MovimientoBancario = _MovimientoBancario.Consultar(codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(MovimientoBancario)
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

        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/MovimientoBancario/Insertar")]
        public HttpResponseMessage Insertar(TblForPagos TblForPagos, string caja = "0")
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);
                Ctrl_DocPagos _docpagos = new Ctrl_DocPagos(auth);

                TblForPagos.IntRegistro = _MovimientoBancario.ConsultarConsecutivo(TblForPagos.IntTipoRecibo, TblForPagos.IntRecibo) + 1;

                TblForPagos.StrCaja = caja;

                //Guardamos registro
                TblForPagos TblForPago = _MovimientoBancario.Insertar(TblForPagos);

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(TblForPagos.IntTipoRecibo, TblForPagos.IntRecibo);

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                try
                {
                    //pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo, ref obj_variables_globales));
                    pago.IntPago = Convert.ToDecimal(_docpagos.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                pago = _Pago.Actualizar(pago);

                //Generamos respuesta de la petición
                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, obj_variables_globales);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
        [Route("api/MovimientoBancario/Actualizar")]
        public HttpResponseMessage Actualizar(TblForPagos banco_pago, string caja = "0")
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_MovimientoBancario _documento = new Ctrl_MovimientoBancario(auth);
                Ctrl_DocPagos _docpagos = new Ctrl_DocPagos(auth);
                Cl_FuncionesBDErp _bdErp = new Cl_FuncionesBDErp(auth);

                banco_pago.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                TblForPagos detalle = _documento.ConsultarPorIdSeguridad(banco_pago.IdSeguridad);

                string turno = "0";
                if (caja != "0")
                {
                    turno = _bdErp.GetCajaTurno(caja);
                }

                //Guardamos registro
                TblForPagos documento = _documento.Eliminar(detalle);

                detalle.IntTipoRecibo = banco_pago.IntTipoRecibo;
                detalle.IntRecibo = banco_pago.IntRecibo;
                detalle.IntForPago = banco_pago.IntForPago;
                detalle.StrBanco = banco_pago.StrBanco;
                detalle.StrDocumento = banco_pago.StrDocumento;
                detalle.IntValor = banco_pago.IntValor;
                detalle.IntSaldo = banco_pago.IntSaldo;
                detalle.IntConciliado = banco_pago.IntConciliado;
                detalle.IntNaturaleza = banco_pago.IntNaturaleza;
                detalle.StrCaja = caja;
                detalle.IntTurno = turno;
                detalle.IntRegistro = banco_pago.IntRegistro;
                //objeto.IntRegistro = ConsultarConsecutivo(objeto.IntTipoRecibo, objeto.IntRecibo) + 1;
                TblForPagos nuevo_pago = _documento.Insertar(detalle);

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(detalle.IntTipoRecibo, detalle.IntRecibo);

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                try
                {
                    //pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo, ref obj_variables_globales));
                    pago.IntPago = Convert.ToDecimal(_docpagos.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                pago = _Pago.Actualizar(pago);

                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, obj_variables_globales);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
        [Route("api/MovimientoBancario/Eliminar")]
        public HttpResponseMessage Eliminar(Guid codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_MovimientoBancario _TblForPagos = new Ctrl_MovimientoBancario(auth);

                TblForPagos TblForPagos = _TblForPagos.ConsultarPorIdSeguridad(codigo);

                TblForPagos = _TblForPagos.Eliminar(TblForPagos);

                Ctrl_DocPagos _Pago = new Ctrl_DocPagos(auth);
                TblDocPagos pago = _Pago.ConsultarPorCodigo(TblForPagos.IntTipoRecibo, TblForPagos.IntRecibo);

                //Generamos respuesta de la petición
                var resultado = DocPagosApiController.Convertir(pago, "", auth, true, null);
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Convertir
        private static object Convertir(TblForPagos d)
        {

            object resultado = new
            {
                d.IntTipoRecibo,
                d.IntRecibo,
                d.IntRegistro,
                d.IntForPago,
                d.StrBanco,
                d.StrDocumento,
                d.IntValor,
                d.IntSaldo,
                d.IntConciliado,
                d.IntNaturaleza,
                d.StrCaja,
                d.IntTurno

            };
            return resultado;
        }
        #endregion



    }
}
