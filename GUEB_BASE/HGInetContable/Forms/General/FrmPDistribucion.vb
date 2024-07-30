Option Explicit On
Imports FworkHgi


Public Class FrmPDistribucion
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim LookValor As New HgiLoockup



    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        DatFecha.EditValue = Cl_VariablesGlobales.FechaFinal
        Cl_FuncionesForms.CentrarForma(Me)
        LookValor = Cl_Funciones.GetHgiLookup("ValorIndirectos", 2)
        LeerDetalle(True)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "SELECT IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntModo as Modo" & vbCrLf
            StrSql += ",StrCAjustar as CuentaOrigen" & vbCrLf
            StrSql += ",StrCAjusteC as CuentaAjuste" & vbCrLf
            StrSql += ",IntVariable as Variable" & vbCrLf
            StrSql += ",IntSucursal as Sucursal" & vbCrLf
            StrSql += ",IntCCosto as CCosto" & vbCrLf
            StrSql += ",IntSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",IntVisible as Aplica" & vbCrLf
            StrSql += ",IntTipo as Valor" & vbCrLf
            StrSql += "FROM TblParDisValores" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntModo = " & Cl_VariablesGlobales.ModoActual & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			cmd.ds.Tables(0).Columns("Modo").DefaultValue = Cl_VariablesGlobales.ModoActual
			cmd.ds.Tables(0).Columns("Sucursal").DefaultValue = False
			cmd.ds.Tables(0).Columns("CCosto").DefaultValue = False
			cmd.ds.Tables(0).Columns("SubCCosto").DefaultValue = False
			cmd.ds.Tables(0).Columns("Aplica").DefaultValue = False
            'DgrDetalle.GridView1.Columns("Id").Visible = False
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Modo").Visible = False
            'DgrDetalle.GridView1.Columns("Activo").Tag = "TblConActivos"
            DgrDetalle.GridView1.Columns("CuentaOrigen").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("CuentaAjuste").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("Variable").Tag = "TblVariables"
            DgrDetalle.GridView1.Columns("Valor").ColumnEdit = LookValor

            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.AltoAnchoGrid(890, 890, 12)
            'DgrDetalle.GridView1.Columns("Valor").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValor
            'Cl_FuncionesForms.PonerTotalGrid(DgrDetalle, "Valor", 1)
            'DgrDetalle.GridView1.Columns("Valor").Width = 80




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




    Private Sub Grupo_TeclaEnter(ByVal Sender As Object)
        LeerDetalle(True)
    End Sub

    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Try

            Proceso(TblComprobante.TxtClave.Text, CLng(TxtDocumento.Text))
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub
    Private Function Proceso(ByVal PComprobante As String, ByVal PDocumento As Long) As Boolean

        Dim Strsql As String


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

        Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )" & vbCrLf
        Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += ",'" & PComprobante & "'" & vbCrLf
        Strsql += "," & PDocumento & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += ",'" & DatFecha.DateTime.Date & "'" & vbCrLf
        Strsql += ",0" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
        Strsql += ",StrCAjustar as CuentaOrigen" & vbCrLf
        Strsql += ",StrCAjusteC as CuentaAjuste" & vbCrLf
        Strsql += ",IntVariable as Variable" & vbCrLf
        Strsql += ",IntSucursal as Sucursal" & vbCrLf
        Strsql += ",IntCCosto as CCosto" & vbCrLf
        Strsql += ",IntSubCCosto as SubCCosto" & vbCrLf
        Strsql += ",IntVisible as Aplica" & vbCrLf
        Strsql += ",IntTipo as Valor" & vbCrLf
        Strsql += "FROM TblParDisValores" & vbCrLf
        Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntVisible = 1" & vbCrLf
        Strsql += "And IntModo = " & Cl_VariablesGlobales.ModoActual & vbCrLf




        Dim MstrCuentaOrigen, MstrCuentaDes As String
        Dim MintVariable As Integer
        Dim MintSucursal, MintCCosto, MintSubCCosto As Byte
        Dim Valor As Integer

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1

            MstrCuentaOrigen = Lector.Rows(J)("CuentaOrigen")
            MstrCuentaDes = Lector.Rows(J)("CuentaAjuste")
            MintVariable = Lector.Rows(J)("Variable")
            MintSucursal = Lector.Rows(J)("Sucursal")
            MintCCosto = Lector.Rows(J)("CCosto")
            MintSubCCosto = Lector.Rows(J)("SubCCosto")
            Valor = Lector.Rows(J)("Valor")
            If MintSucursal Then
                Call CuentasAplicar(1, MstrCuentaOrigen, MstrCuentaDes, MintVariable, Valor)
            End If
            If MintCCosto Then
                Call CuentasAplicar(2, MstrCuentaOrigen, MstrCuentaDes, MintVariable, Valor)
            End If
            If MintSubCCosto Then
                Call CuentasAplicar(3, MstrCuentaOrigen, MstrCuentaDes, MintVariable, Valor)
            End If

        Next J

        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
    End Function
    Private Sub CuentasAplicar(PTipo As Byte, ByVal PStrCuentaOr As String, ByVal PstrcuentaDes As String, ByVal PintVariable As Integer, ByVal PValor As Integer)
        Dim Strsql As String
        Dim Pstrcuenta As String
        Dim PstrTercero As String
        Dim PstrSucursal As String
        Dim PstrCCosto As String
        Dim PstrSubCCosto As String
        Dim PintSaldo As Double
        Dim PintTotalVariable As Double
        Strsql = "SELECT tblConSaldos.IntEmpresa" & vbCrLf
        Strsql += ",tblConSaldos.IntAno" & vbCrLf
        Strsql += ",tblConSaldos.IntPeriodo" & vbCrLf
        Strsql += ",tblConSaldos.StrCuenta as Cuenta" & vbCrLf
        Strsql += ",tblConSaldos.StrTercero as Tercero" & vbCrLf
        Select Case PValor
            Case 0
                Strsql += " ,Sum(tblConSaldos.IntValor) As  Valor" & vbCrLf
            Case 1
                Strsql += ", Sum(TblConSaldos.IntDebito) As  Valor" & vbCrLf
            Case 2
                Strsql += ", Sum(TblConSaldos.IntCredito) As  Valor" & vbCrLf
            Case 3
                Strsql += ", Sum(TblConSaldos.IntSaldo) As  Valor" & vbCrLf

        End Select
        Strsql += ",tblConSaldos.StrSucursal As Sucursal" & vbCrLf
        Strsql += ",tblConSaldos.StrCCosto As CCosto" & vbCrLf
        Strsql += ",tblConSaldos.StrSubCCosto As SubCCosto" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += "FROM QryConSaldosNIIF As TblConSaldos " & vbCrLf
            'Strsql += "INNER JOIN TblPlanContableNIIF As TblPlanContable On tblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
        Else
            Strsql += "FROM QryConSaldosPCGA As TblConSaldos " & vbCrLf
            'Strsql += "INNER JOIN TblPlanContablePCGA As TblPlanContable On tblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
        End If
        Strsql += "INNER JOIN " & Cl_VariablesGlobales.PlanContable & " As TblPlanContable On Tblconsaldos.Intempresa = TblPlancontable.Intempresa And tblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf


        Strsql += "WHERE tblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And tblConSaldos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And tblConSaldos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And tblConSaldos.StrCuenta = '" & PStrCuentaOr & "'" & vbCrLf
        Select Case PTipo
            Case 1
                Strsql += "AND tblConSaldos.StrSucursal = '0'" & vbCrLf
            Case 2
                Strsql += "AND tblConSaldos.StrCCosto = '0'" & vbCrLf
            Case 3
                Strsql += "AND tblConSaldos.StrSubCCosto = '0'" & vbCrLf
        End Select

        Strsql += "GROUP BY tblConSaldos.IntEmpresa, tblConSaldos.IntAno, tblConSaldos.IntPeriodo, tblConSaldos.StrCuenta,tblConSaldos.StrTercero, tblConSaldos.StrSucursal, tblConSaldos.StrCCosto, tblConSaldos.StrSubCCosto" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            Pstrcuenta = Lector.Rows(J)("Cuenta")
            PstrTercero = Lector.Rows(J)("Tercero")
            PintSaldo = Lector.Rows(J)("Valor")
            PstrSucursal = Lector.Rows(J)("Sucursal")
            PstrCCosto = Lector.Rows(J)("CCosto")
            PstrSubCCosto = Lector.Rows(J)("SubCCosto")

            PintTotalVariable = Cl_FuncionesBD.GetVariableValorVariable(PintVariable, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, 0, 0, 0, 1, 0, 0, 0)
            Call GeneraValores(PTipo, PStrCuentaOr, PstrSucursal, PstrCCosto, PstrSubCCosto, PintSaldo, 2, TxtDetalle.Text, PintVariable, PintTotalVariable, 0, PstrTercero)
            Call GeneraValores(PTipo, PstrcuentaDes, PstrSucursal, PstrCCosto, PstrSubCCosto, PintSaldo, 1, TxtDetalle.Text, PintVariable, PintTotalVariable, 1, PstrTercero)


        Next J

    End Sub
    Public Sub GeneraValores(PTipo As Byte, ByVal Pstrcuenta As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PintSaldo As Double, ByVal MintTipo As Integer, ByVal PStrDetalle As String, ByVal PintVariable As Integer, ByVal PintTotalVariable As Double, ByVal PintDistribuye As Byte, ByVal PstrTercero As String)
        Dim PintTipo As Integer
        Dim PIntValor As Long

        Dim PstrTercero2 As String = "0"
        Dim PstrReferencia As String = "0"
        Try
            PintTipo = MintTipo
            PIntValor = PintSaldo
            If PIntValor < 0 Then
                If PintTipo = 1 Then
                    PintTipo = 2
                Else
                    PintTipo = 1
                End If
            End If
            PIntValor = Math.Abs(PIntValor)
            If PIntValor = 0 Then
                Exit Sub
            End If
            If PintDistribuye = 0 Then


                Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "")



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
                Strsql += ",0"
                Strsql += ",'" & PStrDetalle & "'"
                Strsql += ",0"
                If PintTipo = 1 Then
                    Strsql += "," & PIntValor
                    Strsql += ",0"
                    PintTipo = 2
                Else
                    Strsql += ",0"
                    Strsql += "," & PIntValor
                    PintTipo = 1
                End If
                Strsql += ",0"
                Strsql += ",0"
                Strsql += ",'" & Me.DatFecha.EditValue & "'"
                Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

            Else
                Call BuscaDetalle(PTipo, Pstrcuenta, PstrSucursal, PstrCCosto, PstrSubCCosto, PintSaldo, MintTipo, PStrDetalle, PintVariable, PintTotalVariable, PintDistribuye, PintTipo, PstrTercero)
            End If



        Catch ex As Exception

        End Try



    End Sub
    Private Sub BuscaDetalle(PTipo As Byte, ByVal Pstrcuenta As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PintSaldo As Double, ByVal MintTipo As Integer, ByVal PStrDetalle As String, ByVal PintVariable As Integer, ByVal PintTotalVariable As Double, ByVal PintDistribuye As Byte, ByVal PintTipo As Integer, ByVal PstrTercero As String)
        Dim PrStrCodigo As String
        Dim PrintValorVariable As Double
        Dim PIntValor As Double

        Dim PstrTercero2 As String = "0"
        Dim PstrReferencia As String = "0"


        Select Case PTipo
            Case 1
                Strsql = "SELECT TblVariablesDetalle.StrSucursal as Codigo" & vbCrLf
            Case 2
                Strsql = "SELECT TblVariablesDetalle.StrCCosto as Codigo" & vbCrLf
            Case 3
                Strsql = "SELECT TblVariablesDetalle.StrSubCCosto as Codigo" & vbCrLf

        End Select
        Strsql += "From TblVariablesDetalle" & vbCrLf
        Strsql += "Where TblVariablesDetalle.IntVariable = " & PintVariable & vbCrLf
        Strsql += "And TblVariablesDetalle.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblVariablesDetalle.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblVariablesDetalle.intPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Select Case PTipo
            Case 1
                Strsql += "GROUP BY TblVariablesDetalle.StrSucursal" & vbCrLf
            Case 2
                Strsql += "GROUP BY TblVariablesDetalle.StrCCosto" & vbCrLf
            Case 3
                Strsql += "GROUP BY TblVariablesDetalle.StrSubCCosto" & vbCrLf
        End Select

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            Try


                PrStrCodigo = Lector.Rows(J)("Codigo")
                Select Case PTipo
                    Case 1
                        PrintValorVariable = Cl_FuncionesBD.GetVariableValorVariable(PintVariable, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, 0, 0, 0, 1, PrStrCodigo, 0, 0)
                    Case 2
                        PrintValorVariable = Cl_FuncionesBD.GetVariableValorVariable(PintVariable, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, 0, 0, 0, 1, 0, PrStrCodigo, 0)
                    Case 3
                        PrintValorVariable = Cl_FuncionesBD.GetVariableValorVariable(PintVariable, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, 0, 0, 0, 1, 0, 0, PrStrCodigo)
                End Select


                PintTipo = MintTipo
                PIntValor = PintSaldo / PintTotalVariable * PrintValorVariable
                PIntValor = Math.Round(PIntValor, Cl_VariablesGlobalesContable.Decimales)
                If PIntValor < 0 Then
                    If PintTipo = 1 Then
                        PintTipo = 2
                    Else
                        PintTipo = 1
                    End If
                End If
                PIntValor = Math.Abs(PIntValor)
                If PIntValor = 0 Then
                    Exit Sub
                End If
                Select Case PTipo
                    Case 1
                        PstrSucursal = PrStrCodigo
                    Case 2
                        PstrCCosto = PrStrCodigo
                    Case 3
                        PstrSubCCosto = PrStrCodigo
                End Select



                Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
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
                Strsql += ",0"
                Strsql += ",'" & PStrDetalle & "'"
                Strsql += ",0"
                If PintTipo = 1 Then
                    Strsql += "," & PIntValor
                    Strsql += ",0"
                    PintTipo = 2
                Else
                    Strsql += ",0"
                    Strsql += "," & PIntValor
                    PintTipo = 1
                End If
                Strsql += ",0"
                Strsql += ",0"
                Strsql += ",'" & Me.DatFecha.EditValue & "'"
                Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try


        Next J

    End Sub






    Private Sub TblComprobante_TeclaEnter(ByVal Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub


End Class