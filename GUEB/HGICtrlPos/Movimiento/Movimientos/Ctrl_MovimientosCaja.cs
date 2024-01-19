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


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
	public class Ctrl_MovimientosCaja : BaseObject<TblMovimientosCaja>
	{

		#region Constructores 

		public Ctrl_MovimientosCaja(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblMovimientosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblMovimientosCaja Insertar(TblMovimientosCaja objeto)
		{
			TblMovimientosCaja objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                objeto.IntIdRegistroCaja = ObtenerUltimo() + 1;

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
        /// Actualiza un registro existente en TblMovimientosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblMovimientosCaja Actualizar(TblMovimientosCaja objeto)
		{
			TblMovimientosCaja objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);
				
				if (objeto_retorno == null)
                {
                    if (objeto.IntEstado == false)
                    {
                        throw new ApplicationException("La caja ya se encuentra cerrada.");
                    }
                    else
                    {
                        throw new ApplicationException("Registro No encontrado.");
                    }
                }



                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.DatFechaC = objeto.DatFechaC;
                objeto_retorno.StrIdUsuarioC = objeto.StrIdUsuarioC;
                objeto_retorno.IntBase = objeto.IntBase;
                objeto_retorno.IntVentas = objeto.IntVentas;
                objeto_retorno.IntRecaudos = objeto.IntRecaudos;
                objeto_retorno.IntRetiros = objeto.IntRetiros;
                objeto_retorno.IntSaldo = objeto.IntSaldo;
                objeto_retorno.IntEstado = objeto.IntEstado;
				
				objeto_retorno = this.Edit(objeto_retorno);

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}


        /// <summary>
        /// Actualiza retiro parcial en TblMovimientosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblMovimientosCaja ActualizarRetiro(TblMovimientosCaja objeto)
        {
            TblMovimientosCaja objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                {
                    if (objeto.IntEstado == null)
                    {
                        throw new ApplicationException("No puede hacer retiros porque la caja ya se encuentra cerrada.");
                    }
                    else
                    {
                        throw new ApplicationException("Registro No encontrado.");
                    }
                }

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.IntBase = objeto.IntBase;
                objeto_retorno.IntVentas = objeto.IntVentas;
                objeto_retorno.IntRecaudos = objeto.IntRecaudos;
                objeto_retorno.IntRetiros = objeto.IntRetiros;
                objeto_retorno.IntSaldo = objeto.IntSaldo;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualiza venta en TblMovimientosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblMovimientosCaja ActualizarVenta(TblMovimientosCaja objeto)
        {
            TblMovimientosCaja objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //objeto_retorno = Consultar(objeto.StrIdCaja);

                //if (objeto_retorno == null)
                //    throw new ApplicationException("Registro No encontrado.");

                //objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                //objeto_retorno.IntVentas = objeto.IntVentas;
                //objeto_retorno.IntSaldo = objeto_retorno.IntSaldo + objeto.IntVentas;

                objeto_retorno = this.Edit(objeto);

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
        /// Elimina un registro en TblMovimientosCaja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblMovimientosCaja Eliminar(TblMovimientosCaja objeto)
		{
			TblMovimientosCaja objeto_retorno = null;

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
        /// <returns>datos</returns>
		public List<TblMovimientosCaja> Consultar()
		{
			var datos = (from item in context.TblMovimientosCaja
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblMovimientosCaja> ConsultarFiltrado(string caja, string usuario, DateTime fechaInicio, DateTime fechaFin)
        {
            fechaInicio = fechaInicio.Date;
            fechaFin = new DateTime(fechaFin.Year, fechaFin.Month, fechaFin.Day, 23, 59, 59, 999);

            var datos = (from item in context.TblMovimientosCaja
                         where item.StrIdCaja == caja
                         && (item.DatFechaA >= fechaInicio && item.DatFechaA <= fechaFin)
                         && (item.StrIdUsuarioA == usuario || item.StrIdUsuarioC == usuario)                        
                         select item).ToList();

            return datos;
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
                    resultado = DataSourceLoader.Load(context.TblMovimientosCaja, loadOptions);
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
		
		/// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblMovimientosCaja Consultar(int codigo)
        {
            var datos = (from item in context.TblMovimientosCaja
                         where item.IntIdRegistroCaja == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        public TblMovimientosCaja Consultar(string idcaja)
        {
            var datos = (from item in context.TblMovimientosCaja
                         where item.StrIdCaja == idcaja && item.IntEstado == true
                         select item).FirstOrDefault();

            return datos;
        }

        public int ObtenerUltimo()
        {
            try
            {

                var ultimo_registro_caja = (from item in context.TblMovimientosCaja
                                            select item).OrderByDescending(X => X.IntIdRegistroCaja).FirstOrDefault();

                if (ultimo_registro_caja == null)
                {
                    return 0;
                }
                else
                {
                    return ultimo_registro_caja.IntIdRegistroCaja;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion
    }
}

