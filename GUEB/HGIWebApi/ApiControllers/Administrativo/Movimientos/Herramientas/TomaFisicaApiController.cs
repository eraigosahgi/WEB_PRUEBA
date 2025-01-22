using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlGeneral.Administrativo;
using HGICtrlGeneral.Interfaz;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos.Herramientas
{
    public class TomaFisicaApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.TomaFisica;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosTomaFisica;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.TomaFisica; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/TomaFisica
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TomaFisica/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_TomaFisica _TomaFisica = new Ctrl_TomaFisica(auth);

                List<TblFisico> TomaFisica = _TomaFisica.Consultar();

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
                        Datos = TomaFisica.Select(d => new
                        {

                            d.IntEmpresa,
                            d.IntAno,
                            d.IntPeriodo,
                            d.IntBodega,
                            d.IntCantidad,
                            d.StrProducto,
                            d.IntFisico,
                            d.StrObservaciones,
                            d.IntImprimir,
                            d.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = TomaFisica.Select(d => new
                    {
                        Producto = d.StrProducto.ToString(),
                        Fisico = d.IntFisico.ToString(),
                        Observaciones = d.StrObservaciones.ToString(),
                        Imprimir = d.IntImprimir.ToString(),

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

        #region ConsultarBodega
        // GET: api/TomaFisicaApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TomaFisica/ConsultarBodega")]
        public HttpResponseMessage ConsultarBodega(string codigo_bodega)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_TomaFisica _TomaFisica = new Ctrl_TomaFisica(auth);

                List<TblFisico> datos = _TomaFisica.ConsultarBodega(codigo_bodega, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

                object resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = datos.Select(d => new
                    {

                        d.IntEmpresa,
                        d.IntAno,
                        d.IntPeriodo,
                        d.IntBodega,
                        d.IntCantidad,
                        d.StrProducto,
                        d.IntFisico,
                        d.StrObservaciones,
                        d.IntImprimir,
                        d.IdSeguridad

                    })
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
        #endregion


        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/TomaFisica/Insertar")]
        public HttpResponseMessage Insertar(TblFisico TblFisico)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_TomaFisica _TomaFisica = new Ctrl_TomaFisica(auth);

                //Guardamos registro
                TblFisico TblFisicos = _TomaFisica.Insertar(TblFisico);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblFisico.IntEmpresa,
                        TblFisico.IntAno,
                        TblFisico.IntPeriodo,
                        TblFisico.IntBodega,
                        TblFisico.IntCantidad,
                        TblFisico.StrProducto,
                        TblFisico.IntFisico,
                        TblFisico.StrObservaciones,
                        TblFisico.IntImprimir,
                        TblFisico.IdSeguridad
                    }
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Ya existe un registro para este producto.");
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
        [Route("api/TomaFisica/Actualizar")]
        public HttpResponseMessage Actualizar(TblFisico TblFisico)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_TomaFisica _TblFisico = new Ctrl_TomaFisica(auth);

                TblFisico = _TblFisico.Actualizar(TblFisico);


                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        TblFisico.IntEmpresa,
                        TblFisico.IntAno,
                        TblFisico.IntPeriodo,
                        TblFisico.IntBodega,
                        TblFisico.IntCantidad,
                        TblFisico.StrProducto,
                        TblFisico.IntFisico,
                        TblFisico.StrObservaciones,
                        TblFisico.IntImprimir,
                        TblFisico.IdSeguridad
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                if (e.Message != null)
                {
                    if (e.Message.Contains("The property 'StrProducto' is part of the object's key information and cannot be modified."))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No es posible modificar el código del producto.");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

        #region Eliminacion_Individual
        /// <summary>
        /// Método para eliminar registro de toma física por ID de seguridad
        /// </summary>
        /// <param name="IdSeguridad">ID de seguridad del registro a eliminar.</param>
        /// <returns>Objeto con los datos del registro eliminado.</returns>
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/TomaFisica/Eliminacion_Individual")]
        public HttpResponseMessage Eliminacion_Individual(Guid IdSeguridad)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_TomaFisica _TblFisico = new Ctrl_TomaFisica(auth);

                TblFisico TblFisico = _TblFisico.Eliminacion_Individual(IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblFisico.IntEmpresa,
                        TblFisico.IntAno,
                        TblFisico.IntPeriodo,
                        TblFisico.IntBodega,
                        TblFisico.IntCantidad,
                        TblFisico.StrProducto,
                        TblFisico.IntFisico,
                        TblFisico.StrObservaciones,
                        TblFisico.IntImprimir,
                        TblFisico.IdSeguridad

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
        [Route("api/TomaFisica/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_bodega, short anyo, short periodo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_TomaFisica _TomaFisica = new Ctrl_TomaFisica(auth);


                List<TblFisico> datos = _TomaFisica.ConsultarBodega(codigo_bodega, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);


                foreach (var item in datos)
                {
                    _TomaFisica.Eliminar(item);
                }

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Importar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/TomaFisica/Importar")]
        public HttpResponseMessage Importar(ObjImportar obj_importar)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);

                string Mensaje = string.Empty;


                Ctrl_Archivos _archivos = new Ctrl_Archivos(auth);


                var archivos = _archivos.Ruta_Descarga_ArchivoTomaFisica(obj_importar.tabla, obj_importar.ruta_archivo, Guid.NewGuid());

                proceso_admin.ImportarProcesoExcel(obj_importar.tabla, obj_importar.transaccion, obj_importar.documento, obj_importar.bodega, archivos, ref Mensaje);


                if (Mensaje == "")
                {

                    Mensaje = "Importación de archivo Excel exitosa.";

                }

                return Request.CreateResponse(HttpStatusCode.OK, Mensaje);


            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }





        #endregion

        public class ObjImportar
        {

            public string tabla { get; set; }

            public string transaccion { get; set; }

            public long documento { get; set; }

            public string bodega { get; set; }

            public string ruta_archivo { get; set; }


        }

        #region Diferencia Fisico
        [JwtAuthentication]
        [HttpPut]
        [Route("api/TomaFisica/DiferenciasFisico")]
        public HttpResponseMessage DiferenciasFisico(byte PDiferencias, bool PSoloFisico1)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_TomaFisica _TblFisico = new Ctrl_TomaFisica(auth);

                _TblFisico.CalcularDiferenciasFisico(PDiferencias, PSoloFisico1);

                return Request.CreateResponse(HttpStatusCode.OK, "ok"); ;
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion




    }

}

