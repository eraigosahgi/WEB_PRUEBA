using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.HGIServiciosWeb;
using HGICtrlGeneral.Terceros;

namespace HGICtrlContable.Movimientos
{
    public class Ctrl_ConCertificados : BaseObject<Ctrl_ConCertificados>
    {
        #region Constructores
        public Ctrl_ConCertificados(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region ObtenerDocumentos
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de DetalleCertificadoRetencion dependiendo del modo modo_contable, la fechas
        /// inicio y final, cuenta de inicio y final, y el codigo de tercero en este se puede usar el *
        /// </summary>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="cuenta_inicial">cuenta_inicial</param>
        /// <param name="cuenta_final">cuenta_final</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="modo_contable">modo_contable</param>
        /// <returns>Lista de tipo DetalleCertificadoRetencion</returns>.

        public List<CertificadoRetencion> ObtenerDocumentos(DateTime fecha_inicio, DateTime fecha_final, string cuenta_inicial, string cuenta_final, string codigo_tercero, string modo_contable)
        {
            try
            {
                List<DetalleCertificadoRetencion> _reporte = ObtenerReporte(fecha_inicio, fecha_final, cuenta_inicial, cuenta_final, codigo_tercero, modo_contable);

                List<CertificadoRetencion> lista_cert_ret = new List<CertificadoRetencion>();

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

                IEnumerable<string> terceros = _reporte.Select(_y => _y.Tercero).Distinct();

                foreach (var itemTer in terceros)
                {
                    List<DetalleCertificadoRetencion> lista_det_cert_ret = new List<DetalleCertificadoRetencion>();
                    CertificadoRetencion cert_ret = new CertificadoRetencion();

                    lista_det_cert_ret.AddRange(_reporte.Where(_x => _x.Tercero.Equals(itemTer)));

                    // Obtiene todos los datos del tercero que está en el itemTer.

                    TblTerceros tercero = ctrl_Terceros.ConsultarPorCodigo(itemTer);

                    // Adiciona a CertificadoRetencion el tercero, pero antes lo convierte a objeto.
                    Ctrl_Terceros tercero_convertir = new Ctrl_Terceros(autenticacion);
                    cert_ret.Tercero = tercero_convertir.ConvertirWS(tercero, true);

                    cert_ret.DetalleCertificado = lista_det_cert_ret;
                    lista_cert_ret.Add(cert_ret);
                }

                return lista_cert_ret;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        public List<DetalleCertificadoRetencion> ObtenerReporte(DateTime fecha_inicio, DateTime fecha_final, string cuenta_inicial, string cuenta_final, string codigo_tercero, string modo_contable)
        {
            try
            {

                // constantes
                string nit_dian = "800197268";
                int periodo_cierre = 13;
                string comprobante_saldos = "0";

                if (modo_contable.Equals("PCGA"))
                {
                    var datos = (from item in context.TblConDetalleDocumentos
                                 join documento in context.TblConDocumentos on item.StrComprobante equals documento.StrComprobante
                                 join pcga in context.TblPlanContablePCGA on item.StrCuentaPCGA equals pcga.StrIdCuenta
                                 where item.IntDocumento == documento.IntDocumento
                                 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                 && !documento.StrComprobante.Equals(comprobante_saldos)
                                 && documento.IntPeriodo < periodo_cierre
                                 && (!item.StrTercero.Equals(nit_dian) && item.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))

                                 && string.Compare(item.StrCuentaPCGA.Substring(0, cuenta_inicial.Length), cuenta_inicial) >= 0
                                 && string.Compare(item.StrCuentaPCGA.Substring(0, cuenta_final.Length), cuenta_final) <= 0

                                 && (item.DatFecha >= fecha_inicio && item.DatFecha <= fecha_final)
                                 group item by new { item.IntEmpresa, item.StrTercero, item.StrCuentaPCGA, pcga.StrDescripcion } into result
                                 orderby result.Key.StrTercero, result.Key.StrCuentaPCGA
                                 select new DetalleCertificadoRetencion
                                 {
                                     Empresa = result.Key.IntEmpresa,
                                     Tercero = result.Key.StrTercero,
                                     Valor = result.Sum(_x => (_x.IntDebito - _x.IntCredito) * (-1)),
                                     Base1 = result.Sum(_x => (_x.IntDebito == 0) ? (_x.IntBase) : (_x.IntBase * -1)),
                                     Base2 = result.Sum(_x => (_x.IntDebito == 0) ? (_x.IntBase2) : (_x.IntBase2 * -1)),
                                     Modo = "PCGA",
                                     Cuenta = result.Key.StrCuentaPCGA,
                                     Descripcion = result.Key.StrDescripcion
                                 }).ToList();

                    return datos;
                }
                else if (modo_contable.Equals("NIIF"))
                {
                    var datos = (from item in context.TblConDetalleDocumentos
                                 join documento in context.TblConDocumentos on item.StrComprobante equals documento.StrComprobante
                                 join niif in context.TblPlanContableNIIF on item.StrCuentaNIIF equals niif.StrIdCuenta
                                 where item.IntDocumento == documento.IntDocumento
                                 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                 && !documento.StrComprobante.Equals(comprobante_saldos)
                                 && documento.IntPeriodo < periodo_cierre
                                 && (!item.StrTercero.Equals(nit_dian) && item.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))

                                 && string.Compare(item.StrCuentaNIIF.Substring(0, cuenta_inicial.Length), cuenta_inicial) >= 0
                                 && string.Compare(item.StrCuentaNIIF.Substring(0, cuenta_final.Length), cuenta_final) <= 0

                                 && (item.DatFecha >= fecha_inicio && item.DatFecha <= fecha_final)
                                 group item by new { item.IntEmpresa, item.StrTercero, item.StrCuentaNIIF, niif.StrDescripcion } into result
                                 orderby result.Key.StrTercero, result.Key.StrCuentaNIIF
                                 select new DetalleCertificadoRetencion
                                 {
                                     Empresa = result.Key.IntEmpresa,
                                     Tercero = result.Key.StrTercero,
                                     Valor = result.Sum(_x => (_x.IntDebito - _x.IntCredito) * (-1)),
                                     Base1 = result.Sum(_x => (_x.IntDebito == 0) ? (_x.IntBase) : (_x.IntBase * -1)),
                                     Base2 = result.Sum(_x => (_x.IntDebito == 0) ? (_x.IntBase2) : (_x.IntBase2 * -1)),
                                     Modo = "NIIF",
                                     Cuenta = result.Key.StrCuentaNIIF,
                                     Descripcion = result.Key.StrDescripcion
                                 }).ToList();

                    return datos;
                }
                else
                    throw new ApplicationException(string.Format("Error - El modo contable {0} no existe; indique PCGA o NIIF.", modo_contable));

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
            #endregion

        }
    }
}
