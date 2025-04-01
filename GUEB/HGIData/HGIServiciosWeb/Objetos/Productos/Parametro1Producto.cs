using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Parametro1Producto
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblProdParametro1">objeto de base de datos</param>
        /// <returns type="Parametro1Producto">objeto de servicios</returns>
        public Parametro1Producto Convertir(TblProdParametro1 objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblProdParametro1", "Parametro1Producto"));

                Parametro1Producto retorno = new Parametro1Producto();
                retorno.Codigo = objeto_bd.StrIdPParametro1;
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
        /// <param name="_objeto_serv" type="Parametro1Producto">objeto de servicios</param>
        /// <returns type="TblProdParametro1">objeto de base de datos</returns>
        public TblProdParametro1 Convertir(Parametro1Producto objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Parametro1Producto", "Parametro1Producto"));

                //objeto_ws.Validar();

                TblProdParametro1 retorno = new TblProdParametro1();
                retorno.StrIdPParametro1 = objeto_ws.Codigo;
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
