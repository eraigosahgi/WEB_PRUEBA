Imports System.IO
Imports FworkHgi
Public Class FrmFondo
	Private Sub Fondo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
		'FrmPpalAdmin.tiempoinactivo = 0
	End Sub
	Private Sub OpcHgiAdministrativo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_FuncionesArchivos.AbrirArchivo("Administrativo.EXE")
	End Sub
	Private Sub OpcHgiContable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_FuncionesArchivos.AbrirArchivo("Contable.exe")
	End Sub
	Private Sub OpcHgiPos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_FuncionesArchivos.AbrirArchivo("Administrativo.EXE")
	End Sub
	Private Sub OpcHgiNomina_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Cl_FuncionesArchivos.AbrirArchivo("Nomina.exe")
	End Sub


	Private Sub Fondo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		'LblHgi.Text = "Herramientas de Gestión Informática Ltda."
		'LblDireccio.Text = "Clle 48 No77C-6                                 Cra 73 No  7C-60"
		'LblTelefono.Text = "Pbx 444 45 84                                   Pbx 292 13 31"
		'LblCiudades.Text = "Medellín                                        Bogotá DC"


	End Sub

	Private Sub FrmFondo_Resize(sender As Object, e As EventArgs) Handles Me.Resize
		pnlMensajeActualizacion.Left = Me.Width - pnlMensajeActualizacion.Width
		pnlMensajeActualizacion.Top = Me.Height - pnlMensajeActualizacion.Height

	End Sub
	Private Sub TmrVersion_Tick(sender As Object, e As EventArgs) Handles TmrVersion.Tick
		Try
			Dim archivos = Directory.GetFiles(Environment.CurrentDirectory, "Actualizando.txt")
			''Si se detecta un archivo, entonces 
			If archivos.Length >= 1 Then
				TmrVersion.Enabled = False
				pnlMensajeActualizacion.Visible = True
				TmrMensajeSegundos.Enabled = True
				''Envia el foco al formulario fondo que es donde esta el mensaje del proceso de actualizacion 
				For Each Formulario As Form In My.Application.OpenForms
					Dim s = Formulario.Name
					If Formulario.Name = "FrmFondo" Then
						Formulario.Focus()
					End If
				Next

			End If
		Catch ex As Exception
		End Try
	End Sub



	Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
		TmrMensajeSegundos.Enabled = False
		Cl_VariablesGlobales.FormaPpal.Close()
	End Sub

	Private Sub TmrMensajeSegundos_Tick(sender As Object, e As EventArgs) Handles TmrMensajeSegundos.Tick

		Dim fecha_creacion As DateTime = File.GetCreationTime(Environment.CurrentDirectory + "\Actualizando.txt")
		fecha_creacion = fecha_creacion.AddMinutes(1)
		Dim fecha_actual = DateTime.Now

		Dim segundos As Long = DateDiff(DateInterval.Second, fecha_creacion, fecha_actual)

		segundos = segundos * -1
		lblMensajeActualizacion.Text = String.Format("El sistema se cerrara automaticamente ya que ha detectado una actualización importante, se recomienda cerrar el sistema, tiempo restante: {0}", segundos.ToString())

		If segundos <= 0 Then
			TmrMensajeSegundos.Enabled = False
			Cl_VariablesGlobales.FormaPpal.Close()
		End If
	End Sub
End Class