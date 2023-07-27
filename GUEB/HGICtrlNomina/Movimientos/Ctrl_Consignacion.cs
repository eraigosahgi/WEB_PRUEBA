using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Movimientos
{
    public class Ctrl_Consignacion : BaseObject<TblConsignacion>
    {
        #region Constructor
        public Ctrl_Consignacion(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todas las dispersiones de fondos (consignaciones electrónicas).
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConsignacion> Consultar()
        {
            var datos = (from item in context.TblConsignacion
                        select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la dispersión de fondos (consignaciones electrónicas) por origen.
        /// </summary>
        /// <param name="origen"></param>
        /// <returns></returns>
        public List<TblConsignacion> ConsultarDispersionFondos(short origen)
        {
            var datos = (from item in context.TblConsignacion
                         where item.StrUsuario.Equals(autenticacion.App_Usuario)
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntOrigen == origen
                         select item).OrderBy(x => x.IntId).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la dispersión de fondos (consignaciones electrónicas) por código.
        /// </summary>
        /// <param name="codigo_pago">Código del pago a consultar.</param>
        /// <returns>objeto</returns>
        /// <author>Walter Rodriguez Castro</author>
        public TblConsignacion ConsultarDispersionFondoCodigo(int codigo_pago)
        {
            var datos = (from item in context.TblConsignacion
                         where item.IntId == codigo_pago
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Agrega pagos a la dispersión de fondos (consignaciones electrónicas).
        /// </summary>
        /// <param name="objeto">Objeto con los datos del nuevo pago.</param>
        /// <returns>objeto</returns>
        /// <author>Walter Rodriguez Castro</author>
        public TblConsignacion Insertar(TblConsignacion objeto)
        {
            TblConsignacion objeto_retorno = null;

            //objeto_retorno = Convertir(objeto);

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntId);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto;
        }
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza dispersión de fondo (consignación electrónica) por código.
        /// </summary>
        /// <param name="intIdPago">Código del pago a actualizar.</param>
        /// <param name="objeto">Objeto con los datos con los que se actualizará el pago.</param>
        /// <returns>objeto</returns>
        /// <author>Walter Rodriguez Castro</author>
        public TblConsignacion Actualizar(TblConsignacion objeto, int intIdPago)
        {
            TblConsignacion objeto_retorno = null;

            //objeto_retorno = Convertir(objeto);

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                // Consultar información pago actual
                objeto_retorno = ConsultarDispersionFondoCodigo(intIdPago);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro no encontrado.");

                // Actualizar objeto retorno con datos actualizados
                objeto_retorno.StrUsuario = objeto.StrUsuario;
                objeto_retorno.StrTercero = objeto.StrTercero;
                objeto_retorno.StrNombre = objeto.StrNombre;
                objeto_retorno.StrEntidad = objeto.StrEntidad;
                objeto_retorno.IntTipoCuenta = objeto.IntTipoCuenta;
                objeto_retorno.StrCuenta = objeto.StrCuenta;
                objeto_retorno.IntValor = objeto.IntValor;
                objeto_retorno.StrDocumento = objeto.StrDocumento;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;
                objeto_retorno.StrTransaccion = objeto.StrTransaccion;
                objeto_retorno.IntDocumento = objeto.IntDocumento;
                objeto_retorno.IntEmpresa = objeto.IntEmpresa;
                objeto_retorno.IntOrigen = objeto.IntOrigen;
                objeto_retorno.StrArchivo = objeto.StrArchivo;
                
                // 
                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntId);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina dispersión de fondo (consignación electrónica) por código.
        /// </summary>
        /// <param name="objeto">Objeto con datos del pago a eliminar.</param>
        /// <returns>objeto</returns>
        /// <author>Walter Rodriguez Castro</author>
        public TblConsignacion Eliminar(TblConsignacion objeto)
        {
            TblConsignacion objeto_retorno = null;

            try
            {
                objeto_retorno = ConsultarDispersionFondoCodigo(objeto.IntId);

                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Codigo '{0}''{1}'", objeto.IntId);

                ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

            return objeto_retorno;
        }
        #endregion
    }
}
