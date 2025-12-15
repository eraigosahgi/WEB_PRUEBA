Public Class FrmMensajeErrorGrid
    Public StrError As String = ""
    Public dt As DataTable

    Private Sub FrmMensajeError_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Cl_Funciones.PararBarraProgreso()




        HgiGrid1.DataSource = dt

        HgiGrid1.Formatogrid(False)

        'HgiGrid1, 600, 600, 7)

        HgiGrid1.GridView1.BestFitColumns()
        Cl_Funciones.PararBarraProgreso()
        Me.BtnCopiarPortapapeles.Focus()

    End Sub
    Private Sub BtnCopiarPortapapeles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCopiarPortapapeles.Click
        Dim Archivo As String = ""
        Try

        
            Archivo = Cl_VariablesGlobales.RutaTempo & "\Errores.xls"
            HgiGrid1.ExportToXls(Archivo)
            Cl_FuncionesArchivos.AbrirArchivo(Archivo)
        Catch ex As Exception
            Dim StrMsg As String
            StrMsg = "No es posible Accesar al Archivo " & Archivo & vbCrLf
            StrMsg += "Favor Verifique e intente Nuevamente" & vbCrLf

            Cl_FuncionesForms.MensajeCritico( StrMsg)
            'Cl_FuncionesForms.MensajeCritico(ex.InnerException.ToString)
        End Try
        'If HgiMemoText1.SelectionLength = 0 Then
        '    HgiMemoText1.SelectAll()
        'End If
        '' Copiamos la selección en el portapapeles
        'HgiMemoText1.Copy()
        'MessageBox.Show(Cl_VariablesGlobales.FormaActual,"El error ha sido copiado satisfactoriamente al portapapeles", "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Aceptar.Click
        Me.Close()
    End Sub

    Private Sub HgiGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiGrid1.Click

    End Sub
End Class