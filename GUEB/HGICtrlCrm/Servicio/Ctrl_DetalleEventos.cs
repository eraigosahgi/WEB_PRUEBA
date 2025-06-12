using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlCrm.Servicio;
using HGICtrlGeneral;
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

        #region Indicadores
        /// <summary>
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

        #endregion

    }
}

