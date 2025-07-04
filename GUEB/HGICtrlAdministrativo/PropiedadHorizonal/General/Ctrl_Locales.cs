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
	public class Ctrl_Locales : BaseObject<TblLocales>
	{

		#region Constructores 

		public Ctrl_Locales(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblLocales
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblLocales Insertar(TblLocales objeto)
		{
			TblLocales objeto_retorno = null;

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
        /// Actualiza un registro existente en TblLocales
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblLocales Actualizar(TblLocales objeto)
		{
			TblLocales objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdLocal);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.StrIdLocal = objeto.StrIdLocal;
objeto_retorno.StrDescripcion = objeto.StrDescripcion;
objeto_retorno.IntTipoLocal = objeto.IntTipoLocal;
objeto_retorno.IntArea1 = objeto.IntArea1;
objeto_retorno.IntArea2 = objeto.IntArea2;
objeto_retorno.Matricula = objeto.Matricula;
objeto_retorno.StrPropietario = objeto.StrPropietario;
objeto_retorno.StrArrendatario = objeto.StrArrendatario;
objeto_retorno.StrAdministrador = objeto.StrAdministrador;
objeto_retorno.StrRepresentante = objeto.StrRepresentante;
objeto_retorno.StrDelegado = objeto.StrDelegado;
objeto_retorno.StrUbicacion = objeto.StrUbicacion;
objeto_retorno.StrCaracteristicas = objeto.StrCaracteristicas;
objeto_retorno.IntVotos = objeto.IntVotos;
objeto_retorno.IntCoef1 = objeto.IntCoef1;
objeto_retorno.IntCoef2 = objeto.IntCoef2;
objeto_retorno.IntCoef3 = objeto.IntCoef3;
objeto_retorno.IntCoef4 = objeto.IntCoef4;
objeto_retorno.IntCoef5 = objeto.IntCoef5;
objeto_retorno.BloqueaIntereses = objeto.BloqueaIntereses;
objeto_retorno.BloqueaDF = objeto.BloqueaDF;
objeto_retorno.DiasSem1 = objeto.DiasSem1;
objeto_retorno.DiasFest1 = objeto.DiasFest1;
objeto_retorno.Dias1 = objeto.Dias1;
objeto_retorno.Incentivo1 = objeto.Incentivo1;
objeto_retorno.DiasSem2 = objeto.DiasSem2;
objeto_retorno.DiasFest2 = objeto.DiasFest2;
objeto_retorno.Dias2 = objeto.Dias2;
objeto_retorno.Incentivo2 = objeto.Incentivo2;
objeto_retorno.DiasSem3 = objeto.DiasSem3;
objeto_retorno.DiasFest3 = objeto.DiasFest3;
objeto_retorno.Dias3 = objeto.Dias3;
objeto_retorno.Incentivo3 = objeto.Incentivo3;
objeto_retorno.IntEstadoAsamblea = objeto.IntEstadoAsamblea;
objeto_retorno.IntFactor1 = objeto.IntFactor1;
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
		/// Elimina un registro en TblLocales
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblLocales Eliminar(TblLocales objeto)
		{
			TblLocales objeto_retorno = null;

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
		public List<TblLocales> Consultar()
		{
			var datos = (from item in context.TblLocales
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
                    resultado = DataSourceLoader.Load(context.TblLocales, loadOptions);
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
        public TblLocales Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblLocales
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where (item.StrIdLocal == codigo || codigo.Equals("*"))
                         select item).FirstOrDefault();

            return datos;
        }

		#endregion		
	
	}
}

