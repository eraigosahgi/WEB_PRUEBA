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
    public class TiposApiController : ApiController
    {
        //Se debe ubicar el permiso real
        private string CodigoOpcion = CodigosPermisos.Tipos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Tipos };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosTipos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Tipos; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Tipos/Insertar")]
        public HttpResponseMessage Insertar(TblTipos TblTipos)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProductosTipos _ProductosTipo = new Ctrl_ProductosTipos(auth);

                TblTipos.StrIdTipo = TblTipos.StrIdTipo.Trim();

                //Guardamos registro
                TblTipos TblTipo = _ProductosTipo.Insertar(TblTipos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblTipos.IdSeguridad,
                        TblTipos.StrIdTipo,
                        TblTipos.StrDescripcion,
                        TblTipos.StrConcepto,
                        TblTipos.StrConceptoAux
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
        [Route("api/Tipos/Actualizar")]
        public HttpResponseMessage Actualizar(TblTipos TblTipos)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ProductosTipos _TblTipos = new Ctrl_ProductosTipos(auth);

                TblTipos TblTipo = _TblTipos.Actualizar(TblTipos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblTipos.IdSeguridad,
                        TblTipos.StrIdTipo,
                        TblTipos.StrDescripcion,
                        TblTipos.StrConcepto,
                        TblTipos.StrConceptoAux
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
        [Route("api/Tipos/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_tipo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ProductosTipos _TblTipos = new Ctrl_ProductosTipos(auth);

                TblTipos TblTipos = _TblTipos.Consultar(codigo_tipo);

                TblTipos = _TblTipos.Eliminar(TblTipos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblTipos.IdSeguridad,
                        TblTipos.StrIdTipo,
                        TblTipos.StrDescripcion,
                        TblTipos.StrConcepto,
                        TblTipos.StrConceptoAux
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
        // GET: api/Tipos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Tipos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosTipos _productoTipo = new Ctrl_ProductosTipos(auth);

                List<TblTipos> ProductoTipo = _productoTipo.Consultar();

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
                        Datos = ProductoTipo.Select(productoTipo => new
                        {
                            productoTipo.IdSeguridad,
                            productoTipo.StrIdTipo,
                            productoTipo.StrDescripcion,
                            productoTipo.StrConcepto,
                            productoTipo.StrConceptoAux
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = ProductoTipo.Select(d => new
                    {
                        Codigo = d.StrIdTipo,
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


        // GET: api/LineaApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Tipos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_tipo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosTipos _productoTipo = new Ctrl_ProductosTipos(auth);

                TblTipos ProductoTipo = _productoTipo.Consultar(codigo_tipo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        ProductoTipo.IdSeguridad,
                        ProductoTipo.StrIdTipo,
                        ProductoTipo.StrDescripcion,
                        ProductoTipo.StrConcepto,
                        ProductoTipo.StrConceptoAux,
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
        }

		/// <summary>
		/// Metodos para obtener listas
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Tipos/ObtenerLista")]
		public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ProductosTipos _productoTipo = new Ctrl_ProductosTipos(auth);

				var resultado = _productoTipo.Obtener(loadOptions);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Tipos/ObtenerLista")]
		public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_ProductosTipos _productoTipo = new Ctrl_ProductosTipos(auth);

				var resultado = _productoTipo.Obtener(loadOptions);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

        /// <summary>
		/// Metodos para obtener listas
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
        [HttpGet]
        [Route("api/Tipos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosTipos _productoTipo = new Ctrl_ProductosTipos(auth);

                var resultado = _productoTipo.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Tipos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosTipos _productoTipo = new Ctrl_ProductosTipos(auth);

                var resultado = _productoTipo.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/TiposProductos/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ProductosTipos ctrl_ProductosTipos = new Ctrl_ProductosTipos(auth);

                List<TblTipos> tipos = null;

                if (codigo.Equals("*"))
                {
                    tipos = ctrl_ProductosTipos.Consultar();
                }
                else
                {
                    tipos = ctrl_ProductosTipos.ConsultarLista(codigo);
                }

                Tipo new_tipo = new Tipo();
                List<Tipo> lista_clases = (from tipo in tipos select new_tipo.Convertir(tipo)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_clases);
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