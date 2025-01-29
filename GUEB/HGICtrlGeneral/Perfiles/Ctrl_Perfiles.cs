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
using HGIDataMigraciones;
using static HGIDataMigraciones.Migracion;

namespace HGICtrlGeneral.Perfiles
{
    public class Ctrl_Perfiles : BaseObject<TblPerfiles>
    {

        #region Constructor
        public Ctrl_Perfiles(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblPerfiles> Consultar()
        {
            var datos = (from item in context.TblPerfiles
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de Perfiles.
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
                    resultado = DataSourceLoader.Load(context.TblPerfiles, loadOptions);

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
        public TblPerfiles Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblPerfiles
                         where item.IdPerfil.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion Consular

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblPerfiles Insertar(TblPerfiles objeto)
        {
            TblPerfiles objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_retorno = this.Add(objeto);

                try
                {
                    ObjAutenticacion auth = new ObjAutenticacion();
                    auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                    auth.bd_servidor = autenticacion.BD_Servidor;
                    auth.bd_nombre = autenticacion.BD_Nombre;
                    auth.bd_usuario = autenticacion.BD_Usuario;
                    auth.bd_clave = autenticacion.BD_Clave;
                    auth.app_codigo = autenticacion.App_Codigo;
                    auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                    auth.app_usuario = autenticacion.App_Usuario;
                    auth.modo_control_serial = 0;

                    ProcesosGenerales.PermisosXPerfilMasivo(auth);
                }
                catch (Exception)
                {
                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IdPerfil);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
        public TblPerfiles Actualizar(TblPerfiles objeto)
        {
            TblPerfiles objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdPerfil);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.Descripcion = objeto.Descripcion;

                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IdPerfil);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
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
        public TblPerfiles Eliminar(TblPerfiles objeto)
        {
            TblPerfiles objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IdPerfil);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

            return objeto_retorno;
        }

        #endregion Eliminar

    }
}
