using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_ProductoImagen : BaseObject<TblImagenes> 
    {
        #region Constructores 

        public Ctrl_ProductoImagen(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las imagenes del producto por código o convensión de caracteres (*)
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <returns>imagenes del producto por código o (*)</returns>
        public List<TblImagenes> ObtenerProductoImagen(string codigo_producto)
        {
            try
            {
                var datos = (from imagen in context.TblImagenes
                                 where imagen.StrTabla.Equals("TblProductos") &&
                                 imagen.StrIdCodigo.Equals(codigo_producto) || codigo_producto.Equals("*")
                                 orderby imagen.IntOrden
                                 select imagen).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Gestiona las imagenes del producto (almacena - actualiza).
        /// si el codigo del producto es null, elmina las imagenes una a una según el parametro imagenes.
        /// </summary>
        /// <param name="imagenes">imagenes</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="ruta_WS">ruta_WS</param>
        /// <param name="nit_empresa">"nit_empresa</param>
        /// <param name="actualizar">actualizar</param>
        /// <returns>Gestiona las imagenes del producto</returns>
        public List<ProductoImagenUrl> GestionImagenes(List<TblImagenes> imagenes, string codigo_producto, string ruta_WS, string nit_empresa, bool actualizar = false)
        {
            try
            {
                List<ProductoImagenUrl> imagenes_producto = new List<ProductoImagenUrl>();

                //Ruta de almacenamiento de los archivos
                string ruta_almacenamiento = Cl_Dms.ObtenerCarpeta(string.Empty, autenticacion.Empresa_Identificacion, "1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.ProductoImagen);
                Cl_Imagen img = new Cl_Imagen();

                //si actualiza, elimina los archivos.
                if (actualizar)
                {
                    if (string.IsNullOrWhiteSpace(codigo_producto))
                    {
                        //Construye la lista de string con los códigos de los productos a actualizar imagenes.
                        List<string> productos = new List<string>();
                        productos = imagenes.GroupBy(x => x.StrIdCodigo).Select(g => g.Key).ToList();

                        foreach (var item in productos)
                        {
                            Cl_Directorio.BorrarArchivos(ruta_almacenamiento, string.Format("*_{0}.*", item));
                        }
                    }
                    else
                        Cl_Directorio.BorrarArchivos(ruta_almacenamiento, string.Format("*_{0}.*", codigo_producto));
                }

                foreach (TblImagenes item in imagenes)
                {
                    string ruta_url = string.Format("{0}/{1}.{2}", Cl_Dms.ObtenerUrl(ruta_WS, autenticacion.Empresa_Identificacion, "1",
                        autenticacion.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.ProductoImagen), string.Format("{0}_{1}", item.IntOrden, 
                        item.StrIdCodigo), ImageFormat.Png);

                    bool almacenar_img = true;
                    bool existencia_imagen = false;

                    //Valida si la Url Existe.
                    if (Cl_Archivos.ValidarExistenciaArchivoUrl(ruta_url))
                    {
                        //Obtiene el archivo del directorio local.
                        System.IO.FileInfo archivo_img = Cl_Directorio.ObtenerArchivosDirectorio(ruta_almacenamiento, string.Format("*{0}_{1}.*", item.IntOrden, 
                            item.StrIdCodigo)).FirstOrDefault();

                        if (archivo_img != null)
                        {
                            existencia_imagen = true;
                            almacenar_img = false;
                        }
                    }
                    //Valida si se debe almacenar la imagen.
                    if (almacenar_img)
                    {
                        try
                        {
                            if (item.Imagen != null)
                            {
                                byte[] array = item.Imagen.ToArray();
                                existencia_imagen = img.GuardarRutaEspecifica(array, string.Format("{0}_{1}", item.IntOrden, item.StrIdCodigo), ruta_almacenamiento, ImageFormat.Png);
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }

                    //valida si la imagen existe y genera el objeto de imagenes y la lista de rutas.
                    if (existencia_imagen)
                    {
                        //Carga el objeto de ProductoImagenUrl
                        ProductoImagenUrl objeto = new ProductoImagenUrl();
                        objeto.CodigoProducto = item.StrIdCodigo;
                        objeto.Descripcion = (item.IntOrden != 0) ? item.StrDescripcion : "Presentación";
                        objeto.Orden = item.IntOrden;
                        objeto.Url = ruta_url;

                        imagenes_producto.Add(objeto);
                    }
                }

                return imagenes_producto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
