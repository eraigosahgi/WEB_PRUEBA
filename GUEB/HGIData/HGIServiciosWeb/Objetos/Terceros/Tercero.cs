using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Tercero
    {
        public string NumeroIdentificacion { get; set; }
        public string CodigoAuxiliar { get; set; }
        public string Nombre { get; set; }
        public string TipoIdentificacion { get; set; }
        public short DigitoVerificacion { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Nombre1 { get; set; }
        public string Nombre2 { get; set; }
        public string NombreComercial { get; set; }
        public string Direccion { get; set; }
        public string DireccionAlterna { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Fax { get; set; }
        public string CodigoTipoTercero { get; set; }
        public short Plazo { get; set; }
        public string CodigoVendedor { get; set; }
        public string CodigoCiudad { get; set; }
        public string DescripcionCiudad { get; set; }
        public string CodigoBarrio { get; set; }
        public string CodigoSector { get; set; }
        public string CodigoSucursal { get; set; }
        public string CodigoActividadEconomica { get; set; }
        public short CodigoTipoPersona { get; set; }
        public short CodigoRegimenTributario { get; set; }
        public short Responsabilidad05 { get; set; }
        public short Responsabilidad07 { get; set; }
        public short Responsabilidad09 { get; set; }
        public short Responsabilidad35 { get; set; }
        public short AutoRetenedor { get; set; }
        public short GranContribuyente { get; set; }
        public string RepresentanteLegal { get; set; }
        public string ContactoComercial { get; set; }
        public string ContactoCartera { get; set; }
        public string Email { get; set; }
        public string PaginaWeb { get; set; }
        public long Cupo { get; set; }
        public decimal Descuento { get; set; }
        public decimal DescuentoAuxiliar { get; set; }
        public string Contacto1 { get; set; }
        public string Contacto2 { get; set; }
        public short Estado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaUltimaNegociacion { get; set; }
        public short ManejaBaseRteFte { get; set; }
        public short ManejaBaseRteIva { get; set; }
        public short CodigoTipoCuentaBancaria { get; set; }
        public string NumeroCuentaBancaria { get; set; }
        public string CodigoEntidadBancaria { get; set; }
        public short ManejaRteIca { get; set; }
        public string CodigoParametro1 { get; set; }
        public string CodigoParametro2 { get; set; }
        public decimal Puntos { get; set; }
        public short Marcado { get; set; }
        public decimal DatoN1 { get; set; }
        public decimal DatoN2 { get; set; }
        public string DatoTexto0 { get; set; }
        public string DatoTexto1 { get; set; }
        public string DatoTexto2 { get; set; }
        public string DatoTexto3 { get; set; }
        public string DatoTexto4 { get; set; }
        public string DatoTexto5 { get; set; }
        public string DatoTexto6 { get; set; }
        public string DatoTexto7 { get; set; }
        public short ActualizaNombre { get; set; }
        public string CodigoRepresentanteLegal { get; set; }
        public string CodigoEan { get; set; }
        public DateTime? FechaRetiro { get; set; }
        public string CodigoCausaRetiro { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public List<TerceroVinculado> Vinculados { get; set; }
        public List<TerceroProducto> ProductosPrecios { get; set; }
        public string Observaciones { get; set; }
        public string CategoriaPuntos { get; set; }
        public string ProveedorTecnologico { get; set; }
        public Guid IdSeguridad { get; set; }
        public DateTime? FechaCambioEstado { get; set; }
        public string CodigoPostal { get; set; }
        public string EmailFacturaElectronica { get; set; }
        public short ContratoEstabilidad { get; set; }


        public Tercero()
        {
            this.Nombre = "Nombre";
            this.TipoIdentificacion = "NI";
            this.CodigoTipoTercero = "1";
            this.CodigoVendedor = "0";
            this.CodigoCiudad = "0";
            this.CodigoBarrio = "0";
            this.CodigoSector = "0";
            this.CodigoActividadEconomica = "01";
            this.CodigoTipoPersona = 1;
            this.Responsabilidad05 = 1;
            this.Responsabilidad07 = 1;
            this.Responsabilidad35 = 1;
            this.Estado = 1;
            this.FechaIngreso = DateTime.Now;
            this.FechaUltimaNegociacion = DateTime.Now;
            this.CodigoParametro1 = "0";
            this.CodigoParametro2 = "0";
            this.CodigoRepresentanteLegal = "0";
            this.CodigoRegimenTributario = 0;
            this.Descuento = 0;
            this.Puntos = 0;
            this.CategoriaPuntos = "0";
            //this.PorGenDocAux = 0;
            //this.SaldoInicial = 0;
            //this.SaldoFinal = 0;            
            //this.Dato0 = 0;
            //this.Dato1 = 0;
            //this.Dato2 = 0;
        }



        /// <summary>
        /// Calcula el digito de verificación de un documento 
        /// </summary>
        /// <param name="documento_tercero" type="string">documento de identificación</param>
        /// <returns type="int">digito de verificación</returns>
        public static short CalcularDv(string documento_tercero)
        {
            int documento;
            int dv = 0;

            if (!string.IsNullOrEmpty(documento_tercero))
            {
                if (Int32.TryParse(documento_tercero, out documento))
                {
                    Int32[] vpri = new int[16];

                    string str_documento = documento_tercero;

                    int x = 0, y = 0, z = str_documento.Length;
                    vpri[1] = 3;
                    vpri[2] = 7;
                    vpri[3] = 13;
                    vpri[4] = 17;
                    vpri[5] = 19;
                    vpri[6] = 23;
                    vpri[7] = 29;
                    vpri[8] = 37;
                    vpri[9] = 41;
                    vpri[10] = 43;
                    vpri[11] = 47;
                    vpri[12] = 53;
                    vpri[13] = 59;
                    vpri[14] = 67;
                    vpri[15] = 71;

                    for (int i = 0; i < z; i++)
                    {
                        y = Convert.ToInt32(documento_tercero.Substring(i, 1));
                        x += (y * vpri[z - i]);
                    }
                    y = x % 11;

                    if (y > 1)
                    {
                        dv = 11 - y;
                    }
                    else
                    {
                        dv = y;
                    }
                }
            }
            return (short)dv;
        }

    }
}
