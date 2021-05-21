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

namespace HGICtrlGeneral.Configuracion
{
    public class Ctrl_Correos : BaseObject<TblParametrosCorreo>
    {

        #region Constructores
        public Ctrl_Correos(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblParametrosCorreo> Consultar()
        {
            var datos = (from item in context.TblParametrosCorreo
						 where item.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        #region IdSeguridad
        public TblParametrosCorreo Consultar(Guid IdSeguridad)
        {

            var datos = (from item in context.TblParametrosCorreo
                         where item.IdSeguridad == IdSeguridad
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblParametrosCorreo Insertar(TblParametrosCorreo objeto)
        {
            TblParametrosCorreo objeto_retorno = null;
            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrtipoCorreo);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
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
        public TblParametrosCorreo Actualizar(TblParametrosCorreo objeto, Guid IdSeguridad)
        {
            TblParametrosCorreo objeto_retorno = null;

            objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");


                //Se actualiza el nuevo valor
                objeto_retorno.StrMailEnvio = objeto.StrMailEnvio;
                objeto_retorno.StrMailEnvioNombre = objeto.StrMailEnvioNombre;
                objeto_retorno.StrCuentaEnvio = objeto.StrCuentaEnvio;
                objeto_retorno.StrMailEnvioCCO = objeto.StrMailEnvioCCO;


                objeto_retorno = this.Edit(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrtipoCorreo);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion 

        #region Eliminar
        /// <summary>
        /// Elimina un registro de TblParametrosCorreo
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblParametrosCorreo Eliminar(Guid IdSeguridad)
        {
            TblParametrosCorreo objeto_retorno = null;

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

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
            }

            return objeto_retorno;
        }

        #endregion

        #region Convertir
        public TblParametrosCorreo Convertir(TblParametrosCorreo objeto)
        {
            TblParametrosCorreo objeto_retorno = new TblParametrosCorreo();

            objeto_retorno = objeto;

            try
            {

                objeto_retorno.StrPwdMailEnvio = "0";
                objeto_retorno.IntIdEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_retorno.StrHostEnvio = "01";
                objeto_retorno.IntPuertoEnvio = 0;

            }

            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrtipoCorreo);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;

        }
        #endregion

    }


}