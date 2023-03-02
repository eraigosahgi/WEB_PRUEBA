using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_ConceptosDocAdicionalDIAN : BaseObject<TblConceptosDocAdicionalDIAN>
	{
		#region Constructores 

		public Ctrl_ConceptosDocAdicionalDIAN(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene la lista de Conceptos Adicionales Notas DIAN
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConceptosDocAdicionalDIAN> Consultar()
		{
			var datos = (from item in context.TblConceptosDocAdicionalDIAN						 
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene la lista de los Conceptos Adicionales Notas DIAN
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
                    resultado = DataSourceLoader.Load(context.TblConceptosDocAdicionalDIAN, loadOptions);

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
