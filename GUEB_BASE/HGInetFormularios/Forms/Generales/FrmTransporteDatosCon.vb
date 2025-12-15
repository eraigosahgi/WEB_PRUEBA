Imports FworkHgi
Imports System.Array
Imports System.IO
Imports vb = Microsoft.VisualBasic

Public Class FrmTransporteDatosCon
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Private CtrlForma As CtrlTransporteDatosCon


	Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
		CtrlForma = New CtrlTransporteDatosCon(Me)

		CtrlForma.LeerBaseDatos()

		Intervalo.OptIntervalo.EditValue = "Rango"
		Intervalo.FechaI.EditValue = Now.Date
		Intervalo.FechaF.EditValue = Now.Date
	End Sub
	Private Sub CmdEnviar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEnviar.Click
		CtrlForma.EnviarDatos(ChkEliminarExistentes.Checked, ChkActualizaExistentes.Checked, 1)
		Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
		Me.Focus()
	End Sub
	Private Sub CmdRecibir_Click(sender As Object, e As EventArgs) Handles CmdRecibir.Click
		CtrlForma.EnviarDatos(ChkEliminarExistentes.Checked, ChkActualizaExistentes.Checked, 2)
		Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
		Me.Focus()
	End Sub
	
End Class