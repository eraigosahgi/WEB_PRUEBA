using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Localizacion
{
    public class Ctrl_Sucursales : BaseObject<TblSucursales>
    {

        #region Constructores 

        public Ctrl_Sucursales(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblSucursales Insertar(TblSucursales objeto)
        {
            TblSucursales objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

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
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblSucursales Actualizar(TblSucursales objeto, string codigo)
        {
            TblSucursales objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdSucursal;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@StrIdSucursal", objeto.StrIdSucursal),
                    new SqlParameter("@StrDescripcion", Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
                    new SqlParameter("@IntDato1", (objeto.IntDato1.HasValue) ? objeto.IntDato1 : 0),
                    new SqlParameter("@IntEstado", objeto.IntEstado),
                };

                string cambio_codigo = (codigo != objeto.StrIdSucursal) ? "StrIdSucursal = @StrIdSucursal," : string.Empty;

                string sql_script = string.Format("UPDATE TblSucursales set {0} ", cambio_codigo)
                + "StrDescripcion = @StrDescripcion, "
                + "IntDato1 = @IntDato1, "
                + "IntEstado = @IntEstado "
                + "WHERE StrIdSucursal = @codigo";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.StrIdSucursal);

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
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblSucursales Eliminar(TblSucursales objeto)
        {
            TblSucursales objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                var terceros = (from item in context.TblTerceros
                                where item.StrSucursal == objeto.StrIdSucursal
                                select item).FirstOrDefault();

                if (terceros != null)
                {
                    throw new ApplicationException("No se puede eliminar la sucursal porque ya se encuentra asociada a un tercero");
                }

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion


        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblSucursales> Consultar()
        {
            var datos = (from item in context.TblSucursales
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblSucursales Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblSucursales
                         where item.StrIdSucursal.Equals(codigo)
                         && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de Sucursales.
        /// </summary>
        /// <returns></returns>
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
                    // Cargar sucursales
                    resultado = DataSourceLoader.Load(context.TblSucursales, loadOptions);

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
        /// Obtiene la lista de sucursales o una especifica por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblSucursales</returns>
        public List<TblSucursales> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblSucursales
                         where (item.StrIdSucursal.Equals(codigo) || codigo.Equals("*"))
                         && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia de Sucursal
        /// </summary>
        /// <param name="sucursales">sucursales</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaSucursales(string sucursales)
        {
            if (string.IsNullOrEmpty(sucursales))
                throw new ApplicationException("No se encontró el código del tercero.");

            var sucursales_validado = Consultar(sucursales);

            if (sucursales_validado != null)
                return true;
            else
                throw new ApplicationException("La Sucursal no existe o no está activo.");
        }

        #endregion

        #endregion

    }
}
