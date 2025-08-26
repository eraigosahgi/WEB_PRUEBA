using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlAdministrativo.Productos;

namespace HGICtrlAdministrativo
{
    public class Ctrl_ProductoEquivalente : BaseObject<TblProductosEquivalentes>
    {

        #region Constructores 

        public Ctrl_ProductoEquivalente(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblProductosEquivalentes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProductosEquivalentes Insertar(TblProductosEquivalentes objeto)
        {
            TblProductosEquivalentes objeto_retorno = null;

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
        /// Actualiza un registro existente en TblProductosEquivalentes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProductosEquivalentes Actualizar(TblProductosEquivalentes objeto)
        {
            TblProductosEquivalentes objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrProducto = objeto.StrProducto;
                objeto_retorno.StrEquivalente = objeto.StrEquivalente;
                objeto_retorno.IntProceso = objeto.IntProceso;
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
        /// Elimina un registro en TblProductosEquivalentes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProductosEquivalentes Eliminar(TblProductosEquivalentes objeto)
        {
            TblProductosEquivalentes objeto_retorno = null;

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

        public TblProductosEquivalentes Eliminar(Guid StrIdSeguridad)
        {
            TblProductosEquivalentes objeto_retorno = null;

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
        public List<TblProductosEquivalentes> Consultar()
        {
            var datos = (from item in context.TblProductosEquivalentes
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
                    resultado = DataSourceLoader.Load(context.TblProductosEquivalentes, loadOptions);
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
        /// Obtiene datos por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>datos</returns>
        public TblProductosEquivalentes Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontro el codigo.");

            var datos = (from item in context.TblProductosEquivalentes
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de datos con productos y procesos
        /// </summary>
        /// <param name="lista_Datos">lista_Datos</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="proceso">proceso</param>
        /// <returns>Lista de datos con productos y procesos</returns>
        public List<string> Agregar(List<string> lista_Datos, string codigo_producto, short proceso)
        {
            try
            {
                foreach (string item in lista_Datos)
                {
                    try
                    {
                        //Valida los datos del registro
                        if (proceso > 0)
                        {
                            //Producto
                            Ctrl_Productos producto_bd = new Ctrl_Productos(autenticacion);                         
                            TblProductos tbl_linea = producto_bd.Consultar(codigo_producto);
                            if (tbl_linea == null)
                                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Producto", codigo_producto));
                        }

                        //Construye el objeto a insertar
                        ProductoEquivalente item_producto = new ProductoEquivalente();
                        item_producto.CodigoProducto = codigo_producto;
                        item_producto.Proceso = proceso;
                        item_producto.CodigoProductoEquivalente = item;

                        //Convierte el objeto a objeto de base de datos
                        TblProductosEquivalentes datos = item_producto.Convertir(item_producto);

                        //Inserta el registro en base de datos
                        var flag_datos = datos; 
                        this.Add(datos); 
                    }
                    catch (Exception excepcion)
                    {
                        string tipo_proceso = (proceso == 0) ? "Equivalentes" : (proceso == 1) ? "Relacionados" : (proceso == 2) ? "Rentables" : (proceso == 3) ? "Cruzados" : "";
                        throw new ApplicationException(string.Format("Error al insertar los productos {0} para el producto {1} - {2}", tipo_proceso, codigo_producto, excepcion.Message));
                    }
                }

                return lista_Datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion 
    }
}
