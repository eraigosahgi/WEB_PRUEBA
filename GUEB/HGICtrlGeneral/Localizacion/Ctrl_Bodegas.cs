using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using Newtonsoft.Json.Linq;

namespace HGICtrlGeneral.Localizacion
{
    public class Ctrl_Bodegas : BaseObject<TblBodegas>
    {
        #region Constructores 

        public Ctrl_Bodegas(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene la lista de BodegaS.
        /// </summary>
        /// <returns></returns>
        public List<TblBodegas> Consultar()
        {
            try
            {
                var datos = (from item in context.TblBodegas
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
        /// Obtiene la lista de bodegas o uno especifico por código
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns></returns>
        public List<TblBodegas> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblBodegas
                         where (item.IntIdBodega.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene los datos de la bodega por código
        /// </summary>
        /// <returns></returns>
        public TblBodegas Consultar(string IntIdBodega)
        {
            try
            {
                var datos = (from item in context.TblBodegas
                             where item.IntIdBodega.Equals(IntIdBodega)
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtener lista Bodegas
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool bodegas_activas = true)
        {
            try
            {
                if (bodegas_activas)
                {
                    // Agregar filtro para que no se retornen las inactivas
                    var internalFilter = new JArray(loadOptions.Filter);
                    JArray customFilter = new JArray(new object[] { "IntEstado", "<>", 2 });
                    JArray combinedFilter = new JArray();
                    if (loadOptions.Filter != null)
                    {
                        combinedFilter.Add(internalFilter);
                        combinedFilter.Add("and");
                    }
                    combinedFilter.Add(customFilter);
                    loadOptions.Filter = combinedFilter;

                }
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;


                try
                {
                    resultado = DataSourceLoader.Load(context.TblBodegas, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBodegas Insertar(TblBodegas objeto)
        {
            TblBodegas objeto_retorno = null;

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
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBodegas Actualizar(TblBodegas objeto)
        {
            TblBodegas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");



                objeto_retorno = Consultar(objeto.IntIdBodega);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.IntIdBodega = objeto.IntIdBodega;
                objeto_retorno.StrBodega = objeto.StrBodega;
                objeto_retorno.StrDireccion = objeto.StrDireccion;
                objeto_retorno.StrTelefono = objeto.StrTelefono;
                objeto_retorno.StrResponsable = objeto.StrResponsable;
                objeto_retorno.StrTercero = objeto.StrTercero;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.IntListaPrecio = objeto.IntListaPrecio;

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
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBodegas Eliminar(TblBodegas objeto)
        {
            TblBodegas objeto_retorno = null;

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


    }
}
