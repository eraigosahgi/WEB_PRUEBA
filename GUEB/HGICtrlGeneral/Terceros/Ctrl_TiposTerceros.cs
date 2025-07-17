using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Perfiles;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_TiposTercero : BaseObject<TblTiposTercero>
    {

        #region Constructores 

        public Ctrl_TiposTercero(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTiposTercero Insertar(TblTiposTercero objeto)
        {
            TblTiposTercero objeto_retorno = null;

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

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblTiposTercero Actualizar(TblTiposTercero objeto, string codigo)
        {
            TblTiposTercero objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.IntIdTipoTercero;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@IntIdTipoTercero", objeto.IntIdTipoTercero),
                    new SqlParameter("@StrDescripcion", Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
                    new SqlParameter("@IntPrecio", (objeto.IntPrecio.HasValue) ? objeto.IntPrecio.Value : 0),
                    new SqlParameter("@IntDiasBloqueoCartera", objeto.IntDiasBloqueoCartera),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };

                string cambio_codigo = (codigo != objeto.IntIdTipoTercero) ? "IntIdTipoTercero = @IntIdTipoTercero," : string.Empty;

                string sql_script = string.Format("UPDATE TblTiposTercero set {0} ", cambio_codigo)
                + "StrDescripcion = @StrDescripcion, "
                + "IntPrecio = @IntPrecio, "
                + "IntDiasBloqueoCartera = @IntDiasBloqueoCartera, "
                + "IdSeguridad = @IdSeguridad "
                + "WHERE IntIdTipoTercero = @codigo";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.IntIdTipoTercero);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTiposTercero Eliminar(TblTiposTercero objeto)
        {
            TblTiposTercero objeto_retorno = null;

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


        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTiposTercero> Consultar()
        {
            var datos = (from item in context.TblTiposTercero
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de los tipos de terceros.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblTiposTercero, loadOptions);

                    if (todos && loadOptions.Skip == 0)
                    {
                        var todosItem = new
                        {
                            IntIdTipoTercero = "*",
                            StrDescripcion = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                        };

                        var tiposterList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        tiposterList.Insert(0, todosItem);

                        resultado.data = tiposterList;
                        resultado.totalCount = tiposterList.Count;

                    }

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
        public TblTiposTercero Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTiposTercero
                         where item.IntIdTipoTercero.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los tipos de Terceros que tiene permisos el usuario configuradas bien sea por perfil o por usuarios
        /// </summary>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="codigo_empresa">codigo_usuario</param>
        /// <returns>Tipos Terceros con Permisos</returns>
        public List<TerceroTipo> ObtenerPorUsuario(string codigo_usuario, string codigo_empresa)
        {
            int CodigoEmpresa;

            int.TryParse(codigo_empresa, out CodigoEmpresa);

            Ctrl_OpcionesExtrasPorUsuario OpcionesExtrasUsuario = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
            Ctrl_OpcionesExtrasPorPerfil OpcionesExtrasPerfil = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);

            List<TerceroTipo> tipoterceros = new List<TerceroTipo>();

            // obtiene todas los tipos de terceros
            List<TblTiposTercero> tipoterceros_db = Consultar();
            TerceroTipo tercero_tipo = new TerceroTipo();
            //Obtiene los Tipos de Terceros por usuarios.
            List<TblOpcExtrasXUsuario> _permisos_usuarios = OpcionesExtrasUsuario.ObtenerPermisosPorUsuario(codigo_usuario, CodigoEmpresa, TipoOpcionExtra.TipoTercero);
            foreach (var item in _permisos_usuarios)
            {
                tipoterceros.Add(tercero_tipo.Convertir(tipoterceros_db.Where(_tipotercero => _tipotercero.IntIdTipoTercero.Equals(item.StrValor)).FirstOrDefault()));
            }
            //Obtiene los Tipos de Terceros por perfil.
            List<TblOpcExtrasXPerfil> _permisos_perfil = OpcionesExtrasPerfil.ObtenerPermisosPorPerfilUsuario(codigo_usuario, CodigoEmpresa, TipoOpcionExtra.TipoTercero);
            foreach (var item in _permisos_perfil)
            {

                tipoterceros.Add(tercero_tipo.Convertir(tipoterceros_db.Where(_tipotercero => _tipotercero.IntIdTipoTercero.Equals(item.StrValor)).FirstOrDefault()));
            }

            return tipoterceros.GroupBy(_x => _x.Codigo).Select(g => g.First()).ToList();
        }

        /// <summary>
        ///    /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el tipo del tercero
        /// </summary>
        /// <param name="codigo_tipo">codigo_tipo</param>
        /// <returns>Tipo del tercero</returns>
        public List<TblTiposTercero> ConsultarTipo(string codigo_tipo)
        {
            try
            {
                var resultado = (from item in context.TblTiposTercero
                                 where (item.IntIdTipoTercero.Equals(codigo_tipo) || codigo_tipo.Equals("*"))
                                 select item);

                return resultado.ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Tipo tercero
        /// </summary>
        /// <param name="codigo_tipo">codigo_tipo</param>
        /// <returns>Tipo tercero</returns>
        public List<TblTiposTercero> ConsultarLista(string codigo_tipo)
        {
            try
            {
                var resultado = (from item in context.TblTiposTercero
                                 where (item.IntIdTipoTercero.Equals(codigo_tipo) || codigo_tipo.Equals("*"))
                                 select item).ToList();

                return resultado;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

    }
}
