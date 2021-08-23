using DevExpress.XtraReports.UI;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ICartera
	{
		public Ctrl_ICartera(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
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

		private Relaciones RelTercero;
		private Relaciones RelTerParametro1;
		private Relaciones RelTerParametro2;
		private Relaciones RelTerParametro3;
		private Relaciones RelTerParametro4;
		private Relaciones RelTerParametro5;
		private Relaciones RelTipoTercero;
		private Relaciones RelEstado;
		private Relaciones RelTerceroDet;
		private Relaciones RelTerceroAux;
		private Relaciones RelContactos;
		private Relaciones RelContactosCargo;
		private Relaciones RelConcepto;
		private Relaciones PSucursal;
		private Relaciones RelCcosto;
		private Relaciones RSubCCosto;
		public Relaciones RelTransaccion;
		private Relaciones RelTrPago;
		private Relaciones RelVendedor;
		private Relaciones RelSupervisor;
		private Relaciones RelVendedorTer;
		private Relaciones RelVendedorTerDet;
		private Relaciones RelRecaudador;
		private Relaciones RelDependencia;
		private Relaciones RelDependenciaP;
		private Relaciones RelDocParametro1;
		private Relaciones RelCiudadDep;
		private Relaciones RelGrupo;
		private Relaciones RelReferencia;
		private Relaciones RelInmueble;
		private Relaciones RelTipo;
		private Relaciones RelTipoCartera;
		private Relaciones RelFPago;
		private Relaciones RelBanco;
		private Relaciones RelDocumento;
		private Relaciones RelDocPago;
		private Relaciones RelDetPago;
		private Relaciones RelConPago;
		private Relaciones RelCuota;
		private Relaciones RelZona;
		private Relaciones RelZonaDep;
		private Relaciones RelSector;
		private Relaciones RelCiudad;
		private Relaciones RelGestion;
		private Relaciones RelMoneda;
		public double TotalCuadre = 0;
		// Dim RelCuota1 As Relaciones
		public string TituloMensajeEmail;
		public string CuerpoMensaje;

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
					//Acta Reembolso
					case "23104128":
						{
							//ImprimirActaReembolso(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Cartera x Edades
					case "23104121":
						{
							ImprimirCarteraXEdades("", 1, ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					//Cartera x Tipo
					case "23104122":
						{
							//ImprimirCarteraXTipo(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Extracto
					case "23104123":
						{
							// ImprimirExtracto(Forma.GrupoReporte, Fuente, Tamano)
							//ImprimirCarteraXEdades("", Forma.GrupoReporte, Fuente, Tamano, 2, 0, false, false, 0);
							break;
						}
					//Pagos
					case "23104124":
						{
							ImprimirPagos(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					//Pago Documento
					case "23104129":
						{
							//ImprimirPagoDocumentos(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//PagosDet
					case "23104125":
						{
							ImprimirPagosDet(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					//Pagos Combinados
					case "23104126":
						{
							//ImprimirQryPAgos(Forma.GrupoReporte, Fuente, Tamano);
							break;
						}
					//Movimiento
					case "23104127":
						{
							//ImprimirMovimiento(Forma.GrupoReporte, Fuente, Tamano, 1);
							break;
						}
					default:
						{
							//AMTR Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text);
							break;
						}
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
			// ReDim Forma.GrupoReporte.AOrden1(1)
			// Forma.GrupoReporte.AOrden1(0) = "Codigo"
			// Forma.GrupoReporte.AOrden1(1) = "Descripcion"
			switch (Pinforme)
			{
				case "Acta Reembolso":
					{
						GrupoReporte.ALista = new string[1];
						//GrupoReporte.ALista[0] =Cl_VariablesGlobales.DocParametro1;
						break;
					}
				case "Cartera x Edades":
				case "Cartera x Tipo":
				case "Extracto":
				case "Movimiento":
					{
						GrupoReporte.ALista = new string[38];
						GrupoReporte.ALista[0] = "CCosto";
						GrupoReporte.ALista[1] = "Ciudad";
						GrupoReporte.ALista[2] = "CiudadDep";
						GrupoReporte.ALista[3] = "Cuota";
						GrupoReporte.ALista[4] = "Dependencia";
						GrupoReporte.ALista[5] = "DependenciaD";
						GrupoReporte.ALista[6] = "Documento";
						GrupoReporte.ALista[7] = "DocRef";
						GrupoReporte.ALista[8] = "Estado";
						GrupoReporte.ALista[9] = "Gestion";
						GrupoReporte.ALista[10] = "Grupo";
						GrupoReporte.ALista[11] = "Inmueble";
						GrupoReporte.ALista[12] = "Moneda";
						GrupoReporte.ALista[13] = "Pago";
						GrupoReporte.ALista[14] = "Referencia";
						GrupoReporte.ALista[15] = "Referencia1";
						GrupoReporte.ALista[16] = "Referencia2";
						GrupoReporte.ALista[17] = "Referencia3";
						GrupoReporte.ALista[18] = "Sector";
						GrupoReporte.ALista[19] = "Sucursal";
						GrupoReporte.ALista[20] = "SubCCosto";
						GrupoReporte.ALista[21] = "Supervisor";
						GrupoReporte.ALista[22] = "Tipo";
						GrupoReporte.ALista[23] = "TipoCartera";
						GrupoReporte.ALista[24] = "TipoTercero";
						GrupoReporte.ALista[25] = "Transaccion";
						GrupoReporte.ALista[26] = "Tercero";
						GrupoReporte.ALista[27] = "TerceroAux";
						GrupoReporte.ALista[28] = "TerceroD";
						GrupoReporte.ALista[29] = "Vendedor";
						GrupoReporte.ALista[30] = "Zona";
						GrupoReporte.ALista[31] = "ZonaDep";
						//GrupoReporte.ALista[32] =Cl_VariablesGlobales.TerParametro1;
						//GrupoReporte.ALista[33] =Cl_VariablesGlobales.TerParametro2;
						//GrupoReporte.ALista[34] =Cl_VariablesGlobales.TerParametro3;
						//GrupoReporte.ALista[35] =Cl_VariablesGlobales.TerParametro4;
						//GrupoReporte.ALista[36] =Cl_VariablesGlobales.TerParametro5;
						//GrupoReporte.ALista[37] =Cl_VariablesGlobales.DocParametro1;
						break;
					}
				case "Pagos":
				case "PagosDet":
				case "Pago Documento":
					{
						GrupoReporte.ALista = new string[28];
						GrupoReporte.ALista[0] = "Ciudad";
						GrupoReporte.ALista[1] = "Concepto";
						GrupoReporte.ALista[2] = "Cuota";
						GrupoReporte.ALista[3] = "Dependencia";
						GrupoReporte.ALista[4] = "DependenciaP";
						GrupoReporte.ALista[5] = "Documento";
						GrupoReporte.ALista[6] = "DocRef";
						GrupoReporte.ALista[7] = "DocRefPago";
						GrupoReporte.ALista[8] = "Fecha";
						GrupoReporte.ALista[9] = "Fecha Pago";
						GrupoReporte.ALista[10] = "Grupo";
						GrupoReporte.ALista[11] = "Imprimir";
						GrupoReporte.ALista[12] = "Inmueble";
						GrupoReporte.ALista[13] = "Pago";
						GrupoReporte.ALista[14] = "Referencia";
						GrupoReporte.ALista[15] = "Sector";
						GrupoReporte.ALista[16] = "Sucursal";
						GrupoReporte.ALista[17] = "Tercero";
						GrupoReporte.ALista[18] = "TerceroD";
						GrupoReporte.ALista[19] = "TerceroDet";
						GrupoReporte.ALista[20] = "TerceroAux";
						GrupoReporte.ALista[21] = "Tipo";
						GrupoReporte.ALista[22] = "Transaccion";
						GrupoReporte.ALista[23] = "TrPago";
						GrupoReporte.ALista[24] = "Vendedor";
						GrupoReporte.ALista[25] = "VendedorTer";
						GrupoReporte.ALista[26] = "VendedorTerDet";
						GrupoReporte.ALista[27] = "Recaudador";
						break;
					}
				case "Pagos Combinados":
					{
						GrupoReporte.ALista = new string[8];
						GrupoReporte.ALista[0] = "Transaccion";
						GrupoReporte.ALista[1] = "Documento";
						GrupoReporte.ALista[2] = "TrPago";
						GrupoReporte.ALista[3] = "Pago";
						GrupoReporte.ALista[4] = "PagoTer";
						GrupoReporte.ALista[5] = "Tercero";
						GrupoReporte.ALista[6] = "FPago";
						GrupoReporte.ALista[7] = "Banco";
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoInforme();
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
				case "Acta Reembolso":
					{
						switch (Pnivel.CboNivel.Text)
						{
							/*AMTR case Cl_VariablesGlobales.DocParametro1:
								{
									Pnivel.Combo.Tabla = "TblDocParametro1";
									Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo";
									break;
								}*/
							default:
								{
									//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
									break;
								}
						}
						break;
					}
				case "Cartera x Edades":
				case "Cartera x Tipo":
				case "Extracto":
				case "Movimiento":
					{
						//Pnivel.CboOrdenC.Properties.Items.Add("Saldo");
						//Pnivel.CboOrdenC.Properties.Items.Add("Edad");
						switch (Pnivel.CboNivel.Text)
						{
							case "CCosto":
								{
									Pnivel.Combo.Tabla = "TblCCosto";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto";
									break;
								}
							case "Ciudad":
								{
									Pnivel.Combo.Tabla = "TblCiudades";
									Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad";
									break;
								}
							case "CiudadDep":
								{
									Pnivel.Combo.Tabla = "TblCiudades";
									Pnivel.Combo.LblNombre.Text = "TblCiudadesDep.StrIdCiudad";
									break;
								}
							case "Cuota":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblCartera.IntCuota";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Dependencia":
							case "DependenciaD":
								{
									Pnivel.Combo.Tabla = "TblDependencias";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado";
									break;
								}
							case "Documento":
							case "DocumentoP":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblCartera.IntDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "DocRef":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Estado":
								{
									Pnivel.Combo.Tabla = "TblEstados";
									Pnivel.Combo.LblNombre.Text = "TblEstados.IntIdEstado";
									break;
								}
							case "Grupo":
								{
									Pnivel.Combo.Tabla = "TblGrupos";
									Pnivel.Combo.LblNombre.Text = "TblCartera.StrGrupo";
									break;
								}
							case "Gestion":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocumentosGestion.StrDetalle";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Inmueble":
								{
									Pnivel.Combo.Tabla = "TblLocales";
									Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal";
									break;
								}
							case "Moneda":
								{
									Pnivel.Combo.Tabla = "TblMonedas";
									Pnivel.Combo.LblNombre.Text = "TblMonedas.StrIdMoneda";
									break;
								}
							case "Pago":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Referencia":
								{
									Pnivel.Combo.Tabla = "TblReferencias";
									Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia";
									break;
								}
							case "Referencia1":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia1";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Referencia2":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia2";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Referencia3":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia3";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Sector":
								{
									Pnivel.Combo.Tabla = "TblSectores";
									Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal";
									break;
								}
							case "SubCCosto":
								{
									Pnivel.Combo.Tabla = "TblSubCCosto";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto";
									break;
								}
							case "Tercero":
							case "TerceroD":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero";
									break;
								}
							case "TerceroAux":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero";
									break;
								}
							case "Tipo":
								{
									Pnivel.Combo.Tabla = "TblTipos";
									Pnivel.Combo.LblNombre.Text = "TblCartera.IntCuota";
									break;
								}
							case "TipoCartera":
								{
									Pnivel.Combo.Tabla = "TblTiposCartera";
									Pnivel.Combo.LblNombre.Text = "TblTiposCartera.StrIdTipoCartera";
									break;
								}
							case "TipoTercero":
								{
									Pnivel.Combo.Tabla = "TblTiposTercero";
									Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero";
									break;
								}
							case "Transaccion":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblCartera.IntTransaccion";
									break;
								}
							case "Vendedor":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
									break;
								}
							case "Zona":
								{
									Pnivel.Combo.Tabla = "TblZonas";
									Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona";
									break;
								}
							case "ZonaDep":
								{
									Pnivel.Combo.Tabla = "TblZonas";
									Pnivel.Combo.LblNombre.Text = "TblZonasDep.StrIdZona";
									break;
								}
							/*AMTR case Cl_VariablesGlobales.TerParametro1:
								{
									Pnivel.Combo.Tabla = "TblTerParametro1";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro";
									break;
								}
							case Cl_VariablesGlobales.TerParametro2:
								{
									Pnivel.Combo.Tabla = "TblTerParametro2";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro";
									break;
								}
							case Cl_VariablesGlobales.TerParametro3:
								{
									Pnivel.Combo.Tabla = "TblTerParametro3";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro3.StrIdParametro";
									break;
								}
							case Cl_VariablesGlobales.TerParametro4:
								{
									Pnivel.Combo.Tabla = "TblTerParametro4";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro4.StrIdParametro";
									break;
								}
							case Cl_VariablesGlobales.TerParametro5:
								{
									Pnivel.Combo.Tabla = "TblTerParametro5";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro5.StrIdParametro";
									break;
								}
							case Cl_VariablesGlobales.DocParametro1:
								{
									Pnivel.Combo.Tabla = "TblDocParametro1";
									Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo";
									break;
								}*/
							case "": { break; }
							default:
								{
									//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
									break;
								}
						}

						break;
					}
				case "Pagos":
				case "PagosDet":
				case "Pago Documento":
					{
						//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Total");
						//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Fecha");
						switch (Pnivel.CboNivel.Text)
						{
							case "Ciudad":
								{
									Pnivel.Combo.Tabla = "TblCiudades";
									Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad";
									break;
								}
							case "Concepto":
								{
									Pnivel.Combo.Tabla = "TblConceptosPago";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrConcepto";
									break;
								}
							case "Cuota":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Dependencia":
								{
									Pnivel.Combo.Tabla = "TblDependencias";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado";
									break;
								}
							case "DependenciaP":
								{
									Pnivel.Combo.Tabla = "TblDependencias";
									Pnivel.Combo.LblNombre.Text = "TblDocPagos.IntVinculado";
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocumento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "DocRef":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "DocRefPago":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntDocRef";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Fecha":
								{
									Pnivel.Combo.Tabla = "";
									// Pnivel.Combo.LblNombre.Text = "TblDocPagos.DatFecha"
									Pnivel.Combo.LblNombre.Text = "cast(left(TblDocPagos.DatFecha,11) as datetime)";
									break;
								}
							case "Fecha Pago":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "cast(left(TblDocPagos.DatFechaPago,11) as datetime)";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Grupo":
								{
									Pnivel.Combo.Tabla = "TblGrupos";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.StrGrupo";
									break;
								}
							case "Imprimir":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDocPagos.Impresiones";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Inmueble":
								{
									Pnivel.Combo.Tabla = "TblLocales";
									Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal";
									break;
								}
							case "Pago":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntRecibo";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Recaudador":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									Pnivel.Combo.LblNombre.Text = "TblRecaudador.StrIdVendedor";
									break;
								}
							case "Referencia":
								{
									Pnivel.Combo.Tabla = "TblReferencias";
									Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia";
									break;
								}
							case "Sector":
								{
									Pnivel.Combo.Tabla = "TblSectores";
									Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector";
									break;
								}
							case "Sucursal":
								{
									Pnivel.Combo.Tabla = "TblSucursales";
									Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal";
									break;
								}
							case "Tercero":
							case "TerceroD":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero";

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
							case "TerceroAux":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero";
									break;
								}
							case "Tipo":
								{
									Pnivel.Combo.Tabla = "TblTipos";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntCuota";
									break;
								}
							case "Transaccion":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTransaccion";
									break;
								}
							case "TrPago":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "TblDetallePagos.IntTipoRecibo";
									break;
								}
							case "Vendedor":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
									break;
								}
							case "VendedorTer":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									Pnivel.Combo.LblNombre.Text = "TblVendedoresTer.StrIdVendedor";
									break;
								}
							case "VendedorTerDet":
								{
									Pnivel.Combo.Tabla = "TblVendedores";
									Pnivel.Combo.LblNombre.Text = "TblVendedoresTerDet.StrIdVendedor";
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
				case "Pagos Combinados":
					{
						switch (Pnivel.CboNivel.Text)
						{
							case "Transaccion":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "QryPagos.Transaccion";
									break;
								}
							case "Documento":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "QryPagos.Documento";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "TrPago":
								{
									Pnivel.Combo.Tabla = "TblTransacciones";
									Pnivel.Combo.LblNombre.Text = "QryPagos.TrPago";
									break;
								}
							case "Pago":
							case "PagoTer":
								{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "QryPagos.DocPago";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "Tercero":
								{
									Pnivel.Combo.Tabla = "TblTerceros";
									Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
									break;
								}
							case "Fecha":
								{
									Pnivel.Combo.Tabla = "";
									// Pnivel.Combo.LblNombre.Text = "TblDocPagos.DatFecha"
									Pnivel.Combo.LblNombre.Text = "cast(left(TblDocPagos.DatFecha,11) as datetime)";
									//AMTR Pnivel.Combo.CboDatos.Visible = false;
									break;
								}
							case "FPago":
								{
									Pnivel.Combo.Tabla = "TblFormasdepago";
									Pnivel.Combo.LblNombre.Text = "QryPagos.ForPago";
									break;
								}
							case "Banco":
								{
									Pnivel.Combo.Tabla = "TblBancos";
									Pnivel.Combo.LblNombre.Text = "QryPagos.Banco";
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
						//AMTR Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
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
			EvaluarCampos(ref PGrupoNivel, condicion_reporte);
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
							var switchExpr = nombre_informe;
							switch (switchExpr)
							{
								case "Acta Reembolso":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											/*AMTRcase Cl_VariablesGlobales.DocParametro1:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocParametro1.StrIdCodigo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocParametro1.StrDescripcion" + Environment.NewLine;
													break;
												}*/
										}
										break;
									}
								case "Cartera x Edades":
								case "Cartera x Tipo":
								case "Extracto":
								case "Movimiento":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "CCosto":
												{
													RelCcosto.BolRelacion = true;
													PGrupoReporte.ACampos[j].StrCampoC = "TblCCosto.StrIdCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblCCosto.StrDescripcion ";
													break;
												}
											case "Ciudad":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblCiudades.StrIdCiudad" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblCiudades.StrDescripcion" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													RelCiudad.BolRelacion = true;
													break;
												}
											case "CiudadDep":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblCiudadesDep.StrIdCiudad" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblCiudadesDep.StrDescripcion" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													RelDependencia.BolRelacion = true;
													RelCiudadDep.BolRelacion = true;
													break;
												}
											case "Cuota":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblCartera.StrGrupo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "cast(TblCartera.IntCuota as Int)" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblCartera.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblCartera.DatVencimiento" + Environment.NewLine;
													break;
												}
											case "Dependencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVinculados.IntIdVinculado" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVinculados.StrNombre" + Environment.NewLine;
													RelDependencia.BolRelacion = true;
													break;
												}
											case "DependenciaD":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVinculados.IntIdVinculado" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVinculados.StrNombre" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblVinculados.StrContacto";
													PGrupoReporte.ACampos[j].StrCampo2 = "TblVinculados.StrDireccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "TblVinculados.StrTelefono" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo6 = "TblVinculados.IntCupo";
													RelDependencia.BolRelacion = true;
													break;
												}
											case "DocRef":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntDocRef" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocRef" + Environment.NewLine;
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.DatVencimiento" + Environment.NewLine;
													// .StrCampo3 = "TblDocumentos.IntDocRef" & vbCrLf
													switch (condicion_reporte.Combo1)
													{
														case "Valor":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblDocumentos.IntTotal";
																break;
															}
														case "Doc Ref":
															{
																PGrupoReporte.ACampos[j].StrCampo3 = " TblDocumentos.IntDocRef";
																break;
															}
													}
													break;
												}
											case "DocumentoP":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.DatVencimiento" + Environment.NewLine;
													// .StrCampo3 = " TblCartera.StrPrefijo"
													RelDocPago.BolRelacion = true;
													RelDetPago.BolRelacion = true;
													RelConPago.BolRelacion = true;
													break;
												}
											case "Estado":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblEstados.IntIdEstado" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblEstados.StrDescripcion" + Environment.NewLine;
													RelEstado.BolRelacion = true;
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblGrupos.StrIdGrupo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblGrupos.StrDescripcion" + Environment.NewLine;
													RelGrupo.BolRelacion = true;
													break;
												}
											case "Gestion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentosGestion.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentosGestion.Strusuario" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentosGestion.StrDetalle" + Environment.NewLine;
													RelGestion.BolRelacion = true;
													break;
												}
											case "Inmueble":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLocales.StrIdLocal" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblLocales.StrDescripcion" + Environment.NewLine;
													RelInmueble.BolRelacion = true;
													break;
												}
											case "Moneda":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblMonedas.StrIdMoneda" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblMonedas.StrDescripcion" + Environment.NewLine;
													RelMoneda.BolRelacion = true;
													break;
												}
											case "Pago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDetallePagos.IntTipoRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDetallePagos.IntRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocPagos.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDetallePagos.IntPago" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "tblConceptosPago.StrDescripcion" + Environment.NewLine;
													RelDocPago.BolRelacion = true;
													RelDetPago.BolRelacion = true;
													RelConPago.BolRelacion = true;
													break;
												}
											case "Referencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblReferencias.StrIdReferencia" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblReferencias.StrDescripcion" + Environment.NewLine;
													RelReferencia.BolRelacion = true;
													break;
												}
											case "Referencia1":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.StrReferencia1" + Environment.NewLine;
													break;
												}
											case "Referencia2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.StrReferencia2" + Environment.NewLine;
													break;
												}
											case "Referencia3":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.StrReferencia3" + Environment.NewLine;
													break;
												}
											case "Sector":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSectores.StrIdSector" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblSectores.StrDescripcion" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													// PCiudad.BolRelacion = True
													RelSector.BolRelacion = true;
													break;
												}
											case "SubCCosto":
												{
													RSubCCosto.BolRelacion = true;
													PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
													break;
												}
											case "Sucursal":
												{
													PSucursal.BolRelacion = true;
													PGrupoReporte.ACampos[j].StrCampoC = "TblSucursales.StrIdSucursal" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblSucursales.StrDescripcion" + Environment.NewLine;
													break;
												}
											case "Supervisor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSupervisores.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblSupervisores.StrNombre" + Environment.NewLine;
													RelVendedor.BolRelacion = true;
													RelSupervisor.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre" + Environment.NewLine;
													if (condicion_reporte.Filtro4)
														PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombreComercial" + Environment.NewLine;

													RelTercero.BolRelacion = true;
													break;
												}
											case "TerceroD":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblTerceros.StrContactoCartera" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblContactos.StrApellidos + ' ' + TblContactos.StrNombres" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblTerceros.StrDireccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "TblTerceros.StrTelefono" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo4 = "TblTerceros.StrNombreComercial" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo5 = "TblTerceros.Strcelular" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo6 = "TblTerceros.IntCupo";
													PGrupoReporte.ACampos[j].StrCampo7 = "TblTerceros.IntPlazo";
													RelTercero.BolRelacion = true;
													RelContactosCargo.BolRelacion = true;
													RelContactos.BolRelacion = true;
													break;
												}
											case "TerceroAux":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTercerosAux.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTercerosAux.StrNombre" + Environment.NewLine;
													RelDocumento.BolRelacion = true;
													RelTerceroAux.BolRelacion = true;
													break;
												}
											case "Tipo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTipos.StrIdTipo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTipos.StrDescripcion" + Environment.NewLine;
													RelTipo.BolRelacion = true;
													break;
												}
											case "TipoCartera":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTiposCartera.StrIdTipoCartera" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTiposCartera.StrDescripcion" + Environment.NewLine;
													RelTipoCartera.BolRelacion = true;
													break;
												}
											case "TipoTercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTiposTercero.IntIdTipoTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTiposTercero.StrDescripcion" + Environment.NewLine;
													RelTipoTercero.BolRelacion = true;
													RelTercero.BolRelacion = true;
													break;
												}
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTransacciones.IntIdTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones.StrDescripcion" + Environment.NewLine;
													RelTransaccion.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVendedores.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVendedores.StrNombre" + Environment.NewLine;
													RelVendedor.BolRelacion = true;
													break;
												}
											case "Zona":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblZonas.StrIdZona" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblZonas.StrDescripcion" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													RelCiudad.BolRelacion = true;
													RelZona.BolRelacion = true;
													break;
												}
											case "ZonaDep":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblZonasDep.StrIdZona" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblZonasDep.StrDescripcion" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													RelDependencia.BolRelacion = true;
													RelCiudadDep.BolRelacion = true;
													RelZonaDep.BolRelacion = true;
													break;
												}
											/*AMTR case Cl_VariablesGlobales.TerParametro1:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro1.StrIdParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro1.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelTerParametro1.BolRelacion = true;
													break;
												}
											case Cl_VariablesGlobales.TerParametro2:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro2.StrIdParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro2.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelTerParametro2.BolRelacion = true;
													break;
												}
											case Cl_VariablesGlobales.TerParametro3:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro3.StrIdParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro3.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelTerParametro3.BolRelacion = true;
													break;
												}
											case Cl_VariablesGlobales.TerParametro4:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro4.StrIdParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro4.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelTerParametro4.BolRelacion = true;
													break;
												}
											case Cl_VariablesGlobales.TerParametro5:
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro5.StrIdParametro";
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro5.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelTerParametro5.BolRelacion = true;
													break;
												}
											case Cl_VariablesGlobales.DocParametro1:
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocParametro1.StrIdCodigo";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocParametro1.StrDescripcion ";
													RelDocParametro1.BolRelacion = true;
													break;
												}*/
											case "": { break; }
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
													break;
												}
										}
										break;
									}
								case "Pagos":
								case "PagosDet":
								case "Pago Documento":
									{
										switch (PGrupoReporte.AGrupoRep[j].Campo)
										{
											case "Ciudad":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblCiudades.StrIdCiudad" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblCiudades.StrDescripcion" + Environment.NewLine;
													RelCiudad.BolRelacion = true;
													break;
												}
											case "Concepto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblConceptosPago_1.StrIdConceptoPago" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblConceptosPago_1.StrDescripcion" + Environment.NewLine;
													RelConcepto.BolRelacion = true;
													break;
												}
											case "Cuota":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDetallePagos.StrGrupo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDetallePagos.IntCuota" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "TblDocumentosCuotas.DatVencimiento" + Environment.NewLine;
													RelCuota.BolRelacion = true;
													break;
												}
											case "Dependencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVinculados.IntIdVinculado" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVinculados.StrNombre" + Environment.NewLine;
													RelDependencia.BolRelacion = true;
													RelDocumento.BolRelacion = true;
													break;
												}
											case "DependenciaP":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVinculadosP.IntIdVinculado" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVinculadosP.StrNombre" + Environment.NewLine;
													RelDependenciaP.BolRelacion = true;
													break;
												}
											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.IntDocRef" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "TblDocumentos.DatVencimiento" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo4 = "TblDetallePagos.StrDetalle" + Environment.NewLine;
													RelTransaccion.BolRelacion = true;
													RelDocumento.BolRelacion = true;
													break;
												}
											case "DocRef":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntDocRef" + Environment.NewLine;
													// .StrCampoD = "TblDocumentos.IntDocRef" & vbCrLf
													RelTransaccion.BolRelacion = true;
													RelDocumento.BolRelacion = true;
													break;
												}
											case "DocRefPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDetallePagos.IntDocRef" + Environment.NewLine;
													break;
												}
											case "Fecha":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "cast(left(TblDocPagos.DatFecha,11) as datetime)" + Environment.NewLine;
													break;
												}
											case "Fecha Pago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "cast(left(TblDocPagos.DatFechaPago,11) as datetime)" + Environment.NewLine;
													break;
												}
											case "Grupo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblGrupos.StrIdGrupo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblGrupos.StrDescripcion" + Environment.NewLine;
													RelGrupo.BolRelacion = true;
													break;
												}
											case "Imprimir":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocPagos.Impresiones";
													break;
												}
											case "Inmueble":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLocales.StrIdLocal" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblLocales.StrDescripcion" + Environment.NewLine;
													RelInmueble.BolRelacion = true;
													break;
												}
											case "Pago":
												{
													// .StrCampoC = " TblDetallePagos.IntTipoRecibo "
													// .StrCampoD = " TblDetallePagos.IntRecibo "
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocPagos.IntTipoRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocPagos.IntRecibo" + Environment.NewLine;
													// .StrCampo1 = " TblDetallePagos.IntDocRef "
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocPagos.DatFechaPago" + Environment.NewLine;
													// .StrCampo3 = "TblDocPagos.DatFechaPago" & vbCrLf
													PGrupoReporte.ACampos[j].StrCampo3 = "TblDocumentos.DatVencimiento" + Environment.NewLine;

													RelTrPago.BolRelacion = true;
													RelDocPago.BolRelacion = true;
													RelDocumento.BolRelacion = true;
													break;
												}
											case "Recaudador":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblRecaudador.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblRecaudador.StrNombre" + Environment.NewLine;
													RelRecaudador.BolRelacion = true;
													break;
												}
											case "Referencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblReferencias.StrIdReferencia" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblReferencias.StrDescripcion" + Environment.NewLine;
													RelReferencia.BolRelacion = true;
													break;
												}
											case "Sector":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "Tblsectores.StrIdSector" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "Tblsectores.StrDescripcion" + Environment.NewLine;
													RelSector.BolRelacion = true;
													break;
												}
											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSucursales.StrIdSucursal" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblSucursales.StrDescripcion" + Environment.NewLine;
													PSucursal.BolRelacion = true;
													break;
												}
											case "Supervisor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSupervisores.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblSupervisores.StrNombre" + Environment.NewLine;
													RelDocumento.BolRelacion = true;
													RelVendedor.BolRelacion = true;
													RelSupervisor.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													break;
												}
											case "TerceroD":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblTerceros.StrContactoCartera" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblContactos.StrApellidos + ' ' + TblContactos.StrNombres" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblTerceros.StrDireccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "TblTerceros.StrTelefono" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo4 = "TblTerceros.StrNombreComercial" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo5 = "TblTerceros.Strcelular" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo6 = "TblTerceros.IntCupo";
													PGrupoReporte.ACampos[j].StrCampo7 = "TblTerceros.IntPlazo";
													RelTercero.BolRelacion = true;
													RelContactosCargo.BolRelacion = true;
													RelContactos.BolRelacion = true;
													break;
												}
											case "TerceroDet":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTercerosDet.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTercerosDet.StrNombre" + Environment.NewLine;
													RelTerceroDet.BolRelacion = true;
													break;
												}
											case "TerceroAux":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTercerosAux.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTercerosAux.StrNombre" + Environment.NewLine;
													RelDocumento.BolRelacion = true;
													RelTerceroAux.BolRelacion = true;
													break;
												}
											case "Tipo":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDetallePagos.StrGrupo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDetallePagos.IntCuota" + Environment.NewLine;
													break;
												}
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTransacciones.IntIdTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones.StrDescripcion" + Environment.NewLine;
													// PDocumento.BolRelacion = True
													RelTransaccion.BolRelacion = true;
													break;
												}
											case "TrPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTransacciones_P.IntIdTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones_P.StrDescripcion" + Environment.NewLine;
													// PDocumento.BolRelacion = True
													RelTrPago.BolRelacion = true;
													break;
												}
											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVendedores.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVendedores.StrNombre" + Environment.NewLine;
													RelDocumento.BolRelacion = true;
													RelVendedor.BolRelacion = true;
													break;
												}
											case "VendedorTer":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVendedoresTer.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVendedoresTer.StrNombre" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													RelVendedorTer.BolRelacion = true;
													break;
												}
											case "VendedorTerDet":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVendedoresTerDet.StrIdVendedor" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblVendedoresTerDet.StrNombre" + Environment.NewLine;
													RelTerceroDet.BolRelacion = true;
													RelVendedorTerDet.BolRelacion = true;
													break;
												}
											case "": { break; }
											default:
												{
													//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
													break;
												}
										}
										break;
									}
								case "Pagos Combinados":
									{
										switch (PGrupoReporte.AGrupoRep[j].Campo)
										{
											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTransacciones.IntIdTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones.StrDescripcion" + Environment.NewLine;
													RelTransaccion.BolRelacion = true;
													break;
												}
											case "Documento":
												{
													// .StrCampoC = " QryPagos.TrPago" & vbCrLf
													// .StrCampoD = " QryPagos.DocPago "
													// .StrCampo1 = " QryPagos.Banco"
													// .StrCampo2 = " QryPagos.ForPago"
													// .StrCampo3 = " QryPagos.DocRef"
													// .StrCampo5 = " QryPagos.id"

													PGrupoReporte.ACampos[j].StrCampoC = "QryPagos.Transaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "QryPagos.Documento" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "QryPagos.Concepto" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblConceptosPago.StrIdConcepto" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblConceptosPago.StrDescripcion" + Environment.NewLine;
													// .StrCampo3 = " QryPagos.DocRef"
													// .StrCampo5 = " QryPagos.id"

													RelTransaccion.BolRelacion = true;
													RelDocumento.BolRelacion = true;
													RelConcepto.BolRelacion = true;
													break;
												}
											case "TrPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTransacciones_P.IntIdTransaccion" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones_P.StrDescripcion" + Environment.NewLine;
													// PDocumento.BolRelacion = True
													RelTrPago.BolRelacion = true;
													break;
												}
											case "Pago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocPagos.IntTipoRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocPagos.IntRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocPagos.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocPagos.DatFechaPago" + Environment.NewLine;
													RelTrPago.BolRelacion = true;
													RelDocPago.BolRelacion = true;
													break;
												}
											case "PagoTer":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocPagos.IntTipoRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocPagos.IntRecibo" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocPagos.DatFecha" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo2 = "TblDocPagos.StrTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo3 = "TblTerceros.StrNombre" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo4 = "TblTerceros.StrEntidad" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampo5 = "TblTerceros.StrCuenta" + Environment.NewLine;
													RelTrPago.BolRelacion = true;
													RelDocPago.BolRelacion = true;
													RelTercero.BolRelacion = true;
													break;
												}
											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre" + Environment.NewLine;
													RelTercero.BolRelacion = true;
													break;
												}
											case "Fecha":
												{
													// .StrCampoC = " TblDocPagos.DatFecha "
													PGrupoReporte.ACampos[j].StrCampoC = "cast(left(TblDocPagos.DatFecha,11) as datetime)" + Environment.NewLine;
													// StrCondicion += "And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
													PGrupoReporte.ACampos[j].StrCampoD = "";
													break;
												}
											case "FPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblFormasdepago.IntIdFormaPago" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblFormasdepago.StrDescripcion" + Environment.NewLine;
													RelFPago.BolRelacion = true;
													break;
												}
											case "Banco":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblBancos.StrIdBanco" + Environment.NewLine;
													PGrupoReporte.ACampos[j].StrCampoD = "TblBancos.StrDescripcion" + Environment.NewLine;
													RelBanco.BolRelacion = true;
													break;
												}
											case "": { break; }
											default:
												{
													/*AMTR PGrupoReporte.AGrupoRep[j].Campo = PGrupoReporte.AGrupoRep[j].Campo;
													Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);*/
													break;
												}
										}

										break;
									}

								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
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
			if (RelTransaccion.BolRelacion)
				Strsql += RelTransaccion.StrRelacion + Environment.NewLine;
			if (RelTrPago.BolRelacion)
				Strsql += RelTrPago.StrRelacion + Environment.NewLine;
			if (RelTercero.BolRelacion)
				Strsql += RelTercero.StrRelacion + Environment.NewLine;
			if (RelTipoTercero.BolRelacion)
				Strsql += RelTipoTercero.StrRelacion + Environment.NewLine;
			if (RelTerParametro1.BolRelacion)
				Strsql += RelTerParametro1.StrRelacion + Environment.NewLine;
			if (RelTerParametro2.BolRelacion)
				Strsql += RelTerParametro2.StrRelacion + Environment.NewLine;
			if (RelTerParametro3.BolRelacion)
				Strsql += RelTerParametro3.StrRelacion + Environment.NewLine;
			if (RelTerParametro4.BolRelacion)
				Strsql += RelTerParametro4.StrRelacion + Environment.NewLine;
			if (RelTerParametro5.BolRelacion)
				Strsql += RelTerParametro5.StrRelacion + Environment.NewLine;
			if (RelEstado.BolRelacion)
				Strsql += RelEstado.StrRelacion + Environment.NewLine;
			if (RelDocumento.BolRelacion)
				Strsql += RelDocumento.StrRelacion + Environment.NewLine;
			if (RelTerceroAux.BolRelacion)
				Strsql += RelTerceroAux.StrRelacion + Environment.NewLine;
			if (RelTerceroDet.BolRelacion)
				Strsql += RelTerceroDet.StrRelacion + Environment.NewLine;
			if (RelContactosCargo.BolRelacion)
				Strsql += RelContactosCargo.StrRelacion + Environment.NewLine;
			if (RelContactos.BolRelacion)
				Strsql += RelContactos.StrRelacion + Environment.NewLine;
			if (RelDocParametro1.BolRelacion)
				Strsql += RelDocParametro1.StrRelacion;
			if (RelConcepto.BolRelacion)
				Strsql += RelConcepto.StrRelacion + Environment.NewLine;
			if (PSucursal.BolRelacion)
				Strsql += PSucursal.StrRelacion + Environment.NewLine;
			if (RelCcosto.BolRelacion)
				Strsql += RelCcosto.StrRelacion + Environment.NewLine;
			if (RSubCCosto.BolRelacion)
				Strsql += RSubCCosto.StrRelacion + Environment.NewLine;
			if (RelVendedor.BolRelacion)
				Strsql += RelVendedor.StrRelacion + Environment.NewLine;
			if (RelSupervisor.BolRelacion)
				Strsql += RelSupervisor.StrRelacion + Environment.NewLine;
			if (RelVendedorTer.BolRelacion)
				Strsql += RelVendedorTer.StrRelacion + Environment.NewLine;
			if (RelVendedorTerDet.BolRelacion)
				Strsql += RelVendedorTerDet.StrRelacion + Environment.NewLine;
			if (RelRecaudador.BolRelacion)
				Strsql += RelRecaudador.StrRelacion + Environment.NewLine;
			if (RelDependencia.BolRelacion)
				Strsql += RelDependencia.StrRelacion + Environment.NewLine;
			if (RelDependenciaP.BolRelacion)
				Strsql += RelDependenciaP.StrRelacion + Environment.NewLine;
			if (RelCiudadDep.BolRelacion)
				Strsql += RelCiudadDep.StrRelacion + Environment.NewLine;
			if (RelGrupo.BolRelacion)
				Strsql += RelGrupo.StrRelacion + Environment.NewLine;
			if (RelTipo.BolRelacion)
				Strsql += RelTipo.StrRelacion + Environment.NewLine;
			if (RelTipoCartera.BolRelacion)
				Strsql += RelTipoCartera.StrRelacion + Environment.NewLine;
			if (RelFPago.BolRelacion)
				Strsql += RelFPago.StrRelacion + Environment.NewLine;
			if (RelBanco.BolRelacion)
				Strsql += RelBanco.StrRelacion + Environment.NewLine;
			if (RelCiudad.BolRelacion)
				Strsql += RelCiudad.StrRelacion + Environment.NewLine;
			// If RelCuota1.BolRelacion Then
			// Strsql += RelCuota1.StrRelacion & vbCrLf
			// End If
			if (RelZona.BolRelacion)
				Strsql += RelZona.StrRelacion + Environment.NewLine;
			if (RelZonaDep.BolRelacion)
				Strsql += RelZonaDep.StrRelacion + Environment.NewLine;
			if (RelSector.BolRelacion)
				Strsql += RelSector.StrRelacion + Environment.NewLine;
			if (RelDetPago.BolRelacion)
				Strsql += RelDetPago.StrRelacion + Environment.NewLine;
			if (RelConPago.BolRelacion)
				Strsql += RelConPago.StrRelacion + Environment.NewLine;
			if (RelDocPago.BolRelacion)
				Strsql += RelDocPago.StrRelacion + Environment.NewLine;
			if (RelReferencia.BolRelacion)
				Strsql += RelReferencia.StrRelacion + Environment.NewLine;
			if (RelInmueble.BolRelacion)
				Strsql += RelInmueble.StrRelacion + Environment.NewLine;
			if (RelGestion.BolRelacion)
				Strsql += RelGestion.StrRelacion + Environment.NewLine;
			if (RelMoneda.BolRelacion)
				Strsql += RelMoneda.StrRelacion + Environment.NewLine;
			if (RelCuota.BolRelacion)
				Strsql += RelCuota.StrRelacion + Environment.NewLine;

			return Strsql;
		}

		private void QuitaRelaciones()
		{
			// PTransaccion.BolRelacion = False
			// PTrPago.BolRelacion = False
			// PTercero.BolRelacion = False
			// PTerceroDet.BolRelacion = False
			// PDocumento.BolRelacion = False
			// PDocPago1.BolRelacion = False
			// PDetPago.BolRelacion = False
			// PConPago.BolRelacion = False
			// PConcepto.BolRelacion = False
			// PSucursal.BolRelacion = False
			// PVendedor.BolRelacion = False
			// PVinculado.BolRelacion = False
			// PGrupo.BolRelacion = False
			// PTipo1.BolRelacion = False
			// PFPago.BolRelacion = False
			// PDocRef.BolRelacion = False
			// PCiudad.BolRelacion = False

			RelTransaccion.BolRelacion = false;
			RelTrPago.BolRelacion = false;
			RelTercero.BolRelacion = false;
			RelTipoTercero.BolRelacion = false;
			RelTerParametro1.BolRelacion = false;
			RelTerParametro2.BolRelacion = false;
			RelTerParametro3.BolRelacion = false;
			RelTerParametro4.BolRelacion = false;
			RelTerParametro5.BolRelacion = false;
			RelEstado.BolRelacion = false;
			RelTerceroDet.BolRelacion = false;
			RelTerceroAux.BolRelacion = false;
			RelContactosCargo.BolRelacion = false;
			RelContactos.BolRelacion = false;
			RelDocumento.BolRelacion = false;
			RelDocPago.BolRelacion = false;
			RelDocParametro1.BolRelacion = false;
			RelDetPago.BolRelacion = false;
			RelConPago.BolRelacion = false;
			RelConcepto.BolRelacion = false;
			PSucursal.BolRelacion = false;
			RelCcosto.BolRelacion = false;
			RSubCCosto.BolRelacion = false;
			RelVendedor.BolRelacion = false;
			RelSupervisor.BolRelacion = false;
			RelVendedorTer.BolRelacion = false;
			RelVendedorTerDet.BolRelacion = false;
			RelRecaudador.BolRelacion = false;
			RelDependencia.BolRelacion = false;
			RelDependenciaP.BolRelacion = false;
			RelCiudadDep.BolRelacion = false;
			RelGrupo.BolRelacion = false;
			RelReferencia.BolRelacion = false;
			RelInmueble.BolRelacion = false;
			RelTipo.BolRelacion = false;
			RelTipoCartera.BolRelacion = false;
			RelFPago.BolRelacion = false;
			RelBanco.BolRelacion = false;
			RelCuota.BolRelacion = false;
			RelCiudad.BolRelacion = false;
			// RelCuota1 = Nothing
			RelZona.BolRelacion = false;
			RelZonaDep.BolRelacion = false;
			RelSector.BolRelacion = false;
			RelGestion.BolRelacion = false;
			RelMoneda.BolRelacion = false;
		}

		private void SetRelaciones()
		{
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal " + Environment.NewLine;
			RelCcosto.StrRelacion = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto " + Environment.NewLine;
			RSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto " + Environment.NewLine;
			RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor " + Environment.NewLine;
			RelSupervisor.StrRelacion = "LEFT JOIN TblVendedores as TblSupervisores ON TblVendedores.StrSupervisor = TblSupervisores.StrIdVendedor" + Environment.NewLine;
			RelVendedorTer.StrRelacion = "LEFT JOIN TblVendedores as TblVendedoresTer ON TblTerceros.StrVendedor = TblVendedoresTer.StrIdVendedor " + Environment.NewLine;
			RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " + Environment.NewLine;
			RelZona.StrRelacion = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona " + Environment.NewLine;
			RelSector.StrRelacion = "LEFT JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector " + Environment.NewLine;
			RelEstado.StrRelacion = "LEFT JOIN TblEstados ON TblTerceros.IntTEstado = TblEstados.IntIdEstado" + Environment.NewLine;

			var switchExpr = nombre_informe;
			switch (switchExpr)
			{
				case "Cartera x Edades":
				case "Cartera x Tipo":
				case "Extracto":
				case "Movimiento":
					{

						// PTercero.StrRelacion = " INNER JOIN TblTerceros ON TblCartera.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
						RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						RelContactosCargo.StrRelacion = "LEFT JOIN tblcontactoscargo ON TblTerceros.StrIdTercero = TblContactosCargo.StrTercero and TblContactosCargo.Strcargo = '" + Cl_FuncionesBD.GetEmpresaCampoString("StrCargoCartera", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + "'" + Environment.NewLine;
						RelContactos.StrRelacion = "LEFT JOIN TblContactos ON tblcontactoscargo.StrTercero = TblContactos.StrTercero and tblcontactoscargo.StrContacto = TblContactos.StrIdContacto" + Environment.NewLine;

						RelTipoTercero.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" + Environment.NewLine;
						RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" + Environment.NewLine;
						RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" + Environment.NewLine;
						RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" + Environment.NewLine;
						RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" + Environment.NewLine;
						RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" + Environment.NewLine;
						RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
						RelGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblCartera.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
						RelTipo.StrRelacion = "LEFT JOIN TblTipos ON cast(TblCartera.IntCuota as Varchar) = TblTipos.StrIdTipo" + Environment.NewLine;
						RelTipoCartera.StrRelacion = "LEFT JOIN TblTiposCartera ON TblCartera.StrTipoCartera = TblTiposCartera.StrIdTipoCartera" + Environment.NewLine;
						RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + Environment.NewLine;
						RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" + Environment.NewLine;
						RelDetPago.StrRelacion = "LEFT JOIN TblDetallePagos ON TblCartera.IntEmpresa = TblDetallePagos.IntEmpresa and TblCartera.IntTransaccion = TblDetallePagos.IntTransaccion And TblCartera.IntDocumento = TblDetallePagos.IntDocumento And TblCartera.IntCuota = TblDetallePagos.IntCuota" + Environment.NewLine;
						RelDocPago.StrRelacion = "LEFT JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
						RelConPago.StrRelacion = "LEFT JOIN TblConceptosPago  ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" + Environment.NewLine;
						RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero and TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado" + Environment.NewLine;
						RelCiudadDep.StrRelacion = "LEFT JOIN TblCiudades as TblCiudadesDep ON TblVinculados.StrZona = TblCiudadesDep.StrIdCiudad " + Environment.NewLine;
						RelZonaDep.StrRelacion = "LEFT JOIN TblZonas TblZonasDep  ON TblCiudadesDep.StrZona = TblZonasDep.StrIdZona " + Environment.NewLine;
						RelReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + Environment.NewLine;
						RelGestion.StrRelacion = "LEFT JOIN TblDocumentosGestion ON TblCartera.IntEmpresa = TblDocumentosGestion.IntEmpresa and TblCartera.IntTransaccion = TblDocumentosGestion.IntTransaccion And TblCartera.IntDocumento = TblDocumentosGestion.IntDocumento " + Environment.NewLine;
						RelMoneda.StrRelacion = "LEFT JOIN TblMonedas ON TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda" + Environment.NewLine;
						RelDocParametro1.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo" + Environment.NewLine;
						break;
					}

				case "Pagos":
				case "PagosDet":
				case "Pago Documento":
					{
						RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						RelContactosCargo.StrRelacion = "LEFT JOIN tblcontactoscargo ON TblTerceros.StrIdTercero = TblContactosCargo.StrTercero and TblContactosCargo.Strcargo = '" + Cl_FuncionesBD.GetEmpresaCampoString("StrCargoCartera", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + "'" + Environment.NewLine;
						RelContactos.StrRelacion = "LEFT JOIN TblContactos ON tblcontactoscargo.StrTercero = TblContactos.StrTercero and tblcontactoscargo.StrContacto = TblContactos.StrIdContacto" + Environment.NewLine;
						RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" + Environment.NewLine;
						RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" + Environment.NewLine;
						RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" + Environment.NewLine;
						RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" + Environment.NewLine;
						RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" + Environment.NewLine;
						RelTerceroDet.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosDet ON TblDetallePagos.StrTercero = TblTercerosDet.StrIdTercero" + Environment.NewLine;
						RelVendedorTerDet.StrRelacion = "INNER JOIN TblVendedores as TblVendedoresTerDet ON TblTercerosDet.StrVendedor = TblVendedoresTerDet.StrIdVendedor" + Environment.NewLine;
						RelRecaudador.StrRelacion = "INNER JOIN TblVendedores as TblRecaudador ON TblDocPagos.StrVendedor = TblRecaudador.StrIdVendedor" + Environment.NewLine;
						RelDocumento.StrRelacion = "lEFT JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
						RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + Environment.NewLine;
						RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero and TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado" + Environment.NewLine;
						// RelCuota1.StrRelacion = "lEFT JOIN TblDocumentosCuotas ON TblDetallePagos.IntEmpresa = TblDocumentosCuotas.IntEmpresa and TblDetallePagos.IntTransaccion = TblDocumentosCuotas.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentosCuotas.IntDocumento" & vbCrLf
						RelDependenciaP.StrRelacion = "LEFT JOIN TblVinculados AS TblVinculadosP ON TblDocPagos.StrTercero = TblVinculadosP.StrTercero and TblDocPagos.IntVinculado = TblVinculadosP.IntIdVinculado" + Environment.NewLine;
						// RelCuota1.StrRelacion = "" & vbCrLf


						RelConcepto.StrRelacion = "LEFT JOIN TblConceptosPago as TblConceptosPago_1 ON TblDetallePagos.StrConcepto = TblConceptosPago_1.StrIdConceptoPago" + Environment.NewLine;
						RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDetallePagos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
						// PTrPago1.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDetallePagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion " & vbCrLf
						RelTrPago.StrRelacion = "LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDetallePagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion" + Environment.NewLine;
						RelGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblDetallePagos.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
						RelTipo.StrRelacion = "LEFT JOIN TblTipos ON DetallePagos.IntCuota = TblTipos.StrIdTipo" + Environment.NewLine;
						RelTipoCartera.StrRelacion = "LEFT JOIN TblTiposCartera ON DetallePagos.StrTipoCartera = TblTiposCartera.StrIdTipoCartera" + Environment.NewLine;
						RelReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + Environment.NewLine;
						RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" + Environment.NewLine;
						RelCuota.StrRelacion = "lEFT JOIN TblDocumentosCuotas ON TblDocumentosCuotas.IntEmpresa = TblDetallePagos.IntEmpresa and TblDocumentosCuotas.IntTransaccion = TblDetallePagos.IntTransaccion and  TblDocumentosCuotas.IntDocumento = TblDetallePagos.IntDocumento and TblDocumentosCuotas.IntCuota=TblDetallePagos.IntCuota" + Environment.NewLine;
						break;
					}
				case "Pagos Combinados":
					{
						RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" + Environment.NewLine;
						RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" + Environment.NewLine;
						RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" + Environment.NewLine;
						RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" + Environment.NewLine;
						RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" + Environment.NewLine;
						RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON QryPagos.Empresa = TblTransacciones.IntEmpresa and QryPagos.Transaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
						// PTrPago.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON QryPagos.Empresa = TblTransacciones_P.IntEmpresa and QryPagos.TRPago = TblTransacciones_P.IntIdTransaccion " & vbCrLf
						RelTrPago.StrRelacion = "LEFT JOIN TblTransacciones AS TblTransacciones_P ON QryPagos.Empresa = TblTransacciones_P.IntEmpresa and QryPagos.TRPago = TblTransacciones_P.IntIdTransaccion" + Environment.NewLine;
						RelFPago.StrRelacion = " LEFT JOIN TblFormasdepago ON QryPagos.ForPago = TblFormasdepago.intIdFormaPago";
						RelBanco.StrRelacion = "LEFT JOIN TblBancos ON QryPagos.Banco = TblBancos.StrIdBanco" + Environment.NewLine;
						RelConcepto.StrRelacion = "LEFT JOIN TblConceptosPago  ON QryPagos.Concepto = TblConceptosPago.StrIdConceptoPago" + Environment.NewLine;
						break;
					}

				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text);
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
				//Cartera X Edades
				case "23104121":
					result = new { ListaFiltros = ListaCamposCarteraXEdades(), ListaCamposDefecto = ListaCamposDefectoCarteraXEdades() };
					break;
				//Pagos
				case "23104124":
				//PagoDet
				case "23104125":
					result = new { ListaFiltros = ListaCamposPagos(), ListaCamposDefecto = ListaCamposDefectoPagos() };
					break;
			}
			return result;
		}

		#endregion

	}
}
