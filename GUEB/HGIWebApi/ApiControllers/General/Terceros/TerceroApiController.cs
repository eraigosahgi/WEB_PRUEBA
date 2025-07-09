using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.Terceros;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
//using HGICtrlGeneral.Localizacion;
using WebApi.Jwt.Filters;
using static HGICtrlGeneral.HGIErp_Funciones.Cl_FuncionesBDErp;
using static HGICtrlGeneral.Terceros.Ctrl_Terceros;

namespace HGIWebApi.ApiControllers
{
    public class TerceroApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Terceros;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Terceros, CodigosPermisosWS.Contable_Terceros };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConTerceros;//Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomEmpresas;//Permiso Nómina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTerceros;//Permiso POS
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmTerceros;//Permiso CRM
                    break;
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsTerceros;//Permiso WMS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Terceros; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        /// <summary>
        /// Metodos para obtener permisos del usuario autenticado
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ObtenerPermisos")]
        public HttpResponseMessage ObtenerPermisos()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Permisos ctrl = new Ctrl_Permisos(auth);

                var resultado = ctrl.ConsultarPorUsuario(auth.App_Usuario, CodigoOpcion, auth.Periodo_de_gracia);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                var resultado = _tercero.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                var resultado = _tercero.ObtenerGrid(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                var resultado = _tercero.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                var resultado = _tercero.ObtenerGrid(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Metodos para obtener grid
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ObtenerGrid")]
        public HttpResponseMessage ObtenerGrid(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                var resultado = _tercero.ObtenerGrid(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ObtenerGrid")]
        public HttpResponseMessage ObtenerGrid(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                var resultado = _tercero.ObtenerGrid(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                List<TblTerceros> terceros = new List<TblTerceros>();
                object terceros_genericos = null;

                object resultado;

                if (valida_permiso)
                {
                    terceros = _tercero.Consultar();
                }
                else
                {
                    terceros_genericos = _tercero.ConsultarControlGenerico();
                }


                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = terceros.Select(d => new
                        {
                            d.IdSeguridad,
                            d.StrIdTercero,
                            d.IntDv,
                            Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                            d.StrApellido1,
                            d.StrApellido2,
                            d.StrNombre,
                            d.StrNombre1,
                            d.StrNombre2,
                            d.StrNombreComercial,
                            d.DatFechaIngreso,
                            d.DatFechaAct,
                            d.StrDireccion,
                            d.StrTelefono,
                            d.StrCelular,
                            d.IntTipoTercero,
                            d.StrVendedor,
                            d.StrCiudad,
                            //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                            d.StrTipoId,
                            d.IntTipoPersona,
                            d.StrMailFE,
                            d.StrMail,
                            d.StrWeb,
                            d.StrFax,
                            d.StrCodPostal,
                            d.IntRegimen,
                            d.StrActividadEco,
                            d.IntResp05,
                            d.IntResp07,
                            d.IntResp09,
                            d.IntResp35,
                            d.IntAutoRetenedor,
                            d.IntGranContribuyente,
                            d.IntTEstado,
                            d.StrLineaNegocio,
                            d.StrSector,
                            d.StrSucursal,
                            d.StrBarrio,
                            d.StrCuenta,
                            d.StrEntidad,
                            d.StrCiudadBanco,
                            d.StrCodigoBanco,
                            d.IntTipoCuenta,
                            d.StrDireccion2,
                            d.DatFechaRetiro,
                            d.StrCausaRetiro,
                            d.IntDescuento,
                            d.IntPorGenDocAux,
                            d.IntCupo,
                            d.IntNoBloqueaxCupo,
                            d.IntPlazo,
                            d.IntDiasGracia,
                            d.IntRetenedorIca,
                            d.IntNoManejaBasesReteIva,
                            d.IntNoManejaBases,
                            d.IntContratoEstabilidad,
                            d.StrDato0,
                            d.StrDato1,
                            d.StrDato2,
                            d.StrDato3,
                            d.StrDato4,
                            d.StrDato5,
                            d.StrDato6,
                            d.StrDato7,
                            d.StrContactoTecnico1,
                            d.StrContactoTecnico2,
                            d.StrRepLegal,
                            d.StrContactoComercal,
                            d.StrContactoCartera,
                            d.StrEan,
                            d.IntDato1,
                            d.IntDato2,
                            d.StrParametro1,
                            d.StrParametro2,
                            d.StrParametro3,
                            d.StrParametro4,
                            d.StrParametro5,
                            d.StrRepresentante,
                            d.StrProvTecnologico,
                            d.StrOtrosDatos,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = terceros_genericos;
                }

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
        [Route("api/Terceros/ConsultarObservaciones")]
        public HttpResponseMessage ConsultarObservaciones(string id_tercero, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Terceros _objeto = new Ctrl_Terceros(auth);

                string obs_tercero = "";
                if (id_tercero != null)
                {
                    obs_tercero = _objeto.ConsultarObservaciones(id_tercero);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, obs_tercero);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        // Consultas de los Grids en el tab Movimiento

        #region ConsultarTabMovimientos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarMovimientos")]
        public HttpResponseMessage ConsultarMovimientos(string id_tercero, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(auth);
                List<MovTercero> movimientos = new List<MovTercero>();

                movimientos = _ctrl_funcionesBDErp.GetMovimiento(id_tercero);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, movimientos);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class Sp_Movimiento_Tercero
        {
            public Guid IdSeguridad { get; set; }
            public string Transaccion { get; set; }
            public string Descripcion { get; set; }
            public string Documento { get; set; }
            public string DocRef { get; set; }
            public DateTime Fecha { get; set; }
            public decimal Valor { get; set; }
            public decimal Iva { get; set; }
            public decimal Total { get; set; }

        }

        #endregion

        #region ConsultarSubTabProductos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarProductos")]
        public HttpResponseMessage ConsultarProductos(string transaccion, long documento)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(auth);
                List<DetalleDoc> productos = new List<DetalleDoc>();

                productos = _ctrl_funcionesBDErp.GetDetalleDocumentosXProductos(transaccion, documento);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, productos);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        #region ConsultarSubTabPagos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarPagos")]
        public HttpResponseMessage ConsultarPagos(string transaccion, long documento)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(auth);

                List<DetallePago> movimientos = new List<DetallePago>();

                movimientos = _ctrl_funcionesBDErp.GetTblDetallePagos(transaccion, documento);


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, movimientos);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        //****************************************



        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_identificacion, bool valida_permiso = true)
        {
            try
            {

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

                object resultado;

                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = new
                        {
                            tercero.IdSeguridad,
                            tercero.StrIdTercero,
                            tercero.IntDv,
                            Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                            tercero.StrApellido1,
                            tercero.StrApellido2,
                            tercero.StrNombre,
                            tercero.StrNombre1,
                            tercero.StrNombre2,
                            tercero.StrNombreComercial,
                            tercero.DatFechaIngreso,
                            tercero.DatFechaAct,
                            tercero.StrDireccion,
                            tercero.StrTelefono,
                            tercero.StrCelular,
                            tercero.IntTipoTercero,
                            tercero.StrVendedor,
                            tercero.StrCiudad,
                            //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                            tercero.StrTipoId,
                            tercero.IntTipoPersona,
                            tercero.StrMailFE,
                            tercero.StrMail,
                            tercero.StrWeb,
                            tercero.StrFax,
                            tercero.StrCodPostal,
                            tercero.IntRegimen,
                            tercero.StrActividadEco,
                            tercero.IntResp05,
                            tercero.IntResp07,
                            tercero.IntResp09,
                            tercero.IntResp35,
                            tercero.IntAutoRetenedor,
                            tercero.IntGranContribuyente,
                            tercero.IntTEstado,
                            tercero.StrLineaNegocio,
                            tercero.StrSector,
                            tercero.StrSucursal,
                            tercero.StrBarrio,
                            tercero.StrCuenta,
                            tercero.StrEntidad,
                            tercero.StrCiudadBanco,
                            tercero.StrCodigoBanco,
                            tercero.IntTipoCuenta,
                            tercero.StrDireccion2,
                            tercero.DatFechaRetiro,
                            tercero.StrCausaRetiro,
                            tercero.IntDescuento,
                            tercero.IntPorGenDocAux,
                            tercero.IntCupo,
                            tercero.IntNoBloqueaxCupo,
                            tercero.IntPlazo,
                            tercero.IntDiasGracia,
                            tercero.IntRetenedorIca,
                            tercero.IntNoManejaBasesReteIva,
                            tercero.IntNoManejaBases,
                            tercero.IntContratoEstabilidad,
                            tercero.StrDato0,
                            tercero.StrDato1,
                            tercero.StrDato2,
                            tercero.StrDato3,
                            tercero.StrDato4,
                            tercero.StrDato5,
                            tercero.StrDato6,
                            tercero.StrDato7,
                            tercero.StrContactoTecnico1,
                            tercero.StrContactoTecnico2,
                            tercero.StrRepLegal,
                            tercero.StrContactoComercal,
                            tercero.StrContactoCartera,
                            tercero.StrEan,
                            tercero.IntDato1,
                            tercero.IntDato2,
                            tercero.StrParametro1,
                            tercero.StrParametro2,
                            tercero.StrParametro3,
                            tercero.StrParametro4,
                            tercero.StrParametro5,
                            tercero.StrRepresentante,
                            tercero.StrProvTecnologico,
                            tercero.StrOtrosDatos
                        }
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        Codigo = tercero.StrIdTercero,
                        Descripcion = tercero.StrNombre,
                        Dato1 = tercero.StrDato1,
                        IdSeguridad = tercero.IdSeguridad
                    };

                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }



        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarConPaginacion")]
        public HttpResponseMessage ConsultarConPaginacion(int desde, int hasta)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                List<TblTerceros> Terceros = _tercero.ConsultarConPaginacion(desde, hasta);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = Terceros.Select(d => new
                    {
                        d.IdSeguridad,
                        d.StrIdTercero,
                        Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                        d.IntDv,
                        StrApellido1 = (string.IsNullOrEmpty(d.StrApellido1)) ? string.Empty : d.StrApellido1,
                        StrApellido2 = (string.IsNullOrEmpty(d.StrApellido2)) ? string.Empty : d.StrApellido2,
                        d.StrNombre,
                        StrNombre1 = (string.IsNullOrEmpty(d.StrNombre1)) ? string.Empty : d.StrNombre1,
                        StrNombre2 = (string.IsNullOrEmpty(d.StrNombre2)) ? string.Empty : d.StrNombre2,
                        d.StrNombreComercial,
                        d.DatFechaIngreso,
                        d.DatFechaAct,
                        d.StrDireccion,
                        d.StrTelefono,
                        d.StrCelular,
                        d.IntTipoTercero,
                        d.StrVendedor,
                        d.StrCiudad,
                        //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        d.StrTipoId,
                        d.IntTipoPersona,
                        d.StrMailFE,
                        d.StrMail,
                        d.StrWeb,
                        d.StrFax,
                        d.StrCodPostal,
                        d.IntRegimen,
                        d.StrActividadEco,
                        d.IntResp05,
                        d.IntResp07,
                        d.IntResp09,
                        d.IntResp35,
                        d.IntAutoRetenedor,
                        d.IntGranContribuyente,
                        d.IntTEstado,
                        d.StrLineaNegocio,
                        d.StrSector,
                        d.StrSucursal,
                        d.StrBarrio,
                        d.StrCuenta,
                        d.StrEntidad,
                        d.StrCiudadBanco,
                        d.StrCodigoBanco,
                        d.IntTipoCuenta,
                        d.StrDireccion2,
                        d.DatFechaRetiro,
                        d.StrCausaRetiro,
                        d.IntDescuento,
                        d.IntPorGenDocAux,
                        d.IntCupo,
                        d.IntNoBloqueaxCupo,
                        d.IntPlazo,
                        d.IntDiasGracia,
                        d.IntRetenedorIca,
                        d.IntNoManejaBasesReteIva,
                        d.IntNoManejaBases,
                        d.IntContratoEstabilidad,
                        d.StrDato0,
                        d.StrDato1,
                        d.StrDato2,
                        d.StrDato3,
                        d.StrDato4,
                        d.StrDato5,
                        d.StrDato6,
                        d.StrDato7,
                        d.StrContactoTecnico1,
                        d.StrContactoTecnico2,
                        d.StrRepLegal,
                        d.StrContactoComercal,
                        d.StrContactoCartera,
                        d.StrEan,
                        d.IntDato1,
                        d.IntDato2,
                        d.StrParametro1,
                        d.StrParametro2,
                        d.StrParametro3,
                        d.StrParametro4,
                        d.StrParametro5,
                        d.StrRepresentante,
                        d.StrProvTecnologico,
                        d.StrOtrosDatos

                    })
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }



        /// Consulta de Empresas y Terceros
        #region Empresas_Terceros
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarIdentificacion")]
        public HttpResponseMessage ConsultarIdentificacion(string Codigo_Tercero)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_EmpresasTerceros _Tercero = new Ctrl_EmpresasTerceros(auth);

                List<TblTerceros> tercero = _Tercero.Consultar_Identificacion(Codigo_Tercero);

                object resultado;
                //Resultado de validación con permisos
                resultado = tercero.Select(d => new
                {
                    d.IdSeguridad,
                    d.StrIdTercero,
                    Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                    d.IntDv,
                    StrApellido1 = (string.IsNullOrEmpty(d.StrApellido1)) ? string.Empty : d.StrApellido1,
                    StrApellido2 = (string.IsNullOrEmpty(d.StrApellido2)) ? string.Empty : d.StrApellido2,
                    d.StrNombre,
                    StrNombre1 = (string.IsNullOrEmpty(d.StrNombre1)) ? string.Empty : d.StrNombre1,
                    StrNombre2 = (string.IsNullOrEmpty(d.StrNombre2)) ? string.Empty : d.StrNombre2,
                    d.StrNombreComercial,
                    d.DatFechaIngreso,
                    d.DatFechaAct,
                    d.StrDireccion,
                    d.StrTelefono,
                    d.StrCelular,
                    d.IntTipoTercero,
                    d.StrVendedor,
                    d.StrCiudad,
                    //Nombre_ciudad = d.TblCiudades.StrDescripcion,
                    d.StrTipoId,
                    d.IntTipoPersona,
                    d.StrMailFE,
                    d.StrMail,
                    d.StrWeb,
                    d.StrFax,
                    d.StrCodPostal,
                    d.IntRegimen,
                    d.StrActividadEco,
                    d.IntResp05,
                    d.IntResp07,
                    d.IntResp09,
                    d.IntResp35,
                    d.IntAutoRetenedor,
                    d.IntGranContribuyente,
                    d.IntTEstado,
                    d.StrLineaNegocio,
                    d.StrSector,
                    d.StrSucursal,
                    d.StrBarrio,
                    d.StrCuenta,
                    d.StrEntidad,
                    d.StrCiudadBanco,
                    d.StrCodigoBanco,
                    d.IntTipoCuenta,
                    d.StrDireccion2,
                    d.DatFechaRetiro,
                    d.StrCausaRetiro,
                    d.IntDescuento,
                    d.IntPorGenDocAux,
                    d.IntCupo,
                    d.IntNoBloqueaxCupo,
                    d.IntPlazo,
                    d.IntDiasGracia,
                    d.IntRetenedorIca,
                    d.IntNoManejaBasesReteIva,
                    d.IntNoManejaBases,
                    d.IntContratoEstabilidad,
                    d.StrDato0,
                    d.StrDato1,
                    d.StrDato2,
                    d.StrDato3,
                    d.StrDato4,
                    d.StrDato5,
                    d.StrDato6,
                    d.StrDato7,
                    d.StrContactoTecnico1,
                    d.StrContactoTecnico2,
                    d.StrRepLegal,
                    d.StrContactoComercal,
                    d.StrContactoCartera,
                    d.StrEan,
                    d.IntDato1,
                    d.IntDato2,
                    d.StrParametro1,
                    d.StrParametro2,
                    d.StrParametro3,
                    d.StrParametro4,
                    d.StrParametro5,
                    d.StrRepresentante,
                    d.StrProvTecnologico,
                    d.StrOtrosDatos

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

        #endregion

        /// <summary>
        /// Valida el estado de la cartera del tercero
        /// </summary>
        /// <param name="codigo_terero">Identificación del tercero.</param>
        /// <returns>Estado cartera cliente. 1 = cartera vencida / 0 = cartera activa.</returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ValidarEstadoCartera")]
        public HttpResponseMessage ValidarEstadoCartera(string codigo_tercero)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(auth);

                // Variables globales
                //HGIErp.Ctrl_Administrativo ctrl_adm = new HGIErp.Ctrl_Administrativo();
                //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                //obj_variables_globales = ctrl_adm.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                // Declarar variable
                bool carteraVencida = false;

                // Consultar estado de la cartera del tercero
                //int estadoCartera = Cl_FuncionesBD.ValidaTerceroCarteraVencida(codigo_tercero, ref obj_variables_globales);
                int estadoCartera = _ctrl_funcionesBDErp.ValidaTerceroCarteraVencida(codigo_tercero);


                // Validar estado cartera
                if (estadoCartera == 1)
                {
                    carteraVencida = true;
                }

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, carteraVencida);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ObtenerDatosDian")]
        public HttpResponseMessage ObtenerDatosDian(string IdentificacionAdquiriente, string TipoIdentificacionAdquiriente, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Terceros _objeto = new Ctrl_Terceros(auth);

                HGInetFeAPI.ServicioEmpresas.Empresa DatosDian = _objeto.ConsultarDatosDian(IdentificacionAdquiriente, TipoIdentificacionAdquiriente);

                var resultado = new
                {
                    DatosDian.EmailAdmin,
                    DatosDian.RazonSocial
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

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Terceros/Actualizar")]
        public HttpResponseMessage Actualizar(TblTerceros TblTercero)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);
                
                //Guardamos registro
                TblTerceros tercero = _tercero.Actualizar(TblTercero);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                        tercero.StrIdTercero,
                        tercero.StrTipoId,
                        tercero.IntTipoPersona,
                        tercero.IntDv,
                        tercero.StrApellido1,
                        tercero.StrApellido2,
                        tercero.StrNombre,
                        tercero.StrNombre1,
                        tercero.StrNombre2,
                        tercero.StrNombreComercial,
                        tercero.StrDireccion,
                        tercero.StrMail,
                        tercero.StrMailFE,
                        tercero.StrCiudad,
                        tercero.StrLineaNegocio,
                        tercero.DatFechaIngreso,
                        tercero.StrTelefono,
                        tercero.StrWeb,
                        tercero.DatFechaAct,
                        tercero.StrCelular,
                        tercero.StrFax,
                        tercero.StrCodPostal,
                        tercero.IntTEstado,
                        tercero.IntRegimen,
                        tercero.IntResp05,
                        tercero.IntResp07,
                        tercero.IntResp09,
                        tercero.IntResp35,
                        tercero.IntAutoRetenedor,
                        tercero.IntGranContribuyente,
                        tercero.StrActividadEco,
                        tercero.IntTipoTercero,
                        tercero.StrSector,
                        tercero.StrSucursal,
                        tercero.StrBarrio,
                        tercero.StrVendedor,
                        tercero.StrCuenta,
                        tercero.IntTipoCuenta,
                        tercero.StrEntidad,
                        tercero.StrCiudadBanco,
                        tercero.StrCodigoBanco,
                        tercero.IntDescuento,
                        tercero.IntPorGenDocAux,
                        tercero.IntCupo,
                        tercero.IntNoBloqueaxCupo,
                        tercero.IntPlazo,
                        tercero.IntDiasGracia,
                        tercero.StrCausaRetiro,
                        tercero.StrDireccion2,
                        tercero.DatFechaRetiro,
                        //tercero.IntMarcado,
                        //tercero.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //tercero.IntSms,
                        //tercero.IntMail,
                        //tercero.IntTelefono,
                        //tercero.IntDireccion,
                        //tercero.IntRegimenFiscal,
                        tercero.IntRetenedorIca,
                        tercero.IntNoManejaBasesReteIva,
                        tercero.IntNoManejaBases,
                        tercero.IntContratoEstabilidad,
                        tercero.StrDato0,
                        tercero.StrDato1,
                        tercero.StrDato2,
                        tercero.StrDato3,
                        tercero.StrDato4,
                        tercero.StrDato5,
                        tercero.StrDato6,
                        tercero.StrDato7,
                        tercero.StrContactoTecnico1,
                        tercero.StrContactoTecnico2,
                        tercero.StrRepLegal,
                        tercero.StrContactoComercal,
                        tercero.StrContactoCartera,
                        tercero.StrEan,
                        tercero.IntDato1,
                        tercero.IntDato2,
                        tercero.StrParametro1,
                        tercero.StrParametro2,
                        tercero.StrParametro3,
                        tercero.StrParametro4,
                        tercero.StrParametro5,
                        tercero.StrRepresentante,
                        tercero.StrProvTecnologico,
                        tercero.StrOtrosDatos,
                        tercero.StrCategoriaPuntos,
                        tercero.IdSeguridad,
                    }
                };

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
        [Route("api/Terceros/Insertar")]
        public HttpResponseMessage Insertar(TblTerceros TblTercero)
        {

            try
            {

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTercero.StrIdTercero = TblTercero.StrIdTercero.Trim();
                //Guardamos registro
                TblTerceros tercero = _tercero.Insertar(TblTercero);

                HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);
                TblCiudades ciudad = _ciudad.Consultar(TblTercero.StrCiudad);

                Ctrl_Vinculados _vinculado = new Ctrl_Vinculados(auth);

                TblVinculados obj_vinculado = new TblVinculados();

                var existe_vinculado = _vinculado.ConsultarPorTercero(TblTercero.StrIdTercero);

                if (existe_vinculado.Count == 0 || existe_vinculado == null)
                {
                    obj_vinculado.StrTercero = TblTercero.StrIdTercero;
                    obj_vinculado.IntIdVinculado = "0";
                    obj_vinculado.StrNombre = "Dependencia";
                    obj_vinculado.StrBodega = "0";
                    obj_vinculado.StrZona = TblTercero.StrCiudad;
                    obj_vinculado.StrSector = TblTercero.StrSector;
                    obj_vinculado.StrBarrio = TblTercero.StrBarrio;
                    obj_vinculado.StrVendedor = TblTercero.StrVendedor;
                    obj_vinculado.IntTipoTercero = TblTercero.IntTipoTercero;
                    obj_vinculado.IntEstado = 1;

                    _vinculado.Insertar(obj_vinculado);
                }

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                        tercero.StrIdTercero,
                        tercero.StrTipoId,
                        tercero.IntTipoPersona,
                        tercero.IntDv,
                        tercero.StrApellido1,
                        tercero.StrApellido2,
                        tercero.StrNombre,
                        tercero.StrNombre1,
                        tercero.StrNombre2,
                        tercero.StrNombreComercial,
                        tercero.StrDireccion,
                        tercero.StrMail,
                        tercero.StrMailFE,
                        tercero.StrCiudad,
                        tercero.StrLineaNegocio,
                        tercero.DatFechaIngreso,
                        tercero.StrTelefono,
                        tercero.StrWeb,
                        tercero.DatFechaAct,
                        tercero.StrCelular,
                        tercero.StrFax,
                        tercero.StrCodPostal,
                        tercero.IntTEstado,
                        tercero.IntRegimen,
                        tercero.IntResp05,
                        tercero.IntResp07,
                        tercero.IntResp09,
                        tercero.IntResp35,
                        tercero.IntAutoRetenedor,
                        tercero.IntGranContribuyente,
                        tercero.StrActividadEco,
                        tercero.IntTipoTercero,
                        tercero.StrSector,
                        tercero.StrSucursal,
                        tercero.StrBarrio,
                        tercero.StrVendedor,
                        tercero.StrCuenta,
                        tercero.IntTipoCuenta,
                        tercero.StrEntidad,
                        tercero.StrCiudadBanco,
                        tercero.StrCodigoBanco,
                        tercero.IntDescuento,
                        tercero.IntPorGenDocAux,
                        tercero.IntCupo,
                        tercero.IntNoBloqueaxCupo,
                        tercero.IntPlazo,
                        tercero.IntDiasGracia,
                        tercero.StrCausaRetiro,
                        tercero.StrDireccion2,
                        tercero.DatFechaRetiro,
                        //tercero.IntMarcado,
                        //tercero.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //tercero.IntSms,
                        //tercero.IntMail,
                        //tercero.IntTelefono,
                        //tercero.IntDireccion,
                        //tercero.IntRegimenFiscal,
                        tercero.IntRetenedorIca,
                        tercero.IntNoManejaBasesReteIva,
                        tercero.IntNoManejaBases,
                        tercero.IntContratoEstabilidad,
                        tercero.StrDato0,
                        tercero.StrDato1,
                        tercero.StrDato2,
                        tercero.StrDato3,
                        tercero.StrDato4,
                        tercero.StrDato5,
                        tercero.StrDato6,
                        tercero.StrDato7,
                        tercero.StrContactoTecnico1,
                        tercero.StrContactoTecnico2,
                        tercero.StrRepLegal,
                        tercero.StrContactoComercal,
                        tercero.StrContactoCartera,
                        tercero.StrEan,
                        tercero.IntDato1,
                        tercero.IntDato2,
                        tercero.StrParametro1,
                        tercero.StrParametro2,
                        tercero.StrParametro3,
                        tercero.StrParametro4,
                        tercero.StrParametro5,
                        tercero.StrRepresentante,
                        tercero.StrProvTecnologico,
                        tercero.StrOtrosDatos,
                        tercero.StrCategoriaPuntos,
                        tercero.IdSeguridad,
                    }
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Ya existe un registro con código '" + TblTercero.StrIdTercero + "'.");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Terceros/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_identificacion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

                tercero = _tercero.Eliminar(tercero);

                if (tercero == null)
                    throw new ApplicationException(string.Format("No se eliminó el registro {0}", codigo_identificacion));

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        Identificacion = string.Format("{0} {1}", tercero.StrTipoId, tercero.StrIdTercero),
                        tercero.StrIdTercero,
                        tercero.StrTipoId,
                        tercero.IntTipoPersona,
                        tercero.IntDv,
                        tercero.StrApellido1,
                        tercero.StrApellido2,
                        tercero.StrNombre,
                        tercero.StrNombre1,
                        tercero.StrNombre2,
                        tercero.StrNombreComercial,
                        tercero.StrDireccion,
                        tercero.StrMail,
                        tercero.StrMailFE,
                        tercero.StrCiudad,
                        tercero.StrLineaNegocio,
                        tercero.DatFechaIngreso,
                        tercero.StrTelefono,
                        tercero.StrWeb,
                        tercero.DatFechaAct,
                        tercero.StrCelular,
                        tercero.StrFax,
                        tercero.StrCodPostal,
                        tercero.IntTEstado,
                        tercero.IntRegimen,
                        tercero.IntResp05,
                        tercero.IntResp07,
                        tercero.IntResp09,
                        tercero.IntResp35,
                        tercero.IntAutoRetenedor,
                        tercero.IntGranContribuyente,
                        tercero.StrActividadEco,
                        tercero.IntTipoTercero,
                        tercero.StrSector,
                        tercero.StrSucursal,
                        tercero.StrBarrio,
                        tercero.StrVendedor,
                        tercero.StrCuenta,
                        tercero.IntTipoCuenta,
                        tercero.StrEntidad,
                        tercero.StrCiudadBanco,
                        tercero.StrCodigoBanco,
                        tercero.IntDescuento,
                        tercero.IntPorGenDocAux,
                        tercero.IntCupo,
                        tercero.IntNoBloqueaxCupo,
                        tercero.IntPlazo,
                        tercero.IntDiasGracia,
                        tercero.StrCausaRetiro,
                        tercero.StrDireccion2,
                        tercero.DatFechaRetiro,
                        //tercero.IntMarcado,
                        //tercero.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //tercero.IntSms,
                        //tercero.IntMail,
                        //tercero.IntTelefono,
                        //tercero.IntDireccion,
                        //tercero.IntRegimenFiscal,
                        tercero.IntRetenedorIca,
                        tercero.IntNoManejaBasesReteIva,
                        tercero.IntNoManejaBases,
                        tercero.IntContratoEstabilidad,
                        tercero.StrDato0,
                        tercero.StrDato1,
                        tercero.StrDato2,
                        tercero.StrDato3,
                        tercero.StrDato4,
                        tercero.StrDato5,
                        tercero.StrDato6,
                        tercero.StrDato7,
                        tercero.StrContactoTecnico1,
                        tercero.StrContactoTecnico2,
                        tercero.StrRepLegal,
                        tercero.StrContactoComercal,
                        tercero.StrContactoCartera,
                        tercero.StrEan,
                        tercero.IntDato1,
                        tercero.IntDato2,
                        tercero.StrParametro1,
                        tercero.StrParametro2,
                        tercero.StrParametro3,
                        tercero.StrParametro4,
                        tercero.StrParametro5,
                        tercero.StrRepresentante,
                        tercero.StrProvTecnologico,
                        tercero.StrOtrosDatos,
                        tercero.IdSeguridad,
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConfiguracionTerceroDocumento")]
        public HttpResponseMessage ConfiguracionTerceroDocumento(string codigo_identificacion)
        {
            try
            {

                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        tercero.StrIdTercero,
                        tercero.StrNombre,
                    }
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

        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/ConsultarConPaginacionCG")]
        public HttpResponseMessage ConsultarConPaginacionCG(int desde, int hasta)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

                List<TblTerceros> Terceros = _tercero.ConsultarConPaginacion(desde, hasta);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = Terceros.Select(d => new
                    {
                        Identificacion = string.Format("{0} {1}", d.StrTipoId, d.StrIdTercero),
                        d.StrIdTercero,
                        d.StrTipoId,
                        d.IntTipoPersona,
                        d.IntDv,
                        d.StrApellido1,
                        d.StrApellido2,
                        d.StrNombre,
                        d.StrNombre1,
                        d.StrNombre2,
                        d.StrNombreComercial,
                        d.StrDireccion,
                        d.StrMail,
                        d.StrMailFE,
                        d.StrCiudad,
                        d.StrLineaNegocio,
                        d.DatFechaIngreso,
                        d.StrTelefono,
                        d.StrWeb,
                        d.DatFechaAct,
                        d.StrCelular,
                        d.StrFax,
                        d.StrCodPostal,
                        d.IntTEstado,
                        d.IntRegimen,
                        d.IntResp05,
                        d.IntResp07,
                        d.IntResp09,
                        d.IntResp35,
                        d.IntAutoRetenedor,
                        d.IntGranContribuyente,
                        d.StrActividadEco,
                        d.IntTipoTercero,
                        d.StrSector,
                        d.StrSucursal,
                        d.StrBarrio,
                        d.StrVendedor,
                        d.StrCuenta,
                        d.IntTipoCuenta,
                        d.StrEntidad,
                        d.StrCiudadBanco,
                        d.StrCodigoBanco,
                        d.IntDescuento,
                        d.IntPorGenDocAux,
                        d.IntCupo,
                        d.IntNoBloqueaxCupo,
                        d.IntPlazo,
                        d.IntDiasGracia,
                        d.StrCausaRetiro,
                        d.StrDireccion2,
                        d.DatFechaRetiro,
                        //d.IntMarcado,
                        //d.IntActualizaNombre,
                        ////Nombre_ciudad = d.TblCiudades.StrDescripcion,
                        //d.IntSms,
                        //d.IntMail,
                        //d.IntTelefono,
                        //d.IntDireccion,
                        //d.IntRegimenFiscal,
                        d.IntRetenedorIca,
                        d.IntNoManejaBasesReteIva,
                        d.IntNoManejaBases,
                        d.IntContratoEstabilidad,
                        d.StrDato0,
                        d.StrDato1,
                        d.StrDato2,
                        d.StrDato3,
                        d.StrDato4,
                        d.StrDato5,
                        d.StrDato6,
                        d.StrDato7,
                        d.StrContactoTecnico1,
                        d.StrContactoTecnico2,
                        d.StrRepLegal,
                        d.StrContactoComercal,
                        d.StrContactoCartera,
                        d.StrEan,
                        d.IntDato1,
                        d.IntDato2,
                        d.StrParametro1,
                        d.StrParametro2,
                        d.StrParametro3,
                        d.StrParametro4,
                        d.StrParametro5,
                        d.StrRepresentante,
                        d.StrProvTecnologico,
                        d.StrOtrosDatos,
                        d.StrCategoriaPuntos,
                        d.IdSeguridad,

                    })
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }


        // GET: api/TercerosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Terceros/CalcularDv")]
        public HttpResponseMessage CalcularDv(string codigo_identificacion)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                var resultado = new
                {
                    dv = Cl_Generales.CalculoDv(codigo_identificacion)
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


        // GET: api/TercerosApi
        [AllowAnonymous]
        [HttpGet]
        [Route("api/Terceros/CalcularDvSinAutenticacion")]
        public HttpResponseMessage CalcularDvSinAutenticacion(string codigo_identificacion)
        {
            try
            {
                var resultado = new
                {
                    dv = Cl_Generales.CalculoDv(codigo_identificacion)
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

        #region Servicio web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Terceros/Crear")]
        public HttpResponseMessage Crear(List<Tercero> terceros)
        {
            try
            {

                if (terceros == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía.."));
                if (terceros.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                // agrega los terceros
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<Tercero> terceros_procesados = ctrl_Terceros.Agregar(terceros);

                return Request.CreateResponse(HttpStatusCode.OK, terceros_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        //[JwtAuthentication]
        //[HttpPut]
        //[Route("Api/Terceros/Actualizar")]
        //public HttpResponseMessage Actualizar(List<Tercero> terceros)
        //{
        //    try
        //    {
        //        if (terceros == null)
        //            throw new ArgumentException(string.Format("La petición se encuentra vacía."));
        //        if (terceros.Count() == 0)
        //            throw new ArgumentException(string.Format("La petición se encuentra vacía."));

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

        //        // actualiza los terceros
        //        Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
        //        List<Tercero> documentos_procesados = ctrl_Terceros.Actualizar(terceros);

        //        return Request.CreateResponse(HttpStatusCode.OK, documentos_procesados);
        //    }
        //    catch (Exception excepcion)
        //    {
        //        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
        //    }
        //}

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/Obtener")]
        public HttpResponseMessage Obtener(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_auxiliar))
                    throw new Exception("El Código Auxiliar es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad))
                    throw new Exception("El Código de Ciudad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código de Vendedor es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<TblTerceros> datos = ctrl_Terceros.ObtenerCodigoTercero(numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor);

                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(auth);
                List<HGIData.HGIServiciosWeb.Tercero> resultado = (from item in datos select ctrl_Terceros.ConvertirWS(item, true, "*", codigo_vendedor, "*", ctrl_Vendedores.ObtenerVendedor(codigo_vendedor))).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/Busqueda")]
        public HttpResponseMessage Busqueda(string filtro_busqueda)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtro_busqueda))
                    throw new Exception("El Filtro de Busqueda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<TblTerceros> datos = ctrl_Terceros.Busqueda(filtro_busqueda);

                List<HGIData.HGIServiciosWeb.Objetos.Terceros.TerceroCompleto> resultado = (from tercero in datos select ctrl_Terceros.ConvertirCompleto(tercero, true)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/BusquedaCompleto")]
        public HttpResponseMessage BusquedaCompleto(string filtro_busqueda)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtro_busqueda))
                    throw new Exception("El Filtro de Busqueda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                TblTerceros datos = ctrl_Terceros.ConsultarPorCodigo(filtro_busqueda);

                TerceroCompleto completo = null;

                if (datos != null)
                    completo = ctrl_Terceros.ConvertirCompleto(datos, true);

                return Request.CreateResponse(HttpStatusCode.OK, completo);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/ObtenerConVinculados")]
        public HttpResponseMessage ObtenerConVinculados(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, string codigo_vinculado, string codigo_ciudad_vinculado, string codigo_vendedor_vinculado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_auxiliar))
                    throw new Exception("El Código Auxiliar es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad))
                    throw new Exception("El Código de Ciudad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código de Vendedor es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vinculado))
                    throw new Exception("El Código de Vinculado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad_vinculado))
                    throw new Exception("El Código de Ciudad del Vinculado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor_vinculado))
                    throw new Exception("El Código de Vendedor del Vinculado es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<TblTerceros> datos = ctrl_Terceros.ObtenerCodigoTercero(numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor);

                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(auth);

                List<HGIData.HGIServiciosWeb.Tercero> resultado = (from item in datos select ctrl_Terceros.ConvertirWS(item, true, codigo_vinculado, codigo_vendedor_vinculado, codigo_ciudad_vinculado, ctrl_Vendedores.ObtenerVendedor(codigo_vendedor_vinculado))).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/ObtenerVinculados")]
        public HttpResponseMessage ObtenerVinculados(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, string codigo_vinculado, string codigo_ciudad_vinculado, string codigo_vendedor_vinculado)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_auxiliar))
                    throw new Exception("El Código Auxiliar es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad))
                    throw new Exception("El Código de Ciudad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código de Vendedor es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vinculado))
                    throw new Exception("El Código de Vinculado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad_vinculado))
                    throw new Exception("El Código de Ciudad del Vinculado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor_vinculado))
                    throw new Exception("El Código de Vendedor del Vinculado es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Vinculados ctrl_Vinculados = new Ctrl_Vinculados(auth);
                List<TblVinculados> datos = ctrl_Vinculados.ObtenerVinculado(numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor, codigo_vinculado, codigo_ciudad_vinculado, codigo_vendedor_vinculado);

                List<HGIData.HGIServiciosWeb.TerceroVinculado> resultado = (from item in datos select ctrl_Vinculados.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/ObtenerPorFecha")]
        public HttpResponseMessage ObtenerPorFecha(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_auxiliar))
                    throw new Exception("El Código Auxiliar es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad))
                    throw new Exception("El Código de Ciudad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código de Vendedor es obligatorio.");

                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");

                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");

                if (fecha_inicial > fecha_final)
                    throw new ApplicationException("La fecha inicial debe ser menor o igual a la final");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<Tercero> datos = ctrl_Terceros.ObtenerPorFecha(numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor, fecha_inicial, fecha_final);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/ObtenerDetalladoIdSeguridad")]
        public HttpResponseMessage ObtenerDetalladoIdSeguridad(Guid id_seguridad, bool tercero_completo)
        {
            try
            {
                if (id_seguridad == Guid.Empty || id_seguridad == null)
                    throw new Exception("Id de seguridad del tercero es Obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                Tercero datos = ctrl_Terceros.ObtenerDetalladoIdSeguridad(id_seguridad, tercero_completo);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_auxiliar))
                    throw new Exception("El Código Auxiliar es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad))
                    throw new Exception("El Código de Ciudad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código de Vendedor es obligatorio.");
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<TerceroLista> datos = ctrl_Terceros.ObtenerLista(numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Terceros/ObtenerResumen")]
        public HttpResponseMessage ObtenerResumen(string numero_identificacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                TerceroValores datos = ctrl_Terceros.ObtenerResumen(numero_identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/TercerosMovil/Obtener")]
        public HttpResponseMessage ConsultarLista(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, int numero_registros, int numero_pagina, DateTime fecha_actualizacion, bool tercero_vinculado = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_identificacion))
                    throw new Exception("El Número de Identificación del Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_auxiliar))
                    throw new Exception("El Código Auxiliar es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_tercero))
                    throw new Exception("El Tipo de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_ciudad))
                    throw new Exception("El Código de la Ciudad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<Tercero> datos = ctrl_Terceros.ConsultarLista(auth.App_Usuario, numero_identificacion, codigo_auxiliar, codigo_estado, tipo_tercero, codigo_ciudad, codigo_vendedor, numero_registros, numero_pagina, fecha_actualizacion, tercero_vinculado);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/TercerosMovil/ObtenerActualizados")]
        public HttpResponseMessage ObtenerActualizados(int numero_registros, int numero_pagina, DateTime fecha_actualizacion)
        {
            try
            {
                if (numero_registros <= 0)
                    throw new Exception("El Número de Registros debe ser mayor que cero.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(auth);
                List<Tercero> datos = ctrl_Terceros.ObtenerActualizados(numero_registros, numero_pagina, fecha_actualizacion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

    }
}