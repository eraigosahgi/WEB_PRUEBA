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
	public class Ctrl_NovedadesDocumentos : BaseObject<TblNovedadesDocumentos>
	{

		#region Constructores 

		public Ctrl_NovedadesDocumentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblNovedadesDocumentos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblNovedadesDocumentos Insertar(TblNovedadesDocumentos objeto)
		{
			TblNovedadesDocumentos objeto_retorno = null;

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
        /// Actualiza un registro existente en TblNovedadesDocumentos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblNovedadesDocumentos Actualizar(TblNovedadesDocumentos objeto)
		{
			TblNovedadesDocumentos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.Tipo = objeto.Tipo;
objeto_retorno.IntEmpresa = objeto.IntEmpresa;
objeto_retorno.StrTercero = objeto.StrTercero;
objeto_retorno.StrVinculado = objeto.StrVinculado;
objeto_retorno.StrDoc = objeto.StrDoc;
objeto_retorno.StrProducto = objeto.StrProducto;
objeto_retorno.StrLote = objeto.StrLote;
objeto_retorno.StrSerie = objeto.StrSerie;
objeto_retorno.StrSerie1 = objeto.StrSerie1;
objeto_retorno.StrDocumentoRef = objeto.StrDocumentoRef;
objeto_retorno.IntCantidad = objeto.IntCantidad;
objeto_retorno.IntFactor = objeto.IntFactor;
objeto_retorno.IntCantidadAgrupada = objeto.IntCantidadAgrupada;
objeto_retorno.IntValorUnitario = objeto.IntValorUnitario;
objeto_retorno.IntBase = objeto.IntBase;
objeto_retorno.IntEdad = objeto.IntEdad;
objeto_retorno.DatFecha = objeto.DatFecha;
objeto_retorno.DatFechaI = objeto.DatFechaI;
objeto_retorno.DatFechaf = objeto.DatFechaf;
objeto_retorno.StrVendedor = objeto.StrVendedor;
objeto_retorno.StrDescripcion = objeto.StrDescripcion;
objeto_retorno.IntOrigen = objeto.IntOrigen;
objeto_retorno.StrMoneda = objeto.StrMoneda;
objeto_retorno.IntDescuento = objeto.IntDescuento;
objeto_retorno.StrObservaciones = objeto.StrObservaciones;
objeto_retorno.IdSeguridad = objeto.IdSeguridad;
objeto_retorno.StrVendedorExterno = objeto.StrVendedorExterno;
objeto_retorno.IntSubTotal = objeto.IntSubTotal;
objeto_retorno.IntIva = objeto.IntIva;
				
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
		/// Elimina un registro en TblNovedadesDocumentos
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblNovedadesDocumentos Eliminar(TblNovedadesDocumentos objeto)
		{
			TblNovedadesDocumentos objeto_retorno = null;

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
		public List<TblNovedadesDocumentos> Consultar()
		{
			var datos = (from item in context.TblNovedadesDocumentos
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
                    resultado = DataSourceLoader.Load(context.TblNovedadesDocumentos, loadOptions);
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
        public TblNovedadesDocumentos Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblNovedadesDocumentos
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Consulta horarios por local
        /// </summary>
        /// <param name="origen"></param>
        /// <returns>datos</returns>
        public List<TblNovedadesDocumentos> ConsultaNovedadesDocumentos(int origen)
        {
            var datos = (from item in context.TblNovedadesDocumentos
                         where item.IntOrigen.Equals(origen)
                         select item).ToList();

            return datos;
        }


        #endregion

    }
}

