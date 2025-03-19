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
    public class Ctrl_Estados : BaseObject<TblEstado>
    {

        #region Constructores 

        public Ctrl_Estados(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblEstado
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEstado Insertar(TblEstado objeto)
        {
            TblEstado objeto_retorno = null;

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
        /// Actualiza un registro existente en TblEstado
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEstado Actualizar(TblEstado objeto)
        {
            TblEstado objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdEstado);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntIdEstado = objeto.IntIdEstado;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.IntVisibilidad = objeto.IntVisibilidad;
                objeto_retorno.IntEditar = objeto.IntEditar;
                objeto_retorno.IntFecha = objeto.IntFecha;
                objeto_retorno.IntColor = objeto.IntColor;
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
        /// Elimina un registro en TblEstado
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEstado Eliminar(TblEstado objeto)
        {
            TblEstado objeto_retorno = null;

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
        public List<TblEstado> Consultar()
        {
            var datos = (from item in context.TblEstado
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
                    resultado = DataSourceLoader.Load(context.TblEstado, loadOptions);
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
        /// Consulta lista de estados de caso compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>Lista de estados de caso</returns>
        public LoadResult ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                // Declarar variable
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;

                resultado = DataSourceLoader.Load(context.TblEstado, loadOptions);
                return resultado;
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
        public TblEstado Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblEstado
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IntIdEstado == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene estado cerrado que no permite edición de casos.
        /// </summary>
        /// <returns>Datos del estado cerrado.</returns>
        public TblEstado ConsultarEstadoCerrado(string estado_evento)
        {
            var datos = (from item in context.TblEstado
                         where item.IntIdEstado == estado_evento
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Estados por Código 
        /// </summary>
        /// <param name="estado_evento"></param>
        /// <returns></returns>
        public List<TblEstado> ConsultarLista(string estado_evento)
        {
            var datos = (from item in context.TblEstado
                         where (item.IntIdEstado.Equals(estado_evento) || estado_evento.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el estado por el código
        /// </summary>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <returns>Obtiene el estado</returns>
        public Estado ObtenerEstado(string codigo_estado)
        {
            Estado _estado = (from estado in context.TblEstado
                              where estado.IntIdEstado.Equals(codigo_estado)
                              select new Estado
                              {
                                  CodigoEstado = estado.IntIdEstado,
                                  Descripcion = estado.StrDescripcion,
                                  Habilitado = estado.IntEstado,
                                  Visibilidad = estado.IntVisibilidad,
                                  Editar = estado.IntEditar
                              }).FirstOrDefault();

            return _estado;
        }

        #endregion

    }
}

