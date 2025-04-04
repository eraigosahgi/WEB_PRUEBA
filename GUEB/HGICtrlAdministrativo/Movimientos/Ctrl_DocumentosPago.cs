using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.PagosElectronicos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
    public partial class Ctrl_DocumentosPago : BaseObject<TblDocumentosPago>
    {

        #region Constructores 

        public Ctrl_DocumentosPago(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        public TblDocumentosPago Insertar(TblDocumentosPago objeto)
        {
            TblDocumentosPago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = doc.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (doc.Validaciones_documento(documento, objeto.IntTransaccion, 0, 1) == true)
                {
                    objeto.IdRegistro = ConsultarDocPagoConsecutivo(objeto.IntTransaccion, objeto.IntDocumento) + 1;
                    objeto.StrBanco = string.IsNullOrEmpty(objeto.StrBanco) ? "0" : objeto.StrBanco;
                    objeto_retorno = this.Add(objeto);
                }

                //Se valida si tiene habilitado el banco en la forma de pago del documento punto de venta
                Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                //Si tiene habilitado crea el movimiento bancario y puede ser visible en el informe de tesoreria
                if (datos_empresa.IntMostrarBanco == 1)
                {
                    Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);
                    _ProcesosAdmin.CrearPagoxFormaPago(documento);
                }

            }
            catch (ExcepcionHgi e)
            {
                string mensaje_adicional = string.Empty;

                if (string.IsNullOrEmpty(e.Excepcion.Message))
                {
                    if (objeto != null)
                        mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.MensajeAdicional, e.Excepcion.Message);
                }
                else
                {
                    mensaje_adicional = e.Excepcion.Message;
                }

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Inserta un pago
        /// </summary>
        /// <param name="obj_pago">objeto pasarela pagos PI</param>
        /// <param name="documento">TblDocumento</param>
        /// <returns>TblDocumentoPago</returns>
        public TblDocumentosPago InsertarPagoEcommerce(TblPasarelaPagosPI obj_pago, TblDocumentos documento)
        {
            try
            {
                //Consultamos los parametros de Ecommerce de la compañia
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                var paramtros = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                TblDocumentosPago pago = new TblDocumentosPago();

                pago.IntEmpresa = documento.IntEmpresa;
                pago.IntTransaccion = documento.IntTransaccion;
                pago.IntDocumento = documento.IntDocumento;
                try
                {
                    switch (obj_pago.IntPagoFormaPago)
                    {
                        case 29:
                            pago.IntForPago = (string.IsNullOrEmpty(paramtros.TblFormaDefPagoPSE)) ? Convert.ToInt16(paramtros.TblFormasDePAgoDef) : Convert.ToInt16(paramtros.TblFormaDefPagoPSE);
                            break;
                        case 31:
                        case 32:
                            pago.IntForPago = (string.IsNullOrEmpty(paramtros.TblFormaDefPagoTaCredito)) ? Convert.ToInt16(paramtros.TblFormasDePAgoDef) : Convert.ToInt16(paramtros.TblFormaDefPagoTaCredito);
                            break;
                        default:
                            pago.IntForPago = Convert.ToInt16(paramtros.TblFormasDePAgoDef);
                            break;
                    }
                }
                catch (Exception)
                {
                }
                pago.StrDocref = obj_pago.StrIdSeguridadPago; //Pago de 9 digitos generado por plataforma de servicios
                pago.StrBanco = paramtros.TblBancosDef;
                pago.StrTransref = documento.IntTranAux;
                pago.IntValor = obj_pago.IntValor;
                string FormaDePago = "";
                try
                {
                    FormaDePago = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormasPago>(obj_pago.IntPagoFormaPago));
                }
                catch (Exception)
                {
                }

                pago.StrObservaciones = string.Format("Id Pago: {0}{1}Franquicia: {2}{3}F. Pago: {4}", obj_pago.StrPagoTransaccionCUS, System.Environment.NewLine, obj_pago.StrPagoCodFranquicia, System.Environment.NewLine, FormaDePago);
                try
                {
                    if (pago.StrObservaciones.Length > 100)
                    {
                        pago.StrObservaciones = pago.StrObservaciones.Substring(0, 100);
                    }
                }
                catch (Exception)
                {
                    pago.StrObservaciones = string.Format("Id Pago: {0}{1}Franquicia: {2}", obj_pago.StrPagoTransaccionCUS, System.Environment.NewLine, obj_pago.StrPagoCodFranquicia);
                }
                pago.IdSeguridad = Guid.NewGuid();

                pago = this.Add(pago);

                return pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        public TblDocumentosPago InsertarPagoPuntos(TblDocumentosPago registro_pago)
        {
            decimal valorPago;
            short formaPago = 0;
            decimal valorTotal = 0;
            decimal puntos = 0;

            try
            {
                TblPuntosXFPago puntoPago = context.TblPuntosXFPago.Where(x => x.IntTipo == 1).FirstOrDefault();
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);

                var parametros = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                if (puntoPago != null)
                {
                    formaPago = puntoPago.IntFormaPago;
                    valorTotal = Convert.ToDecimal(puntoPago.IntValorTotal);
                    puntos = puntoPago.IntPuntos;
                }
                else
                {
                    throw new ApplicationException("No se han configurado los datos para la redención de puntos.");
                }

                if (puntos <= 0)
                    throw new ApplicationException("Validar la configuración para la redención de puntos.");

                valorPago = (registro_pago.IntPuntos * valorTotal) / puntos;

                registro_pago.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                registro_pago.StrTransref = "0";
                registro_pago.IntForPago = formaPago;
                registro_pago.StrBanco = parametros.TblBancosDef;
                registro_pago.StrDocref = "0";
                registro_pago.IntValor = valorPago;

                registro_pago = this.Add(registro_pago);

                return registro_pago;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void CalcularPuntosFpago(TblDocumentosPago objetoPago, bool eliminar = false)
        {
            double puntos = 0;
            double puntosConfig = 0;
            double IntBase = 1;
            double valorTotal = 0;
            decimal acumuladoPuntos = 0;
            string StrSql;

            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            if (objetoPago == null)
                throw new ApplicationException("No se encontraron datos.");


            Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
            TblDocumentos documento = doc.ConsultarPorCodigo(objetoPago.IntTransaccion, objetoPago.IntDocumento);

            Ctrl_Transacciones Tr = new Ctrl_Transacciones(autenticacion);
            TblTransacciones Transaccion = Tr.Consultar(objetoPago.IntTransaccion);

            if (Transaccion.IntManejaPuntos == 1 || Transaccion.IntManejaPuntos == 2)
            {
                TblPuntosXFPago prmPuntos = context.TblPuntosXFPago.Where(t => t.IntFormaPago == objetoPago.IntForPago && t.IntTipo == 0).FirstOrDefault();

                acumuladoPuntos = documento.IntPuntos;
                if (prmPuntos != null)
                {
                    puntosConfig = prmPuntos.IntPuntos;
                    IntBase = Convert.ToDouble(prmPuntos.IntValorTotal);
                }

                valorTotal = Convert.ToDouble(objetoPago.IntValor);

                if (valorTotal >= IntBase)
                {
                    puntos = (valorTotal * puntosConfig) / IntBase;
                }


                puntos = Math.Round(puntos, 0, MidpointRounding.AwayFromZero);

                if (eliminar)
                {
                    acumuladoPuntos -= Convert.ToDecimal(puntos);
                }
                else
                {
                    acumuladoPuntos += Convert.ToDecimal(puntos);
                }

                if (Transaccion.IntManejaPuntos == 2)
                {
                    acumuladoPuntos *= -1;
                }

                StrSql = "UPDATE TblDocumentos " + Environment.NewLine;
                StrSql += "SET IntPuntos = " + acumuladoPuntos + Environment.NewLine;
                StrSql += "WHERE IntTransaccion = '" + Transaccion.IntIdTransaccion + "' " + Environment.NewLine;
                StrSql += "And Intempresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + " " + Environment.NewLine;
                StrSql += "And IntDocumento = " + documento.IntDocumento;

                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);
            }

        }

        public decimal CalcularPuntosFpagoList(List<TblDocumentosPago> objetoPago, string cod_transaccion, int cod_documento)
        {
            double puntos = 0;
            double puntosConfig = 0;
            double IntBase = 1;
            double valorTotal = 0;
            decimal acumuladoPuntos = 0;

            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            if (objetoPago == null)
                throw new ApplicationException("No se encontraron datos.");


            Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
            TblDocumentos documento = doc.ConsultarPorCodigo(cod_transaccion, cod_documento);

            Ctrl_Transacciones Tr = new Ctrl_Transacciones(autenticacion);
            TblTransacciones Transaccion = Tr.Consultar(cod_transaccion);

            if (Transaccion.IntManejaPuntos == 1 || Transaccion.IntManejaPuntos == 2)
            {

                foreach (var item in objetoPago)
                {
                    TblPuntosXFPago prmPuntos = context.TblPuntosXFPago.Where(t => t.IntFormaPago == item.IntForPago && t.IntTipo == 0).FirstOrDefault();

                    if (prmPuntos != null)
                    {
                        puntosConfig = prmPuntos.IntPuntos;
                        IntBase = Convert.ToDouble(prmPuntos.IntValorTotal);
                    }

                    valorTotal = Convert.ToDouble(item.IntValor);

                    if (valorTotal >= IntBase)
                    {
                        puntos = (valorTotal * puntosConfig) / IntBase;
                    }

                    puntos = Math.Round(puntos, 0, MidpointRounding.AwayFromZero);

                    acumuladoPuntos += Convert.ToDecimal(puntos);  
                }
                


                if (Transaccion.IntManejaPuntos == 2)
                {
                    acumuladoPuntos *= -1;
                }
            }

            return acumuladoPuntos;


        }

        #endregion Insertar

        #region Consultar
        public List<TblDocumentosPago> ConsultarPagosPos(string codigo_transaccion, int documento)
        {
            var datos = (from item in context.TblDocumentosPago
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == documento
                         select item).OrderBy(x => x.IdRegistro).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de pagos por documento y transacción
        /// </summary>
        /// <param name="loadOptions">Opciones de carga</param>
        /// <param name="codigo_transaccion">ID de la transacción</param>
        /// <param name="documento">ID del documento</param>
        /// <returns></returns>
        public LoadResult ConsultarPagosPos(DataSourceLoadOptions loadOptions, string codigo_transaccion, int documento)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    //resultado = DataSourceLoader.Load(context.TblPresentacion, loadOptions);
                    resultado = DataSourceLoader.Load(context.TblDocumentosPago.Where(x => x.IntTransaccion.Equals(codigo_transaccion) && x.IntDocumento == documento), loadOptions);

                    return resultado;
                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene pagos por ID de seguridad
        /// </summary>
        /// <param name="id_seguridad">ID de seguridad</param>
        /// <returns>Objeto con datos del pago</returns>
        public TblDocumentosPago ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblDocumentosPago
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de pagos por documento y transacción
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <param name="documento">Documento</param>
        /// <returns></returns>
        public int ConsultarDocPagoConsecutivo(string codigo_transaccion, int documento)
        {

            var datos = (from item in context.TblDocumentosPago
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                              && item.IntTransaccion.Equals(codigo_transaccion)
                              && item.IntDocumento == documento
                         select item).OrderByDescending(x => x.IdRegistro).Take(1).FirstOrDefault();

            if (datos != null)
            {
                return datos.IdRegistro;
            }
            else
            {
                return 0;
            }

        }


        /// <summary>
        /// Obtiene la suma de los pagos
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <param name="documento">Documento</param>
        /// <returns></returns>
        public decimal ConsultarTotalDetallePagoDocumentoPos(string codigo_transaccion, int documento)
        {

            var datos = (from doc in context.TblDocumentosPago
                         join fp in context.TblFormasdePago on doc.IntForPago equals fp.IntIdFormaPago
                         where doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && doc.IntTransaccion == codigo_transaccion
                            && doc.IntDocumento == documento
                            && fp.IntFpGrupo != 5 // Condición para excluir crédito si es necesario
                         select doc.IntValor).DefaultIfEmpty(0).Sum();

            return datos;

        }

        /// <summary>
        /// Obtiene los puntos redimidos de un tercero
        /// </summary>
        /// <param name="tercero">tercero a consultar</param>
        /// <returns>Objeto con datos de los puntos redimidos</returns>
        public object ConsultarPuntosRedim(string tercero)
        {
            var datos = (from pago in context.TblDocumentosPago
                         join doc in context.TblDocumentos
                         on new { pago.IntEmpresa, pago.IntTransaccion, pago.IntDocumento }
                         equals new { doc.IntEmpresa, doc.IntTransaccion, doc.IntDocumento }
                         where doc.StrTercero == tercero
                               && pago.IntPuntos != 0
                         orderby doc.DatFecha descending
                         select new
                         {
                             Transaccion = pago.IntTransaccion,
                             Documento = pago.IntDocumento,
                             Fecha = doc.DatFecha,
                             Puntos = pago.IntPuntos,
                             IdSeguridad = doc.IdSeguridad

                         }).ToList();

            return datos;
        }

        #endregion Consultar

        #region Actualizar
        public TblDocumentosPago Actualizar(TblDocumentosPago objeto)
        {

            TblDocumentosPago objeto_bd = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = doc.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                objeto_bd = ConsultarPorCodigo(objeto.IdSeguridad);

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (doc.Validaciones_documento(documento, objeto.IntTransaccion, 1, 1) == true)
                {

                    objeto.IdRegistro = objeto_bd.IdRegistro;
                    objeto.IdSeguridad = objeto_bd.IdSeguridad;
                    objeto.StrBanco = string.IsNullOrEmpty(objeto.StrBanco) ? objeto_bd.StrBanco : objeto.StrBanco;

                    this.Delete(objeto_bd);

                    this.Add(objeto);

                    //Se valida si tiene habilitado el banco en la forma de pago del documento punto de venta
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    //Si tiene habilitado crea el movimiento bancario y puede ser visible en el informe de tesoreria
                    if (datos_empresa.IntMostrarBanco == 1)
                    {
                        Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);

                        _ProcesosAdmin.CrearPagoxFormaPago(documento);

                    }

                    //objeto_bd.IntForPago = objeto.IntForPago;
                    //objeto_bd.StrBanco = objeto.StrBanco;
                    //objeto_bd.StrDocref = objeto.StrDocref;
                    //objeto_bd.IntValor = objeto.IntValor;
                    //objeto_bd.StrObservaciones = objeto.StrObservaciones;

                    //objeto_bd = this.Edit(objeto_bd);

                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_bd;

        }
        #endregion Actualizar

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void Eliminar(TblDocumentosPago objeto)
        {
            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = doc.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (doc.Validaciones_documento(documento, objeto.IntTransaccion, 2, 1) == true)
                {
                    this.Delete(objeto);

                    //Se valida si tiene habilitado el banco en la forma de pago del documento punto de venta
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    //Si tiene habilitado crea el movimiento bancario y puede ser visible en el informe de tesoreria
                    if (datos_empresa.IntMostrarBanco == 1)
                    {
                        Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);

                        _ProcesosAdmin.CrearPagoxFormaPago(documento);

                    }
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
        }

        /// <summary>
        /// Elimina pagos del documento por medio del ID de seguridad
        /// </summary>
        /// <param name="IdSeguridad">ID de seguridad del pago a eliminar</param>
        /// <returns>Objeto con datos del pago eliminado</returns>
        public TblDocumentosPago Eliminar(Guid IdSeguridad)
        {
            TblDocumentosPago objeto_retorno = null;

            try
            {
                // Consultar pago
                objeto_retorno = ConsultarPorCodigo(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                // Eliminar pago
                this.Delete(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion Eliminar
    }
}
