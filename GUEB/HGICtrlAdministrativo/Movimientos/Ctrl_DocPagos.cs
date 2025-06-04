using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
    public class Ctrl_DocPagos : BaseObject<TblDocPagos>
    {

        #region Constructores 

        public Ctrl_DocPagos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public void ElimniarPago(string codigo_transaccion, int documento)
        {
            TblDocPagos datos = (from item in context.TblDocPagos
                                 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                       && item.IntTipoRecibo.Equals(codigo_transaccion)
                                       && item.IntRecibo == documento
                                 select item).FirstOrDefault();

            if (datos != null)
            {
                this.Delete(datos);
            }
        }


        public decimal GetPagoTotalBanco(string TipoRecibo, long Recibo)
        {

            var naturaleza = GetTransaccionNaturaleza(TipoRecibo, true);

            decimal valorD = GetValorBanco(TipoRecibo, Recibo, 1);
            decimal valorC = GetValorBanco(TipoRecibo, Recibo, 2);

            if (naturaleza == 1)
            {
                return valorD - valorC;

            }
            else
            {
                return valorC - valorD;
            }


        }

        public decimal GetValorBanco(string TipoRecibo, long Recibo, int naturaleza)
        {

            var result = context.TblDocPagos
                        .Join(
                            context.TblForPagos,
                            docPago => new { docPago.IntEmpresa, docPago.IntTipoRecibo, docPago.IntRecibo },
                            forPago => new { forPago.IntEmpresa, forPago.IntTipoRecibo, forPago.IntRecibo },
                            (docPago, forPago) => new { docPago, forPago }
                        )
                        .Where(joined =>
                            joined.docPago.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa &&
                            joined.docPago.IntTipoRecibo == TipoRecibo &&
                            joined.docPago.IntRecibo == Recibo &&
                            joined.forPago.IntNaturaleza == naturaleza
                        )
                        .GroupBy(joined => new { joined.docPago.IntEmpresa, joined.docPago.IntRecibo, joined.docPago.IntTipoRecibo })
                        .Select(group => new
                        {
                            IntEmpresa = group.Key.IntEmpresa,
                            IntRecibo = group.Key.IntRecibo,
                            IntTipoRecibo = group.Key.IntTipoRecibo,
                            SumaDeIntValor = group.Sum(x => x.forPago.IntValor)
                        })
                        .ToList();

            foreach (var item in result)
            {
                return item.SumaDeIntValor;
            }
            return 0;
        }


        public decimal GetPagoTotalDetalle(string TipoRecibo, long Recibo)
        {

            var naturaleza = GetTransaccionNaturaleza(TipoRecibo, false);

            decimal valorD = GetTotalDetalle(TipoRecibo, Recibo, 1);
            decimal valorC = GetTotalDetalle(TipoRecibo, Recibo, 2);

            if (naturaleza == 1)
            {
                return valorD - valorC;

            }
            else
            {
                return valorC - valorD;
            }


        }

        public decimal GetTotalDetalle(string TipoRecibo, long Recibo, int naturaleza)
        {

            var resultado = context.TblDocPagos
                             .Join(
                                 context.TblDetallePagos,
                                 docPago => new { docPago.IntEmpresa, docPago.IntTipoRecibo, docPago.IntRecibo },
                                 detallePago => new { detallePago.IntEmpresa, detallePago.IntTipoRecibo, detallePago.IntRecibo },
                                 (docPago, detallePago) => new { docPago, detallePago }
                             )
                             .Where(joined =>
                                 joined.docPago.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa &&
                                 joined.docPago.IntTipoRecibo == TipoRecibo &&
                                 joined.docPago.IntRecibo == Recibo &&
                                 joined.detallePago.IntNaturaleza == naturaleza
                             )
                             .GroupBy(joined => new { joined.docPago.IntEmpresa, joined.docPago.IntRecibo, joined.docPago.IntTipoRecibo })
                             .Select(group => new
                             {
                                 Empresa = group.Key.IntEmpresa,
                                 Recibo = group.Key.IntRecibo,
                                 TipoRecibo = group.Key.IntTipoRecibo,
                                 SumaDeIntValor = group.Sum(x => x.detallePago.IntPago)
                             })
                             .ToList();

            foreach (var item in resultado)
            {
                return item.SumaDeIntValor;
            }
            return 0;
        }

        public byte GetTransaccionNaturaleza(string PTransaccion, bool BolBanco)
        {
            try
            {

                int empresaActual = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                // Valor por defecto
                byte result = 1;

                // Obtener IntTipoPago
                int intTipo = context.TblTransacciones
                                .Where(t => t.IntIdTransaccion == PTransaccion && t.IntEmpresa == empresaActual)
                                .Select(t => t.IntTipoPago)
                                .FirstOrDefault();

                // Obtener IntOperacionDoc
                int intOperacion = context.TblTransacciones
                                .Where(t => t.IntIdTransaccion == PTransaccion && t.IntEmpresa == empresaActual)
                                .Select(t => t.IntOperacionDoc)
                                .FirstOrDefault();

                // Calcular IntTipo
                if (intTipo == 2)
                {
                    intTipo = -1;
                }

                // Calcular IntNat
                int intNat = intTipo * intOperacion;
                if (intNat >= 0)
                {
                    intNat = 2;
                }
                else
                {
                    intNat = 1;
                }

                // Evaluar BolBanco y asignar resultado
                if (BolBanco)
                {
                    switch (intNat)
                    {
                        case 1:
                            result = 2;
                            break;
                    }
                }
                else
                {
                    result = (byte)intNat;
                }

                return result;

            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener la naturaleza de la transacción.", ex);
            }
        }

        /// <summary>
        /// Obtiene la lista de pagos para la consulta general
        /// </summary>
        /// <param name="codigo_transaccion"></param>
        /// <param name="fecha_inicial"></param>
        /// <param name="fecha_final"></param>
        /// <param name="numero_pago"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public List<TblDocPagos> ConsultarGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_pago, string tercero)
        {

            long num_doc = -1;
            long.TryParse(numero_pago, out num_doc);
            int tipo_pago = TipoTransaccion.Pagos.GetHashCode();
            List<string> Lstcodigo_transaccion = null;

            if (num_doc > 0)
            {
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(2);

                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();


                Lstcodigo_transaccion = transaccionesPermitidas
                    .Select(e => e.IntIdTransaccion.ToString())
                    .ToList();

                fecha_inicial = fecha_inicial.Date;

                fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

                if (string.IsNullOrEmpty(tercero))
                {
                    tercero = "*";
                }

                var datos_doc = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblTransacciones")
                                 where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                  && Doc.TblTransacciones.IntCausacion == tipo_pago
                                  && Doc.IntRecibo == num_doc
                                  && (Lstcodigo_transaccion.Contains(Doc.TblTransacciones.IntIdTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                                 select Doc).ToList();

                return datos_doc;

            }

            if (string.IsNullOrEmpty(codigo_transaccion))
            {
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(2);

                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();

                Lstcodigo_transaccion = transaccionesPermitidas
                    .Select(e => e.IntIdTransaccion.ToString())
                    .ToList();

            }
            else
            {
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

            if (string.IsNullOrEmpty(tercero))
            {
                tercero = "*";
            }

            var datos = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos").Include("TblTransacciones")
                         where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && Doc.TblTransacciones.IntCausacion == tipo_pago
                         && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                         && (Lstcodigo_transaccion.Contains(Doc.IntTipoRecibo.ToString()) || codigo_transaccion.Equals("*"))
                         && ((Doc.StrTercero.Equals(tercero)) || tercero.Equals("*"))
                         select Doc).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblDocPagos ConsultarPorCodigo(string codigo_transaccion, int documento)
        {
            var datos = (from item in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTipoRecibo.Equals(codigo_transaccion)
                               && item.IntRecibo == documento
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene un documento de pago por el id de seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <param name="LazyLoading">Indica si quiere consultar con LazyLoading</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos ConsultarPorCodigo(Guid id_seguridad, bool LazyLoading = false)
        {
            context.Configuration.LazyLoadingEnabled = LazyLoading;

            var datos = (from item in context.TblDocPagos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene un documento de pago por el id de seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <param name="LazyLoading">Indica si quiere consultar con LazyLoading</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos ConsultarPorClave(string tipo_recibo, int recibo, bool LazyLoading = false)
        {
            context.Configuration.LazyLoadingEnabled = LazyLoading;

            var datos = (from item in context.TblDocPagos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTipoRecibo == tipo_recibo
                               && item.IntRecibo == recibo
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Retorna el consecutivo del detalle documento en el cual esta en ese momento
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <returns>int</returns>
        public int ConsultarPagoConsecutivo(string codigo_transaccion)
        {

            var datos = (from item in context.TblDocPagos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTipoRecibo.Equals(codigo_transaccion)
                         select item).OrderByDescending(x => x.IntRecibo).Take(1).FirstOrDefault();

            if (datos != null)
            {
                return datos.IntRecibo;
            }
            else
            {
                return 0;
            }

        }


        /// <summary>
        /// Elimina un detalle documento
        /// </summary>
        /// <param name="objeto">TblDocPagos</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos Eliminar(TblDocPagos objeto)
        {
            TblDocPagos objeto_retorno = null;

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

            }

            return objeto_retorno;
        }
        /// <summary>
        /// Actaliza los datos del documento Pago
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>

        public TblDocPagos Actualizar(TblDocPagos objeto)
        {
            TblDocPagos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Edit(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

            }

            return objeto_retorno;
        }


        /// <summary>
        /// Obtiene los documentos de pago para el proceso de contabilizacion
        /// </summary>
        /// <param name="codigo_transaccion">numero de la transaccion</param>
        /// <param name="fecha_inicial">rango de fecha incial</param>
        /// <param name="fecha_final">rango de fecha final</param>
        /// <param name="numero_documento">numero del documento</param>
        /// <param name="incluye_sincronizado">Indica si incluye los documentos que ya fueron sinconronizados a contabilidad</param>
        /// <returns></returns>
        public List<TblDocPagos> ConsultarContabilizar(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, bool incluye_sincronizado)
        {

            long num_doc = -1;
            long.TryParse(numero_documento, out num_doc);

            if (num_doc > 0)
            {
                var datos_Documento = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos")
                                       where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                             && Doc.IntRecibo == num_doc
                                             && ((Doc.TblDetallePagos.Count > 0) || (Doc.TblForPagos.Count > 0))
                                       select Doc).ToList();

                return datos_Documento;
            }

            List<string> Lstcodigo_transaccion = null;
            if (string.IsNullOrEmpty(codigo_transaccion))
            {
                codigo_transaccion = "*";
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }
            else
            {
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);


            int contabilizado = 0;

            if (incluye_sincronizado == true)
            {
                contabilizado = 2;
            }

            var datos = (from Doc in context.TblDocPagos.Include("TblDetallePagos").Include("TblForPagos").Include("TblTransacciones")
                         where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                               && (Lstcodigo_transaccion.Contains(Doc.IntTipoRecibo.ToString()) || codigo_transaccion.Equals("*"))
                               && ((Doc.TblDetallePagos.Count > 0) || (Doc.TblForPagos.Count > 0))
                               && Doc.TblTransacciones.IntCausacion == 2
                         select Doc).ToList();

            return datos;
        }

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicio
        /// </summary>
        /// <param name="objeto_bd">objeto de base de datos</param>
        /// <param name="objeto_completo">indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns>objeto de servicio</returns>
        public PagoDetallado Convertir(TblDocPagos objeto_bd)
        {
            try
            {
                PagoDetallado retorno = new PagoDetallado();
                Ctrl_FuncionesBD ctrl_FuncionesBD = new Ctrl_FuncionesBD(autenticacion);

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocPagos", "PagoDetallado"));

                retorno.Transaccion = objeto_bd.IntTipoRecibo;
                retorno.Documento = objeto_bd.IntRecibo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Vinculado = objeto_bd.IntVinculado;
                retorno.Recibido = objeto_bd.IntPago.HasValue ? objeto_bd.IntRecibido.Value : 0;
                retorno.Observaciones = objeto_bd.StrObservaciones;
                retorno.Estado = objeto_bd.IntEstado.HasValue ? objeto_bd.IntEstado.Value : (short)0;
                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.FechaPago = objeto_bd.DatFechaPago;
                retorno.Beneficiario = objeto_bd.StrBeneficiario;
                retorno.Pago = objeto_bd.IntPago.HasValue ? objeto_bd.IntPago.Value : 0;
                retorno.Diferencia = objeto_bd.IntDiferencia.HasValue ? objeto_bd.IntDiferencia.Value : 0;
                retorno.Exportado = objeto_bd.IntExportado.HasValue ? objeto_bd.IntExportado.Value : (short)0;
                retorno.Copia = objeto_bd.StrCopia;
                retorno.FechaGraba = objeto_bd.DatFechaGra.Value;
                retorno.UsuarioGraba = objeto_bd.StrUsuarioGra;
                retorno.Caja = objeto_bd.IntCaja;
                retorno.Impresiones = objeto_bd.Impresiones.HasValue ? objeto_bd.Impresiones.Value : 0;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.MontoEscrito = objeto_bd.IntPago.HasValue ? ctrl_FuncionesBD.MontoEscrito(retorno.Pago.Value, "PESOS") : "";

                PagoDetalle pago_detalle = new PagoDetalle();
                PagoForma pago_forma = new PagoForma();

                Ctrl_Vinculados vinculado = new Ctrl_Vinculados(autenticacion);
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

                if (objeto_bd.TblDetallePagos.Any())
                    retorno.PagoDetalle = (from detalle_pago in objeto_bd.TblDetallePagos select pago_detalle.Convertir(detalle_pago)).ToList();
                if (objeto_bd.TblForPagos.Any())
                    retorno.PagoForma = (from forma_pago in objeto_bd.TblForPagos select pago_forma.Convertir(forma_pago)).ToList();
                if (objeto_bd.TblTerceros != null)
                    retorno.Tercero = ctrl_Terceros.ConvertirWS(objeto_bd.TblTerceros);
                if (objeto_bd.TblTerceros.TblVinculados != null)
                    retorno.DescripcionVinculado = vinculado.ConvertirWS(objeto_bd.TblTerceros.TblVinculados.Where(datos => datos.IntIdVinculado.Equals(objeto_bd.IntVinculado)).FirstOrDefault()).Nombre;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="tbl_pagos" type="TblDocPagos">objeto de base de datos</param>
        /// <returns type="DocumentoPagos">objeto de servicios</returns>
        public DocumentoPagos ConvertirWS(TblDocPagos objeto_bd)
        {
            try
            {
                DocumentoPagos retorno = new DocumentoPagos();
                Ctrl_FuncionesBD ctrl_FuncionesBD = new Ctrl_FuncionesBD(autenticacion);

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocPagos", "DocumentoPagos"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Transaccion = objeto_bd.IntTipoRecibo;
                retorno.Documento = objeto_bd.IntRecibo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Vinculado = objeto_bd.IntVinculado;
                retorno.Recibido = objeto_bd.IntPago.HasValue ? objeto_bd.IntRecibido.Value : 0;
                retorno.Observaciones = objeto_bd.StrObservaciones.FormatString();
                retorno.Estado = objeto_bd.IntEstado.HasValue ? objeto_bd.IntEstado.Value : (short)0;
                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.FechaPago = objeto_bd.DatFechaPago;
                retorno.Beneficiario = objeto_bd.StrBeneficiario;
                retorno.Pago = objeto_bd.IntPago.HasValue ? objeto_bd.IntPago.Value : 0;
                retorno.Diferencia = objeto_bd.IntDiferencia.HasValue ? objeto_bd.IntDiferencia.Value : 0;
                retorno.Exportado = objeto_bd.IntExportado.HasValue ? objeto_bd.IntExportado.Value : (short)0;
                retorno.Copia = objeto_bd.StrCopia;
                retorno.FechaGraba = objeto_bd.DatFechaGra.Value;
                retorno.UsuarioGraba = objeto_bd.StrUsuarioGra;
                retorno.Caja = objeto_bd.IntCaja;
                retorno.Impresiones = objeto_bd.Impresiones.HasValue ? objeto_bd.Impresiones.Value : 0;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                if (retorno.Pago.Value > 0)
                    retorno.MontoEscrito = objeto_bd.IntPago.HasValue ? ctrl_FuncionesBD.MontoEscrito(retorno.Pago.Value, "PESOS") : "";

                retorno.ParametroDoc = (!string.IsNullOrWhiteSpace(objeto_bd.StrParametroDoc)) ? objeto_bd.StrParametroDoc : "0";

                PagoDetalle pago_detalle = new PagoDetalle();

                if (objeto_bd.TblDetallePagos != null || objeto_bd.TblDetallePagos.Count > 0)
                    retorno.PagoDetalle = (from detalle_pago in objeto_bd.TblDetallePagos select pago_detalle.Convertir(detalle_pago)).ToList();

                PagoForma pago_forma = new PagoForma();

                if (objeto_bd.TblForPagos.Any())
                    retorno.PagoForma = (from forma_pago in objeto_bd.TblForPagos select pago_forma.Convertir(forma_pago)).ToList();

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="cargo" type="DocumentoPagos">objeto de servicios</param>
        /// <param name="_objeto_ws" >indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns type="TblDocPagos">objeto de base de datos</returns>
        public TblDocPagos Convertir(DocumentoPagos objeto_ws)
        {
            try
            {
                TblDocPagos retorno = new TblDocPagos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "DocumentoPagos", "DocumentoPagos"));

                //objeto_ws.Validar();
                PagoDetalle pagoDetalle = new PagoDetalle();
                PagoForma pagoForma = new PagoForma();

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTipoRecibo = objeto_ws.Transaccion;
                retorno.IntRecibo = objeto_ws.Documento;
                retorno.DatFecha = objeto_ws.Fecha.Date;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.IntVinculado = objeto_ws.Vinculado;
                retorno.IntRecibido = objeto_ws.Recibido;
                retorno.StrObservaciones = objeto_ws.Observaciones.FormatString();
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFechaPago = objeto_ws.FechaPago.Date;
                retorno.StrBeneficiario = objeto_ws.Beneficiario;
                retorno.IntPago = objeto_ws.Pago;
                retorno.IntDiferencia = objeto_ws.Diferencia;
                retorno.IntExportado = objeto_ws.Exportado;
                retorno.StrCopia = objeto_ws.Copia;
                retorno.DatFechaGra = objeto_ws.FechaGraba;
                retorno.StrUsuarioGra = objeto_ws.UsuarioGraba;
                retorno.IntCaja = objeto_ws.Caja;
                retorno.Impresiones = objeto_ws.Impresiones;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.StrMoneda = (!string.IsNullOrEmpty(objeto_ws.Moneda) ? objeto_ws.Moneda : "0");
                retorno.StrParametroDoc = (!string.IsNullOrEmpty(objeto_ws.ParametroDoc)) ? objeto_ws.ParametroDoc : "0";
                retorno.IntPosFechado = 0;

                if (objeto_ws.PagoDetalle.Any())
                {
                    foreach (var detalle_pago in objeto_ws.PagoDetalle)
                    {
                        retorno.TblDetallePagos.Add(pagoDetalle.Convertir(detalle_pago));
                    }
                }

                if (objeto_ws.PagoForma.Any())
                {
                    foreach (var forma_pago in objeto_ws.PagoForma)
                    {
                        retorno.TblForPagos.Add(pagoForma.Convertir(forma_pago));
                    }
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #endregion

    }
}
