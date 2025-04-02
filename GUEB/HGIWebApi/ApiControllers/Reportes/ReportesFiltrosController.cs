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
using Newtonsoft.Json.Linq;
using HGICtrlGeneral.Reportes;

namespace HGIWebApi.ApiControllers
{
    [Route("api/ReportesFiltros/{action}")]
    public class ReportesFiltrosController : ApiController
    {


        private string CodigoOpcion = CodigosPermisos.Happgi;


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 27:
                    CodigoOpcion = CodigosPermisos.Crm;             //Permiso CRM
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.Pos;     //Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Happgi;          //Permiso administrativo
                    break;
            }
        }


        /// <summary>
        /// Retorna el modelo de autenticacion para el manejo de los reportes
        /// </summary>
        /// <returns>ModeloAutenticacion</returns>
        public ModeloAutenticacion ObtenerModeloReportes()
        {

            string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
            string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
            string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
            string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
            string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

            ModeloAutenticacion auth;
            MotorBd motor = new MotorBd();
            auth = new ModeloAutenticacion(reporte_empresa_identificacion, reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, 1, 1, "1", motor);

            return auth;

        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblReportesFiltros Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);


                //Guardamos registro
                TblReportesFiltros tabla = _ctrl.Insertar(Objeto);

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

        //Centralizado
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage InsertarNew(FormDataCollection form, string reporte, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                var values = form.Get("values");

                var newRegistro = new TblReportesFiltros();

                newRegistro.IdSeguridad = Guid.NewGuid();

                newRegistro.StrIdReporte = reporte;
                JsonConvert.PopulateObject(values, newRegistro);
               
                _ctrl.Add(newRegistro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PRIMARY KEY"))
                    {
                        //Aqui debemos colocar el objeto con el que se va a responder
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Reporte ya se encuentra asociado a este aplicativo, grupo y subgrupo");
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                    }
                }
                else
                {
                    //Aqui debemos colocar el objeto con el que se va a responder
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);

                }
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblReportesFiltros Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                TblReportesFiltros tabla = _ctrl.Actualizar(Objeto);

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

        //Local pero solo funciona desde el centralizado Centralizado con NIT 8890
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form, string reporte, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                var IdSeguridad = form.Get("key");

                var values = form.Get("values");

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                // Consultar archivo por medio del ID de seguridad
                TblReportesFiltros data = _ctrl.Consultar(Guid.Parse(IdSeguridad));

                if (data == null)
                {
                    throw new ApplicationException("No se encontro registro");
                }

                JsonConvert.PopulateObject(values, data);

                _ctrl.Actualizar(data);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {

                if (e.Message != null)
                {
                    if (e.Message.Contains("PRIMARY KEY"))
                    {
                        //Aqui debemos colocar el objeto con el que se va a responder
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Reporte ya se encuentra asociado a este aplicativo, grupo y subgrupo");
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                    }
                }
                else
                {
                    //Aqui debemos colocar el objeto con el que se va a responder
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);

                }
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(Guid codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                TblReportesFiltros tabla = _ctrl.Consultar(codigo_ctrl);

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
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        //Centralizado
        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage EliminarNew(FormDataCollection form, string reporte)
        {
            // Obtener ID de seguridad anexo
            var IdSeguridad = form.Get("key");

            // Validar datos vacíos
            if (string.IsNullOrEmpty(IdSeguridad))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el registro");
            }

            try
            {
                // Validar permisos
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                // Instanciar objeto
                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                // Consultar archivo por medio del ID de seguridad
                TblReportesFiltros data = _ctrl.Consultar(Guid.Parse(IdSeguridad));

                // Invocar método para eliminar en BD
                _ctrl.Eliminar(data);

                return Request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        #region Consultar

        [JwtAuthentication]
        [HttpGet]
        [Route("api/metadata/tablas")]
        public HttpResponseMessage ObtenerTablas(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);
                var resultado = _ctrl.ObtenerTablasEF6(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/metadata/campos")]
        public HttpResponseMessage ObtenerCampos(DataSourceLoadOptions loadOptions,string tabla)
        {
            try
            {
                //string tabla = "TblTerceros";
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);
                var resultado = _ctrl.ObtenerCamposDeTabla(tabla, loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [JwtAuthentication]
        [HttpGet]
        [Route("api/metadata/campos")]
        public HttpResponseMessage ObtenerCampos(DataSourceLoadOptions loadOptions)
        {
            try
            {
               
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);
                var resultado = _ctrl.ObtenerCamposDeTabla2( loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        
        public HttpResponseMessage ObtenerParametros(string Reporte)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Reportes _ctrlr = new Ctrl_Reportes(auth);

                var report = _ctrlr.Consultar(Reporte);

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);
              
                var resultado = _ctrl.ObtenerParametros(report.StrReporte,auth);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarXIdSeguridad(Guid IdSeguridad)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                List<TblReportesFiltros> datos = _ctrl.ConsultarXIdSeguridad(IdSeguridad);

                object resultado;

                resultado = new
                {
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
        /// Metodo para consultar desde el reporte cuando el usuario consulta el reporte
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public HttpResponseMessage ConsultarFiltros(string reporte)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_ReportesFiltros _ctrl = new Ctrl_ReportesFiltros(auth);

                List<TblReportesFiltros> datos = _ctrl.Consultar(reporte);

                if (datos.Count > 0)
                {
                    var json = JsonConvert.SerializeObject(datos, new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    });

                    return Request.CreateResponse(HttpStatusCode.OK, json);
                }


                //if (datos.Count > 0)
                //{
                //    var json = JsonConvert.SerializeObject(datos);

                //    return Request.CreateResponse(HttpStatusCode.OK, json);
                //}

                var resultado = new
                {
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

        //Centralizado
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerNew(DataSourceLoadOptions loadOptions, string reporte, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();
                Ctrl_ReportesFiltros _objeto = new Ctrl_ReportesFiltros(auth);
                var resultado = _objeto.Obtener(loadOptions, reporte);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //Centralizado
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerNew(DataSourceLoadOptions loadOptions, string reporte, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();
                Ctrl_ReportesFiltros _objeto = new Ctrl_ReportesFiltros(auth);
                var resultado = _objeto.Obtener(loadOptions, reporte);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ReportesFiltros _objeto = new Ctrl_ReportesFiltros(auth);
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
                Ctrl_ReportesFiltros _objeto = new Ctrl_ReportesFiltros(auth);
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
        /// <param name="result">Lista de TblReportesFiltros</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblReportesFiltros> result)
        {

            object resultado = result.Select(res => new
            {
                res.IdSeguridad,
                res.StrIdReporte,
                res.StrCampoFiltro,
                res.StrTipoFiltro,
                res.StrFiltroTabla,
                res.StrFiltroCampoValor,
                res.StrFiltroCampoDescripcion,
                lista = res.TblReportesFiltrosLista.Select(p => new
                {
                    p.IdSeguridad,
                    p.StrCampoFiltro,
                    p.StrDescripcion,
                    p.StrIdReporte,
                    p.StrValor
                })
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblReportesFiltros</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblReportesFiltros res)
        {

            object resultado = new
            {
                res.IdSeguridad,
                res.StrIdReporte,
                res.StrCampoFiltro,
                res.StrTipoFiltro,
                res.StrFiltroTabla,
                res.StrFiltroCampoValor,
                res.StrFiltroCampoDescripcion,
            };

            return resultado;
        }

        #endregion



    }

}
