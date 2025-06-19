using HGICtrlGeneral;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades;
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
    public class Ctrl_MaximoMinimo : BaseObject<TblMaximoMinimo>
    {

        #region Constructores 

        public Ctrl_MaximoMinimo(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el producto con min, max ubicación y la bodega
        /// </summary>
        /// <param name="lista_Datos">lista_Datos</param>
        /// <returns>Producto con min, max ubicación y la bodega</returns>
        public List<MaximoMinimo> Agregar(List<MaximoMinimo> lista_Datos)
        {
            try
            {
                foreach (MaximoMinimo item in lista_Datos)
                {
                    try
                    {
                        MaximoMinimo maximo_minimo = new MaximoMinimo();
                        //Valida los datos del registro
                        MaximoMinimo item_nuevo = Validar(item, Crud.Insertar);

                        //Convierte el objeto a objeto de base de datos
                        TblMaximoMinimo datos = maximo_minimo.Convertir(item_nuevo);

                        //Inserta el registro en base de datos
                        var flag_datos = datos;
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

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los productos en la bodega
        /// </summary>
        /// <param name="datos">datos</param>
        /// <param name="operacion_crud">operacion_crud</param>
        /// <returns>Productos en la bodega</returns>
        public MaximoMinimo Validar(MaximoMinimo datos, Crud operacion_crud)
        {
            try
            {
                if (datos != null)
                {
                    TblMaximoMinimo datos_maximo_minimo = Obtener(datos.Producto, datos.Bodega);

                    if (operacion_crud.GetHashCode() == Crud.Insertar.GetHashCode())
                    {
                        if (datos_maximo_minimo != null)
                            throw new ApplicationException(string.Format("Ya se encuentra registrado El máximo minimo de la bodega {0} para el producto {1}", datos.Bodega, datos.Producto));
                    }

                    if (operacion_crud.GetHashCode() == Crud.Actualizar.GetHashCode())
                    {
                        if (datos_maximo_minimo == null)
                            throw new ApplicationException(string.Format("No se encuentra registrado El máximo minimo de la bodega {0} para el producto {1}", datos.Bodega, datos.Producto));
                    }

                    //Producto
                    Ctrl_Productos producto_bd = new Ctrl_Productos(autenticacion);                   
                    TblProductos tbl_linea = producto_bd.Consultar(datos.Producto);
                    if (tbl_linea == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Producto", datos.Producto));

                    //Bodega
                    Ctrl_Bodegas bodega_bd = new Ctrl_Bodegas(autenticacion);                   
                    TblBodegas tbl_bodega = bodega_bd.Consultar(datos.Bodega);
                    if (tbl_bodega == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Bodega", datos.Bodega));

                    //Ubicación
                    Ctrl_Ubicaciones ubicacion_bd = new Ctrl_Ubicaciones(autenticacion);                  
                    TblUbicaciones tbl_ubicacion = ubicacion_bd.ConsultarCodigo(datos.Ubicacion).FirstOrDefault();
                    if (tbl_ubicacion == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Ubicacion", datos.Ubicacion));
                }

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB*******
        /// Obtiene el Producto por bodega 
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_bodega">codigo_bodeg</param>
        /// <returns>producto por bodega </returns>
        public TblMaximoMinimo Obtener(string codigo_producto, string codigo_bodega)
        {
            try
            {
                var datos = from item in context.TblMaximoMinimo
                            where item.StrProducto.Equals(codigo_producto)
                            && item.IntBodega.Equals(codigo_bodega)
                            select item;

                return datos.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        #endregion

    }
}
