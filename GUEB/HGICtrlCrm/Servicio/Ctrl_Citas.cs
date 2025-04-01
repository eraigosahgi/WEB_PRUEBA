using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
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
    public class Ctrl_Citas : BaseObject<TblCitas>
    {

        #region Constructores 

        public Ctrl_Citas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblCitas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCitas Insertar(TblCitas objeto)
        {
            TblCitas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrVinculado == null)
                    objeto.StrVinculado = "0";

                if (objeto.StrUsuarioCreo == null)
                    objeto.StrUsuarioCreo = "admin";

                objeto.DatFechaCreo = Cl_Fecha.GetFecha();

                if (objeto.StrProducto == null)
                    objeto.StrProducto = "0";

                if (objeto.StrTercero == null)
                    objeto.StrTercero = "0";

                if (objeto.StrParametro1 == null)
                    objeto.StrParametro1 = "0";

                if (objeto.IntEvento == null)
                    objeto.IntEvento = 0;

                if (objeto.IntClasificacion == null)
                    objeto.IntClasificacion = 0;

                if (objeto.BitTodoDia == null)
                    objeto.BitTodoDia = false;

                if (objeto.BitVolverRecordar == null)
                    objeto.BitVolverRecordar = false;

                if (objeto.BitAgendar == null)
                    objeto.BitAgendar = false;

                if (objeto.BitRecordar == null)
                    objeto.BitRecordar = false;

                if (objeto.StrObservaciones == null)
                    objeto.StrObservaciones = "";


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
        /// Actualiza un registro existente en TblCitas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCitas Actualizar(TblCitas objeto)
        {
            TblCitas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdCita);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IdCita = objeto.IdCita;
                objeto_retorno.StrUsuario = objeto.StrUsuario;
                objeto_retorno.Oportunidad = objeto.Oportunidad;
                objeto_retorno.StrActividad = objeto.StrActividad;
                objeto_retorno.DatInicio = objeto.DatInicio;
                objeto_retorno.DatFinal = objeto.DatFinal;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.BitAgendar = objeto.BitAgendar;
                objeto_retorno.BitRecordar = objeto.BitRecordar;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;


                if (objeto.StrTercero != null)
                {
                    objeto_retorno.StrTercero = objeto.StrTercero;
                }

                if (objeto.StrVinculado != null)
                {
                    objeto_retorno.StrVinculado = objeto.StrVinculado;
                }

                if (objeto.StrParametro1 != null)
                {
                    objeto_retorno.StrParametro1 = objeto.StrParametro1;
                }

                if (objeto.IntEvento != null)
                {
                    objeto_retorno.IntEvento = objeto.IntEvento;
                }

                if (objeto.IntClasificacion != null)
                {
                    objeto_retorno.IntClasificacion = objeto.IntClasificacion;
                }

                if (objeto.BitTodoDia != null)
                {
                    objeto_retorno.BitTodoDia = objeto.BitTodoDia;
                }

                if (objeto.BitVolverRecordar != null)
                {
                    objeto_retorno.BitVolverRecordar = objeto.BitVolverRecordar;
                }

                if (objeto.StrProducto != null)
                {
                    objeto_retorno.StrProducto = objeto.StrProducto;
                }

                //objeto_retorno.StrUsuarioCreo = objeto.StrUsuarioCreo;
                //objeto_retorno.DatFechaCreo = objeto.DatFechaCreo;
                //objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Actualiza un registro existente en TblCitas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        /// 
        public TblCitas ActualizarNew(TblCitas objeto)
        {
            TblCitas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (objeto.StrVinculado == null)
                    objeto.StrVinculado = "0";

                if (objeto.StrUsuarioCreo == null)
                    objeto.StrUsuarioCreo = "admin";

                if (objeto.StrProducto == null)
                    objeto.StrProducto = "0";

                if (objeto.StrTercero == null)
                    objeto.StrTercero = "0";

                if (objeto.StrParametro1 == null)
                    objeto.StrParametro1 = "0";

                if (objeto.IntEvento == null)
                    objeto.IntEvento = 0;

                if (objeto.IntClasificacion == null)
                    objeto.IntClasificacion = 0;

                if (objeto.BitTodoDia == null)
                    objeto.BitTodoDia = false;

                if (objeto.BitVolverRecordar == null)
                    objeto.BitVolverRecordar = false;

                if (objeto.BitAgendar == null)
                    objeto.BitAgendar = false;

                if (objeto.BitRecordar == null)
                    objeto.BitRecordar = false;

                if (objeto.StrObservaciones == null)
                    objeto.StrObservaciones = "";


                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrUsuario", objeto.StrUsuario),
                    new SqlParameter("@StrTercero", objeto.StrTercero),
                    new SqlParameter("@StrVinculado", objeto.StrVinculado),
                    new SqlParameter("@Oportunidad", objeto.Oportunidad),
                    new SqlParameter("@StrActividad", objeto.StrActividad),
                    new SqlParameter("@StrParametro1", objeto.StrParametro1),
                    new SqlParameter("@IntEvento", objeto.IntEvento),
                    new SqlParameter("@DatInicio", objeto.DatInicio),
                    new SqlParameter("@DatFinal", objeto.DatFinal),
                    new SqlParameter("@IntEstado", objeto.IntEstado),
                    new SqlParameter("@IntClasificacion", objeto.IntClasificacion),
                    new SqlParameter("@BitAgendar", objeto.BitAgendar),
                    new SqlParameter("@BitTodoDia", objeto.BitTodoDia),
                    new SqlParameter("@BitRecordar", objeto.BitRecordar),
                    new SqlParameter("@BitVolverRecordar", objeto.BitVolverRecordar),
                    new SqlParameter("@StrObservaciones", objeto.StrObservaciones),
                    new SqlParameter("@StrUsuarioCreo", objeto.StrUsuarioCreo),
                    new SqlParameter("@DatFechaCreo", objeto.DatFechaCreo),
                    new SqlParameter("@StrProducto", objeto.StrProducto)
                };

                string sql_script = string.Format("UPDATE TblCitas set ")
                + "StrUsuario = @StrUsuario, "
                + "StrTercero = @StrTercero, "
                + "StrVinculado = @StrVinculado, "
                + "Oportunidad = @Oportunidad, "
                + "StrActividad = @StrActividad, "
                + "StrParametro1 = @StrParametro1, "
                + "IntEvento = @IntEvento, "
                + "DatInicio = @DatInicio, "
                + "DatFinal = @DatFinal, "
                + "IntEstado = @IntEstado, "
                + "IntClasificacion = @IntClasificacion, "
                + "BitAgendar = @BitAgendar, "
                + "BitTodoDia = @BitTodoDia, "
                + "BitVolverRecordar = @BitVolverRecordar, "
                + "StrObservaciones = @StrObservaciones, "
                + "StrUsuarioCreo = @StrUsuarioCreo, "
                + "DatFechaCreo = @DatFechaCreo, "
                + "StrProducto = @StrProducto "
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
        /// Elimina un registro en TblCitas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCitas Eliminar(TblCitas objeto)
        {
            TblCitas objeto_retorno = null;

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
        /// Elimina un registro en TblCitas
        /// </summary>
        /// <param name="IdSeguridad">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCitas Eliminar(Guid IdSeguridad)
        {
            TblCitas objeto_retorno = null;

            try
            {

                objeto_retorno = Consultar(IdSeguridad);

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
        public List<TblCitas> Consultar()
        {
            var datos = (from item in context.TblCitas
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos por oportunidad
        /// </summary>
        /// <returns>datos</returns>
        public List<TblCitas> Consultar(string oportunidad)
        {
            var datos = (from item in context.TblCitas
                         where item.Oportunidad.Equals(oportunidad)
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene todos los datos por oportunidad
        /// </summary>
        /// <returns>datos</returns>
        public List<TblCitas> ConsultarPorArea(string area, short muestra_usuarios, int month, int year)
        {

            context.Configuration.LazyLoadingEnabled = false;

            List<string> usuarios;

            if (muestra_usuarios == 1)
            {
                usuarios = (from item in context.TblUsuarios
                            where item.StrArea.Equals(area)
                            && item.IntEstadoUsuario != 0
                            select item).Select(x => x.StrIdUsuario).ToList();
            }
            else
            {
                usuarios = (from item in context.TblUsuarios
                            where item.StrArea.Equals(area)
                            && item.IntEstadoUsuario != 0
                            && item.StrIdUsuario == autenticacion.App_Usuario
                            select item).Select(x => x.StrIdUsuario).ToList();
            }

            DateTime fechaInicio = new DateTime(year, month, 1).AddMonths(-1).AddDays(-15);  // Un mes antes
            DateTime fechaFin = new DateTime(year, month, 1).AddMonths(1).AddDays(15);  // Un mes después

            var citas = (from cita in context.TblCitas
                         where usuarios.Contains(cita.StrUsuario)
                         && cita.DatInicio >= fechaInicio
                         && cita.DatInicio <= fechaFin
                         && cita.BitAgendar == true
                         select cita).ToList();

            return citas;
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
                    resultado = DataSourceLoader.Load(context.TblCitas, loadOptions);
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
        public TblCitas Consultar(int codigo)
        {
            var datos = (from item in context.TblCitas
                         where item.IdCita == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>datos</returns>
        public TblCitas Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCitas
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Citas de Agenda Detalladas
        /// </summary>
        /// <param name="codigo_area">codigo_area</param>
        /// <param name="usuario">usuarioparam>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="codigo_actividad">codigo_actividad</param>
        /// <param name="codigo_oportunidad">codigo_oportunidad</param>
        /// <returns>Citas de Agenda Detalladas</returns>
        public List<AgendaDetallada> ObtenerDetallada(string codigo_area, string usuario, string codigo_tercero, string codigo_estado, string codigo_actividad, string codigo_oportunidad)
        {
            try
            {
                Ctrl_Areas ctrl_Areas = new Ctrl_Areas(autenticacion);
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);
                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(autenticacion);
                Ctrl_Actividades ctrl_actividades = new Ctrl_Actividades(autenticacion);
                Ctrl_AgendaEstados ctrl_AgendaEstados = new Ctrl_AgendaEstados(autenticacion);

                if (string.IsNullOrWhiteSpace(usuario))
                    usuario = "*";
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    codigo_tercero = "*";
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    codigo_estado = "*";
                if (string.IsNullOrWhiteSpace(codigo_actividad))
                    codigo_actividad = "*";
                if (string.IsNullOrWhiteSpace(codigo_area))
                    codigo_area = "*";
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    codigo_oportunidad = "*";

                short codigoestado_new = 0;

                short.TryParse(codigo_estado, out codigoestado_new);

                List<AgendaDetallada> datos = (from _agendas in context.TblCitas
                                               join areas in context.TblUsuarios on _agendas.StrUsuario equals areas.StrIdUsuario
                                               where (areas.StrArea.Equals(codigo_area) || codigo_area.Equals("*"))
                                                 && (_agendas.StrUsuario.Equals(usuario) || usuario.Equals("*"))
                                                 && (_agendas.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                                 && (_agendas.IntEstado == codigoestado_new || codigo_estado.Equals("*"))
                                                 && (_agendas.StrActividad.Equals(codigo_actividad) || codigo_actividad.Equals("*"))
                                                 && (_agendas.Oportunidad.Equals(codigo_oportunidad) || codigo_oportunidad.Equals("*"))
                                               select _agendas).AsEnumerable().Select(_agendas => new AgendaDetallada
                                               {
                                                   CodigoAgenda = _agendas.IdCita,
                                                   Agendar = _agendas.BitAgendar.Value,
                                                   TodoDia = (_agendas.BitTodoDia.HasValue) ? _agendas.BitTodoDia.Value : false,
                                                   Recordar = (_agendas.BitRecordar.HasValue) ? _agendas.BitRecordar.Value : false,
                                                   Observaciones = _agendas.StrObservaciones,
                                                   FechaCreacion = _agendas.DatFechaCreo,
                                                   FechaInicio = _agendas.DatInicio.Value,
                                                   FechaFinal = _agendas.DatFinal.Value,
                                                   Usuario = ctrl_Usuarios.ObtenerUsuarioPorCodigo(_agendas.StrUsuario),
                                                   Tercero = ctrl_Terceros.ObtenerTercero(_agendas.StrTercero),
                                                   Area = ctrl_Areas.ObtenerAreaCita(_agendas.IdCita),
                                                   Actividad = ctrl_actividades.ObtenerPorCodigo(_agendas.StrActividad),
                                                   Oportunidad = ctrl_Oportunidades.ObtenerOportunidades(_agendas.Oportunidad),
                                                   Estado = ctrl_AgendaEstados.ObtenerEstadoPorArea(_agendas.IntEstado.ToString(), _agendas.TblUsuarios.StrArea),
                                                   Clasificacion = ctrl_AgendaEstados.ObtenerClasificacionPorArea(_agendas.IntClasificacion.ToString(), _agendas.TblUsuarios.StrArea),
                                                   UsuarioCreacion = ctrl_Usuarios.ObtenerUsuarioPorCodigo(_agendas.StrUsuarioCreo),
                                                   IdSeguridad = (_agendas.IdSeguridad != null) ? _agendas.IdSeguridad : Guid.Empty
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
        /// Obtiene el Detallado Por Código
        /// </summary>
        /// <param name="codigo_agenda">codigo_agenda</param>
        /// <returns></returns>
        public AgendaDetallada ObtenerDetallaporCodigo(int codigo_agenda)
        {

            Ctrl_Areas ctrl_Areas = new Ctrl_Areas(autenticacion);
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
            Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);
            Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(autenticacion);
            Ctrl_Actividades ctrl_Actividades = new Ctrl_Actividades(autenticacion);
            Ctrl_AgendaEstados ctrl_AgendaEstados = new Ctrl_AgendaEstados(autenticacion);

            AgendaDetallada datos = (from cita in context.TblCitas
                                     join areas in context.TblUsuarios on cita.StrUsuario equals areas.StrIdUsuario
                                     where cita.IdCita == codigo_agenda
                                     select cita).AsEnumerable().Select(cita => new AgendaDetallada
                                     {
                                         CodigoAgenda = cita.IdCita,
                                         Agendar = cita.BitAgendar.Value,
                                         TodoDia = (cita.BitTodoDia.HasValue) ? cita.BitTodoDia.Value : false,
                                         Recordar = (cita.BitRecordar.HasValue) ? cita.BitRecordar.Value : false,
                                         Observaciones = cita.StrObservaciones,
                                         FechaCreacion = cita.DatFechaCreo,
                                         FechaInicio = cita.DatInicio.Value,
                                         FechaFinal = cita.DatFinal.Value,
                                         Usuario = ctrl_Usuarios.ObtenerUsuarioPorCodigo(cita.StrUsuario),
                                         Tercero = ctrl_Terceros.ObtenerTercero(cita.StrTercero),
                                         Area = ctrl_Areas.ObtenerAreaCita(cita.IdCita),
                                         Actividad = ctrl_Actividades.ObtenerPorCodigo(cita.StrActividad),
                                         Oportunidad = ctrl_Oportunidades.ObtenerOportunidades(cita.Oportunidad),
                                         Estado = ctrl_AgendaEstados.ObtenerEstadoPorArea(cita.IntEstado.ToString(), cita.TblUsuarios.StrArea),
                                         Clasificacion = ctrl_AgendaEstados.ObtenerClasificacionPorArea(cita.IntClasificacion.ToString(), cita.TblUsuarios.StrArea),
                                         UsuarioCreacion = ctrl_Usuarios.ObtenerUsuarioPorCodigo(cita.StrUsuarioCreo),
                                         IdEvento = (cita.IntEvento == null) ? 0 : cita.IntEvento.Value,
                                         IdSeguridad = (cita.IdSeguridad != null) ? cita.IdSeguridad : Guid.Empty
                                     }).OrderBy(x => x.FechaInicio).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

