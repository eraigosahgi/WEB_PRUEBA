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
    public class Ctrl_NivelEvento : BaseObject<TblNivelEvento>
    {

        #region Constructores 

        public Ctrl_NivelEvento(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblNivelEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblNivelEvento Insertar(TblNivelEvento objeto)
        {
            TblNivelEvento objeto_retorno = null;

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
        /// Actualiza un registro existente en TblNivelEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblNivelEvento Actualizar(TblNivelEvento objeto)
        {
            TblNivelEvento objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdNivel);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntIdNivel = objeto.IntIdNivel;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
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
        /// Elimina un registro en TblNivelEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblNivelEvento Eliminar(TblNivelEvento objeto)
        {
            TblNivelEvento objeto_retorno = null;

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
        public List<TblNivelEvento> Consultar()
        {
            var datos = (from item in context.TblNivelEvento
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
                    resultado = DataSourceLoader.Load(context.TblNivelEvento, loadOptions);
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
        /// Consulta lista de niveles de caso compatibles con el control de DevExtreme dxLookup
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

                resultado = DataSourceLoader.Load(context.TblNivelEvento, loadOptions);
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
        public TblNivelEvento Consultar(int codigo)
        {
            if (codigo == 0)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblNivelEvento
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IntIdNivel == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Se obtiene el Nivel de Evento por Código
        /// </summary>
        /// <param name="codigo_nivel_evento">codigo_nivel_evento</param>
        /// <returns>Nivel de Evento por Código</returns>
        public List<TblNivelEvento> ConsultarLista(string codigo_nivel_evento)
        {
            short new_nivel_evento = 0;

            short.TryParse(codigo_nivel_evento, out new_nivel_evento);


               var datos = (from item in context.TblNivelEvento
                         where (item.IntIdNivel == new_nivel_evento || codigo_nivel_evento.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el nivel de evento por el código
        /// </summary>
        /// <param name="codigo_nivel"></param>
        /// <returns>Nivel de Evento</returns>
        public NivelEvento ObtenerNivel(System.Nullable<short> codigo_nivel)
        {
            NivelEvento _nivel = (from nivel in context.TblNivelEvento
                                  where (nivel.IntIdNivel == codigo_nivel)
                                  select new NivelEvento
                                  {
                                      CodigoNivel = nivel.IntIdNivel,
                                      Descripcion = nivel.StrDescripcion,
                                      Estado = nivel.IntEstado,
                                      Visibilidad = nivel.IntVisibilidad
                                  }).FirstOrDefault();

            return _nivel;
        }

        #endregion

    }
}

