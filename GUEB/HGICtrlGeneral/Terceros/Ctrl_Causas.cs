using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_Causas : BaseObject<TblCausas>
    {

        #region Constructores 

        public Ctrl_Causas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblCausas Insertar(TblCausas objeto)
        {
            TblCausas objeto_retorno = null;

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
        /// Actualiza un registro existente en TblActividades
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblCausas Actualizar(TblCausas objeto)
        {
            TblCausas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCausa);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdCausa = objeto.StrIdCausa;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntTipo = objeto.IntTipo;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.IntVisibilidad = objeto.IntVisibilidad;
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
		/// Elimina un registro en TblActividades
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblCausas Eliminar(TblCausas objeto)
        {
            TblCausas objeto_retorno = null;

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
        public List<TblCausas> Consultar()
        {
            var datos = (from item in context.TblCausas
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de Causas de Retiros.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, string tipo = "*")
        {


            LoadResult resultado = new LoadResult();
            context.Configuration.LazyLoadingEnabled = false;
            try
            {
                if (tipo != "*")
                {
                    int tipo_causa = Convert.ToInt32(tipo);                    
                    resultado = DataSourceLoader.Load(
                                (context.TblCausas)
                                            .Where(x => x.IntTipo == tipo_causa || x.IntTipo == 0),
                                    loadOptions);
                }
                else
                {
                    resultado = DataSourceLoader.Load(context.TblCausas, loadOptions);
                }

                return resultado;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Obtiene las causas con filtro de tipo
        /// </summary>
        /// <param name="tipo">IntTipo</param>
        /// <returns>TblCausas</returns>
        public TblCausas Consultar(string StrIdCausa)
        {
            var datos = (from item in context.TblCausas
                         where item.StrIdCausa.Equals(StrIdCausa)
                         select item).FirstOrDefault();

            return datos;
        }

        ///// <summary>
        ///// Obtiene datos por código
        ///// </summary>
        ///// <param name="codigo">código</param>
        ///// <returns>objeto</returns>
        //public TblCausas Consultar(string codigo)
        //{
        //    if (string.IsNullOrEmpty(codigo))
        //        throw new ApplicationException("No se encontró el código.");

        //    var datos = (from item in context.TblCausas
        //                 where item.StrIdCausa.Equals(codigo)
        //                 select item).FirstOrDefault();

        //    return datos;
        //}

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la causa por codigo
        /// </summary>
        /// <param name="codigo_causa">codigo_causa</param>
        /// <returns>Causa por Código</returns>
        public Causa ObtenerCausa(string codigo_causa)
        {
            try
            {
                Causa _causa = new Causa();

                return _causa.Convertir(ConsultarCausa(codigo_causa, "*").FirstOrDefault());

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// obtiene las causas por codigo y/o tipo
        /// </summary>
        /// <param name="codigo_causa">codigo_causa</param>
        /// <param name="tipo_causa"></param>
        /// <returns>Objeto de tipo TblCausas</returns>
        public List<TblCausas> ConsultarCausa(string codigo_causa, string tipo_causa)
        {
            try
            {
                List<string> tipos = new List<string> { tipo_causa.ToString() };

                var causas = (from causa in context.TblCausas
                             where (causa.StrIdCausa.Equals(codigo_causa) || codigo_causa.Equals("*"))
                             && (tipos.Contains(causa.IntTipo.ToString()) || tipo_causa.Equals("*"))
                             select causa).ToList();
                return causas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

    }
}


