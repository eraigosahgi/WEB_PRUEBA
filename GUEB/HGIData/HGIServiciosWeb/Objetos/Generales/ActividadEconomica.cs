using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadEconomica
    {
        public string IdActividadEconomica { get; set; }
        public string Descripcion { get; set; }
        public TarifaCREE TarifaCREE { get; set; }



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

                retorno.IdActividadEconomica = objeto_bd.StrIdActividadEco;
                retorno.Descripcion = objeto_bd.StrDescripcion;

                if (objeto_bd.IntTarifaCree.HasValue)
                {
                    if (objeto_bd.IntTarifaCree >= 0)
                    {
                        // valida la existencia de la tarifa CREE
                        //TarifaCREEBD _tarifa = new TarifaCREEBD();
                        //_tarifa.Model_db = this.Model_db;

                        //TblTarifasCree tarifa_cree = this.Obtener<TblTarifasCree>("IntIdTarifaCree", objeto_bd.IntTarifaCree);

                        //if (tarifa_cree == null)
                        //    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la tarifa CREE", objeto_bd.IntTarifaCree));

                        //retorno.TarifaCREE = TarifaCREEBD.Convertir(tarifa_cree);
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
                    //    TarifaCREEBD _tarifa_cree = new TarifaCREEBD();
                    //    _tarifa_cree.Model_db = this.Model_db;

                    //    if (this.ValidarExistencia<TblTarifasCree>("IntIdTarifaCree", objeto_ws.TarifaCREE.IdTarifaCREE))
                    //        throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la tarifa CREE", objeto_ws.TarifaCREE.IdTarifaCREE));

                       // retorno.IntTarifaCree = objeto_ws.TarifaCREE.IdTarifaCREE;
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
    }
}
