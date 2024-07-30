Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports HGInetBiometria

Public Class FrmInterfazBiometrico
	Inherits DevExpress.XtraEditors.XtraForm
	Private CtrlForma As Ctrl_FrmInterfazBiometrico
	Public Dispositivo As New HGInetBiometria.ZKBiometrico
	Public Ip As String = "192.168.0.26"
	Public Modelo As Integer = 0
	Public Puerto As Integer = 0
	Public Clave As Integer = 0


	Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		CtrlForma = New Ctrl_FrmInterfazBiometrico(Me)
		
	End Sub
	Private Sub CmdCargarEmpleadosTurnoPeriodo_Click(sender As Object, e As EventArgs) Handles CmdCargarEmpleados.Click
		CtrlForma.LeerDetalle()
	End Sub

	Private Sub CmdConectar_Click(sender As Object, e As EventArgs) Handles CmdConectar.Click
		CtrlForma.Conectar()
	End Sub

	Private Sub CmdCrearEmpleados_Click(sender As Object, e As EventArgs) Handles CmdCrearEmpleados.Click
		If Modelo <> 2 Then
			CtrlForma.CrearEmpleados()
		Else
			CtrlForma.CrearEmpleadosF500()
		End If

	End Sub

	Private Sub TblDispositivo_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblDispositivo.Validating
		CmdConectar.Text = "Conectar"
		Ip = Cl_FuncionesBD.GetDispositivoCampoString(CStr(TblDispositivo.CboDatos.EditValue), "StrIp")
		Modelo = Cl_FuncionesBD.GetDispositivosCampoInteger(CStr(TblDispositivo.CboDatos.EditValue), "IntModelo")

		If Modelo <> 2 Then
			With CboPerfil
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PerfilBiometrico")
				.Inicializa1()
			End With
		Else
			With CboPerfil
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("PerfilBiometrico1")
				.Inicializa1()
			End With
		End If

	End Sub
End Class