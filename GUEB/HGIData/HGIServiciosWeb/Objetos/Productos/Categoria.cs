using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Categoria
    {
        public string IdCategoria { get; set; }
        public string Descripcion { get; set; }
        public string IdCategoriaPadre { get; set; }
        public bool Estado { get; set; }
        public bool Menu { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblCategoriasProd">objeto de base de datos</param>
        /// <returns type="Categoria">objeto de servicios</returns>
        public static Categoria Convertir(TblCategoriasProd objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblCategoriasProd"));

                Categoria retorno = new Categoria();

                retorno.IdCategoria = objeto_bd.StrIdCategoria;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.IdCategoriaPadre = objeto_bd.StrIdCategoriaPadre;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Menu = objeto_bd.IntMenu;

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
        /// <param name="objeto_ws" type="Categoria">objeto de servicios</param>
        /// <returns type="TblCategoriasProd">objeto de base de datos</returns>
        public TblCategoriasProd Convertir(Categoria objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Categoria"));

                TblCategoriasProd retorno = new TblCategoriasProd();

                retorno.StrIdCategoria = objeto_ws.IdCategoria;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrIdCategoriaPadre = objeto_ws.IdCategoriaPadre;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntMenu = objeto_ws.Menu;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
