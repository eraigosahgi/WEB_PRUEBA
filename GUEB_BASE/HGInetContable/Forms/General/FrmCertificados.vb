Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmCertificados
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
    'Dim FmtMemo1 As DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit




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
            Dim StrCondicion As String
            StrCondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual
            'StrCondicion += "And StrCuenta = '" & TblCuenta1.TxtClave.Text & "'" & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(TblCuenta, "StrCuenta")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTercero, "StrTercero")
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",StrCuenta as Cuenta" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf

            StrSql += ",IntValorRet as Retencion" & vbCrLf
            StrSql += ",IntValorCer as Certificado" & vbCrLf
            StrSql += ",IntValorRet - IntValorCer as Diferencia" & vbCrLf
            StrSql += ",StrObservaciones as Observaciones" & vbCrLf
            StrSql += "From TblCertificadosRet" & vbCrLf
            StrSql += StrCondicion
            


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables(0).Columns("Periodo").DefaultValue = Cl_VariablesGlobales.AgnoActual
            'cmd.ds.Tables(0).Columns("Cuenta").DefaultValue = TblCuenta1.TxtClave.Text
            
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Ano").Visible = False
            DgrDetalle.GridView1.Columns("Periodo").Visible = False
            'DgrDetalle.GridView1.Columns("Cuenta").Visible = False

            DgrDetalle.GridView1.Columns("Tercero").Tag = "TblTerceros"
            DgrDetalle.GridView1.Columns("Cuenta").Tag = "TblPlanContable"
            
            With DgrDetalle
                .Formatogrid(False)
                DgrDetalle.AltoAnchoGrid(430, 800, 16)



            End With
            'DgrDetalle.GridView1.Columns("Observaciones").ColumnEdit = FmtMemo1
            DgrDetalle.GridView1.Columns("Observaciones").ColumnEdit = Cl_VariablesGlobales.FormatoMemo
            DgrDetalle.PonerTotalGrid("Retencion", 1)
            DgrDetalle.PonerTotalGrid("Certificado", 1)
            DgrDetalle.PonerTotalGrid("Diferencia", 1)

            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub





    Private Sub CmdCargar_Click(sender As Object, e As EventArgs) Handles CmdCargar.Click
        Cargar1()
        Cargar2()
        LeerDetalle(True)
    End Sub
    Private Sub XCargar()
        Dim Strcondicion As String
        Strcondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strcondicion += "And Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strcondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        'Strcondicion += "And StrCuenta = '" & TblCuenta.TxtClave.Text & "'" & vbCrLf
        Strcondicion += Cl_FuncionesBD.GetCondCombo(TblCuenta, "StrCuenta")


        Strsql = "Delete From TblCertificadosReT" & vbCrLf
        Strsql += Strcondicion
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "Insert into TblCertificadosReT(IntEmpresa,IntAno,IntPeriodo,StrTercero,StrCuenta,IntValorRet)" & vbCrLf
        Strsql += "Select IntEmpresa"
        Strsql += ",IntAno"
        Strsql += ",IntPeriodo"
        Strsql += ",StrTercero"
        Strsql += ",StrCuenta"
        Strsql += ",Sum(IntSaldo)" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += "From QryConSaldosNIIF" & vbCrLf
        Else
            Strsql += "From QryConSaldosPCGA" & vbCrLf
        End If

        Strsql += Strcondicion

        Strsql += "Group by IntEmpresa,IntAno,IntPeriodo,StrTercero,StrCuenta" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Private Sub Cargar1()
        Dim Strcondicion As String
        Strcondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strcondicion += "And Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strcondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strcondicion += Cl_FuncionesBD.GetCondCombo(TblCuenta, "StrCuenta")


        Strsql = "Delete From TblCertificadosReTW" & vbCrLf
        'Strsql += Strcondicion
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "Insert into TblCertificadosReTW(StrTercero,StrCuenta,IntValorRet)" & vbCrLf
        Strsql += "Select StrTercero"
        Strsql += ",StrCuenta"
        Strsql += ",Sum(IntSaldo)" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += "From QryConSaldosNIIF" & vbCrLf
        Else
            Strsql += "From QryConSaldosPCGA" & vbCrLf
        End If

        Strsql += Strcondicion

        Strsql += "Group by StrTercero,StrCuenta" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Private Sub Cargar2()
        Dim Strcondicion1 As String
        Strcondicion1 = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strcondicion1 += "And Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strcondicion1 += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strcondicion1 += Cl_FuncionesBD.GetCondCombo(TblCuenta, "TblCertificadosReT.StrCuenta")



        Strsql = "Delete From TblCertificadosReT" & vbCrLf
        Strsql += Strcondicion1
        Strsql += "And IntValorCer = 0" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "Insert into TblCertificadosReT(IntEmpresa,IntAno,IntPeriodo,StrTercero,StrCuenta,IntValorRet)" & vbCrLf
        'Strsql += "Select IntEmpresa"
        'Strsql += ",IntAno"
        'Strsql += ",IntPeriodo"
        Strsql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf

        Strsql += ",TblCertificadosReTW.StrTercero" & vbCrLf
        Strsql += ",TblCertificadosReTW.StrCuenta" & vbCrLf
        Strsql += ",TblCertificadosReTW.IntValorRet" & vbCrLf
        Strsql += "From TblCertificadosReTW" & vbCrLf
        Strsql += "Where strtercero + '-' + strCuenta  not In (SElect strtercero + '-' + strCuenta From TblCertificadosRet" & vbCrLf
        Strsql += Strcondicion1
        Strsql += ")"

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "Update TblCertificadosReT" & vbCrLf
        Strsql += "Set TblCertificadosReT.IntValorRet = TblCertificadosReTW.IntValorRet" & vbCrLf
        Strsql += "From TblCertificadosReTW" & vbCrLf
        Strsql += "Inner join TblCertificadosReT" & vbCrLf
        Strsql += "On TblCertificadosReTW.StrTercero = TblCertificadosReT.StrTercero" & vbCrLf
        Strsql += "And TblCertificadosReTW.StrCuenta = TblCertificadosReT.StrCuenta" & vbCrLf
        Strsql += Strcondicion1
        
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Private Sub XCargar2()
        Dim Strcondicion1 As String
        Strcondicion1 = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strcondicion1 += "And Intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strcondicion1 += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strcondicion1 += Cl_FuncionesBD.GetCondCombo(TblCuenta, "TblCertificadosReT.StrCuenta")



        Strsql = "Delete From TblCertificadosReT" & vbCrLf
        Strsql += Strcondicion1
        Strsql += "And IntValorCer = 0" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "Insert into TblCertificadosReT(IntEmpresa,IntAno,IntPeriodo,StrTercero,StrCuenta,IntValorRet)" & vbCrLf
        'Strsql += "Select IntEmpresa"
        'Strsql += ",IntAno"
        'Strsql += ",IntPeriodo"
        Strsql += "Select " & Cl_VariablesGlobales.EmpresaActual
        Strsql += "," & Cl_VariablesGlobales.AgnoActual
        Strsql += "," & Cl_VariablesGlobales.PeriodoActual

        Strsql += ",TblCertificadosReTW.StrTercero"
        Strsql += ",TblCertificadosReTW.StrCuenta"
        Strsql += ",TblCertificadosReTW.IntValorRet" & vbCrLf
        Strsql += "From TblCertificadosReTW" & vbCrLf
        Strsql += "Left join TblCertificadosReT" & vbCrLf
        Strsql += "On TblCertificadosReTW.StrTercero = TblCertificadosReT.StrTercero" & vbCrLf
        Strsql += "And TblCertificadosReTW.StrCuenta = TblCertificadosReT.StrCuenta" & vbCrLf
        Strsql += "where TblCertificadosReT.StrTercero is null" & vbCrLf
        Strsql += "or TblCertificadosReT.Strcuenta is null" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "Update TblCertificadosReT" & vbCrLf
        Strsql += "Set TblCertificadosReT.IntValorRet = TblCertificadosReTW.IntValorRet" & vbCrLf
        Strsql += "From TblCertificadosReTW" & vbCrLf
        Strsql += "Inner join TblCertificadosReT" & vbCrLf
        Strsql += "On TblCertificadosReTW.StrTercero = TblCertificadosReT.StrTercero" & vbCrLf
        Strsql += "And TblCertificadosReTW.StrCuenta = TblCertificadosReT.StrCuenta" & vbCrLf
        Strsql += Strcondicion1

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub

    Private Sub TblCuenta_TeclaEnter(Sender As Object) Handles TblCuenta.TeclaEnter, TblTercero.TeclaEnter
        LeerDetalle(True)
    End Sub

    Private Sub DgrDetalle_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        mostrartabla()
    End Sub
    Private Sub MostrarTabla()
        With DgrDetalle.GridView1
            TblTerceros1.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
            TblCuentas.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cuenta")

        End With
    End Sub

    Private Sub DgrDetalle_Guardar(sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGrid()
    End Sub

    Private Sub DgrDetalle_Click(sender As Object, e As EventArgs) Handles DgrDetalle.Click

    End Sub
End Class