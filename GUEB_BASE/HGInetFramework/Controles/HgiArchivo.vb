
Public Class HgiArchivo
    Inherits System.Windows.Forms.UserControl
    Private PTipoDialogo As Byte
    Private PArchivos As String = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (*.csv)|*.csv|EDI (*.hse)|*.hse"
    Private PTitulo As String = "Archivo"
    Private PEsCopia As Boolean
    Event CambiaArchivo(ByVal sender As System.Object, ByVal e As EventArgs)
    Public Property TipoDialogo() As Byte
        Get
            TipoDialogo = PTipoDialogo
        End Get
        Set(ByVal Value As Byte)
            PTipoDialogo = Value
        End Set
    End Property
    Public Property EsCopia() As Boolean
        Get
            EsCopia = Pescopia
        End Get
        Set(ByVal Value As Boolean)
            Pescopia = Value
        End Set
    End Property
    Public Property Archivos() As String
        Get
            Archivos = PArchivos
        End Get
        Set(ByVal Value As String)
            PArchivos = Value
        End Set
    End Property
    Public Property Titulo() As String
        Get
            Titulo = PTitulo
        End Get
        Set(ByVal Value As String)
            PTitulo = Value
            LblArchivo.Text = PTitulo
        End Set
    End Property

    Private Sub BtnArchivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnArchivo.Click
        Dim StrArchivos As String
        'StrArchivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (*.csv)|*.csv|EDI (*.hse)|*.hse"
        StrArchivos = PArchivos
        LblArchivo.Text = PTitulo
        Try
            With Me
                If EsCopia Then
                    '.SaveFileDialog1.InitialDirectory = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaCopias")
                    '.OpenFileDialog1.InitialDirectory = .SaveFileDialog1.InitialDirectory
                Else
                    '.SaveFileDialog1.InitialDirectory = Cl_VariablesGlobales.Ruta1
                    '.OpenFileDialog1.InitialDirectory = .SaveFileDialog1.InitialDirectory
                End If




                Select Case TipoDialogo
                    Case 0

                        .OpenFileDialog1.FileName = ""
                        .OpenFileDialog1.Filter = StrArchivos
                        .OpenFileDialog1.ShowDialog()
                        TxtArchivo.Text = .OpenFileDialog1.FileName
                    Case 1
                        .SaveFileDialog1.FileName = TxtArchivo.Text
                        .SaveFileDialog1.Filter = StrArchivos
                        .SaveFileDialog1.ShowDialog()

                        TxtArchivo.Text = .SaveFileDialog1.FileName
                    Case 3
                        .FolderBrowserDialog1.ShowDialog()
                        '.SaveFileDialog1.Filter = StrArchivos
                        '.SaveFileDialog1.ShowDialog()
                        TxtArchivo.Text = .FolderBrowserDialog1.SelectedPath
                End Select


            End With
        Catch ex As Exception

        End Try
    End Sub

    
    Private Sub HgiArchivo_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize

        TxtArchivo.Width = Me.Width - BtnArchivo.Width - TxtArchivo.Left - 2
        BtnArchivo.Left = TxtArchivo.Left + TxtArchivo.Width + 2
    End Sub

    Private Sub TxtArchivo_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtArchivo.EditValueChanged
        RaiseEvent CambiaArchivo(Me, New EventArgs)
    End Sub
End Class
