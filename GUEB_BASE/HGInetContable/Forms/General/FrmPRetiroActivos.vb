Option Explicit On
Imports FworkHgi


Public Class FrmPRetiroActivos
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
                StrSql += ",IntVrDepreciacionNIIF as VrDepreciacion" & vbCrLf
				StrSql += ",(IntValorNIIF - IntVrDepreciacionNIIF) as Diferencia" & vbCrLf
				StrSql += ",StrCuentaActivoNiif As CuentaActivo" & vbCrLf
                StrSql += ",StrCuentaDepNiif as CuentaDep" & vbCrLf


            Else
                StrSql += ",IntValor as Valor" & vbCrLf
                StrSql += ",IntVrDepreciacion as VrDepreciacion" & vbCrLf
                StrSql += ",(IntValor -IntVrDepreciacion) as Diferencia" & vbCrLf
                StrSql += ",StrCuentaActivo as CuentaActivo" & vbCrLf
                StrSql += ",StrCuentaDep as CuentaDep" & vbCrLf

            End If
            StrSql += "FROM TblConActivos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And DatFechaRetiro BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "'  AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            StrSql += "And IntEstado= 0" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += "And ABS(IntVrDepreciacionNIIF) < intvalorNIIF" & vbCrLf
            Else
                StrSql += "And ABS(IntVrDepreciacion) < intvalor" & vbCrLf
            End If
            StrSql += "order By StrIdActivo" & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            DgrDetalle.GridView1.Columns("Activo").Tag = "TblConActivos"
            DgrDetalle.GridView1.Columns("CuentaDep").Tag = "TblPlanContable"
            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("Valor", 1)
            DgrDetalle.GridView1.Columns("Valor").Width = 80
            DgrDetalle.PonerFormatoColumna("VrDepreciacion", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("VrDepreciacion", 1)
            DgrDetalle.PonerFormatoColumna("Diferencia", Cl_VariablesGlobales.RePFormatoValorTot)
            DgrDetalle.PonerTotalGrid("Diferencia", 1)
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



            StrSql = "SELECT StrIdActivo as Activo" & vbCrLf
            Strsql += ",StrTercero as Tercero" & vbCrLf
            Strsql += ",StrSucursal as Sucursal" & vbCrLf
            Strsql += ",StrCCosto as CCosto" & vbCrLf
            Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += "," & TblCuenta.TxtClave.Text & " as CtaGasto" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += ",IntValorNIIF as Valor" & vbCrLf
                Strsql += ",IntVrDepreciacionNIIF as VrDepreciacion" & vbCrLf
                Strsql += ",(IntValorNIIF - IntVrDepreciacionNIIF) as Diferencia" & vbCrLf
                Strsql += ",StrCuentaActivoNiif As CuentaActivo" & vbCrLf
                Strsql += ",StrCuentaDepNiif as CuentaDep" & vbCrLf

            Else
                StrSql += ",IntValor as Valor" & vbCrLf
                StrSql += ",IntVrDepreciacion as VrDepreciacion" & vbCrLf
                StrSql += ",(IntValor -IntVrDepreciacion) as Diferencia" & vbCrLf
                Strsql += ",StrCuentaActivo as CuentaActivo" & vbCrLf
                Strsql += ",StrCuentaDep as CuentaDep" & vbCrLf

            End If
            StrSql += "FROM TblConActivos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And DatFechaRetiro BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "'  AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            StrSql += "And IntEstado= 0" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += "And ABS(IntVrDepreciacionNIIF) < intvalorNIIF" & vbCrLf
            Else
                StrSql += "And ABS(IntVrDepreciacion) < intvalor" & vbCrLf
            End If
            StrSql += "order By StrIdActivo" & vbCrLf
            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim Mstrtercero, MstrCuentaActivo, MstrCuentaDep, MstrCuentaGasto, MstrSucursal, MstrCCosto, MstrSubCCosto, MstrActivo As String
            Dim MintValorActivo, MinVrDepreciacion, MintDifrerencia As Double
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Try


                    Mstrtercero = Lector.Rows(J)("Tercero")
                    MstrSucursal = Lector.Rows(J)("Sucursal")
                    MstrCCosto = Lector.Rows(J)("CCosto")
                    MstrSubCCosto = Lector.Rows(J)("SubCCosto")
                    MstrCuentaActivo = Lector.Rows(J)("CuentaActivo")
                    MstrCuentaDep = Lector.Rows(J)("CuentaDep")
                    MstrCuentaGasto = TblCuenta.TxtClave.Text
                    MintValorActivo = Lector.Rows(J)("Valor")
                    MinVrDepreciacion = Lector.Rows(J)("VrDepreciacion")
                    MintDifrerencia = Lector.Rows(J)("Diferencia")
                    MstrActivo = Lector.Rows(J)("Activo")

                    Call GeneraValores(MstrCuentaActivo, Mstrtercero, MstrSucursal, MstrCCosto, MstrSubCCosto, "0", MintValorActivo, 2, MstrActivo)
                    Call GeneraValores(MstrCuentaDep, Mstrtercero, MstrSucursal, MstrCCosto, MstrSubCCosto, "0", MinVrDepreciacion, 1, MstrActivo)
                    Call GeneraValores(MstrCuentaGasto, Mstrtercero, MstrSucursal, MstrCCosto, MstrSubCCosto, "0", MintDifrerencia, 1, MstrActivo)
                Catch ex As Exception
                    Cl_FuncionesForms.MensajeCritico(ex.Message)
                End Try

            Next J

            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception

        End Try


    End Function


    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal PIntValor As Double, ByVal MintTipo As Integer, ByVal PstrActivo As String)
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