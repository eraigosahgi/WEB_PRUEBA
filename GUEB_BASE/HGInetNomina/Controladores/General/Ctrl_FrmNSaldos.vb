Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_FrmNSaldos
    Private forma As FrmNsaldos
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmNsaldos)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle()
        Try
            Dim StrSql As String
            StrSql = "select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",StrConcepto as Concepto" & vbCrLf
            StrSql += ",IntDocumento as Documento" & vbCrLf
            StrSql += ",IntSaldoAnterior as SaldoAnt" & vbCrLf
            StrSql += ",IntIngresos as Prestamos" & vbCrLf
            StrSql += ",IntCuota as Cuota"
            StrSql += ",IntSalidas as PagoCapital" & vbCrLf
            StrSql += ",IntInteres as Interes"
            StrSql += ",IntSaldoActual as Saldo" & vbCrLf
            'StrSql = StrSql & ",IntCuota as Cuota"
            'StrSql = StrSql & ",IntCuotaFija as CuotaFija"
            'StrSql = StrSql & ",IntTasa as Tasa"

            StrSql += "From TblSaldosNom" & vbCrLf
            
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += "And StrEmpleado = '" & forma.XmEmpleado.TxtClave.Text & "'" & vbCrLf

            forma.HgiGrid1.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmd.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.XmEmpleado.TxtClave.Text
            cmd.ds.Tables("TB1").Columns("Documento").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("SaldoAnt").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Prestamos").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("PagoCapital").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Saldo").DefaultValue = 0
            'cmd.ds.Tables("TB1").Columns("Cuota").DefaultValue = 0
            'cmd.ds.Tables("TB1").Columns("CuotaFija").DefaultValue = 0
            'cmd.ds.Tables("TB1").Columns("Tasa").DefaultValue = 0
            forma.HgiGrid1.GridView1.Columns("Concepto").Tag = "TblConceptosNom"
            forma.HgiGrid1.GridView1.Columns("Empresa").Visible = False
            forma.HgiGrid1.GridView1.Columns("Ano").Visible = False
            forma.HgiGrid1.GridView1.Columns("Periodo").Visible = False
            forma.HgiGrid1.GridView1.Columns("Empleado").Visible = False


            forma.HgiGrid1.Formatogrid(False)
            'DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.FormatoValor)


            'forma.HgiGrid1.GridView1.Columns("Tasa").DisplayFormat.FormatString = "p2"

            forma.HgiGrid1.AltoAnchoGrid(1000, 1000, 8)
            forma.HgiGrid1.GridView1.FocusedColumn = forma.HgiGrid1.GridView1.Columns("Empleado")



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Public Sub DatosFijosGrid()
        Try
            With forma.HgiGrid1.GridView1
                .SetRowCellValue(.FocusedRowHandle, "IntAno", Cl_VariablesGlobales.AgnoActual)
                .SetRowCellValue(.FocusedRowHandle, "IntPeriodo", Cl_VariablesGlobales.PeriodoActual)
                .SetRowCellValue(.FocusedRowHandle, "StrEmpleado", forma.XmEmpleado.TxtClave.Text)

            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub CambiaFila()
        Try
            With forma.HgiGrid1.GridView1
                'If .FocusedRowHandle > 0 Then
                forma.XmConcepto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")

                'End If
            End With
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub guardar()
        cmd.GrabarGrid()
        
    End Sub

    

End Class
