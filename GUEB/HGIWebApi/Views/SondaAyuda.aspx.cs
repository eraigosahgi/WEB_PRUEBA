using HGICtrlGeneral.Usuarios;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using HGICtrlUtilidades;
using Newtonsoft.Json;
using System.IO;

namespace HGIWebApi.Views
{
    public partial class SondaAyuda : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
			string titulo_pagina = "Sonda";
			try
			{
				string url_origen = Request.UrlReferrer?.ToString() ?? string.Empty;
				titulo_pagina = (url_origen.Contains("happgi")) ? "Happgi" : "HGI ERP";
			}
			catch (Exception)
			{
			}

			Page.Title = titulo_pagina;

			// Cantidad de días de publicados/actualizados los enlaces de ayuda
			string StrDiasCaducadosEnlaces = Cl_InfoConfiguracionServer.ObtenerAppSettings("enlaces_ayuda_dias_caducados");

            // Convertir días caducados a entero
            int diasCaducadosEnlaces = Int32.Parse(StrDiasCaducadosEnlaces);

            // Obtener datos de autenticación
            ModeloAutenticacion auth = ObtenerModeloAyuda();

            // Instanciar objeto de Ctrl_OpcionesAyuda
            Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

            // Consultar enlaces de ayuda para Happgi con Estado diferentes a Ninguno (0) y con fecha de actualización superior a 60 días
            List<TblOpcionesAyuda> enlacesAyudaHappgi = ctrl_ayuda.ConsultarAyuda(true, diasCaducadosEnlaces);

            // Validar si se obtuvieron datos
            if (enlacesAyudaHappgi != null)
            {
                // Actualizar estado ayuda a Ninguno (0)
                foreach (TblOpcionesAyuda ayuda in enlacesAyudaHappgi)
                {
                    // Actualizar estado ayuda Happgi a Ninguno (0)
                    ayuda.IntEstadoAyuda = 0;

                    // Actualizar registro
                    ctrl_ayuda.Actualizar(ayuda);
                }
            }

            // Consultar enlaces de ayuda para ERP Web con Estado diferentes a Ninguno (0) y con fecha de actualización superior a 60 días
            List<TblOpcionesAyuda> enlacesAyudaERPWeb = ctrl_ayuda.ConsultarAyuda(false, diasCaducadosEnlaces);

            // Validar si se obtuvieron datos
            if (enlacesAyudaERPWeb != null)
            {
                // Actualizar estado ayuda a Ninguno (0)
                foreach (TblOpcionesAyuda ayuda in enlacesAyudaERPWeb)
                {
                    // Actualizar estado ERP Web a Ninguno (0)
                    ayuda.IntEstadoAyudaHGI = 0;

                    // Actualizar registro
                    ctrl_ayuda.Actualizar(ayuda);
                }
            }

            // Actualizar archivo json físico
            ActualizarDocumentacionMenu();
        }

        /// <summary>
        /// Obtiene los datos de autenticación del usuario actual
        /// </summary>
        /// <returns>Datos de autenticación</returns>
        public static ModeloAutenticacion ObtenerModeloAyuda()
        {
            // Obtener datos de la sesión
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

        public void ActualizarDocumentacionMenu()
        {
            // Obtener datos de autenticación
            ModeloAutenticacion auth = ObtenerModeloAyuda();

            // Instanciar objeto de Ctrl_OpcionesAyuda
            Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

            // Consultar todos los enlaces de ayuda
            var datos = ctrl_ayuda.Consultar(false);

            // Convertir datos a objeto JSON
            var enlacesAyuda = JsonConvert.SerializeObject(datos);

            // Actualizar archivo JSON con los enlaces de ayuda para Happgi
            ActualizarDocumentacionMenu(true, enlacesAyuda);

            // Actualizar archivo JSON con los enlaces de ayuda para ERP Web
            ActualizarDocumentacionMenu(false, enlacesAyuda);
        }

        /// <summary>
        /// Actualiza la informacion de la documentacion para el menu de Happgi y el ERP Web
        /// </summary>
        /// <param name="contenido"></param>
        public static void ActualizarDocumentacionMenu(bool esHappgi, string contenido)
        {
            StreamWriter sw = null;
            try
            {
                // Obtener ruta donde se guardará el archivo JSON de la documentación para Happgi
                string ruta_archivo_documentacion = string.Format(@"{0}\DocumentacionMenuHappgi", Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion_happgi"));

                // Si la edición del aplicativo no es Happgi,
                // Obtener ruta donde se guardará el archivo JSON de la documentación para el ERP Web
                if (!esHappgi)
                {
                    ruta_archivo_documentacion = string.Format(@"{0}\DocumentacionMenuERPWeb", Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion_erp_web"));
                }

                // asegura la existencia del archivo
                Cl_Directorio.CrearDirectorio(ruta_archivo_documentacion);

                // ruta completa del archivo de documentacion
                ruta_archivo_documentacion = string.Format(@"{0}\Documentacion.json", ruta_archivo_documentacion);

                Cl_Archivo.Borrar(ruta_archivo_documentacion);
                // asegura la creación del archivo de documentacion
                Cl_Archivo.Crear(ruta_archivo_documentacion);

                // valida la existencia del archivo
                if (!Cl_Archivo.ValidarExistencia(ruta_archivo_documentacion))
                    throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

                sw = new StreamWriter(ruta_archivo_documentacion, true);

                sw.WriteLine(string.Format("{0}", contenido));
                sw.Close();
            }
            catch (Exception excepcion)
            {
                sw.Close();
            }
        }
    }
}