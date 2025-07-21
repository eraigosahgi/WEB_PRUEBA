using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{

    public class Ctrl_UsuariosTemporales : BaseObject<TblUsuariosTemporales>
    {

        #region Constructores 

        public Ctrl_UsuariosTemporales(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblUsuariosTemporales
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblUsuariosTemporales Insertar(TblUsuariosTemporales objeto)
        {
            TblUsuariosTemporales objeto_retorno = null;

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
        /// Actualiza un registro existente en TblUsuariosTemporales
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        /// 
        public TblUsuariosTemporales Actualizar(TblUsuariosTemporales objeto)
        {
            TblUsuariosTemporales objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                    {
                        new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                        new SqlParameter("@IntEmpresa", objeto.IntEmpresa),
                        new SqlParameter("@StrUsuario", objeto.StrUsuario),
                        new SqlParameter("@StrTemporal", objeto.StrTemporal),
                    };

                string sql_script = string.Format("UPDATE TblUsuariosTemporales set ")
                + "IntEmpresa = @IntEmpresa, "
                + "StrUsuario = @StrUsuario, "
                + "StrTemporal = @StrTemporal "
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
        /// Elimina un registro en TblUsuariosTemporales
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblUsuariosTemporales Eliminar(Guid StrIdSeguridad)
        {
            TblUsuariosTemporales objeto_retorno = null;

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

        /// <summary>
        /// Elimina un registro en TblUsuariosTemporales
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblUsuariosTemporales EliminarTemporal(string temporal)
        {
            TblUsuariosTemporales objeto_retorno = null;

            try
            {

                objeto_retorno = ConsultarXTemporal(temporal);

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
        public List<TblUsuariosTemporales> Consultar()
        {
            var datos = (from item in context.TblUsuariosTemporales
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta todos los temporales de un usuario
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public List<TblUsuariosTemporales> ConsultarListaxUsuario(string usuario)
        {
            var datos = (from item in context.TblUsuariosTemporales
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.StrUsuario.Equals(usuario)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta primer temporal del usuario
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public TblUsuariosTemporales ConsultarXUsuario(string usuario)
        {
            var datos = (from item in context.TblUsuariosTemporales
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.StrUsuario.Equals(usuario)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Consulta si algun temporal existe
        /// </summary>
        /// <param name="temporal"></param>
        /// <returns></returns>
        public TblUsuariosTemporales ConsultarXTemporal(string temporal)
        {
            var datos = (from item in context.TblUsuariosTemporales
                         where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.StrTemporal.Equals(temporal)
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
                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
                JArray combinedFilter = new JArray();
                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }
                combinedFilter.Add(customFilter);
                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblUsuariosTemporales, loadOptions);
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
        public TblUsuariosTemporales Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblUsuariosTemporales
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}
