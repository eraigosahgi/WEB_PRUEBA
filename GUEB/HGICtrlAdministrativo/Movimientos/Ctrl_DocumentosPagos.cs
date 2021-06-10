using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral;
using HGICtrlUtilidades.Enumerables.PagosElectronicos;

namespace HGICtrlAdministrativo.Movimientos
{
	class Ctrl_DocumentosPagos : BaseObject<TblDocumentosPago>
	{

		#region Constructores 

		public Ctrl_DocumentosPagos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		#region Insertar

		/// <summary>
		/// Inserta un pago
		/// </summary>
		/// <param name="obj_pago">objeto pasarela pagos PI</param>
		/// <param name="documento">TblDocumento</param>
		/// <returns>TblDocumentoPago</returns>
		public TblDocumentosPago Insertar(TblPasarelaPagosPI obj_pago, TblDocumentos documento)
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
							pago.IntForPago = (string.IsNullOrEmpty(paramtros.TblFormaDefPagoPSE))? Convert.ToInt16(paramtros.TblFormasDePAgoDef): Convert.ToInt16(paramtros.TblFormaDefPagoPSE);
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



		public TblDocumentosPago Insertar(TblDocumentosPago registro)
		{
			try
			{

				TblDocumentosPago resultado = this.Add(registro);

				return resultado;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}
		#endregion


	}
}
