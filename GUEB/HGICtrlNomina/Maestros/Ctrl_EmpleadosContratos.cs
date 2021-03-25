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
    public class Ctrl_EmpleadosContratos : BaseObject<TblEmpleadosContratos>
    {

        #region Constructores 
        public Ctrl_EmpleadosContratos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblEmpleadosContratos> Consultar()
        {
            var datos = (from item in context.TblEmpleadosContratos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtener contratos de un empleado
        /// </summary>
        /// <param name="empleado">Empleado</param>
        /// <returns>List<TblEmpleadosContratos></returns>
        public List<TblEmpleadosContratos> ConsultarPorEmpleado(string empleado)
        {
            var datos = (from item in context.TblEmpleadosContratos
                         where item.StrEmpleado.Equals(empleado)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblEmpleadosContratos Consultar(int codigo)
        {

            var datos = (from item in context.TblEmpleadosContratos
                         where item.IntContrato == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region ObtenerCotizante
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo_cotizante">código</param>
        /// <returns>objeto</returns>

        public string ObtenerCotizante(string codigo_cotizante)
        {
            var datos = (from item in context.TblTiposCotizantes
                         where item.StrIdTipo == codigo_cotizante
                         select item).FirstOrDefault();


            return  datos.StrDescripcion;
        }

        #endregion

    }
}
