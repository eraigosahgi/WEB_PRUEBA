using HGIData.Modelo;
using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;

namespace HGICtrlCrm.Maestros
{
    public class Ctrl_CorreosCampanias : BaseObject<TblCorreosCampanias>
    {

        #region Constructores

        public Ctrl_CorreosCampanias(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtener lista Correos Campañas
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblCorreosCampanias, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
