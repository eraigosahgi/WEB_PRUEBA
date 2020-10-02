using HGICtrlUtilidades;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.PagosElectronicos
{
	public class Ctrl_Pagos
	{
		public string IniciarPago(TblPasarelaPagosPI objeto_base, bool completar = false)
		{
			try
			{
				if (completar)
					objeto_base = Completar(objeto_base);

				/******************** CONVIERTE EL OBJETO A FORMATO JSON Y LUEGO A BASE64 ********************/
				var objeto_pago = JsonConvert.SerializeObject(objeto_base);
				var bytes = Encoding.UTF8.GetBytes(objeto_pago);
				string datos_retorno_peticion = Convert.ToBase64String(bytes);

				return datos_retorno_peticion;

			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public TblPasarelaPagosPI Completar(TblPasarelaPagosPI objeto_base)
		{
			try
			{
				objeto_base.StrIdSeguridadRegistro = Guid.NewGuid();
				objeto_base.StrIdSeguridad = objeto_base.StrIdSeguridadRegistro.ToString();

				if (objeto_base.StrIdSeguridadDoc == Guid.Empty)
					objeto_base.StrIdSeguridadDoc = objeto_base.StrIdSeguridadRegistro;

				if (objeto_base.DatFechaDocumento == DateTime.MinValue)
					objeto_base.DatFechaDocumento = Cl_Fecha.GetFecha();

				if (objeto_base.DatFechaVencDocumento == DateTime.MinValue)
					objeto_base.DatFechaVencDocumento = Cl_Fecha.GetFecha();

				objeto_base.DatFechaRegistro = Cl_Fecha.GetFecha();
				objeto_base.StrComercioData = null;

				objeto_base.StrPagoIdPlataforma = "";
				objeto_base.StrIdDocumento = Guid.NewGuid().ToString();

				objeto_base.IntPagoEstado = EstadoPago.Pendiente.GetHashCode();

				if (objeto_base.IntValor <= 0)
					throw new ApplicationException("El valor del pago no puede ser menor o igual a 0 (cero).");

				objeto_base.IntValorIva = 0;

				objeto_base.StrCampo1 = string.Empty;
				objeto_base.StrCampo2 = string.Empty;
				objeto_base.StrCampo3 = string.Empty;

				objeto_base.StrPagoTicketID = string.Empty;
				objeto_base.StrPagoTransaccionCUS = string.Empty;
				objeto_base.IntPagoClicloTransaccion = 0;
				objeto_base.StrPagoCodBanco = "0";
				objeto_base.IntPagoCodServicio = 0;
				objeto_base.IntPagoFormaPago = 0;
				objeto_base.StrPagoCodFranquicia = "";
				objeto_base.DatFechaVerificacion = Cl_Fecha.GetFecha();
				objeto_base.StrMensajeVerificacion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoPago>(objeto_base.IntPagoEstado));
				objeto_base.IntIdAplicativo = 0;
				objeto_base.StrRutaProcedencia = CodigosAplicativo.Happgi.GetHashCode().ToString();

				if (string.IsNullOrWhiteSpace(objeto_base.StrRutaDestino))
					objeto_base.StrRutaDestino = "";

				objeto_base.StrAuthToken = "811021438";

				objeto_base.IntAuthCompania = 1;
				objeto_base.IntAuthEmpresa = 1;
				objeto_base.IntSincronizacion = true;
				objeto_base.DatFechaSync = Cl_Fecha.GetFecha();
				objeto_base.StrIdSeguridadPago = null;
				objeto_base.StrIdPlataforma = null;

				/******************** CONSTRUYE LA ENCRIPCIÓN DE LOS DATOS DE LA EMPRESA PARA EL INICIO DE LA PETICIÓN ********************/
				objeto_base.StrAuthIdEmpresa = Cl_Seguridad.Encriptar_SHA256(objeto_base.StrIdSeguridadRegistro.ToString() + "-" + objeto_base.StrClienteIdentificacion + "-" + objeto_base.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + objeto_base.StrIdSeguridadComercio + "-" + objeto_base.IntValor.ToString("0.##"));

				return objeto_base;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}



	}
}
