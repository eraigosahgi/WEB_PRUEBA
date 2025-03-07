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

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_MonedasCambio : BaseObject<TblCambioMonedas>
	{

		#region Constructores 

		public Ctrl_MonedasCambio(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblCambioMonedas> Consultar()
		{
			var datos = (from item in context.TblCambioMonedas
						 select item).ToList();

			return datos;
		}

        ///// <summary>
        ///// Obtiene datos por código
        ///// </summary>
        ///// <param name="codigo">código</param>
        ///// <returns>objeto</returns>
        //public List<TblCambioMonedas> Consultar(string codigo)
        //{
        //    if (string.IsNullOrEmpty(codigo))
        //        throw new ApplicationException("No se encontró el código.");

        //    var datos = (from item in context.TblCambioMonedas
        //                 where item.StrMoneda.Equals(codigo)
        //                 select item).ToList();

        //    return datos;
        //}

        /// <summary>
        /// Obtiene datos por código y fecha
        /// </summary>
        /// <param name="codigo">código</param>
        /// <param name="fecha">fecha</param>
        /// <returns>objeto</returns>
        public TblCambioMonedas Consultar(string codigo, DateTime fecha)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCambioMonedas
                         where item.StrMoneda.Equals(codigo) && item.DatFecha == fecha.Date
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los cambios de moneda por código y fechas
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <param name="fecha_inicial">fecha_final</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de tipo tabla TblCambioMonedas</returns>
        public List <TblCambioMonedas> Consultar(string codigo, DateTime fecha_inicial, DateTime fecha_final)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCambioMonedas
                         where (item.StrMoneda.Equals(codigo) || codigo.Equals("*"))
                        && (item.DatFecha <= fecha_final.Date && item.DatFecha >= fecha_inicial.Date)
                         select item).ToList();

            return datos;
        }
        
        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblCambioMonedas, loadOptions);
                    return resultado;
                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblCambioMonedas Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblCambioMonedas
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCambioMonedas Insertar(TblCambioMonedas objeto)
        {
            TblCambioMonedas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblCambioMonedas Actualizar(TblCambioMonedas objeto)
		{
			TblCambioMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");
					
				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrMoneda", objeto.StrMoneda),
					new SqlParameter("@DatFecha", objeto.DatFecha),
					new SqlParameter("@IntCambio", objeto.IntCambio),
				};
				
				string sql_script = string.Format("UPDATE TblCambioMonedas set "
                + "StrMoneda = @StrMoneda, "
                + "DatFecha = @DatFecha, " 
                + "IntCambio = @IntCambio " 
                + "WHERE IdSeguridad = @IdSeguridad");

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());


			}
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina un registro en TblUsuariosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCambioMonedas Eliminar(Guid StrIdSeguridad)
        {
            TblCambioMonedas objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(StrIdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion


    }

}