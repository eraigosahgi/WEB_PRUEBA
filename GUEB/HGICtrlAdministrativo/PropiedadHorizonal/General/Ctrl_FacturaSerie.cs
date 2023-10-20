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
	public class Ctrl_FacturaSerie : BaseObject<TblFacturaSerie>
	{

		#region Constructores 

		public Ctrl_FacturaSerie(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblFacturaSerie
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblFacturaSerie Insertar(TblFacturaSerie objeto)
		{
			TblFacturaSerie objeto_retorno = null;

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
        /// Actualiza un registro existente en TblFacturaSerie
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblFacturaSerie Actualizar(TblFacturaSerie objeto)
		{
			TblFacturaSerie objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.StrTercero = objeto.StrTercero;
objeto_retorno.StrProducto = objeto.StrProducto;
objeto_retorno.StrLocal = objeto.StrLocal;
objeto_retorno.StrSerie = objeto.StrSerie;
objeto_retorno.StrSucursal = objeto.StrSucursal;
objeto_retorno.StrCCosto = objeto.StrCCosto;
objeto_retorno.StrSubCCosto = objeto.StrSubCCosto;
objeto_retorno.DatFechaInicial = objeto.DatFechaInicial;
objeto_retorno.DatFechaFinal = objeto.DatFechaFinal;
objeto_retorno.IntCantidad = objeto.IntCantidad;
objeto_retorno.IntValor = objeto.IntValor;
objeto_retorno.IntFactor = objeto.IntFactor;
objeto_retorno.Tipo = objeto.Tipo;
objeto_retorno.Grupo = objeto.Grupo;
objeto_retorno.IdSeguridad = objeto.IdSeguridad;
objeto_retorno.IntDescuento = objeto.IntDescuento;
objeto_retorno.StrDetalle = objeto.StrDetalle;
				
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
		/// Elimina un registro en TblFacturaSerie
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblFacturaSerie Eliminar(TblFacturaSerie objeto)
		{
			TblFacturaSerie objeto_retorno = null;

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
		public List<TblFacturaSerie> Consultar()
		{
			var datos = (from item in context.TblFacturaSerie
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
                    resultado = DataSourceLoader.Load(context.TblFacturaSerie, loadOptions);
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
        public TblFacturaSerie Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblFacturaSerie
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

		#endregion		
	
	}
}

