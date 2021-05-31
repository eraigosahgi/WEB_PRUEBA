using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_Empleados : BaseObject<TblEmpleados>
    {

        #region Constructores 

        public Ctrl_Empleados(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblEmpleados> Consultar()
        {
            var datos = (from item in context.TblEmpleados
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblEmpleados Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblEmpleados
                         where item.StrIdEmpleado.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion 

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblEmpleados Insertar(TblEmpleados objeto)
        {
            TblEmpleados objeto_retorno = null;
            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto_retorno);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEmpleado);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblEmpleados Actualizar(TblEmpleados objeto)
        {
            TblEmpleados objeto_retorno = null;
            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdEmpleado);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrNombre = objeto.StrNombre;

                #region CamposDividosPorTabs

                /* GENERAL */

                objeto_retorno.StrTipoId = objeto.StrTipoId;
                objeto_retorno.StrPApellido = objeto.StrPApellido;
                objeto_retorno.StrSApellido = objeto.StrSApellido;
                objeto_retorno.StrPNombre = objeto.StrPNombre;
                objeto_retorno.StrSNombre = objeto.StrSNombre;
                objeto_retorno.StrDireccion = objeto.StrDireccion;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.StrMail = objeto.StrMail;

                /* LABORAL */

                objeto_retorno.IntTurno = objeto.IntTurno;
                objeto_retorno.StrCiudadLab = objeto.StrCiudadLab;
                objeto_retorno.IntHorasDia = objeto.IntHorasDia;
                objeto_retorno.StrTipoSalario = objeto.StrTipoSalario;
                objeto_retorno.IntContratoActual = objeto.IntContratoActual;
                objeto_retorno.IntSubTipoCotizante = objeto.IntSubTipoCotizante;
                objeto_retorno.IntSalarioIntegral = objeto.IntSalarioIntegral;
                objeto_retorno.IntPagaTransporte = objeto.IntPagaTransporte;
                objeto_retorno.IntRiesgoAFP = objeto.IntRiesgoAFP;

                /* NOMINA */

                objeto_retorno.InTFormaPago = objeto.InTFormaPago;
                objeto_retorno.StrCuentaBancaria = objeto.StrCuentaBancaria;
                objeto_retorno.IntTipoCuenta = objeto.IntTipoCuenta;
                objeto_retorno.StrEntidadF = objeto.StrEntidadF;
                #endregion

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEmpleado);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Actualizar

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblEmpleados Eliminar(TblEmpleados objeto)
        {
            TblEmpleados objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Codigo '{0}'", objeto.StrIdEmpleado);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion Eliminar

        #region Convertir
        public TblEmpleados Convertir(TblEmpleados objeto)
        {
            TblEmpleados objeto_retorno = new TblEmpleados();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.StrIdentificacion = "0";
                objeto_retorno.StrCiudadDoc = "0";
                objeto_retorno.IntDv = "0";
                objeto_retorno.StrCiudadDir = "0";
                objeto_retorno.StrTelefono1 = "0";
                objeto_retorno.StrTelefono2 = "0";
                objeto_retorno.StrTelefono3 = "0";
                objeto_retorno.StrFax = "0";
                objeto_retorno.StrBeeper = "0";
                objeto_retorno.StrCelular = "0";
                objeto_retorno.DatFecNac = (DateTime)Cl_Fecha.GetFecha();
                objeto_retorno.StrCiudadNac = "0";
                objeto_retorno.StrEstadoCivil = 0;
                objeto_retorno.StrCategoria = "0";
                objeto_retorno.IntRegimen = "0";
                objeto_retorno.StrTipoSangre = "0";
                objeto_retorno.BolSexo = 0;
                objeto_retorno.StrConyugue = "0";
                objeto_retorno.StrEscolaridad = "0";
                objeto_retorno.IntHijos = 0;
                objeto_retorno.IntVivienda = 0;
                objeto_retorno.IntVehiculo = 0;
                objeto_retorno.StrCargo = "0";
                objeto_retorno.IntEmpresaE = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.StrSucursal = "01";
                objeto_retorno.StrCCosto = "0";
                objeto_retorno.StrSubCCosto = "0";
                objeto_retorno.StrFondoPensiones = "0";
                objeto_retorno.StrFondoCesantias = "0";
                objeto_retorno.StrFondoSalud = "0";
                objeto_retorno.StrPuesto = "0";
                objeto_retorno.StrASF = "0";
                objeto_retorno.StrTarifaArp = "01";
                objeto_retorno.StrCodTarEspAFP = "0";
                objeto_retorno.InTUpcAdicional = 0;
                objeto_retorno.StrBeneficiarioPacto = "0";
                objeto_retorno.StrCiudadBanco = "0";
                objeto_retorno.StrCodigoBanco = "0";
                objeto_retorno.StrCodigoBanco = "0";
                objeto_retorno.IntPignoracion = 0;
                objeto_retorno.IntValorHora = 0;
                objeto_retorno.IntVacaciones = 0;
                objeto_retorno.IntMarcado = 0;
                objeto_retorno.IntProcRf = 0;
                objeto_retorno.IntPorcentajeRfP2 = 0;
                objeto_retorno.IntAportePension = 0;
                objeto_retorno.IntApoVolPension = 0;
                objeto_retorno.IntMedPrepEdu = 0;
                objeto_retorno.IntAporteAFC = 0;
                objeto_retorno.IntEduViv = 0;
                objeto_retorno.IntPersonasCargo = 0;
                objeto_retorno.IntAporteSalud = 0;
                objeto_retorno.IntPromedioRf = 0;
                objeto_retorno.IntAuditaRf = 0;
                objeto_retorno.IntDeclaraRenta = 0;
                objeto_retorno.StrAnotaciones = "0";
                objeto_retorno.StrTipoIdAnt = "0";
                objeto_retorno.StrIdentificacionAnt = "0";
                objeto_retorno.IntExtranjeroNoCotizaPension = 0;
                objeto_retorno.IntColombianoExterior = 0;
                objeto_retorno.StrCondicionEspecial = "0";
                

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEmpleado);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;

        }
        #endregion


    }
}
