using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PlanContable
    {
        public short Empresa { get; set; }
        public string Cuenta { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
        public short Tercero { get; set; }
        public short SaldoTercero { get; set; }
        public short Tercero2 { get; set; }
        public short SaldoTercero2 { get; set; }
        public short Referencia { get; set; }
        public short SaldoReferencia { get; set; }
        public short Sucursal { get; set; }
        public short SubCentroCosto { get; set; }
        public short CentroCosto { get; set; }
        public short ActivoFijo { get; set; }
        public short Base1 { get; set; }
        public decimal Porcentaje { get; set; }
        public short Base2 { get; set; }
        public short Estado { get; set; }
        public string CuentaEquivalente { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblConActivos">objeto de base de datos</param>
        /// <returns type="objeto_bd">objeto de servicios</returns>
        public static PlanContable Convertir(TblPlanContableNIIF objeto_bd)
        {
            try
            {
                PlanContable retorno = new PlanContable();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "PlanContable", "PlanContable"));

                retorno.Cuenta = objeto_bd.StrIdCuenta;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Tercero = objeto_bd.IntTercero;
                retorno.Tipo = "NIIF";
                retorno.SaldoTercero = objeto_bd.IntSaldoTercero;
                retorno.Tercero2 = objeto_bd.IntTercero2;
                retorno.SaldoTercero2 = objeto_bd.IntSaldoTercero2;
                retorno.Referencia = objeto_bd.IntReferencia;
                retorno.SaldoReferencia = objeto_bd.IntSaldoRef;
                retorno.Sucursal = objeto_bd.IntSucursal;
                retorno.SubCentroCosto = objeto_bd.IntSubCCosto;
                retorno.CentroCosto = objeto_bd.IntCCosto;
                retorno.ActivoFijo = objeto_bd.IntActivoFijo;
                retorno.Base1 = objeto_bd.IntBase;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.Base2 = objeto_bd.IntBase2;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.CuentaEquivalente = objeto_bd.StrCuentaEQ;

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
        /// <param name="objeto_ws">Objeto tipoPlanContable</param>
        /// <returns>TblPlanContableNIIF</returns>
        public TblPlanContableNIIF Convertir(PlanContable objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "PlanContable", "TblPlanContableNIIF"));

                //objeto_ws.Validar();

                TblPlanContableNIIF retorno = new TblPlanContableNIIF();
                retorno.StrIdCuenta = objeto_ws.Cuenta;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntTercero = objeto_ws.Tercero;
                retorno.IntSaldoTercero = objeto_ws.SaldoTercero;
                retorno.IntTercero2 = objeto_ws.Tercero2;
                retorno.IntSaldoTercero2 = objeto_ws.SaldoTercero2;
                retorno.IntReferencia = objeto_ws.Referencia;
                retorno.IntSaldoRef = objeto_ws.SaldoReferencia;
                retorno.IntSucursal = objeto_ws.Sucursal;
                retorno.IntSubCCosto = objeto_ws.SubCentroCosto;
                retorno.IntCCosto = objeto_ws.CentroCosto;
                retorno.IntActivoFijo = objeto_ws.ActivoFijo;
                retorno.IntBase = objeto_ws.Base1;
                retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.IntBase2 = objeto_ws.Base2;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.StrCuentaEQ = objeto_ws.CuentaEquivalente;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblPlanContablePCGA">objeto de base de datos</param>
        /// <returns type="objeto_bd">objeto de servicios</returns>
        public static PlanContable Convertir(TblPlanContablePCGA objeto_bd)
        {
            try
            {
                PlanContable retorno = new PlanContable();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "PlanContable", "PlanContable"));

                retorno.Cuenta = objeto_bd.StrIdCuenta;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Tercero = objeto_bd.IntTercero;
                retorno.Tipo = "PCGA";
                retorno.SaldoTercero = objeto_bd.IntSaldoTercero;
                retorno.Tercero2 = objeto_bd.IntTercero2;
                retorno.SaldoTercero2 = objeto_bd.IntSaldoTercero2;
                retorno.Referencia = objeto_bd.IntReferencia;
                retorno.SaldoReferencia = objeto_bd.IntSaldoRef;
                retorno.Sucursal = objeto_bd.IntSucursal;
                retorno.SubCentroCosto = objeto_bd.IntSubCCosto;
                retorno.CentroCosto = objeto_bd.IntCCosto;
                retorno.ActivoFijo = objeto_bd.IntActivoFijo;
                retorno.Base1 = objeto_bd.IntBase;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.Base2 = objeto_bd.IntBase2;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.CuentaEquivalente = objeto_bd.StrCuentaEQ;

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
        /// <param name="objeto_ws">Objeto tipo PlanContable</param>
        /// <returns>TblPlanContablePCGA</returns>
        public TblPlanContablePCGA ConvertirPCGA(PlanContable objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "PlanContable", "TblPlanContablePCGA"));

                //objeto_ws.Validar();

                TblPlanContablePCGA retorno = new TblPlanContablePCGA();
                retorno.StrIdCuenta = objeto_ws.Cuenta;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntTercero = objeto_ws.Tercero;
                retorno.IntSaldoTercero = objeto_ws.SaldoTercero;
                retorno.IntTercero2 = objeto_ws.Tercero2;
                retorno.IntSaldoTercero2 = objeto_ws.SaldoTercero2;
                retorno.IntReferencia = objeto_ws.Referencia;
                retorno.IntSaldoRef = objeto_ws.SaldoReferencia;
                retorno.IntSucursal = objeto_ws.Sucursal;
                retorno.IntSubCCosto = objeto_ws.SubCentroCosto;
                retorno.IntCCosto = objeto_ws.CentroCosto;
                retorno.IntActivoFijo = objeto_ws.ActivoFijo;
                retorno.IntBase = objeto_ws.Base1;
                retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.IntBase2 = objeto_ws.Base2;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.StrCuentaEQ = objeto_ws.CuentaEquivalente;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
