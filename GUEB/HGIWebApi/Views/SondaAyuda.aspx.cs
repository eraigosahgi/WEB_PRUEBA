using HGICtrlGeneral.Usuarios;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using HGICtrlUtilidades;

namespace HGIWebApi.Views
{
    public partial class SondaAyuda : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Obtener datos de autenticación
            ModeloAutenticacion auth = ObtenerModeloAyuda();

            // Instanciar objeto de Ctrl_OpcionesAyuda
            Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

            //// Consultar enlaces de ayuda con Estado diferentes a Ninguno (0) y con fecha de actualización superior a 60 días
            //List<TblOpcionesAyuda> enlacesAyuda = ctrl_ayuda.ConsultarSonda(29);

            //// Validar si se obtuvieron datos datos
            //if (enlacesAyuda != null)
            //{
            //    // Actualizar estado ayuda a Ninguno (0)
            //    foreach (TblOpcionesAyuda ayuda in enlacesAyuda)
            //    {
            //        // Actualizar estado ayuda Happgi a Ninguno (0)
            //        ayuda.IntEstadoAyuda = 0;

            //        // Actualizar estado ERP Web a Ninguno (0)
            //        ayuda.IntEstadoAyudaHGI = 0;

            //        // Actualizar registro
            //        ctrl_ayuda.Actualizar(ayuda);
            //    }


            //    //// Actualizar archivo json fisico
            //    //ActualizarDocumentacionMenu();
            //    //ActualizarDocumentacionMenu(JsonConvert.SerializeObject(datos));
            //}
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
    }
}