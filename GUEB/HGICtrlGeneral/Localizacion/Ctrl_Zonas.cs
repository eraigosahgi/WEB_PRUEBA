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

namespace HGICtrlGeneral.Localizacion
{
    public class Ctrl_Zonas : BaseObject<TblZonas>
    {
        #region Constructores 

        public Ctrl_Zonas(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblZonas Insertar(TblZonas objeto)
        {
            TblZonas objeto_retorno = null;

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
        public TblZonas Actualizar(TblZonas objeto)
        {
            TblZonas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");



                objeto_retorno = Consultar(objeto.StrIdZona);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                objeto_retorno.StrIdZona = objeto.StrIdZona;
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
        public TblZonas Eliminar(TblZonas objeto)
        {
            TblZonas objeto_retorno = null;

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
        public List<TblZonas> Consultar()
        {
            try
            {
                var datos = (from item in context.TblZonas
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de Zonas.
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
                    resultado = DataSourceLoader.Load(context.TblZonas, loadOptions);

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
        public TblZonas Consultar(string StrIdZona)
        {
            try
            {
                var datos = (from item in context.TblZonas
                             where item.StrIdZona.Equals(StrIdZona)
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de zonas o una especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblZonas</returns>
        public List<TblZonas> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblZonas
                         where (item.StrIdZona.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Obtiene la zona de una ciudad
        /// </summary>
        /// <param name="codigo_ciudad">codigo_ciudad</param>
        /// <returns>Zona de una ciudad</returns>
        public TblZonas ConsultarPorCiudad(string codigo_ciudad)
        {
            try
            {
                var _zona = (from ciudad in context.TblCiudades
                             where ciudad.StrIdCiudad.Equals(codigo_ciudad)
                             select ciudad.TblZonas).FirstOrDefault();

                if (_zona == null)
                    _zona = new TblZonas { StrIdZona = "", StrDescripcion = "" };

                return _zona;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
                
        #endregion
    }
}
