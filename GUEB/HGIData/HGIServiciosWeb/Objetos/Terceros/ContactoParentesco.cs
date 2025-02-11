using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class ContactoParentesco
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto">_objeto</param>
		/// <returns></returns>
		public ContactoParentesco Convertir(TblParentesco objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblParentesco"));

                ContactoParentesco retorno = new ContactoParentesco();
                retorno.Codigo = objeto_bd.StrIdParentesco;
                retorno.Descripcion = objeto_bd.StrDescripcion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto">_objeto</param>
        /// <returns></returns>
        public TblParentesco Convertir(ContactoParentesco objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ContactoParentesco"));

                TblParentesco retorno = new TblParentesco();
                retorno.StrIdParentesco = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
