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
    [Route("api/Colores/{action}")]
    public class ColoresApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.Colores;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Colores };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosColores;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Colores; //Permiso administrativo
                    break;
            }
        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblColoresJS Objeto)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Colores _ctrl = new Ctrl_Colores(auth);

                TblColores tabla_real = new TblColores();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.IntOrden = Objeto.IntOrden;
                tabla_real.StrDescripcion = Objeto.StrDescripcion;
                tabla_real.StrIdColor = Objeto.StrIdColor.Trim();

                if (Objeto.Color == null)
                {
                    Objeto.Color = "rgba(255, 255, 255, 1)";
                }

                var color = validarColor(Objeto.Color);
                var rr = Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.Color = d;

                //Guardamos registro
                TblColores tabla = _ctrl.Insertar(tabla_real);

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
        public HttpResponseMessage Actualizar(TblColoresJS Objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Colores _ctrl = new Ctrl_Colores(auth);

                TblColores tabla_real = new TblColores();

                tabla_real.IdSeguridad = Objeto.IdSeguridad;
                tabla_real.IntOrden = Objeto.IntOrden;
                tabla_real.StrDescripcion = Objeto.StrDescripcion;
                tabla_real.StrIdColor = Objeto.StrIdColor;

                var color = validarColor(Objeto.Color);
                var rr = Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.Color = d;

                TblColores tabla = _ctrl.Actualizar(tabla_real);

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
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Colores _ctrl = new Ctrl_Colores(auth);

                TblColores tabla = _ctrl.Consultar(codigo_ctrl);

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
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el color porque ya se encuentra asociado");
                    }
                }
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Colores _ctrl = new Ctrl_Colores(auth);

                List<TblColores> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Colores _objeto = new Ctrl_Colores(auth);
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Colores _objeto = new Ctrl_Colores(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblColores</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblColores> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdColor,
                res.StrDescripcion,
                res.IdSeguridad,
                Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.Color).R, System.Drawing.Color.FromArgb(res.Color).G, System.Drawing.Color.FromArgb(res.Color).B, System.Drawing.Color.FromArgb(res.Color).A) + ")",
                res.IntOrden,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblColores</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblColores res)
        {
            object resultado = new
            {
                res.StrIdColor,
                res.StrDescripcion,
                res.IdSeguridad,
                Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.Color).R, System.Drawing.Color.FromArgb(res.Color).G, System.Drawing.Color.FromArgb(res.Color).B, System.Drawing.Color.FromArgb(res.Color).A) + ")",
                res.IntOrden,
            };

            return resultado;
        }

        #endregion

        #region ConvertirColor
        //Se crea un objeto igual al original, pero se cambia el tipo de datos del color, para que pueda recibir el codigo del color del control de colores de devextreme
        public partial class TblColoresJS
        {
            public string StrIdColor { get; set; }
            public string StrDescripcion { get; set; }
            public System.Guid IdSeguridad { get; set; }
            public string Color { get; set; }
            public int IntOrden { get; set; }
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
        [Route("Api/Colores/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del Color es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Colores ctrl_Colores = new Ctrl_Colores(auth);
                List<TblColores> datos = ctrl_Colores.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Color> resultado = (from item in datos select HGIData.HGIServiciosWeb.Color.Convertir(item)).ToList();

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
