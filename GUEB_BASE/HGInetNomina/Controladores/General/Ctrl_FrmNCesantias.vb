Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_FrmNCesantias
    Private forma As FrmNCesantias
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmNCesantias)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle()
        Try
            Dim StrSql As String
            StrSql = " select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",IntDocumento as Documento" & vbCrLf
            StrSql += ",IntDiasLab as DiasLab" & vbCrLf
            StrSql += ",IntDiasPag as DiasPag" & vbCrLf
            StrSql += ",IntSalario as Salario" & vbCrLf
            StrSql += ",IntValor as Cesantias" & vbCrLf
            StrSql += ",IntIntereses as Intereses" & vbCrLf
            StrSql += ",IntPago as Pago" & vbCrLf
            StrSql += "from TblCesantiasAno "
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual


            forma.HgiGrid1.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            With forma.HgiGrid1.GridView1
                .OptionsView.ShowFooter = True
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"
                forma.HgiGrid1.Formatogrid(False)
                forma.HgiGrid1.AltoAnchoGrid(1500, 1500, 10)
                .FocusedColumn = .Columns("Empleado")
                forma.HgiGrid1.PonerTotalGrid("Cesantias", 1)
                forma.HgiGrid1.PonerTotalGrid("Intereses", 1)
                forma.HgiGrid1.PonerTotalGrid("Pago", 1)
            End With



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Public Sub DatosFijosGrid()
        Try
            With forma.HgiGrid1.GridView1
                .SetRowCellValue(.FocusedRowHandle, "IntAno", Cl_VariablesGlobales.AgnoActual)
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub CambiaFila()
        Try
            With forma.HgiGrid1.GridView1
                'If .FocusedRowHandle > 0 Then
                forma.XmEmpleado.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Empleado")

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
