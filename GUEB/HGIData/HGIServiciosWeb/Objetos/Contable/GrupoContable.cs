using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Contable
{
    public class GrupoContable
    {
        public short Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto" type="TblConGrupos">objeto de base de datos</param>
		/// <returns type="GrupoContable">objeto de servicios</returns>
		public static GrupoContable Convertir(TblConGrupos objeto_bd)
        {
            try
            {
                GrupoContable retorno = new GrupoContable();

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblConGrupos", "GrupoContable"));

                retorno.Codigo = objeto_bd.IntIdConGrupo;
                retorno.Descripcion = objeto_bd.StrDescripcion;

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
        /// <param name="_objeto_serv" type="GrupoContable">objeto de servicios</param>
        /// <returns type="TblConGrupos">objeto de base de datos</returns>
        public TblConGrupos Convertir(GrupoContable objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "GrupoContable", "GrupoActivo"));

                //objeto_ws.Validar();

                TblConGrupos retorno = new TblConGrupos();
                retorno.IntIdConGrupo = objeto_ws.Codigo;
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
