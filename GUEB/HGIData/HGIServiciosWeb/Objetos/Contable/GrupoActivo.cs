using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class GrupoActivo
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblGrupoActivos">objeto de base de datos</param>
        /// <returns type="GrupoActivo">objeto de servicios</returns>
        public static GrupoActivo Convertir(TblGrupoActivos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblGrupoActivos", "GrupoActivo"));

                GrupoActivo retorno = new GrupoActivo();

                retorno.Codigo = objeto_bd.StrIdGrupoActivo;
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
        /// <param name="_objeto_serv" type="GrupoActivo">objeto de servicios</param>
        /// <returns type="TblGrupoActivos">objeto de base de datos</returns>
        /// 
        public TblGrupoActivos Convertir(Sucursal objeto_ws)
        {
            try
            {
                TblGrupoActivos retorno = new TblGrupoActivos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "GrupoActivo", "GrupoActivo"));

                //objeto_ws.Validar();

                retorno.StrIdGrupoActivo = objeto_ws.Codigo;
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
