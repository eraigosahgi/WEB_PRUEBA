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

                //objeto.StrUndCompra = "0";
                //objeto.StrProveedor = "0";
                //objeto.StrMoneda = "0";

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;
                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrProducto);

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
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.StrUnidad = objeto.StrUnidad;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.IntPrecio1 = objeto.IntPrecio1;
                objeto_retorno.IntPrecio2 = objeto.IntPrecio2;
                objeto_retorno.IntPrecio3 = objeto.IntPrecio3;
                objeto_retorno.IntPrecio4 = objeto.IntPrecio4;
                objeto_retorno.IntPrecio5 = objeto.IntPrecio5;
                objeto_retorno.IntPrecio6 = objeto.IntPrecio6;
                objeto_retorno.IntPrecio7 = objeto.IntPrecio7;
                objeto_retorno.IntPrecio8 = objeto.IntPrecio8;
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
        /// Elimina un registro en TblPresentacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPresentacion Eliminar(TblPresentacion objeto)
        {
            TblPresentacion objeto_retorno = null;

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


    }
}
