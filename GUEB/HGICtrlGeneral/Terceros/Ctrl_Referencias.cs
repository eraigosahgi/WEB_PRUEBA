using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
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

                if(objeto.DatFechaControl == null)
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
        /// Obtiene lista de referencias.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="nit_empresa">Número de identificación de la empresa</param>
        /// <returns>Lista de referencias</returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions, string nit_empresa)
        {
            LoadResult resultado = new LoadResult();
            context.Configuration.LazyLoadingEnabled = false;

            try
            {
                resultado = DataSourceLoader.Load(context.TblReferencias, loadOptions);

                // Si el NIT de la Empresa es 811021438, carga referencias desde la tabla TblReferenciasTercero
                if (nit_empresa == "811021438")
                {
                    resultado = DataSourceLoader.Load(context.TblReferenciasTercero, loadOptions);
                }

                return resultado;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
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
                         where item.StrIdReferencia.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }
    }
    #endregion
}


