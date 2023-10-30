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


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
	public class Ctrl_LocalesPropietarios : BaseObject<TblLocalesPropietarios>
	{

		#region Constructores 

		public Ctrl_LocalesPropietarios(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblLocalesPropietarios
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblLocalesPropietarios Insertar(TblLocalesPropietarios objeto)
		{
			TblLocalesPropietarios objeto_retorno = null;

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
        /// Actualiza un registro existente en TblLocalesPropietarios
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblLocalesPropietarios Actualizar(TblLocalesPropietarios objeto)
		{
			TblLocalesPropietarios objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.StrLocal = objeto.StrLocal;
objeto_retorno.StrPropietario = objeto.StrPropietario;
objeto_retorno.IntPorcentaje = objeto.IntPorcentaje;
objeto_retorno.IdSeguridad = objeto.IdSeguridad;
				
				objeto_retorno = this.Edit(objeto_retorno);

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
		/// Elimina un registro en TblLocalesPropietarios
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblLocalesPropietarios Eliminar(TblLocalesPropietarios objeto)
		{
			TblLocalesPropietarios objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}
		#endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
		public List<TblLocalesPropietarios> Consultar()
		{
			var datos = (from item in context.TblLocalesPropietarios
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
                    resultado = DataSourceLoader.Load(context.TblLocalesPropietarios, loadOptions);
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
        public TblLocalesPropietarios Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblLocalesPropietarios
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

		#endregion		
	
	}
}

