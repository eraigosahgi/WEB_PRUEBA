using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Productos;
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
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class ProdParametro1ApiController : ApiController
    {
        //Se debe ubicar el permiso real
        private string CodigoOpcion = CodigosPermisos.ProdParametro1;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Parametro1Productos };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosProdParametro1;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.ProdParametro1; //Permiso administrativo
                    break;
            }
        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/ProdParametro1/Insertar")]
        public HttpResponseMessage Insertar(TblProdParametro1 TblProdParametro1)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProdParametro1 _prodparametro1 = new Ctrl_ProdParametro1(auth);

                TblProdParametro1.StrIdPParametro1 = TblProdParametro1.StrIdPParametro1.Trim();

                //Guardamos registro
                TblProdParametro1 prodparametro1 = _prodparametro1.Insertar(TblProdParametro1);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        prodparametro1.IdSeguridad,
                        prodparametro1.StrIdPParametro1,
                        prodparametro1.StrDescripcion,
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
        [Route("api/ProdParametro1/Actualizar")]
        public HttpResponseMessage Actualizar(TblProdParametro1 TblProdParametro1)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ProdParametro1 _prodparametro1 = new Ctrl_ProdParametro1(auth);

                TblProdParametro1 prodparametro1 = _prodparametro1.Actualizar(TblProdParametro1);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        prodparametro1.IdSeguridad,
                        prodparametro1.StrIdPParametro1,
                        prodparametro1.StrDescripcion,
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
        [Route("api/ProdParametro1/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ProdParametro1 _prodparametro1 = new Ctrl_ProdParametro1(auth);

                TblProdParametro1 prodparametro1 = _prodparametro1.Consultar(codigo_producto);

                prodparametro1 = _prodparametro1.Eliminar(prodparametro1);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        prodparametro1.IdSeguridad,
                        prodparametro1.StrIdPParametro1,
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

        #region Consultar
        // GET: api/ProdParametro1Api
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ProdParametro1/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProdParametro1 _prodparametro1 = new Ctrl_ProdParametro1(auth);

                List<TblProdParametro1> ProdParametro1 = _prodparametro1.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = ProdParametro1.Select(prodparametro1 => new
                        {
                            prodparametro1.IdSeguridad,
                            prodparametro1.StrIdPParametro1,
                            prodparametro1.StrDescripcion,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = ProdParametro1.Select(d => new
                    {
                        Codigo = d.StrIdPParametro1,
                        Descripcion = d.StrDescripcion
                    }).OrderBy(x => x.Descripcion);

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


        // GET: api/ProdParametro1Api
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ProdParametro1/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProdParametro1 _prodparametro1 = new Ctrl_ProdParametro1(auth);

                TblProdParametro1 prodparametro1 = _prodparametro1.Consultar(codigo_producto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        prodparametro1.IdSeguridad,
                        prodparametro1.StrIdPParametro1,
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

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/ProdParametro1/ConsultarPorProductos")]
        public HttpResponseMessage ConsultarPorProductos(string lista_productos)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                Ctrl_ProdParametro1 ctrl_prm1 = new Ctrl_ProdParametro1(auth);
                List<TblProdParametro1> datos = ctrl_prm1.ConsultarPorProductos(lista_productos);

                var resultado = datos.Select(d => new
                {
                    d.IdSeguridad,
                    Codigo = d.StrIdPParametro1,
                    Descripcion = d.StrDescripcion
                }).OrderBy(x => x.Descripcion);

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
        [Route("api/ProdParametro1/ObtenerLista")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProdParametro1 _objeto = new Ctrl_ProdParametro1(auth);
                var resultado = _objeto.Obtener(loadOptions, todos);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/ProdParametro1/ObtenerLista")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProdParametro1 _objeto = new Ctrl_ProdParametro1(auth);
                var resultado = _objeto.Obtener(loadOptions, todos);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Servicio web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Productos/ObtenerParametro1")]
        public HttpResponseMessage ObtenerParametro1(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ProdParametro1 ctrl_ProdParametro1 = new Ctrl_ProdParametro1(auth);
                List<TblProdParametro1> datos = ctrl_ProdParametro1.ObtenerTodo(codigo);

                Parametro1Producto parametro1_producto = new Parametro1Producto();
                List<HGIData.HGIServiciosWeb.Parametro1Producto> resultado = (from item in datos select parametro1_producto.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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