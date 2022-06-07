using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;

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

    }
}
