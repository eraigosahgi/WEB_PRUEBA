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
using HGICtrlCrm;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Oportunidades/{action}")]
    public class OportunidadesApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmOportunidades;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Oportunidades };


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblOportunidades Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Oportunidades _ctrl = new Ctrl_Oportunidades(auth);

                Objeto.IdOportunidad = Objeto.IdOportunidad.Trim();
                Objeto.Empresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                //Guardamos registro
                TblOportunidades tabla = _ctrl.Insertar(Objeto);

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
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Ya existe un registro con código '" + Objeto.IdOportunidad + "'.");
                    }
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblOportunidades Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Oportunidades _ctrl = new Ctrl_Oportunidades(auth);

                TblOportunidades tabla = _ctrl.Actualizar(Objeto);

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

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Oportunidades _ctrl = new Ctrl_Oportunidades(auth);

                TblOportunidades tabla = _ctrl.Consultar(codigo_ctrl);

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
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la oportunidad porque ya se encuentra asociada");
                    }
                }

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

                Ctrl_Oportunidades _ctrl = new Ctrl_Oportunidades(auth);

                List<TblOportunidades> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarPorUsuario(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Oportunidades _ctrl = new Ctrl_Oportunidades(auth);

                List<TblOportunidades> datos = _ctrl.ConsultarPorUsuario(auth.App_Usuario);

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Oportunidades _objeto = new Ctrl_Oportunidades(auth);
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Oportunidades _objeto = new Ctrl_Oportunidades(auth);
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
        public HttpResponseMessage ConsultarGrid(DataSourceLoadOptions loadOptions, int skip, int take, bool otros_usuarios, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Oportunidades _objeto = new Ctrl_Oportunidades(auth);
                var resultado = _objeto.ObtenerGrid(loadOptions, otros_usuarios);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarGrid(DataSourceLoadOptions loadOptions, bool otros_usuarios, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Oportunidades _objeto = new Ctrl_Oportunidades(auth);
                var resultado = _objeto.ObtenerGrid(loadOptions, otros_usuarios);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Metodos para obtener permisos del usuario autenticado
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerPermisos()
        {
            try
            {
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
        #endregion

        #region Convertir
        //Convertir
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblOportunidades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblOportunidades> result)
        {

            object resultado = result.Select(res => new
            {
                res.IdOportunidad,
                res.Empresa,
                res.Nombre,
                res.Direccion,
                res.Telefono,
                res.StrCelular,
                res.Email,
                res.Contacto,
                res.Cargo,
                res.Emailcontacto,
                res.StrTercero,
                res.Usuario,
                res.Interes,
                res.Fecha,
                res.CierreEst,
                res.PrActual,
                res.Satisfaccion,
                res.Fuente,
                res.Vendedor,
                res.Parametro1,
                res.Parametro2,
                res.PrCompetidor,
                res.Presupuesto,
                res.Estado,
                res.FechaCierre,
                res.Resultado,
                res.Causa,
                res.Observaciones,
                res.Contacto2,
                res.TelContacto2,
                res.StrCrmParametro1,
                res.StrCrmParametro2,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblOportunidades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblOportunidades res)
        {

            object resultado = new
            {
                res.IdOportunidad,
                res.Empresa,
                res.Nombre,
                res.Direccion,
                res.Telefono,
                res.StrCelular,
                res.Email,
                res.Contacto,
                res.Cargo,
                res.Emailcontacto,
                res.StrTercero,
                res.Usuario,
                res.Interes,
                res.Fecha,
                res.CierreEst,
                res.PrActual,
                res.Satisfaccion,
                res.Fuente,
                res.Vendedor,
                res.Parametro1,
                res.Parametro2,
                res.PrCompetidor,
                res.Presupuesto,
                res.Estado,
                res.FechaCierre,
                res.Resultado,
                res.Causa,
                res.Observaciones,
                res.Contacto2,
                res.TelContacto2,
                res.StrCrmParametro1,
                res.StrCrmParametro2,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Oportunidades/Crear")]
        public HttpResponseMessage Crear(List<Oportunidades> datos_registros)
        {
            try
            {
                if (datos_registros == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (datos_registros.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<Oportunidades> lista_registros = ctrl_Oportunidades.Agregar(datos_registros);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Oportunidades/CrearDetalle")]
        public HttpResponseMessage CrearDetalle(List<Agenda> cita_agenda)
        {
            try
            {
                if (cita_agenda == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                if (cita_agenda.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth); 
                List<Agenda> citas_agenda = ctrl_Citas.Agregar(cita_agenda);

                return Request.CreateResponse(HttpStatusCode.OK, citas_agenda);                
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Oportunidades/EditarInfoBase")]
        public HttpResponseMessage EditarInfoBase(Oportunidades datos_actualizacion)
        {
            try
            {
                if (datos_actualizacion == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                Oportunidades oportunidad = ctrl_Oportunidades.Actualizar(datos_actualizacion);

                return Request.CreateResponse(HttpStatusCode.OK, oportunidad);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

       /* [JwtAuthentication]
        [HttpPut]
        [Route("Api/Oportunidades/Actualizar")]
        public HttpResponseMessage Actualizar(List<Oportunidades> oportunidades)
        {
            try
            {
                if (oportunidades == null)
                    throw new ArgumentException(string.Format("No se encontraron datos."));
                if (oportunidades.Count() == 0)
                    throw new ArgumentException(string.Format("No se encontraron datos."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                // actualizar las citas
                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<Oportunidades> _oportunidades = ctrl_Oportunidades.Actualizar(oportunidades);

                return Request.CreateResponse(HttpStatusCode.OK, _oportunidades);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }*/

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Oportunidades/ActualizarDetalle")]
        public HttpResponseMessage ActualizarDetalle(List<Agenda> cita_agenda)
        {
            try
            {
                if (cita_agenda == null)
                    throw new ArgumentException(string.Format("No se encontraron datos."));
                if (cita_agenda.Count() == 0)
                    throw new ArgumentException(string.Format("No se encontraron datos."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);
                
                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(auth);
                List<Agenda> citas_agenda = ctrl_Citas.Actualizar(cita_agenda);

                return Request.CreateResponse(HttpStatusCode.OK, citas_agenda);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Oportunidades/Obtener")]
        public HttpResponseMessage Obtener(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(nombre_oportunidad))
                    throw new Exception("El Nombre de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(email_oportunidad))
                    throw new Exception("El Email de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(telefono_oportunidad))
                    throw new Exception("El Teléfono de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_fuente))
                    throw new Exception("El Código Fuente es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_resultado))
                    throw new Exception("El Código de la Forma de Pago es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro1))
                    throw new Exception("El Parametro1 es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro2))
                    throw new Exception("El Parametro2 es obligatorio.");
                if (string.IsNullOrWhiteSpace(actividad_comercial))
                    throw new Exception("La Actividad Comercial es obligatoria.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<TblOportunidades> datos = ctrl_Oportunidades.ConsultarLista(codigo_oportunidad, nombre_oportunidad, email_oportunidad, telefono_oportunidad, codigo_estado, usuario, codigo_vendedor, codigo_fuente, codigo_resultado,
                    parametro1, parametro2, actividad_comercial);

                Oportunidades opportunity = new Oportunidades();
                List<HGIData.HGIServiciosWeb.Oportunidades> resultado = (from item in datos select opportunity.Convertir(item)).ToList();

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
        [Route("Api/Oportunidades/ObtenerPorFechas")]
        public HttpResponseMessage ObtenerPorFechas(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial,
            DateTime fecha_inicial, DateTime fecha_final, int opcion_fecha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(nombre_oportunidad))
                    throw new Exception("El Nombre de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(email_oportunidad))
                    throw new Exception("El Email de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(telefono_oportunidad))
                    throw new Exception("El Teléfono de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_fuente))
                    throw new Exception("El Código Fuente es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_resultado))
                    throw new Exception("El Código de la Forma de Pago es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro1))
                    throw new Exception("El Parametro1 es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro2))
                    throw new Exception("El Parametro2 es obligatorio.");
                if (string.IsNullOrWhiteSpace(actividad_comercial))
                    throw new Exception("La Actividad Comercial es obligatoria.");
                if (fecha_inicial > fecha_final)
                    throw new Exception("La fecha inicial debe ser menor que la fecha final.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);

                List<TblOportunidades> datos = null;

                switch (opcion_fecha)
                {
                    case 1:
                        datos = ctrl_Oportunidades.ConsultarFechaCreacion(codigo_oportunidad, nombre_oportunidad, email_oportunidad, telefono_oportunidad, codigo_estado, usuario, codigo_vendedor, codigo_fuente, codigo_resultado,
                    parametro1, parametro2, actividad_comercial, fecha_inicial, fecha_final);
                        break;
                    case 2:
                        datos = ctrl_Oportunidades.ConsultarCierreEstimado(codigo_oportunidad, nombre_oportunidad, email_oportunidad, telefono_oportunidad, codigo_estado, usuario, codigo_vendedor, codigo_fuente, codigo_resultado,
                    parametro1, parametro2, actividad_comercial, fecha_inicial, fecha_final);
                        break;
                    case 3:
                        datos = ctrl_Oportunidades.ConsultarCierre(codigo_oportunidad, nombre_oportunidad, email_oportunidad, telefono_oportunidad, codigo_estado, usuario, codigo_vendedor, codigo_fuente, codigo_resultado,
                     parametro1, parametro2, actividad_comercial, fecha_inicial, fecha_final);
                        break;
                }

                Oportunidades opportunity = new Oportunidades();
                List<HGIData.HGIServiciosWeb.Oportunidades> resultado = (from item in datos select opportunity.Convertir(item)).ToList();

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
        [Route("Api/Oportunidades/ObtenerDetallada")]
        public HttpResponseMessage ObtenerDetallada(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial)
        {
            try
            {
                List<OportunidadesDetallada> oportunidad = new List<OportunidadesDetallada>();

                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(nombre_oportunidad))
                    throw new Exception("El Nombre de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(email_oportunidad))
                    throw new Exception("El Email de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(telefono_oportunidad))
                    throw new Exception("El Teléfono de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_fuente))
                    throw new Exception("El Código Fuente es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_resultado))
                    throw new Exception("El Código de la Forma de Pago es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro1))
                    throw new Exception("El Parametro1 es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro2))
                    throw new Exception("El Parametro2 es obligatorio.");
                if (string.IsNullOrWhiteSpace(actividad_comercial))
                    throw new Exception("La Actividad Comercial es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<OportunidadesDetallada> datos = ctrl_Oportunidades.ConsultaDetallada(codigo_oportunidad, nombre_oportunidad, email_oportunidad, telefono_oportunidad, codigo_estado, usuario, codigo_vendedor, codigo_fuente, codigo_resultado,
                    parametro1, parametro2, actividad_comercial);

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
        [Route("Api/Oportunidades/ObtenerPorcodigo")]
        public HttpResponseMessage ObtenerPorcodigo(string codigo_oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<TblOportunidades> datos = ctrl_Oportunidades.ConsultarPorcodigo(codigo_oportunidad);

                Oportunidades opportunity = new Oportunidades();

                List<HGIData.HGIServiciosWeb.Oportunidades> resultado = (from item in datos select opportunity.Convertir(item)).ToList();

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
        [Route("Api/Oportunidades/ObtenerFiltro")]
        public HttpResponseMessage ObtenerFiltro(string filtro_busqueda)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtro_busqueda))
                    throw new Exception("El Código de filtro_busqueda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<TblOportunidades> datos = ctrl_Oportunidades.ConsultarFiltro(filtro_busqueda);

                Oportunidades opportunity = new Oportunidades();
                List<HGIData.HGIServiciosWeb.Oportunidades> resultado = (from item in datos select opportunity.Convertir(item)).ToList();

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
        [Route("Api/Oportunidades/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(nombre_oportunidad))
                    throw new Exception("El Nombre de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(email_oportunidad))
                    throw new Exception("El Email de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(telefono_oportunidad))
                    throw new Exception("El Teléfono de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_fuente))
                    throw new Exception("El Código Fuente es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_resultado))
                    throw new Exception("El Código de la Forma de Pago es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro1))
                    throw new Exception("El Parametro1 es obligatorio.");
                if (string.IsNullOrWhiteSpace(parametro2))
                    throw new Exception("El Parametro2 es obligatorio.");
                if (string.IsNullOrWhiteSpace(actividad_comercial))
                    throw new Exception("La Actividad Comercial es obligatoria.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<OportunidadesLista> datos = ctrl_Oportunidades.ConsultarListaOportunidades(codigo_oportunidad, nombre_oportunidad, email_oportunidad, telefono_oportunidad, codigo_estado, usuario, codigo_vendedor, codigo_fuente, codigo_resultado, parametro1, parametro2, actividad_comercial);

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
        [Route("Api/Oportunidades/ObtenerDetalladaIdSeguridad")]
        public HttpResponseMessage ObtenerDetalladaIdSeguridad(Guid id_seguridad, bool cargar_agenda)
        {
            try
            {
                if (id_seguridad == Guid.Empty || id_seguridad == null)
                    throw new Exception("El Id de Seguridad de la oportunidad es obligatoria.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                List<OportunidadesDetallada> datos = ctrl_Oportunidades.ConsultaDetalladaIdSeguridad(id_seguridad, cargar_agenda);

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
