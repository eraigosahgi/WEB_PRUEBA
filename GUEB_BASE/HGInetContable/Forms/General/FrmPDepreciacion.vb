Option Explicit On
Imports FworkHgi


Public Class FrmPDepreciacion
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim Pid As Integer



    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        
        LeerDetalle(True)


        DatFecha.EditValue = Cl_VariablesGlobales.FechaFinal
        TblComprobante.TxtClave.Focus()
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Cl_Funciones.IniciarBarrarProgreso("... Consultando Activos ", True, False)
            Cl_FuncionesBD.ActualizaActivos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            Cl_Funciones.PararBarraProgreso()

            Dim StrSql As String
            StrSql = "SELECT StrIdActivo as Activo" & vbCrLf
            StrSql += ",StrDesCripcion as Descripcion" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += ",IntValorNIIF as Valor" & vbCrLf
                StrSql += ",IntVidaUtilNIIF as VUtil" & vbCrLf
                StrSql += ",StrCuentaDepNIIF as CuentaDep" & vbCrLf
                StrSql += ",StrCuentaGastoNIIF as CuentaGasto" & vbCrLf
                StrSql += ",IntVrDepreciacionNIIF as VrDepreciacion" & vbCrLf

            Else
                StrSql += ",IntValor as Valor" & vbCrLf
                StrSql += ",IntTiempo as VUtil" & vbCrLf
                StrSql += ",StrCuentaDep as CuentaDep" & vbCrLf
                StrSql += ",StrCuentaGasto as CuentaGasto" & vbCrLf
                StrSql += ",IntVrDepreciacion as VrDepreciacion" & vbCrLf


            End If
            '        StrSql += ",IntVrAdquisicion as VrAdquisicion" & vbCrLf
            StrSql += "FROM TblConActivos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += "And ABS(IntVrDepreciacionNIIF) < intvalorNIIF" & vbCrLf
            Else
                StrSql += "And ABS(IntVrDepreciacion) < intvalor" & vbCrLf
            End If

            StrSql += "order By StrIdActivo" & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            'cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            'DgrDetalle.GridView1.Columns("Id").Visible = False
            'DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Activo").Tag = "TblConActivos"
            DgrDetalle.GridView1.Columns("CuentaDep").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("CuentaGasto").Tag = "TblPlanContable"

            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("Valor", 1)
            DgrDetalle.GridView1.Columns("Valor").Width = 80
            DgrDetalle.PonerFormatoColumna("VrDepreciacion", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("VrDepreciacion", 1)
            '       DgrDetalle.PonerFormatoColumna("VrAdquisicion", Cl_VariablesGlobales.RePFormatoValorTot)
            '     DgrDetalle.PonerTotalGrid("VrAdquisicion", 1)
            DgrDetalle.AltoAnchoGrid(890, 890, 12)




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
            Pid = 0
            Proceso(TblComprobante.TxtClave.Text, CLng(TxtDocumento.Text))
            LeerDetalle(True)
        Catch ex As Exception

        End Try

    End Sub
    Private Function Proceso(ByVal PComprobante As String, ByVal PDocumento As Long) As Boolean

        Dim Strsql As String


        Cl_Funciones.IniciarBarrarProgreso("... Generando depreciaciones ", True, False)

        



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


        'Call Cl_FuncionesBD.ActualizaActivos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

        Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )"
        Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
        Strsql += "'" & PComprobante & "' AS Expr2,"
        Strsql += PDocumento & " AS Expr3,"
        Strsql += Cl_VariablesGlobales.AgnoActual & " AS Expr4,"
        Strsql += Cl_VariablesGlobales.PeriodoActual & " AS Expr5,"
        Strsql += "'" & DatFecha.DateTime.Date & "' AS Expr6,"
        Strsql += "0 AS Expr7"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        ProcesoLineal(Cl_VariablesGlobales.ModoActual, 0)

        If Cl_VariablesGlobales.ModoActual = 1 Then
            ProcesoLineal(Cl_VariablesGlobales.ModoActual, 1)

        End If
        If Cl_VariablesGlobales.ModoActual = 1 Then
            ProcesoDecreciente(Cl_VariablesGlobales.ModoActual, 2)

        End If

        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")

    End Function
    Private Sub ProcesoLineal(Pmodo As Integer, PMetodo As Integer)
        Dim MintValDep As Byte

        MintValDep = Cl_FuncionesBD.GetEmpresaCampoByte("IntValDep")

        Strsql = "SELECT StrIdActivo as Activo" & vbCrLf
        Strsql += ",StrTercero as Tercero" & vbCrLf
        Strsql += ",StrSucursal as Sucursal" & vbCrLf
        Strsql += ",StrCCosto as CCosto" & vbCrLf
        Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
        If Pmodo = 1 Then
            Strsql += ",IntMetodoNIIF as Metodo" & vbCrLf
            Strsql += ",IntVariableNIIF as Variable" & vbCrLf
            Strsql += ",IntValorNIIF as Valor" & vbCrLf


            Strsql += ",IntVidaUtilNIIF as Meses" & vbCrLf
            Strsql += ",StrCuentaDepNIIF as CuentaDep" & vbCrLf
            Strsql += ",StrCuentaGastoNIIF as CuentaGasto" & vbCrLf
            Strsql += ",IntVrDepreciacionNIIF as VrDepreciacion" & vbCrLf
            Strsql += ",IntVrResidualNiif as VrResidual" & vbCrLf

        Else
            Strsql += ",0 as Metodo" & vbCrLf
            Strsql += ",0 as Variable" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",IntTiempo as Meses" & vbCrLf
            Strsql += ",StrCuentaDep as CuentaDep" & vbCrLf
            Strsql += ",StrCuentaGasto as CuentaGasto" & vbCrLf
            Strsql += ",IntVrDepreciacion as VrDepreciacion" & vbCrLf
            Strsql += ",IntVrResidual as VrResidual" & vbCrLf

        End If


        Strsql += "From  tblConActivos" & vbCrLf
        Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntMetodoNIIF  in (0,1) " & vbCrLf
        Strsql += "And StridActivo <> '0'" & vbCrLf
        If Pmodo = 1 Then
            Strsql += "And len(StrCuentaDepNIIF) > 1" & vbCrLf
            Strsql += "And len(StrCuentaGastoNIIF) > 1" & vbCrLf
            Strsql += "And IntMetodoNIIF = " & PMetodo & vbCrLf
            Strsql += "And ABS(IntVrDepreciacionNIIF) < intvalorNIIF" & vbCrLf
        Else
            Strsql += "And len(StrCuentaDep) > 1" & vbCrLf
            Strsql += "And len(StrCuentaGasto) > 1" & vbCrLf
            Strsql += "And ABS(IntVrDepreciacion) < intvalor" & vbCrLf
        End If

        'Strsql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Strsql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
        Strsql += "Order By StrIdActivo" & vbCrLf
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim MstrActivo, Mstrtercero, MstrReferencia, MstrCCosto, MstrCuentaDebito, MstrCuentaCredito, MstrSucursal, MstrSubCCosto As String
        Dim MintValorActivo, MintVidaUtil, MintUnidades, MintValorDepreciado, MintValorResidual As Double
        Dim MintMetodo, MintVariable As Integer

        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            MstrActivo = Lector.Rows(J)("Activo")
            If MstrActivo = "001" Then
                MstrActivo = MstrActivo

            End If
            Mstrtercero = Lector.Rows(J)("Tercero")
            MstrReferencia = Lector.Rows(J)("Activo")
            MintValorActivo = Lector.Rows(J)("Valor")
            MstrCCosto = Lector.Rows(J)("CCosto")
            MintVidaUtil = Lector.Rows(J)("Meses")
            MintMetodo = Lector.Rows(J)("Metodo")
            MintVariable = Lector.Rows(J)("Variable")
            If MintMetodo = 1 Then
                MintUnidades = Cl_FuncionesBD.GetVariableValorVariable(MintVariable, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, 0, 0, 0, 0, "0", "0", "0")
            Else
                MintUnidades = 1

            End If


            MstrCuentaDebito = Lector.Rows(J)("CuentaDep")
            MstrCuentaCredito = Lector.Rows(J)("CuentaGasto")
            MintValorDepreciado = Lector.Rows(J)("VrDepreciacion")
            If MintValDep = 1 Then
                MintValorDepreciado = Lector.Rows(J)("VrDepreciacion") + Lector.Rows(J)("VrAIDep")
            End If
            MintValorResidual = Lector.Rows(J)("VrResidual")
            MstrSucursal = Lector.Rows(J)("Sucursal")
            MstrSubCCosto = Lector.Rows(J)("SubCCosto")

            Call CuentasAplicar(MintValorActivo, MintValorDepreciado, MintValorResidual, Mstrtercero, MstrSucursal, MstrCCosto, MstrSubCCosto, MstrReferencia, MintVidaUtil, MintUnidades, MstrCuentaDebito, MstrCuentaCredito, MstrActivo, MintMetodo)


        Next J
        Cl_Funciones.PararBarraProgreso()








    End Sub
    Private Sub ProcesoDecreciente(Pmodo As Integer, PMetodo As Integer)
        Dim MintValDep As Byte


        MintValDep = Cl_FuncionesBD.GetEmpresaCampoByte("IntValDep")

        Strsql = "SELECT StrIdActivo as Activo" & vbCrLf
        Strsql += ",StrTercero as Tercero" & vbCrLf
        Strsql += ",StrSucursal as Sucursal" & vbCrLf
        Strsql += ",StrCCosto as CCosto" & vbCrLf
        Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
        If Pmodo = 1 Then
            Strsql += ",IntMetodoNIIF as Metodo" & vbCrLf
            Strsql += ",IntVariableNIIF as Variable" & vbCrLf
            Strsql += ",IntValorNIIF as Valor" & vbCrLf


            Strsql += ",IntVidaUtilNIIF as Meses" & vbCrLf
            Strsql += ",StrCuentaDepNIIF as CuentaDep" & vbCrLf
            Strsql += ",StrCuentaGastoNIIF as CuentaGasto" & vbCrLf
            Strsql += ",IntVrDepreciacionNIIF as VrDepreciacion" & vbCrLf
            Strsql += ",IntVrResidualNiif as VrResidual" & vbCrLf

        Else
            Strsql += ",0 as Metodo" & vbCrLf
            Strsql += ",0 as Variable" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",IntTiempo as Meses" & vbCrLf
            Strsql += ",StrCuentaDep as CuentaDep" & vbCrLf
            Strsql += ",StrCuentaGasto as CuentaGasto" & vbCrLf
            Strsql += ",IntVrDepreciacion as VrDepreciacion" & vbCrLf
            Strsql += ",0 as VrResidual" & vbCrLf

        End If


        Strsql += "From  tblConActivos" & vbCrLf
        Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntMetodoNIIF = 2 " & vbCrLf
        Strsql += "And StridActivo <> '0'" & vbCrLf
        If Pmodo = 1 Then
            Strsql += "And len(StrCuentaDepNIIF) > 1" & vbCrLf
            Strsql += "And len(StrCuentaGastoNIIF) > 1" & vbCrLf
            Strsql += "And IntMetodoNIIF = " & PMetodo & vbCrLf
            Strsql += "And ABS(IntVrDepreciacionNIIF) < intvalorNIIF" & vbCrLf
        Else
            Strsql += "And len(StrCuentaDep) > 1" & vbCrLf
            Strsql += "And len(StrCuentaGasto) > 1" & vbCrLf
            Strsql += "And ABS(IntVrDepreciacion) < intvalor" & vbCrLf
        End If

        'Strsql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Strsql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
        Strsql += "Order By StrIdActivo" & vbCrLf
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim MstrActivo, Mstrtercero, MstrReferencia, MstrCCosto, MstrCuentaDebito, MstrCuentaCredito, MstrSucursal, MstrSubCCosto As String
        Dim MintValorActivo, MintPorcentaje, MintValorDepreciado, MintValorResidual As Double
        Dim MintMetodo, MintVariable As Integer
        Dim IntSumVidaUtil, MintVidaUtil, IntPeriodosDep, IntPeriodoDep As Integer

        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            MstrActivo = Lector.Rows(J)("Activo")
            If MstrActivo = "001" Then
                MstrActivo = MstrActivo

            End If

            Mstrtercero = Lector.Rows(J)("Tercero")
            MstrReferencia = Lector.Rows(J)("Activo")
            MintValorActivo = Lector.Rows(J)("Valor")
            MstrCCosto = Lector.Rows(J)("CCosto")
            MintVidaUtil = Lector.Rows(J)("Meses")
            MintMetodo = Lector.Rows(J)("Metodo")
            MintVariable = Lector.Rows(J)("Variable")
            MintPorcentaje = 1




            MstrCuentaDebito = Lector.Rows(J)("CuentaDep")
            MstrCuentaCredito = Lector.Rows(J)("CuentaGasto")
            MintValorDepreciado = Lector.Rows(J)("VrDepreciacion")
            If MintValDep = 1 Then
                MintValorDepreciado = Lector.Rows(J)("VrDepreciacion") + Lector.Rows(J)("VrAIDep")
            End If
            MintValorResidual = Lector.Rows(J)("VrResidual")
            MstrSucursal = Lector.Rows(J)("Sucursal")
            MstrSubCCosto = Lector.Rows(J)("SubCCosto")

            IntPeriodosDep = Cl_FuncionesBD.GetMovimientosCuentaPeriodo(0, 0, MstrCuentaDebito, 0, 0, 0, 0, MstrActivo, 0, 0, True, 1)
            IntPeriodoDep = MintVidaUtil - IntPeriodosDep

            IntSumVidaUtil = (MintVidaUtil * (MintVidaUtil + 1)) / 2
            MintPorcentaje = IntPeriodoDep / IntSumVidaUtil

            Call CuentasAplicar(MintValorActivo, MintValorDepreciado, MintValorResidual, Mstrtercero, MstrSucursal, MstrCCosto, MstrSubCCosto, MstrReferencia, MintVidaUtil, MintPorcentaje, MstrCuentaDebito, MstrCuentaCredito, MstrActivo, MintMetodo)


        Next J
        Cl_Funciones.PararBarraProgreso()








    End Sub
    Private Sub CuentasAplicar(ByVal PintValorActivo As Double, ByVal PintValorDepreciado As Double, PIntValorResidual As Double, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal pintVidaUtil As Double, ByVal PintUnidades As Double, ByVal PstrcuentaDebito As String, ByVal PstrCuentaCredito As String, ByVal PstrActivo As String, PMetodo As Byte)
        Dim PIntValor As Long
        Dim PintSaldo As Double
        Dim PintBase As Double
        PintBase = PintValorActivo - PIntValorResidual
        PintSaldo = PintValorActivo - Math.Abs(PintValorDepreciado) - PIntValorResidual

        If PintSaldo <= 0 Then
            Exit Sub
        End If

        Select Case PMetodo
            Case 2
                PIntValor = (PintBase) * PintUnidades
            Case Else
                If pintVidaUtil = 0 Then
                    Exit Sub
                End If
                PIntValor = (PintBase / pintVidaUtil) * PintUnidades

        End Select
        If PIntValor > PintSaldo Then
            PIntValor = PintSaldo
        End If
        If PIntValor <> 0 Then
            Call GeneraValores(PstrCuentaCredito, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, 1, PstrActivo)
            Call GeneraValores(PstrcuentaDebito, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, 2, PstrActivo)

        End If


    End Sub
    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal MintValor As Long, ByVal MintTipo As Integer, ByVal PstrActivo As String)
        Dim Strsql As String
        Dim PintTipo As Integer
        Dim PIntValor As Double
        Dim PstrTercero2 As String = "0"

        PintTipo = MintTipo
        PIntValor = MintValor
        If PIntValor < 0 Then
            PIntValor = PIntValor * -1
            If PintTipo = 1 Then
                PintTipo = 2
            Else
                PintTipo = 1
            End If
        End If
        Pid = Pid + 1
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
        Strsql += ",'" & PstrActivo & "'"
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



    Private Sub TblComprobante_TeclaEnter(ByVal Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub


    Public Sub New()

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
End Class