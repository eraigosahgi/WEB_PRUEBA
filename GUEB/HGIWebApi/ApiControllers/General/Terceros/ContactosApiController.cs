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
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers.General.Terceros
{
    [Route("api/Contactos/{action}")]
    public class ContactosApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Terceros;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Terceros };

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
                default:
                    CodigoOpcion = CodigosPermisos.Terceros; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Contactos _ctrl = new Ctrl_Contactos(auth);

                var values = form.Get("values");

                var newRegistro = new TblContactos();

                newRegistro.StrTercero = param_filtro;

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

        #region Actualziar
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

                Ctrl_Contactos _ctrl = new Ctrl_Contactos(auth);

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

                Ctrl_Contactos _ctrl = new Ctrl_Contactos(auth);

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
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Contactos _ctrl = new Ctrl_Contactos(auth);

                List<TblContactos> datos = _ctrl.Consultar();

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
                Ctrl_Contactos _objeto = new Ctrl_Contactos(auth);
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
                Ctrl_Contactos _objeto = new Ctrl_Contactos(auth);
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
        private static object Convertir(List<TblContactos> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdContacto,
                res.StrTercero,
                res.StrApellidos,
                res.StrNombres,
                res.DatFechaNac,
                res.StrCargo,
                res.StrProfesion,
                res.StrParentesco,
                res.StrMail,
                res.StrTelefono,
                res.StrExtension,
                res.StrCelular,
                res.DatFechaAct,
                res.IntPerfil,
                res.StrDireccion,
                res.StrCiudad,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblUsuariosCaja</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblContactos res)
        {

            object resultado = new
            {
                res.StrIdContacto,
                res.StrTercero,
                res.StrApellidos,
                res.StrNombres,
                res.DatFechaNac,
                res.StrCargo,
                res.StrProfesion,
                res.StrParentesco,
                res.StrMail,
                res.StrTelefono,
                res.StrExtension,
                res.StrCelular,
                res.DatFechaAct,
                res.IntPerfil,
                res.StrDireccion,
                res.StrCiudad,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios Web 
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ContactosTercero/Obtener")]
        public HttpResponseMessage Obtener(string numero_identificacion)
        {
            try
            {
                if (string.IsNullOrEmpty(numero_identificacion))
                    throw new Exception("Número de Identificación es obligatorio");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Contactos ctrl_Contactos = new Ctrl_Contactos(auth);
                TerceroContacto tercero_contacto = new TerceroContacto();

                List<TerceroContacto> lista_contactos = (from contacto in ctrl_Contactos.ConsultarLista(numero_identificacion) select tercero_contacto.Convertir(contacto)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_contactos);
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