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
using HGICtrlCrm;
using System.Net.Http.Formatting;
using System.Drawing;
using HGICtrlCrm.Gestion_Comercial;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    [Route("api/AgendaEstados/{action}")]
    public class AgendaEstadosApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmAreas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_AreaClasificacion };



        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                var values = form.Get("values");

                var newRegistro = new TblAgendaEstados();

                newRegistro.StrIdArea = param_filtro;

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Insertar Grid
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage InsertarGrid(TblAgendaEstadosJS Objeto)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                TblAgendaEstados tabla_real = new TblAgendaEstados();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.StrNombre = Objeto.StrNombre;
                tabla_real.IntCodigo = (short)Objeto.IntCodigo;
                tabla_real.IntTipo = (short)Objeto.IntTipo;
                tabla_real.StrIdArea = Objeto.StrIdArea;

                var color = validarColor(Objeto.StrValor);
                
                var rr = System.Drawing.Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.StrValor = d;

                //Guardamos registro
                TblAgendaEstados tabla = _ctrl.Insertar(tabla_real);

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
        public HttpResponseMessage Actualizar(TblAgendaEstados Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                TblAgendaEstados tabla = _ctrl.Actualizar(Objeto);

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

        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro: " + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar Grid
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarGrid(TblAgendaEstadosJS Objeto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                TblAgendaEstados tabla_real = new TblAgendaEstados();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.StrNombre = Objeto.StrNombre;
                tabla_real.IntCodigo = (short)Objeto.IntCodigo;
                tabla_real.IntTipo = (short)Objeto.IntTipo;
                tabla_real.StrIdArea = Objeto.StrIdArea;

                var color = validarColor(Objeto.StrValor);

                var rr = System.Drawing.Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.StrValor = d;

                TblAgendaEstados tabla = _ctrl.Actualizar(tabla_real);

                //var resultado = new
                //{
                //    auth.App_Opcion_Usuario.Ingresar,
                //    auth.App_Opcion_Usuario.Editar,
                //    auth.App_Opcion_Usuario.Eliminar,
                //    Datos = Convertir(tabla)
                //};

                return Request.CreateResponse(HttpStatusCode.OK, true);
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

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                _ctrl.Eliminar(codigo_ctrl);

                return Request.CreateResponse(HttpStatusCode.OK, true);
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

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                List<TblAgendaEstados> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarPorArea(string area, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                List<TblAgendaEstados> datos = _ctrl.ConsultarArea(area);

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
        public HttpResponseMessage ConsultarPorAreaTipo(string area, int tipo, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_AgendaEstados _ctrl = new Ctrl_AgendaEstados(auth);

                List<TblAgendaEstados> datos = _ctrl.ConsultarAreaTipo(area, tipo);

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_AgendaEstados _objeto = new Ctrl_AgendaEstados(auth);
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_AgendaEstados _objeto = new Ctrl_AgendaEstados(auth);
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
        public HttpResponseMessage ConsultarListas(DataSourceLoadOptions loadOptions, int skip, int take, string area, int tipo, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_AgendaEstados _objeto = new Ctrl_AgendaEstados(auth);
                var resultado = _objeto.ObtenerListas(loadOptions, area, tipo);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarListas(DataSourceLoadOptions loadOptions, string area, int tipo, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_AgendaEstados _objeto = new Ctrl_AgendaEstados(auth);

                var resultado = _objeto.ObtenerListas(loadOptions, area, tipo);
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
        /// <param name="result">Lista de TblAgendaEstados</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblAgendaEstados> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdArea,
                res.IntTipo,
                res.IntCodigo,
                res.StrNombre,
                StrValor = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.StrValor).R, System.Drawing.Color.FromArgb(res.StrValor).G, System.Drawing.Color.FromArgb(res.StrValor).B, System.Drawing.Color.FromArgb(res.StrValor).A) + ")",
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblAgendaEstados</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblAgendaEstados res)
        {

            object resultado = new
            {
                res.StrIdArea,
                res.IntTipo,
                res.IntCodigo,
                res.StrNombre,
                StrValor = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.StrValor).R, System.Drawing.Color.FromArgb(res.StrValor).G, System.Drawing.Color.FromArgb(res.StrValor).B, System.Drawing.Color.FromArgb(res.StrValor).A) + ")",
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region ConvertirColor
        public partial class TblAgendaEstadosJS
        {
            public string StrIdArea { get; set; }
            public int IntTipo { get; set; }
            public int IntCodigo { get; set; }
            public string StrNombre { get; set; }
            public string StrValor { get; set; }
            public System.Guid IdSeguridad { get; set; }
        }
        private retorno_objeto validarColor(string color)
        {
            retorno_objeto resultado = new retorno_objeto();

            if (color.Contains("rgba"))
            {
                int IndexIni = color.IndexOf("(") + 1;
                int IndexFin = color.IndexOf(")") - IndexIni;

                string valoresStr = color.Substring(IndexIni, IndexFin);
                string[] valores = valoresStr.Split(',');

                resultado.R = int.Parse(valores[0]);
                resultado.G = int.Parse(valores[1]);
                resultado.B = int.Parse(valores[2]);

            }
            else
            {
                int IndexIni = color.IndexOf("R=") + 2;
                int IndexFin = color.IndexOf(",", IndexIni) - IndexIni;
                resultado.R = int.Parse(color.Substring(IndexIni, IndexFin));

                IndexIni = color.IndexOf("G=") + 2;
                IndexFin = color.IndexOf(",", IndexIni) - IndexIni;
                resultado.G = int.Parse(color.Substring(IndexIni, IndexFin));

                IndexIni = color.IndexOf("B=") + 2;
                IndexFin = color.IndexOf("]", IndexIni) - IndexIni;
                resultado.B = int.Parse(color.Substring(IndexIni, IndexFin));

            }

            return resultado;

        }
        private class retorno_objeto
        {
            public int R { get; set; }
            public int G { get; set; }
            public int B { get; set; }
        }
        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/AreasClasificacion/Obtener")]
        public HttpResponseMessage Obtener(string codigo_clasificacion, string codigo_area)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_clasificacion))
                    throw new Exception("El Código de la Clasificación es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de la Área es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_AgendaEstados ctrl_AgendaEstados = new Ctrl_AgendaEstados(auth);
                List<TblAgendaEstados> datos = ctrl_AgendaEstados.ConsultarLista(codigo_clasificacion, codigo_area);

                AreaClasificacion area_clasificacion = new AreaClasificacion();
                List<HGIData.HGIServiciosWeb.AreaClasificacion> resultado = (from item in datos select area_clasificacion.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/AreasEstado/Obtener")]
        public HttpResponseMessage ObtenerAreaEstado(string codigo_estado, string codigo_area)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código de la Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de la Área es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_AgendaEstados ctrl_AgendaEstados = new Ctrl_AgendaEstados(auth);
                List<TblAgendaEstados> datos = ctrl_AgendaEstados.ConsultarListaAreaEstado(codigo_estado, codigo_area);

                AreaEstados area_estados = new AreaEstados();
                List<HGIData.HGIServiciosWeb.AreaEstados> resultado = (from item in datos select area_estados.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
