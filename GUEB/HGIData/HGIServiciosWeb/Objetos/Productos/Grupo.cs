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
        public Grupo Convertir(TblGrupos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "tblgrupos", "grupo"));

                Grupo retorno = new Grupo();

                retorno.Codigo = objeto_bd.StrIdGrupo;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.Texto = objeto_bd.StrTexto;
                retorno.CodigoProducto = objeto_bd.Producto;
                retorno.CodigoTipoGrupo = objeto_bd.TipoGrupo;
                retorno.CodigoConcepto = objeto_bd.StrConcepto;
                retorno.Prioridad = objeto_bd.IntPrioridad;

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
