Public Class FrmSeleccionTextoCombo

    Public StrSqlAnos As String
    Public Year As Integer
    Public Periodo As Integer
    Public Sub New(ByRef PLbl As String, PTitulo As String)
        InitializeComponent()
        Me.Text = "HGInet"
        LblTitulo1.Text = PTitulo

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1, 2, 4, 6
                StrSqlAnos = "Select Intano From TblCalendarioAdm" & vbCrLf
            Case 3
                StrSqlAnos = "Select Intano From TblCalendarioNom" & vbCrLf
                StrSqlAnos += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

            Case Else
                StrSqlAnos = "Select Intano From TblCalendarioAdm" & vbCrLf
        End Select
        StrSqlAnos += "Group by IntAno" & vbCrLf
        StrSqlAnos += "Order by IntAno desc" & vbCrLf
        Cl_Funciones.CargarCombo(CboAno, StrSqlAnos)


    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Year = 0
        Periodo = 0
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        Try
            Year = CboAno.EditValue
            Periodo = CboPeriodo.EditValue
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub Ano_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboAno.EditValueChanged
        Dim StrSql As String
        StrSql = "Select IntPeriodo " & vbCrLf
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1, 2, 4, 6
                StrSql += "From TblCalendarioAdm" & vbCrLf
            Case 3
                StrSql += "From TblCalendarioNom" & vbCrLf
            Case Else
                StrSql += "From TblCalendarioAdm" & vbCrLf
        End Select

        StrSql += "Where IntAno = " & CboAno.Text
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 3
                StrSql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            Case Else
        End Select
        StrSql += "Group by IntPeriodo" & vbCrLf
        StrSql += "Order by IntPeriodo desc" & vbCrLf
        Cl_Funciones.CargarCombo(CboPeriodo, StrSql)
    End Sub

End Class