using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_Causas : BaseObject<TblCausas>
    {

        #region Constructores 

        public Ctrl_Causas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblCausas> Consultar()
        {
            var datos = (from item in context.TblCausas
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de Causas de Retiros.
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
                    resultado = DataSourceLoader.Load(context.TblCausas, loadOptions);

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
        /// Obtiene las causas con filtro de tipo
        /// </summary>
        /// <param name="tipo">IntTipo</param>
        /// <returns>TblCausas</returns>
        public List<TblCausas> Consultar(List<int> tipo)
        {
            var datos = (from item in context.TblCausas
                         where tipo.Contains(item.IntTipo.Value)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblCausas Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCausas
                         where item.StrIdCausa.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }
    }
    #endregion
}


