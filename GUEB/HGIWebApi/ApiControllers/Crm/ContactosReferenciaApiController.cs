using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlCrm.Servicio;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using Newtonsoft.Json;
using System.Linq;

namespace HGIWebApi.ApiControllers
{
    [Route("api/ContactosReferencia/{action}")]
    public class ContactosReferenciaApiController : ApiController
    {
        // Código permiso
        private string CodigoOpcion = CodigosPermisos.CrmCasos;

        #region Actualizar Permisos
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTerceros;//Permiso POS
                    break;

                case 25:
                    CodigoOpcion = CodigosPermisos.NomEmpresas;//Permiso Nómina
                    break;

                case 24:
                    CodigoOpcion = CodigosPermisos.ConTerceros;//Permiso Contable
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmTerceros;//Permiso CRM
                    break;
                case 23:
                    CodigoOpcion = CodigosPermisos.Terceros; //Permiso administrativo
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.CrmCasos; //Permiso CRM
                    break;
            }
        }
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro1, string param_filtro2)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                var values = form.Get("values");

                var newRegistro = new TblContactosReferencia();

                newRegistro.StrTercero = param_filtro1;

                newRegistro.StrContacto = param_filtro2;

                JsonConvert.PopulateObject(values, newRegistro);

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

        #region Actualiziar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro: " + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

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
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(FormDataCollection form)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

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
        /// <summary>
        /// Consulta lista de referencias del tercero por medio del número de identificación de forma paginada.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias del tercero.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarLista(DataSourceLoadOptions loadOptions, int skip, int take, string codigo_tercero, string codigo_referencia, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                // Consultar registros
                var resultado = _ctrl.ObtenerLista(loadOptions, codigo_tercero, codigo_referencia);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de referencias del tercero por medio del número de identificación sin paginar.
        /// </summary>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias del tercero.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarLista(DataSourceLoadOptions loadOptions, string codigo_tercero, string codigo_referencia, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                // Consultar registros
                var resultado = _ctrl.ObtenerLista(loadOptions, codigo_tercero, codigo_referencia);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Consulta lista de referencias del tercero por medio del número de identificación sin paginar.
        /// </summary>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias del tercero.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarContactos(string codigo_tercero, string codigo_referencia, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                //Ctrl_ProcesosAdmin ctrl_admin = new Ctrl_ProcesosAdmin(auth);
                //var resultado = ctrl_admin.GetDirectoresProyecto(codigo_tercero, codigo_referencia, 0).ToString();
                //var lista = Cl_Coleccion.ConvertirLista(resultado, '-');

                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);
                var result = _ctrl.GetDirectoresProyecto(codigo_tercero, codigo_referencia);

                List<string> resultado_final = new List<string>();

                foreach (var item in result)
                {
                    string contacto = string.Empty;

                    try
                    {
                        contacto = string.Format("{0} {1}", item.TblContactos.StrNombres, item.TblContactos.StrApellidos);
                    }
                    catch (Exception)
                    {
                        if (item.TblContactos != null)
                        {
                            contacto = string.Format("{0}", item.TblContactos.StrNombres);
                        }

                        if (item.TblContactos != null)
                        {
                            contacto += string.Format(" {0}", item.TblContactos.StrApellidos);
                        }

                    }

                    resultado_final.Add(contacto);
                }


                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado_final);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                List<TblContactosReferencia> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ContactosReferencia _objeto = new Ctrl_ContactosReferencia(auth);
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
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ContactosReferencia _objeto = new Ctrl_ContactosReferencia(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        #endregion

        #region Convertir
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblUsuariosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblContactosReferencia> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrTercero,
                res.StrContacto,
                res.StrReferencia,
                res.DatFecha1,
                res.DatFecha2,
                res.IntChequeo1,
                res.IntChequeo2,
                res.IntValor1,
                res.IntValor2,
                res.StrObservaciones,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblUsuariosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblContactosReferencia res)
        {

            object resultado = new
            {
                res.StrTercero,
                res.StrContacto,
                res.StrReferencia,
                res.DatFecha1,
                res.DatFecha2,
                res.IntChequeo1,
                res.IntChequeo2,
                res.IntValor1,
                res.IntValor2,
                res.StrObservaciones,
                res.IdSeguridad,
            };

            return resultado;
        }
        #endregion
    }
}
