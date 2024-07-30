Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_FrmNPrimaServicios
    Private forma As FrmNPrimaServicios
    Private cmd As Cl_EjecutarSQL
    Dim Semestre As String

    Public Sub New(ByVal form As FrmNPrimaServicios)
        forma = form
        Semestre = Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle()
        Try
            Dim StrSql As String
            StrSql = "select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntSemestre as Semestre" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",IntDocumento as Documento" & vbCrLf
            StrSql += ",IntDias as Dias" & vbCrLf
            StrSql += ",IntSalario as Base" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf

            StrSql += "From TblPrimaSem" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntSemestre = " & Semestre & vbCrLf
            
            forma.HgiGrid1.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("semestre").DefaultValue = Semestre



            With forma.HgiGrid1.GridView1
                .OptionsView.ShowFooter = True
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Semestre").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"
                forma.HgiGrid1.Formatogrid(False)
                forma.HgiGrid1.AltoAnchoGrid(1500, 1500, 10)
                forma.HgiGrid1.PonerTotalGrid("Valor", 1)
                forma.HgiGrid1.Focus()




            End With



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    
    Public Sub CambiaFila()
        Try
            With forma.HgiGrid1.GridView1
                forma.TblEmpleado.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Empleado")
            End With
        Catch ex As Exception

        End Try
    End Sub

    Public Sub guardar()
        cmd.GrabarGrid()
        
    End Sub

    
End Class
