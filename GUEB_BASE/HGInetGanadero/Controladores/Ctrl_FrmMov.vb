Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_FrmMov
    Private forma As FrmMov
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmMov)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle()
        Try
            Dim StrSql As String
            StrSql = " select * from TblSaldosNomina "

            StrSql = StrSql & " Where IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrSql = StrSql & " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
            StrSql = StrSql & " And StrEmpleado = '" & forma.XmEmpleado.TxtClave.Text & "'"

            forma.HgiGrid1.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            'forma.HgiGrid1.Focus()
            FormatoGrid()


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
                forma.XmConcepto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "StrConcepto")

                'End If
            End With
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub guardar()
        '        Dim comandos As SqlCommandBuilder = New SqlCommandBuilder(MiAdaptador)
        Dim str As String
        Try
            If cmd.ds.HasChanges Then
                str = cmd.ActualizarDatosDataSet(cmd.ds, "TB1")
                If str = "OK" Then
                    '                Cl_FuncionesForms.MensajeSatisfactorio("El registro se guardo con éxito")
                Else
                    Cl_FuncionesForms.MensajeCritico(str)
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Public Sub FormatoGrid()
        Dim SumaGrupo As GridGroupSummaryItemCollection
        SumaGrupo = New GridGroupSummaryItemCollection(forma.HgiGrid1.GridView1)

        Dim ColTotal As Columns.GridColumn = Nothing



        With forma.HgiGrid1.GridView1
            .Columns(0).Visible = False
            .Columns(1).Visible = False
            .Columns(2).Visible = False
            .Columns(5).Visible = False
            .Columns(6).Visible = False
            .Columns(7).Visible = False

            forma.HgiGrid1.Formatogrid(False)


            forma.HgiGrid1.AltoAnchoGrid(1000, 1000, 4)
            'ColTotal = forma.HgiGrid1.GridView1.Columns(8)
            'ColTotal.SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
            'ColTotal.SummaryItem.DisplayFormat = "{0:#,###}"
            'SumaGrupo.Add(SummaryItemType.Sum, ColTotal.FieldName, ColTotal, "{0:#,###}")
            '.GroupSummary.Assign(SumaGrupo)
            .FocusedColumn = .Columns(3)


        End With

    End Sub

End Class
