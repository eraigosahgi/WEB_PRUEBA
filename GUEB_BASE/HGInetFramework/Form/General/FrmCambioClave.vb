Imports HgiLibrerias
Imports System.Text.RegularExpressions
Public Class FrmCambioClave
    Dim ClaveAnterior As String
    Dim ClaveNueva As String
    Dim Usuario As String
    Dim cmd As New Cl_EjecutarSQL
    Dim sql As String = ""


    Private Sub FrmCambioClave_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Usuario = Cl_VariablesGlobales.Usuario.Usuario

        If Usuario <> String.Empty Then
            TxtUsuario.Text = Usuario
        End If

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        If TxtUsuario.Text = String.Empty Then
            Cl_FuncionesForms.MensajeCritico("Campo usuario no puede estar vacio.")
            TxtUsuario.Focus()
            Exit Sub
        End If

        Usuario = TxtUsuario.Text
        Cl_VariablesGlobales.Usuario.Usuario = Usuario
        ClaveAnterior = Cl_FuncionesBD.GetUsuarioCampoString(Usuario, "StrClave")
        ClaveAnterior = Cl_SeguridadLocal.DesEncripta(ClaveAnterior)

        If Cl_FuncionesBD.GetUsuarioCampoString(Usuario, "StrIdUsuario") = Nothing Then
            Cl_FuncionesForms.MensajeCritico("Usuario no existe")
            TxtUsuario.Focus()
            Exit Sub
        End If

        If Cl_Funciones.ValidarClave(HgiTextBox2.Text, ClaveAnterior, HgiTextBox1.Text, HgiTextBox3.Text) = True Then
            ClaveNueva = Cl_Seguridad.Encripta(HgiTextBox2.Text)
            'Se actualiza la contraseña en TblUsuarios
            Cl_FuncionesBD.UpdateContraseña(ClaveNueva, Usuario)

            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntSeguridadContraseñas") = True Then
                'Se guarda la nueva contraseña en TblUsuariosContraseñas
                Cl_FuncionesBD.GuardarContraseña(ClaveNueva, Usuario)
            End If

            Cl_FuncionesForms.MensajeSatisfactorio("La clave ha sido cambiada exitosamente")
            Me.Close()
        End If
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Cl_FuncionesForms.MostrarContraseña(SimpleButton1, HgiTextBox2, HgiTextBox3)
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        Cl_FuncionesForms.MostrarContraseña(SimpleButton2, HgiTextBox1)
    End Sub
End Class