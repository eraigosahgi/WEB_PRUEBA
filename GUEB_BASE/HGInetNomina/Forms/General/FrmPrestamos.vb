Imports FworkHgi
Imports System.Xml
Public Class FrmPrestamos
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL

    Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Dim StrSql As String
        Try
            StrSql = "Insert Into TblPrestamos(IntDocumento,StrEmpleado,IntAno,IntPeriodo,StrConcepto,StrObservaciones,IntValor,IntCuota,IntTasa)" & vbCrLf
            StrSql += "Select " & CInt(TxtIdPrestamo.Text) & vbCrLf
            StrSql += ",'" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += ",'" & TblConcepto.TxtClave.Text & "'" & vbCrLf
            StrSql += ",'" & Observacion.Text & "'" & vbCrLf
            StrSql += "," & CDbl(TxtValor.EditValue) & vbCrLf
            StrSql += "," & CDbl(TxtCuota.EditValue) & vbCrLf
            StrSql += "," & CDbl(TxtTasa.EditValue) & vbCrLf

            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            LeerDetalle(True)
            PonerCeros()




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select StrEmpleado as Empleado"
            StrSql += ",StrConcepto as Concepto" & vbCrLf
            StrSql += ",IntDocumento as Documento" & vbCrLf

            StrSql += ",IntAno as Año" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql += ",IntCuota as Cuota" & vbCrLf
            StrSql += ",IntTasa as Tasa" & vbCrLf
            StrSql += ",StrObservaciones as Observacion" & vbCrLf
            StrSql += "From TblPrestamos" & vbCrLf
            'StrSql += "Where StrEmpleado = '" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
            StrSql += "Where IntAno >=0 " & vbCrLf
            StrSql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            StrSql += Cl_FuncionesBD.GetCondCombo(TblConcepto, "StrConcepto")
            'If Len(TblConcepto.TxtClave.Text) > 0 Then
            'StrSql += "And StrConcepto = '" & TblConcepto.TxtClave.Text & "'" & vbCrLf
            'End If
            StrSql += "Order by IntAno,IntPeriodo,StrConcepto" & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Cuota").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Tasa").DefaultValue = 0
            With DgrDetalle.GridView1
                '.Columns("Valor").Width = 100
                DgrDetalle.Formatogrid(False)
                DgrDetalle.AltoAnchoGrid(1500, 1500, 10)
                '.Columns("Caso").DisplayFormat.FormatString = "#"
                '.Columns("Valor").DisplayFormat.FormatString = Formato
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub FormatoGrid()

        

    End Sub



    Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles TblConcepto.TeclaEnter, TblEmpleado.TeclaEnter
        Try
            LeerDetalle(True)
            
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PonerCeros()
        TxtIdPrestamo.EditValue = 0
        TxtValor.EditValue = 0
        TxtCuota.EditValue = 0
        TxtTasa.EditValue = 0

    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGrid(True)
    End Sub

    Private Sub BtnCalcular_Click(sender As Object, e As EventArgs) Handles BtnCalcular.Click
        Dim PeriodicidadNomina As Integer
        Try
            TxtValorMes.Text = Pmt(TxtInteresFinanciacion.EditValue, TxtMeses.EditValue, TxtValorfinanciacion.EditValue * -1)
            'TxtValorMes.Text = Cl_FuncionesValores.RedondearABase(TxtValorMes.Text, 1, 0)
            TxtValorMes.Text = Decimal.Round(TxtValorMes.Text, 0, MidpointRounding.AwayFromZero)

            PeriodicidadNomina = Cl_FuncionesBD.GetEmpresaCampoInteger("IntIntervalo")
            Select Case PeriodicidadNomina
                ' Semanal
                Case 0
                    TxtValorPeriodo.Text = Decimal.Round(CInt(TxtValorMes.Text) / 4, 0, MidpointRounding.AwayFromZero)
                '"Decada"
                Case 1
                    TxtValorPeriodo.Text = Decimal.Round((CInt(TxtValorMes.Text) / 3), 0, MidpointRounding.AwayFromZero)
                 '"Catorcena" "Quincena"
                Case 2, 3
                    TxtValorPeriodo.Text = Decimal.Round((CInt(TxtValorMes.Text) / 2), 0, MidpointRounding.AwayFromZero)

                '"Mes"
                Case 4
                    TxtValorPeriodo.Text = TxtValorMes.Text
            End Select
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Private Sub BtnAdicionar_Click(sender As Object, e As EventArgs) Handles BtnAdicionar.Click
        Dim StrSql As String
        Try
            StrSql = "Insert Into TblPrestamos(IntDocumento,StrEmpleado,IntAno,IntPeriodo,StrConcepto,StrObservaciones,IntValor,IntCuota,IntTasa, IntTipo)" & vbCrLf
            StrSql += "Select " & CInt(TxtIdPrestamo.Text) & vbCrLf
            StrSql += ",'" & TblEmpleado.TxtClave.Text & "'" & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += ",'" & TblConcepto.TxtClave.Text & "'" & vbCrLf
            StrSql += ",'" & ObservacionFinanciacion.Text & "'" & vbCrLf
            StrSql += "," & CDbl(TxtValorfinanciacion.EditValue) & vbCrLf
            StrSql += "," & CDbl(TxtValorPeriodo.EditValue) & vbCrLf
            StrSql += "," & CDbl(TxtInteresFinanciacion.EditValue) & vbCrLf
            StrSql += ",1" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            LeerDetalle(True)
            PonerCeros()




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
End Class