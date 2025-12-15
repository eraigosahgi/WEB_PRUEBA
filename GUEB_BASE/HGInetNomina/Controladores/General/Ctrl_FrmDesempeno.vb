Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_FrmDesempeno
    Private forma As FrmDesempeno
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmDesempeno)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle()
        Try
            Dim StrSql As String
            StrSql = "Select IntAno as Ano" & vbCrLf
            StrSql += ",StrPeriodo as Periodo" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",IntEvaluacion as Evaluacion" & vbCrLf
            StrSql += ",IntCalificacion as Calificacion" & vbCrLf
            StrSql += "from TblEmpleadoEvaluacion" & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And StrPeriodo = '" & forma.TxtPeriodo.Text & "'" & vbCrLf
            StrSql += "And StrEmpleado = '" & forma.TblEmpleados1.TxtClave.Text & "'" & vbCrLf


            'StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual


            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleados1.TxtClave.Text
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = forma.TxtPeriodo.Text






            With forma.DgrDetalle.GridView1
                .OptionsView.ShowFooter = True
                .OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
                .OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False

                .Columns("Ano").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Empleado").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"
                .Columns("Evaluacion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblEvaluacion", 2)
                .Columns("Evaluacion").OptionsColumn.AllowFocus = False


                forma.DgrDetalle.Formatogrid(False)
                .Columns("Evaluacion").Width = 400
                .Columns("Evaluacion").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                forma.DgrDetalle.AltoAnchoGrid(1500, 1500, 10)

                '.FocusedColumn = .Columns("Empleado")
                forma.DgrDetalle.PonerTotalGrid("Calificacion", 3)
                'forma.DgrDetalle.PonerTotalGrid("Intereses", 1)
                forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("Calificacion")
                '    DgrDetalle.GridView1.MoveLast()
                forma.DgrDetalle.Focus()


            End With



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    
   

    Public Sub guardar()
        cmd.GrabarGrid()

    End Sub



End Class
