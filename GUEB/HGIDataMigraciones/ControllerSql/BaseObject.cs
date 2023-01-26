using HGICtrlUtilidades.Recursos;
using HGIDataMigraciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace HGIDataMigraciones.Modelo
{

    public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
    {
        /// <summary>
        /// Cierre de conexión de ejecución de comandos
        /// </summary>
        private int cmd_time_out = 90;

        /// <summary>
        /// Modelo de datos
        /// </summary>
        protected virtual ModeloConexion context { get; set; }

        /// <summary>
        /// Autenticación de base de datos
        /// </summary>
        protected virtual ModeloAutenticacion autenticacion { get; set; }



        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="autenticacion">datos de autenticación con la base de datos</param>
        public BaseObject(ModeloAutenticacion autenticacion)
        {
            if (autenticacion == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "autenticacion", "ModeloAutenticacion"));

            this.autenticacion = autenticacion;

            if (this.context == null)
            {
                string parametros_conexion = "";

                if (!string.IsNullOrEmpty(autenticacion.App_Nombre))
                    parametros_conexion = autenticacion.App_Nombre;

                if (!string.IsNullOrEmpty(autenticacion.App_Usuario))
                    parametros_conexion = string.Format("{0}-{1}", parametros_conexion, autenticacion.App_Usuario);

                if (!string.IsNullOrEmpty(parametros_conexion))
                    parametros_conexion = string.Format("App='{0}'", parametros_conexion);

                this.context = new ModeloConexion(autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.BD_Motor);
                this.context.Database.CommandTimeout = this.cmd_time_out;
                this.context.Database.Connection.ConnectionString = string.Format("{0};{1};", this.context.Database.Connection.ConnectionString, parametros_conexion);
                this.context.Configuration.LazyLoadingEnabled = autenticacion.BD_Entidad_Relacion;

                autenticacion.BD_String_Conn = context.Database.Connection.ConnectionString;
            }
        }





        /// <summary>
        /// Cerrar la conexión con el modelo de datos
        /// </summary>
        public void Close()
        {
            //this.context.Dispose();
            //this.context = null;
            //this.context = new ModeloGestionDocumental();
        }

        /// <summary>
        /// Desenlazar el objeto de datos del modelo
        /// </summary>
        /// <param name="entity"></param>
        public void Detach(T entity)
        {
            this.context.Detach(entity);
        }


        public ArchivoExt ObtenerRuta(string archivo_base64)
        {
            var datos = archivo_base64.Split(',');

            var datos_ext = datos[0].Split('/');

            var ext = datos_ext[1].Split(';');

            string extension = ext[0];

            string archivo = datos[1];

            ArchivoExt archivoclass = new ArchivoExt();
            archivoclass.ext = extension;
            archivoclass.archivo = archivo;

            return archivoclass;
        }

        public string ObtenerNombreTabla(string tabla)
        {
            // "{System.Data.Entity.DynamicProxies.TblCrmIncidentes_det_6A06A4EE27E2B264899BFC19058750D0DA492F3E248D909EFA9A3C6822186472}";
            string datos = tabla.Replace("System.Data.Entity.DynamicProxies.", "");
            var picar_nombre_tabla = datos.Split('_');

            return picar_nombre_tabla[0];
        }




        public class ArchivoExt
        {
            public string ext { get; set; }
            public string archivo { get; set; }
        }

    }
}