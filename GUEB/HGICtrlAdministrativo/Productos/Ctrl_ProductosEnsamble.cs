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
        public TblEnsamble Actualizar(TblEnsamble objeto)
        {
            TblEnsamble objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntEmpresa = objeto.IntEmpresa;
                objeto_retorno.StrProductoPPal = objeto.StrProductoPPal;
                objeto_retorno.StrProductoSecundario = objeto.StrProductoSecundario;
                objeto_retorno.IntTipo = objeto.IntTipo;
                objeto_retorno.StrUnidad = objeto.StrUnidad;
                objeto_retorno.StrBodega = objeto.StrBodega;
                objeto_retorno.IntCantidad = objeto.IntCantidad;
                objeto_retorno.StrDetalle = objeto.StrDetalle;
                objeto_retorno.IntId = objeto.IntId;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;
                objeto_retorno.IntOrden = objeto.IntOrden;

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
        /// Elimina un registro en TblEnsamble
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEnsamble Eliminar(TblEnsamble objeto)
        {
            TblEnsamble objeto_retorno = null;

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
        public List<TblEnsamble> Consultar()
        {
            var datos = (from item in context.TblEnsamble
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


        /// <summary>
        /// Consulta por producto Ppal y empresa
        /// </summary>
        /// <param name="producto"></param>
        /// <param name="empresa"></param>
        /// <returns>datos</returns>
        public List<TblEnsamble> ConsultaXProducto(string producto, int empresa)
        {
            var datos = (from item in context.TblEnsamble
                         where item.StrProductoPPal.Equals(producto) && item.IntEmpresa == empresa
                         select item).ToList();

            return datos;
        }
        #endregion

    }
}

