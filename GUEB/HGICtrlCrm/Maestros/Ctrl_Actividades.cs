using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_Actividades : BaseObject<TblActividades>
    {

        #region Constructores 

        public Ctrl_Actividades(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblActividades Insertar(TblActividades objeto)
        {
            TblActividades objeto_retorno = null;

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
        /// Actualiza un registro existente en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblActividades Actualizar(TblActividades objeto)
        {
            TblActividades objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdActividad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdActividad = objeto.StrIdActividad;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntTipo = objeto.IntTipo;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.IntVisibilidad = objeto.IntVisibilidad;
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
        /// Elimina un registro en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblActividades Eliminar(TblActividades objeto)
        {
            TblActividades objeto_retorno = null;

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
        /// <param name="StrIdCaracteristica"></param>
        /// <returns></returns>
        public TblActividades Consultar(string StrIdActividad)
        {
            var datos = (from item in context.TblActividades
                         where item.StrIdActividad.Equals(StrIdActividad)
                         select item).FirstOrDefault();

            return datos;
        }



        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
		public List<TblActividades> Consultar()
        {
            var datos = (from item in context.TblActividades
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta lista de actividades por tipo
        /// </summary>
        /// <param name="tipo"></param>
        /// <returns></returns>
        public List<TblActividades> ConsultarActividadesPorTipo(string tipo)
        {

            var datos = (from actividad in context.TblActividadTipoEvento
                         where actividad.StrTipoEvento == tipo
                         select actividad).OrderBy(x => x.IntOrden).ToList();

            List<TblActividades> resultado = new List<TblActividades>();

            foreach (var item in datos)
            {
                try
                {
                    var acti = (from actividad in context.TblActividades
                                where actividad.StrIdActividad == item.StrActividad
                                && actividad.IntEstado == 1
                                select actividad).FirstOrDefault();
                    if (acti != null)
                    {
                        resultado.Add(acti);
                    }
                }
                catch (Exception)
                {
                }
            }
            return resultado;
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
                    resultado = DataSourceLoader.Load(context.TblActividades, loadOptions);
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
        public LoadResult ObtenerFiltrado(DataSourceLoadOptions loadOptions, bool oportunidad = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (oportunidad)
                    {
                        resultado = DataSourceLoader.Load(context.TblActividades.Where(x => x.IntTipo == 0 || x.IntTipo == 1), loadOptions);
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblActividades.Where(x => x.IntTipo == 0 || x.IntTipo == 2), loadOptions);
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

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// obtiene las actividades por codigo
        /// </summary>
        /// <param name="codigo_actividad">codigo_actividad</param>
        /// <returns>Actividades por codigo</returns>
        public Actividad ObtenerPorCodigo(string codigo_actividad)
        {
            try
            {
                Actividad act = new Actividad();

                if (!string.IsNullOrWhiteSpace(codigo_actividad))
                    return act.Convertir(ObtenerCodigo(codigo_actividad, "*").FirstOrDefault());

                return act;

            }
            catch (Exception excepcion)
            {

                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las actividades por codigo y/o tipo
        /// </summary>
        /// <param name="codigo_actividad">codigo_actividad</param>
        /// <param name="tipo_actividad">tipo_actividad</param>
        /// <returns>Objeto de tipo TblActividades</returns>
        public List<TblActividades> ObtenerCodigo(string codigo_actividad, string tipo_actividad)
        {
            try
            {
                //Tipo Actividad int to string 
                int tipo = -1;
                int.TryParse(tipo_actividad, out tipo);

                var actividades = (from actividad in context.TblActividades
                                   where (actividad.StrIdActividad.Equals(codigo_actividad) || codigo_actividad.Equals("*"))
                              && (actividad.IntTipo == tipo || tipo_actividad.Equals("*"))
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
        /// Obtiene la lista de actividades, teniendo en cuenta el tipo y el evento
        /// </summary>
        /// <param name="codigo_actividad">codigo_actividad</param>
        /// <param name="tipo_actividad">tipo_actividad</param>
        /// <param name="codigo_tipo">codigo_tipo</param>
        /// <returns>Lista de actividades por tipo y evento</returns>
        public List<Actividad> ObtenerPorTipo(string codigo_actividad, string tipo_actividad, string codigo_tipo)
        {
            try
            {
                char separador = ',';
                List<string> lista_tipos = Cl_Coleccion.ConvertirLista(tipo_actividad, separador);

                //Obtiene la lista de actividades por tipo
                List<Actividad> lista_actividades = (from item in context.TblActividades
                                                     where (item.StrIdActividad.Equals(codigo_actividad) || codigo_actividad.Equals("*"))
                                                     && (lista_tipos.Contains(item.IntTipo.ToString()) || tipo_actividad.Equals("*"))
                                                     select new Actividad
                                                     {
                                                         CodigoActividad = item.StrIdActividad,
                                                         Descripcion = item.StrDescripcion,
                                                         Estado = item.IntEstado,
                                                         Tipo = (item.IntTipo.HasValue) ? item.IntTipo.Value : 0,
                                                         Visibilidad = item.IntVisibilidad
                                                     }).ToList();

                //Obtiene la lista de actividades del tipo de evento
                List<Actividad> flujo_tipo = (from item in context.TblActividadTipoEvento
                                              join actividad in context.TblActividades on item.StrActividad equals actividad.StrIdActividad
                                              where (item.StrTipoEvento.Equals(codigo_tipo) || codigo_tipo.Equals("*"))
                                              select new Actividad
                                              {
                                                  CodigoActividad = item.StrActividad,
                                                  Descripcion = actividad.StrDescripcion,
                                                  Estado = actividad.IntEstado,
                                                  Tipo = (actividad.IntTipo.HasValue) ? actividad.IntTipo.Value : 0,
                                                  Visibilidad = actividad.IntVisibilidad
                                              }).ToList();


                if (flujo_tipo.Count == 0)
                    return lista_actividades;

                var ids = lista_actividades.Select(x => x.CodigoActividad).Intersect(flujo_tipo.Select(x => x.CodigoActividad));
                List<Actividad> lista_integrada = lista_actividades.Where(x => ids.Contains(x.CodigoActividad)).ToList();


                return lista_integrada;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #endregion

    }
}

