using HGICtrlAdministrativo.Ecommerce;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Ecommerce
{
    public class PagosEApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.PagosE };

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/PagosE/InicioPeticion")]
        public HttpResponseMessage InicioPeticion(PeticionInicioPagosE datos_peticion)
        {
            try
            {
                if (datos_peticion == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                TblPasarelaPagosPI pago = ctrl_PagosE.DatosPeticionReporte(datos_peticion);

                return Request.CreateResponse(HttpStatusCode.OK, pago);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/PagosE/Recepcion")]
        public HttpResponseMessage Recepcion()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
                string CodCompania = string.Empty;
                int CodEmpresa = 0;
                Guid IdSeguridad = new System.Guid();
                Guid StrIdSeguridadRegistro = new System.Guid();
                string Pago = string.Empty;
                string CodValidacion = string.Empty;
                
                //Código de la compañía.
                if (headers.Contains("CodCompania"))
                    CodCompania = headers.GetValues("CodCompania").First();

                //Código de la empresa.
                if (headers.Contains("CodEmpresa"))
                    CodEmpresa = Convert.ToInt32(headers.GetValues("CodEmpresa").First());

                //Codigo de seguridad del registro de pago.
                if (headers.Contains("IdSeguridad"))
                    IdSeguridad = new Guid(headers.GetValues("IdSeguridad").First());

                //Codigo de seguridad del registro de pago.
                if (headers.Contains("StrIdSeguridadRegistro"))
                    StrIdSeguridadRegistro = new Guid(headers.GetValues("StrIdSeguridadRegistro").First());

                //Datos de la verificación del pago en formatto json.
                if (headers.Contains("Pago"))
                    Pago = headers.GetValues("Pago").First();

                //Llave de validación.
                if (headers.Contains("CodValidacion"))
                    CodValidacion = headers.GetValues("CodValidacion").First();

                var objeto_verificacion = JsonConvert.DeserializeObject<TblPasarelaPagosPI>(Pago);

                /*****************************************VALIDAR FECHA PARA CONSTRUCCIÓN DE LLAVE*****************************************/

                //llave de cifrado para la validación de seguridad en la ejecución de la petición.
                string cifado_validacion = Cl_Seguridad.Encriptar_SHA256(StrIdSeguridadRegistro.ToString() + "-" + objeto_verificacion.StrClienteIdentificacion + "-" + objeto_verificacion.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + objeto_verificacion.StrIdSeguridadComercio + "-" + objeto_verificacion.IntValor.ToString("0.##"));

                if (!CodValidacion.Equals(cifado_validacion))
                    throw new ApplicationException("Solicitud no procesada; el pago no fue verificado.");

                Ctrl_PagosE clase_pagos = new Ctrl_PagosE(auth);
                var respuesta_proceso = clase_pagos.ActualizarRegistroEncabezado(StrIdSeguridadRegistro, objeto_verificacion);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_proceso);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PagosE/ObtenerPendientes")]
        public HttpResponseMessage ObtenerPendientes(string codigo_tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new ArgumentException("El Código del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                List<TblPasarelaPagosPI> datos = ctrl_PagosE.ObtenerPendientes(codigo_tercero);

                //Cambie la vista por QryPlanContableNDPCGA la tabla para poder seguir editando esta en 
                //bool ValidarNivelDetalle(string numero_cuenta), Ctrl_PlanContable_PCGA

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/PagosE/Verificar")]
        public HttpResponseMessage Verificar(Guid id_registro)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                PagoConfirmacionDetallado lista_pagos = ctrl_PagosE.Verificar(id_registro);

                return Request.CreateResponse(HttpStatusCode.OK, lista_pagos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PagosE/ObtenerPorEstado")]
        public HttpResponseMessage ObtenerPorEstado(DateTime fecha_inicial, DateTime fecha_final, string codigo_tercero, string id_registro, string estado_verificacion)
        {
            try
            {
                if (fecha_inicial == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");
                if (fecha_inicial > fecha_final)
                    throw new Exception("La Fecha Inicial debe ser menor o igual que la Fecha Final.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(id_registro))
                    throw new Exception("El ID del Registro es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado_verificacion))
                    throw new Exception("El Estado de Verificación es obligatorio.");
                

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                List<PagoElectronicoConfirmacion> datos = ctrl_PagosE.ObtenerPagosE(fecha_inicial, fecha_final, codigo_tercero, id_registro, estado_verificacion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PagosE/ObtenerDetallados")]
        public HttpResponseMessage ObtenerDetallados(string id_registro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id_registro))
                    throw new Exception("El ID del Registro es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                List<PagoConfirmacionDetallado> datos = ctrl_PagosE.ObtenerPagosDetallados(id_registro);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

    }
}


