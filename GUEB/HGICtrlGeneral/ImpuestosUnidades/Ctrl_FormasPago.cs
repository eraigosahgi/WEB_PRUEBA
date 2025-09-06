using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
    public class Ctrl_FormasPago : BaseObject<TblFormasdePago>
    {

        #region Constructores		
        public Ctrl_FormasPago(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFormasdePago> Consultar()
        {
            var datos = (from item in context.TblFormasdePago
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de las Formas de Pago.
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
                    resultado = DataSourceLoader.Load(context.TblFormasdePago, loadOptions);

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
        public TblFormasdePago Consultar(short codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblFormasdePago
                         where item.IntIdFormaPago == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFormasdePago ConsultarActivas(short codigo)
        {
            var datos = (from item in context.TblFormasdePago
                         where item.IntIdFormaPago == codigo
                         && item.IntConsulta == 1
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Obtiene formas de pago activas del grupo efectivo
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public List<TblFormasdePago> ConsultarActivasEfectivo()
        {
            var datos = (from item in context.TblFormasdePago
                         where item.IntFpGrupo == 1
                         && item.IntConsulta == 1
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código diferentes a credito
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblFormasdePago ConsultarActivasTercero(short codigo)
        {
            var datos = (from item in context.TblFormasdePago
                         where item.IntIdFormaPago == codigo
                         && item.IntConsulta == 1
                         && item.IntFpGrupo != 5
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
        public TblFormasdePago Insertar(TblFormasdePago objeto)
        {
            TblFormasdePago objeto_retorno = null;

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

        #endregion

        #region Actualizar

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblFormasdePago Actualizar(TblFormasdePago objeto, short codigo)
        {
            TblFormasdePago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (codigo == null)
                    codigo = objeto.IntIdFormaPago;

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@codigo", codigo),
                    new SqlParameter("@IntIdFormaPago", objeto.IntIdFormaPago),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
                    new SqlParameter("@IntFpGrupo", objeto.IntFpGrupo),
                    new SqlParameter("@IntFpPuntosColombia", objeto.IntFpPuntosColombia ?? (object)DBNull.Value),
                    new SqlParameter("@IntComision", objeto.IntComision),
                    new SqlParameter("@IntRetencion", objeto.IntRetencion),
                    new SqlParameter("@IntConsulta", objeto.IntConsulta),
                    new SqlParameter("@IntPos", objeto.IntPos),
                    new SqlParameter("@StrCodigoDIAN", objeto.StrCodigoDIAN),
                    new SqlParameter("@StrIdBancoFPago", objeto.StrIdBancoFPago)
                };

                string cambio_codigo = (codigo != objeto.IntIdFormaPago) ? "IntIdFormaPago = @IntIdFormaPago," : string.Empty;

                string sql_script = string.Format("UPDATE TblFormasdePago set {0}"
                    + "StrDescripcion = @StrDescripcion,"
                    + "IntFpGrupo = @IntFpGrupo,"
                    + "IntFpPuntosColombia = @IntFpPuntosColombia,"
                    + "IntComision = @IntComision,"
                    + "IntRetencion = @IntRetencion,"
                    + "IntConsulta = @IntConsulta,"
                    + "IntPos = @IntPos,"
                    + "StrCodigoDIAN = @StrCodigoDIAN, "
                    + "StrIdBancoFPago = @StrIdBancoFPago "
                    + "WHERE IntIdFormaPago = @codigo", cambio_codigo);

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                objeto_retorno = Consultar(objeto.IntIdFormaPago);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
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
        public TblFormasdePago Eliminar(TblFormasdePago objeto)
        {
            TblFormasdePago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        public List<HGInetFeAPI.ServicioListaFe.ListaFE> ObtenerISOFE(string ruta_plataforma_servicios)
        {
            List<HGInetFeAPI.ServicioListaFe.ListaFE> datos_respuesta = null;
            string url_plataforma = string.Empty;

            try
            {
                Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
                url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, AmbientesUrl.HGInetFacturaEProduccion, 1);

                if (string.IsNullOrWhiteSpace(url_plataforma))
                    throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                if (empresa == null)
                    throw new ApplicationException("No se encontraron los datos de la empresa.");

                if (string.IsNullOrWhiteSpace(empresa.StrSerialFacturaE))
                    throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

                datos_respuesta = HGInetFeAPI.Ctl_ListaFe.Obtener(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, "7");

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
            return datos_respuesta;


        }

        #region Servicios web
        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Insertar la lista de los documentos de movimientos bancarios en la base de datos
        /// </summary>
        /// <param name="detalles_movimiento_bancario">detalles_movimiento_bancario</param>
        /// <returns>Lista de los documentos de movimientos bancarios</returns>
        public List<PagoForma> Agregar(List<PagoForma> detalles_movimiento_bancario)
        {
            try
            {
                foreach (var item in detalles_movimiento_bancario)
                {
                    try
                    {
                        int id_registro = 1;

                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();

                        item.Registro = id_registro;
                        id_registro++;
                        TblForPagos tmp_detalle_pago = Agregar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return detalles_movimiento_bancario;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Forma Pago Documento - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Agrega un documento de movimiento bancario en la base de datos
        /// </summary>
        /// <param name="movimiento_bancario">movimiento_bancario</param>
        /// <returns>Documento de movimiento bancario</returns>
        public TblForPagos Agregar(PagoForma movimiento_bancario)
        {
            try
            {
                PagoForma pago_formas = new PagoForma();

                // valida que el objeto no contenga error
                if (movimiento_bancario.Error != null)
                    return pago_formas.Convertir(movimiento_bancario);

                // valida los datos del movimiento bancario
                movimiento_bancario = Validar(movimiento_bancario, Crud.Insertar);

                // convertir el objeto a base de datos
                TblForPagos detalle_documento_pago = pago_formas.Convertir(movimiento_bancario);

                // inserta el documento en la base de datos               
                context.TblForPagos.Add(detalle_documento_pago);
                context.SaveChanges();

                return detalle_documento_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Actualiza la lista de número del documento pago en los movimientos bancarios
        /// </summary>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="detalle_mov_bco">detalle_mov_bco</param>
        /// <returns>Lista número del documento pago en los movimientos bancarios validada</returns>
        public List<PagoForma> ActualizarNumeroMovimientos(int numero_documento, List<PagoForma> detalle_mov_bco)
        {
            try
            {
                foreach (var item in detalle_mov_bco)
                {
                    try
                    {
                        if (numero_documento < 0)
                            throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "numero_documento", numero_documento));
                        else if (numero_documento > 0 && item.Documento == 0)
                            item.Documento = numero_documento;
                        else if (numero_documento > 0 && item.Documento != numero_documento)
                            throw new ApplicationException("El número del documento en el movimiento bancario del pago no corresponde al mismo del encabezado.");
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.VALIDACION, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return detalle_mov_bco;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Elimina las formas de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="registro">registro</param>
        /// <returns>TblForPagos</returns>
        public TblForPagos EliminarFormaPago(short empresa, string codigo_transaccion, int numero_documento, string registro)
        {
            try
            {
                TblForPagos obj = new TblForPagos();

                int serie = 0;
                int.TryParse(registro, out serie);

                var _forma_pago = (from documento in context.TblForPagos
                                   join transaccion in context.TblTransacciones on documento.IntTipoRecibo equals transaccion.IntIdTransaccion
                                   where (documento.IntEmpresa == empresa)
                                   && (documento.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                   && (documento.IntRecibo == numero_documento)
                                   && (documento.IntRegistro == serie || registro.Equals("*"))
                                   select documento).Distinct().ToList(); ;

                if (_forma_pago.Any())
                {
                    foreach (var item in _forma_pago)
                    {
                        try
                        {
                            context.TblForPagos.Remove(item);
                            context.SaveChanges();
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

        public TblFormasdePago EliminarItem(TblFormasdePago objeto)
        {
            TblFormasdePago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las formas de pago o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de tipo TblFormasdePago </returns>
        public List<TblFormasdePago> Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            short codigo_new = 0;

            short.TryParse(codigo, out codigo_new);

            var datos = (from item in context.TblFormasdePago
                         where (item.IntIdFormaPago == codigo_new || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene las formas de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="registro">registro</param>
        /// <returns>Formas de pago</returns>
        public TblForPagos Consultar(short empresa, string codigo_transaccion, int numero_documento, int registro)
        {
            try
            {
                var forma_pago = (from documento in context.TblForPagos
                                  join transaccion in context.TblTransacciones
                                  on documento.IntTipoRecibo equals transaccion.IntIdTransaccion.ToString()
                                  where (documento.IntEmpresa == empresa)
                                  && (documento.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                  && (documento.IntRecibo == numero_documento)
                                  && (documento.IntRegistro == registro)
                                  select documento).FirstOrDefault();

                return forma_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos de pagos
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <returns></returns>
        public TblDocPagos Obtener(int codigo_empresa, string codigo_transaccion, int documento)
        {
            try
            {
                var _informe = (from doc_pago in context.TblDocPagos
                                where doc_pago.IntEmpresa == codigo_empresa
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
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los deralles del documento de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista de los deralles del documento de pago</returns>
        public List<TblForPagos> ObtenerFormasPago(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                var _informe = (from detalle_pago in context.TblForPagos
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

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia de la Forma de Pago
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Existencia de la Forma de Pago</returns>
        public bool ValidarExistenciaFormaPago(short codigo)
        {
            if (codigo == 0)
                throw new ApplicationException("No se encontró el código.");

            var forma_pago = Consultar(codigo);

            if (forma_pago != null)
                return true;
            else
                throw new ApplicationException("La Forma de Pago no existe.");
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Valida los datos del objeto
        /// </summary>
        /// <param name="detalle_mov_bco">detalle_mov_bco</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Objeto validado</returns>
        public PagoForma Validar(PagoForma detalle_mov_bco, Crud operacion)
        {
            // validar objeto recibido
            if (detalle_mov_bco == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "detalle_mov_bco", "PagoForma"));

            // valida la existencia del encabezado
            TblDocPagos documento = Obtener(detalle_mov_bco.Empresa, detalle_mov_bco.Transaccion, detalle_mov_bco.Documento);

            if (documento == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento de pago", detalle_mov_bco.Documento));

            // validar cantidad máxima de caracteres en observaciones
            if (detalle_mov_bco.DescripcionFormaPago != null && detalle_mov_bco.DescripcionFormaPago.Length > 500)
                throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "DescripcionFormaPago", 500));

            // valida si la operación es actualizar			
            if (operacion == Crud.Actualizar)
            {
                if (detalle_mov_bco.Registro <= 0)
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "registro del movimiento bancario del pago", detalle_mov_bco.Registro));

                TblForPagos mov_bco_validar = Consultar(detalle_mov_bco.Empresa, detalle_mov_bco.Transaccion, detalle_mov_bco.Documento, detalle_mov_bco.Registro);

                if (mov_bco_validar == null)
                    throw new ApplicationException("El movimiento bancario del pago no correponde con los datos indicados.");
            }

            // valida la naturaleza del detalle
            if (detalle_mov_bco.Naturaleza > 2 || detalle_mov_bco.Naturaleza < 0)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "naturaleza", detalle_mov_bco.Naturaleza));

            // valida la existencia de la forma de pago       
            ValidarExistenciaFormaPago(detalle_mov_bco.FormaPago);

            // valida la existencia del banco
            Ctrl_Bancos ctrl_Bancos = new Ctrl_Bancos(autenticacion);
            ctrl_Bancos.ValidarExistenciaBanco(detalle_mov_bco.Banco);

            // valida la naturaleza del documento de movimiento bancario
            if (string.IsNullOrWhiteSpace(detalle_mov_bco.Naturaleza.ToString()))
            {
                if (detalle_mov_bco.Naturaleza.Equals(0) && detalle_mov_bco.Naturaleza.Equals(1) && detalle_mov_bco.Naturaleza.Equals(2))
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la naturaleza", detalle_mov_bco.Banco));
            }

            // obtener los parámetros de configuración general
            Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
            General parametros_general = ctrl_Empresas.ObtenerParametrosGeneral();

            // validar que el objeto no permita datos en cero
            if (parametros_general.IntPermiteDatoCero == 0)
            {
                if (parametros_general.IntModoGral == 0)
                    ValidarDatosCero(detalle_mov_bco);
            }

            return detalle_mov_bco;
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Valida los datos que no pueden estar con valor cero
        /// </summary>
        /// <param name="documento_mvo_bco"></param>
        public void ValidarDatosCero(PagoForma documento_mvo_bco)
        {
            if (documento_mvo_bco.FormaPago.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "forma de pago", documento_mvo_bco.FormaPago));
            if (documento_mvo_bco.Banco.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "banco", documento_mvo_bco.Banco));
        }

        #endregion

        #endregion

    }
}
