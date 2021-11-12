using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_EmpresasTerceros : BaseObject<TblTerceros>
    {

        #region Constructores 
        public Ctrl_EmpresasTerceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTerceros> Consultar()
        {
            var datos = (from item in context.TblTerceros
                         select item).ToList();

            return datos;
        }

        #region IdSeguridad
        public TblTerceros Consultar(Guid IdSeguridad)
        {

            var datos = (from item in context.TblTerceros
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region ConsultarIdentificacion
        /// <summary>
        /// Obtener el codigo del tercero
        /// </summary>
        /// <param name="Codigo_Tercero">Codigo_Tercero</param>
        /// <returns>List<TblTerceros></returns>
        public List<TblTerceros> Consultar_Identificacion(string Codigo_Tercero)
        {
            var datos = (from item in context.TblTerceros
                         where item.StrIdTercero.Equals(Codigo_Tercero)
                         select item).ToList();

            return datos;
        }
        #endregion


        #endregion

    }
}
