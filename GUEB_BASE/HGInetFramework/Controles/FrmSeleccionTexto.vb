Public Class FrmSeleccionTexto
    Dim Formato As HgiText.TipoDatos
    Public StrTexto As String

    Public Sub New(ByRef PLbl As String, PTitulo As String, PFormto As HgiText.TipoDatos, ByRef PTxt As String)
        InitializeComponent()
        Me.Text = "HGInet"
        LblTitulo1.Text = PTitulo
        LblTxtTexto.Txt.TipoDato = PFormto
        Formato = PFormto

        LblTxtTexto.Lbl.Text = PLbl
        LblTxtTexto.Txt.Text = PTxt
        LblTxtTexto.Txt.Focus()

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        StrTexto = ""

        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar el documento
        Dim Valida As Boolean = False
        Try
            Select Case Formato
                Case HgiText.TipoDatos.Texto, HgiText.TipoDatos.Libre
                    StrTexto = LblTxtTexto.Txt.Text
                Case Else
                    StrTexto = LblTxtTexto.Txt.EditValue
            End Select

            Valida = True
            If Valida = False Then
                Cl_FuncionesForms.MensajeAdvertencia("Valor No Valido")
                LblTxtTexto.Txt.Focus()
            Else
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
                Me.Close()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



End Class