using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Bodega
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Responsable { get; set; }
        public string Tercero { get; set; }
        public System.Nullable<int> Estado { get; set; }
        public System.Nullable<int> ListaPrecio { get; set; }



        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblBodegas">objeto de base de datos</param>
        /// <returns type="Bodega">objeto de servicios</returns>
        //public Bodega Convertir(TblBodegas objeto_bd)
        //{
        //    try
        //    {
        //        if (objeto_bd == null)
        //            throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblBodegas", "Bodega"));

        //        Bodega retorno = new Bodega(
        //            objeto_bd.IntIdBodega,
        //            objeto_bd.StrBodega,
        //            objeto_bd.StrDireccion,
        //            objeto_bd.StrTelefono,
        //            objeto_bd.StrResponsable,
        //            objeto_bd.StrTercero,
        //            objeto_bd.IntEstado,
        //            objeto_bd.IntListaPrecio);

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
        /// <param name="objeto_ws" type="Bodega">objeto de servicios</param>
        /// <returns type="TblBodegas">objeto de base de datos</returns>
        public TblBodegas Convertir(Bodega objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Bodega", "Bodega"));

                //objeto_ws.Validar();

                TblBodegas retorno = new TblBodegas();
                retorno.IntIdBodega = objeto_ws.Codigo;
                retorno.StrBodega = objeto_ws.Descripcion;
                retorno.StrDireccion = objeto_ws.Direccion;
                retorno.StrTelefono = objeto_ws.Telefono;
                retorno.StrResponsable = objeto_ws.Responsable;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntListaPrecio = objeto_ws.ListaPrecio;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
