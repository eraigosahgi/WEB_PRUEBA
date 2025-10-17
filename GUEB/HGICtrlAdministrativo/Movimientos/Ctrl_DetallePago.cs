using HGICtrlAdministrativo.Cartera;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Contable;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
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

        /// <summary>
        /// Consulta detalle de un pago por TipoRecibo y NumeroRecibo
        /// </summary>
        /// <param name="id_seguridad">id de seguridad</param>
        /// <returns></returns>
        public List<TblDetallePagos> ConsultarDetalle(string cod_tipoRecibo, int cod_Recibo)
        {

            var datos = (from item in context.TblDetallePagos
                         where item.IntEmpresa == 1
                            && item.IntTipoRecibo == cod_tipoRecibo
                            && item.IntRecibo == cod_Recibo
                         select item).ToList();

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

                //Se agrega para realizar validación de permisos extras.
                if (descarga == false)
                {
					Ctrl_ConceptosPago _ConceptosPago = new Ctrl_ConceptosPago(autenticacion);
					List<TblConceptosPago> lista_conceptos = new List<TblConceptosPago>();

                    lista_conceptos = _ConceptosPago.Consultar();

					if (!lista_conceptos.Any(x => x.StrIdConceptoPago == objeto.StrConcepto))
					{
						throw new ApplicationException("No se pudo guardar el registro por que el concepto de pago no existe o no tiene permisos.");
					}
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

        #region Actualizar
        public TblDetallePagos ActualizarDetallePago(TblDetallePagos detalle)
        {
            try
            {
                if (detalle == null)
                    throw new ArgumentNullException(nameof(detalle));

                // actualiza el detalle del documento en la base de datos
                this.Edit(detalle);

                return detalle;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region GestionTerceros

        //  consultar  pagos de gestion de  terceros 
        public List<DetallePagoDto> ConsultarPagosGestionTerceros(string codigo_transaccion, int codigo_documento)
        {
            var datos = (from item in context.TblDetallePagos
                         join doc in context.TblDocPagos
                         on new { item.IntEmpresa, item.IntTipoRecibo, item.IntRecibo } equals new { doc.IntEmpresa, doc.IntTipoRecibo, doc.IntRecibo }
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

        #region Servicios web
        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Elimina los detalles del documento de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="registro">registro</param>
        /// <param name="retorna_alerta">retorna_alerta</param>
        /// <returns>TblDetallePagos</returns>
        public TblDetallePagos EliminarDetalle(short empresa, string codigo_transaccion, int numero_documento, string registro, bool retorna_alerta = true)
        {
            try
            {
                TblDetallePagos obj = new TblDetallePagos();

                int serie = 0;
                int.TryParse(registro, out serie);

                var _detalle = (from documento in context.TblDetallePagos
                                join transaccion in context.TblTransacciones on documento.IntTipoRecibo equals transaccion.IntIdTransaccion
                                where (documento.IntEmpresa == empresa)
                                && (documento.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (documento.IntRecibo == numero_documento)
                                && (documento.IntRegistro == serie || registro.Equals("*"))
                                select documento).Distinct().ToList();

                if (_detalle.Any())
                {
                    foreach (var item in _detalle)
                    {
                        try
                        {
                            this.Delete(item);
                        }
                        catch (Exception excepcion)
                        {
                            Error error = new Error(Error.CodigoError.ERROR_ELIMINAR, excepcion);
                            throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                        }
                    }
                }
                else
                    if (retorna_alerta)
                    throw new ApplicationException("No se encontraron registros asociados a los datos ingresados.");

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Actualiza la lista de los detalles de documentos de pagos en la base de datos
        /// </summary>
        /// <param name="detalles_pagos">detalles_pagos</param>
        /// <returns>Lista de los detalles de documentos de pagos en la base de datos</returns>
        public List<PagoDetalle> Actualizar(List<PagoDetalle> detalles_pagos)
        {
            try
            {
                foreach (var item in detalles_pagos)
                {
                    try
                    {
                        TblDetallePagos tmp_detalle_pago = Actualizar(item);

                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return detalles_pagos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Actualiza un detalle de documento de pago en la base de datos
        /// </summary>
        /// <param name="detalle">detalle</param>
        /// <returns>TblDetallePagos</returns>
        public TblDetallePagos Actualizar(PagoDetalle detalle)
        {
            try
            {   // valida que el objeto no contenga error
                PagoDetalle detalle_pago = new PagoDetalle();

                if (detalle.Error != null)
                    return detalle_pago.Convertir(detalle);

                // valida los datos del detalle documento de pago
                detalle = Validar(detalle, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblDetallePagos detalle_documento_pago = detalle_pago.Convertir(detalle);

                // actualiza el detalle del documento en la base de datos
                this.Edit(detalle_documento_pago);

                return detalle_documento_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza la lista del número del documento pago en los detalles
        /// </summary>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="detalle_documento">detalle_documento</param>
        /// <returns>Lista del número del documento pago en los detalles actualizada</returns>
        public List<PagoDetalle> ActualizarNumeroDetalles(int numero_documento, List<PagoDetalle> detalle_documento)
        {
            try
            {
                foreach (var item in detalle_documento)
                {
                    try
                    {
                        if (numero_documento < 0)
                            throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "numero_documento", numero_documento));
                        else if (numero_documento > 0 && item.Documento == 0)
                            item.Documento = numero_documento;
                        else if (numero_documento > 0 && item.Documento != numero_documento)
                            throw new ApplicationException("El número del documento en el detalle de pago no corresponde al mismo del encabezado.");
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.VALIDACION, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return detalle_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Agrega los detalles de la lista de documentos de pagos en la base de datos
        /// </summary>
        /// <param name="detalles_pagos">detalles_pagos</param>
        /// <returns>Lista de documentos de pagos</returns>
        public List<PagoDetalle> Agregar(List<PagoDetalle> detalles_pagos)
        {
            try
            {
                foreach (var item in detalles_pagos)
                {
                    try
                    {
                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();

                        //valida si completaa el detalle de pago
                        if (item.Autocompletar == null)
                            item.Autocompletar = false;

                        if (item.Autocompletar)
                            AutocompletarDetalles(item);
                        else
                        {
                            int id_registro = 1;
                            item.Registro = id_registro;
                            TblDetallePagos tmp_detalle_pago = Agregar(item);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return detalles_pagos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Detalle Documento - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

        int id_registro = 1;

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Agrega un detalle de documento de pago en la base de datos
        /// </summary>
        /// <param name="detalle">detalle</param>
        /// <returns>Detalle de documento de pago</returns>
        public TblDetallePagos Agregar(PagoDetalle detalle)
        {
            try
            {
                // valida que el objeto no contenga error
                PagoDetalle pago_detalle = new PagoDetalle();

                if (detalle.Error != null)
                    return pago_detalle.Convertir(detalle);

                // valida los datos del detalle documento de pago
                detalle = Validar(detalle, Crud.Insertar);
                id_registro++;

                // convertir el objeto a base de datos
                TblDetallePagos detalle_documento_pago = pago_detalle.Convertir(detalle);

                // inserta el documento en la base de datos
                this.Add(detalle_documento_pago);

                return detalle_documento_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Completa el detalle del pago
        /// </summary>
        /// <param name="item">item</param>
        public void AutocompletarDetalles(PagoDetalle item)
        {
            try
            {
                DateTime fecha_actual = Cl_Fecha.GetFecha().Date;
                //consultar cartera
                Ctrl_Cartera ctrl_Cartera = new Ctrl_Cartera(autenticacion);

                List<HGIData.HGIServiciosWeb.Cartera> datos_cartera = ctrl_Cartera.ObtenerDocumentosCartera(fecha_actual.Year.ToString(), fecha_actual.Month.ToString(), item.Empresa.ToString(), item.Tercero, 1, 0, item.DocumentoCartera.ToString(), item.TransaccionCartera, 0);

                if (datos_cartera.Count == 0 || datos_cartera == null)
                    throw new ApplicationException(string.Format("No se encontró registrado el documento {0} - {1}, en cartera", item.TransaccionCartera, item.DocumentoCartera.ToString()));

                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
                TblEmpresas dat_empresa = ctrl_Empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);
                TblTransacciones dat_transaccion = ctrl_Transacciones.ConsultarTransaccion(item.Empresa, item.Transaccion);

                //valor saldo de pago tmp
                decimal valor_saldo_pago = item.Pago;

                foreach (var itemDet in datos_cartera)
                {

                    if (valor_saldo_pago > 0)
                    {
                        TblConceptosPago concepto = ConsultaConcepto(dat_transaccion.IntOrigenConceptoPago, itemDet.CodigoClase, itemDet.TipoCartera, itemDet.Grupo);

                        PagoDetalle detallePago = new PagoDetalle();
                        detallePago.Empresa = item.Empresa;
                        detallePago.Transaccion = item.Transaccion;
                        detallePago.Documento = item.Documento;
                        detallePago.DocumentoCartera = item.DocumentoCartera;
                        detallePago.TransaccionCartera = item.TransaccionCartera;
                        detallePago.Registro = id_registro;
                        detallePago.Cuota = itemDet.Cuota;
                        detallePago.Concepto = concepto.StrIdConceptoPago;
                        detallePago.Grupo = itemDet.Grupo;
                        detallePago.TipoCartera = itemDet.TipoCartera;
                        detallePago.Tercero = item.Tercero;
                        detallePago.Tercero2 = item.Tercero;
                        detallePago.Naturaleza = 2;
                        detallePago.CuentaNIIF = concepto.StrCuentaNIIF;
                        detallePago.CuentaPCGA = concepto.StrCuentaPCGA;
                        detallePago.Base = 0;
                        detallePago.Base2 = 0;
                        detallePago.Sucursal = (dat_empresa.TblSucursalesDef != null) ? dat_empresa.TblSucursalesDef : "";
                        detallePago.CentroCosto = (dat_empresa.TblCCostoDef != null) ? dat_empresa.TblCCostoDef : "";
                        detallePago.SubcentroCosto = dat_empresa.TblSubCCostoDef;
                        detallePago.Detalle = item.Detalle;
                        detallePago.DocumentoReferencia = (!string.IsNullOrWhiteSpace(itemDet.DocumentoReferencia)) ? itemDet.DocumentoReferencia.ToString() : "";

                        if (itemDet.SaldoFinal < valor_saldo_pago)
                        {
                            detallePago.Pago = itemDet.SaldoFinal;
                            valor_saldo_pago = valor_saldo_pago - itemDet.SaldoFinal;
                        }
                        else
                        {
                            detallePago.Pago = valor_saldo_pago;
                            valor_saldo_pago = 0;
                        }

                        TblDetallePagos detalle_pago = Agregar(detallePago);
                    }
                    else
                        break;
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Valida los datos del objeto pago detalle
        /// </summary>
        /// <param name="detalle_documento">detalle_documento</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Detalle documento pago</returns>
        public PagoDetalle Validar(PagoDetalle detalle_documento, Crud operacion)
        {
            // validar objeto recibido
            if (detalle_documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "detalle_documento", "PagoDetalle"));

            // valida la existencia del encabezado
            Ctrl_DocumentosPago _documento = new Ctrl_DocumentosPago(autenticacion);
            TblDocPagos documento = _documento.Obtener(detalle_documento.Empresa, detalle_documento.Transaccion, detalle_documento.Documento);

            if (documento == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento de pago", string.Format("{0} - {1}", detalle_documento.Transaccion, detalle_documento.Documento)));

            // validar cantidad máxima de caracteres en observaciones
            if (detalle_documento.DescripcionConceptoPago != null && detalle_documento.DescripcionConceptoPago.Length > 500)
                throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "DescripcionConceptoPago", 500));


            // valida si la operación es actualizar			
            if (operacion == Crud.Actualizar)
            {
                if (detalle_documento.Registro <= 0)
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "registro del detalle de pago", detalle_documento.Registro));

                TblDetallePagos detalle_validar = Obtener(detalle_documento.Empresa, detalle_documento.Transaccion, detalle_documento.Documento, detalle_documento.Registro);

                if (detalle_validar == null)
                    throw new ApplicationException("El detalle del documento de pago no correponde con los datos indicados.");
            }

            // valida la naturaleza del detalle
            if (detalle_documento.Naturaleza > 2 || detalle_documento.Naturaleza < 0)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "naturaleza", detalle_documento.Naturaleza));

            // valida la existencia del centro de costo
            Ctrl_CentrosCostos ctrl_CentrosCostos = new Ctrl_CentrosCostos(autenticacion);
            ctrl_CentrosCostos.ValidarExistenciaCentroCosto(detalle_documento.CentroCosto);

            // valida la existencia del subcentro de costo
            Ctrl_SubcentrosCostos ctrl_SubcentrosCostos = new Ctrl_SubcentrosCostos(autenticacion);
            ctrl_SubcentrosCostos.ValidarExistenciaSubcentrosCostos(detalle_documento.SubcentroCosto);

            // valida la existencia de la sucursal
            Ctrl_Sucursales ctrl_Sucursales = new Ctrl_Sucursales(autenticacion);
            ctrl_Sucursales.ValidarExistenciaSucursales(detalle_documento.Sucursal);

            // valida la existencia y estado del tercero
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

            //valida la existencia y estado del tercero
            TblTerceros tercero = ctrl_Terceros.ConsultarPorCodigo(detalle_documento.Tercero);

            if (tercero == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el tercero", detalle_documento.Tercero));

            if (tercero.IntTEstado == 0)
                throw new ApplicationException(string.Format("El tercero {0}, se encuentra inactivo.", detalle_documento.Tercero));

            // valida la existencia y estado del tercero 2
            if (!string.IsNullOrWhiteSpace(detalle_documento.Tercero2) && !detalle_documento.Tercero2.Equals("0"))
            {
                TblTerceros tercero2 = ctrl_Terceros.Consultar(detalle_documento.Tercero2);

                if (tercero2 == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Tercero2", detalle_documento.Tercero2));

                if (tercero2.IntTEstado == 0)
                    throw new ApplicationException(string.Format("El Tercero2 {0}, se encuentra inactivo.", detalle_documento.Tercero2));
            }

            // obtener los parámetros de configuración general
            Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
            General parametros_general = ctrl_Empresas.ObtenerParametrosGeneral();

            if (parametros_general.IntModoGral == 0)
            {   // modo contable: PCGA

                if (string.IsNullOrWhiteSpace(detalle_documento.CuentaNIIF))
                    detalle_documento.CuentaNIIF = "0";
            }
            else if (parametros_general.IntModoGral == 1)
            {   // modo contable: NIIF

                if (string.IsNullOrWhiteSpace(detalle_documento.CuentaPCGA))
                    detalle_documento.CuentaPCGA = "0";
            }
            else
            {   // modo contable: Mixto

                if (string.IsNullOrWhiteSpace(detalle_documento.CuentaPCGA) && string.IsNullOrWhiteSpace(detalle_documento.CuentaNIIF))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "cuenta PCGA y NIIF", "string"));
            }

            // obtiene la cuenta PCGA con el código y el estado
            Ctrl_PlanContable_PCGA ctrl_PlanContable_PCGA = new Ctrl_PlanContable_PCGA(autenticacion);
            PlanContable plan_contable = new PlanContable();
            TblPlanContablePCGA puc_pcga = ctrl_PlanContable_PCGA.ObtenerCuentaPCGA(detalle_documento.CuentaPCGA, 1);

            // valida la existencia y estado de la cuenta contable PCGA
            if (puc_pcga == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la cuenta PCGA", detalle_documento.CuentaPCGA));

            // valida el nivel detalle de la cuenta PCGA
            //if (!ctrl_PlanContable_PCGA.ValidarNivelDetalle(detalle_documento.CuentaPCGA))
            //    throw new ApplicationException(string.Format("La cuenta PCGA {0} no tiene nivel de detalle.", detalle_documento.CuentaPCGA));

            // obtiene la cuenta NIIF con el código y el estado
            Ctrl_PlanContable_NIIF ctrl_PlanContable_NIIF = new Ctrl_PlanContable_NIIF(autenticacion);
            TblPlanContableNIIF puc_niif = ctrl_PlanContable_NIIF.ObtenerCuentaNIIF(detalle_documento.CuentaNIIF, 1);

            // valida la existencia y estado de la cuenta contable NIIF
            if (puc_niif == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la cuenta NIIF", detalle_documento.CuentaNIIF));

            // valida el nivel detalle de la cuenta NIIF
            //if (!ctrl_PlanContable_PCGA.ValidarNivelDetalle(detalle_documento.CuentaNIIF)) //Así esta en le proyecto viejo pero creo que esta mal
            //    throw new ApplicationException(string.Format("La cuenta NIIF {0} no tiene nivel de detalle.", detalle_documento.CuentaNIIF));

            // modo contable: Mixto
            if (parametros_general.IntModoGral > 1)
            {
                if (!string.IsNullOrWhiteSpace(detalle_documento.CuentaPCGA) && string.IsNullOrWhiteSpace(detalle_documento.CuentaNIIF))
                    detalle_documento.CuentaNIIF = puc_pcga.StrCuentaEQ;
                if (string.IsNullOrWhiteSpace(detalle_documento.CuentaPCGA) && !string.IsNullOrWhiteSpace(detalle_documento.CuentaNIIF))
                    detalle_documento.CuentaPCGA = puc_niif.StrCuentaEQ;
            }

            // validar que el objeto no permita datos en cero

            if (parametros_general.IntPermiteDatoCero == 0)
            {
                if (parametros_general.IntModoGral == 0 || parametros_general.IntModoGral > 2)
                {

                    ValidarDatosCero(detalle_documento, plan_contable.Convertir(puc_pcga));
                }
                else
                {

                    ValidarDatosCero(detalle_documento, plan_contable.Convertir(puc_niif));
                }
            }

            return detalle_documento;
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene los detalles del pago por transacción, documento y registro
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="registro">registro</param>
        /// <returns>Detalles del pago por transacción, documento y registro</returns>
        public TblDetallePagos Obtener(short empresa, string codigo_transaccion, int numero_documento, int registro)
        {
            try
            {
                var datos = (from documento in context.TblDetallePagos
                             join transaccion in context.TblTransacciones
                             on documento.IntTipoRecibo equals transaccion.IntIdTransaccion.ToString()
                             where documento.IntEmpresa == empresa
                                   && (codigo_transaccion == "*" || documento.IntTipoRecibo == codigo_transaccion)
                                   && documento.IntRecibo == numero_documento
                                   && (documento.IntRegistro == registro)
                             select documento).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los detalles del documento de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista de los detalles del documento de pago</returns>
        public List<TblDetallePagos> ObtenerDetallesPago(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                var _informe = (from detalle_pago in context.TblDetallePagos
                                where (detalle_pago.IntEmpresa == empresa)
                                && detalle_pago.IntTipoRecibo.Equals(codigo_transaccion)
                                && detalle_pago.IntRecibo == numero_documento
                                select detalle_pago).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene el concepto del detalle según el origen de la transacción de pago
        /// 0: clase - 1: tipo - 2: grupo
        /// </summary>
        /// <param name="origen">origen</param>
        /// <param name="clase">clase</param>
        /// <param name="tipo">tipo</param>
        /// <param name="grupo">grupo</param>
        /// <returns>Concepto del detalle según el origen de la transacción de pago</returns>
        public TblConceptosPago ConsultaConcepto(int origen, string clase, string tipo, string grupo)
        {
            string cod_concepto = null;

            if (origen == 0)
            {
                Ctrl_ProductosClase clases = new Ctrl_ProductosClase(autenticacion);
                cod_concepto = clases.Consultar(grupo).StrConcepto;
            }
            if (origen == 1)
            {
                Ctrl_ProductosTipos ctrl_ProductosTipos = new Ctrl_ProductosTipos(autenticacion);
                cod_concepto = ctrl_ProductosTipos.Consultar(tipo).StrConcepto;
            }
            if (origen == 2)
            {
                Ctrl_ProductosGrupos Ctrl_ProductosGrupos = new Ctrl_ProductosGrupos(autenticacion);
                cod_concepto = Ctrl_ProductosGrupos.Consultar(grupo).StrConcepto;
            }

            Ctrl_ConceptosPago ctrl_ConceptosPago = new Ctrl_ConceptosPago(autenticacion);
            TblConceptosPago concepto = ctrl_ConceptosPago.Consultar(cod_concepto);
            return concepto;
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Valida los datos que no pueden estar con valor cero en la cuenta contable PCGA o NIIF
        /// </summary>
        /// <param name="detalle_documento">detalle_documento</param>
        /// <param name="cuenta_contable">cuenta_contable</param>
        public void ValidarDatosCero(PagoDetalle detalle_documento, PlanContable cuenta_contable)
        {
            if (cuenta_contable.Sucursal == 1 && detalle_documento.Sucursal.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "sucursal", detalle_documento.Sucursal));

            if (cuenta_contable.CentroCosto == 1 && detalle_documento.CentroCosto.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "centro de costo", detalle_documento.CentroCosto));

            if (cuenta_contable.SubCentroCosto == 1 && detalle_documento.SubcentroCosto.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "subcentro de costo", detalle_documento.SubcentroCosto));

            /** FALTA VALIDACIÓN DE BASE Y BASE 2  **/

            if (cuenta_contable.Tercero == 1 && detalle_documento.Tercero.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "tercero", detalle_documento.Tercero));

            if (cuenta_contable.Tercero2 == 1 && detalle_documento.Tercero2.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "tercero 2", detalle_documento.Tercero2));
        }

        #endregion

    }
}
