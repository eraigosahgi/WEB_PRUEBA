using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGIData.ControllerSql;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGICtrlUtilidades.Recursos;

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_ProductosCategoria : BaseObject<TblProductosXCategoria>
    {

        #region Constructores 

        public Ctrl_ProductosCategoria(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblProductosXCategoria Insertar(TblProductosXCategoria objeto)
        {
            TblProductosXCategoria objeto_retorno = null;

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
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        #region Actualizar


        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblProductosXCategoria Actualizar(TblProductosXCategoria objeto)
        {
            TblProductosXCategoria objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrProducto, objeto.StrCategoria);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.IntValor = objeto.IntValor;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion Actualizar

        #region Consultar

        public List<TblProductosXCategoria> Consultar(string StrProducto)
        {
            var datos = (from item in context.TblProductosXCategoria
                         where item.StrProducto.Equals(StrProducto)
                         && item.IntValor == true
                         select item).ToList();

            return datos;
        }

        public TblProductosXCategoria Consultar(string StrProducto, string StrCategoria)
        {
            var datos = (from item in context.TblProductosXCategoria
                         where item.StrProducto.Equals(StrProducto)
                         && item.StrCategoria.Equals(StrCategoria)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Eliminar

        /// <summary>
        /// Elimina las categorias asociadas a un producto
        /// </summary>
        /// <param name="codigo_producto">código del producto</param>
        /// <returns></returns>
        public bool EliminarPorProducto(string codigo_producto)
        {
            try
            {
                List<TblProductosXCategoria> categorias_producto = Consultar(codigo_producto);

                foreach (var item in categorias_producto)
                {
                    this.Delete(item);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
            return true;
        }

        #endregion

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de la categoría productos
        /// </summary>
        /// <param name="lista_Datos">lista_Datos</param>
        /// <returns>lista de la categoría productos</returns>
        public List<ProductoCategoria> Agregar(List<ProductoCategoria> lista_Datos)
        {
            try
            {
                foreach (ProductoCategoria item in lista_Datos)
                {
                    try
                    {
                        //Valida los datos del registro
                        ProductoCategoria item_nuevo = Validar(item, Crud.Insertar);
                        ProductoCategoria producto_categoria = new ProductoCategoria();
                        //Convierte el objeto a objeto de base de datos
                        TblProductosXCategoria datos = producto_categoria.Convertir(item_nuevo);
                        var flag_datos = datos;
                        //Inserta el registro en base de datos
                        this.Add(datos);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return lista_Datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza la lista de ProductoCategoría
        /// </summary>
        /// <param name="lista_datos">lista_datos</param>
        /// <returns>Lista de ProductoCategoría</returns>
        public List<ProductoCategoria> Actualizar(List<ProductoCategoria> lista_datos)
        {
            try
            {
                foreach (ProductoCategoria item in lista_datos)
                {
                    try
                    {
                        ProductoCategoria item_editar = new ProductoCategoria();

                        //Valida los datos del registro
                        item_editar = Validar(item, Crud.Actualizar);

                        //Convierte el objeto a objeto de base de datos
                        TblProductosXCategoria datos = item_editar.Convertir(item_editar);

                        //Inserta el registro en base de datos
                        var flag_datos = datos;
                        this.Edit(datos);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return lista_datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos del objeto 
        /// </summary>
        /// <param name="datos">datos</param>
        /// <param name="operacion_crud">operacion_crud</param>
        /// <returns>Objeto validado</returns>
        public ProductoCategoria Validar(ProductoCategoria datos, Crud operacion_crud)
        {
            try
            {
                if (datos != null)
                {
                    TblProductosXCategoria datos_maximo_minimo = Consultar(datos.CodigoProducto, datos.CodigoCategoria);

                    if (operacion_crud.GetHashCode() == Crud.Insertar.GetHashCode())
                    {
                        if (datos_maximo_minimo != null)
                            throw new ApplicationException(string.Format("Ya se encuentra registrada la Categoría {0} para el producto {1}", datos.CodigoProducto, datos.CodigoCategoria));
                    }

                    if (operacion_crud.GetHashCode() == Crud.Actualizar.GetHashCode())
                    {
                        if (datos_maximo_minimo == null)
                            throw new ApplicationException(string.Format("No se encuentra registrada la Categoría {0} para el producto {1}", datos.CodigoProducto, datos.CodigoCategoria));
                    }

                    Ctrl_Categorias categoria_bd = new Ctrl_Categorias(autenticacion);
                    TblCategoriasProd tbl_categoria_producto = categoria_bd.ConsultarCodigo(datos.CodigoCategoria).FirstOrDefault();
                    if (tbl_categoria_producto == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el CodigoCategoria", datos.CodigoCategoria));

                    //Producto
                    Ctrl_Productos producto_bd = new Ctrl_Productos(autenticacion);
                    TblProductos tbl_linea = producto_bd.Consultar(datos.CodigoProducto);
                    if (tbl_linea == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Producto", datos.CodigoProducto));
                }

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

    }
}
