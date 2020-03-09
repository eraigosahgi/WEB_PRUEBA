using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DocumentosElectronicos : BaseObject<TblFacturaE>
	{
		#region Constructores 

		public Ctrl_DocumentosElectronicos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		public List<TblFacturaE> Enviar_FE(List<Guid> list_id_documento, string idtransaccion)
		{
			List<TblFacturaE> objeto_retorno = null;

			try
			{
				Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
				TblTransacciones transaccion = _transaccion.Consultar(idtransaccion);

				
				Ctrl_Documentos  Enviar_documentos = new Ctrl_Documentos(autenticacion);
				Enviar_documentos.Fe_Enviar(list_id_documento, transaccion);

				objeto_retorno = Consultar(list_id_documento);


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				//if (objeto_retorno != null)
				//	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto_retorno.IntTransaccion, objeto_retorno.IntDocumento);

				Cl_RegistroLog.Guardar(idtransaccion, "documentos_electronicos", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblFacturaE Insertar(TblDocumentos objeto)
		{
			TblFacturaE objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Convertir(objeto);

				objeto_retorno = this.Add(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		public TblFacturaE Convertir(TblDocumentos documento)
		{

			if (documento == null)
				throw new ApplicationException("No se encontraron datos.");

			TblFacturaE objeto = new TblFacturaE();

			try
			{
				objeto.IntProceso = 0;
				objeto.IntEstado = 0;
				objeto.IntEstadoFacturaE = 0;
				objeto.IdSeguridad = (Guid)documento.IdSeguridad;
				objeto.IntTransaccion = documento.IntTransaccion;
				objeto.IntDocumento = documento.IntDocumento;
				objeto.IntEmpresa = documento.IntEmpresa;
				objeto.IntVersionFe = 2;
				objeto.IntEnviar = true;


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", documento.IntTransaccion, documento.IntDocumento);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", documento.IntTransaccion, documento.IntDocumento), "documentos", e.Message, e.InnerException.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}


		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblFacturaE Actualizar(object respuesta, TblTransacciones transaccion, string error_mensaje = "")
		{
			if (respuesta == null)
				throw new ApplicationException("No se encontraron datos.");

			var respuesta_Fe = (dynamic)null;

			if (transaccion.IntTipoDocumentoElectronico < 2 || transaccion.IntTipoDocumentoElectronico > 3)
			{
				respuesta_Fe = new List<HGInetFeAPI.ServicioFactura.DocumentoRespuesta>();
			}
			else if (transaccion.IntTipoDocumentoElectronico == 3)
			{
				respuesta_Fe = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta>();
			}
			else if (transaccion.IntTipoDocumentoElectronico == 2)
			{
				respuesta_Fe = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta>();
			}

			TblFacturaE objeto_bd = null;

			respuesta_Fe = respuesta;

			bool Actualizar = false;

			try
			{
				//foreach (HGInetFeAPI.ServicioFactura.DocumentoRespuesta item in respuesta_Fe)
				foreach (var item in respuesta_Fe)
				{
					objeto_bd = ConsultarPorCodigo(Guid.Parse(item.CodigoRegistro));

					if (objeto_bd == null)
						throw new ApplicationException("No se encontraron datos para actualizar en FactuaE.");

					//Se valida si genero error el proceso antes de enviar para que solo actualice el mensaje que genero
					if (!string.IsNullOrEmpty(error_mensaje))
					{
						Actualizar = true;
						objeto_bd.IntProceso = 0;
						objeto_bd.IntEstado = 0;
						objeto_bd.Strmensaje = error_mensaje;

					}
					else
					{
						if (item.IdProceso > 2 && item.IdProceso < 92)
						{
							Actualizar = true;
						}
						else if (item.IdProceso == 94)
						{
							Actualizar = true;
						}

						if (Actualizar == false)
						{
							if (item.Error == null)
							{
								if (item.IdProceso == 94)
								{
									objeto_bd.IntProceso = item.IdProceso;
									Actualizar = true;
								}

							}
							else
							{
								Actualizar = true;
								objeto_bd.IntProceso = 0;
								objeto_bd.IntEstado = 0;
								objeto_bd.Strmensaje = item.Error.Mensaje.Replace("'", ""); //item.Error.Mensaje.Replace("'", "");
								if (item.IdProceso == 94)
									objeto_bd.IntProceso = item.IdProceso;
							}
						}
						else
						{
							objeto_bd.DatFechaEnvio = item.FechaRecepcion;
							objeto_bd.DatFechaProceso = item.FechaUltimoProceso;
							objeto_bd.StrFacturaEGuid = item.IdDocumento;
							objeto_bd.IntProceso = item.IdProceso;
							objeto_bd.IntEstado = (short)item.IdEstado;
							objeto_bd.StrProcesoDes = item.DescripcionProceso;
							objeto_bd.IntAceptacionAdquiriente = item.Aceptacion;
							objeto_bd.StrMotivoRechazo = item.MotivoRechazo;
							objeto_bd.StrRutaXML = item.UrlXmlUbl;
							objeto_bd.StrRutaPDF = item.UrlPdf;
							objeto_bd.StrUrlAnexos = item.UrlAnexo;
							objeto_bd.IntVersionFe = (short)item.IdVersionDian;

							if (!string.IsNullOrEmpty(item.UrlAuditoria))
								objeto_bd.StrUrlAuditoria = item.UrlAuditoria;

							objeto_bd.IntProcesoFinalizado = item.ProcesoFinalizado;

							if (item.Error == null && !string.IsNullOrEmpty(objeto_bd.Strmensaje))
							{
								if (item.IdProceso > 5)
								{
									objeto_bd.Strmensaje = string.Empty;
									if (item.EstadoDian != null)
									{
										objeto_bd.Strmensaje = string.Format("Respuesta DIAN: {0} - Cod. {1}", item.EstadoDian.Descripcion, item.EstadoDian.CodigoRespuesta);
									}

								}

							}
							else
							{
								if (item.EstadoDian != null)
									objeto_bd.Strmensaje = string.Format("Respuesta DIAN: {0} - Cod. {1}", item.EstadoDian.Descripcion, item.EstadoDian.CodigoRespuesta);
							}

						}

					}

					if (Actualizar == true)
					{
						objeto_bd = this.Edit(objeto_bd);
					}


				}

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto_bd != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_bd;
		}


		/// <summary>
		/// Obtiene todos los documentos Pendientes por Enviar
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblFacturaE> ConsultarPendientes(string codigo_transaccion)
		{
			var datos = (from item in context.TblFacturaE.AsNoTracking()
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion.Equals(codigo_transaccion)
				      && (item.IntProceso == 0 || (item.IntProceso > 91 && item.IntProceso < 95))
					  && (item.IntEstado == 0)
					  //&& (item.TblDocumentos.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo)
					  //&& (item.TblDocumentos.DatFecha.Month >)
				select item).OrderBy(x => x.IntDocumento).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los documentos Pendientes por Enviar
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblFacturaE> ConsultarPorFechas(string codigo_transaccion, DateTime fecha_ini, DateTime fecha_fin)
		{

			fecha_ini = fecha_ini.Date;

			fecha_fin = new DateTime(fecha_fin.Year, fecha_fin.Month, fecha_fin.Day, 23, 59, 59, 999);

			var datos = (from item in context.TblFacturaE.AsNoTracking()
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion.Equals(codigo_transaccion)
				      && (item.IntProceso > 0)
				      && (item.IntEstado > 0)
					&& (item.TblDocumentos.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo)
				    && (item.TblDocumentos.DatFecha >= fecha_ini && item.TblDocumentos.DatFecha <= fecha_fin)
				select item).OrderByDescending(x => x.IntDocumento).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblFacturaE> Consultar()
		{
			var datos = (from item in context.TblFacturaE.AsNoTracking()
				select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblFacturaE ConsultarPorCodigo(string codigo_transaccion, int documento)
		{
			var datos = (from item in context.TblFacturaE
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion.Equals(codigo_transaccion)
				      && item.IntDocumento == documento
				select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene un documento por guid de seguridad
		/// </summary>
		/// <param name="id_seguridad">Guid de seguridad</param>
		/// <returns>TblDocumentos</returns>
		public TblFacturaE ConsultarPorCodigo(Guid id_seguridad)
		{
			var datos = (from item in context.TblFacturaE
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IdSeguridad == id_seguridad
				select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene los datos por una lista de Guids
		/// </summary>
		/// <param name="list_id_seguridad"></param>
		/// <returns></returns>
		public List<TblFacturaE> Consultar(List<Guid> list_id_seguridad)
		{
			List<TblFacturaE> datos = (from item in context.TblFacturaE.AsNoTracking()
						 where list_id_seguridad.Contains(item.IdSeguridad)
				select item).ToList();

			return datos;
		}


	}
}
