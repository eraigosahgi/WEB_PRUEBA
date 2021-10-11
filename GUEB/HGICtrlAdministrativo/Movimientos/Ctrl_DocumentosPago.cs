using HGICtrlGeneral.Configuracion;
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
	public partial class Ctrl_DocumentosPago : BaseObject<TblDocumentosPago>
	{

		#region Constructores 

		public Ctrl_DocumentosPago(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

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
					objeto_retorno = this.Add(objeto);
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

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		public List<TblDocumentosPago> ConsultarPagosPos(string codigo_transaccion, int documento)
		{
			var datos = (from item in context.TblDocumentosPago
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IntTransaccion.Equals(codigo_transaccion)
							   && item.IntDocumento == documento
						 select item).OrderBy(x => x.IdRegistro).ToList();

			return datos;
		}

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
					this.Delete(objeto_bd);

					this.Add(objeto);

					//objeto_bd.IntForPago = objeto.IntForPago;
					//objeto_bd.StrBanco = objeto.StrBanco;
					//objeto_bd.StrDocref = objeto.StrDocref;
					//objeto_bd.IntValor = objeto.IntValor;
					//objeto_bd.StrObservaciones = objeto.StrObservaciones;
					
					//objeto_bd = this.Edit(objeto_bd);

				}
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_bd;

		}

		/// <summary>
		/// Crear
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
				}

			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}
		}

		public TblDocumentosPago ConsultarPorCodigo(Guid id_seguridad)
		{
			var datos = (from item in context.TblDocumentosPago
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}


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

	}
}
