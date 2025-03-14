using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Contable;
using HGIData.Objetos;

namespace HGICtrlContable.Movimientos
{
    public partial class Ctrl_ConDocumentos : BaseObject<TblConDocumentos>
    {

        #region Constructores 

        public Ctrl_ConDocumentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConDocumentos> Consultar(string codigo_comprobante)
        {
            var datos = (from item in context.TblConDocumentos
                    .Include("TblConDetalleDocumentos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.StrComprobante.Equals(codigo_comprobante)
                         select item).ToList();

            return datos;
        }


        public List<TblConDocumentos> ConsultarGeneral(string codigo_comprobante, DateTime fecha_inicial, DateTime fecha_final, string numero_documento)
        {

            long num_doc = -1;
            long.TryParse(numero_documento, out num_doc);



            List<string> LstComprobantes = null;
            if (string.IsNullOrEmpty(codigo_comprobante))
            {
                codigo_comprobante = "*";
                LstComprobantes = Cl_Coleccion.ConvertirLista(codigo_comprobante, ',');
            }
            else
            {
                LstComprobantes = Cl_Coleccion.ConvertirLista(codigo_comprobante, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

            if (num_doc > 0)
            {
                var datos_Documento = (from Doc in context.TblConDocumentos.Include("TblConDetalleDocumentos")//.Include("TblDocumentosPago")
                                       where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                        && Doc.IntDocumento == num_doc
                                         && (LstComprobantes.Contains(Doc.StrComprobante.ToString()) || codigo_comprobante.Equals("*"))
                                       select Doc).OrderByDescending(x => x.DatFecha).OrderByDescending(x => x.IntDocumento).ToList();

                return datos_Documento;
            }



            var datos = (from Doc in context.TblConDocumentos.Include("TblConDetalleDocumentos")//.Include("TblDocumentosPago")
                         where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                         && (LstComprobantes.Contains(Doc.StrComprobante.ToString()) || codigo_comprobante.Equals("*"))

                         select Doc).OrderByDescending(x => x.DatFecha).OrderByDescending(x => x.IntDocumento).ToList();

            return datos;
        }

        public int ConsultarDocumentoConsecutivo(string codigo_comprobante)
        {

            var datos = (from item in context.TblConDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                        && item.StrComprobante.Equals(codigo_comprobante)
                         select item).OrderByDescending(x => x.IntDocumento).Take(1).FirstOrDefault();

            if (datos != null)
            {
                return datos.IntDocumento;
            }
            else
            {
                return 0;
            }

        }

        /// <summary>
        /// Obtiene los datos por comprobante y documento
        /// </summary>
        /// <returns>objetos</returns>
        public TblConDocumentos ConsultarPorCodigo(string codigo_comprobante, int documento)
        {
            var datos = (from item in context.TblConDocumentos.Include("TblConDetalleDocumentos").Include("TblComprobantes")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && item.StrComprobante.Equals(codigo_comprobante)
                      && item.IntDocumento == documento
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene los datos por idseguridad
        /// </summary>
        /// <returns>objetos</returns>
        public TblConDocumentos ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblConDocumentos.Include("TblConDetalleDocumentos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos contables por empresa, comprobante, documento y fecha inicial y final
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="comprobante">comprobante</param>
        /// <param name="documento">documento</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de tipo tabla TblConDocumentos</returns>
        public List<TblConDocumentos> ConsultarDocumentoContable(string empresa, string comprobante, string documento, DateTime fecha_inicial, DateTime fecha_final)
        {
            short _empresa = 0;
            short.TryParse(empresa, out _empresa);

            int _documento = 0;
            int.TryParse(documento, out _documento);


            var datos = (from item in context.TblConDocumentos
                         where (item.IntEmpresa == _empresa || empresa.Equals("*")) 
                         && (item.StrComprobante.Equals(comprobante) || comprobante.Equals("*"))
                         && (item.IntDocumento == _documento || documento.Equals("*"))
                         && (item.DatFecha <= fecha_final.Date && item.DatFecha >= fecha_inicial.Date)
                         select item).ToList();

            return datos;
        }
      
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConDocumentos Insertar(TblConDocumentos objeto)
        {
            TblConDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
                TblComprobantes comprobante = _comprobante.Consultar(objeto.StrComprobante);

                objeto = Convertir(objeto);

                if (Validar(objeto, 0, 1) == true)
                {
                    objeto_retorno = this.Add(objeto);
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                if (e.InnerException != null)
                {
                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                }
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        public TblConDocumentos Convertir(TblConDocumentos objeto)
        {

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;//1;
                objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;
                objeto.IntTipo = 0;
                objeto.IntValor = 0;
                objeto.IntEstado = 0;
                objeto.Impresiones = 0;
                objeto.IntGestion = 0;
                objeto.IdSeguridad = Guid.NewGuid();

                Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
                int maneja_consecutivo = (int)_comprobante.Consultar(objeto.StrComprobante).IntManConsecutivo;

                if (maneja_consecutivo == 1 || objeto.IntDocumento == 0)
                {
                    objeto.IntDocumento = ConsultarDocumentoConsecutivo(objeto.StrComprobante) + 1;
                }


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto;
        }


        /// <summary>
        /// Valida que el documento pueda tener modificaciones.
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="operacion">Proceso que se va hacer: 0 - Insertar, 1 - Editar, 2 - Eliminar</param>
        /// <param name="seccion">1 - Encabezado, 2 - Detalle</param>
        /// <returns></returns>
        public bool Validar(TblConDocumentos documento, int operacion, int seccion)
        {

            try
            {
                if (documento == null)
                    throw new ApplicationException("No se encontraron datos");

                //Valida que la fecha del documento este en el periodo del usuario
                Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
                TblCalendarioAdm calendario = _calendario.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);
                if (documento.DatFecha.Month != Convert.ToDateTime(calendario.DatFechaFinal).Month)
                {
                    throw new ApplicationException("Fecha del documento no pertenece al periodo");
                }

                //valida si el periodo esta guardado
                Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(autenticacion);
                TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Codigo);
                if (calendarioestado != null)
                {
                    if (calendarioestado.IntCerrado == 1)
                        throw new ApplicationException("El periodo se encuentra cerrado");
                }

                Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
                TblComprobantes comprobante = _comprobante.Consultar(documento.StrComprobante);

                if (comprobante.IntManConsecutivo == 1 && seccion == 1)
                {
                    int consecutivo = ConsultarDocumentoConsecutivo(documento.StrComprobante);
                    if (consecutivo + 1 != documento.IntDocumento && operacion == 0)
                    {
                        throw new ApplicationException("Consecutivo Invalido");
                    }

                    if (consecutivo != documento.IntDocumento && operacion == 2)
                    {
                        throw new ApplicationException("Accion no permitida con el documento por el control del consecutivo");
                    }

                }


            }
            catch (Exception e)
            {
                throw e;
            }

            return true;

        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConDocumentos Actualizar(TblConDocumentos objeto)
        {

            TblConDocumentos objeto_bd = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_bd = ConsultarPorCodigo(objeto.StrComprobante, objeto.IntDocumento);

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validar(objeto, 1, 1) == true)
                {
                    objeto_bd.DatFecha = objeto.DatFecha;

                    objeto_bd = this.Edit(objeto_bd);

                }


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }


            return objeto_bd;
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void Eliminar(TblConDocumentos objeto)
        {
            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validar(objeto, 2, 1) == true)
                {
                    this.Delete(objeto);
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

        }

    }
}
