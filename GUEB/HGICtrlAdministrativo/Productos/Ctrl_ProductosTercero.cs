using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;
using System.Data.SqlClient;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_ProductosTercero : BaseObject<TblProductosTercero>
	{
		#region Constructores 

		public Ctrl_ProductosTercero(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblProductosTercero Insertar(TblProductosTercero objeto)
        {
            TblProductosTercero objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.StrMoneda = string.IsNullOrEmpty(objeto.StrMoneda) ? "0" : objeto.StrMoneda;
                objeto.StrRefTercero = string.IsNullOrEmpty(objeto.StrRefTercero) ? "0" : objeto.StrRefTercero;
                objeto.StrLinea = string.IsNullOrEmpty(objeto.StrLinea) ? "*" : objeto.StrLinea; 
                objeto.StrGrupo = string.IsNullOrEmpty(objeto.StrGrupo) ? "*" : objeto.StrGrupo;
                objeto.StrVinculado = string.IsNullOrEmpty(objeto.StrVinculado) ? "0" : objeto.StrVinculado;
                objeto.IntLista = objeto.IntLista == null ? 0 : objeto.IntLista;
                objeto.IntDescuento = objeto.IntDescuento == null ? 0 : objeto.IntDescuento;

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        //      /// <summary>
        //      /// Crear
        //      /// </summary>
        //      /// <param name="objeto">datos del objeto</param>
        //      /// <returns>objeto</returns>
        //      public TblProductosTercero Insertar(TblProductosTercero objeto, bool completar = false)
        //{
        //	TblProductosTercero objeto_retorno = null;

        //	try
        //	{
        //		if (objeto == null)
        //			throw new ApplicationException("No se encontraron datos.");

        //		objeto.IdSeguridad = Guid.NewGuid();

        //		if (completar)
        //			objeto = Completar(objeto);

        //		objeto_retorno = this.Add(objeto);
        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (objeto != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
        //	}

        //	return objeto_retorno;
        //}
        #endregion

        #region Actualizar

        /// <summary>
        /// Actualiza un registro existente en TblProductosTercero
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProductosTercero Actualizar(TblProductosTercero objeto)
        {
            TblProductosTercero objeto_retorno = null;

            try
            {

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTercero", objeto.StrTercero),
                    new SqlParameter("@StrLinea", objeto.StrLinea),
                    new SqlParameter("@StrGrupo", objeto.StrGrupo),
                    new SqlParameter("@StrProducto", objeto.StrProducto),
                    new SqlParameter("@StrVinculado", objeto.StrVinculado),
                    new SqlParameter("@IntPrecio", objeto.IntPrecio),
                    new SqlParameter("@IntLista", objeto.IntLista),
                    new SqlParameter("@IntDescuento", objeto.IntDescuento),
                    new SqlParameter("@StrMoneda", objeto.StrMoneda),
                    new SqlParameter("@StrRefTercero", objeto.StrRefTercero),
                    new SqlParameter("@IntOrden", objeto.IntOrden)
                };

                string sql_script = string.Format(" UPDATE TblProductosTercero set ")
                + "StrTercero = @StrTercero, "
                + "StrLinea = @StrLinea, "
                + "StrGrupo = @StrGrupo, "
                + "StrProducto = @StrProducto, "
                + "StrVinculado = @StrVinculado, "
                + "IntPrecio = @IntPrecio, "
                + "IntLista = @IntLista, "
                + "IntDescuento = @IntDescuento, "
                + "StrMoneda = @StrMoneda, "
                + "StrRefTercero = @StrRefTercero, "
                + "IntOrden = @IntOrden "
                + "WHERE IdSeguridad = @IdSeguridad";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        //public TblProductosTercero Actualizar(TblProductosTercero objeto, bool completar = false)
        //{
        //	try
        //	{
        //		Eliminar(objeto.IdSeguridad);
        //		objeto = Insertar(objeto, completar);
        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (objeto != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
        //	}
        //	return objeto;
        //}

        //public TblProductosTercero Actualizar(TblProductosTercero objeto)
        //{
        //	TblProductosTercero objeto_retorno = null;
        //	try
        //	{
        //		if (objeto == null)
        //			throw new ApplicationException("No se encontraron datos.");

        //		objeto_retorno = Consultar(objeto.IdSeguridad);

        //		if (objeto_retorno == null)
        //			throw new ApplicationException("Registro No encontrado.");

        //		objeto_retorno = this.Edit(objeto_retorno);
        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (objeto != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
        //	}
        //	return objeto_retorno;
        //}
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina un registro en TblProductosTercero
        /// </summary>
        /// <param name="IdSeguridad">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProductosTercero Eliminar(Guid IdSeguridad)
        {
            TblProductosTercero objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(IdSeguridad);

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

        //      public TblProductosTercero Eliminar(Guid IdSeguridad)
        //{
        //	TblProductosTercero objeto_retorno = null;
        //	try
        //	{
        //		if (IdSeguridad == null)
        //			throw new ApplicationException("No se encontraron datos.");

        //		objeto_retorno = Consultar(IdSeguridad);

        //		if (objeto_retorno == null)
        //			throw new ApplicationException("No se encontraron datos.");

        //		this.Delete(objeto_retorno);
        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (IdSeguridad != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
        //	}
        //	return objeto_retorno;
        //}
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblProductosTercero> Consultar()
        {
            var datos = (from item in context.TblProductosTercero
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
                    resultado = DataSourceLoader.Load(context.TblProductosTercero, loadOptions);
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
        /// Consulta por producto Ppal y empresa
        /// </summary>
        /// <param name="producto"></param>
        /// <returns>datos</returns>
        public List<TblProductosTercero> ObtenerXProducto(string producto)
        {
            var datos = (from item in context.TblProductosTercero
                         where item.StrProducto.Equals(producto)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblProductosTercero Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblProductosTercero
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        //      public List<TblProductosTercero> Consultar()
        //{
        //	var datos = (from item in context.TblProductosTercero
        //				 select item).ToList();

        //	return datos;
        //}

        //public List<TblProductosTercero> Consultar(string codigo_tercero, string codigo_producto)
        //{
        //	var datos = (from item in context.TblProductosTercero
        //				 where (item.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
        //				 && (item.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
        //				 select item).ToList();

        //	return datos;
        //}

        //public TblProductosTercero Consultar(Guid IdSeguridad)
        //{
        //	var datos = (from item in context.TblProductosTercero
        //				 where item.IdSeguridad.Equals(IdSeguridad)
        //				 select item).ToList();

        //	return datos.FirstOrDefault();
        //}
        #endregion

        #region Completar

        public TblProductosTercero Completar(TblProductosTercero objeto)
		{
			try
			{
				objeto.StrLinea = "*";
				objeto.StrGrupo = "*";
				objeto.StrVinculado = "0";
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return objeto;
		}

		#endregion


	}
}
