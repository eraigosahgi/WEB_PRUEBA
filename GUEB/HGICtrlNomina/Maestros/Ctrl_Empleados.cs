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

                //objeto_retorno.IntTurno = objeto.IntTurno;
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

        #endregion 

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

            try
            {
                objeto.IntTurno = 0;
                objeto.StrIdentificacion = "0";
                objeto.StrCiudadDoc = "0";
                objeto.IntDv = "0";
                objeto.StrCiudadDir = "0";
                objeto.StrTelefono1 = "0";
                objeto.StrTelefono2 = "0";
                objeto.StrTelefono3 = "0";
                objeto.StrFax = "0";
                objeto.StrBeeper = "0";
                objeto.StrCelular = "0";
                objeto.DatFecNac = (DateTime)Cl_Fecha.GetFecha();
                objeto.StrCiudadNac = "0";
                objeto.StrEstadoCivil = 0;
                objeto.StrCategoria = "0";
                objeto.IntRegimen = "0";
                objeto.StrTipoSangre = "0";
                objeto.BolSexo = 0;
                objeto.StrConyugue = "0";
                objeto.StrEscolaridad = "0";
                objeto.IntHijos = 0;
                objeto.IntVivienda = 0;
                objeto.IntVehiculo = 0;
                objeto.StrCargo = "0";
                objeto.IntEmpresaE = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto.StrSucursal = "0";
                objeto.StrCCosto = "0";
                objeto.StrSubCCosto = "0";
                objeto.StrFondoPensiones = "0";
                objeto.StrFondoCesantias = "0";
                objeto.StrFondoSalud = "0";
                objeto.StrPuesto = "0";
                objeto.StrASF = "0";
                objeto.StrTarifaArp = "01";
                objeto.StrCodTarEspAFP = "0";
                objeto.InTUpcAdicional = 0;
                objeto.StrBeneficiarioPacto = "0";
                objeto.StrCiudadBanco = "0";
                objeto.StrCodigoBanco = "0";
                objeto.StrCodigoBanco = "0";
                objeto.IntPignoracion = 0;
                objeto.IntValorHora = 0;
                objeto.IntVacaciones = 0;
                objeto.IntMarcado = 0;
                objeto.IntProcRf = 0;
                objeto.IntPorcentajeRfP2 = 0;
                objeto.IntAportePension = 0;
                objeto.IntApoVolPension = 0;
                objeto.IntMedPrepEdu = 0;
                objeto.IntAporteAFC = 0;
                objeto.IntEduViv = 0;
                objeto.IntPersonasCargo = 0;
                objeto.IntAporteSalud = 0;
                objeto.IntPromedioRf = 0;
                objeto.IntAuditaRf = 0;
                objeto.IntDeclaraRenta = 0;
                objeto.StrAnotaciones = "0";
                objeto.StrTipoIdAnt = "0";
                objeto.StrIdentificacionAnt = "0";
                objeto.IntExtranjeroNoCotizaPension = 0;
                objeto.IntColombianoExterior = 0;
                objeto.StrCondicionEspecial = "0";
                

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEmpleado);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto;

        }
        #endregion


    }
}
