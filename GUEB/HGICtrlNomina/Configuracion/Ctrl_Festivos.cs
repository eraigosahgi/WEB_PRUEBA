using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_Festivos : BaseObject<TblFestivos>
    {

        #region Constructores 
        public Ctrl_Festivos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFestivos> Consultar()
        {
            var datos = (from item in context.TblFestivos
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFestivos Consultar(DateTime codigo)
        {

            var datos = (from item in context.TblFestivos
                         where item.DatFecha == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}
