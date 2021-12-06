using DevExpress.XtraReports.UI;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_IInventarios
	{
		public Ctrl_IInventarios(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
		{
			autenticacion = modelo_auth;
			tblempresa = empresa;
		}

		public XtraReport Inf;
		public GruposReporte GrupoReporte;
		public string nombre_informe;
		public ModeloAutenticacion autenticacion;
		public TblEmpresas tblempresa;

		Int32 PintAlto = 0;
		Int32 PintArr = 0;
		long IntExpresado = 1;

		public Relaciones RelEnsamble;
		public Relaciones Relsucursal;
		public Relaciones RelTercero;
		public Relaciones PTransaccion;
		public Relaciones RelVendedor;
		public Relaciones PDocRef;
		public Relaciones RelLinea1;
		public Relaciones RelGrupo;
		public Relaciones RelClase;
		public Relaciones RelTarifaIva;
		public Relaciones RelTipo;
		public Relaciones RelProdParametro1;
		public Relaciones RelProdParametro2;
		public Relaciones RelProdParametro3;
		public Relaciones RelProdParametro4;
		public Relaciones RelProdParametro5;
		public Relaciones RelProdParametro6;
		public Relaciones RelProducto;
		public Relaciones RelProveedor;
		public Relaciones RelProductoPpal;
		public Relaciones PComponente;
		public Relaciones RelLote;
		public Relaciones RelTalla;
		public Relaciones RelColor;
		public Relaciones RelBodega;
		public Relaciones RelDocumento1;
		public Relaciones RelUbicacion;
		public Relaciones RelUbicacionInv;
		public Relaciones RelUltimoCosto;
		public Relaciones RelUbic_Lote;
		public bool BolDocumento;
		public Relaciones RelDocumento;

		public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte condicion_grupo_reporte)
		{
			GrupoReporte = new GruposReporte(condicion_grupo_reporte);
			string sql = "";
			byte UltSecc = 0;
			string PstrCaracteristicas = "";

			Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

			string Fuente = tblempresa.StrFuenteNombre;
			float Tamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			//AMTR Forma.GrupoReporte.GetParametros();

			try
			{
				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

				switch (condicion_grupo_reporte.Informe)
				{
					//Diferencias en Físico
					case "23104134":
						{
							ImprimirDifFisico(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					//Saldos
					case "23104132":
						{
							ImprimirSaldos(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}

					//Kardex
					case "23104131":
						{
							ImprimirKardex(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					/*//Máximos y Mínimos
					case "23104133":
						{
							ImprimirMaxMin(Forma.GrupoReporte, Fuente, Tamano, PDestino);
							break;
						}
					//Productos Sin Movimiento
					case "23104136":
						{
							ImprimirProductosSinMvto(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Rotación de Inventarios
					case "23104135":
						{
							ImprimirRotacionInv(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}				
					//Ultimo Costo
					case "231041391":
						{
							ImprimirUltimoCoto(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Ensamble
					case "23104137":
						{
							ImprimirEnsamble(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Saldos Vs Pedidos
					case "23104138":
						{
							ImprimirSaldosVsPedidos(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Movimiento
					case "23104139":
						{
							ImprimirMvto(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}*/
					default:
						{
							/*AMTR Cl_FuncionesForms.NoCampo();
							PDestino = 0;*/
							break;
						}
				}
				return Inf;
			}
			catch (Exception ex)
			{
				// Se realiza la validación para saber el proceso de donde los estan llamado
				// True=ERP y False=HGINetCrons
				/*AMTR if (Cl_VariablesGlobales.BarraProgresoMostrarTiempo)
					throw ex;
				else
					PDestino = 0;*/
				var error = ex;
				return Inf;
			}
		}

		#region Listas

		public void CargarComboLista(string Pinforme)
		{
			try
			{
				switch (Pinforme)
				{
					//Kardex
					case "23104131":
						{
							GrupoReporte.ALista = new string[13];
							GrupoReporte.ALista[0] = "Transaccion";
							GrupoReporte.ALista[1] = "Documento";
							GrupoReporte.ALista[2] = "Bodega";
							GrupoReporte.ALista[3] = "Linea";
							GrupoReporte.ALista[4] = "Grupo";
							GrupoReporte.ALista[5] = "Producto";
							GrupoReporte.ALista[6] = tblempresa.StrProductoParametro1;
							GrupoReporte.ALista[7] = tblempresa.StrProductoParametro2;
							GrupoReporte.ALista[8] = tblempresa.StrProductoParametro3;
							GrupoReporte.ALista[9] = tblempresa.StrProductoParametro4;
							GrupoReporte.ALista[10] = tblempresa.StrProductoParametro5;
							GrupoReporte.ALista[11] = tblempresa.StrProductoParametro6;
							if (tblempresa.IntCostoLote == 1)
								GrupoReporte.ALista[12] = tblempresa.StrNombreLote;
							break;
						}
					//Diferencias en Físico
					case "23104134":
						{
							GrupoReporte.ALista = new string[8];
							GrupoReporte.ALista[0] = "Bodega";
							GrupoReporte.ALista[1] = "Linea";
							GrupoReporte.ALista[2] = "Grupo";
							GrupoReporte.ALista[3] = "Imprimir";
							GrupoReporte.ALista[4] = "Producto";
							GrupoReporte.ALista[5] = tblempresa.StrNombreLote;
							GrupoReporte.ALista[6] = tblempresa.StrInvDesTalla;
							GrupoReporte.ALista[7] = tblempresa.StrInvDesColor;
							break;
						}
					//Máximos y Mínimos
					case "23104133":
						{
							GrupoReporte.ALista = new string[6];
							GrupoReporte.ALista[0] = "Bodega";
							GrupoReporte.ALista[1] = "Linea";
							GrupoReporte.ALista[2] = "Grupo";
							GrupoReporte.ALista[3] = "Producto";
							GrupoReporte.ALista[4] = "Tipo";
							GrupoReporte.ALista[5] = "Proveedor";
							break;
						}
					//Productos Sin Movimiento
					case "23104136":
						{
							GrupoReporte.ALista = new string[13];
							GrupoReporte.ALista[0] = "Transaccion";
							GrupoReporte.ALista[1] = "Bodega";
							GrupoReporte.ALista[2] = "Linea";
							GrupoReporte.ALista[3] = "Grupo";
							GrupoReporte.ALista[4] = "Producto";
							GrupoReporte.ALista[5] = tblempresa.StrNombreLote;
							GrupoReporte.ALista[6] = "Documento";
							GrupoReporte.ALista[7] = tblempresa.StrProductoParametro1;
							GrupoReporte.ALista[8] = tblempresa.StrProductoParametro2;
							GrupoReporte.ALista[9] = tblempresa.StrProductoParametro3;
							GrupoReporte.ALista[10] = tblempresa.StrProductoParametro4;
							GrupoReporte.ALista[11] = tblempresa.StrProductoParametro5;
							GrupoReporte.ALista[12] = tblempresa.StrProductoParametro6;
							break;
						}
					//Saldos - Rotación de Inventarios
					case "23104132":
					case "23104135":
						{
							GrupoReporte.ALista = new string[23];
							GrupoReporte.ALista[0] = "Bodega";
							GrupoReporte.ALista[1] = "Clase";
							GrupoReporte.ALista[2] = "Estado";
							GrupoReporte.ALista[3] = "Grupo";
							GrupoReporte.ALista[4] = "Linea";
							GrupoReporte.ALista[5] = "LoteFecha";
							GrupoReporte.ALista[6] = "Producto";
							GrupoReporte.ALista[7] = "Proveedor";
							GrupoReporte.ALista[8] = "Tipo";
							GrupoReporte.ALista[9] = "Ubicacion";
							GrupoReporte.ALista[10] = "UbicacionInv";
							GrupoReporte.ALista[11] = "Ubic_Lote";
							GrupoReporte.ALista[12] = "Tarifa Iva";
							GrupoReporte.ALista[13] = tblempresa.StrNombreLote;
							GrupoReporte.ALista[14] = tblempresa.StrInvDesTalla;
							GrupoReporte.ALista[15] = tblempresa.StrInvDesColor;
							GrupoReporte.ALista[16] = tblempresa.StrProductoParametro1;
							GrupoReporte.ALista[17] = tblempresa.StrProductoParametro2;
							GrupoReporte.ALista[18] = tblempresa.StrProductoParametro3;
							GrupoReporte.ALista[19] = tblempresa.StrProductoParametro4;
							GrupoReporte.ALista[20] = tblempresa.StrProductoParametro5;
							GrupoReporte.ALista[21] = tblempresa.StrProductoParametro6;
							GrupoReporte.ALista[22] = "SKU";
							break;
						}
					//Ultimo Costo
					case "231041391":
						{
							GrupoReporte.ALista = new string[10];
							GrupoReporte.ALista[0] = "Bodega";
							GrupoReporte.ALista[1] = "Estado";
							GrupoReporte.ALista[2] = "Grupo";
							GrupoReporte.ALista[3] = "Linea";
							GrupoReporte.ALista[4] = "Producto";
							GrupoReporte.ALista[5] = tblempresa.StrProductoParametro1;
							GrupoReporte.ALista[6] = tblempresa.StrProductoParametro2;
							GrupoReporte.ALista[7] = tblempresa.StrProductoParametro3;
							GrupoReporte.ALista[8] = tblempresa.StrProductoParametro4;
							GrupoReporte.ALista[9] = tblempresa.StrProductoParametro5;
							break;
						}
					//Ensamble
					case "23104137":
						{
							GrupoReporte.ALista = new string[4];
							GrupoReporte.ALista[0] = "Producto";
							GrupoReporte.ALista[1] = "Componente";
							GrupoReporte.ALista[2] = "Bodega";
							GrupoReporte.ALista[3] = "Tipo";
							break;
						}
					//Saldos Vs Pedidos
					case "23104138":
						{
							GrupoReporte.ALista = new string[6];
							GrupoReporte.ALista[0] = "Bodega";
							GrupoReporte.ALista[1] = "Linea";
							GrupoReporte.ALista[2] = "Grupo";
							GrupoReporte.ALista[3] = "Producto";
							GrupoReporte.ALista[4] = "ProductoPpal";
							GrupoReporte.ALista[5] = "Transaccion";
							break;
						}
					//Movimiento
					case "23104139":
						{
							GrupoReporte.ALista = new string[10];
							GrupoReporte.ALista[0] = "Transaccion";
							GrupoReporte.ALista[1] = "Documento";
							GrupoReporte.ALista[2] = "Bodega";
							GrupoReporte.ALista[3] = "Linea";
							GrupoReporte.ALista[4] = "Grupo";
							GrupoReporte.ALista[5] = "Producto";
							GrupoReporte.ALista[6] = tblempresa.StrNombreLote;
							GrupoReporte.ALista[7] = tblempresa.StrInvDesColor;
							GrupoReporte.ALista[8] = tblempresa.StrInvDesTalla;
							GrupoReporte.ALista[9] = "SKU";
							break;
						}
					default:
						{
							//Cl_FuncionesForms.NoCampo();
							break;
						}
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public void LlenarCombo(NivelReporte Pnivel)
		{
			try
			{
				//AMTR Pnivel.Combo.TxtClave.Text = "*";
				//AMTR Pnivel.Combo.CboDatos.Visible = true;
				Pnivel.Combo.Tabla = "";
				Pnivel.Combo.LblNombre.Text = "";
				//AMTR Pnivel.CboOrdenC.Properties.Items.Clear();
				//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Codigo");
				//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Descripcion");

				var switchExpr = nombre_informe;
				switch (switchExpr)
				{
					case "Diferencias en Físico":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;

							if (!string.IsNullOrWhiteSpace(switchExpr2))
							{
								if (switchExpr2.Equals("Linea"))
								{
									Pnivel.Combo.Tabla = "TblLineas";
									Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
								}
								else if (switchExpr2.Equals("Grupo"))
								{
									Pnivel.Combo.Tabla = "TblGrupos";
									Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
								}
								else if (switchExpr2.Equals("Producto"))
								{
									Pnivel.Combo.Tabla = "TblProductos";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrProducto";
									//Pnivel.CboOrdenC.Properties.Items.Add("Orden");
								}
								else if (switchExpr2.Equals("Imprimir"))
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.IntImprimir";
									//Pnivel.Combo.CboDatos.Visible = false;
								}
								else if (switchExpr2.Equals("Bodega"))
								{
									Pnivel.Combo.Tabla = "TblBodegas";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.IntBodega";
								}
								else if (switchExpr2.Equals(tblempresa.StrNombreLote))
								{
									Pnivel.Combo.Tabla = "QryLotes";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrLote";
								}
								else if (switchExpr2.Equals(tblempresa.StrInvDesTalla))
								{
									Pnivel.Combo.Tabla = "TblTallas";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrTalla";
								}
								else if (switchExpr2.Equals(tblempresa.StrInvDesColor))
								{
									Pnivel.Combo.Tabla = "TblColores";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrColor";
								}
								else
								{
									//AMTR Cl_FuncionesForms.NoCampo();
									break;
								}
							}
							break;
						}
					case "Kardex":
						{
							//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Fecha");
							var switchExpr2 = Pnivel.CboNivel.Text;

							if (!string.IsNullOrWhiteSpace(switchExpr2))
							{
								if (switchExpr2.Equals("Transaccion"))
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
								}
								else if (switchExpr2.Equals("Terceros"))
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrTercero";
								}
								else if (switchExpr2.Equals("Bodega"))
								{
									Pnivel.Combo.Tabla = "TblBodegas";
									Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntBodega";
								}
								else if (switchExpr2.Equals("Linea"))
								{
									Pnivel.Combo.Tabla = "TblLineas";
									Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro1))
								{
									Pnivel.Combo.Tabla = "TblProdParametro1";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrIDPParametro1";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro2))
								{
									Pnivel.Combo.Tabla = "TblProdParametro2";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro2.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro3))
								{
									Pnivel.Combo.Tabla = "TblProdParametro3";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro3.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro4))
								{
									Pnivel.Combo.Tabla = "TblProdParametro4";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro4.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro5))
								{
									Pnivel.Combo.Tabla = "TblProdParametro5";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro5.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro6))
								{
									Pnivel.Combo.Tabla = "TblProdParametro6";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro6.StrIDPParametro";
								}
								else if (switchExpr2.Equals("Grupo"))
								{
									Pnivel.Combo.Tabla = "TblGrupos";
									Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
								}
								else if (switchExpr2.Equals("Producto"))
								{
									Pnivel.Combo.Tabla = "TblProductos";
									Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
									//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
								}
								else if (switchExpr2.Equals(tblempresa.StrNombreLote))
								{
									Pnivel.Combo.Tabla = "TblLotes";
									Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote";
								}
								else if (switchExpr2.Equals("Documento"))
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
								}
								else
								{
									//AMTR Cl_FuncionesForms.NoCampo();
									// Cl_FuncionesForms.MensajeCritico("Campo no definido para el informe " & Pnivel.CboNivel.Text)
									Pnivel.CboNivel.Text = "";
									Pnivel.ChkMuestra.Checked = false;
									Pnivel.Combo.TxtClave.Text = "";
									//AMTRbreak;
								}
							}
							break;
						}
					case "Productos Sin Movimiento":
					case "Movimiento":
						{
							//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Fecha");
							var switchExpr2 = Pnivel.CboNivel.Text;

							if (!string.IsNullOrWhiteSpace(switchExpr2))
							{
								if (switchExpr2.Equals("Transaccion"))
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
								}
								else if (switchExpr2.Equals("Terceros"))
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrTercero";
								}
								else if (switchExpr2.Equals("Bodega"))
								{
									Pnivel.Combo.Tabla = "TblBodegas";
									Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntBodega";
								}
								else if (switchExpr2.Equals("Linea"))
								{
									Pnivel.Combo.Tabla = "TblLineas";
									Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
								}
								else if (switchExpr2.Equals("Grupo"))
								{
									Pnivel.Combo.Tabla = "TblGrupos";
									Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
								}
								else if (switchExpr2.Equals("Producto"))
								{
									Pnivel.Combo.Tabla = "TblProductos";
									Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
									//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
								}
								else if (switchExpr2.Equals(tblempresa.StrNombreLote))
								{
									Pnivel.Combo.Tabla = "QryLotes";
									Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote";
								}
								else if (switchExpr2.Equals(tblempresa.StrInvDesColor))
								{
									Pnivel.Combo.Tabla = "TblColores";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrColor";
								}
								else if (switchExpr2.Equals(tblempresa.StrInvDesTalla))
								{
									Pnivel.Combo.Tabla = "TblTallas";
									Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrTalla";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro1))
								{
									Pnivel.Combo.Tabla = "TblProdParametro1";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrIDPParametro1";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro2))
								{
									Pnivel.Combo.Tabla = "TblProdParametro2";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro2.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro3))
								{
									Pnivel.Combo.Tabla = "TblProdParametro3";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro3.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro4))
								{
									Pnivel.Combo.Tabla = "TblProdParametro4";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro4.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro5))
								{
									Pnivel.Combo.Tabla = "TblProdParametro5";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro5.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro6))
								{
									Pnivel.Combo.Tabla = "TblProdParametro6";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro6.StrIDPParametro";
								}
								if (switchExpr2.Equals("SKU"))
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblLotes.StrSKU";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
								}
								if (switchExpr2.Equals("Documento"))
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
								}
								else
								{
									//AMTR Cl_FuncionesForms.NoCampo();
								}
							}
							break;
						}
					case "Máximos y Mínimos":
						{
							switch (Pnivel.CboNivel.Text)
							{
								case "": { break; }
								case "Linea":
									{
										Pnivel.Combo.Tabla = "TblLineas";
										Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
										break;
									}
								case "Grupo":
									{
										Pnivel.Combo.Tabla = "TblGrupos";
										Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
										break;
									}
								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblMaxmininf.StrProducto";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "Bodega":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblMaxmininf.IntBodega";
										break;
									}
								case "Tipo":
									{
										Pnivel.Combo.Tabla = "TblTipos";
										Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo";
										break;
									}
								case "Proveedor":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
										break;
									}
								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo();
										break;
									}
							}
							break;
						}
					case "Saldos":
					case "Rotación de Inventarios":
					case "Ultimo Costo":
						{
							//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Cantidad");
							var switchExpr2 = Pnivel.CboNivel.Text;
							switch (switchExpr2)
							{
								case "Clase":
									{
										Pnivel.Combo.Tabla = "TblClases";
										Pnivel.Combo.LblNombre.Text = "TblClases.StrIdClase";
										break;
									}
								case "CodAlterno":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrCodAlterno";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "Bodega":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega";
										break;
									}
								case "Estado":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblProductos.IntVigente";
										//AMTR Pnivel.Combo.CboDatos.Visible = false;
										break;
									}
								case "Grupo":
									{
										Pnivel.Combo.Tabla = "TblGrupos";
										Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
										break;
									}
								case "Linea":
									{
										Pnivel.Combo.Tabla = "TblLineas";
										Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
										break;
									}
								case "LoteFecha":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblLotes.DatVencimiento";
										//AMTR Pnivel.Combo.TxtClave.Width = 70;
										//AMTR Pnivel.Combo.CboDatos.Visible = false;
										break;
									}
								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "Proveedor":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblProveedores.StrIdTercero";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "ProductoEn":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "Tarifa Iva":
									{
										Pnivel.Combo.Tabla = "TblIvas";
										Pnivel.Combo.LblNombre.Text = "TblIvas.IntIdIva";
										break;
									}
								case "Tipo":
									{
										Pnivel.Combo.Tabla = "TblTipos";
										Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo";
										break;
									}
								case "SKU":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblLotes.StrSKU";
										//AMTR Pnivel.Combo.CboDatos.Visible = false;
										break;
									}
								case "Ubicacion":
								case "Ubic_Lote":
								case "UbicacionInv":
									{
										Pnivel.Combo.Tabla = "tblubicaciones";
										Pnivel.Combo.LblNombre.Text = "tblubicaciones.StrIdUbicacion";
										break;
									}
								case "": { break; }
								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo();
										break;
									}
							}
							if (!string.IsNullOrWhiteSpace(switchExpr2))
							{
								if (switchExpr2.Equals(tblempresa.StrNombreLote))
								{
									Pnivel.Combo.Tabla = "TblLotes";
									Pnivel.Combo.Tabla = "QryLotes";
									// Pnivel.Combo.LblNombre.Text = "QrySaldosInv.StrLote"
									Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro1))
								{
									Pnivel.Combo.Tabla = "TblProdParametro1";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrIDPParametro1";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro2))
								{
									Pnivel.Combo.Tabla = "TblProdParametro2";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro2.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro3))
								{
									Pnivel.Combo.Tabla = "TblProdParametro3";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro3.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro4))
								{
									Pnivel.Combo.Tabla = "TblProdParametro4";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro4.StrIDPParametro";
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro5))
								{
									Pnivel.Combo.Tabla = "TblProdParametro5";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro5.StrIDPParametro";
									break;
								}
								else if (switchExpr2.Equals(tblempresa.StrProductoParametro6))
								{
									Pnivel.Combo.Tabla = "TblProdParametro6";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro6.StrIDPParametro";
									break;
								}
								else if (switchExpr2.Equals(tblempresa.StrInvDesTalla))
								{
									Pnivel.Combo.Tabla = "TblTallas";
									Pnivel.Combo.LblNombre.Text = "TblTallas.StrIdTalla";
									break;
								}
								else if (switchExpr2.Equals(tblempresa.StrInvDesColor))
								{
									Pnivel.Combo.Tabla = "TblColores";
									Pnivel.Combo.LblNombre.Text = "TblColores.StrIdColor";
									break;
								}
							}
							break;
						}

					case "Ensamble":
						{
							//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Cantidad");
							//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Ensamble");
							switch (Pnivel.CboNivel.Text)
							{
								case "Componente":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblComponentes.StrIdProducto";
										break;
									}
								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "Bodega":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega";
										break;
									}

								case "Tipo":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblEnsamble.IntTipo";
										break;
									}
								case "": { break; }
								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo();
										break;
									}
							}
							break;
						}
					case "Saldos Vs Pedidos":
						{
							// Pnivel.CboOrdenC.Properties.Items.Add("Cantidad")
							switch (Pnivel.CboNivel.Text)
							{
								case "Linea":
									{
										Pnivel.Combo.Tabla = "TblLineas";
										Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
										break;
									}
								case "Grupo":
									{
										Pnivel.Combo.Tabla = "TblGrupos";
										Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
										break;
									}
								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "ProductoPpal":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblEnsamble.StrProductoPpal";
										//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}
								case "Bodega":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega";
										break;
									}
								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "";
										break;
									}
								case "": { break; }
								default:
									{
										//AMTRCl_FuncionesForms.NoCampo(); 
										break;
									}
							}
							break;
						}
					default:
						{
							//AMTR Cl_FuncionesForms.NoCampo();
							break;
						}
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public void EvaluarListas(GruposReporte PGrupoNivel, string StrExpresadoEn, CondicionReporte condicion_reporte = null)
		{
			try
			{
				IntExpresado = 1;
				switch (StrExpresadoEn)
				{
					case "Miles": { IntExpresado = 1000; break; }
					case "Millones": { IntExpresado = 1000000; break; }
				}

				EvaluarCampos(ref PGrupoNivel, false, condicion_reporte);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		private void EvaluarCampos(ref GruposReporte PGrupoReporte, bool Ptip, CondicionReporte condicion_reporte = null)
		{
			int j;
			try
			{
				// PGrupoReporte.VaciarCampos()
				var loopTo = PGrupoReporte.VItems;
				for (j = 0; j <= loopTo - 1; j++)
				{
					//AMTR PGrupoReporte.LimpiarCampos[j];
					if (PGrupoReporte.AGrupoRep[j].Campo != "")
					{
						{
							var switchExpr = nombre_informe;
							switch (switchExpr)
							{
								case "Kardex":
								case "Productos Sin Movimiento":
								case "Rotación de Inventarios":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Documento":
												{
													RelTercero.BolRelacion = true;
													PTransaccion.BolRelacion = true;
													if (PGrupoReporte.AGrupoRep[j].Muestra)
														BolDocumento = true;

													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.DatFecha";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones.IntTipoTransaccion";
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.IntTransaccion";
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.IntDocumento";
													PGrupoReporte.ACampos[j].StrCampo3 = "TblDetalleDocumentos.StrSerie";
													PGrupoReporte.ACampos[j].StrCampo4 = "TblDetalleDocumentos.StrSerie1";
													PGrupoReporte.ACampos[j].StrCampo5 = "TblDetalleDocumentos.StrLote";
													// .StrCampo5 = "TblDetalleDocumentos.IntId"
													// .StrCampo5 = "TblDetalleDocumentos.StrSerie"
													PGrupoReporte.ACampos[j].StrCampo6 = "TblDocumentos.DatFechaGra";
													PGrupoReporte.ACampos[j].StrCampo7 = "TblDocumentos.IntDocRef";
													// .StrCampo8 = "TblDocumentos.IntPedido"
													PGrupoReporte.ACampos[j].StrCampo8 = "TblDetalleDocumentos.IntDocRefD";
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
													RelGrupo.BolRelacion = true;
													break;
												}
											case "Linea":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLineas.StrIdLinea";
													PGrupoReporte.ACampos[j].StrCampoD = "TblLineas.StrDescripcion";
													RelLinea1.BolRelacion = true;
													break;
												}
											case "Producto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
													PGrupoReporte.ACampos[j].StrCampoO = " TblProductos.StrOrden";
													RelProducto.BolRelacion = true;
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													Relsucursal.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													RelTercero.BolRelacion = true;
													break;
												}
											case "Tarifa Iva":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblIvas.IntIdIva";
													PGrupoReporte.ACampos[j].StrCampoD = "TblIvas.StrDescripcion ";
													RelTarifaIva.BolRelacion = true;
													break;
												}
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
													PTransaccion.BolRelacion = true;
													break;
												}
											case "Proveedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProveedores.StrIdtercero";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProveedores.StrNombre";
													RelProveedor.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
													RelVendedor.BolRelacion = true;
													break;
												}
											case "Bodega":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblBodegas.IntIdBodega ";
													// .StrCampoC = " TblDetalleDocumentos.IntBodega "
													PGrupoReporte.ACampos[j].StrCampoD = " TblBodegas.StrBodega ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblDetalleDocumentos.IntBodega ";

													RelBodega.BolRelacion = true;
													break;
												}
											case "Serie":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDetalleDocumentos.StrSerie";
													PGrupoReporte.ACampos[j].StrCampoD = "TblDetalleDocumentos.StrSerie";
													break;
												}
											/*AMTR case object _ when Cl_VariablesGlobales.DesLote:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblLotes.StrLote";
													// .StrCampoD = "TblLotes.DatVencimiento"
													// .StrCampoD = "cast(left(TblLotes.DatVencimiento,11) As Date)"
													PGrupoReporte.ACampos[j].StrCampoD = "";
													RelLote.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.DesTalla:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblTallas.StrIdTalla";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTallas.StrDescripcion";
													RelTalla.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.DesColor:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblColores.StrIdColor";
													PGrupoReporte.ACampos[j].StrCampoD = "TblColores.StrDescripcion";
													RelColor.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro1:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro1.StrIdPParametro1";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro1.StrDescripcion";
													RelProdParametro1.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro2:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro2.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro2.StrDescripcion";
													RelProdParametro2.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro3:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro3.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro3.StrDescripcion";
													RelProdParametro3.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro4:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro4.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro4.StrDescripcion";
													RelProdParametro4.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro5:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro5.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro5.StrDescripcion";
													RelProdParametro5.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro6:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro6.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro6.StrDescripcion";
													RelProdParametro6.BolRelacion = true;
													break;
												}
												*/
											case "SKU":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLotes.StrSKU";
													RelLote.BolRelacion = true;
													break;
												}
											case "":
												{
													break;
												}
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo();
													break;
												}
										}

										break;
									}

								case "Movimiento":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Documento":
												{
													RelTercero.BolRelacion = true;
													PTransaccion.BolRelacion = true;
													if (PGrupoReporte.AGrupoRep[j].Muestra)
														BolDocumento = true;

													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.DatFecha";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones.IntTipoTransaccion";

													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.IntTransaccion";
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.IntDocumento";
													PGrupoReporte.ACampos[j].StrCampo3 = "TblDetalleDocumentos.StrSerie";
													PGrupoReporte.ACampos[j].StrCampo4 = "TblDetalleDocumentos.StrSerie1";
													PGrupoReporte.ACampos[j].StrCampo5 = "TblDocumentos.IntDocRef";
													PGrupoReporte.ACampos[j].StrCampo6 = "TblDetalleDocumentos.IntDocRefD";
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
													RelGrupo.BolRelacion = true;
													break;
												}
											case "Linea":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLineas.StrIdLinea";
													PGrupoReporte.ACampos[j].StrCampoD = "TblLineas.StrDescripcion";
													RelLinea1.BolRelacion = true;
													break;
												}
											case "Producto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
													PGrupoReporte.ACampos[j].StrCampoO = " TblProductos.StrOrden";
													RelProducto.BolRelacion = true;
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													Relsucursal.BolRelacion = true;
													break;
												}
											case "SKU":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLotes.StrSKU";
													RelLote.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													RelTercero.BolRelacion = true;
													break;
												}
											case "Tarifa Iva":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblIvas.IntIdIva";
													PGrupoReporte.ACampos[j].StrCampoD = "TblIvas.StrDescripcion ";
													RelTarifaIva.BolRelacion = true;
													break;
												}
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
													PTransaccion.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
													RelVendedor.BolRelacion = true;
													break;
												}
											/*AMTR case object _ when Cl_VariablesGlobales.DesLote:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblLotes.StrLote ";
													// .StrCampoD = "TblLotes.DatVencimiento"
													// .StrCampoD = "cast(left(TblLotes.DatVencimiento,11) As Date)"
													PGrupoReporte.ACampos[j].StrCampoD = "";
													RelLote.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.DesTalla:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblTallas.StrIdTalla";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTallas.StrDescripcion";
													RelTalla.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.DesColor:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblColores.StrIdColor";
													PGrupoReporte.ACampos[j].StrCampoD = "TblColores.StrDescripcion";
													RelColor.BolRelacion = true;
													break;
												}*/
											case "Bodega":
												{
													// .StrCampoC = " TblBodegas.IntIdBodega "
													PGrupoReporte.ACampos[j].StrCampoC = " TblDetalleDocumentos.IntBodega ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblBodegas.StrBodega ";
													RelBodega.BolRelacion = true;
													break;
												}

											case "Serie":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDetalleDocumentos.StrSerie";
													PGrupoReporte.ACampos[j].StrCampoD = "TblDetalleDocumentos.StrSerie";
													break;
												}

											/*AMTR	case object _ when Cl_VariablesGlobales.ProdParametro1:
										{
														PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro1.StrIdPParametro1";
														PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro1.StrDescripcion";
														RelProdParametro1.BolRelacion = true;
														break;
													}

												case object _ when Cl_VariablesGlobales.ProdParametro2:
										{
														PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro2.StrIdPParametro";
														PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro2.StrDescripcion";
														RelProdParametro2.BolRelacion = true;
														break;
													}

												case object _ when Cl_VariablesGlobales.ProdParametro3:
										{
														PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro3.StrIdPParametro";
														PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro3.StrDescripcion";
														RelProdParametro3.BolRelacion = true;
														break;
													}

												case object _ when Cl_VariablesGlobales.ProdParametro4:
										{
														PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro4.StrIdPParametro";
														PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro4.StrDescripcion";
														RelProdParametro4.BolRelacion = true;
														break;
													}

												case object _ when Cl_VariablesGlobales.ProdParametro5:
										{
														PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro5.StrIdPParametro";
														PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro5.StrDescripcion";
														RelProdParametro5.BolRelacion = true;
														break;
													}

												case object _ when Cl_VariablesGlobales.ProdParametro6:
										{
														PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro6.StrIdPParametro";
														PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro6.StrDescripcion";
														RelProdParametro6.BolRelacion = true;
														break;
													}*/
											case "": { break; }
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo();
													break;
												}
										}
										break;
									}
								case "Saldos":
								case "Máximos y Mínimos":
								case "Diferencias en Físico":
								case "Saldos Vs Pedidos":
								case "Ultimo Costo":
									{
										// , "Rotación de Inventarios"
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Bodega":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblBodegas.IntIdBodega ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblBodegas.StrBodega ";
													RelBodega.BolRelacion = true;
													break;
												}
											case "Clase":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblClases.StrIdClase";
													PGrupoReporte.ACampos[j].StrCampoD = "TblClases.StrDescripcion";
													RelClase.BolRelacion = true;
													break;
												}
											case "Estado":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProductos.IntVigente";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProductos.IntVigente";
													RelProducto.BolRelacion = true;
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
													RelGrupo.BolRelacion = true;
													break;
												}
											case "Imprimir":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblFisicoInf.IntImprimir";
													break;
												}
											case "Linea":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblLineas.StrIdLinea ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblLineas.StrDescripcion ";
													RelLinea1.BolRelacion = true;
													break;
												}
											case "LoteFecha":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblLotes.StrLote ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblLotes.DatVencimiento ";
													RelLote.BolRelacion = true;
													break;
												}
											case "Producto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrAuxiliar";
													PGrupoReporte.ACampos[j].StrCampo2 = " TblProductos.StrUnidad";
													PGrupoReporte.ACampos[j].StrCampoO = " TblProductos.StrOrden";

													switch (condicion_reporte.Combo1)
													{
														case "": { break; }
														case "CodAlterno":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrCodAlterno";
																break;
															}
														case "Ean":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrAuxiliar";
																break;
															}
														case "Grupo":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrGrupo";
																break;
															}
														case "Unidad":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrUnidad";
																break;
															}
														case "Lote":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "TblLotes.StrLote";
																RelLote.BolRelacion = true;
																break;
															}
														case "Ubicacion":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "Tblubicaciones.StrDescripcion";
																RelUbicacion.BolRelacion = true;
																break;
															}
														case "Ubic_Lote":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "Tblubicaciones.StrDescripcion";
																RelUbic_Lote.BolRelacion = true;
																break;
															}
														case "UltimoCosto":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "QryUltimoCosto.IntCosto";
																RelUltimoCosto.BolRelacion = true;
																break;
															}
														/*case object _ when Cl_VariablesGlobales.ProdDato1:
                                                {
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrParam1";
																break;
															}

														case object _ when Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"):
                                                {
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrParam2";
																break;
															}

														case object _ when Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto"):
                                                {
																PGrupoReporte.ACampos[j].StrCampo1 = " TblProductos.StrParam3";
																break;
															}*/
														default:
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "";
																//AMTR Cl_FuncionesForms.NoCampo();
																break;
															}
													}
													switch (condicion_reporte.Combo2)
													{
														case "Precio1":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio1";
																break;
															}
														case "Precio2":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio2";
																break;
															}
														case "Precio3":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio3";
																break;
															}
														case "Precio4":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio4";
																break;
															}
														case "Precio5":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio5";
																break;
															}
														case "Precio6":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio6";
																break;
															}
														case "Precio7":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio7";
																break;
															}
														case "Precio8":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblProductos.IntPrecio8";
																break;
															}
														case "PrecioCompra":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecioCompra";
																break;
															}
														case "Costo":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblSaldosInv.IntValorFinal" + Environment.NewLine;
																break;
															}
														case "Ubicacion":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " Tblubicaciones.StrDescripcion";
																RelUbicacion.BolRelacion = true;
																break;
															}
														case "UltimoCosto":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "QryUltimoCosto.IntCosto";
																RelUltimoCosto.BolRelacion = true;
																break;
															}
														case "":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = "";
																break;
															}

														default:
															{
																PGrupoReporte.ACampos[j].StrCampo3 = "";
																//AMTR Cl_FuncionesForms.NoCampo();
																break;
															}
													}
													switch (condicion_reporte.Combo3)
													{
														case "Precio1":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio1";
																break;
															}
														case "Precio2":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio2";
																break;
															}
														case "Precio3":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio3";
																break;
															}
														case "Precio4":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio4";
																break;
															}
														case "Precio5":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio5";
																break;
															}
														case "Precio6":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio6";
																break;
															}
														case "Precio7":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio7";
																break;
															}
														case "Precio8":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecio8";
																break;
															}
														case "PrecioCompra":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblProductos.IntPrecioCompra";
																break;
															}
														case "Costo":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " TblSaldosInv.IntValorFinal" + Environment.NewLine;
																break;
															}
														case "Ubicacion":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = " Tblubicaciones.StrDescripcion";
																RelUbicacion.BolRelacion = true;
																break;
															}
														case "UltimoCosto":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "QryUltimoCosto.IntCosto";
																RelUltimoCosto.BolRelacion = true;
																break;
															}
														case "":
															{
																PGrupoReporte.ACampos[j].StrCampo4 = "";
																break;
															}
														default:
															{
																PGrupoReporte.ACampos[j].StrCampo4 = "";
																//AMTR Cl_FuncionesForms.NoCampo();
																break;
															}
													}
													RelProducto.BolRelacion = true;
													break;
												}
											case "ProductoPpal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProductosPpal.StrIdProducto";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProductosPpal.StrDescripcion ";
													RelEnsamble.BolRelacion = true;
													RelProductoPpal.BolRelacion = true;
													break;
												}
											case "Proveedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProveedores.StrIdtercero";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProveedores.StrNombre";
													RelProveedor.BolRelacion = true;
													break;
												}
											case "Tarifa Iva":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblIvas.IntIdIva";
													PGrupoReporte.ACampos[j].StrCampoD = "TblIvas.StrDescripcion ";
													RelTarifaIva.BolRelacion = true;
													break;
												}
											case "Tipo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTipos.StrIdTipo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTipos.StrDescripcion ";
													RelTipo.BolRelacion = true;
													break;
												}
											/*case object _ when Cl_VariablesGlobales.ProdParametro1:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = " TblProdParametro1.StrIdPParametro1 ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblProdParametro1.StrDescripcion ";
													RelProdParametro1.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro2:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro2.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro2.StrDescripcion";
													RelProdParametro2.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro3:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro3.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro3.StrDescripcion";
													RelProdParametro3.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro4:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro4.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro4.StrDescripcion";
													RelProdParametro4.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro5:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro5.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro5.StrDescripcion";
													RelProdParametro5.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.ProdParametro6:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro6.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro6.StrDescripcion";
													RelProdParametro6.BolRelacion = true;
													break;
												}*/
											case "SKU":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLotes.StrSKU";
													RelLote.BolRelacion = true;
													break;
												}
											case "Ubicacion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Tblubicaciones.StrIdUbicacion ";
													PGrupoReporte.ACampos[j].StrCampoD = "Tblubicaciones.StrDescripcion ";
													RelUbicacion.BolRelacion = true;
													break;
												}
											case "Ubic_Lote":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Tblubicaciones.StrIdUbicacion ";
													PGrupoReporte.ACampos[j].StrCampoD = "Tblubicaciones.StrDescripcion ";
													RelUbic_Lote.BolRelacion = true;
													RelLote.BolRelacion = true;
													break;
												}
											case "UbicacionInv":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Tblubicaciones.StrIdUbicacion ";
													PGrupoReporte.ACampos[j].StrCampoD = "Tblubicaciones.StrDescripcion ";
													RelUbicacionInv.BolRelacion = true;
													break;
												}
											/*case object _ when Cl_VariablesGlobales.DesLote:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblLotes.StrLote";
													PGrupoReporte.ACampos[j].StrCampoD = "TblLotes.DatVencimiento";
													RelLote.BolRelacion = true;
													switch (Forma.CboColumna1.Text)
													{
														case "Ubic_Lote":
															{
																PGrupoReporte.ACampos[j].StrCampo1 = "TblLotes.StrUbicacion";
																break;
															}
													}

													break;
												}

											case object _ when Cl_VariablesGlobales.DesTalla:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblTallas.StrIdTalla";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTallas.StrDescripcion";
													RelTalla.BolRelacion = true;
													break;
												}

											case object _ when Cl_VariablesGlobales.DesColor:
                                    {
													PGrupoReporte.ACampos[j].StrCampoC = "TblColores.StrIdColor";
													PGrupoReporte.ACampos[j].StrCampoD = "TblColores.StrDescripcion";
													RelColor.BolRelacion = true;
													break;
												}*/
											case "": { break; }
											case "Transaccion":
												{
													break;
												}
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo();
													break;
												}
										}
										break;
									}
								case "Ensamble":
									{
										// , "Rotación de Inventarios"
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Componente":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblComponentes.StrIdProducto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblComponentes.StrDescripcion ";
													PComponente.BolRelacion = true;
													break;
												}
											case "Tipo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblEnsamble.IntTipo";
													PGrupoReporte.ACampos[j].StrCampoD = "TblEnsamble.IntTipo";
													break;
												}
											case "Producto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
													PGrupoReporte.ACampos[j].StrCampoO = " TblProductos.StrOrden";
													RelProducto.BolRelacion = true;
													break;
												}
											case "Bodega":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblBodegas.IntIdBodega ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblBodegas.StrBodega ";
													RelBodega.BolRelacion = true;
													break;
												}
											case "": { break; }
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo();
													break;
												}
										}
										switch (condicion_reporte.Combo1)
										{
											case "": { break; }
											case "Ubicacion":
												{
													PGrupoReporte.ACampos[j].StrCampo1 = "Tblubicaciones.StrIdUbicacion";
													RelUbicacion.BolRelacion = true;
													break;
												}
										}
										break;
									}

								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo();
										break;
									}
							}
						}

						// If PGrupoReporte.AGrupoRep[j].Campo = "" Or (PGrupoReporte.AGrupoRep[j].Muestra = False And Forma.Informe.ChkAgrupaSeccion.Checked = False) Then
						// PGrupoReporte.LimpiarCampos[j]
						// End If
						PGrupoReporte.ValidaCamposSel(j);
					}
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Relaciones

		private string EvaluarRelaciones()
		{
			string Strsql = "";
			if (PTransaccion.BolRelacion)
				Strsql += PTransaccion.StrRelacion + Environment.NewLine;
			if (RelTercero.BolRelacion)
				Strsql += RelTercero.StrRelacion + Environment.NewLine;
			if (Relsucursal.BolRelacion)
				Strsql += Relsucursal.StrRelacion + Environment.NewLine;
			if (RelVendedor.BolRelacion)
				Strsql += RelVendedor.StrRelacion + Environment.NewLine;
			if (PDocRef.BolRelacion)
				Strsql += PDocRef.StrRelacion + Environment.NewLine;
			if (RelProducto.BolRelacion)
				Strsql += RelProducto.StrRelacion + Environment.NewLine;
			if (RelEnsamble.BolRelacion)
				Strsql += RelEnsamble.StrRelacion + Environment.NewLine;
			if (RelProductoPpal.BolRelacion)
				Strsql += RelProductoPpal.StrRelacion + Environment.NewLine;
			if (RelLote.BolRelacion)
				Strsql += RelLote.StrRelacion + Environment.NewLine;
			if (RelTalla.BolRelacion)
				Strsql += RelTalla.StrRelacion + Environment.NewLine;
			if (RelColor.BolRelacion)
				Strsql += RelColor.StrRelacion + Environment.NewLine;
			if (RelBodega.BolRelacion)
				Strsql += RelBodega.StrRelacion + Environment.NewLine;
			if (RelLinea1.BolRelacion)
				Strsql += RelLinea1.StrRelacion + Environment.NewLine;
			if (RelGrupo.BolRelacion)
				Strsql += RelGrupo.StrRelacion + Environment.NewLine;
			if (RelClase.BolRelacion)
				Strsql += RelClase.StrRelacion + Environment.NewLine;
			if (RelProveedor.BolRelacion)
				Strsql += RelProveedor.StrRelacion + Environment.NewLine;
			if (RelTarifaIva.BolRelacion)
				Strsql += RelTarifaIva.StrRelacion + Environment.NewLine;
			if (RelTipo.BolRelacion)
				Strsql += RelTipo.StrRelacion + Environment.NewLine;
			if (RelProdParametro1.BolRelacion)
				Strsql += RelProdParametro1.StrRelacion + Environment.NewLine;
			if (RelProdParametro2.BolRelacion)
				Strsql += RelProdParametro2.StrRelacion + Environment.NewLine;
			if (RelProdParametro3.BolRelacion)
				Strsql += RelProdParametro3.StrRelacion + Environment.NewLine;
			if (RelProdParametro4.BolRelacion)
				Strsql += RelProdParametro4.StrRelacion + Environment.NewLine;
			if (RelProdParametro5.BolRelacion)
				Strsql += RelProdParametro5.StrRelacion + Environment.NewLine;
			if (RelProdParametro6.BolRelacion)
				Strsql += RelProdParametro6.StrRelacion + Environment.NewLine;
			if (PComponente.BolRelacion)
				Strsql += PComponente.StrRelacion + Environment.NewLine;
			if (RelUbicacion.BolRelacion)
				Strsql += RelUbicacion.StrRelacion;
			if (RelUbicacionInv.BolRelacion)
				Strsql += RelUbicacionInv.StrRelacion;
			if (RelUltimoCosto.BolRelacion)
				Strsql += RelUltimoCosto.StrRelacion;
			if (RelUbic_Lote.BolRelacion)
				Strsql += RelUbic_Lote.StrRelacion;
			if (RelDocumento.BolRelacion)
				Strsql += RelDocumento.StrRelacion;

			return Strsql;
		}

		private void QuitaRelaciones()
		{
			try
			{
				Relsucursal.BolRelacion = false;
				RelTercero.BolRelacion = false;
				PTransaccion.BolRelacion = false;
				RelVendedor.BolRelacion = false;
				PDocRef.BolRelacion = false;
				RelProducto.BolRelacion = false;
				RelEnsamble.BolRelacion = false;
				RelProductoPpal.BolRelacion = false;
				RelLinea1.BolRelacion = false;
				RelGrupo.BolRelacion = false;
				RelClase.BolRelacion = false;
				RelProveedor.BolRelacion = false;
				RelTarifaIva.BolRelacion = false;
				RelTipo.BolRelacion = false;
				RelProdParametro1.BolRelacion = false;
				RelProdParametro2.BolRelacion = false;
				RelProdParametro3.BolRelacion = false;
				RelProdParametro4.BolRelacion = false;
				RelProdParametro5.BolRelacion = false;
				RelProdParametro6.BolRelacion = false;
				PComponente.BolRelacion = false;
				RelLote.BolRelacion = false;
				RelTalla.BolRelacion = false;
				RelColor.BolRelacion = false;
				RelBodega.BolRelacion = false;
				RelDocumento1.BolRelacion = false;
				BolDocumento = false;
				RelUbicacion.BolRelacion = false;
				RelUbicacionInv.BolRelacion = false;
				RelUbic_Lote.BolRelacion = false;
				RelDocumento.BolRelacion = false;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		private void SetRelaciones()
		{
			try
			{
				RelLinea1.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + Environment.NewLine;
				RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
				RelClase.StrRelacion = "INNER JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" + Environment.NewLine;
				RelProveedor.StrRelacion = "INNER JOIN TblTerceros as TblProveedores ON TblProductos.StrProveedor = TblProveedores.StrIdTercero" + Environment.NewLine;
				RelTarifaIva.StrRelacion = "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" + Environment.NewLine;
				RelTipo.StrRelacion = "INNER JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" + Environment.NewLine;
				RelProdParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" + Environment.NewLine;
				RelProdParametro2.StrRelacion = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" + Environment.NewLine;
				RelProdParametro3.StrRelacion = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" + Environment.NewLine;
				RelProdParametro4.StrRelacion = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" + Environment.NewLine;
				RelProdParametro5.StrRelacion = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" + Environment.NewLine;
				RelProdParametro6.StrRelacion = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" + Environment.NewLine;

				var switchExpr = nombre_informe;
				switch (switchExpr)
				{
					case "Diferencias en Físico":
						{
							RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblFisicoInf.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
							RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblFisicoInf.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelLote.StrRelacion = "INNER JOIN TblLotes ON TblFisicoInf.StrProducto = TblLotes.StrProducto and TblFisicoInf.StrLote = TblLotes.StrLote And TblFisicoInf.StrTalla = TblLotes.StrTalla And TblFisicoInf.StrColor = TblLotes.StrColor" + Environment.NewLine;
							RelTalla.StrRelacion = "INNER JOIN TblTallas ON TblFisicoInf.StrTalla = TblTallas.StrIdTalla" + Environment.NewLine;
							RelColor.StrRelacion = "INNER JOIN TblColores ON TblFisicoInf.StrColor = TblColores.StrIdColor" + Environment.NewLine;
							break;
						}
					case "Kardex":
					case "Productos Sin Movimiento":
					case "Rotación de Inventarios":
						{
							RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
							RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
							PTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
							RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
							// ''RelLote1.StrRelacion = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote" & vbCrLf
							RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelLote.StrRelacion = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" + Environment.NewLine;
							RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla" + Environment.NewLine;
							RelColor.StrRelacion = "lEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor" + Environment.NewLine;

							switch (switchExpr)
							{
								case "Kardex":
									{
										if (tblempresa.IntCostoLote == 0)
											RelLote.StrRelacion = "" + Environment.NewLine;
										break;
									}
							}

							break;
						}
					case "Movimiento":
						{
							RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
							RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
							PTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
							RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
							RelLote.StrRelacion = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" + Environment.NewLine;
							RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla" + Environment.NewLine;
							RelColor.StrRelacion = "lEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor" + Environment.NewLine;
							break;
						}
					case "Máximos y Mínimos":
						{
							RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblMaxMinInf.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
							RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblMaxMinInf.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelProveedor.StrRelacion = "INNER JOIN TblTerceros as TblProveedores ON TblProductos.StrProveedor = TblProveedores.StrIdTercero" + Environment.NewLine;
							RelDocumento.StrRelacion = "INNER JOIN TblDetalleDocumentos on TblDetalleDocumentos.StrProducto = TblMaxMinInf.StrProducto" + Environment.NewLine;
							break;
						}
					case "Saldos":
						{
							RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
							RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblSaldosInv.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelLote.StrRelacion = "INNER JOIN TblLotes ON TblSaldosInv.StrProducto = TblLotes.StrProducto and TblSaldosInv.StrLote = TblLotes.StrLote And TblSaldosInv.StrTalla = TblLotes.StrTalla And TblSaldosInv.StrColor = TblLotes.StrColor" + Environment.NewLine;
							RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblSaldosInv.StrTalla = TblTallas.StrIdTalla" + Environment.NewLine;
							RelColor.StrRelacion = "lEFT JOIN TblColores ON TblSaldosInv.StrColor = TblColores.StrIdColor" + Environment.NewLine;
							RelUbicacion.StrRelacion = "lEFT JOIN TblMaximoMinimo ON TblProductos.StrIdProducto = TblMaximoMinimo.StrProducto and TblMaximoMinimo.IntBodega=TblSaldosInv.IntBodega" + Environment.NewLine;
							RelUbicacion.StrRelacion += "lEFT JOIN tblUbicaciones ON tblUbicaciones.StrIdUbicacion = TblMaximoMinimo.StrUbicacion" + Environment.NewLine;
							RelUbicacionInv.StrRelacion = " lEFT JOIN TblUbicaciones ON TblSaldosInv.StrUbicacion = TblUbicaciones.StrIdUbicacion" + Environment.NewLine;
							RelUbic_Lote.StrRelacion = "lEFT JOIN tblUbicaciones On tblUbicaciones.StrIdUbicacion = TblLotes.StrUbicacion" + Environment.NewLine;
							break;
						}
					case "Ultimo Costo":
						{
							RelBodega.StrRelacion = "INNER JOIN TblBodegas On d.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelLote.StrRelacion = "INNER JOIN TblLotes On d.StrProducto = TblLotes.StrProducto And d.StrLote = TblLotes.StrLote " + Environment.NewLine;
							break;
						}
					case "Ensamble":
						{
							RelProducto.StrRelacion = "INNER JOIN TblProductos On TblEnsamble.StrProductoPpal = TblProductos.StrIdProducto" + Environment.NewLine;
							PComponente.StrRelacion = "INNER JOIN TblProductos As TblComponentes On TblEnsamble.StrProductoSecundario = TblComponentes.StrIdProducto" + Environment.NewLine;
							// RelBodega.StrRelacion = "INNER JOIN TblBodegas On TblEnsamble.StrBodega = TblBodegas.IntIdBodega" & vbCrLf
							RelBodega.StrRelacion = "INNER JOIN TblBodegas On TblEnsamble.StrBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelUbicacion.StrRelacion = "lEFT JOIN TblMaximoMinimo On TblComponentes.StrIdProducto = TblMaximoMinimo.StrProducto " + Environment.NewLine;
							RelUbicacion.StrRelacion += "lEFT JOIN tblUbicaciones On tblUbicaciones.StrIdUbicacion = TblMaximoMinimo.StrUbicacion" + Environment.NewLine;
							break;
						}
					case "Saldos Vs Pedidos":
						{
							RelProducto.StrRelacion = "INNER JOIN TblProductos On TblInvPed.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
							RelBodega.StrRelacion = "INNER JOIN TblBodegas On TblInvPed.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
							RelEnsamble.StrRelacion = "INNER JOIN TblEnsamble  On TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" + Environment.NewLine;
							RelProductoPpal.StrRelacion = "INNER JOIN TblProductos As TblProductosPpal On TblEnsamble.StrProductoPpal = TblProductosPpal.StrIdProducto" + Environment.NewLine;
							break;
						}
					default:
						{
							//AMTR Cl_FuncionesForms.NoCampo();
							break;
						}
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region ListaCamposPorPermiso

		public static object ListaCampos(string Informe)
		{
			object result = null;
			switch (Informe)
			{
				//Diferencias en Físico
				case "23104134":
					{
						result = new { ListaFiltros = ListaCamposDiferenciasFisico(), ListaCamposDefecto = ListaCamposDefectoDiferenciasFisico() };
						break;
					}
				//Saldos
				case "23104132":
					{
						result = new { ListaFiltros = ListaCamposSaldos(), ListaCamposDefecto = ListaCamposDefectoSaldos() };
						break;
					}
				//Kardex
				case "23104131":
					{
						result = new { ListaFiltros = ListaCamposKardex(), ListaCamposDefecto = ListaCamposDefectoKardex() };
						break;
					}
					/*//Máximos y Mínimos
					case "23104133":
						{
							break;
						}
					//Productos Sin Movimiento
					case "23104136":
						{
							break;
						}
					//Rotación de Inventarios
					case "23104135":
						{
							break;
						}
					
					//Ultimo Costo
					case "231041391":
						{
							break;
						}
					//Ensamble
					case "23104137":
						{
							break;
						}
					//Saldos Vs Pedidos
					case "23104138":
						{
							break;
						}
					//Movimiento
					case "23104139":
						{
							break;
						}*/
			}
			return result;
		}

		#endregion

	}
}
