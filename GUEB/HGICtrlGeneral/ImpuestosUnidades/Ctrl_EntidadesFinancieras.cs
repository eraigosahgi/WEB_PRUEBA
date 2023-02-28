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

namespace HGICtrlGeneral.ImpuestosUnidades
{
    public class Ctrl_EntidadesFinancieras : BaseObject<TblEntidades>
    {
        #region Constructores 

        public Ctrl_EntidadesFinancieras(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblEntidades> Consultar()
        {
            var datos = (from item in context.TblEntidades
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de las Entidades Financieras.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblEntidades, loadOptions);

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
        public TblEntidades Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");



            var datos = (from item in context.TblEntidades
                         where item.StrIdEntidad.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblEntidades Insertar(TblEntidades objeto)
        {
            TblEntidades objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEntidad);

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
        /// <returns>objeto</returns>
        public TblEntidades Actualizar(TblEntidades objeto, string codigo)
        {
            TblEntidades objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdEntidad;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdEntidad", objeto.StrIdEntidad),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
                    new SqlParameter("@StrCodigoAch", objeto.StrCodigoAch),
                    new SqlParameter("@StrCodigoAch1", objeto.StrCodigoAch1),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };

                string cambio_codigo = (codigo != objeto.StrIdEntidad) ? "StrIdEntidad = @StrIdEntidad," : string.Empty;

                string sql_script = string.Format("UPDATE TblEntidades set {0} StrDescripcion = @StrDescripcion, StrCodigoAch = @StrCodigoAch, StrCodigoAch1 = @StrCodigoAch1 WHERE StrIdEntidad = @codigo", cambio_codigo);

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.StrIdEntidad);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEntidad);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
        public TblEntidades Eliminar(TblEntidades objeto)
        {
            TblEntidades objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdEntidad);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion
    }
}