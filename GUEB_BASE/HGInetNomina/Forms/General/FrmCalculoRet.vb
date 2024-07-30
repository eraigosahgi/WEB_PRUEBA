Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array


Public Class FrmCalculoRet
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesNomina As New CL_FuncionesNomina(Me)
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL





    Public Sub New()
        InitializeComponent()

    End Sub
    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        DatFechaI.EditValue = (Cl_VariablesGlobales.AgnoActual - 1) & "-12-01"
        DatFechaF.EditValue = (Cl_VariablesGlobales.AgnoActual) & "-11-30"


    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        GeneraProceso()
    End Sub
    Private Sub GeneraProceso()
        If FuncionesNomina.CalculaPorcentaRFP_2(TblEmpleado) Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
        End If

    End Sub



    Private Sub CmdDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdDatos.Click
		If CbProcedimento.SelectedIndex = 1 Then
			If CL_FuncionesNomina.ActualizaDatosRFP2(TblEmpleado, DatFechaI.EditValue, DatFechaF.EditValue) Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
			End If
		Else
			If CL_FuncionesNomina.ActualizaDatosRFP1(TblEmpleado) Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
			End If
		End If

    End Sub

    Private Sub HgiGroup1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiGroup1.Enter

    End Sub

	Private Sub CbProcedimento_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbProcedimento.SelectedIndexChanged
		If CbProcedimento.SelectedIndex = 1 Then
			HgiGroup2.Size = New System.Drawing.Size(343, 109)
			lblProcedimento.Location = New System.Drawing.Point(149, 30)
			CbProcedimento.Location = New System.Drawing.Point(230, 31)
			CmdDatos.Location = New System.Drawing.Point(153, 65)
			CmdGenerar.Visible = True
			LblFecha.Visible = True
			DatFechaI.Visible = True
			LblVence.Visible = True
			DatFechaF.Visible = True
		Else
			CmdGenerar.Visible = False
			LblFecha.Visible = False
			DatFechaI.Visible = False
			LblVence.Visible = False
			DatFechaF.Visible = False
			lblProcedimento.Location = New System.Drawing.Point(15, 20)
			CbProcedimento.Location = New System.Drawing.Point(89, 21)
			CmdDatos.Location = New System.Drawing.Point(40, 53)
			HgiGroup2.Size = New System.Drawing.Size(200, 109)
		End If
	End Sub
End Class
