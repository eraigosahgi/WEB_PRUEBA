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
using HGICtrlCrm.Servicio;
using HGICtrlCrm;

namespace HGIWebApi.ApiControllers
{
	[Route("api/DetalleEventos/{action}")]
    public class DetalleEventosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.CrmCasos;

        #region Insertar
        [JwtAuthentication]
        [HttpPost]        
        public HttpResponseMessage Insertar(TblDetalleEventos Objeto, bool completo)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DetalleEventos _ctrl = new Ctrl_DetalleEventos(auth);

                Ctrl_Casos _ctrl_caso = new Ctrl_Casos(auth);

                if (!completo)
                {
                    var sin_atender = _ctrl_caso.ConsultarSinAtender(Objeto.IntEvento);

                    if (sin_atender)
                    {
                        throw new ApplicationException("Evento sin atender");
                    }
                }


                var sin_finalizar = _ctrl.ConsultarSinFinalizar(Objeto.IntEvento);

                if (sin_finalizar)
                {
                    throw new ApplicationException("Evento con actividades pendientes");
                }


                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);

                var empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                int consecutivoId = 0;

                // Obtener consecutivo
                consecutivoId = _ctrl.ConsultarUltimo();

                // Actualizar consecutivo
                Objeto.IntId = consecutivoId + 1;

                Objeto.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                Objeto.StrActividad = empresa.TblActividadDef;
                Objeto.DatFecha = DateTime.Now;
                Objeto.StrAtendio = auth.App_Usuario;

                if (completo)
                {
                    Objeto.DatFechaF = DateTime.Now;
                }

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarActividadPendiente(int codigo_evento , bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DetalleEventos _ctrl = new Ctrl_DetalleEventos(auth);

                var sin_finalizar = _ctrl.ConsultarSinFinalizar(codigo_evento);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, sin_finalizar);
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
