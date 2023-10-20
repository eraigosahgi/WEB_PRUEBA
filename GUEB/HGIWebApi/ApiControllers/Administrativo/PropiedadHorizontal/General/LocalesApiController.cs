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
	[Route("api/Locales/{action}")]
    public class LocalesApiController : ApiController
    {

		//VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
		//En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.Productos;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]        
        public HttpResponseMessage Insertar(TblLocales Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Locales _ctrl = new Ctrl_Locales(auth);
                

                //Guardamos registro
                TblLocales tabla = _ctrl.Insertar(Objeto);
               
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
        public HttpResponseMessage Actualizar(TblLocales Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Locales _ctrl = new Ctrl_Locales(auth);

                TblLocales tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Locales _ctrl = new Ctrl_Locales(auth);

                TblLocales tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_Locales _ctrl = new Ctrl_Locales(auth);

                List<TblLocales> datos = _ctrl.Consultar();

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
                Ctrl_Locales _objeto = new Ctrl_Locales(auth);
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
                Ctrl_Locales _objeto = new Ctrl_Locales(auth);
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
        /// <param name="result">Lista de TblLocales</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblLocales> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdLocal,
res.StrDescripcion,
res.IntTipoLocal,
res.IntArea1,
res.IntArea2,
res.Matricula,
res.StrPropietario,
res.StrArrendatario,
res.StrAdministrador,
res.StrRepresentante,
res.StrDelegado,
res.StrUbicacion,
res.StrCaracteristicas,
res.IntVotos,
res.IntCoef1,
res.IntCoef2,
res.IntCoef3,
res.IntCoef4,
res.IntCoef5,
res.BloqueaIntereses,
res.BloqueaDF,
res.DiasSem1,
res.DiasFest1,
res.Dias1,
res.Incentivo1,
res.DiasSem2,
res.DiasFest2,
res.Dias2,
res.Incentivo2,
res.DiasSem3,
res.DiasFest3,
res.Dias3,
res.Incentivo3,
res.IntEstadoAsamblea,
res.IntFactor1,
res.IdSeguridad,                
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblLocales</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblLocales res)
        {

            object resultado = new
            {
                res.StrIdLocal,
res.StrDescripcion,
res.IntTipoLocal,
res.IntArea1,
res.IntArea2,
res.Matricula,
res.StrPropietario,
res.StrArrendatario,
res.StrAdministrador,
res.StrRepresentante,
res.StrDelegado,
res.StrUbicacion,
res.StrCaracteristicas,
res.IntVotos,
res.IntCoef1,
res.IntCoef2,
res.IntCoef3,
res.IntCoef4,
res.IntCoef5,
res.BloqueaIntereses,
res.BloqueaDF,
res.DiasSem1,
res.DiasFest1,
res.Dias1,
res.Incentivo1,
res.DiasSem2,
res.DiasFest2,
res.Dias2,
res.Incentivo2,
res.DiasSem3,
res.DiasFest3,
res.Dias3,
res.Incentivo3,
res.IntEstadoAsamblea,
res.IntFactor1,
res.IdSeguridad,               
            };

            return resultado;
        }

        #endregion
		
		

    }

}
