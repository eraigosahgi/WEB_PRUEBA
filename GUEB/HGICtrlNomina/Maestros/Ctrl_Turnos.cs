using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Maestros
{
    public class Ctrl_Turnos : BaseObject<TblTurnos>
    {

        #region Constructores 

        public Ctrl_Turnos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTurnos> Consultar()
        {
            var datos = (from item in context.TblTurnos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTurnos Consultar(int codigo)
        {

            var datos = (from item in context.TblTurnos
                         where item.IntIdTurno == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
		/// Consulta Generica por devexpress de filtros y paginacion
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblTurnos, loadOptions);
                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTurnos Insertar(TblTurnos objeto)
        {
            TblTurnos objeto_retorno = null;


            objeto.IntBaseFactura = 0;
            objeto.IntTiempoTurno = 0;
            objeto.IntTiempo = 0;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTurno);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblTurnos Actualizar(TblTurnos objeto)
        {
            TblTurnos objeto_retorno = null;
            objeto.IntBaseFactura = 0;
            objeto.IntTiempoTurno = 0;
            objeto.IntTiempo = 0;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdTurno);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntHoraI = objeto.IntHoraI;
                objeto_retorno.IntHoraF = objeto.IntHoraF;
                objeto_retorno.IntHorasBase = objeto.IntHorasBase;
                objeto_retorno.IntTrabajaFestivos = objeto.IntTrabajaFestivos;
                objeto_retorno.IntCompensaFestivos = objeto.IntCompensaFestivos;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTurno);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTurnos Eliminar(TblTurnos objeto)
        {
            TblTurnos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTurno);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Servicios Web 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Crea el cambio de turno
        /// </summary>
        /// <param name="cambios_turno">cambios_turno</param>
        /// <returns>Cambio de turno</returns>
        public List<CambioTurno> Agregar(List<CambioTurno> cambios_turno)
        {
            try
            {
                foreach (var item in cambios_turno)
                {
                    try
                    {
                        // agrega el tercero
                        TblCambioTurno tmp_cambio = Agregar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return cambios_turno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Agrega el objeto "cambio de turno" a la tabla
        /// </summary>
        /// <param name="cambio_turno">cambio_turno</param>
        /// <returns>TblCambioTurno</returns>
        public TblCambioTurno Agregar(CambioTurno cambio_turno)
        {
            try
            {
                // valida que el objeto no contenga error
                CambioTurno cambio_turnos = new CambioTurno();

                if (cambio_turno.Error != null)
                    return cambio_turnos.Convertir(cambio_turno);

                // valida los datos del tercero
                cambio_turno = Validar(cambio_turno, Crud.Insertar);

                // convertir el objeto a base de datos
                TblCambioTurno tbl_cambio_turno = cambio_turnos.Convertir(cambio_turno);

                // inserta el tercero en la base de datos
                var flag_datos = tbl_cambio_turno;
                context.TblCambioTurno.Add(tbl_cambio_turno);
                context.SaveChanges();

                return tbl_cambio_turno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
  
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de turnos por código 
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de turnos por código</returns>
        public List<TblTurnos> ConsultarLista(int codigo)
        {

            var datos = (from item in context.TblTurnos
                         where item.IntIdTurno == codigo
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de turnos por fecha y caja 
        /// </summary>
        /// <param name="fecha">fecha</param>
        /// <param name="codigo_turno">codigo_turno</param>
        /// <param name="codigo_caja">codigo_caja</param>
        /// <returns>lista de turnos </returns>
        public List<CambioTurno> Obtener(DateTime fecha, string codigo_turno, string codigo_caja)
        {
            fecha = fecha.Date;
            DateTime fecha_siguiente = fecha.AddDays(1);

            int cod_turno = 0;
            int.TryParse(codigo_turno, out cod_turno);

            List<CambioTurno> lista_turnos = (from item in context.TblCambioTurno
                                              where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                              && item.DatFecha >= fecha && item.DatFecha < fecha_siguiente
                                              && (item.IntTurno == cod_turno || codigo_turno.Equals("*"))
                                              && (item.StrCaja.Equals(codigo_caja) || codigo_caja.Equals("*"))
                                              select new CambioTurno
                                              {
                                                  CodigoEmpresa = item.IntEmpresa,
                                                  Fecha = item.DatFecha,
                                                  CodigoTurno = item.IdTurno,
                                                  Caja = item.StrCaja,
                                                  Dispensador = item.StrDispensador,
                                                  CodigoProducto = item.StrProducto,
                                                  CodigoVendedor = item.StrVendedor,
                                                  Inicial = item.IntInicial,
                                                  Final = item.IntFinal,
                                                  Calibracion = item.IntCalibracion,
                                                  Cantidad = item.IntCantidad,
                                                  ValorUnitario = item.IntVrUnitario,
                                                  ValorTotal = item.IntVrTotal,
                                                  IdTurno = item.IdTurno,
                                                  Cargar = item.IntCargar,
                                                  Cerrado = item.IntCerrado,
                                                  IdSeguridad = item.IdSeguridad,
                                              }).ToList();

            return lista_turnos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el cambio de turno
        /// </summary>
        /// <param name="fecha">fecha</param>
        /// <param name="codigo_turno">codigo_turno</param>
        /// <param name="codigo_caja">codigo_caja</param>
        /// <param name="dispensador">dispensador</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <returns>Cambio de turno</returns>
        public TblCambioTurno ObtenerTurno(DateTime fecha, int codigo_turno, string codigo_caja, string dispensador, string codigo_producto)
        {

            DateTime fechaInicio = fecha.Date;
            DateTime fechaFin = fechaInicio.AddDays(1);

            TblCambioTurno cambio_turno = (from item in context.TblCambioTurno
                                           where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                           && item.DatFecha >= fechaInicio
                                           && item.DatFecha < fechaFin
                                           && item.IntTurno == codigo_turno
                                           && item.StrCaja.Equals(codigo_caja)
                                           && item.StrDispensador.Equals(dispensador)
                                           && item.StrProducto.Equals(codigo_producto)
                                           select item).FirstOrDefault();

            return cambio_turno;
        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos del cambio de turno
        /// </summary>
        /// <param name="datos">datos</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Validación cambio turno</returns>
        public CambioTurno Validar(CambioTurno datos, Crud operacion)
        {
            try
            {
                TblCambioTurno cambio_existente = ObtenerTurno(datos.Fecha, datos.CodigoTurno, datos.Caja, datos.Dispensador, datos.CodigoProducto);

                if (operacion.GetHashCode() == Crud.Insertar.GetHashCode())
                {
                    if (cambio_existente != null)
                        throw new ApplicationException("El turno ya se encuentra registrado.");

                    datos.IdSeguridad = Guid.NewGuid();
                    datos.CodigoEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                    datos.Cargar = 1;
                }

                if (operacion.GetHashCode() == Crud.Actualizar.GetHashCode())
                {
                    if (cambio_existente == null)
                        throw new ApplicationException("El turno no se encuentra registrado.");

                    if (cambio_existente.IntCerrado == 1)
                        throw new ApplicationException("Ya se realizó la liquidación de este turno.");
                }

                TblTurnos datos_turno = Consultar(datos.CodigoTurno);

                if (datos_turno == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Turno", datos.CodigoTurno));

                TblCajas datos_caja = (from item in context.TblCajas
                                       where item.StrIdCaja.Equals(datos.Caja) || datos.Caja.Equals("*")
                                       select item).FirstOrDefault();

                if (datos_caja == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Caja", datos.Caja));
                else
                {
                    if (!datos_caja.IntEstado.Value)
                        throw new ApplicationException(string.Format("La caja {0}, se encuentra cerrada", datos.Caja));

                    if (!datos_caja.IntActiva.Value)
                        throw new ApplicationException(string.Format("La caja {0}, se encuentra inactiva", datos.Caja));

                    datos.IdTurno = datos_caja.Intturno.Value;
                    datos.Cerrado = (datos_caja.IntEstado.Value == true) ? (short)0 : (short)1;
                }

                TblProductos datos_producto = (from producto in context.TblProductos
                                               where producto.StrIdProducto.Equals(datos.CodigoProducto)
                                               select producto).FirstOrDefault();

                if (datos_producto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Producto", datos.CodigoProducto));

                if (datos.Cantidad == 0)
                    datos.Cantidad = datos.Final - datos.Inicial - datos.Calibracion;

                if (datos.ValorUnitario > 0 && datos.Cantidad > 0)
                    datos.ValorTotal = datos.Cantidad * datos.ValorUnitario;

                if (!string.IsNullOrWhiteSpace(datos.CodigoVendedor))
                {
                    Ctrl_Vendedores clase_vendedor = new Ctrl_Vendedores(autenticacion);

                    TblVendedores datos_vendedor = clase_vendedor.ConsultarCodigo(datos.CodigoVendedor).FirstOrDefault();

                    if (datos_vendedor == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Vendedor", datos.CodigoVendedor));
                }

                datos.Fecha = datos.Fecha.Date;

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #endregion

    }
}
