using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.Terceros;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_Vinculados : BaseObject<TblVinculados>
    {

        #region Constructores 

        public Ctrl_Vinculados(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblVinculados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblVinculados Insertar(TblVinculados objeto)
        {
            TblVinculados objeto_retorno = null;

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
        /// Actualiza un registro existente en TblVinculados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblVinculados Actualizar(TblVinculados objeto)
        {
            TblVinculados objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrDireccion == null)
                    objeto.StrDireccion = "";

                if (objeto.StrMail == null)
                    objeto.StrMail = "";

                if (objeto.StrContacto == null)
                    objeto.StrContacto = "";

                if (objeto.StrTelefono == null)
                    objeto.StrTelefono = "";

                if (objeto.StrEan == null)
                    objeto.StrEan = "";

                if (objeto.IntCupo == null)
                    objeto.IntCupo = 0;

                //Se crea lista de parámetros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTercero", objeto.StrTercero),
                    new SqlParameter("@IntIdVinculado", objeto.IntIdVinculado),
                    new SqlParameter("@StrNombre", objeto.StrNombre),
                    new SqlParameter("@StrDireccion", objeto.StrDireccion),
                    new SqlParameter("@StrZona", objeto.StrZona),
                    new SqlParameter("@StrSector", objeto.StrSector),
                    new SqlParameter("@StrBarrio", objeto.StrBarrio),
                    new SqlParameter("@StrTelefono", objeto.StrTelefono),
                    new SqlParameter("@StrVendedor", objeto.StrVendedor),
                    new SqlParameter("@IntTipoTercero", objeto.IntTipoTercero),
                    new SqlParameter("@StrContacto", objeto.StrContacto),
                    new SqlParameter("@StrEan", objeto.StrEan),
                    new SqlParameter("@IntCupo", objeto.IntCupo),
                    new SqlParameter("@StrMail", objeto.StrMail),
                    new SqlParameter("@IntEstado", objeto.IntEstado),
                    new SqlParameter("@StrBodega", objeto.StrBodega),
                };

                string sql_script = string.Format(" UPDATE TblVinculados set ")
                + "StrTercero = @StrTercero, "
                + "IntIdVinculado = @IntIdVinculado, "
                + "StrNombre = @StrNombre, "
                + "StrDireccion = @StrDireccion, "
                + "StrZona = @StrZona, "
                + "StrSector = @StrSector, "
                + "StrBarrio = @StrBarrio, "
                + "StrTelefono = @StrTelefono, "
                + "StrVendedor = @StrVendedor, "
                + "IntTipoTercero = @IntTipoTercero, "
                + "StrContacto = @StrContacto, "
                + "StrEan = @StrEan, "
                + "IntCupo = @IntCupo, "
                + "StrMail = @StrMail, "
                + "IntEstado = @IntEstado, "
                + "StrBodega = @StrBodega "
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
        /// Elimina un registro en TblVinculados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblVinculados Eliminar(Guid StrIdSeguridad)
        {
            TblVinculados objeto_retorno = null;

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
        public List<TblVinculados> Consultar()
        {
            var datos = (from item in context.TblVinculados
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblVinculados Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblVinculados
                         where item.IntIdVinculado.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public List<TblVinculados> ConsultarPorTercero(string tercero)
        {
            if (string.IsNullOrEmpty(tercero))
                throw new ApplicationException("No se encontró el tercero.");

            var datos = (from item in context.TblVinculados
                         where item.StrTercero.Equals(tercero)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, string tercero = "*")
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (tercero != "*")
                    {
                        resultado = DataSourceLoader.Load(context.TblVinculados.Where(x => x.StrTercero == tercero), loadOptions);
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblVinculados, loadOptions);
                    }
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
        public TblVinculados Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblVinculados
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Vinculado por tercero
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <param name="tercero">tercero</param>
        /// <returns>Vinculado por tercero</returns>
        public TblVinculados Obtener(string codigo, string tercero)
        {
            try
            {
                var datos_retorno = from datos in context.TblVinculados
                                    where datos.IntIdVinculado.Equals(codigo)
                                    && datos.StrTercero.Equals(tercero)
                                    select datos;

                return datos_retorno.FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Vinculados del Tercero.
        /// </summary>
        /// <param name="numero_identificacion">numero_identificacion</param>
        /// <param name="codigo_auxiliar">codigo_auxiliar</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <param name="codigo_ciudad">codigo_ciudad</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_vinculado">codigo_vinculado</param>
        /// <param name="codigo_ciudad_vinculado">codigo_ciudad_vinculado</param>
        /// <param name="codigo_vendedor_vinculado">codigo_vendedor_vinculado</param>
        /// <returns>Terceros Vinculados</returns>

        public List<TblVinculados> ObtenerVinculado(string numero_identificacion, string codigo_auxiliar, string codigo_estado, string tipo_tercero, string codigo_ciudad, string codigo_vendedor, string codigo_vinculado, string codigo_ciudad_vinculado, string codigo_vendedor_vinculado)
        {
            try
            {
                short id_estado = -1;
                short.TryParse(codigo_estado, out id_estado);

                if (!codigo_vendedor.Equals("*"))
                {
                    Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(autenticacion);

                    TblVendedores vendedor = ctrl_Vendedores.Consultar(codigo_vendedor);

                    if (vendedor != null)
                    {
                        if (vendedor.StrVendDato1.Equals("*"))
                            codigo_vendedor_vinculado = "*";
                    }
                }
                var _vinculado = (from vinculado in context.TblVinculados
                                  join tercero in context.TblTerceros on vinculado.StrTercero equals tercero.StrIdTercero
                                  where (tercero.StrIdTercero.Equals(numero_identificacion) || numero_identificacion.Equals("*"))
                                  && (tercero.IntIdentificacion.Equals(codigo_auxiliar) || codigo_auxiliar.Equals("*"))
                                  && (tercero.IntTEstado == id_estado || codigo_estado.Equals("*"))
                                  && (tercero.IntTipoTercero.Equals(tipo_tercero) || tipo_tercero.Equals("*"))
                                  && (tercero.StrCiudad.Equals(codigo_ciudad) || codigo_ciudad.Equals("*"))
                                  && (vinculado.IntIdVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*") || tercero.TblVinculados.Where(_v => _v.StrVendedor.Equals(codigo_vendedor)).Any())
                                  && (vinculado.StrVendedor.Equals(codigo_vendedor_vinculado) || codigo_vendedor_vinculado.Equals("*"))
                                  && (vinculado.StrZona.Equals(codigo_ciudad_vinculado) || codigo_ciudad_vinculado.Equals("*"))
                                  select vinculado).ToList();

                return _vinculado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Validar la existencia del Vinculado
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Existencia del Vinculado</returns>
        public bool ValidarExistenciaVinculado(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var vinculado = Consultar(codigo);

            if (vinculado != null)
                return true;
            else
                throw new ApplicationException("El vinculado no existe.");
        }

        #endregion

        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_vinculado">_vinculado</param>
        /// <returns>Objeto de servicios</returns>
        public TerceroVinculado Convertir(TblVinculados _vinculado)
        {
            try
            {
                if (_vinculado == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_vinculado", "TblVinculados"));

                TerceroVinculado vinculado = new TerceroVinculado();

                vinculado.CodigoTercero = _vinculado.StrTercero;
                vinculado.Codigo = _vinculado.IntIdVinculado;
                vinculado.Nombre = _vinculado.StrNombre;
                vinculado.Direccion = _vinculado.StrDireccion;
                vinculado.CodigoZona = _vinculado.StrZona;
                vinculado.CodigoSector = _vinculado.StrSector;
                vinculado.CodigoBarrio = _vinculado.StrBarrio;
                vinculado.Telefono = _vinculado.StrTelefono;
                vinculado.CodigoVendedor = _vinculado.StrVendedor;
                vinculado.CodigoEan = _vinculado.StrEan;
                vinculado.Contacto = _vinculado.StrContacto;
                vinculado.NombreVendedor = _vinculado.TblVendedores.StrNombre;

                return vinculado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="vinculado" type="TerceroVinculado">objeto de servicios</param>
        /// <returns type="TblVinculados">objeto de base de datos</returns>
        public TblVinculados Convertir(TerceroVinculado vinculado)
        {
            try
            {
                if (vinculado == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "vinculado", "TerceroVinculado"));

                //vinculado.Validar();

                TblVinculados tercero_vinculado = new TblVinculados();

                tercero_vinculado.StrTercero = vinculado.CodigoTercero;
                tercero_vinculado.IntIdVinculado = vinculado.Codigo;
                tercero_vinculado.StrNombre = vinculado.Nombre;
                tercero_vinculado.StrDireccion = vinculado.Direccion;
                tercero_vinculado.StrZona = vinculado.CodigoZona;
                tercero_vinculado.StrSector = vinculado.CodigoSector;
                tercero_vinculado.StrBarrio = vinculado.CodigoBarrio;
                tercero_vinculado.StrTelefono = vinculado.Telefono;
                tercero_vinculado.StrVendedor = vinculado.CodigoVendedor;
                tercero_vinculado.StrEan = vinculado.CodigoEan;
                tercero_vinculado.StrContacto = vinculado.Contacto;
                tercero_vinculado.StrBodega = !string.IsNullOrWhiteSpace(vinculado.CodigoBodega) ? vinculado.CodigoBodega : "0";
                tercero_vinculado.IntTipoTercero = !string.IsNullOrWhiteSpace(vinculado.CodigoTipoTercero) ? vinculado.CodigoTipoTercero : "0";

                return tercero_vinculado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd">objeto_bd</param>
        /// <returns>Objeto de servicios</returns>
        public TerceroVinculado ConvertirWS(TblVinculados objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblVinculados"));

                TerceroVinculado vinculado = new TerceroVinculado();

                vinculado.CodigoTercero = objeto_bd.StrTercero;
                vinculado.Codigo = objeto_bd.IntIdVinculado;
                vinculado.Nombre = objeto_bd.StrNombre;
                vinculado.Direccion = objeto_bd.StrDireccion;
                vinculado.CodigoZona = objeto_bd.StrZona;
                vinculado.CodigoSector = objeto_bd.StrSector;
                vinculado.CodigoBarrio = objeto_bd.StrBarrio;
                vinculado.Telefono = objeto_bd.StrTelefono;
                vinculado.CodigoVendedor = objeto_bd.StrVendedor;
                vinculado.CodigoEan = objeto_bd.StrEan;
                vinculado.Contacto = objeto_bd.StrContacto;
                vinculado.NombreVendedor = objeto_bd.TblVendedores.StrNombre;

                // Datos de la zona
                Ctrl_Ciudades ctrl_ciudad = new Ctrl_Ciudades(autenticacion);
                TblCiudades datos_ciudad = ctrl_ciudad.ConsultarCodigo(vinculado.CodigoZona).FirstOrDefault();

                if (datos_ciudad != null)
                    vinculado.DescripcionZona = datos_ciudad.StrDescripcion;

                // Datos del sector
                Ctrl_Sectores ctrl_sector = new Ctrl_Sectores(autenticacion);
                TblSectores datos_sector = ctrl_sector.Consultar(vinculado.CodigoSector);

                if (datos_sector != null)
                    vinculado.DescripcionSector = datos_sector.StrDescripcion;

                // Datos del barrio
                Ctrl_Barrios ctrl_barrio = new Ctrl_Barrios(autenticacion);
                TblBarrios datos_barrio = ctrl_barrio.Consultar(vinculado.CodigoBarrio);

                if (datos_barrio != null)
                    vinculado.DescripcionBarrio = datos_barrio.StrDescripcion;

                return vinculado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}

