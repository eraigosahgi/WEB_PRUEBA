using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_Netos : BaseObject<TblNetos>
    {

        #region Constructores 
        public Ctrl_Netos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblNetos> Consultar()
        {
            var datos = (from item in context.TblNetos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtener el neto de un empleado
        /// </summary>
        /// <param name="empleado">empleado</param>
        /// <returns>List<TblNetos></returns>
        public List<TblNetos> ConsultarPorEmpleado(string empleado)
        {
            var datos = (from item in context.TblNetos
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa 
                         select item).ToList();

            return datos;
        }

        #region Empleado_Neto
        /// <summary>
        /// Obtener el neto de un empleado
        /// </summary>
        /// <param name="empleado">empleado</param>
        /// <returns>List<TblNetos></returns>
        public List<TblNetos> ConsultarEmpleado(string empleado, short anyo, short periodo)
        {

            if (anyo == 0)
                throw new ApplicationException("No se encontró el año.");
            if (periodo == 0)
                throw new ApplicationException("No se encontró el periodo.");

            var datos = (from item in context.TblNetos
                         where item.StrEmpleado.Equals(empleado)
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntAno == anyo
                         && item.IntPeriodo == periodo
                         select item).ToList();

            return datos;
        }

        #endregion


        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblNetos Consultar(int codigo)
        {

            var datos = (from item in context.TblNetos
                         where item.IntEmpresa == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}
