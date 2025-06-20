using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades.Objetos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades.Enumerables;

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
        /// Consulta permisos extra
        /// </summary>
        /// <returns></returns>
        public List<PermisoUsuario> ConsultarPermisosExtra(string Usuario, string tipo, string filtro = "*")
        {
            try
            {
                int tipo_trx = 0;
                int.TryParse(tipo, out tipo_trx);

                List<PermisoUsuario> lista_permisos = (from OpcExtUsuario in context.TblOpcExtrasXUsuario
                                                       join transaccion in context.TblTransacciones on OpcExtUsuario.StrValor equals transaccion.IntIdTransaccion
                                                       where OpcExtUsuario.Usuario.Equals(Usuario)
                                                       && OpcExtUsuario.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                       && (OpcExtUsuario.IntTipo == tipo_trx || tipo.Equals("*"))
                                                       && (OpcExtUsuario.StrValor == filtro || filtro.Equals("*"))
                                                       && transaccion.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa

                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcExtUsuario.Activado,
                                                           Editar = OpcExtUsuario.Editar,
                                                           Ingresar = OpcExtUsuario.Ingresar,
                                                           Eliminar = OpcExtUsuario.Eliminar,
                                                           Anular = OpcExtUsuario.Anular,
                                                           Imprimir = OpcExtUsuario.Imprimir,
                                                           Gestion = OpcExtUsuario.Gestion,
                                                           Opcion = OpcExtUsuario.StrValor,
                                                           Descripcion = transaccion.StrDescripcion,
                                                           Tipo = OpcExtUsuario.IntTipo

                                                       }).ToList();

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(Usuario))
                                         && OpcXprofile.Aplicacion == this.autenticacion.App_Codigo
                                         select usuarioXPerfil.Perfil).Distinct().ToList();

                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {
                    listadoPerfil.AddRange(ObtenerPorPerfil(item, tipo, filtro));
                }

                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in lista_permisos)
                {
                    //listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion) && _opcion.Aplicacion.Equals(permisoUsuario.Aplicacion)).ToList();
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }

                //Se unen los permisos por perfil en uno solo/////*******************************
                string permiso_anterior = string.Empty;
                List<PermisoPerfil> listado_permiso_por_perfil_unificado = new List<PermisoPerfil>();
                foreach (var permisoUsuario in listadoPerfil.OrderBy(x => x.Opcion))
                {
                    if (!permisoUsuario.Opcion.Equals(permiso_anterior))
                    {
                        listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                        foreach (var permisoPerfil in listadoPermisoPerfil)
                        {
                            if (!permisoUsuario.Activado && permisoPerfil.Activado)
                                permisoUsuario.Activado = true;

                            if (!permisoUsuario.Anular && permisoPerfil.Anular)
                                permisoUsuario.Anular = true;

                            if (!permisoUsuario.Editar && permisoPerfil.Editar)
                                permisoUsuario.Editar = true;

                            if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                                permisoUsuario.Eliminar = true;

                            if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                                permisoUsuario.Gestion = true;

                            if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                                permisoUsuario.Imprimir = true;

                            if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                                permisoUsuario.Ingresar = true;

                            listadoPerfil.Remove(permisoPerfil);
                        }

                        listado_permiso_por_perfil_unificado.Add(new PermisoPerfil
                        {

                            Activado = permisoUsuario.Activado,
                            Editar = permisoUsuario.Editar,
                            Ingresar = permisoUsuario.Ingresar,
                            Eliminar = permisoUsuario.Eliminar,
                            Anular = permisoUsuario.Anular,
                            Imprimir = permisoUsuario.Imprimir,
                            Gestion = permisoUsuario.Gestion,
                            Descripcion = permisoUsuario.Descripcion,
                            Opcion = permisoUsuario.Opcion
                        });

                        permiso_anterior = permisoUsuario.Opcion;
                    }

                }


                if (listado_permiso_por_perfil_unificado.Count() > 0)
                {
                    foreach (var permisoPerfil in listado_permiso_por_perfil_unificado)
                    {
                        //SE COMENTA YA QUE LAS LISTAS DE TRANSACCIONES DEBEN TRAER LAS QUE TENGA EN PERMISOS EXTRAR TENGAN O NO PERMISOS ACTIVOS

                        //if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar ||
                        //    permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        //{
                            // agrega la opción en la lista de permisos del usuario
                            lista_permisos.Add(new PermisoUsuario
                            {

                                Activado = permisoPerfil.Activado,
                                Editar = permisoPerfil.Editar,
                                Ingresar = permisoPerfil.Ingresar,
                                Eliminar = permisoPerfil.Eliminar,
                                Anular = permisoPerfil.Anular,
                                Imprimir = permisoPerfil.Imprimir,
                                Gestion = permisoPerfil.Gestion,
                                Descripcion = permisoPerfil.Descripcion,
                                Opcion = permisoPerfil.Opcion

                            });
                        //}
                    }
                }

                if (lista_permisos != null && lista_permisos.Count != 0)
                {
                    return lista_permisos.OrderBy(x => x.Opcion).ToList();

                }
                else
                {
                    lista_permisos = ObtenerTodos(tipo, filtro);
                    return lista_permisos.OrderBy(x => x.Opcion).ToList();
                }

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>listadoPerfil</returns>
        public List<PermisoUsuario> ObtenerTodos(string tipo, string filtro = "*")
        {
            try
            {
                int tipo_trx = 0;
                int.TryParse(tipo, out tipo_trx);

                // obtiene aplicaciones relacionadas
                //List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

                List<PermisoUsuario> listadoUsuario =

                    (from transaccion in context.TblTransacciones
                     where transaccion.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa

                     select new PermisoUsuario
                     {
                         Activado = true,
                         Editar = true,
                         Ingresar = true,
                         Eliminar = true,
                         Anular = true,
                         Imprimir = true,
                         Gestion = true,
                         Opcion = transaccion.IntIdTransaccion,
                         Descripcion = transaccion.StrDescripcion,
                         Tipo = tipo_trx
                     }).Distinct().ToList();


                return listadoUsuario;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }


        /// <summary>
        /// Obtiene todos los datos por perfil
        /// </summary>
        /// <returns>listadoPerfil</returns>
        public List<PermisoPerfil> ObtenerPorPerfil(string perfil, string tipo, string filtro = "*")
        {
            try
            {
                int tipo_trx = 0;
                int.TryParse(tipo, out tipo_trx);

                // obtiene aplicaciones relacionadas
                //List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

                List<PermisoPerfil> listadoPerfil =

                    (from OpcExtPerfil in context.TblOpcExtrasXPerfil
                     join transaccion in context.TblTransacciones on OpcExtPerfil.StrValor equals transaccion.IntIdTransaccion
                     where OpcExtPerfil.Perfil.Equals(perfil)
                     && OpcExtPerfil.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                     && (OpcExtPerfil.IntTipo == tipo_trx || tipo.Equals("*"))
                     && (OpcExtPerfil.StrValor == filtro || filtro.Equals("*"))
                     && transaccion.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa

                     select new PermisoPerfil
                     {
                         Activado = OpcExtPerfil.Activado,
                         Editar = OpcExtPerfil.Editar,
                         Ingresar = OpcExtPerfil.Ingresar,
                         Eliminar = OpcExtPerfil.Eliminar,
                         Anular = OpcExtPerfil.Anular,
                         Imprimir = OpcExtPerfil.Imprimir,
                         Gestion = OpcExtPerfil.Gestion,
                         Opcion = OpcExtPerfil.StrValor,
                         Descripcion = transaccion.StrDescripcion,
                         Tipo = OpcExtPerfil.IntTipo
                     }).Distinct().ToList();


                return listadoPerfil;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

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

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los permisos por usuario
        /// </summary>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="tipo">codigo_empresa</param>
        /// <returns>Permiso</returns>
        public List<TblOpcExtrasXUsuario> ObtenerPermisosPorUsuario(string codigo_usuario, int codigo_empresa, TipoOpcionExtra tipo)
        {
            try
            {
                var _permisoporusuario = (from permiso in context.TblOpcExtrasXUsuario
                                         where permiso.IntEmpresa == codigo_empresa
                                         && permiso.Usuario.Equals(codigo_usuario)
                                         && permiso.IntTipo == tipo.GetHashCode()
                                         select permiso).ToList();

                return _permisoporusuario;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion
    }
}
