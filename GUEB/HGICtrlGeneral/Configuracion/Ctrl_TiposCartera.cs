using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
   public class Ctrl_TiposCartera : BaseObject<TblTiposCartera>
    {
        #region Constructores 
        public Ctrl_TiposCartera(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar
        public List<TblTiposCartera> ConsultarCodigo(string codigo)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo))
                    throw new ApplicationException("No se encontró el código.");

                var datos = (from item in context.TblTiposCartera
                            where (item.StrIdTipoCartera.Equals(codigo) || codigo.Equals("*"))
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
