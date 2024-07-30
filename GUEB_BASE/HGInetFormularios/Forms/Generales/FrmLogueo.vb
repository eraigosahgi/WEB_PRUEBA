Imports FworkHgi
Imports HgiLibrerias

Public Class FrmLogueo

    Dim StrClave As String
    Dim cmd As New Cl_EjecutarSQL
    Dim sql As String = ""
	Dim Nombre_UsuarioIni = ""


    Private Sub FrmCambioClave_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmd = New Cl_EjecutarSQL
        If Cl_VariablesGlobales.Usuario.UsuarioIni = "" Then
            GrIngresar.Enabled = True
            TxtUsuario.Focus()
        Else
            GrIngresar.Enabled = False
            BtnCambiar.Enabled = False


        End If

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        sql = "Select StrClave from TblUsuarios"
        sql += " Where StrIdUsuario='" & TxtUsuario.Text & "'"
        StrClave = cmd.SelectSqlString(sql, True)
        StrClave = Cl_SeguridadLocal.DesEncripta(StrClave)



        If StrClave = TxtClave.Text Then
            Cl_VariablesGlobales.Usuario.UsuarioIni = Cl_VariablesGlobales.Usuario.Usuario
            Cl_VariablesGlobales.Usuario.Usuario = TxtUsuario.Text
			Cl_VariablesGlobales.Usuario.Nombre = String.Format("{0} - (Cambió a: {1})",Cl_VariablesGlobales.Usuario.Nombre,TxtUsuario.Text)

			Sql = "Update TblUsuarios Set" & vbCrLf
			
			Select Case Cl_VariablesGlobales.IdAplicativo
				'Administrativo
				Case 1, 6, 23
					Sql += "DatUaAd='" & Cl_VariablesGlobales.Usuario.FechaIngreso & "'" & vbCrLf
				'Contable
				Case 2, 24
					Sql += "DatUaCo='" & Cl_VariablesGlobales.Usuario.FechaIngreso & "'" & vbCrLf
				'Nomina
				Case 3, 25
					Sql += "DatUaNo='" & Cl_VariablesGlobales.Usuario.FechaIngreso & "'" & vbCrLf
				Case 4
					Sql += "DatUaPo='" & Cl_VariablesGlobales.Usuario.FechaIngreso & "'" & vbCrLf
				Case 7
					Sql += "DatUaC='" & Cl_VariablesGlobales.Usuario.FechaIngreso & "'" & vbCrLf
				Case Else
			End Select
			Sql += "Where Stridusuario='" & TxtUsuario.Text & "'"
			cmd.SelectSqlString(sql, True)

            Cl_Versiones.ActulizaPantalla()
            Me.Close()

        Else
            Cl_FuncionesForms.MensajeCritico("Clave Invalida")
            TxtClave.Focus()
        End If
    End Sub


    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
            Cl_FuncionesForms.MensajeInforma("Se ha desconectado correctamente al usuario: " & Cl_VariablesGlobales.Usuario.Usuario)
            Cl_VariablesGlobales.Usuario.Nombre = Cl_VariablesGlobales.Usuario.Nombre.Replace(String.Format(" - (Cambió a: {0})", Cl_VariablesGlobales.Usuario.Usuario), "")
            Cl_VariablesGlobales.Usuario.Usuario = Cl_VariablesGlobales.Usuario.UsuarioIni
            Cl_VariablesGlobales.Usuario.UsuarioIni = ""
        End If

        Cl_Versiones.ActulizaPantalla()

        'FrmPpalAdmin.TxtUsuarioActivo.Caption = String.Format("Usuario Activo:{0}  |", Cl_VariablesGlobales.Usuario.Usuario)
        Me.Close()
    End Sub

    Private Sub BtnCambiar_Click(sender As Object, e As EventArgs) Handles BtnCambiar.Click
        Try
            sql = "Select StrClave from TblUsuarios"
            sql += " Where StrIdUsuario='" & TxtUsuario.Text & "'"
            StrClave = cmd.SelectSqlString(sql, True)
            StrClave = Cl_SeguridadLocal.DesEncripta(StrClave)

            If StrClave = TxtClave.Text Then
                Cl_VariablesGlobales.Usuario.Usuario = TxtUsuario.Text
                Cl_Versiones.ActulizaPantalla()
                Me.Close()

            Else
                Cl_FuncionesForms.MensajeCritico("Clave Invalida")
                TxtClave.Focus()
            End If

        Catch ex As Exception

        End Try


    End Sub
End Class