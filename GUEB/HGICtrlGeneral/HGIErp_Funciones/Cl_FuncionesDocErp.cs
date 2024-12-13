using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.HGIErp_Funciones
{
	public class Cl_FuncionesDocErp : BaseObject<TblEmpresas>
	{
		public Cl_FuncionesDocErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		public string ValidaCantidad(string PTransaccion, short GBytMensajeMaximo, short GBytMensajeMinimo, short MintTipoTransaccion, int MintControlExistencias, short MBytManejaEnsamble, string PProducto, string PUnidad, string PLote, string PTalla, string PColor, string PBodega, ref int Respuesta, ref string PMensaje, ref decimal PCantidad, double PCantidadMinima, string PstrUbicacion)
		{
			try
			{
				short IntKardex;
				decimal Cantidad;
				decimal Saldo;

				TblPresentacion PresentacionP = context.TblPresentacion.Where(t => t.StrProducto.Equals(PProducto) && t.StrUnidad == PUnidad).FirstOrDefault();
				Cantidad = PCantidad * PresentacionP.IntCantidad;

				TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(PProducto)).FirstOrDefault();
				IntKardex = Producto.IntKardex;

				TblTransacciones TransaccionG = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();

				Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

				if (IntKardex == 1)
				{
					if (TransaccionG.IntLote == 1 && TransaccionG.IntTipoTransaccion == 20 || TransaccionG.IntTipoTransaccion == 4)
						Saldo = ctrl_erp.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PstrUbicacion, 1, 1, 1, true);
					else
						Saldo = ctrl_erp.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PstrUbicacion, 0, 1, 1, true);

					TblMaximoMinimo MaximoMinimo = context.TblMaximoMinimo.Where(t => t.StrProducto.Equals(PProducto) && (!string.IsNullOrWhiteSpace(PBodega) ? t.IntBodega.Equals(PBodega) : t.IntBodega != null)).FirstOrDefault();

					switch (MintTipoTransaccion)
					{
						case 1:
							{
								if (GBytMensajeMaximo == 1)
								{
									if ((Saldo + Cantidad) > MaximoMinimo.IntMaximo)
									{
										Respuesta = 1;
										PMensaje = "Existencia Por Encima del Máximo" + Environment.NewLine + Environment.NewLine;
									}
								}
								break;
							}

						case 20:
						case 4:
							{
								if (GBytMensajeMinimo == 1)
								{
									if ((Saldo + Cantidad) < MaximoMinimo.IntMinimo)
									{
										Respuesta = 1;
										PMensaje = "Existencia Por debajo del Mínimo" + Environment.NewLine + Environment.NewLine;
									}
								}
								break;
							}
					}

					if (PCantidadMinima > Convert.ToDouble(Cantidad) & PCantidadMinima != 0)
					{
						Respuesta = 2;
						PMensaje = "La cantidad minima debe ser : " + PCantidadMinima + Environment.NewLine;
					}

					switch (MintControlExistencias)
					{
						case 1:
							{
								if (Cantidad > Saldo)
								{
									// se valida si ya hay bloqueo
									if (Respuesta != 2)
									{
										Respuesta = 1;
										PMensaje = " Saldo Inexistente";
									}
									else
										PMensaje += "  Saldo Inexistente";
								}
								break;
							}

						case 2:
							{
								if (Cantidad < 0)
								{
								}
								else if (Saldo <= 0)
								{
									Respuesta = 2;
									PMensaje = " Saldo Inexistente";
								}
								else if (Cantidad > Saldo)
								{
									Respuesta = 2;
									PMensaje = " Saldo Inexistente";
								}
								break;
							}

						case 3:
							{
								List<QrySaldoPedidos> SaldosPedido = context.QrySaldoPedidos.Where(t => t.intEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntAno == autenticacion.App_Parametros.UsuarioAnyo && t.IntPeriodo == autenticacion.App_Parametros.UsuarioPeriodo && t.IntTransaccion.Equals(PTransaccion) && t.StrProducto.Equals(PProducto) && t.IntSaldoFinal > 0).ToList();

								Saldo = Saldo -SaldosPedido.Sum(x => x.IntSaldoFinal).Value;
								if (Cantidad < 0)
								{
								}
								else if (Saldo <= 0)
								{
									Respuesta = 2;
									PMensaje = "La cantidad mas los pedidos supera el saldo existente" + Environment.NewLine;
									PMensaje = PMensaje + "Producto " + PProducto + Environment.NewLine;
									PMensaje = PMensaje + "Saldo    " + Saldo + Environment.NewLine;
									PMensaje = PMensaje + "Pedido   " + Cantidad + Environment.NewLine;
								}
								else if (Cantidad > Saldo)
								{
									Respuesta = 2;
									PMensaje = "La cantidad mas los pedidos supera el saldo existente" + Environment.NewLine;
									PMensaje = PMensaje + "Producto " + PProducto + Environment.NewLine;
									PMensaje = PMensaje + "Saldo    " + Saldo + Environment.NewLine;
									PMensaje = PMensaje + "Pedido   " + Cantidad + Environment.NewLine;
								}

								break;
							}
					}
				}

				//ValidaCantidad = Respuesta;

				if (MBytManejaEnsamble == 1)
				{
					string TrEnsamble;
					short EnsambleXBodega;
					short TipoEnsamble;
					TrEnsamble = TransaccionG.IntTrEnsamble;
					EnsambleXBodega = TransaccionG.IntEnsamblexBodega;
					TipoEnsamble = TransaccionG.IntTipoEnsamble;
					ValidaExistenciasEnsamble(TrEnsamble, PProducto, TipoEnsamble, EnsambleXBodega, PBodega, Cantidad, ref Respuesta, ref PMensaje);
				}

				return PMensaje;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		private bool ValidaExistenciasEnsamble(string TREnsamble, string PProducto, short PTipoEnsamble, short PEnsambleXBodega, string Pbodega, decimal PCantidad, ref int PRespuesta, ref string Pmensaje)
		{
			short Kardex;
			int ControlExistencias;
			string ProductoPPal;
			string ProductoSec;
			decimal Cantidad;
			decimal CantidadTotal;
			string PLote = "0";
			string PTalla = "0";
			string PColor = "0";

			if (PRespuesta > 0)
				return true;

			TblTransacciones TransaccionG = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(TREnsamble)).FirstOrDefault();
			ControlExistencias = TransaccionG.IntControlExistencias;

			List<TblEnsamble> EnsambleProd = context.TblEnsamble.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.StrProductoPPal.Equals(PProducto) && t.IntTipo == PTipoEnsamble).ToList();

			Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

			foreach (TblEnsamble item in EnsambleProd)
			{
				try
				{
					ProductoPPal = item.StrProductoPPal;
					ProductoSec = item.StrProductoSecundario;
					Cantidad = item.IntCantidad;

					if (PEnsambleXBodega == 1)
						Pbodega = item.StrBodega;

					TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(ProductoSec)).FirstOrDefault();

					Kardex = Producto.IntKardex;

					CantidadTotal = PCantidad * Cantidad;


					if (Kardex == 1)
					{
						switch (ControlExistencias)
						{
							case 1:
								{
									if (CantidadTotal > ctrl_erp.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, "0", 1, 1, 1, true))
									{
										PRespuesta = 1;
										Pmensaje = " Saldo Inexistente Producto Ensamble " + ProductoSec;
									}
									break;
								}

							case 2:
								{
									if (CantidadTotal > ctrl_erp.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, "0", 1, 1, 1, true))
									{
										PRespuesta = 2;
										Pmensaje = " Saldo Inexistente Producto Ensamble " + ProductoSec;
									}

									break;
								}
						}
					}

				}
				catch (Exception exception)
				{
					throw new ApplicationException(exception.Message, exception.InnerException);
				}
			}

			return true;
		}

		public decimal ProductoVrUnitario(string PstrBodega, string PstrTercero, string PVinculado, string PstrProducto, string PstrUnidad, string PstrLote, string PstrTalla, string PstrColor, decimal Pintcantidad, DateTime PdatFecha, byte GintCapturaTotal, byte IntValorUnitarioTr, bool GBolIvaIncluido, string PTransaccion)
		{
			try
			{
				TblTransacciones Transaccion = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();
				TblProductos Productos = context.TblProductos.Where(t => t.StrIdProducto.Equals(PstrProducto)).FirstOrDefault();
				Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

				if (GintCapturaTotal == 0)
				{
					switch (IntValorUnitarioTr)
					{
						case 0:
							{
								break;
							}
						case 1:
						case 3:
						case 6:
						case 8:
							{
								switch (Transaccion.IntOrigenPrecioUnitario)
								{
									case 0:
										{
											return ctrl_erp.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado);
										}
									case 1:
										{
											return GetProductoPrecioMenudeo(PstrBodega, PstrTercero, PVinculado, PstrProducto, PdatFecha, PstrUnidad);
										}
									case 2:
										{
											return ctrl_erp.GetProductoPrecioXCantidad(PstrProducto, Pintcantidad);
										}
									case 3:
										{
											TblLotes Lote = context.TblLotes.Where(t => t.StrProducto.Equals(PstrProducto) && t.StrLote.Equals(PstrLote) && t.StrTalla.Equals(PstrTalla) && t.StrColor.Equals(PstrColor)).FirstOrDefault();
											return Lote.IntPrecio;
										}
								}

								break;
							}

						case 2:
						case 4:
							{
								return ctrl_erp.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, false);
							}

						case 5:
							{
								return PrecioPorcentaje(PstrTercero, PVinculado, PstrProducto, PstrLote, PdatFecha, PstrBodega, GBolIvaIncluido, PTransaccion);
							}
					}
				}

				return 0;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public decimal GetProductoPrecioMenudeo(string PstrBodega, string PstrTercero, string PVinculado, string PstrProducto, DateTime PdatFecha, string PUnidad)
		{
			int Lista = 0;
			decimal VPrecio;

			Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
			TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();

			short EnsambleRecalculaPrecio = datos_empresa.IntEnsambleRecalculaPrecio;

			Lista = Convert.ToInt32(ctrl_erp.GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado));

			if (Lista == 0)
			{

				var resultado = (from item in context.TblTiposTercero
								 join tercero in context.TblTerceros on item.IntIdTipoTercero equals tercero.IntTipoTercero
								 where tercero.StrIdTercero.Equals(PstrTercero)
								 select item).FirstOrDefault();

				Lista = (int)resultado.IntPrecio;
			}

			if (Lista == 0)
			{
				TblBodegas Bodega = context.TblBodegas.Where(t => t.IntIdBodega.Equals(PstrBodega)).FirstOrDefault();
				Lista = (Bodega.IntListaPrecio.HasValue) ? Bodega.IntListaPrecio.Value : 1;
			}

			if (Lista == 0)
				Lista = 1;

			TblEnsamble Ensamble = context.TblEnsamble.Where(t => t.StrProductoPPal.Equals(PstrProducto)).FirstOrDefault();

			if (Ensamble != null & EnsambleRecalculaPrecio == 1)
				VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista);
			else
			{
				TblProductosTercero ProductoTercero = context.TblProductosTercero.Where(t => t.StrTercero.Equals(PstrTercero) && t.StrProducto.Equals(PstrProducto)).FirstOrDefault();
				VPrecio = (ProductoTercero.IntPrecio.HasValue) ? ProductoTercero.IntPrecio.Value : 0;
			}

			if (VPrecio == 0)
			{
				var propiedad = typeof(TblProductos).GetProperty($"IntPrecio{Lista}");

				var resultado = (from item in context.TblPresentacion
								 where item.StrProducto == PstrProducto
									   && (string.IsNullOrEmpty(PUnidad) || item.StrUnidad == PUnidad)
								 select new { Precio = (double)propiedad.GetValue(item) }).FirstOrDefault();

				VPrecio = Convert.ToDecimal(resultado.Precio);
			}

			return VPrecio;
		}

		public decimal GetProductoEnsamblePrecio(string PstrProducto, int PbytListaPrecio)
		{
			try
			{
				decimal PrTotal = 0;
				decimal Cantidad;
				decimal Precio;

				var propiedad = typeof(TblProductos).GetProperty($"IntPrecio{PbytListaPrecio}");

				var resultado = (from item in context.TblPresentacion
								 join ensamble in context.TblEnsamble
									 on item.StrProducto equals ensamble.StrProductoSecundario
								 join producto in context.TblProductos
									 on new { item.StrUnidad, StrProductoSecundario = ensamble.StrProductoSecundario }
									 equals new { producto.StrUnidad, StrProductoSecundario = producto.StrIdProducto }
								 where ensamble.StrProductoPPal.Equals(PstrProducto)
								 select new
								 {
									 item.StrProducto,
									 ensamble.IntCantidad,
									 Precio = (decimal)propiedad.GetValue(item)
								 }).ToList();


				Cantidad = resultado.Sum(x => x.IntCantidad);
				Precio = resultado.Sum(x => x.Precio);
				PrTotal = PrTotal + (Cantidad * Precio);

				return PrTotal;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public decimal PrecioPorcentaje(string PstrTercero, string PVinculado, string PstrProducto, string PstrLote, DateTime PdatFecha, string PstrBodega, bool GBolIvaIncluido, string PTransaccion)
		{
			decimal IntPorcentaje;
			decimal IntPrecioPorcentaje = 0;
			Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

			TblEmpresas Empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();
			short IntFormaCosteo = Empresa.IntFormaCosteo;

			TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(PstrProducto)).FirstOrDefault();
			TblImpuesto1 Impuesto1 = context.TblImpuesto1.Where(t => t.IntIdCodigo.Equals(Producto.IntImpuesto1)).FirstOrDefault();

			var resultado_iva = (from iva in context.TblIvas
								 join producto in context.TblProductos on iva.IntIdIva equals producto.IntIva
								 where producto.StrIdProducto == PstrProducto
								 let tercero = context.TblTerceros.FirstOrDefault(t => t.StrIdTercero == PstrTercero)
								 where tercero != null
								 select new
								 {
									 Valor = tercero.IntContratoEstabilidad == 0 ? iva.intValor : iva.intValor2
								 }).FirstOrDefault();

			if (IntFormaCosteo == 0)
			{
				IntPorcentaje = (Producto.IntPorcentaje) + 1;

				if (IntPorcentaje == 1)
					ctrl_erp.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado);
				else
				{
					// DgrDetalle.Columns(GistrVrUnitario).Text = ValN(ProductoUltimoCosto(DgrDetalle.Columns(GistrProducto).Text)) * IntPorcentaje
					if (PstrBodega.Length > 0)
						IntPrecioPorcentaje = ctrl_erp.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, false) * IntPorcentaje;
					/*else
						AMTR IntPrecioPorcentaje = ctrl_erp.GetProductoUltimoCosto(PstrProducto, obj_variables_globales) * IntPorcentaje;*/

					if (GBolIvaIncluido)
					{
						IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (((resultado_iva.Valor.HasValue) ? resultado_iva.Valor.Value : 0) + Impuesto1.intValor));
					}
				}
			}
			else
			{
				IntPorcentaje = 1 - Producto.IntPorcentaje;

				if (IntPorcentaje == 0)
					ctrl_erp.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado);
				else
				{
					//AMTR IntPrecioPorcentaje = Cl_FuncionesBD.GetProductoUltimoCosto(PstrProducto, obj_variables_globales) / IntPorcentaje;
					if (GBolIvaIncluido)
						IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (((resultado_iva.Valor.HasValue) ? resultado_iva.Valor.Value : 0) + Impuesto1.intValor));
				}
			}
			return IntPrecioPorcentaje;
		}

	}
}
