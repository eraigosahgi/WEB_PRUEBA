using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_TmpExtracto : BaseObject<TmpExtracto>
    {

        #region Constructores 

        public Ctrl_TmpExtracto(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TmpExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TmpExtracto Insertar(TmpExtracto objeto)
        {
            TmpExtracto objeto_retorno = null;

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
        /// Actualiza un registro existente en TmpExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TmpExtracto Actualizar(TmpExtracto objeto)
        {
            TmpExtracto objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntId);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IntId = objeto.IntId;
                objeto_retorno.IntTipoRecibo = objeto.IntTipoRecibo;
                objeto_retorno.IntRecibo = objeto.IntRecibo;
                objeto_retorno.StrBanco = objeto.StrBanco;
                objeto_retorno.StrDocumentoM = objeto.StrDocumentoM;
                objeto_retorno.StrDocumentoE = objeto.StrDocumentoE;
                objeto_retorno.IntExtracto = objeto.IntExtracto;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.IntDiferencia = objeto.IntDiferencia;
                objeto_retorno.StrDetalle = objeto.StrDetalle;
                objeto_retorno.DatFecha = objeto.DatFecha;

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
        /// Elimina un registro en TmpExtracto
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TmpExtracto Eliminar(TmpExtracto objeto)
        {
            TmpExtracto objeto_retorno = null;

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
        public List<TmpExtracto> Consultar()
        {
            var datos = (from item in context.TmpExtracto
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
                    resultado = DataSourceLoader.Load(context.TmpExtracto, loadOptions);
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
        public TmpExtracto Consultar(int codigo)
        {
            var datos = (from item in context.TmpExtracto
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IntId == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

