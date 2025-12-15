Imports FworkHgi
Imports HgiNetActualiza

Public Class FrmRestauraCion

#Region "Variables Básicas"
	Dim NumArchivo As Integer


#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		
		CboBD.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
		HgiComboServidor.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
		HgiArchivo.TipoDialogo = 0
		Cl_FuncionesForms.CentrarForma(Me)
		'Me.BackColor = Cl_VariablesGlobales.ColorFActivo

	End Sub



#End Region


	Private Sub FrmRegistrarProgramas_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
		End
	End Sub



	Private Sub BtnBuscarServidores_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBuscarServidores.Click
		BuscarServidores()

	End Sub

	Private Sub BuscarServidores()
		'Abrir conexion con el servidor y establecer parametros iniciales
		Cl_VariablesGlobales.BarraProgresoMensaje1 = "Recuperando Servidores SQL SERVER Disponibles"
		Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
		Cl_Versiones.IntanciasSQLServer(Me.HgiComboServidor)
		Cl_Funciones.PararBarraProgreso()
		HgiComboServidor.Focus()
	End Sub

	Private Sub BuscarBasesDatos()
		If HgiComboServidor.Text <> "" Then
			Cl_VariablesGlobales.ModoAut = HgiRadioAut.SelectedIndex
			'Abrir conexion con el servidor y establecer parametros iniciales
			Cl_VariablesGlobales.ServidorSQL = HgiComboServidor.Text
			Cl_VariablesGlobales.BarraProgresoMensaje1 = "Recuperando Bases de Datos"
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
			If HgiComboServidor.Text <> "" Then
				Cl_Versiones.BasesDatosSQLServer(HgiComboServidor.Text, HgiRadioAut.EditValue, TxtUsr.Text, TxtPwd.Text, Me.CboBD)
			End If

			Cl_Funciones.PararBarraProgreso()
		End If
	End Sub

	Private Sub BtnBasesDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBasesDatos.Click
		BuscarBasesDatos()
	End Sub




	Private Sub HgiComboServidor_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiComboServidor.Enter
		If HgiComboServidor.Properties.Items.Count = 0 Then
			BuscarServidores()

		End If
	End Sub

	Private Sub HgiComboServidor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiComboServidor.SelectedIndexChanged
		BuscarBasesDatos()
	End Sub
	Private Sub CmdRestaurar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRestaurar.Click

		Dim proceso_restaurar As Boolean = False
		
		proceso_restaurar = Cl_FuncionesBD.Restaurar(CboBD.Text, HgiArchivo.TxtArchivo.Text, HgiRuta.TxtArchivo.Text, ChkMover.Checked, ChkReemplazar.Checked, 1)

		'Se valida si requiere que haga de una vez el proceso de utilidad por la version de la copia
		Try
            If proceso_restaurar = True Then

                Cl_VariablesGlobales.ServidorSQL = HgiComboServidor.Text
                Cl_VariablesGlobales.BaseDatosSql = CboBD.Text

                Dim StrVersionBdDatos As String = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False)

                If Not String.IsNullOrWhiteSpace(StrVersionBdDatos) And StrVersionBdDatos < "2023213" Then
                    Cl_Utilidad.Forma1 = New FrmAsistente
                    Cl_Utilidad.Forma1.Solo_Utilidad = 1
                    Cl_Utilidad.Forma1.ShowDialog()
                End If
            End If
        Catch ex As Exception

		End Try
		

	End Sub




	Private Sub ChkMover_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkMover.CheckedChanged
		HgiRuta.Enabled = ChkMover.Checked
	End Sub

	Private Sub HgiArchivo_CambiaArchivo(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiArchivo.CambiaArchivo


		NumArchivo = Cl_FuncionesBD.BuscarCopia(HgiArchivo.TxtArchivo.Text)

	End Sub


	Private Sub HgiRadioAut_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiRadioAut.SelectedIndexChanged
		HgrUsr1.Visible = False
		If HgiRadioAut.EditValue = 1 Then

			'HgrUsr.Visible = True

		End If
	End Sub

	Private Sub CmdCheck_Click(sender As Object, e As EventArgs) Handles CmdCheck.Click
		Cl_FuncionesBD.ComprobarBD(CboBD.Text)
	End Sub

	Private Sub CmdUtilidad_Click(sender As Object, e As EventArgs) Handles CmdUtilidad.Click

		Try
			'Cl_Funciones.IniciarBarrarProgreso("Inicia proceso de utilidad", True, False)

			If String.IsNullOrWhiteSpace(CboBD.Text)
				Cl_FuncionesForms.MensajeCritico("No ha seleccionado una Bd para el proceso")
				Cl_Funciones.PararBarraProgreso()
				End
			End If

			Cl_VariablesGlobales.ServidorSQL = HgiComboServidor.Text
			Cl_VariablesGlobales.BaseDatosSql =	CboBD.Text

			Dim StrVersionBdDatos As String = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False)

			If StrVersionBdDatos = ""
				Cl_FuncionesForms.MensajeCritico("No existe o no hay conexion con la BD")
				Cl_Funciones.PararBarraProgreso()
				End
			End If

			If StrVersionBdDatos < "2023213"
				Cl_Utilidad.Forma1 = New FrmAsistente
				Cl_Utilidad.Forma1.Solo_Utilidad = 1
				Cl_Utilidad.Forma1.ShowDialog	
			End If

		Catch ex As Exception
			 Cl_FuncionesForms.MensajeCritico(String.Format("Validar que la BD y el Servidor sean los correctos. Inconsistencia: {0}", ex.Message))
		End Try

		Cl_Funciones.PararBarraProgreso()

	End Sub
End Class