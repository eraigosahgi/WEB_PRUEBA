Option Strict Off
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports VB = Microsoft.VisualBasic

Imports System.Threading
Imports System.Data
Imports System.Data.SqlClient





Friend Class FrmUtilidad
    Public Structure Clave
        Dim Campo As String
        Dim Posicion As Integer
        Dim Tipo As String
    End Structure
    Public Structure SLista
        Dim Tabla As String
        Dim Campo As String
        Dim Accion As String
        Dim Tipo As String
        Dim Tamano1 As String
        Dim Resultado As String
    End Structure
    Dim Origen As Byte
    Dim Lista As New SLista
    Dim IntItem As Integer
    Dim ArchivoConfig As String



    Dim ProcesoOk As Boolean
    Dim Strsql As String
    Dim Item As System.Windows.Forms.ListViewItem
    Dim PintTiempoconexionM As Short




    Dim PintTiempoconexion As Short
    Dim BytCrearBase1 As Byte
    Dim Posicion As Boolean
    Dim BolDatos As Boolean
    Dim Modelo As String
    Dim Datos As String
    Dim ModeloDbo As String
    Dim DatosDbo As String
    Dim BolLista As Boolean = True
    Dim Veces As Integer
    Dim StrIntercalacion As String = "Modern_Spanish_CI_AS"
    Dim BolProceso As Boolean
    Dim Procesos As Integer
    Dim HoraI As DateTime
    Dim HoraF As DateTime
    Dim Version As String
















    Private Sub CmdBaseVersion_Click()

    End Sub




    'UPGRADE_WARNING: El evento ChkConsulta.CheckStateChanged se puede desencadenar cuando se inicializa el formulario. Haga clic aquí para obtener más información: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="88B12AE1-6DE0-48A0-86F1-60C0686C026A"'


    Private Sub CmdBloqueo_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdBloqueo.Click
        If ChkBloqueo.CheckState = 1 Then
            BloquearBase2()
        Else
            DesBloquearBase2()
        End If
    End Sub

    Private Sub CmdBorrarEstadisticas_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdBorrarEstadisticas.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        PreparaProceso(0)
        Cl_Utilidad.QuitarEstad("")
        TerminaProceso(0)
        Cl_Funciones.PararBarraProgreso()
        MsgBox("Estadisticas Eliminadas")



    End Sub


    Private Sub xQuitarEstad(PTabla As String)

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Estadisticas...."
        MostrarMensaje()
        Dim Strsql As String
        Dim Tabla As String
        'Dim PIntObjeto As Integer
        Dim Estadistica As String

        Strsql = "SELECT OBJECT_NAME(id) AS [table], name AS [index] "
        Strsql = Strsql & " FROM sysindexes "


        Strsql = "SELECT OBJECT_NAME(id) AS tabla " & vbCrLf
        Strsql += ",name AS Estadistica " & vbCrLf
        Strsql += " FROM sysindexes " & vbCrLf
        If PTabla <> "" Then
            Strsql += "WHERE OBJECT_NAME(id) = '" & PTabla & "'"
        End If


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Try
                Estadistica = Lector.Rows(J)("Estadistica")
            Catch ex As Exception
                Estadistica = ""
            End Try

            If Len(Estadistica) > 0 Then
                If UCase(VB.Left(Tabla, 3)) <> "SYS" Then
                    Strsql = "Drop Statistics " & Tabla & "." & Estadistica
                    Call EjecutaInstruccion(Strsql, 1, 0)
                Else
                    If UCase(Tabla) = "SYSAUDIT" Then
                        Strsql = "Drop Statistics " & Tabla & "." & Estadistica
                        Call EjecutaInstruccion(Strsql, 1, 0)
                    End If
                End If
            End If



        Next J
        Cl_Funciones.PararBarraProgreso()



    End Sub
    Private Sub FijarIntercalacion()

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Estableciendo Intercalacion...."
        MostrarMensaje()
        Dim Strsql As String





        Strsql = "SELECT 'ALTER TABLE ' + o.name + ' ALTER COLUMN ' + C.name + ' ' + " & vbCrLf
        Strsql += "T.name +'(' + CAST(c.length as varchar(4)) + ') COLLATE ' + " & vbCrLf
        Strsql += "'" & StrIntercalacion & "' as Str" & vbCrLf
        Strsql += "from syscolumns C, sysobjects O, systypes T " & vbCrLf
        Strsql += "where (C.collation is not null) and C.id = O.id and c.TYPE = T.TYPE AND" & vbCrLf
        Strsql += "C.XUSERTYPE = T.XUSERTYPE AND o.type = 'U'  " & vbCrLf
        Strsql += "ORDER BY O.NAME" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Procesa As Boolean = True
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            Strsql = Lector.Rows(J)("Str")
            Strsql = Cl_FuncionesTexto.ReemplazaCaracter(Strsql, "varchar(-1)", "varchar(Max)")
            If EjecutaInstruccion(Strsql, 1, 1) <> "OK" Then
                J = J
            End If



        Next J





        Cl_Funciones.PararBarraProgreso()



    End Sub





    Private Sub FinalizaHgiNetAdm()
        If PreparaProceso(0) = False Then
            Exit Sub
        End If
        Cl_Utilidad.QuitarRelaciones("")

        Strsql = "Update tbldetalledocumentos" & vbCrLf
        Strsql += "Set tbldetalledocumentos.strdescripcion1 = Null" & vbCrLf
        Strsql += "from tbldetalledocumentos inner join tblproductos on tbldetalledocumentos.strproducto = tblproductos.stridproducto" & vbCrLf
        Strsql += "Where tbldetalledocumentos.strdescripcion1 = tblproductos.strDescripcion" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "insert into TblParametrosContabilidadAdm(IntEmpresa,IntTipo,IntTransaccion,StrLinea,IntValor,IntPorcentaje,StrNaturaleza,StrCuentaPCGA,StrSucursal,StrCCosto,StrSubCCosto,StrDocumento,StrDocRef,StrNit,StrAgrupar,StrDetalle,IntBase,IntVigente,StrVendedor,StrIva,StrCartera,IntCabeza,StrFPago,IntTipoTercero,IntRegimenTercero,IntBase2)" & vbCrLf
        Strsql += "SELECT IntEmpresa,IntTipo,IntTransaccion,StrLinea,IntValor,IntPorcentaje,StrNaturaleza,StrCuenta,StrSucursal,StrCCosto,StrSubCCosto,StrDocumento,StrDocRef,StrNit,StrAgrupar,StrDetalle,IntBase,IntVigente,StrVendedor,StrIva,StrCartera,IntCabeza,StrFPago,IntTipoTercero,IntRegimenTercero,IntBase2" & vbCrLf
        Strsql += "From dblParametrosContabilidad" & vbCrLf
        Strsql += "Where len(strCuenta) > 0" & vbCrLf
        Strsql += "And len(strDocumento) > 0" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "Update tblparametroscontabilidadadm" & vbCrLf
        Strsql += "Set IntCabeza = 1" & vbCrLf
        Strsql += "where intTipo = 3" & vbCrLf
        Strsql += "and StrLinea <> '*'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadadm" & vbCrLf
        Strsql += "Set IntCabeza = 0" & vbCrLf
        Strsql += "where intCabeza <> 1" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tbltransacciones" & vbCrLf
        Strsql += "Set intcausacion = 3" & vbCrLf
        Strsql += "Where intcausacion = 1" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tbltransacciones" & vbCrLf
        Strsql += "Set intcausacion = 1" & vbCrLf
        Strsql += "Where intcausacion = 0" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tbltiposRecibo" & vbCrLf
        Strsql += "Set intidtipoRecibo = 'T' + intidtipoRecibo" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update TbltiposRecibo" & vbCrLf
        Strsql += "Set inttipoReciboAux = 'T' + inttipoReciboAux" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "insert into TblTransacciones(IntEmpresa,IntidTransaccion,StrDescripcion,IntTipoPago,IntVisible,IntFormatoFactura,IntFormato1,IntNit,IntDetalle,IntBase,IntCuenta,IntTerceroDefecto,IntAccion,StrPrefijo,IntTipoReciboAux,IntOperacionDoc,IntInicial,IntFinal,IntDiferencia,IntContFecha,IntCambiar,IntCuadre,intManConsecutivo,IntCausacion,IntBeneficiario)" & vbCrLf
        Strsql += "SELECT IntEmpresa,IntidTipoRecibo,StrDescripcion,IntTipo,IntVisible,IntFormato,IntFormato1,IntNit,IntDetalle,IntBase,IntCuenta,IntTerceroDefecto,IntOperacion,StrPrefijo,IntTipoReciboAux,IntResta,IntInicial,IntFinal,IntDiferencia,IntContFecha,IntCambiar,IntCuadre,intConTConsecutivo,2,IntBeneficiario " & vbCrLf
        Strsql += "FROM TblTiposRecibo" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)



        Strsql = "Update tblParaMetrosContabilidadAdm" & vbCrLf
        Strsql += "set intTransaccion = 'T' + intTransaccion" & vbCrLf
        Strsql += "Where intTipo = 2" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)




        Strsql = "Update tblDocPAgos" & vbCrLf
        Strsql += "set inttipoRecibo = 'T' + inttipoRecibo" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblForPAgos" & vbCrLf
        Strsql = Strsql & " set inttipoRecibo = 'T' + inttipoRecibo" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblDetallePagos" & vbCrLf
        Strsql = Strsql & " set inttipoRecibo = 'T' + inttipoRecibo" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
        Strsql += "Set IntCabeza = 1" & vbCrLf
        Strsql += ",IntValor  = 'Valor'" & vbCrLf
        Strsql += "where IntValor  = 'Banco'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
        Strsql += "Set IntValor  = 'Valor'" & vbCrLf
        Strsql += "where IntValor  = '*'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
        Strsql += "Set StrCuentaPCGA  = '='" & vbCrLf
        Strsql += "where StrCuentaPCGA  = '*'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
        Strsql += "Set StrSucursal  = '='" & vbCrLf
        Strsql += "where StrSucursal  = '*'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
        Strsql += "Set StrCCosto  = '='" & vbCrLf
        Strsql += "where StrCCosto  = '*'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblparametroscontabilidadAdm" & vbCrLf
        Strsql += "Set StrSubCCosto  = '='" & vbCrLf
        Strsql += "where StrSubCCosto  = '*'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Delete From tblParaMetrosContabilidadAdm" & vbCrLf
        Strsql += "Where IntTransaccion not in (Select IntIdTransaccion From TblTransacciones)" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblempresas" & vbCrLf
        Strsql += "Set strformatocantidad = 'n0'" & vbCrLf
        Strsql += ",StrFormatoValor= 'n0'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "update  tblmmparametros" & vbCrLf
        Strsql += "Set strcuentaf = strcuenta" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update TblUsuarios" & vbCrLf
        Strsql += "Set IntEstadoUsuario=1" & vbCrLf
        Strsql += "Where StrIdUsuario = 'admin'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "insert into tbldocumentospago(IntEmpresa,IntTransaccion,IntDocumento,IntForPago,StrDocRef,IntDenominacion,IntCant,IntValorUni,IntValor)" & vbCrLf
        Strsql += "select IntEmpresa,IntTransaccion,IntDocumento,0,0,0,1,IntTotal,IntTotal" & vbCrLf
        Strsql += "From TblDocumentos" & vbCrLf
        Strsql += "where cast(intEmpresa as nvarchar) + cast(intTransaccion as nvarchar) + cast(intDocumento as nvarchar)" & vbCrLf
        Strsql += "not in (Select cast(intEmpresa as nvarchar) + cast(intTransaccion as nvarchar) + cast(intDocumento as nvarchar) From tbldocumentospago)" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update TblSaldosBancos" & vbCrLf
        Strsql += "Set IntSaldoI=IntSaldoF" & vbCrLf
        Strsql += "Where IntSaldoI = 0" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "insert into tblanos(IntIdAno)" & vbCrLf
        Strsql += "select intano from tblcalendarioadm" & vbCrLf
        Strsql += "where intano not in (Select IntIdano From TblAnos)" & vbCrLf
        Strsql += "Group by intano" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "insert into tblanos(IntIdAno)" & vbCrLf
        Strsql += "select intano from tblcalendarioNom" & vbCrLf
        Strsql += "where intano not in (Select IntIdano From TblAnos)" & vbCrLf
        Strsql += "Group by intano" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)



        'Strsql = "insert Into tblprestamos(Intdocumento,StrEmpleado,StrConcepto,IntAno,IntPeriodo,IntValor,IntCuota,Inttasa)" & vbCrLf
        'Strsql += "select IntDocumento,StrEmpleado,StrConcepto" & vbCrLf
        'Strsql += ",Min(intano) as Ano" & vbCrLf
        'Strsql += ",Min(intPeriodo) as Periodo" & vbCrLf
        'Strsql += ",max(intSaldoanterior) as Valor" & vbCrLf
        'Strsql += ",Max(intCuota) as cuota" & vbCrLf
        'Strsql += ",Max(intTasa) as tasa" & vbCrLf
        'Strsql += "from TblSaldosNom" & vbCrLf
        'Strsql += "Group by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
        'Strsql += "order by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
        'Call EjecutaInstruccion(StrSql, 1, 1)
        Strsql = "Delete" & vbCrLf
        Strsql += "From TblParametrosContabilidadAdm" & vbCrLf
        Strsql += "Where  cast(IntEmpresa as varchar) + '-' + cast(IntTransaccion as varchar)" & vbCrLf
        Strsql += "not in (Select cast(IntEmpresa as varchar) + '-' + cast(IntIdTransaccion as varchar)" & vbCrLf
        Strsql += "From TblTransacciones)" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        If Cl_Utilidad.ColocarRelaciones(1) = False Then
            Lista.Tabla = "IR"
            Lista.Campo = "Campos"
            Lista.Accion = "Dato"
            Lista.Tipo = ""
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"
            Muestralista()
        End If

        TerminaProceso(0)


        MsgBox("Proceso Finalizado")
    End Sub
    Private Sub FinalizaHgiNetNom()
        If PreparaProceso(0) = False Then
            Exit Sub
        End If
        Strsql = "Update tblempresas" & vbCrLf
        Strsql = Strsql & " Set strformatocantidad = 'n0'" & vbCrLf
        Strsql = Strsql & " ,StrFormatoValor= 'n0'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "Update TblUsuarios" & vbCrLf
        Strsql += "Set IntEstadoUsuario=1" & vbCrLf
        Strsql += "Where StrIdUsuario = 'admin'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "insert into tblanos(IntIdAno)" & vbCrLf
        Strsql += " select intano from tblcalendarioNom" & vbCrLf
        Strsql += " where intano not in (Select IntIdano From TblAnos)" & vbCrLf
        Strsql += " Group by intano" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "insert Into tblprestamos(Intdocumento,StrEmpleado,StrConcepto,IntAno,IntPeriodo,IntValor,IntCuota,Inttasa)" & vbCrLf
        Strsql += "select IntDocumento,StrEmpleado,StrConcepto" & vbCrLf
        Strsql += ",Min(intano) as IntAno" & vbCrLf
        Strsql += ",Min(intPeriodo) as IntPeriodo" & vbCrLf
        Strsql += ",max(intSaldoanterior) as IntValor" & vbCrLf
        Strsql += ",Max(intCuota) as Intcuota" & vbCrLf
        Strsql += ",Max(intTasa) as Inttasa Into TblPrestamos" & vbCrLf
        Strsql += "from TblSaldosNom" & vbCrLf
        Strsql += "Group by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
        Strsql += "order by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
        'Call EjecutaInstruccion(StrSql, 1, 1)

        TerminaProceso(0)


        MsgBox("Proceso Finalizado")
    End Sub

    Private Sub CmdHgiNet_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdHgiNetAdm.Click
        If PreparaProceso(0) = False Then
            Exit Sub
        End If
        PreparaHgiNetIni()
        PreparaHgiNetAdm()
        PreparaHgiNetFin()
        TerminaProceso(0)
        MsgBox("Proceso Finalizado")

    End Sub
    Private Sub PreparaHgiNetAdm()


        Strsql = "EXECUTE sp_rename N'dbo.TblFacturaSerie.IntLocal', N'StrLocal', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblGrupos.IntIdGrupo', N'StrIdGrupo', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 0)
        Strsql = "EXECUTE sp_rename N'dbo.TblGrupos.IntLinea', N'StrLinea', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblLineas.IntIdLinea', N'StrIdLinea', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblLocales.IntIdLocal', N'StrIdLocal', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblLocalesPropietarios.IntLocal', N'StrLocal', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblProductos.IntLinea', N'StrLinea', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblProductos.IntGrupo', N'StrGrupo', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.tblsaldosbancos.IntSaldoB', N'IntSaldoF', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblTransacciones.IntResta', N'IntOperacionDoc', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblTransacciones.IntOperacion', N'IntAccion', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 0)
        Strsql = "EXECUTE sp_rename N'dbo.TblCalendario', N'TblCalendarioAdm'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblComisiones', N'TblComisiones1'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblContactos', N'TblContactos1'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblPagos', N'TblDocPagos'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblParametrosContabilidad', N'dblParametrosContabilidad'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblRegimen', N'TblRegimenTrib'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblInterfaz', N'TblInterfaz1'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblTiposInterfaz', N'TblTiposInterfazAdm'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblConsultas', N'TblConsultas1'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblFormasDePago.IntFormaPago', N'IntIdFormaPago', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblFormasDePago.StrFormaPago', N'StrDescripcion', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update tblDetalleInformes" & vbCrLf
        Strsql += "set intcredeb = 3" & vbCrLf
        Strsql += " where intcredeb = 0" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "delete from tblcalendarioadm" & vbCrLf
        Strsql += "where DatFechaInicial < '1900-01-01'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)







    End Sub
    Private Sub PreparaHgiNetNom()

        Strsql = "EXECUTE sp_rename N'dbo.TblCalendario', N'TblCalendarioNom'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblConceptos', N'TblConceptosNom'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblRegimen', N'TblRegimenLab'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblSaldos', N'TblSaldosNom'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblParametrosContabilidad', N'TblParametrosContabilidadNom'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblEmpleados.IntIdEmpleado', N'StrIdEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblConceptoEmpleado.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblDeducciones.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblEmpleadoEvaluacion.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)
        Strsql = "EXECUTE sp_rename N'dbo.TblEmpleadoProfesion.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblEmpleadosContratos.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblLiquidacion.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblNetos.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblSaldosNom.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblNovedadesG.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblNovedadesP.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblVacaciones.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblNoLiquidables.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "EXECUTE sp_rename N'dbo.TblTiempoLaborado.IntEmpleado', N'StrEmpleado', 'COLUMN'"
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "delete from tblformasdepago"
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "delete from TblVacaciones" & vbCrLf
        Strsql += "Where IntValor = 0" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "select IntDocumento" & vbCrLf
        Strsql += ",StrEmpleado " & vbCrLf
        Strsql += ",StrConcepto" & vbCrLf
        Strsql += ",Min(intano) as IntAno" & vbCrLf
        Strsql += ",Min(intPeriodo) as IntPeriodo" & vbCrLf
        Strsql += ",max(intSaldoanterior) as IntValor" & vbCrLf
        Strsql += ",Max(intCuota) as Intcuota" & vbCrLf
        Strsql += ",Max(intTasa) as Inttasa " & vbCrLf
        Strsql += "Into TblPrestamos" & vbCrLf
        Strsql += "from TblSaldosNom" & vbCrLf
        Strsql += "Group by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf
        Strsql += "order by StrEmpleado,StrConcepto,IntDocumento" & vbCrLf

        Call EjecutaInstruccion(Strsql, 1, 1)







    End Sub
    Private Sub PreparaHgiNetIni()
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)

        Strsql = "Update tblusuarios"
        Strsql = Strsql & " set strIdusuario = 'adminant'"
        Strsql = Strsql & " where strIdusuario = 'admin'"
        Call EjecutaInstruccion(Strsql, 1, 1)


        Cl_Utilidad.QuitarDefaults()
        Cl_Utilidad.QuitarRelaciones("")
        Cl_Utilidad.QuitarEstad("")
        Cl_Utilidad.QuitarTriggers()






    End Sub
    Private Sub PreparaHgiNetFin()



        Strsql = "Update tblEmpresas" & vbCrLf
        Strsql += "Set IntMargenIzq = 25" & vbCrLf
        Strsql += ",IntMargenDer = 25" & vbCrLf
        Strsql += ",IntMargenInf = 25" & vbCrLf
        Strsql += ",IntMargenSup = 25" & vbCrLf
        Strsql += ",StrFuenteNombre = 'Arial'" & vbCrLf
        Strsql += ",StrFuenteTamano = 6.75" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Cl_Funciones.PararBarraProgreso()
    End Sub

    Private Sub CmdQuitarDefaults_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdQuitarDefaults.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        If PreparaProceso(0) Then
        End If
        Cl_Utilidad.QuitarDefaults()
        Cl_Funciones.PararBarraProgreso()
        TerminaProceso(0)
        MsgBox("Defaults Eliminados")
    End Sub

    Private Sub CmdQuitarRelaciones_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdQuitarRelaciones.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        If PreparaProceso(0) Then
        End If
        Cl_Utilidad.QuitarRelaciones("")
        'QuitarIndices()
        Cl_Funciones.PararBarraProgreso()
        TerminaProceso(0)
        MsgBox("Proceso Finalizado")
    End Sub

    Private Sub CmdQuitarTrigger_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdQuitarTrigger.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        If PreparaProceso(0) Then
        End If
        Cl_Utilidad.QuitarTriggers()
        Cl_Funciones.PararBarraProgreso()
        TerminaProceso(0)
        MsgBox("Trigger Eliminados")
    End Sub

    Private Sub CmdRegistros_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdRegistros.Click
        If PreparaProceso(0) Then
        End If
        LstProcesos.Items.Clear()
        Me.HgiTabGeneral.SelectedTabPageIndex = 0
        ContarRegistros((False))
        TerminaProceso(0)

    End Sub

    Private Sub CMdReparar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdReparar.Click
        BloquearBase2()
        RepararBase2()
        DesBloquearBase2()
    End Sub

    Private Sub DG1_KeyPress(ByRef KeyAscii As Short)
        If KeyAscii = 13 Then
            System.Windows.Forms.SendKeys.Send("{tab}")
        End If
    End Sub





    Private Sub FrmUtilidad_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
        Origen = 0

        Dim apl1 As ApplicationServices.AssemblyInfo
        apl1 = My.Application.Info
        Me.Text = "Proceso de Migración de Base de Datos HgiNet " & Cl_Funciones.VersionApl(apl1, 2)
        Cl_FuncionesForms.CentrarForma(Me)
        LblItems.Text = ""
        
        ArchivoConfig = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.ArchivoDeRegistro, 1)
        If ArchivoConfig <> "Error" Then
            If Cl_FuncionesArchivos.ValidarArchivo(ArchivoConfig & Cl_VariablesGlobales.archivoDatosCia, False) Then
                Cl_VariablesGlobales.rutaBaseCompania = ArchivoConfig
            End If
        End If



        '  TxtServidor.Text = "Proyectos"
        'OptTipo(1).Value = True
        'If OptTipo(1).Value = True Then
        '   TxtModelo.Text = "ModeloSql"
        'End If

        Cl_VariablesGlobales.IdEdicion = 3
        Cl_Versiones.OpcionesdeInicio(False)

        'strbase = GstrArchivoDatos
        FileClose(1)




        TxtCompania.Focus()





    End Sub


    Private Sub CmdProceso_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles CmdProceso.Click
        Cl_FuncionesForms.MensajeCritico("Utilizar asistente de Actualizacion")
        Exit Sub
        BolProceso = False
        Timer1.Interval = 1000
        Timer1.Start()
        If Procesos = 0 Then
            HoraI = Date.Now

        End If
        Version = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", True)
        While BolProceso = False
            Cl_Utilidad.ProcesoDb(0, Me.LstProcesos, True)
            '    BolProceso1 = True
        End While



    End Sub



    Private Function PreparaProceso(ByVal PModelo As Byte) As Boolean
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Preparando Proceso"
        MostrarMensaje()

        'Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True)
        PreparaProceso = True
        BolLista = True
        PintTiempoconexionM = 0
        PintTiempoconexion = 0
        With LstProcesos



            .Items.Clear()
            .FullRowSelect = True
            .MultiSelect = False
            .HideSelection = False
        End With

        'System.Windows.Forms.Application.DoEvents()

        Cl_VariablesGlobales.ServidorModelo = TxtServidorM.Text
        Cl_VariablesGlobales.BaseDatosModelo = TxtModelo.Text
        Cl_VariablesGlobales.ModoAut = RgAutenticacion.SelectedIndex
        'Cl_VariablesGlobales.ModoAut = 1
        'Cl_VariablesGlobales.ModoAutModelo = RgAutenticacionM.SelectedIndex
        Cl_VariablesGlobales.ModoAutModelo = RgAutenticacion.SelectedIndex
        'Cl_VariablesGlobales.ModoAutModelo = 1



        If Len(TxtServidor1.Text) = 0 Then
            MsgBox("Debe Seleccionar un Servidor")
            Return False
        End If
        If UCase(TxtServidor1.Text & TxtDatos.Text) = UCase(TxtServidorM.Text & TxtModelo.Text) Then
            MsgBox("Las Bases de Datos Son Iguales")
            Return False
        End If




        If Len(TxtModelo.Text) = 0 Then
            MsgBox("Debe Seleccionar Base de Datos Modelo")
            Return False
        End If

        If Len(TxtDatos.Text) = 0 Then
            MsgBox("Debe Seleccionar Base de Datos")
            Return False
        End If
        If ConectarBd(0, 0, True) Then
            DesConectarBd(0)
        Else

            Return False
        End If
        Try

            Modelo = "[" & TxtServidorM.Text & "]." & TxtModelo.Text
            Datos = "[" & TxtServidor1.Text & "]." & TxtDatos.Text
            ModeloDbo = Modelo & ".Dbo."
            DatosDbo = Datos & ".Dbo."

            If ConectarBd(1, 0, False) = False Then
                'a = CStr(MIFuncionesForms.MensajeInterrogacion("Base de Datos No Existe, ¿Desea Crearla?"))
                If Cl_FuncionesForms.MensajeInterrogacion("Base de Datos No Existe, ¿Desea Crearla?", False) = System.Windows.Forms.DialogResult.Yes Then
                    BytCrearBase1 = 1
                    ConectarBd(1, 1, True)
                    Strsql = "CREATE DATABASE " & TxtDatos.Text
                    'ConectarBd(1)
                    Call EjecutaInstruccion(Strsql, 1, 1)

                End If
                Return False
            End If
            If Cl_Versiones.SetInformacionSistema(Me, False) = False Then
                Return False
            End If
            DesConectarBd(1)

            Dim Fecha As Date
            Dim Estado As Byte
            Dim Estacion As String = "Utilidad"

            Fecha = Date.Today
            Estado = 0

            Strsql = "Update TblUsuarios Set" & vbCrLf

            Strsql += "IntEstadoAd=" & Estado & vbCrLf
            Strsql += ",StrEstacionAd='" & Estacion & "'" & vbCrLf
            Strsql += ",DatUaAd ='" & Fecha & "'" & vbCrLf
            Strsql += ",IntEstadoCo=" & Estado & vbCrLf
            Strsql += ",StrEstacionCo='" & Estacion & "'" & vbCrLf
            Strsql += ",DatUaCo ='" & Fecha & "'" & vbCrLf
            Strsql += ",IntEstadoNo=" & Estado & vbCrLf
            Strsql += ",StrEstacionNo='" & Estacion & "'" & vbCrLf
            Strsql += ",DatUaNo ='" & Fecha & "'" & vbCrLf
            EjecutaInstruccion(Strsql, 1, 0)

            Strsql = "sp_addlinkedserver " & "[" & TxtServidorM.Text & "]"
            If EjecutaInstruccion(Strsql, 1, 0) <> "OK" Then

            End If
            Strsql = "sp_addlinkedserver " & "[" & TxtServidor1.Text & "]"
            If EjecutaInstruccion(Strsql, 1, 0) <> "OK" Then

            End If

            If PModelo Then
                Strsql = "sp_addlinkedserver " & "[" & TxtServidorM.Text & "]"
                EjecutaInstruccion(Strsql, 0, 0)
                EjecutaInstruccion(Strsql, 1, 0)
                Strsql = "sp_addlinkedserver " & "[" & TxtServidor1.Text & "]"
                EjecutaInstruccion(Strsql, 0, 0)
                EjecutaInstruccion(Strsql, 1, 0)

                Strsql = "select * from sys.dm_exec_sessions "




            End If
            'Strsql = "ALTER DATABASE " & TxtDatos.Text & " SET SINGLE_USER WITH ROLLBACK IMMEDIATE"
            'If EjecutaInstruccion(StrSql, 1, 1) <> "OK" Then
            'Return False
            'End If

        Catch ex As Exception

        End Try

    End Function

    Private Function TerminaProceso(ByVal PModelo As Byte) As Boolean
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Terminando Proceso"
        MostrarMensaje()
        TerminaProceso = True
        'Strsql = "ALTER DATABASE " & TxtDatos.Text & " SET MULTI_USER "
        'EjecutaInstruccion(StrSql, 1, 1)

    End Function



    Private Sub ContarRegistros(ByVal Eliminar As Boolean)
        Dim IntReg As Double
        Dim IntTotReg1 As Double
        Dim Tabla As String
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Contando Registros"
        MostrarMensaje()

        Strsql = " select Table_Name as Tabla"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_Type= 'BASE TABLE'"
        Strsql = Strsql & " Order by table_Name"

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        Dim Proceso As Boolean

        For J = 0 To Lector.Rows.Count - 1

            Tabla = Lector.Rows(J)("Tabla")
            Proceso = True
            If UCase(VB.Left(Tabla, 4)) = "MSYS" Then
                Proceso = False
            End If

            If UCase(Tabla) = "SWITCHBOARD" Then
                Proceso = False
            End If

            If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
                Proceso = False
            End If
            If UCase(Tabla) = "SYSDIAGRAMS" Then
                Proceso = False
            End If
            If Proceso Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Tablas " & J
                MostrarMensaje()
                If Eliminar Then
                    Strsql = "delete from " & Tabla
                    EjecutaInstruccion(Strsql, 1, 1)
                    'IntReg = rs.Fields(0)
                    'IntTotReg = IntTotReg + IntReg
                End If

                IntReg = Cl_FuncionesBD.RegistrosTabla(Tabla)
                IntTotReg1 = IntTotReg1 + IntReg
                Lista.Tabla = Tabla
                Lista.Campo = ""
                Lista.Tipo = "Registros"
                Lista.Tamano1 = VB.Format(IntReg, "#,###")
                Lista.Resultado = ""
                Muestralista()
                LblItems.Text = VB.Format(IntTotReg1, "#,###")





            End If



        Next J




    End Sub

    Private Sub EliminarTablas()
        Dim Tabla As String




        Strsql = "select TABLE_NAME  as Tabla" & vbCrLf
        Strsql += "From " & Datos & ".INFORMATION_SCHEMA.tables" & vbCrLf
        Strsql += "where table_Type= 'BASE TABLE'" & vbCrLf
        Strsql += "And TABLE_NAME not in (" & vbCrLf
        Strsql += "select TABLE_NAME  as Tabla" & vbCrLf
        Strsql += "From " & Modelo & ".INFORMATION_SCHEMA.tables" & vbCrLf
        Strsql += "where table_Type= 'BASE TABLE')" & vbCrLf
        Strsql += "Order by table_Name" & vbCrLf

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Tablas Sobrantes ..."
        MostrarMensaje()

        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Dim Proceso As Boolean
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Proceso = True
            If UCase(VB.Left(Tabla, 11)) = "SWITCHBOARD" Then
                Proceso = False
            End If
            If UCase(Tabla) = "DTPROPERTIES" Then
                Proceso = False
            End If
            'If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
            ' Proceso = False
            'End If
            If Proceso Then
                Lista.Tabla = Tabla
                Lista.Campo = ""
                Lista.Accion = "Eliminar"
                Muestralista()

                If EliminarTabla(Tabla) = True Then
                    MuestraResultadoLista(True)
                Else
                    MuestraResultadoLista(False)
                End If

            End If




        Next J


    End Sub
    Private Sub XEliminarTablas()
        Dim Tabla As String



        Strsql = " select Table_Name as Tabla"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_Type= 'BASE TABLE'"


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Proceso As Boolean
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Proceso = True
            If UCase(VB.Left(Tabla, 11)) = "SWITCHBOARD" Then
                Proceso = False
            End If
            If UCase(Tabla) = "DTPROPERTIES" Then
                Proceso = False
            End If
            If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
                Proceso = False
            End If
            If Proceso Then


                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Tablas y Campos Sobrantes ..."
                MostrarMensaje()
                If XValidaTablaM(Tabla) = True Then
                    'ValidarCamposTabla((Tabla))

                Else
                    Lista.Tabla = Tabla
                    Lista.Campo = ""
                    Lista.Accion = "Eliminar"
                    Muestralista()

                    If EliminarTabla(Tabla) = True Then
                        MuestraResultadoLista(True)
                    Else
                        MuestraResultadoLista(False)
                    End If

                End If
            End If





        Next J


    End Sub
    Private Sub PonerClaves()

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Claves"
        MostrarMensaje()
        'System.Windows.Forms.Application.DoEvents()
        Dim Clave As String
        Dim ClaveAnt As String = ""
        Dim Tabla As String
        Dim TablaAnt As String = ""
        Dim Campo As String
        Dim CampoAnt As String = ""



        Strsql = " select Table_Name as Tabla" & vbCrLf
        Strsql += ",Constraint_name as Clave" & vbCrLf
        Strsql += ",Column_name as Campo" & vbCrLf
        Strsql += " From INFORMATION_SCHEMA.KEY_COLUMN_USAGE"
        'Strsql += " Where Constraint_name = 'PK' + TABLE_NAME" & vbCrLf
        Strsql += " Order By Table_Name,Ordinal_Position "


        Strsql = "SELECT" & vbCrLf
        Strsql += "OBJECT_NAME(ic.OBJECT_ID) AS Tabla" & vbCrLf
        Strsql += ",COL_NAME(ic.OBJECT_ID,ic.column_id) AS Campo" & vbCrLf
        Strsql += ",i.name AS Clave" & vbCrLf
        Strsql += "FROM sys.indexes AS i" & vbCrLf
        Strsql += "INNER JOIN sys.index_columns AS ic" & vbCrLf
        Strsql += "ON i.OBJECT_ID = ic.OBJECT_ID" & vbCrLf
        Strsql += "AND i.index_id = ic.index_id" & vbCrLf
        Strsql += "WHERE(i.is_primary_key = 1)" & vbCrLf
        Strsql += "order by OBJECT_NAME(ic.OBJECT_ID),ic.Index_Column_id" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim X As Integer

        Dim J As Integer
        J = 0
        TablaAnt = Lector.Rows(J)("Tabla")
        CampoAnt = Lector.Rows(J)("Campo")
        ClaveAnt = Lector.Rows(J)("Clave")

        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Campo = Lector.Rows(J)("Campo")
            Clave = Lector.Rows(J)("Clave")

            If TablaAnt <> Tabla Then
                X = 1
                If CreaClave(TablaAnt, CampoAnt, ClaveAnt) = False Then
                    'J = Lector.Rows.Count - 1
                End If
                ClaveAnt = Clave
                TablaAnt = Tabla
                CampoAnt = Campo

            Else
                If X = 1 Then
                    CampoAnt = CampoAnt & "," & Campo
                Else
                    CampoAnt = Campo
                End If
            End If
        Next J
        Call CreaClave(TablaAnt, CampoAnt, ClaveAnt)



    End Sub



    Private Sub PonerVistas()
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Vistas"
        MostrarMensaje()
        Dim Strsql As String
        Dim Consulta As String
        Dim Sql As String


        Strsql = "Select StrIdConsulta as Consulta" & vbCrLf
        Strsql += ",Strsql as Sql" & vbCrLf
        Strsql += "From TblConsultas" & vbCrLf
        Strsql += "Order by StrIdConsulta" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            Consulta = Lector.Rows(J)("Consulta")
            Sql = Lector.Rows(J)("Sql")
            If CrearVista(Consulta, Sql) = False Then
                Sql = Sql
            End If
        Next J
    End Sub

    Private Sub ColocarRestrcciones()

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Restricciones...."
        ColocarRestriccion("TblCalendarioNom", "CK_Numero", "IntEvento >0 and IntEvento<6", "IntEvento", 1)
        ColocarRestriccion("TblEmpleados", "CK_HorasDia", "IntHorasDia >0 ", "IntHorasDia", 8)
        ColocarRestriccion("TblEmpleadosContratos", "CK_Estado", "IntEstado >=0 and IntEstado <=1", "IntEstado", 1)
        ColocarRestriccion("TblTerceros", "CK_TercerosTipoPersona", "IntTipoPersona >=1 and IntTipoPersona <=2", "IntTipoPersona", 1)
        ColocarRestriccion("TblParametrosContabilidadNom", "CK_Naturaleza", "StrNaturaleza >= 0 and StrNaturaleza <=2", "StrNaturaleza", 1)


    End Sub
    Private Sub ColocarRestriccion(ByVal PTabla As String, ByVal PRestriccion As String, ByVal Pcondicion As String, ByVal PCampo As String, ByVal Pdefault As String)
        Dim Msg As String


        Strsql = "update " & PTabla & vbCrLf
        Strsql += "Set " & PCampo & " = " & Pdefault & vbCrLf
        Strsql += "Where not " & Pcondicion & vbCrLf
        EjecutaInstruccion(Strsql, 1, 1)





        Strsql = "ALTER TABLE " & PTabla & vbCrLf
        Strsql += "Add CONSTRAINT [" & PRestriccion & "]" & vbCrLf
        Strsql += "CHECK (" & Pcondicion & ")" & vbCrLf
        If EjecutaInstruccion(Strsql, 1, 0) <> "OK" Then
            Msg = PRestriccion & vbCrLf
            Msg += Pcondicion & vbCrLf
            Lista.Tabla = PTabla
            Lista.Campo = ""
            Lista.Accion = "Restriccion"
            Lista.Tipo = PRestriccion
            Lista.Tamano1 = ""
            Lista.Resultado = Pcondicion
            Muestralista()
        End If
    End Sub
    Private Sub ColocarRestrcciones1()

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Restricciones...."
        MostrarMensaje()
        Dim Strsql As String
        Dim PstrTabla As String
        Dim PIntObjeto As Integer
        Dim PStrObjeto As String
        Dim Condicion As String
        Strsql = "select Name as Defecto" & vbCrLf
        Strsql += ",Parent_Obj as Objeto " & vbCrLf
        Strsql += "from sysobjects "
        Strsql += "Where xtype = 'c'" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            PStrObjeto = CStr(Lector.Rows(J)("Defecto"))
            PIntObjeto = CInt(Lector.Rows(J)("Objeto"))
            PstrTabla = NombreObjeto(PIntObjeto, 0)
            Condicion = CondicionCheck(PStrObjeto, 0)
            Strsql = " ALTER TABLE " & PstrTabla
            Strsql = Strsql & " Add CONSTRAINT [" & PStrObjeto & "]"
            Strsql = Strsql & " CHECK " & Condicion

            Call EjecutaInstruccion(Strsql, 1, 1)



        Next J



    End Sub
    Private Sub xQuitarRelaciones()
        Try
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Relaciones...."
            MostrarMensaje()
            Dim Tabla As String
            Dim Relacion As String
            Strsql = " select " & vbCrLf
            Strsql += "Table_NAME as Tabla " & vbCrLf
            Strsql += ",CONSTRAINT_NAME as relacion " & vbCrLf
            Strsql += " From INFORMATION_SCHEMA.Table_CONSTRAINTS" & vbCrLf
            Strsql += " Where CONSTRAINT_TYPE = 'FOREIGN KEY'" & vbCrLf
            Strsql += " Order by CONSTRAINT_NAME" & vbCrLf
            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim Procesa As Boolean = True
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Tabla = Lector.Rows(J)("Tabla")
                Relacion = Lector.Rows(J)("Relacion")
                If UCase(VB.Left(Tabla, 4)) = "MSYS" And UCase(VB.Left(Tabla, 12)) = "DTPROPERTIES" Then
                    Procesa = False
                End If
                If VB.Left(Relacion, 2) = "CK" Then
                    Procesa = False
                End If
                If Procesa Then
                    Strsql = "ALTER TABLE " & Tabla
                    Strsql = Strsql & " DROP CONSTRAINT " & Relacion
                    Call EjecutaInstruccion(Strsql, 1, 1)

                End If
                'Vvalor = 

            Next J

        Catch ex As Exception

        End Try

    End Sub
    Private Sub xQuitarDefaults(ByVal PSoloRestricciones As Boolean)
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Defaults...."
        MostrarMensaje()
        Dim Strsql As String
        Dim PstrTabla As String
        Dim PIntObjeto As Integer
        Dim PStrObjeto As String
        Strsql = "select Name as Defecto" & vbCrLf
        Strsql += ",Parent_Obj as Objeto " & vbCrLf
        Strsql += "from sysobjects "
        Strsql += "Where xtype = 'c'" & vbCrLf
        If PSoloRestricciones = False Then
            Strsql += "or xtype = 'd'" & vbCrLf
        End If
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            PStrObjeto = CStr(Lector.Rows(J)("Defecto"))
            PIntObjeto = CInt(Lector.Rows(J)("Objeto"))
            PstrTabla = NombreObjeto(PIntObjeto, 1)
            Strsql = " ALTER TABLE " & PstrTabla
            Strsql = Strsql & " Drop CONSTRAINT [" & PStrObjeto & "]"
            'Strsql = Strsql & " Drop CONSTRAINT " & PIntObjeto
            Call EjecutaInstruccion(Strsql, 1, 1)
        Next J
    End Sub
    Private Sub QuitarAutonum()

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Quitando Autonumericos...."
        MostrarMensaje()
        Dim Strsql As String
        Dim PTabla As String
        Dim PCampo As String
        Strsql = "select Table_name as Tabla ,column_name as Campo" & vbCrLf
        Strsql += "from information_schema.columns" & vbCrLf
        Strsql += "where columnproperty(object_id(table_name), column_name, 'IsIdentity') = 1" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            PTabla = Lector.Rows(J)("Tabla")
            PCampo = Lector.Rows(J)("Campo")
            Cl_Utilidad.QuitarClaves(PTabla)
            EliminaCampo(PTabla, PCampo)




        Next J



    End Sub
    Private Function QuitarDefaultTabla(ByVal PstrTabla As String) As Boolean
        Dim Strsql As String
        Dim PIntObjeto As Integer
        Dim PStrObjeto As String

        PIntObjeto = CodigoObjeto(PstrTabla)
        Strsql = "select Name as Defecto" & vbCrLf
        Strsql += ",Parent_Obj as Objeto" & vbCrLf
        Strsql += "from sysobjects where xtype = 'd'" & vbCrLf
        Strsql += "And Parent_Obj = " & PIntObjeto & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            PStrObjeto = CStr(Lector.Rows(J)("Defecto"))
            PIntObjeto = CInt(Lector.Rows(J)("Objeto"))
            PstrTabla = NombreObjeto(PIntObjeto, 1)
            Strsql = " ALTER TABLE " & PstrTabla
            Strsql = Strsql & " Drop CONSTRAINT " & PStrObjeto


            If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
                QuitarDefaultTabla = True
            Else
                QuitarDefaultTabla = False
            End If




        Next J

    End Function
    Private Function QuitarDefaultCampo(ByVal PstrTabla As String, ByVal PstrCampo As String) As Boolean
        Dim Strsql As String
        QuitarDefaultCampo = False
        Strsql = " ALTER TABLE " & PstrTabla
        Strsql = Strsql & " Drop CONSTRAINT " & "DF_" & PstrTabla & "_" & PstrCampo
        If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
            QuitarDefaultCampo = True
        Else
            QuitarDefaultCampo = QuitarDefaultTabla(PstrTabla)
        End If
    End Function
    Private Sub PreparaVersion()
        If ChkNoValidar1.Checked Then
            Exit Sub
        End If




        If Version < "20134000" Then

            'Quitarestad()


            If ValidaTabla(1, "TblPlanContablePCGA", "TblPlanContable", True) = False Then
            End If




            If ValidaCampoTabla("TblBancos", "StrCuentaPCGA", "StrCtaContable", True, True) = False Then
            End If
            If ValidaCampoTabla("TblConceptosPago", "StrCuentaPCGA", "StrCtaContable", True, True) = False Then
            End If
            If ValidaCampoTabla("TblConDetalleDocumentos", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
            End If

            If ValidaCampoTabla("TblDetalleDocumentosGastos", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
            End If
            If ValidaCampoTabla("TblDetallePagos", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
            End If

            'If ValidaCampoTabla("TblInterfaz", "StrCuentaPCGA", "StrCuenta", True, True) = False Then
            'End If
            If ValidaCampoTabla("TblParametrosContabilidadAdm", "StrCuentaPCGA", "StrCuenta", True, False) = False Then
            End If
            If ValidaCampoTabla("TblParametrosContabilidadNom", "StrCuentaPCGA", "StrCuenta", True, False) = False Then
            End If
        End If



    End Sub
    Private Sub RevisaVersiones()

        Dim Strsql As String

        If Version < "201125" Then
            Strsql = "Update TblParametrosComisiones "
            Strsql += "Set IntComVenta = IntComVenta / 100"
            Strsql += ",IntComRecaudo1 = IntComRecaudo1 / 100"
            Strsql += ",IntComRecaudo2 = IntComRecaudo2 / 100"
            Strsql += ",IntComRecaudo3 = IntComRecaudo3 / 100"
            Strsql += ",IntComRecaudo4 = IntComRecaudo4 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblLineas Set TblLineas.IntPorcentaje = TblLineas.IntPorcentaje / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblGrupos Set IntPorcentaje = IntPorcentaje / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "Update TblIvas Set TblIvas.IntValor = TblIvas.IntValor / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblRetencionFte Set TblRetencionFte.IntPorcentaje = TblRetencionFte.IntPorcentaje / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblRetencionFte Set TblRetencionFte.IntPorcentajePn = TblRetencionFte.IntPorcentajePn / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblRetencionFte Set TblRetencionFte.IntPorcentajeIca = TblRetencionFte.IntPorcentajeIca / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblAnos Set TblAnos.IntValPensionE = TblAnos.IntValPensionE / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValSaludE = TblAnos.IntValSaludE / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValSalud = TblAnos.IntValSalud / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValPension = TblAnos.IntValPension / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValCC = TblAnos.IntValCC / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValICBF = TblAnos.IntValICBF / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValSena = TblAnos.IntValSena / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValEsap = TblAnos.IntValEsap / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblAnos Set TblAnos.IntValMinE = TblAnos.IntValMinE / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTarifasArp Set TblTarifasArp.IntValor = TblTarifasArp.IntValor / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblRetRegimen Set TblRetRegimen.IntRetIva = TblRetRegimen.IntRetIva / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblRetRegimen Set TblRetRegimen.IntRetIvaSubTotal = TblRetRegimen.IntRetIvaSubTotal / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblRetFuente Set TblRetFuente.IntPorcentaje = TblRetFuente.IntPorcentaje / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro1 = TblTransacciones.IntPorValParametro1 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro2 = TblTransacciones.IntPorValParametro2 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro3 = TblTransacciones.IntPorValParametro3 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTransacciones Set TblTransacciones.IntPorValParametro4 = TblTransacciones.IntPorValParametro4 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblLocales Set TblLocales.IntCoef1 = TblLocales.IntCoef1 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblLocales Set TblLocales.IntCoef2 = TblLocales.IntCoef2 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblLocales Set TblLocales.IntCoef3 = TblLocales.IntCoef3 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblLocales Set TblLocales.IntCoef4 = TblLocales.IntCoef4 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblLocales Set TblLocales.IntCoef5 = TblLocales.IntCoef5 / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTerceros Set TblTerceros.IntDescuento = TblTerceros.IntDescuento / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblDocumentos Set TblDocumentos.IntporDescuentoFin = TblDocumentos.IntporDescuentoFin / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblProductos Set TblProductos.IntPorcentaje = TblProductos.IntPorcentaje / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblPlanContablePCGA Set TblPlanContable.IntPorcentaje = TblPlanContable.IntPorcentaje / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblEmpresas Set TblEmpresas.IntTasaInteres = TblEmpresas.IntTasaInteres / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblCalendarioAdm Set TblCalendarioAdm.IntTasa = TblCalendarioAdm.IntTasa/ 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblDetalleDocumentos Set TblDetalleDocumentos.IntPorDescuento = TblDetalleDocumentos.IntPorDescuento / 100"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)






        End If

        If Version < "201128" Then
            Strsql = "Update TblDetalleDocumentos " & vbCrLf

            Strsql += "Set IntDocRefD = StrSerie" & vbCrLf
            Strsql += "Where Isnumeric(StrSerie) = 1" & vbCrLf
            Strsql += "And StrSerie  not LIKE '%.%'"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            'Strsql += "And IsNumeric(strnit) = 0"
        End If

        If Version < "201129" Then
            Strsql = "Update TblProductosTercero" & vbCrLf
            Strsql += "Set intdescuento = intdescuento / 100" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If
        If Version < "2011315" Then

            Strsql = "Update TblEmpleadosContratos" & vbCrLf
            Strsql += "Set TblEmpleadosContratos.intEstado = 0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblEmpleadosContratos" & vbCrLf
            Strsql += "Set TblEmpleadosContratos.intEstado = TblEmpleados.intEstado" & vbCrLf
            Strsql += "From  TblEmpleadosContratos" & vbCrLf
            Strsql += "Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If
        If Version < "201214" Then

            Strsql = "Update tblempleadoscontratos" & vbCrLf
            Strsql += "Set tblempleadoscontratos.StrTipoCotizante = tblempleados.StrTipoCotizante" & vbCrLf
            Strsql += "From TblEmpleadosContratos" & vbCrLf
            Strsql += "inner join TblEmpleados on TblEmpleadosContratos.StrEmpleado = tblempleados.StrIdEmpleado" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        End If

        If Version < "201217" Then




            Strsql = "Insert into TblVacacionesDet(StrEmpleado,IntContrato,IntPeriodo,IntSecuencia,DatFechaInicialD,DatFechaFinalD,DatFechaRegreso,IntDiasDisfrutados,IntDiasCompensados,IntValorDis,IntValorCom,IntValorP1,IntValorP2,IntValorP3,IntBase)" & vbCrLf
            Strsql += "Select StrEmpleado,IntContrato,IntPeriodo,1,DatFechaInicialD1,DatFechaFinalD1,DatFechaFinald1 + 1,IntDiasDisfrutados1,IntDiasLaborados1,IntValor1,IntValorLab1,IntValorP11,IntValorP21,IntValorP31,IntBase1" & vbCrLf
            Strsql += "From TblVacaciones" & vbCrLf
            Strsql += "Where IntValor1 > 0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 0)
        End If
        If Version <= "201219" Then
            Strsql = "Update TblAsambleas" & vbCrLf
            Strsql += "Set intQuorum = intQuorum / 100" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Update TblTerceros" & vbCrLf

            Strsql += "Set StrNombreComercial = StrDato1" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If

        If Version <= "2012305" Then
            Strsql = "update TblTerceros" & vbCrLf
            Strsql += "Set StrTipoid = 'CC'" & vbCrLf
            Strsql += "Where StrTipoid = 'C'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "update TblTerceros" & vbCrLf
            Strsql += "Set StrTipoid = 'CE'" & vbCrLf
            Strsql += "Where StrTipoid = 'E'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "update TblTerceros" & vbCrLf
            Strsql += "Set StrTipoid = 'DI'" & vbCrLf
            Strsql += "Where StrTipoid = 'M'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "update TblTerceros" & vbCrLf
            Strsql += "Set StrTipoid = 'NI'" & vbCrLf
            Strsql += "Where StrTipoid = 'N'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "update TblTerceros" & vbCrLf
            Strsql += "Set StrTipoid = 'NI'" & vbCrLf
            Strsql += "Where len(StrTipoid) = 1" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        End If

        If Version <= "20124101" Then

            Strsql = "update TblEmpleados" & vbCrLf
            Strsql += "Set StrCiudadLab = StrCiudadNac" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        End If

        If Version <= "20132203" Then

            Strsql = "update TblRetRegimen" & vbCrLf
            Strsql += "Set IntTerceroResp07 = 1" & vbCrLf
            Strsql += "Where IntPersonaReg = 2" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "update TblTerceros" & vbCrLf
            Strsql += "Set IntResp07 = 1" & vbCrLf
            Strsql += "Where IntTipoPersona = 2" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        End If

        If Version <= "20134100" Then

            Strsql = "update TblPlanContablePCGA" & vbCrLf
            Strsql += "Set StrCuentaEQ = StrIdCuenta" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



            Strsql = "update TblBancos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblConceptosPago" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblConDetalleDocumentos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblDetalleDocumentosGastos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblDetallePagos" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblInterfaz" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblParametrosContabilidadAdm" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            Strsql = "update TblParametrosContabilidadNom" & vbCrLf
            Strsql += "Set StrCuentaNIIF = StrCuentaPCGA" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)


        End If



    End Sub

    Private Sub xQuitarClaves(ByVal PTabla As String)
        If PTabla = "" Then
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Claves...."
        End If
        MostrarMensaje()
        Dim Tabla As String
        Dim Clave As String
        Try





            Strsql = "select " & vbCrLf
            Strsql += "Table_NAME as Tabla " & vbCrLf
            Strsql += ",CONSTRAINT_NAME as relacion " & vbCrLf
            Strsql += "From INFORMATION_SCHEMA.Table_CONSTRAINTS" & vbCrLf
            Strsql += "Where CONSTRAINT_Type = 'Primary KEY'" & vbCrLf
            If PTabla <> "" Then
                Strsql += "And Table_NAME = '" & PTabla & "'" & vbCrLf
            End If

            Strsql += "Order by CONSTRAINT_NAME" & vbCrLf


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim Procesa As Boolean = True
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                Procesa = True
                Tabla = Lector.Rows(J)("Tabla")
                Clave = Lector.Rows(J)("Relacion")
                If UCase(VB.Left(Tabla, 4)) = "MSYS" And UCase(VB.Left(Tabla, 12)) = "DTPROPERTIES" Then
                    Procesa = False
                End If
                'If Clave <> "PK_" & Tabla Then
                'Procesa = False
                'End If
                If Procesa Then
                    Strsql = "ALTER TABLE " & Tabla
                    Strsql = Strsql & " DROP CONSTRAINT " & Clave
                    Call EjecutaInstruccion(Strsql, 1, 1)

                End If



            Next J

        Catch ex As Exception

        End Try

    End Sub






    Private Sub QuitarVistas()
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Vistas ......"
        MostrarMensaje()
        Dim Vista As String
        Dim j As Integer




        Try
            Strsql = " select "
            Strsql += "Table_schema as Propietario " & vbCrLf
            Strsql += ",Table_NAME as Vista " & vbCrLf
            Strsql += " From INFORMATION_SCHEMA.VIEWS"




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            j = 0

            For j = 0 To Lector.Rows.Count - 1
                Vista = "[" & Lector.Rows(j)("Propietario") & "].[" & Lector.Rows(j)("Vista") & "]"
                'Vista = Lector.Rows(j)("Vista")

                Strsql = " Drop View " & Vista
                Call EjecutaInstruccion(Strsql, 1, 1)


            Next j

        Catch ex As Exception

        End Try

    End Sub



    Private Function ValidaTabla(ByVal bd As Byte, ByVal PTabla As String, ByVal PTablaAnterior As String, ByVal PCambiar As Boolean) As Boolean


        Strsql = "Select *"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_Type= 'BASE TABLE'"
        Strsql = Strsql & " And table_name='" & PTabla & "'"

        Dim Cmd As New Cl_EjecutarSQL(bd)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            ValidaTabla = True
        Next J

        If ValidaTabla = False Then
            Lista.Tabla = PTabla
            Lista.Campo = ""
            Lista.Accion = "Valida"
            Lista.Tipo = PTablaAnterior
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"
            Muestralista()

            If PCambiar Then
                'Strsql = "EXECUTE sp_rename N'dbo."
                'Strsql += PTablaAnterior & "'"
                'Strsql += ", N'" & PTabla & "'"
                Strsql = "Select * into " & PTabla & vbCrLf
                Strsql += "From " & PTablaAnterior & vbCrLf
                If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
                    MuestraResultadoLista(True)
                Else

                    MuestraResultadoLista(False)

                End If
            Else
                MuestraResultadoLista(True)

            End If
            'ValidaCampoTabla = True

        End If

    End Function
    Private Function XValidaTablaM(ByVal PstrTabla As String) As Boolean
        Strsql = "Select *"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_Type= 'BASE TABLE'"
        Strsql = Strsql & " And table_name='" & PstrTabla & "'"

        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            XValidaTablaM = True

        Next J
    End Function
    Private Function XValidaCampoM(ByVal Bd As Byte, ByVal PTabla As String, ByVal PCampo As String) As Boolean
        Strsql = " select *"
        Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
        Strsql = Strsql & " where table_name='" & PTabla & "'"
        Strsql = Strsql & " And column_name='" & PCampo & "'"

        Dim Cmd As New Cl_EjecutarSQL(Bd)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            XValidaCampoM = True
            'Vvalor = Lector.Rows(J)("Valor")

        Next J
    End Function

    Private Function ValidaCampo(ByVal Bd As Byte, ByVal PTabla As String, ByVal PCampo As String) As Boolean
        Strsql = " select *"
        Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
        Strsql = Strsql & " where table_name='" & PTabla & "'"
        Strsql = Strsql & " And column_name='" & PCampo & "'"

        Dim Cmd As New Cl_EjecutarSQL(Bd)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            ValidaCampo = True
            'Vvalor = Lector.Rows(J)("Valor")

        Next J
    End Function


    Private Function RecorrerCamposTabla(ByVal PTabla As String, ByVal PCreaDefault As Boolean) As Boolean
        Dim Campo As String
        Dim MStrTipo As String
        Dim MstrTamano As String
        Dim MStrdefault As String
        Dim Nulo As Boolean
        Dim MintPosicion As Short
        Dim MintPrecicion1 As Short
        Dim MintEscala As Short
        Dim MBolAutoNum As Boolean

        RecorrerCamposTabla = True

        Strsql = " select Column_Name as Campo" & vbCrLf
        Strsql += ", Data_Type as Tipo" & vbCrLf
        Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
        Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
        Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
        Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
        Strsql += ",IS_NULLABLE as nulo" & vbCrLf
        Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
        Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
        Strsql += "where table_name='" & PTabla & "'" & vbCrLf
        'Strsql = Strsql & " ORDER BY ORDINAL_POSITION"


        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Campo = Lector.Rows(J)("Campo")


            MBolAutoNum = EsCampoAutoNumericoUt(0, PTabla, Campo)


            If PTabla = "SysDiagrams" Then

            End If
            MStrTipo = Lector.Rows(J)("Tipo")
            Try
                MintPrecicion1 = CInt(Lector.Rows(J)("Precicion"))
            Catch ex As Exception
                MintPrecicion1 = 0
            End Try
            Try
                MintEscala = CInt(Lector.Rows(J)("Escala"))
            Catch ex As Exception
                MintEscala = 0
            End Try
            Try
                MstrTamano = Lector.Rows(J)("Tamano")
            Catch ex As Exception
                MstrTamano = ""
            End Try
            If MstrTamano = "-1" Then
                MstrTamano = "Max"
            End If
            Try
                MStrdefault = Lector.Rows(J)("Defecto")
            Catch ex As Exception
                MStrdefault = ""
            End Try

            Nulo = True
            Try
                If Lector.Rows(J)("Nulo") = "NO" Then
                    Nulo = False
                End If
            Catch ex As Exception

            End Try
            MintPosicion = Lector.Rows(J)("Posicion")
            If ComparaCampo(PTabla, Campo, MStrTipo, MstrTamano, MStrdefault, Nulo, MintPosicion, MBolAutoNum, MintPrecicion1, MintEscala, PCreaDefault) = False Then
                RecorrerCamposTabla = False

            End If

        Next J








    End Function
    Private Function RecorrerTablas() As Boolean
        Dim Tabla As String
        Dim Campo As String
        Dim MStrTipo As String
        Dim MstrTamano As String
        Dim MStrdefault As String
        Dim Nulo As Boolean
        Dim MintPosicion As Short
        Dim MintPrecicion1 As Short
        Dim MintEscala As Short
        Dim MBolAutoNum As Boolean

        RecorrerTablas = True

        Strsql = " select Table_Name as Tabla" & vbCrLf
        Strsql += ",Column_Name as Campo" & vbCrLf
        Strsql += ", Data_Type as Tipo" & vbCrLf
        Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
        Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
        Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
        Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
        Strsql += ",IS_NULLABLE as nulo" & vbCrLf
        Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
        Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
        'Strsql += "where table_name='" & PTabla & "'" & vbCrLf
        'Strsql = Strsql & " ORDER BY ORDINAL_POSITION"
        Strsql += "Order by Table_Name,Column_Name" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Campo = Lector.Rows(J)("Campo")


            MBolAutoNum = EsCampoAutoNumericoUt(0, Tabla, Campo)



            MStrTipo = Lector.Rows(J)("Tipo")
            Select Case MStrTipo
                Case "nvarchar", "real", "float", "char"
                    Lista.Tabla = Tabla
                    Lista.Campo = Campo
                    Lista.Accion = "Tipo"
                    Lista.Tipo = MStrTipo
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"
                    Muestralista()
                    'Case "real"
                    'Case "float"

                Case "bit", "tinyint", "smallint", "datetime", "varchar", "int", "char", "varbinary", "numeric", "smalldatetime", "nchar", "tinyint"
                Case Else


            End Select


            Try
                MintPrecicion1 = CInt(Lector.Rows(J)("Precicion"))
            Catch ex As Exception
                MintPrecicion1 = 0
            End Try
            Try
                MintEscala = CInt(Lector.Rows(J)("Escala"))
            Catch ex As Exception
                MintEscala = 0
            End Try
            Try
                MstrTamano = Lector.Rows(J)("Tamano")
            Catch ex As Exception
                MstrTamano = ""
            End Try
            If MstrTamano = "-1" Then
                MstrTamano = "Max"
            End If
            Try
                MStrdefault = Lector.Rows(J)("Defecto")
            Catch ex As Exception
                MStrdefault = ""
            End Try

            Nulo = True
            Try
                If Lector.Rows(J)("Nulo") = "NO" Then
                    Nulo = False
                End If
            Catch ex As Exception

            End Try


            MintPosicion = Lector.Rows(J)("Posicion")

        Next J








    End Function
    Private Function BuscarCambios(ByVal PTipo As Byte) As Boolean
        Dim Tabla As String
        Dim Campo As String
        Dim MStrTipo As String
        Dim MstrTamano As String
        Dim MStrdefault As String
        Dim Nulo As Boolean
        Dim MintPosicion As Short
        Dim MintPrecicion1 As Short
        Dim MintEscala As Short
        Dim MBolAutoNum As Boolean

        BuscarCambios = True
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Buscando Cambios "
        MostrarMensaje()
        Select Case PTipo
            Case 1
                Strsql = SqlBuscarCambios()
            Case 2
                Strsql = SqlBuscarCambiosAutonum()
        End Select










        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        Dim Procesa As Boolean
        J = 0

        Try



            For J = 0 To Lector.Rows.Count - 1
                Procesa = True
                Tabla = Lector.Rows(J)("Tabla")
                Campo = Lector.Rows(J)("Campo")
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Buscando Cambios ..." & Tabla
                MostrarMensaje()
                Select Case UCase(VB.Left(Tabla, 3))
                    Case "DUP", "QPA", "QRY", "QTR", "DTP"
                        Procesa = False
                    Case "TBL", "DBL", "TMP"
                    Case "SYS"
                        Select Case UCase(Tabla)
                            Case "SYSAUDIT"
                            Case Else
                                Procesa = False

                        End Select

                    Case Else

                End Select

                If Procesa Then


                    MBolAutoNum = EsCampoAutoNumericoUt(0, Tabla, Campo)


                    If Tabla = "SysDiagrams" Then
                        If Campo = "Foto" Then

                        End If
                    End If
                    MStrTipo = Lector.Rows(J)("Tipo")
                    If MStrTipo = "0" Then
                        MStrTipo = MStrTipo

                    End If
                    Try
                        MintPrecicion1 = Lector.Rows(J)("Precicion")
                    Catch ex As Exception
                        MintPrecicion1 = 0
                    End Try
                    Try
                        MintEscala = Lector.Rows(J)("Escala")
                    Catch ex As Exception
                        MintEscala = 0
                    End Try
                    Try
                        MstrTamano = Lector.Rows(J)("Tamano")
                    Catch ex As Exception
                        MstrTamano = ""
                    End Try
                    If MstrTamano = "-1" Then
                        MstrTamano = "Max"
                    End If
                    Try
                        MStrdefault = Lector.Rows(J)("Defecto")
                    Catch ex As Exception
                        MStrdefault = ""
                    End Try

                    Nulo = True
                    Try
                        If Lector.Rows(J)("Nulo") = "NO" Then
                            Nulo = False
                        End If
                    Catch ex As Exception

                    End Try
                    MintPosicion = Lector.Rows(J)("Posicion")
                    If ComparaCampo(Tabla, Campo, MStrTipo, MstrTamano, MStrdefault, Nulo, MintPosicion, MBolAutoNum, MintPrecicion1, MintEscala, True) = False Then
                        BuscarCambios = False
                    End If
                End If
            Next J
        Catch ex As Exception

        End Try
    End Function

    Private Function BuscarCambiosPosicion() As Boolean
        Dim Tabla As String

        BuscarCambiosPosicion = True


        Strsql = "select modelo.TABLE_NAME  as Tabla" & vbCrLf
        Strsql += "From " & vbCrLf
        Strsql += Datos & ".INFORMATION_SCHEMA.COLUMNS as Base" & vbCrLf
        Strsql += "inner Join" & vbCrLf
        Strsql += Modelo & ".INFORMATION_SCHEMA.COLUMNS as Modelo" & vbCrLf
        Strsql += "on base.TABLE_NAME = modelo.TABLE_NAME" & vbCrLf
        Strsql += "And base.COLUMN_NAME = modelo.COLUMN_NAME" & vbCrLf
        Strsql += "WHERE Base.ORDINAL_POSITION <> Modelo.ORDINAL_POSITION" & vbCrLf
        Strsql += "Group by Modelo.TABLE_NAME" & vbCrLf
        Strsql += "Order by Modelo.TABLE_NAME" & vbCrLf



        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        Dim Procesa As Boolean
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Procesa = True
            Tabla = Lector.Rows(J)("Tabla")
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cambiando posiciones ..." & Tabla
            MostrarMensaje()
            Select Case UCase(VB.Left(Tabla, 3))
                Case "DUP", "QPA", "QRY", "QTR", "DTP"
                    Procesa = False
                Case "TBL", "DBL", "SYS", "TMP"
                Case Else

            End Select

            If Procesa Then
                ReordenarColumnas(Tabla)
            End If


        Next J



        BorraTabla("TblTempo")




    End Function


    Private Sub Muestraitem()
        LblItems.Text = VB.Format(IntItem, "#,###")
        IntItem = IntItem + 1
        LblItems.Refresh()
    End Sub


    Private Function ModificaDatosCamposTabla(ByVal PstrTabla As String) As Boolean
        Dim MstrCampo As String
        Dim MStrdefault As String
        'Dim MStrDescripcion As String



        Strsql = " select Column_Name as Campo" & vbCrLf
        Strsql += " , Column_Default as Defecto" & vbCrLf
        Strsql += " From INFORMATION_SCHEMA.Columns" & vbCrLf
        Strsql += " where table_name='" & PstrTabla & "'"
        'Strsql = Strsql & " And column_name='" & PstrCampo & "'"
        ModificaDatosCamposTabla = True

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            'Vvalor = Lector.Rows(J)("Valor")
            MstrCampo = Lector.Rows(J)("Campo")
            Try
                MStrdefault = Lector.Rows(J)("Defecto")
            Catch ex As Exception
                MStrdefault = ""
            End Try
            If Len(MStrdefault) > 0 Then
                If ActualizaCampoDefault(PstrTabla, MstrCampo, MStrdefault) = False Then
                    ModificaDatosCamposTabla = False
                End If
            End If


        Next J


    End Function
    Private Function ActualizaCampoDefault(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PstrDefault As String) As Boolean
        Dim Strsql As String
        Dim Registros As Double
        ActualizaCampoDefault = True
        If Len(PstrDefault) = 0 Then
            Return False
        End If

        Strsql = "Select Count(*) From " & PstrTabla
        Strsql = Strsql & " where " & PstrCampo & " is null"
        Strsql = Strsql & " or  len(" & PstrCampo & ") = 0"
        Registros = EjecutaInstruccionRetorna(Strsql, 1, True)
        If Registros > 0 Then
            Lista.Tabla = PstrTabla
            Lista.Campo = PstrCampo
            Lista.Accion = "Dato"
            Lista.Tipo = PstrDefault
            Lista.Tamano1 = Registros
            Lista.Resultado = "Procesando"
            Muestralista()


            Strsql = "UPDATE " & PstrTabla & " SET " & PstrCampo & " = " & PstrDefault
            Strsql = Strsql & " where " & PstrCampo & " is null"
            Strsql = Strsql & " or  len(" & PstrCampo & ") = 0"
            If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
                MuestraResultadoLista(True)
                ActualizaCampoDefault = True
            Else
                MuestraResultadoLista(False)
                ActualizaCampoDefault = False
            End If


        End If



    End Function


    Private Sub EliminarCampos()
        Dim Tabla As String
        Dim Campo As String




        Strsql = " select Column_Name as Campo"
        Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"

        Strsql = "select TABLE_NAME  as Tabla,COLUMN_NAME  as Campo" & vbCrLf
        Strsql += "From " & Datos & ".INFORMATION_SCHEMA.COLUMNS" & vbCrLf
        Strsql += "Where TABLE_NAME + COLUMN_NAME not in(" & vbCrLf

        Strsql += "Select TABLE_NAME + COLUMN_NAME" & vbCrLf
        Strsql += "From " & Modelo & ".INFORMATION_SCHEMA.COLUMNS" & vbCrLf
        Strsql += ")" & vbCrLf

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Campos Sobrantes ..."
        MostrarMensaje()

        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Dim Proceso As Boolean
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Campo = Lector.Rows(J)("Campo")
            Proceso = True
            If UCase(VB.Left(Tabla, 11)) = "SWITCHBOARD" Then
                Proceso = False
            End If
            If UCase(Tabla) = "DTPROPERTIES" Then
                Proceso = False
            End If
            If Proceso Then




                Lista.Tabla = Tabla
                Lista.Campo = Campo
                Lista.Accion = "Eliminar"
                Muestralista()
                If EliminaCampo(Tabla, Campo) = True Then
                    MuestraResultadoLista(True)
                Else
                    MuestraResultadoLista(False)
                End If
            End If

        Next J
    End Sub
    Private Function ComparaCampo(ByVal PTabla As String, ByRef PCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PstrDefault As String, ByRef PBolNulo As Boolean, ByRef PintPosicion As Short, ByRef PBolAutoNum As Boolean, ByRef PintPrecicion1 As Short, ByRef PintEscala As Short, ByVal PCreaDefault1 As Boolean) As Boolean
        Dim intCambia As Byte
        ComparaCampo = False
        Dim Campo As String
        Dim MStrTipo As String
        'Dim MintTamano As Long
        Dim MstrTamano As String
        Dim MStrdefault As String
        Dim Nulo As Boolean
        Dim MintPosicion As Short
        Dim MintPrecicion1 As Short
        Dim MintEscala As Short
        Dim MStrTexto As String = ""
        Dim MBoldefault As Boolean
        Dim MBolAutoNum As Boolean
        Dim CamDef1 As Boolean = False



        MBoldefault = True

        Strsql = "select Column_Name as Campo" & vbCrLf
        Strsql += ", Data_Type as Tipo" & vbCrLf
        Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
        Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
        Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf
        Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
        Strsql += ",IS_NULLABLE as nulo" & vbCrLf
        Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
        Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
        Strsql += "where table_name='" & PTabla & "'" & vbCrLf
        Strsql += "And Column_name='" & PCampo & "'" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        If Lector.Rows.Count = 0 Then
            If ValidaTabla(1, PTabla, "", False) = False Then
                Lista.Tabla = PTabla
                Lista.Campo = ""
                Lista.Accion = "Adicionar"
                Lista.Tipo = ""
                Lista.Tamano1 = ""
                Lista.Resultado = "Procesando"
                Muestralista()

                If CrearTabla(PTabla) = True Then
                    MuestraResultadoLista(True)
                Else
                    MuestraResultadoLista(False)
                End If

            End If

            J = 0
            Lista.Tabla = PTabla
            Lista.Campo = PCampo
            Lista.Accion = "Adicionar"
            Lista.Tipo = PStrTipo
            Lista.Tamano1 = PStrTamano
            Lista.Resultado = "Procesando"
            Muestralista()


            If CreaCampo(PTabla, PCampo, PStrTipo, PStrTamano, PstrDefault, PintPosicion, PBolNulo, PBolAutoNum) = True Then
                MuestraResultadoLista(True)
                If PCreaDefault1 Then
                    If Len(PstrDefault) > 0 Then
                        ActualizaCampoDefault(PTabla, PCampo, PstrDefault)
                    End If
                End If
            Else
                MuestraResultadoLista(False)
            End If
        End If

        For J = 0 To Lector.Rows.Count - 1

            Campo = Lector.Rows(J)("Campo")
            If PTabla = "TblDocumentos" Then
                Campo = Campo
            End If

            MBolAutoNum = EsCampoAutoNumericoUt(1, PTabla, Campo)


            MStrTipo = Lector.Rows(J)("Tipo")
            Try
                MintPrecicion1 = Lector.Rows(J)("Precicion")
            Catch ex As Exception
                MintPrecicion1 = 0
            End Try
            Try
                MintEscala = Lector.Rows(J)("Escala")
            Catch ex As Exception
                MintEscala = 0
            End Try
            Try
                MstrTamano = Lector.Rows(J)("Tamano")
            Catch ex As Exception
                MstrTamano = ""
            End Try
            If MstrTamano = "-1" Then
                MstrTamano = "Max"
            End If
            MStrdefault = ""
            Try
                MStrdefault = Lector.Rows(J)("Defecto")
            Catch ex As Exception
            End Try

            Nulo = True
            Try
                If Lector.Rows(J)("Nulo") = "NO" Then
                    Nulo = False
                End If
            Catch ex As Exception

            End Try
            MintPosicion = Lector.Rows(J)("Posicion")
            'If PintPosicion = 0 Then
            '    PstrDefault = MStrdefault
            '    PintPosicion = MintPosicion
            '    PStrTipo = MStrTipo

            '    PStrTamano = MstrTamano
            '    PintPrecicion1 = MintPrecicion1
            '    PintEscala = MintEscala

            '    'PBolAutoNum = MBolAutoNum 
            '    PBolNulo = Nulo



            'End If
            If UCase(PCampo) = UCase(Campo) Then
                intCambia = 0
                CamDef1 = False
                'If QuitaCaracteres(PstrDefault, "(", ")") <> QuitaCaracteres(MStrdefault, "(", ")") And intCambia = 0 Then
                'If PstrDefault <> MStrdefault Then
                '    Lista.Tabla = PTabla
                '    Lista.Campo = PCampo
                '    Lista.Accion = "Default"
                '    Lista.Tipo = PstrDefault
                '    Lista.Tamano1 = ""
                '    Lista.Resultado = "Procesando"
                '    'Muestralista()
                '    intCambia = 3
                '    CamDef1 = False

                'End If

                If PstrDefault <> MStrdefault Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Default"
                    Lista.Tipo = PstrDefault
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"
                    'Muestralista()
                    intCambia = 3
                    CamDef1 = True

                End If

                If PStrTipo <> MStrTipo Then
                    'And intCambia = 0 Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Tipo"
                    Lista.Tipo = PStrTipo
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"
                    'Muestralista()


                    intCambia = 1

                End If

                If PStrTamano <> MstrTamano And intCambia = 0 Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Tamaño"
                    Lista.Tipo = ""
                    Lista.Tamano1 = PStrTamano
                    Lista.Resultado = "Procesando"
                    'Muestralista()


                    intCambia = 1
                End If
                If PintPrecicion1 <> MintPrecicion1 And intCambia = 0 Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Precicion"
                    Lista.Tipo = CStr(PintPrecicion1)
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"
                    'Muestralista()


                    intCambia = 1
                End If
                If PintEscala <> MintEscala And intCambia = 0 Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Escala"
                    Lista.Tipo = CStr(PintEscala)
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"
                    'Muestralista()


                    intCambia = 1
                End If
                If PBolAutoNum <> MBolAutoNum And intCambia = 0 Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Autonumerico"
                    Lista.Tipo = CStr(PBolAutoNum)
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"

                    'Muestralista()
                    intCambia = 0
                End If
                If PBolNulo <> Nulo And intCambia = 0 Then
                    Lista.Tabla = PTabla
                    Lista.Campo = PCampo
                    Lista.Accion = "Nulo"
                    Lista.Tipo = CStr(PBolNulo)
                    Lista.Tamano1 = ""
                    Lista.Resultado = "Procesando"
                    'Muestralista()

                    intCambia = 1
                End If



                'If PintPosicion <> MintPosicion And intCambia = 0 Then
                '    Lista.Tabla = PTabla
                '    Lista.Campo = PCampo
                '    Lista.Accion = "Posición"
                '    Lista.Tipo = CStr(PintPosicion)
                '    Lista.Tamano = ""
                '    Muestralista()

                '    intCambia = 4
                '    Posicion1 = True
                'End If

                If intCambia > 0 Then
                    Muestralista()
                    'If CamDef1 Then
                    'If ActualizaCampoDefault1(PTabla, PCampo, PstrDefault) = False Then
                    'End If
                    'End If
                    If CambiarCampo(PTabla, PCampo, PStrTipo, PStrTamano, PstrDefault, PintPosicion, PBolNulo, intCambia, PBolAutoNum, PintPrecicion1, PintEscala) = True Then
                        MuestraResultadoLista(True)
                    Else
                        MuestraResultadoLista(False)
                    End If



                Else
                    ComparaCampo = True

                End If
                'ComparaCampo = True


            Else
                MsgBox("Campo Invalido")
            End If



        Next J


















    End Function



    Private Function ValidaCampoTabla(ByVal PTabla As String, ByVal PCampo As String, ByVal PCampoAnterior As String, ByVal PCambiar As Boolean, ByVal Pmensaje As Boolean) As Boolean

        Strsql = "Select *" & vbCrLf
        Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
        Strsql += "where table_name='" & PTabla & "'" & vbCrLf
        Strsql += "And column_name='" & PCampo & "'" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            ValidaCampoTabla = True

        Next J







        If ValidaCampoTabla = False Then
            Lista.Tabla = PTabla
            Lista.Campo = PCampo
            Lista.Accion = "Valida"
            Lista.Tipo = PCampoAnterior
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"
            If Pmensaje Then
                Muestralista()
            End If

            If PCambiar Then
                'Strsql = "EXECUTE sp_rename N'dbo.TblFacturaSerie.IntLocal', N'StrLocal', 'COLUMN'"
                Strsql = "EXECUTE sp_rename N'dbo."
                Strsql += PTabla & "." & PCampoAnterior & "'"
                Strsql += ", N'" & PCampo & "'"
                Strsql += ", 'COLUMN'"
                If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
                    If Pmensaje Then
                        MuestraResultadoLista(True)
                    End If

                Else
                    If Pmensaje Then
                        MuestraResultadoLista(CreaCampo(PTabla, PCampo, "VarChar", "1", "", 0, False, False))
                    End If


                End If
            Else
                If Pmensaje Then
                    MuestraResultadoLista(True)
                End If


            End If
            'ValidaCampoTabla = True

        End If

    End Function
    '    Private Function ValidaCampoTablaAnt(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PstrTablaCampoAnterior As String) As Boolean
    '        ValidaCampoTablaAnt = False

    '        RsArchivo = New ADODB.Recordset
    '        RsArchivo = ConArchivo.OpenSchema(ADODB.SchemaEnum.adSchemaColumns, New Object() {Nothing, Nothing, PstrTabla, PstrCampo})
    '        Do Until RsArchivo.EOF
    '            ValidaCampoTablaAnt = True
    '            RsArchivo.MoveNext()

    '        Loop
    '        RsArchivo.Close()
    '        RsArchivo = Nothing
    '        If ValidaCampoTablaAnt = False Then
    '            Itemx = LstTablas.Items.Add(PstrTabla)
    '            Muestraitem()
    '            If Itemx.SubItems.Count > 1 Then
    '                Itemx.SubItems(1).Text = PstrCampo
    '            Else
    '                Itemx.SubItems.Insert(1, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, PstrCampo))
    '            End If
    '            If Itemx.SubItems.Count > 2 Then
    '                Itemx.SubItems(2).Text = "Valida"
    '            Else
    '                Itemx.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, "Valida"))
    '            End If
    '            If Itemx.SubItems.Count > 3 Then
    '                Itemx.SubItems(3).Text = PstrTablaCampoAnterior
    '            Else
    '                Itemx.SubItems.Insert(3, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, PstrTablaCampoAnterior))
    '            End If

    '        End If
    '        Exit Function
    'MENSAJE:
    '        If Err.Number = 3251 Then
    '            a = CStr(MsgBox("No se puede Realizar la Operacion Es necesario instalar Jet 4.0 Sp 8", MsgBoxStyle.OkCancel))
    '        Else
    '            a = CStr(MsgBox(Err.Description, MsgBoxStyle.OkCancel))
    '        End If
    '        If a = CStr(MsgBoxResult.Cancel) Then
    '            End
    '        End If

    '    End Function
    Private Function xValidaTabla(ByVal PTabla As String, ByRef PTablaAnterior As String) As Boolean

        Strsql = " select *"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_name='" & PTabla & "'"

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            xValidaTabla = True
            'Vvalor = Lector.Rows(J)("Valor")

        Next J









        If xValidaTabla = False Then
            Lista.Tabla = PTabla
            Lista.Campo = ""
            Lista.Accion = "Valida"
            Lista.Tipo = PTablaAnterior
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"
            Muestralista()

        End If
        Exit Function
    End Function
    Private Function CamposTablaUt(ByVal PTabla As String, ByRef PId As Boolean, ByRef Campo1 As String) As String
        Dim Campos As String = ""
        Dim Campo As String
        Dim Ingresa As Boolean
        'Dim TblTempo As String = "TblTempo"
        Strsql = " select *"
        Strsql = Strsql & " From " & PTabla

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Columns.Count - 1
            Campo = Lector.Columns(J).ColumnName
            Ingresa = True
            If EsCampoAutoNumericoUt(1, PTabla, Campo) Then
                Ingresa = False
            End If
            If UCase(Campo) = "ID" Then
                Ingresa = False
                PId = True
            End If
            If Ingresa Then
                If Len(Campos) > 0 Then
                    Campos += ","
                Else
                    Campo1 = Campo

                End If
                Campos += Campo

            End If
        Next J
        Return Campos
    End Function
    Private Function CamposTablaTipo(ByVal PTabla As String, ByRef PId As Boolean, ByRef Campo1 As String) As String
        Dim Campos As String = ""
        Dim PCampo As String
        Dim Campo As String
        Dim Ingresa As Boolean
        'Dim TblTempo As String = "TblTempo"
        Strsql = " select *"
        Strsql = Strsql & " From " & PTabla

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Columns.Count - 1
            PCampo = Lector.Columns(J).ColumnName
            Ingresa = True
            If EsCampoAutoNumericoUt(1, PTabla, PCampo) Then
                Ingresa = False
            End If
            If UCase(PCampo) = "ID" Then
                Ingresa = False
                PId = True
            End If




            Strsql = "select Column_Name as Campo" & vbCrLf
            Strsql += ", Data_Type as Tipo" & vbCrLf
            Strsql += ",CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
            Strsql += ",NUMERIC_PRECISION as Precicion" & vbCrLf
            Strsql += ",NUMERIC_SCALE as Escala" & vbCrLf
            Strsql += ",COLUMN_DEFAULT as Defecto" & vbCrLf
            Strsql += ",IS_NULLABLE as nulo" & vbCrLf
            Strsql += ",ORDINAL_POSITION as Posicion" & vbCrLf
            Strsql += "From INFORMATION_SCHEMA.Columns" & vbCrLf
            Strsql += "where table_name='" & PTabla & "'" & vbCrLf
            Strsql += "And Column_name='" & PCampo & "'" & vbCrLf

            Dim Tipo As String
            Dim Cmd1 As New Cl_EjecutarSQL(0)
            Dim Lector1 As New DataTable
            Lector1 = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            Tipo = Lector1.Rows(0)("Tipo")
            If Tipo = "numeric" Then
                Tipo += "(" & Lector1.Rows(0)("precicion") & "," & Lector1.Rows(0)("Escala") & ")"
            End If




            Campo = "Cast(" & PCampo & " As " & Tipo & ")"


            If Ingresa Then
                If Len(Campos) > 0 Then
                    Campos += ","
                Else
                    Campo1 = Campo

                End If
                Campos += Campo

            End If
        Next J
        Return Campos
    End Function
    Private Sub LstTabla_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstProcesos.DoubleClick
        'Cl_FuncionesForms.MensajeInformativo(LstProcesos.SelectedItems.Item(0).SubItems(5).Text)
        Cl_FuncionesForms.MensajeError(LstProcesos.SelectedItems.Item(0).SubItems(5).Text)

    End Sub















    Private Sub LstTablas_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles LstProcesos.KeyDown
        Dim KeyCode As Short = eventArgs.KeyCode
        Dim Shift As Short = eventArgs.KeyData \ &H10000
        Try

            With LstProcesos




                If KeyCode = System.Windows.Forms.Keys.Delete And Shift = 1 Then
                    If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar El campo " & .FocusedItem.Text & "." & .FocusedItem.SubItems.Item(1).Text, False) = System.Windows.Forms.DialogResult.Yes Then
                        If BorraCampo(.FocusedItem.Text, .FocusedItem.SubItems.Item(1).Text) = True Then
                            .Items.RemoveAt((.FocusedItem.Index))
                        End If
                    End If
                End If
                If KeyCode = System.Windows.Forms.Keys.Delete And Shift = 0 Then
                    If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar La tabla " & .FocusedItem.Text, False) = System.Windows.Forms.DialogResult.Yes Then
                        If BorraTabla(.FocusedItem.Text) = True Then
                            .Items.RemoveAt((.FocusedItem.Index))
                        End If
                    End If
                    'KeyCode = Nothing
                End If
                If KeyCode = System.Windows.Forms.Keys.F9 And Shift = 1 Then
                    Call QuitarDefaultTabla(.FocusedItem.Text)
                    MsgBox("Default Eliminados para la tabla " & .FocusedItem.Text)
                End If

                If KeyCode = System.Windows.Forms.Keys.Insert And Shift = 1 Then
                    'Call QuitarDefaultTabla(.FocusedItem.Text, CStr(0), 1)
                    'Call QuitarDefaultTabla(.FocusedItem.Text, CStr(0), 1)
                    ActualizaCampoDefault(.FocusedItem.Text, .FocusedItem.SubItems.Item(1).Text, 0)

                    'MsgBox("Actualizado campo a cero " & .FocusedItem.Text & "." & .FocusedItem.SubItems.Item(1).Text)
                End If

                If KeyCode = System.Windows.Forms.Keys.F10 Then
                    Cl_FuncionesForms.MensajeSatisfactorio(CStr(Cl_FuncionesBD.RegistrosTabla(.FocusedItem.Text)))
                End If
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Function BorraCampo(ByVal PstrTabla As String, ByRef PstrCampo As String) As Boolean
        BorraCampo = False

        'QuitarClavesTabla((PstrTabla))
        QuitarDefaultCampo(PstrTabla, PstrCampo)
        If Origen = 1 Then
            PstrTabla = "[" & PstrTabla & "]"
        End If


        Strsql = "Alter table " & PstrTabla
        Strsql = Strsql & " Drop Column " & PstrCampo
        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            BorraCampo = True
        End If



    End Function

    Private Function BorraTabla(ByVal PstrTabla As String) As Boolean
        BorraTabla = False
        If Origen = 1 Then
            PstrTabla = "[" & PstrTabla & "]"
        End If
        Strsql = "Drop table " & PstrTabla
        If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
            BorraTabla = True
        Else
            BorraTabla = False
        End If




    End Function




    Private Function CreaCampo(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PstrDefault As String, ByRef PintPosicion As Short, ByRef PBolNulo As Boolean, ByRef PbolAutonumerico As Boolean) As Boolean
        Dim PstrTablaW As Object
        PstrTablaW = PstrTabla
        If Origen = 1 Then
            PstrTablaW = "[" & PstrTablaW & "]"
        End If
        'If UCase(PstrCampo) = "ID" Then
        'PbolAutonumerico = True
        'End If
        CreaCampo = False
        Strsql = " ALTER TABLE  " & PstrTablaW
        Strsql = Strsql & " ADD "
        Strsql = Strsql & PstrCampo
        Strsql = Strsql & " " & PStrTipo
        'If PoneTamanoCampo(PStrTipo) = True Then
        If PStrTamano <> "" Then
            Strsql = Strsql & "(" & PStrTamano & ")"

        End If
        If PBolNulo = True Then
            Strsql = Strsql & " Null"
        Else
            Strsql = Strsql & " Not Null"
        End If

        If PbolAutonumerico Then
            Strsql = Strsql & " IDENTITY (1, 1)"
        Else
            If PStrTipo <> "NText" Then
                If Len(PstrDefault) > 0 Then
                    Strsql = Strsql & " CONSTRAINT DF_" & PstrTabla & "_" & PstrCampo
                    Strsql = Strsql & " DEFAULT " & PstrDefault
                End If
            End If
        End If
        If EjecutaInstruccionUt(PstrTabla, Strsql, 1, 0) = "OK" Then
            CreaCampo = True
        Else
            CreaCampo = False
        End If


    End Function

    Private Function EliminarTabla(ByVal PstrTabla As Object) As Boolean
        Strsql = " Drop TABLE [" & PstrTabla & "]"

        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            EliminarTabla = True
        End If



    End Function



    Private Function CrearTabla(ByVal PstrTabla As Object) As Boolean
        CrearTabla = False
        If Origen = 1 Then
            PstrTabla = "[" & PstrTabla & "]"
        End If
        'UPGRADE_WARNING: No se puede resolver la propiedad predeterminada del objeto PstrTabla. Haga clic aquí para obtener más información: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
        Strsql = " CREATE TABLE " & PstrTabla
        Strsql = Strsql & " ( A CHAR(10) NULL )"
        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            CrearTabla = True
        End If



    End Function
    Private Function CambiarCampo(ByVal PstrTabla As String, ByRef PstrCampo As String, ByRef PStrTipo As String, ByRef PStrTamano As String, ByRef PstrDefault As String, ByRef PintPosicion As Short, ByRef PBolNulo As Boolean, ByRef PintCambia As Byte, ByRef PBolAutoNum As Boolean, ByRef PintPrecicion1 As Short, ByRef PintEscala As Short) As Boolean
        Dim Strsql As String
        Dim PstrTablaW As String
        PstrTablaW = PstrTabla
        If Origen = 1 Then
            PstrTablaW = "[" & PstrTabla & "]"
        End If
        CambiarCampo = False
        Try


            Strsql = " ALTER TABLE " & PstrTablaW
            Select Case PintCambia
                Case 1
                    Strsql = Strsql & " alter cOLUMN " & PstrCampo
                    Strsql = Strsql & " "
                    Strsql = Strsql & PStrTipo
                    If PStrTamano <> "" Then
                        Strsql = Strsql & "(" & PStrTamano & ")"
                    End If
                    Select Case PStrTipo
                        Case "numeric"
                            If PintPrecicion1 > 0 Then
                                Strsql = Strsql & "(" & PintPrecicion1 & "," & PintEscala & ")"
                            End If

                    End Select

                    If PBolNulo = True Then
                        Strsql = Strsql & " Null"
                    Else
                        Strsql = Strsql & " Not Null"
                    End If
                    If PBolAutoNum Then
                        'Strsql = Strsql & " IDENTITY (1, 1)"
                    End If

                Case 2
                    ' Borra default
                    Strsql = ""
                    'Call QuitarDefaultTabla(PstrTablaW)
                    Call QuitarDefaultCampo(PstrTablaW, PstrCampo)



                Case 3
                    'Crea default

                    If Len(PstrDefault) = 0 Then
                        PstrDefault = "Null"
                    End If

                    Strsql = Strsql & " Add CONSTRAINT DF_" & PstrTabla & "_" & PstrCampo
                    Strsql = Strsql & " DEFAULT " & PstrDefault
                    Strsql = Strsql & " FOR " & PstrCampo

                    'Else
                    'Strsql = ""
                    'End If

                Case 4
                    Strsql = ""

                Case 5
                    Strsql = ""



            End Select
            '
            If Len(Strsql) > 0 Then
                If EjecutaInstruccionUt(PstrTabla, Strsql, 1, 0) = "OK" Then
                    CambiarCampo = True
                Else
                    CambiarCampo = False
                End If
            End If

        Catch ex As Exception

        End Try
    End Function






    Public Function EliminaCampo(ByVal PstrTabla As String, ByVal PstrCampo As String) As Boolean

        Call QuitarDefaultCampo(PstrTabla, PstrCampo)
        'If Origen = 1 Then
        '    PstrTabla = "[" & PstrTabla & "]"
        'End If

        EliminaCampo = False
        Strsql = "ALTER TABLE [" & PstrTabla & "]"
        Strsql = Strsql & " DROP column [" & PstrCampo & "]"
        If EjecutaInstruccion(Strsql, 1, 0) = "OK" Then
            EliminaCampo = True
        End If

    End Function

    Public Function EliminaElIndice(ByVal Pstrrelacion As String, ByRef PstrTabla As String) As Boolean
        On Error Resume Next

        Strsql = " DROP Index " & PstrTabla & "." & Pstrrelacion

        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
        End If


    End Function
    Public Function EliminaLaEstadistica(ByVal Pstrrelacion As String, ByRef PstrTabla As String) As Boolean
        On Error Resume Next


        Strsql = " DROP Statistics " & PstrTabla & "." & Pstrrelacion

        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then

        End If
    End Function



    Public Function CreaClave(ByVal PTabla As String, ByVal Pcampo As String, ByVal PClave As String) As Boolean
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Colocando Claves... " & PTabla
        MostrarMensaje()
        Try



            'If InStr(Pcampo, ",") Then
            '    'Pcampo = CampoClave(PTabla, Pcampo)
            'End If
            Strsql = "ALTER TABLE " & PTabla
            If Origen = 1 Then
                Strsql = "ALTER TABLE [" & PTabla & "]"
            End If
            Strsql = Strsql & " ADD CONSTRAINT PK_" & PTabla
            'Strsql = Strsql & " PRIMARY KEY "
            Strsql = Strsql & " PRIMARY KEY NonCLUSTERED"
            Strsql = Strsql & " ("
            Strsql = Strsql & Pcampo
            Strsql = Strsql & ")"
            Dim PoneClave As String
            PoneClave = EjecutaInstruccion(Strsql, 1, 0)
            If PoneClave = "OK" Then
                CreaClave = True
            Else
                CreaClave = False
                Lista.Tabla = PTabla
                Lista.Campo = Err.Description
                Lista.Accion = "Corregir"
                Lista.Tipo = "Clave"
                Lista.Tamano1 = ""
                Lista.Resultado = PoneClave
                Muestralista()
            End If

        Catch ex As Exception
            CreaClave = False

            Lista.Tabla = PTabla
            Lista.Campo = Err.Description
            Lista.Accion = "Corregir"
            Lista.Tipo = "Clave"
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"
            Muestralista()

        End Try

    End Function


    Private Function ConectarBd(ByVal Bd As Byte, ByRef PBytMaster As Byte, ByVal PMensaje As Boolean) As Boolean

        ConectarBd = False

        Cl_VariablesGlobales.ServidorSQL = TxtServidor1.Text
        If PBytMaster = 1 Then
            Cl_VariablesGlobales.BaseDatosSql = "Master"
        Else
            Cl_VariablesGlobales.BaseDatosSql = TxtDatos.Text
            Cl_VariablesGlobales.BaseDatosAU = Cl_VariablesGlobales.BaseDatosSql & "AU.Dbo.SysAudit"
            'Cl_VariablesGlobales.BaseDatosAU1 = "SysAudit"
        End If

        Dim Cmd As New Cl_EjecutarSQL(Bd)
        Try
            ConectarBd = Cmd.AbrirConexionSQL(PMensaje)

        Catch ex As Exception
            ConectarBd = False

        End Try


    End Function





    Private Function DesConectarBd(ByVal Base As Byte) As Boolean
        Dim Cmd As New Cl_EjecutarSQL(Base)
        Try
            DesConectarBd = Cmd.CerrarConexionSQL

        Catch ex As Exception
            DesConectarBd = False

        End Try



    End Function

    Private Function CampoColumna(ByVal PintCampo As Short) As String
        CampoColumna = "Tamano"
        Select Case PintCampo
            Case 1
                CampoColumna = "Tabla"
            Case 2
                CampoColumna = "Campo"
            Case 3
                CampoColumna = "Accion"
            Case 4
                CampoColumna = "Tipo"
            Case 5
                CampoColumna = "Tamano"
        End Select
    End Function
    Private Function NumeroColumna(ByVal PStrColumna As String) As Short
        Select Case PStrColumna
            Case "Tabla"
                NumeroColumna = 1
            Case "Campo"
                NumeroColumna = 2
            Case "Accion"
                NumeroColumna = 3
            Case "Tipo"
                NumeroColumna = 4
            Case "Tamano"
                NumeroColumna = 5
        End Select
    End Function


    Private Function EjecutaInstruccionRetorna(ByVal PStrsql As String, ByVal Bd As Byte, ByRef PbolMensaje As Boolean) As Double
        Dim Cmd As New Cl_EjecutarSQL(Bd)

        Try
            Return CDbl(Cmd.SelectSqlString(PStrsql, PbolMensaje))

        Catch ex As Exception
            Return 0
        End Try

    End Function




    Public Function QuitaCaracteres(ByVal PstrDato As String, ByRef PstrCaracter1 As String, ByRef PstrCaracter2 As String) As String
        Dim Palabra As String
        Dim Letra As String
        QuitaCaracteres = ""
        Palabra = PstrDato
        Do Until Len(Palabra) = 0
            Letra = VB.Left(Palabra, 1)
            If Letra = PstrCaracter1 Or Letra = PstrCaracter2 Then
            Else
                QuitaCaracteres = QuitaCaracteres & Letra
            End If
            Palabra = VB.Right(Palabra, Len(Palabra) - 1)

        Loop
    End Function





    Private Sub ErrorMessage()
        MsgBox("Error No:   " & Err.Number & vbCrLf & "Message:  " & Err.Description, MsgBoxStyle.Critical)
    End Sub

    Private Sub AgregarDatNuevos()
        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Validando Datos ..."
        MostrarMensaje()
        Cl_Utilidad.AgregarDatos(BytCrearBase1)


    End Sub

    Private Sub ModificarDatDefault()
        Dim Tabla As String
        BolDatos = True
        Strsql = " select Table_Name as Tabla"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_Type= 'BASE TABLE'"
        Strsql = Strsql & " Order by table_Name"

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        Dim Proceso As Boolean

        For J = 0 To Lector.Rows.Count - 1

            Tabla = Lector.Rows(J)("Tabla")
            Proceso = True
            If UCase(VB.Left(Tabla, 4)) = "MSYS" Then
                Proceso = False
            End If

            If UCase(Tabla) = "SWITCHBOARD" Then
                Proceso = False
            End If

            If UCase(VB.Left(Tabla, 4)) = "~TMP" Then
                Proceso = False
            End If
            If UCase(Tabla) = "SYSDIAGRAMS" Then
                Proceso = False
            End If
            If Proceso Then

                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Validando Datos " & Tabla
                MostrarMensaje()
                If ModificaDatosCamposTabla(Tabla) = False Then
                    BolDatos = False
                End If

            End If



        Next J



    End Sub








    Private Sub AgregarDatosAbasto()
        Call CargarTablaNew("TblTiposInterfaz", False)
        If BytCrearBase1 = 1 Then
            Call CargarTablaNew("TblBancos", False)
            Call CargarTablaNew("TblCanales", False)
            Call CargarTablaNew("TblFormaCobros", False)
            Call CargarTablaNew("TblFormaPago", False)
            Call CargarTablaNew("TblInspectores", False)
            Call CargarTablaNew("TblRegion", False)
            Call CargarTablaNew("TblSectores", False)
            Call CargarTablaNew("TblSupervisores", False)
            Call CargarTablaNew("TblTipoConceptos", False)
            'CargarTablaNew ("TblTipoCuentas")
            Call CargarTablaNew("TblTiposTercero", False)
            Call CargarTablaNew("TblGrupoConceptos", False)
        End If

    End Sub











    Private Sub MostrarDatos()
        Try


            CboCompania.Text = Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "StrCompania")
            TxtServidor1.Text = Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "StrServidor")
            'Cl_VariablesGlobales.UsrSql = Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "StrUsr")
            'Cl_VariablesGlobales.PwdSql = Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "StrPwd")
            TxtServidorM.Text = TxtServidor1.Text



            TxtModelo.Text = "ModeloNet"
            TxtDatos.Text = Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "StrBaseDatos")
            Try
                RgAutenticacion.SelectedIndex = CInt(Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "IntAutenticacion"))
            Catch ex As Exception
                RgAutenticacion.SelectedIndex = 0
            End Try
        Catch ex As Exception

        End Try


    End Sub



    Private Sub TxtDatos_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles TxtDatos.KeyPress
        Dim KeyAscii As Short = Asc(eventArgs.KeyChar)
        eventArgs.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            eventArgs.Handled = True
        End If
    End Sub













    Private Function CamposObligatorios(ByVal PintTipoBase As Byte) As Boolean
        CamposObligatorios = True
        '   Exit Function
        If BytCrearBase1 = 1 Then
            Exit Function
        End If
        If Me.ChkNoValidar1.CheckState = 1 Then
            Exit Function
        End If
        If PintTipoBase = 1 Or PintTipoBase = 0 Then
            If ChkNoValidar1.Checked = False Then



                If ValidaCampoTabla("TblTerceros", "StrMail", "StrEMail", True, True) = False Then
                    CamposObligatorios = False
                End If
                If ValidaCampoTabla("TblTerceros", "StrTipoId", "StrTipoIdentificacion", True, True) = False Then
                    CamposObligatorios = False
                End If



                'CamposObligatorios = False
            End If


            'If ValidaTabla("TblParametrosContabilidadAdm", "TblParametrosContabilidad") = False Then
            '   CamposObligatorios = False
            'End If


        End If





    End Function

    Private Function CodigoObjeto(ByVal PStrObjeto As String) As Integer
        Dim Strsql As String
        Strsql = "select id from sysobjects where Name = '" & PStrObjeto & "'"
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            CodigoObjeto = CInt(Lector.Rows(J)("Id"))



        Next J


    End Function
    Private Function NombreObjeto(ByVal PIntObjeto As Integer, ByVal Porigen As Byte) As String
        NombreObjeto = ""
        Dim Strsql As String
        Strsql = "select name from sysobjects where Id = " & PIntObjeto
        Dim Cmd As New Cl_EjecutarSQL(Porigen)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            NombreObjeto = Lector.Rows(J)("Name")
        Next J


    End Function
    Private Function CondicionCheck(ByVal PRestriccion As String, ByVal Porigen As Byte) As String
        CondicionCheck = ""
        Dim Strsql As String
        Strsql = "select Check_clause as Name" & vbCrLf
        Strsql += "from INFORMATION_SCHEMA.CHECK_CONSTRAINTS" & vbCrLf
        Strsql += "Where constraint_Name = '" & PRestriccion & "'" & vbCrLf
        Dim Cmd As New Cl_EjecutarSQL(Porigen)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            CondicionCheck = Lector.Rows(J)("Name")
        Next J


    End Function
    Private Sub XCargarTabla(ByVal PTabla As String, ByRef PbolActualiza As Boolean, ByRef PCampos As Byte, ByRef PintPos1 As Short, Optional ByRef Pintpos2 As Short = 0, Optional ByRef Pintpos3 As Short = 0)
        Dim Strsql As String
        Dim StrCondicion As String = ""
        Dim PbytNuevo As Byte
        Strsql = "select * from " & PTabla

        Dim CmdM As New Cl_EjecutarSQL(0)
        Dim LectorM As New DataTable
        LectorM = CmdM.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        Dim TipoD As String
        For J = 0 To LectorM.Rows.Count - 1
            'Lector.Rows(J)("Valor")
            TipoD = VB.Left(LectorM.Columns(PintPos1).DataType.Name, 3)
            Select Case TipoD
                Case "Str"
                    StrCondicion = " Where " & LectorM.Columns(PintPos1).ColumnName & "  = '" & LectorM.Rows(J)(PintPos1) & "'"
                Case "Int"
                    StrCondicion = " Where " & LectorM.Columns(PintPos1).ColumnName & "  = " & LectorM.Rows(J)(PintPos1)

                Case Else
                    TipoD = TipoD
            End Select
            If PCampos > 1 Then
                TipoD = VB.Left(LectorM.Columns(Pintpos2).DataType.Name, 3)
                Select Case TipoD
                    Case "Str"
                        StrCondicion += " And " & LectorM.Columns(Pintpos2).ColumnName & "  = '" & LectorM.Rows(J)(Pintpos2) & "'"
                    Case "Int"
                        StrCondicion += " And " & LectorM.Columns(Pintpos2).ColumnName & "  = " & LectorM.Rows(J)(Pintpos2)

                    Case Else
                        TipoD = TipoD
                End Select
            End If
            If PCampos > 2 Then
                TipoD = VB.Left(LectorM.Columns(Pintpos3).DataType.Name, 3)
                Select Case TipoD
                    Case "Str"
                        StrCondicion += " And " & LectorM.Columns(Pintpos3).ColumnName & "  = '" & LectorM.Rows(J)(Pintpos3) & "'"
                    Case "Int"
                        StrCondicion += " And " & LectorM.Columns(Pintpos3).ColumnName & "  = " & LectorM.Rows(J)(Pintpos3)

                    Case Else
                        TipoD = TipoD
                End Select
            End If
            If PCampos > 3 Then
                TipoD = TipoD
            End If


            Strsql = "select * from " & PTabla
            Strsql = Strsql & StrCondicion


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            PbytNuevo = 0
            Dim NuevaFila As DataRow = Lector.NewRow
            If Lector.Rows.Count = 0 Then
                'Lector.NewRow()

                PbytNuevo = 1
            End If
            Dim I As Integer
            If PbolActualiza = True Or PbytNuevo = 1 Then
                For I = 0 To LectorM.Columns.Count - 1
                    If PbytNuevo = 1 Then
                        NuevaFila(I) = LectorM.Rows(J)(I)

                    Else
                        Lector.Rows(0)(I) = LectorM.Rows(J)(I)
                    End If


                Next I
                If PbytNuevo = 1 Then
                    Lector.Rows.Add(NuevaFila)
                End If
                Cmd.ActualizarDatosDataSet2("TB1")
            End If



        Next J




    End Sub


    Public Sub BloquearBase2()
        ConectarBd(1, 1, True)

        Strsql = " ALTER database " & TxtDatos.Text
        Strsql = Strsql & " Set SINGLE_USER  "
        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Base de Datos Bloqueada")
        End If
        DesConectarBd(1)



    End Sub
    Public Sub DesBloquearBase2()
        ConectarBd(1, 1, True)
        Strsql = " ALTER database " & TxtDatos.Text
        Strsql = Strsql & " Set MULTI_USER  "
        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Base de Datos DesBloqueada")
        End If
        DesConectarBd(1)


    End Sub
    Public Sub RepararBase2()
        Strsql = " ALTER database " & TxtDatos.Text
        Strsql = " DBCC CHECKDB(" & TxtDatos.Text
        If Cl_FuncionesForms.MensajeInterrogacion("Reparacion Simple?", False) = System.Windows.Forms.DialogResult.Yes Then
            Strsql = Strsql & ",REPAIR_REBUILD)"
        Else
            Strsql = Strsql & ",REPAIR_ALLOW_DATA_LOSS)"
        End If

        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Base de Datos Reparada")
        End If


    End Sub






    Public Function EjecutaInstruccion(ByVal PStrsql As String, ByVal Bd As Byte, ByRef PbytMensaje As Byte) As String
        Dim Cmd As New Cl_EjecutarSQL(Bd)
        Dim Ejecuta As String

        Try
            Ejecuta = Cmd.EjecutarSql(PStrsql)

            If Ejecuta <> "OK" Then
                If PbytMensaje = 1 Then
                    Cl_FuncionesForms.MensajeError(Ejecuta)

                End If


            End If
            Cl_VariablesGlobales.Resultado = Ejecuta
            Return Ejecuta
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Function EjecutaInstruccionUt(ByVal PTabla As String, ByVal PStrsql As String, ByVal Bd As Byte, ByRef PbytMensaje As Byte) As String
        Dim Cmd As New Cl_EjecutarSQL(Bd)
        Dim Ejecuta As String
        Dim SqlI As String
        Dim SqlF As String
        Dim Sql As String
        SqlI = "BEGIN TRANSACTION" & vbCrLf
        SqlI += "SET QUOTED_IDENTIFIER ON" & vbCrLf
        SqlI += "SET ARITHABORT ON" & vbCrLf
        SqlI += "SET NUMERIC_ROUNDABORT OFF" & vbCrLf
        SqlI += "SET CONCAT_NULL_YIELDS_NULL ON" & vbCrLf
        SqlI += "SET ANSI_NULLS ON" & vbCrLf
        SqlI += "SET ANSI_PADDING ON" & vbCrLf
        SqlI += "SET ANSI_WARNINGS ON" & vbCrLf
        SqlI += "COMMIT" & vbCrLf

        SqlF = "BEGIN TRANSACTION" & vbCrLf
        SqlF += "ALTER TABLE " & PTabla & " SET (LOCK_ESCALATION = TABLE)" & vbCrLf
        SqlF += "COMMIT" & vbCrLf


        Try
            Sql = SqlI & vbCrLf
            Sql += "BEGIN TRANSACTION" & vbCrLf
            Sql += PStrsql & vbCrLf
            Sql += "COMMIT" & vbCrLf
            Sql += SqlF & vbCrLf


            Ejecuta = Cmd.EjecutarSql(Sql)

            If Ejecuta <> "OK" Then
                If PbytMensaje = 1 Then
                    Cl_FuncionesForms.MensajeError(Ejecuta)

                End If


            End If
            Cl_VariablesGlobales.Resultado = Ejecuta
            Return Ejecuta
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Function CrearVista(ByVal PstrTabla As Object, ByRef pstrSQL As Object) As Boolean
        CrearVista = CrearVistaSql(PstrTabla, pstrSQL)


    End Function
    Public Function CrearVistaSql(ByVal PstrTabla As Object, ByRef pstrSQL As Object) As Boolean
        Dim Strsql As String
        CrearVistaSql = False
        If VB.Left(PstrTabla, 1) = "~" Then
            Exit Function
        End If
        If CBool(UCase(CStr(VB.Left(pstrSQL, 6) <> "SELECT"))) Then
            Exit Function
        End If
        Strsql = "Create View " & PstrTabla & vbCrLf
        Strsql += "As" & vbCrLf
        Strsql += pstrSQL & vbCrLf
        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            CrearVistaSql = True
        End If



    End Function
    Public Function xCrearVistaSql(ByVal PstrTabla As Object, ByRef pstrSQL As Object) As Boolean
        Dim Strsql As String
        xCrearVistaSql = False
        If VB.Left(PstrTabla, 1) = "~" Then
            Exit Function
        End If
        If CBool(UCase(CStr(VB.Left(pstrSQL, 6) <> "SELECT"))) Then
            Exit Function
        End If
        Strsql = " Create View " & PstrTabla
        Strsql = Strsql & " As "
        Strsql = Strsql & pstrSQL
        If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
            xCrearVistaSql = True
        End If



    End Function

    Private Sub CompactarDatosSql(ByVal PstrBase As String)
        Dim Strsql As String
        'Strsql = "BACKUP LOG " & PstrBase & " WITH TRUNCATE_ONLY"
        'EjecutaInstruccion(StrSql, 1, 1)
        'Strsql = "DBCC SHRINKDATABASE(" & PstrBase & ", 10)"
        Strsql = "DBCC SHRINKDATABASE(" & PstrBase & ")"
        EjecutaInstruccion(Strsql, 1, 1)
    End Sub

    Public Sub xQuitarTriggers()
        Dim Strsql As String
        Dim PStrTriger As String
        Strsql = "SELECT name FROM sysobjects" & vbCrLf
        Strsql += "WHERE type = 'TR'" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            PStrTriger = Lector.Rows(J)("Name")
            'If Left(PStrTriger, 10) <> "TgAuditHgi" Then
            Strsql = "Drop trigger " & PStrTriger
            EjecutaInstruccion(Strsql, 1, 1)
            'End If

        Next J


    End Sub
    Private Sub xQuitarIndices()

        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Eliminando Indices...."
        MostrarMensaje()
        Dim Tabla As String
        Dim Indice As String

        Strsql = "SELECT t.name AS Tabla, i.name AS Indice, i.type_desc" & vbCrLf
        Strsql = Strsql & ",i.data_space_id, f.name AS [Filegroup Name]" & vbCrLf
        Strsql = Strsql & "FROM sys.indexes AS i" & vbCrLf
        Strsql = Strsql & "JOIN sys.filegroups AS f ON i.data_space_id = f.data_space_id" & vbCrLf
        Strsql = Strsql & "JOIN sys.tables as t ON i.object_id = t.object_id" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            Indice = ""
            Try
                Indice = Lector.Rows(J)("Indice")
            Catch ex As Exception
            End Try
            If Len(Indice) > 0 Then

                Strsql = " DROP Index " & Tabla & "." & Indice
                EjecutaInstruccion(Strsql, 1, 1)
            End If




        Next J




    End Sub


    Private Sub TxtCompania_TeclaEnter(ByVal Sender As Object) Handles TxtCompania.TeclaEnter
        MostrarDatos()
    End Sub
    Private Function x1ReordenarColumnas(ByVal PTabla As String) As Boolean
        Dim Strsql As String


        Dim Campos As String
        Dim Campo2 As String = ""
        Dim Pid1 As Boolean = False
        Select Case PTabla
            Case "TblCitas", "TblLocales"
                PTabla = PTabla
        End Select
        BorraTabla("TblTempo")
        'Strsql = "EXEC sp_rename '" & PTabla & "', 'TblTempo'"

        Strsql = " select  * into TblTempo from " & PTabla
        EjecutaInstruccion(Strsql, 1, 1)
        BorraTabla(PTabla)
        If CrearTabla(PTabla) = True Then
            Lista.Tabla = PTabla
            Lista.Campo = ""
            Lista.Accion = "Reordenar"
            Lista.Tipo = ""
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"

            Muestralista()
            BolLista = False
            RecorrerCamposTabla(PTabla, False)
            BolLista = True


            Strsql = "ALTER TABLE " & PTabla
            Strsql = Strsql & " DROP COLUMN A"
            EjecutaInstruccion(Strsql, 1, 1)
            Campos = CamposTablaUt(PTabla, Pid1, Campo2)
            Strsql = "insert into " & PTabla & "(" & Campos & vbCrLf

            'Strsql = " CREATE TABLE " & PTabla & " AS "
            If Pid1 Then
                'Strsql += ",Id" & vbCrLf
            End If
            Strsql += ")" & vbCrLf
            'Strsql += " Select " & Campos
            Strsql += " Select " & CamposTablaTipo(PTabla, Pid1, Campo2)
            If Pid1 Then
                'Strsql += ", Row_number() Over (ORDER BY " & Campo1 & ") as Id"
            End If


            Strsql += " from TblTempo" & vbCrLf
            If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
                'BorraTabla("TblTempo")
                MuestraResultadoLista(True)
            Else
                BorraTabla(PTabla)
                Strsql = "EXEC sp_rename TblTempo,'" & PTabla & "'"
                EjecutaInstruccion(Strsql, 1, 1)
                MuestraResultadoLista(False)

            End If

            'RecorrerCamposTabla((PTabla))

        End If

    End Function
    Private Function ReordenarColumnas(ByVal PTabla As String) As Boolean
        Dim Strsql As String


        Dim Campos As String
        Dim Campo2 As String = ""
        Dim Pid1 As Boolean = False
        Select Case PTabla
            Case "TblCitas", "TblLocales"
                PTabla = PTabla
        End Select
        QuitarDefaultTabla(PTabla)
        BorraTabla("TblTempo")
        Strsql = "EXEC sp_rename '" & PTabla & "', 'TblTempo'"

        'Strsql = " select  * into TblTempo from " & PTabla
        EjecutaInstruccion(Strsql, 1, 1)
        BorraTabla(PTabla)
        If CrearTabla(PTabla) = True Then
            Lista.Tabla = PTabla
            Lista.Campo = ""
            Lista.Accion = "Reordenar"
            Lista.Tipo = ""
            Lista.Tamano1 = ""
            Lista.Resultado = "Procesando"

            Muestralista()
            BolLista = False

            Dim Prec As Boolean
            Veces = 0
            Prec = False
            Do Until Prec = True
                Veces += 1
                Prec = RecorrerCamposTabla(PTabla, False)
            Loop


            BolLista = True


            Strsql = "ALTER TABLE " & PTabla
            Strsql = Strsql & " DROP COLUMN A"
            EjecutaInstruccion(Strsql, 1, 1)
            Campos = CamposTablaUt(PTabla, Pid1, Campo2)
            Strsql = "insert into " & PTabla & "(" & Campos & vbCrLf

            'Strsql = " CREATE TABLE " & PTabla & " AS "
            If Pid1 Then
                'Strsql += ",Id" & vbCrLf
            End If
            Strsql += ")" & vbCrLf
            Strsql += " Select " & Campos
            'Strsql += " Select " & CamposTablaTipo(PTabla, Pid1, Campo2)
            If Pid1 Then
                'Strsql += ", Row_number() Over (ORDER BY " & Campo1 & ") as Id"
            End If


            Strsql += " from TblTempo" & vbCrLf
            If EjecutaInstruccion(Strsql, 1, 1) = "OK" Then
                'BorraTabla("TblTempo")
                MuestraResultadoLista(True)
            Else
                BorraTabla(PTabla)
                Strsql = "EXEC sp_rename TblTempo,'" & PTabla & "'"
                EjecutaInstruccion(Strsql, 1, 1)
                MuestraResultadoLista(False)

            End If

            'RecorrerCamposTabla((PTabla))

        End If

    End Function
    Public Function EsCampoAutoNumericoUt(ByVal bd As Byte, ByVal Ptabla As String, ByVal PCampo As String) As Boolean
        Dim Strsql As String
        Strsql = "SELECT COUNT(TABLE_NAME)"
        Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
        Strsql = Strsql & " WHERE COLUMNPROPERTY ( OBJECT_ID(QUOTENAME(TABLE_NAME)), COLUMN_NAME, 'IsIdentity') = 1"
        Strsql = Strsql & " AND TABLE_NAME = '" & Ptabla & "'"
        Strsql = Strsql & " AND COLUMN_NAME = '" & PCampo & "'"
        If EjecutaInstruccionRetorna(Strsql, bd, True) > 0 Then
            Return True
        Else
            Return False
        End If

    End Function


    Private Sub CmdHgiNetNom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdHgiNetNom.Click
        Try
            If PreparaProceso(0) = False Then
                Exit Sub
            End If

            PreparaHgiNetIni()
            PreparaHgiNetNom()
            PreparaHgiNetFin()
            MsgBox("Proceso Finalizado")
            TerminaProceso(0)
        Catch ex As Exception
            MsgBox("Proceso no Finalizado")
        End Try
    End Sub

    Private Sub CmdUnir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdUnir.Click
        If PreparaProceso(0) = True Then

            UnirBases()
            TerminaProceso(0)
        End If
    End Sub
    Private Sub UnirBases()
        Dim Tabla As String

        Strsql = " select Table_Name as Tabla"
        Strsql = Strsql & " From INFORMATION_SCHEMA.tables"
        Strsql = Strsql & " where table_Type= 'BASE TABLE'"
        Strsql = Strsql & " Order by Table_Name"
        Cl_Funciones.IniciarBarrarProgreso("Uniendo Tablas", True, False)

        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        For J = 0 To Lector.Rows.Count - 1
            Tabla = Lector.Rows(J)("Tabla")
            If UCase(VB.Left(Tabla, 3)) = "TBL" Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "Uniendo Tabla " & Tabla
                'MostrarMensaje()

                'UnirTablas(Tabla)
                Call CargarTablaNew(Tabla, False)
                'Call CargarTablaNewTotal1(Tabla, False)
                'EnviarTabla(Tabla)

            End If
        Next J
        Cl_Funciones.PararBarraProgreso()
        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
    End Sub
    Private Sub UnirTablas(ByVal Ptabla As String)
        Dim Campos As String
        Dim Pid As Boolean
        Strsql = "Select * From " & Ptabla
        Dim Cmd As New Cl_EjecutarSQL(0)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim Valores As String = ""
        Dim Ingresa As Boolean


        Dim J, I As Integer
        For J = 0 To Lector.Rows.Count - 1
            Campos = CamposTablaUt(Ptabla, Pid, "")
            Strsql = "insert into " & Ptabla & "(" & Campos & vbCrLf
            If Pid Then
                Strsql += ",Id" & vbCrLf
            End If
            Strsql += ")" & vbCrLf
            Strsql += " Select '"
            Valores = ""
            For I = 0 To Lector.Columns.Count - 1
                Ingresa = True
                If EsCampoAutoNumericoUt(0, Ptabla, Lector.Columns(I).ColumnName) Then
                    Ingresa = False
                End If
                If Ingresa Then
                    If Len(Valores) > 0 Then
                        Valores += ",'"
                    End If
                    If Pid Then
                        Valores += "Row_number() Over (ORDER BY Id) as Id " & "'"
                    Else
                        Valores += Lector.Rows(J)(I).ToString & "'"
                    End If
                End If
            Next
            Strsql += Valores
            If EjecutaInstruccion(Strsql, 1, 1) <> "OK" Then
                'Strsql = Strsql
            End If
        Next J
    End Sub

    Private Sub Muestralista()
        If BolLista Then
            Item = LstProcesos.Items.Add(Lista.Tabla)
            Muestraitem()
            If Item.SubItems.Count > 1 Then
                Item.SubItems(1).Text = Lista.Campo
            Else
                Item.SubItems.Insert(1, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Campo))
            End If
            If Item.SubItems.Count > 2 Then
                Item.SubItems(2).Text = Lista.Accion
            Else
                Item.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Accion))
            End If
            If Item.SubItems.Count > 3 Then
                Item.SubItems(3).Text = Lista.Tipo
            Else
                Item.SubItems.Insert(3, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Tipo))
            End If
            If Item.SubItems.Count > 4 Then
                Item.SubItems(4).Text = Lista.Tamano1
            Else
                Item.SubItems.Insert(4, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Tamano1))
            End If
            If Item.SubItems.Count > 5 Then
                Item.SubItems(5).Text = Lista.Resultado
            Else
                Item.SubItems.Insert(5, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Lista.Resultado))
            End If
            With LstProcesos


                .Items(LstProcesos.Items.Count - 1).Selected = True
                .Items(LstProcesos.Items.Count - 1).Focused = True
                .FocusedItem.EnsureVisible()
                'System.Windows.Forms.Application.DoEvents()
            End With

            'System.Windows.Forms.Application.DoEvents()
            'LstTabla.Update()
        Else
            Item.SubItems(1).Text = Veces

        End If


    End Sub

    Private Sub MuestraResultadoLista(ByVal Presultado As Boolean)
        If BolLista Then


            Dim Resultado As String
            If Presultado = True Then
                Resultado = "OK"
                BolProceso = False

            Else
                Dim res As String
                Resultado = Cl_VariablesGlobales.Resultado
                res = VB.Left(Resultado, 48)
                ' quitar comentarios para agilizar 
                Select Case res
                    Case "No se puede insertar el valor NULL en la columna"
                        ActualizaCampoDefault(Lista.Tabla, Lista.Campo, "0")
                        BolProceso = False
                    Case Else
                        res = VB.Left(Resultado, 14)
                        Select Case res
                            Case "El objeto 'DF_"
                                'QuitarDefaultTabla(Lista.Tabla)
                                If QuitarDefaultCampo(Lista.Tabla, Lista.Campo) Then
                                    BolProceso = False
                                End If

                            Case "El objeto 'Id_"
                                Cl_Utilidad.QuitarIndices()
                                BolProceso = False
                            Case Else
                                res = Resultado
                                Select Case res
                                    Case "La columna ya tiene un DEFAULT enlazado.No se pudo crear la restricción. Consulte los errores anteriores."
                                        'QuitarDefaultTabla(Lista.Tabla)
                                        QuitarDefaultCampo(Lista.Tabla, Lista.Campo)
                                        BolProceso = False
                                    Case Else
                                        If InStr(res, "de tipo estadísticas es dependiente de columna") > 0 Then
                                            Cl_Utilidad.QuitarEstad("")
                                            BolProceso = False
                                        Else
                                            Select Case Lista.Tabla
                                                Case "TblMMTemporal"
                                                    EliminarTabla(Lista.Tabla)
                                                    BolProceso = False
                                                Case Else


                                            End Select
                                        End If

                                End Select

                        End Select
                End Select





            End If
            If Item.SubItems.Count > 5 Then
                Item.SubItems(5).Text = Resultado
            Else
                Item.SubItems.Insert(5, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Resultado))
            End If
            Item.Checked = Presultado
            LstProcesos.FocusedItem.EnsureVisible()
            'System.Windows.Forms.Application.DoEvents()

        End If

    End Sub
    Private Sub MostrarMensaje()
        LblMensaje1.Text = Cl_VariablesGlobales.BarraProgresoMensaje1
        'LblMensaje1.Text += "          " & Cl_VariablesGlobales.MensajeBarraProgreso2

        'System.Windows.Forms.Application.DoEvents()

    End Sub


    Private Sub CmdAutonumericos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAutonumericos.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        If PreparaProceso(0) Then
        End If
        QuitarAutonum()
        Cl_Funciones.PararBarraProgreso()
        TerminaProceso(0)
        MsgBox("Autonumericos Eliminados")
    End Sub
    Private Shared Sub ClaveTabla(ByVal Ptabla As String, ByRef PClave As Clave())
        Dim Strsql As String

        Strsql = "select Claves.COLUMN_NAME as Campo" & vbCrLf
        Strsql += ",Claves.ORDINAL_POSITION as Posicion" & vbCrLf
        Strsql += ",Campos.DATA_TYPE as Tipo" & vbCrLf
        Strsql += "From INFORMATION_SCHEMA.KEY_COLUMN_USAGE as Claves" & vbCrLf
        Strsql += "inner join INFORMATION_SCHEMA.COLUMNS as Campos on Claves.COLUMN_NAME = Campos.COLUMN_NAME AND Claves.TABLE_NAME = Campos.TABLE_NAME" & vbCrLf
        Strsql += "Where CLAVES.Table_NAME = '" & Ptabla & "'" & vbCrLf
        Strsql += "And CLAVES.CONSTRAINT_NAME = 'PK_" & Ptabla & "'" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Procesa As Boolean = True
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        ReDim PClave(Lector.Rows.Count)
        For J = 0 To Lector.Rows.Count - 1
            Procesa = True
            PClave(J + 1).Campo = CStr(Lector.Rows(J)("Campo"))
            PClave(J + 1).Posicion = CInt(Lector.Rows(J)("Posicion"))
            PClave(J + 1).Tipo = CStr(Lector.Rows(J)("Tipo"))



        Next J



    End Sub
    Public Sub CargarTablaNew(ByVal PTabla As String, ByVal PbolActualiza As Boolean, Optional ByVal PbolElimina As Boolean = False)
        Dim Strsql As String
        Dim StrCondicion As String = ""
        Dim PbytNuevo As Byte
        Dim Vclave(0) As Clave
        ClaveTabla(PTabla, Vclave)
        Strsql = "select * from " & PTabla
        Cl_VariablesGlobales.BarraProgresoMensaje1 = " Tabla " & PTabla
        Cl_VariablesGlobales.BarraProgresoMensaje2 = 0
        Dim CmdMA As New Cl_EjecutarSQL(0)
        Dim LectorMA As New DataTable
        LectorMA = CmdMA.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        If PTabla = "TblConceptoEmpleado" Then
            PTabla = PTabla

        End If

        Dim J As Integer
        J = 0
        Dim x As Integer
        For J = 0 To LectorMA.Rows.Count - 1
            Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorMA.Rows.Count - 1
            MostrarMensaje()
            StrCondicion = ""
            For x = 1 To UBound(Vclave)
                If Len(StrCondicion) = 0 Then
                    StrCondicion = " Where "
                Else
                    StrCondicion += " And "
                End If
                Select Case Vclave(x).Tipo
                    Case "nvarchar", "varchar", "datetime", "smalldatetime"
                        StrCondicion += Vclave(x).Campo & "  = '" & LectorMA.Rows(J)(Vclave(x).Posicion - 1) & "'"
                    Case "int", "tinyint", "smallint", "numeric", "float"
                        StrCondicion += Vclave(x).Campo & " = " & LectorMA.Rows(J)(Vclave(x).Posicion - 1)
                    Case "bit"
                        StrCondicion += Vclave(x).Campo & " = " & CInt(LectorMA.Rows(J)(Vclave(x).Posicion - 1))
                    Case Else

                End Select
            Next x

            Try


                Strsql = "select * from " & PTabla
                Strsql = Strsql & StrCondicion


                Dim CmdA As New Cl_EjecutarSQL(1)
                Dim LectorA As New DataTable
                LectorA = CmdA.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

                PbytNuevo = 0
                Dim NuevaFila As DataRow = LectorA.NewRow
                If LectorA.Rows.Count = 0 Then
                    'Lector.NewRow()


                    PbytNuevo = 1
                End If
                Dim I As Integer
                If PbolActualiza = True Or PbytNuevo = 1 Then
                    For I = 0 To LectorMA.Columns.Count - 1
                        If PbytNuevo = 1 Then
                            NuevaFila(I) = LectorMA.Rows(J)(I)

                        Else
                            LectorA.Rows(0)(I) = LectorMA.Rows(J)(I)
                        End If


                    Next I
                    If PbytNuevo = 1 Then
                        LectorA.Rows.Add(NuevaFila)
                    End If
                    CmdA.ActualizarDatosDataSet2("TB1")
                End If
            Catch ex As Exception

            End Try


        Next J




        If PbolElimina Then





            Strsql = "select * from " & PTabla

            Dim CmdB As New Cl_EjecutarSQL(1)
            Dim LectorB As New DataTable
            LectorB = CmdB.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            J = 0
            x = 0
            For J = 0 To LectorB.Rows.Count - 1
                Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorB.Rows.Count - 1
                MostrarMensaje()
                StrCondicion = ""
                For x = 1 To UBound(Vclave)
                    If Len(StrCondicion) = 0 Then
                        StrCondicion = " Where "
                    Else
                        StrCondicion += " And "
                    End If
                    Select Case Vclave(x).Tipo
                        Case "nvarchar", "varchar", "datetime", "smalldatetime"
                            StrCondicion += Vclave(x).Campo & "  = '" & LectorB.Rows(J)(Vclave(x).Posicion - 1) & "'"
                        Case "int", "tinyint", "smallint", "numeric", "float"
                            StrCondicion += Vclave(x).Campo & " = " & LectorB.Rows(J)(Vclave(x).Posicion - 1)
                        Case "bit"
                            StrCondicion += Vclave(x).Campo & " = " & CInt(LectorB.Rows(J)(Vclave(x).Posicion - 1))
                        Case Else

                    End Select
                Next x

                Try


                    Strsql = "select * from " & PTabla & vbCrLf
                    Strsql += StrCondicion & vbCrLf


                    Dim CmdMB As New Cl_EjecutarSQL(0)
                    Dim LectorMB As New DataTable
                    LectorMB = CmdMB.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

                    PbytNuevo = 0
                    If LectorMB.Rows.Count = 0 Then
                        LectorB.Rows.Item(J).Delete()
                        CmdMB.ActualizarDatosDataSet2("TB1")
                        Strsql = "Delete from " & PTabla & vbCrLf
                        Strsql += StrCondicion & vbCrLf
                        EjecutaInstruccion(Strsql, 1, 1)
                    Else

                    End If
                Catch ex As Exception

                End Try


            Next J

        End If




    End Sub
    Public Sub CargarTablaNewTotal1(ByVal PTabla As String, ByRef PbolActualiza As Boolean)
        Dim Strsql As String
        Dim StrCondicion As String = ""
        Dim PbytNuevo As Byte
        Dim Vclave(1) As Clave
        Dim Filas() As DataRow
        ClaveTabla(PTabla, Vclave)
        Strsql = "select * from " & PTabla

        Dim CmdM As New Cl_EjecutarSQL(0)
        Dim LectorM As New DataTable
        LectorM = CmdM.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim CmdD As New Cl_EjecutarSQL(1)
        Dim LectorD As New DataTable
        LectorD = CmdD.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")



        Dim J As Integer
        J = 0
        Dim I As Integer
        Dim x As Integer
        For J = 0 To LectorM.Rows.Count - 1
            Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros de " & LectorM.Rows.Count - 1
            MostrarMensaje()
            StrCondicion = ""
            For x = 1 To UBound(Vclave)
                If Len(StrCondicion) = 0 Then
                    'StrCondicion = " Where "
                Else
                    StrCondicion += " And "
                End If
                Select Case Vclave(x).Tipo
                    Case "nvarchar", "varchar", "datetime"
                        StrCondicion += Vclave(x).Campo & "  = '" & LectorM.Rows(J)(Vclave(x).Posicion - 1) & "'"
                    Case "int", "tinyint", "smallint", "numeric", "float"
                        StrCondicion += Vclave(x).Campo & " = " & LectorM.Rows(J)(Vclave(x).Posicion - 1)

                    Case Else

                End Select
            Next x
            Filas = LectorD.Select(StrCondicion)
            Dim NuevaFila As DataRow = LectorD.NewRow

            If Filas.Length > 0 Then
            Else
                PbytNuevo = 1



            End If

            If PbolActualiza = True Or PbytNuevo = 1 Then
                For I = 0 To LectorM.Columns.Count - 1
                    If PbytNuevo = 1 Then
                        NuevaFila(I) = LectorM.Rows(J)(I)

                    Else
                        LectorD.Rows(0)(I) = LectorM.Rows(J)(I)
                    End If


                Next I
                If PbytNuevo = 1 Then
                    LectorD.Rows.Add(NuevaFila)
                End If

            End If



        Next J
        If CmdD.ds.HasChanges Then
            CmdD.ActualizarDatosDataSet2("TB1")
        End If

    End Sub
    Private Sub EnviarTabla(ByVal PTabla As String)
        Dim StrSql As String
        Dim Vclave(1) As Clave
        Dim Clave As String
        Dim X As Integer
        ClaveTabla(PTabla, Vclave)

        If PTabla = "TblCartera" Then
            PTabla = PTabla
        End If

        Clave = ""
        For X = 1 To UBound(Vclave)
            If Clave <> "" Then
                Clave += " + "
            End If

            Clave += "cast(" & Vclave(X).Campo & " as Nvarchar)"




        Next X

        'StrSql = " Insert into " & DatosDbo & PTabla & vbCrLf
        'StrSql += "SELECT *" & vbCrLf
        'StrSql += "From " & Modelodbo & PTabla & " as Modelo" & vbCrLf
        'StrSql += "Where " & Clave & " not in(Select " & Clave & " From " & DatosDbo & PTabla & ")"
        Dim Campos As String


        Campos = CamposTablaUt(PTabla, False, "")

        StrSql = " Insert into " & DatosDbo & PTabla & "(" & Campos & ")" & vbCrLf
        StrSql += "SELECT " & Campos & vbCrLf
        StrSql += "From " & ModeloDbo & PTabla & " as Modelo" & vbCrLf
        StrSql += "Where " & Clave & " not in(Select " & Clave & " From " & DatosDbo & PTabla & ")"



        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub
    Private Function SqlBuscarCambios() As String
        Dim Strsql As String
        Strsql = "select modelo.TABLE_NAME  as Tabla" & vbCrLf
        Strsql += ",modelo.COLUMN_NAME  as Campo" & vbCrLf
        Strsql += ",modelo.Data_Type as Tipo" & vbCrLf
        Strsql += ",modelo.CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
        Strsql += ",modelo.NUMERIC_PRECISION as Precicion" & vbCrLf
        Strsql += ",modelo.NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
        Strsql += ",modelo.COLUMN_DEFAULT as Defecto" & vbCrLf
        Strsql += ",modelo.IS_NULLABLE as nulo" & vbCrLf
        Strsql += ",modelo.ORDINAL_POSITION as Posicion" & vbCrLf

        Strsql += "From " & Modelo & ".INFORMATION_SCHEMA.COLUMNS as Modelo" & vbCrLf
        Strsql += "inner join " & Modelo & ".INFORMATION_SCHEMA.tables as ModeloTablas" & vbCrLf
        Strsql += "on MODELO.TABLE_NAME = modelotABLAS.TABLE_NAME" & vbCrLf


        Strsql += "Where MODELO.TABLE_NAME + MODELO.COLUMN_NAME not in(" & vbCrLf

        Strsql += "Select TABLE_NAME + COLUMN_NAME" & vbCrLf
        Strsql += "From " & Datos & ".INFORMATION_SCHEMA.COLUMNS as Base" & vbCrLf
        Strsql += ")" & vbCrLf
        Strsql += "And modeloTablas.table_Type= 'BASE TABLE'" & vbCrLf
        'Strsql += "ORDER BY modelo.ORDINAL_POSITION " & vbCrLf

        Strsql += "Union" & vbCrLf

        Strsql += "select modelo.TABLE_NAME  as Tabla" & vbCrLf
        Strsql += ",modelo.COLUMN_NAME  as Campo" & vbCrLf
        Strsql += ",modelo.Data_Type as Tipo" & vbCrLf
        Strsql += ",modelo.CHARACTER_MAXIMUM_LENGTH as Tamano" & vbCrLf
        Strsql += ",modelo.NUMERIC_PRECISION as Precicion" & vbCrLf
        Strsql += ",modelo.NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
        Strsql += ",modelo.COLUMN_DEFAULT as Defecto" & vbCrLf
        Strsql += ",modelo.IS_NULLABLE as nulo" & vbCrLf
        Strsql += ",modelo.ORDINAL_POSITION as Posicion" & vbCrLf

        Strsql += "From " & Datos & ".INFORMATION_SCHEMA.COLUMNS as Base" & vbCrLf

        Strsql += "inner join " & vbCrLf
        Strsql += Modelo & ".INFORMATION_SCHEMA.COLUMNS as Modelo" & vbCrLf
        Strsql += "on base.TABLE_NAME = modelo.TABLE_NAME" & vbCrLf
        Strsql += "And base.COLUMN_NAME = modelo.COLUMN_NAME" & vbCrLf
        Strsql += "WHERE isnull(Base.COLUMN_DEFAULT,'') <> isnull(MODELO.COLUMN_DEFAULT,'')" & vbCrLf
        Strsql += "OR isnull(Base.IS_NULLABLE,'')<> isnull(MODELO.IS_NULLABLE,'')" & vbCrLf
        Strsql += "OR isnull(Base.DATA_TYPE,'') <> isnull(MODELO.DATA_TYPE,'')" & vbCrLf
        Strsql += "OR isnull(Base.CHARACTER_MAXIMUM_LENGTH,'') <> isnull(MODELO.CHARACTER_MAXIMUM_LENGTH,'')" & vbCrLf
        Strsql += "OR isnull(Base.NUMERIC_PRECISION,'') <> isnull(MODELO.NUMERIC_PRECISION,'')" & vbCrLf
        Strsql += "OR isnull(Base.NUMERIC_SCALE,'') <> isnull(MODELO.NUMERIC_SCALE,'')" & vbCrLf
        'Strsql += ",modelo.NUMERIC_SCALE as Escala" & vbCrLf & vbCrLf
        Strsql += "OR isnull(Base.CHARACTER_MAXIMUM_LENGTH,'') <> isnull(MODELO.CHARACTER_MAXIMUM_LENGTH,'') " & vbCrLf
        Strsql += "ORDER BY modelo.TABLE_NAME " & vbCrLf
        Strsql += ",modelo.ORDINAL_POSITION " & vbCrLf


        Return Strsql
    End Function
    Private Function SqlBuscarCambiosAutonum() As String
        Dim Strsql As String

        Strsql = "select base.Tabla as Tabla"
        Strsql += ", Base.Campo as Campo " & vbCrLf
        Strsql += ",'0' as Tipo" & vbCrLf
        Strsql += ",'0' as Tamano" & vbCrLf
        Strsql += ",'0' as Precicion" & vbCrLf
        Strsql += ",'0' as Defecto" & vbCrLf
        Strsql += ",'0' as nulo" & vbCrLf
        Strsql += ",'0' as Posicion" & vbCrLf
        Strsql += "From " & DatosDbo & "QryCampos as Base" & vbCrLf
        Strsql += "inner join " & vbCrLf
        Strsql += ModeloDbo & "QryCampos as Modelo" & vbCrLf
        Strsql += "on base.TABLA = modelo.TABLA" & vbCrLf
        Strsql += "and base.CAMPO = modelo.CAMPO" & vbCrLf
        Strsql += "WHERE(base.Autonum <> Modelo.Autonum)" & vbCrLf
        Strsql += "Order by Tabla,Campo" & vbCrLf
        Return Strsql
    End Function


    Private Sub CmdQuitarIndices_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdQuitarIndices.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        If PreparaProceso(0) Then
        End If

        Cl_Utilidad.QuitarRelaciones("")
        Cl_Utilidad.QuitarClaves("")
        Cl_Utilidad.QuitarIndices()
        Cl_Funciones.PararBarraProgreso()
        TerminaProceso(0)
        MsgBox("Indices Eliminados")

    End Sub


    Private Sub CmdFinalizaHgiNetAdm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdFinalizaHgiNetAdm.Click
        FinalizaHgiNetAdm()
    End Sub

    Private Sub CmdFinalizaHgiNetNom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdFinalizaHgiNetNom.Click
        FinalizaHgiNetNom()
    End Sub

    Private Sub CmdIntercalacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdIntercalacion.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        'DesConectarBd(1)
        ConectarBd(1, 1, True)
        Strsql = "alter database " & TxtDatos.Text & "  collate " & StrIntercalacion
        If EjecutaInstruccion(Strsql, 1, 1) <> "OK" Then
            DesConectarBd(1)
            Exit Sub
        End If
        DesConectarBd(1)

        PreparaProceso(0)


        Cl_VariablesGlobales.BarraProgresoMensaje1 = "Estableciendo Intercalacion...."
        Cl_Utilidad.QuitarDefaults()
        Cl_Utilidad.QuitarRelaciones("")
        Cl_Utilidad.QuitarClaves("")

        Cl_Utilidad.QuitarEstad("")
        Cl_Utilidad.QuitarTriggers()
        QuitarAutonum()

        Cl_Utilidad.QuitarIndices()


        'BloquearBase2()
        FijarIntercalacion()
        'DesBloquearBase2()
        TerminaProceso(0)
        Cl_Funciones.PararBarraProgreso()
        MsgBox("Intercalacion  Establecida")

    End Sub

    Private Sub CmdQry1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub CmdRecorrer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRecorrer.Click
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)
        PreparaProceso(0)
        RecorrerTablas()
        TerminaProceso(0)
        Cl_Funciones.PararBarraProgreso()
        MsgBox("Estadisticas Eliminadas")

    End Sub

    Private Sub LstProcesos_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LstProcesos.SelectedIndexChanged

    End Sub

    Private Sub CmdDocRef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdDocRef.Click
        If PreparaProceso(0) Then
        End If
        Strsql = "update TblDocumentos" & vbCrLf
        Strsql += "Set StrLocal = IntDocRef" & vbCrLf
        If Cl_FuncionesForms.MensajeInterrogacion("Actualizar Local Como DocRef", False) Then
            Call EjecutaInstruccion(Strsql, 1, 1)
        End If





        Strsql = "update TblDocumentos" & vbCrLf
        Strsql += "Set StrReferencia3 = IntDocRef" & vbCrLf
        If Cl_FuncionesForms.MensajeInterrogacion("Actualizar Referencia3 Como DocRef", False) Then
            Call EjecutaInstruccion(Strsql, 1, 1)
        End If

        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)




        Strsql = "Update TblDocumentos" & vbCrLf
        Strsql += "Set INTDOCREF = 0" & vbCrLf
        Strsql += "where IsNumeric(IntDocRef) = 0" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "Update TblDocumentos" & vbCrLf
        Strsql += "Set INTDOCREF = 0" & vbCrLf
        Strsql += "where IntDocRef like '%.%'" & vbCrLf
        Strsql += "or IntDocRef like '%,%'" & vbCrLf
        Strsql += "or IntDocRef like '%-%'" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)


        Strsql = "Update TblDocumentos" & vbCrLf
        Strsql += "Set INTDOCREF = Right(IntDocRef, 9)" & vbCrLf
        Strsql += "where Len(IntDocRef) > 9" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)

        Strsql = "update TblDocumentos" & vbCrLf
        Strsql += "Set StrLocal = '0'" & vbCrLf
        Strsql += "where StrLocal Not In (Select StrIdLocal From TblLocales)" & vbCrLf
        Call EjecutaInstruccion(Strsql, 1, 1)
        TerminaProceso(0)
        Cl_Funciones.PararBarraProgreso()

        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
    End Sub

    Private Sub CmdProcesoM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdProcesoM.Click
        Cl_FuncionesForms.MensajeCritico("Utilizar asistente de Actualizacion")
        Exit Sub
        Me.HgiTabGeneral.SelectedTabPageIndex = 0
        Cl_Utilidad.ProcesoDb(0, Me.LstProcesos, True)
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim hora As TimeSpan
        HoraF = Date.Now

        hora = HoraF.Subtract(HoraI)
        'LblHora.Text = Format(hora, "{h:mm:tt}")
        LblHora.Text = VB.Left(hora.ToString, 8)




        'LblCiclo.Text = Date.Now & " Ciclo " & Procesos
        'LblCiclo.Text = Timer1.GetLifetimeService.ToString & " Ciclo " & Procesos
        'Dim total As Double
        'Dim Segundos As Integer
        'Tiempo += 1


        'If tiempo > 60 Then
        '    total = tiempo \ 60
        '    Segundos = tiempo Mod 60
        '    If tiempo > 120 Then
        '        LblTiempo.Text = total & " minutos - " & Segundos & " segundos"
        '    Else
        '        LblTiempo.Text = total & " minuto - " & Segundos & " segundos"
        '    End If

        'Else
        '    LblTiempo.Text = tiempo & " segundos"
        'End If
    End Sub

    Private Sub TxtCompania_EditValueChanged(sender As Object, e As EventArgs) Handles TxtCompania.EditValueChanged

    End Sub
End Class