Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmPresupuesto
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
            StrSql = "Select IntEmpresa as Empresa"
            StrSql = StrSql & ",IntAno as Ano"
            StrSql = StrSql & ",StrCuenta as Cuenta"
            StrSql = StrSql & ",StrCuentaNIIF as CuentaNIIF"
            StrSql = StrSql & ",StrSucursal as Sucursal"
            StrSql = StrSql & ",StrCCosto as CCosto"
            StrSql = StrSql & ",StrSubCCosto as SubCCosto"
            StrSql = StrSql & ",IntTotal as Total"
            'StrSql = StrSql & ",IntAcumulado as Acumulado"
            StrSql = StrSql & ",IntValor1 as Valor1"
            StrSql = StrSql & ",IntValor2 as Valor2"
            StrSql = StrSql & ",IntValor3 as Valor3"
            StrSql = StrSql & ",IntValor4 as Valor4"
            StrSql = StrSql & ",IntValor5 as Valor5"
            StrSql = StrSql & ",IntValor6 as Valor6"
            StrSql = StrSql & ",IntValor7 as Valor7"
            StrSql = StrSql & ",IntValor8 as Valor8"
            StrSql = StrSql & ",IntValor9 as Valor9"
            StrSql = StrSql & ",IntValor10 as Valor10"
            StrSql = StrSql & ",IntValor11 as Valor11"
            StrSql = StrSql & ",IntValor12 as Valor12"
            StrSql = StrSql & ",IntValor13 as Valor13"
            
            StrSql = StrSql & " From TblPresupuesto "
            StrSql += Condicion
            HgiArchivosInterfaz1.Condicion = Condicion



            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables(0).Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSucursales")
            cmd.ds.Tables(0).Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCCosto")
            cmd.ds.Tables(0).Columns("SubCCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSubCCosto")

            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Ano").Visible = False

            DgrDetalle.GridView1.Columns("Cuenta").Tag = "TblPlanContablePCGA"
            DgrDetalle.GridView1.Columns("CuentaNIIF").Tag = "TblPlanContableNIIF"
            DgrDetalle.GridView1.Columns("Sucursal").Tag = "TblSucursales"
            DgrDetalle.GridView1.Columns("CCosto").Tag = "TblCCosto"
            DgrDetalle.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"

            If Cl_VariablesGlobales.ModoActual = 0 Then
                DgrDetalle.GridView1.Columns("Cuenta").Caption = "Cuenta"
                DgrDetalle.GridView1.Columns("Cuenta").VisibleIndex = 1
                DgrDetalle.GridView1.Columns("CuentaNIIF").VisibleIndex = 2
            Else
                DgrDetalle.GridView1.Columns("Cuenta").Caption = "CuentaPCGA"
                DgrDetalle.GridView1.Columns("CuentaNIIF").Caption = "Cuenta"
                DgrDetalle.GridView1.Columns("Cuenta").VisibleIndex = 2
                DgrDetalle.GridView1.Columns("CuentaNIIF").VisibleIndex = 1
            End If

            Select Case Cl_FuncionesBD.GetEmpresaCampoInteger("IntModoGral")
                Case 0
                    DgrDetalle.GridView1.Columns("CuentaNIIF").Visible = False
                Case 1
                    DgrDetalle.GridView1.Columns("Cuenta").Visible = False

            End Select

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
                For j = 8 To 19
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
                For j = 8 To 19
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