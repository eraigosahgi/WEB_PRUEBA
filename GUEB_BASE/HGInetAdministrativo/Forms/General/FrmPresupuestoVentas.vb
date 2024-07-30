Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmPresupuestoVentas
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim DatFecha As Date
    Dim StrTexto As String
    Dim IntDocumento As String
    Dim IntValor As Double
    Dim StrDetalle As String
    Dim IntConsecutivo As Integer = 0
    Dim IntTipo As Integer = 0

    Dim PosFecha As Byte = 0
    Dim PosDocumento As Byte = 0
    Dim PosValor As Byte = 0
    Dim PosDetalle As Byte = 0
    Dim PosTipo As Byte = 0
    Dim PosCD As Byte = 0
    Dim Campo As String = ""

    Private Sub FrmPresupuesto_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Leave
        Cl_FuncionesBD.ActualizaPpto()
    End Sub



    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LeerDetalle(False)



        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub



    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            Dim Condicion As String
            Condicion = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            Condicion += " And IntAno = " & Cl_VariablesGlobales.AgnoActual
            'Condicion += " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Año" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",IntTransaccion as Transaccion" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",StrVendedor as Vendedor" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrProducto as Producto" & vbCrLf
            StrSql += ",IntCantidad as Cantidad" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            
            StrSql += "From TblPresupuestoVentas" & vbCrLf
            StrSql += Condicion
            HgiArchivosInterfaz1.Condicion = Condicion



            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Año").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables(0).Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmd.ds.Tables(0).Columns("Transaccion").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblTransacciones")
            cmd.ds.Tables(0).Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSucursales")
            cmd.ds.Tables(0).Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCCosto")
            cmd.ds.Tables(0).Columns("SubCCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSubCCosto")
            cmd.ds.Tables(0).Columns("Vendedor").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblVendedores")
            cmd.ds.Tables(0).Columns("Tercero").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblTerceros")
            cmd.ds.Tables(0).Columns("Producto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblProductos")

            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            'DgrDetalle.GridView1.Columns("Ano").Visible = False
            DgrDetalle.GridView1.Columns("Transaccion").Tag = "TblTransacciones"
            DgrDetalle.GridView1.Columns("Sucursal").Tag = "TblSucursales"
            DgrDetalle.GridView1.Columns("CCosto").Tag = "TblCCosto"
            DgrDetalle.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
            DgrDetalle.GridView1.Columns("Vendedor").Tag = "TblVendedores"
            DgrDetalle.GridView1.Columns("Tercero").Tag = "TblTerceros"
            DgrDetalle.GridView1.Columns("Producto").Tag = "TblProductos"
            
            With DgrDetalle.GridView1
                DgrDetalle.Formatogrid(False)
                DgrDetalle.AltoAnchoGrid(800, 800, 15)



            End With

            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub




    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        MostarTotal()
        cmd.GrabarGrid()
    End Sub
    Private Sub DistribuirGrid()
        Dim PTotal As Long
        Try


            With DgrDetalle.GridView1
                PTotal = .GetRowCellValue(.FocusedRowHandle, "Total") / 12
                For j = 7 To 18
                    .SetRowCellValue(.FocusedRowHandle, .Columns.Item(j), PTotal)
                Next j
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MostarTotal()
        Dim PTotal As Double
        Dim Pvalor As Double
        Try




            With DgrDetalle.GridView1
                For j = 7 To 18
                    Try
                        Pvalor = .GetRowCellValue(.FocusedRowHandle, .Columns.Item(j))
                    Catch ex As Exception
                        Pvalor = 0
                    End Try

                    PTotal = PTotal + Pvalor

                Next j
                .SetRowCellValue(.FocusedRowHandle, "Total", PTotal)

            End With
        Catch ex As Exception

        End Try
    End Sub


    Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        If e.KeyCode = Keys.F5 Then
            DistribuirGrid()
        End If
    End Sub

    Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim PstrCondicion As String = ""

        Try
            Respuesta = True
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)
            Select Case PstrCampo
                Case "total"
                Case Else
                    MostarTotal()
            End Select
            If Respuesta = False Then
                e.ErrorText = PstrCondicion
                e.Valid = False
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub HgiArchivosInterfaz1_Importo() Handles HgiArchivosInterfaz1.Importo
        LeerDetalle(True)
    End Sub
End Class