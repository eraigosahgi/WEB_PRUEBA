using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;


namespace HGICtrlCrm.Servicio
{
    public class Ctrl_Casos : BaseObject<TblEventos>
    {
        #region Constructores    
        public Ctrl_Casos(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos.
        /// </summary>
        /// <returns>Lista de todos los casos.</returns>
        public List<TblEventos> Consultar()
        {
            var datos = (from item in context.TblEventos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene caso por ID de seguridad.
        /// </summary>
        /// <param name="codigo">ID de seguridad del caso</param>
        /// <returns>Datos del caso.</returns>
        public TblEventos Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el registro.");

            var datos = (from item in context.TblEventos
                         where item.IdSeguridad == codigo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene caso por código.
        /// </summary>
        /// <param name="codigo">Código del caso</param>
        /// <returns>Datos del caso.</returns>
        public TblEventos Consultar(int codigo)
        {
            if (string.IsNullOrEmpty(codigo.ToString()))
                throw new ApplicationException("No se encontró el registro.");

            var datos = (from item in context.TblEventos
                         where item.IntIdEvento == codigo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene si hay detalle sin finalizar
        /// </summary>
        /// <returns>datos</returns>
        public bool ConsultarSinAtender(int evento)
        {
            var datos = context.TblEventos.Any(p => p.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                        && p.IntIdEvento == evento && p.DatFechaSol == null);

            return datos;
        }

        /// <summary>
		/// Obtiene lista de casos con o sin paginación
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns>Lista de casos</returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;

                resultado = DataSourceLoader.Load(context.TblEventos, loadOptions);
                return resultado;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene el consecutivo del último caso
        /// </summary>
        /// <returns>Consecutivo del último caso</returns>
        public int ConsultarUltimoCaso()
        {
            var caso = (from item in context.TblEventos
                        select item).OrderByDescending(x => x.IntIdEvento).Take(1).FirstOrDefault();

            if (caso != null)
            {
                return caso.IntIdEvento;
            }
            else
            {
                return 0;
            }
        }
        #endregion Consultar

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblEventos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEventos AtenderCaso(int codigo_caso)
        {
            TblEventos objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(codigo_caso);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.DatFechaSol == null)
                {
                    objeto_retorno.DatFechaSol = DateTime.Now;
                }

                if (objeto_retorno.DatFechaUltAct == null)
                {
                    objeto_retorno.DatFechaUltAct = DateTime.Now;
                }

                if (objeto_retorno.StrAtendio != autenticacion.App_Usuario)
                {
                    objeto_retorno.StrAtendio = autenticacion.App_Usuario;
                }

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }



        /// <summary>
        /// Actualiza un registro existente en TblEventos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEventos Actualizar(TblEventos objeto)
        {
            TblEventos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdEvento);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.IntEstado == "9")
                    throw new ApplicationException("Caso ya se encuentra cerrado.");


                //objeto_retorno.IntEmpresa = objeto.IntEmpresa;
                //objeto_retorno.IntIdEvento = objeto.IntIdEvento;
                //objeto_retorno.IntTransaccion = objeto.IntTransaccion;
                //objeto_retorno.IntDocumento = objeto.IntDocumento;
                //objeto_retorno.DatFecha = objeto.DatFecha;
                //objeto_retorno.StrTercero = objeto.StrTercero;
                //objeto_retorno.Oportunidad = objeto.Oportunidad;
                objeto_retorno.StrSolicito = objeto.StrSolicito;
                //objeto_retorno.StrRecibio = objeto.StrRecibio;
                //objeto_retorno.StrAtendio = objeto.StrAtendio;
                objeto_retorno.StrUsuarioAsignado = objeto.StrUsuarioAsignado;
                objeto_retorno.StrUsuarioCerro = objeto.StrUsuarioCerro;
                //objeto_retorno.DatFechaSol = objeto.DatFechaSol;
                objeto_retorno.StrReferencia = objeto.StrReferencia;
                //objeto_retorno.StrTipoEventoI = objeto.StrTipoEventoI;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrDiagnostico = objeto.StrDiagnostico;
                //objeto_retorno.DatFechaDiagnostico = objeto.DatFechaDiagnostico;
                objeto_retorno.DatFechaCerro = objeto.DatFechaCerro;
                objeto_retorno.DatFechaUltAct = DateTime.Now;
                objeto_retorno.DatFechaProy = objeto.DatFechaProy;
                objeto_retorno.DatFecha2 = objeto.DatFecha2;
                objeto_retorno.DatFecha3 = objeto.DatFecha3;
                objeto_retorno.DatFecha4 = objeto.DatFecha4;
                objeto_retorno.StrSolucion = objeto.StrSolucion;
                objeto_retorno.StrCausa = objeto.StrCausa;
                objeto_retorno.StrArea = objeto.StrArea;
                //objeto_retorno.StrTiempo = objeto.StrTiempo;
                //objeto_retorno.IntValor = objeto.IntValor;
                //objeto_retorno.IntActualizado = objeto.IntActualizado;
                objeto_retorno.IntPrioridad = objeto.IntPrioridad;
                objeto_retorno.StrTipoEvento = objeto.StrTipoEvento;
                objeto_retorno.IntNivel = objeto.IntNivel;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.StrVersion = objeto.StrVersion;
                objeto_retorno.IntReqAccion = objeto.IntReqAccion;
                objeto_retorno.IntAccion = objeto.IntAccion;
                objeto_retorno.IntSatisfaccion = objeto.IntSatisfaccion;
                objeto_retorno.IntEnvioEmail = objeto.IntEnvioEmail;
                //objeto_retorno.IntEventoOrigen = objeto.IntEventoOrigen;
                //objeto_retorno.DatFechaInicio = objeto.DatFechaInicio;
                objeto_retorno.StrParametro4 = objeto.StrParametro4;
                objeto_retorno.IntPorAvance = objeto.IntPorAvance;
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

        #region Insertar
        /// <summary>
        /// Agrega registros en TblEventos
        /// </summary>
        /// <returns>Lista de caso guardado.</returns>
		public TblEventos Insertar(TblEventos objeto)
        {
            TblEventos objeto_retorno = null;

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

        #region Eliminar
        /// <summary>
		/// Elimina registros en TblEventos
		/// </summary>
		/// <param name="objeto">Datos del registro a eliminar.</param>
		/// <returns>Datos del caso eliminado.</returns>
		public TblEventos Eliminar(TblEventos objeto)
        {
            TblEventos objeto_retorno = null;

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

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Casos de los Terceros
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <param name="area">area</param>
        /// <param name="tipo">tipo</param>
        /// <param name="nivel">nivel</param>
        /// <param name="estado">estado</param>
        /// <param name="causa">causa</param>
        /// <param name="diagnostico">diagnostico</param>
        /// <param name="Prioridad">Prioridad</param>
        /// <param name="req_accion">req_accion</param>
        /// <param name="usuario_solicito">usuario_solicito</param>
        /// <param name="usuario_recibio">usuario_recibio</param>
        /// <param name="usuario_atendio">usuario_atendio</param>
        /// <returns>Casos de los Terceros</returns>
        public List<TblEventos> ConsultarLista(string nit_tercero, string aplicativo, string area, string tipo,
        string nivel, string estado, string causa, string diagnostico, string Prioridad, int req_accion, string usuario_solicito, string usuario_recibio, string usuario_atendio)
        {
            try
            {
                short codigo_nivel = -1;
                short.TryParse(nivel, out codigo_nivel);

                short codigo_Prioridad = -1;
                short.TryParse(Prioridad, out codigo_Prioridad);

                var caso = (from casos in context.TblEventos
                            where (casos.StrTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                 && (casos.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                 && (casos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                 && (casos.StrArea.Equals(area) || area.Equals("*"))
                                 && (casos.StrTipoEvento.Equals(tipo) || tipo.Equals("*"))
                                 && (casos.IntNivel == codigo_nivel || nivel.Equals("*"))
                                 && (casos.IntEstado.Equals(estado) || estado.Equals("*"))
                                 && (casos.StrCausa.Equals(causa) || causa.Equals("*"))
                                 && (casos.StrDiagnostico.Equals(diagnostico) || diagnostico.Equals("*"))
                                 && (casos.IntPrioridad == codigo_Prioridad || Prioridad.Equals("*"))
                                 && (casos.IntReqAccion == req_accion)
                                 && (casos.StrSolicito.Equals(usuario_solicito) || usuario_solicito.Equals("*"))
                                 && (casos.StrRecibio.Equals(usuario_recibio) || usuario_recibio.Equals("*"))
                                 && (casos.StrAtendio.Equals(usuario_atendio) || usuario_atendio.Equals("*"))
                            select casos).ToList();

                return caso;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la información de los casos
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <param name="area">area</param>
        /// <param name="tipo">tipo</param>
        /// <param name="nivel">nivel</param>
        /// <param name="estado">estado</param>
        /// <param name="causa">causa</param>
        /// <param name="diagnostico">diagnostico</param>
        /// <param name="Prioridad">Prioridad</param>
        /// <param name="req_accion">req_accion</param>
        /// <param name="usuario_solicito">usuario_solicito</param>
        /// <param name="usuario_recibio">usuario_recibio</param>
        /// <param name="usuario_atendio">usuario_atendio</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="opcion_fecha">opcion_fech</param>
        /// <returns>Casos</returns>
        public List<Casos> ObtenerPorFechas(string nit_tercero, string aplicativo, string area, string tipo, string nivel, string estado, string causa, string diagnostico, string Prioridad, int req_accion, string usuario_solicito, string usuario_recibio, string usuario_atendio, DateTime fecha_inicial, DateTime fecha_final, int opcion_fecha)
        {
            try
            {
                short codigo_nivel = -1;
                short.TryParse(nivel, out codigo_nivel);

                short codigo_Prioridad = -1;
                short.TryParse(estado, out codigo_Prioridad);

                char separador = ',';

                List<string> tercero = Cl_Coleccion.ConvertirLista(nit_tercero, separador);
                List<string> tipos = Cl_Coleccion.ConvertirLista(tipo, separador);
                List<string> estados = Cl_Coleccion.ConvertirLista(estado, separador);
                List<string> usuarioAtendio = Cl_Coleccion.ConvertirLista(usuario_atendio, separador);

                Casos casos_new = new Casos();

                List<Casos> caso = (from item in context.TblEventos
                                    where (tercero.Contains(item.StrTercero) || nit_tercero.Equals("*"))
                                         && (item.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                         && (item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                         && (item.StrArea.Equals(area) || area.Equals("*"))
                                         && (tipos.Contains(item.StrTipoEvento) || tipo.Equals("*"))
                                         && (item.IntNivel == codigo_nivel || nivel.Equals("*"))
                                         && (estados.Contains(item.IntEstado.ToString()) || estado.Equals("*"))
                                         && (item.StrCausa.Equals(causa) || causa.Equals("*"))
                                         && (item.StrDiagnostico.Equals(diagnostico) || diagnostico.Equals("*"))
                                         && (item.IntPrioridad == codigo_Prioridad || Prioridad.Equals("*"))
                                         && (item.IntReqAccion == req_accion)
                                         && (item.StrSolicito.Equals(usuario_solicito) || usuario_solicito.Equals("*"))
                                         && (item.StrRecibio.Equals(usuario_recibio) || usuario_recibio.Equals("*"))
                                         && (usuarioAtendio.Contains(item.StrAtendio) || usuario_atendio.Equals("*"))
                                         &&
                                         ((opcion_fecha == 1) ? (item.DatFecha.HasValue && item.DatFecha.Value >= fecha_inicial && item.DatFecha.Value < fecha_final) :
                                          (opcion_fecha == 2) ? (item.DatFechaSol.HasValue && item.DatFechaSol.Value >= fecha_inicial && item.DatFechaSol.Value < fecha_final) :
                                          (opcion_fecha == 3) ? (item.DatFechaCerro.HasValue && item.DatFechaCerro.Value >= fecha_inicial && item.DatFechaCerro.Value < fecha_final) :
                                          (item.DatFechaUltAct.HasValue && item.DatFechaUltAct.Value >= fecha_inicial && item.DatFechaUltAct.Value < fecha_final))
                                    select item).AsEnumerable().Select(casos => new Casos
                                    {
                                        Accion = (casos.IntAccion.HasValue) ? casos.IntAccion.Value : 0,
                                        Actualizado = casos.IntActualizado,
                                        Codigo = casos.IntIdEvento,
                                        CodigoArea = casos.StrArea,
                                        CodigoCausa = casos.StrCausa,
                                        CodigoDiagnostico = casos.StrDiagnostico,
                                        CodigoEstado = (casos.IntEstado != null) ? casos.IntEstado : string.Empty,
                                        CodigoNivel = (casos.IntNivel.HasValue) ? casos.IntNivel.Value : (short)0,
                                        CodigoReferencia = casos.StrReferencia,
                                        CodigoTercero = casos.StrTercero,
                                        CodigoVersion = casos.StrVersion,
                                        Descripcion = casos.StrDescripcion,
                                        DescripcionEstado = (casos.TblEstado != null) ? casos.TblEstado.StrDescripcion : "",
                                        Documento = casos.IntDocumento,
                                        Empresa = casos.IntEmpresa,
                                        Fecha = (casos.DatFecha.HasValue) ? casos.DatFecha.Value : new DateTime(1900, 1, 1),
                                        FechaCerro = casos.DatFechaCerro,
                                        FechaDiagnostico = casos.DatFechaDiagnostico,
                                        FechaProyectada = casos.DatFechaProy,
                                        FechaSolucion = casos.DatFechaSol,
                                        FechaUltimaActividad = casos.DatFechaUltAct,
                                        Oportunidad = casos.Oportunidad,
                                        Prioridad = (casos.IntPrioridad.HasValue) ? casos.IntPrioridad.Value : (short)0,
                                        RequiereAccion = (casos.IntReqAccion.HasValue) ? casos.IntReqAccion.Value : (short)0,
                                        Satisfaccion = (casos.IntSatisfaccion.HasValue) ? casos.IntSatisfaccion.Value : (short)0,
                                        Solicito = casos.StrSolicito,
                                        Solucion = casos.StrSolucion,
                                        Tiempo = casos.StrTiempo,
                                        TipoEvento = casos.StrTipoEvento,
                                        DescripcionTipoEvento = (casos.TblTiposEvento != null) ? casos.TblTiposEvento.StrDescripcion : "",
                                        TipoEventoInicial = casos.StrTipoEventoI,
                                        Transaccion = casos.IntTransaccion,
                                        UsuarioAtendio = casos.StrAtendio,
                                        UsuarioCerro = casos.StrUsuarioCerro,
                                        UsuarioRecibio = casos.StrRecibio,
                                        Valor = casos.IntValor,
                                        IdSeguridad = (casos.IdSeguridad != null) ? casos.IdSeguridad : Guid.Empty
                                    }).ToList();

                return caso;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Casos por Número
        /// </summary>
        /// <param name="numeros_caso">numeros_caso</param>
        /// <returns>Casos por Número</returns>
        public List<TblEventos> ObtenerPorNumero(string numeros_caso)
        {
            try
            {
                int numero = 0;
                int.TryParse(numeros_caso, out numero);

                var caso = (from casos in context.TblEventos
                            where casos.IntIdEvento == numero
                            && casos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            select casos).ToList();

                return caso;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los casos por número
        /// </summary>
        /// <param name="numero_caso">numero_caso</param>
        /// <param name="tercero">tercero</param>
        /// <returns>Casos por Número</returns>
        public List<Casos> ObtenerPorNumeros(string numero_caso, string tercero)
        {
            try
            {
                Ctrl_Estados estado = new Ctrl_Estados(autenticacion);

                Ctrl_TiposEvento evento = new Ctrl_TiposEvento(autenticacion);

                int new_numero_caso = -1;
                int.TryParse(numero_caso, out new_numero_caso);

                List<Casos> datos = (from casos in context.TblEventos
                                     where (casos.IntIdEvento == new_numero_caso || numero_caso.Equals("*"))
                                          && (casos.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                          && (casos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                     select casos).AsEnumerable().Select(casos => new Casos
                                     {
                                         Accion = (casos.IntAccion.HasValue) ? casos.IntAccion.Value : 0,
                                         Actualizado = casos.IntActualizado,
                                         Codigo = casos.IntIdEvento,
                                         CodigoArea = casos.StrArea,
                                         CodigoCausa = casos.StrCausa,
                                         CodigoDiagnostico = casos.StrDiagnostico,
                                         CodigoEstado = (casos.IntEstado != null) ? casos.IntEstado : string.Empty,
                                         CodigoNivel = (casos.IntNivel.HasValue) ? casos.IntNivel.Value : (short)0,
                                         CodigoReferencia = casos.StrReferencia,
                                         CodigoTercero = casos.StrTercero,
                                         CodigoVersion = casos.StrVersion,
                                         Descripcion = casos.StrDescripcion,
                                         DescripcionEstado = estado.ObtenerEstado(casos.IntEstado).Descripcion,
                                         Documento = casos.IntDocumento,
                                         Empresa = casos.IntEmpresa,
                                         Fecha = (casos.DatFecha.HasValue) ? casos.DatFecha.Value : new DateTime(1900, 1, 1),
                                         FechaCerro = casos.DatFechaCerro,
                                         FechaDiagnostico = casos.DatFechaDiagnostico,
                                         FechaProyectada = casos.DatFechaProy,
                                         FechaSolucion = casos.DatFechaSol,
                                         FechaUltimaActividad = casos.DatFechaUltAct,
                                         Oportunidad = casos.Oportunidad,
                                         Prioridad = (casos.IntPrioridad.HasValue) ? casos.IntPrioridad.Value : (short)0,
                                         RequiereAccion = (casos.IntReqAccion.HasValue) ? casos.IntReqAccion.Value : (short)0,
                                         Satisfaccion = (casos.IntSatisfaccion.HasValue) ? casos.IntSatisfaccion.Value : (short)0,
                                         Solicito = casos.StrSolicito,
                                         Solucion = casos.StrSolucion,
                                         Tiempo = casos.StrTiempo,
                                         TipoEvento = casos.StrTipoEvento,
                                         DescripcionTipoEvento = evento.Obtener(casos.StrTipoEvento).Descripcion,
                                         TipoEventoInicial = casos.StrTipoEventoI,
                                         Transaccion = casos.IntTransaccion,
                                         UsuarioAtendio = casos.StrAtendio,
                                         UsuarioCerro = casos.StrUsuarioCerro,
                                         UsuarioRecibio = casos.StrRecibio,
                                         Valor = casos.IntValor,
                                         IdSeguridad = (casos.IdSeguridad != null) ? casos.IdSeguridad : Guid.Empty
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
        /// Obtiene los Casos de los Terceros
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <param name="area">area</param>
        /// <param name="tipo">tipo</param>
        /// <param name="nivel">nivel</param>
        /// <param name="estado">estado</param>
        /// <param name="causa">causa</param>
        /// <param name="diagnostico">diagnostico</param>
        /// <param name="Prioridad">Prioridad</param>
        /// <param name="req_accion">req_accion</param>
        /// <param name="usuario_solicito">usuario_solicito</param>
        /// <param name="usuario_recibio">usuario_recibio</param>
        /// <param name="usuario_atendio">usuario_atendio</param>
        /// <param name="numero_caso">numero_caso</param>
        /// <returns>Casos de los Terceros</returns>
        public List<CasosDetallada> ObtenerDetallado(string nit_tercero, string aplicativo, string area, string tipo,
        string nivel, string estado, string causa, string diagnostico, string Prioridad, int req_accion,
        string usuario_solicito, string usuario_recibio, string usuario_atendio, string numero_caso)
        {
            try
            {
                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);
                Ctrl_TiposEvento ctrl_TiposEvento = new Ctrl_TiposEvento(autenticacion);
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
                Ctrl_Referencias ctrl_Referencias = new Ctrl_Referencias(autenticacion);
                Ctrl_Causas ctrl_Causas = new Ctrl_Causas(autenticacion);
                Ctrl_NivelEvento ctrl_NivelEvento = new Ctrl_NivelEvento(autenticacion);
                Ctrl_Estados ctrl_Estados = new Ctrl_Estados(autenticacion);
                Ctrl_Versiones ctrl_Versiones = new Ctrl_Versiones(autenticacion);
                Ctrl_Areas ctrl_Areas = new Ctrl_Areas(autenticacion);
                Ctrl_Casos Ctrl_Casos = new Ctrl_Casos(autenticacion);
                Ctrl_Diagnosticos ctrl_Diagnosticos = new Ctrl_Diagnosticos(autenticacion);
                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(autenticacion);

                short codigo_nivel = 0;
                short.TryParse(nivel, out codigo_nivel);

                short codigo_Prioridad = 0;
                short.TryParse(estado, out codigo_Prioridad);

                int codigo_caso = 0;
                int.TryParse(numero_caso, out codigo_caso);

                List<CasosDetallada> caso = (from casos in context.TblEventos
                                             where (casos.IntIdEvento == codigo_caso || numero_caso.Equals("*"))
                                             && (casos.StrTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                                  && (casos.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                                  && (casos.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                                  && (casos.StrArea.Equals(area) || area.Equals("*"))
                                                  && (casos.StrTipoEvento.Equals(tipo) || tipo.Equals("*"))
                                                  && (casos.IntNivel == codigo_nivel)
                                                  && (casos.IntEstado.Equals(estado) || estado.Equals("*"))
                                                  && (casos.StrCausa.Equals(causa) || causa.Equals("*"))
                                                  && (casos.StrDiagnostico.Equals(diagnostico) || diagnostico.Equals("*"))
                                                  && (casos.IntPrioridad == codigo_Prioridad || Prioridad.Equals("*"))
                                                  && (casos.IntReqAccion == req_accion)
                                                  && (casos.StrSolicito.Equals(usuario_solicito) || usuario_solicito.Equals("*"))
                                                  && (casos.StrRecibio.Equals(usuario_recibio) || usuario_recibio.Equals("*"))
                                                  && (casos.StrAtendio.Equals(usuario_atendio) || usuario_atendio.Equals("*"))
                                             select casos).AsEnumerable().Select(casos => new CasosDetallada
                                             {
                                                 Codigo = casos.IntIdEvento,
                                                 Accion = (casos.IntAccion.HasValue) ? casos.IntAccion.Value : (short)0,
                                                 Actualizado = casos.IntActualizado,
                                                 Descripcion = casos.StrDescripcion,
                                                 Empresa = (Convert.ToBoolean(casos.IntEmpresa)) ? casos.IntEmpresa : (short)0,
                                                 Fecha = casos.DatFecha.Value,
                                                 FechaProyectada2 = casos.DatFecha2,
                                                 FechaCerro = casos.DatFechaCerro,
                                                 FechaDiagnostico = casos.DatFechaDiagnostico,
                                                 FechaProyectada = casos.DatFechaProy,
                                                 FechaSolucion = casos.DatFechaSol,
                                                 FechaUltimaActividad = casos.DatFechaUltAct,
                                                 Prioridad = (casos.IntPrioridad.HasValue) ? casos.IntPrioridad.Value : (short)0,
                                                 RequiereAccion = (casos.IntReqAccion.HasValue) ? casos.IntReqAccion.Value : (short)0,
                                                 Satisfaccion = (casos.IntSatisfaccion.HasValue) ? casos.IntSatisfaccion.Value : (short)0,
                                                 Solucion = casos.StrSolucion,
                                                 Solicito = casos.StrSolicito,
                                                 Tiempo = casos.StrTiempo,
                                                 Valor = casos.IntValor,
                                                 CodigoTipoEvento = ctrl_TiposEvento.Obtener(casos.StrTipoEvento),
                                                 CodigoTipoEventoInicial = ctrl_TiposEvento.Obtener(casos.StrTipoEventoI),
                                                 UsuarioAtendio = ctrl_Usuarios.ObtenerUsuarioPorCodigo(casos.StrAtendio),
                                                 UsuarioRecibio = ctrl_Usuarios.ObtenerUsuarioPorCodigo(casos.StrRecibio),
                                                 UsuarioCerro = ctrl_Usuarios.ObtenerUsuarioPorCodigo(casos.StrUsuarioCerro),
                                                 CodigoTercero = ctrl_Terceros.ObtenerTercero(casos.StrTercero),
                                                 CodigoReferencia = ctrl_Referencias.ObtenerReferencia(casos.StrReferencia),
                                                 CodigoCausa = ctrl_Causas.ObtenerCausa(casos.StrCausa),
                                                 CodigoNivel = ctrl_NivelEvento.ObtenerNivel(casos.IntNivel),
                                                 CodigoEstado = ctrl_Estados.ObtenerEstado(casos.IntEstado),
                                                 CodigoVersion = ctrl_Versiones.Obtener(casos.StrVersion),
                                                 CodigoArea = ctrl_Areas.ObtenerPorCodigo(casos.StrArea),
                                                 CodigoDiagnostico = ctrl_Diagnosticos.ObtenerCodigo(casos.StrDiagnostico),
                                                 CodigoOportunidad = ctrl_Oportunidades.ObtenerOportunidades(casos.Oportunidad),
                                                 IdSeguridad = (casos.IdSeguridad != null) ? casos.IdSeguridad : Guid.Empty
                                             }).ToList();

                foreach (CasosDetallada item in caso)
                {
                    if (item.ListaCasosDetalla == null)
                    {
                        item.ListaCasosDetalla = new List<ActividadCasosDatallada>();
                    }

                    item.ListaCasosDetalla.AddRange(Ctrl_Casos.ObtenerDetalla(item.Codigo.ToString(), item.CodigoNivel.CodigoNivel.ToString(), "*", "*"));
                }

                return caso;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Actividades de los Casos de Forma Detallada
        /// </summary>
        /// <param name="numero_caso">numero_caso</param>
        /// <param name="nivel">nivel</param>
        /// <param name="tipo">tipo"</param>
        /// <param name="actividad">actividad</param>
        /// <returns>Actividades de los Casos de Forma Detallada</returns>
        public List<ActividadCasosDatallada> ObtenerDetalla(string numero_caso, string nivel, string tipo, string actividad)
        {
            try
            {
                Ctrl_Actividades ctrl_Actividades = new Ctrl_Actividades(autenticacion);
                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);
                Ctrl_Estados ctrl_Estados = new Ctrl_Estados(autenticacion);
                Ctrl_NivelEvento ctrl_NivelEvento = new Ctrl_NivelEvento(autenticacion);
                Ctrl_TiposEvento ctrl_TiposEvento = new Ctrl_TiposEvento(autenticacion);
                Ctrl_Citas ctrl_Citas = new Ctrl_Citas(autenticacion);

                int codigo_caso = 0;
                int.TryParse(numero_caso, out codigo_caso);

                short codigo_nivel = 1;
                short.TryParse(nivel, out codigo_nivel);

                int codigo_actividad = 1;
                int.TryParse(actividad, out codigo_actividad);

                List<ActividadCasosDatallada> datos = (from item in context.TblDetalleEventos
                                                       where (item.IntEvento == codigo_caso || numero_caso.Equals("*"))
                                                       && (item.IntNivel == codigo_nivel || nivel.Equals("*"))
                                                       && (item.StrTipoEvento.Equals(tipo) || tipo.Equals("*"))
                                                       && (actividad.Equals("*") || item.IntId == codigo_actividad)
                                                       select item).AsEnumerable().Select(item => new ActividadCasosDatallada

                                                       {
                                                           Actividad = ctrl_Actividades.ObtenerPorCodigo(item.StrActividad),
                                                           Atendio = ctrl_Usuarios.ObtenerUsuarioPorCodigo(item.StrAtendio),
                                                           Detalle = item.StrDetalle,
                                                           EstadoEvento = ctrl_Estados.ObtenerEstado(item.IntEstadoEvento),
                                                           Evento = item.IntEvento,
                                                           Fecha = item.DatFecha,
                                                           FechaFinal = item.DatFechaF.HasValue ? item.DatFechaF.Value : (DateTime?)null,
                                                           Id = item.IntId,
                                                           Nivel = ctrl_NivelEvento.ObtenerNivel(item.IntNivel),
                                                           TipoEvento = ctrl_TiposEvento.Obtener(item.StrTipoEvento),
                                                           TransaccionDocumento = item.IntTransaccion,
                                                           DocumentoCaso = (item.IntDocumento != null) ? item.IntDocumento : 0,
                                                           IdCita = (item.IdCita != null) ? item.IdCita.Value : 0,
                                                           CodigoAgendaDetallada = (item.IdCita != null) ? ctrl_Citas.ObtenerDetallaporCodigo(item.IdCita.Value) : ctrl_Citas.ObtenerDetallaporCodigo(0)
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
        /// Obtiene un Caso por Id de Seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <returns>Caso por Id de Seguridad</returns>
        public CasosDetallada ObtenerDetalladoIdSeguridad(Guid id_seguridad)
        {
            try
            {
                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(autenticacion);
                Ctrl_TiposEvento ctrl_TiposEvento = new Ctrl_TiposEvento(autenticacion);
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
                Ctrl_Referencias ctrl_Referencias = new Ctrl_Referencias(autenticacion);
                Ctrl_Causas ctrl_Causas = new Ctrl_Causas(autenticacion);
                Ctrl_NivelEvento ctrl_NivelEvento = new Ctrl_NivelEvento(autenticacion);
                Ctrl_Estados ctrl_Estados = new Ctrl_Estados(autenticacion);
                Ctrl_Versiones ctrl_Versiones = new Ctrl_Versiones(autenticacion);
                Ctrl_Areas ctrl_Areas = new Ctrl_Areas(autenticacion);
                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(autenticacion);
                Ctrl_Diagnosticos ctrl_Diagnosticos = new Ctrl_Diagnosticos(autenticacion);
                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(autenticacion);

                CasosDetallada caso = (from casos in context.TblEventos
                                       where casos.IdSeguridad.Equals(id_seguridad)
                                       select casos).AsEnumerable().Select(casos => new CasosDetallada
                                       {
                                           Codigo = casos.IntIdEvento,
                                           Accion = (casos.IntAccion.HasValue) ? casos.IntAccion.Value : (short)0,
                                           Actualizado = casos.IntActualizado,
                                           Descripcion = casos.StrDescripcion,
                                           Empresa = (Convert.ToBoolean(casos.IntEmpresa)) ? casos.IntEmpresa : (short)0,
                                           Fecha = casos.DatFecha.Value,
                                           FechaProyectada2 = casos.DatFecha2,
                                           FechaCerro = casos.DatFechaCerro,
                                           FechaDiagnostico = casos.DatFechaDiagnostico,
                                           FechaProyectada = casos.DatFechaProy,
                                           FechaSolucion = casos.DatFechaSol,
                                           FechaUltimaActividad = casos.DatFechaUltAct,
                                           Prioridad = (casos.IntPrioridad.HasValue) ? casos.IntPrioridad.Value : (short)0,
                                           RequiereAccion = (casos.IntReqAccion.HasValue) ? casos.IntReqAccion.Value : (short)0,
                                           Satisfaccion = (casos.IntSatisfaccion.HasValue) ? casos.IntSatisfaccion.Value : (short)0,
                                           Solucion = casos.StrSolucion,
                                           Solicito = casos.StrSolicito,
                                           Tiempo = casos.StrTiempo,
                                           Valor = casos.IntValor,
                                           CodigoTipoEvento = ctrl_TiposEvento.Obtener(casos.StrTipoEvento),
                                           CodigoTipoEventoInicial = ctrl_TiposEvento.Obtener(casos.StrTipoEventoI),
                                           UsuarioAtendio = ctrl_Usuarios.ObtenerUsuarioPorCodigo(casos.StrAtendio),
                                           UsuarioRecibio = ctrl_Usuarios.ObtenerUsuarioPorCodigo(casos.StrRecibio),
                                           UsuarioCerro = ctrl_Usuarios.ObtenerUsuarioPorCodigo(casos.StrUsuarioCerro),
                                           CodigoTercero = ctrl_Terceros.ObtenerTercero(casos.StrTercero),
                                           CodigoReferencia = ctrl_Referencias.ObtenerReferencia(casos.StrReferencia),
                                           CodigoCausa = ctrl_Causas.ObtenerCausa(casos.StrCausa),
                                           CodigoNivel = ctrl_NivelEvento.ObtenerNivel(casos.IntNivel),
                                           CodigoEstado = ctrl_Estados.ObtenerEstado(casos.IntEstado),
                                           CodigoVersion = ctrl_Versiones.Obtener(casos.StrVersion),
                                           CodigoArea = ctrl_Areas.ObtenerPorCodigo(casos.StrArea),
                                           CodigoDiagnostico = ctrl_Diagnosticos.ObtenerCodigo(casos.StrDiagnostico),
                                           CodigoOportunidad = ctrl_Oportunidades.ObtenerOportunidades(casos.Oportunidad),
                                           IdSeguridad = (casos.IdSeguridad != null) ? casos.IdSeguridad : Guid.Empty,
                                       }).FirstOrDefault();

                if (caso.ListaCasosDetalla == null)
                {
                    caso.ListaCasosDetalla = new List<ActividadCasosDatallada>();
                }

                caso.ListaCasosDetalla.AddRange(ctrl_Casos.ObtenerDetalla(caso.Codigo.ToString(), "*", "*", "*"));

                return caso;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Indicadores  
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de los casos por tipo
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <param name="oportunidad">oportunidad</param>
        /// <returns>Indicadores de los casos por tipo</returns>           
        public Porcentual IndicadoresPorTipo(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                Porcentual indicador = new Porcentual();
                indicador.Nombre = "Casos por Tipo";

                List<PorcentualValores> casos = (from _caso in context.TblEventos
                                                 join _tipo in context.TblTiposEvento on _caso.StrTipoEvento equals _tipo.StrIdTipo
                                                 where (_caso.DatFecha >= fecha_inicial && _caso.DatFecha <= fecha_final)
                                                    && (_caso.StrRecibio.Equals(usuario) || usuario.Equals("*"))
                                                    && (_caso.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                    && (_caso.Oportunidad.Equals(oportunidad) || oportunidad.Equals("*"))
                                                 orderby _caso.StrTipoEvento ascending
                                                 group _caso by new { _caso.StrTipoEvento } into tipo_evento
                                                 select new PorcentualValores
                                                 {
                                                     Codigo = tipo_evento.FirstOrDefault().StrTipoEvento,
                                                     Nombre = "",
                                                     Valor = tipo_evento.Count(),
                                                     Porcentaje = 0
                                                 }).ToList();

                Ctrl_TiposEvento evento = new Ctrl_TiposEvento(autenticacion);

                //sumatoria de todos los valores retornados de la consulta
                decimal total = casos.Sum(x => Convert.ToInt32(x.Valor));

                foreach (var item in casos)
                {
                    TipoEvento NombreEvento = evento.Obtener(item.Codigo);
                    item.Nombre = NombreEvento.Descripcion;
                    item.Porcentaje = (item.Valor / total) * 100;
                }

                indicador.Valores = casos.ToList();

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de casos por estado
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <param name="oportunidad">oportunidad</param>
        /// <returns>Indicadores de casos por estado</returns>
        public Porcentual IndicadoresPorEstado(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                Porcentual indicador = new Porcentual();
                indicador.Nombre = "Casos por estado";

                List<PorcentualValores> casos = (from _caso in context.TblEventos
                                                 join _tipo in context.TblTiposEvento on _caso.StrTipoEvento equals _tipo.StrIdTipo
                                                 where (_caso.DatFecha >= fecha_inicial && _caso.DatFecha <= fecha_final)
                                                    && (_caso.StrRecibio.Equals(usuario) || usuario.Equals("*"))
                                                    && (_caso.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                                    && (_caso.Oportunidad.Equals(oportunidad) || oportunidad.Equals("*"))
                                                 orderby _caso.StrTipoEvento ascending
                                                 group _caso by new { _caso.IntEstado } into estado
                                                 select new PorcentualValores
                                                 {
                                                     Codigo = estado.FirstOrDefault().IntEstado.ToString(),
                                                     Nombre = "",
                                                     Valor = estado.Count(),
                                                     Porcentaje = 0
                                                 }).ToList();

                Ctrl_Estados estados = new Ctrl_Estados(autenticacion);

                //sumatoria de todos los valores retornados de la consulta
                decimal total = casos.Sum(x => Convert.ToInt32(x.Valor));


                foreach (var item in casos)
                {
                    Estado NombreEstado = estados.ObtenerEstado(item.Codigo);
                    item.Nombre = NombreEstado.Descripcion;
                    item.Porcentaje = (item.Valor / total) * 100;
                }

                indicador.Valores = casos.ToList();

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #endregion
    }
}
