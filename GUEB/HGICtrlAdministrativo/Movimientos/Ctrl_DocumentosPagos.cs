using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral;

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
					pago.IntForPago = Convert.ToInt16(paramtros.TblFormasDePAgoDef);//  (short)obj_pago.IntPagoFormaPago;
				}
				catch (Exception)
				{
				}
				pago.StrDocref = documento.IntDocRef.ToString();
				pago.StrBanco = paramtros.TblBancosDef;// obj_pago.StrPagoCodBanco;
				pago.StrTransref = documento.IntTranAux;
				pago.IntValor = obj_pago.IntValor;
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
