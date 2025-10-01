using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Native.Sql;
using DevExpress.DataAccess.Sql;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Perfiles;
using HGICtrlGeneral.Reportes;
using HGICtrlGeneral.Usuarios;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Http;
using System.Xml.Linq;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Reportes
{

    public static class SqlHelpers
    {
        public static string RemoveTopLevelOrderBy(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql)) return sql;

            int depth = 0;
            bool inSq = false;         // 'string'
            bool inDq = false;         // "ident" (quoted_identifier ON)
            bool inBr = false;         // [ident]
            bool inLineCmt = false;    // -- ...
            bool inBlockCmt = false;   // /* ... */
            int lastTopLevelOrderBy = -1;

            for (int i = 0; i < sql.Length; i++)
            {
                char c = sql[i];
                char next = i + 1 < sql.Length ? sql[i + 1] : '\0';

                // Comentarios
                if (!inSq && !inDq && !inBr && !inBlockCmt && !inLineCmt && c == '/' && next == '*')
                { inBlockCmt = true; i++; continue; }
                if (inBlockCmt)
                { if (c == '*' && next == '/') { inBlockCmt = false; i++; } continue; }

                if (!inSq && !inDq && !inBr && !inBlockCmt && !inLineCmt && c == '-' && next == '-')
                { inLineCmt = true; i++; continue; }
                if (inLineCmt)
                { if (c == '\n' || c == '\r') inLineCmt = false; continue; }

                // Literales / identificadores entre corchetes
                if (!inDq && !inBr && c == '\'')
                {
                    if (inSq)
                    { // manejar escape ''
                        if (next == '\'') { i++; continue; }
                        inSq = false;
                    }
                    else inSq = true;
                    continue;
                }
                if (!inSq && !inBr && c == '"')
                { inDq = !inDq; continue; }
                if (!inSq && !inDq && c == '[')
                { inBr = true; continue; }
                if (inBr && c == ']')
                { inBr = false; continue; }
                if (inSq || inDq || inBr) continue;

                // Paréntesis (solo si no estamos en string/comentario)
                if (c == '(') { depth++; continue; }
                if (c == ')') { depth = Math.Max(0, depth - 1); continue; }

                // Detectar "ORDER BY" en nivel 0
                if (depth == 0)
                {
                    int j;
                    if ((c == 'o' || c == 'O') &&
                        IsWordAt(sql, i, "ORDER") &&
                        SkipWs(sql, i + 5, out j) &&
                        IsWordAt(sql, j, "BY") &&
                        IsWordBoundary(sql, i - 1) &&
                        IsWordBoundary(sql, j + 2))
                    {
                        // guardamos el ÚLTIMO order by top-level
                        lastTopLevelOrderBy = i;
                    }
                }
            }

            if (lastTopLevelOrderBy >= 0)
            {
                // Cortamos desde ese ORDER BY hasta el final (suele ser lo último del SELECT)
                return sql.Substring(0, lastTopLevelOrderBy).TrimEnd();
            }

            return sql;
        }

        // helpers

        private static bool IsWordAt(string s, int pos, string word)
        {
            if (pos < 0 || pos + word.Length > s.Length) return false;
            for (int k = 0; k < word.Length; k++)
            {
                char a = s[pos + k], b = word[k];
                if (a == b) continue;
                if (a >= 'A' && a <= 'Z') a = (char)(a + 32);
                if (b >= 'A' && b <= 'Z') b = (char)(b + 32);
                if (a != b) return false;
            }
            return true;
        }

        private static bool SkipWs(string s, int pos, out int nextNonWs)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            nextNonWs = pos;
            return pos < s.Length;
        }

        private static bool IsWordBoundary(string s, int pos)
        {
            if (pos < 0 || pos >= s.Length) return true;
            return !char.IsLetterOrDigit(s[pos]) && s[pos] != '_';
        }
    }

    // Move the StringExtensions class to the top level of the file, outside of the ReportesController class.  
    public static class StringExtensions
    {
        /// <summary>  
        /// Indents each line of the given string by the specified number of spaces.  
        /// </summary>  
        /// <param name="input">The input string to be indented.</param>  
        /// <param name="spaces">The number of spaces to indent each line.</param>  
        /// <returns>The indented string.</returns>  
        public static string Indent(this string input, int spaces)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            var indentation = new string(' ', spaces);
            return string.Join("\n", input.Split('\n').Select(line => indentation + line));
        }
    }

    public class ReportesController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Reportes;


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsReportes;             //Permiso WMS
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmReportes;             //Permiso CRM
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosReportes;             //Permiso POS
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomReportes;             //Permiso Nomina
                    break;
                case 24:
                    CodigoOpcion = CodigosPermisos.ConReportes;             //Permiso Contabilidad
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Reportes;                //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Reportes/Insertar")]
        public HttpResponseMessage Insertar(TblReportes reportes)
        {

            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();// ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                reportes.IdSeguridad = Guid.NewGuid();
                reportes.Aplicacion = 0;
                reportes.StrGrupo = "0";
                reportes.StrSubGrupo = "0";
                //reportes.Activado = 1;

                Ctrl_Reportes _reporte = new Ctrl_Reportes(auth);

                //Guardamos registro
                TblReportes t_reporte = _reporte.Insertar(reportes);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    Ingresar = true,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = new
                    {
                        t_reporte.IdSeguridad,
                        t_reporte.StrIdReporte,
                        t_reporte.StrDescripcion,
                        t_reporte.StrReporte,
                        t_reporte.Activado,
                        t_reporte.IntTipoFiltro,
                        t_reporte.IntEdicion,
                        t_reporte.Aplicacion,
                        t_reporte.StrGrupo,
                        t_reporte.StrSubGrupo
                    }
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
        [Route("api/Reportes/Actualizar")]
        public HttpResponseMessage Actualizar(TblReportes reportes)
        {

            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();// ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Reportes _reporte = new Ctrl_Reportes(auth);


                var datos = _reporte.Consultar(reportes.StrIdReporte);

                datos.Aplicacion = 0;
                datos.StrGrupo = "0";
                datos.StrSubGrupo = "0";
                datos.StrDescripcion = reportes.StrDescripcion;
                datos.Activado = reportes.Activado;
                datos.IntTipoFiltro = reportes.IntTipoFiltro;
                datos.IntEdicion = reportes.IntEdicion;


                //Actualizamos el  registro
                TblReportes t_reporte = _reporte.Actualizar(datos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    Ingresar = true,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = new
                    {
                        t_reporte.IdSeguridad,
                        t_reporte.StrIdReporte,
                        t_reporte.StrDescripcion,
                        t_reporte.StrReporte,
                        t_reporte.Activado,
                        t_reporte.IntTipoFiltro,
                        t_reporte.Aplicacion,
                        t_reporte.StrGrupo,
                        t_reporte.StrSubGrupo,
                        t_reporte.IntEdicion
                    }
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

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Reportes/Eliminar")]
        public HttpResponseMessage Eliminar(string reporte)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();// ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ReportesAplicacion _reporte_a = new Ctrl_ReportesAplicacion(auth);
                var t_reporte_a = _reporte_a.Consultar(reporte);
                ///Eliminamos las aplicaciones de este origen
                foreach (var item in t_reporte_a)
                {
                    _reporte_a.Delete(item);
                }

                Ctrl_ReportesCampos _reporte_c = new Ctrl_ReportesCampos(auth);
                var t_reporte_c = _reporte_c.Consultar(reporte);
                ///Eliminamos los campos
                foreach (var item in t_reporte_c)
                {
                    _reporte_c.Delete(item);
                }

                Ctrl_PlantillasReportes _plantillas = new Ctrl_PlantillasReportes(auth);
                var plantillas = _plantillas.Consultar(reporte);
                ///Eliminamos las plantillas asociadas al origen
                foreach (var item in plantillas)
                {
                    _plantillas.Delete(item);
                }


                //Eliminamos el Origen de datos(Reporte)
                Ctrl_Reportes _reporte = new Ctrl_Reportes(auth);
                var datos = _reporte.Consultar(reporte);
                TblReportes t_reporte = _reporte.Eliminar(datos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    Ingresar = true,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = new
                    {
                        t_reporte.IdSeguridad,
                        t_reporte.StrIdReporte,
                        t_reporte.StrDescripcion,
                        t_reporte.StrReporte,
                        t_reporte.Activado,
                        t_reporte.IntTipoFiltro,
                        t_reporte.IntEdicion,
                        t_reporte.Aplicacion,
                        t_reporte.StrGrupo,
                        t_reporte.StrSubGrupo
                    }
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

        #region Consultar
        /// <summary>
        /// Consulta los grupos de reportes segun el aplicativo
        /// </summary>
        /// <param name="aplicativo"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/ConsultarGruposReportes")]
        public HttpResponseMessage ConsultarGruposReportes(string aplicativo)
        {
            try
            {

                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

                Ctrl_Opciones _opciones = new Ctrl_Opciones(autenticacion);

                string padre;

                switch (aplicativo)
                {
                    case "23":
                        padre = "23500";
                        break;
                    case "24":
                        padre = "24500";
                        break;
                    case "25":
                        padre = "25500";
                        break;
                    case "26":
                        padre = "26500";
                        break;
                    case "27":
                        padre = "27500";
                        break;
                    case "28":
                        padre = "28500";
                        break;
                    default:
                        padre = "";
                        break;
                }

                var grupos = _opciones.ConsultarXPadre(padre);

                Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(autenticacion);

                List<TblOpciones> grupos_permiso = new List<TblOpciones>();

                foreach (var item in grupos)
                {
                    List<PermisoUsuario> response = ctrl_permisos.ConsultarPorCodigoReportes(autenticacion.App_Usuario, item.IdOpcion).ToList();

                    if (response[0].Activado == true)
                    {
                        grupos_permiso.Add(item);
                    }
                }

                var resultado = grupos_permiso.Select(d => new
                {
                    d.Aplicacion,
                    d.OpcionPadre,
                    d.IdOpcion,
                    d.Descripcion
                });

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Consulta los subgrupos de reportes segun el grupo
        /// </summary>
        /// <param name="aplicativo"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/ConsultarSubgruposReportes")]
        public HttpResponseMessage ConsultarSubgruposReportes(string grupo)
        {
            try
            {

                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

                Ctrl_Opciones _opciones = new Ctrl_Opciones(autenticacion);

                var subgrupos = _opciones.ConsultarXPadre(grupo);

                Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(autenticacion);

                List<TblOpciones> subgrupos_permiso = new List<TblOpciones>();

                foreach (var item in subgrupos)
                {
                    List<PermisoUsuario> response = ctrl_permisos.ConsultarPorCodigoReportes(autenticacion.App_Usuario, item.IdOpcion).ToList();

                    if (response[0].Activado == true)
                    {
                        subgrupos_permiso.Add(item);
                    }
                }

                var resultado = subgrupos_permiso.Select(d => new
                {
                    d.Aplicacion,
                    d.OpcionPadre,
                    d.IdOpcion,
                    d.Descripcion
                });

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        //Local
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/ConsultarOrigen")]
        public HttpResponseMessage ConsultarOrigen(string origen)
        {
            try
            {
                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

                string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                object obj_retorno;
                //Validamos si el usuario tiene perfil administrador, pero solo en la edicion de happgi plus,
                //En la edicion erp web sabemos que debe tener permisos, sin importar el perfil
                //En la edición de happgi Lite, no tiene permisos para crear plantillas
                bool administrador = false;
                //Validamos si es happgi Plus
                if (autenticacion.App_Edicion_Codigo == 1)
                {
                    Ctrl_UsuariosPerfil ctrl = new Ctrl_UsuariosPerfil(autenticacion);
                    var datos = ctrl.ConsultarPerfilUsuario(autenticacion.App_Usuario, "01");

                    if (datos != null)
                    {
                        administrador = true;
                    }
                }


                Cl_ClienteRest<object> cliente_rest = new Cl_ClienteRest<object>(string.Format("{0}/api/Reportes/ConsultarOrigenCentralizado?origen={1}&edicion={2}&empresa_identificacion={3}&administrador={4}", reporte_url, origen, autenticacion.App_Edicion_Codigo, reporte_empresa_identificacion, administrador), 1, "");
                try
                {
                    obj_retorno = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (obj_retorno == null)
                    throw new ApplicationException("Error en la respuesta de ");

                return Request.CreateResponse(HttpStatusCode.OK, obj_retorno);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
        //Centralizado
        [AllowAnonymous]
        [HttpGet]
        [Route("api/Reportes/ConsultarOrigenCentralizado")]
        public HttpResponseMessage ConsultarOrigenCentralizado(string origen, int edicion, string empresa_identificacion = "8890", bool administrador = true)
        {

            try
            {

                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);


                var reporte = new TblReportes();


                //Validación para que desde el administrador de reportes se puedan ver los reportes inactivos
                //if (empresa_identificacion == Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion"))
                //{
                reporte = Ctrl.ConsultarXOrigen(origen);
                //}
                //else
                //{
                //    reportes = Ctrl.ConsultarActivosXSubGrupo(origen, edicion);
                //}

                //Se valida si segun la edición o el perfil del usuario, se tendran permisos para agregar nuevas plantillas
                bool permite_crear = false;
                //Si la edicion es mayor a 1, entonces es ERP Web y debe tener el permiso de crear plantillas
                if (edicion > 1)
                {
                    permite_crear = true;
                }
                //Si es happgi plus, pero tiene perfil 01 administrador, entonces puede crear plantillas
                if (edicion == 1 && administrador)
                {
                    permite_crear = true;
                }

                var resultado = new
                {
                    Ingresar = permite_crear,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = new
                    {
                        reporte.IdSeguridad,
                        reporte.StrIdReporte,
                        reporte.StrDescripcion,
                        reporte.StrReporte,
                        Activado = (reporte.Activado == 1) ? true : false,
                        reporte.IntTipoFiltro
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        ////Local
        //[JwtAuthentication]
        //[HttpGet]
        //[Route("api/Reportes/ConsultarReportesXSubGrupo")]
        //public HttpResponseMessage ConsultarReportesXSubGrupo(string sub_grupo)
        //{
        //    try
        //    {
        //        ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

        //        string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");

        //        string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

        //        object obj_retorno;
        //        //Validamos si el usuario tiene perfil administrador, pero solo en la edicion de happgi plus,
        //        //En la edicion erp web sabemos que debe tener permisos, sin importar el perfil
        //        //En la edición de happgi Lite, no tiene permisos para crear plantillas
        //        bool administrador = false;
        //        //Validamos si es happgi Plus
        //        if (autenticacion.App_Edicion_Codigo == 1)
        //        {
        //            Ctrl_UsuariosPerfil ctrl = new Ctrl_UsuariosPerfil(autenticacion);
        //            var datos = ctrl.ConsultarPerfilUsuario(autenticacion.App_Usuario, "01");

        //            if (datos != null)
        //            {
        //                administrador = true;
        //            }
        //        }


        //        Cl_ClienteRest<object> cliente_rest = new Cl_ClienteRest<object>(string.Format("{0}/api/Reportes/ConsultarListaReportesXSubGrupo?sub_grupo={1}&edicion={2}&empresa_identificacion={3}&administrador={4}", reporte_url, sub_grupo, autenticacion.App_Edicion_Codigo, reporte_empresa_identificacion, administrador), 1, "");
        //        try
        //        {
        //            obj_retorno = cliente_rest.GET();
        //        }
        //        catch (Exception ex)
        //        {
        //            var cod = cliente_rest.CodHttp;
        //            throw new ApplicationException(ex.Message, ex.InnerException);
        //        }

        //        if (obj_retorno == null)
        //            throw new ApplicationException("Error en la respuesta de ");

        //        return Request.CreateResponse(HttpStatusCode.OK, obj_retorno);

        //    }
        //    catch (Exception e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }
        //}
        ////Centralizado
        //[AllowAnonymous]
        //[HttpGet]
        //[Route("api/Reportes/ConsultarListaReportesXSubGrupo")]
        //public HttpResponseMessage ConsultarListaReportesXSubGrupo(string sub_grupo, int edicion, string empresa_identificacion = "8890", bool administrador = true)
        //{

        //    try
        //    {

        //        //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
        //        ModeloAutenticacion auth = ObtenerModeloReportes();

        //        Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);


        //        var reportes = new List<TblReportes>();


        //        //Validación para que desde el administrador de reportes se puedan ver los reportes inactivos
        //        if (empresa_identificacion == Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion"))
        //        {
        //            reportes = Ctrl.ConsultarXSubGrupo(sub_grupo, edicion);
        //        }
        //        else
        //        {
        //            reportes = Ctrl.ConsultarActivosXSubGrupo(sub_grupo, edicion);
        //        }

        //        //Se valida si segun la edición o el perfil del usuario, se tendran permisos para agregar nuevas plantillas
        //        bool permite_crear = false;
        //        //Si la edicion es mayor a 1, entonces es ERP Web y debe tener el permiso de crear plantillas
        //        if (edicion > 1)
        //        {
        //            permite_crear = true;
        //        }
        //        //Si es happgi plus, pero tiene perfil 01 administrador, entonces puede crear plantillas
        //        if (edicion == 1 && administrador)
        //        {
        //            permite_crear = true;
        //        }

        //        var resultado = new
        //        {
        //            Ingresar = permite_crear,
        //            Editar = true,
        //            Eliminar = true,
        //            Imprimir = true,
        //            Datos = reportes.Select(d => new
        //            {
        //                d.IdSeguridad,
        //                d.StrIdReporte,
        //                d.StrDescripcion,
        //                d.StrReporte,
        //                Activado = (d.Activado == 1) ? true : false,
        //                d.IntTipoFiltro
        //            })
        //        };

        //        return Request.CreateResponse(HttpStatusCode.OK, resultado);

        //    }
        //    catch (Exception e)
        //    {
        //        //Aqui debemos colocar el objeto con el que se va a responder
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //    }
        //}


        //TEMPORAL MIENTRAS SE PUBLICA TODO
        [AllowAnonymous]
        [HttpGet]
        [Route("api/Reportes/ConsultarListaReportesXSubGrupo")]
        public HttpResponseMessage ConsultarListaReportesXSubGrupo(string sub_grupo, string empresa_identificacion = "8890")
        {

            try
            {

                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);


                var reportes = new List<TblReportes>();


                //Validación para que desde el administrador de reportes se puedan ver los reportes inactivos
                if (empresa_identificacion == Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion"))
                {
                    reportes = Ctrl.ConsultarXSubGrupo(sub_grupo, 3);
                }
                else
                {
                    reportes = Ctrl.ConsultarActivosXSubGrupo(sub_grupo, 3);
                }

                var resultado = new
                {
                    Ingresar = true,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = reportes.Select(d => new
                    {
                        d.IdSeguridad,
                        d.StrIdReporte,
                        d.StrDescripcion,
                        d.StrReporte,
                        Activado = (d.Activado == 1) ? true : false,
                        d.IntTipoFiltro
                    })
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }




        //Este metodo es el que llama cualquier usuario desde su servicio, y este llama a ConsultarListaReportes, que es el centralizado que es anonimo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/ConsultarReportes")]
        public HttpResponseMessage ConsultarReportes()
        {
            try
            {
                string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                object obj_retorno;

                Cl_ClienteRest<object> cliente_rest = new Cl_ClienteRest<object>(string.Format("{0}/api/Reportes/ConsultarListaReportes?empresa_identificacion=" + reporte_empresa_identificacion, reporte_url), 1, "");
                try
                {
                    obj_retorno = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (obj_retorno == null)
                    throw new ApplicationException("Error en la respuesta de ");

                return Request.CreateResponse(HttpStatusCode.OK, obj_retorno);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("api/Reportes/ConsultarListaReportes")]
        public HttpResponseMessage ConsultarListaReportes(string empresa_identificacion = "8890")
        {

            try
            {

                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);


                var reportes = new List<TblReportes>();

                if (empresa_identificacion == Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion"))
                {
                    reportes = Ctrl.Consultar();
                }
                else
                {
                    reportes = Ctrl.ConsultarActivos();
                }



                var resultado = new
                {
                    Ingresar = true,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = reportes.Select(d => new
                    {
                        d.IdSeguridad,
                        d.StrIdReporte,
                        d.StrDescripcion,
                        d.StrReporte,
                        Activado = (d.Activado == 1) ? true : false,
                        d.IntTipoFiltro,
                        d.Aplicacion,
                        d.StrGrupo,
                        d.StrSubGrupo
                    })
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
        [HttpGet]
        [Route("api/Reportes/ConsultarReportesTodos")]
        public HttpResponseMessage ConsultarReportesTodos()
        {
            try
            {

                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);
                var reportes = Ctrl.Consultar();


                var resultado = new
                {
                    Ingresar = true,
                    Editar = true,
                    Eliminar = true,
                    Imprimir = true,
                    Datos = reportes.Select(d => new
                    {
                        d.IdSeguridad,
                        d.Aplicacion,
                        d.StrGrupo,
                        d.StrSubGrupo,
                        d.StrIdReporte,
                        d.StrDescripcion,
                        d.StrReporte,
                        d.IntEdicion,
                        Activado = (d.Activado == 1) ? true : false,
                        d.IntTipoFiltro
                    })
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        //Centralizado
        [AllowAnonymous]
        [HttpGet]
        [Route("api/Reportes/ConsultarStrReporte")]
        public HttpResponseMessage ConsultarStrReporte(string reporte)
        {

            try
            {

                ModeloAutenticacion auth = ObtenerModeloReportes();

                var resultado = string.Empty;

                Ctrl_Reportes _ctrl = new Ctrl_Reportes(auth);
                string script_sql = _ctrl.Consultar(reporte).StrReporte;

                return Request.CreateResponse(HttpStatusCode.OK, script_sql);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        public class OrdenColumna
        {
            public string Field { get; set; }
            public string SortOrder { get; set; } // "asc" o "desc"
            public int? GroupIndex { get; set; }  // null si no agrupa
        }


        public static string ExtractAliasSimple(string sqlExpression)
        {

            if (!sqlExpression.ToUpper().Contains(" AS "))
            {
                return sqlExpression;
            }
            // Buscar la posición de 'AS' (ignorando mayúsculas/minúsculas)
            int asIndex = sqlExpression.ToLower().IndexOf(") as");
            if (asIndex == -1) return sqlExpression;

            // Extraer el texto después de 'AS' y limpiar espacios
            string afterAs = sqlExpression.Substring(asIndex + 4).Trim();

            // Tomar la primera palabra después de 'AS' como alias (hasta coma o fin de línea)
            int endIndex = afterAs.IndexOfAny(new char[] { ',', '\n', '\r' });
            if (endIndex == -1) endIndex = afterAs.Length;

            return afterAs.Substring(0, endIndex).Trim();
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/ConsultarPag")]
        public async Task<HttpResponseMessage> ConsultarPag(string parametros, string tipo_fecha, DateTime fecha_desde, DateTime fecha_hasta, string reporte, bool visor_gerencial = false, string groupby = "", int desde = 1, int cantidad = 20)
        {

            string nit_cliente = string.Empty;
            try
            {

                //groupby = "[{'field':'TransaccionIDD','groupIndex':0},{'field':'TerceroIDD','groupIndex':1}]";

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                nit_cliente = auth.Empresa_Identificacion;

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                string script_sql;

                Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/Reportes/ConsultarStrReporte?reporte={1}", reporte_url, reporte), 1, "");
                try
                {
                    script_sql = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (script_sql == null)
                    throw new ApplicationException("Este reporte aún no tiene origen de datos configurados");


                if (string.IsNullOrEmpty(script_sql))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Este reporte aún no tiene origen de datos configurados");
                }

                MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);

                DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

                //**************************************************************               
                if (!string.IsNullOrEmpty(script_sql))
                {
                    ds.LoadFromXml(XElement.Parse(script_sql));
                    SelectQuery query = ds.Queries[0] as SelectQuery;

                    ds.Connection.Open();

                    DBSchema schema = ds.Connection.GetDBSchema();


                    string sql = query.GetSql(schema);

                    if ((sql.Contains("@FechaDesde") || (sql.Contains("@FechaHasta"))) && tipo_fecha == "Ninguno")
                    {
                        throw new ApplicationException("Error 400 en la configuración de los filtros");
                    }

                    if (!string.IsNullOrEmpty(parametros))
                    {
                        parametros = parametros.Replace(",and,", "º");
                        var param = parametros.Split('º');

                        try
                        {
                            foreach (string item in param)
                            {
                                if (!string.IsNullOrEmpty(item) && item != "null")
                                {
                                    var datos = item.Split(',');
                                    string nombre_parametro = datos[0].ToString();
                                    string operador_logico = datos[1].ToString();
                                    string valor_parametro = datos[2].ToString();
                                    string valor_parametro2 = string.Empty;

                                    try
                                    {
                                        if (datos.Length == 4)
                                        {
                                            valor_parametro2 = datos[3].ToString();
                                        }
                                    }
                                    catch (Exception)
                                    { }

                                    sql = RetornarScriptConParametros(sql, query.Parameters, nombre_parametro, valor_parametro, operador_logico, valor_parametro2);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string ee = ex.Message;
                        }
                    }


                    sql = RetornarScriptSinParametros(sql, query.Parameters, auth, tipo_fecha, fecha_desde, fecha_hasta);

                    ds.Connection.Close();

                    //Obtenemos los campos calculados                    
                    List<TblReportesCampos> lista_campos = new List<TblReportesCampos>();
                    ///
                    try
                    {
                        var cliente_rest2 = new Cl_ClienteRest<List<TblReportesCampos>>(string.Format("{0}/api/Reportes/ConsultarCamposCalculados?reporte={1}", reporte_url, reporte), 1, "");
                        try
                        {
                            lista_campos = cliente_rest2.GET();
                        }
                        catch (Exception ex)
                        {
                            var cod = cliente_rest2.CodHttp;
                            throw new ApplicationException(ex.Message, ex.InnerException);
                        }
                    }
                    catch (Exception)
                    {

                    }


                    //Obtenemos los campos con operacion, como SUM, MAX, COUNT 
                    List<TblReportesCampos> lista_campos_op = new List<TblReportesCampos>();
                    ///
                    try
                    {
                        var cliente_rest2 = new Cl_ClienteRest<List<TblReportesCampos>>(string.Format("{0}/api/Reportes/ConsultarCamposConOperacion?reporte={1}", reporte_url, reporte), 1, "");
                        try
                        {
                            lista_campos_op = cliente_rest2.GET();
                        }
                        catch (Exception ex)
                        {
                            var cod = cliente_rest2.CodHttp;
                            throw new ApplicationException(ex.Message, ex.InnerException);
                        }
                    }
                    catch (Exception)
                    {

                    }


                    string lista_campos_calculados = string.Empty;
                    string sql_paginacion = string.Empty;
                    string orden_sql = string.Empty;
                    string orden_result = string.Empty;
                    ///******************************
                    // (Opcional) inyectar columnas calculadas simples en el SELECT base

                    foreach (var item in lista_campos)
                    {
                        if (!string.IsNullOrEmpty(item.StrColumna))
                            lista_campos_calculados += $"{item.StrColumna},";
                    }
                    if (!string.IsNullOrEmpty(lista_campos_calculados))
                    {
                        sql = sql.Replace("select", "select " + lista_campos_calculados);//.TrimEnd(','));
                    }

                    // Log del SQL pre-orden/agrupación
                    try
                    {
                        string mensaje_log = $"PARAMETROS: {parametros} - TIPO_FECHA: {tipo_fecha} - FECHA_DESDE: {fecha_desde} - FECH_HASTA: {fecha_hasta} - REPORTE: {reporte} - VISOR_GERENCIAL: {visor_gerencial} - SCRIPT: {sql}\r\n\r\n";
                        Utilitario.Almacenar(mensaje_log, nit_cliente, "SCRIPT_REPORTES");
                    }
                    catch { }

                    // --- 6) AGRUPACIÓN según 'orden' (groupIndex) + AGREGADOS de IntTipoCalculo
                    var ordenColumnas = new List<OrdenColumna>();
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(groupby) && !groupby.Equals("(SELECT NULL)", StringComparison.OrdinalIgnoreCase))
                            ordenColumnas = JsonConvert.DeserializeObject<List<OrdenColumna>>(groupby) ?? new List<OrdenColumna>();
                    }
                    catch { /* continuar sin orden si falla */ }


                    // Asegúrate de tener ambas listas cargadas:
                    if (ordenColumnas != null && lista_campos_op != null && ordenColumnas.Count > 0)
                    {
                        // Conjunto de columnas a remover (de lista_campos_op)
                        var columnasAEliminar = new HashSet<string>(
                            lista_campos_op
                                .Where(c => !string.IsNullOrWhiteSpace(c.StrColumna))
                                .Select(c => c.StrColumna.Trim()),
                            StringComparer.OrdinalIgnoreCase
                        );

                        // Quitar TODAS las que coincidan por nombre
                        ordenColumnas.RemoveAll(o =>
                            o != null &&
                            !string.IsNullOrWhiteSpace(o.Field) &&
                            columnasAEliminar.Contains(o.Field.Trim())
                        );
                    }



                    var groupCols = ordenColumnas
                        .Where(o => o.GroupIndex.HasValue)
                        .OrderBy(o => o.GroupIndex.Value)
                        .Select(o => o.Field)
                        .Distinct()
                        .ToList();

                    bool hayGrouping = groupCols.Any();
                    var sb = new StringBuilder();

                    // Start with SET DATEFORMAT
                    sb.AppendLine("SET DATEFORMAT ymd;");

                    // Add WITH clause if grouping is needed
                    if (hayGrouping)
                    {

                        //var orderByTail = Regex.Match(sql, @"\border\s+by\b[\s\S]*$", RegexOptions.IgnoreCase);
                        //sql = orderByTail.Success ? sql.Substring(0, orderByTail.Index).TrimEnd() : sql;

                        sql = SqlHelpers.RemoveTopLevelOrderBy(sql);


                        sb.AppendLine("WITH base AS (");
                        sb.AppendLine(sql.Indent(4)); // Indent the base SQL by 4 spaces
                        sb.AppendLine(")");
                        sb.AppendLine("SELECT");

                        // Add grouped columns
                        var selectGroupCols = string.Join(",\n    ", groupCols.Select(c => $"[{c}]"));
                        sb.AppendLine($"    {selectGroupCols}");


                        lista_campos.AddRange(lista_campos_op);
                        // Add aggregated columns
                        var aggSelects = new List<string>();
                        foreach (var c in lista_campos ?? new List<TblReportesCampos>())
                        {
                            if (c.IntTipoCalculo <= 0) continue;

                            string baseExpr = (c.StrColumna ?? string.Empty).Trim();
                            string aliasBase = ExtractAliasSimple(baseExpr);


                            // p.ej. "RetFte"
                            string func = (ObtenerTipoOperacion(c.IntTipoCalculo) ?? "COUNT").ToUpperInvariant();

                            // Si quieres EXACTAMENTE "SUM(RetFte) AS RetFte"
                            if (func == "COUNT" && (aliasBase == "*" || aliasBase == "1"))
                            {
                                aggSelects.Add($"COUNT(*) AS {aliasBase}");
                            }
                            else
                            {
                                aggSelects.Add($"{func}({aliasBase}) AS {aliasBase}");
                            }
                        }

                        if (aggSelects.Count == 0)
                            aggSelects.Add("COUNT(*) [COUNT_]");

                        sb.AppendLine($", {string.Join(",\n    ", aggSelects)}");
                        sb.AppendLine("FROM base");
                        sb.AppendLine($"GROUP BY {string.Join(", ", groupCols.Select(c => $"[{c}]"))}");
                    }
                    else
                    {
                        sb.AppendLine(sql); // Use the original SQL if no grouping
                    }

                    // --- 7) ORDER BY robusto
                    var orderByRegex = new Regex(@"\border\s+by\b", RegexOptions.IgnoreCase);
                    bool hasOrderBy = orderByRegex.IsMatch(sb.ToString());


                    //Si viene con group by, entonces debe quitar el order by del sql base y agregarlo al group by
                    if (hayGrouping)
                    {

                        var parts = new List<string>();
                        foreach (var g in groupCols)
                        {
                            var sort = ordenColumnas.FirstOrDefault(o => o.Field == g)?.SortOrder;
                            parts.Add($"[{g}] {(string.IsNullOrWhiteSpace(sort) ? "" : sort)}".Trim());
                        }
                        foreach (var o in ordenColumnas.Where(o => !o.GroupIndex.HasValue))
                        {
                            bool looksAlias = o.Field?.StartsWith("[") == true || o.Field?.Contains("(") == true || o.Field?.Contains(" ") == true;
                            parts.Add($"{(looksAlias ? o.Field : $"[{o.Field}]")} {(string.IsNullOrWhiteSpace(o.SortOrder) ? "" : o.SortOrder)}".Trim());
                        }
                        orden_sql = parts.Count > 0 ? $"\nORDER BY {string.Join(", ", parts)}" : "\nORDER BY (SELECT NULL)";
                    }


                    // --- 8) SQL final + paginación

                    string sql_final = $"{sb.ToString().TrimEnd()}{orden_sql}"; ;

                    if (!visor_gerencial)
                    {
                        sql_paginacion = ConvertToBase64($"{sb.ToString().TrimEnd()}{orden_sql}");

                        sql_final = $"{sb.ToString().TrimEnd()}{orden_sql}\nOFFSET ({desde} - 1) ROWS FETCH NEXT {cantidad} ROWS ONLY";
                    }




                    ///********************************

                    //Respuesta exitosa
                    if (visor_gerencial)
                    {
                        DataTable resultTablev = ConsultarDatos(sql_final, auth);
                        return Request.CreateResponse(HttpStatusCode.OK, resultTablev);
                    }
                    else
                    {
                        var resultTable = await GetJsonResultAsync(sql_final, auth);
                        return Request.CreateResponse(HttpStatusCode.OK, new { data = resultTable, sql = sql_paginacion, orderby = orden_result });
                    }


                }

                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron los datos para la consulta");

            }
            catch (OutOfMemoryException e)
            {
                Utilitario.Almacenar(e.Message, nit_cliente, "reportes");
                Utilitario.Almacenar(e.StackTrace, nit_cliente, "reportes");
                Utilitario.Almacenar(string.Format("parametros:{0} -tipo_fecha:{1} - fecha_desde:{2} -fecha_hasta:{3} -reporte:{4} -visor_gerencial:{5}", parametros, tipo_fecha, fecha_desde, fecha_hasta, reporte, visor_gerencial), nit_cliente, "reportes");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                Utilitario.Almacenar(e.Message, nit_cliente, "reportes");
                Utilitario.Almacenar(e.StackTrace, nit_cliente, "reportes");
                Utilitario.Almacenar(string.Format("parametros:{0} -tipo_fecha:{1} - fecha_desde:{2} -fecha_hasta:{3} -reporte:{4} -visor_gerencial:{5}", parametros, tipo_fecha, fecha_desde, fecha_hasta, reporte, visor_gerencial), nit_cliente, "reportes");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        static string ConvertToBase64(string input)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input); // Convertir a bytes
            return Convert.ToBase64String(bytes); // Codificar en Base64
        }

        static string ConvertFromBase64(string base64Input)
        {
            byte[] bytes = Convert.FromBase64String(base64Input);
            return Encoding.UTF8.GetString(bytes);
        }


        public class ConsultaSoloPagRequest
        {
            public string Sql { get; set; }
            public string Orden { get; set; }
            public int Desde { get; set; }
            public int Cantidad { get; set; }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Reportes/ConsultarSoloPag")]
        public async Task<HttpResponseMessage> ConsultarSoloPag([FromBody] ConsultaSoloPagRequest request)
        {
            string sql = request.Sql;

            string orden = request.Orden;

            int desde = request.Desde;
            int cantidad = request.Cantidad;

            string nit_cliente = string.Empty;
            try
            {
                //ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                nit_cliente = auth.Empresa_Identificacion;

                sql = ConvertFromBase64(sql);

                sql += (string.Format(@"  {2} 
                                OFFSET ({0} - 1) ROWS 
                                FETCH NEXT {1} ROWS ONLY", desde, cantidad, orden));
                //sql += string.Format(@" FOR JSON PATH, WITHOUT_ARRAY_WRAPPER");

                var resultTable = await GetJsonResultAsync(sql, auth);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultTable);

            }
            catch (OutOfMemoryException e)
            {
                Utilitario.Almacenar(e.Message, nit_cliente, "reportes");
                Utilitario.Almacenar(e.StackTrace, nit_cliente, "reportes");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                Utilitario.Almacenar(e.Message, nit_cliente, "reportes");
                Utilitario.Almacenar(e.StackTrace, nit_cliente, "reportes");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/Consultar")]
        public HttpResponseMessage Consultar(string parametros, string tipo_fecha, DateTime fecha_desde, DateTime fecha_hasta, string reporte, bool visor_gerencial = false)
        {

            string nit_cliente = string.Empty;
            try
            {
                //ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                nit_cliente = auth.Empresa_Identificacion;

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                string script_sql;

                Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/Reportes/ConsultarStrReporte?reporte={1}", reporte_url, reporte), 1, "");
                try
                {
                    script_sql = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (script_sql == null)
                    throw new ApplicationException("Este reporte aún no tiene origen de datos configurados");


                if (string.IsNullOrEmpty(script_sql))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Este reporte aún no tiene origen de datos configurados");
                }

                MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);

                DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

                ///***************************************************************               
                if (!string.IsNullOrEmpty(script_sql))
                {
                    ds.LoadFromXml(XElement.Parse(script_sql));
                    SelectQuery query = ds.Queries[0] as SelectQuery;

                    ds.Connection.Open();

                    DBSchema schema = ds.Connection.GetDBSchema();


                    foreach (var table in schema.Tables)
                    {
                        table.Name = table.Name + " WITH (NOLOCK)";
                    }



                    string sql = query.GetSql(schema);

                    if ((sql.Contains("@FechaDesde") || (sql.Contains("@FechaHasta"))) && tipo_fecha == "Ninguno")
                    {
                        throw new ApplicationException("Error 400 en la configuración de los filtros");
                    }

                    if (!string.IsNullOrEmpty(parametros))
                    {
                        parametros = parametros.Replace(",and,", "º");
                        var param = parametros.Split('º');

                        try
                        {
                            foreach (string item in param)
                            {
                                var datos = item.Split(',');
                                string nombre_parametro = datos[0].ToString();
                                string operador_logico = datos[1].ToString();
                                string valor_parametro = datos[2].ToString();

                                sql = RetornarScriptConParametros(sql, query.Parameters, nombre_parametro, valor_parametro);
                            }
                        }
                        catch (Exception ex)
                        {
                            string ee = ex.Message;
                        }
                    }


                    sql = RetornarScriptSinParametros(sql, query.Parameters, auth, tipo_fecha, fecha_desde, fecha_hasta);

                    ds.Connection.Close();

                    //Obtenemos los campos calculados                    
                    List<TblReportesCampos> lista_campos = new List<TblReportesCampos>();
                    ///
                    try
                    {
                        var cliente_rest2 = new Cl_ClienteRest<List<TblReportesCampos>>(string.Format("{0}/api/Reportes/ConsultarCamposCalculados?reporte={1}", reporte_url, reporte), 1, "");
                        try
                        {
                            lista_campos = cliente_rest2.GET();
                        }
                        catch (Exception ex)
                        {
                            var cod = cliente_rest2.CodHttp;
                            throw new ApplicationException(ex.Message, ex.InnerException);
                        }
                    }
                    catch (Exception)
                    {

                    }
                    ///

                    string lista_campos_calculados = string.Empty;

                    foreach (var item in lista_campos)
                    {
                        lista_campos_calculados += string.Format("{0},", item.StrColumna);
                    }

                    if (!string.IsNullOrEmpty(lista_campos_calculados))
                    {
                        sql = sql.Replace("select", "select " + lista_campos_calculados);
                    }

                    string result = string.Empty;

                    sql = "SET DATEFORMAT ymd " + sql;

                    try
                    {
                        string mensaje_log = string.Format("PARAMETROS: {0} - TIPO_FECHA: {1} - FECHA_DESDE: {2} - FECH_HASTA: {3} - REPORTE: {4} - VISOR_GERENCIAL: {5} - SCRIPT: {6} \r\n  \r\n", parametros, tipo_fecha, fecha_desde, fecha_hasta, reporte, visor_gerencial, sql);
                        Utilitario.Almacenar(mensaje_log, nit_cliente, "SCRIPT_REPORTES");
                    }
                    catch (Exception) { }




                    DataTable resultTable = ConsultarDatos(sql, auth);

                    if (visor_gerencial)
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, resultTable);
                    }
                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, resultTable);
                }

                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron los datos para la consulta");

            }
            catch (OutOfMemoryException e)
            {
                Utilitario.Almacenar(e.Message, nit_cliente, "reportes");
                Utilitario.Almacenar(e.StackTrace, nit_cliente, "reportes");
                Utilitario.Almacenar(string.Format("parametros:{0} -tipo_fecha:{1} - fecha_desde:{2} -fecha_hasta:{3} -reporte:{4} -visor_gerencial:{5}", parametros, tipo_fecha, fecha_desde, fecha_hasta, reporte, visor_gerencial), nit_cliente, "reportes");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                Utilitario.Almacenar(e.Message, nit_cliente, "reportes");
                Utilitario.Almacenar(e.StackTrace, nit_cliente, "reportes");
                Utilitario.Almacenar(string.Format("parametros:{0} -tipo_fecha:{1} - fecha_desde:{2} -fecha_hasta:{3} -reporte:{4} -visor_gerencial:{5}", parametros, tipo_fecha, fecha_desde, fecha_hasta, reporte, visor_gerencial), nit_cliente, "reportes");
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        public string ConsultarOrigenIA(string parametros, string tipo_fecha, DateTime fecha_desde, DateTime fecha_hasta, string reporte, ModeloAutenticacion auth, bool visor_gerencial = false)
        {
            string nit_cliente = string.Empty;
            try
            {
                //ActualizarPermisoAplicacion();                

                nit_cliente = auth.Empresa_Identificacion;

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                string script_sql;

                Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/Reportes/ConsultarStrReporte?reporte={1}", reporte_url, reporte), 1, "");
                try
                {
                    script_sql = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (script_sql == null)
                    throw new ApplicationException("Este reporte aún no tiene origen de datos configurados");



                MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);

                DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

                ///***************************************************************               
                if (!string.IsNullOrEmpty(script_sql))
                {
                    ds.LoadFromXml(XElement.Parse(script_sql));
                    SelectQuery query = ds.Queries[0] as SelectQuery;

                    ds.Connection.Open();

                    DBSchema schema = ds.Connection.GetDBSchema();
                    string sql = query.GetSql(schema);

                    if ((sql.Contains("@FechaDesde") || (sql.Contains("@FechaHasta"))) && tipo_fecha == "Ninguno")
                    {
                        throw new ApplicationException("Error 400 en la configuración de los filtros");
                    }

                    if (!string.IsNullOrEmpty(parametros))
                    {
                        parametros = parametros.Replace(",and,", "º");
                        var param = parametros.Split('º');

                        try
                        {
                            foreach (string item in param)
                            {
                                var datos = item.Split(',');
                                string nombre_parametro = datos[0].ToString();
                                string operador_logico = datos[1].ToString();
                                string valor_parametro = datos[2].ToString();

                                sql = RetornarScriptConParametros(sql, query.Parameters, nombre_parametro, valor_parametro);
                            }
                        }
                        catch (Exception ex)
                        {
                            string ee = ex.Message;
                        }
                    }


                    sql = RetornarScriptSinParametros(sql, query.Parameters, auth, tipo_fecha, fecha_desde, fecha_hasta);

                    ds.Connection.Close();

                    //Obtenemos los campos calculados                    
                    List<TblReportesCampos> lista_campos = new List<TblReportesCampos>();
                    ///
                    try
                    {
                        var cliente_rest2 = new Cl_ClienteRest<List<TblReportesCampos>>(string.Format("{0}/api/Reportes/ConsultarCamposCalculados?reporte={1}", reporte_url, reporte), 1, "");
                        try
                        {
                            lista_campos = cliente_rest2.GET();
                        }
                        catch (Exception ex)
                        {
                            var cod = cliente_rest2.CodHttp;
                            throw new ApplicationException(ex.Message, ex.InnerException);
                        }
                    }
                    catch (Exception)
                    {

                    }
                    ///

                    string lista_campos_calculados = string.Empty;

                    foreach (var item in lista_campos)
                    {
                        lista_campos_calculados += string.Format("{0},", item.StrColumna);
                    }

                    if (!string.IsNullOrEmpty(lista_campos_calculados))
                    {
                        sql = sql.Replace("select", "select " + lista_campos_calculados);
                    }

                    string result = string.Empty;

                    sql = "SET DATEFORMAT ymd " + sql;
                    //Respuesta exitosa
                    return sql;


                }

                return "";

            }
            catch (Exception e)
            {

                return "";
            }
        }


        public DataTable ConsultarDatos(string query, ModeloAutenticacion auth)
        {
            string connectionString = string.Format("Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;", auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Usuario);

            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    try
                    {
                        connection.Close();
                    }
                    catch (Exception)
                    { }
                    throw ex;
                }
            }

            return dataTable;
        }

        public async Task<string> ConsultarDatosJson(string query, ModeloAutenticacion auth)
        {
            string connectionString = string.Format("Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;",
                auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave);

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {

                    command.CommandTimeout = 1120; // ⏳ Aumenta el tiempo de espera a 2 minutos

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return reader.GetString(0); // Devuelve el JSON completo
                        }
                    }
                    return "[]"; // Si no hay datos, retorna un array vacío
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al ejecutar la consulta SQL: " + ex.Message);
                }
            }
        }

        public string GetJsonResult(string query, ModeloAutenticacion auth)
        {
            string connectionString = string.Format("Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;", auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Usuario);

            var results = new List<Dictionary<string, object>>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var row = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row.Add(reader.GetName(i), reader.GetValue(i));
                        }
                        results.Add(row);
                    }
                }
            }

            //return JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
            return JsonConvert.SerializeObject(results);

        }

        public async Task<object> GetJsonResultAsync(string query, ModeloAutenticacion auth)
        {
            string connectionString = string.Format(
                "Server={0};Database={1};User Id={2};Password={3};Encrypt=True;TrustServerCertificate=True;",
                auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave);

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.CommandTimeout = 180; // ⏳ Aumentar tiempo de espera para consultas grandes
                await connection.OpenAsync(); // 🔥 Abrir conexión de forma asíncrona para mejor rendimiento

                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    var results = new List<Dictionary<string, object>>();
                    int fieldCount = reader.FieldCount;
                    string[] columnNames = new string[fieldCount];

                    // ⚡️ Optimización: Obtener nombres de columnas una sola vez
                    for (int i = 0; i < fieldCount; i++)
                        columnNames[i] = reader.GetName(i);

                    while (await reader.ReadAsync()) // 🔄 Lectura asíncrona de datos
                    {
                        var row = new Dictionary<string, object>(fieldCount); // 🎯 Capacidad predefinida para optimización
                        for (int i = 0; i < fieldCount; i++)
                            row[columnNames[i]] = reader.GetValue(i) ?? DBNull.Value; // ⚡️ Evita valores nulos que puedan generar errores

                        results.Add(row);
                    }

                    return JsonConvert.SerializeObject(results, Formatting.None); // 🚀 Serialización optimizada
                }
            }
        }



        [AllowAnonymous]
        [HttpGet]
        [Route("api/Reportes/ConsultarCamposCalculados")]
        public HttpResponseMessage ConsultarCamposCalculados(string reporte)
        {

            try
            {
                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);

                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);
                List<TblReportesCampos> lista_campos = new List<TblReportesCampos>();

                lista_campos = ctrl.ConsultarCamposCalculados(reporte);

                return Request.CreateResponse(HttpStatusCode.OK, lista_campos);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("api/Reportes/ConsultarCamposConOperacion")]
        public HttpResponseMessage ConsultarCamposConOperacion(string reporte)
        {

            try
            {
                //ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_Reportes Ctrl = new Ctrl_Reportes(auth);

                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);
                List<TblReportesCampos> lista_campos = new List<TblReportesCampos>();

                lista_campos = ctrl.ConsultarCamposConOperacion(reporte);

                return Request.CreateResponse(HttpStatusCode.OK, lista_campos);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        public string RetornarScriptSinParametros(string script, List<DevExpress.DataAccess.Sql.QueryParameter> lista_parametros, ModeloAutenticacion auth, string tipo_fecha, DateTime fecha_desde, DateTime fecha_hasta)
        {

            fecha_desde = fecha_desde.Date;

            fecha_hasta = new DateTime(fecha_hasta.Year, fecha_hasta.Month, fecha_hasta.Day, 23, 59, 59, 999);

            int Periodo = 0;
            int AnioDesde = fecha_desde.Year;
            int AnioHasta = fecha_hasta.Year;

            string FechaInicio = fecha_desde.ToString(Cl_Fecha.formato_fecha_hora);
            string FechaFin = fecha_hasta.ToString(Cl_Fecha.formato_fecha_hora);



            if (tipo_fecha == "Periodo" || tipo_fecha == "AñoPeriodo")
            {


                if (auth.App_Codigo == 25)
                {
                    ///Calendario de nomina
                    Ctrl_CalendarioNom calendario = new Ctrl_CalendarioNom(auth);

                    var periodo = calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

                    Periodo = periodo.IntPeriodo;
                    AnioDesde = periodo.IntAno;
                    AnioHasta = periodo.IntAno;

                    FechaInicio = periodo.DatFechaInicial.Value.ToString(Cl_Fecha.formato_fecha_hora);

                    FechaFin = new DateTime(periodo.DatFechaFinal.Value.Year, periodo.DatFechaFinal.Value.Month, periodo.DatFechaFinal.Value.Day, 23, 59, 59, 999).ToString(Cl_Fecha.formato_fecha_hora);
                }
                else
                {

                    Ctrl_Calendario calendario = new Ctrl_Calendario(auth);

                    var periodo = calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

                    Periodo = periodo.IntPeriodo;
                    AnioDesde = periodo.IntAno;
                    AnioHasta = periodo.IntAno;

                    FechaInicio = periodo.DatFechaInicial.Value.ToString(Cl_Fecha.formato_fecha_hora);

                    FechaFin = new DateTime(periodo.DatFechaFinal.Value.Year, periodo.DatFechaFinal.Value.Month, periodo.DatFechaFinal.Value.Day, 23, 59, 59, 999).ToString(Cl_Fecha.formato_fecha_hora);
                }

            }


            if (tipo_fecha == "Años")
            {
                AnioDesde = fecha_desde.Year;
                AnioHasta = fecha_hasta.Year;
            }

            if (tipo_fecha == "Año")
            {
                AnioDesde = fecha_desde.Year;
                AnioHasta = fecha_desde.Year;
            }

            if (tipo_fecha == "Fecha")
            {
                FechaFin = new DateTime(fecha_desde.Year, fecha_desde.Month, fecha_desde.Day, 23, 59, 59, 999).ToString(Cl_Fecha.formato_fecha_hora);
            }

            foreach (DevExpress.DataAccess.Sql.QueryParameter item in lista_parametros)
            {

                if (item.Name.ToLower().ToString() == "empresa")
                {
                    script = script.Replace(string.Format("@{0}", item.Name), auth.App_Parametros.UsuarioCodigoEmpresa.ToString());
                    //break;
                }
                else
                {
                    string tipo_dato = ObtenerTipoDato((item.Type).Name);

                    switch (tipo_dato)
                    {
                        case "string":
                            script = script.Replace(string.Format("@{0}", item.Name), " '' or 1=1 ");
                            break;
                        case "date":

                            switch (item.Name.ToLower().ToString())
                            {
                                case "fechadesde":

                                    //if (tipo_fecha == "Periodo")
                                    //{
                                    //    script = script.Replace(string.Format("@{0}", item.Name), " 1=1 or '1900-01-01'");
                                    //}
                                    //else
                                    //{
                                    script = script.Replace(string.Format("@{0}", item.Name), "'" + FechaInicio + "'");
                                    //}
                                    break;
                                case "fechahasta":

                                    //if (tipo_fecha == "Periodo")
                                    //{
                                    //    script = script.Replace(string.Format("@{0}", item.Name), " '1900-01-01' or 1=1 ");
                                    //}
                                    //else
                                    //{
                                    script = script.Replace(string.Format("@{0}", item.Name), "'" + FechaFin + "'");
                                    //}
                                    break;
                                default:
                                    script = script.Replace(string.Format("@{0}", item.Name), " '' or 1=1 ");
                                    break;
                            }

                            break;
                        case "number":
                            if (item.Name.ToLower() == "periodo")
                            {
                                if (item.Name == "Periodo" && (tipo_fecha.Contains("Periodo")))
                                {
                                    script = script.Replace(string.Format("@{0}", item.Name), Periodo.ToString());
                                }
                                else
                                {
                                    script = script.Replace(string.Format("@{0}", item.Name), " 0 or 1=1 ");
                                }
                            }
                            //else
                            //{
                            //    script = script.Replace(string.Format("@{0}", item.Name), " 0 or 1=1 ");
                            //}
                            if (item.Name.ToLower() == "aniodesde")
                            {
                                script = script.Replace(string.Format("@{0}", item.Name), AnioDesde.ToString());
                            }
                            if (item.Name.ToLower() == "aniohasta")
                            {
                                script = script.Replace(string.Format("@{0}", item.Name), AnioHasta.ToString());
                            }

                            if (item.Name.ToLower() != "periodo" && item.Name.ToLower() != "aniodesde" && item.Name.ToLower() != "aniohasta")
                            {
                                script = script.Replace(string.Format("@{0}", item.Name), " 0 or 1=1 ");
                            }


                            break;
                        case "boolean":
                            script = script.Replace(string.Format("@{0}", item.Name), " 0 or 1=1 ");
                            break;
                        default:
                            break;
                    }
                }

            }

            return script;
        }

        static readonly DateTime SQL_SMALLDATETIME_MIN = new DateTime(1900, 1, 1); // límite real
        static readonly DateTime DAY_END = new DateTime(1900, 1, 1, 23, 59, 59);

        // Helper: intenta ISO 8601, "yyyy-MM-dd HH:mm:ss" y "yyyy-MM-dd"
        static bool TryParseFecha(string s, out DateTime dt)
        {
            dt = SQL_SMALLDATETIME_MIN; // fallback seguro para smalldatetime
            if (string.IsNullOrWhiteSpace(s)) return false;

            DateTimeOffset dto;
            if (DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dto))
            {
                dt = dto.LocalDateTime; // conserva hora local
                return true;
            }

            string[] formats = { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd" };
            if (DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return true;

            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
        }

        public string RetornarScriptConParametros(string script, List<DevExpress.DataAccess.Sql.QueryParameter> lista_parametros, string parametro, string valor, string operador_logio = "=", string valor2 = "")
        {

            foreach (DevExpress.DataAccess.Sql.QueryParameter item in lista_parametros)
            {

                if (parametro == item.Name)
                {
                    string tipo_dato = ObtenerTipoDato((item.Type).Name);

                    switch (tipo_dato)
                    {
                        case "string":
                            switch (operador_logio)
                            {
                                case "contains":
                                    return script.Replace(string.Format("= @{0})", parametro), string.Format("{0} '%{1}%') ", "like", valor));
                                case "notcontains":
                                    return script.Replace(string.Format("= @{0})", parametro), string.Format("{0} '%{1}%') ", " not like", valor));
                                case "startswith":
                                    return script.Replace(string.Format("= @{0})", parametro), string.Format("{0} '{1}%') ", " like", valor));
                                case "endswith":
                                    return script.Replace(string.Format("= @{0})", parametro), string.Format("{0} '%{1}') ", " like", valor));
                                default:
                                    return script.Replace(string.Format("= @{0})", parametro), string.Format("{0} '{1}') ", operador_logio, valor));
                            }

                        // ...

                        case "datetime":
                        case "date":
                            {
                                switch (operador_logio)
                                {
                                    case "between":
                                        {
                                            DateTime fechaDesde, fechaHasta;

                                            if (!TryParseFecha(valor, out fechaDesde)) fechaDesde = SQL_SMALLDATETIME_MIN;
                                            if (!TryParseFecha(valor2, out fechaHasta)) fechaHasta = DateTime.MaxValue;

                                            // Normaliza a inicio/fin de día
                                            fechaDesde = new DateTime(fechaDesde.Year, fechaDesde.Month, fechaDesde.Day, 0, 0, 0);
                                            fechaHasta = new DateTime(fechaHasta.Year, fechaHasta.Month, fechaHasta.Day, 23, 59, 59);

                                            return script.Replace(
                                                string.Format("= @{0})", parametro),
                                                string.Format(" between '{0:yyyy-MM-dd HH:mm:ss}' and '{1:yyyy-MM-dd HH:mm:ss}')", fechaDesde, fechaHasta)
                                            );
                                        }
                                    case ">":
                                    case "<=":
                                        {
                                            DateTime fechaHasta;

                                            if (!TryParseFecha(valor, out fechaHasta)) fechaHasta = DateTime.MaxValue;

                                            fechaHasta = new DateTime(fechaHasta.Year, fechaHasta.Month, fechaHasta.Day, 23, 59, 59);

                                            return script.Replace(
                                                string.Format("= @{0})", parametro),
                                                string.Format(" {0} '{1:yyyy-MM-dd HH:mm:ss}')", operador_logio, fechaHasta)
                                            );
                                        }
                                    case ">=":
                                    case "<":
                                        {
                                            DateTime fechaDesde;

                                            if (!TryParseFecha(valor, out fechaDesde)) fechaDesde = SQL_SMALLDATETIME_MIN;

                                            fechaDesde = new DateTime(fechaDesde.Year, fechaDesde.Month, fechaDesde.Day, 0, 0, 0);

                                            return script.Replace(
                                                string.Format("= @{0})", parametro),
                                                string.Format(" {0} '{1:yyyy-MM-dd HH:mm:ss}')", operador_logio, fechaDesde)
                                            );
                                        }
                                    case "=":

                                        if (valor == "")
                                        {
                                            return script.Replace(
                                                                                string.Format("= @{0})", parametro),
                                                                                string.Format(" IS NULL) ", parametro)
                                                                            );
                                        }
                                        else
                                        {
                                            DateTime fechaDesde, fechaHasta;

                                            if (!TryParseFecha(valor, out fechaDesde)) fechaDesde = SQL_SMALLDATETIME_MIN;
                                            if (!TryParseFecha(valor, out fechaHasta)) fechaHasta = DateTime.MaxValue;

                                            // Normaliza a inicio/fin de día
                                            fechaDesde = new DateTime(fechaDesde.Year, fechaDesde.Month, fechaDesde.Day, 0, 0, 0);
                                            fechaHasta = new DateTime(fechaHasta.Year, fechaHasta.Month, fechaHasta.Day, 23, 59, 59);

                                            return script.Replace(
                                                string.Format("= @{0})", parametro),
                                                string.Format(" between '{0:yyyy-MM-dd HH:mm:ss}' and '{1:yyyy-MM-dd HH:mm:ss}')", fechaDesde, fechaHasta)
                                            );
                                        }

                                    case "<>":
                                        // No vacío = no NULL y mayor a 1900-01-01  
                                        if (valor == "")
                                        {
                                            return script.Replace(
                                                                                string.Format("= @{0})", parametro),
                                                                                string.Format(" IS NOT NULL )", parametro)
                                                                            );
                                        }
                                        else
                                        {
                                            DateTime fechaDesde, fechaHasta;

                                            if (!TryParseFecha(valor, out fechaDesde)) fechaDesde = SQL_SMALLDATETIME_MIN;
                                            if (!TryParseFecha(valor, out fechaHasta)) fechaHasta = DateTime.MaxValue;

                                            // Normaliza a inicio/fin de día
                                            fechaDesde = new DateTime(fechaDesde.Year, fechaDesde.Month, fechaDesde.Day, 0, 0, 0);
                                            fechaHasta = new DateTime(fechaHasta.Year, fechaHasta.Month, fechaHasta.Day, 23, 59, 59);

                                            return script.Replace(
                                                string.Format("= @{0})", parametro),
                                                string.Format(" not between '{0:yyyy-MM-dd HH:mm:ss}' and '{1:yyyy-MM-dd HH:mm:ss}')", fechaDesde, fechaHasta)
                                            );
                                        }

                                    default: // =, <>, >, >=, <, <=
                                        {
                                            DateTime f;
                                            if (!TryParseFecha(valor, out f))
                                                f = SQL_SMALLDATETIME_MIN;

                                            // Para comparaciones de un solo valor, fija a inicio de día
                                            f = new DateTime(f.Year, f.Month, f.Day, 0, 0, 0);

                                            return script.Replace(
                                                string.Format("= @{0})", parametro),
                                                string.Format(" {0} '{1:yyyy-MM-dd HH:mm:ss}')", operador_logio, f)
                                            );
                                        }
                                }

                            }

                        case "number":
                            switch (operador_logio)
                            {
                                case "=":
                                case "<>":
                                case ">=":
                                case "<=":
                                case ">":
                                case "<":

                                    if (string.IsNullOrEmpty(valor))
                                    {
                                        return script.Replace(string.Format("= @{0})", parametro), string.Format(" {0} '') ", operador_logio));
                                    }
                                    return script.Replace(string.Format("= @{0})", parametro), string.Format(" {0} {1}) ", operador_logio, valor));
                                case "between":

                                    return script.Replace(string.Format("= @{0})", parametro), string.Format(" {0} {1} and {2})", operador_logio, valor, valor2));

                                default:
                                    return script.Replace(string.Format("@{0})", parametro), string.Format("{0}) ", valor));
                            }
                        case "boolean":
                            return script.Replace(string.Format("@{0})", parametro), string.Format("{0}) ", valor));
                        default:
                            break;
                    }
                }

            }

            return script;

        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Reportes/ConsultarFiltros")]
        public HttpResponseMessage ConsultarFiltros(string reporte)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                string sql_query;

                Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/Reportes/ConsultarStrReporte?reporte={1}", reporte_url, reporte), 1, "");
                try
                {
                    sql_query = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (sql_query == null)
                    throw new ApplicationException("Este reporte aún no tiene origen de datos configurados");


                if (string.IsNullOrEmpty(sql_query))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Este reporte aún no tiene origen de datos configurados");
                }

                //Consultar la configuracion de los filtros
                string configuracion_filtros = string.Empty;
                Cl_ClienteRest<string> cliente_rest_filtros = new Cl_ClienteRest<string>(string.Format("{0}/api/ReportesFiltros/ConsultarFiltros?reporte={1}", reporte_url, reporte), 1, "");
                try
                {
                    configuracion_filtros = cliente_rest_filtros.GET();
                }
                catch (Exception ex)
                {
                    //var cod = cliente_rest.CodHttp;
                    //throw new ApplicationException(ex.Message, ex.InnerException);
                }

                List<TblReportesFiltros> Conf_Filtros = new List<TblReportesFiltros>();

                if (!string.IsNullOrEmpty(configuracion_filtros))
                {
                    try
                    {
                        Conf_Filtros = JsonConvert.DeserializeObject<List<TblReportesFiltros>>(configuracion_filtros);
                    }
                    catch (Exception) { }

                }


                MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);

                DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);
                if (!string.IsNullOrEmpty(sql_query))
                {
                    ds.LoadFromXml(XElement.Parse(sql_query));
                    SelectQuery query = ds.Queries[0] as SelectQuery;

                    List<Campo> campos = new List<Campo>();

                    string[] tipo_condicion = { "=" };
                    foreach (DevExpress.DataAccess.Sql.QueryParameter item in query.Parameters)
                    {
                        if (item.Name.ToLower() != "empresa" && item.Name.ToLower() != "fechadesde" && item.Name.ToLower() != "fechahasta" && item.Name.ToLower() != "aniodesde" && item.Name.ToLower() != "aniohasta" && item.Name.ToLower() != "periodo")
                        {
                            Campo campo = new Campo();
                            campo.dataField = item.Name;
                            campo.caption = item.Name;
                            campo.dataType = ObtenerTipoDato((item.Type).Name);

                            TblReportesFiltros filtro = Conf_Filtros.Where(x => x.StrCampoFiltro.Equals(item.Name)).FirstOrDefault();
                            if (filtro != null)
                            {
                                if (filtro.StrTipoFiltro == 1)
                                {
                                    campo.lookup = new
                                    {
                                        isDynamicLookup = true,
                                        loadUrl = string.Format("/api/{0}/ConsultarNew?valida_permiso=false", filtro.StrFiltroTabla.Replace("Tbl", "")),
                                        key = filtro.StrFiltroCampoValor,
                                        valueExpr = filtro.StrFiltroCampoValor,
                                        displayExpr = filtro.StrFiltroCampoDescripcion,
                                        selectFields = new[] { filtro.StrFiltroCampoValor, filtro.StrFiltroCampoDescripcion }
                                    };
                                }
                                if (filtro.StrTipoFiltro == 0)
                                {
                                    campo.lookup = new
                                    {
                                        dataSource = filtro.TblReportesFiltrosLista.Select(L => new
                                        {
                                            L.StrValor,
                                            L.StrDescripcion
                                        }),
                                        valueExpr = "StrValor",
                                        displayExpr = "StrDescripcion"
                                    };
                                }
                            }

                            campos.Add(campo);
                        }

                    }

                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, campos);
                }

                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron los datos para la consulta");

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        /// <summary>
        /// Obtiene el tipo de dato de los paremtros de los reportes
        /// </summary>
        /// <param name="tipo"></param>
        /// <returns></returns>
        public string ObtenerTipoDato(string tipo)
        {

            switch (tipo)
            {
                case "Expression":
                case "String":
                    return "string";
                case "DateTime":
                    return "date";
                case "Int16":
                case "Int32":
                case "Int64":
                case "Single":
                case "Double":
                case "Decimal":
                    return "number";
                case "Boolean":
                    return "boolean";
                default:
                    break;
            }
            return "string";
        }



        #region Objetos


        public class Columnas
        {
            public List<Campo> Lista_Columna { get; set; }
            public summary summary { get; set; }
        }

        public class Campo
        {
            public string caption { get; set; }
            public string dataField { get; set; }
            public string dataType { get; set; }
            public dynamic format { get; set; }
            public string alignment { get; set; }
            //public string[] filterOperations { get; set; }
            public string summaryType { get; set; }
            //public string groupName { get; set; }
            //public string groupInterval { get; set; }
            public dynamic lookup { get; set; }
            public bool visible { get; set; }

        }

        public class formato
        {
            public string type { get; set; }
            public int precision { get; set; }
            public string format { get; set; }
        }


        public class lookup
        {
            public string dataSource { get; set; }
        }


        public class summary
        {
            public List<groupItems> groupItems { get; set; }
            public List<totalItems> totalItems { get; set; }
        }

        public class groupItems
        {
            public string column { get; set; }
            public string summaryType { get; set; }
            public formato valueFormat { get; set; }
            public bool showInGroupFooter { get; set; }
            public string displayFormat { get; set; }
            public bool alignByColumn { get; set; }
        }

        public class totalItems
        {
            public string column { get; set; }
            public string summaryType { get; set; }
            public formato valueFormat { get; set; }
            public bool showInGroupFooter { get; set; }
            public string displayFormat { get; set; }
            public bool alignByColumn { get; set; }
        }

        // Add this extension method to handle the "Indent" functionality for strings




        #endregion


        private DataSet ToDataSet(SqlDataSource sds)
        {
            sds.RebuildResultSchema();
            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Data");
            ResultSet rs = (sds as IListSource).GetList() as ResultSet;
            ResultTable rt = rs.Tables.First();
            List<String> columnList = new List<string>();

            dt.Clear();

            if (rt != null)
            {
                //Add columns  
                foreach (ResultColumn rc in rt.Columns)
                {
                    DataColumn dc = new DataColumn(rc.DisplayName);
                    dc.DataType = rc.PropertyType;
                    dt.Columns.Add(rc.DisplayName);
                    columnList.Add(rc.DisplayName);
                }

                //Add rows  
                for (int i = 0; i < rt.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    ArrayList rowVals = new ArrayList();

                    foreach (ResultColumn rc in rt.Columns)
                    {
                        rowVals.Add(rc.GetValue((ResultRow)((IList)rt)[i]));
                    }

                    dr.ItemArray = rowVals.ToArray();
                    dt.Rows.Add(dr);
                    dr.AcceptChanges();
                }

                ds.Tables.Add(dt);
            }

            return ds;
        }


        //***************************************************   PLANTILLAS  **************************************************/
        //Local
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlantillaReportes/ConsultarReportesPlantillas")]
        public HttpResponseMessage ConsultarReportesPlantillas(string reporte)
        {
            try
            {

                //ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);


                Ctrl_ReportesAplicacion _ctrlApp = new Ctrl_ReportesAplicacion(auth);

                //reporte = _ctrlApp.ConsultarReporteSubXGrupo(reporte);

                var edicion = auth.App_Edicion_Codigo;
                //Con esta identificacion es que vamos a poder saber si el nit con el que se esta consultando los reportes, esta autorizado para poder mirar las plantillas inactivas(invisibles)
                string empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                List<TblPlantillasReportes> obj_retorno = new List<TblPlantillasReportes>();

                Cl_ClienteRest<List<TblPlantillasReportes>> cliente_rest = new Cl_ClienteRest<List<TblPlantillasReportes>>(string.Format("{0}/api/PlantillaReportes/ConsultarReportesPlantillasCentralizado?subgrupo={1}&aplicacion={2}&empresa_identificacion={3}&modocontable={4}&edicion={5}", reporte_url, reporte, auth.App_Codigo, empresa_identificacion, auth.App_Parametros.UsuarioModoContable, edicion), 1, "");
                try
                {
                    obj_retorno = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                }

                Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                List<TblPlantillasReportes> reportes = new List<TblPlantillasReportes>();
                //Si es happgi lite, solo puede ver las plantillas del sistema
                if (edicion > 0)
                {
                    //Ctrl_ReportesAplicacion Ctrl2 = new Ctrl_ReportesAplicacion(auth);
                    //var reportesapp = Ctrl2.ObtenerXSubGrupo(reporte);

                    reportes = Ctrl.Consultar(Convert.ToInt32(reporte), auth.App_Usuario);
                    //reportes = Ctrl.Consultar(reporte, auth.App_Usuario);
                }
                reportes.AddRange(obj_retorno);

                var Datos = reportes.Select(d => new
                {
                    d.StrIdReporte,
                    Plantilla = d.StrPlantilla,
                    d.StrUsuario,
                    d.StrPlantillaCampos,
                    d.StrPlantillaFiltros,
                    d.StrPlantillaAgrupaciones,
                    d.IdSeguridad,
                    d.IntTipo,
                    d.IntModoCo
                });

                var resultado = new
                {
                    Datos,
                    edicion
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        //Centralizado
        [AllowAnonymous]
        [HttpGet]
        [Route("api/PlantillaReportes/ConsultarReportesPlantillasCentralizado")]
        public HttpResponseMessage ConsultarReportesPlantillasCentralizado(string subgrupo, int aplicacion, string empresa_identificacion, int modocontable, int edicion)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_ReportesAplicacion Ctrl = new Ctrl_ReportesAplicacion(auth);

                Ctrl_PlantillasReportes Ctrl_r = new Ctrl_PlantillasReportes(auth);

                var reportesapp = Ctrl.ObtenerXSubGrupo(subgrupo, edicion);

                var reportes = Ctrl_r.ConsultarCentralizado(subgrupo, aplicacion, empresa_identificacion, reportesapp, modocontable);

                return Request.CreateResponse(HttpStatusCode.OK, reportes);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        //***************************************************   PLANTILLAS Visor  ***************************************************//
        //Local
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlantillaReportes/ConsultarReportesPVisor")]
        public HttpResponseMessage ConsultarReportesPVisor(string reporte)
        {
            try
            {

                //ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);


                Ctrl_ReportesAplicacion _ctrlApp = new Ctrl_ReportesAplicacion(auth);

                //reporte = _ctrlApp.ConsultarReporteSubXGrupo(reporte);

                var edicion = auth.App_Edicion_Codigo;
                //Con esta identificacion es que vamos a poder saber si el nit con el que se esta consultando los reportes, esta autorizado para poder mirar las plantillas inactivas(invisibles)
                string empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                List<TblPlantillasReportes> obj_retorno = new List<TblPlantillasReportes>();

                Cl_ClienteRest<List<TblPlantillasReportes>> cliente_rest = new Cl_ClienteRest<List<TblPlantillasReportes>>(string.Format("{0}/api/PlantillaReportes/ConsultarReportesPVisorCentralizado?subgrupo={1}&aplicacion={2}&empresa_identificacion={3}&modocontable={4}&edicion={5}", reporte_url, reporte, auth.App_Codigo, empresa_identificacion, auth.App_Parametros.UsuarioModoContable, edicion), 1, "");
                try
                {
                    obj_retorno = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                }

                Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                List<TblPlantillasReportes> reportes = new List<TblPlantillasReportes>();
                //Si es happgi lite, solo puede ver las plantillas del sistema
                if (edicion > 0)
                {
                    Ctrl_ReportesAplicacion Ctrl2 = new Ctrl_ReportesAplicacion(auth);
                    //var reportesapp = Ctrl2.ObtenerXSubGrupo(reporte);
                    //var reportesapp = Ctrl2.ObtenerXSubGrupo(reporte);

                    reportes = Ctrl.ConsultarReportesVisor(reporte, 100, auth.App_Usuario);
                    //reportes = Ctrl.Consultar(reporte, auth.App_Usuario);
                }
                reportes.AddRange(obj_retorno);

                var Datos = reportes.Select(d => new
                {
                    d.StrIdReporte,
                    Plantilla = d.StrPlantilla,
                    d.StrUsuario,
                    d.StrPlantillaCamposVisor,
                    d.StrPlantillaFiltros,
                    d.StrPlantillaAgrupaciones,
                    d.IdSeguridad,
                    d.IntTipo,
                    d.IntModoCo
                });

                var resultado = new
                {
                    Datos,
                    edicion
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        //Centralizado
        [AllowAnonymous]
        [HttpGet]
        [Route("api/PlantillaReportes/ConsultarReportesPVisorCentralizado")]
        public HttpResponseMessage ConsultarReportesPVisorCentralizado(string subgrupo, int aplicacion, string empresa_identificacion, int modocontable, int edicion)
        {
            try
            {
                ModeloAutenticacion auth = ObtenerModeloReportes();

                Ctrl_ReportesAplicacion Ctrl = new Ctrl_ReportesAplicacion(auth);

                Ctrl_PlantillasReportes Ctrl_r = new Ctrl_PlantillasReportes(auth);

                var reportesapp = Ctrl.ObtenerXSubGrupo(subgrupo, edicion);

                var reportes = Ctrl_r.ConsultarCentralizado(subgrupo, aplicacion, empresa_identificacion, reportesapp, modocontable);

                return Request.CreateResponse(HttpStatusCode.OK, reportes);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        //public List<TblPlantillasReportes> ConsultarCentralizadoXSubGrupo(string subgrupo, int aplicacion, string identificacion)
        //{
        //    var datos = (from item in context.TblPlantillasReportes
        //                 where item.StrIdReporte == subgrupo
        //                 && item.Aplicacion == aplicacion
        //                 && (item.IntVisible == true || identificacion.Equals("8890"))
        //                 && item.IntTipo == 99
        //                 select item).ToList();

        //    return datos;
        //}
        #endregion

        [JwtAuthentication]
        [HttpPost]
        [Route("api/PlantillaReportes/GuardarReportesPlantillas")]
        public HttpResponseMessage GuardarReportesPlantillas(TblPlantillasReportes plantilla_usuario)
        {
            try
            {

                List<TblPlantillasReportes> reportes = new List<TblPlantillasReportes>();
                TblPlantillasReportes reporte = new TblPlantillasReportes();
                if (plantilla_usuario == null)
                {
                    throw new ApplicationException("No se encontraron datos");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                if (plantilla_usuario.IntTipo == 99 && plantilla_usuario.IdSeguridad != Guid.Empty)
                {
                    string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");

                    if (!auth.Empresa_Identificacion.Equals("8890") && !auth.Empresa_Identificacion.Equals(reporte_empresa_identificacion) && !auth.Empresa_Identificacion.Equals("811021438"))
                    {
                        throw new ApplicationException("No tiene permisos para modificar un reporte del sistema");
                    }

                    string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                    Cl_ClienteRest<TblPlantillasReportes> cliente_rest = new Cl_ClienteRest<TblPlantillasReportes>(string.Format("{0}/api/PlantillaReportes/GuardarReportesPlantillasCentralizado", reporte_url), 1, "");
                    try
                    {
                        reporte = cliente_rest.POST(plantilla_usuario);
                        reportes.Add(reporte);
                    }
                    catch (Exception ex)
                    {
                        var cod = cliente_rest.CodHttp;
                        throw new ApplicationException(ex.Message, ex.InnerException);
                    }
                }
                else
                {
                    Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);
                    TblPlantillasReportes plantilla = new TblPlantillasReportes();

                    plantilla = Ctrl.Consultar(plantilla_usuario.IdSeguridad);
                    if (plantilla != null)
                    {
                        plantilla.StrPlantillaFiltros = plantilla_usuario.StrPlantillaFiltros;
                        plantilla.StrPlantillaCampos = plantilla_usuario.StrPlantillaCampos;
                        plantilla.StrPlantillaAgrupaciones = plantilla_usuario.StrPlantillaAgrupaciones;
                        plantilla = Ctrl.Edit(plantilla);
                    }
                    else
                    {
                        //Guardar plantilla local
                        plantilla = new TblPlantillasReportes();
                        plantilla.Aplicacion = plantilla_usuario.Aplicacion;
                        plantilla.IdSeguridad = Guid.NewGuid();
                        plantilla.StrUsuario = auth.App_Usuario;
                        plantilla.StrIdReporte = plantilla_usuario.StrIdReporte;
                        plantilla.StrPlantilla = plantilla_usuario.StrPlantilla;
                        plantilla.StrPlantillaAgrupaciones = plantilla_usuario.StrPlantillaAgrupaciones;
                        plantilla.IntTipo = plantilla_usuario.IntTipo;
                        plantilla.StrPlantillaFiltros = plantilla_usuario.StrPlantillaFiltros;
                        plantilla.StrPlantillaCampos = plantilla_usuario.StrPlantillaCampos;
                        plantilla.IntVisible = true;
                        plantilla.IntModoCo = plantilla_usuario.IntModoCo;
                        try
                        {
                            plantilla = Ctrl.Insertar(plantilla);
                        }
                        catch (Exception ex)
                        {
                            //Validamos si estan intentanto actualizar la plantilla
                            if (ex.InnerException.InnerException.Message.Contains("Cannot insert duplicate key"))
                            {
                                try
                                {
                                    Ctrl.Delete(plantilla);
                                }
                                catch (Exception)
                                {
                                }

                                var plantilla2 = Ctrl.Consultar(plantilla_usuario.StrIdReporte, plantilla_usuario.StrPlantilla, auth.App_Usuario, auth.App_Codigo);

                                try
                                {
                                    Ctrl.Delete(plantilla2);
                                }
                                catch (Exception)
                                {
                                }
                                plantilla.IntVisible = plantilla2.IntVisible;
                                //Actualizamos la plantilla
                                plantilla = Ctrl.Insertar(plantilla);
                            }
                        }
                    }
                    reportes = Ctrl.Consultar(Convert.ToInt32(plantilla.Aplicacion), auth.App_Usuario);
                }



                var resultado = reportes.Select(d => new
                {
                    d.StrIdReporte,
                    Plantilla = d.StrPlantilla,
                    d.StrUsuario,
                    d.StrPlantillaCampos,
                    d.StrPlantillaFiltros,
                    d.StrPlantillaAgrupaciones,
                    d.IdSeguridad,
                    d.IntTipo,
                    d.Aplicacion
                });

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        //Centralizado
        [AllowAnonymous]
        [HttpPost]
        [Route("api/PlantillaReportes/GuardarReportesPlantillasCentralizado")]
        public HttpResponseMessage GuardarReportesPlantillasCentralizado(TblPlantillasReportes plantilla_usuario)
        {
            try
            {

                ModeloAutenticacion auth = ObtenerModeloReportes();

                if (plantilla_usuario == null)
                {
                    throw new ApplicationException("No se encontraron datos");
                }

                Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                TblPlantillasReportes plantilla = Ctrl.Consultar(plantilla_usuario.IdSeguridad);

                plantilla.StrPlantillaFiltros = plantilla_usuario.StrPlantillaFiltros;
                plantilla.StrPlantillaCampos = plantilla_usuario.StrPlantillaCampos;
                plantilla.StrPlantillaAgrupaciones = plantilla_usuario.StrPlantillaAgrupaciones;

                plantilla = Ctrl.Edit(plantilla);
                var resultado = new
                {
                    plantilla.StrIdReporte,
                    Plantilla = plantilla.StrPlantilla,
                    plantilla.StrUsuario,
                    plantilla.StrPlantillaCampos,
                    plantilla.StrPlantillaFiltros,
                    plantilla.StrPlantillaAgrupaciones,
                    plantilla.IdSeguridad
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
        [HttpPost]
        [Route("api/PlantillaReportes/CopiarPlantilla")]
        public HttpResponseMessage CopiarPlantilla(string reporte, string plantilla_usuario, string usuario)
        {

            try
            {

                ActualizarPermisoAplicacion();

                if (plantilla_usuario == null)
                {
                    throw new ApplicationException("No se encontraron datos");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);


                Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                TblPlantillasReportes plantilla = new TblPlantillasReportes();

                //plantilla = Ctrl.Consultar(reporte, plantilla_usuario, auth.App_Usuario, auth.App_Codigo);
                plantilla = Ctrl.Consultar(Guid.Parse(reporte));


                TblPlantillasReportes copia_plantilla = new TblPlantillasReportes();

                copia_plantilla.Aplicacion = plantilla.Aplicacion;
                copia_plantilla.StrIdReporte = plantilla.StrIdReporte;
                copia_plantilla.StrPlantilla = plantilla.StrPlantilla;
                copia_plantilla.StrPlantillaCampos = plantilla.StrPlantillaCampos;
                copia_plantilla.StrPlantillaFiltros = plantilla.StrPlantillaFiltros;
                copia_plantilla.StrPlantillaAgrupaciones = plantilla.StrPlantillaAgrupaciones;
                copia_plantilla.StrUsuario = usuario;
                copia_plantilla.IntTipo = 1;
                copia_plantilla.IntVisible = true;
                try
                {
                    plantilla = Ctrl.Insertar(copia_plantilla);
                }
                catch (Exception ex)
                {
                    //Validamos si estan intentanto actualizar la plantilla
                    if (ex.InnerException.InnerException.Message.Contains("Cannot insert duplicate key"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "El usuario ya tiene una plantilla con este nombre");
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                    }
                }

                var reportes = Ctrl.Consultar(Convert.ToInt32(plantilla.StrIdReporte), auth.App_Usuario);

                var resultado = reportes.Select(d => new
                {
                    d.StrIdReporte,
                    Plantilla = d.StrPlantilla,
                    d.StrUsuario,
                    d.StrPlantillaCampos,
                    d.StrPlantillaFiltros,
                    d.StrPlantillaAgrupaciones,
                    d.IdSeguridad
                });

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/PlantillaReportes/EliminarReportesPlantillas")]
        public HttpResponseMessage EliminarReportesPlantillas(Guid codigo)
        {
            try
            {

                ActualizarPermisoAplicacion();

                if (codigo == null)
                {
                    throw new ApplicationException("No se encontraron datos");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);


                Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                TblPlantillasReportes plantilla = new TblPlantillasReportes();

                plantilla = Ctrl.Consultar(codigo);

                Ctrl.Delete(plantilla);

                return Request.CreateResponse(HttpStatusCode.OK, "OK");

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/PlantillaReportes/Storage")]
        public HttpResponseMessage PUT(string IdSeguridad, string plantilla_usuario, int tipo, FormDataCollection datos, bool visor = false)
        {
            try
            {
                string campos = string.Empty;

                if (datos != null)
                {
                    foreach (var item in datos)
                    {
                        var s = item;
                        campos = s.Key;
                    }
                }


                if (plantilla_usuario == null)
                {
                    throw new ApplicationException("No se encontraron datos");
                }

                if (tipo == 99)
                {
                    string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");
                    Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/PlantillaReportes/StorageCentralizado?IdSeguridad={1}&plantilla_usuario={2}&visor={3}", reporte_url, IdSeguridad, plantilla_usuario, visor), 1, "");
                    try
                    {
                        var reporte = cliente_rest.POST(datos);
                    }
                    catch (Exception ex)
                    {
                        var cod = cliente_rest.CodHttp;
                        throw new ApplicationException(ex.Message, ex.InnerException);
                    }
                }
                else
                {
                    ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);


                    Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                    TblPlantillasReportes plantilla = new TblPlantillasReportes();

                    plantilla = Ctrl.Consultar(Guid.Parse(IdSeguridad));

                    if (string.IsNullOrEmpty(campos))
                    {
                        if (visor)
                        {
                            plantilla.StrPlantillaCamposVisor = "{}";
                        }
                        else
                        {
                            plantilla.StrPlantillaCampos = "{}";
                        }

                    }
                    else
                    {
                        if (visor)
                        {
                            plantilla.StrPlantillaCamposVisor = campos;
                        }
                        else
                        {
                            plantilla.StrPlantillaCampos = campos;
                        }
                    }

                    Ctrl.Edit(plantilla);
                }

                return Request.CreateResponse(HttpStatusCode.OK, "");

            }
            catch (OutOfMemoryException e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/PlantillaReportes/StorageCentralizado")]
        public HttpResponseMessage StorageCentralizado(string IdSeguridad, string plantilla_usuario, FormDataCollection datos, bool visor = false)
        {
            try
            {
                //ActualizarPermisoAplicacion();

                string campos = string.Empty;

                if (datos != null)
                {
                    foreach (var item in datos)
                    {
                        var s = item;
                        campos = s.Key;
                    }
                }


                if (plantilla_usuario == null)
                {
                    throw new ApplicationException("No se encontraron datos");
                }

                ModeloAutenticacion auth = ObtenerModeloReportes();
                Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                TblPlantillasReportes plantilla = new TblPlantillasReportes();

                plantilla = Ctrl.Consultar(Guid.Parse(IdSeguridad));

                if (string.IsNullOrEmpty(campos))
                {
                    if (visor)
                    {
                        plantilla.StrPlantillaCamposVisor = "{}";
                    }
                    else
                    {
                        plantilla.StrPlantillaCampos = "{}";
                    }

                }
                else
                {
                    if (visor)
                    {
                        plantilla.StrPlantillaCamposVisor = campos;
                    }
                    else
                    {
                        plantilla.StrPlantillaCampos = campos;
                    }
                }

                Ctrl.Edit(plantilla);

                return Request.CreateResponse(HttpStatusCode.OK, "");

            }
            catch (OutOfMemoryException e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlantillaReportes/Storage")]
        public HttpResponseMessage GET(string reporte, string plantilla_usuario, int tipo = 0, bool visor = false)
        {
            try
            {
                if (plantilla_usuario != null)
                {

                    ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                    Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                    TblPlantillasReportes plantilla = new TblPlantillasReportes();

                    if (tipo == 99)
                    {
                        string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                        Cl_ClienteRest<TblPlantillasReportes> cliente_rest = new Cl_ClienteRest<TblPlantillasReportes>(string.Format("{0}/api/PlantillaReportes/ConsultasPlantillasDelSistema?reporte={1}&plantilla_usuario={2}&aplicacion={3}", reporte_url, reporte, plantilla_usuario, auth.App_Codigo), 1, "");
                        try
                        {
                            plantilla = cliente_rest.GET();
                        }
                        catch (Exception ex)
                        {
                            var cod = cliente_rest.CodHttp;
                            throw new ApplicationException(ex.Message, ex.InnerException);
                        }
                    }
                    else
                    {
                        //plantilla = Ctrl.Consultar(reporte, plantilla_usuario, auth.App_Usuario, auth.App_Codigo);
                        plantilla = Ctrl.Consultar(Guid.Parse(reporte));
                    }

                    if (plantilla != null)
                    {
                        if (visor)
                        {
                            return Request.CreateResponse(HttpStatusCode.OK, plantilla.StrPlantillaCamposVisor);
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.OK, plantilla.StrPlantillaCampos);
                        }
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, "");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "");

            }
            catch (OutOfMemoryException e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        //Centralizado para consultar plantillas
        [AllowAnonymous]
        [HttpGet]
        [Route("api/PlantillaReportes/ConsultasPlantillasDelSistema")]
        public HttpResponseMessage ConsultasPlantillasDelSistema(string reporte, string plantilla_usuario, int aplicacion)
        {
            try
            {
                if (plantilla_usuario != null)
                {

                    ModeloAutenticacion auth = ObtenerModeloReportes();

                    Ctrl_PlantillasReportes Ctrl = new Ctrl_PlantillasReportes(auth);

                    TblPlantillasReportes plantilla = new TblPlantillasReportes();

                    //plantilla = Ctrl.ConsultarCentralizado(reporte, plantilla_usuario, aplicacion);
                    plantilla = Ctrl.Consultar(Guid.Parse(reporte));

                    if (plantilla != null)
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, plantilla);
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, "");
                }
                return Request.CreateResponse(HttpStatusCode.OK, "");

            }
            catch (OutOfMemoryException e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        //Centralizado
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlantillaReportes/ObtenerNew")]
        public HttpResponseMessage ObtenerNew(DataSourceLoadOptions loadOptions, string reporte, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_PlantillasReportes _objeto = new Ctrl_PlantillasReportes(auth);
                var resultado = _objeto.Obtener(loadOptions, reporte);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //Centralizado
        [JwtAuthentication]
        [HttpGet]
        [Route("api/PlantillaReportes/ObtenerNew")]
        public HttpResponseMessage ObtenerNew(DataSourceLoadOptions loadOptions, string reporte, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_PlantillasReportes _objeto = new Ctrl_PlantillasReportes(auth);

                var resultado = _objeto.Obtener(loadOptions, reporte);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retorna el modelo de autenticacion para el manejo de los reportes
        /// </summary>
        /// <returns>ModeloAutenticacion</returns>
        public ModeloAutenticacion ObtenerModeloReportes()
        {

            string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
            string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
            string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
            string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
            string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

            ModeloAutenticacion auth;
            MotorBd motor = new MotorBd();
            auth = new ModeloAutenticacion(reporte_empresa_identificacion, reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, 1, 1, "1", motor);

            return auth;

        }


        #region Campos Reportes

        /// <summary>
        /// Obtiene los campos del Origen de datos (Aqui aun no se han cargado en la tabla TblReportesCampos)
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ReportesCampos/ObtenerCamposdelReporte")]
        public HttpResponseMessage ObtenerCamposdelReporte(string reporte, bool muestra_campos = false)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                string reporte_url = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                int decimales_valor;
                int decimales_cantidad;
                int decimales_precio;

                try { decimales_valor = Convert.ToInt32(empresa.StrFormatoIValor.Substring(1, 1)); } catch (Exception) { decimales_valor = 0; }
                try { decimales_cantidad = Convert.ToInt32(empresa.StrFormatoICantidad.Substring(1, 1)); } catch (Exception) { decimales_cantidad = 0; }
                try { decimales_precio = Convert.ToInt32(empresa.StrFormatoIPrecio.Substring(1, 1)); } catch (Exception) { decimales_precio = 0; }

                Columnas campos = null;

                Cl_ClienteRest<Columnas> cliente_rest = new Cl_ClienteRest<Columnas>(string.Format("{0}/api/srvReportesCampos/srvObtenerCamposDelReporte?reporte={1}&muestra_campos={2}&decimales_valor={3}&decimales_cantidad={4}&decimales_precio={5}", reporte_url, reporte, muestra_campos, decimales_valor, decimales_cantidad, decimales_precio), 1, "");
                try
                {
                    campos = cliente_rest.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                return Request.CreateResponse(HttpStatusCode.OK, campos);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Retorna el tipo de dato segun el formato
        /// </summary> 
        /// <param name="tipo"></param>
        /// <returns></returns>
        public dynamic ObtenerFormatoSegunTipo(string tipo, int decimales_valor, int decimales_cantidad, int decimales_precio)
        {
            formato f = new formato();
            switch (tipo)
            {
                case "string":
                    f = new formato();
                    f.type = "";
                    f.precision = 0;
                    return f;
                case "number":
                    f = new formato();
                    f.type = "fixedPoint";
                    f.precision = decimales_cantidad;
                    return f;
                case "price":
                    f = new formato();
                    f.type = "fixedPoint";
                    f.precision = decimales_precio;
                    return f;
                case "currency":
                    f = new formato();
                    f.type = "fixedPoint";
                    f.precision = decimales_valor;
                    return f;
                case "personalizado":
                    f = new formato();
                    f.type = "fixedPoint";
                    f.precision = 2;
                    return f;
                case "percent":
                    f = new formato();
                    f.type = "percent";
                    f.precision = 2;
                    return f;
                case "date":
                    f = new formato();
                    f.type = "date";
                    f.precision = 0;
                    f.format = "yyyy-MM-dd";
                    return f;
                case "datetime":
                    f = new formato();
                    f.type = "datetime";
                    f.precision = 0;
                    f.format = "yyyy-MM-dd hh:mm:ss a";
                    return f;
                default:
                    f = new formato();
                    f.type = "";
                    f.precision = 0;
                    return f;
            }

        }

        public string ObtenerTipoOperacion(int tipo)
        {

            switch (tipo)
            {

                case 1:
                    return "sum";
                case 2:
                    return "max";
                case 3:
                    return "min";
                case 4:
                    return "count";
                case 5:
                    return "avg";
                default:
                    return "sum";
            }

        }

        public string ObtenerTipoDatoSegunTipo(string tipo)
        {
            switch (tipo)
            {
                case "personalizado":
                case "currency":
                case "percent":
                case "number":
                case "price":
                    return "number";
                case "date":
                    return "date";
                case "datetime":
                    return "datetime";
                case "string":
                    return "string";
                case "boolean":
                    return "boolean";
                default:
                    return "string";
            }

        }

        public string ObtenerAlineacionSegunTipoDato(string tipo)
        {
            switch (tipo)
            {
                case "price":
                case "number":
                case "currency":
                case "personalizado":
                case "percent":
                    return "right";
                case "date":
                case "string":
                    return "left";
                case "boolean":
                    return "center";
                default:
                    return "left";
            }

        }



        //Se debe quitar el comentario, una vez se agregue la tabla tblreportescampos

        /// <summary>
        /// Obtiene las columnas del reporte, directamente directamente desde el origen de datos (QA)
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("api/srvReportesCampos/srvObtenerColumnasdelReporte")]
        public HttpResponseMessage srvObtenerColumnasdelReporte(string reporte)
        {
            try
            {

                //Conexion Datos QA
                ModeloAutenticacion auth = ObtenerModeloReportes();


                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);

                List<TblReportesCampos> tabla_reporte = ctrl.Consultar(reporte);


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, tabla_reporte);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/srvReportesCampos/srvActualizarColumnadelReporte")]
        public HttpResponseMessage srvActualizarColumnadelReporte(FormDataCollection form, string reporte)
        {
            try
            {
                ActualizarPermisoAplicacion();

                //Conexion Datos QA
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                var campo = ctrl.ConsultarColumnaReportePorId(reporte, key);

                var oldOrderIndex = campo.IntOrden;

                //Preaparamos el registro para insertar el nuevo registro
                JsonConvert.PopulateObject(values, campo);

                var newOrderIndex = campo.IntOrden;
                //************************************************************************************
                if (oldOrderIndex != newOrderIndex)
                {
                    campo.IntOrden = oldOrderIndex;
                    var sortedTasks = ctrl.Consultar(reporte);

                    if (oldOrderIndex < newOrderIndex)
                    {
                        if (oldOrderIndex < 0)
                        {
                            oldOrderIndex = newOrderIndex;
                            for (var i = oldOrderIndex + 1; i <= newOrderIndex; i++)
                            {
                                sortedTasks[i].IntOrden--;
                            };
                        }
                        else
                        {
                            for (var i = oldOrderIndex + 1; i <= newOrderIndex; i++)
                            {
                                sortedTasks[i].IntOrden--;
                            };
                        }

                    }
                    else
                    {
                        if (oldOrderIndex > (sortedTasks.Count - 1))
                        {
                            oldOrderIndex = newOrderIndex;
                            for (var i = newOrderIndex; i < oldOrderIndex; i++)
                            {
                                sortedTasks[i].IntOrden++;
                            };
                        }
                        else
                        {
                            for (var i = newOrderIndex; i < oldOrderIndex; i++)
                            {
                                sortedTasks[i].IntOrden++;
                            };
                        }

                    }
                    campo.IntOrden = newOrderIndex;

                }
                ctrl.Actualizar(campo);
                //************************************************************************************

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, campo);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/srvReportesCampos/ActualizarOrden")]
        public HttpResponseMessage srvActualizarOrden(string reporte)
        {
            try
            {
                ActualizarPermisoAplicacion();

                //Conexion Datos QA
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);

                var columnas = ctrl.Consultar(reporte);
                var contador = 0;

                foreach (var item in columnas)
                {
                    item.IntOrden = contador;
                    ctrl.Actualizar(item);
                    contador++;
                }


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "");

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/srvReportesCampos/srvInsertarColumnadelReporte")]
        public HttpResponseMessage srvInsertarColumnadelReporte(FormDataCollection form, string reporte)
        {
            try
            {
                ActualizarPermisoAplicacion();

                //Conexion Datos QA
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);

                //var key = form.Get("key");
                var values = form.Get("values");

                TblReportesCampos campo = new TblReportesCampos();

                JsonConvert.PopulateObject(values, campo);
                campo.StrIdReporte = reporte;
                campo.IdSeguridad = Guid.NewGuid();
                campo = ctrl.Insertar(campo);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, campo);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/srvReportesCampos/srvEliminarColumnadelReporte")]
        public HttpResponseMessage srvEliminarColumnadelReporte(FormDataCollection form, string reporte)
        {
            try
            {
                ActualizarPermisoAplicacion();

                //Conexion Datos QA
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);

                var key = Guid.Parse(form.Get("key"));
                //var values = form.Get("values");

                TblReportesCampos campo = new TblReportesCampos();

                campo = ctrl.ConsultarColumnaReportePorId(reporte, key);

                campo = ctrl.Eliminar(campo);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, campo);

            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [AllowAnonymous]
        [HttpGet]
        [Route("api/srvReportesCampos/srvObtenerCamposDelReporte")]
        public HttpResponseMessage srvObtenerCamposDelReporte(string reporte, bool muestra_campos, int decimales_valor = 0, int decimales_cantidad = 0, int decimales_precio = 0)
        {
            try
            {

                //Conexion Datos QA
                ModeloAutenticacion auth = ObtenerModeloReportes();


                Ctrl_ReportesCampos ctrl = new Ctrl_ReportesCampos(auth);

                List<TblReportesCampos> tabla_reporte = ctrl.Consultar(reporte);


                Columnas lista_columna = new Columnas();


                summary summary = new summary();
                List<groupItems> lista_groupItems = new List<groupItems>();
                groupItems groupItems = new groupItems();

                List<totalItems> lista_totalItems = new List<totalItems>();
                totalItems totalItems = new totalItems();

                List<Campo> campos = new List<Campo>();

                foreach (TblReportesCampos item in tabla_reporte)
                {
                    //Campos
                    //*******************
                    Campo campo = new Campo();

                    item.StrColumna = item.StrColumna.Trim();
                    string StrColumna = item.StrColumna;

                    if (item.StrColumna.ToUpper().Contains(" AS "))
                    {
                        var d = item.StrColumna.Split(' ');
                        campo.dataField = d.Last().ToString();
                        campo.caption = d.Last().ToString();
                        StrColumna = campo.dataField;
                    }
                    else
                    {
                        campo.dataField = item.StrColumna;
                        campo.caption = item.StrColumna;
                    }

                    campo.dataType = ObtenerTipoDatoSegunTipo(item.StrTipo);
                    campo.alignment = ObtenerAlineacionSegunTipoDato(item.StrTipo);
                    campo.visible = (muestra_campos) ? true : false;


                    if (item.StrTipo == "personalizado" || item.StrTipo == "price" || item.StrTipo == "currency" || item.StrTipo == "number" || item.StrTipo == "percent")
                    {
                        campo.format = ObtenerFormatoSegunTipo(item.StrTipo, decimales_valor, decimales_cantidad, decimales_precio);
                    }
                    else
                    {
                        if (item.StrTipo == "date" || item.StrTipo == "datetime")
                        {
                            var d = ObtenerFormatoSegunTipo(item.StrTipo, decimales_valor, decimales_cantidad, decimales_precio);
                            campo.format = d.format;
                            //campo.groupName = campo.dataField;
                            //campo.groupInterval = "day";
                            campo.dataType = campo.dataType;


                        }
                    }

                    if (item.IntTipoCalculo > 0)
                    {
                        campo.summaryType = ObtenerTipoOperacion(item.IntTipoCalculo);
                    }
                    campos.Add(campo);

                    //Summary
                    //*******************

                    if (item.IntTipoCalculo > 0)
                    {
                        groupItems = new groupItems();
                        groupItems.column = StrColumna;
                        groupItems.summaryType = ObtenerTipoOperacion(item.IntTipoCalculo);
                        if (item.StrTipo == "personalizado" || item.StrTipo == "price" || item.StrTipo == "currency" || item.StrTipo == "number" || item.StrTipo == "percent")
                        {
                            groupItems.valueFormat = ObtenerFormatoSegunTipo(item.StrTipo, decimales_valor, decimales_cantidad, decimales_precio);
                        }

                        groupItems.showInGroupFooter = false;
                        groupItems.alignByColumn = true;
                        groupItems.displayFormat = "{0}";
                        lista_groupItems.Add(groupItems);

                        totalItems = new totalItems();
                        totalItems.column = StrColumna;
                        totalItems.summaryType = ObtenerTipoOperacion(item.IntTipoCalculo);
                        if (item.StrTipo == "personalizado" || item.StrTipo == "price" || item.StrTipo == "currency" || item.StrTipo == "number" || item.StrTipo == "percent")
                        {
                            totalItems.valueFormat = ObtenerFormatoSegunTipo(item.StrTipo, decimales_valor, decimales_cantidad, decimales_precio);
                        }
                        totalItems.showInGroupFooter = false;
                        totalItems.alignByColumn = true;
                        totalItems.displayFormat = "{0}";
                        lista_totalItems.Add(totalItems);
                    }

                }

                summary.groupItems = lista_groupItems;
                summary.totalItems = lista_totalItems;

                lista_columna.Lista_Columna = campos;
                lista_columna.summary = summary;




                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, lista_columna);



            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        #endregion

        #region Plantillas Centralizadas
        [JwtAuthentication]
        [HttpPut]
        [Route("api/PlantillaReportes/ActualizarNew")]
        public HttpResponseMessage ActualizarNew(FormDataCollection form, string reporte, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                var IdSeguridad = form.Get("key");

                var values = form.Get("values");

                Ctrl_PlantillasReportes _ctrl = new Ctrl_PlantillasReportes(auth);

                // Consultar archivo por medio del ID de seguridad
                TblPlantillasReportes data = _ctrl.Consultar(Guid.Parse(IdSeguridad));

                if (data == null)
                {
                    throw new ApplicationException("No se encontro registro");
                }

                JsonConvert.PopulateObject(values, data);

                _ctrl.Edit(data);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {

                if (e.Message != null)
                {
                    if (e.Message.Contains("PRIMARY KEY"))
                    {
                        //Aqui debemos colocar el objeto con el que se va a responder
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Reporte ya se encuentra asociado a este aplicativo, grupo y subgrupo");
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                    }
                }
                else
                {
                    //Aqui debemos colocar el objeto con el que se va a responder
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);

                }
            }

        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/PlantillaReportes/InsertarNew")]
        public HttpResponseMessage InsertarNew(FormDataCollection form, string reporte, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_PlantillasReportes _ctrl = new Ctrl_PlantillasReportes(auth);

                var values = form.Get("values");

                var newRegistro = new TblPlantillasReportes();

                newRegistro.IdSeguridad = Guid.NewGuid();
                newRegistro.StrIdReporte = reporte;
                newRegistro.IntTipo = 99; //Plantilla Centralizada
                newRegistro.StrUsuario = auth.App_Usuario;

                JsonConvert.PopulateObject(values, newRegistro);

                _ctrl.Add(newRegistro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PRIMARY KEY"))
                    {
                        //Aqui debemos colocar el objeto con el que se va a responder
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "Reporte ya se encuentra asociado a este aplicativo, grupo y subgrupo");
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                    }
                }
                else
                {
                    //Aqui debemos colocar el objeto con el que se va a responder
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);

                }
            }

        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/PlantillaReportes/EliminarNew")]
        public HttpResponseMessage EliminarNew(FormDataCollection form, string reporte)
        {
            // Obtener ID de seguridad anexo
            var IdSeguridad = form.Get("key");

            // Validar datos vacíos
            if (string.IsNullOrEmpty(IdSeguridad))
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el registro");
            }

            try
            {
                // Validar permisos
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                // Instanciar objeto
                Ctrl_PlantillasReportes _ctrl = new Ctrl_PlantillasReportes(auth);

                // Consultar archivo por medio del ID de seguridad
                TblPlantillasReportes data = _ctrl.Consultar(Guid.Parse(IdSeguridad));

                // Invocar método para eliminar en BD
                _ctrl.Eliminar(data);

                return Request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }





        #endregion


    }
}



