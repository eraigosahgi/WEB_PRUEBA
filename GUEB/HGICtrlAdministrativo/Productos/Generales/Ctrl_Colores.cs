using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using HGIData.HGIServiciosWeb;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_Colores : BaseObject<TblColores>
    {

        #region Constructores 

        public Ctrl_Colores(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblColores
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblColores Insertar(TblColores objeto)
        {
            TblColores objeto_retorno = null;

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
        /// Actualiza un registro existente en TblColores
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblColores Actualizar(TblColores objeto)
        {
            TblColores objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdColor);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdColor = objeto.StrIdColor;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;
                objeto_retorno.Color = objeto.Color;
                objeto_retorno.IntOrden = objeto.IntOrden;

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
        /// Elimina un registro en TblColores
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblColores Eliminar(TblColores objeto)
        {
            TblColores objeto_retorno = null;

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
        public List<TblColores> Consultar()
        {
            var datos = (from item in context.TblColores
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
                    resultado = DataSourceLoader.Load(context.TblColores, loadOptions);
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
        public TblColores Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblColores
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.StrIdColor == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de colores o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblColores</returns>
        public List<TblColores> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblColores
                         where (item.StrIdColor.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene lo Colores del Producto
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Colores del Producto</returns>
        public List<HGIData.HGIServiciosWeb.Color> ConsultarColor(string codigo)
        {
            try
            {       
                var lista = from color in context.TblColores
                            where (color.StrIdColor.Equals(codigo) || codigo.Equals("*"))
                            select color;

                var colores = lista.ToList().Select(colors => HGIData.HGIServiciosWeb.Color.Convertir(colors)).ToList();
            
                return colores;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}