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
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Administracion;

namespace HGIWebApi.ApiControllers
{
	[Route("api/LocalesApertura/{action}")]
    public class LocalesAperturaApiController : ApiController
    {

		//VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
		//En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.HorariosPH;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]        
        public HttpResponseMessage Insertar(TblLocalesApertura Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_LocalesApertura _ctrl = new Ctrl_LocalesApertura(auth);

                bool FechaExist = _ctrl.Consultar(Objeto.Fecha);

                if (FechaExist)
                {
                    throw new ApplicationException("Esta Fecha ya existe");
                }

                //Guardamos registro
                TblLocalesApertura tabla = _ctrl.Insertar(Objeto);
               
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

        #region Validar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ValidarPeriodo(DateTime FechaN)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
                var datos_calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
                if (FechaN < datos_calendario.DatFechaInicial || FechaN > datos_calendario.DatFechaFinal)
                {
                    throw new ApplicationException("Fecha no pertenece al Periodo");
                }

                Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(auth);
                TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Codigo);
                if (calendarioestado != null)
                {
                    if (calendarioestado.IntCerrado == 1)
                        throw new ApplicationException("El periodo se encuentra cerrado");
                }

                Ctrl_LocalesApertura _ctrl = new Ctrl_LocalesApertura(auth);
                bool FechaExist = _ctrl.Consultar(FechaN);

                if (FechaExist)
                {
                    throw new ApplicationException("Esta Fecha ya existe");
                    //return Request.CreateResponse(HttpStatusCode.Conflict, "fecha_existe");
                }

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, "OK");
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
        public HttpResponseMessage Actualizar(TblLocalesApertura Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_LocalesApertura _ctrl = new Ctrl_LocalesApertura(auth);

                var key = Objeto.IdSeguridad;
                TblLocalesApertura registro = _ctrl.Consultar(key);

                bool FechaExist = _ctrl.Consultar(Objeto.Fecha);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro");
                }

                if (FechaExist && registro.Fecha != Objeto.Fecha)
                {
                    throw new ApplicationException("Esta Fecha ya existe");
                }

                Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
                var datos_calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
                if (Objeto.Fecha < datos_calendario.DatFechaInicial || Objeto.Fecha > datos_calendario.DatFechaFinal)
                {
                    throw new ApplicationException("Fecha no pertenece al Periodo");
                }

                Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(auth);
                TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Codigo);
                if (calendarioestado != null)
                {
                    if (calendarioestado.IntCerrado == 1)
                        throw new ApplicationException("El periodo se encuentra cerrado");
                }

                //Eliminamos
                _ctrl.Eliminar(registro);

                //Insertamos el nuevo objeto
                TblLocalesApertura tabla = _ctrl.Insertar(Objeto);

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

                Ctrl_LocalesApertura _ctrl = new Ctrl_LocalesApertura(auth);

                TblLocalesApertura tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_LocalesApertura _ctrl = new Ctrl_LocalesApertura(auth);

                List<TblLocalesApertura> datos = _ctrl.Consultar();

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
                Ctrl_LocalesApertura _objeto = new Ctrl_LocalesApertura(auth);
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
                Ctrl_LocalesApertura _objeto = new Ctrl_LocalesApertura(auth);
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
        public HttpResponseMessage ConsultaLocalHorarios(string local)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_LocalesApertura _ctrl = new Ctrl_LocalesApertura(auth);

                List<TblLocalesApertura> datos = _ctrl.ConsultaLocalHorarios(local);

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
        /// <param name="result">Lista de TblLocalesApertura</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblLocalesApertura> result)
        {

            object resultado = result.Select(res => new
            {
                res.Local,
                res.Fecha,
                res.NoAbrio,
                res.NoCApertura,
                res.NoCCierre,
                res.HoraAp,
                res.Funcionario,
                res.Observaciones,
                res.IdSeguridad,                
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblLocalesApertura</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblLocalesApertura res)
        {

            object resultado = new
            {
                res.Local,
                res.Fecha,
                res.NoAbrio,
                res.NoCApertura,
                res.NoCCierre,
                res.HoraAp,
                res.Funcionario,
                res.Observaciones,
                res.IdSeguridad,               
            };

            return resultado;
        }

        #endregion
		
		

    }

}
