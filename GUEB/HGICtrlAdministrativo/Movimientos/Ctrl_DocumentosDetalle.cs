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
	public class Ctrl_DocumentosDetalle : BaseObject<TblDetalleDocumentos>
	{
		#region Constructores 

		public Ctrl_DocumentosDetalle(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentos Insertar(TblDetalleDocumentos objeto)
		{
			TblDetalleDocumentos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = Convertir(objeto);
				objeto.IdSeguridad = Guid.NewGuid();

				objeto_retorno = this.Add(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		public TblDetalleDocumentos Convertir(TblDetalleDocumentos objeto)
		{

			TblProductos producto = new TblProductos();
			
			producto = (from item in context.TblProductos where item.StrIdProducto.Equals(objeto.StrProducto)select item).FirstOrDefault();
			//decimal iva = producto.TblIvas.intValor;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto.StrLote = "0";
				objeto.StrTalla = "0";
				objeto.StrColor = "0";
				objeto.IntBodega = "0";
				objeto.StrSerie = (Consultar(objeto.IntTransaccion,objeto.IntDocumento).Count + 1).ToString();
				objeto.StrSerie1 = "0";
				objeto.StrSerie2 = "0";
				objeto.StrSerie3 = "0";
				objeto.IntCantidadDoc = objeto.IntCantidad;
				objeto.StrUnidad = producto.StrUnidad;


				//tiene Validacion no para happgi
				objeto.IntFactor = 1;


				//este calculo tiene su proceso
				objeto.IntValorTotal = (objeto.IntCantidad * objeto.IntValorUnitario);
				objeto.IntValorDescuento = (objeto.IntPorDescuento > 0) && (objeto.IntValorDescuento == 0) ? decimal.Round((objeto.IntValorTotal * (objeto.IntPorDescuento / 100)), 2, MidpointRounding.AwayFromZero) : objeto.IntValorDescuento;
				objeto.IntPorDescuento = (objeto.IntPorDescuento == 0) && (objeto.IntValorDescuento > 0) ? decimal.Round((objeto.IntValorDescuento/objeto.IntValorTotal) * 100, 2, MidpointRounding.AwayFromZero): objeto.IntPorDescuento/100 ;				
				objeto.IntValorIva = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblIvas.intValor.Value),2, MidpointRounding.AwayFromZero);
				objeto.IntVrImpuesto1 = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblImpuesto1.intValor.Value), 2, MidpointRounding.AwayFromZero);
				objeto.IntValorCosto = 0;
				objeto.IntValorUnitarioW = 0;
				objeto.IntCostoAgregado = 0;
				objeto.IntReteFte = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblRetencionFte.IntPorcentaje), 2, MidpointRounding.AwayFromZero);
				objeto.IntSaldoI = 0;
				objeto.IntSaldoF = 0;
				objeto.IntVUSaldoI = 0;
				objeto.IntVUSaldoF = 0;
				objeto.IntVlrBaseImpto = decimal.Round((objeto.IntValorTotal - objeto.IntValorDescuento),2,MidpointRounding.AwayFromZero);


				objeto.IntDocRefD = 0;
				objeto.StrCCosto = "0";
				objeto.StrSubCCosto = "0";
				objeto.StrSucursal = "0";
				objeto.StrTercero = "0";
				objeto.StrVinculado = "0";
				objeto.IntTipo = 0;
				objeto.IntImpresion = 0;
				objeto.StrVendedor = "0";

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;
		}


		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentos Actualizar(TblDetalleDocumentos objeto)
		{

			TblDetalleDocumentos objeto_bd = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				Eliminar(objeto_bd);

				objeto_bd.StrProducto = objeto.StrProducto;
				objeto_bd.IntCantidad = objeto.IntCantidad;
				objeto_bd.IntValorUnitario = objeto.IntValorUnitario;
				objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
				objeto_bd.IntValorDescuento = objeto.IntValorDescuento;
				objeto_bd.IntGratis = objeto.IntGratis;


				objeto_bd = Convertir(objeto_bd);

				
			
				objeto_bd = this.Add(objeto_bd);


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_bd;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetalleDocumentos Eliminar(TblDetalleDocumentos objeto)
		{
			TblDetalleDocumentos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblDetalleDocumentos> Consultar(string codigo_transaccion, int codigo_documento)
		{
			var datos = (from item in context.TblDetalleDocumentos
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion.Equals(codigo_transaccion)
				      && item.IntDocumento == codigo_documento
				select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public TblDetalleDocumentos ConsultarPorCodigo(Guid id_seguridad)
		{
			var datos = (from item in context.TblDetalleDocumentos
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IdSeguridad==id_seguridad
				select item).FirstOrDefault();

			return datos;
		}


	}
}
