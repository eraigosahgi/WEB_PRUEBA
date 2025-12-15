Public Class FrmSeleccionDocumentos
    Public Transaccion As String
    Public DocumentoI As Long
    Public DocumentoF As Long
    Public Tipo As Long
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="pTransaccion">Transaccion o comprobante</param>
    ''' <param name="pDocumentoI">Documento Inicial</param>
    ''' <param name="pDocumentoF">Documento Final</param>
    ''' <param name="pTipo">1:Documentos;2:Pagos;3:Causaciones;4:Documentos Contables</param>
    ''' <remarks></remarks>

    Public Sub New(ByRef pTransaccion As String, ByRef pDocumentoI As Long, ByRef pDocumentoF As Long, ByRef pTipo As Byte)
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
        SpnDocumentoI.Value = pDocumentoI
        SpnDocumentoF.Value = pDocumentoF
        Tipo = pTipo

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Transaccion = ""
        DocumentoI = 0
        DocumentoF = 0
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar el documento
        Dim Valida As Boolean = False
        Transaccion = TblTransaccion.TxtClave.Text
        DocumentoI = SpnDocumentoI.Value
        DocumentoF = SpnDocumentoF.Value
    
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub



End Class