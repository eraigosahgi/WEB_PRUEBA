using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_TiposCotizantes : BaseObject<TblTiposCotizantes>
    {

        #region Constructores 
        public Ctrl_TiposCotizantes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTiposCotizantes> Consultar()
        {
            var datos = (from item in context.TblTiposCotizantes
                         select item).ToList();

            return datos;
        }



        #region ConsultarCodigo
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTiposCotizantes ConsultarCodigo(string codigo)
        {

            var datos = (from item in context.TblTiposCotizantes
                         where item.StrIdTipo.Equals(codigo) 
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #endregion

    }
}
