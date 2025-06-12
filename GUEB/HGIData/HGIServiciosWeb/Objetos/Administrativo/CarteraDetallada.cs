using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CarteraDetallada : Cartera
    {
        public Tercero Tercero { get; set; }
        public Zona ZonaTercero { get; set; }
        public Vendedor Vendedor { get; set; }

        /// <summary>
        /// Constructor del objeto
        /// </summary>
        public CarteraDetallada(Cartera cartera, Tercero tercero, Zona zona, Vendedor vendedor = null)
        {
            this.Anyo = cartera.Anyo;
            this.Cuota = cartera.Cuota;
            this.Documento = cartera.Documento;
            this.CodigoTercero = cartera.CodigoTercero;
            this.Edad = cartera.Edad;
            this.CodigoEmpresa = cartera.CodigoEmpresa;
            this.Fecha = cartera.Fecha;
            this.FechaVencimiento = cartera.FechaVencimiento;
            this.Grupo = cartera.Grupo;
            this.Intereses = cartera.Intereses;
            this.Periodo = cartera.Periodo;
            this.SaldoFinal = cartera.SaldoFinal;
            this.SaldoInicial = cartera.SaldoInicial;
            this.TipoCartera = cartera.TipoCartera;
            this.Transaccion = cartera.Transaccion;
            this.ValorDocumento = cartera.ValorDocumento;
            this.ValorGeneradoPeriodo = cartera.ValorGeneradoPeriodo;
            this.ValorPagadoPeriodo = cartera.ValorPagadoPeriodo;
            this.CodigoLocal = cartera.CodigoLocal;
            this.DescripcionLocal = cartera.DescripcionLocal;
            this.ProgramacionPago = cartera.ProgramacionPago;
            this.DocumentoReferencia = cartera.DocumentoReferencia;
            this.CodigoVendedor = cartera.CodigoVendedor;
            this.CodigoClase = cartera.CodigoClase;

            if (tercero != null)
                this.Tercero = tercero;

            if (zona != null)
                this.ZonaTercero = zona;

            if (vendedor != null)
                this.Vendedor = vendedor;
        }


    }
}
