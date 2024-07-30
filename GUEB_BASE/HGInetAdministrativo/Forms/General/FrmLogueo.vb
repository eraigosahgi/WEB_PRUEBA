Imports FworkHgi
Imports HgiLibrerias

Public Class FrmLogueo

    Dim StrClave As String
    Dim cmd As New Cl_EjecutarSQL
    Dim sql As String = ""


    Private Sub FrmCambioClave_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmd = New Cl_EjecutarSQL
        If Cl_VariablesGlobales.Usuario.UsuarioIni = "" Then
            GrIngresar.Enabled = True
            TxtUsuario.Focus()
        Else
            GrIngresar.Enabled = False


        End If

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        sql += "Select StrClave from TblUsuarios"
        sql += " Where StrIdUsuario='" & TxtUsuario.Text & "'"
        StrClave = cmd.SelectSqlString(sql, True)
        StrClave = Cl_SeguridadLocal.DesEncripta(StrClave)



        If StrClave = TxtClave.Text Then
            Cl_VariablesGlobales.Usuario.UsuarioIni = Cl_VariablesGlobales.Usuario.Usuario
            Cl_VariablesGlobales.Usuario.Usuario = TxtUsuario.Text

            Cl_Versiones.ActulizaPantalla()
            Me.Close()

        Else
            Cl_FuncionesForms.MensajeCritico("Clave Invalida")
            TxtClave.Focus()
        End If
    End Sub


    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
            Cl_VariablesGlobales.Usuario.Usuario = Cl_VariablesGlobales.Usuario.UsuarioIni
            Cl_VariablesGlobales.Usuario.UsuarioIni = ""
        End If

        Cl_Versiones.ActulizaPantalla()

        'FrmPpalAdmin.TxtUsuarioActivo.Caption = String.Format("Usuario Activo:{0}  |", Cl_VariablesGlobales.Usuario.Usuario)
        Me.Close()
    End Sub
End Class