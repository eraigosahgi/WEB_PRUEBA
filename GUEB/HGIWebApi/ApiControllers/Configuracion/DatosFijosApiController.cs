using DevExpress.DataProcessing;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de modos contables con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarModoConNew")]
        public HttpResponseMessage ConsultarModoCon(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> modoCon = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ModoCon)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ModoCon>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    modoCon.Add(item);
                }

                var resultado = Obtener(loadOptions, modoCon);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de modos contables sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarModoConNew")]
        public HttpResponseMessage ConsultarModoCon(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> modoCon = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ModoCon)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ModoCon>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    modoCon.Add(item);
                }

                var resultado = Obtener(loadOptions, modoCon);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Tipos de Documentos Electrónico con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoDocumentoElectronicoNew")]
        public HttpResponseMessage ConsultarTipoDocumentoElectronico(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoDocumento = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoDocumentoElectronico)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoDocumentoElectronico>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoDocumento.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoDocumento);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Tipos de Documentos Electrónico sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoDocumentoElectronicoNew")]
        public HttpResponseMessage ConsultarTipoDocumentoElectronico(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoDocumento = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoDocumentoElectronico)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoDocumentoElectronico>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoDocumento.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoDocumento);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Tipos de IVA con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoIvaNew")]
        public HttpResponseMessage ConsultarTipoIva(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoIva = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoIva)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIva>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoIva.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoIva);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Tipos de IVA sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoIvaNew")]
        public HttpResponseMessage ConsultarTipoIva(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoIva = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoIva)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIva>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoIva.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoIva);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Facturas con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFacturaNew")]
        public HttpResponseMessage ConsultarFactura(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> factura = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Factura)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Factura>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    factura.Add(item);
                }

                var resultado = Obtener(loadOptions, factura);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Facturas sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFacturaNew")]
        public HttpResponseMessage ConsultarFactura(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> factura = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Factura)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Factura>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    factura.Add(item);
                }

                var resultado = Obtener(loadOptions, factura);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ambientes de Facturación Electrónica (DIAN) con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFacturacionElectronicaNew")]
        public HttpResponseMessage ConsultarFacturacionElectronica(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> ambienteFE = new List<ObjDatosFijos>();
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
                            ambienteFE.Add(item);
                        }
                    }
                    else
                    {
                        string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FacturacionElectronica>((int)value)))).Split(',');
                        item = new ObjDatosFijos();
                        item.Codigo = datos_enum[0].ToString();
                        item.Descripcion = datos_enum[1].ToString();
                        ambienteFE.Add(item);
                    }
                }

                var resultado = Obtener(loadOptions, ambienteFE);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ambientes de Facturación Electrónica (DIAN) sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFacturacionElectronicaNew")]
        public HttpResponseMessage ConsultarFacturacionElectronica(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> ambienteFE = new List<ObjDatosFijos>();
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
                            ambienteFE.Add(item);
                        }
                    }
                    else
                    {
                        string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FacturacionElectronica>((int)value)))).Split(',');
                        item = new ObjDatosFijos();
                        item.Codigo = datos_enum[0].ToString();
                        item.Descripcion = datos_enum[1].ToString();
                        ambienteFE.Add(item);
                    }
                }

                var resultado = Obtener(loadOptions, ambienteFE);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Tipos de Identificación con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoIdentificacionNew")]
        public HttpResponseMessage ObtenerTipoID(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoIdentificacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoIdentificacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIdentificacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = value.ToString();//datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString().Substring(5);
                    tipoIdentificacion.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoIdentificacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Tipos de Identificación sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoIdentificacionNew")]
        public HttpResponseMessage ObtenerTipoID(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoIdentificacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoIdentificacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIdentificacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = value.ToString();//datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoIdentificacion.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoIdentificacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener los Tipos de Persona con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoPersonaNew")]
        public HttpResponseMessage ObtenerTipoPersona(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoPersona = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoPersona)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoPersona>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    //item.Codigo = value.ToString();//datos_enum[0].ToString();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoPersona.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoPersona);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener los Tipos de Persona sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoPersonaNew")]
        public HttpResponseMessage ObtenerTipoPersona(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoIdentificacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoPersona)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoPersona>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    //item.Codigo = value.ToString();//datos_enum[0].ToString();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoIdentificacion.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoIdentificacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/AIUNew")]
        public HttpResponseMessage AIUNew(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> AIU = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(AIU)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AIU>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();//value.ToString();//
                    item.Descripcion = datos_enum[1].ToString();
                    AIU.Add(item);
                }

                var resultado = Obtener(loadOptions, AIU);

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
        [Route("api/DatosFijos/AIUNew")]
        public HttpResponseMessage AIUNew(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> AIU = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(AIU)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AIU>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();//value.ToString();//
                    item.Descripcion = datos_enum[1].ToString();
                    AIU.Add(item);
                }

                var resultado = Obtener(loadOptions, AIU);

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
        [Route("api/DatosFijos/AIU")]
        public HttpResponseMessage ConsultarAIU()
        {
            try
            {
                List<ObjDatosFijos> AIU = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(AIU)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AIU>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();//value.ToString();//
                    item.Descripcion = datos_enum[1].ToString();
                    AIU.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, AIU);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Operaciones con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarOperacionesNew")]
        public HttpResponseMessage ConsultarOperaciones(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> operacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Operaciones)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Operaciones>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    operacion.Add(item);
                }

                var resultado = Obtener(loadOptions, operacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Operaciones sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarOperacionesNew")]
        public HttpResponseMessage ConsultarOperaciones(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> operacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Operaciones)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Operaciones>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    operacion.Add(item);
                }

                var resultado = Obtener(loadOptions, operacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Formas de Pago con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFormaPagoNew")]
        public HttpResponseMessage ConsultarFormaPago(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> formaPago = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(FormaPago)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormaPago>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    formaPago.Add(item);
                }

                var resultado = Obtener(loadOptions, formaPago);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Formas de Pago sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFormaPagoNew")]
        public HttpResponseMessage ConsultarFormaPago(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> formaPago = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(FormaPago)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormaPago>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    formaPago.Add(item);
                }

                var resultado = Obtener(loadOptions, formaPago);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Formas de Pago Puntos Colombia con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFormaPagoPColombiaNew")]
        public HttpResponseMessage ConsultarFormaPagoPColombia(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> formaPagoPC = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(FormaPagoPColombia)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormaPagoPColombia>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    formaPagoPC.Add(item);
                }

                var resultado = Obtener(loadOptions, formaPagoPC);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Formas de Pago Puntos Colombia sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarFormaPagoPColombiaNew")]
        public HttpResponseMessage ConsultarFormaPagoPColombia(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> formaPagoPC = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(FormaPagoPColombia)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormaPagoPColombia>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    formaPagoPC.Add(item);
                }

                var resultado = Obtener(loadOptions, formaPagoPC);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Formatos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoFormatoNew")]
        public HttpResponseMessage TipoFormato(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoFormato = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoFormato)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoFormato>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoFormato.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoFormato);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Formatos sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoFormatoNew")]
        public HttpResponseMessage TipoFormato(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoFormato = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoFormato)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoFormato>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoFormato.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoFormato);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Valores Contables con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAdmTrValorNew")]
        public HttpResponseMessage InterfazAdmTrValor(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> valorContable = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAdmTrValor)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAdmTrValor>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    valorContable.Add(item);
                }

                var resultado = Obtener(loadOptions, valorContable);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Valores Contables sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAdmTrValorNew")]
        public HttpResponseMessage InterfazAdmTrValor(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> valorContable = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAdmTrValor)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAdmTrValor>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    valorContable.Add(item);
                }

                var resultado = Obtener(loadOptions, valorContable);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de la Naturaleza de las Cuentas con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/NaturalezaNew")]
        public HttpResponseMessage Naturaleza(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> naturaleza = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Naturaleza)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Naturaleza>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    naturaleza.Add(item);
                }

                var resultado = Obtener(loadOptions, naturaleza);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de la Naturaleza de las Cuentas sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/NaturalezaNew")]
        public HttpResponseMessage Naturaleza(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> naturaleza = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Naturaleza)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Naturaleza>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    naturaleza.Add(item);
                }

                var resultado = Obtener(loadOptions, naturaleza);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/NaturalezaPorCodigo")]
        public HttpResponseMessage NaturalezaPorCodigo(string codigo)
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
                    if (codigo.Equals(item.Codigo))
                    {
                        resultado.Add(item);
                    }
                }
                if (resultado.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron registros");
                }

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Documentos con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazDocumentoNew")]
        public HttpResponseMessage InterfazDocumento(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> documento = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazDocumento)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazDocumento>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    documento.Add(item);
                }

                var resultado = Obtener(loadOptions, documento);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Documentos sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazDocumentoNew")]
        public HttpResponseMessage InterfazDocumento(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> documento = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazDocumento)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazDocumento>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    documento.Add(item);
                }

                var resultado = Obtener(loadOptions, documento);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Terceros con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAdmTerceroNew")]
        public HttpResponseMessage InterfazAdmTercero(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tercero = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAdmTercero)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAdmTercero>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tercero.Add(item);
                }

                var resultado = Obtener(loadOptions, tercero);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Terceros sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAdmTerceroNew")]
        public HttpResponseMessage InterfazAdmTercero(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tercero = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAdmTercero)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAdmTercero>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tercero.Add(item);
                }

                var resultado = Obtener(loadOptions, tercero);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Bases con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazBaseNew")]
        public HttpResponseMessage InterfazBase(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> _base = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazBase)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazBase>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _base.Add(item);
                }

                var resultado = Obtener(loadOptions, _base);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Bases sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazBaseNew")]
        public HttpResponseMessage InterfazBase(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> _base = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazBase)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazBase>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _base.Add(item);
                }

                var resultado = Obtener(loadOptions, _base);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Agrupaciones con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAgruparNew")]
        public HttpResponseMessage InterfazAgrupar(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> _agrupacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAgrupar)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAgrupar>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _agrupacion.Add(item);
                }

                var resultado = Obtener(loadOptions, _agrupacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Agrupaciones sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/InterfazAgruparNew")]
        public HttpResponseMessage InterfazAgrupar(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> _agrupacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(InterfazAgrupar)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<InterfazAgrupar>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _agrupacion.Add(item);
                }

                var resultado = Obtener(loadOptions, _agrupacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/DocRefDian")]
        public HttpResponseMessage DocRefDian()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(DocRefDian)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<DocRefDian>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Documentos de Referencia (DIAN) con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/DocRefDianNew")]
        public HttpResponseMessage DocRefDian(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> documentoRef = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(DocRefDian)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<DocRefDian>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    documentoRef.Add(item);
                }

                var resultado = Obtener(loadOptions, documentoRef);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Documentos de Referencia (DIAN) sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/DocRefDianNew")]
        public HttpResponseMessage DocRefDian(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> documentoRef = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(DocRefDian)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<DocRefDian>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    documentoRef.Add(item);
                }

                var resultado = Obtener(loadOptions, documentoRef);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/DocRefDianFecha")]
        public HttpResponseMessage DocRefDianFecha(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> documentoRef = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(DocRefDianFecha)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<DocRefDianFecha>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    documentoRef.Add(item);
                }

                var resultado = Obtener(loadOptions, documentoRef);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Documentos de Referencia (DIAN) sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/DocRefDianFecha")]
        public HttpResponseMessage DocRefDianFecha(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> documentoRef = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(DocRefDianFecha)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<DocRefDianFecha>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    documentoRef.Add(item);
                }

                var resultado = Obtener(loadOptions, documentoRef);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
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

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoTercero")]
        public HttpResponseMessage TipoTercero()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoTercero)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoTercero>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /* NOMINA */
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTiposEmpleados")]
        public HttpResponseMessage ConsultarTiposEmpleados()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoSalario)))
                {
                    //string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoSalario>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = value.ToString();
                    item.Descripcion = value.ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new
                {
                    Codigo = d.Codigo.ToString(),
                    Descripcion = d.Descripcion.ToString()

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoEmpleado")]
        public HttpResponseMessage ConsultarTipoEmpleado()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(SubTipoCotizante)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<SubTipoCotizante>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoContrato")]
        public HttpResponseMessage ConsultarTipoContrato()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoContratoEmpleado)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoContratoEmpleado>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoEmpleados")]
        public HttpResponseMessage ConsultarTipoEmpleados()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoCuenta)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoCuenta>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoAusentismo")]
        public HttpResponseMessage ConsultarTipoAusentismo()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoAusentismo)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoAusentismo>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Tipos de Ausentismo con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoAusentismoNew")]
        public HttpResponseMessage ConsultarTipoAusentismo(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> _tipoAusentismo = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoAusentismo)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoAusentismo>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _tipoAusentismo.Add(item);
                }

                var resultado = Obtener(loadOptions, _tipoAusentismo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Tipos de Ausentismo sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoAusentismoNew")]
        public HttpResponseMessage ConsultarTipoAusentismo(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> _tipoAusentismo = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoAusentismo)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoAusentismo>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _tipoAusentismo.Add(item);
                }

                var resultado = Obtener(loadOptions, _tipoAusentismo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarGrupoLiquidacion")]
        public HttpResponseMessage ConsultarGrupoLiquidacion()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(GrupoLiquidacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GrupoLiquidacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Grupos de Liquidación con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarGrupoLiquidacionNew")]
        public HttpResponseMessage ConsultarGrupoLiquidacion(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> _grupoLiquidacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(GrupoLiquidacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GrupoLiquidacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _grupoLiquidacion.Add(item);
                }

                var resultado = Obtener(loadOptions, _grupoLiquidacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Grupos de Liquidación sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarGrupoLiquidacionNew")]
        public HttpResponseMessage ConsultarGrupoLiquidacion(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> _grupoLiquidacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(GrupoLiquidacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<GrupoLiquidacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _grupoLiquidacion.Add(item);
                }

                var resultado = Obtener(loadOptions, _grupoLiquidacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarPeriodicidad")]
        public HttpResponseMessage ConsultarPeriodicidad()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Periodicidad)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Periodicidad>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Periodicidad con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarPeriodicidadNew")]
        public HttpResponseMessage ConsultarPeriodicidad(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> _periodicidad = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Periodicidad)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Periodicidad>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _periodicidad.Add(item);
                }

                var resultado = Obtener(loadOptions, _periodicidad);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Periodicidad sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarPeriodicidadNew")]
        public HttpResponseMessage ConsultarPeriodicidad(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> _periodicidad = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(Periodicidad)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<Periodicidad>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    _periodicidad.Add(item);
                }

                var resultado = Obtener(loadOptions, _periodicidad);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoConcepto")]
        public HttpResponseMessage ConsultarTipoConcepto()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoConcepto)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoConcepto>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Concepto con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoConceptoNew")]
        public HttpResponseMessage ConsultarTipoConcepto(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoConcepto = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoConcepto)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoConcepto>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoConcepto.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoConcepto);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Concepto sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoConceptoNew")]
        public HttpResponseMessage ConsultarTipoConcepto(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoConcepto = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoConcepto)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoConcepto>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoConcepto.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoConcepto);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoLiquidacion")]
        public HttpResponseMessage ConsultarTipoLiquidacion()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoLiquidacion)))
                {

                    FieldInfo fi = value.GetType().GetField(value.ToString());
                    AmbientValueAttribute[] ambiente = (AmbientValueAttribute[])fi.GetCustomAttributes(typeof(AmbientValueAttribute), false);

                    if (ambiente[0].Value.ToString() == "publico")
                    {
                        string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>((int)value)))).Split(',');
                        item = new ObjDatosFijos();
                        item.Codigo = datos_enum[0].ToString();
                        item.Descripcion = datos_enum[1].ToString();
                        resultado.Add(item);
                    }
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        /// <summary>
        /// Método para obtener la lista de Tipos de Liquidación con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoLiquidacionAll")]
        public HttpResponseMessage ConsultarTipoLiquidacionAll(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoLiquidacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoLiquidacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoLiquidacion.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoLiquidacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Liquidación sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoLiquidacionAll")]
        public HttpResponseMessage ConsultarTipoLiquidacionAll(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoLiquidacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoLiquidacion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoLiquidacion.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoLiquidacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Liquidación con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoLiquidacionNew")]
        public HttpResponseMessage ConsultarTipoLiquidacion(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoLiquidacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoLiquidacion)))
                {

                    FieldInfo fi = value.GetType().GetField(value.ToString());
                    AmbientValueAttribute[] ambiente = (AmbientValueAttribute[])fi.GetCustomAttributes(typeof(AmbientValueAttribute), false);

                    if (ambiente[0].Value.ToString() == "publico")
                    {
                        string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>((int)value)))).Split(',');
                        item = new ObjDatosFijos();
                        item.Codigo = datos_enum[0].ToString();
                        item.Descripcion = datos_enum[1].ToString();
                        tipoLiquidacion.Add(item);
                    }
                }

                var resultado = Obtener(loadOptions, tipoLiquidacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos de Liquidación sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoLiquidacionNew")]
        public HttpResponseMessage ConsultarTipoLiquidacion(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoLiquidacion = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoLiquidacion)))
                {

                    FieldInfo fi = value.GetType().GetField(value.ToString());
                    AmbientValueAttribute[] ambiente = (AmbientValueAttribute[])fi.GetCustomAttributes(typeof(AmbientValueAttribute), false);

                    if (ambiente[0].Value.ToString() == "publico")
                    {
                        string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoLiquidacion>((int)value)))).Split(',');
                        item = new ObjDatosFijos();
                        item.Codigo = datos_enum[0].ToString();
                        item.Descripcion = datos_enum[1].ToString();
                        tipoLiquidacion.Add(item);
                    }
                }

                var resultado = Obtener(loadOptions, tipoLiquidacion);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarValorBaseConceptoNom")]
        public HttpResponseMessage ConsultarValorBaseConceptoNom()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ValorBaseConceptoNom)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ValorBaseConceptoNom>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista Valor Base Concepto Nómina con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarValorBaseConceptoNomNew")]
        public HttpResponseMessage ConsultarValorBaseConceptoNom(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> valorBaseConceptoNom = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ValorBaseConceptoNom)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ValorBaseConceptoNom>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    valorBaseConceptoNom.Add(item);
                }

                var resultado = Obtener(loadOptions, valorBaseConceptoNom);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista Valor Base Concepto Nómina sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarValorBaseConceptoNomNew")]
        public HttpResponseMessage ConsultarValorBaseConceptoNom(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> valorBaseConceptoNom = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ValorBaseConceptoNom)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ValorBaseConceptoNom>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    valorBaseConceptoNom.Add(item);
                }

                var resultado = Obtener(loadOptions, valorBaseConceptoNom);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarPlantillaCorreo")]
        public HttpResponseMessage ConsultarPlantillaCorreo()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(PlantillaCorreo)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<PlantillaCorreo>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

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
        [Route("api/DatosFijos/ConsultarTipoCausacion")]
        public HttpResponseMessage ConsultarTipoCausacion()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoTransaccion)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoTransaccion>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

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
        [Route("api/DatosFijos/ConsultarTipoMvto")]
        public HttpResponseMessage ConsultarTipoMvto()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoMvto)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoMvto>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarTipoPrecioUnitario")]
        public HttpResponseMessage ConsultarTipoPrecioUnitario()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoPrecioUnitario)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoPrecioUnitario>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                var result = resultado.Select(d => new
                {
                    Codigo = Convert.ToInt32(d.Codigo),
                    Descripcion = d.Descripcion

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ConsultarEstadosProcesoPagosE")]
        public HttpResponseMessage ConsultarEstadosProcesoPagosE()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(EstadosProcesoPagosE)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosProcesoPagosE>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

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
        [Route("api/DatosFijos/TipoAnexoFormato")]
        public HttpResponseMessage TipoAnexoFormato()
        {
            try
            {
                List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoAnexoFormato)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoAnexoFormato>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    resultado.Add(item);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos Anexo Formato con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoAnexoFormatoNew")]
        public HttpResponseMessage TipoAnexoFormato(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> tipoAnexoFormato = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoAnexoFormato)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoAnexoFormato>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoAnexoFormato.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoAnexoFormato);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos Anexo Formato sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/TipoAnexoFormatoNew")]
        public HttpResponseMessage TipoAnexoFormato(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> tipoAnexoFormato = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(TipoAnexoFormato)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoAnexoFormato>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    tipoAnexoFormato.Add(item);
                }

                var resultado = Obtener(loadOptions, tipoAnexoFormato);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ControlUvtNew")]
        public HttpResponseMessage ControlUvtNew(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                List<ObjDatosFijos> control_uvt = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ControlUvt)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ControlUvt>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    control_uvt.Add(item);
                }

                var resultado = Obtener(loadOptions, control_uvt);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Tipos Anexo Formato sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DatosFijos/ControlUvtNew")]
        public HttpResponseMessage ControlUvtNew(DataSourceLoadOptions loadOptions)
        {
            try
            {
                List<ObjDatosFijos> control_uvt = new List<ObjDatosFijos>();
                ObjDatosFijos item = new ObjDatosFijos();

                foreach (var value in Enum.GetValues(typeof(ControlUvt)))
                {
                    string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ControlUvt>((int)value)))).Split(',');
                    item = new ObjDatosFijos();
                    item.Codigo = datos_enum[0].ToString();
                    item.Descripcion = datos_enum[1].ToString();
                    control_uvt.Add(item);
                }

                var resultado = Obtener(loadOptions, control_uvt);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para usar datos fijos con el cargador de datos de DevExpress en las listas.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, List<ObjDatosFijos> datos)
        {
            try
            {
                LoadResult resultado = new LoadResult();

                try
                {
                    resultado = DataSourceLoader.Load(datos, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}