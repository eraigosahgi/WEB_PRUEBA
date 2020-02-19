using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using System.Data.SqlClient;
using HGICtrlUtilidades.Funciones;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_Transacciones : BaseObject<TblTransacciones>
	{


		#region Constructores 

		public Ctrl_Transacciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTransacciones Insertar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		public TblTransacciones Actualizar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IntIdTransaccion);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				//General
				objeto_retorno.IntEmpresa = objeto.IntEmpresa;
				objeto_retorno.IntIdTransaccion = objeto.IntIdTransaccion;
				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.IntPuntoVenta = objeto.IntPuntoVenta;
				objeto_retorno.IntCausacion = objeto.IntCausacion;
				objeto_retorno.IntCuadre = objeto.IntCuadre;
				objeto_retorno.IntOperacionDoc = objeto.IntOperacionDoc;
				objeto_retorno.IntTipoDocumentoElectronico = objeto.IntTipoDocumentoElectronico;
				objeto_retorno.IntEstado = objeto.IntEstado;
				objeto_retorno.IntManConsecutivo = objeto.IntManConsecutivo;
				objeto_retorno.IntVisible = objeto.IntVisible;

				//Documentos
				objeto_retorno.IntDctoRef = objeto.IntDctoRef;
				objeto_retorno.IntIva = objeto.IntIva;
				objeto_retorno.IntFactura = objeto.IntFactura;
				objeto_retorno.IntDecimalesDet = objeto.IntDecimalesDet;
				objeto_retorno.IntDecimalesCartera = objeto.IntDecimalesCartera;
				objeto_retorno.IntDecimalesTotales = objeto.IntDecimalesTotales;
				objeto_retorno.IntPlazoDoc = objeto.IntPlazoDoc;
				objeto_retorno.IntUtilidad = objeto.IntUtilidad;
				objeto_retorno.IntActualizaConsecutivo = objeto.IntActualizaConsecutivo;
				objeto_retorno.StrObservaciones = objeto.StrObservaciones;

				//Inventarios
				objeto_retorno.StrFactorTexto = objeto.StrFactorTexto;

				//Dian
				objeto_retorno.StrNumResolucion = objeto.StrNumResolucion;
				objeto_retorno.StrPrefijo = objeto.StrPrefijo;
				objeto_retorno.DatFechaIniResol = objeto.DatFechaIniResol;
				objeto_retorno.DatFechaResol = objeto.DatFechaResol;
				objeto_retorno.DatFechaAprob = objeto.DatFechaAprob;
				objeto_retorno.IntDocI = objeto.IntDocI;
				objeto_retorno.IntDocF = objeto.IntDocF;
				objeto_retorno.StrClaveTecnicaDIAN = objeto.StrClaveTecnicaDIAN;
				objeto_retorno.IntAvisoRango = objeto.IntAvisoRango;
				objeto_retorno.IntAvisoRangoDias = objeto.IntAvisoRangoDias;
				objeto_retorno.IntEstadoFacturaE = objeto.IntEstadoFacturaE;
				objeto_retorno.StrIdSetDian = objeto.StrIdSetDian;
				objeto_retorno.StrResolucion = objeto.StrResolucion;

				//Impuestos
				objeto_retorno.IntBaseReteFteXTercero = objeto.IntBaseReteFteXTercero;
				objeto_retorno.IntBaseReteIvaXTercero = objeto.IntBaseReteIvaXTercero;
				objeto_retorno.IntBaseReteCreeAIU = objeto.IntBaseReteCreeAIU;

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTransacciones Eliminar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}




		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTransacciones> Consultar()
		{
			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && !item.IntCausacion.Equals(2) && !item.IntCausacion.Equals(3)
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTransacciones Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntIdTransaccion.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}


		#endregion


	}
}
