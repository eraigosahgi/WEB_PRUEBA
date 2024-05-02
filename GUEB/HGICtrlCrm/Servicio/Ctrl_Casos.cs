using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlCrm.Servicio
{
    public class Ctrl_Casos : BaseObject<TblEventos>
    {
        #region Constructores    
        public Ctrl_Casos(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos.
        /// </summary>
        /// <returns>Lista de todos los casos.</returns>
        public List<TblEventos> Consultar()
        {
            var datos = (from item in context.TblEventos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene caso por ID de seguridad.
        /// </summary>
        /// <param name="codigo">ID de seguridad del caso</param>
        /// <returns>Datos del caso.</returns>
        public TblEventos Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el registro.");

            var datos = (from item in context.TblEventos
                         where item.IdSeguridad == codigo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene caso por código.
        /// </summary>
        /// <param name="codigo">Código del caso</param>
        /// <returns>Datos del caso.</returns>
        public TblEventos Consultar(int codigo)
        {
            if (string.IsNullOrEmpty(codigo.ToString()))
                throw new ApplicationException("No se encontró el registro.");

            var datos = (from item in context.TblEventos
                         where item.IntIdEvento == codigo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene si hay detalle sin finalizar
        /// </summary>
        /// <returns>datos</returns>
        public bool ConsultarSinAtender(int evento)
        {
            var datos = context.TblEventos.Any(p => p.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                        && p.IntIdEvento == evento && p.DatFechaSol == null);

            return datos;
        }

        /// <summary>
		/// Obtiene lista de casos con o sin paginación
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns>Lista de casos</returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;

                resultado = DataSourceLoader.Load(context.TblEventos, loadOptions);
                return resultado;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene el consecutivo del último caso
        /// </summary>
        /// <returns>Consecutivo del último caso</returns>
        public int ConsultarUltimoCaso()
        {
            var caso = (from item in context.TblEventos
                         select item).OrderByDescending(x => x.IntIdEvento).Take(1).FirstOrDefault();

            if (caso != null)
            {
                return caso.IntIdEvento;
            }
            else
            {
                return 0;
            }
        }
        #endregion Consultar

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblPrioridadesEventos
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblEventos AtenderCaso(int codigo_caso)
        {
            TblEventos objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(codigo_caso);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if (objeto_retorno.DatFechaSol == null)
                {
                    objeto_retorno.DatFechaSol = DateTime.Now;
                }

                if (objeto_retorno.DatFechaUltAct == null)
                {
                    objeto_retorno.DatFechaUltAct = DateTime.Now;
                }

                if (objeto_retorno.StrAtendio != autenticacion.App_Usuario)
                {
                    objeto_retorno.StrAtendio = autenticacion.App_Usuario;
                }

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Agrega registros en TblEventos
        /// </summary>
        /// <returns>Lista de caso guardado.</returns>
		public TblEventos Insertar(TblEventos objeto)
        {
            TblEventos objeto_retorno = null;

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

        #region Eliminar
        /// <summary>
		/// Elimina registros en TblEventos
		/// </summary>
		/// <param name="objeto">Datos del registro a eliminar.</param>
		/// <returns>Datos del caso eliminado.</returns>
		public TblEventos Eliminar(TblEventos objeto)
        {
            TblEventos objeto_retorno = null;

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
    }
}
