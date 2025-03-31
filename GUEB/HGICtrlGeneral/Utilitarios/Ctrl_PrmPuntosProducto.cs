using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Utilitarios
{
	public class Ctrl_PrmPuntosProducto : BaseObject<TblPuntosXProductos>
	{
		#region Constructor
		public Ctrl_PrmPuntosProducto(ModeloAutenticacion autenticacion) : base(autenticacion)
		{

		}

		#endregion

		#region Consultar
		public List<TblPuntosXProductos> Consultar()
		{
			var datos = (from item in context.TblPuntosXProductos
						 where item.IntPuntos >= 0
						 select item).ToList();

			return datos;
		}
		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblPuntosXProductos ConsultarIdSeguridad(Guid IdSeguridad)
		{

			var datos = (from item in context.TblPuntosXProductos
						 where item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();


			return datos;
		}

		public List<TblPuntosXProductos> ConsultarPuntosProducto(string codigo_linea, string codigo_grupo)
		{
			if (codigo_linea == null)
			{
				codigo_linea = "*";
			}

			if (codigo_grupo == null)
			{
				codigo_grupo = "*";
			}



			var data = (from item in context.TblPuntosXProductos
						where item.IntPuntos >= 0
						&& (item.StrLinea.Equals(codigo_linea) || codigo_linea.Equals("*"))

						&& (item.StrGrupo.Equals(codigo_grupo) || codigo_grupo.Equals("*"))
						select item).ToList();

			return data;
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
                    resultado = DataSourceLoader.Load(context.TblPuntosXProductos, loadOptions);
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
        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPuntosXProductos Insertar(TblPuntosXProductos objeto)
		{
			TblPuntosXProductos objeto_retorno = null;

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
		public TblPuntosXProductos Actualizar(TblPuntosXProductos objeto)
		{
			TblPuntosXProductos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = ConsultarIdSeguridad(objeto.IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro no encontrado.");

				objeto_retorno.StrTransaccion = objeto.StrTransaccion;
				objeto_retorno.StrLinea = objeto.StrLinea;
				objeto_retorno.StrGrupo = objeto.StrGrupo;
				objeto_retorno.StrProducto = objeto.StrProducto;
				objeto_retorno.IntValorTotal = objeto.IntValorTotal;
				objeto_retorno.IntCantidad = objeto.IntCantidad;
				objeto_retorno.IntPuntos = objeto.IntPuntos;

				return this.Edit(objeto_retorno);

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
		}


        /// <summary>
        /// Actualiza un registro existente en TblProductosTercero
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPuntosXProductos ActualizarAll(TblPuntosXProductos objeto)
        {
            TblPuntosXProductos objeto_retorno = null;

            try
            {

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTransaccion", objeto.StrTransaccion),
                    new SqlParameter("@StrLinea", objeto.StrLinea),
                    new SqlParameter("@StrGrupo", objeto.StrGrupo),
                    new SqlParameter("@StrProducto", objeto.StrProducto),
                    new SqlParameter("@IntValorTotal", objeto.IntValorTotal),
                    new SqlParameter("@IntCantidad", objeto.IntCantidad),
                    new SqlParameter("@IntPuntos", objeto.IntPuntos)
                };

                string sql_script = string.Format(" UPDATE TblPuntosXProductos set ")
                + "StrTransaccion = @StrTransaccion, "
                + "StrLinea = @StrLinea, "
                + "StrGrupo = @StrGrupo, "
                + "StrProducto = @StrProducto, "
                + "IntValorTotal = @IntValorTotal, "
                + "IntCantidad = @IntCantidad, "
                + "IntPuntos = @IntPuntos "
                + "WHERE IdSeguridad = @IdSeguridad";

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
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPuntosXProductos Eliminar(TblPuntosXProductos objeto)
		{
			TblPuntosXProductos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}

		public List<TblPuntosXProductos> Eliminar(List<Guid> lista_Datos)
		{
			List<TblPuntosXProductos> objeto_retorno = new List<TblPuntosXProductos>();

			try
			{
				foreach (var item in lista_Datos)
				{
					TblPuntosXProductos objeto = ConsultarIdSeguridad(item);

					if (objeto != null)
					{
						this.Delete(objeto);
						objeto_retorno.Add(objeto);
					}
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Elimina un registro de TblPuntosXFPago
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblPuntosXProductos Eliminacion_Individual(Guid IdSeguridad)
		{
			TblPuntosXProductos objeto_retorno = null;

			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = ConsultarIdSeguridad(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");


				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException); ;
			}

			return objeto_retorno;
		}
		#endregion
	}
}

