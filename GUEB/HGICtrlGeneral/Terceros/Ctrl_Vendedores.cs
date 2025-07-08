using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo;
using HGICtrlGeneral.Localizacion;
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
        /// Agrega la lista de vendedores
        /// </summary>
        /// <param name="lista_vendedores">lista_vendedores</param>
        /// <returns>Lista de vendedores</returns>
        public List<Vendedor> Agregar(List<Vendedor> lista_vendedores)
        {
            try
            {
                foreach (Vendedor item in lista_vendedores)
                {
                    try
                    {
                        // valida los datos del vendedor
                        Vendedor item_nuevo = Validar(item, Crud.Insertar);

                        // convertir el objeto a base de datos
                        Vendedor new_vendedor = new Vendedor();
                        TblVendedores tbl_vendedor = new_vendedor.Convertir(item_nuevo);

                        // inserta el vendedor en la base de datos
                        this.Add(tbl_vendedor);

                        //Agregar Comisión General -> TblParametrosComisiones -> tipo producto
                        //Comisión Forma Pago -> TblParametrosComisionFPago -> Tipo 1: Factura 2: Pago -> Forma pago
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return lista_vendedores;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los vendedores
        /// </summary>
        /// <param name="lista_vendedores">lista_vendedores</param>
        /// <returns>Lista de vendedores actualizada</returns>
        public List<Vendedor> Actualizar(List<Vendedor> lista_vendedores)
        {
            try
            {
                foreach (Vendedor item in lista_vendedores)
                {
                    try
                    {
                        Vendedor vendedor = new Vendedor();

                        // valida los datos del vendedor
                        vendedor = Validar(item, Crud.Actualizar);

                        // convertir el objeto a base de datos
                        TblVendedores tbl_vendedor = vendedor.Convertir(vendedor);

                        // actualiza el vendedor en la base de datos
                        this.Edit(tbl_vendedor);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }

                return lista_vendedores;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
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

        #region Validaciones
        /// <summary>
        /// Valida los datos del vendedor
        /// </summary>
        /// <param name="datos_vendedor">datos_vendedor</param>
        /// <param name="operacion_crud">operacion_crud</param>
        /// <returns>datos del vendedor validados</returns>

        public Vendedor Validar(Vendedor datos_vendedor, Crud operacion_crud)
        {
            try
            {
                if (datos_vendedor != null)
                {
                    TblVendedores vendedor_bd = ObtenerCodigo(datos_vendedor.Codigo).FirstOrDefault();

                    if (operacion_crud.GetHashCode() == Crud.Insertar.GetHashCode())
                    {
                        if (vendedor_bd != null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectExistError, "el Vendedor", datos_vendedor.Codigo));
                    }


                    if (operacion_crud.GetHashCode() == Crud.Actualizar.GetHashCode())
                    {
                        if (vendedor_bd == null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Vendedor", datos_vendedor.Codigo));
                    }

                    //Validar existencia del cargo
                    Ctrl_Cargos clase_cargo = new Ctrl_Cargos(autenticacion);      

                    if (string.IsNullOrWhiteSpace(datos_vendedor.CodigoCargo))
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Cargo", datos_vendedor.CodigoCargo));

                    TblCargos datos_cargo = clase_cargo.Consultar(datos_vendedor.CodigoCargo);

                    if (datos_cargo == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Cargo", datos_vendedor.CodigoCargo));

                    //Validar existencia reportar a (vendedores)
                    if (string.IsNullOrWhiteSpace(datos_vendedor.CodigoSupervisor))
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Supervisor", datos_vendedor.CodigoSupervisor));

                    TblVendedores datos_supervisor = ObtenerCodigo(datos_vendedor.CodigoSupervisor).FirstOrDefault();

                    if (datos_supervisor == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Supervisor", datos_vendedor.CodigoSupervisor));

                    if (datos_supervisor.IntEstado == 0)
                        throw new ArgumentException("el Supervisor se encuentra inactivo.");

                    //Validar lista de precio entre 0 y 8
                    if (datos_vendedor.ListaPrecio > 8 || datos_vendedor.ListaPrecio < 0)
                        throw new ArgumentException("La lista de precio se encuentra fuera del rango.");

                    //Validar existencia de Referencia
                    Ctrl_Referencias clase_referencia = new Ctrl_Referencias(autenticacion);                   

                    if (string.IsNullOrWhiteSpace(datos_vendedor.CodigoReferencia))
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Referencia", datos_vendedor.CodigoReferencia));

                    TblReferencias datos_referencia = clase_referencia.Consultar(datos_vendedor.CodigoReferencia);

                    if (datos_referencia == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Referencia", datos_vendedor.CodigoReferencia));
                    
                    //Validar existencia de sucursal
                    Ctrl_Sucursales clase_sucursal = new Ctrl_Sucursales(autenticacion);
                   
                    if (string.IsNullOrWhiteSpace(datos_vendedor.CodigoSucursal))
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Sucursal", datos_vendedor.CodigoSucursal));

                    TblSucursales datos_sucursal = clase_sucursal.Consultar(datos_vendedor.CodigoSucursal);

                    if (datos_sucursal == null)
                        throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Sucursal", datos_vendedor.CodigoSucursal));

                    //Valida el estado de la sucursal
                    if (datos_sucursal.IntEstado == 0)
                        throw new ArgumentException("La sucursal se encuentra inactiva.");
                }

                return datos_vendedor;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        #endregion
    }
}


