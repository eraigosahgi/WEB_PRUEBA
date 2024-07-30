Option Explicit On
'Option Strict On
Imports FworkHgi


Public Class FrmPAperturaNIIF
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL





    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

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
            StrSql += ",StrCuentaPCGA CuentaPCGA" & vbCrLf
            StrSql += ",StrCuentaNIIF CuentaNIIF" & vbCrLf
            StrSql += ",StrDetalle as Detalle" & vbCrLf
            StrSql += ",BolAplica  as Aplica" & vbCrLf
            StrSql += "From TblParAperturaNIIF" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "Order By StrCuentaPCGA" & vbCrLf


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("CuentaPCGA").Tag = "TblPlanContablePCGA"
            DgrDetalle.GridView1.Columns("CuentaNIIF").Tag = "TblPlanContableNIIF"


            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.AltoAnchoGrid(500, 600, 10)
            'DgrDetalle.PonerFormatoColumna("Tasa", Cl_VariablesGlobales.RepFormatoPorcentaje2)
            'DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
            'DgrDetalle.PonerTotalGrid("Valor", 1)
            'DgrDetalle.GridView1.Columns("Valor").Width = 80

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
    Private Function XProceso(ByVal PComprobante As String, ByVal PDocumento As Long) As Boolean
        Dim Strsql As String

        Try
            Cl_Funciones.IniciarBarrarProgreso("Cargando Saldos de Apertura NIIF", True, False)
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

            Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
            Strsql += ",StrCuentaPCGA CuentaPCGA" & vbCrLf
            Strsql += ",StrCuentaNIIF CuentaNIIF" & vbCrLf
            Strsql += ",StrDetalle as Detalle" & vbCrLf
            Strsql += ",BolAplica  as Aplica" & vbCrLf
            Strsql += "From TblParAperturaNiif" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And BolAplica = 1" & vbCrLf
            Strsql += "Order By StrCuentaPCGA" & vbCrLf

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim MstrCuentaPCGA As String
            Dim MstrCuentaNIIF As String
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                MstrCuentaPCGA = Lector.Rows(J)("CuentaPCGA")
                MstrCuentaNIIF = Lector.Rows(J)("CuentaNIIF")
                Cl_VariablesGlobales.BarraProgresoMensaje2 = "Cuenta " & MstrCuentaPCGA
                ProcesaLinea(MstrCuentaPCGA, MstrCuentaNIIF)

            Next J
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception

        End Try







    End Function
    Private Function Proceso(ByVal PComprobante As String, ByVal PDocumento As Long) As Boolean
        Dim Strsql As String

        Try
            Cl_Funciones.IniciarBarrarProgreso("Cargando Saldos de Apertura NIIF", True, False)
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


            Strsql = "SELECT " & vbCrLf
            Strsql += "QryConSaldosPCGA.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",'" & PComprobante & "' as comprobante" & vbCrLf
            Strsql += "," & PDocumento & " as documento" & vbCrLf
            Strsql += ",'0' as CuentaPcga" & vbCrLf
            Strsql += ",TblParAperturaNiif.strcuentaniif" & vbCrLf
            Strsql += ",StrReferencia as Referencia" & vbCrLf
            Strsql += ",StrTercero as Tercero" & vbCrLf
            Strsql += ",StrTercero2 as Tercero2" & vbCrLf
            Strsql += ",StrSucursal as Sucursal" & vbCrLf
            Strsql += ",StrCCosto as CCosto" & vbCrLf
            Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += ",StrActivo as Activo" & vbCrLf
            Strsql += ",'" & Me.TxtDetalle.Text & "' as detalle" & vbCrLf
            Strsql += ",0 as SaldoAnt" & vbCrLf
            Strsql += ",IntSaldo as Debito" & vbCrLf
            Strsql += ",0 as Credito" & vbCrLf
            Strsql += ",IntBase as base" & vbCrLf
            Strsql += ",IntBase2 as base2" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += "From QryConSaldosPCGA" & vbCrLf
            'Strsql += "inner join TblParAperturaNiif on QryConSaldosPCGA.strcuenta = TblParAperturaNiif.StrCuentaPCGA" & vbCrLf
            Strsql += "inner join TblParAperturaNiif on QryConSaldosPCGA.IntEmpresa = TblParAperturaNiif.IntEmpresa And QryConSaldosPCGA.strcuenta = TblParAperturaNiif.StrCuentaPCGA" & vbCrLf
            Strsql += "Where QryConSaldosPCGA.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And IntSaldo > 0" & vbCrLf
            Strsql += "And TblParAperturaNiif.BolAplica = 1" & vbCrLf
            Strsql += "Order by QryConSaldosPCGA.strcuenta" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)


            Strsql = "SELECT " & vbCrLf
            Strsql += "QryConSaldosPCGA.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",'" & PComprobante & "' as comprobante" & vbCrLf
            Strsql += "," & PDocumento & " as documento" & vbCrLf
            Strsql += ",'0' as CuentaPcga" & vbCrLf
            Strsql += ",TblParAperturaNiif.strcuentaniif" & vbCrLf
            Strsql += ",StrReferencia as Referencia" & vbCrLf
            Strsql += ",StrTercero as Tercero" & vbCrLf
            Strsql += ",StrTercero2 as Tercero2" & vbCrLf
            Strsql += ",StrSucursal as Sucursal" & vbCrLf
            Strsql += ",StrCCosto as CCosto" & vbCrLf
            Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += ",StrActivo as Activo" & vbCrLf
            Strsql += ",'" & Me.TxtDetalle.Text & "' as detalle" & vbCrLf
            Strsql += ",0 as SaldoAnt" & vbCrLf
            Strsql += ",0 as Debito" & vbCrLf
            Strsql += ",Abs(IntSaldo) as Credito" & vbCrLf
            Strsql += ",IntBase as base" & vbCrLf
            Strsql += ",IntBase2 as base2" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += "From QryConSaldosPCGA" & vbCrLf
            'Strsql += "inner join TblParAperturaNiif on QryConSaldosPCGA.strcuenta = TblParAperturaNiif.StrCuentaPCGA" & vbCrLf
            Strsql += "inner join TblParAperturaNiif on QryConSaldosPCGA.IntEmpresa = TblParAperturaNiif.IntEmpresa And QryConSaldosPCGA.strcuenta = TblParAperturaNiif.StrCuentaPCGA" & vbCrLf
            Strsql += "Where QryConSaldosPCGA.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And IntSaldo < 0" & vbCrLf
            Strsql += "And TblParAperturaNiif.BolAplica = 1" & vbCrLf
            Strsql += "Order by QryConSaldosPCGA.strcuenta" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)


            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception

        End Try







    End Function

    Private Sub ProcesaLinea(PstrCuentaPCGA As String, PstrCuentaNIIF As String)

        Dim MstrTercero As String
        Dim MstrTercero2 As String
        Dim MstrReferencia As String
        Dim MstrSucursal As String
        Dim MstrCCosto As String
        Dim MstrSubCCosto As String
        Dim MstrActivo As String
        Dim MdatFEcha As Date
        Dim MintSaldo As Double
        Dim MintBase As Double
        Dim MintBase2 As Double



        Try

            Strsql = "SELECT " & vbCrLf
            Strsql += "StrCuenta as Cuenta" & vbCrLf
            Strsql += ",StrTercero as Tercero" & vbCrLf
            Strsql += ",StrTercero2 as Tercero2" & vbCrLf
            Strsql += ",StrReferencia as Referencia" & vbCrLf
            Strsql += ",StrSucursal as Sucursal" & vbCrLf
            Strsql += ",StrCCosto as CCosto" & vbCrLf
            Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += ",StrActivo as Activo" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",IntSaldo as Saldo" & vbCrLf
            Strsql += ",IntBase as Base" & vbCrLf
            Strsql += ",IntBase2 as Base2" & vbCrLf

            Strsql += "From QryConSaldosPCGA" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And StrCuenta = '" & PstrCuentaPCGA & "'" & vbCrLf
            Strsql += "And IntSaldo <> 0" & vbCrLf


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                MstrTercero = Lector.Rows(J)("Tercero")
                MstrTercero2 = Lector.Rows(J)("Tercero2")
                MstrReferencia = Lector.Rows(J)("Referencia")
                MstrSucursal = Lector.Rows(J)("Sucursal")
                MstrCCosto = Lector.Rows(J)("CCosto")
                MstrSubCCosto = Lector.Rows(J)("SubCCosto")
                MstrActivo = Lector.Rows(J)("Activo")
                MdatFEcha = Lector.Rows(J)("Fecha")
                MintSaldo = Lector.Rows(J)("Saldo")
                MintBase = Lector.Rows(J)("Base")
                MintBase2 = Lector.Rows(J)("Base2")


                Call GeneraValores(PstrCuentaNIIF, MstrTercero, MstrTercero2, MstrSucursal, MstrCCosto, MstrSubCCosto, MstrActivo, MstrReferencia, MintSaldo, MintBase, MintBase2, MdatFEcha)


            Next J


        Catch ex As Exception

        End Try
    End Sub
    

    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrTercero2 As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrActivo As String, ByVal PstrReferencia As String, ByVal PIntValor As Long, ByVal PIntBase As Long, ByVal PIntBase2 As Long, PFecha As Date)
        Dim Mensaje As String = ""
        Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "")


        If Cl_FuncionesBD.ValidaCuentaNivel(Pstrcuenta, True, Mensaje, False, False) = False Then
            Exit Sub

        End If


        Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual
        Strsql += ",'" & TblComprobante.TxtClave.Text & "'"
        Strsql += "," & Val(TxtDocumento.Text)
        Strsql += ",'0'"
        Strsql += ",'" & Pstrcuenta & "'"

        Strsql += ",'" & PstrReferencia & "'"
        Strsql += ",'" & PstrTercero & "'"
        Strsql += ",'" & PstrTercero2 & "'"
        Strsql += ",'" & PstrSucursal & "'"
        Strsql += ",'" & PstrCCosto & "'"
        Strsql += ",'" & PstrSubCCosto & "'"
        Strsql += ",'" & PstrActivo & "'"
        Strsql += ",'" & TxtDetalle.Text & "'"
        Strsql += ",0"
        If PIntValor > 0 Then
            Strsql += "," & PIntValor
            Strsql += ",0"

        Else
            Strsql += ",0"
            Strsql += "," & PIntValor * -1

        End If
        Strsql += "," & PIntBase
        Strsql += "," & PIntBase2
        Strsql += ",'" & PFecha & "'"

        Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)





    End Sub

    Private Function CargarTablaTraslado() As Boolean
        Dim Strsql As String

        Try

            Cl_Funciones.IniciarBarrarProgreso("Creando Parametros de Apertura", True, False)
            Strsql = "Delete From TblParAperturaNIIF" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "INSERT INTO TblParAperturaNIIF (IntEmpresa, StrCuentaPCGA, StrCuentaNIIF)" & vbCrLf
            'Strsql += "Select intempresa,Strcuenta,Strcuenta" & vbCrLf
            Strsql += "Select QryConsaldosPcga.IntEmpresa,StrCuenta,StrCuentaEQ" & vbCrLf
            Strsql += "From QryConsaldosPcga" & vbCrLf
            Strsql += "Inner Join TblPlanContablePCGA on QryConsaldosPcga.Intempresa = TblPlancontablePCGA.Intempresa and QryConsaldosPcga.StrCuenta = TblPlanContablePCGA.strIdCuenta" & vbCrLf
            Strsql += "Where QryConsaldosPcga.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "and IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And IntSaldo <> 0" & vbCrLf
            Strsql += "group by QryConsaldosPcga.intempresa,Strcuenta,StrcuentaEQ"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Cl_Funciones.PararBarraProgreso()
            LeerDetalle(True)

        Catch ex As Exception

        End Try







    End Function
    Private Sub CargarPlanContable()
        Dim Strsql As String

        Try
            Cl_Funciones.IniciarBarrarProgreso("Generando Plan de Cuentas", True, False)

            Strsql = "Delete From TblPlanContableNIIF" & vbCrLf
            Strsql += "where StrIdCuenta <> '0'" & vbCrLf
            Strsql += "AND IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            'Strsql += "where StrIdCuenta not in (SElect distinct(StrCuentaNIIF) From TblConDetalleDocumentos)" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "insert into TblPlanContableNIIF" & vbCrLf
            Strsql += "select * from TblPlanContablepcga" & vbCrLf
            Strsql += "where StrIdCuenta not in (SElect StrIdCuenta From TblPlanContableNIIF)" & vbCrLf
            Strsql += "AND IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Cl_Funciones.PararBarraProgreso()
            LeerDetalle(True)

        Catch ex As Exception

        End Try
    End Sub
    Private Sub EliminaMvtoNIIF()
        Dim Strsql As String

        Try
            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then

                Exit Sub
            End If
            Cl_Funciones.IniciarBarrarProgreso("Eliminando Movimiento NIIF", True, False)

            Strsql = "Update TblConDetalleDocumentos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = '0'" & vbCrLf
            Strsql += "From TblConDetalleDocumentos" & vbCrLf
            Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf
            Strsql += "where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblConDetalleDocumentos.StrCuentaNIIF <> '0'" & vbCrLf


            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "Update TblDetalleDocumentosGastos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = '0'" & vbCrLf
            Strsql += "From TblDetalleDocumentosGastos" & vbCrLf
            Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentosGastos.IntEmpresa = TblDocumentos.intEmpresa and TblDetalleDocumentosGastos.IntTransaccion = TblDocumentos.IntTransaccion and TblDetalleDocumentosGastos.IntDocumento = TblDocumentos.intDocumento" & vbCrLf
            Strsql += "where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblDetalleDocumentosGastos.StrCuentaNIIF <> '0'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblDetallePagos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = '0'" & vbCrLf
            Strsql += "From TblDetallePagos" & vbCrLf
            Strsql += "INNER JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.intEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
            Strsql += "where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblDetallePagos.StrCuentaNIIF <> '0'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")

        Catch ex As Exception

        End Try
    End Sub
    Private Sub ActualizaMvtoNIIF()
        Dim Strsql As String
        Dim StrCondicion As String
        Dim StrComprobante As String = ""
        Dim ComboT As New HgiComboTabla

        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
            Exit Sub
        End If

        Cl_FuncionesForms.CargarTabla("TblComprobantes", StrComprobante, "CARGAR COMPROBANTE")

        Try
            If StrComprobante <> "" Then
                ComboT.TxtClave.Text = StrComprobante
                StrCondicion = "where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                'StrCondicion += "And TblConDocumentos.StrComprobante = '" & StrComprobante & "'" & vbCrLf
                StrCondicion += Cl_FuncionesBD.GetCondCombo(ComboT, "TblConDocumentos.StrComprobante") & vbCrLf
                StrCondicion += "And TblConDetalleDocumentos.StrCuentaNIIF = '0'" & vbCrLf
                'StrCondicion += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "TblDocumentos.IntTransaccion") & vbCrLf


                Cl_Funciones.IniciarBarrarProgreso("Actualizando Movimiento NIIF", True, False)

                Strsql = "Update TblConDetalleDocumentos" & vbCrLf
                'Strsql += "Set StrCuentaNIIF = TblParAperturaNIIF.StrCuentaPCGA" & vbCrLf
                Strsql += "Set TblconDetalleDocumentos.strCuentaNIIF = TblPlanContablePCGA.strCuentaEQ" & vbCrLf
                Strsql += "From TblConDetalleDocumentos" & vbCrLf
                Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf
                'Strsql += "INNER JOIN TblParAperturaNIIF ON TblConDetalleDocumentos.StrCuentaPCGA = TblParAperturaNIIF.StrCuentaPCGA" & vbCrLf
                Strsql += "inner join  TblPlanContablePCGA on TblConDetalleDocumentos.Intempresa = TblPlancontablePCGA.Intempresa and TblConDetalleDocumentos.StrCuentaPCGA = TblPlanContablePCGA.StrIdCuenta" & vbCrLf
                Strsql += StrCondicion
                
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)


                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub TblComprobante_TeclaEnter(ByVal Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub



    Private Sub RgrTipo_SelectedIndexChanged(sender As Object, e As EventArgs)
        LeerDetalle(True)
    End Sub

    Private Sub CmdCargar_Click(sender As Object, e As EventArgs) Handles CmdCargar.Click

        CargarTablaTraslado()
    End Sub

    Private Sub CmdPlanContable_Click(sender As Object, e As EventArgs) Handles CmdPlanContable.Click
        CargarPlanContable()
    End Sub

    Private Sub CmdEliminarMvto_Click(sender As Object, e As EventArgs) Handles CmdEliminarMvto.Click
        EliminaMvtoNIIF()
    End Sub

    Private Sub CmdCargarMvto_Click(sender As Object, e As EventArgs) Handles CmdCargarMvto.Click
        ActualizaMvtoNIIF()
    End Sub
End Class