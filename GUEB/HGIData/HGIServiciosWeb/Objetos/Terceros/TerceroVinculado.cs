using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroVinculado
    {
        public string CodigoTercero { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string CodigoZona { get; set; }
        public string DescripcionZona { get; set; }
        public string CodigoSector { get; set; }
        public string DescripcionSector { get; set; }
        public string CodigoBarrio { get; set; }
        public string DescripcionBarrio { get; set; }
        public string Telefono { get; set; }
        public string CodigoVendedor { get; set; }
        public string NombreVendedor { get; set; }
        public string CodigoEan { get; set; }
        public Error Error { get; set; }
        public string Contacto { get; set; }
        public string CodigoBodega { get; set; }
        public string CodigoTipoTercero { get; set; }

        public TerceroVinculado()
        {
            this.Codigo = "0";
            this.CodigoZona = "01";
            this.CodigoSector = "01";
            this.CodigoBarrio = "0";
            this.CodigoVendedor = "0";
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd">objeto_bd</param>
        /// <returns>Objeto de servicios</returns>
        public static TerceroVinculado Convertir(TblVinculados objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblVinculados"));

                TerceroVinculado vinculado = new TerceroVinculado();

                vinculado.CodigoTercero = objeto_bd.StrTercero;
                vinculado.Codigo = objeto_bd.IntIdVinculado;
                vinculado.Nombre = objeto_bd.StrNombre;
                vinculado.Direccion = objeto_bd.StrDireccion;
                vinculado.CodigoZona = objeto_bd.StrZona;
                vinculado.CodigoSector = objeto_bd.StrSector;
                vinculado.CodigoBarrio = objeto_bd.StrBarrio;
                vinculado.Telefono = objeto_bd.StrTelefono;
                vinculado.CodigoVendedor = objeto_bd.StrVendedor;
                vinculado.CodigoEan = objeto_bd.StrEan;
                vinculado.Contacto = objeto_bd.StrContacto;
                vinculado.NombreVendedor = objeto_bd.TblVendedores.StrNombre;

                return vinculado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }





    }
}
