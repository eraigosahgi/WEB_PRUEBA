using FworkHgi;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGInetControladores;
using System;
using System.Collections.Generic;
using System.Data;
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

        public TblDocPagos Insertar(TblDocPagos objeto)
        {
            TblDocPagos objeto_retorno = null;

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

        #region Servicios Web 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Insertar los documentos de pagos en la base de datos
        /// </summary>
        /// <param name="documentos_pagos">documentos_pagos</param>
        /// <returns>Datos de los documentos de pagos creados</returns>
        public List<DocumentoPagos> Agregar(List<DocumentoPagos> documentos_pagos)
        {
            DocumentoPagos _pago = new DocumentoPagos();
            List<DocumentoPagos> docs_retorno = new List<DocumentoPagos>();
            try
            {
                //// establece la configuración regional
                //LibreriaGlobalHGInet.Formato.ConfiguracionRegional.Predeterminar();

                TblTransacciones transaccion = new TblTransacciones { IntIdTransaccion = "" };
                ObjVariablesGlobales obj_variables_globales = null;
                foreach (var item in documentos_pagos)
                {
                    bool agrego_documento = false;

                    try
                    {
                        _pago = item;

                        TblDocPagos tmp_pago = null;

                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();
                        else
                        {
                            tmp_pago = ConsultarPorCodigo(item.IdSeguridad);

                            //if (tmp_pago != null)
                            //    tmp_pago.GenericDetach<TblDocPagos>();
                        }

                        //valida si el documento existe y lo agrega 
                        if (tmp_pago == null)
                        {
                            if (item.Documento <= 0)
                                item.Documento = ObtenerConsecutivo(item.Empresa, item.Transaccion);

                            // agrega el encabezado del documento
                            tmp_pago = Agregar(item);
                        }
                        else
                        {
                            //Valida si el objeto enviado es igual al que se tiene en la BD
                            if (!tmp_pago.IntTipoRecibo.Equals(item.Transaccion))
                                throw new ApplicationException("El documento no coincide con la transacción enviada");
                            else if (tmp_pago.IntEmpresa != item.Empresa)
                                throw new ApplicationException("El documento no coincide con la empresa enviada");

                            //Se actualiza la demas informacion segun objeto enviado
                            tmp_pago = Actualizar(item);

                            //Elimino detalle que tengo en BD, para ingresar informacion del objeto enviado
                            Ctrl_DetallePago _detalle_documento = new Ctrl_DetallePago(autenticacion);
                            _detalle_documento.EliminarDetalle(tmp_pago.IntEmpresa, tmp_pago.IntTipoRecibo, tmp_pago.IntRecibo, "*");

                            //Elimino Forma de pago que tengo en BD, para ingresar informacion del objeto enviado
                            Ctrl_FormasPago _detalle_banco = new Ctrl_FormasPago(autenticacion);
                            _detalle_banco.EliminarFormaPago(tmp_pago.IntEmpresa, tmp_pago.IntTipoRecibo, tmp_pago.IntRecibo, "*");
                        }

                        // obtiene la transacción
                        if (!transaccion.IntIdTransaccion.Equals(item.Transaccion))
                        {
                            // establecer conexión
                            //   Cl_Conexion.Establecer(this.IdAplicativo, this.Conexion.EmpresaNit, this.CodigoEmpresa, item.Ano, item.Periodo, this.Usuario, this.Conexion.EmpresaServidor, this.Conexion.EmpresaBaseDatos, this.Conexion.UsuarioBaseDatos, this.Conexion.ClaveBaseDatos, this.Conexion.ModoAutenticacion.ToString());

                            // obtiene la información de la transacción
                            DataTable Transacciones = Cl_FuncionesBD.GetTabla("TblTransacciones", item.Transaccion, 0, ref obj_variables_globales);

                            // convierte el DataTable al objeto
                            transaccion = ConexionDatosHGInet.Convertir.DataTableToList2<TblTransacciones>(Transacciones).FirstOrDefault();
                        }

                        agrego_documento = true;

                        // agrega los detalles del documento de pago
                        if (item.PagoDetalle != null && item.PagoDetalle.Any())
                        {
                            Ctrl_DetallePago _detalle_documento = new Ctrl_DetallePago(autenticacion);

                            // actualiza los detalles si se genera consecutivo automático
                            item.PagoDetalle = _detalle_documento.ActualizarNumeroDetalles(tmp_pago.IntRecibo, item.PagoDetalle);

                            // agrega los detalles del documento de pago
                            item.PagoDetalle = _detalle_documento.Agregar(item.PagoDetalle);
                        }

                        // agrega los detalles del documento de movimiento bancario
                        if (item.PagoForma != null && item.PagoForma.Any())
                        {
                            Ctrl_FormasPago _detalle_banco = new Ctrl_FormasPago(autenticacion);

                            // actualiza los movimientos bancarios si se genera consecutivo automático
                            item.PagoForma = _detalle_banco.ActualizarNumeroMovimientos(tmp_pago.IntRecibo, item.PagoForma);

                            // agrega los movimientos bancarios del documento de pago
                            item.PagoForma = _detalle_banco.Agregar(item.PagoForma);
                        }

                        // genera los procesos adicionales del ERP para el pago

                        TblDocPagos doc_procesado = new TblDocPagos();

                        //Totaliza y realiza los procesos auxiliares del documento, envia email.
                        doc_procesado = ProcesarPago(tmp_pago, transaccion);

                        //Añade el documento procesado a la lista de retorno

                        DocumentoPagos doc_retorno = Convertir(doc_procesado, false);

                        doc_retorno.PagoDetalle = item.PagoDetalle;
                        doc_retorno.PagoForma = item.PagoForma;

                        docs_retorno.Add(doc_retorno);

                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;

                        // proceso para eliminar la informacion del documento si presenta error después de agregar encabezado
                        try
                        {
                            if (agrego_documento)
                                RollBackDocumentoPago(_pago);
                        }
                        catch (Exception excepcion_roll)
                        {
                            error.Mensaje = string.Format("{0}  Error al realizar RollBack del Pago: {1}", error.Mensaje, excepcion_roll.Message);
                            throw;
                        }

                        // agrega el error en los detalles del documento de pago
                        if (item.PagoDetalle != null && item.PagoDetalle.Any())
                        {
                            foreach (var itemDetalle in item.PagoDetalle)
                            {
                                itemDetalle.Error = error;
                            }
                        }

                        // agrega el error en los detalles del documento de movimiento bancario
                        if (item.PagoForma != null && item.PagoForma.Any())
                        {
                            foreach (var itemMovBanco in item.PagoForma)
                            {
                                itemMovBanco.Error = error;
                            }
                        }
                    }
                }

                if (docs_retorno.Count() > 0)
                    return docs_retorno;
                else
                    return documentos_pagos;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el documento de pago en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos Agregar(DocumentoPagos documento, TblTransacciones transaccion = null)
        {
            try
            {
                //// establecer conexión
                //Cl_Conexion.Establecer(this.IdAplicativo, this.Conexion.EmpresaNit, this.CodigoEmpresa, documento.Ano, documento.Periodo, this.Usuario, this.Conexion.EmpresaServidor, this.Conexion.EmpresaBaseDatos, this.Conexion.UsuarioBaseDatos, this.Conexion.ClaveBaseDatos, this.Conexion.ModoAutenticacion.ToString());

                HGICtrlGeneral.Cl_VariablesGlobales.MostrarBarraEstado = false;
                ObjVariablesGlobales obj_variables_globales = null;

                Validaciones(documento);

                // agrega el encabezado del documento de pago
                TblDocPagos pago = Convertir(documento);

                if (string.IsNullOrWhiteSpace(pago.StrVendedor))
                {
                    Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);

                    TblEmpresas datos_empresa = clase_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    if (datos_empresa != null)
                        pago.StrVendedor = datos_empresa.StrVendedorDocEcommerce;
                    else
                        pago.StrVendedor = "0";
                }


                // valida que el objeto no contenga error
                if (documento.Error != null)
                    return pago;

                // valida si la transacción es nula la obtiene
                if (transaccion == null)
                {
                    // obtiene la información de la transacción					
                    DataTable Transacciones = Cl_FuncionesBD.GetTabla("TblTransacciones", pago.IntTipoRecibo, 0, ref obj_variables_globales);

                    // convierte el DataTable al objeto
                    transaccion = ConexionDatosHGInet.Convertir.DataTableToList2<TblTransacciones>(Transacciones).FirstOrDefault();
                }

                // agrega encabezado pago
                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(autenticacion);
                var tbl_oldsw_pago = ctrl_Documentos.MapByReflection<TblDocPagos, ConexionDatosHGInet.TblDocPagos>(pago);
                var transaccion_conexion = ctrl_Documentos.MapByReflection<TblTransacciones, ConexionDatosHGInet.TblTransacciones>(transaccion);

                Respuesta respuesta_encabezado = Cl_FuncionesGenerales.GrabarPago(ref tbl_oldsw_pago, ref transaccion_conexion, true, true, null, null, ref obj_variables_globales);

                bool carga_excepcion = ctrl_Documentos.ValidarRespuesta(respuesta_encabezado.IdRespuesta);

                // si se genera error en el proceso lanza la excepción
                if (carga_excepcion && !string.IsNullOrWhiteSpace(respuesta_encabezado.Mensaje))
                    throw new ApplicationException(respuesta_encabezado.Mensaje, respuesta_encabezado.Excepcion);

                TblDocPagos tmp_documento = new TblDocPagos();
                tmp_documento = ObtenerIdSeguridad(documento.IdSeguridad);

                return tmp_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Encabezado Documento - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el documento de pago en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns>Datos del documento de pago actualizado</returns>
        public TblDocPagos Actualizar(DocumentoPagos documento)
        {
            try
            {
                // valida que el objeto no contenga error
                if (documento.Error != null)
                    return Convertir(documento);

                // valida los datos del documento de pago
                documento = Validar(documento, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblDocPagos documento_pago = Convertir(documento);

                if (string.IsNullOrWhiteSpace(documento_pago.StrVendedor))
                {
                    Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = clase_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    if (datos_empresa != null)
                        documento_pago.StrVendedor = datos_empresa.StrVendedorDocEcommerce;
                    else
                        documento_pago.StrVendedor = "0";
                }

                // actualiza el documento de pago en la base de datos
                this.Edit(documento_pago);

                return documento_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los documentos de pagos en la base de datos
        /// </summary>
        /// <param name="documentos_pagos"></param>
        /// <returns>Datos de los documentos de pagos creados</returns>
        public List<DocumentoPagos> Actualizar(List<DocumentoPagos> documentos_pagos)
        {
            try
            {
                foreach (var item in documentos_pagos)
                {
                    try
                    {
                        // actualiza el encabezado del documento de pago
                        TblDocPagos tmp_documento_pago = Actualizar(item);

                        // actualiza el número consecutivo del documento de pago
                        item.Documento = tmp_documento_pago.IntRecibo;

                        // actualiza los detalles del documento de pago
                        if (item.PagoDetalle != null && item.PagoDetalle.Any())
                        {
                            Ctrl_DetallePago _detalle_documento = new Ctrl_DetallePago(autenticacion);

                            // actualiza el número de los detalles
                            item.PagoDetalle = _detalle_documento.ActualizarNumeroDetalles(item.Documento, item.PagoDetalle);

                            // actualiza los detalles del documento de pago
                            item.PagoDetalle = _detalle_documento.Actualizar(item.PagoDetalle);
                        }

                        // actualiza los detalles del documento de movimiento bancario
                        if (item.PagoForma != null && item.PagoForma.Any())
                        {
                            Ctrl_FormasPago _detalle_banco = new Ctrl_FormasPago(autenticacion);
                            Ctrl_MovimientoBancario ctrl_MovimientoBancario = new Ctrl_MovimientoBancario(autenticacion);

                            // actualiza el número de los movimientos bancarios
                            item.PagoForma = _detalle_banco.ActualizarNumeroMovimientos(item.Documento, item.PagoForma);

                            // actualiza los movimientos bancarios del documento de pago
                            item.PagoForma = ctrl_MovimientoBancario.Actualizar(item.PagoForma);
                        }

                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;

                        // agrega el error en los detalles del documento de pago
                        if (item.PagoDetalle != null && item.PagoDetalle.Any())
                        {
                            foreach (var itemDetalle in item.PagoDetalle)
                            {
                                itemDetalle.Error = error;
                            }
                        }

                        // agrega el error en los detalles del documento de movimiento bancario
                        if (item.PagoForma != null && item.PagoForma.Any())
                        {
                            foreach (var itemMovBanco in item.PagoForma)
                            {
                                itemMovBanco.Error = error;
                            }
                        }
                    }
                }

                return documentos_pagos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB ******* 
        /// Elimina los documentos de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos Eliminar(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                TblDocPagos obj = new TblDocPagos();

                var _pago = (from documento in context.TblDocPagos
                             join transaccion in context.TblTransacciones on documento.IntTipoRecibo equals transaccion.IntIdTransaccion
                             where (documento.IntRecibo == numero_documento)
                             && (documento.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                             && (documento.IntEmpresa == empresa)
                             select documento).Distinct();

                if (_pago.Any())
                {
                    foreach (var item in _pago)
                    {
                        try
                        {
                            this.Delete(item);
                            obj = item;
                        }
                        catch (Exception excepcion)
                        {
                            Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                            throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                        }
                    }
                }

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB ******* 
        /// Obtiene los documentos de pagos
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <returns>Documento de pago<</returns>
        public TblDocPagos Consultar(int codigo_empresa, string codigo_transaccion, int documento)
        {
            try
            {
                var _informe = (from doc_pago in context.TblDocPagos
                                where doc_pago.IntEmpresa == (short)codigo_empresa
                                && doc_pago.IntTipoRecibo.Equals(codigo_transaccion)
                                && doc_pago.IntRecibo == documento
                                orderby doc_pago.IntTipoRecibo
                                select doc_pago).FirstOrDefault();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos de pagos
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="tercero">tercero</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de documentos pagos</returns>
        public List<TblDocPagos> ConsultarLista(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                var doc_num = 1;
                int.TryParse(numero_documento, out doc_num);
                DateTime desde = fecha_inicial.Date;
                DateTime hasta = fecha_final.Date.AddDays(1);

                var _documentos_pagos = (from documento_pago in context.TblDocPagos
                                         where (documento_pago.IntRecibo == doc_num || numero_documento.Equals("*"))
                                         && (documento_pago.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                         && (documento_pago.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                         && (documento_pago.DatFecha >= desde && documento_pago.DatFecha < hasta)
                                         orderby documento_pago.IntRecibo
                                         select documento_pago).Distinct().ToList();

                return _documentos_pagos;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Ejecuta el procedimiento para procesar el pago desde el ERP
        /// </summary>
        /// <param name="pago">pago</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>Datos del pago</returns>
        public TblDocPagos ProcesarPago(TblDocPagos pago, TblTransacciones transaccion = null)
        {
            try
            {
                //// establecer conexión
                //Cl_Conexion.Establecer(this.IdAplicativo, this.Conexion.EmpresaNit, this.CodigoEmpresa, pago.IntAno, pago.IntPeriodo, this.Usuario, this.Conexion.EmpresaServidor, this.Conexion.EmpresaBaseDatos, this.Conexion.UsuarioBaseDatos, this.Conexion.ClaveBaseDatos, this.Conexion.ModoAutenticacion.ToString());

                ObjVariablesGlobales obj_variables_globales = null;

                // valida si la transacción es nula la obtiene
                if (transaccion == null)
                {
                    // obtiene la información de la transacción
                    DataTable Transacciones = Cl_FuncionesBD.GetTabla("TblTransacciones", pago.IntTipoRecibo, 0, ref obj_variables_globales);

                    // convierte el DataTable al objeto
                    transaccion = ConexionDatosHGInet.Convertir.DataTableToList2<TblTransacciones>(Transacciones).FirstOrDefault();
                }

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(autenticacion);
                var tbl_oldsw_pago = ctrl_Documentos.MapByReflection<TblDocPagos, ConexionDatosHGInet.TblDocPagos>(pago);
                var transaccion_conexion = ctrl_Documentos.MapByReflection<TblTransacciones, ConexionDatosHGInet.TblTransacciones>(transaccion);

                // procesa pago
                Respuesta respuesta_proceso = Cl_FuncionesGenerales.GrabarPago(ref tbl_oldsw_pago, ref transaccion_conexion, false, true, null, null, ref obj_variables_globales);

                // si se genera error en el proceso lanza la excepción
                if (respuesta_proceso.Codigo != CodigoRespuesta.OK)
                    throw new ApplicationException(respuesta_proceso.Mensaje, respuesta_proceso.Excepcion);

                return pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el historial de pagos
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="tercero">tercero</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="tipo_pago">tipo_pago</param>
        /// <returns></returns>
        public List<TblDocPagos> HistorialPagos(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago)
        {
            try
            {
                var num_doc = 1;
                int.TryParse(numero_documento, out num_doc);
                DateTime desde = fecha_inicial.Date;
                DateTime hasta = fecha_final.Date.AddDays(1);

                var doc_pago = (from pagos in context.TblDocPagos
                                join detalle_pago in context.TblDetallePagos on new { pagos.IntTipoRecibo, pagos.IntRecibo } equals new { detalle_pago.IntTipoRecibo, detalle_pago.IntRecibo }
                                join transaccion in context.TblTransacciones on detalle_pago.IntTipoRecibo equals transaccion.IntIdTransaccion
                                where (pagos.IntRecibo == num_doc || numero_documento.Equals("*"))
                                && (pagos.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (detalle_pago.StrTercero.Equals(tercero) || tercero.Equals("*"))
                                && (pagos.DatFecha >= desde && pagos.DatFecha < hasta)
                                && (transaccion.IntTipoPago == tipo_pago)
                                orderby pagos.IntRecibo
                                select pagos).Distinct().ToList();

                return doc_pago;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene un documento por id de seguridad.
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <returns>Documento por id de seguridad.</returns>
        public TblDocPagos ObtenerIdSeguridad(Guid id_seguridad)
        {
            try
            {
                short tipoTransaccion = 2;

                TblDocPagos info_documento = (from documento in context.TblDocPagos
                                              join transaccion in context.TblTransacciones on documento.IntTipoRecibo equals transaccion.IntIdTransaccion
                                              where (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                              && (documento.IdSeguridad.Equals(id_seguridad))
                                              && (transaccion.IntCausacion == tipoTransaccion)
                                              orderby documento.IntTipoRecibo, documento.IntRecibido
                                              select documento).FirstOrDefault();

                return info_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos de pagos
        /// </summary>
        /// <param name="codigo_transaccion">código de la transaccion</param>
        /// <param name="numero_documento">número del documento</param>
        /// <param name="tercero">código del tercero</param>
        /// <param name="fecha_inicial">fecha incial</param>
        /// <param name="fecha_final">fecha final</param>
        /// <param name="tipo_pago">1: CXC - 2: CXP</param>
        /// <returns>Lista de los documentos de pagos detallada</returns>
        public List<PagoDetallado> ObtenerDetallado(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago)
        {
            try
            {
                var num_doc = 1;
                int.TryParse(numero_documento, out num_doc);
                DateTime desde = fecha_inicial.Date;
                DateTime hasta = fecha_final.Date.AddDays(1);

                List<PagoDetallado> datos_retorno = new List<PagoDetallado>();

                var doc_pago = from pagos in context.TblDocPagos
                               join detalle_pago in context.TblDetallePagos on new { pagos.IntTipoRecibo, pagos.IntRecibo } equals new { detalle_pago.IntTipoRecibo, detalle_pago.IntRecibo }
                               join transaccion in context.TblTransacciones on detalle_pago.IntTipoRecibo equals transaccion.IntIdTransaccion
                               where (pagos.IntRecibo == num_doc || numero_documento.Equals("*"))
                               && (pagos.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                               && (detalle_pago.StrTercero.Equals(tercero) || tercero.Equals("*"))
                               && (pagos.DatFecha >= desde && pagos.DatFecha < hasta)
                               && (transaccion.IntTipoPago == tipo_pago)
                               orderby pagos.IntRecibo
                               select pagos;

                Ctrl_Empresas empresa = new Ctrl_Empresas(autenticacion);

                foreach (TblDocPagos item in doc_pago)
                {
                    PagoDetallado datos = ConvertirWS(item, true);
                    datos.Empresa = empresa.Convertir(empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa));

                    datos_retorno.Add(datos);
                }

                return datos_retorno;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el próximo consecutivo del documento de pago
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <returns>Próximo consecutivo del documento de pago</returns>
        public int ObtenerConsecutivo(int codigo_empresa, string codigo_transaccion)
        {
            try
            {
                var _informe = from documento in context.TblDocPagos
                               where documento.IntEmpresa.Equals(codigo_empresa)
                               && documento.IntTipoRecibo.Equals(codigo_transaccion)
                               orderby documento.IntRecibo descending
                               select documento;

                if (_informe.FirstOrDefault() == null)
                    return 1;
                else
                    return Convert.ToInt32(_informe.FirstOrDefault().IntRecibo) + 1;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista de los documentos de pago</returns>
        public List<TblDocPagos> ObtenerDocumentosPago(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                var _informe = (from doc_pago in context.TblDocPagos
                                where (doc_pago.IntEmpresa == empresa)
                                && doc_pago.IntTipoRecibo.Equals(codigo_transaccion)
                                && doc_pago.IntRecibo == numero_documento
                                select doc_pago).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Validaciones 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los caracteres ingresados en el objeto
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns></returns>
        public DocumentoPagos Validaciones(DocumentoPagos documento)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(documento.Observaciones))
                    if (documento.Observaciones.Length > 500)
                        throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Observaciones", 500));

                if (!string.IsNullOrWhiteSpace(documento.Beneficiario))
                    if (documento.Beneficiario.Length > 180)
                        throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Beneficiario", 180));

                return documento;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la información del documento de pago
        /// </summary>
        /// <param name="documento">documento</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Valida el objeto</returns>
        public DocumentoPagos Validar(DocumentoPagos documento, Crud operacion)
        {
            // valida objeto recibido
            if (documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "documento", "DocumentoPagos"));

            // validar el número del documento de pago
            if (documento.Documento < 0)
                throw new ApplicationException(string.Format("El número consecutivo del comprobante {0} debe ser mayor a cero; el documento no se creó.", documento.Documento));

            // valida periodo (año y mes)
            if (documento.Fecha.Month != documento.Periodo || documento.Fecha.Year != documento.Ano)
                throw new ArgumentException(string.Format("La fecha no corresponde con el periodo indicado."));

            // valida la empresa del documento con respecto a la empresa de autenticación
            if (documento.Empresa != autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                throw new ArgumentException(string.Format("La empresa del documento no corresponde con la empresa de autenticación."));

            // valida que el período del documento esté abierto (0)
            Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
            if (_calendario.PeriodoGuardado(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Ano, documento.Periodo, (short)ConexionDatosHGInet.HGInet.Version.ObtenerIdAplicacion("HGInet Administrativo")))
                throw new ApplicationException(string.Format("El periodo {0} de {1} se encuentra guardado; el documento no se creó.", documento.Periodo, documento.Ano));

            // obtener la transacción del documento
            Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

            // valida la transacción de tipo pago
            short tipoTransaccion = 2;
            TblTransacciones transaccion = _transaccion.Validar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Transaccion, tipoTransaccion);

            // valida la existencia y estado del tercero
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
            ctrl_Terceros.ValidarExistenciaTercero(documento.Tercero);

            // obtener el tercero del documento
            TblTerceros tercero = ctrl_Terceros.Consultar(documento.Tercero);

            // valida la existencia del vinculado asociado al tercero
            Ctrl_Vinculados ctrl_Vinculados = new Ctrl_Vinculados(autenticacion);
            ctrl_Vinculados.ValidarExistenciaVinculado(documento.Vinculado);

            // validar cantidad máxima de caracteres en observaciones
            if (documento.Observaciones != null && documento.Observaciones.Length > 500)
                throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Observaciones", 500));

            // obtiene el documento de pago
            TblDocPagos doc_pagos = Consultar(documento.Empresa, documento.Transaccion, documento.Documento);

            // operación: 1-Crear  2-Modificar
            if (operacion == Crud.Insertar)
            {
                if (documento.Documento == 0)
                {
                    // obtiene el próximo consecutivo si el número de pago es cero
                    documento.Documento = ObtenerConsecutivo(documento.Empresa, documento.Transaccion);
                }
                else
                {
                    // valida si la transacción controla consecutivo y el número del documento es 0
                    if (transaccion.IntManConsecutivo == 1)
                    {   // obtiene el próximo consecutivo
                        documento.Documento = ObtenerConsecutivo(documento.Empresa, documento.Transaccion);
                    }
                    else if (transaccion.IntManConsecutivo == 0)
                    {
                        // valida la existencia del recibo (documento)
                        if (doc_pagos != null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectExistError, "el documento", documento.Documento));

                    }
                }

            }
            else if (operacion == Crud.Actualizar && doc_pagos == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", documento.Documento));

            // almacena la fecha del documento sin hora
            documento.Fecha = documento.Fecha.Date;
            documento.FechaPago = documento.FechaPago.Date;
            documento.Beneficiario = string.Format("{0} Nit. {1}", tercero.StrNombre, tercero.IntIdentificacion);
            documento.FechaGraba = Cl_Fecha.GetFecha();

            return documento;
        }

        #endregion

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
        /// Convierte un objeto de base de datos a objeto de servicio
        /// </summary>
        /// <param name="tbl_pagos">objeto de base de datos</param>
        /// <param name="objeto_completo">indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns>objeto de servicio</returns>
        public PagoDetallado ConvertirWS(TblDocPagos tbl_pagos, bool objeto_completo = false)
        {
            try
            {
                if (tbl_pagos == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocPagos", "PagoDetallado"));

                // constructor de pago con los objs de ws

                PagoDetallado objeto = new PagoDetallado();
                Ctrl_FuncionesBD ctrl_FuncionesBD = new Ctrl_FuncionesBD(autenticacion);

                objeto.Transaccion = tbl_pagos.IntTipoRecibo;
                objeto.Documento = tbl_pagos.IntRecibo;
                objeto.Fecha = tbl_pagos.DatFecha;
                objeto.Vinculado = tbl_pagos.IntVinculado;
                objeto.Recibido = tbl_pagos.IntPago.HasValue ? tbl_pagos.IntRecibido.Value : 0;
                objeto.Observaciones = tbl_pagos.StrObservaciones;
                objeto.Estado = tbl_pagos.IntEstado.HasValue ? tbl_pagos.IntEstado.Value : (short)0;
                objeto.Ano = tbl_pagos.IntAno;
                objeto.Periodo = tbl_pagos.IntPeriodo;
                objeto.FechaPago = tbl_pagos.DatFechaPago;
                objeto.Beneficiario = tbl_pagos.StrBeneficiario;
                objeto.Pago = tbl_pagos.IntPago.HasValue ? tbl_pagos.IntPago.Value : 0;
                objeto.Diferencia = tbl_pagos.IntDiferencia.HasValue ? tbl_pagos.IntDiferencia.Value : 0;
                objeto.Exportado = tbl_pagos.IntExportado.HasValue ? tbl_pagos.IntExportado.Value : (short)0;
                objeto.Copia = tbl_pagos.StrCopia;
                objeto.FechaGraba = tbl_pagos.DatFechaGra.Value;
                objeto.UsuarioGraba = tbl_pagos.StrUsuarioGra;
                objeto.Caja = tbl_pagos.IntCaja;
                objeto.Impresiones = tbl_pagos.Impresiones.HasValue ? tbl_pagos.Impresiones.Value : 0;
                objeto.IdSeguridad = (tbl_pagos.IdSeguridad != null) ? tbl_pagos.IdSeguridad : Guid.Empty;

                objeto.MontoEscrito = tbl_pagos.IntPago.HasValue ? ctrl_FuncionesBD.MontoEscrito(objeto.Pago.Value, "PESOS") : "";

                PagoDetalle pago_detalle = new PagoDetalle();
                PagoForma pago_forma = new PagoForma();

                Ctrl_Vinculados vinculado = new Ctrl_Vinculados(autenticacion);
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

                if (tbl_pagos.TblDetallePagos.Any() && objeto_completo)
                    objeto.PagoDetalle = (from detalle_pago in tbl_pagos.TblDetallePagos select pago_detalle.Convertir(detalle_pago)).ToList();
                if (tbl_pagos.TblForPagos.Any() && objeto_completo)
                    objeto.PagoForma = (from forma_pago in tbl_pagos.TblForPagos select pago_forma.Convertir(forma_pago)).ToList();
                if (tbl_pagos.TblTerceros != null && objeto_completo)
                    objeto.Tercero = ctrl_Terceros.ConvertirWS(tbl_pagos.TblTerceros);
                if (tbl_pagos.TblTerceros.TblVinculados != null && objeto_completo)
                    objeto.DescripcionVinculado = vinculado.ConvertirWS(tbl_pagos.TblTerceros.TblVinculados.Where(datos => datos.IntIdVinculado.Equals(tbl_pagos.IntVinculado)).FirstOrDefault()).Nombre;

                return objeto;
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
        public DocumentoPagos Convertir(TblDocPagos tbl_pagos, bool _obj_completo)
        {
            try
            {
                if (tbl_pagos == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocPagos", "DocumentoPagos"));

                DocumentoPagos objeto = new DocumentoPagos();
                Ctrl_FuncionesBD ctrl_FuncionesBD = new Ctrl_FuncionesBD(autenticacion);

                objeto.Empresa = tbl_pagos.IntEmpresa;
                objeto.Transaccion = tbl_pagos.IntTipoRecibo;
                objeto.Documento = tbl_pagos.IntRecibo;
                objeto.Fecha = tbl_pagos.DatFecha;
                objeto.Tercero = tbl_pagos.StrTercero;
                objeto.Vinculado = tbl_pagos.IntVinculado;
                objeto.Recibido = tbl_pagos.IntPago.HasValue ? tbl_pagos.IntRecibido.Value : 0;
                objeto.Observaciones = tbl_pagos.StrObservaciones.FormatString();
                objeto.Estado = tbl_pagos.IntEstado.HasValue ? tbl_pagos.IntEstado.Value : (short)0;
                objeto.Ano = tbl_pagos.IntAno;
                objeto.Periodo = tbl_pagos.IntPeriodo;
                objeto.FechaPago = tbl_pagos.DatFechaPago;
                objeto.Beneficiario = tbl_pagos.StrBeneficiario;
                objeto.Pago = tbl_pagos.IntPago.HasValue ? tbl_pagos.IntPago.Value : 0;
                objeto.Diferencia = tbl_pagos.IntDiferencia.HasValue ? tbl_pagos.IntDiferencia.Value : 0;
                objeto.Exportado = tbl_pagos.IntExportado.HasValue ? tbl_pagos.IntExportado.Value : (short)0;
                objeto.Copia = tbl_pagos.StrCopia;
                objeto.FechaGraba = tbl_pagos.DatFechaGra.Value;
                objeto.UsuarioGraba = tbl_pagos.StrUsuarioGra;
                objeto.Caja = tbl_pagos.IntCaja;
                objeto.Impresiones = tbl_pagos.Impresiones.HasValue ? tbl_pagos.Impresiones.Value : 0;
                objeto.IdSeguridad = (tbl_pagos.IdSeguridad != null) ? tbl_pagos.IdSeguridad : Guid.Empty;

                if (objeto.Pago.Value > 0)
                    objeto.MontoEscrito = tbl_pagos.IntPago.HasValue ? ctrl_FuncionesBD.MontoEscrito(objeto.Pago.Value, "PESOS") : "";

                objeto.ParametroDoc = (!string.IsNullOrWhiteSpace(tbl_pagos.StrParametroDoc)) ? tbl_pagos.StrParametroDoc : "0";

                PagoDetalle pago_detalle = new PagoDetalle();
                PagoForma pago_forma = new PagoForma();

                if (tbl_pagos.TblDetallePagos != null || tbl_pagos.TblDetallePagos.Count > 0 && _obj_completo)
                    objeto.PagoDetalle = (from detalle_pago in tbl_pagos.TblDetallePagos select pago_detalle.Convertir(detalle_pago)).ToList();

                if (tbl_pagos.TblForPagos.Any() && _obj_completo)
                    objeto.PagoForma = (from forma_pago in tbl_pagos.TblForPagos select pago_forma.Convertir(forma_pago)).ToList();

                return objeto;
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

        #region RollBack
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina los detalles y el encabezado del documento pago si ocurre una excepción durante el registro.
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns></returns>
        public void RollBackDocumentoPago(DocumentoPagos documento)
        {
            try
            {
                Ctrl_DetallePago _detalles = new Ctrl_DetallePago(autenticacion);
                Ctrl_FormasPago _formas_pago = new Ctrl_FormasPago(autenticacion);

                //Obtiene las formas de pago del documento de pago
                List<TblForPagos> _formas_datos = _formas_pago.ObtenerFormasPago(documento.Empresa, documento.Transaccion, documento.Documento);
                //Obtiene los detalles del documento de pago
                List<TblDetallePagos> _detalles_datos = _detalles.ObtenerDetallesPago(documento.Empresa, documento.Transaccion, documento.Documento);
                //Obtiene el encabezado del documento de pago
                List<TblDocPagos> _encabezado_datos = ObtenerDocumentosPago(documento.Empresa, documento.Transaccion, documento.Documento);

                foreach (var item_forma_pago in _formas_datos)
                {
                    //Elimina las formas de pago del documento de pago
                    _formas_pago.EliminarFormaPago(item_forma_pago.IntEmpresa, item_forma_pago.IntTipoRecibo, item_forma_pago.IntRecibo, "*");
                }

                foreach (var item_detalle in _detalles_datos)
                {
                    //Elimina los detalles del documento
                    _detalles.EliminarDetalle(item_detalle.IntEmpresa, item_detalle.IntTipoRecibo, item_detalle.IntRecibo, "*", false);
                }

                foreach (var item_encabezado in _encabezado_datos)
                {
                    //Elimina el encabezado del documento de pago
                    Eliminar(item_encabezado.IntEmpresa, item_encabezado.IntTipoRecibo, item_encabezado.IntRecibo);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Anticipos
        public bool ValidarDetallePago(string cod_transaccion, int cod_documento)
        {
            var ctrlTransacciones = new Ctrl_Transacciones(autenticacion);
            var transaccionPpalInfo = ctrlTransacciones.Consultar(cod_transaccion);

            TblDocPagos DocPago = ConsultarPorCodigo(transaccionPpalInfo.IntTipoReciboPago, cod_documento);

            var detTotal = GetPagoTotalDetalle(transaccionPpalInfo.IntTipoReciboPago, cod_documento);

            if (detTotal != 0)
            {
                var ctrlDetPago = new Ctrl_DetallePago(autenticacion);
                var ctrlEmpresas = new Ctrl_Empresas(autenticacion);
                var ctrlConceptoPago = new Ctrl_ConceptosPago(autenticacion);
                var parametros = ctrlEmpresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                int id_registro = 0;
                if (id_registro == 0)
                    id_registro = ctrlDetPago.ConsultarConsecutivo(transaccionPpalInfo.IntTipoReciboPago, cod_documento);

                id_registro++;

                string codConcepto = parametros.TblConceptosPagoDef;
                var conceptoInfo = ctrlConceptoPago.Consultar(codConcepto);

                var detPago = new TblDetallePagos
                {
                    IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                    IntTipoRecibo = transaccionPpalInfo.IntTipoReciboPago,
                    IntRecibo = cod_documento,
                    IntRegistro = id_registro,
                    IntTransaccion = "0",
                    IntDocumento = 0,
                    IntCuota = 1,
                    StrGrupo = "0",
                    StrTipoCartera = "0",
                    StrConcepto = codConcepto,
                    IntPago = detTotal * -1,
                    IntDocRef = "0",
                    StrTercero = DocPago.StrTercero,
                    IntNaturaleza = 2,
                    StrCuentaPCGA = conceptoInfo.StrCuentaPCGA,
                    StrCuentaNIIF = conceptoInfo.StrCuentaNIIF,
                    StrSucursal = "0",
                    StrCCosto = "0",
                    StrSubCCosto = "0",
                    StrDetalle = string.Empty,
                    IntBase = 0,
                    IntBase2 = 0,
                    IntGrupo = 0,
                    StrTercero2 = "0"
                };

                ctrlDetPago.Insertar(detPago);
            }
            return true;
        }
        #endregion

        #region Recaudo PV
        public TblDocPagos InsertarEncabezadoPago(string transaccion_pago, string tercero, string caja)
        {
            TblDocumentos DocPago = new TblDocumentos();
            Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);

            int numero_documento;

            numero_documento = ConsultarPagoConsecutivo(transaccion_pago) + 1;

            var docPago = new TblDocPagos
            {
                IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                IntTipoRecibo = transaccion_pago,
                IntRecibo = numero_documento,
                DatFecha = DateTime.Now,
                StrTercero = tercero,
                IntAno = autenticacion.App_Parametros.UsuarioAnyo,
                IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo,
                DatFechaPago = DateTime.Now,
                StrUsuarioGra = autenticacion.App_Parametros.UsuarioNombre,
                StrMoneda = "0",
                IntVinculado = "0",
                DatFechaGra = DateTime.Now,
                IntPago = 0,
                IntRecibido = 0,
                IntCaja = caja,
                IntGestion = 0,
                Impresiones = 0,
                StrVendedor = "0",
                StrParametroDoc = "0",
                IdSeguridad = new Guid()
                
            };

            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

            bool Guardo = _ProcesosAdmin.GuardarPago(docPago);

            if (!Guardo)
                throw new InvalidOperationException("No fue posible guardar el encabezado del pago.");

            return docPago;
        }

        public decimal InsertarDetallePago(string transaccion_pago, int documento_pago, List<TblDetallePagos> lista_detalle_pagos, string concepto, TblTransacciones transaccion_documento, string tercero)
        {
            try
            {
                Ctrl_ConceptosPago _concepto = new Ctrl_ConceptosPago(autenticacion);
                TblConceptosPago concepto_info = new TblConceptosPago();

                Ctrl_DetallePago _DetallePago = new Ctrl_DetallePago(autenticacion);

                concepto_info = _concepto.Consultar(concepto);

                if (concepto_info == null)
                    throw new ArgumentException("El concepto indicado no existe.");

                int proximoRegistro = _DetallePago.ConsultarConsecutivo(transaccion_pago, documento_pago);
                decimal totalPagado = 0;

                foreach (var detalle_pago in lista_detalle_pagos)
                {
                    detalle_pago.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                    detalle_pago.IntTipoRecibo = transaccion_pago;
                    detalle_pago.IntRecibo = documento_pago;

                    detalle_pago.IntRegistro = proximoRegistro += 1;

                    detalle_pago.StrConcepto = concepto;
                    detalle_pago.StrTercero = tercero;


                    concepto_info = _concepto.Consultar(detalle_pago.StrConcepto);

                    detalle_pago.StrCuentaPCGA = concepto_info.StrCuentaPCGA;
                    detalle_pago.StrCuentaNIIF = concepto_info.StrCuentaNIIF;

                    detalle_pago.IntNaturaleza = GetTransaccionNaturaleza(transaccion_pago, false);

                    //si al descargar la cartera la transaccion aplica a cxc  toma naturaleza 2
                    if (transaccion_documento.IntCxC == 1)
                        detalle_pago.IntNaturaleza = 2;

                    //si al descargar la cartera la transaccion aplica a cXP  toma naturaleza 1 
                    if (transaccion_documento.IntCxP == 1)
                        detalle_pago.IntNaturaleza = 1;


                    TblDetallePagos TblDetallePagos = _DetallePago.Insertar(detalle_pago);

                    totalPagado += detalle_pago.IntPago;
                }

                return totalPagado;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al insertar el detalle del pago: ", ex);
            }

        }
        public void InsertaMvtoBancario(string transaccion_pago, int documento_pago, short forma_pago, string banco, string caja, string turno, decimal valor_pagado, TblTransacciones transaccion_documento)
        {
            try
            {
                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(autenticacion);

                int naturaleza = GetTransaccionNaturaleza(transaccion_pago, true);

                //si al descargar la cartera la transaccion aplica a cxc  toma naturaleza 2
                if (transaccion_documento.IntCxC == 1)
                    naturaleza = 2;

                //si al descargar la cartera la transaccion aplica a cXP  toma naturaleza 1 
                if (transaccion_documento.IntCxP == 1)
                    naturaleza = 1;

                var forPago = new TblForPagos
                {
                    IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                    IntTipoRecibo = transaccion_pago,
                    IntRecibo = documento_pago,
                    IntRegistro = 1,
                    IntForPago = forma_pago,
                    StrBanco = banco,
                    StrDocumento = "0",
                    IntValor = valor_pagado,
                    IntNaturaleza = naturaleza,
                    StrCaja = caja,
                    IntTurno = turno
                };

                _MovimientoBancario.Insertar(forPago);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al insertar el movimiento bancario: ", ex);
            }

        }
        #endregion

    }
}
