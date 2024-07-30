Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_APerturaLocales
    Private forma As FrmAPerturaLocales
    Private cmd As Cl_EjecutarSQL
    'Dim Formato As New DevExpress.XtraEditors.Repository.RichTextEditHorizontalScrollbarOptions


    Public Sub New(ByVal form As FrmAperturaLocales)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String


            StrSql = " select Local"
            StrSql = StrSql & ",Fecha "
            StrSql = StrSql & ",NoAbrio "
            StrSql = StrSql & ",NoCApertura"
            StrSql = StrSql & ",NoCCierre"
            StrSql = StrSql & ",HoraAp as Hora"

            StrSql = StrSql & ",Funcionario "
            StrSql = StrSql & ",Observaciones "
            StrSql = StrSql & " From TblLocalesApertura"
            StrSql = StrSql & " Where Local = '" & forma.Local.TxtClave.Text & "'"
            StrSql = StrSql & " And cast(left(Fecha,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "'"
            StrSql = StrSql & " And '" & Cl_VariablesGlobales.FechaFinal & "'"
            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("NoAbrio").DefaultValue = False
            cmd.ds.Tables(0).Columns("NoCApertura").DefaultValue = False
            cmd.ds.Tables(0).Columns("NoCCierre").DefaultValue = False
            forma.DgrDetalle.GridView1.Columns("Local").Visible = False
            forma.DgrDetalle.Formatogrid(False)
            forma.DgrDetalle.AltoAnchoGrid(forma.PanelPPal.Width - 30, forma.PanelPPal.Width - 30, 10)
            forma.DgrDetalle.GridView1.Columns("Fecha").Width = 80
            forma.DgrDetalle.GridView1.FocusedColumn = forma.DgrDetalle.GridView1.Columns("Fecha")
            'forma.DgrDetalle.GridView1.Columns("Hora").ColumnEdit = Formato

            If Foco = True Then
                forma.DgrDetalle.Focus()
            End If




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Public Sub DatosFijosGrid()

        Try
            'Dim StrUnidad As String
            With forma.DgrDetalle.GridView1
                'StrUnidad = .GetRowCellDisplayText(.FocusedRowHandle, "Unidad")
                .SetRowCellValue(.FocusedRowHandle, "Local", forma.Local.TxtClave.Text)
                '.SetRowCellValue(.FocusedRowHandle, "Empresa", Cl_VariablesGlobales.EmpresaActual)
                '.SetRowCellValue(.FocusedRowHandle, "Transaccion", forma.Transaccion.TxtClave.Text)
                '.SetRowCellValue(.FocusedRowHandle, "Documento", Val(forma.Documento.Text))
                'If .Columns("Unidad").Visible = False Or StrUnidad = "" Then
                ' .SetRowCellValue(.FocusedRowHandle, "Unidad", Cl_FuncionesBD.ProductoUnidad(.GetRowCellDisplayText(.FocusedRowHandle, "Producto")))
                'End If



            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub CambiaFila()
        Try
            cmd.GrabarGrid()
            With forma.DgrDetalle.GridView1
                'If .FocusedRowHandle > 0 Then
                'forma.Producto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Producto")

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
                    Cl_FuncionesForms.MensajeCritico( str)
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub


End Class
