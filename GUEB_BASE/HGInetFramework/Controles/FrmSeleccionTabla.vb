Public Class FrmSeleccionTabla

    Public Clave As String
    Public Clave2 As String

    Public Sub New(ByVal PTabla As String, ByRef PClave As String, Optional ByVal PTabla2 As String = "", Optional ByRef PClave2 As String = "", Optional PMostrar As Boolean = False)
        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Select Case LCase(PTabla)
            Case "tblcomprobantes"
                TblTabla.Tabla = "TblComprobantes"
                TblTabla.titulo = "Comprobante"
            Case "tblestablecimiento"
                TblTabla.Tabla = "TblEstablecimientos"
                TblTabla.titulo = "Establecimiento"
            Case "tblproductos"
                TblTabla.Tabla = "TblProductos"
                TblTabla.titulo = "Producto"
            Case "tblusuarios"
                TblTabla.Tabla = "TblUsuarios"
                TblTabla.titulo = "Usuario"
            Case "tblvendedores"
                TblTabla.Tabla = "TblVendedores"
                TblTabla.titulo = "Vendedor"
            Case "tblbodegas"
                TblTabla.Tabla = "TblBodegas"
                TblTabla.titulo = "Bodega"
            Case "tblformatosnet"
                TblTabla.Tabla = "TblFormatosNet"
                TblTabla.titulo = "Formato"
                TblTabla.CampoClave1 = 7

            Case "tbltransacciones"
                TblTabla.Tabla = "TblTransacciones"
                TblTabla.titulo = "Transaccion"

            Case Else
                TblTabla.Tabla = TblTabla.Tabla
        End Select

        If PMostrar = True Then
            Select Case LCase(PTabla2)
                Case "tbllocales"
                    TblTabla2.Tabla = "TblLocales"
                    TblTabla2.titulo = "Inmuebles"
                Case Else
                    TblTabla2.Tabla = TblTabla2.Tabla
            End Select
        End If

        TblTabla.TxtClave.Text = PClave
        TblTabla2.TxtClave.Text = PClave2
        TblTabla2.Visible = PMostrar

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Try
            Clave = ""
            Clave2 = ""
        Catch ex As Exception

        End Try

        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar el documento
        Dim Valida As Boolean = False
        Clave = TblTabla.TxtClave.Text
        Clave2 = TblTabla2.TxtClave.Text
        Valida = True
        If Valida = False Then
            'MessageBox.Show(Cl_VariablesGlobales.FormaActual, "Documento No Valido", "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'SpnDocumento.Focus()
        Else

            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()
        End If
    End Sub


End Class