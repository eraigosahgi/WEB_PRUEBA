using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Funciones
{
    public class Cl_Imagen
    {
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Almacena las imagenes en una ruta y un formato especifico
        /// </summary>
        /// <param name="datos_imagen">datos_imagen</param>
        /// <param name="nombre_imagen">nombre_imagen</param>
        /// <param name="directorio">directorio</param>
        /// <param name="formato">formato</param>
        /// <returns>Imagen almacenada</returns>
        public bool GuardarRutaEspecifica(byte[] datos_imagen, string nombre_imagen, string directorio, ImageFormat formato)
        {
            try
            {
                string ruta = Cl_Directorio.CrearDirectorio(directorio);

                ruta = string.Format("{0}{1}.{2}", ruta, nombre_imagen, formato.ToString().ToLower());

                MemoryStream ms = new MemoryStream(datos_imagen);
                Bitmap img = new Bitmap(ms);

                // borrar imagen si existe
                Cl_Archivo.Borrar(ruta);

                // guardar la imagen
                img.Save(ruta, formato);

                img.Dispose();

                return true;
            }
            catch (Exception exec)
            {
                throw new ApplicationException(exec.Message);
            }
        }

    }
}
