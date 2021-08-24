using DevExpress.XtraReports.UI;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ITesoreria
	{

		public Ctrl_ITesoreria(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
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

		public struct Relaciones
		{
			public string StrRelacion;
			public bool BolRelacion;
		}

		private Relaciones PTercero;
		private Relaciones PTerceroDet;
		private Relaciones PConcepto;
		private Relaciones PSucursal;
		private Relaciones PTransaccion;
		private Relaciones PTrPago;
		private Relaciones RelVendedor;
		private Relaciones RelUsuario;
		private Relaciones PGrupo;
		private Relaciones PTipo;
		private Relaciones PDocumento;
		private Relaciones PDocPago;
		private Relaciones PDetPago;
		private Relaciones PConPago;
		private Relaciones PDocRef;

		private Relaciones PCiudad;
		private Relaciones PBanco1;
		private Relaciones PFPago;

		public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte condicion_grupo_reporte)
		{
			GrupoReporte = new GruposReporte(condicion_grupo_reporte);
			string sql = "";
			byte UltSecc = 0;
			string PstrCaracteristicas = "";
			//AMTR Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1);
			string Fuente = tblempresa.StrFuenteNombre;
			float Tamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			//AMTR Forma.GrupoReporte.GetParametros();

			try
			{
				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

				var switchExpr = condicion_grupo_reporte.Informe;
				switch (switchExpr)
				{
					//Bancos
					case "23104151":
						{
							ImprimirBanco(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					/*AMTR case "Pagos":
						{
							//ImprimirPagos(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}*/
					//Pagos Banco
					case "23104152":
						{
							ImprimirPagosBanco(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					default: { break; }
				}
				return Inf;
			}
			catch (Exception ex)
			{
				//Cl_Funciones.DesplegarError(ex);varreturn Inf;
				return Inf;
			}
		}

		#region Listas

		public void CargarComboLista(string Pinforme)
		{
			switch (Pinforme)
			{
				case "Bancos":
					{
						GrupoReporte.ALista = new string[2];
						GrupoReporte.ALista[0] = "Banco";
						GrupoReporte.ALista[1] = "Detalle";
						break;
					}
				case "Pagos":
					{
						GrupoReporte.ALista = new string[12];
						GrupoReporte.ALista[0] = "Transaccion";
						GrupoReporte.ALista[1] = "Documento";
						GrupoReporte.ALista[2] = "TrPago";
						GrupoReporte.ALista[3] = "Pago";
						GrupoReporte.ALista[4] = "Tercero";
						GrupoReporte.ALista[5] = "TerceroDet";
						GrupoReporte.ALista[6] = "Vendedor";
						GrupoReporte.ALista[7] = "Grupo";
						GrupoReporte.ALista[8] = "Sucursal";
						GrupoReporte.ALista[9] = "Tipo";
						GrupoReporte.ALista[10] = "Cuota";
						GrupoReporte.ALista[11] = "Concepto";
						break;
					}
				case "Pagos Banco":
					{
						GrupoReporte.ALista = new string[11];
						GrupoReporte.ALista[0] = "Banco";
						GrupoReporte.ALista[1] = "FPago";
						GrupoReporte.ALista[2] = "TrPago";
						GrupoReporte.ALista[3] = "Pago";
						GrupoReporte.ALista[4] = "Tercero";
						GrupoReporte.ALista[5] = "Sucursal";
						GrupoReporte.ALista[6] = "Vendedor";
						GrupoReporte.ALista[7] = "Fecha";
						GrupoReporte.ALista[8] = "Documento";
						GrupoReporte.ALista[9] = "Usuario";
						GrupoReporte.ALista[10] = "Caja";
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoInforme();
						GrupoReporte.ALista = new string[0];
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
				case "Bancos":
					{
						switch (Pnivel.CboNivel.Text)
						{
							case "Banco":
								{
									Pnivel.Combo.Tabla = "TblBancos";
									Pnivel.Combo.LblNombre.Text = "TblForPagos.StrBanco";
									break;
								}
							case "Detalle":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblForPagos.StrDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "": { break; }
							default: { break; }
						}
						break;
					}
				case "Pagos":
					{
						switch (Pnivel.CboNivel.Text)
						{
							case "Transaccion":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTransaccion";
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "TrPago":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTipoRecibo";
									break;
								}
							case "Pago":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntRecibo";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Tercero":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
									break;
								}
							case "TerceroDet":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTercerosDet.StrIdTercero";
									break;
								}
							case "Vendedor":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									// Pnivel.Combo.LblNombre.Text = "TblTerceros.StrVendedor"
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrDVendedor";
									break;
								}
							case "Grupo":
								{
									Pnivel.Combo.Tabla = "TblGrupos";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrGrupo";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblTerceros.StrSucursal";
									break;
								}
							case "Tipo":
								{
									Pnivel.Combo.Tabla = "TblTipos";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota";
									break;
								}
							case "Cuota":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Concepto":
								{
									Pnivel.Combo.Tabla = "TblConceptosPago";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrConcepto";
									break;
								}
							default: { break; }
						}
						break;
					}
				case "Pagos Banco":
					{
						switch (Pnivel.CboNivel.Text)
						{
							case "TrPago":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntTipoRecibo";
									break;
								}
							case "Pago":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntRecibo";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Tercero":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
									break;
								}
							case "Vendedor":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
									break;
								}
							case "Banco":
								{
									Pnivel.Combo.Tabla = "TblBancos";
									Pnivel.Combo.LblNombre.Text = "TblBancos.StrIdBanco";
									break;
								}
							case "FPago":
								{
									Pnivel.Combo.Tabla = "TblFormasdepago";
									Pnivel.Combo.LblNombre.Text = "TblFormasdepago.IntIdFormaPago";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal";
									break;
								}
							case "Detalle":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblForPagos.StrDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblForPagos.StrDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Fecha":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocPagos.DatFecha";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Usuario":
								{
									Pnivel.Combo.Tabla = "TblUsuarios";
									Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario";
									break;
								}
							case "Caja":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntCaja";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "": { break; }
							default: { break; }
						}
						break;
					}

				default:
					{
						//AMTR Cl_FuncionesForms.NoInforme();
						break;
					}
			}
		}

		public void EvaluarListas(GruposReporte PGruponivel, string StrExpresadoEn)
		{
			IntExpresado = 1;
			switch (StrExpresadoEn)
			{
				case "Miles": { IntExpresado = 1000; break; }
				case "Millones": { IntExpresado = 1000000; break; }
			}

			EvaluarCampos(ref PGruponivel);
		}

		private void EvaluarCampos(ref GruposReporte PGrupoReporte)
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
							var switchExpr = nombre_informe;
							switch (switchExpr)
							{
								case "Pagos":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
													PDocumento.BolRelacion = true;
													PTransaccion.BolRelacion = true;
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.IntDocumento ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblDocumentos.DatFecha ";
													PGrupoReporte.ACampos[j].StrCampo2 = " TblDocumentos.DatVencimiento";
													PDocumento.BolRelacion = true;
													break;
												}
											case "TrPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones_P.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones_P.StrDescripcion ";
													// PDocumento.BolRelacion = True
													PTrPago.BolRelacion = true;
													break;
												}
											case "Pago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDetallePagos.IntTipoRecibo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDetallePagos.IntRecibo ";
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocPagos.IntTipoRecibo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocPagos.IntRecibo ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblDocPagos.DatFecha ";
													PGrupoReporte.ACampos[j].StrCampo2 = " TblDocPagos.DatFechaPago";
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													PSucursal.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													PTercero.BolRelacion = true;
													break;
												}
											case "TerceroDet":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTercerosDet.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTercerosDet.StrNombre ";
													PTerceroDet.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
													RelVendedor.BolRelacion = true;
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
													PGrupo.BolRelacion = true;
													break;
												}
											case "Tipo":
											case "Cuota":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDetallePagos.StrGrupo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDetallePagos.IntCuota ";
													break;
												}
											case "Concepto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblConceptosPago_1.StrIdConceptoPago ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblConceptosPago_1.StrDescripcion ";
													PConcepto.BolRelacion = true;
													break;
												}
											case "Usuario":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblUsuarios.StrIdUsuario ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblUsuarios.StrNombre ";
													RelUsuario.BolRelacion = true;
													break;
												}
											default:
												{
													//AMTR PGrupoReporte.AGrupoRep[j].Campo = PGrupoReporte.AGrupoRep[j].Campo;
													break;
												}
										}
										break;
									}
								case "Pagos Banco":
									{
										switch (PGrupoReporte.AGrupoRep[j].Campo)
										{
											case "TrPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones_P.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones_P.StrDescripcion ";
													PTrPago.BolRelacion = true;
													break;
												}
											case "Pago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocPagos.IntTipoRecibo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocPagos.IntRecibo ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblDocPagos.DatFecha ";
													PGrupoReporte.ACampos[j].StrCampo2 = " TblDocPagos.DatFechaPago";
													PGrupoReporte.ACampos[j].StrCampo3 = " TblForPagos.StrDocumento ";
													PGrupoReporte.ACampos[j].StrCampo4 = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampo5 = " TblTerceros.StrNombre ";
													PTercero.BolRelacion = true;
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													PSucursal.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
													PTercero.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
													RelVendedor.BolRelacion = true;
													break;
												}
											case "Banco":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblBancos.StrIdBanco ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblBancos.StrDescripcion ";
													PBanco1.BolRelacion = true;
													break;
												}
											case "FPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblFormasdepago.IntIdFormaPago ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblFormasdepago.StrDescripcion ";
													PFPago.BolRelacion = true;
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblForPagos.IntTipoRecibo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblForPagos.StrDocumento ";
													break;
												}
											case "Fecha":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocPagos.IntTipoRecibo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocPagos.DatFecha ";
													break;
												}
											case "Usuario":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblUsuarios.StrIdUsuario ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblUsuarios.StrNombre ";
													RelUsuario.BolRelacion = true;
													break;
												}
											case "Caja":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocPagos.IntCaja ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocPagos.IntCaja ";
													break;
												}
											case "": { break; }
											default:
												{
													//AMTR PGrupoReporte.AGrupoRep[j].Campo = PGrupoReporte.AGrupoRep[j].Campo;
													break;
												}
										}
										break;
									}
								default: { break; }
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
			if (PTransaccion.BolRelacion)
				Strsql = Strsql + PTransaccion.StrRelacion;
			if (PTrPago.BolRelacion)
				Strsql = Strsql + PTrPago.StrRelacion;
			if (PTercero.BolRelacion)
				Strsql = Strsql + PTercero.StrRelacion;
			if (PTerceroDet.BolRelacion)
				Strsql = Strsql + PTerceroDet.StrRelacion;
			if (PDocumento.BolRelacion)
				Strsql = Strsql + PDocumento.StrRelacion;
			if (PConcepto.BolRelacion)
				Strsql = Strsql + PConcepto.StrRelacion;
			if (PSucursal.BolRelacion)
				Strsql = Strsql + PSucursal.StrRelacion;
			if (RelVendedor.BolRelacion)
				Strsql = Strsql + RelVendedor.StrRelacion;
			if (RelUsuario.BolRelacion)
				Strsql = Strsql + RelUsuario.StrRelacion;
			if (PBanco1.BolRelacion)
				Strsql = Strsql + PBanco1.StrRelacion;
			if (PFPago.BolRelacion)
				Strsql = Strsql + PFPago.StrRelacion;
			if (PGrupo.BolRelacion)
				Strsql = Strsql + PGrupo.StrRelacion;
			if (PTipo.BolRelacion)
				Strsql = Strsql + PTipo.StrRelacion;
			if (PDocRef.BolRelacion)
				Strsql = Strsql + PDocRef.StrRelacion;
			if (PCiudad.BolRelacion)
				Strsql = Strsql + PCiudad.StrRelacion;
			if (PDetPago.BolRelacion)
				Strsql = Strsql + PDetPago.StrRelacion;
			if (PConPago.BolRelacion)
				Strsql = Strsql + PConPago.StrRelacion;
			if (PDocPago.BolRelacion)
				Strsql = Strsql + PDocPago.StrRelacion;

			return Strsql;
		}

		private void QuitaRelaciones()
		{
			PTransaccion.BolRelacion = false;
			PTrPago.BolRelacion = false;
			PTercero.BolRelacion = false;
			PTerceroDet.BolRelacion = false;
			PDocumento.BolRelacion = false;
			PDocPago.BolRelacion = false;
			PDetPago.BolRelacion = false;
			PConPago.BolRelacion = false;
			PConcepto.BolRelacion = false;
			PSucursal.BolRelacion = false;
			RelVendedor.BolRelacion = false;
			RelUsuario.BolRelacion = false;
			PBanco1.BolRelacion = false;
			PFPago.BolRelacion = false;
			PGrupo.BolRelacion = false;
			PTipo.BolRelacion = false;
			PDocRef.BolRelacion = false;
			PCiudad.BolRelacion = false;
		}

		private void SetRelaciones()
		{
			PTercero.StrRelacion = "  INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero " + Environment.NewLine;
			PCiudad.StrRelacion = " INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " + Environment.NewLine;
			RelUsuario.StrRelacion = "LEFT JOIN TblUsuarios ON TblDocPagos.StrUsuarioGra = TblUsuarios.StrIdUsuario" + Environment.NewLine;

			switch (nombre_informe)
			{
				case "Pagos":
					{
						PSucursal.StrRelacion = " INNER JOIN TblSucursales ON  TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa And TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal " + Environment.NewLine;
						RelVendedor.StrRelacion = " INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor " + Environment.NewLine;
						PTerceroDet.StrRelacion = "  INNER JOIN TblTerceros ON TblDetallePagos.StrTercero = TblTerceros.StrIdTercero " + Environment.NewLine;
						PDocumento.StrRelacion = " lEFT JOIN TblDocumentos ON (TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento)" + Environment.NewLine;
						PConcepto.StrRelacion = "  INNER JOIN TblConceptosPago as TblConceptosPago_1 ON TblDetallePagos.StrConcepto = TblConceptosPago_1.StrIdConceptoPago " + Environment.NewLine;
						PTransaccion.StrRelacion = " LEFT JOIN TblTransacciones ON TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDetallePagos.IntTransaccion = TblTransacciones.IntIdTransaccion " + Environment.NewLine;
						PTrPago.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDocPagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion " + Environment.NewLine;
						PGrupo.StrRelacion = " Left JOIN TblGrupos ON TblDetallePagos.StrGrupo = TblGrupos.StrIdGrupo ";
						PTipo.StrRelacion = " Left JOIN TblTipos ON DetallePagos.IntCuota = TblTipos.StrIdTipo ";
						break;
					}
				case "Pagos Banco":
					{
						PSucursal.StrRelacion = " INNER JOIN TblSucursales ON   TblTerceros.StrSucursal = TblSucursales.StrIdSucursal " + Environment.NewLine;
						RelVendedor.StrRelacion = " INNER JOIN TblVendedores ON TblTerceros.StrVendedor = TblVendedores.StrIdVendedor " + Environment.NewLine;
						PBanco1.StrRelacion = " INNER JOIN TblBancos ON TblForPagos.StrBanco = TblBancos.StrIdBanco " + Environment.NewLine;
						PFPago.StrRelacion = " INNER JOIN TblFormasdepago ON TblForPagos.IntForPago = TblFormasdepago.intIdFormaPago " + Environment.NewLine;
						PTrPago.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDocPagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion " + Environment.NewLine;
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
				//Bancos
				case "23104151":
					result = new { ListaFiltros = ListaCamposBancos(), ListaCamposDefecto = ListaCamposDefectoBancos() };
					break;
				//Pagos Banco
				case "23104152":
					result = new { ListaFiltros = ListaCamposPagosBanco(), ListaCamposDefecto = ListaCamposDefectoPagosBanco() };
					break;
			}
			return result;
		}

		#endregion

	}
}
