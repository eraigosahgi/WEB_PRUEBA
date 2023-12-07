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
    public class Ctrl_OpcionesExtrasPorUsuario : BaseObject<TblOpcExtrasXUsuario>
    {

        #region Constructores 

        public Ctrl_OpcionesExtrasPorUsuario(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblOpcExtrasXUsuario
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOpcExtrasXUsuario Insertar(TblOpcExtrasXUsuario objeto)
        {
            TblOpcExtrasXUsuario objeto_retorno = null;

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
        /// Actualiza un registro existente en TblOpcExtrasXUsuario
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        /// 
        public TblOpcExtrasXUsuario Actualizar(TblOpcExtrasXUsuario objeto)
        {
            TblOpcExtrasXUsuario objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //if (objeto.StrDetalle == null)
                //    objeto.StrDetalle = "";

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                    {
                        new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                        new SqlParameter("@IntEmpresa", objeto.IntEmpresa),
                        new SqlParameter("@IntTipo", objeto.IntTipo),
                        new SqlParameter("@Usuario", objeto.Usuario),
                        new SqlParameter("@StrValor", objeto.StrValor),
                        new SqlParameter("@IntValor", objeto.IntValor),
                        new SqlParameter("@IntEstadoDoc", objeto.IntEstadoDoc),
                        new SqlParameter("@Activado", objeto.Activado),
                        new SqlParameter("@Editar", objeto.Editar),
                        new SqlParameter("@Ingresar", objeto.Ingresar),
                        new SqlParameter("@Eliminar", objeto.Eliminar),
                        new SqlParameter("@Anular", objeto.Anular),
                        new SqlParameter("@Imprimir", objeto.Imprimir),
                        new SqlParameter("@Gestion", objeto.Gestion),
                        new SqlParameter("@Seguimiento", objeto.Seguimiento),


                    };

                string sql_script = string.Format("UPDATE TblOpcExtrasXUsuario set ")
                + "IntEmpresa = @IntEmpresa, "
                + "IntTipo = @IntTipo, "
                + "Usuario = @Usuario, "
                + "StrValor = @StrValor, "
                + "IntValor = @IntValor, "
                + "IntEstadoDoc = @IntEstadoDoc, "
                + "Activado = @Activado, "
                + "Editar = @Editar, "
                + "Ingresar = @Ingresar, "
                + "Eliminar = @Eliminar, "
                + "Anular = @Anular, "
                + "Imprimir = @Imprimir, "
                + "Gestion = @Gestion, "
                + "Seguimiento = @Seguimiento "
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
        /// Elimina un registro en TblOpcExtrasXUsuario
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOpcExtrasXUsuario Eliminar(Guid StrIdSeguridad)
        {
            TblOpcExtrasXUsuario objeto_retorno = null;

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
        public List<TblOpcExtrasXUsuario> Consultar()
        {
            var datos = (from item in context.TblOpcExtrasXUsuario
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
                    resultado = DataSourceLoader.Load(context.TblOpcExtrasXUsuario, loadOptions);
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
        public TblOpcExtrasXUsuario Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblOpcExtrasXUsuario
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}
