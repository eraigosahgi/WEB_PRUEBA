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
	[Route("api/DetalleEventos/{action}")]
    public class DetalleEventosApiController : ApiController
    {

		//VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
		//En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.Casos;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]        
        public HttpResponseMessage Insertar(TblDetalleEventos Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DetalleEventos _ctrl = new Ctrl_DetalleEventos(auth);
                

                //Guardamos registro
                TblDetalleEventos tabla = _ctrl.Insertar(Objeto);
               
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
        public HttpResponseMessage Actualizar(TblDetalleEventos Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_DetalleEventos _ctrl = new Ctrl_DetalleEventos(auth);

                TblDetalleEventos tabla = _ctrl.Actualizar(Objeto);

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

                Ctrl_DetalleEventos _ctrl = new Ctrl_DetalleEventos(auth);

                TblDetalleEventos tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_DetalleEventos _ctrl = new Ctrl_DetalleEventos(auth);

                List<TblDetalleEventos> datos = _ctrl.Consultar();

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
                Ctrl_DetalleEventos _objeto = new Ctrl_DetalleEventos(auth);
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
                Ctrl_DetalleEventos _objeto = new Ctrl_DetalleEventos(auth);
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
        /// <param name="result">Lista de TblDetalleEventos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblDetalleEventos> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
res.IntEvento,
res.IntId,
res.IntTransaccion,
res.IntDocumento,
res.StrActividad,
res.IdCita,
res.DatFecha,
res.DatFechaF,
res.StrAtendio,
res.StrDetalle,
res.IntEstadoEvento,
res.IntNivel,
res.StrTipoEvento,
res.IdSeguridad,
res.StrUsuarioEmail,                
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblDetalleEventos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblDetalleEventos res)
        {

            object resultado = new
            {
                res.IntEmpresa,
res.IntEvento,
res.IntId,
res.IntTransaccion,
res.IntDocumento,
res.StrActividad,
res.IdCita,
res.DatFecha,
res.DatFechaF,
res.StrAtendio,
res.StrDetalle,
res.IntEstadoEvento,
res.IntNivel,
res.StrTipoEvento,
res.IdSeguridad,
res.StrUsuarioEmail,               
            };

            return resultado;
        }

        #endregion
		
		

    }

}
