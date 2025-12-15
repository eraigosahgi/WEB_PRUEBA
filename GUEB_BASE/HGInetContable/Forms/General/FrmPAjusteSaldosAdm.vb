Option Explicit On
Imports FworkHgi

Public Class FrmPAjusteSaldosAdm

	Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL

	Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        DatFecha.EditValue = Cl_VariablesGlobales.FechaFinal
    End Sub


	Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id" & vbCrLf
            StrSql += ",IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntModo as Modo" & vbCrLf
            StrSql += ",StrCInicial as CuentaInicial" & vbCrLf
            StrSql += ",StrCFinal as CuentaFinal" & vbCrLf
            StrSql += ",IntTipo as N" & vbCrLf
            StrSql += ",StrCDestino as CuentaDestino" & vbCrLf
            StrSql += ",IntVisible as Visible" & vbCrLf
            StrSql += ",IntGrupo as Grupo" & vbCrLf
			StrSql += ",IntValor as AjustePeso" & vbCrLf
            StrSql += "From TblParCierreAnual " & vbCrLf
            StrSql += "Where IntGrupo = '" & Me.TblGrupo.TxtClave.Text & "'" & vbCrLf
            StrSql += "And IntModo = " & Cl_VariablesGlobales.ModoActual & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Modo").DefaultValue = Cl_VariablesGlobales.ModoActual
            cmd.ds.Tables(0).Columns("Grupo").DefaultValue = TblGrupo.TxtClave.EditValue
            DgrDetalle.GridView1.Columns("Id").Visible = False
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Modo").Visible = False

            DgrDetalle.GridView1.Columns("Grupo").Visible = False
            DgrDetalle.GridView1.Columns("CuentaInicial").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("CuentaFinal").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("CuentaDestino").Tag = "TblPlanContable"
			DgrDetalle.GridView1.Columns("AjustePeso").DisplayFormat.FormatString = Cl_VariablesGlobalesContable.Decimales

            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.AltoAnchoGrid(890, 890, 12)
            'DgrDetalle.GridView1.Columns("Diferencia").DisplayFormat.FormatString = DevExpress.Utils.FormatType.Numeric
            'Cl_FuncionesForms.PonerTotalGrid(DgrDetalle, "Valor", 1)
            'DgrDetalle.GridView1.Columns("Diferencia").Width = 80


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub





    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try

            cmd.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub




    Private Sub Grupo_TeclaEnter(ByVal Sender As Object) Handles TblGrupo.TeclaEnter
        LeerDetalle(True)
    End Sub

    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Try

            Proceso(TblComprobante.TxtClave.Text, CLng(TxtDocumento.Text))
        Catch ex As Exception

        End Try

    End Sub
    Private Function Proceso(ByVal PComprobante As String, ByVal PDocumento As Long) As Boolean
        Dim Strsql As String

        Try

            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
                Return False
            End If

            If Cl_FuncionesBD.ValidaDocCon(PComprobante, PDocumento) = True Then
                Cl_FuncionesForms.MensajeCritico("Documento ya existe ")
                Exit Function
            End If
            If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecha.EditValue, True) = False Then
                Exit Function
            End If

            Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )"
            Strsql = Strsql & "  SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
            Strsql = Strsql & "'" & PComprobante & "' AS Expr2,"
            Strsql = Strsql & PDocumento & " AS Expr3,"
            Strsql = Strsql & Cl_VariablesGlobales.AgnoActual & " AS Expr4,"
            Strsql = Strsql & Cl_VariablesGlobales.PeriodoActual & " AS Expr5,"
            Strsql = Strsql & "'" & DatFecha.DateTime.Date & "' AS Expr6,"
            Strsql = Strsql & "0 AS Expr7"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



            Strsql = "Select IntId as Id" & vbCrLf
            Strsql += ",IntEmpresa as Empresa" & vbCrLf
            Strsql += ",StrCInicial as CuentaInicial" & vbCrLf
            Strsql += ",StrCFinal as CuentaFinal" & vbCrLf
            Strsql += ",IntTipo as N" & vbCrLf
            Strsql += ",StrCDestino as CuentaDestino" & vbCrLf
            Strsql += ",IntVisible as Visible" & vbCrLf
            Strsql += ",IntGrupo as Grupo" & vbCrLf
			StrSql += ",IntValor as AjustePeso" & vbCrLf
            Strsql += "From TblParCierreAnual " & vbCrLf
            Strsql += "Where IntGrupo = '" & TblGrupo.TxtClave.Text & "'"
            Strsql += "And IntvISIBLE = 1" & vbCrLf
            Strsql += "And IntModo = " & Cl_VariablesGlobales.ModoActual



            Dim MstrCuentaI, MstrCuentaF, MstrCuentaGenerar As String
			Dim MintAjustePeso As Decimal
            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Try


                    MstrCuentaI = Lector.Rows(J)("CuentaInicial")
                    MstrCuentaF = Lector.Rows(J)("CuentaFinal")
                    MstrCuentaGenerar = Lector.Rows(J)("CuentaDestino")
                    'PBytNaturaleza = LarrRegistro1(4)
                    MstrCuentaGenerar = Lector.Rows(J)("CuentaDestino")
					MintAjustePeso = Lector.Rows(J)("AjustePeso")
                    Call CuentasAplicar(MstrCuentaI, MstrCuentaF, MstrCuentaGenerar, 1, MintAjustePeso)
                Catch ex As Exception

                End Try

            Next J

            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Function
    Private Sub CuentasAplicar(ByVal PStrCuentaI As String, ByVal PstrcuentaF As String, ByVal PstrcuentaDestino As String, ByVal PbytTipo As Byte, ByVal PintAjusteP As Decimal)
        Dim Strsql As String
        Dim Pstrcuenta As String
        Dim PstrTercero As String
        Dim PstrSucursal As String
        Dim PstrCCosto As String
        Dim PstrSubCCosto As String
        Dim PstrReferencia As String
        Dim PstrActivo As String
        Dim PIntValor As Double
        Dim IntValorI As Double
        Dim PbytNaturaleza As Byte
        Dim PbytNaturalezaC As Byte
        Try


            Strsql = "DELETE FROM TmpConsaldo"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            'inserta en la tabla temporal el saldo por cada tercero
            Strsql = " Select tblconsaldos.IntEmpresa As Empresa " & vbCrLf
            Strsql += ",IntAno" & vbCrLf
            Strsql += ",IntPeriodo " & vbCrLf
            Strsql += ",StrTercero " & vbCrLf
            Strsql += ",sum(IntSaldo) As Saldo" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "FROM QryConSaldosNIIF As TblConSaldos" & vbCrLf
            Else
                Strsql += "FROM QryConSaldosPCGA As TblConSaldos" & vbCrLf

            End If
            Strsql += "INNER JOIN " & Cl_VariablesGlobales.PlanContable & " As  TblPlanContable On Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = tblConSaldos.StrCuenta" & vbCrLf
            Strsql += "WHERE tblconsaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And tblconsaldos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And tblconsaldos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And tblconsaldos.StrCuenta >= '" & PStrCuentaI & "'" & vbCrLf
            Strsql += "And tblconsaldos.StrCuenta <= '" & PstrcuentaF & "'" & vbCrLf
			Strsql += "And tblconsaldos.IntSaldo >= " & PintAjusteP * -1 & vbCrLf
			Strsql += "And tblconsaldos.IntSaldo <= " & PintAjusteP & vbCrLf
            Strsql += "group by tblconsaldos.IntEmpresa" & vbCrLf
            Strsql += ",IntAno" & vbCrLf
            Strsql += ",IntPeriodo" & vbCrLf
            Strsql += ",StrTercero " & vbCrLf
            Cl_FuncionesBD.TmpConsaldoInsertar(Strsql, 1)


            'selecciona de la tabla temporal los registros que tienen saldo cero
            Strsql = " Select StrTercero From TmpConsaldo " & vbCrLf
            Strsql += " Where IntSaldo <> 0 "
            Dim Cmd1 As New Cl_EjecutarSQL(1)
            Dim Lector1 As New DataTable
            Lector1 = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim k As Integer
            For k = 0 To Lector1.Rows.Count - 1
                Strsql = "Select tblconsaldos.IntEmpresa As Empresa" & vbCrLf
                Strsql += ",IntAno" & vbCrLf
                Strsql += ",IntPeriodo" & vbCrLf
                Strsql += ",StrCuenta As Cuenta" & vbCrLf
                Strsql += ",StrTercero As Tercero" & vbCrLf
                Strsql += ",StrSucursal As Sucursal" & vbCrLf
                Strsql += ",StrCCosto As CCosto" & vbCrLf
                Strsql += ",StrSubCCosto As SubCCosto" & vbCrLf
                Strsql += ",StrReferencia As Referencia" & vbCrLf
                Strsql += ",StrActivo As Activo" & vbCrLf
                Strsql += ",DatFecha" & vbCrLf
                Strsql += ",IntSaldoAnt" & vbCrLf
                Strsql += ",IntDebito" & vbCrLf
                Strsql += ",IntCredito" & vbCrLf
                Strsql += ",IntSaldo As Saldo" & vbCrLf
                Strsql += ",IntValor" & vbCrLf
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    Strsql += "FROM QryConSaldosNIIF As TblConSaldos" & vbCrLf
                Else
                    Strsql += "FROM QryConSaldosPCGA As TblConSaldos" & vbCrLf

                End If
                Strsql += "INNER JOIN " & Cl_VariablesGlobales.PlanContable & " As  TblPlanContable On Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = tblConSaldos.StrCuenta" & vbCrLf
                Strsql += "WHERE tblconsaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And tblconsaldos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "And tblconsaldos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Strsql += "And tblconsaldos.StrCuenta >= '" & PStrCuentaI & "'" & vbCrLf
                Strsql += "And tblconsaldos.StrCuenta <= '" & PstrcuentaF & "'" & vbCrLf
                Strsql += "And tblconsaldos.StrTercero = '" & Lector1.Rows(k)("StrTercero") & "'" & vbCrLf
                Strsql += "And tblconsaldos.IntSaldo >= " & PintAjusteP * -1 & vbCrLf
				Strsql += "And tblconsaldos.IntSaldo <= " & PintAjusteP & vbCrLf
                Dim Cmd As New Cl_EjecutarSQL(1)
                Dim Lector2 As New DataTable
                Lector2 = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

				Dim Lector As DataTable = New DataTable
				Lector = Cmd.ds.Tables("TB1").Select("Saldo <> 0").CopyToDataTable

                Dim J As Integer
                J = 0
                For J = 0 To Lector2.Rows.Count - 1
                    Try


                        Pstrcuenta = Lector.Rows(J)("Cuenta")
                        PstrTercero = Lector.Rows(J)("Tercero")
                        PstrSucursal = Lector.Rows(J)("Sucursal")
                        PstrCCosto = Lector.Rows(J)("CCosto")
                        PstrSubCCosto = Lector.Rows(J)("SubCCosto")
                        PstrReferencia = Lector.Rows(J)("Referencia")
                        PstrActivo = Lector.Rows(J)("Activo")
                        If Lector.Rows(J)("Saldo") < 0 Then
                            PbytNaturaleza = 1
                            PbytNaturalezaC = 2
                        Else
                            PbytNaturaleza = 2
                            PbytNaturalezaC = 1
                        End If
                        Try
                            PIntValor = Math.Abs(CDbl(Lector.Rows(J)("Saldo")))

                        Catch ex As Exception

                        End Try

						Call GeneraValores(Pstrcuenta, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, PstrcuentaDestino, PbytNaturaleza, PstrActivo)
                        Call GeneraValores(PstrcuentaDestino, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, PstrcuentaDestino, PbytNaturalezaC, PstrActivo)
                    Catch ex As Exception

                    End Try

                Next J

                If IntValorI > 0 Then
                    PbytNaturaleza = 1
                Else
                    PbytNaturaleza = 2
                End If

                IntValorI = Math.Abs(IntValorI)

            Next


        Catch ex As Exception

        End Try
    End Sub


    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal PIntValor As Double, ByVal PstrCuentaGenerar As String, ByVal PBytNaturaleza As Byte, ByVal PstrActivo As String)
        Dim Strsql As String
        Dim PstrTercero2 As String = "0"
        Try



            Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "")
            'Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuenta, StrReferencia, StrTercero, StrSucursal,StrCCosto,StrSubCCosto, IntBase, StrDetalle, IntSaldoAnt, IntDebito, IntCredito,  Stractivo,DatFecha )"
            'Strsql = Strsql & "SELECT "
            'Strsql = Strsql & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
            'Strsql = Strsql & "'" & TblComprobante.TxtClave.Text & "' AS Expr2,"
            'Strsql = Strsql & CLng(TxtDocumento.Text) & " AS Expr3,"
            ''Strsql = Strsql & Pid & " AS Expr31,"
            'Strsql = Strsql & "'" & Pstrcuenta & "'AS Expr4,"
            'Strsql = Strsql & "'" & PstrReferencia & "' AS Expr5,"
            'Strsql = Strsql & "'" & PstrTercero & "' AS Expr6,"
            'Strsql = Strsql & "'" & PstrSucursal & "' AS Expr7,"
            'Strsql = Strsql & "'" & PstrCCosto & "' AS Expr71,"
            'Strsql = Strsql & "'" & PstrSubCCosto & "' AS Expr72,"
            'Strsql = Strsql & 0 & " AS Expr8,"
            'Strsql = Strsql & "'" & TxtDetalle.Text & "' AS Expr9,"
            'Strsql = Strsql & 0 & " AS Expr10,"
            'If PBytNaturaleza = 1 Then
            '    Strsql = Strsql & PIntValor & " AS Expr11,"
            '    Strsql = Strsql & 0 & " AS Expr12,"
            'Else
            '    Strsql = Strsql & 0 & " AS Expr11,"
            '    Strsql = Strsql & PIntValor & " AS Expr12,"
            'End If
            'Strsql = Strsql & "'" & PstrActivo & "' AS Expr15,"
            'Strsql = Strsql & "'" & DatFecha.DateTime.Date & "' AS Expr16"
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)


            Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual
            Strsql += ",'" & TblComprobante.TxtClave.Text & "'"
            Strsql += "," & Val(TxtDocumento.Text)
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += ",'0'"
                Strsql += ",'" & Pstrcuenta & "'"
            Else
                Strsql += ",'" & Pstrcuenta & "'"
                Strsql += ",'0'"

            End If
            Strsql += ",'" & PstrReferencia & "'"
            Strsql += ",'" & PstrTercero & "'"
            Strsql += ",'" & PstrTercero2 & "'"
            Strsql += ",'" & PstrSucursal & "'"
            Strsql += ",'" & PstrCCosto & "'"
            Strsql += ",'" & PstrSubCCosto & "'"
            Strsql += ",'" & PstrActivo & "'"
            Strsql += ",'" & TxtDetalle.Text & "'"
            Strsql += ",0"
            If PBytNaturaleza = 1 Then
                Strsql += "," & PIntValor
                Strsql += ",0"

            Else
                Strsql += ",0"
                Strsql += "," & PIntValor

            End If
            Strsql += ",0"
            Strsql += ",0"
            Strsql += ",'" & Me.DatFecha.EditValue & "'"
            Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
        Catch ex As Exception

        End Try


    End Sub



    Private Sub TblComprobante_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblComprobante.Load

    End Sub

    Private Sub TblComprobante_TeclaEnter(ByVal Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub

End Class