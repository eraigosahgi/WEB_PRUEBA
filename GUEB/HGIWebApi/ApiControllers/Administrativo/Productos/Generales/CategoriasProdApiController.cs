using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Productos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Productos.Generales
{
    public class CategoriasProdApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Categorias;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Categorias };

        #region Consultar

        // GET: api/CategoriasProdApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/CategoriasProd/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Categorias ctr_categorias = new Ctrl_Categorias(auth);
                List<TblCategoriasProd> categorias = ctr_categorias.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = categorias.Select(item => new
                        {
                            item.IdSeguridad,
                            item.IntEstado,
                            item.IntMenu,
                            item.StrDescripcion,
                            item.StrIdCategoria,
                            item.StrIdCategoriaPadre
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = categorias.Select(item => new
                    {
                        item.IdSeguridad,
                        item.IntEstado,
                        item.IntMenu,
                        item.StrDescripcion,
                        item.StrIdCategoria,
                        item.StrIdCategoriaPadre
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
        [Route("api/CategoriasProd/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Categorias ctr_categorias = new Ctrl_Categorias(auth);
                var resultado = ctr_categorias.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CategoriasProd/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Categorias ctr_categorias = new Ctrl_Categorias(auth);
                var resultado = ctr_categorias.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CategoriasProd/ConsultarEstado")]
        public HttpResponseMessage ConsultarEstado(bool estado, bool menu, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Categorias ctr_categorias = new Ctrl_Categorias(auth);
                List<TblCategoriasProd> categorias = ctr_categorias.Consultar(estado, menu);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = categorias.Select(item => new
                        {
                            item.IdSeguridad,
                            item.IntEstado,
                            item.IntMenu,
                            item.StrDescripcion,
                            item.StrIdCategoria,
                            item.StrIdCategoriaPadre
                        }).OrderBy(x => x.StrIdCategoria)
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = categorias.Select(item => new
                    {
                        item.IdSeguridad,
                        item.IntEstado,
                        item.IntMenu,
                        item.StrDescripcion,
                        item.StrIdCategoria,
                        item.StrIdCategoriaPadre
                    }).OrderBy(x => x.StrIdCategoria);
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

        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/CategoriasProd/Insertar")]
        public HttpResponseMessage Insertar(TblCategoriasProd TblCategoriasProd, bool valida_permiso = true)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Categorias _Cateroria = new Ctrl_Categorias(auth);

                TblCategoriasProd.StrIdCategoria = TblCategoriasProd.StrIdCategoria.Trim();

                //Guardamos registro
                TblCategoriasProd item = _Cateroria.Insertar(TblCategoriasProd);

                //Generamos respuesta de la petición

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
                        Datos = new
                        {

                            item.IdSeguridad,
                            item.IntEstado,
                            item.IntMenu,
                            item.StrDescripcion,
                            item.StrIdCategoria,
                            item.StrIdCategoriaPadre
                        }
                    };
                }
                else
                {

                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        item.IdSeguridad,
                        item.IntEstado,
                        item.IntMenu,
                        item.StrDescripcion,
                        item.StrIdCategoria,
                        item.StrIdCategoriaPadre
                    };
                }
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
        [Route("api/CategoriasProd/Actualizar")]
        public HttpResponseMessage Actualizar(TblCategoriasProd TblCategoriasProd, bool valida_permiso = true)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Categorias _Cateroria = new Ctrl_Categorias(auth);

                //Guardamos registro
                TblCategoriasProd item = _Cateroria.Actualizar(TblCategoriasProd);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
                        Datos = new
                        {

                            item.IdSeguridad,
                            item.IntEstado,
                            item.IntMenu,
                            item.StrDescripcion,
                            item.StrIdCategoria,
                            item.StrIdCategoriaPadre
                        }
                    };
                }
                else
                {

                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        item.IdSeguridad,
                        item.IntEstado,
                        item.IntMenu,
                        item.StrDescripcion,
                        item.StrIdCategoria,
                        item.StrIdCategoriaPadre
                    };
                }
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
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/CategoriasProd/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdCategoria, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Categorias _TblCategoriasProd = new Ctrl_Categorias(auth);

                TblCategoriasProd item = _TblCategoriasProd.Consultar(StrIdCategoria);

                item = _TblCategoriasProd.Eliminar(item);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
                        Datos = new
                        {

                            item.IdSeguridad,
                            item.IntEstado,
                            item.IntMenu,
                            item.StrDescripcion,
                            item.StrIdCategoria,
                            item.StrIdCategoriaPadre
                        }
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        item.IdSeguridad,
                        item.IntEstado,
                        item.IntMenu,
                        item.StrDescripcion,
                        item.StrIdCategoria,
                        item.StrIdCategoriaPadre
                    };
                }

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la categoría porque ya se encuentra asociada");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/CategoriasProd/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Categoría del Producto es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Categorias ctrl_Categorias = new Ctrl_Categorias(auth);
                List<TblCategoriasProd> datos = ctrl_Categorias.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Categoria> resultado = (from item in datos select HGIData.HGIServiciosWeb.Categoria.Convertir(item)).ToList();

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
        [Route("Api/Categorias/ObtenerPorEstadoMenu")]
        public HttpResponseMessage Obtener(string estado, string menu)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El Código del Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(menu))
                    throw new Exception("El Código del Menú es obligatorio.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Categorias ctrl_Categorias = new Ctrl_Categorias(auth);
                List<TblCategoriasProd> datos = ctrl_Categorias.ConsultarPorEstadoMenu(estado, menu);

                List<HGIData.HGIServiciosWeb.Categoria> resultado = (from item in datos select HGIData.HGIServiciosWeb.Categoria.Convertir(item)).ToList();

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
