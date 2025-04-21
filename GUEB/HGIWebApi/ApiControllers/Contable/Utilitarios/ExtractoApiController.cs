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
using System.IO;
using System.Globalization;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Extracto/{action}")]
    public class ExtractoApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Extractos;
        private string CodigoOpcion2 = CodigosPermisos.Conciliacion;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 24:
                    CodigoOpcion = CodigosPermisos.ConExtractos;//Permiso Contable
                    CodigoOpcion2 = CodigosPermisos.ConConciliacion;//Permiso Contable
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Extractos; //Permiso administrativo
                    CodigoOpcion = CodigosPermisos.Conciliacion; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblExtracto Objeto)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);


                //Guardamos registro
                TblExtracto tabla = _ctrl.Insertar(Objeto);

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

        public class ObjImportar
        {
            public string banco { get; set; }
            public string origen { get; set; }
            public string ruta { get; set; }
            public int decimales { get; set; }
        }

        public class ObjConciliar
        {
            public string banco { get; set; }
            public string orden { get; set; }
            public bool diferencias { get; set; }
            public bool recalcula { get; set; }
            public int origen { get; set; }

        }

        #endregion

        #region Importar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Importar(ObjImportar Objeto)
        {
            string banco = Objeto.banco;
            string origen = Objeto.origen;
            string ruta = Objeto.ruta;
            int decimales = Objeto.decimales;

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                List<TblExtracto> datos = _ctrl.ConsultarPorBanco(banco);

                foreach (var item in datos)
                {
                    _ctrl.Eliminar(item);
                }

                switch (origen)
                {
                    case "Bancolombia":
                        _ctrl.ImpBancolombia(banco, ruta, decimales, auth);
                        break;
                    case "BancolombiaLeg":
                        _ctrl.ImpBancolombiaLeg(banco, ruta, decimales, auth);
                        break;
                    case "BancolombiaMov":
                        _ctrl.ImpBancolombiaMov(banco, ruta, decimales, auth);
                        break;
                    case "Bogota":
                        _ctrl.ImpBogotaPlano(banco, ruta, decimales, auth);
                        break;
                    case "Caja Social":
                        _ctrl.ImpCajaSocial(banco, ruta, decimales, auth);
                        break;
                    case "Popular":
                        _ctrl.ImpPopular(banco, ruta, decimales, auth);
                        break;
                    case "Bbva":
                        _ctrl.ImpBbva(banco, ruta, decimales, auth);
                        break;
                    case "Davivienda":
                        _ctrl.ImpDavivienda(banco, ruta, decimales, auth);
                        break;
                    case "Occidente":
                        _ctrl.ImpOccidente(banco, ruta, decimales, auth);
                        break;
                    default:
                        break;
                }

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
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

        //Metodos para la conciliacion bancaria
        #region Conciliar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Conciliar(ObjConciliar Objeto)
        {
            string banco = Objeto.banco;
            string orden = Objeto.orden;
            bool diferencias = Objeto.diferencias;
            bool recalcula = Objeto.recalcula;
            int origen = Objeto.origen;

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion2, true, Crud.Insertar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                if (recalcula)
                {
                    _ctrl.CalcularDiferenciasExtracto(banco, origen);
                }

                var datos = _ctrl.SqlConciliacion(banco, orden, diferencias);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    datos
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
        public HttpResponseMessage Actualizar(TblExtracto Objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                TblExtracto tabla = _ctrl.Actualizar(Objeto);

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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                TblExtracto tabla = _ctrl.Consultar(codigo_ctrl);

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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                List<TblExtracto> datos = _ctrl.Consultar();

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
        public HttpResponseMessage Consultar(string banco, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Extracto _ctrl = new Ctrl_Extracto(auth);

                List<TblExtracto> datos = _ctrl.ConsultarPorBanco(banco);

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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Extracto _objeto = new Ctrl_Extracto(auth);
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Extracto _objeto = new Ctrl_Extracto(auth);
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
        /// <param name="result">Lista de TblExtracto</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblExtracto> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
                res.IntAno,
                res.IntPeriodo,
                res.StrBanco,
                res.IntId,
                res.StrDocumento,
                res.StrConcepto,
                res.IntValor,
                res.IntConciliado,
                res.DatFecha,
                res.StrDetalle,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblExtracto</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblExtracto res)
        {

            object resultado = new
            {
                res.IntEmpresa,
                res.IntAno,
                res.IntPeriodo,
                res.StrBanco,
                res.IntId,
                res.StrDocumento,
                res.StrConcepto,
                res.IntValor,
                res.IntConciliado,
                res.DatFecha,
                res.StrDetalle,
                res.IdSeguridad,
            };

            return resultado;
        }
        #endregion

    }

}
