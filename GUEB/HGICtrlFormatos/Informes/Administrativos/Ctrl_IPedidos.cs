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
	public partial class Ctrl_IPedidos
	{
		public Ctrl_IPedidos(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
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

		Relaciones RelTransaccion;
		Relaciones RelTercero;
		Relaciones RelTerceroAux;
		Relaciones RelReferencia;
		Relaciones RelDependencia;
		Relaciones RelDocParametro1;
		Relaciones RelVendedor;
		Relaciones RelLinea;
		Relaciones RelGrupo;
		Relaciones RelProducto;
		Relaciones RelBodega;
		Relaciones RelCiudad;
		Relaciones RelClase;
		Relaciones RelTipoEvento;
		Relaciones RelTipo;
		Relaciones RelProdParametro1;
		Relaciones RelProdParametro2;
		Relaciones RelProdParametro3;
		Relaciones RelProdParametro4;
		Relaciones RelProdParametro5;
		Relaciones RelProdParametro6;
		Relaciones RelDetalle;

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
				PstrCaracteristicas = "Periodo " + autenticacion.App_Parametros.UsuarioPeriodo + " de " + autenticacion.App_Parametros.UsuarioAnyo;

				switch (condicion_grupo_reporte.Informe)
				{
					//Pendientes
					case "23104141":
						{
							if (condicion_grupo_reporte.Filtro2 | condicion_grupo_reporte.Filtro4)
							{
								// se valida que el producto este activo
								if (condicion_grupo_reporte.GruposReporte.MuestraDetalle("Producto") == false)
								{
									//AMTR Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el Producto");
									//AMTR return;
								}
								ImprimirPendientesConcantidadDetalle(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							}
							else
								ImprimirPendientes(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}

					default:
						{
							//AMTR Cl_FuncionesForms.NoCampo();
							break;
						}
				}
				return Inf;
			}
			catch (Exception ex)
			{
				//AMTR Cl_Funciones.DesplegarError(ex);
				var error = ex;
				return Inf;
			}
		}

		#region Listas

		public void CargarComboLista(string Pinforme)
		{
			switch (Pinforme)
			{
				case "23104141":
					{
						GrupoReporte.ALista = new string[27];
						GrupoReporte.ALista[0] = "Bodega";
						GrupoReporte.ALista[1] = "Ciudad";
						GrupoReporte.ALista[2] = "Clase";
						GrupoReporte.ALista[3] = "Dependencia";
						GrupoReporte.ALista[4] = "Grupo";
						GrupoReporte.ALista[5] = "Linea";
						GrupoReporte.ALista[6] = "Lote";
						GrupoReporte.ALista[7] = "Talla";
						GrupoReporte.ALista[8] = "Color";
						GrupoReporte.ALista[9] = "Pedido";
						GrupoReporte.ALista[10] = "Producto";
						GrupoReporte.ALista[11] = "Referencia";
						GrupoReporte.ALista[12] = "Serie";
						GrupoReporte.ALista[13] = "Transaccion";
						GrupoReporte.ALista[14] = "Tercero";
						GrupoReporte.ALista[15] = "TerceroAux";
						GrupoReporte.ALista[16] = "Vendedor";
						GrupoReporte.ALista[17] = "Gestion";
						GrupoReporte.ALista[18] = "TipoEvento";
						GrupoReporte.ALista[19] = "Tipo";
						// GrupoReporte.ALista[13] ="Documento"
						GrupoReporte.ALista[20] = tblempresa.StrDocParametro1;
						GrupoReporte.ALista[21] = tblempresa.StrProductoParametro1;
						GrupoReporte.ALista[22] = tblempresa.StrProductoParametro2;
						GrupoReporte.ALista[23] = tblempresa.StrProductoParametro3;
						GrupoReporte.ALista[24] = tblempresa.StrProductoParametro4;
						GrupoReporte.ALista[25] = tblempresa.StrProductoParametro5;
						GrupoReporte.ALista[26] = tblempresa.StrProductoParametro6;
						break;
					}
				default:
					{
						GrupoReporte.ALista = new string[0];
						//AMTR Cl_FuncionesForms.NoCampo();
						break;
					}
			}
		}

		public void LlenarCombo(NivelReporte Pnivel)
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
				case "Pendientes":
					{
						var switchExpr2 = Pnivel.CboNivel.Text;

						if (!string.IsNullOrWhiteSpace(switchExpr2))
						{
							if (switchExpr2.Equals("Bodega"))
							{
								Pnivel.Combo.Tabla = "TblBodegas";
								Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega";
							}
							else if (switchExpr2.Equals("Ciudad"))
							{
								Pnivel.Combo.Tabla = "TblCiudades";
								Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad";
							}
							else if (switchExpr2.Equals("Clase"))
							{
								Pnivel.Combo.Tabla = "TblClases";
								Pnivel.Combo.LblNombre.Text = "TblClases.StridClase";
							}
							else if (switchExpr2.Equals("Transaccion"))
							{
								Pnivel.Combo.Tabla = "TblTransacciones";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.IntTransaccion";
							}
							else if (switchExpr2.Equals("Pedido"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.IntDocumento";
								//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Fecha");
								//AMTR Pnivel.Combo.CboDatos.Visible = false;
							}
							else if (switchExpr2.Equals("Producto"))
							{
								Pnivel.Combo.Tabla = "TblProductos";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrProducto";
								//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
							}
							else if (switchExpr2.Equals("Tercero"))
							{
								Pnivel.Combo.Tabla = "TblTerceros";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrTercero";
							}
							else if (switchExpr2.Equals("TerceroAux"))
							{
								Pnivel.Combo.Tabla = "TblTerceros";
								Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero";
							}
							else if (switchExpr2.Equals("Tipo"))
							{
								Pnivel.Combo.Tabla = "TblTipos";
								Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo";
							}
							else if (switchExpr2.Equals("Vendedor"))
							{
								Pnivel.Combo.Tabla = "TblVendedores";
								Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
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
							else if (switchExpr2.Equals(tblempresa.StrDocParametro1))
							{
								Pnivel.Combo.Tabla = "TblDocParametro1";
								Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo";
							}
							else if (switchExpr2.Equals(tblempresa.StrTerceroParametro1))
							{
								Pnivel.Combo.Tabla = "TblTerParametro1";
								Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro";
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
							else if (switchExpr2.Equals("Serie"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrSerie";
								//AMTR Pnivel.Combo.CboDatos.Visible = false;
							}
							else if (switchExpr2.Equals("Color"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrColor";
								//AMTR Pnivel.Combo.CboDatos.Visible = false;
							}
							else if (switchExpr2.Equals("Talla"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrTalla";
								//AMTR Pnivel.Combo.CboDatos.Visible = false;
							}
							else if (switchExpr2.Equals("Lote"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrLote";
								//AMTR Pnivel.Combo.CboDatos.Visible = false;
							}
							else if (switchExpr2.Equals("Despacho"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblDespachado.IntDocumento";
								//Pnivel.Combo.CboDatos.Visible = false;
							}
							else if (switchExpr2.Equals("Dependencia"))
							{
								Pnivel.Combo.Tabla = "TblDependencias";
								// Pnivel1.Combo.LblNombre.Text = "TblSaldoPedidos.IntVinculado"
								Pnivel.Combo.LblNombre.Text = "TblVinculados.IntIdVinculado";
							}
							else if (switchExpr2.Equals("Referencia"))
							{
								Pnivel.Combo.Tabla = "TblReferencias";
								Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia";
							}
							else if (switchExpr2.Equals("TipoEvento"))
							{
								Pnivel.Combo.Tabla = "TblTiposEvento";
								Pnivel.Combo.LblNombre.Text = "TblTiposEvento.StrIdTipo";
							}
							else if (switchExpr2.Equals("Documento"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";
							}
							else if (switchExpr2.Equals("Gestion"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion";
								//Pnivel.Combo.CboDatos.Visible = false;
							}
							else
							{
								//AMTR Cl_FuncionesForms.NoCampo();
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

		public void EvaluarListas(GruposReporte PGrupoNivel, CondicionReporte condicion_reporte)
		{
			IntExpresado = 1;
			switch (condicion_reporte.ExpresadoEn)
			{
				case "Miles": { IntExpresado = 1000; break; }
				case "Millones": { IntExpresado = 1000000; break; }
			}

			switch (nombre_informe)
			{
				case "Pendientes":
					{
						EvaluarCampos(ref PGrupoNivel, condicion_reporte);
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						break;
					}
			}
		}

		private void EvaluarCampos(ref GruposReporte PGrupoReporte, CondicionReporte condicion_reporte)
		{
			int j;
			try
			{
				var loopTo = PGrupoReporte.VItems;
				for (j = 0; j <= loopTo - 1; j++)
				{
					//AMTR PGrupoReporte.LimpiarCampos[j];
					if (PGrupoReporte.AGrupoRep[j].Campo != "")
					{
						{
							var withBlock = PGrupoReporte.ACampos[j];
							switch (nombre_informe)
							{
								case "Pendientes":
									{
										if (condicion_reporte.Filtro4 == true | condicion_reporte.Filtro2 == true)
											RelDetalle.BolRelacion = true;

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
											case "Ciudad":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblCiudades.StrIdCiudad ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblCiudades.StrDescripcion";
													RelCiudad.BolRelacion = true;
													RelTercero.BolRelacion = true;
													break;
												}
											case "Clase":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblClases.StrIdClase";
													PGrupoReporte.ACampos[j].StrCampoD = " TblClases.StrDescripcion ";
													RelClase.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													RelTercero.BolRelacion = true;
													break;
												}
											case "TerceroAux":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTercerosAux.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTercerosAux.StrNombre" + Environment.NewLine;
													RelTerceroAux.BolRelacion = true;
													break;
												}
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
													RelTransaccion.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
													RelVendedor.BolRelacion = true;
													break;
												}
											case "Linea":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblLineas.StrIdLinea ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblLineas.StrDescripcion ";
													RelLinea.BolRelacion = true;
													RelProducto.BolRelacion = true;
													break;
												}
											case "Color":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSaldoPedidos.StrColor";
													PGrupoReporte.ACampos[j].StrCampoD = "TblSaldoPedidos.StrColor";
													break;
												}
											case "Talla":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSaldoPedidos.StrTalla";
													PGrupoReporte.ACampos[j].StrCampoD = "TblSaldoPedidos.StrTalla";
													break;
												}
											case "Lote":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSaldoPedidos.StrLote";
													PGrupoReporte.ACampos[j].StrCampoD = "TblSaldoPedidos.StrLote";
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
													RelGrupo.BolRelacion = true;
													RelProducto.BolRelacion = true;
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
											case "Referencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblReferencias.StrIdReferencia ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblReferencias.StrDescripcion ";
													RelReferencia.BolRelacion = true;
													break;
												}
											case "TipoEvento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTiposEvento.StrIdTipo ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTiposEvento.StrDescripcion ";
													RelTipoEvento.BolRelacion = true;
													break;
												}
											case "Tipo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTipos.StrIdTipo ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTipos.StrDescripcion ";
													RelTipo.BolRelacion = true;
													break;
												}
											case "Pedido":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSaldoPedidos.IntTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSaldoPedidos.IntDocumento ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblSaldoPedidos.DatFecha ";
													PGrupoReporte.ACampos[j].StrCampo2 = " TblSaldoPedidos.DatVence";
													PGrupoReporte.ACampos[j].StrCampo3 = "TblDocumentos.IntDocRef";
													break;
												}
											case "Serie":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSaldoPedidos.StrSerie ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSaldoPedidos.StrSerie ";
													break;
												}
											case "Dependencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVinculados.IntIdVinculado ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVinculados.StrNombre ";
													RelDependencia.BolRelacion = true;
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion";
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento";
													break;
												}
											case "Gestion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntGestion";
													PGrupoReporte.ACampos[j].StrCampoD = "";
													break;
												}
											/*case Cl_VariablesGlobales.DocParametro1:
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocParametro1.StrIdCodigo";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocParametro1.StrDescripcion ";
													RelDocParametro1.BolRelacion = true;
													break;
												}

											case Cl_VariablesGlobales.ProdParametro1:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro1.StrIdPParametro1";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro1.StrDescripcion";
													RelProdParametro1.BolRelacion = true;
													break;
												}

											case Cl_VariablesGlobales.ProdParametro2:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro2.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro2.StrDescripcion";
													RelProdParametro2.BolRelacion = true;
													break;
												}

											case Cl_VariablesGlobales.ProdParametro3:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro3.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro3.StrDescripcion";
													RelProdParametro3.BolRelacion = true;
													break;
												}

											case Cl_VariablesGlobales.ProdParametro4:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro4.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro4.StrDescripcion";
													RelProdParametro4.BolRelacion = true;
													break;
												}

											case Cl_VariablesGlobales.ProdParametro5:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro5.StrIdPParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro5.StrDescripcion";
													RelProdParametro5.BolRelacion = true;
													break;
												}

											case Cl_VariablesGlobales.ProdParametro6:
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

								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo();
										break;
									}
							}
						}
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
			if (RelTransaccion.BolRelacion)
				Strsql = Strsql + RelTransaccion.StrRelacion;
			if (RelVendedor.BolRelacion)
				Strsql = Strsql + RelVendedor.StrRelacion;
			if (RelReferencia.BolRelacion)
				Strsql = Strsql + RelReferencia.StrRelacion;
			if (RelTercero.BolRelacion)
				Strsql = Strsql + RelTercero.StrRelacion;
			if (RelTerceroAux.BolRelacion)
				Strsql += RelTerceroAux.StrRelacion + Environment.NewLine;
			if (RelDependencia.BolRelacion)
				Strsql = Strsql + RelDependencia.StrRelacion;
			if (RelDocParametro1.BolRelacion)
				Strsql += RelDocParametro1.StrRelacion;
			if (RelProducto.BolRelacion)
				Strsql = Strsql + RelProducto.StrRelacion;
			if (RelLinea.BolRelacion)
				Strsql = Strsql + RelLinea.StrRelacion;
			if (RelGrupo.BolRelacion)
				Strsql = Strsql + RelGrupo.StrRelacion;
			if (RelBodega.BolRelacion)
				Strsql = Strsql + RelBodega.StrRelacion;
			if (RelCiudad.BolRelacion)
				Strsql = Strsql + RelCiudad.StrRelacion;
			if (RelClase.BolRelacion)
				Strsql += RelClase.StrRelacion;
			if (RelTipoEvento.BolRelacion)
				Strsql = Strsql + RelTipoEvento.StrRelacion;
			if (RelTipo.BolRelacion)
				Strsql += RelTipo.StrRelacion;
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
			if (RelDetalle.BolRelacion)
				Strsql += RelDetalle.StrRelacion + Environment.NewLine;
			return Strsql;
		}

		private void QuitaRelaciones()
		{
			RelTransaccion.BolRelacion = false;
			RelTercero.BolRelacion = false;
			//RelTerceroAux = null;
			RelTerceroAux.BolRelacion = false;
			RelDependencia.BolRelacion = false;
			RelDocParametro1.BolRelacion = false;
			RelVendedor.BolRelacion = false;
			RelReferencia.BolRelacion = false;
			RelProducto.BolRelacion = false;
			RelGrupo.BolRelacion = false;
			RelLinea.BolRelacion = false;
			RelBodega.BolRelacion = false;
			RelCiudad.BolRelacion = false;
			RelClase.BolRelacion = false;
			RelTipoEvento.BolRelacion = false;
			RelTipo.BolRelacion = false;
			RelProdParametro1.BolRelacion = false;
			RelProdParametro2.BolRelacion = false;
			RelProdParametro3.BolRelacion = false;
			RelProdParametro4.BolRelacion = false;
			RelProdParametro5.BolRelacion = false;
			RelProdParametro6.BolRelacion = false;
			RelDetalle.BolRelacion = false;
		}

		private void SetRelaciones()
		{
			switch (nombre_informe)
			{
				case "Pendientes":
					{
						RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
						RelReferencia.StrRelacion = "INNER JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + Environment.NewLine;
						RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblSaldoPedidos.IntEmpresa = TblTransacciones.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
						RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						// RelDependencia.StrRelacion = "INNER JOIN TblTerceros ON TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
						RelDependencia.StrRelacion = " Left JOIN TblVinculados ON TblSaldoPedidos.StrVinculado = TblVinculados.IntIdVinculado and TblSaldoPedidos.StrTercero = TblVinculados.StrTercero" + Environment.NewLine;
						RelDocParametro1.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo" + Environment.NewLine;
						RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
						RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
						RelLinea.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + Environment.NewLine;
						RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblSaldoPedidos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
						RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + Environment.NewLine;
						RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" + Environment.NewLine;
						RelTipoEvento.StrRelacion = "LEFT JOIN TblTiposEvento ON TblDocumentos.StrTipoEvento = tbltiposevento.StrIdTipo" + Environment.NewLine;
						RelTipo.StrRelacion = "lEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" + Environment.NewLine;
						RelProdParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" + Environment.NewLine;
						RelProdParametro2.StrRelacion = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" + Environment.NewLine;
						RelProdParametro3.StrRelacion = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" + Environment.NewLine;
						RelProdParametro4.StrRelacion = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" + Environment.NewLine;
						RelProdParametro5.StrRelacion = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" + Environment.NewLine;
						RelProdParametro6.StrRelacion = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" + Environment.NewLine;
						RelDetalle.StrRelacion = "INNER JOIN TblDetalleDocumentos On  TblDetalleDocumentos.IntEmpresa = TblSaldoPedidos .intEmpresa " + Environment.NewLine;
						RelDetalle.StrRelacion += "AND  TblDetalleDocumentos.IntTransaccion = TblSaldoPedidos .IntTransaccion AND TblDetalleDocumentos.IntDocumento = TblSaldoPedidos .IntDocumento " + Environment.NewLine;
						RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrProducto = TblSaldoPedidos .StrProducto" + Environment.NewLine;
						RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + Environment.NewLine;
						if (tblempresa.IntPedidosXLote == 1)
							RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrLote = TblSaldoPedidos .StrLote" + Environment.NewLine;
						if (tblempresa.IntPedidosXTalla == 1)
							RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrTalla = TblSaldoPedidos.StrTalla" + Environment.NewLine;
						if (tblempresa.IntPedidosXColor == 1)
							RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrColor = TblSaldoPedidos.StrColor " + Environment.NewLine;
						if (tblempresa.IntPedidosXSerie == 1)
							RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrSerie = TblSaldoPedidos.StrSerie" + Environment.NewLine;
						break;
					}
				default: { break; }
			}
		}

		#endregion

		#region ListaCamposPorPermiso

		public static object ListaCampos(string Informe)
		{
			object result = null;
			switch (Informe)
			{
				//Pendientes
				case "23104141":
					result = new { ListaFiltros = ListaCamposPendientes(), ListaCamposDefecto = ListaCamposDefectoPendientes() };
					break;
					//Pagos Banco
			}
			return result;
		}

		#endregion
	}
}
