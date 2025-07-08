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
using HGICtrlGeneral.Configuracion;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.CRM;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Casos/{action}")]
    public class CasosApiController : ApiController
    {
        // Código permiso
        private string CodigoOpcion = CodigosPermisos.CrmCasos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_ReferenciasCasos };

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
        [HttpPost]
        public HttpResponseMessage Obtener([FromBody] DataSourceLoadOptions loadOptions, [FromUri] int skip, [FromUri] int take, [FromUri] bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray combinedFilter = new JArray();
                JArray customFilterEmpresa = new JArray(new object[] { "IntEmpresa", "=", auth.App_Parametros.UsuarioCodigoEmpresa });

                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }

                combinedFilter.Add(customFilterEmpresa);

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
        /// Consulta lista de casos sin paginar.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de casos</returns>
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Obtener([FromBody] DataSourceLoadOptions loadOptions, [FromUri] bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray combinedFilter = new JArray();
                JArray customFilterEmpresa = new JArray(new object[] { "IntEmpresa", "=", auth.App_Parametros.UsuarioCodigoEmpresa });

                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }

                combinedFilter.Add(customFilterEmpresa);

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

                Ctrl_Referencias _ctrlRef = new Ctrl_Referencias(auth);
                var referencia_valida = _ctrlRef.TerceroReferenciaValida(Objeto.StrTercero, Objeto.StrReferencia);
                //var referencia_valida = true;

                if (!referencia_valida)
                {
                    throw new ApplicationException("Tercero Referencia Invalido.");
                }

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
                Ctrl_CorreosEnviados ctrl_correos = new Ctrl_CorreosEnviados(auth);

                Ctrl_Referencias _ctrlRef = new Ctrl_Referencias(auth);
                var referencia_valida = _ctrlRef.TerceroReferenciaValida(Objeto.StrTercero, Objeto.StrReferencia);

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
                    detalle.StrUsuarioEmail = Objeto.Datos_Eventos_StrUsuarioEmail;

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
                        detalle.StrUsuarioEmail = Objeto.Datos_Eventos_StrUsuarioEmail;

                        detalle = _ctrlDE.Guardar(detalle, true);
                    }
                }

                int Cod_envio = 0;
                object Datos_Envio = new List<object>();

                if (!string.IsNullOrWhiteSpace(Objeto.Datos_Eventos_StrUsuarioEmail))
                {
                    Ctrl_ProcesosCrm ctrl_procesos_crm = new Ctrl_ProcesosCrm(auth);
                    string correo_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");
                    ctrl_procesos_crm.EnviarMailCasos(data.IntIdEvento, data.StrTercero, data.StrTipoEvento, data.IntNivel.Value, Convert.ToInt32(data.IntEstado), data.StrDescripcion, detalle.StrDetalle, data.StrSolucion, "4", detalle.StrUsuarioEmail, detalle.StrActividad, ref Cod_envio, correo_defecto);

                    if (Cod_envio > 0)
                    {
                        List<TblCorreosEnviados> datos_envio = ctrl_correos.Consultar(Cod_envio);

                        Datos_Envio = datos_envio.Select(item => new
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
                    }
                }

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos_Envio = Datos_Envio,
                    Datos = Convertir(data),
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
            public string Datos_Eventos_StrUsuarioEmail { get; set; }

        }


        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage CerrarCaso(TblEventos Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Casos _ctrl = new Ctrl_Casos(auth);

                Ctrl_Referencias _ctrlRef = new Ctrl_Referencias(auth);
                var referencia_valida = _ctrlRef.TerceroReferenciaValida(Objeto.StrTercero, Objeto.StrReferencia);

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

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Casos/Crear")]
        public HttpResponseMessage Crear(List<Casos> datos_registros)
        {
            try
            {
                if (datos_registros == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (datos_registros.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<Casos> lista_registros = ctrl_Casos.Agregar(datos_registros);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Casos/CrearActividades")]
        public HttpResponseMessage CrearActividades(List<ActividadCasos> datos_registros)
        {
            try
            {
                if (datos_registros == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (datos_registros.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_DetalleEventos ctrl_DetalleEventos = new Ctrl_DetalleEventos(auth);
                List<ActividadCasos> lista_registros = ctrl_DetalleEventos.Agregar(datos_registros);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Casos/Editar")]
        public HttpResponseMessage Editar(List<Casos> datos_registros)
        {
            try
            {
                if (datos_registros == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (datos_registros.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<Casos> lista_registros = ctrl_Casos.Actualizar(datos_registros);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Casos/EditarCompleto")]
        public HttpResponseMessage EditarCompleto(CasoSmart datos_registro)
        {
            try
            {
                if (datos_registro == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                Casos caso_edicion = ctrl_Casos.ActualizarConActividad(datos_registro.DatosCaso, datos_registro.DatosAgenda, datos_registro.TipoActividad);

                return Request.CreateResponse(HttpStatusCode.OK, caso_edicion);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ReferenciasCasos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_referencia, string codigo_marca, string codigo_linea)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_referencia))
                    throw new Exception("El Código de Referencia es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_marca))
                    throw new Exception("El Código de la Marca es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_linea))
                    throw new Exception("El Código de la Línea es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Referencias ctrl_Referencias = new Ctrl_Referencias(auth);
                List<TblReferencias> datos = ctrl_Referencias.ConsultarLista(codigo_referencia, codigo_marca, codigo_linea);

                Referencia references = new Referencia();
                List<HGIData.HGIServiciosWeb.Referencia> resultado = (from item in datos select references.Convertir(item)).ToList();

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
        [Route("Api/ReferenciasCasos/ObtenerDetalladas")]
        public HttpResponseMessage ObtenerDetalladas(string codigo_referencia, string codigo_marca, string codigo_linea)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_referencia))
                    throw new Exception("El Código de la Referencia es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_marca))
                    throw new Exception("El Usuario es Marca.");
                if (string.IsNullOrWhiteSpace(codigo_linea))
                    throw new Exception("El Código de la Línea es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Referencias ctrl_Referencias = new Ctrl_Referencias(auth);
                List<ReferenciaDetallada> datos = ctrl_Referencias.ConsultaDetallada(codigo_referencia, codigo_marca, codigo_linea);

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
        [Route("Api/Casos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_tercero, string codigo_aplicativo, string codigo_area, string codigo_tipo, string codigo_nivel,
            string codigo_estado, string codigo_causa, string codigo_diagnostico, string Prioridad, int requiere_accion, string usuario_solicito,
            string usuario_recibio, string usuario_atendio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_aplicativo))
                    throw new Exception("El Código de la Referencia es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código del Área es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tipo))
                    throw new Exception("El Código del Tipo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_nivel))
                    throw new Exception("El Código del Nivel es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_causa))
                    throw new Exception("El Código de la Causa es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_diagnostico))
                    throw new Exception("El Código del Diagnóstico es obligatorio.");
                if (string.IsNullOrWhiteSpace(Prioridad))
                    throw new Exception("El Código de la Prioridad es obligatorio.");
                if (requiere_accion < 0)
                    throw new Exception("El valor de Acción Correctiva es inválido.");
                if (string.IsNullOrWhiteSpace(usuario_solicito))
                    throw new Exception("El Usuario que Solicita es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario_recibio))
                    throw new Exception("El Usuario que Recibe es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario_atendio))
                    throw new Exception("El Usuario que Atendió es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<TblEventos> datos = ctrl_Casos.ConsultarLista(codigo_tercero, codigo_aplicativo, codigo_area, codigo_tipo, codigo_nivel, codigo_estado, codigo_causa, codigo_diagnostico, Prioridad, requiere_accion, usuario_solicito, usuario_recibio, usuario_atendio);

                Casos casos = new Casos();
                List<HGIData.HGIServiciosWeb.Casos> resultado = (from item in datos select casos.Convertir(item)).ToList();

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
        [Route("Api/Casos/ObtenerPorFechas")]
        public HttpResponseMessage ObtenerPorFechas(string codigo_tercero, string codigo_aplicativo, string codigo_area, string codigo_tipo,
            string codigo_nivel, string codigo_estado, string codigo_causa, string codigo_diagnostico, string Prioridad, int requiere_accion,
            string usuario_solicito, string usuario_recibio, string usuario_atendio, DateTime fecha_inicial, DateTime fecha_final, int opcion_fecha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_aplicativo))
                    throw new Exception("El Código de la Referencia es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código del Área es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tipo))
                    throw new Exception("El Código del Tipo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_nivel))
                    throw new Exception("El Código del Nivel es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_causa))
                    throw new Exception("El Código de la Causa es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_diagnostico))
                    throw new Exception("El Código del Diagnóstico es obligatorio.");
                if (string.IsNullOrWhiteSpace(Prioridad))
                    throw new Exception("El Código de la Prioridad es obligatorio.");
                if (requiere_accion < 0)
                    throw new Exception("El valor de Acción Correctiva es inválido.");
                if (string.IsNullOrWhiteSpace(usuario_solicito))
                    throw new Exception("El Usuario que Solicita es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario_recibio))
                    throw new Exception("El Usuario que Recibe es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario_atendio))
                    throw new Exception("El Usuario que Atendió es obligatorio.");
                if (opcion_fecha < 0)
                    throw new Exception("La Opción de Fecha de Búsqueda es obligatoria.");
                if (fecha_inicial > fecha_final)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<Casos> datos = ctrl_Casos.ObtenerPorFechas(codigo_tercero, codigo_aplicativo, codigo_area, codigo_tipo, codigo_nivel, codigo_estado,
                    codigo_causa, codigo_diagnostico, Prioridad, requiere_accion, usuario_solicito, usuario_recibio, usuario_atendio, fecha_inicial,
                    fecha_final, opcion_fecha);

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
        [Route("Api/Casos/ObtenerDetallados")]
        public HttpResponseMessage ObtenerDetallados(string numero_caso, string codigo_tercero, string codigo_aplicativo,
            string codigo_area, string codigo_tipo, string codigo_nivel, string codigo_estado, string codigo_causa,
            string codigo_diagnostico, string prioridad, int requiere_accion, string usuario_solicito, string usuario_recibio,
            string usuario_atendio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_caso))
                    throw new Exception("El Número del Caso es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_aplicativo))
                    throw new Exception("El Código de la Referencia es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código del Área es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tipo))
                    throw new Exception("El Código del Tipo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_nivel))
                    throw new Exception("El Código del Nivel es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_causa))
                    throw new Exception("El Código de la Causa es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_diagnostico))
                    throw new Exception("El Código del Diagnóstico es obligatorio.");
                if (string.IsNullOrWhiteSpace(prioridad))
                    throw new Exception("El Código de la Prioridad es obligatorio.");
                if (requiere_accion < 0)
                    throw new Exception("El valor de Acción Correctiva es inválido.");
                if (string.IsNullOrWhiteSpace(usuario_solicito))
                    throw new Exception("El Usuario que Solicita es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario_recibio))
                    throw new Exception("El Usuario que Recibe es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario_atendio))
                    throw new Exception("El Usuario que Atendió es obligatorio.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<CasosDetallada> datos = ctrl_Casos.ObtenerDetallado(codigo_tercero, codigo_aplicativo, codigo_area, codigo_tipo, codigo_nivel,
                    codigo_estado, codigo_causa, codigo_diagnostico, prioridad, requiere_accion, usuario_solicito, usuario_recibio,
                    usuario_atendio, numero_caso);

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
        [Route("Api/Casos/ObtenerPorNumero")]
        public HttpResponseMessage ObtenerPorNumero(string numero_caso)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_caso))
                    throw new Exception("El Número de Caso es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<TblEventos> datos = ctrl_Casos.ObtenerPorNumero(numero_caso);

                Casos casos = new Casos();
                List<HGIData.HGIServiciosWeb.Casos> resultado = (from item in datos select casos.Convertir(item)).ToList();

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
        [Route("Api/Casos/ObtenerPorTercero")]
        public HttpResponseMessage ObtenerPorTercero(string numero_caso, string codigo_tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_caso))
                    throw new Exception("El Número de Caso es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<Casos> datos = ctrl_Casos.ObtenerPorNumeros(numero_caso, codigo_tercero);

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
        [Route("Api/Casos/ObtenerPorNumeros")]
        public HttpResponseMessage ObtenerPorNumeros(string numeros, string tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numeros))
                    throw new Exception("El Número de Caso es obligatorio.");

                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<Casos> datos = ctrl_Casos.ObtenerPorNumeros(numeros, tercero);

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
        [Route("Api/Casos/ObtenerPorActividad")]
        public HttpResponseMessage ObtenerPorActividad(string codigo_actividad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de Estado de Búsqueda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DetalleEventos ctrl_DetalleEventos = new Ctrl_DetalleEventos(auth);
                List<TblDetalleEventos> datos = ctrl_DetalleEventos.ObtenerPorActividad(codigo_actividad);

                ActividadCasos actividades_casos = new ActividadCasos();
                List<HGIData.HGIServiciosWeb.ActividadCasos> resultado = (from item in datos select actividades_casos.Convertir(item)).ToList();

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
        [Route("Api/Casos/ObtenerActividadesDetalladas")]
        public HttpResponseMessage ObtenerActividadesDetalladas(string numero_caso, string nivel, string tipo, string actividad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(numero_caso))
                    throw new Exception("El Número del Caso es obligatorio.");

                if (string.IsNullOrWhiteSpace(nivel))
                    throw new Exception("El Código del Nivel es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo))
                    throw new Exception("El Código del Tipo es obligatorio.");

                if (string.IsNullOrWhiteSpace(actividad))
                    throw new Exception("El Código del Actividad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                List<ActividadCasosDatallada> datos = ctrl_Casos.ObtenerDetalla(numero_caso, nivel, tipo, actividad);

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
        [Route("Api/Casos/ObtenerDetalladoIdSeguridad")]
        public HttpResponseMessage ObtenerDetalladoIdSeguridad(Guid id_seguridad)
        {
            try
            {
                if (id_seguridad == Guid.Empty || id_seguridad == null)
                    throw new Exception("El Id de Seguridad del Caso es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                CasosDetallada datos = ctrl_Casos.ObtenerDetalladoIdSeguridad(id_seguridad);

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
