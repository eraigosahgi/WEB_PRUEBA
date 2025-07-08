using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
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
        /// Consulta todos los empleados por turno
        /// </summary>
        /// <param name="turno"></param>
        /// <returns></returns>
        public List<TblEmpleados> ConsultarPorTurno(int turno)
        {
            var datos = (from item in context.TblEmpleados
                         where item.IntTurno == turno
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

        /// <summary>
        /// Obtiene la lista de empleados
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblEmpleados, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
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

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Actualizar
        /// <summary>
        /// Método para actualizar Empleados.
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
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
                objeto_retorno.BolSexo = objeto.BolSexo;
                objeto_retorno.StrMail = objeto.StrMail;
                objeto_retorno.StrCiudadDoc = objeto.StrCiudadDoc;
                objeto_retorno.StrMailCorporativo = objeto.StrMailCorporativo;
                objeto_retorno.DatFechaExpedicionDoc = objeto.DatFechaExpedicionDoc;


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

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }



        /// <summary>
        /// Actualiza las horas del turno a todos los empleados que tengan ese turno asociado
        /// </summary>
        /// <param name="turno"></param>
        /// <returns></returns>
        public int ActualizarHorasTurno(TblTurnos turno)
        {
            int empleados_actualizados = 0;
            TblEmpleados empleado = new TblEmpleados();
            List<TblEmpleados> lista_empleado = new List<TblEmpleados>();

            lista_empleado = ConsultarPorTurno(turno.IntIdTurno);

            foreach (TblEmpleados item in lista_empleado)
            {
                item.IntHorasDia = turno.IntHorasBase.Value;
                Edit(item);
                empleados_actualizados += 1;
            }

            return empleados_actualizados;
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
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion Eliminar

        #region Convertir
        /// <summary>
        /// Método para asignar valores por defecto a campos del Maestro de Empleados que no se usan en Happgi pero si en el ERP.
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblEmpleados Convertir(TblEmpleados objeto)
        {
            try
            {
                if (autenticacion.App_Edicion_Codigo <= 1)
                {
                    //objeto.IntTurno = 1;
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
                    objeto.StrMailCorporativo = "";
                }
                else
                {
                    //objeto.IntTurno = 1;
                    objeto.StrIdentificacion = "0";
                    //objeto.StrCiudadDoc = "0";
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

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEmpleado);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto;

        }
        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene empleados
        /// </summary>
        /// <param name="codigo_empleado">codigo_empleado</param>
        /// <param name="sucursal">sucursal</param>
        /// <param name="centro_costo">centro_costo</param>
        /// <param name="solo_activos">solo_activos</param>
        /// <returns>Empleados</returns>
        public List<TblEmpleados> ObtenerEmpleados(string codigo_empleado, string sucursal, string centro_costo, string solo_activos = "*")
        {
            try
            {
                if (solo_activos == "0")
                {
                    var _empleados = (from empleado in context.TblEmpleados
                                      where (empleado.StrIdEmpleado.Equals(codigo_empleado) || codigo_empleado.Equals("*"))
                                      && (empleado.StrSucursal.Equals(sucursal) || sucursal.Equals("*"))
                                      && (empleado.StrCCosto.Equals(centro_costo) || centro_costo.Equals("*"))
                                      && (empleado.IntEstado == 0)
                                      select empleado).ToList();

                    return _empleados;
                }
                else if (solo_activos == "1")
                {
                    var _empleados = (from empleado in context.TblEmpleados
                                      where (empleado.StrIdEmpleado.Equals(codigo_empleado) || codigo_empleado.Equals("*"))
                                      && (empleado.StrSucursal.Equals(sucursal) || sucursal.Equals("*"))
                                      && (empleado.StrCCosto.Equals(centro_costo) || centro_costo.Equals("*"))
                                      && (empleado.IntEstado == 1)
                                      select empleado).ToList();

                    return _empleados;

                }
                else if (solo_activos == "*")
                {
                    var _empleados = (from empleado in context.TblEmpleados
                                      where (empleado.StrIdEmpleado.Equals(codigo_empleado) || codigo_empleado.Equals("*"))
                                      && (empleado.StrSucursal.Equals(sucursal) || sucursal.Equals("*"))
                                      && (empleado.StrCCosto.Equals(centro_costo) || centro_costo.Equals("*"))
                                      select empleado).ToList();

                    return _empleados;
                }

                return null;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        public List<TblEmpleados> ConsultarExistenciaEmpleados(string codigo_empleado, int estado)
        {
            try
            {
                var _empleados = (from empleado in context.TblEmpleados
                                  where (empleado.StrIdEmpleado.Equals(codigo_empleado) || codigo_empleado.Equals("*"))
                                  && (empleado.IntEstado == estado)
                                  select empleado).ToList();

                return _empleados;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }

        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida si hay empleados activos
        /// </summary>
        /// <param name="codigo_empleado">codigo_empleado</param>
        /// <param name="sucursal">sucursal</param>
        /// <param name="centro_costo">centro_costo</param>
        /// <param name="solo_activos">solo_activos</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaEmpleados(string codigo_empleado, string sucursal = "*", string centro_costo = "*", string solo_activos = "*")
        {
            if (string.IsNullOrEmpty(codigo_empleado))
                throw new ApplicationException("No se encontró el código del empleado.");

            List<TblEmpleados> sucursales_empleados = ObtenerEmpleados(codigo_empleado, sucursal, centro_costo, solo_activos);

            if (sucursales_empleados != null && sucursales_empleados.Count > 0)
                return true;
            else
                throw new ApplicationException("El empleado no existe o no está activo.");
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida si hay empleados activos
        /// </summary>
        /// <param name="codigo_empleado">codigo_empleado</param>
        /// <param name="sucursal">sucursal</param>
        /// <param name="centro_costo">centro_costo</param>
        /// <param name="solo_activos">solo_activos</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaEmpleado(string codigo_empleado, int solo_activos)
        {
            if (string.IsNullOrEmpty(codigo_empleado))
                throw new ApplicationException("No se encontró el código del empleado.");

            List<TblEmpleados> sucursales_empleados = ConsultarExistenciaEmpleados(codigo_empleado, solo_activos);

            if (sucursales_empleados != null && sucursales_empleados.Count > 0)
                return true;
            else
                throw new ApplicationException("El empleado no existe o no está activo.");
        }

        #endregion

        #endregion
    }
}
