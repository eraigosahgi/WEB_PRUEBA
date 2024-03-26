using HGIData.ControllerSql;
using HGIData.Modelo;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlCrm.Servicio
{
    public class Ctrl_Casos : BaseObject<TblEventos>
    {
        #region Constructores    
        public Ctrl_Casos(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblEventos> Consultar()
        {
            var datos = (from item in context.TblEventos
                         select item).ToList();

            return datos;
        }
        #endregion Consultar
    }
}
