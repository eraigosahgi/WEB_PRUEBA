using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Reportes
{
    public class Ctrl_PlantillasReportes : BaseObject<TblPlantillasReportes>
    {
        #region Constructores 

        public Ctrl_PlantillasReportes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblPlantillasReportes> Consultar(int reporte, string usuario)
        {
            var datos = (from item in context.TblPlantillasReportes
                             //where //item.StrIdReporte == reporte
                         where item.StrUsuario.Equals(usuario)
                         && item.Aplicacion == reporte
                         && item.IntTipo != 99
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Consultamos las plantillas asociadas a ese origen 
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        public List<TblPlantillasReportes> Consultar(string reporte)
        {
            var datos = (from item in context.TblPlantillasReportes
                         where item.StrIdReporte.Equals(reporte)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la plantilla del reporte por id de seguridad
        /// </summary>
        /// <param name="idseguridad"></param>
        /// <returns></returns>
        public TblPlantillasReportes Consultar(Guid idseguridad)
        {
            var datos = (from item in context.TblPlantillasReportes
                         where item.IdSeguridad == idseguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de plantillas de ese reporte u origen de datos que sean publicos
        /// </summary>
        /// <param name="reporte">Id del reporte</param>
        /// <returns></returns>
        public List<TblPlantillasReportes> ConsultarCentralizado(string reporte, int aplicacion, string identificacion, List<Guid> lista, int modocontable)
        {
            var datos = (from item in context.TblPlantillasReportes
                             //where item.StrIdReporte == reporte
                             //&& item.Aplicacion == aplicacion
                         where (item.IntVisible == true || identificacion.Equals("8890"))
                         && item.IntTipo == 99
                         && lista.Contains(item.IdSeguridad)
                         && (item.IntModoCo == 2 || item.IntModoCo == modocontable)
                         select item).ToList();

            return datos;
        }


        public List<TblPlantillasReportes> ConsultarReportesVisor(string reporte, int aplicacion, string usuario)
        {
            var datos = (from item in context.TblPlantillasReportes
                             //where item.StrIdReporte == reporte
                             //&& 
                         where (item.IntVisible == true)
                         && item.Aplicacion == aplicacion
                         && item.StrUsuario.Equals(usuario)
                         && item.IntTipo != 99
                         //&& lista.Contains(item.IdSeguridad)
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene la plantilla del reporte seleccionado en el modulo central
        /// </summary>
        /// <param name="reporte"></param>
        /// <param name="plantilla"></param>
        /// <param name="aplicacion"></param>
        /// <returns></returns>
        public TblPlantillasReportes ConsultarCentralizado(string reporte, string plantilla, int aplicacion)
        {

            var datos = (from item in context.TblPlantillasReportes
                         where item.StrIdReporte.Equals(reporte)
                         && item.StrPlantilla.Equals(plantilla)
                         && item.IntTipo == 99
                         && item.Aplicacion == aplicacion
                         select item).FirstOrDefault();

            return datos;
        }
        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblPlantillasReportes Consultar(string codigo, string plantilla, string usuario, int aplicacion)
        {

            var datos = (from item in context.TblPlantillasReportes
                         where item.StrIdReporte.Equals(codigo)
                         && item.StrPlantilla.Equals(plantilla)
                         && item.StrUsuario.Equals(usuario)
                         && item.Aplicacion == aplicacion
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, string reporte)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblPlantillasReportes.Where(item => item.StrIdReporte.Equals(reporte) && item.IntTipo == 99), loadOptions);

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

        #endregion Consular

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPlantillasReportes Insertar(TblPlantillasReportes objeto)
        {
            TblPlantillasReportes objeto_retorno = null;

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
        public TblPlantillasReportes Actualizar(TblPlantillasReportes objeto)
        {
            TblPlantillasReportes objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdReporte, objeto.StrPlantilla, objeto.StrUsuario, objeto.Aplicacion);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //objeto_retorno.StrPlantilla = objeto.StrPlantilla;
                //objeto_retorno.StrTitulo = objeto.StrPlantilla;
                //objeto_retorno.StrPlantillaCampos = objeto.StrPlantillaCampos;
                //objeto_retorno.StrPlantillaFiltros = objeto.StrPlantillaFiltros;
                objeto_retorno.IdSeguridad = Guid.NewGuid();
                //objeto_retorno.StrUsuario = objeto.StrUsuario;
                //objeto_retorno.Aplicacion = objeto.Aplicacion;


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
        public TblPlantillasReportes Eliminar(TblPlantillasReportes objeto)
        {
            TblPlantillasReportes objeto_retorno = null;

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
