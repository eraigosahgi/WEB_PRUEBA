using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Gestion_Comercial
{
    public class Ctrl_OportunidadesEdades : BaseObject<Ctrl_OportunidadesEdades>
    {
        #region Constructores 
        public Ctrl_OportunidadesEdades(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene OportunidadesEdades por código
        /// </summary>
        /// <param name="codigo_oportunidad_edad"></param>
        /// <returns>OportunidadesEdades por código</returns>
        public List<TblOportunidadesEdades> ConsultarLista(string codigo)
        {
            try
            {
                var datos = (from item in context.TblOportunidadesEdades
                             where (item.StrIdOportunidadesEdades.Equals(codigo) || codigo.Equals("*"))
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
        /// Obtiene edad
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Edad</returns>
        public OportunidadesEdades ObtenerEdades(string codigo)
        {
            try
            {
                OportunidadesEdades edades = (from edad in context.TblOportunidadesEdades
                                              where (edad.StrIdOportunidadesEdades.Equals(codigo) || codigo.Equals("*"))
                                              select new OportunidadesEdades
                                              {
                                                  Codigo = edad.StrIdOportunidadesEdades,
                                                  Descripcion = edad.StrDescripcion
                                              }).FirstOrDefault();

                return edades;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
