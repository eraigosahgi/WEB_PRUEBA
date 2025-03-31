using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;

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
	public class Ctrl_ParametrizacionPuntos : BaseObject<TblPuntosXFPago>
	{
		#region Constructores
		public Ctrl_ParametrizacionPuntos(ModeloAutenticacion autenticacion) : base(autenticacion)
		{

		}
		#endregion

		#region Consultar
		public List<TblPuntosXFPago> Consultar(int Tipo)
		{
			var datos = (from item in context.TblPuntosXFPago
						 where item.IntTipo == Tipo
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
                    resultado = DataSourceLoader.Load(context.TblPuntosXFPago, loadOptions);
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

        #region Consulta_IdSeguridad
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblPuntosXFPago ConsultarIdSeguridad(Guid IdSeguridad)
		{

			var datos = (from item in context.TblPuntosXFPago
						 where item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();


			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblPuntosXFPago ConsultarPorTipo(int tipo_registro, int forma_pago)
		{

			var datos = (from item in context.TblPuntosXFPago
						 where item.IntTipo == tipo_registro
						 && item.IntFormaPago == forma_pago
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
		public TblPuntosXFPago Insertar(TblPuntosXFPago objeto)
		{
			TblPuntosXFPago objeto_retorno = null;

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
		public TblPuntosXFPago Actualizar(TblPuntosXFPago objeto)
		{
			TblPuntosXFPago objeto_retorno = null;
			string Strsql;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

				Strsql = "UPDATE TblPuntosXFPago" + Environment.NewLine;
				Strsql += "SET IntFormaPago = " + objeto.IntFormaPago + Environment.NewLine;

				if (objeto.IntValorTotal == null)
				{
					objeto.IntValorTotal = 0;
				}

				Strsql += ",IntValorTotal = " + objeto.IntValorTotal + Environment.NewLine;
				Strsql += ",IntTipo = " + objeto.IntTipo + Environment.NewLine;
				Strsql += ",IntPuntos = " + objeto.IntPuntos + Environment.NewLine;
				Strsql += "WHERE IdSeguridad = '" + objeto.IdSeguridad + "'" + Environment.NewLine;

				Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

				objeto_retorno = ConsultarIdSeguridad(objeto.IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				return objeto_retorno;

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
        public TblPuntosXFPago ActualizarAll(TblPuntosXFPago objeto)
        {
            TblPuntosXFPago objeto_retorno = null;

            try
            {

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@IntFormaPago", objeto.IntFormaPago),
                    new SqlParameter("@IntValorTotal", objeto.IntValorTotal),
                    new SqlParameter("@IntPuntos", objeto.IntPuntos)
                };

                string sql_script = string.Format("UPDATE TblPuntosXFPago set ")
                + "IntFormaPago = @IntFormaPago, "
                + "IntValorTotal = @IntValorTotal, "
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
        public TblPuntosXFPago Eliminar(TblPuntosXFPago objeto)
		{
			TblPuntosXFPago objeto_retorno = null;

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

		public List<TblPuntosXFPago> Eliminar(List<Guid> lista_Datos)
		{
			List<TblPuntosXFPago> objeto_retorno = new List<TblPuntosXFPago>();

			try
			{
				foreach (var item in lista_Datos)
				{
					TblPuntosXFPago objeto = ConsultarIdSeguridad(item);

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
		#endregion

		#region Eliminación_Individual
		/// <summary>
		/// Elimina un registro de TblPuntosXFPago
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblPuntosXFPago Eliminacion_Individual(Guid IdSeguridad)
		{
			TblPuntosXFPago objeto_retorno = null;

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
