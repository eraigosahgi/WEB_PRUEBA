using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_Diagnosticos : BaseObject<TblDiagnosticos>
    {

        #region Constructores 

        public Ctrl_Diagnosticos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblDiagnosticos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDiagnosticos Insertar(TblDiagnosticos objeto)
        {
            TblDiagnosticos objeto_retorno = null;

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
        /// Actualiza un registro existente en TblDiagnosticos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDiagnosticos Actualizar(TblDiagnosticos objeto)
        {
            TblDiagnosticos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdDiagnostico);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdDiagnostico = objeto.StrIdDiagnostico;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntTipo = objeto.IntTipo;
                objeto_retorno.StrObservacion = objeto.StrObservacion;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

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
        /// Elimina un registro en TblDiagnosticos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblDiagnosticos Eliminar(TblDiagnosticos objeto)
        {
            TblDiagnosticos objeto_retorno = null;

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
        public List<TblDiagnosticos> Consultar()
        {
            var datos = (from item in context.TblDiagnosticos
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
                    resultado = DataSourceLoader.Load(context.TblDiagnosticos, loadOptions);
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
        public TblDiagnosticos Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblDiagnosticos
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.StrIdDiagnostico == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos del maestro de diagnosticos
        /// </summary>
        /// <param name="codigo_diagnostico">codigo_diagnostico</param>
        /// <returns>Lista de maestro de diagnosticos</returns>
        public List<TblDiagnosticos> ConsultaDetalladaIdSeguridad(string codigo_diagnostico)
        {
            if (string.IsNullOrEmpty(codigo_diagnostico))
                throw new ApplicationException("No se encontró el Filtro_Busqueda.");
            try
            {

                var datos = (from item in context.TblDiagnosticos
                             where (item.StrIdDiagnostico.Contains(codigo_diagnostico)) || codigo_diagnostico.Equals("*")
                             || item.StrDescripcion.Contains(codigo_diagnostico) || codigo_diagnostico.Equals("*")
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
        /// Obtiene el Diagnóstico por Código
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns>Diagnóstico por Código</returns>
        public Diagnostico ObtenerCodigo(string codigo)
        {
            try
            {
                Diagnostico datos = (from item in context.TblDiagnosticos
                                           where (item.StrIdDiagnostico.Equals(codigo))
                                           select new Diagnostico
                                           {
                                               CodigoDiagnostico = item.StrIdDiagnostico,
                                               Descripcion = item.StrDescripcion

                                           }).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}

