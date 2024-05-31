using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGInetFeAPI.ServicioResolucion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ApiFE
{
	public class Ctrl_Resolucion : BaseObject<TblTransacciones>
	{
		#region Constructores 

		public Ctrl_Resolucion(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene la resolución configurada en la plataforma de factura electrónica
		/// </summary>
		/// <param name="ruta_plataforma_servicios">ruta de plataforma de servicios, para obtener la ruta de factura electrónica</param>
		/// <param name="codigo_transaccion"></param>
		/// <param name="datos_transaccion">objeto de tipo TblTransaccion</param>
		/// <returns></returns>
		public Resolucion ConsultarResolucionPlataforma(string ruta_plataforma_servicios, TblTransacciones datos_transaccion)
		{
			Resolucion datos_respuesta = null;

			string url_plataforma = string.Empty;

			try
			{
				bool AsignoResolucion = false;
				List<Resolucion> DatosResolucion = new List<Resolucion>();

				AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(datos_transaccion.IntEstadoFacturaE);

				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);

				if (string.IsNullOrWhiteSpace(url_plataforma))
					throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

				//se valida si el documento es de tipo factura , exportacion, contingencia, Documento Soporte o POS Electronico para consultar resolucion de factura.
				List<int> lista_tipo_doc_e = new List<int> { 1, 4, 5, 7, 10 };

				if (!lista_tipo_doc_e.Contains(datos_transaccion.IntTipoDocumentoElectronico))
					throw new Exception("La Transacción no requiere proceso de Resolución.");


				Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = clase_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);


				if (datos_transaccion.IntEstadoFacturaE == 1)
				{
					if (!string.IsNullOrWhiteSpace(datos_transaccion.StrNumResolucion))
					{
						try
						{
							if (datos_empresa == null)
								throw new ApplicationException("No se encontraron los datos de la empresa.");

							if (string.IsNullOrWhiteSpace(datos_empresa.StrSerialFacturaE))
								throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

							DatosResolucion = HGInetFeAPI.Ctl_Resolucion.Obtener(url_plataforma, datos_empresa.StrSerialFacturaE, datos_empresa.StrNit);

							foreach (Resolucion item in DatosResolucion)
							{
								if (item.NumeroResolucion.Equals(datos_transaccion.StrNumResolucion) && item.Prefijo.Equals(datos_transaccion.StrPrefijo))
								{
									return item;
								}
							}
						}
						catch (Exception ex)
						{
							throw new ApplicationException(ex.Message, ex.InnerException);
						}
					}
					else
					{
						throw new ApplicationException("No tiene número de resolución.");
					}
				}
				else if (!string.IsNullOrWhiteSpace(datos_transaccion.StrNumResolucion))
				{
					try
					{
						Resolucion resolucion_ing = new Resolucion();

						if (!string.IsNullOrEmpty(datos_transaccion.StrNumResolucion))
							resolucion_ing.NumeroResolucion = datos_transaccion.StrNumResolucion;
						else
							throw new ApplicationException("Número de Resolución vacío.");


						if (datos_transaccion.DatFechaIniResol != null)
							resolucion_ing.FechaVigenciaInicial = Convert.ToDateTime(datos_transaccion.DatFechaIniResol);
						else
							throw new ApplicationException("Fecha Inicial de Resolución vacía.");


						if (datos_transaccion.DatFechaResol != null)
							resolucion_ing.FechaVigenciaFinal = Convert.ToDateTime(datos_transaccion.DatFechaResol);
						else
							throw new ApplicationException("Fecha Final de Resolución vacía.");


						if (datos_transaccion.DatFechaAprob != null)
							resolucion_ing.FechaResolucion = Convert.ToDateTime(datos_transaccion.DatFechaAprob);
						else
							throw new ApplicationException("Fecha de Resolución vacía.");


						if (datos_transaccion.IntDocI > 0)
							resolucion_ing.RangoInicial = datos_transaccion.IntDocI;
						else
							throw new ApplicationException("Rango Inicio de Resolución vacío");


						if (datos_transaccion.IntDocF > 0)
							resolucion_ing.RangoFinal = datos_transaccion.IntDocF;
						else
							throw new ApplicationException("Rango Final de Resolución vacío");


						if (!string.IsNullOrEmpty(datos_transaccion.StrClaveTecnicaDIAN))
							resolucion_ing.ClaveTecnica = datos_transaccion.StrClaveTecnicaDIAN;
						else
							throw new ApplicationException("Clave técnica vacía");


						if (!string.IsNullOrEmpty(datos_transaccion.StrIdSetDian))
							resolucion_ing.SetIdDian = datos_transaccion.StrIdSetDian;
						else
							throw new ApplicationException("Id Set Dian vacío");


						resolucion_ing.Prefijo = datos_transaccion.StrPrefijo;

						if (datos_empresa == null)
							throw new ApplicationException("No se encontraron los datos de la empresa.");

						if (string.IsNullOrWhiteSpace(datos_empresa.StrSerialFacturaE))
							throw new ApplicationException("La empresa no tiene configurada facturación electrónica.");

						resolucion_ing.Identificacion = datos_empresa.StrNit;

						DatosResolucion = HGInetFeAPI.Ctl_Resolucion.ObtenerResHab(url_plataforma, datos_empresa.StrSerialFacturaE, resolucion_ing.Identificacion, resolucion_ing);

						foreach (Resolucion item in DatosResolucion)
						{

							if (item.NumeroResolucion.Equals(datos_transaccion.StrNumResolucion) && item.Prefijo.Equals(datos_transaccion.StrPrefijo))
								AsignoResolucion = true;
						}
					}
					catch (Exception ex)
					{
						throw new ApplicationException(ex.Message, ex.InnerException);
					}
				}
				if (AsignoResolucion == false)
					throw new ApplicationException("No se encontraron datos asociados a la resolución ingresada.");
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
			return datos_respuesta;

		}

	}
}
