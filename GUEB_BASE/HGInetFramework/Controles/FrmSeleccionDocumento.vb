Public Class FrmSeleccionDocumento
    Public Transaccion As String
	Public TransaccionPadre As String
    Public Documento As Long
    Public Tipo As Long

    Public Sub New(ByRef pTransaccion As String, ByRef pDocumento As Long, ByRef pTipo As Byte)
        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Select Case pTipo
            Case 1, 2, 3
                TblTransaccion.Tabla = "TblTransacciones"
                TblTransaccion.titulo = "Transacción"

            Case 4
                TblTransaccion.Tabla = "TblComprobantes"
                TblTransaccion.titulo = "Comprobante"
        End Select
		TblTransaccion.TxtClave.Text = pTransaccion
		TransaccionPadre = pTransaccion
        SpnDocumento.Value = pDocumento

        Tipo = pTipo

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Transaccion = ""
        Documento = 0

        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar el documento
        Dim Valida As Boolean = False
        Try
            Transaccion = TblTransaccion.TxtClave.Text
            Documento = SpnDocumento.Value
            Select Case Tipo
                Case 1, 3
                    Valida = Cl_FuncionesBD.ValidaDocumento(Transaccion, Documento)
                Case 2
                    Valida = Cl_FuncionesBD.ValidaDocPago(Transaccion, Documento)
                Case 4
                    Valida = Cl_FuncionesBD.ValidaDocCon(Transaccion, Documento)

            End Select

            If Valida = False Then
                Cl_FuncionesForms.MensajeAdvertencia("Documento No Valido")
                SpnDocumento.Focus()
            Else
                If LblTitulo.Text = "CARGAR PEDIDO" Then
                    'Valida si la tranasacción del pedido fue modificada.
                    If TransaccionPadre <> TblTransaccion.TxtClave.Text Then
                        Cl_FuncionesForms.MensajeCriticoOk("No puede descargar pedidos de la tranasacción: " & TblTransaccion.TxtClave.Text & " No se encuentra parametrizada.")
                        TblTransaccion.Focus()
                    Else
                        Me.DialogResult = System.Windows.Forms.DialogResult.OK
                        Me.Close()
                    End If
                Else
                    Me.DialogResult = System.Windows.Forms.DialogResult.OK
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



End Class