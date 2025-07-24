using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.ParafiscalesImp
{
    public class Ctrl_Regimenes : BaseObject<TblRegimenLab>
    {
        #region Constructores 

        public Ctrl_Regimenes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los regimenes
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de los regimenes</returns>
        public List<TblRegimenLab> ObtenerTodo(string codigo)
        {
            List<TblRegimenLab> regimenes = (from item in context.TblRegimenLab
                                             where item.IntIdRegimen.Equals(codigo) || codigo.Equals("*")
                                             select item).ToList();

            return regimenes;
        }

        #endregion
    }
}
