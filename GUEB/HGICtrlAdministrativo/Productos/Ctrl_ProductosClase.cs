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

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_ProductosClase : BaseObject<TblClases>
    {

        #region Constructores 

        public Ctrl_ProductosClase(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblClases Insertar(TblClases objeto)
        {
            TblClases objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto.StrIdBanco = (string.IsNullOrEmpty(objeto.StrIdBanco)) ? "0" : objeto.StrIdBanco;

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
        public TblClases Actualizar(TblClases objeto, string codigo)
        {
            TblClases objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdClase;

                objeto.StrIdBanco = (string.IsNullOrEmpty(objeto.StrIdBanco)) ? "0" : objeto.StrIdBanco;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdClase", objeto.StrIdClase),
                    new SqlParameter("@StrDescripcion", Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
                    new SqlParameter("@StrConcepto", objeto.StrConcepto),
					//new SqlParameter("@StrCuentaNIIF", objeto.StrCuentaNIIF),
					new SqlParameter("@StrCuentaPCGA", objeto.StrCuentaPCGA),
                    new SqlParameter("@IntTipo", objeto.IntTipo),
                    new SqlParameter("@StrIdBanco", objeto.StrIdBanco),
                    new SqlParameter("@StrIdBancoTCredito", objeto.StrIdBancoTCredito),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };



                string cambio_codigo = (codigo != objeto.StrIdClase) ? "StrIdClase = @StrIdClase," : string.Empty;

                string sql_script = string.Format("UPDATE TblClases set {0} ", cambio_codigo)
                + "StrDescripcion = @StrDescripcion, "
                + "StrConcepto = @StrConcepto, "
                //+ "StrCuentaNIIF = @StrCuentaNIIF, "
                + "StrCuentaPCGA = @StrCuentaPCGA, "
                + "IntTipo = @IntTipo, "
                + "StrIdBanco = @StrIdBanco, "
                + "StrIdBancoTCredito = @StrIdBancoTCredito, "
                + "IdSeguridad = @IdSeguridad "
                + "WHERE StrIdClase = @codigo";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.StrIdClase);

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
        public TblClases Eliminar(TblClases objeto)
        {
            TblClases objeto_retorno = null;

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
        public List<TblClases> Consultar()
        {
            var datos = (from item in context.TblClases
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Retorna lista de Clases comunes y causaciones
        /// </summary>
        /// <returns></returns>
        public List<TblClases> ConsultarCausaciones()
        {
            List<int> tipos = new List<int>();

            tipos.Add(0); //Comunes
            tipos.Add(1);//Causaciones

            var datos = (from item in context.TblClases
                         where tipos.Contains(item.IntTipo)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblClases Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblClases
                         where (item.StrIdClase.Equals(codigo) || codigo.Equals("*"))
                         select item).FirstOrDefault();

            return datos;
        }
        
        /// <summary>
        /// Obtener lista Clases
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool causacion = false, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (causacion)
                    {
                        resultado = DataSourceLoader.Load(context.TblClases.Where(x => x.IntTipo == 1 || x.IntTipo == 0), loadOptions);
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblClases, loadOptions);

                        if (todos && loadOptions.Skip == 0)
                        {
                            var todosItem = new
                            {
                                StrIdClase = "*",
                                StrDescripcion = "Todos",
                                IdSeguridad = Guid.NewGuid(),
                            };

                            var clasesList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                            clasesList.Insert(0, todosItem);

                            resultado.data = clasesList;
                            resultado.totalCount = clasesList.Count;

                        }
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

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de clase o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblClases</returns>
        public List<TblClases> ConsultarCodigo(string codigo)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo))
                    throw new ApplicationException("No se encontró el código.");

                var datos = (from item in context.TblClases
                             where (item.StrIdClase.Equals(codigo) || codigo.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion 

    }
}
