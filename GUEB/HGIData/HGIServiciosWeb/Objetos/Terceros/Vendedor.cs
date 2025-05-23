using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Vendedor
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string CodigoCargo { get; set; }
        private string Cedula { get; set; }
        public string CodigoSupervisor { get; set; }
        public System.Nullable<short> ListaPrecio { get; set; }
        public string CodigoReferencia { get; set; }
        public string Clave { get; set; }
        public System.Nullable<short> Estado { get; set; }
        public string Dato1 { get; set; }
        public string CodigoSucursal { get; set; }
        public Error Error { get; set; }

        #region Constructores 

        /// <summary>
        /// Constructor del objeto
        /// </summary>
        public Vendedor()
        {
            this.Codigo = "0";
            this.Nombre = "";
            this.CodigoCargo = "0";
            this.Cedula = "";
            this.CodigoSupervisor = "0";
            this.ListaPrecio = 0;
            this.CodigoReferencia = "0";
            this.Clave = "";
            this.Estado = 1;
            this.Dato1 = "";
        }
        #endregion

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblVendedores">objeto de base de datos</param>
        /// <returns type="Vendedor">objeto de servicios</returns>
        public Vendedor Convertir(TblVendedores objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "vendedor", "Vendedor"));

                Vendedor retorno = new Vendedor();
                retorno.Codigo = objeto_bd.StrIdVendedor.FormatString();
                retorno.Nombre = objeto_bd.StrNombre.FormatString();
                retorno.CodigoCargo = objeto_bd.StrCargo;
                retorno.CodigoSupervisor = objeto_bd.StrSupervisor.FormatString();
                retorno.ListaPrecio = (objeto_bd.IntListaPrecios.HasValue) ? (objeto_bd.IntListaPrecios.Value) : (short)0;
                retorno.CodigoReferencia = objeto_bd.StrReferencia;
                retorno.Dato1 = (objeto_bd.StrVendDato1 != null) ? objeto_bd.StrVendDato1 : "";
                retorno.Clave = objeto_bd.StrPwd;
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
        /// <param name="vendedor_serv" type="Vendedor">objeto de servicios</param>
        /// <returns type="TblVendedores">objeto de base de datos</returns>
        public TblVendedores Convertir(Vendedor objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Vendedor"));

                //objeto_ws.Validar();

                TblVendedores retorno = new TblVendedores();
                retorno.StrIdVendedor = objeto_ws.Codigo.FormatString();
                retorno.StrNombre = objeto_ws.Nombre.FormatString();
                retorno.IntEstado = (objeto_ws.Estado.HasValue) ? objeto_ws.Estado.Value : (short)0;
                retorno.IntListaPrecios = objeto_ws.ListaPrecio;
                retorno.StrCargo = objeto_ws.CodigoCargo;
                retorno.StrSupervisor = objeto_ws.CodigoSupervisor;
                retorno.StrPwd = objeto_ws.Clave;
                retorno.StrReferencia = objeto_ws.CodigoReferencia;
                retorno.StrVendDato1 = objeto_ws.Dato1;
                retorno.StrSucursal = objeto_ws.CodigoSucursal;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
