using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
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
        #endregion 
    }
}
