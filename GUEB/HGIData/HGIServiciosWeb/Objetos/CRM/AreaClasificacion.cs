using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AreaClasificacion
    {
        public string CodigoArea { get; set; }
        public short Tipo { get; set; }
        public short Codigo { get; set; }
        public string Nombre { get; set; }
        public int Color { get; set; }
        public string ColorHexadecimal { get; set; }
        public string ColorRgba { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de servicios</param>
        /// <returns></returns>
        public AreaClasificacion Convertir(TblAgendaEstados objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "areaEstados", "TblAgendaEstados"));

                AreaClasificacion retorno = new AreaClasificacion();

                //Conversión de valor del color tipo string a hexadecimal.
                int number = objeto_bd.StrValor;
                string hex = number.ToString("x");
                if (number != 0)
                {
                    retorno.ColorHexadecimal = "#" + hex.Substring(0, 6);
                    //conversion del valor del color tipo string a RGBA
                    retorno.ColorRgba = string.Format("{0};{1};{2};{3}", ColorTranslator.FromHtml(retorno.ColorHexadecimal).R, ColorTranslator.FromHtml(retorno.ColorHexadecimal).G, ColorTranslator.FromHtml(retorno.ColorHexadecimal).B, ColorTranslator.FromHtml(retorno.ColorHexadecimal).A);
                }
                retorno.Codigo = objeto_bd.IntCodigo;
                retorno.CodigoArea = objeto_bd.StrIdArea;
                retorno.Nombre = objeto_bd.StrNombre;
                retorno.Tipo = objeto_bd.IntTipo;
                retorno.Color = objeto_bd.StrValor;
                return retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" >objeto de servicios</param>
        /// <returns type="TblAgendaEstados">objeto de base de datos</returns>
        public TblAgendaEstados Convertir(AreaClasificacion objeto_ws)
        {
            try
            {
                TblAgendaEstados retorno = new TblAgendaEstados();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "areaClasificacion"));

                retorno.IntCodigo = objeto_ws.Codigo;
                retorno.StrIdArea = objeto_ws.CodigoArea;
                retorno.StrNombre = objeto_ws.Nombre;
                retorno.IntTipo = objeto_ws.Tipo;
                retorno.StrValor = objeto_ws.Color;
                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
