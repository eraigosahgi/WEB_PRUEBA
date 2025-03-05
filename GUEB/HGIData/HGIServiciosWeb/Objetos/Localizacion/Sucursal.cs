using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Sucursal
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public short Estado { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblSucursales">objeto de base de datos</param>
		/// <returns type="Sucursal">objeto de servicios</returns>
		public static Sucursal Convertir(TblSucursales objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblSucursales", "Sucursal"));

                Sucursal retorno = new Sucursal();

                retorno.Codigo = objeto_bd.StrIdSucursal;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Estado = objeto_bd.IntEstado;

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
        /// <param name="objeto_ws" type="Sucursal">objeto de servicios</param>
        /// <returns type="TblSucursales">objeto de base de datos</returns>
        public TblSucursales Convertir(Sucursal objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Sucursal", "Sucursal"));

                //objeto_ws.Validar();

                TblSucursales retorno = new TblSucursales();

                retorno.StrIdSucursal = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntEstado = objeto_ws.Estado;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
