using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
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
        //public TblVendedores Actualizar(TblVendedores objeto, string codigo)
        //{
        //	TblVendedores objeto_retorno = null;

        //	try
        //	{
        //		if (objeto == null)
        //			throw new ApplicationException("No se encontraron datos.");

        //		if (string.IsNullOrEmpty(codigo))
        //			codigo = objeto.StrIdVendedor;


        //		//Se crea lista de parametros	
        //		List<SqlParameter> sql_parametros = new List<SqlParameter>()
        //		{
        //			new SqlParameter("@codigo", codigo),
        //			new SqlParameter("@StrIdVendedor", objeto.StrIdVendedor),
        //			new SqlParameter("@StrNombre", objeto.StrNombre),
        //			new SqlParameter("@StrCargo", (string.IsNullOrEmpty( objeto.StrCargo))?"0":objeto.StrCargo),
        //			new SqlParameter("@StrSupervisor", objeto.StrSupervisor),
        //			new SqlParameter("@IntListaPrecios", objeto.IntListaPrecios),
        //			new SqlParameter("@StrReferencia", (string.IsNullOrEmpty( objeto.StrReferencia))?"0":objeto.StrReferencia),
        //			new SqlParameter("@StrPwd", (string.IsNullOrEmpty(objeto.StrPwd))?"0":objeto.StrPwd),
        //			new SqlParameter("@IntEstado", objeto.IntEstado),
        //			new SqlParameter("@StrVendDato1", objeto.StrVendDato1),
        //			new SqlParameter("@StrSucursal", objeto.StrSucursal),
        //			new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
        //		};

        //		string cambio_codigo = (codigo != objeto.StrIdVendedor) ? "StrIdVendedor = @StrIdVendedor," : string.Empty;

        //		string sql_script = string.Format("UPDATE TblVendedores set {0} ", cambio_codigo)
        //		+ "StrNombre = @StrNombre, "
        //		+ "StrCargo = @StrCargo, "
        //		+ "StrSupervisor = @StrSupervisor, "
        //		+ "IntListaPrecios = @IntListaPrecios, "
        //		+ "StrReferencia = @StrReferencia, "
        //		+ "StrPwd = @StrPwd, "
        //		+ "IntEstado = @IntEstado, "
        //		+ "StrVendDato1 = @StrVendDato1, "
        //		+ "StrSucursal = @StrSucursal, "
        //		+ "IdSeguridad = @IdSeguridad "
        //		+ "WHERE StrIdVendedor = @codigo";

        //		var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

        //		objeto_retorno = Consultar(objeto.StrIdVendedor);

        //	}
        //	catch (Exception e)
        //	{
        //		string mensaje_adicional = string.Empty;

        //		if (objeto != null)
        //			mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdVendedor);

        //		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
        //	}

        //	return objeto_retorno;
        //}

        public TblVendedores Actualizar(TblVendedores objeto, string codigo)
        {
            TblVendedores objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (string.IsNullOrEmpty(codigo))
                    codigo = objeto.StrIdVendedor;


                objeto_retorno = Consultar(codigo);

                //objeto_retorno.IdSeguridad = objeto.IdSeguridad;
                objeto_retorno.StrSupervisor = objeto.StrSupervisor;
                objeto_retorno.IntListaPrecios = objeto.IntListaPrecios;
                objeto_retorno.StrPwd = (string.IsNullOrEmpty(objeto.StrPwd)) ? "" : objeto.StrPwd;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.StrVendDato1 = objeto.StrVendDato1;
                objeto_retorno.StrSucursal = objeto.StrSucursal;
                objeto_retorno.StrNombre = objeto.StrNombre;

                this.Edit(objeto_retorno);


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
                throw new ApplicationException(e.Message, e.InnerException);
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
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de vendedores o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblVendedores</returns>
        public List<TblVendedores> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblVendedores
                         where (item.StrIdVendedor.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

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

        /// <summary>
        /// Obtener Vendedores Activos
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        public LoadResult ObtenerActivos(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblVendedores.Where(x => x.IntEstado != 0), loadOptions);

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
        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Vendedor por Código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>El Vendedor</returns>
        public Vendedor ObtenerVendedor(string codigo)
        {
            try
            {
                Vendedor _vendedor = new Vendedor();

                if (!string.IsNullOrWhiteSpace(codigo))
                    _vendedor = _vendedor.Convertir(ObtenerCodigo(codigo).FirstOrDefault());

                return _vendedor;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Vendedor por Código        
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Código del vendedor</returns>
        public List<TblVendedores> ObtenerCodigo(string codigo)
        {
            try
            {

                var vendedores = (from vendedor in context.TblVendedores
                                 where (vendedor.StrIdVendedor.Equals(codigo) || codigo.Equals("*"))
                                 select vendedor).ToList();
                return vendedores;

            }
            catch (Exception excepcion)
            {

                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }

        }

        #endregion
    }
}


