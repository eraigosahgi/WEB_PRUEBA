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

namespace HGICtrlGeneral.Configuracion
{
    public class Ctrl_Pendientes : BaseObject<TblPendientes>
    {

        #region Constructores 

        public Ctrl_Pendientes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblPendientes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPendientes Insertar(TblPendientes objeto)
        {
            TblPendientes objeto_retorno = null;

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
        /// Actualiza un registro existente en TblPendientes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        /// 
        public TblPendientes Actualizar(TblPendientes objeto)
        {
            TblPendientes objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@IntEmpresa", objeto.IntEmpresa),
                    new SqlParameter("@IntDocumento", objeto.IntDocumento),
                    new SqlParameter("@IntAsignado", objeto.IntAsignado),

                };

                string sql_script = string.Format("UPDATE TblPendientes set ")
                + "IntEmpresa = @IntEmpresa, "
                + "IntDocumento = @IntDocumento, "
                + "IntAsignado = @IntAsignado "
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
        /// Elimina un registro en TblPendientes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblPendientes Eliminar(Guid StrIdSeguridad)
        {
            TblPendientes objeto_retorno = null;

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
        public List<TblPendientes> Consultar()
        {
            var datos = (from item in context.TblPendientes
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
                    resultado = DataSourceLoader.Load(context.TblPendientes, loadOptions);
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
        public TblPendientes Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblPendientes
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de temporales disponibles
        /// </summary>
        /// <returns>datos</returns>
        public List<int> ConsultarLista(string Usuario)
        {

            List<TblPendientes> datos = (from item in context.TblPendientes
                                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                         && !context.TblUsuariosTemporales.Any(u => u.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                         && u.StrTemporal == item.IntDocumento.ToString())
                                         select item).ToList();

            List<TblUsuariosTemporales> datos2 = (from item in context.TblUsuariosTemporales
                                                  where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                  && item.StrUsuario == Usuario
                                                  select item).ToList();


            List<int> lista = new List<int>();


            foreach (var item in datos)
            {
                lista.Add(item.IntDocumento);
            }


            foreach (var item in datos2)
            {
                lista.Add(Convert.ToInt32(item.StrTemporal));
            }

            return lista;
        }



        //public List<object> ConsultarLista(string Usuario)
        //{
        //    var datos = (from item in context.TblPendientes
        //                 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
        //                 && !context.TblUsuariosTemporales.Any(u => u.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
        //                 && u.StrTemporal == item.IntDocumento.ToString())
        //                 select item).ToList<object>(); // Convertir los resultados a una lista de tipo object

        //    var datos2 = (from item in context.TblUsuariosTemporales
        //                  where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
        //                  && item.StrUsuario == Usuario
        //                  select item).ToList<object>(); // Convertir los resultados a una lista de tipo object

        //    List<object> datosCombinados = new List<object>();

        //    datosCombinados.AddRange(datos); // Agregar datos de la primera lista

        //    if (datos2 != null)
        //    {
        //        datosCombinados.AddRange(datos2); // Agregar datos de la segunda lista
        //    }

        //    return datosCombinados;
        //}

        #endregion

    }
}
