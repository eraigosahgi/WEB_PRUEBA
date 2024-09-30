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
using HGICtrlCrm.Servicio;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Usuarios;
using Newtonsoft.Json.Linq;
using HGICtrlGeneral;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo;
using HGICtrlCrm;
using HGICtrlGeneral.Terceros;
using Newtonsoft.Json;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Casos/{action}")]
    public class CasosApiController : ApiController
    {
        // Código permiso
        private string CodigoOpcion = CodigosPermisos.CrmCasos;

        #region Consultar
        /// <summary>
        /// Obtiene todos los casos
        /// </summary>
        /// <param name="valida_permiso">Opción para validar o no permisos.</param>
        /// <returns>Lista de casos</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Invocar método del controlador
                List<TblEventos> datos = _ctrl.Consultar();

                // Armar objeto de respuesta
                object resultado;
                resultado = new
                {
                    // Permisos
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    // Datos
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

        /// <summary>
        /// Consulta caso por medio del código.
        /// </summary>
        /// <param name="codigo_caso">Número del caso.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Datos del caso.</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_caso, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Obtener caso
                TblEventos datos = _ctrl.Consultar(codigo_caso);

                // Validar si se obtuvieron atos
                if (datos == null)
                {
                    // Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, datos);
                }

                // Armar objeto de respuesta
                object resultado;
                resultado = new
                {
                    // Permisos
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    // Datos
                    Datos = Convertir(datos)
                };

                // Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                // Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Consulta casos de forma paginada.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de casos</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Consultar registros
                var resultado = _ctrl.Obtener(loadOptions);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de casos sin paginar.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de casos</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Consultar registros
                var resultado = _ctrl.Obtener(loadOptions);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de casos del tercero por medio del número de identificación de forma paginada.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de casos del tercero.</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarPorTercero(DataSourceLoadOptions loadOptions, int skip, int take, string codigo_tercero, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Agregar filtro tercero a las opciones de carga para que solo carguen los casos del tercero
                var internalFilter = new JArray(loadOptions.Filter);
                JArray customFilter = new JArray(new object[] { "StrTercero", "=", codigo_tercero });
                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }
                combinedFilter.Add(customFilter);
                loadOptions.Filter = combinedFilter;

                // Consultar registros
                var resultado = _ctrl.Obtener(loadOptions);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de casos del tercero por medio del número de identificación sin paginar.
        /// </summary>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de casos del tercero.</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarPorTercero(DataSourceLoadOptions loadOptions, string codigo_tercero, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Validar si el código del tercero está vacío
                if (!string.IsNullOrEmpty(codigo_tercero))
                {
                    // Agregar filtro tercero a las opciones de carga para que solo carguen los casos del tercero
                    var internalFilter = new JArray(loadOptions.Filter);
                    JArray customFilter = new JArray(new object[] { "StrTercero", "=", codigo_tercero });
                    JArray combinedFilter = new JArray();
                    if (loadOptions.Filter != null)
                    {
                        combinedFilter.Add(internalFilter);
                        combinedFilter.Add("and");
                    }
                    combinedFilter.Add(customFilter);
                    loadOptions.Filter = combinedFilter;
                }

                // Consultar registros
                var resultado = _ctrl.Obtener(loadOptions);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Obtiene los permisos del usuario actual
        /// </summary>
        /// <returns>Lista de permisos del usuario</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerPermisos()
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Permisos ctrl = new Ctrl_Permisos(auth);

                // Consultar permisos del usuario
                var resultado = ctrl.ConsultarPorUsuario(auth.App_Usuario, CodigoOpcion, auth.Periodo_de_gracia);

                // Devolver respuesta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Agrega nuevos casos
        /// </summary>
        /// <param name="Objeto"></param>
        /// <returns>Datos del nuevo caso</returns>
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblEventos Objeto)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);

                var empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                Objeto.StrDiagnostico = empresa.TblDiagnosticosDef;
                Objeto.StrCausa = empresa.TblCausasDef;
                Objeto.IntNivel = short.Parse(empresa.TblNivelEventoDef);
                Objeto.IntEstado = empresa.TblEstadosDef;

                int consecutivoUltimoCaso = 0;

                // Obtener consecutivo del último caso
                consecutivoUltimoCaso = _ctrl.ConsultarUltimoCaso();

                // Actualizar consecutivo para el nuevo caso
                Objeto.IntIdEvento = consecutivoUltimoCaso + 1;

                // Obtener y actualizar fecha actual del caso
                Objeto.DatFecha = DateTime.Now;

                // Obtener y actualizar fecha ultima act
                Objeto.DatFechaUltAct = DateTime.Now;

                // Obtener y actualizar usuario actual que atentió el caso
                Objeto.StrRecibio = auth.App_Usuario;

                // Obtener y actualizar usuario actual que recibió el caso
                Objeto.StrAtendio = auth.App_Usuario;

                Objeto.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                if (Objeto.StrTipoEventoI == null)
                {
                    Objeto.StrTipoEventoI = "0";
                }

                if (Objeto.Oportunidad == null)
                {
                    Objeto.Oportunidad = "0";
                }

                // Guardar registro
                TblEventos datos = _ctrl.Insertar(Objeto);

                // Se inserta evento relacionado para cuando cree caso desde otro
                if (Objeto.IntEventoOrigen != 0)
                {
                    Ctrl_EventosRelacionados _evrela = new Ctrl_EventosRelacionados(auth);

                    TblEventosRelacionados datos_rela = new TblEventosRelacionados
                    {
                        IntEmpresa = Objeto.IntEmpresa,
                        IntEventoPPal = Objeto.IntIdEvento,
                        IntEventoRalacionado = Objeto.IntEventoOrigen
                    };

                    _evrela.Insertar(datos_rela);
                }

                // Generar respuesta
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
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


        /// <summary>
        /// Crear caso desde detalle
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage CrearCaso(TblEventos Objeto)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                // Instanciar objeto del controlador
                Ctrl_ProcesosCrm _ctrl_crm = new Ctrl_ProcesosCrm(auth);

                var resultado = _ctrl_crm.CreaCaso(Objeto.StrDescripcion, Objeto.StrTercero, Objeto.StrTipoEvento, Objeto.StrReferencia, Objeto.StrSolicito, "0", 0, 0, "", DateTime.MinValue, Objeto.IntIdEvento, true);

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
        /// <summary>
        /// Elimina casos por medio del ID de seguridad
        /// </summary>
        /// <param name="codigo_caso">ID de seguridad del caso.</param>
        /// <returns>Datos del caso eliminado.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage Eliminar(Guid codigo_caso)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Obtener registro
                TblEventos caso = _ctrl.Consultar(codigo_caso);

                // Eliminar registro
                caso = _ctrl.Eliminar(caso);

                // Armar objeto de respuesta
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(caso)
                };

                // Devolver resultado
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
        public HttpResponseMessage AtenderCaso(int codigo_caso)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                TblEventos tabla = _ctrl.AtenderCaso(codigo_caso);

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
        public HttpResponseMessage Actualizar(TblEventosFinalizar Objeto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                Ctrl_Referencias _ctrlRef = new Ctrl_Referencias(auth);
                //var referencia_valida = _ctrlRef.TerceroReferenciaValida(Objeto.StrTercero, Objeto.StrReferencia);
                var referencia_valida = true;

                //Ctrl_ProcesosAdmin _ctrl_admin = new Ctrl_ProcesosAdmin(auth);
                //var referencia_valida = _ctrl_admin.TerceroReferenciaValida(Objeto.StrTercero, Objeto.StrReferencia, DateTime.Now);
                if (!referencia_valida)
                {
                    throw new ApplicationException("Tercero Referencia Invalido.");
                }

                string objeto = JsonConvert.SerializeObject(Objeto);

                TblEventos evento = new TblEventos();

                JsonConvert.PopulateObject(objeto, evento);

                TblEventos data = _ctrl.Actualizar(evento);

                Ctrl_DetalleEventos _ctrlDE = new Ctrl_DetalleEventos(auth);

                var sin_finalizar = _ctrlDE.ConsultarSinFinalizar(data.IntIdEvento);

                TblDetalleEventos detalle = new TblDetalleEventos();
                if (sin_finalizar)
                {
                    detalle.IntEvento = data.IntIdEvento;
                    detalle.IntTransaccion = data.IntTransaccion;
                    detalle.IntDocumento = data.IntDocumento;
                    detalle.IntEstadoEvento = data.IntEstado;
                    detalle.IntNivel = data.IntNivel;
                    detalle.StrTipoEvento = data.StrTipoEvento;
                    detalle.StrDetalle = Objeto.Datos_Eventos_StrDetalle;
                    detalle.StrActividad = Objeto.Datos_Eventos_StrActividad;

                    detalle = _ctrlDE.Actualizar(detalle);
                }
                else
                {
                    {
                        detalle.IntEvento = data.IntIdEvento;
                        detalle.IntTransaccion = data.IntTransaccion;
                        detalle.IntDocumento = data.IntDocumento;
                        detalle.IntEstadoEvento = data.IntEstado;
                        detalle.IntNivel = data.IntNivel;
                        detalle.StrTipoEvento = data.StrTipoEvento;
                        detalle.StrDetalle = "Escalamiento";
                        detalle.StrActividad = Objeto.Datos_Eventos_StrActividad;

                        detalle = _ctrlDE.Guardar(detalle, true);
                    }
                }


                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(data)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        //
        public class TblEventosFinalizar
        {
            public short IntEmpresa { get; set; }
            public int IntIdEvento { get; set; }
            public string IntTransaccion { get; set; }
            public int IntDocumento { get; set; }
            public Nullable<System.DateTime> DatFecha { get; set; }
            public string StrTercero { get; set; }
            public string Oportunidad { get; set; }
            public string StrSolicito { get; set; }
            public string StrRecibio { get; set; }
            public string StrAtendio { get; set; }
            public string StrUsuarioAsignado { get; set; }
            public string StrUsuarioCerro { get; set; }
            public Nullable<System.DateTime> DatFechaSol { get; set; }
            public string StrReferencia { get; set; }
            public string StrTipoEventoI { get; set; }
            public string StrDescripcion { get; set; }
            public string StrDiagnostico { get; set; }
            public Nullable<System.DateTime> DatFechaDiagnostico { get; set; }
            public Nullable<System.DateTime> DatFechaCerro { get; set; }
            public Nullable<System.DateTime> DatFechaUltAct { get; set; }
            public Nullable<System.DateTime> DatFechaProy { get; set; }
            public Nullable<System.DateTime> DatFecha2 { get; set; }
            public Nullable<System.DateTime> DatFecha3 { get; set; }
            public Nullable<System.DateTime> DatFecha4 { get; set; }
            public string StrSolucion { get; set; }
            public string StrCausa { get; set; }
            public string StrArea { get; set; }
            public string StrTiempo { get; set; }
            public Nullable<decimal> IntValor { get; set; }
            public Nullable<short> IntActualizado { get; set; }
            public Nullable<short> IntPrioridad { get; set; }
            public string StrTipoEvento { get; set; }
            public Nullable<short> IntNivel { get; set; }
            public string IntEstado { get; set; }
            public string StrVersion { get; set; }
            public Nullable<short> IntReqAccion { get; set; }
            public Nullable<int> IntAccion { get; set; }
            public Nullable<short> IntSatisfaccion { get; set; }
            public Nullable<short> IntEnvioEmail { get; set; }
            public int IntEventoOrigen { get; set; }
            public System.Guid IdSeguridad { get; set; }
            public Nullable<System.DateTime> DatFechaInicio { get; set; }
            public string StrParametro4 { get; set; }
            public Nullable<int> IntPorAvance { get; set; }
            public string Datos_Eventos_StrDetalle { get; set; }
            public string Datos_Eventos_StrActividad { get; set; }

        }


        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage CerrarCaso(TblEventos Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                Ctrl_ProcesosAdmin _ctrl_admin = new Ctrl_ProcesosAdmin(auth);

                var referencia_valida = _ctrl_admin.TerceroReferenciaValida(Objeto.StrTercero, Objeto.StrReferencia, DateTime.Now);

                if (!referencia_valida)
                {
                    throw new ApplicationException("Tercero Referencia Invalido.");
                }

                Objeto.DatFechaCerro = DateTime.Now;
                Objeto.StrUsuarioCerro = auth.App_Usuario;

                TblEventos tabla = _ctrl.Actualizar(Objeto);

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

        #endregion

        #region Convertir        
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblEventos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblEventos> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdEvento,
                res.IntEmpresa,
                res.IntTransaccion,
                res.IntDocumento,
                res.DatFecha,
                res.StrTercero,
                res.Oportunidad,
                res.StrSolicito,
                res.StrRecibio,
                res.StrAtendio,
                res.StrUsuarioAsignado,
                res.StrUsuarioCerro,
                res.DatFechaSol,
                res.StrReferencia,
                res.StrTipoEventoI,
                res.StrDescripcion,
                res.StrDiagnostico,
                res.DatFechaDiagnostico,
                res.DatFechaCerro,
                res.DatFechaUltAct,
                res.DatFechaProy,
                res.DatFecha2,
                res.DatFecha3,
                res.DatFecha4,
                res.StrSolucion,
                res.StrCausa,
                res.StrArea,
                res.StrTiempo,
                res.IntValor,
                res.IntActualizado,
                res.IntPrioridad,
                res.StrTipoEvento,
                res.IntNivel,
                res.IntEstado,
                res.StrVersion,
                res.IntReqAccion,
                res.IntAccion,
                res.IntSatisfaccion,
                res.IntEnvioEmail,
                res.IntEventoOrigen,
                res.IdSeguridad,
                res.DatFechaInicio,
                res.StrParametro4,
                res.IntPorAvance,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblEventos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblEventos res)
        {

            object resultado = new
            {
                res.IntIdEvento,
                res.IntEmpresa,
                res.IntTransaccion,
                res.IntDocumento,
                res.DatFecha,
                res.StrTercero,
                res.Oportunidad,
                res.StrSolicito,
                res.StrRecibio,
                res.StrAtendio,
                res.StrUsuarioAsignado,
                res.StrUsuarioCerro,
                res.DatFechaSol,
                res.StrReferencia,
                res.StrTipoEventoI,
                res.StrDescripcion,
                res.StrDiagnostico,
                res.DatFechaDiagnostico,
                res.DatFechaCerro,
                res.DatFechaUltAct,
                res.DatFechaProy,
                res.DatFecha2,
                res.DatFecha3,
                res.DatFecha4,
                res.StrSolucion,
                res.StrCausa,
                res.StrArea,
                res.StrTiempo,
                res.IntValor,
                res.IntActualizado,
                res.IntPrioridad,
                res.StrTipoEvento,
                res.IntNivel,
                res.IntEstado,
                res.StrVersion,
                res.IntReqAccion,
                res.IntAccion,
                res.IntSatisfaccion,
                res.IntEnvioEmail,
                res.IntEventoOrigen,
                res.IdSeguridad,
                res.DatFechaInicio,
                res.StrParametro4,
                res.IntPorAvance,
            };

            return resultado;
        }
        #endregion
    }
}
