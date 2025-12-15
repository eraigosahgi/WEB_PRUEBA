Imports FworkHgi
Imports HGInetFormularios
Imports System.Array
Imports System.IO

Public Class FrmDeterioroCartera
    Dim Strsql As String
    Dim CmdDetalle As New Cl_EjecutarSQL
    Dim CmdParametros As New Cl_EjecutarSQL
    Dim StrCuentaDeterioro As String = Cl_FuncionesBD.GetEmpresaCampoString("StrDetCarteraCtaDeterioro")
    Dim StrCuentaGasto As String = Cl_FuncionesBD.GetEmpresaCampoString("StrDetCarteraCtaGasto")

    'Dim editar, ingresar, eliminar, anular, imprimir As Boolean

    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        DgrParametros.AutoGuardar = True

        LeerParametros(True)



        DatFechaCorte.EditValue = Now.Date
        LeerDetalle(True)

    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerParametros(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",StrTipoTercero as TipoTercero" & vbCrLf
            StrSql += ",StrClase as Clase" & vbCrLf
            StrSql += ",IntEdad1 as De" & vbCrLf
            StrSql += ",IntEdad2 as A" & vbCrLf
            StrSql += ",IntPorcentaje as Porcentaje" & vbCrLf
            'StrSql += ",StrCuentaDebito as CtaDebito" & vbCrLf
            'StrSql += ",StrCuentaCredito as CtaCredito" & vbCrLf
            StrSql += "From TblParDeterioroCartera" & vbCrLf
            StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            






            CmdParametros = New Cl_EjecutarSQL()
        

            With DgrParametros

                .DataSource = CmdParametros.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                CmdParametros.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                'CmdParametros.ds.Tables(0).Columns("Fecha").DefaultValue = DatFechaPago.EditValue
                 Try
                    .GridView1.Columns("Empresa").Visible = False
                
                    DgrParametros.Formatogrid(False)
                    .GridView1.Columns("TipoTercero").Tag = "TblTiposTercero"
                    .GridView1.Columns("Clase").Tag = "TblClases"
                    '.GridView1.Columns("CtaDebito").Tag = Cl_VariablesGlobales.PlanContable
                    '.GridView1.Columns("CtaCredito").Tag = Cl_VariablesGlobales.PlanContable
                    .PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje2)
                    '.PonerTotalGrid("Porcentaje", 1)
                    .GridView1.Columns("De").MinWidth = 50
                    .GridView1.Columns("A").MinWidth = 50
                    DgrParametros.AltoAnchoGrid(650, 650, 5)

                Catch ex As Exception

                End Try

                If Foco = True Then
                    If Foco = True Then
                        .GridView1.FocusedColumn = .GridView1.Columns("TipoTercero")
                        .GridView1.MoveLast()
                        .Focus()
                    End If
                End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select TblDeterioroCartera.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntAno as Ano" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntPeriodo as Periodo" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntTransaccion as Tr" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntDocumento as Documento" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntCuota as Cuota" & vbCrLf
            StrSql += ",TblDeterioroCartera.StrTercero as Tercero" & vbCrLf
            StrSql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
            'StrSql += ",TblDocumentosCuotas.DatVencimiento as Vence" & vbCrLf
            StrSql += ",TblDocumentos.DatVencimiento as Vence" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntEdad as Edad" & vbCrLf

            StrSql += ",TblDeterioroCartera.IntPorcentaje as Porcentaje" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntSaldo as Saldo" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntDeteriorado as Deteriorado" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntDeterioroCal as Calculado" & vbCrLf
            StrSql += ",TblDeterioroCartera.IntDeterioro as Deterioro" & vbCrLf
            StrSql += ",TblDeterioroCartera.StrDetalle as Observacion" & vbCrLf
            '  StrSql += ",TblDeterioroCartera.StrCuentaDebito as CuentaDebito" & vbCrLf
            'StrSql += ",TblDeterioroCartera.StrCuentaCredito as CuentaCredito" & vbCrLf

            StrSql += "From TblDeterioroCartera " & vbCrLf
            StrSql += "Inner Join TblDocumentos On TblDeterioroCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            'StrSql += "Inner Join TblDocumentosCuotas On TblDeterioroCartera.IntEmpresa = TblDocumentosCuotas.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentosCuotas.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentosCuotas.IntDocumento And TblDeterioroCartera.IntCuota = TblDocumentosCuotas.IntCuota" & vbCrLf
            'StrSql += "Inner Join TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += "Inner Join TblTerceros On TblDeterioroCartera.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf








            CmdDetalle = New Cl_EjecutarSQL()
            LeerDetalleComando(CmdDetalle)
            'forma.DgrDetalle.DataSource = cmdDet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            With DgrDetalle1

                .DataSource = CmdDetalle.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                CmdDetalle.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                CmdDetalle.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
                CmdDetalle.ds.Tables(0).Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
                'cmd.ds.Tables(0).Columns("Etapa").DefaultValue = 0
                Try
                    .GridView1.Columns("Empresa").Visible = False
                    .GridView1.Columns("Ano").Visible = False
                    .GridView1.Columns("Periodo").Visible = False
                    .GridView1.Columns("Cuota").Visible = False

                    'Dgr.GridView1.Columns("Tercero").Visible = False

                    DgrDetalle1.Formatogrid(False)
                    .Formatogrid(False)
                    .PonerTotalGrid("Saldo", 1)
                    .PonerTotalGrid("Deteriorado", 1)
                    .PonerTotalGrid("Calculado", 1)
                    .PonerTotalGrid("Deterioro", 1)
                    .PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje2)
                    .GridView1.Columns("Documento").Width = 70
                    .GridView1.Columns("Nombre").Width = 200
                    .GridView1.Columns("Saldo").MinWidth = 80
                    .GridView1.Columns("Deteriorado").MinWidth = 80
                    .GridView1.Columns("Calculado").MinWidth = 80
                    .GridView1.Columns("Deterioro").MinWidth = 80
                    DgrDetalle1.AltoAnchoGrid(860, 860, 10)

                Catch ex As Exception

                End Try

                If Foco = True Then
                    If Foco = True Then
                        .GridView1.FocusedColumn = .GridView1.Columns("Transaccion")
                        .GridView1.MoveLast()
                        .Focus()
                    End If
                End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub


    Private Sub Dgr_Guardar(ByVal sender As Object) Handles DgrDetalle1.Guardar
        CmdDetalle.GrabarGridVariasTablas()
    End Sub

    Private Sub DgrParametros_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrParametros.CambiaFila

    End Sub
    Private Sub Parametros_Guardar(ByVal sender As Object) Handles DgrParametros.Guardar
        CmdParametros.GrabarGrid()
    End Sub

    Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
        Try
            Cargar()
            AsignaPorcentaje()
            LeerDetalle(True)
        Catch ex As Exception

        End Try
        
    End Sub
    Private Sub Cargar()

        Dim Strsql As String

        Cl_FuncionesBD.QryCarteraEdad(DatFechaCorte.EditValue)
        Strsql = "Delete From TblDeterioroCartera" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "Insert Into TblDeterioroCartera(IntEmpresa,IntAno,IntPeriodo,IntTransaccion,IntDocumento,IntCuota,IntSaldo,IntEdad)" & vbCrLf
        Strsql += "Select QryCartera.IntEmpresa" & vbCrLf
        Strsql += ",QryCartera.IntAno" & vbCrLf
        Strsql += ",QryCartera.IntPeriodo" & vbCrLf
        Strsql += ",IntTransaccion" & vbCrLf
        Strsql += ",IntDocumento" & vbCrLf
        Strsql += ",0" & vbCrLf
        'Strsql += ",IntCuota" & vbCrLf
        Strsql += ",Sum(IntSaldoF)" & vbCrLf
        Strsql += ",Max(IntEdadDocDoc)" & vbCrLf
        'Strsql += ",0" & vbCrLf & vbCrLf
        Strsql += "from QryCartera" & vbCrLf
        Strsql += "Left join TblTransacciones on QryCartera.IntEmpresa = TblTransacciones.IntEmpresa and QryCartera.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
        Strsql += "Where QryCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And QryCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And QryCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "and TblTransacciones.IntCxC = 1" & vbCrLf
        Strsql += "and QryCartera.DatVencimiento <= '" & DatFechaCorte.EditValue & "'" & vbCrLf
        'If ChkSoloFecha.Checked Then
        'Strsql += "and QryCartera.DatVencimiento = '" & DatFechaCorte.EditValue & "'" & vbCrLf
        'End If

        'Strsql += "Group By QryCartera.IntEmpresa,IntAno,IntPeriodo,IntTransaccion,IntDocumento,IntCuota" & vbCrLf
        Strsql += "Group By QryCartera.IntEmpresa,IntAno,IntPeriodo,IntTransaccion,IntDocumento" & vbCrLf
        Strsql += "Having Sum(IntSaldoF) <> 0" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "UpDate TblDeterioroCartera" & vbCrLf
        Strsql += "Set TblDeterioroCartera.StrTercero = TblDocumentos.StrTercero" & vbCrLf
        'Strsql += ",TblDeterioroCartera.IntEdad = '" & DatFechaCorte.EditValue & "' - TblDocumentos.DatVencimiento" & vbCrLf
        Strsql += "From TblDeterioroCartera " & vbCrLf
        Strsql += "Inner Join TblDocumentos On TblDeterioroCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        'Strsql += "Inner Join TblDocumentosCuotas On TblDeterioroCartera.IntEmpresa = TblDocumentosCuotas.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentosCuotas.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentosCuotas.IntDocumento And TblDeterioroCartera.IntCuota = TblDocumentosCuotas.IntCuota" & vbCrLf
        'Strsql += "Inner Join TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Private Sub AsignaPorcentaje()


        Dim Strsql As String

        Strsql = "Select IntEmpresa as Empresa" & vbCrLf
        Strsql += ",StrTipoTercero as TipoTercero" & vbCrLf
        Strsql += ",StrClase as Clase" & vbCrLf
        'Strsql += ",StrCuentaDebito as CuentaDebito" & vbCrLf
        'Strsql += ",StrCuentaCredito as CuentaCredito" & vbCrLf
        Strsql += ",IntEdad1 as Edad1" & vbCrLf
        Strsql += ",IntEdad2 as Edad2" & vbCrLf
        Strsql += ",IntPorcentaje as Porcentaje" & vbCrLf
        Strsql += "From TblParDeterioroCartera" & vbCrLf




        Dim CmdPar As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim StrTipoTercero As String
        Dim StrClase As String
        'Dim StrCuentaDebito As String
        'Dim StrCuentaCredito As String
        Dim IntEdad1 As Integer
        Dim IntEdad2 As Integer
        Dim IntPorcentaje As Double


        CmdPar = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = CmdPar.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        For J = 0 To Lector.Rows.Count - 1
            StrTipoTercero = Lector.Rows(J)("TipoTercero")
            StrClase = Lector.Rows(J)("Clase")
            'StrCuentaDebito = Lector.Rows(J)("CuentaDebito")
            'StrCuentaCredito = Lector.Rows(J)("CuentaCredito")
            IntEdad1 = Lector.Rows(J)("Edad1")
            IntEdad2 = Lector.Rows(J)("Edad2")
            IntPorcentaje = Lector.Rows(J)("Porcentaje")
            AsignaPorcentajeDetalle(StrTipoTercero, StrClase, IntEdad1, IntEdad2, IntPorcentaje)
        Next J
    
        Strsql = "Update TblDeterioroCartera" & vbCrLf
        Strsql += "Set IntDeteriorado = TblConsaldos.IntSaldo" & vbCrLf
        Strsql += "From TblDeterioroCartera " & vbCrLf
        Strsql += "Left Join QryConsaldosNIIF as TblConsaldos on TblDeterioroCartera.IntEmpresa = TblConsaldos.IntEmpresa" & vbCrLf
        Strsql += "And TblDeterioroCartera.IntAno = TblConsaldos.IntAno" & vbCrLf
        Strsql += "And TblDeterioroCartera.IntPeriodo = TblConsaldos.IntPeriodo" & vbCrLf
        Strsql += "And TblDeterioroCartera.StrTercero = TblConsaldos.StrTercero" & vbCrLf
        Strsql += "And TblDeterioroCartera.IntDocumento = TblConsaldos.StrReferencia" & vbCrLf

        Strsql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And TblConsaldos.StrCuenta = '" & StrCuentaDeterioro & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UpDate TblDeterioroCartera" & vbCrLf
        Strsql += "Set IntDeterioroCal = IntSaldo * IntPorcentaje" & vbCrLf
        Strsql += "From TblDeterioroCartera " & vbCrLf
        Strsql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "UpDate TblDeterioroCartera" & vbCrLf
        Strsql += "Set IntDeterioro = IntDeterioroCal - IntDeteriorado" & vbCrLf
        Strsql += "From TblDeterioroCartera " & vbCrLf
        Strsql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



    End Sub
    Private Sub AsignaPorcentajeDetalle(PTipoTercero As String, Pclase As String, PEdad1 As Integer, PEdad2 As Integer, PPorcentaje As Double)
        Dim Strsql As String
        Dim CboTipoTercero As New HgiComboTabla
        Dim CboClase As New HgiComboTabla

        CboTipoTercero.TxtClave.Text = PTipoTercero
        CboClase.TxtClave.Text = Pclase

        Strsql = "UpDate TblDeterioroCartera" & vbCrLf
        Strsql += "Set IntPorcentaje = " & PPorcentaje & vbCrLf
        Strsql += "From TblDeterioroCartera " & vbCrLf
        Strsql += "Inner Join TblDocumentos On TblDeterioroCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        'Strsql += "Inner Join TblDocumentosCuotas On TblDeterioroCartera.IntEmpresa = TblDocumentosCuotas.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentosCuotas.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentosCuotas.IntDocumento And TblDeterioroCartera.IntCuota = TblDocumentosCuotas.IntCuota" & vbCrLf
        Strsql += "Inner Join TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And TblDeterioroCartera.IntEdad >= " & PEdad1 & vbCrLf
        Strsql += "And TblDeterioroCartera.IntEdad < " & PEdad2 & vbCrLf
        Strsql += Cl_FuncionesBD.GetCondCombo(CboTipoTercero, "TblTerceros.IntTipoTercero")
        Strsql += Cl_FuncionesBD.GetCondCombo(CboClase, "TblDocumentos.StrClase")

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub
    
    Private Sub LeerDetalleComando(ByRef Cmd As Cl_EjecutarSQL)
        Dim j As Integer
        Dim SqlUpdate As String
        Dim SqlInsert As String
        Dim SqlDelete As String
        Dim StrCondicion As String
        Cmd.da.UpdateCommand = Cmd.SqlUpdate
        Cmd.da.DeleteCommand = Cmd.SqlDelete
        Cmd.da.InsertCommand = Cmd.SqlInsert
        Try

            Dim Param(10) As Cl_VariablesGlobales.Parametro


            Dim CmdTipoD As New Cl_EjecutarSQL(1)
            Param(1).Campo = "Empresa"
            Param(2).Campo = "Ano"
            Param(3).Campo = "Periodo"
            Param(4).Campo = "Tr"
            Param(5).Campo = "Documento"
            Param(6).Campo = "Cuota"
            Param(7).Campo = "Tercero"
            Param(8).Campo = "Saldo"
            Param(9).Campo = "Deterioro"
            Param(10).Campo = "Observacion"




            For j = 1 To UBound(Param)
                Cl_FuncionesBD.GetDatosParametro(Param(j))
                Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
            Next

            'Condicion de los comandos
            StrCondicion = " Where IntEmpresa=@Empresa" & vbCrLf
            StrCondicion += "And IntAno=@Ano" & vbCrLf
            StrCondicion += "And IntPeriodo=@Periodo" & vbCrLf
            StrCondicion += "And IntTransaccion=@Tr" & vbCrLf
            StrCondicion += "And IntDocumento=@Documento" & vbCrLf
            StrCondicion += "And IntCuota=@Cuota" & vbCrLf
            
            'Comando Update
            SqlUpdate = "Update TblDeterioroCartera " & vbCrLf
            SqlUpdate += "Set StrTercero=@Tercero" & vbCrLf
            SqlUpdate += ",IntDeterioro=@Deterioro" & vbCrLf
            SqlUpdate += ",StrDetalle=@Observacion" & vbCrLf

            SqlUpdate = SqlUpdate & StrCondicion
            Cmd.SqlUpdate.CommandText = SqlUpdate

            'Comando Insert
            SqlInsert = "Insert  into TblDeterioroCartera(IntEmpresa,IntAno,IntPeriodo,IntTransaccion,intSaldo,IntDeterioro"
            SqlInsert += ")"
            SqlInsert += " Select @Empresa" & vbCrLf
            SqlInsert += ",@Ano" & vbCrLf
            SqlInsert += ",@Periodo" & vbCrLf
            SqlInsert += ",@Transaccion" & vbCrLf
            SqlInsert += ",@Documento" & vbCrLf
            SqlInsert += ",@Saldo" & vbCrLf
            SqlInsert += ",@Deterioro" & vbCrLf
            Cmd.SqlInsert.CommandText = SqlInsert

            'Comando Delete
            SqlDelete = "Delete From TblDeterioroCartera" & vbCrLf
            SqlDelete += StrCondicion & vbCrLf
            Cmd.SqlDelete.CommandText = SqlDelete

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub DatFechaPago_TeclaEnter(Sender As Object)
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

            Strsql = "SELECT TblDeterioroCartera.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",TblDocumentos.StrTercero as Tercero" & vbCrLf
            Strsql += ",TblDeterioroCartera.IntDocumento as Documento" & vbCrLf
            Strsql += ",IntDeterioro as Deterioro" & vbCrLf
            Strsql += "From TblDeterioroCartera" & vbCrLf
            Strsql += "Inner Join TblDocumentos On TblDeterioroCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblDeterioroCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblDeterioroCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "Where TblDeterioroCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblDeterioroCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblDeterioroCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblDeterioroCartera.IntDeterioro <> 0" & vbCrLf


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim Tercero As String
            Dim Referencia As String
            Dim CuentaCredito As String
            Dim CuentaDebito As String
            Dim Valor As Double
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer

			CuentaDebito = StrCuentaGasto
			CuentaCredito = StrCuentaDeterioro


            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Try

                    Tercero = Lector.Rows(J)("Tercero")
                    Referencia = Lector.Rows(J)("Documento")
                    Valor = Lector.Rows(J)("Deterioro")
                    CuentasAplicar(Valor, Tercero, "0", "0", "0", Referencia, CuentaDebito, CuentaCredito)

                Catch ex As Exception

                End Try
                
            Next J

            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception

        End Try







    End Function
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

    Private Sub TblComprobante_Load(sender As Object, e As EventArgs) Handles TblComprobante.Load

    End Sub

    Private Sub TblComprobante_TeclaEnter(Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub
End Class