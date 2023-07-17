using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Movimientos
{
    public class Ctrl_Consignacion : BaseObject<TblConsignacion>
    {
        #region Constructor
        public Ctrl_Consignacion(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConsignacion> Consultar()
        {
            var datos = (from item in context.TblConsignacion
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta la 
        /// </summary>
        /// <param name="origen"></param>
        /// <returns></returns>
        public List<TblConsignacion> ConsultarDispersionFondos(short origen)
        {
            var datos = (from item in context.TblConsignacion
                         where item.StrUsuario.Equals(autenticacion.App_Usuario)
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntOrigen == origen
                         select item).OrderBy(x => x.IntId).ToList();

            return datos;
        }

        #endregion
    }
}
