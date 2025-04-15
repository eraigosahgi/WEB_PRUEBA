using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;
using System.Data.SqlClient;

namespace HGICtrlAdministrativo
{
    public class Ctrl_ProductosPresentacion : BaseObject<TblPresentacion>
    {
        #region Constructores 

        public Ctrl_ProductosPresentacion(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        ///// <summary>
        ///// Agrega un nuevo registro en TblPresentacion
        ///// </summary>
        ///// <param name="objeto">datos del objeto</param>
        ///// <returns>objeto_retorno</returns>
        //public TblPresentacion Insertar(TblPresentacion objeto)
        //{
        //    TblPresentacion objeto_retorno = null;

        //    try
        //    {
        //        if (objeto == null)
        //            throw new ApplicationException("No se encontraron datos.");

        //        objeto_retorno = this.Add(objeto);
        //    }
        //    catch (Exception e)
        //    {
        //        throw new ApplicationException(e.Message, e.InnerException);
        //    }

        //    return objeto_retorno;
        //}

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPresentacion Insertar(TblPresentacion objeto)
        {
            TblPresentacion objeto_retorno = null;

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
        /// Actualiza un registro existente en TblPresentacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPresentacion Actualizar(TblPresentacion objeto)
        {
            TblPresentacion objeto_retorno = null;

            try
            {

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrProducto", objeto.StrProducto),
                    new SqlParameter("@StrUnidad", objeto.StrUnidad),
                    new SqlParameter("@IntCantidad", objeto.IntCantidad),
                    new SqlParameter("@IntPrecio1", objeto.IntPrecio1),
                    new SqlParameter("@IntPrecio2", objeto.IntPrecio2),
                    new SqlParameter("@IntPrecio3", objeto.IntPrecio3),
                    new SqlParameter("@IntPrecio4", objeto.IntPrecio4),
                    new SqlParameter("@IntPrecio5", objeto.IntPrecio5),
                    new SqlParameter("@IntPrecio6", objeto.IntPrecio6),
                    new SqlParameter("@IntPrecio7", objeto.IntPrecio7),
                    new SqlParameter("@IntPrecio8", objeto.IntPrecio8)
                };

                string sql_script = string.Format("UPDATE TblPresentacion set ")
                + "StrProducto = @StrProducto, "
                + "StrUnidad = @StrUnidad, "
                + "IntCantidad = @IntCantidad, "
                + "IntPrecio1 = @IntPrecio1, "
                + "IntPrecio2 = @IntPrecio2, "
                + "IntPrecio3 = @IntPrecio3, "
                + "IntPrecio4 = @IntPrecio4, "
                + "IntPrecio5 = @IntPrecio5, "
                + "IntPrecio6 = @IntPrecio6, "
                + "IntPrecio7 = @IntPrecio7, "
                + "IntPrecio8 = @IntPrecio8 "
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
        /// Elimina un registro en TblPresentacion
        /// </summary>
        /// <param name="IdSeguridad">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPresentacion Eliminar(Guid IdSeguridad)
        {
            TblPresentacion objeto_retorno = null;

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
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblPresentacion> Consultar()
        {
            var datos = (from item in context.TblPresentacion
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
                    resultado = DataSourceLoader.Load(context.TblPresentacion, loadOptions);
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
        public List<TblPresentacion> ObtenerXProducto(string producto)
        {
            var datos = (from item in context.TblPresentacion
                         where item.StrProducto.Equals(producto)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblPresentacion Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblPresentacion
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Maestro de Presentaciones por Código o Convensión de caracteres (*)
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="producto_movil">producto_movil</param>
        /// <param name="producto_ecommerce">producto_ecommerce</param>
        /// <param name="estado">estado</param>
        /// <param name="kardex">kardex</param>
        /// <returns>Lista de Presentaciones</returns>
        public List<TblPresentacion> ObtenerPresentaciones(string codigo_producto, string producto_movil, string producto_ecommerce, string estado, string kardex)
        {
            try
            {

                // Estado = IntVigente (0:inactivo - 1:activo)
                short id_estado = -1;
                short.TryParse(estado, out id_estado);

                // Ecommerce = IntHabilitarProd (0:inactivo - 1:activo)
                short ecommerce = -1;
                short.TryParse(producto_ecommerce, out ecommerce);

                // Kardex = IntKardex (0:inactivo - 1:activo)
                short id_kardex = -1;
                short.TryParse(kardex, out id_kardex);

                // movil = IntMovil (0:inactivo - 1:activo)
                short movil = -1;
                short.TryParse(producto_movil, out movil);

                var datos_presentaciones = (from presentacion in context.TblPresentacion
                                      join producto in context.TblProductos on presentacion.StrProducto equals producto.StrIdProducto
                                      where (producto.StrIdProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                      && (producto.IntVigente == id_estado || estado.Equals("*"))
                                      && (producto.IntHabilitarProd == ecommerce || producto_ecommerce.Equals("*"))
                                      && (producto.IntKardex == id_kardex || kardex.Equals("*"))
                                      && (producto.IntMovil == movil || producto_movil.Equals("*"))
                                      select presentacion).ToList();

                return datos_presentaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
