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
	public class Ctrl_VendedoresCaja : BaseObject<TblVendedoresCaja>
	{

		#region Constructores 

		public Ctrl_VendedoresCaja(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblVendedoresCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblVendedoresCaja Insertar(TblVendedoresCaja objeto)
		{
			TblVendedoresCaja objeto_retorno = null;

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
        /// Actualiza un registro existente en TblVendedoresCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblVendedoresCaja Actualizar(TblVendedoresCaja objeto)
		{
			TblVendedoresCaja objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.StrIdCaja = objeto.StrIdCaja;
objeto_retorno.StrIdVendedor = objeto.StrIdVendedor;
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
		/// Elimina un registro en TblVendedoresCaja
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblVendedoresCaja Eliminar(TblVendedoresCaja objeto)
		{
			TblVendedoresCaja objeto_retorno = null;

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
		public List<TblVendedoresCaja> Consultar()
		{
			var datos = (from item in context.TblVendedoresCaja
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
                    resultado = DataSourceLoader.Load(context.TblVendedoresCaja, loadOptions);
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
        public TblVendedoresCaja Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblVendedoresCaja
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

		#endregion		
	
	}
}

