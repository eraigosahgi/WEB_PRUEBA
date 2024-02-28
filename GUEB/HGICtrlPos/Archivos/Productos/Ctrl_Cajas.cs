using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlPos
{
	public class Ctrl_Cajas : BaseObject<TblCajas>
	{

		#region Constructores 

		public Ctrl_Cajas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblCajas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblCajas Insertar(TblCajas objeto)
		{
			TblCajas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                objeto.Intturno = 0;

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
        /// Actualiza un registro existente en TblCajas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblCajas Actualizar(TblCajas objeto)
		{
			TblCajas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno.IntEstado == false) {
                    objeto.IntEstado = false;
                } else {
                    objeto.IntEstado = true;
                }

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntActiva = objeto.IntActiva;
                objeto_retorno.IntTopeRetiro = objeto.IntTopeRetiro;
                objeto_retorno.IntValorTope = objeto.IntValorTope;
                objeto_retorno.IntPermiteCierreSaldo = objeto.IntPermiteCierreSaldo;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.StrPlacaCaja = objeto.StrPlacaCaja;
                objeto_retorno.StrUbicacionCaja = objeto.StrUbicacionCaja;
                objeto_retorno.StrTipoCaja = objeto.StrTipoCaja;

                objeto_retorno = this.Edit(objeto_retorno);

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}


        /// <summary>
        /// Actualiza registro existente en TblCajas al abrir caja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstado(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.IntEstado == true)
                    throw new ApplicationException("Caja ya se encuentra abierta");

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.DatFechaA = DateTime.Now;
                objeto_retorno.StrIdUsuarioA = objeto.StrIdUsuarioA;
                objeto_retorno.DatFechaC = objeto.DatFechaC;
                objeto_retorno.StrIdUsuarioC = objeto.StrIdUsuarioC;
                objeto_retorno.IntBase = objeto.IntBase;
                objeto_retorno.IntVentas = objeto.IntVentas;
                objeto_retorno.IntRecaudos = objeto.IntRecaudos;
                objeto_retorno.IntRetiros = objeto.IntRetiros;
                objeto_retorno.IntSaldo = objeto.IntSaldo;
                objeto_retorno.Intturno = objeto.Intturno;


                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualiza registro existente en TblCajas al cerrar caja
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstadoC(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.IntEstado == false)
                    throw new ApplicationException("Caja ya se encuentra cerrada");

                objeto_retorno.StrIdCaja = objeto.StrIdCaja;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.DatFechaC = DateTime.Now;
                objeto_retorno.StrIdUsuarioC = objeto.StrIdUsuarioC;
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
        /// Actualiza registro existente en TblCajas al hacer un retiro parcial
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstadoR(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaja);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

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
        /// Actualiza registro existente en TblCajas al hacer una venta
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCajas ActualizarEstadoV(TblCajas objeto)
        {
            TblCajas objeto_retorno = null;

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
		/// Elimina un registro en TblCajas
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblCajas Eliminar(TblCajas objeto)
		{
			TblCajas objeto_retorno = null;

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
		public List<TblCajas> Consultar()
		{
			var datos = (from item in context.TblCajas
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
                    resultado = DataSourceLoader.Load(context.TblCajas, loadOptions);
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
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>datos</returns>
        public TblCajas Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCajas
                         where item.StrIdCaja == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de cajas por usuario.
        /// </summary>
        /// <param name="Usuario">ID del usuario</param>
        /// <returns>Lista de cajas asignadas al usuario</returns>
        public List<TblCajas> ObtenerAsignado(string Usuario)
        {
            if (Usuario == null)
                throw new ApplicationException("Usuario no encontrado");

            var datos = (from item in context.TblCajas
                         join asignado in context.TblUsuariosCaja on item.StrIdCaja equals asignado.StrIdCaja
                         where asignado.strIdUsuario == Usuario
                         select item).ToList();

            return datos;
        }
        #endregion
    }
}

