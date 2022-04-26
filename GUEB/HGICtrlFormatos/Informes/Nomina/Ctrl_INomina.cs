using DevExpress.XtraReports.UI;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_INomina
	{
		public Ctrl_INomina(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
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

		Relaciones RelEmpleado;
		Relaciones RelTipoAusentismo;
		Relaciones PCargo;
		Relaciones PBanco;
		Relaciones PSucursal;
		Relaciones PCCosto;
		Relaciones PSubCCosto;
		Relaciones PEntidad;
		Relaciones PFormadePago;
		Relaciones RelConcepto1;
		Relaciones RelGrupoConcepto;
		Relaciones RelTurno;
		Relaciones RelPuesto;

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
					case "25304215":
					case "25304216":
						{
							ImprimirLiquidacion(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					case "25304212":
						{
							//ImprimirNovedades(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					case "25304217":
						{
							//ImprimirNovedadesTurno(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Prenomina
					case "25304213":
						{
							ImprimirPlanillaPago(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					case "25304211":
						{
							//ImprimirRelaciondePagos(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					case "25304214":
						{
							//ImprimirSaldos(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					case "25304218":
						{
							//ImprimirEmpleadoTurno(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					default: { break; }
				}

				return Inf;
			}
			catch (Exception ex)
			{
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
					case "25304215":
					case "25304216":
						{
							GrupoReporte.ALista = new string[12];
							GrupoReporte.ALista[0] = "Año";
							GrupoReporte.ALista[1] = "Cargo";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "Concepto";
							GrupoReporte.ALista[4] = "Contrato";
							GrupoReporte.ALista[5] = "Documento";
							GrupoReporte.ALista[6] = "Grupo";
							GrupoReporte.ALista[7] = "Empleado";
							GrupoReporte.ALista[8] = "Periodo";
							GrupoReporte.ALista[9] = "Sucursal";
							GrupoReporte.ALista[10] = "SubCCosto";
							GrupoReporte.ALista[11] = "TipoAusentismo";
							break;
						}
					case "25304212":
						{
							GrupoReporte.ALista = new string[6];
							GrupoReporte.ALista[0] = "Empleado";
							GrupoReporte.ALista[1] = "Sucursal";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "SubCCosto";
							GrupoReporte.ALista[4] = "Concepto";
							GrupoReporte.ALista[5] = "Documento";
							break;
						}
					case "25304217":
						{
							GrupoReporte.ALista = new string[7];
							GrupoReporte.ALista[0] = "Empleado";
							GrupoReporte.ALista[1] = "Sucursal";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "SubCCosto";
							GrupoReporte.ALista[4] = "Cargo";
							GrupoReporte.ALista[5] = "Concepto";
							GrupoReporte.ALista[6] = "Documento";
							break;
						}
					//Prenomina
					case "25304213":
						{
							GrupoReporte.ALista = new string[8];
							GrupoReporte.ALista[0] = "Empleado";
							GrupoReporte.ALista[1] = "Sucursal";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "SubCCosto";
							GrupoReporte.ALista[4] = "Cargo";
							GrupoReporte.ALista[5] = "Banco";
							GrupoReporte.ALista[6] = "Entidad";
							GrupoReporte.ALista[7] = "FormaPago";
							break;
						}
					case "25304211":
						{
							GrupoReporte.ALista = new string[7];
							GrupoReporte.ALista[0] = "Empleado";
							GrupoReporte.ALista[1] = "Sucursal";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "SubCCosto";
							GrupoReporte.ALista[4] = "Concepto";
							GrupoReporte.ALista[5] = "Documento";
							GrupoReporte.ALista[6] = "Periodo";
							break;
						}
					case "25304214":
						{
							GrupoReporte.ALista = new string[6];
							GrupoReporte.ALista[0] = "Turno";
							GrupoReporte.ALista[1] = "Sucursal";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "SubCCosto";
							GrupoReporte.ALista[4] = "Concepto";
							GrupoReporte.ALista[5] = "Documento";
							break;
						}
					case "25304218":
						{
							GrupoReporte.ALista = new string[2];
							GrupoReporte.ALista[0] = "Empleado";
							GrupoReporte.ALista[1] = "Puesto";
							break;
						}
					default: { break; }
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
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
				case "Novedades":
				case "NovedadesTurno":
				case "Liquidación":
				case "Ausentismo":
				case "Empleados Turno":
					{
						var switchExpr2 = Pnivel.CboNivel.Text;
						switch (switchExpr2)
						{
							case "Año":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblCalendarioNom.IntAno";
									break;
								}
							case "Cargo":
								{
									Pnivel.Combo.Tabla = "TblCargos";
									Pnivel.Combo.LblNombre.Text = "TblCargos.StrIdCargo ";
									break;
								}
							case "CCosto":
								{
									Pnivel.Combo.Tabla = "TblCCosto";
									Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto";
									break;
								}
							case "Concepto":
								{
									Pnivel.Combo.Tabla = "TblConceptosNom";
									Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto";
									break;
								}
							case "Contrato":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblLiquidacion.intContrato";
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "IntDocumento";
									break;
								}
							case "Empleado":
								{
									Pnivel.Combo.Tabla = "TblEmpleados";
									Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado";
									break;
								}
							case "Grupo":
								{
									Pnivel.Combo.Tabla = "TblGruposConcepto";
									Pnivel.Combo.LblNombre.Text = "TblGruposConcepto.IntIdGrupo";
									break;
								}
							case "Periodo":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblCalendarioNom.IntPeriodo";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal";
									break;
								}
							case "SubCCosto":
								{
									Pnivel.Combo.Tabla = "TblSubCCosto";
									Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto";
									break;
								}
							case "TipoAusentismo":
								{
									Pnivel.Combo.Tabla = "QryTipoAusentismo";
									Pnivel.Combo.LblNombre.Text = "QryTipoAusentismo.Codigo";
									break;
								}
							case "Puesto":
								{
									Pnivel.Combo.Tabla = "TblPuesto";
									Pnivel.Combo.LblNombre.Text = "TblPuesto.StrIdPuesto";
									break;
								}
							default:
								{
									//Cl_FuncionesForms.NoCampo();
									break;
								}
						}
						break;
					}
				case "Prenómina":
					{
						var switchExpr2 = Pnivel.CboNivel.Text;
						switch (switchExpr2)
						{
							case "Empleado":
								{
									Pnivel.Combo.Tabla = "TblEmpleados";
									Pnivel.Combo.LblNombre.Text = "QryLiquidacion.StrEmpleado";
									break;
								}
							case "Concepto":
								{
									Pnivel.Combo.Tabla = "TblConceptosNom";
									Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto";
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "QryLiquidacion.IntDocumento";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal";
									break;
								}
							case "CCosto":
								{
									Pnivel.Combo.Tabla = "TblCCosto";
									Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto";
									break;
								}
							case "SubCCosto":
								{
									Pnivel.Combo.Tabla = "TblSubCCosto";
									Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto";
									break;
								}
							case "Cargo":
								{
									Pnivel.Combo.Tabla = "TblCargos";
									Pnivel.Combo.LblNombre.Text = "TblCargos.StrIdCargo";
									break;
								}
							default:
								{
									//Cl_FuncionesForms.NoCampo();
									break;
								}
						}

						break;
					}
				case "Relacion de Pagos":
					{
						var switchExpr2 = Pnivel.CboNivel.Text;
						switch (switchExpr2)
						{
							case "Empleado":
								{
									Pnivel.Combo.Tabla = "TblEmpleados";
									Pnivel.Combo.LblNombre.Text = "TblNetos.StrEmpleado";
									break;
								}
							case "Banco":
								{
									Pnivel.Combo.Tabla = "TblBancos";
									Pnivel.Combo.LblNombre.Text = "TblNetos.StrBancoOr";
									break;
								}
							case "Entidad":
								{
									Pnivel.Combo.Tabla = "TblEntidades";
									Pnivel.Combo.LblNombre.Text = "TblNetos.StrEntidadF";
									break;
								}
							case "FormaPago":
								{
									Pnivel.Combo.Tabla = "tblFormasdePago";
									Pnivel.Combo.LblNombre.Text = "TblNetos.IntFormaPago";
									break;
								}
							case "Cargo":
								{
									Pnivel.Combo.Tabla = "TblCargos";
									Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrCargo";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal";
									break;
								}
							case "CCosto":
								{
									Pnivel.Combo.Tabla = "TblCCosto";
									Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto";
									break;
								}
							case "SubCCosto":
								{
									Pnivel.Combo.Tabla = "TblSubCCosto";
									Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto";
									break;
								}
							default:
								{
									//Cl_FuncionesForms.NoCampo();
									break;
								}
						}

						break;
					}
				case "Saldos":
					{
						var switchExpr2 = Pnivel.CboNivel.Text;
						switch (switchExpr2)
						{
							case "Concepto":
								{
									Pnivel.Combo.Tabla = "TblConceptosNom";
									Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto";
									break;
								}
							case "Empleado":
								{
									Pnivel.Combo.Tabla = "TblEmpleados";
									Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal";
									break;
								}

							case "CCosto":
								{
									Pnivel.Combo.Tabla = "TblCCosto";
									Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto";
									break;
								}
							case "SubCCosto":
								{
									Pnivel.Combo.Tabla = "TblSubCCosto";
									Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto";
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblSaldosNom.IntDocumento";
									break;
								}
							case "Periodo":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblSaldosNom.IntPeriodo";
									break;
								}
							default:
								{
									//Cl_FuncionesForms.NoCampo();
									break;
								}
						}
						break;
					}

				default:
					{
						//Cl_FuncionesForms.NoCampo();
						break;
					}
			}
		}

		public void EvaluarListas(GruposReporte PGrupoNivel, string StrExpresadoEn)
		{
			// IntExpresado = 1
			// Select Case Forma.ExpresadoEn.Text
			// Case "Miles"
			// IntExpresado = 1000
			// Case "Millones"
			// IntExpresado = 1000000
			// End Select


			IntExpresado = 1;
			//AMTR Forma.ExpresadoEn.Text;
			switch (StrExpresadoEn)
			{
				case "Miles": { IntExpresado = 1000; break; }
				case "Millones": { IntExpresado = 1000000; break; }
			}

			EvaluarCampos(ref PGrupoNivel, false);
		}

		private void EvaluarCampos(ref GruposReporte PGrupoReporte, bool Ptip)
		{
			int j;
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
							case "Novedades":
							case "Liquidación":
							case "Ausentismo":
							case "Novedades Turno":
							case "Empleados Turno":
								{
									var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
									switch (switchExpr1)
									{
										case "Año":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCalendarioNom.IntAno ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCalendarioNom.IntAno ";
												break;
											}
										case "CCosto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCCosto.StrIdCCosto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCCosto.StrDescripcion ";
												PCCosto.BolRelacion = true;
												break;
											}
										case "Concepto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblConceptosNom.StrIdConcepto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblConceptosNom.StrDescripcion ";
												RelConcepto1.BolRelacion = true;
												break;
											}
										case "Contrato":
											{
												PGrupoReporte.ACampos[j].StrCampoC = "TblLiquidacion.IntContrato" + Environment.NewLine;
												PGrupoReporte.ACampos[j].StrCampoD = "TblLiquidacion.IntContrato" + Environment.NewLine;
												break;
											}
										case "Documento":
											{
												PGrupoReporte.ACampos[j].StrCampoC = "TblLiquidacion.IntDocumento" + Environment.NewLine;
												PGrupoReporte.ACampos[j].StrCampoD = "TblLiquidacion.IntDocumento" + Environment.NewLine;
												break;
											}
										case "Empleado":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblEmpleados.StrIdEmpleado ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblEmpleados.StrNombre ";
												RelEmpleado.BolRelacion = true;
												break;
											}
										case "Grupo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblGruposConcepto.IntIdGrupo";
												PGrupoReporte.ACampos[j].StrCampoD = " TblGruposConcepto.StrDescripcion ";
												RelConcepto1.BolRelacion = true;
												RelGrupoConcepto.BolRelacion = true;
												break;
											}
										case "Periodo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCalendarioNom.IntAno ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCalendarioNom.IntPeriodo ";
												break;
											}
										case "Sucursal":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
												PSucursal.BolRelacion = true;
												break;
											}
										case "SubCCosto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
												PSubCCosto.BolRelacion = true;
												break;
											}
										case "TipoAusentismo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " QryTipoAusentismo.Codigo ";
												PGrupoReporte.ACampos[j].StrCampoD = " QryTipoAusentismo.Descripcion ";
												RelConcepto1.BolRelacion = true;
												RelTipoAusentismo.BolRelacion = true;
												break;
											}
										case "Turno":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " Tblturnos.IntIdTurno ";
												PGrupoReporte.ACampos[j].StrCampoD = " Tblturnos.StrDescripcion ";
												RelTurno.BolRelacion = true;
												break;
											}
										case "Puesto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblPuesto.StrIdPuesto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblPuesto.StrDescripcion ";
												RelPuesto.BolRelacion = true;
												break;
											}
										case "Cargo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCargos.StrIdCargo ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCargos.StrNombre ";
												PCargo.BolRelacion = true;
												RelEmpleado.BolRelacion = true;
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

							case "Prenómina":
								{
									var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
									switch (switchExpr1)
									{
										case "Empleado":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " cast(TblEmpleados.StrIdEmpleado as varchar) + '  ' + cast(QryLiquidacion.IntContrato as varchar)  ";
												PGrupoReporte.ACampos[j].StrCampoC = "TblEmpleados.StrIdEmpleado";
												// .StrCampoD = " QryLiquidacion.IntContrato "
												PGrupoReporte.ACampos[j].StrCampoD = "TblEmpleados.StrNombre";

												PGrupoReporte.ACampos[j].StrCampo1 = "TblNetos.IntSalario";
												// .StrCampo3 = " QryLiquidacion.IntContrato "

												RelEmpleado.BolRelacion = true;
												break;
											}

										case "Concepto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblConceptosnom.StrIdConcepto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblConceptosNom.StrDescripcion ";
												break;
											}

										case "Documento":
											{
												PGrupoReporte.ACampos[j].StrCampoC = "QryLiquidacion.IntDocumento" + Environment.NewLine;
												PGrupoReporte.ACampos[j].StrCampoD = "QryLiquidacion.IntDocumento" + Environment.NewLine;
												break;
											}

										case "Sucursal":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
												RelEmpleado.BolRelacion = true;
												PSucursal.BolRelacion = true;
												break;
											}

										case "CCosto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCCosto.StrIdCCosto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCCosto.StrDescripcion ";
												RelEmpleado.BolRelacion = true;
												PCCosto.BolRelacion = true;
												break;
											}

										case "SubCCosto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
												RelEmpleado.BolRelacion = true;
												PSubCCosto.BolRelacion = true;
												break;
											}

										case "Cargo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCargos.StrIdCargo ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCargos.StrNombre ";
												PCargo.BolRelacion = true;
												RelEmpleado.BolRelacion = true;
												break;
											}

										case "":
											{
												break;
											}

										default:
											{
												//Cl_FuncionesForms.NoCampo();
												break;
											}
									}

									break;
								}

							case "Relacion de Pagos":
								{
									var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
									switch (switchExpr1)
									{
										case "Empleado":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblEmpleados.StrIdEmpleado ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblEmpleados.StrNombre ";
												PGrupoReporte.ACampos[j].StrCampo1 = " TblNetos.IntContrato ";
												PGrupoReporte.ACampos[j].StrCampo2 = " TblNetos.StrEntidadF ";
												PGrupoReporte.ACampos[j].StrCampo3 = " TblNetos.StrDocumento ";
												RelEmpleado.BolRelacion = true;
												break;
											}

										case "Banco":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblBancos.StrIdBanco ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblBancos.StrDescripcion ";
												PBanco.BolRelacion = true;
												break;
											}

										case "Sucursal":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
												RelEmpleado.BolRelacion = true;
												PSucursal.BolRelacion = true;
												break;
											}

										case "CCosto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCCosto.StrIdCCosto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCCosto.StrDescripcion ";
												RelEmpleado.BolRelacion = true;
												PCCosto.BolRelacion = true;
												break;
											}

										case "SubCCosto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
												RelEmpleado.BolRelacion = true;
												PSubCCosto.BolRelacion = true;
												break;
											}

										case "Cargo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblCargos.StrIdCargo ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblCargos.StrNombre ";
												PCargo.BolRelacion = true;
												RelEmpleado.BolRelacion = true;
												break;
											}

										case "Entidad":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblEntidades.StrIdEntidad";
												PGrupoReporte.ACampos[j].StrCampoD = " TblEntidades.StrDescripcion";
												PEntidad.BolRelacion = true;
												break;
											}

										case "FormaPago":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblFormasdePago.IntIdFormaPago";
												PGrupoReporte.ACampos[j].StrCampoD = " TblFormasDePago.StrDescripcion";
												PFormadePago.BolRelacion = true;
												break;
											}

										case "":
											{
												break;
											}

										default:
											{
												//Cl_FuncionesForms.NoCampo();
												break;
											}
									}

									break;
								}

							case "Saldos":
								{
									var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
									switch (switchExpr1)
									{
										case "Concepto":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblConceptosNom.StrIdConcepto ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblConceptosNom.StrDescripcion ";
												RelConcepto1.BolRelacion = true;
												break;
											}
										case "Empleado":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblEmpleados.StrIdEmpleado ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblEmpleados.StrNombre ";
												RelEmpleado.BolRelacion = true;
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

										case "Documento":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSaldosNom.IntDocumento ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSaldosNom.IntDocumento ";
												break;
											}

										case "Periodo":
											{
												PGrupoReporte.ACampos[j].StrCampoC = " TblSaldosNom.IntAno ";
												PGrupoReporte.ACampos[j].StrCampoD = " TblSaldosNom.IntPeriodo ";
												break;
											}

										case "":
											{
												break;
											}

										default:
											{
												//Cl_FuncionesForms.NoCampo();
												break;
											}
									}
									break;
								}
							default:
								{
									//Cl_FuncionesForms.NoCampo();
									break;
								}
						}
					}
					PGrupoReporte.ValidaCamposSel(j);
				}
			}
		}

		#endregion

		#region Relaciones

		private string EvaluarRelaciones()
		{
			string Strsql = "";
			if (RelEmpleado.BolRelacion)
			{ Strsql += RelEmpleado.StrRelacion; }
			if (PCargo.BolRelacion)
			{
				Strsql += PCargo.StrRelacion;
			}
			if (PSucursal.BolRelacion)
			{
				Strsql += PSucursal.StrRelacion;
			}
			if (PCCosto.BolRelacion)
			{ Strsql += PCCosto.StrRelacion; }
			if (PSubCCosto.BolRelacion)
			{
				Strsql += PSubCCosto.StrRelacion;
			}
			if (PEntidad.BolRelacion)
			{
				Strsql += PEntidad.StrRelacion;
			}
			if (PFormadePago.BolRelacion)
			{
				Strsql += PFormadePago.StrRelacion;
			}
			if (PBanco.BolRelacion)
			{
				Strsql += PBanco.StrRelacion;
			}
			if (RelConcepto1.BolRelacion)
			{
				Strsql += RelConcepto1.StrRelacion;
			}
			if (RelGrupoConcepto.BolRelacion)
			{
				Strsql += RelGrupoConcepto.StrRelacion;
			}
			if (RelTipoAusentismo.BolRelacion)
			{
				Strsql += RelTipoAusentismo.StrRelacion;
			}
			if (RelTurno.BolRelacion)
			{
				Strsql += RelTurno.StrRelacion;
			}
			if (RelPuesto.BolRelacion)
			{
				Strsql += RelPuesto.StrRelacion;
			}
			return Strsql;
		}

		private void QuitaRelaciones()
		{
			RelEmpleado.BolRelacion = false;

			PCargo.BolRelacion = false;
			PBanco.BolRelacion = false;
			PSucursal.BolRelacion = false;
			PCCosto.BolRelacion = false;
			PSubCCosto.BolRelacion = false;
			PEntidad.BolRelacion = false;
			PFormadePago.BolRelacion = false;
			RelConcepto1.BolRelacion = false;
			RelGrupoConcepto.BolRelacion = false;
			RelTipoAusentismo.BolRelacion = false;
			RelTurno.BolRelacion = false;
			RelPuesto.BolRelacion = false;
		}

		private void SetRelaciones()
		{
			PCargo.StrRelacion = "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" + Environment.NewLine;
			PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblEmpleados.IntEmpresaE  =  TblSucursales.IntEmpresa and  TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
			PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblEmpleados.IntEmpresaE = TblCCosto.IntEmpresa and TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
			PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblEmpleados.IntEmpresaE = TblSubCCosto.IntEmpresa and  TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;

			var switchExpr = nombre_informe;
			switch (switchExpr)
			{
				case "Liquidación":
				case "Ausentismo":
					{
						RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
						RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
						RelGrupoConcepto.StrRelacion = "LEFT JOIN TblGruposConcepto ON TblConceptosNom.IntGrupo = TblGruposConcepto.IntIdGrupo" + Environment.NewLine;
						RelTipoAusentismo.StrRelacion = "INNER JOIN QryTipoAusentismo ON TblConceptosNom.IntTipoAusentismo = QryTipoAusentismo.Codigo" + Environment.NewLine;
						RelPuesto.StrRelacion = "INNER JOIN TblPuesto ON TblEmpleados.StrPuesto = TblPuesto.StrIdPuesto" + Environment.NewLine;
						break;
					}

				case "Novedades":
					{
						RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
						RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblNovedadesP.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
						break;
					}

				case "Prenómina":
					{
						RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
						RelEmpleado.StrRelacion += "INNER JOIN tblNetos ON QryLiquidacion.StrEmpleado = TblNetos.StrEmpleado " + Environment.NewLine;
						RelEmpleado.StrRelacion += "And QryLiquidacion.IntContrato = TblNetos.IntContrato  And QryLiquidacion.IntEmpresa = TblNetos.IntEmpresa" + Environment.NewLine;
						RelEmpleado.StrRelacion += "And QryLiquidacion.IntAno= TblNetos.IntAno And QryLiquidacion.IntPeriodo= TblNetos.IntPeriodo and QryLiquidacion.IntNomina= TblNetos.IntNomina" + Environment.NewLine;
						RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
						break;
					}

				case "Relacion de Pagos":
					{
						RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
						PBanco.StrRelacion = "INNER JOIN TblBancos ON TblNetos.StrBancoOr = TblBancos.StrIdBanco" + Environment.NewLine;

						PFormadePago.StrRelacion = "INNER JOIN TblFormasdePAgo ON TblNetos.IntFormaPago = TblFormasdePago.IntIdFormaPago" + Environment.NewLine;
						PEntidad.StrRelacion = "INNER JOIN TblEntidades ON TblNetos.StrEntidadF = TblEntidades.StrIdEntidad" + Environment.NewLine;
						break;
					}

				case "Saldos":
					{
						RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
						RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblSaldosNom.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
						break;
					}

				case "Novedades Turno":
					{
						RelTurno.StrRelacion = "INNER JOIN TblTurnos ON TblNovedadesTurnoP.IntTurno = TblTurnos.IntIdTurno" + Environment.NewLine;
						RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblNovedadesTurnoP.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
						PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblNovedadesTurnoP.IntEmpresa = TblSucursales.IntEmpresa and TblNovedadesTurnoP.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
						PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblNovedadesTurnoP.IntEmpresa = TblCCosto.IntEmpresa and TblNovedadesTurnoP.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
						PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblNovedadesTurnoP.IntEmpresa = TblSubCCosto.IntEmpresa and TblNovedadesTurnoP.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
						break;
					}

				case "Empleados Turno":
					{
						RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblTurnoLaboradoPeriodo.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
						RelPuesto.StrRelacion = "INNER JOIN TblPuesto ON TblTurnoLaboradoPeriodo.StrPuesto = TblPuesto.StrIdPuesto" + Environment.NewLine;
						break;
					}

				default:
					{
						//Cl_FuncionesForms.NoCampo();
						break;
					}
			}
			/*AMTR
			 * if (Cl_VariablesGlobales.CCCostoLiquidacion == 1)
			{
				switch (Forma.Informe.CboInforme.Text)
				{
					case "Liquidacion":
					case "Ausentismo":
						{
							PSucursal.StrRelacion = " INNER JOIN TblSucursales ON TblLiquidacion.IntEmpresa = TblSucursales.Intempresa and TblLiquidacion.StrSucursal = TblSucursales.StrIdSucursal " + Environment.NewLine;
							PCCosto.StrRelacion = " INNER JOIN TblCCosto ON  TblLiquidacion.IntEmpresa = TblCCosto.IntEmpresa and TblLiquidacion.StrCCosto = TblCCosto.StrIdCCosto " + Environment.NewLine;
							PSubCCosto.StrRelacion = " INNER JOIN TblSubCCosto ON TblLiquidacion.IntEmpresa = TblSubCCosto.IntEmpresa And TblLiquidacion.StrSubCCosto = TblSubCCosto.StrIdSubCCosto " + Environment.NewLine;
							break;
						}
					case "Prenómina":
						{
							PSucursal.StrRelacion = " INNER JOIN TblSucursales ON QryLiquidacion.IntEmpresa = TblSucursales.IntEmpresa and  QryLiquidacion.StrSucursal = TblSucursales.StrIdSucursal " + Environment.NewLine;
							PCCosto.StrRelacion = " INNER JOIN TblCCosto ON QryLiquidacion.IntEmpresa = TblCCosto.IntEmpresa and QryLiquidacion.StrCCosto = TblCCosto.StrIdCCosto " + Environment.NewLine;
							PSubCCosto.StrRelacion = " INNER JOIN TblSubCCosto ON QryLiquidacion.IntEmpresa = TblSubCCosto.IntEmpresa and  QryLiquidacion.StrSubCCosto = TblSubCCosto.StrIdSubCCosto " + Environment.NewLine;
							break;
						}
				}
			}*/
		}

		#endregion

		#region ListaCamposPorPermiso


		public static object ListaCampos(string Informe)
		{
			object result = null;
			switch (Informe)
			{
				case "25304215":
				case "25304216": { result = new { ListaFiltros = ListaCamposLiquidacion(), ListaCamposDefecto = ListaCamposDefectoLiquidacion() }; break; }

				case "25304212": { break; }

				case "25304217": { break; }

				case "25304213": { result = new { ListaFiltros = ListaCamposPrenomina(), ListaCamposDefecto = ListaCamposDefectoPrenomina() }; break; }

				case "25304211": { break; }

				case "25304214": { break; }

				case "25304218": { break; }

				default: { break; }
			}
			return result;
		}




		#endregion

	}
}
