using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Empleado
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string TipoId { get; set; }
        public string Identificacion { get; set; }
        public string CiudadCedula { get; set; }
        public string DigitoVerificacion { get; set; }
        public byte[] Foto { get; set; }
        public string Direccion { get; set; }
        public string CiudadDireccion { get; set; }
        public string Telefono1 { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public System.Nullable<System.DateTime> FechaNacimiento { get; set; }
        public string CiudadNacimiento { get; set; }
        public short EstadoCivil { get; set; }
        public short ContratoActual { get; set; }
        public string Regimen { get; set; }
        public short SalarioIntegral { get; set; }
        public string TipoSalario { get; set; }
        public int Estado { get; set; }
        public string TipoSangre { get; set; }
        public int Sexo { get; set; }
        public string Conyuge { get; set; }
        public short Hijos { get; set; }
        public short Vivienda { get; set; }
        public short Vehiculo { get; set; }
        public string Cargo { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public short SubtipoCotizante { get; set; }
        public string FondoPensiones { get; set; }
        public string FondoCesantias { get; set; }
        public string FondoSalud { get; set; }
        public string CiudadLaboral { get; set; }
        public string ASF { get; set; }
        public string TarifaArp { get; set; }
        public int UpcAdicionall { get; set; }
        public short FormaPago { get; set; }
        public string EntidadFinanciera { get; set; }
        public short TipoCuenta { get; set; }
        public string CuentaBancaria { get; set; }
        public short PagaTransporte { get; set; }
        public decimal HorasDia { get; set; }
        public short Marcado { get; set; }
        public int Turno { get; set; }
        public System.Nullable<short> ProcedimientoRF { get; set; }
        public decimal PorcentajeRfP2 { get; set; }
        public decimal AportePension { get; set; }
        public decimal AporteVoluntarioPension { get; set; }
        public decimal AporteSalud { get; set; }
        public decimal PromedioRF { get; set; }
        public short AuditaRF { get; set; }
        public short DeclaraRenta { get; set; }
        public string Anotaciones { get; set; }
        public string TipoSalarioTexto { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }




    }
}
