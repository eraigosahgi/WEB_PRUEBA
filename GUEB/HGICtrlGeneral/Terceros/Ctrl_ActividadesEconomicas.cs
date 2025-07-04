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
using HGICtrlUtilidades.Recursos;
using HGICtrlGeneral.ImpuestosUnidades;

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
                                      where (item.StrIdActividadEco == StrIdActividadEco || StrIdActividadEco.Equals("*"))
                                      select item).FirstOrDefault();

                return datos_empresas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblActividadEco">objeto de base de datos</param>
        /// <returns type="ActividadEconomica">objeto de servicios</returns>
        public ActividadEconomica Convertir(TblActividadEco objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblActividadEco", "ActividadEconomica"));

                ActividadEconomica retorno = new ActividadEconomica();
                TarifaCREE tarifaCREEBD = new TarifaCREE();

                retorno.IdActividadEconomica = objeto_bd.StrIdActividadEco;
                retorno.Descripcion = objeto_bd.StrDescripcion;

                if (objeto_bd.IntTarifaCree.HasValue)
                {
                    if (objeto_bd.IntTarifaCree >= 0)
                    {
                        // valida la existencia de la tarifa CREE
                        Ctrl_TarifasCree _tarifa = new Ctrl_TarifasCree(autenticacion);
                        TblTarifasCree tarifa_cree = _tarifa.Consultar(objeto_bd.IntTarifaCree.Value);

                        if (tarifa_cree == null)
                            throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la tarifa CREE", objeto_bd.IntTarifaCree));

                        retorno.TarifaCREE = tarifaCREEBD.Convertir(tarifa_cree);
                    }
                    else
                        throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la tarifa CREE", objeto_bd.IntTarifaCree));
                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "TarifaCREE", "TarifaCREE"));

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="ActividadEconomica">objeto de servicios</param>
        /// <returns type="TblActividadEco">objeto de base de datos</returns>
        public TblActividadEco Convertir(ActividadEconomica objeto_ws)
        {
            try
            {
                TblActividadEco retorno = new TblActividadEco();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "ActividadEconomica", "TblActividadEco"));

                //objeto_ws.Validar();              
                retorno.StrIdActividadEco = objeto_ws.IdActividadEconomica;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntTarifaCree = objeto_ws.TarifaCREE.IdTarifaCREE;

                // valida la existencia de la tarifa CREE
                if (objeto_ws.TarifaCREE != null)
                {
                    if (objeto_ws.TarifaCREE.IdTarifaCREE >= 0)
                    {
                        // valida la existencia de la tarifa CREE
                        Ctrl_TarifasCree _tarifa = new Ctrl_TarifasCree(autenticacion);
                        TblTarifasCree tarifa_cree = _tarifa.Consultar(objeto_ws.TarifaCREE.IdTarifaCREE);

                        if (tarifa_cree == null)
                            throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la tarifa CREE", objeto_ws.TarifaCREE.IdTarifaCREE));

                        retorno.IntTarifaCree = objeto_ws.TarifaCREE.IdTarifaCREE;
                    }
                    else
                        throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la tarifa CREE", objeto_ws.TarifaCREE.IdTarifaCREE));
                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "TarifaCREE", "TarifaCREE"));


                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
