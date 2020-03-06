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
				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
				TblDocumentos documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

				if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 0,2) == true)
				{
					objeto = Convertir(objeto);
					objeto = CalcularValores(objeto);
					objeto.IdSeguridad = Guid.NewGuid();

					objeto_retorno = this.Add(objeto);
				}

			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				//if (objeto != null)
				//	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		public TblDetalleDocumentos Convertir(TblDetalleDocumentos detalle)
		{

			TblDetalleDocumentos objeto = new TblDetalleDocumentos();

			try
			{
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");

				
				objeto = detalle;


				objeto.StrLote = "0";
				objeto.StrTalla = "0";
				objeto.StrColor = "0";
				objeto.IntBodega = "0";
				objeto.StrSerie = (Consultar(objeto.IntTransaccion,objeto.IntDocumento).Count + 1).ToString();
				objeto.StrSerie1 = "0";
				objeto.StrSerie2 = "0";
				objeto.StrSerie3 = "0";
				objeto.IntCantidadDoc = objeto.IntCantidad;


				//tiene Validacion no para happgi
				objeto.IntFactor = 1;

				objeto.IntValorCosto = 0;
				objeto.IntValorUnitarioW = 0;
				objeto.IntCostoAgregado = 0;
				objeto.IntSaldoI = 0;
				objeto.IntSaldoF = 0;
				objeto.IntVUSaldoI = 0;
				objeto.IntVUSaldoF = 0;
				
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

			TblDetalleDocumentos objeto_bd = new TblDetalleDocumentos();

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				Eliminar(objeto_bd);

				bool act_valores = false;

				objeto_bd.StrProducto = objeto.StrProducto;
				
				if (!objeto.IntCantidad.Equals(objeto_bd.IntCantidad))
				{
					objeto_bd.IntCantidad = objeto.IntCantidad;
					act_valores = true;
				}
				if (!objeto.IntValorUnitario.Equals(objeto_bd.IntValorUnitario))
				{
					objeto_bd.IntValorUnitario = objeto.IntValorUnitario;
					act_valores = true;
				}

				if (objeto.IntGratis == false)
				{
					if (objeto.IntPorDescuento != objeto_bd.IntPorDescuento && objeto.IntValorDescuento == objeto_bd.IntValorDescuento)
					{
						objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
						objeto_bd.IntValorDescuento = (objeto_bd.IntCantidad * objeto_bd.IntValorUnitario) * objeto_bd.IntPorDescuento;
					}
					else if (objeto.IntPorDescuento == objeto_bd.IntPorDescuento && objeto.IntValorDescuento != objeto_bd.IntValorDescuento)
					{
						objeto_bd.IntValorDescuento = objeto.IntValorDescuento;
						objeto_bd.IntPorDescuento = objeto_bd.IntValorDescuento / (objeto_bd.IntCantidad * objeto_bd.IntValorUnitario);
					}
					else if (act_valores == true)
					{
						objeto_bd.IntValorDescuento = (objeto_bd.IntCantidad * objeto_bd.IntValorUnitario) * objeto_bd.IntPorDescuento;
					}
				}
				else
				{
					objeto_bd.IntPorDescuento = 0;
					objeto_bd.IntValorDescuento = 0;

				}

				objeto_bd.IntGratis = objeto.IntGratis;




				objeto_bd = Convertir(objeto_bd);
				objeto_bd = CalcularValores(objeto_bd);
				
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
		/// Actualiza el detalle y los totales del documento
		/// </summary>
		/// <param name="objeto">Objeto Tbl del detalle que tiene modificacion</param>
		/// <returns>Objeto Tbl del documento con totales Actualizados</returns>
		public TblDocumentos ActualizarDocumentoDet(TblDetalleDocumentos objeto)
		{

			TblDocumentos documento = new TblDocumentos();
			try
			{
				
				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
				documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

				if (_documento.Validaciones_documento(documento, objeto.IntTransaccion,1,2) == true)
				{
					TblDetalleDocumentos detalle = new TblDetalleDocumentos();
					detalle = Actualizar(objeto);

					//Proceso que hace ERP
					_documento.TotalesDocumento(ref documento);
				}

			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				//if (objeto != null)
				//	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}


				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return documento;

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
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Empty;

				//if (objeto != null)
				//	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}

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



		public TblDetalleDocumentos CalcularValores(TblDetalleDocumentos detalle)
		{
			TblDetalleDocumentos objeto = new TblDetalleDocumentos();

			try
			{
				
				objeto = detalle;
				TblProductos producto = new TblProductos();

				producto = (from item in context.TblProductos where item.StrIdProducto.Equals(objeto.StrProducto) select item).FirstOrDefault();
				//decimal iva = producto.TblIvas.intValor;

				TblTransacciones transaccion = new TblTransacciones();
				transaccion = (from item in context.TblTransacciones where item.IntIdTransaccion.Equals(objeto.IntTransaccion) && item.IntEmpresa.Equals(objeto.IntEmpresa) select item).FirstOrDefault();


				int decimales_detalle = transaccion.IntDecimalesDet;


				//este calculo tiene su proceso
				objeto.IntValorTotal = decimal.Round((objeto.IntCantidad * objeto.IntValorUnitario), decimales_detalle, MidpointRounding.AwayFromZero);
				objeto.IntPorDescuento = (objeto.IntPorDescuento == 0) && (objeto.IntValorDescuento > 0) ? decimal.Round((objeto.IntValorDescuento / objeto.IntValorTotal), 8, MidpointRounding.AwayFromZero) : objeto.IntPorDescuento;
				objeto.IntValorDescuento = (objeto.IntPorDescuento > 0) && (objeto.IntValorDescuento == 0) ? decimal.Round((objeto.IntValorTotal * (objeto.IntPorDescuento)), decimales_detalle, MidpointRounding.AwayFromZero) : objeto.IntValorDescuento;
				objeto.IntValorIva = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblIvas.intValor.Value), decimales_detalle, MidpointRounding.AwayFromZero);
				objeto.StrUnidad = producto.StrUnidad;

				if (producto.TblImpuesto1.intValor.Value > 0)
					objeto.IntVrImpuesto1 = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblImpuesto1.intValor.Value), decimales_detalle, MidpointRounding.AwayFromZero);
				else if (producto.IntImpConsumo > 0)
					objeto.IntVrImpuesto1 = decimal.Round((objeto.IntCantidad * producto.IntImpConsumo), decimales_detalle, MidpointRounding.AwayFromZero);


				objeto.IntReteFte = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblRetencionFte.IntPorcentaje), decimales_detalle, MidpointRounding.AwayFromZero);
				objeto.IntVlrBaseImpto = decimal.Round((objeto.IntValorTotal - objeto.IntValorDescuento), decimales_detalle, MidpointRounding.AwayFromZero);

				if (objeto.IntGratis == true)
					objeto.IntValorTotal = 0;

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

		//Se comenta por si se cambia la forma de Calcular el detalle y los totales del documento
		/*
		public TblDetalleDocumentos CalcularDetalleAct(TblDetalleDocumentos detalle)
		{

			TblDetalleDocumentos objeto = new TblDetalleDocumentos();

			try
			{
				
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = detalle;


				TblDetalleDocumentos objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntCantidad = objeto.IntCantidad.Equals(objeto_bd.IntCantidad) ? objeto_bd.IntCantidad : objeto_bd.IntCantidad + (objeto.IntCantidad * -1);
				objeto.IntValorUnitario = objeto.IntValorUnitario.Equals(objeto_bd.IntValorUnitario) ? objeto_bd.IntValorUnitario : (objeto_bd.IntValorUnitario - objeto.IntValorUnitario) * -1;
				objeto.IntPorDescuento = objeto.IntPorDescuento.Equals(objeto_bd.IntPorDescuento) ? objeto_bd.IntPorDescuento : (objeto_bd.IntPorDescuento - objeto.IntPorDescuento) * -1;
				
				decimal val_descuento = (objeto.IntCantidad * (objeto_bd.IntValorUnitario + objeto.IntValorUnitario)) * objeto.IntPorDescuento;
				objeto.IntValorDescuento = objeto.IntValorDescuento.Equals(val_descuento) ? objeto_bd.IntValorDescuento : (objeto_bd.IntValorDescuento - val_descuento) * -1;

				

				objeto = Convertir(objeto);
				objeto = CalcularValores(objeto);


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;

		}*/


	}
}
