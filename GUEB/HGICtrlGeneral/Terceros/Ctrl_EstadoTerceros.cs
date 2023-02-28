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

namespace HGICtrlGeneral.Terceros
{
	public class Ctrl_EstadoTerceros : BaseObject<TblEstados>
	{

		#region Constructores 

		public Ctrl_EstadoTerceros(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}

		#endregion


		#region Consultar
		/// <summary>
		/// Obtiene la lista de empresas.
		/// </summary>
		/// <returns></returns>
		public List<TblEstados> Consultar()
		{
			try
			{
				var datos = (from item in context.TblEstados
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

        /// <summary>
        /// Obtiene la lista de Estados de Terceros.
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
                    resultado = DataSourceLoader.Load(context.TblEstados, loadOptions);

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
        /// Obtiene los datos de la compañía por código
        /// </summary>
        /// <param name="StrNit">identificación de la empresa</param>
        /// <returns></returns>
        public TblEstados Consultar(short IntIdEstado)
		{
			try
			{
				var datos_empresas = (from item in context.TblEstados
									  where item.IntIdEstado == IntIdEstado
									  select item).FirstOrDefault();

				return datos_empresas;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

	}
}
