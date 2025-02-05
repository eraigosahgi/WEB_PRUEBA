using System;

namespace HGIData.HGIServiciosWeb
{
    public class Cartera 
    {
        public int Posicion { get; set; }
        public short CodigoEmpresa { get; set; }
        public short Anyo { get; set; }
        public short Periodo { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public string CodigoTercero { get; set; }
        public string CodigoVendedor { get; set; }
        public string CodigoLocal { get; set; }
        public string Cuota { get; set; }
        public string Grupo { get; set; }
        public string TipoCartera { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Edad { get; set; }
        public decimal ValorDocumento { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal ValorGeneradoPeriodo { get; set; }
        public decimal ValorPagadoPeriodo { get; set; }
        public decimal SaldoFinal { get; set; }
        public decimal Intereses { get; set; }
        public string DescripcionLocal { get; set; }
        public Error Error { get; set; }
        public string DocumentoReferencia { get; set; }
        public string CodigoClase { get; set; }
        public DateTime ProgramacionPago { get; set; }
        #region Constructores

        /// <summary>
        /// Constructor del objeto
        /// </summary>
        public Cartera() { }

        #endregion
    }
}
