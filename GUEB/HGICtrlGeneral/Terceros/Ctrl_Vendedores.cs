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

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_Vendedores : BaseObject<TblVendedores>
    {

        #region Constructores 

        public Ctrl_Vendedores(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblVendedores Insertar(TblVendedores objeto)
        {
            TblVendedores objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdVendedor);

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
        public TblVendedores Actualizar(TblVendedores objeto, string codigo)
        {
            TblVendedores objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdVendedor;


                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdVendedor", objeto.StrIdVendedor),
                    new SqlParameter("@StrNombre", objeto.StrNombre),
                    new SqlParameter("@StrCargo", objeto.StrCargo),
                    new SqlParameter("@StrSupervisor", objeto.StrSupervisor),
                    new SqlParameter("@IntListaPrecios", objeto.IntListaPrecios),
                    new SqlParameter("@StrReferencia", objeto.StrReferencia),
                    new SqlParameter("@StrPwd", objeto.StrPwd),
                    new SqlParameter("@IntEstado", objeto.IntEstado),
                    new SqlParameter("@StrVendDato1", objeto.StrVendDato1),
                    new SqlParameter("@StrSucursal", objeto.StrSucursal),
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
                };

                string cambio_codigo = (codigo != objeto.StrIdVendedor) ? "StrIdVendedor = @StrIdVendedor," : string.Empty;

                string sql_script = string.Format("UPDATE TblVendedores set {0} ", cambio_codigo)
                + "StrNombre = @StrNombre, "
                + "StrCargo = @StrCargo, "
                + "StrSupervisor = @StrSupervisor, "
                + "IntListaPrecios = @IntListaPrecios, "
                + "StrReferencia = @StrReferencia, "
                + "StrPwd = @StrPwd, "
                + "IntEstado = @IntEstado, "
                + "StrVendDato1 = @StrVendDato1, "
                + "StrSucursal = @StrSucursal, "
                + "IdSeguridad = @IdSeguridad "
                + "WHERE StrIdVendedor = @codigo";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.StrIdVendedor);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdVendedor);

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
        public TblVendedores Eliminar(TblVendedores objeto)
        {
            TblVendedores objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdVendedor);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblVendedores> Consultar()
        {
            var datos = (from item in context.TblVendedores
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblVendedores Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblVendedores
                         where item.StrIdVendedor.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de los Vendedores.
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
                    resultado = DataSourceLoader.Load(context.TblVendedores, loadOptions);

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
    }
    #endregion
}


