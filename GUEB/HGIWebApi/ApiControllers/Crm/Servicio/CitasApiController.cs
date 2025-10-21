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
using HGICtrlCrm;
using HGICtrlNomina.Maestros;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Citas/{action}")]
    public class CitasApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.CrmCitas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Agenda };

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblCitas Objeto, bool valida_permiso = true)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                if (Objeto.BitTodoDia == true)
                {
                    Objeto.DatFinal = new DateTime(Objeto.DatFinal.Value.Year, Objeto.DatFinal.Value.Month, Objeto.DatFinal.Value.Day, 0, 0, 0);
                    Objeto.DatInicio = new DateTime(Objeto.DatInicio.Value.Year, Objeto.DatInicio.Value.Month, Objeto.DatInicio.Value.Day, 0, 0, 0);
                }
                else
                {
                    Objeto.DatFinal = Objeto.DatFinal.Value.AddHours(-5);
                    Objeto.DatInicio = Objeto.DatInicio.Value.AddHours(-5);
                }

                Objeto.StrUsuarioCreo = auth.App_Usuario;


                //Guardamos registro
                TblCitas tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage InsertarNew(FormDataCollection form, string param_filtro)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                var values = form.Get("values");

                var newRegistro = new TblCitas();

                newRegistro.Oportunidad = param_filtro;

                JsonConvert.PopulateObject(values, newRegistro, new JsonSerializerSettings
                {
                    DateTimeZoneHandling = DateTimeZoneHandling.Local
                });

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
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
        public HttpResponseMessage Actualizar(TblCitas Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                if (Objeto.BitTodoDia == true)
                {
                    Objeto.DatFinal = new DateTime(Objeto.DatFinal.Value.Year, Objeto.DatFinal.Value.Month, Objeto.DatFinal.Value.Day, 0, 0, 0);
                    Objeto.DatInicio = new DateTime(Objeto.DatInicio.Value.Year, Objeto.DatInicio.Value.Month, Objeto.DatInicio.Value.Day, 0, 0, 0);
                }
                else
                {
                    Objeto.DatFinal = Objeto.DatFinal.Value.AddHours(-5);
                    Objeto.DatInicio = Objeto.DatInicio.Value.AddHours(-5);
                }

                TblCitas tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage ActualizarMultiple(List<TblCitas> Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                foreach (var item in Objeto)
                {
                    if (item.BitTodoDia == true)
                    {
                        item.DatFinal = new DateTime(item.DatFinal.Value.Year, item.DatFinal.Value.Month, item.DatFinal.Value.Day, 0, 0, 0);
                        item.DatInicio = new DateTime(item.DatInicio.Value.Year, item.DatInicio.Value.Month, item.DatInicio.Value.Day, 0, 0, 0);
                    }
                    else
                    {
                        item.DatFinal = item.DatFinal.Value.AddHours(-5);
                    }

                    _ctrl.Actualizar(item);
                }

                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form, bool valida_permiso = true)

        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.ActualizarNew(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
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
        public HttpResponseMessage Eliminar(int codigo_ctrl, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Eliminar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                TblCitas cita = _ctrl.Consultar(codigo_ctrl);

                _ctrl.Eliminar(cita);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage EliminarNew(FormDataCollection form)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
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

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                List<TblCitas> datos = _ctrl.Consultar();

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

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarOportunidad(string oportunidad, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                List<TblCitas> datos = _ctrl.Consultar(oportunidad);

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,

                    Datos = datos.Select(d => new
                    {
                        id = d.IdCita,
                        startDate = d.DatInicio,
                        endDate = d.DatFinal,
                        text = d.StrUsuario,
                        observaciones = d.StrObservaciones,
                        hora_inicio = (d.DatInicio.HasValue) ? d.DatInicio.Value.ToString("HH:mm") : "",
                        hora_fin = (d.DatFinal.HasValue) ? d.DatFinal.Value.ToString("HH:mm") : "",
                        agendar = d.BitAgendar,
                        recordar = d.BitRecordar,
                        estado = d.IntEstado,
                        actividad = d.StrActividad,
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


        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarPorArea(string area, int month, int year, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);
                Ctrl_Usuarios _users = new Ctrl_Usuarios(auth);
                Ctrl_Areas _areas = new Ctrl_Areas(auth);
                Ctrl_AgendaEstados _estados = new Ctrl_AgendaEstados(auth);
                Ctrl_Festivos _festivos = new Ctrl_Festivos(auth);

                List<TblFestivos> festivos = _festivos.Consultar();

                object holidays;

                holidays = festivos.Select(e => new
                {
                    e.DatFecha,
                    e.StrDescripcion,
                });

                var usuario = _users.ConsultarUsuarioArea(auth.App_Usuario, area);
                short muestra_usuarios = _users.Consultar(auth.App_Usuario).OtrosUsuarios;

                List<TblUsuarios> users;

                if (usuario == null)
                {
                    if (muestra_usuarios == 0)
                    {
                        users = new List<TblUsuarios>();
                    }
                    else
                    {
                        users = _users.ConsultarUsuariosArea(area);
                    }
                }
                else
                {
                    users = (muestra_usuarios == 1) ? _users.ConsultarUsuariosArea(area) : new List<TblUsuarios> { usuario };
                }

                object Data_Usuarios = users.Select(d => new
                {
                    Codigo = d.StrIdUsuario,
                    Descripcion = d.StrNombre,
                    Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(d.ColorUsuario).R, System.Drawing.Color.FromArgb(d.ColorUsuario).G, System.Drawing.Color.FromArgb(d.ColorUsuario).B, System.Drawing.Color.FromArgb(d.ColorUsuario).A) + ")",
                });

                List<TblCitas> datos = _ctrl.ConsultarPorArea(area, muestra_usuarios, month, year);
                TblAreas info_area = _areas.Consultar(area);
                List<TblAgendaEstados> estados = _estados.ConsultarArea(area);

                object Data_Area;

                Data_Area = new
                {
                    info_area.StrIdArea,
                    info_area.StrDescripcion,
                    info_area.DatHoraInicio,
                    info_area.DatHoraFinal,
                    info_area.IntDiasLaborales,
                    info_area.BitRecordarCitas,
                    info_area.IntRecordarCitasAntes,
                    info_area.BitMostrarFotosAgenda,
                    info_area.BitCargarFestivos,
                    info_area.FotoArea,
                };

                object Data_Estado;

                Data_Estado = estados.Select(e => new
                {
                    Area = e.StrIdArea,
                    Tipo = e.IntTipo,
                    Codigo = e.IntCodigo,
                    Nombre = e.StrNombre,
                    Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(e.StrValor).R, System.Drawing.Color.FromArgb(e.StrValor).G, System.Drawing.Color.FromArgb(e.StrValor).B, System.Drawing.Color.FromArgb(e.StrValor).A) + ")",
                });

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos_Usuarios = Data_Usuarios,
                    Datos_Area = Data_Area,
                    Datos_Estados = Data_Estado,
                    Festivos = holidays,
                    Datos = Convertir(datos),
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Citas _objeto = new Ctrl_Citas(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Citas _objeto = new Ctrl_Citas(auth);
                var resultado = _objeto.Obtener(loadOptions);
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
        /// <param name="result">Lista de TblCitas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblCitas> result)
        {

            object resultado = result.Select(res => new
            {
                res.IdCita,
                res.StrUsuario,
                res.StrTercero,
                res.StrVinculado,
                res.Oportunidad,
                res.StrActividad,
                res.StrParametro1,
                res.IntEvento,
                res.DatInicio,
                res.DatFinal,
                res.IntEstado,
                res.IntClasificacion,
                res.BitAgendar,
                res.BitTodoDia,
                res.BitRecordar,
                res.BitVolverRecordar,
                res.StrObservaciones,
                res.StrUsuarioCreo,
                res.DatFechaCreo,
                res.StrProducto,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblCitas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblCitas res)
        {

            object resultado = new
            {
                res.IdCita,
                res.StrUsuario,
                res.StrTercero,
                res.StrVinculado,
                res.Oportunidad,
                res.StrActividad,
                res.StrParametro1,
                res.IntEvento,
                res.DatInicio,
                res.DatFinal,
                res.IntEstado,
                res.IntClasificacion,
                res.BitAgendar,
                res.BitTodoDia,
                res.BitRecordar,
                res.BitVolverRecordar,
                res.StrObservaciones,
                res.StrUsuarioCreo,
                res.DatFechaCreo,
                res.StrProducto,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Agenda/Crear")]
        public HttpResponseMessage CrearAgenda(List<Agenda> datos_registros)
        {
            try
            {
                if (datos_registros == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (datos_registros.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                List<Agenda> lista_registros = ctrl_Citas.Agregar(datos_registros);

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
        [Route("Api/Agenda/Actualizar")]
        public HttpResponseMessage Actualizar(List<Agenda> agendas)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                if (agendas == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (agendas.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                var _agendas = ctrl_Citas.Actualizar(agendas);

                return Request.CreateResponse(HttpStatusCode.OK, _agendas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Agenda/Obtener")]
        public HttpResponseMessage Obtener(string codigo_area, string usuario, string codigo_tercero,
            string codigo_estado, string codigo_actividad, string codigo_oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de Área es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código de Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de Actividad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                List<TblCitas> datos = ctrl_Citas.ObtenerTodo(codigo_area, usuario, codigo_tercero, codigo_estado, codigo_actividad, codigo_oportunidad);

                Agenda appointment = new Agenda();
                List<HGIData.HGIServiciosWeb.Agenda> resultado = (from item in datos select appointment.Convertir(item)).ToList();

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
        [Route("Api/Agenda/ObtenerPorFechas")]
        public HttpResponseMessage ObtenerPorFechas(string codigo_area, string usuario, string codigo_tercero, string codigo_estado, string codigo_actividad,
            string codigo_oportunidad, DateTime fechaInicial, DateTime fechaFinal, int opcion_fecha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de Área es obligatorio.");

                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de Actividad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de Oportunidad es obligatorio.");

                if (fechaInicial > fechaFinal)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");

                if (fechaInicial == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");

                if (fechaFinal == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");

                List<TblCitas> agendas = null;
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);
                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);

                switch (opcion_fecha)
                {
                    case 1:
                        agendas = ctrl_Citas.ObtenerFechaProgramacion(codigo_area, usuario, codigo_tercero, codigo_estado, codigo_actividad,
                     codigo_oportunidad, fechaInicial, fechaFinal);
                        break;
                    case 2:
                        agendas = ctrl_Citas.ObtenerFechaCreacion(codigo_area, usuario, codigo_tercero, codigo_estado, codigo_actividad,
                     codigo_oportunidad, fechaInicial, fechaFinal);
                        break;
                }

                Agenda appointment = new Agenda();
                List<HGIData.HGIServiciosWeb.Agenda> resultado = (from item in agendas select appointment.Convertir(item)).ToList();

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
        [Route("Api/Agenda/ObtenerDetalladaPorFechas")]
        public HttpResponseMessage ObtenerDetalladaPorFechas(string codigo_area, string usuario, string codigo_tercero, string codigo_estado, string codigo_actividad,
            string codigo_oportunidad, DateTime fechaInicial, DateTime fechaFinal, int opcion_fecha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de Área es obligatorio.");

                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de Actividad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de Oportunidad es obligatorio.");

                if (fechaInicial > fechaFinal)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");

                if (fechaInicial == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");

                if (fechaFinal == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                List<TblCitas> agendas = null;
                List<AgendaDetallada> Resultado = new List<AgendaDetallada>();

                switch (opcion_fecha)
                {
                    case 1:
                        Resultado = ctrl_Citas.ObtenerDetalladaFechaProgramacion(codigo_area, usuario, codigo_tercero, codigo_estado, codigo_actividad,
                     codigo_oportunidad, fechaInicial, fechaFinal);
                        break;
                    case 2:
                        agendas = ctrl_Citas.ObtenerFechaCreacion(codigo_area, usuario, codigo_tercero, codigo_estado, codigo_actividad,
                     codigo_oportunidad, fechaInicial, fechaFinal);
                        break;
                }
                return Request.CreateResponse(HttpStatusCode.OK, Resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Agenda/ObtenerDetallada")]
        public HttpResponseMessage ObtenerDetallada(string codigo_area, string usuario, string codigo_tercero, string codigo_estado, string codigo_actividad, string codigo_oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de Área es obligatorio.");

                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código de Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de Estado es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    throw new Exception("El Código de Actividad es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                List<AgendaDetallada> agenda = ctrl_Citas.ObtenerDetallada(codigo_area, usuario, codigo_tercero, codigo_estado, codigo_actividad, codigo_oportunidad);
                return Request.CreateResponse(HttpStatusCode.OK, agenda);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Agenda/ObtenerDetalladaPorCodigo")]
        public HttpResponseMessage ObtenerDetalladaPorCodigo(string codigo_agenda)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_agenda))
                    throw new Exception("El Código de la Agenda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                List<AgendaDetallada> Resultado = ctrl_Citas.ConstultaDetallaPorCodigo(codigo_agenda);

                return Request.CreateResponse(HttpStatusCode.OK, Resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Agenda/ObtenerDetalladaIdSeguridad")]
        public HttpResponseMessage ObtenerDetalladaIdSeguridad(Guid id_seguridad)
        {
            try
            {
                if (id_seguridad == Guid.Empty || id_seguridad == null)
                    throw new Exception("El Id de Seguridad de la Agenda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                AgendaDetallada agenda_detallada = ctrl_Citas.ObtenerDetalladaIdSeguridad(id_seguridad);

                return Request.CreateResponse(HttpStatusCode.OK, agenda_detallada);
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
