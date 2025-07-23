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

namespace HGICtrlGeneral.Configuracion
{
    public class Ctrl_TransaccionesRestriccion : BaseObject<TblTransaccionesRestriccion>
    {

        #region Constructores

        public Ctrl_TransaccionesRestriccion(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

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
                    resultado = DataSourceLoader.Load(context.TblTransaccionesRestriccion, loadOptions);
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
        public TblTransaccionesRestriccion Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblTransaccionesRestriccion
                         where item.IdSeguridad == codigo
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
        public TblTransaccionesRestriccion Insertar(TblTransaccionesRestriccion objeto)
        {
            TblTransaccionesRestriccion objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrValor == null) {
                    objeto.StrValor = "0";
                }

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
        /// Actualiza un registro existente en TblPresentacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblTransaccionesRestriccion Actualizar(TblTransaccionesRestriccion objeto)
        {
            TblTransaccionesRestriccion objeto_retorno = null;

            try
            {

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@IntEmpresa", objeto.IntEmpresa),
                    new SqlParameter("@StrTransaccion", objeto.StrTransaccion),
                    new SqlParameter("@IntTipo", objeto.IntTipo),
                    new SqlParameter("@StrValor", objeto.StrValor),
                    new SqlParameter("@IntValor", objeto.IntValor),
                    new SqlParameter("@IntAccion", objeto.IntAccion),
                    new SqlParameter("@StrMensaje", objeto.StrMensaje),
                };

                string sql_script = string.Format("UPDATE TblTransaccionesRestriccion set ")
                + "IntEmpresa = @IntEmpresa, "
                + "StrTransaccion = @StrTransaccion, "
                + "IntTipo = @IntTipo, "
                + "StrValor = @StrValor, "
                + "IntValor = @IntValor, "
                + "IntAccion = @IntAccion, "
                + "StrMensaje = @StrMensaje "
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

        #region Eliminar

        /// <summary>
        /// Elimina un registro en TblPresentacion
        /// </summary>
        /// <param name="IdSeguridad">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblTransaccionesRestriccion Eliminar(Guid IdSeguridad)
        {
            TblTransaccionesRestriccion objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

    }
}
