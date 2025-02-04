using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
    public class Ctrl_CorreosEnviados : BaseObject<TblCorreosEnviados>
    {
        #region Constructores 
        public Ctrl_CorreosEnviados(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar

        /// <summary>
        /// Consultar correos
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns></returns>
        public List<TblCorreosEnviados> Consultar(int codigo)
        {
            try
            {
                var datos = (from item in context.TblCorreosEnviados
                             where item.IntEnvio == codigo
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        /// <summary>
        /// Consulta filtrada por el código del tercero
        /// </summary>
        /// <param name="codigo_Tercero"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        public List<TblCorreosEnviados> ConsultarTrazaEmail(string codigo_Tercero, bool valida_permiso = true)
        {
            try
            {
                var datos = (from item in context.TblCorreosEnviados
                             where item.StrTercero.Equals(codigo_Tercero)
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
