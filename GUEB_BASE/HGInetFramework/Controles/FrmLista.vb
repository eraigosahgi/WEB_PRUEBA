Option Explicit On
Public Class FrmLista
    Dim MstrFiltro As String
    ''' <summary>
    ''' Tipo de Búsqueda si por D = Descripcióon o Po C = código
    ''' </summary>
    ''' <remarks></remarks>
    Public Tipo As String = "D"
    Public lector As BindingSource
    Dim j As Integer







    Private Sub Form_Load()
        Cl_VariablesGlobales.GStrDatoCombo = vbNullString
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    Public Sub Cargar()
        Cl_VariablesGlobales.GStrDatoCombo = vbNullString
        lector = New BindingSource

        Cl_Funciones.LlenarLista(Lista, Cl_VariablesGlobales.GStrTabla, Cl_VariablesGlobales.GStrCampoDes)
        lector.DataSource = Lista.DataSource
        lector.Sort = Cl_VariablesGlobales.GStrCampoDes
        Lista.DataSource = lector.DataSource

    End Sub
    Private Sub Seleccionar()
        If Tipo = "D" Then
            '            Cl_VariablesGlobales.GStrDatoCombo = Cl_Funciones.ConsultarCodigo(Cl_VariablesGlobales.GStrTabla, CboCombo.Text, Cl_VariablesGlobales.GStrCampoDes)
        Else
            '           Cl_VariablesGlobales.GStrDatoCombo = CboCombo.Text
        End If
        Dim StrLista As String = ""
        Dim StrItem As String = ""


        'StrLista = "''"
        For j = 0 To (Lista.Items.Count - 1)
            If Lista.GetItemChecked(j) = True Then
                Dim ITEMSEL As DataRowView
                ITEMSEL = Lista.Items(j)
                StrItem = ITEMSEL.Item(0).ToString
                If Len(StrLista) > 0 Then

                    StrLista += ","
                End If
                StrLista += Cl_Funciones.ConsultarCodigo(Cl_VariablesGlobales.GStrTabla, StrItem, "", "", Cl_VariablesGlobales.GStrCampoDes)



                'StrLista = StrLista & ",'" & Cl_Funciones.ConsultarCodigo(Cl_VariablesGlobales.GStrTabla, StrItem, "", Cl_VariablesGlobales.GStrCampoDes) & "'"

            End If
        Next






        Cl_VariablesGlobales.GStrDatoCombo = StrLista
        Me.Close()
    End Sub



    'Private Sub CboCombo_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboCombo.KeyDown
    '    If e.KeyCode = 115 Then
    '        Call Cl_Funciones.LlenarCombo(CboCombo, Cl_VariablesGlobales.GStrTabla1, TxtParam1.Text, , CboCombo.Text)
    '    End If
    'End Sub



    Private Sub FrmLista_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cargar()
    End Sub

    Private Sub Lista_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Lista.KeyPress
        Dim KeyAscii As Integer = Asc(e.KeyChar)
        If KeyAscii = 13 Or KeyAscii = 27 Then
            Seleccionar()
        End If
    End Sub


    Private Sub Lista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lista.SelectedIndexChanged

    End Sub


    Private Sub ChkTodos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkTodos.CheckedChanged

    End Sub

    Private Sub ChkTodos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkTodos.Click
        For j = 0 To (Lista.Items.Count - 1)
            Lista.SetItemChecked(j, ChkTodos.Checked)


        Next
    End Sub
End Class
