using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb.Objetos.CRM;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_ReferenciaLinea : BaseObject<TblReferenciaLinea>
    {

        #region Constructores 

        public Ctrl_ReferenciaLinea(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblReferenciaLinea
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciaLinea Insertar(TblReferenciaLinea objeto)
        {
            TblReferenciaLinea objeto_retorno = null;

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
        /// Actualiza un registro existente en TblReferenciaLinea
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciaLinea Actualizar(TblReferenciaLinea objeto)
        {
            TblReferenciaLinea objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdReferenciaLinea);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdReferenciaLinea = objeto.StrIdReferenciaLinea;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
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
        /// Elimina un registro en TblReferenciaLinea
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciaLinea Eliminar(TblReferenciaLinea objeto)
        {
            TblReferenciaLinea objeto_retorno = null;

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
        public List<TblReferenciaLinea> Consultar()
        {
            var datos = (from item in context.TblReferenciaLinea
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
                    resultado = DataSourceLoader.Load(context.TblReferenciaLinea, loadOptions);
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
        public TblReferenciaLinea Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblReferenciaLinea
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.StrIdReferenciaLinea == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene todos los datos de Linea de Referencia
        /// </summary>
        /// <param name="codigo_linea_referencia">codigo_linea_referencia</param>
        /// <returns>Lista linea de referencia</returns>
        public List<TblReferenciaLinea> ConsultarLista(string codigo_linea_referencia)
        {
            var datos = (from item in context.TblReferenciaLinea
                         where (item.StrIdReferenciaLinea.Equals(codigo_linea_referencia) || codigo_linea_referencia.Equals("*"))
                         && (item.StrIdReferenciaLinea.Equals(codigo_linea_referencia) || codigo_linea_referencia.Equals("*"))
                         select item).ToList();
            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el codigo linea referencia por codigo
        /// </summary>
        /// <param name="codigo_linea">codigo_linea</param>
        /// <returns>Codigo linea referencia por codigo</returns>
        public LineasReferencia Obtener(string codigo_linea)
        {
            try
            {
                LineasReferencia lineas = (from linea in context.TblReferenciaLinea
                                           where (linea.StrIdReferenciaLinea.Equals(codigo_linea) || codigo_linea.Equals("*"))
                                           select new LineasReferencia
                                           {
                                               CodigoLineaReferencia = linea.StrIdReferenciaLinea,
                                               Descripcion = linea.StrDescripcion
                                           }).FirstOrDefault();
                return lineas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}

