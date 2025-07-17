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

namespace HGICtrlCrm.Maestros
{
    public class Ctrl_Descuentos : BaseObject<TblDescuentos>
    {
        #region Constructores 

        public Ctrl_Descuentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDescuentos Insertar(TblDescuentos objeto)
        {
            TblDescuentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IntPorDescuento = objeto.IntPorDescuento;

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdDescuento);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

            return objeto_retorno;
        }
        #endregion

        #region Actualizar
        public TblDescuentos Actualizar(TblDescuentos objeto)
        {
            TblDescuentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdDescuento);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdDescuento = objeto.StrIdDescuento;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntPorDescuento = objeto.IntPorDescuento;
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
		public TblDescuentos Eliminar(TblDescuentos objeto)
        {
            TblDescuentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdDescuento);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

            return objeto_retorno;
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblDescuentos> Consultar()
        {
            var datos = (from item in context.TblDescuentos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de Tarifas IVA para el control de DevExpress.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblDescuentos, loadOptions);

                    if (todos && loadOptions.Skip == 0)
                    {
                        var todosItem = new
                        {
                            StrIdDescuento = "*",
                            StrDescripcion = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                        };

                        var descuentosList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        descuentosList.Insert(0, todosItem);

                        resultado.data = descuentosList;
                        resultado.totalCount = descuentosList.Count;

                    }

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
        public TblDescuentos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblDescuentos
                         where item.StrIdDescuento.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        //public List<TblDescuentos> ConsultarPorValor(decimal valor_descuento)
        //{
        //    var datos = (from item in context.TblDescuentos
        //                 where item.IntPorDescuento == valor_descuento
        //                 select item).ToList();

        //    return datos;
        //}
        #endregion
    }
}
