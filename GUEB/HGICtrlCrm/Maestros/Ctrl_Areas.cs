using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_Areas : BaseObject<TblAreas>
    {

        #region Constructores 

        public Ctrl_Areas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblAreas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblAreas Insertar(TblAreas objeto)
        {
            TblAreas objeto_retorno = null;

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
        /// Actualiza un registro existente en TblAreas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblAreas Actualizar(TblAreas objeto)
        {
            TblAreas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdArea);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdArea = objeto.StrIdArea;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.DatHoraInicio = objeto.DatHoraInicio;
                objeto_retorno.DatHoraFinal = objeto.DatHoraFinal;
                objeto_retorno.IntDiasLaborales = objeto.IntDiasLaborales;
                objeto_retorno.BitRecordarCitas = objeto.BitRecordarCitas;
                objeto_retorno.IntRecordarCitasAntes = objeto.IntRecordarCitasAntes;
                objeto_retorno.BitMostrarFotosAgenda = objeto.BitMostrarFotosAgenda;
                objeto_retorno.BitCargarFestivos = objeto.BitCargarFestivos;
                objeto_retorno.FotoArea = objeto_retorno.FotoArea;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblAreas ActualizarLogo(string StrIdArea, byte[] imagen)
        {

            var objeto_retorno = Consultar(StrIdArea);

            objeto_retorno.FotoArea = imagen;
            this.Edit(objeto_retorno);

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina un registro en TblAreas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblAreas Eliminar(TblAreas objeto)
        {
            TblAreas objeto_retorno = null;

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
        /// <summary>
        /// Obtiene los datos de la categoría por código.
        /// </summary>
        /// <param name="StrIdArea"></param>
        /// <returns></returns>
        public TblAreas Consultar(string StrIdArea)
        {
            var datos = (from item in context.TblAreas
                         where item.StrIdArea.Equals(StrIdArea)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        public List<TblAreas> Consultar()
        {
            var datos = (from item in context.TblAreas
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
                    resultado = DataSourceLoader.Load(context.TblAreas, loadOptions);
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

        ///// <summary>
        ///// Obtiene datos por cÃ³digo
        ///// </summary>
        ///// <param name="codigo">cÃ³digo</param>
        ///// <returns>datos</returns>
        //public TblAreas Consultar(string codigo)
        //{
        //    if (codigo == null)
        //        throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

        //    var datos = (from item in context.TblAreas
        //                     //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
        //                 where item.StrIdArea == codigo
        //                 select item).FirstOrDefault();

        //    return datos;
        //}

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// obtiene las areas por codigo de la cita
        /// </summary>
        /// <param name="codigo_cita">codigo de la cita</param>
        /// <returns>Areas por código de la cita</returns>
        public Area ObtenerAreaCita(int codigo_cita)
        {
            try
            {
                Area area = (from areas in context.TblAreas
                             join _usuarios in context.TblUsuarios on areas.StrIdArea equals _usuarios.StrArea
                             join cita in context.TblCitas on _usuarios.StrIdUsuario equals cita.StrUsuario
                             where (cita.IdCita == codigo_cita)
                             select new Area
                             {
                                 CodigoArea = areas.StrIdArea,
                                 Descripcion = areas.StrDescripcion,
                                 CargarFestivos = (areas.BitCargarFestivos.HasValue) ? areas.BitCargarFestivos.Value : false,
                                 DiasLaborales = (areas.IntDiasLaborales.HasValue) ? areas.IntDiasLaborales.Value : 0,
                                 //FotoArea = areas.FotoArea,
                                 HoraFinal = (areas.DatHoraFinal.HasValue) ? areas.DatHoraFinal.Value : new DateTime(1990, 1, 1, 00, 00, 00),
                                 HoraInicio = (areas.DatHoraInicio.HasValue) ? areas.DatHoraInicio.Value : new DateTime(1990, 1, 1, 00, 00, 00),
                                 MostrarFotosAgenda = areas.BitMostrarFotosAgenda.HasValue ? areas.BitMostrarFotosAgenda.Value : false,
                                 RecordarCita = (areas.BitRecordarCitas.HasValue) ? areas.BitRecordarCitas.Value : false,
                                 RecordarCitaAntes = (areas.IntRecordarCitasAntes.HasValue) ? areas.IntRecordarCitasAntes.Value : 0,

                             }).FirstOrDefault();
                return area;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Área por Código
        /// </summary>
        /// <param name="codigo_area">codigo_area</param>
        /// <returns>Área por Código</returns>
        public List<TblAreas> ConsultarLista(string codigo_area)
        {
            var datos = (from item in context.TblAreas
                         where (item.StrIdArea.Equals(codigo_area) || codigo_area.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Áreas por Código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Áreas por Código</returns>
        public List<Area> Obtener(string codigo)
        {
            try
            {
                List<Area> area = (from areas in context.TblAreas
                                   where (areas.StrIdArea.Equals(codigo) || codigo.Equals("*"))
                                   select new Area
                                   {
                                       CodigoArea = areas.StrIdArea,
                                       Descripcion = areas.StrDescripcion,
                                       CargarFestivos = (areas.BitCargarFestivos.HasValue) ? areas.BitCargarFestivos.Value : false,
                                       DiasLaborales = (areas.IntDiasLaborales.HasValue) ? areas.IntDiasLaborales.Value : 0,
                                       //FotoArea = areas.FotoArea,
                                       HoraFinal = (areas.DatHoraFinal.HasValue) ? areas.DatHoraFinal.Value : new DateTime(1990, 1, 1, 00, 00, 00),
                                       HoraInicio = (areas.DatHoraInicio.HasValue) ? areas.DatHoraInicio.Value : new DateTime(1990, 1, 1, 00, 00, 00),
                                       MostrarFotosAgenda = (areas.BitMostrarFotosAgenda.HasValue) ? areas.BitMostrarFotosAgenda.Value : false,
                                       RecordarCita = (areas.BitRecordarCitas.HasValue) ? areas.BitRecordarCitas.Value : false,
                                       RecordarCitaAntes = (areas.IntRecordarCitasAntes.HasValue) ? areas.IntRecordarCitasAntes.Value : 0,
                                   }).ToList();
                return area;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Áreas detalladas por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Áreas detalladas por codigo</returns>
        public List<AreaDetallada> ConsultaDetallada(string codigo)
        {
            try
            {
                Ctrl_AgendaEstados info_data = new Ctrl_AgendaEstados(autenticacion);

                List<AreaDetallada> datos = new List<AreaDetallada>();
                List<AreaEstados> estados = new List<AreaEstados>();
                List<AreaClasificacion> clasificaciones = new List<AreaClasificacion>();

                // obtener la area  detallada
                List<Area> areas = Obtener(codigo);
                AreaEstados _estados = new AreaEstados();
                AreaClasificacion _clasificacion = new AreaClasificacion();

                foreach (Area item in areas)
                {
                    // obtener el estado del area
                    List<TblAgendaEstados> estado = info_data.ObtenerPorArea(item.CodigoArea);
                    if (estado != null && estado.Count() > 0)
                    {
                        estados = (from estado_ in estado select _estados.Convertir(estado_)).ToList();
                    }

                    //obtiene la clasificacion del area
                    List<TblAgendaEstados> clasificacion = info_data.ConsultarLista(item.CodigoArea, item.CodigoArea);
                    if (clasificacion != null && clasificacion.Count() > 0)
                    {
                        clasificaciones = (from clasificacion_ in clasificacion select _clasificacion.Convertir(clasificacion_)).ToList();
                    }

                    // crear la area detallada
                    AreaDetallada area_detallada = new AreaDetallada(item, estados, clasificaciones);

                    datos.Add(area_detallada);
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
        /// Obtiene las Áreas por Código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Áreas por Código</returns>
        public Area ObtenerPorCodigo(string codigo)
        {
            try
            {
                Area area = (from areas in context.TblAreas
                                   where (areas.StrIdArea.Equals(codigo) || codigo.Equals("*"))
                                   select new Area
                                   {
                                       CodigoArea = areas.StrIdArea,
                                       Descripcion = areas.StrDescripcion,
                                       CargarFestivos = (areas.BitCargarFestivos.HasValue) ? areas.BitCargarFestivos.Value : false,
                                       DiasLaborales = (areas.IntDiasLaborales.HasValue) ? areas.IntDiasLaborales.Value : 0,
                                       //FotoArea = areas.FotoArea,
                                       HoraFinal = (areas.DatHoraFinal.HasValue) ? areas.DatHoraFinal.Value : new DateTime(1990, 1, 1, 00, 00, 00),
                                       HoraInicio = (areas.DatHoraInicio.HasValue) ? areas.DatHoraInicio.Value : new DateTime(1990, 1, 1, 00, 00, 00),
                                       MostrarFotosAgenda = (areas.BitMostrarFotosAgenda.HasValue) ? areas.BitMostrarFotosAgenda.Value : false,
                                       RecordarCita = (areas.BitRecordarCitas.HasValue) ? areas.BitRecordarCitas.Value : false,
                                       RecordarCitaAntes = (areas.IntRecordarCitasAntes.HasValue) ? areas.IntRecordarCitasAntes.Value : 0,
                                   }).FirstOrDefault();
                return area;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion 

    }
}

