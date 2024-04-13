using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_EventosAlerta : BaseObject<TblEventosAlerta>
    {

        #region Constructores 

        public Ctrl_EventosAlerta(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblEventosAlerta
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEventosAlerta Insertar(TblEventosAlerta objeto)
        {
            TblEventosAlerta objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.BolAlerta == null)
                {
                    objeto.BolAlerta = false;
                } else
                {
                    objeto.BolAlerta = true;
                }

                if (objeto.BolMail == null)
                {
                    objeto.BolMail = false;
                }
                else
                {
                    objeto.BolMail = true;
                }

                if (objeto.BolTercero == null)
                {
                    objeto.BolTercero = false;
                }
                else
                {
                    objeto.BolTercero = true;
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
        /// Actualiza un registro existente en TblEventosAlerta
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEventosAlerta Actualizar(TblEventosAlerta objeto)
        {
            TblEventosAlerta objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTipoEvento", objeto.StrTipoEvento),
                    new SqlParameter("@IntNivel", objeto.IntNivel),
                    new SqlParameter("@IntEstado", objeto.IntEstado),
                    new SqlParameter("@StrUsuario", objeto.StrUsuario),
                    new SqlParameter("@BolMail", objeto.BolMail),
                    new SqlParameter("@BolAlerta", objeto.BolAlerta),
                    new SqlParameter("@BolTercero", objeto.BolTercero),

                };

                string sql_script = string.Format("UPDATE TblEventosAlerta set ")
                + "StrTipoEvento = @StrTipoEvento, "
                + "IntNivel = @IntNivel, "
                + "IntEstado = @IntEstado, "
                + "StrUsuario = @StrUsuario, "
                + "BolMail = @BolMail, "
                + "BolAlerta = @BolAlerta, "
                + "BolTercero = @BolTercero "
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
        /// Elimina un registro en TblEventosAlerta
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEventosAlerta Eliminar(Guid StrIdSeguridad)
        {
            TblEventosAlerta objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(StrIdSeguridad);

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

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblEventosAlerta> Consultar()
        {
            var datos = (from item in context.TblEventosAlerta
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblEventosAlerta Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblEventosAlerta
                         where item.StrTipoEvento.Equals(codigo)
                         select item).FirstOrDefault();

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
                    resultado = DataSourceLoader.Load(context.TblEventosAlerta, loadOptions);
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
        public TblEventosAlerta Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblEventosAlerta
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

