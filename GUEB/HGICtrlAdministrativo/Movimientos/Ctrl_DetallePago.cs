using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
    public class Ctrl_DetallePago : BaseObject<TblDetallePagos>
    {
        #region Controlador
        public Ctrl_DetallePago(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Consultar


        #region Objetos


        public class DetallePagoDto
        {
            public string IntTipoRecibo { get; set; }
            public int IntRecibo { get; set; }
            public DateTime DatFecha { get; set; }
            public decimal IntPago { get; set; }
            public string StrConcepto { get; set; }
        }

        #endregion

        public List<TblDetallePagos> ConsultarPorDocumento(string transaccion, int documento)
        {
            var datos = (from item in context.TblDetallePagos
                         where item.IntTransaccion.Equals(transaccion)
                         && item.IntDocumento == documento
                         select item).ToList();

            return datos;
        }



        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblDetallePagos> Consultar()
        {
            var datos = (from item in context.TblDetallePagos
                         select item).ToList();

            return datos;
        }

        public TblDetallePagos ConsultarPorIdSeguridad(Guid codigo)
        {
            var datos = (from item in context.TblDetallePagos
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblDetallePagos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblDetallePagos
                         where item.IntTipoRecibo == codigo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="tipo"></param>
        /// <param name="recibo"></param>
        /// <returns></returns>
        public int ConsultarConsecutivo(string tipo, int recibo)
        {
            if (string.IsNullOrEmpty(tipo))
                throw new ApplicationException("No se encontró el tipo.");
            int datos = 0;
            try
            {
                datos = (from item in context.TblDetallePagos
                         where item.IntTipoRecibo == tipo
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntRecibo == recibo
                         select item).Max(x => x.IntRegistro);
            }
            catch (Exception)
            {
                return 0;
            }

            return datos;
        }

        /// <summary>
        /// Consulta detalle pago por id de seguridad
        /// </summary>
        /// <param name="id_seguridad">id de seguridad</param>
        /// <returns></returns>
        public TblDetallePagos ConsultarIdSeguridad(Guid id_seguridad)
        {

            var datos = (from item in context.TblDetallePagos
                         where item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }


        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDetallePagos Insertar(TblDetallePagos objeto, bool descarga = false)
        {
            TblDetallePagos objeto_retorno = null;

            try
            {

                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion_documento = _transaccion.Consultar(objeto.IntTransaccion);
                TblTransacciones transaccion_pago = _transaccion.Consultar(objeto.IntTipoRecibo);
                Ctrl_Documentos documento_cartera = new Ctrl_Documentos(autenticacion);
                TblDocumentos doc_cartera = documento_cartera.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (doc_cartera == null)
                {
                    throw new ApplicationException(string.Format("Documento {0} no existe para la transacción {1}, desea crearlo?", objeto.IntDocumento, objeto.IntTransaccion));
                }

                //Ubico el registro mas alto y le sumamos uno para que tenga orden				
                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto.StrTercero2 = (string.IsNullOrEmpty(objeto.StrTercero2)) ? "0" : objeto.StrTercero2;
                objeto.StrCCosto = doc_cartera.StrCCosto;
                objeto.StrSubCCosto = doc_cartera.StrSubCCosto;
                objeto.StrGrupo = (string.IsNullOrEmpty(objeto.StrGrupo)) ? "0" : objeto.StrGrupo;
                objeto.StrTipoCartera = (string.IsNullOrEmpty(objeto.StrTipoCartera)) ? "0" : objeto.StrTipoCartera;
                objeto.StrSucursal = doc_cartera.StrSucursal;
                objeto.IdSeguridad = (objeto.IdSeguridad == null || objeto.IdSeguridad == Guid.Empty) ? Guid.NewGuid() : objeto.IdSeguridad;
                objeto.StrTercero = (string.IsNullOrEmpty(objeto.StrTercero)) ? "0" : objeto.StrTercero;
                objeto.StrCuentaPCGA = (string.IsNullOrEmpty(objeto.StrCuentaPCGA)) ? "0" : objeto.StrCuentaPCGA;
                objeto.StrCuentaNIIF = (string.IsNullOrEmpty(objeto.StrCuentaNIIF)) ? "0" : objeto.StrCuentaNIIF;
                objeto.IntDocRef = (string.IsNullOrEmpty(objeto.IntDocRef)) ? "" : objeto.IntDocRef;
                objeto.IntCuota = (objeto.IntCuota == 0) ? 1 : objeto.IntCuota;

                //Si estan descargand un pago, debe colocar concepto y cuentas por defecto.
                if (descarga == true)
                {
                    //Se valida si la edicion es mayor a 1 para que busque el concepto segun el origen
                    if (autenticacion.App_Edicion_Codigo > 1)
                    {
                        Ctrl_ProductosClase _clase = new Ctrl_ProductosClase(autenticacion);
                        TblClases clase = _clase.Consultar(doc_cartera.StrClase);

                        if (transaccion_pago.IntOrigenConceptoPago == 0)
                        {
                            objeto.StrConcepto = clase.StrConcepto;
                        }
                        else
                        {
                            objeto.StrConcepto = transaccion_pago.StrConceptoPago;
                        }
                    }
                    else
                    {
                        objeto.StrConcepto = transaccion_pago.StrConceptoPago;
                    }

                    Ctrl_ConceptosPago _concepto = new Ctrl_ConceptosPago(autenticacion);
                    TblConceptosPago concepto = new TblConceptosPago();
                    concepto = _concepto.Consultar(objeto.StrConcepto);

                    objeto.StrCuentaPCGA = concepto.StrCuentaPCGA;
                    objeto.StrCuentaNIIF = concepto.StrCuentaNIIF;

                    //si al descargar la cartera la transaccion aplica a cxc  toma naturaleza 2
                    if (transaccion_documento.IntCxC == 1)
                        objeto.IntNaturaleza = 2;

                    //si al descargar la cartera la transaccion aplica a cXP  toma naturaleza 1 
                    if (transaccion_documento.IntCxP == 1)
                        objeto.IntNaturaleza = 1;

                }

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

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
        public TblDetallePagos Eliminar(TblDetallePagos objeto)
        {
            TblDetallePagos objeto_retorno = null;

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
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

            return objeto_retorno;
        }
        #endregion


        #region GestionTerceros

        //  consultar  pagos de gestion de  terceros 
        public List<DetallePagoDto> ConsultarPagosGestionTerceros(string codigo_transaccion, int codigo_documento)
        {
            var datos = (from item in context.TblDetallePagos
                         join doc in context.TblDocPagos
                         on new { item.IntEmpresa, item.IntTipoRecibo, item.IntRecibo } equals  new { doc.IntEmpresa, doc.IntTipoRecibo, doc.IntRecibo }
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == codigo_documento
                         select new DetallePagoDto
                         {
                             IntTipoRecibo = item.IntTipoRecibo,
                             IntRecibo = item.IntRecibo,
                             DatFecha = doc.DatFecha,
                             IntPago = item.IntPago,
                             StrConcepto = item.StrConcepto
                         }).ToList();

            return datos;
        }

        #endregion
    }
}
