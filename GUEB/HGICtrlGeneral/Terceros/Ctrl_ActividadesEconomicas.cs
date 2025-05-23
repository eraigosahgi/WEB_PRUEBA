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
using HGIData.HGIServiciosWeb;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_ActividadesEconomicas : BaseObject<TblActividadEco>
    {

        #region Constructores 

        public Ctrl_ActividadesEconomicas(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblActividadEco Insertar(TblActividadEco objeto)
        {
            TblActividadEco objeto_retorno = null;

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


        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblActividadEco Actualizar(TblActividadEco objeto)
        {
            TblActividadEco objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");



                objeto_retorno = Consultar(objeto.StrIdActividadEco);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.Borrar = objeto.Borrar;
                objeto_retorno.DIntTarCree = objeto.DIntTarCree;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntTarifaCree = objeto.IntTarifaCree;

                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblActividadEco Eliminar(TblActividadEco objeto)
        {
            TblActividadEco objeto_retorno = null;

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

        #region Consultar
        /// <summary>
        /// Obtiene la lista de empresas.
        /// </summary>
        /// <returns></returns>
        public List<TblActividadEco> Consultar()
        {
            try
            {
                var datos = (from item in context.TblActividadEco
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de las Actividades Económicas.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblActividadEco, loadOptions);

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

        /// <summary>
        /// Obtiene los datos de la compañía por código
        /// </summary>
        /// <param name="StrNit">identificación de la empresa</param>
        /// <returns></returns>
        public TblActividadEco Consultar(string StrIdActividadEco)
        {
            try
            {
                var datos_empresas = (from item in context.TblActividadEco
                                      where item.StrIdActividadEco == StrIdActividadEco
                                      select item).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el objeto de base de datos convertido a objeto de servicios de ciudades de ActividadEconomica
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns>Objeto de base de datos convertido a objeto de servicios de ActividadEconomica</returns>
        public ActividadEconomica ConsultarObjeto(string codigo)
        {
            try
            {
                ActividadEconomica actividad_economica = new ActividadEconomica();

                if (!string.IsNullOrWhiteSpace(codigo))
                    actividad_economica = actividad_economica.Convertir(Consultar(codigo));

                return actividad_economica;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
