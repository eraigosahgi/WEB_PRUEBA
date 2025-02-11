using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
     public class Grupo
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CodigoLinea { get; set; }
        public decimal Porcentaje { get; set; }
        public string Texto { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoTipoGrupo { get; set; }
        public string CodigoConcepto { get; set; }
        public int Prioridad { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblGrupos">objeto de base de datos</param>
        /// <returns type="Grupo">objeto de servicios</returns>
        //public Grupo Convertir(TblGrupos objeto_bd)
        //{
        //    try
        //    {
        //        if (objeto_bd == null)
        //            throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblGrupos", "Grupo"));

        //        Grupo retorno = new Grupo(
        //            objeto_bd.StrIdGrupo,
        //            objeto_bd.StrDescripcion,
        //            objeto_bd.StrLinea,
        //            objeto_bd.IntPorcentaje,
        //            objeto_bd.StrTexto,
        //            objeto_bd.Producto,
        //            objeto_bd.TipoGrupo,
        //            objeto_bd.StrConcepto,
        //            objeto_bd.IntPrioridad);

        //        return retorno;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }
        //}

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Grupo">objeto de servicios</param>
        /// <returns type="TblGrupos">objeto de base de datos</returns>
        public TblGrupos Convertir(Grupo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Grupo", "Grupo"));

                //objeto_ws.Validar();

                TblGrupos retorno = new TblGrupos();
                retorno.StrIdGrupo = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;

                retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.IntPrioridad = objeto_ws.Prioridad;
                retorno.Producto = objeto_ws.CodigoProducto;
                retorno.StrConcepto = objeto_ws.CodigoConcepto;
                retorno.StrLinea = objeto_ws.CodigoLinea;
                retorno.StrTexto = objeto_ws.Texto;
                retorno.TipoGrupo = objeto_ws.CodigoTipoGrupo;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
