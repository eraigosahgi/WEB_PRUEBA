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
    public class Ctrl_Festivos : BaseObject<TblFestivos>
    {

        #region Constructores 
        public Ctrl_Festivos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFestivos> Consultar()
        {
            var datos = (from item in context.TblFestivos
                         select item).ToList();

            return datos;
        }

        #region IdSeguridad
        public TblFestivos Consultar(Guid IdSeguridad)
        {

            var datos = (from item in context.TblFestivos
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region ConsultarFestivoPorFecha
        /// <summary>
        /// Obtener el festivo por la fecha
        /// </summary>
        /// <param name="Fecha">Fecha</param>
        /// <returns>List<TblFestivos></returns>
        public List<TblFestivos> ConsultarFestivoEntreFechas(DateTime fechainicial, DateTime fechafinal)
        {
            var datos = (from item in context.TblFestivos
                         where item.DatFecha >= fechainicial
                         && item.DatFecha <= fechafinal
                         select item).ToList();

            return datos;
        }
        #endregion

        #region ConsultarCodigo
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFestivos Consultar(DateTime codigo)
        {

            var datos = (from item in context.TblFestivos
                         where item.DatFecha == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFestivos Insertar(TblFestivos objeto)
        {
            TblFestivos objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.DatFecha);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
        public TblFestivos Actualizar(TblFestivos objeto, Guid IdSeguridad)
        {
            TblFestivos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

				//Se debe Eliminar ya que se esta intando modificar la clave primaria de la tabla.
				objeto_retorno = Eliminar(IdSeguridad);

				//Se actualiza el nuevo valor
                objeto_retorno.DatFecha = objeto.DatFecha;

				//Se inserta nuevamente el registro modificado, ya que EntityFramework, no permite 
                objeto_retorno = this.Add(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.DatFecha);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualiza un registro existente en TblEventosAlerta
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblFestivos Actualizar(TblFestivos objeto)
        {
            TblFestivos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@DatFecha", objeto.DatFecha),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),

                };

                string sql_script = string.Format("UPDATE TblFestivos set ")
                + "DatFecha = @DatFecha, "
                + "StrDescripcion = @StrDescripcion "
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

        #region Eliminar relacionados
        /// <summary>
		/// Elimina un registro en TblFestivos
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblFestivos EliminarRelacionados(TblFestivos objeto)
        {
            TblFestivos objeto_retorno = null;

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

        #region Eliminar
        /// <summary>
        /// Elimina un registro de TblFestivos
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblFestivos Eliminar(Guid IdSeguridad)
        {
            TblFestivos objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

              
                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (IdSeguridad != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

    }
}
