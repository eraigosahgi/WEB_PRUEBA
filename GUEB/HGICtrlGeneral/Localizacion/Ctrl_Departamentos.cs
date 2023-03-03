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

namespace HGICtrlGeneral.Localizacion
{
	public class Ctrl_Departamentos : BaseObject<TblDepartamento>
	{
		#region Constructores 

		public Ctrl_Departamentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Obtiene la lista de Departamentos.
		/// </summary>
		/// <returns></returns>
		public List<TblDepartamento> Consultar()
		{
			try
			{
				var datos = (from item in context.TblDepartamento
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

        /// <summary>
        /// Obtiene la lista de Departamentos con/sin paginación para DevExpress.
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
                    resultado = DataSourceLoader.Load(context.TblDepartamento, loadOptions);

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

        /// <summary>
        /// Obtiene la información del departamento
        /// </summary>
        /// <param name="StrIdCodigo"></param>
        /// <returns></returns>
        public TblDepartamento Consultar(string StrIdCodigo)
		{
			try
			{
				var datos = (from item in context.TblDepartamento
							 where item.StrIdCodigo.Equals(StrIdCodigo)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

	}
}
