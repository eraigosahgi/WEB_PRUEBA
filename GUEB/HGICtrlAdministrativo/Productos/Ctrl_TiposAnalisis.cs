using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_TiposAnalisis : BaseObject<TblTiposAnalisis>
    {
        #region Constructores 

        public Ctrl_TiposAnalisis(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el tipo de análisis 
        /// </summary>
        /// <returns>Tipo de análisis</returns>
        public List<TblTiposAnalisis> Consultar()
        {
            try
            {
                var tipo_analisis = (from item in context.TblTiposAnalisis
                                     select item).ToList();

                return tipo_analisis;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la calificación
        /// </summary>
        /// <returns></returns>
        public List<TblTiposCalificacionAnalisis> ConsultarCalificacion()
        {
            try
            {
                var tipo_analisis = (from item in context.TblTiposCalificacionAnalisis
                                     select item).ToList();

                return tipo_analisis;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Otiene las calificaciones por tipo de análisis
        /// </summary>
        /// <param name="tipo_analisis">tipo_analisis</param>
        /// <returns>Calificaciones por tipo de análisis</returns>
        public List<TblTiposCalificacionAnalisis> ConsultarTodo(int tipo_analisis)
        {
            try
            {
                List<TblTiposCalificacionAnalisis> datos = (from item in context.TblTiposCalificacionAnalisis
                                                            where item.IntTipoAnalisis == tipo_analisis 
                                                            select item).ToList();

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }

        }

        #endregion

    }
}
