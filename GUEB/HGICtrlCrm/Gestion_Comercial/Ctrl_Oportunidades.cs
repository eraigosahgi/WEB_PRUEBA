using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HGICtrlCrm
{
    public class Ctrl_Oportunidades : BaseObject<TblOportunidades>
    {

        #region Constructores 

        public Ctrl_Oportunidades(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblOportunidades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOportunidades Insertar(TblOportunidades objeto)
        {
            TblOportunidades objeto_retorno = null;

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
        /// Actualiza un registro existente en TblOportunidades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOportunidades Actualizar(TblOportunidades objeto)
        {
            TblOportunidades objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdOportunidad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IdOportunidad = objeto.IdOportunidad;
                objeto_retorno.Empresa = objeto_retorno.Empresa != null ? objeto_retorno.Empresa : autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.Nombre = objeto.Nombre;
                objeto_retorno.Direccion = objeto.Direccion;
                objeto_retorno.Telefono = objeto.Telefono;
                objeto_retorno.StrCelular = objeto.StrCelular;
                objeto_retorno.Email = objeto.Email;
                objeto_retorno.Contacto = objeto.Contacto;
                objeto_retorno.Cargo = objeto.Cargo;
                objeto_retorno.Emailcontacto = objeto.Emailcontacto;
                objeto_retorno.StrTercero = objeto.StrTercero;
                objeto_retorno.Usuario = objeto.Usuario;
                objeto_retorno.Interes = objeto.Interes;
                objeto_retorno.Fecha = objeto.Fecha;
                objeto_retorno.CierreEst = objeto.CierreEst;
                objeto_retorno.PrActual = objeto.PrActual;
                objeto_retorno.Satisfaccion = objeto.Satisfaccion;
                objeto_retorno.Fuente = objeto.Fuente;
                objeto_retorno.Vendedor = objeto.Vendedor;
                objeto_retorno.Parametro1 = objeto.Parametro1;
                objeto_retorno.Parametro2 = objeto.Parametro2;
                objeto_retorno.PrCompetidor = objeto.PrCompetidor;
                objeto_retorno.Presupuesto = objeto.Presupuesto;
                objeto_retorno.Estado = objeto.Estado;
                objeto_retorno.FechaCierre = objeto.FechaCierre;
                objeto_retorno.Resultado = objeto.Resultado;
                objeto_retorno.Causa = objeto.Causa;
                objeto_retorno.Observaciones = objeto.Observaciones;
                objeto_retorno.Contacto2 = objeto.Contacto2;
                objeto_retorno.TelContacto2 = objeto.TelContacto2;
                objeto_retorno.StrCrmParametro1 = objeto.StrCrmParametro1;
                objeto_retorno.StrCrmParametro2 = objeto.StrCrmParametro2;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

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
        /// Elimina un registro en TblOportunidades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblOportunidades Eliminar(TblOportunidades objeto)
        {
            TblOportunidades objeto_retorno = null;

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
        /// <returns>datos</returns>
        public List<TblOportunidades> Consultar()
        {
            var datos = (from item in context.TblOportunidades
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene todos los datos por usuario
        /// </summary>
        /// <returns>datos</returns>
        public List<TblOportunidades> ConsultarPorUsuario(string usuario)
        {
            var datos = (from item in context.TblOportunidades
                         where item.Usuario == usuario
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
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblOportunidades, loadOptions);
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
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult ObtenerGrid(DataSourceLoadOptions loadOptions, bool otros_usuarios)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (otros_usuarios)
                    {
                        resultado = DataSourceLoader.Load(context.TblOportunidades, loadOptions);
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblOportunidades.Where(item => item.Usuario.Equals(autenticacion.App_Usuario)), loadOptions);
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
        public TblOportunidades Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblOportunidades
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdOportunidad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de Oportunidades
        /// </summary>
        /// <param name="oportunidades">oportunidades</param>
        /// <returns>Lista de Oportunidades agregada</returns>
        public List<Oportunidades> Agregar(List<Oportunidades> oportunidades)
        {
            try
            {
                foreach (var item in oportunidades)
                {
                    try
                    {
                        // agrega la oportunidad
                        TblOportunidades tmp_oportunidad = Agregar(item);

                        // agrega las citas de la oportunidad
                        if (item.Actividades != null && item.Actividades.Any())
                        {
                                                     
                            // agrega las citas de la oportunidad
                            Ctrl_Citas _citas_oportunidad = new Ctrl_Citas(autenticacion);
                            item.Actividades = _citas_oportunidad.Agregar(item.CodigoOportunidad, item.Actividades);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.BaseDatos, MensajeTipo.Error, MensajeAccion.creacion);
                        // agrega el error en los detalles de la oportunidad
                        if (item.Actividades != null && item.Actividades.Any())
                        {
                            foreach (var itemDetalle in item.Actividades)
                            {
                                itemDetalle.Error = error;
                            }
                        }
                    }
                }
                return oportunidades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el ojeto a la base de datos
        /// </summary>
        /// <param name="oportunidades">oportunidades</param>
        /// <returns>TblOportunidades</returns>
        public TblOportunidades Agregar(Oportunidades oportunidades)
        {
            try
            {
                // valida que el objeto no contenga error
                Oportunidades new_oportunidades = new Oportunidades();
                if (oportunidades.Error != null)
                    return new_oportunidades.Convertir(oportunidades);

                // valida los datos de la oportunidad
                oportunidades = Validar(oportunidades, Crud.Insertar);

                // convertir el objeto a base de datos
                TblOportunidades _oportunidad = new_oportunidades.Convertir(oportunidades);

                // inserta la oportunidad en la base de datos
                var flag_datos = _oportunidad;
                this.Add(_oportunidad);

                return _oportunidad;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza la información base
        /// </summary>
        /// <param name="datos_actualizacion">datos_actualizacion</param>
        /// <returns>Datos actualizados</returns>
        public Oportunidades Actualizar(Oportunidades datos_actualizacion)
        {
            Oportunidades obj_oportunidad = new Oportunidades();
            try
            {
                obj_oportunidad = ObtenerOportunidades(datos_actualizacion.CodigoOportunidad);

                if (obj_oportunidad != null)
                {
                    Oportunidades new_oportunidades = new Oportunidades();

                    obj_oportunidad.Nombre = datos_actualizacion.Nombre;
                    obj_oportunidad.Telefono = datos_actualizacion.Telefono;
                    obj_oportunidad.Email = datos_actualizacion.Email;

                    obj_oportunidad = Validar(obj_oportunidad, Crud.Actualizar);

                    // convertir el objeto a base de datos
                    TblOportunidades tbl_oportunidad = new_oportunidades.Convertir(obj_oportunidad);

                    // actualiza la oportunidad en la base de datos
                    this.Edit(tbl_oportunidad);
                }

                return obj_oportunidad;
            }
            catch (Exception excepcion)
            {
                Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                obj_oportunidad.Error = error;
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.BaseDatos, MensajeTipo.Error, MensajeAccion.actualizacion);
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualizar las oportunidades
        /// </summary>
        /// <param name="oportunidades"></param>
        /// <returns>Lista de oportunidades actualizadas</returns>      
        public List<Oportunidades> Actualizar(List<Oportunidades> oportunidades)
        {
            try
            {
                List<Oportunidades> _oportunidades = new List<Oportunidades>();

                foreach (var item in oportunidades)
                {
                    try
                    {
                        Oportunidades oportunidad = new Oportunidades();
                        // valida los datos de la oportunidad
                        oportunidad = Validar(item, Crud.Actualizar);

                        // convertir el objeto a base de datos
                        TblOportunidades _oportunidad = oportunidad.Convertir(oportunidad);

                        // actualiza la oportunidad en la base de datos
                        this.Edit(_oportunidad);

                        _oportunidades.Add(oportunidad.Convertir(_oportunidad));

                        // actualiza los detalles de la oportunidad
                        if (item.Actividades != null && item.Actividades.Any())
                        {
                            Ctrl_Citas ctrl_Citas = new Ctrl_Citas(autenticacion);

                            // actualiza los detalles de la oportunidad
                            item.Actividades = ctrl_Citas.Actualizar(item.Actividades);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.BaseDatos, MensajeTipo.Error, MensajeAccion.creacion);
                        // agrega el error en los detalles de la oportunidad
                        if (item.Actividades != null && item.Actividades.Any())
                        {
                            foreach (var itemDetalle in item.Actividades)
                            {
                                itemDetalle.Error = error;
                            }
                        }
                    }
                }
                return oportunidades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de Oportunidades por codigo, nombre, email, telefono, estado, usuario,vendedor, fuente, resultado, parametro1, parametro2
        /// </summary>
        /// <param name="codigo_oportunidad">codigo</param>
        /// <param name="nombre_oportunidad">nombre</param>
        /// <param name="email_oportunidad">email</param>
        /// <param name="telefono_oportunidad">telefono</param>
        /// <param name="estado">estado</param>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor">vendedor</param>
        /// <param name="codigo_fuente">fuente</param>
        /// <param name="codigo_resultado">Resultado</param>
        /// <param name="parametro1"parametro1></param>
        /// <param name="parametro2">parametro2</param>
        /// <param name="actividad_comercia">Actividad Comercial</param>
        /// <returns>Lista de tipo TblOportunidades</returns>
        public List<TblOportunidades> ConsultarLista(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial)
        {
            try
            {
                var datos = (from item in context.TblOportunidades
                             where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                             && (item.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                             && (item.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                             && (item.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                             && (item.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                             && (item.Usuario.Contains(usuario) || usuario.Equals("*"))
                             && (item.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                             && (item.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                             && (item.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                             && (item.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                             && (item.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                             && item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             select item).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Obtiene la lista de Fecha de Oportunidades, nombre, email, telefono, estado, 
        ///  usuario,vendedor, fuente, resultado, parametro1, parametro2, actividad_comercial, fecha_inicial
        ///  fecha_final
        /// </summary>
        /// <param name="codigo_oportunidad">codigo</param>
        /// <param name="nombre_oportunidad">nombre</param>
        /// <param name="email_oportunidad">email</param>
        /// <param name="telefono_oportunidad">telefono</param>
        /// <param name="estado">estado</param>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor">vendedor</param>
        /// <param name="codigo_fuente">fuente</param>
        /// <param name="codigo_resultado">Resultado</param>
        /// <param name="parametro1"parametro1></param>
        /// <param name="parametro2">parametro2</param>
		/// <param name="actividad_comercia">Actividad Comercial</param>
        /// <param name="fecha_inicial">Fecha Inicio</param>
        /// <param name="fecha_final">Fecha Final</param>
        /// <returns>>Lista de Fecha de Fecha de Oportunidades</returns>
        public List<TblOportunidades> ConsultarFechaCreacion(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial,
            DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                var datos = (from item in context.TblOportunidades
                             where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                             && (item.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                             && (item.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                             && (item.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                             && (item.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                             && (item.Usuario.Contains(usuario) || usuario.Equals("*"))
                             && (item.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                             && (item.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                             && (item.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                             && (item.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                             && (item.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                             && item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && (item.Fecha >= fecha_inicial && item.Fecha <= fecha_final)
                             select item).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Obtiene la lista de Cierre Estimado de Oportunidades, nombre, email, telefono, estado, 
        ///  usuario,vendedor, fuente, resultado, parametro1, parametro2, actividad_comercial, fecha_inicial
        ///  fecha_final
        /// </summary>
        /// <param name="codigo_oportunidad">codigo</param>
        /// <param name="nombre_oportunidad">nombre</param>
        /// <param name="email_oportunidad">email</param>
        /// <param name="telefono_oportunidad">telefono</param>
        /// <param name="estado">estado</param>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor">vendedor</param>
        /// <param name="codigo_fuente">fuente</param>
        /// <param name="codigo_resultado">Resultado</param>
        /// <param name="parametro1"parametro1></param>
        /// <param name="parametro2">parametro2</param>
		/// <param name="actividad_comercia">Actividad Comercial</param>
        /// <param name="fecha_inicial">Fecha Inicio</param>
        /// <param name="fecha_final">Fecha Final</param>
        /// <returns>>Lista de Cierre Estimado</returns>
        public List<TblOportunidades> ConsultarCierreEstimado(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial,
            DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                var datos = (from item in context.TblOportunidades
                             where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                             && (item.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                             && (item.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                             && (item.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                             && (item.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                             && (item.Usuario.Contains(usuario) || usuario.Equals("*"))
                             && (item.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                             && (item.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                             && (item.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                             && (item.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                             && (item.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                             && item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && (item.CierreEst >= fecha_inicial && item.CierreEst <= fecha_final)
                             select item).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Obtiene la lista los Cierres de Oportunidades, nombre, email, telefono, estado, 
        ///  usuario,vendedor, fuente, resultado, parametro1, parametro2, actividad_comercial, fecha_inicial
        ///  fecha_final
        /// </summary>
        /// <param name="codigo_oportunidad">codigo</param>
        /// <param name="nombre_oportunidad">nombre</param>
        /// <param name="email_oportunidad">email</param>
        /// <param name="telefono_oportunidad">telefono</param>
        /// <param name="estado">estado</param>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor">vendedor</param>
        /// <param name="codigo_fuente">fuente</param>
        /// <param name="codigo_resultado">Resultado</param>
        /// <param name="parametro1"parametro1></param>
        /// <param name="parametro2">parametro2</param>
		/// <param name="actividad_comercia">Actividad Comercial</param>
        /// <param name="fecha_inicial">Fecha Inicio</param>
        /// <param name="fecha_final">Fecha Final</param>
        /// <returns>>Lista de Cierre </returns>
        public List<TblOportunidades> ConsultarCierre(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial,
            DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                var datos = (from item in context.TblOportunidades
                             where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                             && (item.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                             && (item.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                             && (item.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                             && (item.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                             && (item.Usuario.Contains(usuario) || usuario.Equals("*"))
                             && (item.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                             && (item.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                             && (item.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                             && (item.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                             && (item.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                             && item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && (item.CierreEst >= fecha_inicial && item.CierreEst <= fecha_final)
                             select item).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Oportunidades Detallada 
        /// </summary>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <param name="nombre_oportunidad">nombre_oportunidad</param>
        /// <param name="email_oportunidad">email_oportunidad</param>
        /// <param name="telefono_oportunidad">"telefono_oportunidad</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_fuente">codigo_fuente</param>
        /// <param name="codigo_resultado">codigo_resultado</param>
        /// <param name="parametro1">parametro1</param>
        /// <param name="parametro2">parametro2</param>
        /// <param name="actividad_comercial">actividad_comercial</param>
        /// <param name="cargar_agenda">cargar_agenda</param>
        /// <returns>Oportunidades Detallada</returns>
        public List<OportunidadesDetallada> ConsultaDetallada(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
          string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
          string codigo_resultado, string parametro1, string parametro2, string actividad_comercial, bool cargar_agenda = true)
        {
            try
            {

                #region Controladores
                Ctrl_Citas _agenda = new Ctrl_Citas(autenticacion);
                Ctrl_Competidores _competidor = new Ctrl_Competidores(autenticacion);
                Ctrl_Usuarios _usuario_oportunidad = new Ctrl_Usuarios(autenticacion);
                Ctrl_Estados _estado = new Ctrl_Estados(autenticacion);
                Ctrl_Cargos _cargo_tercero = new Ctrl_Cargos(autenticacion);
                Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
                Ctrl_Fuentes _fuente = new Ctrl_Fuentes(autenticacion);
                Ctrl_Resultados _resultado = new Ctrl_Resultados(autenticacion);
                Ctrl_Causas _causa = new Ctrl_Causas(autenticacion);
                Ctrl_Parametro1Terceros _parametro1 = new Ctrl_Parametro1Terceros(autenticacion);
                Ctrl_Parametro2Terceros _parametro2 = new Ctrl_Parametro2Terceros(autenticacion);
                Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);

                #endregion

                List<OportunidadesDetallada> datos = (from item in context.TblOportunidades
                                                      where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                                                      && (item.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                                                      && (item.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                                                      && (item.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                                                      && (item.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                                                      && (item.Usuario.Contains(usuario) || usuario.Equals("*"))
                                                      && (item.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                                                      && (item.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                                                      && (item.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                                                      && (item.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                                                      && (item.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                                                      && item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                      select item).AsEnumerable().Select(item => new OportunidadesDetallada
                                                      {
                                                          CodigoOportunidad = item.IdOportunidad,
                                                          Fecha = (item.Fecha.HasValue) ? item.Fecha.Value : new DateTime(1900, 1, 1),
                                                          FechaCierreEst = (item.CierreEst.HasValue) ? item.CierreEst.Value : new DateTime(1900, 1, 1),
                                                          FechaCierre = (item.FechaCierre.HasValue) ? item.FechaCierre.Value : new DateTime(1900, 1, 1),
                                                          Nombre = item.Nombre,
                                                          Email = item.Email,
                                                          Direccion = item.Direccion,
                                                          Telefono = item.Telefono,
                                                          Contacto = item.Contacto,
                                                          Contacto2 = item.Contacto2,
                                                          TelefonolContacto2 = item.TelContacto2,
                                                          Satisfaccion = item.Satisfaccion,
                                                          Interes = item.Interes,
                                                          Presupuesto = item.Presupuesto,
                                                          Empresa = (item.Empresa.HasValue) ? item.Empresa.Value : 0,
                                                          ProveedorActualOportunidad = _competidor.ObtenerCompetidor(string.IsNullOrEmpty(item.PrActual) ? "0" : item.PrActual),
                                                          CompetidorActualOportunidad = _competidor.ObtenerCompetidor(string.IsNullOrEmpty(item.PrCompetidor) ? "0" : item.PrCompetidor),
                                                          UsuarioOportunidad = _usuario_oportunidad.ObtenerUsuarioPorCodigo(item.Usuario),
                                                          Estado = _estado.ObtenerEstado(item.Estado != null ? item.Estado : string.Empty),
                                                          CargoTercero = _cargo_tercero.ObtenerTerceroCargo((item.Cargo != null) ? item.Cargo : "0"),
                                                          VendedorOportunidad = _vendedor.ObtenerVendedor((item.Vendedor != null) ? item.Vendedor : "0"),
                                                          Fuente = _fuente.ObtenerFuente((item.Fuente != null) ? item.Fuente : "0"),
                                                          ResultadoOportunidad = _resultado.ObtenerResultado((item.Resultado != null) ? item.Resultado : "0"),
                                                          Causa = _causa.ObtenerCausa((item.Causa != null) ? item.Causa : "0"),
                                                          Parametro1Oportunidad = _parametro1.ObtenerParametro1((item.Parametro1 != null) ? item.Parametro1 : "0"),
                                                          Parametro2Oportunidad = _parametro2.ObtenerParametro2((item.Parametro2 != null) ? item.Parametro2 : "0"),
                                                          Observaciones = item.Observaciones,
                                                          Tercero = _tercero.ObtenerTercero((item.StrTercero != null) ? item.StrTercero : "0"),
                                                          IdSeguridad = (item.IdSeguridad != null) ? item.IdSeguridad : Guid.Empty,
                                                      }).ToList();

                if (cargar_agenda)
                {
                    foreach (OportunidadesDetallada item in datos)
                    {
                        if (item.Agenda == null)
                        {
                            item.Agenda = new List<AgendaDetallada>();
                        }

                        item.Agenda.AddRange(_agenda.ObtenerDetallada("*", "*", "*", "*", "*", item.CodigoOportunidad));
                    }
                }

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la oportunidad detallada por id de seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <param name="cargar_agenda">cargar_agenda</param>
        /// <returns>Oportunidad detallada por id de seguridad</returns>
        public List<OportunidadesDetallada> ConsultaDetalladaIdSeguridad(Guid id_seguridad, bool cargar_agenda = true)
        {
            try
            {
                #region Controladores
                Ctrl_Citas _agenda = new Ctrl_Citas(autenticacion);
                Ctrl_Competidores _competidor = new Ctrl_Competidores(autenticacion);
                Ctrl_Usuarios _usuario_oportunidad = new Ctrl_Usuarios(autenticacion);
                Ctrl_Estados _estado = new Ctrl_Estados(autenticacion);
                Ctrl_Cargos _cargo_tercero = new Ctrl_Cargos(autenticacion);
                Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
                Ctrl_Fuentes _fuente = new Ctrl_Fuentes(autenticacion);
                Ctrl_Resultados _resultado = new Ctrl_Resultados(autenticacion);
                Ctrl_Causas _causa = new Ctrl_Causas(autenticacion);
                Ctrl_Parametro1Terceros _parametro1 = new Ctrl_Parametro1Terceros(autenticacion);
                Ctrl_Parametro2Terceros _parametro2 = new Ctrl_Parametro2Terceros(autenticacion);
                Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);
                #endregion

                List<OportunidadesDetallada> datos = (from item in context.TblOportunidades
                                                      where (item.IdSeguridad.Equals(id_seguridad))
                                                      && item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                      select item).AsEnumerable().Select(item => new OportunidadesDetallada
{
                                                          CodigoOportunidad = item.IdOportunidad,
                                                          Fecha = (item.Fecha.HasValue) ? item.Fecha.Value : new DateTime(1900, 1, 1),
                                                          FechaCierreEst = (item.CierreEst.HasValue) ? item.CierreEst.Value : new DateTime(1900, 1, 1),
                                                          FechaCierre = (item.FechaCierre.HasValue) ? item.FechaCierre.Value : new DateTime(1900, 1, 1),
                                                          Nombre = item.Nombre,
                                                          Email = item.Email,
                                                          Direccion = item.Direccion,
                                                          Telefono = item.Telefono,
                                                          Contacto = item.Contacto,
                                                          Contacto2 = item.Contacto2,
                                                          TelefonolContacto2 = item.TelContacto2,
                                                          Satisfaccion = item.Satisfaccion,
                                                          Interes = item.Interes,
                                                          Presupuesto = item.Presupuesto,
                                                          Empresa = (item.Empresa.HasValue) ? item.Empresa.Value : 0,
                                                          ProveedorActualOportunidad = _competidor.ObtenerCompetidor((item.PrActual != null) ? item.PrActual : "0"),
                                                          CompetidorActualOportunidad = _competidor.ObtenerCompetidor((item.PrCompetidor != null) ? item.PrCompetidor : "0"),
                                                          UsuarioOportunidad = _usuario_oportunidad.ObtenerUsuarioPorCodigo(item.Usuario),
                                                          Estado = _estado.ObtenerEstado(item.Estado != null ? item.Estado : string.Empty),
                                                          CargoTercero = _cargo_tercero.ObtenerTerceroCargo((item.Cargo != null) ? item.Cargo : "0"),
                                                          VendedorOportunidad = _vendedor.ObtenerVendedor((item.Vendedor != null) ? item.Vendedor : "0"),
                                                          Fuente = _fuente.ObtenerFuente((item.Fuente != null) ? item.Fuente : "0"),
                                                          ResultadoOportunidad = _resultado.ObtenerResultado((item.Resultado != null) ? item.Resultado : "0"),
                                                          Causa = _causa.ObtenerCausa((item.Causa != null) ? item.Causa : "0"),
                                                          Parametro1Oportunidad = _parametro1.ObtenerParametro1((item.Parametro1 != null) ? item.Parametro1 : "0"),
                                                          Parametro2Oportunidad = _parametro2.ObtenerParametro2((item.Parametro2 != null) ? item.Parametro2 : "0"),
                                                          Observaciones = item.Observaciones,
                                                          Tercero = _tercero.ObtenerTercero((item.StrTercero != null) ? item.StrTercero : "0"),
                                                          IdSeguridad = (item.IdSeguridad != null) ? item.IdSeguridad : Guid.Empty,
                                                      }).ToList();

                if (cargar_agenda)
                {
                    foreach (OportunidadesDetallada item in datos)
                    {
                        if (item.Agenda == null)
                        {
                            item.Agenda = new List<AgendaDetallada>();
                        }

                        item.Agenda.AddRange(_agenda.ObtenerDetallada("*", "*", "*", "*", "*", item.CodigoOportunidad));
                    }
                }

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de Oportunidades por Código
        /// </summary>
        /// <param name="codigo_oportunidad"></param>
        /// <returns>Lista Oportunidades por código de TblOportunidades</returns>
        public List<TblOportunidades> ConsultarPorcodigo(string codigo_oportunidad)
        {
            try
            {
                var datos = (from item in context.TblOportunidades
                             where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                             select item).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtener Oportunidades por codigo 
        /// </summary>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <returns>Oportunidades por codigo</returns>
        public Oportunidades ObtenerOportunidades(string codigo_oportunidad)
        {
            try
            {
                Oportunidades chance = new Oportunidades();
                return chance.Convertir(ConsultarOportunidades(codigo_oportunidad, "*", "*", "*", "*", "*", "*", "*", "*", "*", "*", "*").FirstOrDefault());
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la Oportunidades por codigo, nombre, email, telefono, estado,usuario,vendedor, fuente, resultado, parametro1 del tercero, codigo de la empresa
        /// </summary>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <param name="nombre_oportunidad">nombre_oportunidad</param>
        /// <param name="email_oportunidad">email_oportunidad</param>
        /// <param name="telefono_oportunidad">telefono_oportunidad</param>
        /// <param name="codigo_estado">codigo_estadoparam>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_fuente">codigo_fuenteparam>
        /// <param name="codigo_resultado">codigo_resultado</param>
        /// <param name="parametro1">parametro1</param>
        /// <param name="parametro2">parametro2</param>
        /// <param name="actividad_comercial">actividad_comercial</param>
        /// <returns></returns>
        public List<TblOportunidades> ConsultarOportunidades(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial)
        {
            try
            {
                var oportunidades = (from oportunidad in context.TblOportunidades
                                     where (oportunidad.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                                     && (oportunidad.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                                     && (oportunidad.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                                     && (oportunidad.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                                     && (oportunidad.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                                     && (oportunidad.Usuario.Contains(usuario) || usuario.Equals("*"))
                                     && (oportunidad.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                                     && (oportunidad.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                                     && (oportunidad.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                                     && (oportunidad.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                                     && (oportunidad.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                                     && (oportunidad.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                     select oportunidad).ToList();
                return oportunidades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los terceros que contengan el filtro de búsqueda en los campos de código, email o telefono.
        /// </summary>
        /// <param name="filtro_busqueda">filtro_busqueda</param>
        /// <returns>filtro de búsqueda en los campos de código, email o telefono</returns>
        public List<TblOportunidades> ConsultarFiltro(string filtro_busqueda)
        {
            if (string.IsNullOrEmpty(filtro_busqueda))
                throw new ApplicationException("No se encontró el Filtro_Busqueda.");
            try
            {

                var datos = (from item in context.TblOportunidades
                             where (item.IdOportunidad.Contains(filtro_busqueda))
                             || item.Email.Contains(filtro_busqueda)
                             || item.Telefono.Contains(filtro_busqueda) || filtro_busqueda.Equals("*")
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// obtiene la Oportunidades para listas desplegables por codigo, nombre, email, telefono, estado, usuario,
        /// vendedor, fuente, resultado, parametro1 del tercero, codigo de la empresa
        /// </summary>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <param name="nombre_oportunidad">nombre_oportunidad</param>
        /// <param name="email_oportunidad">email_oportunidad</param>
        /// <param name="telefono_oportunidad">telefono_oportunidad</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="usuario">usuario</param>
        /// <param name="codigo_vendedor"></param>
        /// <param name="codigo_fuente">codigo_fuente</param>
        /// <param name="codigo_resultado">codigo_fuente</param>
        /// <param name="parametro1">parametro1</param>
        /// <param name="parametro2">parametro2</param>
        /// <param name="actividad_comercial">actividad_comercial</param>
        /// <returns>La lista Oportunidades</returns>
        public List<OportunidadesLista> ConsultarListaOportunidades(string codigo_oportunidad, string nombre_oportunidad, string email_oportunidad,
            string telefono_oportunidad, string codigo_estado, string usuario, string codigo_vendedor, string codigo_fuente,
            string codigo_resultado, string parametro1, string parametro2, string actividad_comercial)
        {
            try
            {

                List<OportunidadesLista> datos = (from item in context.TblOportunidades
                                                  where (item.IdOportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                                                  && (item.Nombre.Contains(nombre_oportunidad) || nombre_oportunidad.Equals("*"))
                                                  && (item.Email.Contains(email_oportunidad) || email_oportunidad.Equals("*"))
                                                  && (item.Telefono.Contains(telefono_oportunidad) || telefono_oportunidad.Equals("*"))
                                                  && (item.Estado.Equals(codigo_estado) || codigo_estado.Equals("*"))
                                                  && (item.Usuario.Contains(usuario) || usuario.Equals("*"))
                                                  && (item.Vendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                                                  && (item.Fuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
                                                  && (item.Resultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
                                                  && (item.Parametro1.Equals(parametro1) || parametro1.Equals("*"))
                                                  && (item.Parametro2.Equals(parametro2) || parametro2.Equals("*"))
                                                  && (item.Empresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                                  select new OportunidadesLista
                                                  {
                                                      CodigoOportunidad = item.IdOportunidad,
                                                      Nombre = (string.IsNullOrEmpty(item.Nombre)) ? (item.Nombre) : item.IdOportunidad,
                                                      IdSeguridad = (item.IdSeguridad != null) ? item.IdSeguridad : Guid.Empty
                                                  }).ToList();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la oportunidad detallada por código
        /// </summary>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <param name="cargar_agenda">cargar_agenda</param>
        /// <returns>Oportunidad detallada por código</returns>
        public OportunidadesDetallada ObtenerDetalladaPorCodigo(string codigo_oportunidad, bool cargar_agenda)
        {
            try
            {
                OportunidadesDetallada oportunidad = new OportunidadesDetallada();

                if (!string.IsNullOrWhiteSpace(codigo_oportunidad))
                    oportunidad = ConsultaDetallada(codigo_oportunidad, "*", "*", "*", "*", "*", "*", "*", "*", "*", "*", "*", cargar_agenda).FirstOrDefault();
                //Valida si la consulta recupero información de la consulta.                

                return oportunidad;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        #region Indicadores
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de las oportunidades
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <param name="oportunidad">oportunidad</param>
        /// <returns>Indicadores de las oportunidades</returns>
        public Crecimiento Indicadores(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                Crecimiento indicador = new Crecimiento();
                indicador.Nombre = "Oportunidades";

                List<CrecimientoValores> oportunidades = (from _oportunidad in context.TblOportunidades
                                                          where (_oportunidad.Fecha >= fecha_inicial && _oportunidad.Fecha <= fecha_final)
                                                     && (_oportunidad.Usuario.Equals(usuario) || usuario.Equals("*"))
                                                     && (_oportunidad.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                     && (_oportunidad.IdOportunidad.Equals(oportunidad) || oportunidad.Equals("*"))
                                                          orderby _oportunidad.Fecha.Value ascending
                                                          group _oportunidad by new { _oportunidad.Fecha.Value.Month, _oportunidad.Fecha.Value.Year } into fecha
                                                          select fecha).AsEnumerable().Select(recaudo => new CrecimientoValores
                                                          {
                                                              Anyo = recaudo.FirstOrDefault().Fecha.Value.Year,
                                                              Mes = recaudo.FirstOrDefault().Fecha.Value.Month,
                                                              NombreMes = Cl_Fecha.MesLetras(recaudo.FirstOrDefault().Fecha.Value.Month),
                                                              Valor = recaudo.Count(),
                                                              CrecimientoIndicador = 0,
                                                              CrecimientoPorcentual = 0,
                                                              NombreCrecimiento = "Igual"
                                                          }).ToList();

                oportunidades = oportunidades.OrderBy(a => a.Anyo).ThenBy(m => m.Mes).ToList();

                indicador.Valores = new List<CrecimientoValores>();

                long diferencia_mes = Cl_Fecha.Diferencia(fecha_inicial, fecha_final, Cl_Fecha.DateInterval.Month) + 1;

                DateTime fecha_temp = fecha_inicial;

                for (int i = 0; i < diferencia_mes; i++)
                {
                    if (i >= 1)
                    {
                        fecha_temp = fecha_temp.AddMonths(1);
                    }

                    indicador.Valores.Add(new CrecimientoValores() { NombreCrecimiento = "Igual", CrecimientoIndicador = 0, CrecimientoPorcentual = 0, Valor = 0, Anyo = fecha_temp.Year, Mes = fecha_temp.Month, NombreMes = Cl_Fecha.MesLetras(fecha_temp.Month) });
                }

                CrecimientoValores indicador_anterior = null;

                if (oportunidades.Count() > 0)
                {
                    foreach (var item in indicador.Valores)
                    {
                        CrecimientoValores indicador_qry = oportunidades.Where(ind => ind.Anyo == item.Anyo && ind.Mes == item.Mes).FirstOrDefault();

                        //El indicador no es el primer item y el valor existe en el qry
                        if (indicador_anterior != null && indicador_qry != null)
                        {
                            item.CrecimientoIndicador = (indicador_anterior.Valor > 0) ? ((indicador_qry.Valor - indicador_anterior.Valor) / indicador_anterior.Valor) : 0;
                            item.Valor = indicador_qry.Valor;
                        }
                        else if (indicador_anterior != null && indicador_qry == null)
                        {
                            item.CrecimientoIndicador = (indicador_anterior.Valor > 0) ? ((item.Valor - indicador_anterior.Valor) / indicador_anterior.Valor) : 0;
                        }
                        else if (indicador_anterior == null && indicador_qry == null)
                        {
                            item.CrecimientoIndicador = 0;
                        }
                        else
                        {
                            if (indicador_qry.Valor == 0)
                                item.CrecimientoIndicador = 0;
                            else
                                item.CrecimientoIndicador = 1;

                            item.Valor = indicador_qry.Valor;
                        }

                        //Calcula el porcentaje de crecimiento
                        item.CrecimientoPorcentual = item.CrecimientoIndicador * 100;

                        if (item.CrecimientoIndicador < 0)
                            item.NombreCrecimiento = "Decrecimiento";
                        else if (item.CrecimientoIndicador > 0)
                            item.NombreCrecimiento = "Crecimiento";

                        indicador_anterior = indicador_qry;
                    }
                }

                indicador.Valores = indicador.Valores.OrderByDescending(a => a.Anyo).ThenByDescending(m => m.Mes).ToList();

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de oportunidad según el nivel de satisfacción
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <param name="oportunidad">oportunidad</param>
        /// <returns>Indicadores de oportunidad según el nivel de satisfacción</returns>
        public Porcentual IndicadoresSatisafaccion(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                Porcentual indicador = new Porcentual();
                indicador.Nombre = "Satisfacción de Oportunidades";

                var oportunidadesx = (from _oportunidad in context.TblOportunidades
                                      where (_oportunidad.Fecha >= fecha_inicial && _oportunidad.Fecha <= fecha_final)
                                 && (_oportunidad.Usuario.Equals(usuario) || usuario.Equals("*"))
                                 && (_oportunidad.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                 && (_oportunidad.IdOportunidad.Equals(oportunidad) || oportunidad.Equals("*"))
                                      orderby _oportunidad.Satisfaccion ascending
                                      select new
                                      {
                                          Valor = _oportunidad.Satisfaccion,
                                          Nombre = (_oportunidad.Satisfaccion >= 100) ? ("Exitosa") : (_oportunidad.Satisfaccion >= 0 && _oportunidad.Satisfaccion <= 40) ? ("Frío") : ((_oportunidad.Satisfaccion > 40 && _oportunidad.Satisfaccion <= 75) ? ("Tibio") : "Caliente"),
                                      }).ToList();

                int registros = oportunidadesx.Count;

                indicador.Valores = oportunidadesx.GroupBy(p => p.Nombre).Select(group => new PorcentualValores { Codigo = group.Key, Nombre = group.Key, Valor = group.Count(), Porcentaje = 0 }).ToList();

                foreach (PorcentualValores item in indicador.Valores)
                {
                    item.Porcentaje = ((item.Valor / registros) * 100);
                }

                // valida si existen o no valores para cada rango de satisfacción
                // Frío, Tibio, Caliente, Exitosa
                if (indicador.Valores.Where(_x => _x.Nombre.Equals("Frío")).Count() == 0)
                    indicador.Valores.Add(new PorcentualValores() { Codigo = "Frío", Nombre = "Frío", Porcentaje = 0, Valor = 0 });
                if (indicador.Valores.Where(_x => _x.Nombre.Equals("Tibio")).Count() == 0)
                    indicador.Valores.Add(new PorcentualValores() { Codigo = "Tibio", Nombre = "Tibio", Porcentaje = 0, Valor = 0 });
                if (indicador.Valores.Where(_x => _x.Nombre.Equals("Caliente")).Count() == 0)
                    indicador.Valores.Add(new PorcentualValores() { Codigo = "Caliente", Nombre = "Caliente", Porcentaje = 0, Valor = 0 });
                if (indicador.Valores.Where(_x => _x.Nombre.Equals("Exitosa")).Count() == 0)
                    indicador.Valores.Add(new PorcentualValores() { Codigo = "Exitosa", Nombre = "Exitosa", Porcentaje = 0, Valor = 0 });

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region validar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida las oportunidades 
        /// </summary>
        /// <param name="oportunidad">oportunidad</param>
        /// <param name="operador">operador</param>
        /// <returns>Oportunidades validadas</returns>
        public Oportunidades Validar(Oportunidades oportunidad, Crud operador)
        {
            if (operador == Crud.Actualizar)
            {
                //valida la existencia del código de la cita.
                Oportunidades new_oportunidades = new Oportunidades();
                TblOportunidades tabla = new_oportunidades.Convertir(ObtenerOportunidades(oportunidad.CodigoOportunidad));

                if (tabla == null)
                    throw new ApplicationException(string.Format("El código de la oportunidad {0} no existe.", oportunidad.CodigoOportunidad));

                if (tabla.IdSeguridad == null || tabla.IdSeguridad == Guid.Empty)
                    oportunidad.IdSeguridad = Guid.NewGuid();

                oportunidad.Fecha = tabla.Fecha.Value;
                oportunidad.Empresa = (tabla.Empresa.HasValue) ? (tabla.Empresa.Value) : -1;
                oportunidad.Usuario = tabla.Usuario;
            }

            else if (operador == Crud.Insertar)
            {
                TblOportunidades oportunidad_existente = Consultar(oportunidad.CodigoOportunidad);

                if (oportunidad_existente != null)
                    throw new ApplicationException($"El código de la oportunidad {oportunidad.CodigoOportunidad} ya existe.");

                oportunidad.IdSeguridad = Guid.NewGuid();
                oportunidad.Fecha = Cl_Fecha.GetFecha();
            }

            // Cargo
            Ctrl_Cargos ctrl_Cargo = new Ctrl_Cargos(autenticacion);
            TblCargos cargo = ctrl_Cargo.Consultar(oportunidad.Cargo);
            if (cargo == null)
                throw new ApplicationException($"El código del cargo {oportunidad.Cargo} no existe.");

            // Proveedor actual
            Ctrl_Competidores ctrl_Competidor = new Ctrl_Competidores(autenticacion);
            TblCompetidores proveedorActual = ctrl_Competidor.Consultar(oportunidad.ProveedorActual);
            if (proveedorActual == null)
                throw new ApplicationException($"El código del proveedor actual {oportunidad.ProveedorActual} no existe.");

            // Proveedor competidor
            TblCompetidores proveedor_competidor = ctrl_Competidor.Consultar(oportunidad.ProveedorCompetidor);
            if (proveedor_competidor == null)
                throw new ApplicationException($"El código del proveedor competidor {oportunidad.ProveedorCompetidor} no existe.");

            // Vendedor
            Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(autenticacion);
            TblVendedores vendedor = ctrl_Vendedores.Consultar(oportunidad.CodigoVendedor);
            if (vendedor == null)
                throw new ApplicationException($"El código del vendedor {oportunidad.CodigoVendedor} no existe.");

            // Fuente
            Ctrl_Fuentes ctrl_Fuentes = new Ctrl_Fuentes(autenticacion);
            TblFuentes fuente = ctrl_Fuentes.Consultar(oportunidad.CodigoFuente);
            if (fuente == null)
                throw new ApplicationException($"El código de la fuente {oportunidad.CodigoFuente} no existe.");

            // Parámetro 1
            Ctrl_Parametro1Terceros ctrl_Param1 = new Ctrl_Parametro1Terceros(autenticacion);
            TblTerParametro1 param1 = ctrl_Param1.Consultar(oportunidad.Parametro1);
            if (param1 == null)
                throw new ApplicationException($"El código del parámetro 1 {oportunidad.Parametro1} no existe.");

            // Parámetro 2
            Ctrl_Parametro2Terceros ctrl_Param2 = new Ctrl_Parametro2Terceros(autenticacion);
            TblTerParametro2 param2 = ctrl_Param2.Consultar(oportunidad.Parametro2);
            if (param2 == null)
                throw new ApplicationException($"El código del parámetro 2 {oportunidad.Parametro2} no existe.");

            // Causa
            Ctrl_Causas ctrl_Causas = new Ctrl_Causas(autenticacion);
            TblCausas causa = ctrl_Causas.Consultar(oportunidad.CodigoCausa);
            if (causa == null)
                throw new ApplicationException($"El código de la causa {oportunidad.CodigoCausa} no existe.");

            // Resultado
            Ctrl_Resultados ctrl_Resultados = new Ctrl_Resultados(autenticacion);
            TblResultados resultado = ctrl_Resultados.Consultar(oportunidad.Resultado);
            if (resultado == null)
                throw new ApplicationException($"El código del resultado {oportunidad.Resultado} no existe.");

            // Estado
            Ctrl_Estados ctrl_Estados = new Ctrl_Estados(autenticacion);
            TblEstado estado = ctrl_Estados.Consultar(oportunidad.CodigoEstado);
            if (estado == null)
                throw new ApplicationException($"El código del estado {oportunidad.CodigoEstado} no existe.");

            //asigna el código de la la empresa autenticado a la empresa de la oportunidad 
            oportunidad.Empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            // Tercero
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
            TblTerceros tercero = ctrl_Terceros.Consultar(oportunidad.CodigoTercero);
            if (tercero == null)
                throw new ApplicationException($"El código del tercero {oportunidad.CodigoTercero} no existe.");

            return oportunidad;
        }

        #endregion


        #endregion
    }
}

