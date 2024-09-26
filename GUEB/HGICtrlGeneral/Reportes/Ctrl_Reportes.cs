using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Reportes
{
    public class Ctrl_Reportes : BaseObject<TblReportes>
    {

        #region Constructores 

        public Ctrl_Reportes(ModeloAutenticacion autenticacion) : base(autenticacion) { }


        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblReportes Consultar(string reporte)
        {
            var datos = (from item in context.TblReportes
                         where item.StrIdReporte == reporte
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene los reportes de un subgrupo
        /// </summary>
        /// <param name="sub_grupo"></param>
        /// <returns></returns>
        public List<TblReportes> ConsultarXSubGrupo(string sub_grupo, int edicion)
        {

            var datos = (from repo in context.TblReportes
                         join item in context.TblReportesAplicacion on repo.StrIdReporte equals item.StrIdReporte
                         where item.StrSubGrupo.Equals(sub_grupo)
                         && item.IntEdicion <= edicion
                         select repo).ToList();

            return datos;
        }

        public TblReportes ConsultarXOrigen(string sub_grupo)
        {
            var datos = (from repo in context.TblReportes
                         where repo.StrIdReporte.Equals(sub_grupo)
                         select repo).FirstOrDefault();

            return datos;
        }

        //Obtiene los reportes activos de un subgrupo
        public List<TblReportes> ConsultarActivosXSubGrupo(string sub_grupo, int edicion)
        {

            var datos = (from repo in context.TblReportes
                         join item in context.TblReportesAplicacion on repo.StrIdReporte equals item.StrIdReporte
                         where repo.Activado == 1
                         && item.StrSubGrupo.Equals(sub_grupo)
                         && item.IntEdicion <= edicion
                         select repo).ToList();

            return datos;
        }

        /// <summary>
		/// obtiene el reporte por Id de Seguridad
		/// </summary>
		/// <param name="IdSeguridad">IdSeguridad</param>
		/// <returns>TblReportes</returns>
		public TblReportes Consultar(Guid IdSeguridad)
        {
            var datos = (from item in context.TblReportes
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public List<TblReportes> Consultar()
        {

            var datos = (from item in context.TblReportes
                         select item).ToList();

            return datos;
        }


        public List<TblReportes> ConsultarActivos()
        {

            var datos = (from item in context.TblReportes
                         where item.Activado == 1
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
        public TblReportes Insertar(TblReportes objeto)
        {
            TblReportes objeto_retorno = null;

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
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblReportes Actualizar(TblReportes objeto)
        {
            TblReportes objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdReporte);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrGrupo = objeto.StrGrupo;
                objeto_retorno.StrSubGrupo = objeto.StrSubGrupo;
                objeto_retorno.Activado = objeto.Activado;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrReporte = objeto.StrReporte;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw e;

            }

            return objeto_retorno;
        }

        #endregion Actualizar

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblReportes Eliminar(TblReportes objeto)
        {
            TblReportes objeto_retorno = null;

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
