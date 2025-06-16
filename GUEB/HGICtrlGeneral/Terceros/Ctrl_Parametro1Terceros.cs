using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_Parametro1Terceros : BaseObject<TblTerParametro1>
    {

        #region Constructores 

        public Ctrl_Parametro1Terceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Insertar(TblTerParametro1 objeto)
        {
            TblTerParametro1 objeto_retorno = null;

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
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Actualizar(TblTerParametro1 objeto)
        {
            TblTerParametro1 objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdParametro);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrIdParametro = objeto.StrIdParametro;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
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
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Eliminar(TblTerParametro1 objeto)
        {
            TblTerParametro1 objeto_retorno = null;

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
        /// <returns>objetos</returns>
        public List<TblTerParametro1> Consultar()
        {
            var datos = (from item in context.TblTerParametro1
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de parametro 1 del tercero.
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
                    resultado = DataSourceLoader.Load(context.TblTerParametro1, loadOptions);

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
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTerParametro1
                         where item.StrIdParametro.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>datos</returns>
        public TblTerParametro1 Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTerParametro1
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Parametro1  por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>parametro1</returns>
        public TerceroParametro1 ObtenerParametro1(string codigo)
        {
            try
            {
                TerceroParametro1 _parame1 = new TerceroParametro1();

                if (!string.IsNullOrWhiteSpace(codigo))
                    _parame1 = _parame1.Convertir(Obtener(codigo).FirstOrDefault(), "");

                return _parame1;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Parametro1 del Tercero por codigo
        /// </summary>
        /// <param name="codigo">codigo parametro1</param>
        /// <returns>parametro1</returns>
        public List<TblTerParametro1> Obtener(string codigo)
        {
            try
            {
                var parametro1 = (from _param1 in context.TblTerParametro1
                                  where (_param1.StrIdParametro.Equals(codigo) || codigo.Equals("*"))
                                  select _param1).ToList();
                return parametro1;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }

        }

        #endregion
    }
}
