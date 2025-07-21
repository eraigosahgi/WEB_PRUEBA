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

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_ProductosGrupos : BaseObject<TblGrupos>
    {

        #region Constructores 

        public Ctrl_ProductosGrupos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblGrupos Insertar(TblGrupos objeto)
        {
            TblGrupos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.StrLinea = "0";
                objeto.Producto = "0";
                objeto.StrConcepto = "0";
                objeto.TipoGrupo = "0";
                objeto.StrProducto2 = "0";
                objeto.IntPrioridad = 0;
                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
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
        public TblGrupos Actualizar(TblGrupos objeto)
        {
            TblGrupos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdGrupo);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntDescuento = objeto.IntDescuento;
                objeto_retorno.IntDescuentoMax = objeto.IntDescuentoMax;


                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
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
        public TblGrupos Eliminar(TblGrupos objeto)
        {
            TblGrupos objeto_retorno = null;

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

        #endregion Eliminar

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblGrupos> Consultar()
        {
            var datos = (from item in context.TblGrupos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblGrupos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblGrupos
                         where item.StrIdGrupo.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblGrupos, loadOptions);

                    if (todos)
                    {
                        var todosItem = new
                        {
                            IdSeguridad = Guid.NewGuid(),
                            Imagen = (string)null,
                            IntDescuento = 0.0m,
                            IntDescuentoMax = 0.0m,
                            IntPorcentaje = 0.0m,
                            IntUVT = 0,
                            IntVendedorDetalle = 0,
                            IntVerGrupo = 0,
                            Prioridad = 0,
                            StrDescripcion = "Todos",
                            StrIdGrupo = "*",
                            StrIdLinea = "0",
                            TblProductos = new List<object>(),
                            TipGrupo = "0"
                        };

                        var gruposList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        gruposList.Insert(0, todosItem);

                        resultado.data = gruposList;
                        resultado.totalCount = gruposList.Count;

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
        #endregion Consular

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista del maestro de grupos / productos
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista del maestro de grupos / productos</returns>
        public List<TblGrupos> ObtenerTodo(string codigo)
        {
            try
            {
                var datos = (from item in context.TblGrupos
                             where (item.StrIdGrupo.Equals(codigo) || codigo.Equals("*"))
                             select item).ToList();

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
