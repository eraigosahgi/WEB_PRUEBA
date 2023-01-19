using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Movimientos
{
    public class Ctrl_DocumentosAnexos : BaseObject<TblDocumentosAnexos>
    {
        #region Controlador
        public Ctrl_DocumentosAnexos(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblDocumentosAnexos> Consultar()
        {
            var datos = (from item in context.TblDocumentosAnexos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Reronar lista de anexos de un documento y una transaccion
        /// </summary>
        /// <param name="transaccion">IntTransaccion</param>
        /// <param name="documento">IntDocumento</param>
        /// <returns>List<TblDocumentosAnexos></returns>
        public List<TblDocumentosAnexos> Consultar(string transaccion, int documento)
        {
            var datos = (from item in context.TblDocumentosAnexos
                         where item.IntTransaccion.Equals(transaccion)
                         && item.IntDocumento == documento
                         select item).ToList();

            return datos;
        }

        ///// <summary>
        ///// Obtiene datos por código
        ///// </summary>
        ///// <param name="codigo">código</param>
        ///// <returns>objeto</returns>
        //public TblDocumentosAnexos Consultar(string codigo)
        //{
        //	if (string.IsNullOrEmpty(codigo))
        //		throw new ApplicationException("No se encontró el código.");

        //	var datos = (from item in context.TblDocumentosAnexos
        //				 where item.IntTipoRecibo == codigo
        //				 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
        //				 select item).FirstOrDefault();

        //	return datos;
        //}

        /// <summary>
        /// Consulta un pago por id de seguridad
        /// </summary>
        /// <param name="id_seguridad">IdSeguridad</param>
        /// <returns></returns>
        public TblDocumentosAnexos ConsultarPorIdSeguridad(Guid id_seguridad)
        {

            var datos = (from item in context.TblDocumentosAnexos
                         where item.IdSeguridad == id_seguridad
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Consulta el consecutivo actual para el campo IntRegistro
        /// </summary>
        /// <param name="tipo">IntTipoRecibo</param>
        /// <param name="recibo">IntRecibo</param>
        /// <returns>int</returns>
        public int ConsultarConsecutivo(string tipo, int recibo)
        {
            if (string.IsNullOrEmpty(tipo))
                throw new ApplicationException("No se encontró el tipo.");
            int datos = 0;
            //try
            //{
            //	datos = (from item in context.TblDocumentosAnexos
            //			 where item.IntTipoRecibo == tipo
            //			 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
            //			 && item.IntRecibo == recibo
            //			 select item).Max(x => x.IntRegistro);
            //}
            //catch (Exception)
            //{
            //	return 0;
            //}

            return datos;
        }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDocumentosAnexos Insertar(TblDocumentosAnexos objeto)
        {
            TblDocumentosAnexos objeto_retorno = null;

            //try
            //{
            //	if (objeto == null)
            //		throw new ApplicationException("No se encontraron datos.");

            //	objeto.StrCaja = (string.IsNullOrEmpty(objeto.StrCaja)) ? "0" : objeto.StrCaja;
            //	objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;				
            //	objeto.StrDocumento = (string.IsNullOrEmpty(objeto.StrDocumento)) ? "0" : objeto.StrDocumento;
            //	objeto_retorno = this.Add(objeto);
            //}
            //catch (Exception e)
            //{
            //	string mensaje_adicional = string.Empty;

            //	if (objeto != null)
            //		mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

            //	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            //}

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDocumentosAnexos Eliminar(TblDocumentosAnexos objeto)
        {
            TblDocumentosAnexos objeto_retorno = null;

            //try
            //{
            //	if (objeto == null)
            //		throw new ApplicationException("No se encontraron datos.");

            //	this.Delete(objeto);
            //	objeto_retorno = objeto;
            //}
            //catch (Exception e)
            //{
            //	string mensaje_adicional = string.Empty;

            //	if (objeto != null)
            //		mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

            //	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            //}

            return objeto_retorno;
        }
        #endregion

    }
}
