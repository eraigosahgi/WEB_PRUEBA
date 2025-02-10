using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Estado
    {
        public string CodigoEstado { get; set; }
        public string Descripcion { get; set; }
        public short Habilitado { get; set; }
        public short Visibilidad { get; set; }
        public short Editar { get; set; }

        public Estado Convertir(TblEstado objeto_bd)
        {
            try
            {
                Estado retorno = new Estado();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblEstado"));

                retorno.CodigoEstado = objeto_bd.IntIdEstado;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Habilitado = objeto_bd.IntEstado;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;
                retorno.Editar = objeto_bd.IntEditar;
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
        /// <returns type="TblEstado">objeto de base de datos</returns>
        public TblEstado Convertir(Estado objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Estados"));

                TblEstado retorno = new TblEstado();

                retorno.IntIdEstado = objeto_ws.CodigoEstado;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntEstado = objeto_ws.Habilitado;
                retorno.IntVisibilidad = objeto_ws.Visibilidad;
                retorno.IntEditar = objeto_ws.Editar;
                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
