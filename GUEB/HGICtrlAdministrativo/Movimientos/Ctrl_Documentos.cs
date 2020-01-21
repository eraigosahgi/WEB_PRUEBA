using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_Documentos : BaseObject<TblDocumentos>
	{

		#region Constructores 

		public Ctrl_Documentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblDocumentos> Consultar(string codigo_transaccion)
		{
			var datos = (from item in context.TblDocumentos
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntTransaccion.Equals(codigo_transaccion)
				select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblDocumentos ConsultarPorCodigo(string codigo_transaccion, int documento)
		{
			var datos = (from item in context.TblDocumentos
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion.Equals(codigo_transaccion)
					  && item.IntDocumento == documento
				select item).FirstOrDefault();

			return datos;
		}

		public int ConsultarDocumentoConsecutivo(string codigo_transaccion)
		{
			var datos = (from item in context.TblDocumentos
				where item.IntEmpresa == this.autenticacion.App_Codigo
				      && item.IntTransaccion.Equals(codigo_transaccion)
				select item).OrderByDescending(x => x.IntDocumento).Take(1).FirstOrDefault();

			return datos.IntDocumento;

		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDocumentos Insertar(TblDocumentos objeto)
		{
			TblDocumentos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntBodega = "0";
				objeto.IntVinculado = "0";
				objeto.StrTerceroAux = "0";
				objeto.StrProductoP = "0";
				objeto.StrLoteP = "0";
				objeto.IntTranAux = "0";
				objeto.StrUsuarioGra = this.autenticacion.App_Usuario;
				objeto.StrTipoCartera = "0";
				objeto.DatFechaGra = Cl_Fecha.GetFecha();
				objeto.DatVencimiento = objeto.DatFecha;
				objeto.DatFeclDescuentoFin = objeto.DatFecha;
				objeto.StrOportunidad = "0";
				objeto.StrDVendedor = "0";
				objeto.StrTransportador = "0";
				objeto.IntBodegaDes = "0";
				objeto.IntCaja = "0";

				objeto.IntDocumento = ConsultarDocumentoConsecutivo(objeto.IntTransaccion) + 1;

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion,objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



	}
}
