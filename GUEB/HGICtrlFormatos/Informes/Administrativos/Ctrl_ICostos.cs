using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
using HGICtrlGeneral;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ICostos
	{
		public Ctrl_ICostos(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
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

		private Relaciones RelProducto;
		private Relaciones RelLinea;
		private Relaciones PGrupo;
		private Relaciones RelUnidad;
		private Relaciones PTransaccion;
		private Relaciones PDocumentoX;
		private Relaciones RelTercero;
		private Relaciones RelTerParametro1;
		private Relaciones RelTerParametro2;
		private Relaciones PVendedor;
		private Relaciones PVendedorDetalle;
		private Relaciones RelBodegaE;
		private Relaciones RelBodegaDet;
		private Relaciones RelSucursal;
		private Relaciones RelCcosto;
		private Relaciones PSubCCosto;


		public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte condicion_grupo_reporte)
		{
			GrupoReporte = new GruposReporte(condicion_grupo_reporte);
			string sql = "";
			byte UltSecc = 0;
			string PstrCaracteristicas = "";
			string Fuente = tblempresa.StrFuenteNombre;
			float Tamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			//AMTR Forma.GrupoReporte.GetParametros();

			try
			{
				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;
				var switchExpr = condicion_grupo_reporte.Informe;

				switch (switchExpr)
				{
					case "23104221":
						{
							ImprimirUtilidad(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
							break;
						}
					default: { break; }
				}

				return Inf;
			}
			catch (Exception ex)
			{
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
					case "Utilidad Operativa":
						{
							GrupoReporte.ALista = new string[16];
							GrupoReporte.ALista[0] = "Bodega";
							GrupoReporte.ALista[1] = "BodegaDet";
							GrupoReporte.ALista[2] = "CCosto";
							GrupoReporte.ALista[3] = "Documento";
							GrupoReporte.ALista[4] = "Grupo";
							GrupoReporte.ALista[5] = "Linea";
							GrupoReporte.ALista[6] = "Producto";
							GrupoReporte.ALista[7] = "SubCCosto";
							GrupoReporte.ALista[8] = "Sucursal";
							GrupoReporte.ALista[9] = "Transaccion";
							GrupoReporte.ALista[10] = "Tercero";
							GrupoReporte.ALista[11] = "Unidad";
							GrupoReporte.ALista[12] = "Vendedor";
							GrupoReporte.ALista[13] = tblempresa.StrTerceroParametro1;
							GrupoReporte.ALista[14] = tblempresa.StrTerceroParametro2;
							GrupoReporte.ALista[15] = "VendedorDetalle";
							break;
						}
					default:
						{
							//AMTR ReDim GrupoReporte.ALista(0)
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
					case "Utilidad Operativa":
						{
							/*Pnivel.CboOrdenC.Properties.Items.Add("Cantidad");
							Pnivel.CboOrdenC.Properties.Items.Add("VrTotal");
							Pnivel.CboOrdenC.Properties.Items.Add("CostoTotal");
							Pnivel.CboOrdenC.Properties.Items.Add("UtTotal");
							Pnivel.CboOrdenC.Properties.Items.Add("Porcentaje");*/

							var switchExpr2 = Pnivel.CboNivel.Text;
							if (switchExpr2.Equals("Producto"))
							{
								Pnivel.Combo.Tabla = "TblProductos";
								Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrProducto";
								//AMTR Pnivel.CboOrdenC.Properties.Items.Add("Orden");
							}
							if (switchExpr2.Equals("Linea"))
							{
								Pnivel.Combo.Tabla = "TblLineas";
								Pnivel.Combo.LblNombre.Text = "TblProductos.StrLinea";
							}
							if (switchExpr2.Equals("Grupo"))
							{
								Pnivel.Combo.Tabla = "TblGrupos";
								Pnivel.Combo.LblNombre.Text = "TblProductos.StrGrupo";
							}
							if (switchExpr2.Equals("Transaccion"))
							{
								Pnivel.Combo.Tabla = "TblTransacciones";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
							}
							if (switchExpr2.Equals("Documento"))
							{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";
								//AMTR Pnivel.Combo.CboDatos.Visible = false;
							}
							if (switchExpr2.Equals("Tercero"))
							{
								Pnivel.Combo.Tabla = "TblTerceros";
								Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
							}
							if (switchExpr2.Equals("Unidad"))
							{
								Pnivel.Combo.Tabla = "TblUnidades";
								Pnivel.Combo.LblNombre.Text = "TblUnidades.StrIdUnidad";
							}
							if (switchExpr2.Equals("Vendedor"))
							{
								Pnivel.Combo.Tabla = "TblVendedores";
								Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
							}
							if (switchExpr2.Equals("VendedorDetalle"))
							{
								Pnivel.Combo.Tabla = "TblVendedores";
								Pnivel.Combo.LblNombre.Text = "TblVendedoresDetalle.StrIdVendedor";
							}
							if (switchExpr2.Equals("Bodega"))
							{
								Pnivel.Combo.Tabla = "TblBodegas";
								Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega";
							}
							if (switchExpr2.Equals("BodegaDet"))
							{
								Pnivel.Combo.Tabla = "TblBodegas";
								Pnivel.Combo.LblNombre.Text = "TblBodegasDet.IntIdBodega";
							}
							if (switchExpr2.Equals(tblempresa.StrTerceroParametro1))
							{
								Pnivel.Combo.Tabla = "TblTerParametro1";
								Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro";
							}
							if (switchExpr2.Equals(tblempresa.StrTerceroParametro2))
							{
								Pnivel.Combo.Tabla = "TblTerParametro2";
								Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro";
							}
							if (switchExpr2.Equals("CCosto"))
							{
								Pnivel.Combo.Tabla = "TblCCosto";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto";
							}
							if (switchExpr2.Equals("SubCCosto"))
							{
								Pnivel.Combo.Tabla = "TblSubCCosto";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto";
							}
							if (switchExpr2.Equals("Sucursal"))
							{
								Pnivel.Combo.Tabla = "TblSucursales";
								Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal";
							}

							break;
						}
					default:
						{
							/*AMTR Cl_FuncionesForms.NoInforme();
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);*/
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
			IntExpresado = 1;
			switch (StrExpresadoEn)
			{
				case "Miles": { IntExpresado = 1000; break; }
				case "Millones": { IntExpresado = 1000000; break; }
			}

			switch (nombre_informe)
			{
				case "Utilidad Operativa":
					{
						EvaluarCampos(ref PGrupoNivel, false);
						break;
					}
				default: { break; }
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
							var withBlock = PGrupoReporte.AGrupoRep[j];

							if (withBlock.Equals(tblempresa.StrTerceroParametro1))
							{
								PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro1.StrIdParametro";
								PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro1.StrDescripcion";
								RelTercero.BolRelacion = true;
								RelTerParametro1.BolRelacion = true;
							}
							if (withBlock.Equals(tblempresa.StrTerceroParametro2))
							{
								PGrupoReporte.ACampos[j].StrCampoC = "TblTerParametro2.StrIdParametro";
								PGrupoReporte.ACampos[j].StrCampoD = "TblTerParametro2.StrDescripcion";
								RelTercero.BolRelacion = true;
								RelTerParametro2.BolRelacion = true;
								break;
							}

							switch (PGrupoReporte.AGrupoRep[j].Campo)
							{
								case "Producto":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
										PGrupoReporte.ACampos[j].StrCampoO = " TblProductos.StrOrden ";
										RelProducto.BolRelacion = true;
										break;
									}
								case "Linea":
									{
										PGrupoReporte.ACampos[j].StrCampoC = "TblLineas.StrIdLinea";
										PGrupoReporte.ACampos[j].StrCampoD = "TblLineas.StrDescripcion";
										RelProducto.BolRelacion = true;
										RelLinea.BolRelacion = true;
										break;
									}
								case "Grupo":
									{
										PGrupoReporte.ACampos[j].StrCampoC = "TblGrupos.StrIdGrupo";
										PGrupoReporte.ACampos[j].StrCampoD = "TblGrupos.StrDescripcion";
										RelProducto.BolRelacion = true;
										PGrupo.BolRelacion = true;
										break;
									}
								case "Tercero":
									{
										PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero";
										PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre";
										RelTercero.BolRelacion = true;
										break;
									}
								case "Unidad":
									{
										PGrupoReporte.ACampos[j].StrCampoC = "TblUnidades.StrIdUnidad";
										PGrupoReporte.ACampos[j].StrCampoD = "TblUnidades.StrDescripcion";
										RelUnidad.BolRelacion = true;
										break;
									}
								case "Vendedor":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
										// PDocumentoX.BolRelacion = True
										PVendedor.BolRelacion = true;
										break;
									}
								case "VendedorDetalle":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblVendedoresDetalle.StrIdVendedor ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblVendedoresDetalle.StrNombre ";
										// PDocumentoX.BolRelacion = True
										PVendedorDetalle.BolRelacion = true;
										break;
									}
								case "Transaccion":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
										PTransaccion.BolRelacion = true;
										break;
									}
								case "Bodega":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblBodegas.IntIdBodega ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblBodegas.StrBodega ";
										RelBodegaE.BolRelacion = true;
										break;
									}
								case "BodegaDet":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblBodegasDet.IntIdBodega ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblBodegasDet.StrBodega ";
										RelBodegaDet.BolRelacion = true;
										break;
									}

								case "Documento":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " cast(TblDetalleDocumentos.IntTransaccion as varchar) + '-' +  cast(TblDetalleDocumentos.IntDocumento as Varchar) ";
										PGrupoReporte.ACampos[j].StrCampoC = " TblDetalleDocumentos.IntTransaccion ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblDetalleDocumentos.IntDocumento ";
										PGrupoReporte.ACampos[j].StrCampo1 = " TblDocumentos.IntDocRef ";
										PGrupoReporte.ACampos[j].StrCampo2 = " TblDocumentos.DatFecha ";
										break;
									}
								case "CCosto":
									{
										PGrupoReporte.ACampos[j].StrCampoC = "TblCCosto.StrIdCCosto ";
										PGrupoReporte.ACampos[j].StrCampoD = "TblCCosto.StrDescripcion ";
										RelCcosto.BolRelacion = true;
										break;
									}
								case "SubCCosto":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
										PSubCCosto.BolRelacion = true;
										break;
									}
								case "Sucursal":
									{
										PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
										PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
										RelSucursal.BolRelacion = true;
										break;
									}
								case "": { break; }
								default:
									{
										//AMTR Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo);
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
			if (RelProducto.BolRelacion)
			{
				Strsql += RelProducto.StrRelacion;
			}
			if (RelLinea.BolRelacion)
			{
				Strsql += RelLinea.StrRelacion;
			}
			if (PGrupo.BolRelacion)
			{
				Strsql += PGrupo.StrRelacion;
			}
			if (RelUnidad.BolRelacion)
			{
				Strsql += RelUnidad.StrRelacion;
			}
			if (PTransaccion.BolRelacion)
			{
				Strsql += PTransaccion.StrRelacion;
			}
			// If PDocumento.BolRelacion Then
			// Strsql += PDocumento.StrRelacion
			// End If
			if (RelTercero.BolRelacion)
			{
				Strsql += RelTercero.StrRelacion;
			}
			if (RelTerParametro1.BolRelacion)
			{
				Strsql += RelTerParametro1.StrRelacion;
			}
			if (RelTerParametro2.BolRelacion)
			{
				Strsql += RelTerParametro2.StrRelacion;
			}
			if (PVendedor.BolRelacion)
			{
				Strsql += PVendedor.StrRelacion;
			}
			if (PVendedorDetalle.BolRelacion)
			{
				Strsql += PVendedorDetalle.StrRelacion;
			}
			if (RelBodegaE.BolRelacion)
			{
				Strsql += RelBodegaE.StrRelacion;
			}
			if (RelBodegaDet.BolRelacion)
			{
				Strsql += RelBodegaDet.StrRelacion;
			}
			if (RelSucursal.BolRelacion)
			{
				Strsql += RelSucursal.StrRelacion;
			}
			if (RelCcosto.BolRelacion)
			{
				Strsql += RelCcosto.StrRelacion;
			}
			if (PSubCCosto.BolRelacion)
			{
				Strsql += PSubCCosto.StrRelacion;
			}

			return Strsql;
		}

		private void QuitaRelaciones()
		{
			RelProducto.BolRelacion = false;
			RelLinea.BolRelacion = false;
			PGrupo.BolRelacion = false;
			RelUnidad.BolRelacion = false;
			PTransaccion.BolRelacion = false;
			RelTercero.BolRelacion = false;
			RelTerParametro1.BolRelacion = false;
			RelTerParametro2.BolRelacion = false;
			PVendedor.BolRelacion = false;
			RelBodegaE.BolRelacion = false;
			RelBodegaDet.BolRelacion = false;
			RelSucursal.BolRelacion = false;
			RelCcosto.BolRelacion = false;
			PSubCCosto.BolRelacion = false;
			PVendedorDetalle.BolRelacion = false;
		}

		private void SetRelaciones()
		{
			var switchExpr = nombre_informe;
			switch (switchExpr)
			{
				case "Utilidad Operativa":
					{
						RelProducto.StrRelacion = "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
						RelLinea.StrRelacion = "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + Environment.NewLine;
						PGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
						RelUnidad.StrRelacion = "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" + Environment.NewLine;
						PTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
						// PDocumento.StrRelacion = " INNER JOIN TblDocumentos ON TblCostoVentas.IntEmpresa = TblDocumentos.IntEmpresa and TblCostoVentas.IntTransaccion = TblDocumentos.IntTransaccion and TblCostoVentas.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
						RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
						RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" + Environment.NewLine;
						RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" + Environment.NewLine;
						PVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
						PVendedorDetalle.StrRelacion = "LEFT JOIN TblVendedores as TblVendedoresDetalle ON TblDetalleDocumentos.StrVendedor = TblVendedoresDetalle.StrIdVendedor" + Environment.NewLine;
						RelBodegaE.StrRelacion = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
						RelBodegaDet.StrRelacion = "LEFT JOIN TblBodegas as TblBodegasDet ON TblDetalleDocumentos.IntBodega = TblBodegasDet.IntIdBodega" + Environment.NewLine;
						RelSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
						RelCcosto.StrRelacion = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
						PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
						break;
					}

				default: { break; }
			}
		}


		#endregion

		#region ListaCamposPorPermiso

		public static object ListaCampos(string Informe, ModeloAutenticacion auth)
		{
			object result = null;
			switch (Informe)
			{
				//Utilidad Operativa
				case "23104221":
					result = new { ListaFiltros = ListaCamposUtilidadOperativa(auth), ListaCamposDefecto = ListaCamposDefectoUtilidadOperativa() };
					break;
			}
			return result;
		}

		#endregion
	}
}
