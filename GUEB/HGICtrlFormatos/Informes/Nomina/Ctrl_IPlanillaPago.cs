using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Controladores;
using HGICtrlUtilidades.Funciones;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public class Ctrl_IPlanillaPago
	{

		public Ctrl_IPlanillaPago(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
		{
			autenticacion = modelo_auth;
			tblempresa = empresa;
		}

		public ModeloAutenticacion autenticacion;
		public TblEmpresas tblempresa;

		//AMTR private Cl_FuncionesForms FuncionesForms = new Cl_FuncionesForms(this);
		// Public Reporte1 As New XtraReport
		//AMTR public XtraReport Reporte;
		//AMTR public XtraReport ReporteW;
		public int XDestino;
		public bool SeparaDoc;
		public int IntFormato;
		public bool FormatoCargado = false;
		//AMTR public Thread trd;
		public int IntTipoFormato;
		public GruposReporte GrupoReporte;

		public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
		{
			GrupoReporte = new GruposReporte(PGrupoReporte);

			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);

			switch (PGrupoReporte.OperacionBoton)
			{
				case 0:
					{
						ImprimirPlanilla(ref Inf, auth, PGrupoReporte);
						break;
					}
				case 1:
					{
						// CtrlForma.Exportar(2, False, False)
						// AMTR ImprimirPlanillaLote(IntFormato, 2);
						break;
					}
				case 2:
					{
						// CtrlForma.Exportar(4, False, False)
						// AMTR ImprimirPlanillaLote(IntFormato, 4);
						break;
					}
			}

			return Inf;
		}


		public void LlenarCombo(NivelReporte Pnivel)
		{
			//AMTR Pnivel.Combo.TxtClave.Text = "*";
			//AMTR Pnivel.Combo.CboDatos.Visible = true;
			Pnivel.Combo.Tabla = "";
			Pnivel.Combo.LblNombre.Text = "";

			var switchExpr2 = Pnivel.CboNivel.Text;
			switch (switchExpr2)
			{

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
				case "Empleado":
					{
						Pnivel.Combo.Tabla = "TblEmpleados";
						Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado";
						break;
					}
				default:
					{
						break;
					}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="Inf"></param>
		/// <param name="auth"></param>
		/// <param name="PGrupoReporte"></param>
		public void ImprimirPlanilla(ref XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
		{
			int Destino;

			//Obtiene el diseño del formato configurado en la empresa para la planilla de pago.
			Ctrl_Nomina ctrl_nomina = new Ctrl_Nomina(autenticacion);
			Inf = ctrl_nomina.Formato(HGICtrlUtilidades.TipoFormato.Planilla);

			Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
			TblFormatosNet datos_formato = ctrl_formatos.Consultar(tblempresa.IntFormatoDocumentoNom);

			Destino = (datos_formato.IntDestino.HasValue) ? datos_formato.IntDestino.Value : 0;

			Cl_Informes Informe = new Cl_Informes(Inf, autenticacion);
			try
			{
				Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla("", false, false, auth, tblempresa, PGrupoReporte), ref Inf, false, 0, Destino, "", "3", auth);
			}
			catch (Exception ex)
			{
				//Cl_Funciones.DesplegarError(ex);
			}
		}

		/// <summary>
		/// Nivel1: Sucursal
		/// Nivel2: Centro Costo
		/// Nivel3: SubCentro Costo
		/// Nivel4: Empleado
		/// Combo1: Novedades
		/// Combo2: Vacaciones
		/// Filtro1: General
		/// Filtro2: Vacaciones
		/// Filtro3: Retirados
		/// </summary>
		/// <param name="PEmpleado"></param>
		/// <param name="PbolResumen"></param>
		/// <param name="PBolValidaMail"></param>
		/// <param name="auth"></param>
		/// <param name="tblempresa"></param>
		/// <param name="PGrupoReporte"></param>
		/// <returns></returns>
		public string GetSqlImprimePlanilla(string PEmpleado, bool PbolResumen, bool PBolValidaMail, ModeloAutenticacion auth, TblEmpresas tblempresa, CondicionReporte PGrupoReporte)
		{
			try
			{
				if (PbolResumen)
					return Cl_FuncionesFormatos.GetSqlPlanillaRes(
						PGrupoReporte.GruposReporte.Nivel4.Combo,
						PGrupoReporte.GruposReporte.Nivel1.Combo,
						PGrupoReporte.GruposReporte.Nivel2.Combo,
						PGrupoReporte.GruposReporte.Nivel3.Combo,
						PGrupoReporte.Combo2, PBolValidaMail,
						PGrupoReporte.Filtro1,
						PGrupoReporte.Filtro2,
						PGrupoReporte.Filtro3, auth);

				return Cl_FuncionesFormatos.GetSqlPlanilla(PEmpleado,
						PGrupoReporte.GruposReporte.Nivel4.Combo,
						PGrupoReporte.GruposReporte.Nivel1.Combo,
						PGrupoReporte.GruposReporte.Nivel2.Combo,
						PGrupoReporte.GruposReporte.Nivel3.Combo,
						PGrupoReporte.Combo2, PGrupoReporte.Filtro1,
						PGrupoReporte.Filtro2, PGrupoReporte.Filtro3,
						PGrupoReporte.Combo1, auth
						);
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}



	}
}
