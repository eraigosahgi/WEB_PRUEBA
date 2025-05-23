using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Funciones
{
    public class Cl_Colores
    {
        #region Convertir
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// onvierte los colores a formato hexadecimal o rgba
        /// </summary>
        /// <param name="color">color</param>
        /// <returns>Convierte los colores</returns>
        public string ConvertirColor(int color)
        {
            if (color != 0)
                return string.Format("{0},{1},{2},{3}", System.Drawing.Color.FromArgb(color).R, System.Drawing.Color.FromArgb(color).G, System.Drawing.Color.FromArgb(color).B, System.Drawing.Color.FromArgb(color).A);
            else
                return System.Drawing.Color.LightGray.ToString();
        }
        #endregion
    }
}
