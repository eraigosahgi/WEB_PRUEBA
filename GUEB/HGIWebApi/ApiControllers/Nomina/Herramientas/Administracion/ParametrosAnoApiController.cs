using HGICtrlNomina.Herramientas;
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

namespace HGIWebApi.ApiControllers.Nomina.Herramientas
{
    public class ParametrosAnoApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.ParametrosAñoNom;

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConParametrosAno; //Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.ParametrosAñoNom; // Permiso de Nómina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosParametrosAno;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.ParametrosAno; //Permiso administrativo
                    break;
            }
        }



        #endregion

        #region Consultar
        // GET: api/ParametrosAno
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ParametrosAno/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ParametrosAno _Anos = new Ctrl_ParametrosAno(auth);

                List<TblAnos> Anos = _Anos.Consultar();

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
                        Datos = Anos.Select(Ano => new
                        {
                            Ano.IntIdAno,

                            //Periodos Ano
                            Ano.IntPeriodosAdm,
                            Ano.IntPeriodosCon,
                            Ano.IntSalarioMinimo,
                            Ano.IntSubTransporte,
                            Ano.IntUvt,

                            //Tarifas seguridad social
                            Ano.IntValPension,
                            Ano.IntValSalud,
                            Ano.IntValCC,
                            Ano.IntValICBF,
                            Ano.IntValSena,
                            Ano.IntValEsap,
                            Ano.IntValMinE,

                            //Empleado
                            Ano.IntValPensionE,
                            Ano.IntValSaludE,
                            Ano.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Anos.Select(d => new
                    {
                        Codigo = d.IntIdAno.ToString(),


                    });

                }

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

        #region ConsultarPorCodigo
        // GET: api/ParametrosAnoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ParametrosAno/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_ano)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ParametrosAno _Anos = new Ctrl_ParametrosAno(auth);

                TblAnos Anos = _Anos.Consultar(codigo_ano);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Anos.IntIdAno,

                        //Periodos Ano
                        Anos.IntPeriodosAdm,
                        Anos.IntPeriodosCon,
                        Anos.IntSalarioMinimo,
                        Anos.IntSubTransporte,
                        Anos.IntUvt,

                        //Tarifas seguridad social
                        Anos.IntValPension,
                        Anos.IntValSalud,
                        Anos.IntValCC,
                        Anos.IntValICBF,
                        Anos.IntValSena,
                        Anos.IntValEsap,
                        Anos.IntValMinE,

                        //Empleado
                        Anos.IntValPensionE,
                        Anos.IntValSaludE,
                        Anos.IdSeguridad
                    }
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


        #region Consultar

        // GET: api/ParametrosAnoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ParametrosAno/ObtenerPrmAnyoApi")]
        public HttpResponseMessage ObtenerPrmAnyoApi(string url_plataforma, int anyo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Cl_Configuraciones _Anos = new Cl_Configuraciones();

                ObjParametrosAnyo Anos = _Anos.ObtenerPrmAnyoApi(url_plataforma, anyo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Anos.Anyo,
                        Anos.PeriodosAdmin,
                        Anos.PeriodosCont,
                        Anos.SalarioMinimo,
                        Anos.SubsidioTransporte,
                        Anos.Uvt,
                        Anos.ValPensionE,
                        Anos.ValSaludE,
                        Anos.ValSalud,
                        Anos.ValPension,
                        Anos.ValCC,
                        Anos.ValICBF,
                        Anos.ValSena,
                        Anos.ValEsap,
                        Anos.ValMinE,
 
                    }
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





            #endregion



        }
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/ParametrosAno/Insertar")]
        public HttpResponseMessage Insertar(TblAnos TblAnos)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ParametrosAno _Anos = new Ctrl_ParametrosAno(auth);

                //Guardamos registro
                TblAnos TblAno = _Anos.Insertar(TblAnos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblAnos.IntIdAno,

                        //Periodos Ano
                        TblAnos.IntPeriodosAdm,
                        TblAnos.IntPeriodosCon,
                        TblAnos.IntSalarioMinimo,
                        TblAnos.IntSubTransporte,
                        TblAnos.IntUvt,

                        //Tarifas seguridad social
                        TblAnos.IntValPension,
                        TblAnos.IntValSalud,
                        TblAnos.IntValCC,
                        TblAnos.IntValICBF,
                        TblAnos.IntValSena,
                        TblAnos.IntValEsap,
                        TblAnos.IntValMinE,

                        //Empleado
                        TblAnos.IntValPensionE,
                        TblAnos.IntValSaludE,
                        TblAnos.IdSeguridad
                    }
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
        [Route("api/ParametrosAno/Actualizar")]
        public HttpResponseMessage Actualizar(TblAnos TblAnos)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ParametrosAno _TblAnos = new Ctrl_ParametrosAno(auth);

                TblAnos TblAno = _TblAnos.Actualizar(TblAnos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblAnos.IntIdAno,

                        //Periodos Ano
                        TblAnos.IntPeriodosAdm,
                        TblAnos.IntPeriodosCon,
                        TblAnos.IntSalarioMinimo,
                        TblAnos.IntSubTransporte,
                        TblAnos.IntUvt,

                        //Tarifas seguridad social
                        TblAnos.IntValPension,
                        TblAnos.IntValSalud,
                        TblAnos.IntValCC,
                        TblAnos.IntValICBF,
                        TblAnos.IntValSena,
                        TblAnos.IntValEsap,
                        TblAnos.IntValMinE,

                        //Empleado
                        TblAnos.IntValPensionE,
                        TblAnos.IntValSaludE,
                        TblAnos.IdSeguridad
                    }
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
        [Route("api/ParametrosAno/Eliminar")]
        public HttpResponseMessage Eliminar(int codigo_ano)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ParametrosAno _TblAnos = new Ctrl_ParametrosAno(auth);

                TblAnos TblAnos = _TblAnos.Consultar(codigo_ano);

                TblAnos = _TblAnos.Eliminar(TblAnos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblAnos.IntIdAno,

                        //Periodos Ano
                        TblAnos.IntPeriodosAdm,
                        TblAnos.IntPeriodosCon,
                        TblAnos.IntSalarioMinimo,
                        TblAnos.IntSubTransporte,
                        TblAnos.IntUvt,

                        //Tarifas seguridad social
                        TblAnos.IntValPension,
                        TblAnos.IntValSalud,
                        TblAnos.IntValCC,
                        TblAnos.IntValICBF,
                        TblAnos.IntValSena,
                        TblAnos.IntValEsap,
                        TblAnos.IntValMinE,

                        //Empleado
                        TblAnos.IntValPensionE,
                        TblAnos.IntValSaludE,
                        TblAnos.IdSeguridad
                    }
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

    }


}