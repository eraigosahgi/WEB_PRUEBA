using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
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

namespace HGIWebApi.ApiControllers.General.Terceros
{
    public class Parametro2TercerosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Parametro2Tercero;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Parametros };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmParametro2Tercero;//Permiso CRM
                    break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsParametro2Tercero;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.Parametro2Tercero; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Parametro2Terceros/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Parametro2Terceros _ciudad = new Ctrl_Parametro2Terceros(auth);

                List<TblTerParametro2> datos = _ciudad.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(d => new
                        {
                            d.IdSeguridad,
                            d.StrIdParametro,
                            d.StrDescripcion,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.StrIdParametro,
                        Descripcion = d.StrDescripcion,
                    });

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
        [Route("api/Parametro2Terceros/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Parametro2Terceros _objeto = new Ctrl_Parametro2Terceros(auth);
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
        [Route("api/Parametro2Terceros/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Parametro2Terceros _objeto = new Ctrl_Parametro2Terceros(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Insertar

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Parametro2Terceros/Insertar")]
        public HttpResponseMessage Insertar(TblTerParametro2 TblTerParametro2)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Parametro2Terceros _objeto = new Ctrl_Parametro2Terceros(auth);

                TblTerParametro2.StrIdParametro = TblTerParametro2.StrIdParametro.Trim();

                //Guardamos registro
                TblTerParametro2 datos = _objeto.Insertar(TblTerParametro2);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdParametro,
                        datos.StrDescripcion,
                    }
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

        #endregion

        #region Actualizar

        [JwtAuthentication]
        [HttpPut]
        [Route("api/Parametro2Terceros/Actualizar")]
        public HttpResponseMessage Actualizar(TblTerParametro2 TblTerParametro2, string codigo, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Parametro2Terceros _objeto = new Ctrl_Parametro2Terceros(auth);

                TblTerParametro2 datos = _objeto.Actualizar(TblTerParametro2, codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdParametro,
                        datos.StrDescripcion,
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

        [JwtAuthentication]
        [HttpPut]
        [Route("api/Parametro2Terceros/ActualizarNew")]
        public HttpResponseMessage ActualizarNew(TblTerParametro2 Objeto, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Parametro2Terceros _ctrl = new Ctrl_Parametro2Terceros(auth);

                TblTerParametro2 datos = _ctrl.ActualizarNew(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdParametro,
                        datos.StrDescripcion,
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

        #region Eliminar

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Parametro2Terceros/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Parametro2Terceros _objeto = new Ctrl_Parametro2Terceros(auth);

                TblTerParametro2 datos = _objeto.Consultar(codigo);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdParametro,
                        datos.StrDescripcion,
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

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ParametrosTercero/ObtenerParametros2")]
        public HttpResponseMessage ObtenerParametros2(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El código es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Parametro2Terceros ctrl_Parametro2Terceros = new Ctrl_Parametro2Terceros(auth);
                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(auth);
                List<TblTerParametro2> terceros_parametro2;

                TblEmpresas empresa = ctrl_Empresas.Consultar(Convert.ToInt16(auth.App_Parametros.UsuarioCodigoEmpresa));

                string titulo = "";

                if (empresa != null)
                    titulo = empresa.StrTerceroParametro2;              

                if (codigo.Equals("*"))
                {
                    terceros_parametro2 = ctrl_Parametro2Terceros.Consultar();
                }
                else
                {
                    terceros_parametro2 = ctrl_Parametro2Terceros.Obtener(codigo);
                }

                TerceroParametro2 new_tercero_parametro2 = new TerceroParametro2();
                List<TerceroParametro2> lista_prm2 = (from tercero_parametro2 in terceros_parametro2 select new_tercero_parametro2.Convertir(tercero_parametro2, titulo)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_prm2);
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
