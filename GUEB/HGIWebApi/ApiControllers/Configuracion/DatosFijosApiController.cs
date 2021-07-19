using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using HGIWebApi.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{

    public class ObjDatosFijos
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }

    public class DatosFijosApiController : ApiController
    {
        //api/DatosFijosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarModoCon")]
        public HttpResponseMessage ConsultarModoCon()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ModoCon)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ModoCon>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoDocumentoElectronico")]
        public HttpResponseMessage ConsultarTipoDocumentoElectronico()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoDocumentoElectronico)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoDocumentoElectronico>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoIva")]
        public HttpResponseMessage ConsultarTipoIva()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoIva)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIva>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFactura")]
        public HttpResponseMessage ConsultarFactura()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Factura)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Factura>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFacturacionElectronica")]
        public HttpResponseMessage ConsultarFacturacionElectronica()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();


                TokenApiController clase = new TokenApiController();
                var identity = User?.Identity as ClaimsIdentity;

                ObjAuth datos_token = new ObjAuth();
                datos_token = clase.ObtenerClaims(identity);

                string tipo_ambiente = string.Empty;

                if (datos_token.IdentificacionEmpresa.Equals("811021438"))
                    tipo_ambiente = "*";
                else tipo_ambiente = "publico";

                foreach (var value in Enum.GetValues(typeof(FacturacionElectronica)))
                {
                    FieldInfo fi = value.GetType().GetField(value.ToString());
                    AmbientValueAttribute[] ambiente = (AmbientValueAttribute[])fi.GetCustomAttributes(typeof(AmbientValueAttribute), false);
                    if (tipo_ambiente != "*")
                    {
                        if (ambiente[0].Value.ToString() == tipo_ambiente)
                        {
                            string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FacturacionElectronica>((int)value)))).Split(',');
                            item = new ObjDatosFijos();
                            item.Codigo = datos_enum[0].ToString();
                            item.Descripcion = datos_enum[1].ToString();
                            resultado.Add(item);
                        }
                    }
                    else
                    {
                        string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FacturacionElectronica>((int)value)))).Split(',');
                        item = new ObjDatosFijos();
                        item.Codigo = datos_enum[0].ToString();
                        item.Descripcion = datos_enum[1].ToString();
                        resultado.Add(item);
                    }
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoIdentificacion")]
        public HttpResponseMessage ConsultarTipoId()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoIdentificacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIdentificacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = value.ToString();//datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoPersona")]
        public HttpResponseMessage ConsultarTipoPersona()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoPersona)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoPersona>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/AIU")]
        public HttpResponseMessage ConsultarAIU()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(AIU)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AIU>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();//value.ToString();//
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoUsuario")]
        public HttpResponseMessage ConsultarTipoUsuario()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoUsuario)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoUsuario>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarConsecutivo")]
        public HttpResponseMessage ConsultarConsecutivo()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Consecutivo)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Consecutivo>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarPlazo")]
        public HttpResponseMessage ConsultarPlazo()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Plazo)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Plazo>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarOperaciones")]
        public HttpResponseMessage ConsultarOperaciones()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Operaciones)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Operaciones>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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



        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFormaPago")]
        public HttpResponseMessage ConsultarFormaPago()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(FormaPago)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormaPago>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFormaPagoPColombia")]
        public HttpResponseMessage ConsultarFormaPagoPColombia()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(FormaPagoPColombia)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormaPagoPColombia>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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



        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ManejaDescuento")]
        public HttpResponseMessage ManejaDescuento()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ManejaDescuento)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ManejaDescuento>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/CapturaPorcentajeDescuento")]
        public HttpResponseMessage CapturaPorcentajeDescuento()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(CapturaPorcentajeDescuento)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CapturaPorcentajeDescuento>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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



        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoFormato")]
        public HttpResponseMessage TipoFormato()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoFormato)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoFormato>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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




        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAdmTrValor")]
        public HttpResponseMessage InterfazAdmTrValor()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAdmTrValor)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAdmTrValor>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[1].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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



        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/Naturaleza")]
        public HttpResponseMessage Naturaleza()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Naturaleza)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Naturaleza>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazDocumento")]
        public HttpResponseMessage InterfazDocumento()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazDocumento)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazDocumento>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[1].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAdmTercero")]
        public HttpResponseMessage InterfazAdmTercero()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAdmTercero)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAdmTercero>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[1].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazBase")]
        public HttpResponseMessage InterfazBase()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazBase)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazBase>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[1].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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



        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazDetalle")]
        public HttpResponseMessage InterfazDetalle()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazDetalle)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazDetalle>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[1].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoConceptoPago")]
        public HttpResponseMessage TipoConceptoPago()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoConceptoPago)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoConceptoPago>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/InterfazAgrupar")]
        public HttpResponseMessage InterfazAgrupar()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAgrupar)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAgrupar>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[1].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoClase")]
        public HttpResponseMessage ConsultarTipoClase()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoClase)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoClase>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/ConsultarTiposTerceros")]
        public HttpResponseMessage ConsultarTiposTerceros()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TiposTerceros)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TiposTerceros>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/ConsultarTiposBodegas")]
        public HttpResponseMessage ConsultarTiposBodegas()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TiposBodegas)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TiposBodegas>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/ConsultarTiposBancos")]
        public HttpResponseMessage ConsultarTiposBancos()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TiposBancos)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TiposBancos>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/ConsultarTipoBancos")]
        public HttpResponseMessage ConsultarTipoBancos()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoBancos)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoBancos>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/ConsultarEstadosCompra")]
        public HttpResponseMessage ConsutarEstadosCompra()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(EstadosCompra)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        [Route("api/DatosFijos/ConsultarTipoCausacion")]
        public HttpResponseMessage ConsultarTipoCausacion()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoCausaciones)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoCausaciones>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarValidacionF3")]
        public HttpResponseMessage ConsultarValidacionF3()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ValidacionF3)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ValidacionF3>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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




        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarOrConcepto")]
        public HttpResponseMessage ConsultarOrConcepto()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(OrConcepto)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<OrConcepto>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarDocRefF9")]
        public HttpResponseMessage ConsultarDocRefF9()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(DocRefF9)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<DocRefF9>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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

        //[JwtAuthentication]
        //[HttpGet]
        //[Route("api/DatosFijos/ConsultarPedido")]
        //public HttpResponseMessage ConsultarPedido()
        //{
        //    try
        //    {
        //        List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
        //        ObjDatosFijos item = new ObjDatosFijos();

        //        foreach (var value in Enum.GetValues(typeof(Pedido)))
        //        {
        //            string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Pedido>((int)value)))).Split(',');
        //            item = new ObjDatosFijos();
        //            item.Codigo = datos_enum[0].ToString();
        //            item.Descripcion = datos_enum[1].ToString();
        //            resultado.Add(item);
        //        }

        //        //Respuesta exitosa
        //        return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //    }
        //    catch (ExcepcionHgi e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //    }
        //    catch (Exception e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }
        //}

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/AsumeCantidad")]
        public HttpResponseMessage AsumeCantidad()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(AsumeCantidad)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AsumeCantidad>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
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
    }
}
