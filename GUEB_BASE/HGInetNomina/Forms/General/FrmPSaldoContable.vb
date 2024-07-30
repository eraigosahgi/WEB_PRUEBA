Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmPSaldoContable
	Inherits DevExpress.XtraEditors.XtraForm
	Public FuncionesForms As New Cl_FuncionesForms(Me)
	Dim FuncionesBd As New Cl_FuncionesBD(Me)
	Private CtrlForma As Ctrl_FrmPSaldoContable
	Dim GintProcesos As Integer
	Dim GintProceso As Integer
	Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
	Public IntFormato As Integer
	Public Reporte As DevExpress.XtraReports.UI.XtraReport
	Public FormatoCargado As Boolean = False
	Public IntTipoFormato As Integer
	Public SeparaDoc As Boolean

	Public Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_FrmPSaldoContable(Me)
		TblCuenta.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla(TblCuenta.Tabla)
		TblConcepto.TxtClave.Text = Cl_FuncionesBD.GetDefectoTabla(TblConcepto.Tabla)
	End Sub
	Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		CtrlForma.EstablecerFormato()
	End Sub
	Private Sub CmdCargar_Click(sender As Object, e As EventArgs) Handles CmdCargar.Click
		Try
			CtrlForma.LeerDatos(XmSucursal, XmCCosto, TblSubCCosto, TblEmpleados, TblCuenta)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub CmdNovedad_Click(sender As Object, e As EventArgs) Handles CmdNovedad.Click
		Try
			Cl_Funciones.IniciarBarrarProgreso("Generando Novedades", True, False)
			CtrlForma.CreaNovedad()
			Cl_Funciones.PararBarraProgreso()
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)

		End Try

	End Sub
	Private Sub HgiImprimir_SelOpcion(ByVal IdOpcion As Integer) Handles HgiImprimir.SelOpcion
		Select Case IdOpcion
			Case 0
				ImprimirPlanilla()
			Case 1
				'CtrlForma.Exportar(2, False, False)
				CtrlForma.ImprimirPlanillaLote(IntFormato, 2)
			Case 2
				'CtrlForma.Exportar(4, False, False)
				CtrlForma.ImprimirPlanillaLote(IntFormato, 4)
		End Select
	End Sub
	Private Sub ImprimirPlanilla()
		Dim Destino As Integer
		'Verificar que el formato este cargado si no esperar a que se carge

		Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
		ReporteW = Reporte
		CtrlForma.EstablecerFormato()
		Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
		Do While FormatoCargado = False
		Loop


		Dim Informe As New Cl_Informes(Me)
		Try
			Informe.ImprimeDocumentoSinSubReporte(IntFormato, CtrlForma.GetSqlImprimePlanilla(XmSucursal, XmCCosto, TblSubCCosto, TblEmpleados, TblCuenta), ReporteW, False, 0, Destino, "", "3")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
End Class