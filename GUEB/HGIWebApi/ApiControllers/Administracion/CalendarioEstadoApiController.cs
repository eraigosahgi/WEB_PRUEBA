using HGICtrlGeneral.Administracion;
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

namespace HGIWebApi.ApiControllers.Administracion
{
    public class CalendarioEstadoApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.AbrirPeriodo;
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsAbrirPeriodo;//Permiso WMS
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosAbrirPeriodo;//Permiso POS
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomAbrirPeriodo;//Permiso Nómina
                    break;
                case 24:
                    CodigoOpcion = CodigosPermisos.ConAbrirPeriodo;//Permiso Contable
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.AbrirPeriodo; //Permiso administrativo
                    break;
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioEstado/Consultar")]
        public HttpResponseMessage Consultar(short anyo, short periodo, short empresa)
        {
            try
            {

                ActualizarPermisoAplicacion();

                bool valida_permiso = true;
                ModeloAutenticacion auth = null;

                try
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                }
                catch (Exception)
                {
                    auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                }

                Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(auth);

                TblCalendarioEstado datos = _parametros.Consultar(anyo, periodo, empresa, auth.App_Codigo);

                if (datos == null)
                    datos = new TblCalendarioEstado();

                object resultado = null;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Activado,
                    Datos = new
                    {
                        datos.IntEmpresa,
                        datos.IntAno,
                        datos.IntPeriodo,
                        datos.IntAplicativo,
                        IntCerrado = (datos.IntCerrado == null) ? 0 : datos.IntCerrado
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


        [JwtAuthentication]
        [HttpPut]
        [Route("api/CalendarioEstado/CerrarCalendario")]
        public HttpResponseMessage CerrarCalendario(TblCalendarioEstado TblCalendarioEstado)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(auth);

                TblCalendarioEstado.IntAplicativo = (short)auth.App_Codigo;

                TblCalendarioEstado datos = _parametros.CerrarCalendario(TblCalendarioEstado);

                short aplicativo_local = 1;

                switch (TblCalendarioEstado.IntAplicativo)
                {
                    case 23:
                    case 27:
                    case 28:
                        aplicativo_local = 1;
                        break;
                    case 24:
                        aplicativo_local = 2;
                        break;
                    case 25:
                        aplicativo_local = 3;
                        break;
                    case 26:
                        aplicativo_local = 4;
                        break;
                    default:
                        break;
                }

                TblCalendarioEstado datos_local = new TblCalendarioEstado
                {
                    IntAno = TblCalendarioEstado.IntAno,
                    IntAplicativo = aplicativo_local,
                    IntCerrado = TblCalendarioEstado.IntCerrado,
                    IntEmpresa = TblCalendarioEstado.IntEmpresa,
                    IntPeriodo = TblCalendarioEstado.IntPeriodo,
                };

                _parametros.CerrarCalendario(datos_local);

                object resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Activado,
                    Datos = new
                    {
                        datos.IntEmpresa,
                        datos.IntAno,
                        datos.IntPeriodo,
                        datos.IntAplicativo,
                        IntCerrado = (datos.IntCerrado.HasValue) ? datos.IntCerrado : 1,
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


    }
}
