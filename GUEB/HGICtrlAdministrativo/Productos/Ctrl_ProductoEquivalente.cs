using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
    class Ctrl_ProductoEquivalente : BaseObject<TblProductosEquivalentes>
    {

        #region Constructores 

        public Ctrl_ProductoEquivalente(ModeloAutenticacion autenticacion) : base(autenticacion) { }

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
