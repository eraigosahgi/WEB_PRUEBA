using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Gestion_Comercial
{
    public class Ctrl_OportunidadesPresupuesto : BaseObject<Ctrl_OportunidadesPresupuesto>
    {
        #region Constructores 
        public Ctrl_OportunidadesPresupuesto(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Oportunidades Presupuesto por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>OportunidadesPresupuesto por código</returns>
        #region Servicios web
        public List<TblOportunidadesPresupuesto> ConsultarLista(string codigo)
        {
            try
            {
                var datos = (from item in context.TblOportunidadesPresupuesto
                             where (item.StrIdOportunidadesPresupuesto.Equals(codigo) || codigo.Equals("*"))
                             select item).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion
    }
}
