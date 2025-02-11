using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroContacto
    {
        public string Celular { get; set; }
        public Nullable<DateTime> FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string IdContacto { get; set; }
        public string IdTercero { get; set; }
        public string ParentescoCodigo { get; set; }
        public string ParentescoDescripcion { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblTerceros">objeto de base de datos</param>
		/// <param name="objeto_bd" type="bool">objeto de base de datos</param>
		/// <returns type="Tercero">objeto de servicios</returns>
		public TerceroContacto Convertir(TblContactos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblContactos"));

                TerceroContacto retorno = new TerceroContacto();
                retorno.Apellidos = objeto_bd.StrApellidos;
                retorno.Nombres = objeto_bd.StrNombres;
                retorno.Celular = objeto_bd.StrCelular;
                retorno.FechaNacimiento = objeto_bd.DatFechaNac;
                retorno.IdContacto = objeto_bd.StrIdContacto;
                retorno.Telefono = objeto_bd.StrTelefono;
                retorno.IdTercero = objeto_bd.StrTercero;
                retorno.ParentescoCodigo = objeto_bd.StrParentesco;
                retorno.ParentescoDescripcion = (objeto_bd.TblParentesco != null) ? objeto_bd.TblParentesco.StrDescripcion : string.Empty;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
