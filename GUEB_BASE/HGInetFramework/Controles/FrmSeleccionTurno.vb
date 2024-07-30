Public Class FrmSeleccionTurno
    Public Caja As String
    Public Turno As Integer
    Public Fecha As Date

    Public Sub New(ByRef PCaja As String, ByRef PFecha As Date, ByRef PTurno As Integer)
        InitializeComponent()

        TblCaja.TxtClave.Text = PCaja
        TblTurno.TxtClave.Text = PTurno
        DatFecha.EditValue = PFecha


    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Caja = ""
        Turno = 0
        Fecha = Nothing
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar el documento
        Dim Valida As Boolean = False
        Try
            Caja = TblCaja.TxtClave.Text
            Turno = TblTurno.TxtClave.Text
            Fecha = DatFecha.EditValue
            Valida = True
            If Valida = False Then
                Cl_FuncionesForms.MensajeAdvertencia("Documento No Valido")
                TblCaja.Focus()
            Else
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
                Me.Close()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



End Class