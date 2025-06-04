using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoImagen
    {
        public int IdImagen { get; set; }
        public string Tabla { get; set; }
        public string CodigoProducto { get; set; }
        public string Descripcion { get; set; }
        public int Orden { get; set; }
        //public System.Data.Linq.Binary Imagen { get; set; } 
        // Posible solución public byte[] Imagen { get; set; }
        public string Archivo { get; set; }
        public string NombreArchivo { get; set; }
        public short CodigoEmpresa { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblImagenes">objeto de base de datos</param>
        /// <returns type="ProductoImagen">objeto de servicios</returns>
        public ProductoImagen Convertir(TblImagenes objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblImagenes"));

                ProductoImagen retorno = new ProductoImagen();

                retorno.Tabla = objeto_bd.StrTabla;
                retorno.CodigoProducto = objeto_bd.StrIdCodigo;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Orden = objeto_bd.IntOrden;
                //retorno.Imagen = objeto_bd.Imagen;
                retorno.Archivo = objeto_bd.StrArchivo;
                //retorno.NombreArchivo = Path.GetFileName(retorno.Archivo);
                retorno.CodigoEmpresa = objeto_bd.IntEmpresa;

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
        /// <param name="objeto_ws" type="ProductoImagen">objeto de servicios</param>
        /// <returns type="TblImagenes">objeto de base de datos</returns>
        public TblImagenes Convertir(ProductoImagen objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ProductoImagen"));

                TblImagenes retorno = new TblImagenes();

                retorno.StrTabla = objeto_ws.Tabla;
                retorno.StrIdCodigo = objeto_ws.CodigoProducto;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntOrden = objeto_ws.Orden;
                //retorno.Imagen = objeto_ws.Imagen;
                retorno.StrArchivo = objeto_ws.Archivo;
                retorno.IntEmpresa = objeto_ws.CodigoEmpresa;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
