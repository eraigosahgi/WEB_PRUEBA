using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb;
using HGICtrlNomina.Configuracion;

namespace HGICtrlNomina.Movimientos
{
    public class Ctrl_LiquidacionNom : BaseObject<TblLiquidacion>
    {
        #region Constructor
        public Ctrl_LiquidacionNom(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblLiquidacion> Consultar()
        {
            var datos = (from item in context.TblLiquidacion
                         select item).ToList();

            return datos;
        }

        #region ConsultarPorEmpleado
        /// <summary>
        /// Obtener contratos de un empleado
        /// </summary>
        /// <param name="empleado">Empleado</param>
        /// <returns>List<TblEmpleadosContratos></returns>
        public List<TblLiquidacion> ConsultarPorEmpleado(string empleado, short anyo, short periodo)
        {

            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");


            var datos = (from item in context.TblLiquidacion
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         select item).ToList();

            return datos;
        }
        #endregion

        #region EmpleadoLiquidacion
        /// <summary>
        /// Obtener contratos de un empleado
        /// </summary>
        /// <param name="empleado">Empleado</param>
        /// <returns>List<TblEmpleadosContratos></returns>
        public TblLiquidacion ConsultarEmpleado(string empleado, short anyo, short periodo)
        {


            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");

            var datos = (from item in context.TblLiquidacion
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblLiquidacion">objeto de base de datos</param>
        /// <returns type="Liquidacion">objeto de servicios</returns>
        public Liquidacion Convertir(TblLiquidacion objeto_bd, bool objeto_completo = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "liquidacion", "TblLiquidacion"));

                Liquidacion retorno = new Liquidacion();

                retorno.CodigoConcepto = objeto_bd.StrConcepto;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.HorasW = objeto_bd.IntHorasW;
                retorno.Horas = objeto_bd.intHoras;
                retorno.Valor = objeto_bd.intValor;
                retorno.Saldo = objeto_bd.IntSaldo;
                retorno.Cuota = objeto_bd.IntCuota;
                retorno.SaldoAnterior = objeto_bd.IntSaldoAnt;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.Base = objeto_bd.IntBase;
                retorno.Acumulado = objeto_bd.intAcu;
                retorno.Tasa = objeto_bd.IntTasa;
                retorno.Origen = objeto_bd.IntOrigen;
                retorno.Observaciones = objeto_bd.StrObservaciones;

                if (objeto_completo)
                {
                    Ctrl_Conceptos ctrl_Conceptos = new Ctrl_Conceptos(autenticacion);
                    // obtiene los datos del concepto de nómina
                    TblConceptosNom concepto = ctrl_Conceptos.Consultar(objeto_bd.StrConcepto);

                    Concepto conceptos = new Concepto();
                    // asigna el concepto como objeto al objeto liquidación previa conversión
                    if (concepto != null)
                        retorno.Concepto = conceptos.Convertir(concepto);
                }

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
        /// <param name="objeto_ws" type="Liquidacion">objeto de servicios</param>
        /// <returns type="TblLiquidacion">objeto de base de datos</returns>
        public TblLiquidacion Convertir(Liquidacion objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "objeto_ws"));

                TblLiquidacion retorno = new TblLiquidacion();

                retorno.StrConcepto = objeto_ws.CodigoConcepto;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.IntHorasW = objeto_ws.HorasW;
                retorno.intHoras = objeto_ws.Horas;
                retorno.intValor = objeto_ws.Valor;
                retorno.IntSaldo = objeto_ws.Saldo;
                retorno.IntCuota = objeto_ws.Cuota;
                retorno.IntSaldoAnt = objeto_ws.SaldoAnterior;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.IntBase = objeto_ws.Base;
                retorno.intAcu = objeto_ws.Acumulado;
                retorno.IntTasa = objeto_ws.Tasa;
                retorno.IntOrigen = objeto_ws.Origen;
                retorno.StrObservaciones = objeto_ws.Observaciones;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
