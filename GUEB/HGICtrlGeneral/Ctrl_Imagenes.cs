using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_Imagenes : BaseObject<TblImagenes>
	{

		#region Constructores 

		public Ctrl_Imagenes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblImagenes> Consultar()
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblImagenes.AsNoTracking()
						 select item).ToList();

			return datos;
		}

		///// <summary>
		///// Otiene todos los datos paginados
		///// </summary>
		///// <param name="desde"></param>
		///// <param name="hasta"></param>
		///// <returns></returns>
		//public List<TblImagenes> ConsultarConPaginacion(int desde, int hasta)
		//{
		//	context.Configuration.LazyLoadingEnabled = false;
		//	var datos = (from item in context.TblImagenes.AsNoTracking()
		//				 select item).OrderBy(x => x.StrIdProducto).Skip(desde).Take(hasta).ToList();

		//	return datos;
		//}


		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public List<TblImagenes> ConsultarPorTablayCodigo(string tabla, string codigo)
		{
			if (string.IsNullOrEmpty(tabla))
				throw new ApplicationException("No se encontró la tabla.");

			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el codigo.");

			var datos = (from item in context.TblImagenes
						 where item.StrTabla.Equals(tabla)
						 && item.StrIdCodigo.Equals(codigo)
						 select item).OrderBy(x => x.IntOrden).ToList();

			return datos;
		}

        public TblImagenes ConsultarPorTablaCodigoOrden(string tabla, string codigo, int orden)
        {
            if (string.IsNullOrEmpty(tabla))
                throw new ApplicationException("No se encontró la tabla.");

            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el codigo.");

            var datos = (from item in context.TblImagenes
                         where item.StrTabla.Equals(tabla)
                         && item.StrIdCodigo.Equals(codigo)
						 && item.IntOrden == orden
                         select item).FirstOrDefault();

            return datos;
        }

        #region Eliminar

        /// <summary>
        /// Elimina las imagenes asociadas a un producto
        /// </summary>
        /// <param name="codigo_producto">código del producto</param>
        /// <returns></returns>
        public bool EliminarPorProducto(string codigo_producto)
		{
			try
			{
				List<TblImagenes> imagenes_producto = ConsultarPorTablayCodigo("TblProductos", codigo_producto);

				foreach (var item in imagenes_producto)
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

		/// <summary>
		/// Eliminar imagen de presentacion del producto
		/// </summary>
		/// <param name="codigo_producto"></param>
		/// <returns></returns>
		/// <exception cref="ApplicationException"></exception>
        public bool EliminarPresentacionProducto(string codigo_producto)
        {
            try
            {
                TblImagenes imagen_producto = ConsultarPorTablaCodigoOrden("TblProductos", codigo_producto, 0);

				if (imagen_producto != null)
				{
                    this.Delete(imagen_producto);
				}
				else
				{
                    throw new ApplicationException("No se encontró imagen.");
                }

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
            return true;
        }

        #endregion

        #region Insertar

        public TblImagenes Insertar(TblImagenes objeto)
		{
			TblImagenes objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();
				objeto.DatFechaAct = DateTime.Now;

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return objeto_retorno;
		}

        #endregion


        #region Actualizar

        public TblImagenes ActualizarImagenPresentacion(string codigo_producto, byte[] imagen)
        {

            var objeto_retorno = ConsultarPorTablaCodigoOrden("TblProductos", codigo_producto, 0);

            if (objeto_retorno == null)
            {
                TblImagenes imagen_presentacion = new TblImagenes();
                imagen_presentacion.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                imagen_presentacion.StrTabla = "TblProductos";
                imagen_presentacion.StrIdCodigo = codigo_producto;
                imagen_presentacion.IntOrden = 0;
                imagen_presentacion.StrArchivo = string.Empty;
                imagen_presentacion.Imagen = imagen;

                objeto_retorno = this.Insertar(imagen_presentacion);
            }
            else
            {
                objeto_retorno.Imagen = imagen;
                this.Edit(objeto_retorno);
            }



            return objeto_retorno;
        }

        ///// <summary>
        ///// Actualizar
        ///// </summary>
        ///// <param name="objeto">datos del objeto</param>
        ///// <param name="codigo">código actual</param>
        ///// <returns>objeto</returns>
        //public TblImagenes Actualizar(TblImagenes objeto)
        //{
        //	TblImagenes objeto_retorno = null;
        //	bool actualizar_presentacion = false;
        //	TblPresentacion presentacion = new TblPresentacion();

        //	try
        //	{
        //		if (objeto == null)
        //			throw new ApplicationException("No se encontraron datos.");



        //		objeto_retorno = Consultar(objeto.StrIdProducto);
        //		if (objeto_retorno == null)
        //			throw new ApplicationException("Registro No encontrado.");

        //		#region Creacion Informacion Adicional

        //		if (objeto_retorno.StrUnidad != objeto.StrUnidad)
        //		{
        //			if (objeto_retorno.TblPresentacion != null)
        //			{
        //				//presentacion = objeto_retorno.TblPresentacion.Where(p => p.StrUnidad.Equals(objeto.StrUnidad)).FirstOrDefault();
        //				if (objeto_retorno.TblPresentacion.Where(p => p.StrUnidad.Equals(objeto.StrUnidad)).FirstOrDefault() == null)
        //				{
        //					actualizar_presentacion = true;
        //				}
        //			}
        //			else
        //			{
        //				objeto_retorno.TblPresentacion = new List<TblPresentacion>();
        //				actualizar_presentacion = true;
        //			}

        //			if (actualizar_presentacion == true)
        //			{
        //				presentacion.StrProducto = objeto_retorno.StrIdProducto;
        //				presentacion.StrUnidad = objeto.StrUnidad;
        //				presentacion.IntCantidad = 1;
        //				HGICtrlAdministrativo.Productos.Ctrl_ProductosPresentacion _presentacion = new HGICtrlAdministrativo.Productos.Ctrl_ProductosPresentacion(autenticacion);
        //				presentacion = _presentacion.Insertar(presentacion);
        //			}
        //		}

        //		#endregion

        //		objeto_retorno.StrDescripcion = objeto.StrDescripcion;
        //		objeto_retorno.StrUnidad = objeto.StrUnidad;
        //		objeto_retorno.IntIva = objeto.IntIva;
        //		objeto_retorno.IntRetencion = objeto.IntRetencion;
        //		objeto_retorno.Strauxiliar = objeto.Strauxiliar;
        //		objeto_retorno.IntPrecio1 = objeto.IntPrecio1;
        //		objeto_retorno.IntAIU = objeto.IntAIU;
        //		objeto_retorno.IntImpConsumo = objeto.IntImpConsumo;
        //		objeto_retorno.IntImpuesto1 = objeto.IntImpuesto1;

        //		objeto_retorno = this.Edit(objeto_retorno);

        //		if (actualizar_presentacion == true)
        //		{
        //			objeto_retorno.TblPresentacion.Add(presentacion);
        //		}


        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (objeto != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdProducto);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
        //	}

        //	return objeto_retorno;
        //}

        ///// <summary>
        ///// Eliminar
        ///// </summary>
        ///// <param name="objeto">datos del objeto</param>
        ///// <returns>objeto</returns>
        //public TblImagenes Eliminar(TblImagenes objeto)
        //{
        //	TblImagenes objeto_retorno = null;

        //	try
        //	{
        //		if (objeto == null)
        //			throw new ApplicationException("No se encontraron datos.");

        //		this.Delete(objeto);
        //		objeto_retorno = objeto;
        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (objeto != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdProducto);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
        //	}

        //	return objeto_retorno;
        //}

        /// <summary>
        /// Obtiene datos por identificacion_tercero
        /// </summary>
        /// <param name="identificacion_tercero">código</param>
        /// <returns>objeto</returns>
        //public List<TblImagenes> ConsultarProductosTercero(string identificacion_tercero)
        //{
        //	if (string.IsNullOrEmpty(identificacion_tercero))
        //		throw new ApplicationException("No se encontró el código.");

        //	//var datos = (from item in context.TblImagenes
        //	//	join tercero_lineas in context.TblLineas on identificacion_tercero equals tercero.IntIdentificacion
        //	//	where item.StrLinea.Equals(tercero_lineas)
        //	//	select item).ToList();

        //	return datos;
        //}

        #endregion
    }
}