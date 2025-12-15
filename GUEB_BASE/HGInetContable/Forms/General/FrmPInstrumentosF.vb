Option Explicit On
'Option Strict On
Imports FworkHgi


Public Class FrmPInstrumentosF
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
        RgrTipo.EditValue = 1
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
            StrSql += ",IntTipo as Tipo" & vbCrLf
            StrSql += ",StrCuentaOrigen CuentaOrigen" & vbCrLf
            StrSql += ",IntTiempo as Tiempo" & vbCrLf
            StrSql += ",IntTasa as Tasa" & vbCrLf
            StrSql += ",StrCuentaDebito CuentaDebito" & vbCrLf
            StrSql += ",StrCuentaCredito CuentaCredito" & vbCrLf
            StrSql += ",StrDetalle as Detalle" & vbCrLf
            StrSql += ",BolAplica  as Aplica" & vbCrLf
            StrSql += "From TblParInstrumentosF" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntTipo = " & RgrTipo.EditValue & vbCrLf


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Tipo").DefaultValue = RgrTipo.EditValue
            DgrDetalle.GridView1.Columns("Tipo").Visible = False
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("CuentaOrigen").Tag = "TblPlanContableNIIF"
            DgrDetalle.GridView1.Columns("CuentaDebito").Tag = "TblPlanContableNIIF"
            DgrDetalle.GridView1.Columns("CuentaCredito").Tag = "TblPlanContableNIIF"

            DgrDetalle.Formatogrid(False)
            DgrDetalle.GridView1.BestFitColumns()
            DgrDetalle.AltoAnchoGrid(700, 800, 10)
            DgrDetalle.PonerFormatoColumna("Tasa", Cl_VariablesGlobales.RepFormatoPorcentaje2)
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

            Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
            Strsql += ",IntTipo as Tipo" & vbCrLf
            Strsql += ",IntTiempo as Tiempo" & vbCrLf
            Strsql += ",IntTasa as Tasa" & vbCrLf
            Strsql += ",StrCuentaOrigen CuentaOrigen" & vbCrLf
            Strsql += ",StrCuentaDebito CuentaDebito" & vbCrLf
            Strsql += ",StrCuentaCredito CuentaCredito" & vbCrLf
            Strsql += ",StrDetalle as Detalle" & vbCrLf
            Strsql += ",BolAplica  as Aplica" & vbCrLf
            Strsql += "From TblParInstrumentosF" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntTipo = " & RgrTipo.EditValue & vbCrLf
            Strsql += "And BolAplica = 1" & vbCrLf

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim MstrCuentaOrigen As String
            Dim MstrCuentaDebito As String
            Dim MstrCuentaCredito As String
            Dim MintTiempo As Double
            Dim MintTasa As Double
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                MintTiempo = Lector.Rows(J)("Tiempo")
                MintTasa = Lector.Rows(J)("Tasa")
                MstrCuentaOrigen = Lector.Rows(J)("CuentaOrigen")
                MstrCuentaDebito = Lector.Rows(J)("CuentaDebito")
                MstrCuentaCredito = Lector.Rows(J)("CuentaCredito")
                ProcesaLinea(MintTiempo, MintTasa, MstrCuentaOrigen, MstrCuentaDebito, MstrCuentaCredito)

            Next J

            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception

        End Try







    End Function
    Private Sub ProcesaLinea(PintTiempo As Double, PintTasa As Double, PstrCuentaOrigen As String, PstrCuentaDebito As String, PstrCuentaCredito As String)
        Dim GFEcha As Date
        Dim MstrTercero As String
        Dim MstrReferencia As String
        Dim MintSaldo As Double

        GFEcha = Cl_FuncionesFecha.SumaFecha(DatFecha.EditValue, DateInterval.Month, PintTiempo * -1)

        Try

            Strsql = "SELECT StrTercero as Tercero" & vbCrLf
            Strsql += ",StrReferencia as Referencia" & vbCrLf
            Strsql += ",IntSaldo as Saldo" & vbCrLf
            Strsql += "From QryConSaldosNIIF" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And StrCuenta = '" & PstrCuentaOrigen & "'" & vbCrLf
            Strsql += "And DatFecha <= '" & GFEcha & "'" & vbCrLf
            Strsql += "And IntSaldo > 0" & vbCrLf


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim MintValorAjustar As Double
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Mstrtercero = Lector.Rows(J)("Tercero")
                MstrReferencia = Lector.Rows(J)("Referencia")
                MintSaldo = Lector.Rows(J)("Saldo")
                MintValorAjustar = MintSaldo * PintTasa
                CuentasAplicar(MintValorAjustar, MstrTercero, "0", "0", "0", MstrReferencia, PstrCuentaDebito, PstrCuentaCredito)


            Next J


        Catch ex As Exception

        End Try
    End Sub
    Private Sub CuentasAplicar(ByVal PintValorAjustar As Double, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal PstrcuentaDebito As String, ByVal PstrCuentaCredito As String)
        Dim PIntValor As Long
        PIntValor = PintValorAjustar
        If PIntValor <> 0 Then
            Call GeneraValores(PstrcuentaDebito, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, 1)
            Call GeneraValores(PstrCuentaCredito, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, 2)

        End If

    End Sub

    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal PIntValor As Long, ByVal PintTipo As Integer)
        Dim Pstrtercero2 As String = ""
        Dim Mensaje As String = ""
        Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "")


        If Cl_FuncionesBD.ValidaCuentaNivel(Pstrcuenta, True, Mensaje, False, False) = False Then
            Exit Sub

        End If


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

        Else
            Strsql += ",0"
            Strsql += "," & PIntValor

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



    Private Sub RgrTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgrTipo.SelectedIndexChanged
        LeerDetalle(True)
    End Sub
End Class