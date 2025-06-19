using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using System.Data.SqlClient;
using HGICtrlUtilidades.ManejoDatos;
using HGICtrlUtilidades.Funciones;
using HGIData.HGIServiciosWeb;
using HGICtrlGeneral;
using HGICtrlUtilidades.Recursos;
using HGICtrlGeneral.Usuarios;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_ProductosLote : BaseObject<TblLotes>
	{

		#region Constructores 

		public Ctrl_ProductosLote(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblLotes Insertar(TblLotes objeto)
		{
			TblLotes objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrLote == null)
                    objeto.StrLote = "0";

                if (objeto.StrTalla == null)
                    objeto.StrTalla = "0";

                if (objeto.StrColor == null)
                    objeto.StrColor = "0";

                if (objeto.DatProduccion == null)
                    objeto.DatProduccion = Cl_Fecha.GetFecha();

                if (objeto.DatVencimiento == null)
                    objeto.DatVencimiento = Cl_Fecha.GetFecha();

                if (objeto.StrUbicacion == null)
                    objeto.StrUbicacion = "0";

                if (objeto.StrUltUbicacion == null)
                    objeto.StrUltUbicacion = "0";

                if (objeto.StrUsuarioUbico == null)
                    objeto.StrUsuarioUbico = "0";

                if (objeto.StrDescripcion == null)
                    objeto.StrDescripcion = "";

                if (objeto.DatVencimiento == null)
                    objeto.DatVencimiento = Cl_Fecha.GetFecha();

                if (objeto.IntDias == null)
                    objeto.IntDias = 0;

                if (objeto.IntCotizacion == null)
                    objeto.IntCotizacion = 0;

                if (objeto.IntProceso == null)
                    objeto.IntProceso = 0;

                if (objeto.IntFactor == 0)
                    objeto.IntFactor = 1;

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
        /// Actualiza un registro existente en TblLotes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        /// 
        public TblLotes Actualizar(TblLotes objeto)
        {
            TblLotes objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrDescripcion == null)
                    objeto.StrDescripcion = "";

                if (objeto.StrEAN == null)
                    objeto.StrEAN = "";

                if (objeto.StrSKU == null)
                    objeto.StrSKU = "";

                if (objeto.DatProduccion == null)
                    objeto.DatProduccion = Cl_Fecha.GetFecha();


                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrProducto", objeto.StrProducto),
                    new SqlParameter("@StrLote", objeto.StrLote),
                    new SqlParameter("@StrTalla", objeto.StrTalla),
                    new SqlParameter("@StrColor", objeto.StrColor),
                    new SqlParameter("@DatProduccion", objeto.DatProduccion),
                    new SqlParameter("@IntDescuentoMax", objeto.IntDescuentoMax),
                    new SqlParameter("@DatVencimiento", objeto.DatVencimiento),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
                    new SqlParameter("@IntFactor", objeto.IntFactor),
                    new SqlParameter("@StrUbicacion", objeto.StrUbicacion),
                    new SqlParameter("@StrUltUbicacion", objeto.StrUltUbicacion),
                    new SqlParameter("@StrUsuarioUbico", objeto.StrUsuarioUbico),
                    new SqlParameter("@IntPeso", objeto.IntPeso),
                    new SqlParameter("@StrEAN", objeto.StrEAN),
                    new SqlParameter("@StrSKU", objeto.StrSKU),
                    new SqlParameter("@IntDias", objeto.IntDias),
                    new SqlParameter("@IntCotizacion", objeto.IntCotizacion),
                    new SqlParameter("@IntProceso", objeto.IntProceso),
                    new SqlParameter("@IntPrecio", objeto.IntPrecio),
                    new SqlParameter("@IntOrden", objeto.IntOrden),
                    new SqlParameter("@IntEstado", objeto.IntEstado)
                };

                string sql_script = string.Format("UPDATE TblLotes set ")
                + "StrProducto = @StrProducto, "
                + "StrLote = @StrLote, "
                + "StrTalla = @StrTalla, "
                + "StrColor = @StrColor, "
                + "DatProduccion = @DatProduccion, "
                + "IntDescuentoMax = @IntDescuentoMax, "
                + "DatVencimiento = @DatVencimiento, "
                + "StrDescripcion = @StrDescripcion, "
                + "IntFactor = @IntFactor, "
                + "StrUbicacion = @StrUbicacion, "
                + "StrUltUbicacion = @StrUltUbicacion, "
                + "StrUsuarioUbico = @StrUsuarioUbico, "
                + "IntPeso = @IntPeso, "
                + "StrEAN = @StrEAN, "
                + "StrSKU = @StrSKU, "
                + "IntDias = @IntDias, "
                + "IntCotizacion = @IntCotizacion, "
                + "IntProceso = @IntProceso, "
                + "IntPrecio = @IntPrecio, "
                + "IntOrden = @IntOrden, "
                + "IntEstado = @IntEstado "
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
        /// Elimina un registro en TblLotes
        /// </summary>
        /// <param name="IdSeguridad">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblLotes Eliminar(Guid IdSeguridad)
        {
            TblLotes objeto_retorno = null;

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

        /// <summary>
        /// Eliminar todos los lotes de un producto
        /// </summary>
        /// <param name="IdSeguridad"></param>
        /// <returns></returns>
        public void EliminarAllProducto(string codigo_producto)
        {
            string Strsql = "";
            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "DELETE FROM  TblLotes " + Environment.NewLine;
                Strsql += "WHERE StrProducto = '" + codigo_producto +"'" + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }
        #endregion

        #region Consultar
        public List<TblLotes> Consultar()
		{
			var datos = (from item in context.TblLotes
						 select item).ToList();

			return datos;
		}

		public List<TblLotes> Consultar(string codigo_producto)
		{
			var datos = (from item in context.TblLotes
						 where item.StrProducto.Equals(codigo_producto)
                         select item).ToList();

            return datos;

        }

        public List<TblLotes> ConsultarP(string codigo_producto)
        {
            var datos = (from item in context.TblLotes
                         where item.StrProducto.Equals(codigo_producto)
                         select new { item.StrLote }).Distinct().ToList();

            List<TblLotes> lotesDistintos = new List<TblLotes>();
            foreach (var dato in datos)
            {
                var lote = context.TblLotes.FirstOrDefault(x => x.StrLote == dato.StrLote && x.StrProducto == codigo_producto);
                if (lote != null)
                {
                    lotesDistintos.Add(lote);
                }
            }

            return lotesDistintos;
        }


        public List<TblLotes> Consultar(string codigo_producto, string codigo_lote)
        {
            var datos = (from item in context.TblLotes
                         where item.StrProducto.Equals(codigo_producto)
                         && (item.StrLote.Equals(codigo_lote) || codigo_lote.Equals("*"))
                         select item).ToList();

            return datos;
        }

        public List<TblLotes> ConsultarPxLxT(string codigo_producto, string codigo_lote, string codigo_talla)
        {
            var datos = (from item in context.TblLotes
                         where item.StrProducto.Equals(codigo_producto)
                         && (item.StrLote.Equals(codigo_lote) || codigo_lote.Equals("*"))
                         && (item.StrTalla.Equals(codigo_talla) || codigo_talla.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta existencia y valida producto asociado del lote
        /// </summary>
        /// <param name="codigo_producto"></param>
        /// <returns></returns>
        public string ConsultarExistencia(string codigo_producto, string codigo_lote)
        {

            var existe = context.TblLotes.Any(p => p.StrLote == codigo_lote);

            if (existe)
            {

                var asociado = (from item in context.TblLotes
                                where item.StrProducto.Equals(codigo_producto)
                                && item.StrLote.Equals(codigo_lote)
                                select item).Any();

                if (asociado)
                {
                    return ("asociado");
                }
                else
                {
                    return ("no asociado");
                }
            }
            else
            {
                return ("no existe");
            }
        }


        /// <summary>
        /// Consulta existencia y valida relacion talla
        /// </summary>
        /// <param name="codigo_producto"></param>
        /// <returns></returns>
        public string ConsultarExistenciaTalla(string codigo_producto, string codigo_lote, string codigo_talla)
        {

            var existeMaestro = context.TblTallas.Any(p => p.StrIdTalla == codigo_talla);

            if (existeMaestro)
            {
                var existe = context.TblLotes.Any(p => p.StrTalla == codigo_talla && p.StrProducto == codigo_producto);
                if (existe)
                {

                    var asociado = (from item in context.TblLotes
                                    where item.StrProducto.Equals(codigo_producto)
                                    && item.StrLote.Equals(codigo_lote)
                                    && item.StrTalla.Equals(codigo_talla)
                                    select item).Any();

                    if (asociado)
                    {
                        return ("asociado");
                    }
                    else
                    {
                        return ("no asociado");
                    }
                }
                else
                {
                    return ("no existe");
                }
            }
            else
            {
                return ("no existe");
            }


        }


        /// <summary>
        /// Consulta existencia y valida relacion color
        /// </summary>
        /// <param name="codigo_producto"></param>
        /// <returns></returns>
        public string ConsultarExistenciaColor(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {

            var existeMaestro = context.TblColores.Any(p => p.StrIdColor == codigo_color);

            if (existeMaestro)
            {
                var existe = context.TblLotes.Any(p => p.StrColor == codigo_color && p.StrProducto == codigo_producto);
                if (existe)
                {

                    var asociado = (from item in context.TblLotes
                                    where item.StrProducto.Equals(codigo_producto)
                                    && item.StrLote.Equals(codigo_lote)
                                    && item.StrTalla.Equals(codigo_talla)
                                    && item.StrColor.Equals(codigo_color)
                                    select item).Any();

                    if (asociado)
                    {
                        return ("asociado");
                    }
                    else
                    {
                        return ("no asociado");
                    }
                }
                else
                {
                    return ("no existe");
                }
            }
            else
            {
                return ("no existe");
            }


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
                    resultado = DataSourceLoader.Load(context.TblLotes, loadOptions);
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

        public TblLotes Consultar(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
		{
			var datos = (from item in context.TblLotes
						 where (item.StrProducto.Equals(codigo_producto))
						 && (item.StrLote.Equals(codigo_lote) || codigo_lote.Equals("*"))
						 && (item.StrTalla.Equals(codigo_talla) || codigo_talla.Equals("*"))
						 && (item.StrColor.Equals(codigo_color) || codigo_color.Equals("*"))
						 select item).OrderByDescending(x => x.IntPrecio);

			return datos.FirstOrDefault();
		}


        public TblLotes Consultar(string codigo_producto, string codigo_lote, string ean_lote)
        {
            var datos = (from item in context.TblLotes
                         where (item.StrProducto.Equals(codigo_producto))
                         && (item.StrLote.Equals(codigo_lote)
                         || item.StrEAN.Equals(ean_lote))
                         select item);

            return datos.FirstOrDefault();
        }


        public decimal PrecioLoteProducto(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
		{
			try
			{
				decimal precio = 0;
                codigo_lote = string.IsNullOrEmpty(codigo_lote) ? "0" : codigo_lote;
                codigo_talla = string.IsNullOrEmpty(codigo_talla) ? "0" : codigo_talla;
                codigo_color = string.IsNullOrEmpty(codigo_color) ? "0" : codigo_color;

                TblLotes lote = Consultar(codigo_producto, codigo_lote, codigo_talla, codigo_color);

				if (lote != null)
				{
					if (lote.IntPrecio > 0)
                    {
						precio = lote.IntPrecio;
                    }
                    else
                    {
                        Ctrl_Productos ctrl_producto = new Ctrl_Productos(autenticacion);
                        TblProductos producto = ctrl_producto.Consultar(codigo_producto);

                        if (producto != null)
                            precio = ctrl_producto.PrecioPorLista(producto);
                    }
				}
				else
				{
					Ctrl_Productos ctrl_producto = new Ctrl_Productos(autenticacion);
					TblProductos producto = ctrl_producto.Consultar(codigo_producto);

					if (producto != null)
						precio = ctrl_producto.PrecioPorLista(producto);
				}

				return precio;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblLotes Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblLotes
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion


        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// obtiene la lista de los lotes por producto.
        /// </summary>
        /// <param name="codigo_producto">"codigo_producto</param>
        /// <param name="ean">ean</param>
        /// <param name="sku">sku</param>
        /// <returns>Lista de los lotes por producto.</returns>
        public List<Lote> ObtenerPorProducto(string codigo_producto, string ean, string sku)
        {
            try
            {
                DateTime fechaActual = Cl_Fecha.GetFecha();

                List<Lote> _lotes = (from _lote in context.TblLotes
                                     join colores in context.TblColores on _lote.StrColor equals colores.StrIdColor
                                     join tallas in context.TblTallas on _lote.StrTalla equals tallas.StrIdTalla
                                     where (_lote.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                     && (_lote.StrEAN.Equals(ean) || ean.Equals("*"))
                                     && (_lote.StrSKU.Equals(sku) || sku.Equals("*"))
                                     select new Lote
                                     {
                                         CodigoProducto = _lote.StrProducto,
                                         ColorCodigo = _lote.StrColor,
                                         ColorDescripcion = colores.StrDescripcion,
                                         EAN = _lote.StrEAN,
                                         SKU = _lote.StrSKU,
                                         TallaCodigo = _lote.StrTalla,
                                         TallaDescripcion = tallas.StrDescripcion,
                                         Descripcion = _lote.StrDescripcion,
                                         Factor = _lote.IntFactor,
                                         FechaProducccion = _lote.DatProduccion ?? fechaActual,
                                         FechaVencimiento = _lote.DatVencimiento ?? fechaActual,
                                         NumeroLote = _lote.StrLote,
                                         Ubicacion = _lote.StrUbicacion
                                     }).ToList();

                return _lotes;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// </summary>
        /// <param name="lista_Datos"></param>
        /// <returns></returns>
        public List<Lote> Agregar(List<Lote> lista_Datos)
        {
            try
            {
                foreach (Lote item in lista_Datos)
                {
                    try
                    {
                        //Valida los datos del registro
                        Lote item_nuevo = Validar(item, Crud.Insertar);

                        //Convierte el objeto a objeto de base de datos
                        Lote new_lote = new Lote();
                        TblLotes datos = new_lote.Convertir(item_nuevo);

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
        /// Valida el objeto 
        /// </summary>
        /// <param name="datos">datos</param>
        /// <param name="operacion_crud">operacion_crud</param>
        /// <returns>Objeto Validado</returns>
        public Lote Validar(Lote datos, Crud operacion_crud)
        {
            try
            {
                if (datos != null)
                {
                    TblLotes datos_lote = ConsultarLote(datos.CodigoProducto, datos.NumeroLote, datos.TallaCodigo, datos.ColorCodigo);

                    if (operacion_crud.GetHashCode() == Crud.Insertar.GetHashCode())
                    {
                        if (datos_lote != null)
                            throw new ApplicationException(string.Format("Ya se encuentra registrado el lote {0}, Talla {1}, Color {2} para el producto {3}", datos.NumeroLote, datos.TallaCodigo, datos.ColorCodigo, datos.CodigoProducto));
                    }

                    if (operacion_crud.GetHashCode() == Crud.Actualizar.GetHashCode())
                    {
                        if (datos_lote == null)
                            throw new ApplicationException(string.Format("No se encuentra registrado el lote {0}, Talla {1}, Color {2} para el producto {3}", datos.NumeroLote, datos.TallaCodigo, datos.ColorCodigo, datos.CodigoProducto));
                    }

                    //Producto
                    Ctrl_Productos producto_bd = new Ctrl_Productos(autenticacion);                   
                    TblProductos tbl_linea = producto_bd.Consultar(datos.CodigoProducto);
                    if (tbl_linea == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el CodigoProducto", datos.CodigoProducto));
                    
                    //Obtiene los datos de la empresa para validar la ubicación
                    Ctrl_Empresas empresa_bd = new Ctrl_Empresas(autenticacion);                   
                    Ctrl_Ubicaciones ubicacion_bd = new Ctrl_Ubicaciones(autenticacion);              
                    TblEmpresas tbl_empresas = empresa_bd.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    //Valida ubicación del lote
                    if (tbl_empresas.IntUbicacionLote == 1)
                    {
                        TblUbicaciones tbl_ubicacion = ubicacion_bd.ConsultarCodigo(datos.Ubicacion).FirstOrDefault();
                        if (tbl_ubicacion == null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Ubicacion", datos.Ubicacion));
                    }
                    else
                    {
                        datos.Ubicacion = "0";
                    }

                    //Valida ultima ubicación del lote
                    if (tbl_empresas.IntUltUbicacionLote == 1)
                    {
                        TblUbicaciones tbl_ubicacion = ubicacion_bd.ConsultarCodigo(datos.UltimaUbicacion).FirstOrDefault();
                        if (tbl_ubicacion == null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la UltimaUbicacion", datos.UltimaUbicacion));
                    }
                    else
                    {
                        datos.UltimaUbicacion = "0";
                    }

                    //Valida usuario ubicación del lote.
                    if (tbl_empresas.IntUsuarioLote == 1)
                    {
                        Ctrl_Usuarios usuario_bd = new Ctrl_Usuarios(autenticacion);                       
                        TblUsuarios tbl_usuario = usuario_bd.ObtenerUsuario(datos.UsuarioUbico);
                        if (tbl_usuario == null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la UsuarioUbico", datos.UsuarioUbico));
                    }
                    else
                    {
                        datos.UsuarioUbico = "0";
                    }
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
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los lotes por codigo producto, lote, talla y color
        /// </summary>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="codigo_lote">codigo_lote</param>
        /// <param name="codigo_talla">codigo_talla</param>
        /// <param name="codigo_color">codigo_color</param>
        /// <returns>Lotes por codigo producto, lote, talla y color</returns>
        public TblLotes ConsultarLote(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                var datos = from item in context.TblLotes
                            where item.StrProducto.Equals(codigo_producto)
                            && item.StrLote.Equals(codigo_lote)
                             && item.StrTalla.Equals(codigo_talla)
                              && item.StrColor.Equals(codigo_color)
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
