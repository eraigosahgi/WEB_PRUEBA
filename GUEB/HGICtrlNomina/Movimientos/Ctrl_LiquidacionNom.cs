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
        public List<TblLiquidacion> ConsultarPorEmpleado(string empleado)
        {
            var datos = (from item in context.TblLiquidacion
                         where item.StrEmpleado.Equals(empleado)
                         select item).ToList();

            return datos;
        }
        #endregion


        public TblLiquidacion ConsultarEmpleado(string empleado)
        {


            var datos = (from item in context.TblLiquidacion
                         where item.StrEmpleado.Equals(empleado)
                         select item).FirstOrDefault();

            return datos;
        }


        #endregion

    }
}
