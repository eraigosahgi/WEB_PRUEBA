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
using System.IO;
using HGICtrlCrm;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Areas/{action}")]
    public class AreasApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmAreas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Areas };



        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblAreas Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Areas _ctrl = new Ctrl_Areas(auth);



                //Guardamos registro
                TblAreas tabla = _ctrl.Insertar(Objeto);

                List<TblAgendaEstados> estados = new List<TblAgendaEstados>
                {
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 0, StrNombre = "Clasificación 0", StrValor = -12714204 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 1, StrNombre = "Clasificación 1", StrValor = -9743392 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 2, StrNombre = "Clasificación 2", StrValor = -8355840 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 3, StrNombre = "Clasificación 3", StrValor = -16711809 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 4, StrNombre = "Clasificación 4", StrValor = -16777216 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 5, StrNombre = "Clasificación 5", StrValor = -16744448 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 6, StrNombre = "Clasificación 6", StrValor = -256 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 7, StrNombre = "Clasificación 7", StrValor = -3318692 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 8, StrNombre = "Clasificación 8", StrValor = -6703919 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 9, StrNombre = "Clasificación 9", StrValor = -12366252 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 1, IntCodigo = 10, StrNombre = "Clasificación 10", StrValor = -16114131 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 0, StrNombre = "Estado 0", StrValor = -37794 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 1, StrNombre = "Estado 1", StrValor = -16727872 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 2, StrNombre = "Estado 2", StrValor = -4128769 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 3, StrNombre = "Estado 3", StrValor = -4144897 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 4, StrNombre = "Estado 4", StrValor = -64 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 5, StrNombre = "Estado 5", StrValor = -1 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 6, StrNombre = "Estado 6", StrValor = -4194304 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 7, StrNombre = "Estado 7", StrValor = -16760832 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 8, StrNombre = "Estado 8", StrValor = -16728064 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 9, StrNombre = "Estado 9", StrValor = -8388480 },
                    new TblAgendaEstados { StrIdArea = tabla.StrIdArea, IntTipo = 2, IntCodigo = 10, StrNombre = "Estado 10", StrValor = -2039584 },

                };

                Ctrl_AgendaEstados _ctrlAgendaEstados = new Ctrl_AgendaEstados(auth);

                foreach (var estado in estados)
                {
                    _ctrlAgendaEstados.Insertar(estado);
                }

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
        public HttpResponseMessage Actualizar(TblAreas Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Areas _ctrl = new Ctrl_Areas(auth);

                TblAreas tabla = _ctrl.Actualizar(Objeto);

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

        #region Subir Foto
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Areas/SubirLogo")]
        public HttpResponseMessage SubirLogo(string StrIdArea)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                if (StrIdArea == "")
                {
                    throw new ApplicationException("Debe seleccionar el logo");
                }

                byte[] bytes = null;

                var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

                if (file != null && file.ContentLength > 0)
                {
                    HGICtrlCrm.Ctrl_Areas _area = new HGICtrlCrm.Ctrl_Areas(auth);

                    using (var stream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(stream);
                        bytes = stream.ToArray();
                    }

                    TblAreas Area = _area.ActualizarLogo(StrIdArea, bytes);

                }
                else
                {
                    throw new ApplicationException("Debe seleccionar el logo");
                }

                string Resultado = Convert.ToBase64String(bytes);


                return Request.CreateResponse(HttpStatusCode.OK, Resultado);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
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

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Areas _ctrl = new Ctrl_Areas(auth);

                TblAreas tabla = _ctrl.Consultar(codigo_ctrl);

                Ctrl_AgendaEstados _ctrlAgendaEstados = new Ctrl_AgendaEstados(auth);

                List<TblAgendaEstados> estadosRelacionados = _ctrlAgendaEstados.ConsultarArea(tabla.StrIdArea);

                foreach (var estado in estadosRelacionados)
                {
                    _ctrlAgendaEstados.EliminarRelacionados(estado);
                }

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

                Ctrl_Areas _ctrl = new Ctrl_Areas(auth);

                List<TblAreas> datos = _ctrl.Consultar();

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
        [Route("api/Areas/ConsultarImagen")]
        public HttpResponseMessage ConsultarImagen(string StrIdArea)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlCrm.Ctrl_Areas _area = new HGICtrlCrm.Ctrl_Areas(auth);

                TblAreas Area = _area.Consultar(StrIdArea);

                var resultado = new
                {
                    FotoArea = (Area.FotoArea != null) ? Convert.ToBase64String(Area.FotoArea) : ""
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
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Areas _objeto = new Ctrl_Areas(auth);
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
                Ctrl_Areas _objeto = new Ctrl_Areas(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de los Vendedores con paginación.
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
        [HttpGet]
        [Route("api/Areas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlCrm.Ctrl_Areas _areas = new HGICtrlCrm.Ctrl_Areas(auth);

                var resultado = _areas.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de los Vendedores sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Areas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlCrm.Ctrl_Areas _areas = new HGICtrlCrm.Ctrl_Areas(auth);

                var resultado = _areas.Obtener(loadOptions);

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
        /// <param name="result">Lista de TblAreas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblAreas> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdArea,
                res.StrDescripcion,
                res.DatHoraInicio,
                res.DatHoraFinal,
                res.IntDiasLaborales,
                res.BitRecordarCitas,
                res.IntRecordarCitasAntes,
                res.BitMostrarFotosAgenda,
                res.BitCargarFestivos,
                res.FotoArea,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblAreas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblAreas res)
        {

            object resultado = new
            {
                res.StrIdArea,
                res.StrDescripcion,
                res.DatHoraInicio,
                res.DatHoraFinal,
                res.IntDiasLaborales,
                res.BitRecordarCitas,
                res.IntRecordarCitasAntes,
                res.BitMostrarFotosAgenda,
                res.BitCargarFestivos,
                res.FotoArea,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Areas/Obtener")]
        public HttpResponseMessage Obtener(string codigo_area, bool foto_area)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de la Área es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Areas ctrl_Areas = new Ctrl_Areas(auth);
                List<TblAreas> datos = ctrl_Areas.ConsultarLista(codigo_area);

                Area area_objeto = new Area();
                List<HGIData.HGIServiciosWeb.Area> resultado = (from item in datos select area_objeto.Convertir(item)).ToList();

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
        [Route("Api/Areas/ObtenerDetallada")]
        public HttpResponseMessage ObtenerDetallada(string codigo_area, bool foto_area)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_area))
                    throw new Exception("El Código de la Área es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Areas ctrl_Areas = new Ctrl_Areas(auth);
                List<AreaDetallada> datos = ctrl_Areas.ConsultaDetallada(codigo_area);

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
