Public Class FrmSeleccionTextoTeclaEnter
    Dim Formato As HgiText.TipoDatos
    Public StrTexto As String
    Dim PBolTeclaEnterAccion As Boolean
    Public Sub New(ByRef PLbl As String, PTitulo As String, PFormto As HgiText.TipoDatos, ByRef PTxt As String, Optional ByVal BolTeclaEnterAccion As Boolean = True)
        InitializeComponent()
        Me.Text = "HGInet"
        LblTitulo1.Text = PTitulo
        Txt.TipoDato = PFormto
        Formato = PFormto

        LblTxtTexto.Text = PLbl
        Text = PTxt
        Txt.Focus()
        Txt.SelectAll()


        PBolTeclaEnterAccion = BolTeclaEnterAccion
    End Sub



    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        LlenarDato()
    End Sub



    Sub LlenarDato()
        'Validar el documento
        Dim Valida As Boolean = False
        Try
            Select Case Formato
                Case HgiText.TipoDatos.Texto, HgiText.TipoDatos.Libre
                    StrTexto = Txt.Text
                Case Else
                    StrTexto = Txt.EditValue
            End Select

            Valida = True
            If Valida = False Then
                Cl_FuncionesForms.MensajeAdvertencia("Valor No Valido")
                Txt.Focus()
            Else
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
                Me.Close()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Private Sub BtnCancelar_Click_1(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        StrTexto = ""

        Me.Close()
    End Sub

    Private Sub Txt_TeclaEnter(Sender As Object) Handles Txt.TeclaEnter
        If LblTxtTexto.Text <> "" Then
            LlenarDato()
        End If
    End Sub

    Private Sub FrmSeleccionTextoTeclaEnter_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

        If e.KeyCode = Keys.Down Then
            e.Handled = True
        End If
    End Sub
End Class