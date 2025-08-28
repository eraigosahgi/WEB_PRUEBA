using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HGICtrlAdministrativo
{
    public class Ctrl_ProductosEnsamble : BaseObject<TblEnsamble>
    {

        #region Constructores 

        public Ctrl_ProductosEnsamble(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblEnsamble
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEnsamble Insertar(TblEnsamble objeto)
        {
            TblEnsamble objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Valida si el producto esta vigente
                ValidarProductoVigenteEnsamble(objeto.StrProductoSecundario, "insertar");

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
        /// Actualiza un registro existente en TblEnsamble
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        /// 
        public TblEnsamble Actualizar(TblEnsamble objeto)
        {
            TblEnsamble objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrDetalle == null)
                    objeto.StrDetalle = "";


                ValidarProductoVigenteEnsamble(objeto.StrProductoSecundario, "editar");

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@IntEmpresa", objeto.IntEmpresa),
                    new SqlParameter("@StrProductoPPal", objeto.StrProductoPPal),
                    new SqlParameter("@StrProductoSecundario", objeto.StrProductoSecundario),
                    new SqlParameter("@IntTipo", objeto.IntTipo),
                    new SqlParameter("@StrUnidad", objeto.StrUnidad),
                    new SqlParameter("@StrBodega", objeto.StrBodega),
                    new SqlParameter("@IntCantidad", objeto.IntCantidad),
                    new SqlParameter("@StrDetalle", objeto.StrDetalle),
                    new SqlParameter("@IntOrden", objeto.IntOrden),
                };

                string sql_script = string.Format("UPDATE TblEnsamble set ")
                + "IntEmpresa = @IntEmpresa, "
                + "StrProductoPPal = @StrProductoPPal, "
                + "StrProductoSecundario = @StrProductoSecundario, "
                + "IntTipo = @IntTipo, "
                + "StrUnidad = @StrUnidad, "
                + "StrBodega = @StrBodega, "
                + "IntCantidad = @IntCantidad, "
                + "StrDetalle = @StrDetalle, "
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
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina un registro en TblEnsamble
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEnsamble Eliminar(Guid StrIdSeguridad)
        {
            TblEnsamble objeto_retorno = null;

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

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblEnsamble> Consultar()
        {
            var datos = (from item in context.TblEnsamble
                         select item).ToList();

            return datos;
        }

        /// <summary>
        ///  Valida si el producto que se desea incluir en un ensamble, si esta vigente
        /// </summary>
        /// <param name="StrProductoSecundario"></param>
        /// <returns></returns>
        /// <exception cref="ApplicationException"></exception>
        public bool ValidarProductoVigenteEnsamble(string StrProductoSecundario, string operacion)
        {
            var vigente = context.TblProductos
                               .Where(p => p.StrIdProducto == StrProductoSecundario)
                               .Select(p => p.IntVigente)        // 1 = vigente, 0 = no vigente
                               .FirstOrDefault();

            if (vigente == 0)
                throw new ApplicationException(
                    "No se puede " + operacion + " este producto porque no está vigente. " +
                    "Para editarlo, primero actívelo en el catálogo de productos."
                );

            if (vigente == 0)
                throw new ApplicationException("Producto no se encuentra vigente, desea activarlo para continuar con el proceso?");

            return true;
        }


        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblEnsamble Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblEnsamble
                         where item.StrProductoSecundario.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        public List<TblEnsamble> ConsultarEnsamblesDeProducto(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            List<TblEnsamble> datos = (from item in context.TblEnsamble
                                       where item.StrProductoSecundario.Equals(codigo)
                                       select item).ToList();

            return datos;
        }

        /// <summary>
        /// Valida si este es un producto con ensamble
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns></returns>
        public bool ProductoConEnsamble(string codigo)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo))
                    throw new ApplicationException("No se encontró el código.");

                var datos = (from item in context.TblEnsamble
                             where item.StrProductoPPal.Equals(codigo)
                             select item.StrProductoPPal).FirstOrDefault();
                if (!string.IsNullOrEmpty(datos))
                    return true;
                else
                    return false;

            }
            catch (Exception)
            {

                return false;
            }


        }

        /// <summary>
        /// Obtiene productos a copiar
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public List<TblEnsamble> ObtenerXPPal(string producto)
        {
            if (string.IsNullOrEmpty(producto))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblEnsamble
                         where item.StrProductoPPal.Equals(producto)
                         && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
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
                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }
                combinedFilter.Add(customFilter);
                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblEnsamble, loadOptions);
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
        public TblEnsamble Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblEnsamble
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

