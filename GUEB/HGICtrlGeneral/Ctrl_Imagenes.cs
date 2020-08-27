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

			if (string.IsNullOrEmpty(tabla))
				throw new ApplicationException("No se encontró el codigo.");

			var datos = (from item in context.TblImagenes
						 where item.StrTabla.Equals(tabla)
						 && item.StrIdCodigo.Equals(codigo)
						 select item).OrderBy(x => x.IntOrden).ToList();

			return datos;
		}


		///// <summary>
		///// Crear
		///// </summary>
		///// <param name="objeto">datos del objeto</param>
		///// <returns>objeto</returns>
		//public TblImagenes Insertar(TblImagenes objeto)
		//{
		//	TblImagenes objeto_retorno = null;

		//	try
		//	{
		//		if (objeto == null)
		//			throw new ApplicationException("No se encontraron datos.");

		//		objeto.StrUndCompra = "0";
		//		objeto.StrProveedor = "0";
		//		objeto.StrMoneda = "0";
		//		objeto.StrLinea = "0";
		//		objeto.StrGrupo = "0";
		//		objeto.StrClase = "0";
		//		objeto.StrTipo = "0";
		//		objeto.IntVigente = 1;
		//		objeto.StrCodAlterno = objeto.StrIdProducto;
		//		objeto.StrProductoPpal = objeto.StrIdProducto;
		//		objeto.StrUndCompra = objeto.StrUnidad;
		//		objeto.StrOrden = objeto.StrIdProducto;
		//		objeto.StrPParametro1 = "0";
		//		objeto.StrPParametro2 = "0";
		//		objeto.StrPParametro3 = "0";
		//		objeto.StrPParametro4 = "0";
		//		objeto.StrPParametro5 = "0";
		//		objeto.StrPParametro6 = "0";
		//		objeto.IntPuntos = 0;
		//		objeto.DatFechaAct = DateTime.Now;



		//		objeto_retorno = this.Add(objeto);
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
	}
}