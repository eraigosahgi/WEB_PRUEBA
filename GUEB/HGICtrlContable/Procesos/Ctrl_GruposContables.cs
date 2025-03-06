using DevExpress.DataAccess.Native.Json;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.Procesos
{
    public class Ctrl_GruposContables : BaseObject<TblConGrupos>
    {
        #region Constructores 
        public Ctrl_GruposContables(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConGrupos Insertar(TblConGrupos objeto)
        {
            TblConGrupos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IdSeguridad = Guid.NewGuid();

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
        public TblConGrupos Actualizar(TblConGrupos objeto)
        {
            TblConGrupos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Edit(objeto);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
        public TblConGrupos Eliminar(Guid IdSeguridad)
        {
            TblConGrupos objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (IdSeguridad != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Consultar


        /// <summary>
        /// Obtiene la lista de Grupos.
        /// </summary>
        /// <returns></returns>
        public List<TblConGrupos> Consultar()
        {
            try
            {
                var datos = (from item in context.TblConGrupos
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
        /// Obtiene la lista de grupo contable o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblConGrupos</returns>
        public List<TblConGrupos> ConsultarCodigo(string codigo)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo))
                    throw new ApplicationException("No se encontró el código.");

                short codigo_grupo = 0;
                short.TryParse(codigo, out codigo_grupo);

                var datos = (from item in context.TblConGrupos
                             where (item.IntIdConGrupo == codigo_grupo || codigo.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
		/// Obtiene la lista de Grupos para el control de DevExpress dxLookup.
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    // Consultar datos
                    resultado = DataSourceLoader.Load(context.TblConGrupos, loadOptions);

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
        ///  Obtiene los datos del grupo contable por empresa y código
        /// </summary>
        /// <param name="IntIdConGrupo">Código del grupo</param>
        /// <param name="IntEmpresa">Código de la empresa</param>
        /// <returns></returns>
        public TblConGrupos Consultar(short IntIdConGrupo)
        {
            try
            {
                var datos = (from item in context.TblConGrupos
                             where item.IntIdConGrupo == IntIdConGrupo
                                   && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene el grupo contable de base de datos por id de seguridad.
        /// </summary>
        /// <param name="idSeguridad"></param>
        /// <returns></returns>
        public TblConGrupos Consultar(Guid IdSeguridad)
        {
            try
            {
                if (IdSeguridad == null || IdSeguridad == Guid.Empty)
                    throw new ApplicationException("No se encontró el id.");

                var datos = (from item in context.TblConGrupos
                             where item.IdSeguridad == IdSeguridad
                             select item).FirstOrDefault();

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
