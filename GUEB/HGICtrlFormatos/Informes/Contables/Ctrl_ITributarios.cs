using DevExpress.XtraReports.UI;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ITributarios
	{

		public Ctrl_ITributarios(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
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

		private Relaciones RelPlanContable;
		private Relaciones PComprobante;
		private Relaciones RelTercero;
		private Relaciones PSucursal;
		private Relaciones PCCosto;
		private Relaciones PSubCCosto;
		private Relaciones PActivo;
		private Relaciones RelCiudad;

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
					case "24204141":
						{
							ImprimirBases(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					case "24204142":
					case "24204143":
					case "24204144":
						{
							//AMTR ImprimirCertificados("", Forma.GrupoReporte, Fuente, Tamano, 0, false, false, 0);
							break;
						}
					default: { break; }
				}

				return Inf;
			}
			catch (Exception ex)
			{
				//AMTR Cl_Funciones.DesplegarError(ex);
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}

		#region Listas

		public void CargarComboLista(string Pinforme)
		{
			// 'ReDim Forma.GrupoReporte.AOrden1(1)
			// 'Forma.GrupoReporte.AOrden1(0) = "Codigo"
			// 'Forma.GrupoReporte.AOrden1(1) = "Descripcion"
			switch (Pinforme)
			{
				case "Bases":
					{
						GrupoReporte.ALista = new string[9];
						GrupoReporte.ALista[0] = "Comprobante";
						GrupoReporte.ALista[1] = "Documento";
						GrupoReporte.ALista[2] = "Cuenta";
						GrupoReporte.ALista[3] = "Tercero";
						GrupoReporte.ALista[4] = "Referencia";
						GrupoReporte.ALista[5] = "Sucursal";
						GrupoReporte.ALista[6] = "CCosto";
						GrupoReporte.ALista[7] = "SubCCosto";
						GrupoReporte.ALista[8] = "Detalle";
						break;
					}
				case "Certificado de RF a titulo de Renta":
				case "Certificado de RF a titulo de impuesto a las ventas":
				case "Certificado de Retención de ICA":
					{
						GrupoReporte.ALista = new string[2];
						GrupoReporte.ALista[0] = "Tercero";
						GrupoReporte.ALista[1] = "Cuenta";
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						break;
					}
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
					case "Bases":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;
							switch (switchExpr2)
							{
								case "Comprobante":
									{
										Pnivel.Combo.Tabla = "TblComprobantes";
										Pnivel.Combo.LblNombre.Text = "TblConDocumentos.strComprobante";
										break;
									}
								case "Periodo":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntPeriodo";
										break;
									}
								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntDocumento";
										//AMTR Pnivel.Combo.CboDatos.Visible = false;
										break;
									}
								case "Cuenta":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta";
										break;
									}
								case "Detalle":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblConDocumentos.Id";
										//AMTR Pnivel.Combo.CboDatos.Visible = false;
										break;
									}
								case "Tercero":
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
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblConDetalleDocumentos.StrReferencia";
										//AMTR Pnivel.Combo.CboDatos.Visible = false;
										break;
									}
								case "": { break; }
								default:
									{  //AMTR Cl_FuncionesForms.NoCampo();										
										break;
									}
							}

							break;
						}
					case "Certificado de RF a titulo de Renta":
					case "Certificado de RF a titulo de impuesto a las ventas":
					case "Certificado de Retención de ICA":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;
							switch (switchExpr2)
							{
								case "Cuenta":
									{
										Pnivel.Combo.Tabla = "TblPlanContable";
										Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta";
										break;
									}
								case "Tercero":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero";
										break;
									}
								case "": { break; }
								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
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

		public void EvaluarListas(GruposReporte PGrupoReporte, string StrExpresadoEn)
		{
			IntExpresado = 1;
			// Select Case Forma.ExpresadoEn.Text
			// Case "Miles"
			// IntExpresado = 1000
			// Case "Millones"
			// IntExpresado = 1000000
			// End Select
			EvaluarCampos(ref PGrupoReporte);
		}

		private void EvaluarCampos(ref GruposReporte PGrupoReporte)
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
								case "Bases":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Cuenta":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblPlanContable.StrIdCuenta ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable.StrDescripcion ";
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
											case "Periodo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblConDocumentos.IntPeriodo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblConDocumentos.IntAno ";
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblConDocumentos.StrComprobante ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblConDocumentos.IntDocumento ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblConDocumentos.DatFecha ";
													break;
												}
											case "Detalle":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblConDetalleDocumentos.StrComprobante";
													PGrupoReporte.ACampos[j].StrCampoD = "TblConDetalleDocumentos.IntDocumento";
													PGrupoReporte.ACampos[j].StrCampo1 = "TblConDocumentos.DatFecha";
													PGrupoReporte.ACampos[j].StrCampo2 = "TblConDetalleDocumentos.StrDetalle ";
													PGrupoReporte.ACampos[j].StrCampo3 = "TblConDetalleDocumentos.IntId";
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													RelTercero.BolRelacion = true;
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
													PGrupoReporte.ACampos[j].StrCampoC = "TblConDetalleDocumentos.StrReferencia";
													break;
												}
											case "":
												{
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
								case "Certificado de RF a titulo de Renta":
								case "Certificado de RF a titulo de impuesto a las ventas":
								case "Certificado de Retención de ICA":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Cuenta":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblPlanContable.StrIdCuenta ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblPlanContable.StrDescripcion ";
													RelPlanContable.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero + '-' + cast(TblTerceros.IntDv as varchar) ";
													// Sql += ",TblDocumentos.StrTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" & vbCrLf
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblTerceros.StrDireccion ";
													PGrupoReporte.ACampos[j].StrCampo2 = " TblCiudades.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelCiudad.BolRelacion = true;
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
										//AMTR Cl_FuncionesForms.NoCampo();
										break;
									}
							}
						}

						PGrupoReporte.ValidaCamposSel(j);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		#endregion

		#region Relaciones

		private string EvaluarRelaciones()
		{
			string Strsql = "";
			if (RelPlanContable.BolRelacion)
				Strsql = Strsql + RelPlanContable.StrRelacion;
			if (PComprobante.BolRelacion)
				Strsql = Strsql + PComprobante.StrRelacion;
			if (RelTercero.BolRelacion)
				Strsql = Strsql + RelTercero.StrRelacion;
			if (PSucursal.BolRelacion)
				Strsql = Strsql + PSucursal.StrRelacion;
			if (PCCosto.BolRelacion)
				Strsql = Strsql + PCCosto.StrRelacion;
			if (PSubCCosto.BolRelacion)
				Strsql = Strsql + PSubCCosto.StrRelacion;
			if (PActivo.BolRelacion)
				Strsql = Strsql + PActivo.StrRelacion;
			if (RelCiudad.BolRelacion)
				Strsql = Strsql + RelCiudad.StrRelacion;

			return Strsql;
		}

		private void QuitaRelaciones()
		{
			RelPlanContable.BolRelacion = false;
			PComprobante.BolRelacion = false;
			RelTercero.BolRelacion = false;
			PSucursal.BolRelacion = false;
			PCCosto.BolRelacion = false;
			PSubCCosto.BolRelacion = false;
			PActivo.BolRelacion = false;
			RelCiudad.BolRelacion = false;
		}

		private void SetRelaciones()
		{
			var switchExpr = nombre_informe;
			switch (switchExpr)
			{
				case "Bases":
					{
						// PPlanContable.StrRelacion = "INNER JOIN TblPlanContable ON TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
						if (this.autenticacion.App_Parametros.UsuarioModoContable == 1)
							RelPlanContable.StrRelacion = "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaNIIF = TblPlanContable.StrIdCuenta" + Environment.NewLine;
						else
							RelPlanContable.StrRelacion = "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaPCGA = TblPlanContable.StrIdCuenta" + Environment.NewLine;
						PComprobante.StrRelacion = "INNER JOIN TblComprobantes ON TblConDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" + Environment.NewLine;
						RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblConDetalleDocumentos.Intempresa = TblSucursales.Intempresa and TblConDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
						PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblConDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblConDetalleDocumentos.StrCCosto = TblCCosto.StrIdCcosto" + Environment.NewLine;
						PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblConDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblConDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" + Environment.NewLine;
						PActivo.StrRelacion = "INNER JOIN TblConActivos ON TblConDetalleDocumentos.StrActivo = TblConActivos.StrIdActivo and TblConDetalleDocumentos.IntEmpresa = TblConActivos.IntEmpresa" + Environment.NewLine;
						break;
					}
				case "Certificado de RF a titulo de Renta":
				case "Certificado de RF a titulo de impuesto a las ventas":
				case "Certificado de Retención de ICA":
					{
						// PPlanContable.StrRelacion = "INNER JOIN TblPlanContable ON TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
						if (this.autenticacion.App_Parametros.UsuarioModoContable == 1)
							RelPlanContable.StrRelacion = "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaNIIF = TblPlanContable.StrIdCuenta" + Environment.NewLine;
						else
							RelPlanContable.StrRelacion = "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaPCGA = TblPlanContable.StrIdCuenta" + Environment.NewLine;
						PComprobante.StrRelacion = "INNER JOIN TblComprobantes ON TblConDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" + Environment.NewLine;
						RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad" + Environment.NewLine;
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						break;
					}
			}
		}

		#endregion

		#region ListaCamposPorPermiso

		public static object ListaCampos(string Informe)
		{
			object result = null;
			switch (Informe)
			{
				//Bases
				case "24204141":
					result = new { ListaFiltros = ListaCamposBases(), ListaCamposDefecto = ListaCamposDefectoBases() };
					break;
					/*//Certificado de RF a titulo de Renta
					case "24204142":
						break;
					//Certificado de RF a titulo de impuesto a las ventas
					case "24204143":
						break;
					//Certificado de Retención de ICA
					case "24204144":
						break;*/
			}
			return result;
		}

		#endregion
	}
}
