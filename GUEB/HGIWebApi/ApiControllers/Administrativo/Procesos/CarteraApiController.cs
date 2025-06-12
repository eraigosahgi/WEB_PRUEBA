using HGICtrlAdministrativo.Cartera;
using HGICtrlGeneral.Administrativo;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Procesos
{

    public class CarteraApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Cartera;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Cartera };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosCartera;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Cartera; //Permiso administrativo
                    break;
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Cartera/ProcesarCartera")]
        public HttpResponseMessage ProcesarCartera()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                //Proceso Cartera
                try
                {
                    Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);
                    proceso_admin.ProcesarCartera();
                }
                catch (Exception ex)
                {
                    List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

                    MensajeResultado mensaje_resultado = new MensajeResultado();
                    string datos = string.Empty;

                    string[] resultado = ex.Message.Split('|');

                    foreach (var item in resultado)
                    {
                        if (!item.Equals("Inconsistencia: "))
                        {
                            mensaje_resultado = new MensajeResultado();
                            mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
                            lista_inconsistencias.Add(mensaje_resultado);
                        }
                    }
                    var mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
                    return Request.CreateResponse(HttpStatusCode.OK, mensaje);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "Proceso Realizado con Exito");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        public class MensajeResultado
        {
            public string Mensaje { get; set; }

        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/Obtener")]
        public HttpResponseMessage Obtener(string anyo, string periodo, string codigo_tercero, string codigo_local, string tipo_cartera, string grupo, string codigo_clase)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_clase))
                    codigo_clase = "*";

                if (string.IsNullOrWhiteSpace(anyo))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_cartera))
                    throw new Exception("El Tipo de Cartera es obligatorio.");
                if (string.IsNullOrWhiteSpace(grupo))
                    throw new Exception("El Grupo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_clase))
                    throw new Exception("La Código de la Clase es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<Cartera> informe = ctrl_Cartera.ConsultarLista(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, codigo_local, tipo_cartera, grupo, 1, 0, codigo_clase);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ObtenerDetallada")]
        public HttpResponseMessage ObtenerDetallada(string anyo, string periodo, string codigo_tercero, string codigo_local, string tipo_cartera, string codigo_grupo, string codigo_clase, short modo_cartera, string codigo_vendedor = "*", bool doc_vendedor = false)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_clase))
                    codigo_clase = "*";

                if (string.IsNullOrWhiteSpace(anyo))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_cartera))
                    throw new Exception("El Tipo de Cartera es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_grupo))
                    throw new Exception("El Codigo del Grupo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<CarteraDetallada> informe = ctrl_Cartera.ObtenerDetallada(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, codigo_local, codigo_vendedor, tipo_cartera, codigo_grupo, 1, 0, codigo_clase, modo_cartera, doc_vendedor);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ObtenerPorTipoCuenta")]
        public HttpResponseMessage ObtenerPorTipoCuenta(string anyo, string periodo, string codigo_tercero, string codigo_local, string tipo_cartera, string grupo, string codigo_clase, short tipo_cuenta, short modo_cartera)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_clase))
                    codigo_clase = "*";

                if (string.IsNullOrWhiteSpace(anyo))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_cartera))
                    throw new Exception("El Tipo de Cartera es obligatorio.");
                if (string.IsNullOrWhiteSpace(grupo))
                    throw new Exception("El Grupo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_clase))
                    throw new Exception("La Código Clase es obligatoria.");

                string codigo_vendedor = "*";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<CarteraDetallada> informe = new List<CarteraDetallada>();

                if (tipo_cuenta == 1)
                    informe = ctrl_Cartera.ObtenerDetallada(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, codigo_local, codigo_vendedor, tipo_cartera, grupo, 1, 0, codigo_clase, modo_cartera);

                else if (tipo_cuenta == 2)
                    informe = ctrl_Cartera.ObtenerDetallada(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, codigo_local, codigo_vendedor, tipo_cartera, grupo, 0, 1, codigo_clase, modo_cartera);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ObtenerDetalladaPorVendedor")]
        public HttpResponseMessage ObtenerDetalladaPorVendedor(string anyo, string periodo, string codigo_tercero, string codigo_local, string codigo_vendedor, string tipo_cartera, string grupo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(anyo))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_cartera))
                    throw new Exception("El Tipo de Cartera es obligatorio.");
                if (string.IsNullOrWhiteSpace(grupo))
                    throw new Exception("El Grupo es obligatorio.");
                
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<CarteraDetallada> informe = ctrl_Cartera.ObtenerDetallada(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, codigo_local, codigo_vendedor, tipo_cartera, grupo, 1, 0, "*", 0, false, auth.App_Codigo);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ResumenPorClases")]
        public HttpResponseMessage ResumenPorClases(string anyo, string periodo, string codigo_tercero, string codigo_local, string tipo_cartera, string grupo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(anyo))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_local))
                    throw new Exception("El Código del Local es obligatorio.");
                if (string.IsNullOrWhiteSpace(tipo_cartera))
                    throw new Exception("El Tipo de Cartera es obligatorio.");
                if (string.IsNullOrWhiteSpace(grupo))
                    throw new Exception("El Grupo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<ResumenCarteraPorClases> lista_resumen = ctrl_Cartera.ResumenCarteraPorClases(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, codigo_local, tipo_cartera, grupo, 1);

                return Request.CreateResponse(HttpStatusCode.OK, lista_resumen);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ObtenerDocumentosCartera")]
        public HttpResponseMessage ObtenerDocumentosCartera(string anyo, string periodo, string codigo_tercero, string documento, string transaccion, short modo_cartera)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(anyo))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(documento))
                    throw new Exception("El Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<Cartera> informe = ctrl_Cartera.ObtenerDocumentosCartera(anyo, periodo, auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, 1, 0, documento, transaccion, modo_cartera);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ObtenerRecaudo")]
        public HttpResponseMessage ObtenerRecaudo(string codigo_tercero, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<Recaudo> informe = ctrl_Cartera.ObtenerRecaudo(auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), codigo_tercero, fecha_inicial, fecha_final, 1);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Cartera/ObtenerRecaudoPorVendedor")]
        public HttpResponseMessage ObtenerRecaudoPorVendedor(DateTime fecha_inicial, DateTime fecha_final, int tipo_pago, string codigo_vendedor)
        {
            try
            {
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(auth);
                List<Recaudo> informe = ctrl_Cartera.ObtenerRecaudoPorVendedor(auth.App_Parametros.UsuarioCodigoEmpresa.ToString(), fecha_inicial, fecha_final, tipo_pago, codigo_vendedor);

                return Request.CreateResponse(HttpStatusCode.OK, informe);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
    }
}
