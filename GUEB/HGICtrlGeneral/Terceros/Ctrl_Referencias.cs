using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.CRM;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_Referencias : BaseObject<TblReferencias>
    {

        #region Constructores 

        public Ctrl_Referencias(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblReferencias Insertar(TblReferencias objeto)
        {
            TblReferencias objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.DatFechaControl == null)
                    objeto.DatFechaControl = DateTime.Now;

                if (objeto.DatFecha == null)
                    objeto.DatFecha = DateTime.Now;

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
        /// Actualiza un registro existente en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblReferencias Actualizar(TblReferencias objeto)
        {
            TblReferencias objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.DatFecha == null)
                    objeto.DatFecha = DateTime.Now;

                objeto_retorno = Consultar(objeto.StrIdReferencia);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdReferencia = objeto.StrIdReferencia;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrMarca = objeto.StrMarca;
                objeto_retorno.StrModelo = objeto.StrModelo;
                objeto_retorno.StrSerie = objeto.StrSerie;
                objeto_retorno.StrSerie = objeto.StrSerie;
                objeto_retorno.StrMotor = objeto.StrMotor;
                objeto_retorno.StrChasis = objeto.StrChasis;
                objeto_retorno.StrCapacidad = objeto.StrCapacidad;
                objeto_retorno.StrMastil = objeto.StrMastil;
                objeto_retorno.DatFecha = objeto.DatFecha;
                objeto_retorno.StrProveedor = objeto.StrProveedor;
                objeto_retorno.IntValidacion = objeto.IntValidacion;
                objeto_retorno.StrTipoCombustible = objeto.StrTipoCombustible;
                objeto_retorno.IntControl = objeto.IntControl;
                objeto_retorno.IntControlActual = objeto.IntControlActual;
                objeto_retorno.IntControlMes = objeto.IntControlMes;
                objeto_retorno.DatFechaControl = objeto.DatFechaControl;
                objeto_retorno.StrLinea = objeto.StrLinea;
                objeto_retorno.StrAnoFab = objeto.StrAnoFab;
                objeto_retorno.DatFecha1 = objeto.DatFecha1;
                objeto_retorno.DatFecha2 = objeto.DatFecha2;
                objeto_retorno.DatFecha3 = objeto.DatFecha3;
                objeto_retorno.DatFecha4 = objeto.DatFecha4;
                objeto_retorno.IntMarcado = objeto.IntMarcado;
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
		/// Elimina un registro en TblActividades
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblReferencias Eliminar(TblReferencias objeto)
        {
            TblReferencias objeto_retorno = null;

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
        /// <returns>objetos</returns>       
        public List<TblReferencias> Consultar()
        {
            var datos = (from item in context.TblReferencias
                         select item).ToList();

            return datos;
        }

        public List<ResultadoReferencia> ConsultarSinTercero()
        {
            var datos = (from item in context.TblReferencias
                         select new ResultadoReferencia
                         {
                             StrIdReferencia = item.StrIdReferencia,
                             StrDescripcion = item.StrDescripcion,
                         }).ToList();

            return datos;
        }

        public List<ResultadoReferencia> ConsultarXTercero(string tercero)
        {
            var datos = (from referencia in context.TblReferencias
                         join aplicativo in context.TblAplicativos
                         on referencia.StrIdReferencia equals aplicativo.StrReferencia
                         where aplicativo.StrTercero.Equals(tercero)
                         group referencia by new { referencia.StrIdReferencia, referencia.StrDescripcion } into g
                         select new ResultadoReferencia
                         {
                             StrIdReferencia = g.Key.StrIdReferencia,
                             StrDescripcion = g.Key.StrDescripcion
                         }).ToList();

            return datos;
        }

        public class ResultadoReferencia
        {
            public string StrIdReferencia { get; set; }
            public string StrDescripcion { get; set; }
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
                    resultado = DataSourceLoader.Load(context.TblReferencias, loadOptions);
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

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblReferencias Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblReferencias
                         where (item.StrIdReferencia.Equals(codigo) || codigo.Equals("*"))
                         select item).FirstOrDefault();

            return datos;
        }

        public bool TerceroReferenciaValida(string StrTercero, string StrReferencia)
        {
            TblReferencias Referencias = Consultar(StrReferencia);
            DateTime PdatFecha = DateTime.Today;
            string resultado = "";
            if (Referencias.IntValidacion == 1)
            {
                resultado = (from referencias in context.TblReferenciasTercero
                             where referencias.StrTercero == StrTercero
                             && referencias.StrReferencia == StrReferencia
                             && referencias.DatFechaI <= PdatFecha
                             && referencias.DatFechaF >= PdatFecha
                             select referencias.StrReferencia).FirstOrDefault();

            }

            if (Referencias.IntValidacion == 2)
            {
                resultado = (from aplicativos in context.TblAplicativos
                             where aplicativos.StrTercero == StrTercero
                             && aplicativos.StrReferencia == StrReferencia
                             select aplicativos.IntAplicativo).FirstOrDefault();

            }

            if (!string.IsNullOrEmpty(resultado) || Referencias.IntValidacion == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las referencias por codigo, linea y/o marca
        /// </summary>
        /// <param name="codigo_referencia">codigo_referencia</param>
        /// <param name="codigo_marca">codigo_marca</param>
        /// <param name="codigo_linea">codigo_linea</param>
        /// <returns>Referencias por codigo, linea y/o marca</returns>
        public List<TblReferencias> ConsultarLista(string codigo_referencia, string codigo_marca, string codigo_linea)
        {
            try
            {
                var datos = (from item in context.TblReferencias
                             where (item.StrIdReferencia.Equals(codigo_referencia) || codigo_referencia.Equals("*"))
                             && (item.StrMarca.Equals(codigo_marca) || codigo_marca.Equals("*"))
                             && (item.StrLinea.Equals(codigo_linea) || codigo_linea.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Referencia detallada
        /// </summary>
        /// <param name="codigo_referencia">codigo_referencia</param>
        /// <param name="codigo_marca">codigo_marca</param>
        /// <param name="codigo_linea">codigo_linea</param>
        /// <returns>Referencia detallada</returns>
        public List<ReferenciaDetallada> ConsultaDetallada(string codigo_referencia, string codigo_marca, string codigo_linea)
        {
            try
            {
                Ctrl_Terceros _proveedor = new Ctrl_Terceros(autenticacion);
                LineasReferencia _lineas_referencia = new LineasReferencia();
                MarcaReferencia _marca_referencia = new MarcaReferencia();

                List<ReferenciaDetallada> _reporte = (from _referencias in context.TblReferencias
                                                      where (_referencias.StrIdReferencia.Equals(codigo_referencia) || codigo_referencia.Equals("*"))
                                                      && (_referencias.StrMarca.Equals(codigo_marca) || codigo_marca.Equals("*"))
                                                      && (_referencias.StrLinea.Equals(codigo_linea) || codigo_linea.Equals("*"))
                                                      select _referencias).AsEnumerable().Select(_referencias => new ReferenciaDetallada
                                                      {
                                                          Capacidad = _referencias.StrCapacidad,
                                                          Chasis = _referencias.StrChasis,
                                                          CodigoReferencia = _referencias.StrIdReferencia,
                                                          Control = (_referencias.IntControl.HasValue) ? _referencias.IntControl.Value : 0,
                                                          ControlActual = (_referencias.IntControlActual.HasValue) ? _referencias.IntControl.Value : 0,
                                                          Descripcion = _referencias.StrDescripcion,
                                                          Fecha = _referencias.DatFecha,
                                                          Fecha1 = _referencias.DatFecha1,
                                                          Fecha2 = _referencias.DatFecha2,
                                                          Fecha3 = _referencias.DatFecha3,
                                                          Fecha4 = _referencias.DatFecha4,
                                                          Mastil = _referencias.StrMastil,
                                                          Modelo = _referencias.StrModelo,
                                                          Motor = _referencias.StrMotor,
                                                          Serie = _referencias.StrSerie,
                                                          TipoCombustible = _referencias.StrTipoCombustible,
                                                          Tercero = _proveedor.ObtenerTercero(_referencias.StrProveedor),
                                                          LineaReferencia = _lineas_referencia.Convertir(context.TblReferenciaLinea.Where(x => x.StrIdReferenciaLinea.Equals(_referencias.StrLinea)).FirstOrDefault()),
                                                          MarcaReferencia = _marca_referencia.Convertir(context.TblReferenciaMarca.Where(x => x.StrIdReferenciaMarca.Equals(_referencias.StrMarca)).FirstOrDefault()),
                                                      }).ToList();
                return _reporte;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Referencia detallada
        /// </summary>
        /// <param name="codigo_referencia"></param>
        /// <returns></returns>
        public Referencia ObtenerReferencia(string codigo_referencia)
        {
            Referencia reference = new Referencia();
            try
            {
                return reference.Convertir(ConsultarLista(codigo_referencia, "*", "*").FirstOrDefault());
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}



