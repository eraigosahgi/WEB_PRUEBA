using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;

namespace HGICtrlGeneral.Localizacion
{
    public class Ctrl_Barrios : BaseObject<TblBarrios>
    {
        #region Constructores 

        public Ctrl_Barrios(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBarrios Insertar(TblBarrios objeto)
        {
            TblBarrios objeto_retorno = null;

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
        public TblBarrios Actualizar(TblBarrios objeto)
        {
            TblBarrios objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");



                objeto_retorno = Consultar(objeto.StrIdBarrio);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.StrIdBarrio = objeto.StrIdBarrio;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;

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
        public TblBarrios Eliminar(TblBarrios objeto)
        {
            TblBarrios objeto_retorno = null;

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
        /// Obtiene la lista de Ciudades.
        /// </summary>
        /// <returns></returns>
        public List<TblBarrios> Consultar()
        {
            try
            {
                var datos = (from item in context.TblBarrios
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de Barrios.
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
                    // Cargar sucursales
                    resultado = DataSourceLoader.Load(context.TblBarrios, loadOptions);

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
        /// Obtiene los datos de la ciudad por código
        /// </summary>
        /// <param name="StrNit">identificación de la Ciudad</param>
        /// <returns></returns>
        public TblBarrios Consultar(string StrIdBarrio)
        {
            try
            {
                var datos = (from item in context.TblBarrios
                             where (item.StrIdBarrio.Equals(StrIdBarrio) || StrIdBarrio.Equals("*"))
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de barrios o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblBarrios</returns>
        public List<TblBarrios> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblBarrios
                         where (item.StrIdBarrio.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }
        #endregion
    }
}
