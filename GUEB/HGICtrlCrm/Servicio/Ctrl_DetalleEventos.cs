using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlCrm.Servicio;
using HGICtrlGeneral;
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


namespace HGICtrlCrm
{
    public class Ctrl_DetalleEventos : BaseObject<TblDetalleEventos>
    {

        #region Constructores 

        public Ctrl_DetalleEventos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar


        public TblDetalleEventos Guardar(TblDetalleEventos Objeto, bool completo)
        {

            try
            {

                Ctrl_Casos _ctrl_caso = new Ctrl_Casos(autenticacion);

                if (!completo)
                {
                    var sin_atender = _ctrl_caso.ConsultarSinAtender(Objeto.IntEvento);

                    if (sin_atender)
                    {
                        throw new ApplicationException("Evento sin atender");
                    }
                }

                var sin_finalizar = ConsultarSinFinalizar(Objeto.IntEvento);

                if (sin_finalizar)
                {
                    throw new ApplicationException("Evento con actividades pendientes");
                }

                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);

                var empresa = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                int consecutivoId = 0;

                // Obtener consecutivo
                consecutivoId = ConsultarUltimo();

                // Actualizar consecutivo
                Objeto.IntId = consecutivoId + 1;

                Objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                Objeto.StrActividad = empresa.TblActividadDef;
                Objeto.DatFecha = DateTime.Now;
                Objeto.StrAtendio = autenticacion.App_Usuario;

                if (completo)
                {
                    Objeto.DatFechaF = DateTime.Now;
                }

                //Guardamos registro
                TblDetalleEventos tabla = Insertar(Objeto);

                return tabla;
            }
            catch (Exception e)
            {
                throw e;
            }

        }




        /// <summary>
        /// Agrega un nuevo registro en TblDetalleEventos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDetalleEventos Insertar(TblDetalleEventos objeto)
        {
            TblDetalleEventos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                Ctrl_Casos _ctrl = new Ctrl_Casos(autenticacion);
                var evento = _ctrl.Consultar(Convert.ToInt32(objeto.IntEvento));

                if (evento == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (evento.IntEstado == "9")
                    throw new ApplicationException("Caso ya se encuentra cerrado.");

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
        /// Actualiza un registro existente en TblDetalleEventos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDetalleEventos Actualizar(TblDetalleEventos objeto)
        {
            TblDetalleEventos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntEvento);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.IntTransaccion = objeto.IntTransaccion;
                objeto_retorno.IntDocumento = objeto.IntDocumento;
                objeto_retorno.StrActividad = objeto.StrActividad;
                objeto_retorno.IdCita = objeto.IdCita;
                objeto_retorno.DatFechaF = DateTime.Now;
                objeto_retorno.StrDetalle = objeto.StrDetalle;
                objeto_retorno.IntEstadoEvento = objeto.IntEstadoEvento;
                objeto_retorno.IntNivel = objeto.IntNivel;
                objeto_retorno.StrTipoEvento = objeto.StrTipoEvento;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;
                objeto_retorno.StrUsuarioEmail = objeto.StrUsuarioEmail;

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
        /// Elimina un registro en TblDetalleEventos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDetalleEventos Eliminar(TblDetalleEventos objeto)
        {
            TblDetalleEventos objeto_retorno = null;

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
        public List<TblDetalleEventos> Consultar()
        {
            var datos = (from item in context.TblDetalleEventos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene si hay detalle sin finalizar
        /// </summary>
        /// <returns>datos</returns>
        public bool ConsultarSinFinalizar(int evento)
        {
            var datos = context.TblDetalleEventos.Any(p => p.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                        && p.IntEvento == evento && p.DatFechaF == null);

            return datos;
        }

        /// <summary>
        /// Obtiene el consecutivo
        /// </summary>
        /// <returns>Consecutivo</returns>
        public int ConsultarUltimo()
        {
            var id = (from item in context.TblDetalleEventos
                      select item).OrderByDescending(x => x.IntId).Take(1).FirstOrDefault();

            if (id != null)
            {
                return id.IntId;
            }
            else
            {
                return 0;
            }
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
                    resultado = DataSourceLoader.Load(context.TblDetalleEventos, loadOptions);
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
        public TblDetalleEventos Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblDetalleEventos
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Obtiene datos por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>datos</returns>
        public TblDetalleEventos Consultar(int codigo)
        {
            var datos = (from item in context.TblDetalleEventos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntEvento == codigo
                         && item.DatFechaF == null
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de actividad casos
        /// </summary>
        /// <param name="codigo_caso">codigo_caso</param>
        /// <param name="actividad_casos">actividad_casos</param>
        /// <returns>Lista de actividad casos</returns>
        public List<ActividadCasos> Agregar(string codigo_caso, List<ActividadCasos> actividad_casos)
        {
            try
            {
                foreach (var item in actividad_casos)
                {
                    try
                    {
                        int codigo = -1;
                        int.TryParse(codigo_caso, out codigo);

                        item.Evento = codigo;
                        TblDetalleEventos actividad_caso = Agregar(item);
                        if (actividad_caso != null)
                            // actualizar consecutivo de la cita 
                            item.Id = actividad_caso.IntId;
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                    }
                }
                return actividad_casos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el objeto a la base de datos 
        /// </summary>
        /// <param name="actividad_casos">actividad_casos</param>
        /// <returns>TblDetalleEventos</returns>
        public TblDetalleEventos Agregar(ActividadCasos actividad_casos)
        {
            try
            {
                // valida que el objeto no contenga error
                TblDetalleEventos actividad_caso = null;
                ActividadCasos new_actividad_casos = new ActividadCasos();

                if (actividad_casos.Error != null)
                    return new_actividad_casos.Convertir(actividad_casos);

                // valida los datos de la actividad del caso
                actividad_casos = Validar(actividad_casos);

                if (actividad_casos != null)
                {
                    // convertir el objeto a base de datos
                    actividad_caso = new_actividad_casos.Convertir(actividad_casos);

                    // inserta la actividad del caso en la base de datos
                    this.Add(actividad_caso);
                }

                return actividad_caso;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de actividad casos 
        /// </summary>
        /// <param name="actividad_casos">actividad_casos</param>
        /// <returns>Lista de actividad casos </returns>
        public List<ActividadCasos> Agregar(List<ActividadCasos> actividad_casos)
        {
            try
            {
                List<ActividadCasos> actividades = new List<ActividadCasos>();
                foreach (ActividadCasos item in actividad_casos)
                {

                    try
                    {
                        ActividadCasos actividad_caso = new ActividadCasos();
                        // valida los datos de la actividad
                        actividad_caso = Validar(item);

                        // convertir el objeto a base de datos
                        TblDetalleEventos actividad = actividad_caso.Convertir(actividad_caso);

                        // inserta la actividad en la base de datos
                        this.Add(actividad);
        
                        // actualiza los detalles del caso
                        if (item.Fecha != null)
                        {
                            Ctrl_Casos _caso = new Ctrl_Casos(autenticacion);                         

                            // actualiza la fecha de ultima actividad del caso
                            _caso.ActualizarFechaUltimaActividad(item.Fecha, item.Evento);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.BaseDatos, MensajeTipo.Error, MensajeAccion.creacion);
                    }
                }
                return actividad_casos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Insertar una actividad automatica en el caso que se esta actualizando
        /// </summary>
        /// <param name="caso">caso</param>
        /// <returns>Actividad Automatica</returns>
        public ActividadCasos AgregarActividadAutomatica(TblEventos caso)
        {
            ActividadCasos actividadAuto = new ActividadCasos();
            try
            {
                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = ctrl_Empresas.Consultar(Convert.ToInt16(autenticacion.App_Parametros.UsuarioCodigoEmpresa));

                //Obtiene la información de la actividad
                Ctrl_Actividades ctrl_Actividades = new Ctrl_Actividades(autenticacion);
                TblActividades actividad = ctrl_Actividades.Consultar(empresa.TblActividadDef);

                actividadAuto.Id = 0;
                actividadAuto.Atendio = autenticacion.App_Parametros.UsuarioNombre;
                actividadAuto.Detalle = actividad.StrDescripcion;
                actividadAuto.EstadoEvento = (caso.IntEstado != null) ? caso.IntEstado : string.Empty;
                actividadAuto.Evento = caso.IntIdEvento;
                actividadAuto.Nivel = (caso.IntNivel.HasValue) ? caso.IntNivel.Value : (short)0;
                actividadAuto.TipoEvento = caso.StrTipoEvento;
                actividadAuto.Fecha = Cl_Fecha.GetFecha();
                actividadAuto.Actividad = empresa.TblActividadDef;
                actividadAuto.FechaFinal = Cl_Fecha.GetFecha();
                actividadAuto.Empresa = empresa.IntIdEmpresa;
                actividadAuto.Documento = caso.IntDocumento;
                actividadAuto.Transaccion = caso.IntTransaccion;
            }
            catch (Exception excepcion)
            {
                Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                actividadAuto.Error = error;
            }

            return actividadAuto;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de actividad de caso por codigo
        /// </summary>
        /// <param name="codigo_actividad">codigo_actividad</param>
        /// <returns>Lista de actividad de caso por codigo</returns>
        public List<TblDetalleEventos> ConsultarLista(string codigo_actividad)
        {
            try
            {
                int codigo = -1;
                int.TryParse(codigo_actividad, out codigo);

                var actividades = (from actividad in context.TblDetalleEventos
                                  where (actividad.IntId == codigo || codigo_actividad.Equals("*"))
                                  select actividad).ToList();

                return actividades;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Estados por Código del estado
        /// </summary>
        /// <param name="codigo_actividad">codigo_actividad</param>
        /// <returns>Estados por Código</returns>
        public List<TblDetalleEventos> ObtenerPorActividad(string codigo_actividad)
        {
            int new_codigo_actividad = 0;
            int.TryParse(codigo_actividad, out new_codigo_actividad);

            try
            {
                var datos = (from item in context.TblDetalleEventos
                             where (item.IntId == new_codigo_actividad || codigo_actividad.Equals("*"))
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
        /// Genera la actividad del caso, y valida si debe generar una agenda
        /// </summary>
        /// <param name="datos_actividad">datos_actividad</param>
        /// <param name="datos_agenda">datos_agenda</param>
        /// <param name="tipo_actividad">tipo_actividad</param>
        /// <returns>Lista de actividades del caso</returns>
        public List<ActividadCasos> GestionarActividad(List<ActividadCasos> datos_actividad, Agenda datos_agenda, int tipo_actividad)
        {
            List<ActividadCasos> actividades_retorno = new List<ActividadCasos>();
            try
            {
                foreach (var item in datos_actividad)
                {
                    //Agenda cita
                    if (tipo_actividad == 2)
                    {
                        Ctrl_Citas clase_agenda = new Ctrl_Citas(autenticacion);                     

                        List<Agenda> list_agenda = new List<Agenda>();
                        datos_agenda.IdEvento = item.Evento;
                        list_agenda.Add(datos_agenda);

                        Agenda agenda_nueva = clase_agenda.Agregar(list_agenda).FirstOrDefault();

                        item.IdCita = agenda_nueva.CodigoAgenda;
                    }

                    List<ActividadCasos> actividades = new List<ActividadCasos>();
                    actividades.Add(item);

                    ActividadCasos actividad_nueva = Agregar(item.Evento.ToString(), actividades).FirstOrDefault();

                    if (actividad_nueva.Error != null)
                    {
                        throw new Exception(actividad_nueva.Error.Mensaje);
                    }
                    actividades_retorno.Add(actividad_nueva);

                }
                return actividades_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #region Indicadores
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de actividades
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <returns>Indicadores de actividades</returns>
        public Porcentual Indicadores(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero)
        {
            try
            {
                Porcentual indicador = new Porcentual();
                indicador.Nombre = "Actividades";

                List<PorcentualValores> actividades = (from _actividad in context.TblDetalleEventos
                                                       join caso in context.TblEventos on _actividad.IntEvento equals caso.IntIdEvento
                                                       where (_actividad.DatFecha >= fecha_inicial && _actividad.DatFecha <= fecha_final)
                                                       && (caso.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                        && (_actividad.StrAtendio.Equals(usuario) || usuario.Equals("*"))
                                                       orderby _actividad.StrActividad ascending
                                                       group _actividad by new { _actividad.StrActividad } into actividad
                                                       select new PorcentualValores
                                                       {
                                                           Codigo = actividad.FirstOrDefault().StrActividad,
                                                           Nombre = "",
                                                           Valor = actividad.Count(),
                                                           Porcentaje = 0
                                                       }).ToList();

                Ctrl_Actividades act = new Ctrl_Actividades(autenticacion);

                //sumatoria de todos los valores retornados de la consulta
                decimal total = actividades.Sum(x => Convert.ToInt32(x.Valor));

                foreach (var item in actividades)
                {
                    Actividad NombreActividad = act.ObtenerPorCodigo(item.Codigo);
                    item.Nombre = NombreActividad.Descripcion;
                    item.Porcentaje = (item.Valor / total) * 100;
                }

                indicador.Valores = actividades.ToList();

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Validar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos del objeto ActividadCasos
        /// </summary>
        /// <param name="actividad">actividad</param>
        /// <returns>ActividadCasos Validado</returns>
        public ActividadCasos Validar(ActividadCasos actividad)
        {
            Ctrl_Casos _caso = new Ctrl_Casos(autenticacion);
          
            TblEventos evento = new TblEventos();
            evento = _caso.ObtenerPorNumero(actividad.Evento.ToString()).FirstOrDefault();

            Ctrl_NivelEvento _nivel = new Ctrl_NivelEvento(autenticacion);

            // valida la existencia del caso
            if (evento == null)
                throw new ApplicationException(string.Format("El código del caso {0} no existe.", actividad.Evento));

            //Valida que la fecha de inicio no sea nula
            if (actividad.Fecha.Date == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Fecha inicial", "DateTime"));

            //Valida que la fecha final no sea nula
            if (actividad.FechaFinal == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Fecha final", "DateTime"));

            // valida que la fecha inicial sea menor a la fecha final
            if (actividad.FechaFinal < actividad.Fecha)
                throw new ApplicationException(string.Format("La fecha final {0} no puede ser menor a la fecha inicial.", actividad.FechaFinal));

            //valida la existencia del código de la actividad 
            Ctrl_Actividades _actividad = new Ctrl_Actividades(autenticacion);
            TblActividades _actividades = _actividad.Consultar(actividad.Actividad);
            if (_actividades == null)
                throw new ApplicationException(string.Format("El código de la actividad {0} no existe.", actividad.Actividad)); 

            //valida la existencia del detalle
            Ctrl_DetalleEventos actividad_caso = new Ctrl_DetalleEventos(autenticacion);
            TblDetalleEventos datos_actividad = actividad_caso.ConsultarLista(actividad.Id.ToString()).FirstOrDefault();

            if (datos_actividad != null)
                return null;

            //asigna al usuario atendió el usuario autenticado
            actividad.Atendio = autenticacion.App_Parametros.UsuarioNombre;
            actividad.IdSeguridad = Guid.NewGuid();

            return actividad;
        }

        #endregion

        #endregion

    }
}

