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


namespace HGIWebApi.ApiControllers
{
    [Route("api/ReferenciasTercero/{action}")]
    public class ReferenciasTerceroApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmContratos;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 27:
                    CodigoOpcion = CodigosPermisos.CrmContratos;//Permiso CRM
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Referencias; //Permiso administrativo
                    break;
            }
        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblReferenciasTercero Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ReferenciasTercero _ctrl = new Ctrl_ReferenciasTercero(auth);


                //Guardamos registro
                TblReferenciasTercero tabla = _ctrl.Insertar(Objeto);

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
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblReferenciasTercero Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ReferenciasTercero _ctrl = new Ctrl_ReferenciasTercero(auth);

                TblReferenciasTercero tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage Eliminar(Guid codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ReferenciasTercero _ctrl = new Ctrl_ReferenciasTercero(auth);

                TblReferenciasTercero tabla = _ctrl.Consultar(codigo_ctrl);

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
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ReferenciasTercero _ctrl = new Ctrl_ReferenciasTercero(auth);

                List<TblReferenciasTercero> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarPorTercero(string tercero, bool vigentes, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ReferenciasTercero _ctrl = new Ctrl_ReferenciasTercero(auth);

                List<TblReferenciasTercero> datos = _ctrl.ConsultarPorTercero(tercero, vigentes);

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
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ReferenciasTercero _objeto = new Ctrl_ReferenciasTercero(auth);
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
                Ctrl_ReferenciasTercero _objeto = new Ctrl_ReferenciasTercero(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de referencias paginados según NIT
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerListaHGI(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ReferenciasTercero _objeto = new Ctrl_ReferenciasTercero(auth);

                // Consultar referencias
                var resultado = _objeto.ObtenerHGI(loadOptions, auth.Empresa_Identificacion);

                // Devolver resultado
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de referencias según NIT sin paginar.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias</returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerListaHGI(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                // Actualizar permiso
                ActualizarPermisoAplicacion();

                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ReferenciasTercero _objeto = new Ctrl_ReferenciasTercero(auth);

                // Consultar referencias
                var resultado = _objeto.ObtenerHGI(loadOptions, auth.Empresa_Identificacion);

                // Devolver resultado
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
        /// <param name="result">Lista de TblReferenciasTercero</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblReferenciasTercero> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
                res.StrReferencia,
                res.StrTercero,
                res.DatFechaI,
                res.StrCodLic,
                res.StrProducto,
                res.DatFechaF,
                res.IntDocumento,
                res.StrComentario,
                res.StrEspecificaciones,
                res.IntCantidad,
                res.IntMes,
                res.IntPorcentaje,
                res.IntRenovacion,
                res.IdSeguridad,
                res.StrVendedor,
                res.IntVinculado,
                res.IntValorContrato,
                res.StrVendedorExterno,
                res.IntListaPrecio
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblReferenciasTercero</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblReferenciasTercero res)
        {

            object resultado = new
            {
                res.IntEmpresa,
                res.StrReferencia,
                res.StrTercero,
                res.DatFechaI,
                res.StrCodLic,
                res.StrProducto,
                res.DatFechaF,
                res.IntDocumento,
                res.StrComentario,
                res.StrEspecificaciones,
                res.IntCantidad,
                res.IntMes,
                res.IntPorcentaje,
                res.IntRenovacion,
                res.IdSeguridad,
                res.StrVendedor,
                res.IntVinculado,
                res.IntValorContrato,
                res.StrVendedorExterno,
                res.IntListaPrecio

            };

            return resultado;
        }

        #endregion



    }

}
