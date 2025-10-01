using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Reportes
{
    public class Ctrl_ReportesCampos : BaseObject<TblReportesCampos>
    {
        #region Constructores 

        public Ctrl_ReportesCampos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblReportesCampos> Consultar(string reporte)
        {
            var datos = (from item in context.TblReportesCampos
                         where item.StrIdReporte == reporte
                         select item).OrderBy(x => x.IntOrden).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la columna del reporte
        /// </summary>
        /// <param name="reporte">Reporte</param>
        /// <param name="columna">Columna</param>
        /// <returns>TblReportesCampos</returns>
        public TblReportesCampos ConsultarColumnaReporte(string reporte, string columna)
        {
            var datos = (from item in context.TblReportesCampos
                         where item.StrIdReporte == reporte
                         && item.StrColumna == columna
                         select item).FirstOrDefault();

            return datos;
        }


        public TblReportesCampos ConsultarColumnaReportePorId(string reporte, Guid idseguridad)
        {
            var datos = (from item in context.TblReportesCampos
                         where item.StrIdReporte == reporte
                         && item.IdSeguridad == idseguridad
                         select item).FirstOrDefault();

            return datos;
        }

        //Obtenemos los campos calculados de un reporte
        public List<TblReportesCampos> ConsultarCamposCalculados(string reporte)
        {
            var datos = (from item in context.TblReportesCampos
                         where item.StrIdReporte == reporte
                         && item.StrColumna.StartsWith("(")
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene los campos con tipo de operacion y que no sean campos calculados ya que los calculados se van en la otra consulta
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        public List<TblReportesCampos> ConsultarCamposConOperacion(string reporte)
        {
            var datos = (from item in context.TblReportesCampos
                         where item.StrIdReporte == reporte
                         && !item.StrColumna.StartsWith("(")
                         && item.IntTipoCalculo > 0
                         select item).ToList();

            return datos;
        }


        #endregion Consular

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblReportesCampos Insertar(TblReportesCampos objeto)
        {
            TblReportesCampos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto_retorno;
        }

        #endregion Insertar

        #region Actualizar
        ///// <summary>
        ///// Actualizar
        ///// </summary>
        ///// <param name="objeto">datos del objeto</param>
        ///// <param name="codigo">código actual</param>
        ///// <returns>objeto</returns>
        public TblReportesCampos Actualizar(TblReportesCampos objeto)
        {

            try
            {
                objeto = this.Edit(objeto);

            }
            catch (Exception e)
            {
                throw e;
            }
            return objeto;
        }

        #endregion Actualizar

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblReportesCampos Eliminar(TblReportesCampos objeto)
        {
            TblReportesCampos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto_retorno;
        }

        #endregion Eliminar


    }
}
