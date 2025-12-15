Option Explicit On
'Option Strict On
Imports FworkHgi


Public Class FrmPDiferidos
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    'Dim UsaPuente As Integer = 0




    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'UsaPuente = Cl_FuncionesBD.GetEmpresaCampoByte("IntDiferidosCuentaControl")
        Cl_FuncionesBD.ActualizaDiferidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

        Me.DatFecha.EditValue = Cl_VariablesGlobales.FechaFinal
        Cl_FuncionesForms.CentrarForma(Me)
        LeerDetalle(True)
        TblComprobante.TxtClave.Focus()
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String

            StrSql = "SELECT IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntModo as Modo" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrDocumento as Documento" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf

            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql += ",IntTiempo as Meses" & vbCrLf
            StrSql += ",StrCuentaDep as CuentaDiferido" & vbCrLf
            'If UsaPuente = 1 Then
            'StrSql += ",StrCuentaDif as CuentaControl" & vbCrLf
            'End If

            StrSql += ",StrCuentaGasto as CuentaDebito" & vbCrLf
            StrSql += ",StrCuentaCredito as CuentaCredito" & vbCrLf
            StrSql += ",IntAmortizacion as Amortizacion" & vbCrLf
            StrSql += ",IntSaldo as Saldo" & vbCrLf

            ' StrSql += ",IntAmortizacionMes as VrMes" & vbCrLf
            StrSql += ",StrDetalle as Detalle" & vbCrLf
            StrSql += "From TblParDiferidos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntModo = " & Cl_VariablesGlobales.ModoActual & vbCrLf
            If ChkSoloSaldo.Checked Then
                StrSql += "And IntSaldo <> 0" & vbCrLf
            End If


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Modo").DefaultValue = Cl_VariablesGlobales.ModoActual
            'DgrDetalle.GridView1.Columns("Id").Visible = False
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Modo").Visible = False
            DgrDetalle.GridView1.Columns("Tercero").Tag = "TblTerceros"
            DgrDetalle.GridView1.Columns("Sucursal").Tag = "TblSucursales"
            DgrDetalle.GridView1.Columns("CCosto").Tag = "TblCCosto"
            DgrDetalle.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
            DgrDetalle.GridView1.Columns("CuentaDiferido").Tag = "TblPlanContable"
            'If UsaPuente = 1 Then
            'DgrDetalle.GridView1.Columns("CuentaControl").Tag = "TblPlanContable"
            'End If
            DgrDetalle.GridView1.Columns("CuentaDebito").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("CuentaCredito").Tag = "TblPlanContable"

            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.AltoAnchoGrid(890, 890, 10)
            DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("Valor", 1)
            DgrDetalle.GridView1.Columns("Valor").Width = 80

            DgrDetalle.PonerFormatoColumna("Amortizacion", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("Amortizacion", 1)
            DgrDetalle.GridView1.Columns("Amortizacion").Width = 80

            DgrDetalle.PonerFormatoColumna("Saldo", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("Saldo", 1)
            DgrDetalle.GridView1.Columns("Saldo").Width = 80
            'DgrDetalle.PonerFormatoColumna("VrMes", Cl_VariablesGlobales.RePFormatoValorTot)
            'DgrDetalle.PonerTotalGrid("VrMes", 1)
            'DgrDetalle.GridView1.Columns("VrMes").Width = 80
            DgrDetalle.GridView1.Columns("Detalle").Width = 200


            ' If Foco = True Then
            'DgrDetalle.Focus()
            'End If
            TblComprobante.TxtClave.Focus()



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


            Call Cl_FuncionesBD.ActualizaDiferidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

            Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )"
            Strsql = Strsql & "  SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
            Strsql = Strsql & "'" & PComprobante & "' AS Expr2,"
            Strsql = Strsql & PDocumento & " AS Expr3,"
            Strsql = Strsql & Cl_VariablesGlobales.AgnoActual & " AS Expr4,"
            Strsql = Strsql & Cl_VariablesGlobales.PeriodoActual & " AS Expr5,"
            Strsql = Strsql & "'" & DatFecha.DateTime.Date & "' AS Expr6,"
            Strsql = Strsql & "0 AS Expr7"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)




            Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
            Strsql += ",StrTercero as Tercero" & vbCrLf
            Strsql += ",StrDocumento as Documento" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",StrSucursal as Sucursal" & vbCrLf
            Strsql += ",StrCCosto as CCosto" & vbCrLf
            Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += ",StrCuentaDep as CuentaDiferido" & vbCrLf
            'Strsql += ",StrCuentaDif as CuentaDiferido" & vbCrLf
            Strsql += ",StrCuentaGasto as CuentaDebito" & vbCrLf
            Strsql += ",StrCuentaCredito as CuentaCredito" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",IntSaldo as Saldo" & vbCrLf
            Strsql += ",IntAmortizacionMes as VrMes" & vbCrLf
            Strsql += ",IntTiempo as Meses" & vbCrLf
            Strsql += "From TblParDiferidos" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntModo = " & Cl_VariablesGlobales.ModoActual & vbCrLf
            Strsql += "And IntSaldo > 0" & vbCrLf
            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim Mstrtercero, MstrReferencia, MstrCCosto, MstrCuentaDebito, MstrCuentaCredito, MstrSucursal, MstrSubCCosto As String
            Dim MintValorAjustar, MintTiempo, MintSaldo As Double
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Try

                
                Mstrtercero = Lector.Rows(J)("Tercero")
                MstrReferencia = Lector.Rows(J)("Documento")
                MstrSucursal = Lector.Rows(J)("Sucursal")
                MstrCCosto = Lector.Rows(J)("CCosto")
                MstrSubCCosto = Lector.Rows(J)("SubCCosto")
                MintValorAjustar = Lector.Rows(J)("Valor")
                MintTiempo = Lector.Rows(J)("Meses")
                MstrCuentaDebito = Lector.Rows(J)("CuentaDebito")
                MstrCuentaCredito = Lector.Rows(J)("CuentaCredito")
                'If UsaPuente = 1 Then
                '    Try
                '        MstrCuentaDebito = Lector.Rows(J)("CuentaDiferido")
                '    Catch ex As Exception
                '        MstrCuentaDebito = ""
                '    End Try

                'Else
                '    MstrCuentaDebito = Lector.Rows(J)("Cuenta")

                'End If


                    MintSaldo = Lector.Rows(J)("Saldo")

                    Call CuentasAplicar(MintValorAjustar, MintSaldo, Mstrtercero, MstrSucursal, MstrCCosto, MstrSubCCosto, MstrReferencia, MintTiempo, MstrCuentaDebito, MstrCuentaCredito)
                Catch ex As Exception

                End Try


            Next J

            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception

        End Try







    End Function
    Private Sub CuentasAplicar(ByVal PintValorAjustar As Double, ByVal PintSaldo As Double, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal pintTiempo As Double, ByVal PstrcuentaDebito As String, ByVal PstrCuentaCredito As String)
        Dim PIntValor As Long
        If pintTiempo = 0 Then
            Cl_FuncionesForms.MensajeCritico("Tiempo no debe ser cero")
            Exit Sub
        End If
        PIntValor = PintValorAjustar / pintTiempo
        If PIntValor > PintSaldo Then
            PIntValor = PintSaldo
        End If
        If PIntValor <> 0 Then
            Call GeneraValores(PstrcuentaDebito, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, 1)
            Call GeneraValores(PstrCuentaCredito, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, 2)

        End If

    End Sub

    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal PIntValor As Long, ByVal MintTipo As Integer)
        Dim Pstrtercero2 As String = ""
        Dim Mensaje As String = ""
        Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "")

        Dim PintTipo As Integer
        PintTipo = MintTipo
        If Cl_FuncionesBD.ValidaCuentaNivel(Pstrcuenta, True, Mensaje, False, False) = False Then
            Exit Sub

        End If
        'Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuenta, StrReferencia, StrTercero, strSucursal, strCCosto, strSubCCosto, IntBase, StrDetalle, IntSaldoAnt, IntDebito, IntCredito,StrActivo )"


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
        Strsql += ",'" & Pstrtercero2 & "'"
        Strsql += ",'" & PstrSucursal & "'"
        Strsql += ",'" & PstrCCosto & "'"
        Strsql += ",'" & PstrSubCCosto & "'"
        Strsql += ",0"
        Strsql += ",'" & TxtDetalle.Text & "'"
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





    End Sub


    Private Sub TblComprobante_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblComprobante.Load

    End Sub

    Private Sub TblComprobante_TeclaEnter(ByVal Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub


    Private Sub ChkSoloSaldo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkSoloSaldo.CheckedChanged
        LeerDetalle(True)
    End Sub
End Class