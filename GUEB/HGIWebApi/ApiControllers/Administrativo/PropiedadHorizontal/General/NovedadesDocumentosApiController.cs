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
	[Route("api/NovedadesDocumentos/{action}")]
    public class NovedadesDocumentosApiController : ApiController
    {

		//VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
		//En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.NovedadesPH;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]        
        public HttpResponseMessage Insertar(TblNovedadesDocumentos Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_NovedadesDocumentos _ctrl = new Ctrl_NovedadesDocumentos(auth);

                Objeto.StrVinculado = "0";

                //Guardamos registro
                TblNovedadesDocumentos tabla = _ctrl.Insertar(Objeto);
               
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
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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
        public HttpResponseMessage Actualizar(TblNovedadesDocumentos Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_NovedadesDocumentos _ctrl = new Ctrl_NovedadesDocumentos(auth);

                TblNovedadesDocumentos tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_NovedadesDocumentos _ctrl = new Ctrl_NovedadesDocumentos(auth);

                TblNovedadesDocumentos tabla = _ctrl.Consultar(codigo_ctrl);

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
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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

                Ctrl_NovedadesDocumentos _ctrl = new Ctrl_NovedadesDocumentos(auth);

                List<TblNovedadesDocumentos> datos = _ctrl.Consultar();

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
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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
                Ctrl_NovedadesDocumentos _objeto = new Ctrl_NovedadesDocumentos(auth);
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
                Ctrl_NovedadesDocumentos _objeto = new Ctrl_NovedadesDocumentos(auth);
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
        public HttpResponseMessage ConsultaNovedadesDocumentos(int origen)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_NovedadesDocumentos _ctrl = new Ctrl_NovedadesDocumentos(auth);

                List<TblNovedadesDocumentos> datos = _ctrl.ConsultaNovedadesDocumentos(origen);

                object resultado;
                //Resultado de validación con permisos
                resultado = new
                {

                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(datos)
                };
            

            //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
        }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblNovedadesDocumentos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblNovedadesDocumentos> result)
        {

            object resultado = result.Select(res => new
            {
                res.Tipo,
res.IntEmpresa,
res.StrTercero,
res.StrVinculado,
res.StrDoc,
res.StrProducto,
res.StrLote,
res.StrSerie,
res.StrSerie1,
res.StrDocumentoRef,
res.IntCantidad,
res.IntFactor,
res.IntCantidadAgrupada,
res.IntValorUnitario,
res.IntBase,
res.IntEdad,
res.DatFecha,
res.DatFechaI,
res.DatFechaf,
res.StrVendedor,
res.StrDescripcion,
res.IntOrigen,
res.StrMoneda,
res.IntDescuento,
res.StrObservaciones,
res.IdSeguridad,
res.StrVendedorExterno,
res.IntSubTotal,
res.IntIva,                
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblNovedadesDocumentos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblNovedadesDocumentos res)
        {

            object resultado = new
            {
                res.Tipo,
res.IntEmpresa,
res.StrTercero,
res.StrVinculado,
res.StrDoc,
res.StrProducto,
res.StrLote,
res.StrSerie,
res.StrSerie1,
res.StrDocumentoRef,
res.IntCantidad,
res.IntFactor,
res.IntCantidadAgrupada,
res.IntValorUnitario,
res.IntBase,
res.IntEdad,
res.DatFecha,
res.DatFechaI,
res.DatFechaf,
res.StrVendedor,
res.StrDescripcion,
res.IntOrigen,
res.StrMoneda,
res.IntDescuento,
res.StrObservaciones,
res.IdSeguridad,
res.StrVendedorExterno,
res.IntSubTotal,
res.IntIva,               
            };

            return resultado;
        }

        #endregion
		
		

    }

}
