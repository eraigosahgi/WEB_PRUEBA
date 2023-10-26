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
	public class Ctrl_LocalesApertura : BaseObject<TblLocalesApertura>
	{

		#region Constructores 

		public Ctrl_LocalesApertura(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblLocalesApertura
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblLocalesApertura Insertar(TblLocalesApertura objeto)
		{
			TblLocalesApertura objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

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
        /// Actualiza un registro existente en TblLocalesApertura
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblLocalesApertura Actualizar(TblLocalesApertura objeto)
		{
			TblLocalesApertura objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.Local = objeto.Local;
                objeto_retorno.Fecha = objeto.Fecha;
                objeto_retorno.NoAbrio = objeto.NoAbrio;
                objeto_retorno.NoCApertura = objeto.NoCApertura;
                objeto_retorno.NoCCierre = objeto.NoCCierre;
                objeto_retorno.HoraAp = objeto.HoraAp;
                objeto_retorno.Funcionario = objeto.Funcionario;
                objeto_retorno.Observaciones = objeto.Observaciones;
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
		/// Elimina un registro en TblLocalesApertura
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblLocalesApertura Eliminar(TblLocalesApertura objeto)
		{
			TblLocalesApertura objeto_retorno = null;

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
		public List<TblLocalesApertura> Consultar()
		{
			var datos = (from item in context.TblLocalesApertura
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
                    resultado = DataSourceLoader.Load(context.TblLocalesApertura, loadOptions);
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
        public TblLocalesApertura Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblLocalesApertura
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Consulta si la fecha existe
        /// </summary>
        /// <param name="Fecha"></param>
        /// <returns></returns>
        public bool Consultar(DateTime Fecha)
        {
            if (Fecha == null)
                throw new ApplicationException("No se encontrÃ³ Fecha.");

            var datos = (from item in context.TblLocalesApertura
                         where item.Fecha == Fecha
                         select item).FirstOrDefault();
            if(datos == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        /// <summary>
        /// Consulta horarios por local
        /// </summary>
        /// <param name="local"></param>
        /// <returns>datos</returns>
        public List<TblLocalesApertura> ConsultaLocalHorarios(string local)
        {
            var datos = (from item in context.TblLocalesApertura
                         where item.Local.Equals(local)
                         select item).ToList();

            return datos;
        }

        #endregion

    }
}

