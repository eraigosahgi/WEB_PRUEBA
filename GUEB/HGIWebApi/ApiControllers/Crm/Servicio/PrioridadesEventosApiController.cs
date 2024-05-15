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
using System.Drawing;

namespace HGIWebApi.ApiControllers
{
    [Route("api/PrioridadesEventos/{action}")]
    public class PrioridadesEventosApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmCasos;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblPrioridadesEventosJS Objeto)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_PrioridadesEventos _ctrl = new Ctrl_PrioridadesEventos(auth);

                TblPrioridadesEventos tabla_real = new TblPrioridadesEventos();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.StrDescripcion = Objeto.StrDescripcion;
                tabla_real.IntIdCodigo = (short)Objeto.IntIdCodigo;

                var color = validarColor(Objeto.IntColor);
                var rr = Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.IntColor = d;

                //Guardamos registro
                TblPrioridadesEventos tabla = _ctrl.Insertar(tabla_real);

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
        public HttpResponseMessage Actualizar(TblPrioridadesEventosJS Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_PrioridadesEventos _ctrl = new Ctrl_PrioridadesEventos(auth);

                TblPrioridadesEventos tabla_real = new TblPrioridadesEventos();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.StrDescripcion = Objeto.StrDescripcion;
                tabla_real.IntIdCodigo = (short)Objeto.IntIdCodigo;

                var color = validarColor(Objeto.IntColor);
                var rr = Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.IntColor = d;

                TblPrioridadesEventos tabla = _ctrl.Actualizar(tabla_real);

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
        public HttpResponseMessage Eliminar(short codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_PrioridadesEventos _ctrl = new Ctrl_PrioridadesEventos(auth);

                TblPrioridadesEventos tabla = _ctrl.Consultar(codigo_ctrl);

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

                Ctrl_PrioridadesEventos _ctrl = new Ctrl_PrioridadesEventos(auth);

                List<TblPrioridadesEventos> datos = _ctrl.Consultar();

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
        public HttpResponseMessage Consultar(short codigo, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_PrioridadesEventos _ctrl = new Ctrl_PrioridadesEventos(auth);

                TblPrioridadesEventos datos = _ctrl.Consultar(codigo);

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
                Ctrl_PrioridadesEventos _objeto = new Ctrl_PrioridadesEventos(auth);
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
                Ctrl_PrioridadesEventos _objeto = new Ctrl_PrioridadesEventos(auth);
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
        /// <param name="result">Lista de TblPrioridadesEventos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblPrioridadesEventos> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdCodigo,
                res.StrDescripcion,
                IntColor = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.IntColor).R, System.Drawing.Color.FromArgb(res.IntColor).G, System.Drawing.Color.FromArgb(res.IntColor).B, System.Drawing.Color.FromArgb(res.IntColor).A) + ")",
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblPrioridadesEventos</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblPrioridadesEventos res)
        {

            object resultado = new
            {
                res.IntIdCodigo,
                res.StrDescripcion,
                IntColor = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.IntColor).R, System.Drawing.Color.FromArgb(res.IntColor).G, System.Drawing.Color.FromArgb(res.IntColor).B, System.Drawing.Color.FromArgb(res.IntColor).A) + ")",
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region ConvertirColor
        //Se crea un objeto igual al original, pero se cambia el tipo de datos del color, para que pueda recibir el codigo del color del control de PrioridadesEventos de devextreme
        public partial class TblPrioridadesEventosJS
        {
            public int IntIdCodigo { get; set; }
            public string StrDescripcion { get; set; }
            public string IntColor { get; set; }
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
    }

}
