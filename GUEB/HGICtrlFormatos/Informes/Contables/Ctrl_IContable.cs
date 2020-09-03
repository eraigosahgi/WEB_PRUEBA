using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_IContable
	{
		public Ctrl_IContable(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
		{
			autenticacion = modelo_auth;
			tblempresa = empresa;
		}


		public DevExpress.XtraReports.UI.XtraReport Inf;
		public GruposReporte GrupoReporte;
		public string nombre_informe;
		public ModeloAutenticacion autenticacion;
		public TblEmpresas tblempresa;

		Int32 PintAlto = 0;
		Int32 PintArr = 0;
		long IntExpresado = 1;

		private Relaciones PComprobante;
		private Relaciones RelPlanContable;
		private Relaciones RelCNivel1;
		private Relaciones RelCNivel2;
		private Relaciones RelCNivel3;
		private Relaciones RelCNivel4;
		private Relaciones RelCNivel5;
		private Relaciones RelCNivel6;
		private Relaciones PTercero1;
		private Relaciones PTercero2;
		private Relaciones PSucursal;
		private Relaciones PCCosto;
		private Relaciones PSubCCosto;
		private Relaciones PActivo;
		private Relaciones PDocumento;
		private Relaciones RelReferencia;

		public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte condicion_grupo_reporte)
		{
			GrupoReporte = new GruposReporte(condicion_grupo_reporte);
			string sql = "";
			byte UltSecc = 0;
			string PstrCaracteristicas = "";
			string Fuente = tblempresa.StrFuenteNombre;
			float Tamano = Convert.ToInt16(tblempresa.StrFuenteTamano);

			try
			{
				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;
				var switchExpr = condicion_grupo_reporte.Informe;

				switch (switchExpr)
				{
					case "24204121":
					case "24204125":
						{
							ImprimirBalanceDePrueba(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					case "24204122":
						{
							ImprimirAuxiliar(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					case "24204123":
					case "24204126":
						{
							//AMTR ImprimirComprobanteDiario(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					case "24204127":
						{
							//AMTR ImprimirComprobanteDiario(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					case "24204124":
						{
							//AMTR ImprimirBalanceDePrueba(Forma.GrupoReporte, Fuente, Tamano, 2);
							break;
						}

					default: { break; }
				}

				return Inf;
			}
			catch (Exception ex)
			{
				var error = ex;
				//AMTR Cl_Funciones.DesplegarError(ex);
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
					case "24204121":
					case "24204124":
					case "24204125":
						{
							GrupoReporte.ALista = new string[14];
							GrupoReporte.ALista[0] = "Cuenta";
							GrupoReporte.ALista[1] = "Nivel1";
							GrupoReporte.ALista[2] = "Nivel2";
							GrupoReporte.ALista[3] = "Nivel3";
							GrupoReporte.ALista[4] = "Nivel4";
							GrupoReporte.ALista[5] = "Nivel5";
							GrupoReporte.ALista[6] = "Nivel6";
							GrupoReporte.ALista[7] = "Tercero";
							GrupoReporte.ALista[8] = "Tercero2";
							GrupoReporte.ALista[9] = "Sucursal";
							GrupoReporte.ALista[10] = "CCosto";
							GrupoReporte.ALista[11] = "SubCCosto";
							GrupoReporte.ALista[12] = "Activo";
							GrupoReporte.ALista[13] = "Referencia";
							//GrupoReporte.ALista[13] = "Detalle";
							break;
						}
					case "24204122":
						{
							GrupoReporte.ALista = new string[17];
							GrupoReporte.ALista[0] = "Cuenta";
							GrupoReporte.ALista[1] = "Nivel1";
							GrupoReporte.ALista[2] = "Nivel2";
							GrupoReporte.ALista[3] = "Nivel3";
							GrupoReporte.ALista[4] = "Nivel4";
							GrupoReporte.ALista[5] = "Nivel5";
							GrupoReporte.ALista[6] = "Nivel6";
							GrupoReporte.ALista[7] = "Tercero";
							GrupoReporte.ALista[8] = "Tercero2";
							GrupoReporte.ALista[9] = "Sucursal";
							GrupoReporte.ALista[10] = "CCosto";
							GrupoReporte.ALista[11] = "SubCCosto";
							GrupoReporte.ALista[12] = "Activo";
							GrupoReporte.ALista[13] = "Documento";
							GrupoReporte.ALista[14] = "Referencia";
							GrupoReporte.ALista[15] = "Detalle";
							GrupoReporte.ALista[16] = "Comprobante";
							break;
						}
					case "24204123":
					case "24204126":
					case "24204127":
						{
							GrupoReporte.ALista = new string[8];
							GrupoReporte.ALista[0] = "Comprobante";
							GrupoReporte.ALista[1] = "Nivel1";
							GrupoReporte.ALista[2] = "Nivel2";
							GrupoReporte.ALista[3] = "Nivel3";
							GrupoReporte.ALista[4] = "Nivel4";
							GrupoReporte.ALista[5] = "Nivel5";
							GrupoReporte.ALista[6] = "Nivel6";
							GrupoReporte.ALista[7] = "Cuenta";
							break;
						}
					default:
						//Cl_FuncionesForms.NoInforme()
						break;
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
					case "Balance de Prueba":
					case "Inventario y Balance":
					case "Libro Mayor":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;

							switch (switchExpr2)
							{
								case "Nivel1":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_1.strIdCuenta  ";
										break;
									}
								case "Nivel2":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_2.strIdCuenta  ";
										break;
									}
								case "Nivel3":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_4.strIdCuenta  ";
										break;
									}
								case "Nivel4":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_6.strIdCuenta  ";
										break;
									}
								case "Nivel5":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_8.strIdCuenta  ";
										break;
									}
								case "Nivel6":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_10.strIdCuenta  ";
										break;
									}
								case "Cuenta":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta  ";
										break;
									}
								case "Tercero":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero ";
										break;
									}
								case "Tercero2":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero";
										break;
									}
								case "Sucursal":
									{
										Pnivel.Combo.Tabla = "TblSucursales";
										Pnivel.Combo.LblNombre.Text = "TblSucursales.strIdSucursal";
										break;
									}
								case "CCosto":
									{
										Pnivel.Combo.Tabla = "TblCCosto";
										Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto";
										break;
									}
								case "SubCCosto":
									{
										Pnivel.Combo.Tabla = "TblSubCCosto";
										Pnivel.Combo.LblNombre.Text = "TblSubCCosto.strIdSubCCosto";
										break;
									}
								case "Activo":
									{
										Pnivel.Combo.Tabla = "TblConActivos";
										Pnivel.Combo.LblNombre.Text = "TblConActivos.strIdActivo";
										break;
									}
								case "Referencia":
									{
										Pnivel.Combo.Tabla = string.Empty;
										Pnivel.Combo.LblNombre.Text = "TblConSaldos.strReferencia";
										break;
									}
								case "Detalle":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "";
										break;
									}

								default:
									//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
									break;
							}


							break;
						}
					case "Auxiliar":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;

							switch (switchExpr2)
							{
								case "Nivel1":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_1.strIdCuenta  ";
										break;
									}
								case "Nivel2":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_2.strIdCuenta  ";
										break;
									}
								case "Nivel3":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_4.strIdCuenta  ";
										break;
									}
								case "Nivel4":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_6.strIdCuenta  ";
										break;
									}
								case "Nivel5":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_8.strIdCuenta  ";
										break;
									}
								case "Nivel6":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_10.strIdCuenta  ";
										break;
									}
								case "Cuenta":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta ";
										break;
									}
								case "Tercero":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero";
										break;
									}
								case "Tercero2":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero";
										break;
									}
								case "Sucursal":
									{
										Pnivel.Combo.Tabla = "TblSucursales";
										Pnivel.Combo.LblNombre.Text = "TblSucursales.strIdSucursal";
										break;
									}
								case "CCosto":
									{
										Pnivel.Combo.Tabla = "TblCCosto";
										Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto";
										break;
									}
								case "SubCCosto":
									{
										Pnivel.Combo.Tabla = "TblSubCCosto";
										Pnivel.Combo.LblNombre.Text = "TblSubCCosto.strIdSubCCosto";
										break;
									}
								case "Activo":
									{
										Pnivel.Combo.Tabla = "TblConActivos";
										Pnivel.Combo.LblNombre.Text = "TblConActivos.strIdActivo";
										break;
									}
								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "QryConDetalleDocumentos.IntDocumento";
										break;
									}
								case "Referencia":
									{
										Pnivel.Combo.Tabla = string.Empty;
										Pnivel.Combo.LblNombre.Text = "TblConSaldos.strReferencia";
										break;
									}
								case "Detalle":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "";
										break;
									}
								case "Comprobante":
									{
										Pnivel.Combo.Tabla = "TblComprobantes";
										Pnivel.Combo.LblNombre.Text = "TblComprobantes.strIdComprobante";
										break;
									}

								default:
									//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
									break;
							}
							break;
						}
					case "Comprobante Diario":
					case "Caja Diario":
					case "Cuenta y Razon":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;

							switch (switchExpr2)
							{
								case "Nivel1":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_1.strIdCuenta  ";
										break;
									}
								case "Nivel2":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_2.strIdCuenta  ";
										break;
									}
								case "Nivel3":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_4.strIdCuenta  ";
										break;
									}
								case "Nivel4":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_6.strIdCuenta  ";
										break;
									}
								case "Nivel5":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_8.strIdCuenta  ";
										break;
									}
								case "Nivel6":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable_10.strIdCuenta  ";
										break;
									}
								case "Cuenta":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta ";
										break;
									}
								case "Comprobante":
									{
										Pnivel.Combo.Tabla = "TblComprobantes";
										Pnivel.Combo.LblNombre.Text = "TblComprobantes.strIdComprobante";
										break;
									}

								default:
									//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
									break;
							}


							break;
						}

				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public void EvaluarListas(GruposReporte PGrupoNivel, string StrExpresadoEn)
		{
			try
			{
				IntExpresado = 1;
				//AMTR Forma.ExpresadoEn.Text;
				switch (StrExpresadoEn)
				{
					case "Miles": { IntExpresado = 1000; break; }
					case "Millones": { IntExpresado = 1000000; break; }
				}

				EvaluarCampos(ref PGrupoNivel, false);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		private void EvaluarCampos(ref GruposReporte PGrupoReporte, bool Ptip)
		{
			int j;
			try
			{
				var loopTo = PGrupoReporte.VItems;
				for (j = 0; j <= loopTo - 1; j++)
				{
					//AMTR PGrupoReporte.LimpiarCampos(j);
					if (PGrupoReporte.AGrupoRep[j].Campo != "")
					{
						{
							var switchExpr = nombre_informe;
							switch (switchExpr)
							{
								case "Balance de Prueba":
								case "Inventario y Balance":
								case "Libro Mayor":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Nivel1":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConsaldos.StrCuenta,1) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_1.StrDescripcion ";
													RelCNivel1.BolRelacion = true;
													break;
												}
											case "Nivel2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConsaldos.StrCuenta,2) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_2.StrDescripcion ";
													RelCNivel2.BolRelacion = true;
													break;
												}
											case "Nivel3":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConsaldos.StrCuenta,4) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_4.StrDescripcion ";
													RelCNivel3.BolRelacion = true;
													break;
												}
											case "Nivel4":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConsaldos.StrCuenta,6) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_6.StrDescripcion ";
													RelCNivel4.BolRelacion = true;
													break;
												}
											case "Nivel5":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Left(TblConsaldos.StrCuenta,8) ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable_8.StrDescripcion ";
													RelCNivel5.BolRelacion = true;
													break;
												}
											case "Nivel6":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Left(TblConsaldos.StrCuenta,10) ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable_10.StrDescripcion ";
													RelCNivel6.BolRelacion = true;
													break;
												}
											case "Cuenta":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblPlanContable.strIdCuenta  ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable.StrDescripcion ";
													RelPlanContable.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													PTercero1.BolRelacion = true;
													break;
												}
											case "Tercero2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros2.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros2.StrNombre ";
													PTercero2.BolRelacion = true;
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													PSucursal.BolRelacion = true;
													break;
												}
											case "CCosto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblCCosto.StrIdCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblCCosto.StrDescripcion ";
													PCCosto.BolRelacion = true;
													break;
												}
											case "SubCCosto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
													PSubCCosto.BolRelacion = true;
													break;
												}
											case "Activo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblConActivos.StrIdActivo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblConActivos.StrDescripcion ";
													PActivo.BolRelacion = true;
													break;
												}
											case "Referencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblConSaldos.StrReferencia ";
													break;
												}
											case "Detalle":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblPlanContable.strIdCuenta ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable.StrDescripcion ";

													PGrupoReporte.ACampos[j].StrCampo1 = "TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampo2 = "TblTerceros.StrNombre ";

													PGrupoReporte.ACampos[j].StrCampo3 = "TblCCosto.StrIdCCosto ";
													PGrupoReporte.ACampos[j].StrCampo4 = "TblCCosto.StrDescripcion ";

													PTercero1.BolRelacion = true;

													RelPlanContable.BolRelacion = true;
													PCCosto.BolRelacion = true;
													break;
												}
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo);
													break;
												}
										}

										break;
									}
								case "Auxiliar":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Nivel1":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,1) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_1.StrDescripcion ";
													RelCNivel1.BolRelacion = true;
													break;
												}
											case "Nivel2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,2) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_2.StrDescripcion ";
													RelCNivel2.BolRelacion = true;
													break;
												}
											case "Nivel3":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,4) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_4.StrDescripcion ";
													RelCNivel3.BolRelacion = true;
													break;
												}
											case "Nivel4":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,6) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_6.StrDescripcion ";
													RelCNivel4.BolRelacion = true;
													break;
												}
											case "Nivel5":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Left(QryConDetalleDocumentos.StrCuenta,8) ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable_8.StrDescripcion ";
													RelCNivel5.BolRelacion = true;
													break;
												}
											case "Nivel6":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Left(QryConDetalleDocumentos.StrCuenta,10) ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable_10.StrDescripcion ";
													RelCNivel6.BolRelacion = true;
													break;
												}
											case "Cuenta":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblPlanContable.strIdCuenta  ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable.StrDescripcion ";
													RelPlanContable.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													PTercero1.BolRelacion = true;
													break;
												}
											case "Tercero2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros2.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros2.StrNombre ";
													PTercero2.BolRelacion = true;
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													PSucursal.BolRelacion = true;
													break;
												}
											case "CCosto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblCCosto.StrIdCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblCCosto.StrDescripcion ";
													PCCosto.BolRelacion = true;
													break;
												}
											case "SubCCosto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
													PSubCCosto.BolRelacion = true;
													break;
												}
											case "Activo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblConActivos.StrIdActivo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblConActivos.StrDescripcion ";
													PActivo.BolRelacion = true;
													break;
												}
											case "Comprobante":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblComprobantes.StrIdComprobante ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblComprobantes.StrDescripcion ";
													PComprobante.BolRelacion = true;
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "QryConDetalleDocumentos.StrComprobante ";
													PGrupoReporte.ACampos[j].StrCampoD = "QryConDetalleDocumentos.IntDocumento ";
													PGrupoReporte.ACampos[j].StrCampo1 = "QryConDetalleDocumentos.DatFecha ";
													PGrupoReporte.ACampos[j].StrCampo2 = "QryConDetalleDocumentos.StrReferencia ";
													PGrupoReporte.ACampos[j].StrCampo3 = "QryConDetalleDocumentos.StrDetalle ";
													PGrupoReporte.ACampos[j].StrCampo4 = " QryConDetalleDocumentos.IntId ";
													break;
												}
											case "Referencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " QryConDetalleDocumentos.StrReferencia ";
													if (j == PGrupoReporte.BuscaUltimoNivel(false))
														PGrupoReporte.ACampos[j].StrCampoD = "Min(QryConDetalleDocumentos.DatFecha) ";

													// PGrupoReporte.ACampos[j].StrCampoD = " TblConDetalleDocumentos.StrReferencia "
													// PGrupoReporte.ACampos[j].StrCampo1 = " TblConDocumentos.DatFecha "

													// PGrupoReporte.ACampos[j].StrCampo2 = " TblConDetalleDocumentos.StrReferencia "
													// PGrupoReporte.ACampos[j].StrCampo3 = " TblConDetalleDocumentos.StrDetalle "
													RelReferencia.BolRelacion = true;
													break;
												}
											case "Detalle":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "QryConDetalleDocumentos.StrComprobante ";
													PGrupoReporte.ACampos[j].StrCampoD = "QryConDetalleDocumentos.IntDocumento ";
													PGrupoReporte.ACampos[j].StrCampo1 = "QryConDetalleDocumentos.DatFecha ";
													PGrupoReporte.ACampos[j].StrCampo2 = "QryConDetalleDocumentos.StrReferencia ";
													PGrupoReporte.ACampos[j].StrCampo3 = "QryConDetalleDocumentos.StrDetalle ";
													PGrupoReporte.ACampos[j].StrCampo4 = "TblPlanContable.strIdCuenta ";
													PGrupoReporte.ACampos[j].StrCampo5 = "TblPlanContable.StrDescripcion ";

													PGrupoReporte.ACampos[j].StrCampo6 = "TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampo7 = "TblTerceros.StrNombre ";

													PGrupoReporte.ACampos[j].StrCampo8 = "TblCCosto.StrIdCCosto ";
													PGrupoReporte.ACampos[j].StrCampo9 = "TblSubCCosto.StrIdSubCCosto ";
													PGrupoReporte.ACampos[j].StrCampo10 = " QryConDetalleDocumentos.IntId ";
													// PGrupoReporte.ACampos[j].StrCampo9 = " QryConDetalleDocumentos.IntId "
													PDocumento.BolRelacion = true;
													RelPlanContable.BolRelacion = true;
													PTercero1.BolRelacion = true;
													PCCosto.BolRelacion = true;
													PSubCCosto.BolRelacion = true;
													break;
												}
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo);
													break;
												}
										}
										break;
									}
								case "Comprobante Diario":
								case "Caja Diario":
								case "Cuenta y Razon":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Nivel1":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,1) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_1.StrDescripcion ";
													RelCNivel1.BolRelacion = true;
													break;
												}
											case "Nivel2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,2) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_2.StrDescripcion ";
													RelCNivel2.BolRelacion = true;
													break;
												}
											case "Nivel3":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,4) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_4.StrDescripcion ";
													RelCNivel3.BolRelacion = true;
													break;
												}
											case "Nivel4":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,6) ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable_6.StrDescripcion ";
													RelCNivel4.BolRelacion = true;
													break;
												}
											case "Nivel5":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Left(TblConDetalleDocumentos.StrCuenta,8) ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable_8.StrDescripcion ";
													RelCNivel5.BolRelacion = true;
													break;
												}
											case "Nivel6":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Left(TblConDetalleDocumentos.StrCuenta,10) ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable_10.StrDescripcion ";
													RelCNivel6.BolRelacion = true;
													break;
												}
											case "Cuenta":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblPlanContable.strIdCuenta ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblPlanContable.StrDescripcion ";
													RelPlanContable.BolRelacion = true;
													break;
												}
											case "Comprobante":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblComprobantes.StrIdComprobante ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblComprobantes.StrDescripcion ";
													PComprobante.BolRelacion = true;
													break;
												}
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo);
													break;
												}
										}

										break;
									}

								default:
									{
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
				throw new ApplicationException(exception.Message, exception);
			}
		}

		#endregion

		#region Relaciones

		private string EvaluarRelaciones()
		{
			string Strsql = "";
			if (PComprobante.BolRelacion)
			{
				Strsql += PComprobante.StrRelacion;
			}
			if (RelPlanContable.BolRelacion)
			{
				Strsql += RelPlanContable.StrRelacion;
			}
			if (RelCNivel1.BolRelacion)
			{
				Strsql += RelCNivel1.StrRelacion;
			}
			if (RelCNivel2.BolRelacion)
			{
				Strsql += RelCNivel2.StrRelacion;
			}
			if (RelCNivel3.BolRelacion)
			{
				Strsql += RelCNivel3.StrRelacion;
			}
			if (RelCNivel4.BolRelacion)
			{
				Strsql += RelCNivel4.StrRelacion;
			}
			if (RelCNivel5.BolRelacion)
			{
				Strsql += RelCNivel5.StrRelacion;
			}
			if (RelCNivel6.BolRelacion)
			{
				Strsql += RelCNivel6.StrRelacion;
			}
			if (PTercero1.BolRelacion)
			{
				Strsql += PTercero1.StrRelacion;
			}
			if (PTercero2.BolRelacion)
			{
				Strsql += PTercero2.StrRelacion;
			}
			if (PSucursal.BolRelacion)
			{
				Strsql += PSucursal.StrRelacion;
			}
			if (PCCosto.BolRelacion)
			{
				Strsql += PCCosto.StrRelacion;
			}
			if (PSubCCosto.BolRelacion)
			{
				Strsql += PSubCCosto.StrRelacion;
			}
			if (PActivo.BolRelacion)
			{
				Strsql += PActivo.StrRelacion;
			}
			if (PDocumento.BolRelacion)
			{
				Strsql += PDocumento.StrRelacion;
			}
			if (RelReferencia.BolRelacion)
			{
				Strsql += RelReferencia.StrRelacion;
			}

			return Strsql;
		}

		private void QuitaRelaciones()
		{
			try
			{
				PComprobante.BolRelacion = false;
				RelPlanContable.BolRelacion = false;
				RelCNivel1.BolRelacion = false;
				RelCNivel2.BolRelacion = false;
				RelCNivel3.BolRelacion = false;
				RelCNivel4.BolRelacion = false;
				RelCNivel5.BolRelacion = false;
				RelCNivel6.BolRelacion = false;
				PTercero1.BolRelacion = false;
				PTercero2.BolRelacion = false;
				PSucursal.BolRelacion = false;
				PCCosto.BolRelacion = false;
				PSubCCosto.BolRelacion = false;
				PActivo.BolRelacion = false;
				PDocumento.BolRelacion = false;
				RelReferencia.BolRelacion = false;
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
				var switchExpr = nombre_informe;
				switch (switchExpr)
				{
					case "Balance de Prueba":
					case "Inventario y Balance":
					case "Libro Mayor":
						{
							if (this.autenticacion.App_Parametros.UsuarioModoContable == 1)
							{
								RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.strIdCuenta " + Environment.NewLine;

								RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_1 ON  Tblconsaldos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConsaldos.StrCuenta,1) = TblPlanContable_1.strIdCuenta " + Environment.NewLine;

								RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_2 ON Tblconsaldos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConsaldos.StrCuenta,2) = TblPlanContable_2.strIdCuenta " + Environment.NewLine;

								RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_4 ON Tblconsaldos.Intempresa = TblPlanContable_4.Intempresa and Left(TblConsaldos.StrCuenta,4) = TblPlanContable_4.strIdCuenta " + Environment.NewLine;

								RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_6 ON Tblconsaldos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConsaldos.StrCuenta,6) = TblPlanContable_6.strIdCuenta " + Environment.NewLine;

								RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_8 ON Tblconsaldos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConsaldos.StrCuenta,8) = TblPlanContable_8.strIdCuenta " + Environment.NewLine;

								RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_10 ON Tblconsaldos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConsaldos.StrCuenta,10) = TblPlanContable_10.strIdCuenta " + Environment.NewLine;
							}
							else
							{
								RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.strIdCuenta " + Environment.NewLine;

								RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_1 ON Tblconsaldos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConsaldos.StrCuenta,1) = TblPlanContable_1.strIdCuenta " + Environment.NewLine;

								RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_2 ON Tblconsaldos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConsaldos.StrCuenta,2) = TblPlanContable_2.strIdCuenta " + Environment.NewLine;

								RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_4 ON Tblconsaldos.Intempresa = TblPlanContable_4.Intempresa and  Left(TblConsaldos.StrCuenta,4) = TblPlanContable_4.strIdCuenta " + Environment.NewLine;

								RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_6 ON Tblconsaldos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConsaldos.StrCuenta,6) = TblPlanContable_6.strIdCuenta " + Environment.NewLine;

								RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_8 ON Tblconsaldos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConsaldos.StrCuenta,8) = TblPlanContable_8.strIdCuenta " + Environment.NewLine;

								RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_10 ON Tblconsaldos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConsaldos.StrCuenta,10) = TblPlanContable_10.strIdCuenta " + Environment.NewLine;
							}

							PTercero1.StrRelacion = "LEFT JOIN TblTerceros ON TblConsaldos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
							PTercero2.StrRelacion = "LEFT JOIN TblTerceros as TblTerceros2 ON TblConsaldos.StrTercero2 = TblTerceros2.StrIdTercero" + Environment.NewLine;

							PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblConsaldos.IntEmpresa = TblSucursales.IntEmpresa and TblConsaldos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;

							PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON TblConsaldos.IntEmpresa = TblCCosto.IntEmpresa And TblConsaldos.StrCCosto = TblCCosto.StrIdCcosto" + Environment.NewLine;

							PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON  TblConsaldos.IntEmpresa = TblSubCCosto.IntEmpresa and TblConsaldos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" + Environment.NewLine;

							PActivo.StrRelacion = "LEFT JOIN TblConActivos ON TblConsaldos.StrActivo = TblConActivos.StrIdActivo and TblConsaldos.IntEmpresa = TblConActivos.IntEmpresa" + Environment.NewLine;

							break;
						}
					case "Auxiliar":
						{
							if (this.autenticacion.App_Parametros.UsuarioModoContable == 1)
							{
								RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable ON QryConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and QryConDetalleDocumentos.StrCuenta = TblPlanContable.strIdCuenta " + Environment.NewLine;

								RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_1 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.strIdCuenta " + Environment.NewLine;

								RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_2 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.strIdCuenta " + Environment.NewLine;

								RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_4 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.strIdCuenta " + Environment.NewLine;

								RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_6 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.strIdCuenta " + Environment.NewLine;

								RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_8 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.strIdCuenta " + Environment.NewLine;

								RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_10 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.strIdCuenta " + Environment.NewLine;
							}
							else
							{
								RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON QryConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and  QryConDetalleDocumentos.StrCuenta = TblPlanContable.strIdCuenta " + Environment.NewLine;

								RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_1 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.strIdCuenta " + Environment.NewLine;

								RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_2 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.strIdCuenta " + Environment.NewLine;

								RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_4 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.strIdCuenta " + Environment.NewLine;

								RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_6 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.strIdCuenta " + Environment.NewLine;

								RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_8 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.strIdCuenta " + Environment.NewLine;

								RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_10 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.strIdCuenta " + Environment.NewLine;
							}

							PTercero1.StrRelacion = "LEFT JOIN TblTerceros ON QryConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
							PTercero2.StrRelacion = "LEFT JOIN TblTerceros  as TblTerceros2 ON QryConDetalleDocumentos.StrTercero2 = TblTerceros2.StrIdTercero" + Environment.NewLine;

							PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON QryConDetalleDocumentos.IntEmpresa = TblSucursales.IntEmpresa And QryConDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;

							PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON QryConDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and QryConDetalleDocumentos.StrCCosto = TblCCosto.StrIdCcosto" + Environment.NewLine;

							PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON QryConDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and QryConDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" + Environment.NewLine;

							PActivo.StrRelacion = "LEFT JOIN TblConActivos ON QryConDetalleDocumentos.StrActivo = TblConActivos.StrIdActivo and QryConDetalleDocumentos.IntEmpresa = TblConActivos.IntEmpresa" + Environment.NewLine;

							PComprobante.StrRelacion = "LEFT JOIN TblComprobantes ON QryConDetalleDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and QryConDetalleDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" + Environment.NewLine;

							break;
						}
					case "Comprobante Diario":
					case "Caja Diario":
					case "Cuenta y Razon":
						{
							if (this.autenticacion.App_Parametros.UsuarioModoContable == 1)
							{
								RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as  TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuenta = TblPlanContable.strIdCuenta " + Environment.NewLine;

								RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_1 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.strIdCuenta " + Environment.NewLine;

								RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_2 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.strIdCuenta " + Environment.NewLine;

								RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_4 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.strIdCuenta " + Environment.NewLine;

								RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_6 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.strIdCuenta " + Environment.NewLine;

								RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_8 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.strIdCuenta " + Environment.NewLine;

								RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_10 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.strIdCuenta " + Environment.NewLine;
							}
							else
							{
								RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as  TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuenta = TblPlanContable.strIdCuenta " + Environment.NewLine;

								RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_1 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.strIdCuenta " + Environment.NewLine;

								RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_2 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.strIdCuenta " + Environment.NewLine;

								RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_4 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.strIdCuenta " + Environment.NewLine;

								RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_6 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.strIdCuenta " + Environment.NewLine;

								RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_8 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.strIdCuenta " + Environment.NewLine;

								RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_10 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.strIdCuenta " + Environment.NewLine;
							}

							PComprobante.StrRelacion = "LEFT JOIN TblComprobantes ON TblConDetalleDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDetalleDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" + Environment.NewLine;

							break;
						}
					default:
						//Cl_FuncionesForms.NoInforme()
						break;
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		#endregion

		#region ListaCamposPorPermiso

		public static object ListaCampos(string Informe)
		{
			object result = null;
			switch (Informe)
			{
				//Balance de Prueba
				case "24204121":
					result = new { ListaFiltros = ListaCamposBalanceDePrueba(), ListaCamposDefecto = ListaCamposDefectoBalanceDePrueba() };
					break;
				//Auxiliar
				case "24204122":
					result = new { ListaFiltros = ListaCamposAuxiliar(), ListaCamposDefecto = ListaCamposDefectoAuxiliar() };
					break;
					/*//Comprobante Diario
					case "24204123":
						break;
					//Inventario y Balance
					case "24204124":
						break;
					//Libro Mayor
					case "24204125":
						break;
					//Caja Diario
					case "24204126":
						break;
					//Cuenta y Razón
					case "24204127":
						break;*/
			}
			return result;
		}

		#endregion

	}
}
