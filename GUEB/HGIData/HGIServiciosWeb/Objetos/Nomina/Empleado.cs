using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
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
        public string TipoSalarioTexto
        {
            get
            {
                switch (TipoSalario)
                {
                    case "F": return "Salario Fijo";
                    case "V": return "Salario Variable";
                    default: return "";
                }
            }
        }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblEmpleados">objeto de base de datos</param>
		/// <returns type="Empleado">objeto de servicios</returns>
		public Empleado Convertir(TblEmpleados objeto_bd, bool incluir_foto = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblEmpleados", "Empleado"));

                Empleado retorno = new Empleado();
                retorno.Codigo = objeto_bd.StrIdEmpleado;
                retorno.Nombre = objeto_bd.StrNombre;
                retorno.PrimerApellido = objeto_bd.StrPApellido;
                retorno.SegundoApellido = objeto_bd.StrSApellido;
                retorno.PrimerNombre = objeto_bd.StrPNombre;
                retorno.SegundoNombre = objeto_bd.StrSNombre;
                retorno.TipoId = objeto_bd.StrTipoId;
                retorno.Identificacion = objeto_bd.StrIdentificacion;
                retorno.CiudadCedula = objeto_bd.StrCiudadDoc;
                retorno.DigitoVerificacion = objeto_bd.IntDv;

                if (incluir_foto && objeto_bd.Foto != null)
                    retorno.Foto = objeto_bd.Foto.ToArray();

                retorno.Direccion = objeto_bd.StrDireccion;
                retorno.CiudadDireccion = objeto_bd.StrCiudadDir;
                retorno.Telefono1 = objeto_bd.StrTelefono1;
                retorno.Email = objeto_bd.StrMail;
                retorno.Celular = objeto_bd.StrCelular;

                retorno.FechaNacimiento = objeto_bd.DatFecNac;

                retorno.CiudadNacimiento = objeto_bd.StrCiudadNac;
                retorno.EstadoCivil = objeto_bd.StrEstadoCivil;
                retorno.ContratoActual = objeto_bd.IntContratoActual;
                retorno.Regimen = objeto_bd.IntRegimen;
                retorno.SalarioIntegral = objeto_bd.IntSalarioIntegral;
                retorno.TipoSalario = objeto_bd.StrTipoSalario;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.TipoSangre = objeto_bd.StrTipoSangre;
                retorno.Sexo = objeto_bd.BolSexo;
                retorno.Conyuge = objeto_bd.StrConyugue;
                retorno.Hijos = objeto_bd.IntHijos;
                retorno.Vivienda = objeto_bd.IntVivienda;
                retorno.Vehiculo = objeto_bd.IntVehiculo;

                retorno.Cargo = objeto_bd.StrCargo;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.SubtipoCotizante = objeto_bd.IntSubTipoCotizante;
                retorno.FondoPensiones = objeto_bd.StrFondoPensiones;
                retorno.FondoCesantias = objeto_bd.StrFondoCesantias;
                retorno.FondoSalud = objeto_bd.StrFondoSalud;
                retorno.CiudadLaboral = objeto_bd.StrCiudadLab;
                retorno.ASF = objeto_bd.StrASF;
                retorno.TarifaArp = objeto_bd.StrTarifaArp;
                //retorno.UpcAdicional = objeto_bd.InTUpcAdicional;
                retorno.FormaPago = objeto_bd.InTFormaPago;
                retorno.EntidadFinanciera = objeto_bd.StrEntidadF;
                retorno.TipoCuenta = objeto_bd.IntTipoCuenta;
                retorno.CuentaBancaria = objeto_bd.StrCuentaBancaria;
                retorno.PagaTransporte = objeto_bd.IntPagaTransporte;
                retorno.HorasDia = objeto_bd.IntHorasDia;
                retorno.Marcado = objeto_bd.IntMarcado;
                retorno.Turno = objeto_bd.IntTurno;

                retorno.ProcedimientoRF = objeto_bd.IntProcRf;

                retorno.PorcentajeRfP2 = objeto_bd.IntPorcentajeRfP2;
                retorno.AportePension = objeto_bd.IntAportePension;
                retorno.AporteVoluntarioPension = objeto_bd.IntApoVolPension;
                //retorno.MedicinaPrepagaEducacion = objeto_bd.IntMedPrepEdu;
                retorno.AporteSalud = objeto_bd.IntAporteSalud;
                retorno.PromedioRF = objeto_bd.IntPromedioRf;
                retorno.AuditaRF = objeto_bd.IntAuditaRf;
                retorno.DeclaraRenta = objeto_bd.IntDeclaraRenta;
                retorno.Anotaciones = objeto_bd.StrAnotaciones;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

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
        /// <param name="objeto_ws" type="Empleado">objeto de servicios</param>
        /// <returns type="TblEmpleados">objeto de base de datos</returns>
        public TblEmpleados Convertir(Empleado objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Empleado", "Empleado"));

                //objeto_ws.Validar();

                TblEmpleados retorno = new TblEmpleados();
                retorno.StrIdEmpleado = objeto_ws.Codigo;
                retorno.StrNombre = objeto_ws.Nombre;
                retorno.StrPApellido = objeto_ws.PrimerApellido;
                retorno.StrSApellido = objeto_ws.SegundoApellido;
                retorno.StrPNombre = objeto_ws.PrimerNombre;
                retorno.StrSNombre = objeto_ws.SegundoNombre;
                retorno.StrTipoId = objeto_ws.TipoId;
                retorno.StrIdentificacion = objeto_ws.Identificacion;
                retorno.StrCiudadDoc = objeto_ws.CiudadCedula;
                retorno.IntDv = objeto_ws.DigitoVerificacion;

                retorno.Foto = objeto_ws.Foto;

                retorno.StrDireccion = objeto_ws.Direccion;
                retorno.StrCiudadDir = objeto_ws.CiudadDireccion;
                retorno.StrTelefono1 = objeto_ws.Telefono1;
                retorno.StrMail = objeto_ws.Email;
                retorno.StrCelular = objeto_ws.Celular;

                retorno.DatFecNac = objeto_ws.FechaNacimiento;

                retorno.StrCiudadNac = objeto_ws.CiudadNacimiento;
                retorno.StrEstadoCivil = objeto_ws.EstadoCivil;
                retorno.IntContratoActual = objeto_ws.ContratoActual;
                retorno.IntRegimen = objeto_ws.Regimen;
                retorno.IntSalarioIntegral = objeto_ws.SalarioIntegral;
                retorno.StrTipoSalario = objeto_ws.TipoSalario;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.StrTipoSangre = objeto_ws.TipoSangre;
                retorno.BolSexo = objeto_ws.Sexo;
                retorno.StrConyugue = objeto_ws.Conyuge;
                retorno.IntHijos = objeto_ws.Hijos;
                retorno.IntVivienda = objeto_ws.Vivienda;
                retorno.IntVehiculo = objeto_ws.Vehiculo;

                retorno.StrCargo = objeto_ws.Cargo;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.IntSubTipoCotizante = objeto_ws.SubtipoCotizante;
                retorno.StrFondoPensiones = objeto_ws.FondoPensiones;
                retorno.StrFondoCesantias = objeto_ws.FondoCesantias;
                retorno.StrFondoSalud = objeto_ws.FondoSalud;
                retorno.StrCiudadLab = objeto_ws.CiudadLaboral;
                retorno.StrASF = objeto_ws.ASF;
                retorno.StrTarifaArp = objeto_ws.TarifaArp;
                //retorno.InTUpcAdicional = objeto_ws.UpcAdicional;
                retorno.InTFormaPago = objeto_ws.FormaPago;
                retorno.StrEntidadF = objeto_ws.EntidadFinanciera;
                retorno.IntTipoCuenta = objeto_ws.TipoCuenta;
                retorno.StrCuentaBancaria = objeto_ws.CuentaBancaria;
                retorno.IntPagaTransporte = objeto_ws.PagaTransporte;
                retorno.IntHorasDia = objeto_ws.HorasDia;
                retorno.IntMarcado = objeto_ws.Marcado;
                retorno.IntTurno = objeto_ws.Turno;

                retorno.IntProcRf = objeto_ws.ProcedimientoRF;

                retorno.IntPorcentajeRfP2 = objeto_ws.PorcentajeRfP2;
                retorno.IntAportePension = objeto_ws.AportePension;
                retorno.IntApoVolPension = objeto_ws.AporteVoluntarioPension;
                //retorno.IntMedPrepEdu = objeto_ws.MedicinaPrepagaEducacion;
                retorno.IntAporteSalud = objeto_ws.AporteSalud;
                retorno.IntPromedioRf = objeto_ws.PromedioRF;
                retorno.IntAuditaRf = objeto_ws.AuditaRF;
                retorno.IntDeclaraRenta = objeto_ws.DeclaraRenta;
                retorno.StrAnotaciones = objeto_ws.Anotaciones;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
