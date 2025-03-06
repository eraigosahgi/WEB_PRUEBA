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
	public class Ctrl_TarifasIva : BaseObject<TblIvas>
	{

		#region Constructores 

		public Ctrl_TarifasIva(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblIvas Insertar(TblIvas objeto)
		{
			TblIvas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.intValor = objeto.intValor;
				objeto.intValor2 = objeto.intValor2;

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblIvas Actualizar(TblIvas objeto, string codigo)
		{
			TblIvas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.IntIdIva;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@IntIdIva", objeto.IntIdIva),
					new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
					new SqlParameter("@intValor", objeto.intValor),
					new SqlParameter("@intValor2", objeto.intValor2)
				};

				string cambio_codigo = (codigo != objeto.IntIdIva) ? "IntIdIva = @IntIdIva," : string.Empty;

				string sql_script = string.Format("UPDATE TblIvas set {0} StrDescripcion = @StrDescripcion, intValor = @intValor, intValor2 = @intValor2 WHERE IntIdIva = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.IntIdIva);
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblIvas Eliminar(TblIvas objeto)
		{
			TblIvas objeto_retorno = null;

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

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblIvas> Consultar()
		{
			var datos = (from item in context.TblIvas
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene lista de Tarifas IVA para el control de DevExpress.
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
                    resultado = DataSourceLoader.Load(context.TblIvas, loadOptions);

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
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblIvas Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblIvas
						 where item.IntIdIva.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las tarifas de iva o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblIvas</returns>
        public List<TblIvas> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblIvas
                         where (item.IntIdIva.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        public List<TblIvas> ConsultarPorValor(decimal valor_iva)
		{
			var datos = (from item in context.TblIvas
						 where item.intValor == valor_iva
						 select item).ToList();

			return datos;
		}
        #endregion
    }
}
