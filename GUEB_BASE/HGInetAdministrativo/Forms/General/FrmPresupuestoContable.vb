Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmPresupuestoContable
   
    Dim cmd As New Cl_EjecutarSQL
   
    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        LeerDetalle(False)

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub TblCCosto_TeclaEnter(ByVal Sender As Object) Handles TblCCosto.TeclaEnter
        LeerDetalle(True)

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
            Condicion += Cl_FuncionesBD.GetCondCombo(TblCCosto, "StrCCosto")
            StrSql = "Select IntEmpresa as Empresa"
            StrSql = StrSql & ",IntAno as Ano"
            StrSql = StrSql & ",StrCuenta as Cuenta"
            StrSql = StrSql & ",StrCuentaNiif as CuentaNIIF"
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



            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Ano").Visible = False

            Select Case Cl_FuncionesBD.GetEmpresaCampoInteger("IntModoGral")
                Case 0
                    DgrDetalle.GridView1.Columns("CuentaNIIF").Visible = False
                Case 1
                    DgrDetalle.GridView1.Columns("Cuenta").Visible = False
                Case Else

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



  
   
End Class