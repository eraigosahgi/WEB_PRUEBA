Imports FworkHgi
Imports System.Array
Imports System.IO
Imports HGInetControladores
Public Class FrmRecaudoEmpresarial
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL

    Dim linea As String ' String para el Txt   

    Dim Posicion As Integer
    Dim Longitud As Integer

    Dim FechFecha As Date
    Dim StrTexto As String
    Dim StrReferencia As String
    Dim IntValor As Double
    Dim StrProcedencia As String
    Dim StrMedio As String
    Dim IntTipo As Integer = 0
    Dim Campo As String = ""
    Dim IntConsecutivo As Long
    Dim NaturalezaBanco As Byte
    Dim NaturalezaDetalle As Byte




    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Formato.Properties.Items.Clear()
        Formato.Properties.Items.Add("Bancolombia")
        'Formato.Properties.Items.Add("BancolombiaLeg")
        'Formato.Properties.Items.Add("Caja Social")
        'Formato.Properties.Items.Add("Popular")

        DatFechaPago.EditValue = Now.Date
        TblTransaccionDoc.TxtClave.Text = "0"
        TblFormaPago.TxtClave.Text = 2

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click



        Strsql = "Delete From TblRecaudos"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        ImpRecaudos(HgiArchivo1.TxtArchivo.Text)

        LeerDetalle(True)
    End Sub
    Private Sub ImpRecaudos(ByVal ArchivoCsv As String)

        'Dim SDelimitador As String = ","
        'Dim AEncabezado() As String = {"Tipo", "Banco", "Oficina", "FechaOp", "FechaVal", "Concepto", "ConceptoBbva", "C/D", "valor", "Documento", "Referencia", "Libre"}
        Dim StrTipo As String



        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            'For i As Integer = 0 To UBound(AEncabezado)
            '    Campo = AEncabezado(i)
            '    Select Case Campo
            '        Case "Fecha"
            '            PosFecha = i
            '        Case "Documento"
            '            PosDocumento = i
            '        Case "Valor"
            '            PosValor = i
            '        Case "Descripcion"
            '            PosDetalle = i
            '        Case "Tipo"
            '            PosTipo = i
            '        Case "C/D"
            '            PosCD = i
            '        Case Else

            '    End Select

            'Next

            Dim sr As New StreamReader(ArchivoCsv)


            Do While (sr.Peek >= 0)
                'aDatos = sr.ReadLine.Split(SDelimitador)
                linea = sr.ReadLine

                Posicion = 1
                Longitud = 2
                IntTipo = 0
                StrTipo = Mid(linea, Posicion, Longitud)
                If StrTipo = "01" Then
                    Posicion = 13
                    Longitud = 8
                    StrTexto = Mid(linea, Posicion, Longitud)
                    'DatFecha = StrTexto
                    FechFecha = Cl_FuncionesFecha.FechaDeTexto(StrTexto, 1)
                End If
                If StrTipo = "06" Then
                    IntTipo = 1

                    StrReferencia = Cl_FuncionesTexto.CadenaSinCeros(LeerDato(48))
                    IntValor = LeerDato(14)
                    IntValor = IntValor / 100

                    StrProcedencia = LeerDato(2)
                    StrMedio = LeerDato(2)




                    GrabaRecaudo()



                End If






            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub GrabaRecaudo()

        Strsql = "INSERT INTO TblRecaudos(IntEmpresa,DatFecha,StrBanco,StrReferencia,IntTransaccion,IntValor,StrProcedencia,StrMedios,IntNroOperacion,IntAutorizacion,IntCodigoEntidad,IntCodigoSucursal,IntSecuencia,StrCausalDev,StrParametroDoc)"
        Strsql += " Values(" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += ",'" & FechFecha & "'" & vbCrLf
        Strsql += ",'" & Me.Banco.TxtClave.Text & "'" & vbCrLf
        Strsql += ",'" & StrReferencia & "'" & vbCrLf
        Strsql += ",'" & TblTransaccionDoc.TxtClave.Text & "'" & vbCrLf
        Strsql += "," & IntValor & vbCrLf
        Strsql += ",'" & StrProcedencia & "'" & vbCrLf
        Strsql += ",'" & StrMedio & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ")" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub
    Private Sub LeerProgramacionPagos()
        Try
            GrabaRecaudo()
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub


    Private Sub Banco_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Banco.Load

    End Sub

    Private Sub Banco_TeclaEnter(ByVal Sender As Object) Handles Banco.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id" & vbCrLf
            StrSql += ",R.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",StrBanco as Banco" & vbCrLf
            StrSql += ",R.DatFecha as Fecha" & vbCrLf
            'StrSql += ",IntDocumento as Documento" & vbCrLf
            StrSql += ",R.StrReferencia as Referencia" & vbCrLf
            StrSql += ",R.IntTransaccion as Transaccion" & vbCrLf
            StrSql += " ,D.StrTercero as Tercero " & vbCrLf
            StrSql += ",T.StrNombre As TerceroNombre " & vbCrLf
            StrSql += ",R.IntValor As Valor" & vbCrLf
            StrSql += ",R.StrProcedencia As Procedencia" & vbCrLf
            StrSql += ",R.StrMedios As Medio" & vbCrLf
            StrSql += ",R.StrDetalle As Detalle" & vbCrLf
            StrSql += ",R.StrUsuarioEjecuta As UsuarioElabora" & vbCrLf
            StrSql += "From TblRecaudos R" & vbCrLf
            StrSql += "left join TblDocumentos D On  R.IntEmpresa = D.IntEmpresa And R.IntTransaccion = d.IntTransaccion And R.StrReferencia = D.IntDocumento" & vbCrLf
            StrSql += "left join Tblterceros t On D.StrTercero = t.StrIdTercero" & vbCrLf

            StrSql += "Where R.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			If ChkOrdenPorRazonSocial.Checked 
				StrSql += "order by TerceroNombre" & vbCrLf
			End If


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Banco").DefaultValue = Banco.TxtClave.Text
            cmd.ds.Tables("TB1").Columns("Transaccion").DefaultValue = "0"
            With DgrDetalle.GridView1
                .Columns("Id").Visible = False
                .Columns("Empresa").Visible = False
                .Columns("Banco").Visible = False
                .Columns("Detalle").Visible = False
                '.Columns("UsuarioElabora").Name = "Usuario Elabora"
                .Columns("UsuarioElabora").ToolTip = "Usuario que generó la programación de pagos."
                DgrDetalle.Formatogrid(False)

                .Columns("Valor").Width = 100
                .Columns("TerceroNombre").Width = 150
                .Columns("UsuarioElabora").Width = 90

                DgrDetalle.AltoAnchoGrid(2000, 2000, 13)
                DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
                DgrDetalle.PonerTotalGrid("Valor", 1)


            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try


    End Sub


    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        'cmd.GrabarGrid(DgrDetalle)
    End Sub

    Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        If e.KeyCode = Keys.F2 Then
            cmd.GrabarGrid()
        End If
    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        cmd.GrabarGrid()
    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGrid()
    End Sub
    Private Function LeerDato(ByVal PLongitud1) As String
        Posicion = Posicion + Longitud
        Longitud = PLongitud1
        StrTexto = Mid(linea, Posicion, Longitud)
        Return StrTexto
    End Function



    Private Sub TblTransaccion_TeclaEnter(ByVal Sender As Object) Handles TblTrPago.TeclaEnter
        TxtDocumento1.EditValue = Cl_FuncionesBD.GetDocPagosConsecutivo(TblTrPago.TxtClave.Text) + 1
        IntConsecutivo = TxtDocumento1.EditValue
    End Sub

    Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Generar.Click
        Dim Generar As Boolean

        If TblTrPago.TxtClave.Text = Nothing Then
            Cl_FuncionesForms.MensajeCriticoOk("La transacción de pago no puede estar vacía")
            TblTrPago.Focus()
            Exit Sub
        End If

        Try
            If ChkAgrupaTercero.Checked Then
                Generar = ProcesarXTercero()
            Else
                Generar = ProcesarXDoc()
            End If
            If Generar Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso No Generado")
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub




    Public Function ProcesarXDoc() As Boolean
        Dim StrSql As String
        Dim Documento As Long
        Dim Fecha As Date
        Dim Valor As Double
        Dim Detalle As String
        Dim Transaccion As String = String.Empty
        Dim ParametroDoc As String = String.Empty
        Dim Msg As String

        StrSql = " Update  TblRecaudos Set StrReferencia1= " & vbCrLf
        StrSql += "(Case When IntTransaccion = '0'  then '" & TblTransaccionDoc.TxtClave.Text & "'+'-'+StrReferencia  else IntTransaccion+'-'+ StrReferencia end) " & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "Select case when IntTransaccion = '0'  then '" & TblTransaccionDoc.TxtClave.Text & "'  else IntTransaccion end as Transaccion" & vbCrLf
        StrSql += ",StrReferencia As Referencia" & vbCrLf
        StrSql += ",DatFecha As Fecha" & vbCrLf
        StrSql += "From TblRecaudos" & vbCrLf
        StrSql += "where StrReferencia1 Not In (Select IntTransaccion +'-'+ CONVERT(varchar,Intdocumento)as referencia From TblDocumentos" & vbCrLf
        StrSql += "where IntEmpresa = '" & Cl_VariablesGlobales.EmpresaActual & "')" & vbCrLf

        Msg = "Las siguientes Registros No poseen el Documento fuente para la realización del pago" & vbCrLf
        Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, Msg) = False Then
            Return False

        End If



        StrSql = "Select IntEmpresa as Empresa" & vbCrLf
        StrSql += ",IntTransaccion as Transaccion" & vbCrLf
        StrSql += ",StrReferencia as Referencia" & vbCrLf
        StrSql += ",DatFecha as Fecha" & vbCrLf
        StrSql += "From TblRecaudos" & vbCrLf
        StrSql += "where (DatFecha  <'" & Cl_VariablesGlobales.FechaInicial & "' or DatFecha  >'" & Cl_VariablesGlobales.FechaFinal & "')"


        Msg = "Las siguientes Registros poseen Fechas por fuera del Periodo" & vbCrLf
        Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, Msg) = False Then
            Return False

        End If



        NaturalezaBanco = Cl_FuncionesBD.GetTransaccionNaturaleza(TblTrPago.TxtClave.Text, True)
        NaturalezaDetalle = Cl_FuncionesBD.GetTransaccionNaturaleza(TblTrPago.TxtClave.Text, False)


        StrSql = "Select Recuados.IntEmpresa As Empresa" & vbCrLf
        StrSql += ",Recuados.StrReferencia as Referencia" & vbCrLf
        StrSql += ",Recuados.IntTransaccion as Transaccion" & vbCrLf
        StrSql += ",Recuados.DatFecha As Fecha" & vbCrLf
        StrSql += ",Recuados.IntValor as Valor" & vbCrLf
        StrSql += ",StrDetalle as Detalle" & vbCrLf
        StrSql += ",Recuados.StrParametroDoc As ParametroDoc" & vbCrLf
        StrSql += ",Terceros.StrNombre As TerceroNombre " & vbCrLf
        StrSql += "From TblRecaudos Recuados" & vbCrLf
        StrSql += "Left Join TblDocumentos Documentos On  Recuados.IntEmpresa = Documentos.IntEmpresa And Recuados.IntTransaccion = Documentos.IntTransaccion And Recuados.StrReferencia = Documentos.IntDocumento" & vbCrLf
        StrSql += "Left Join Tblterceros Terceros On Documentos.StrTercero = Terceros.StrIdTercero" & vbCrLf

        If ChkOrdenPorRazonSocial.Checked Then
            StrSql += "order by TerceroNombre" & vbCrLf
        End If
        Try



            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                Try
                    Documento = Lector.Rows(J)("Referencia")
                Catch ex As Exception
                    Documento = 0
                End Try

                Try
                    Transaccion = Lector.Rows(J)("Transaccion")
                Catch ex As Exception
                    Transaccion = "0"
                End Try

                Fecha = Lector.Rows(J)("Fecha")
                Valor = Lector.Rows(J)("Valor")
                Try
                    Detalle = Lector.Rows(J)("Detalle")
                Catch ex As Exception
                    Detalle = ""
                End Try

                Try
                    ParametroDoc = Lector.Rows(J)("ParametroDoc")
                Catch ex As Exception
                    ParametroDoc = "0"
                End Try
                If Documento > 0 Then
                    CreaDocumentosDoc(Documento, Transaccion, Fecha, Valor, Detalle, ParametroDoc)
                    IntConsecutivo = IntConsecutivo + 1
                End If

            Next J
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
        Return True
    End Function
    Public Sub CreaDocumentosDoc(ByVal PDocumento As Long, ByVal PTransaccion As String, ByVal PFecha As Date, ByVal PValor As Double, ByVal PstrDetalle As String, ByVal PstrParametroDoc As String)
        Dim StrSql As String
        Dim StrTercero As String

        If Cl_FuncionesBD.ValidaFechaPeriodo(Me, PFecha, True) = False Then
            Exit Sub

        End If

        If PTransaccion = "0" Then
            PTransaccion = TblTransaccionDoc.TxtClave.Text
        End If

        StrTercero = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "StrTercero")
        If StrTercero = Nothing Then
            StrTercero = "0"
        End If

        StrSql = "INSERT INTO TblDocPagos( IntEmpresa, IntTipoRecibo, IntRecibo,DatFecha,DatFechaPAgo,StrTercero,StrObservaciones,IntAno,IntPeriodo, StrParametroDoc, StrUsuarioGra)" & vbCrLf
        StrSql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += ",'" & TblTrPago.TxtClave.Text & "'" & vbCrLf
        StrSql += "," & IntConsecutivo & vbCrLf
        StrSql += ",'" & PFecha & "'" & vbCrLf
        StrSql += ",'" & PFecha & "'" & vbCrLf
        StrSql += ",'" & StrTercero & "'" & vbCrLf
        StrSql += ",'" & Observaciones.Text & "'" & vbCrLf
        StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        StrSql += ",'" & PstrParametroDoc & "'" & vbCrLf
        StrSql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        If Cl_Funciones.EjecutaInstruccion(StrSql, 1) = "OK" Then


            CreaDetalle(PDocumento, PTransaccion, PFecha, StrTercero, PValor, PstrDetalle)
            'Cl_FuncionesGenerales.CreaDetallePagosElectronicos(PDocumento, PTransaccion, PFecha, StrTercero, PValor, PstrDetalle, TblTrPago.TxtClave.Text, IntConsecutivo, ChkAplicarCarteraAnterior.Checked, NaturalezaBanco, NaturalezaDetalle)


            Dim pagoreal As Double = Cl_FuncionesBD.GetPagoTotalDetalle(TblTrPago.TxtClave.Text, IntConsecutivo)

            StrSql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += ",'" & TblTrPago.TxtClave.Text & "'" & vbCrLf
            StrSql += "," & IntConsecutivo & vbCrLf
            StrSql += "," & Cl_FuncionesBD.GetForPagoIdRegistro(TblTrPago.TxtClave.Text, IntConsecutivo) & vbCrLf
            StrSql += "," & TblFormaPago.TxtClave.Text & vbCrLf
            'StrSql += "," & 2 & vbCrLf
            StrSql += ",'" & Banco.TxtClave.Text & "'" & vbCrLf
            StrSql += ",'" & PDocumento & "'" & vbCrLf
            StrSql += "," & pagoreal & vbCrLf
            StrSql += "," & NaturalezaBanco & vbCrLf

            Cl_FuncionesBD.TblForPagosInsertar(StrSql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
            StrSql = "update TblDocPagos" & vbCrLf
            StrSql += "set IntPago =" & pagoreal & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntTipoRecibo = '" & TblTrPago.TxtClave.Text & "'" & vbCrLf
            StrSql += "And IntRecibo = " & IntConsecutivo & vbCrLf
            If Cl_Funciones.EjecutaInstruccion(StrSql, 1) <> "OK" Then
            End If



                      If Cl_VariablesGlobales.InterfazEnlinea Then

                Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, TblTrPago, IntConsecutivo, "", Nothing, Nothing, Nothing, Nothing, 1, 2, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)

            End If

        End If



    End Sub
    Public Function ProcesarXTercero() As Boolean
        Dim StrSql As String
        Dim Tercero As String
        Dim Fecha As Date
        Dim Valor As Double
        Dim ParametroDoc As String

        StrSql = "Select IntEmpresa as Empresa" & vbCrLf
        StrSql += ",StrReferencia as Referencia" & vbCrLf
        StrSql += ",DatFecha as Fecha" & vbCrLf
        StrSql += "From TblRecaudos" & vbCrLf
        StrSql += "where (DatFecha  <'" & Cl_VariablesGlobales.FechaInicial & "' or DatFecha  >'" & Cl_VariablesGlobales.FechaFinal & "')"

        Dim Msg As String
        Msg = "Las siguientes Registros poseen Fechas por fuera del Periodo" & vbCrLf
        Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, Msg) = False Then
            Return False

        End If


        NaturalezaBanco = Cl_FuncionesBD.GetTransaccionNaturaleza(TblTrPago.TxtClave.Text, True)
        NaturalezaDetalle = Cl_FuncionesBD.GetTransaccionNaturaleza(TblTrPago.TxtClave.Text, False)

        StrSql = "Select StrTercero as Tercero" & vbCrLf
        StrSql += ",StrNombre as NombreTercero" & vbCrLf
        'StrSql += ",TblRecaudo.StrReferencia as Referencia" & vbCrLf
        'StrSql += ",DatFecha as Fecha" & vbCrLf
        StrSql += ",Sum(TblRecaudos.IntValor) as Valor" & vbCrLf
        StrSql += ",TblRecaudos.StrParametroDoc as ParametroDoc" & vbCrLf
        StrSql += "From TblRecaudos" & vbCrLf
        StrSql += "Left Join TblDocumentos as tblcartera on TblRecaudos.intempresa = tblcartera.intempresa" & vbCrLf
        StrSql += " And tblrecaudos.Strreferencia = tblcartera.intdocumento" & vbCrLf
        ' If TblTransaccionDoc.TxtClave.Text = "0" Then
        StrSql += " And tblrecaudos.IntTransaccion = tblcartera.IntTransaccion" & vbCrLf
        StrSql += "Left Join Tblterceros Terceros On TblCartera.strtercero = Terceros.StrIdTercero" & vbCrLf
        '  Else
        '  StrSql += "Where TblCartera.IntTransaccion = '" & TblTransaccionDoc.TxtClave.Text & "'" & vbCrLf

        'End If

        StrSql += "Group by TblCartera.strtercero, StrNombre ,TblRecaudos.StrParametroDoc " & vbCrLf

        If ChkOrdenPorRazonSocial.Checked = True Then
            StrSql += "Order by StrNombre" & vbCrLf
        End If

        Try



            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                Try
                    Tercero = Lector.Rows(J)("Tercero")
                Catch ex As Exception
                    Tercero = 0
                End Try
                Try
                    ParametroDoc = Lector.Rows(J)("ParametroDoc")
                Catch ex As Exception
                    ParametroDoc = "0"
                End Try

                Valor = Lector.Rows(J)("Valor")
                Fecha = Me.DatFechaPago.EditValue
                CreaDocumentosTercero(Tercero, Fecha, Valor, ParametroDoc)
                IntConsecutivo = IntConsecutivo + 1


            Next J
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
        Return True
    End Function
    Public Sub CreaDocumentosTercero(ByVal PTercero As String, PFecha As Date, ByVal PValor As Double, ByVal PStrParametroDoc As String)
        Dim StrSql As String
        Dim PTransaccion As String
        Dim PDetalle As String
        'Dim StrTercero As String

        If Cl_FuncionesBD.ValidaFechaPeriodo(Me, PFecha, True) = False Then
            Exit Sub
        End If


        StrSql = "INSERT INTO TblDocPagos( IntEmpresa, IntTipoRecibo, IntRecibo,DatFecha,DatFechaPAgo,StrTercero,StrObservaciones,IntAno,IntPeriodo, StrParametroDoc, StrUsuarioGra)" & vbCrLf
        StrSql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += ",'" & TblTrPago.TxtClave.Text & "'" & vbCrLf
        StrSql += "," & IntConsecutivo & vbCrLf
        StrSql += ",'" & PFecha & "'" & vbCrLf
        StrSql += ",'" & PFecha & "'" & vbCrLf
        StrSql += ",'" & PTercero & "'" & vbCrLf
        StrSql += ",'" & Observaciones.Text & "'" & vbCrLf
        StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        StrSql += ",'" & PStrParametroDoc & "'" & vbCrLf
        StrSql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        If Cl_Funciones.EjecutaInstruccion(StrSql, 1) = "OK" Then






            Dim Documento As Long
            Dim Fecha As Date
            Dim Valor As Double

            StrSql = "Select TblRecaudos.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblRecaudos.StrReferencia as Referencia" & vbCrLf
            StrSql += ",TblRecaudos.IntTransaccion as Transaccion" & vbCrLf
            StrSql += ",TblRecaudos.DatFecha as Fecha" & vbCrLf
            StrSql += ",TblRecaudos.IntValor as Valor" & vbCrLf
            StrSql += ",TblRecaudos.StrDetalle as Detalle" & vbCrLf
            StrSql += "From TblRecaudos" & vbCrLf
            StrSql += "left join TblDocumentos as tblcartera on TblRecaudos.intempresa = tblcartera.intempresa" & vbCrLf
            StrSql += " And tblrecaudos.Strreferencia = tblcartera.intdocumento" & vbCrLf
            StrSql += " And tblrecaudos.IntTransaccion = tblcartera.IntTransaccion" & vbCrLf
            'StrSql += "Where TblCartera.IntTransaccion = '" & TblTransaccionDoc.TxtClave.Text & "'" & vbCrLf
            StrSql += " Where TblCartera.strtercero = '" & PTercero & "'" & vbCrLf
            StrSql += "  And  TblRecaudos.StrParametroDoc = '" & PStrParametroDoc & "'" & vbCrLf

            Try




                Dim Cmd As New Cl_EjecutarSQL(1)
                Dim Lector As New DataTable
                Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                Dim J As Integer
                Dim BolValidaFecha As Boolean = True
                BolValidaFecha = False
                J = 0


                For J = 0 To Lector.Rows.Count - 1

                    Try
                        Documento = Lector.Rows(J)("Referencia")
                    Catch ex As Exception
                        Documento = 0
                    End Try

                    Try
                        PTransaccion = Lector.Rows(J)("Transaccion")
                    Catch ex As Exception
                        PTransaccion = 0
                    End Try
                    If PTransaccion = "0" Then
                        PTransaccion = TblTransaccionDoc.TxtClave.Text
                    End If

                    Fecha = Lector.Rows(J)("Fecha")
                    Valor = Lector.Rows(J)("Valor")
                    Try
                        PDetalle = Lector.Rows(J)("Detalle")
                    Catch ex As Exception
                        PDetalle = ""
                    End Try
                    If Documento > 0 Then
                        CreaDetalle(Documento, PTransaccion, PFecha, PTercero, Valor, PDetalle)
                        'Cl_FuncionesGenerales.CreaDetallePagosElectronicos(Documento, PTransaccion, Fecha, PTercero, Valor, PDetalle, TblTrPago.TxtClave.Text, IntConsecutivo, ChkAplicarCarteraAnterior.Checked, NaturalezaBanco, NaturalezaDetalle)
                    End If


                Next J
            Catch ex As Exception
                Cl_FuncionesForms.MensajeCritico(ex.Message)
            End Try
            Dim pagoreal As Double = Cl_FuncionesBD.GetPagoTotalDetalle(TblTrPago.TxtClave.Text, IntConsecutivo) & vbCrLf
            StrSql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += ",'" & TblTrPago.TxtClave.Text & "'" & vbCrLf
            StrSql += "," & IntConsecutivo & vbCrLf
            StrSql += "," & Cl_FuncionesBD.GetForPagoIdRegistro(TblTrPago.TxtClave.Text, IntConsecutivo) & vbCrLf
            StrSql += "," & TblFormaPago.TxtClave.Text & vbCrLf
            'StrSql += "," & 2 & vbCrLf
            StrSql += ",'" & Banco.TxtClave.Text & "'" & vbCrLf
            StrSql += ",'" & 0 & "'" & vbCrLf
            StrSql += "," & pagoreal & vbCrLf
            StrSql += "," & NaturalezaBanco & vbCrLf
            Cl_FuncionesBD.TblForPagosInsertar(StrSql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)


            StrSql = "update TblDocPagos" & vbCrLf
            StrSql += "Set IntPago =" & pagoreal & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntTipoRecibo = '" & TblTrPago.TxtClave.Text & "'" & vbCrLf
            StrSql += "And IntRecibo = " & IntConsecutivo & vbCrLf
            If Cl_Funciones.EjecutaInstruccion(StrSql, 1) <> "OK" Then
            End If
            If Cl_VariablesGlobales.InterfazEnlinea Then
                Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, TblTrPago, IntConsecutivo, "", Nothing, Nothing, Nothing, Nothing, 1, 2, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
            End If

        End If



    End Sub


    Private Sub CreaDetalle(ByVal PDocumento As Long, ByVal PTransaccion As String, PFecha As Date, PTercero As String, ByVal PValor As Double, ByVal Pstrdetalle As String)

        Dim PDocRef As String
        Dim Cuota As Integer
        Dim Grupo As String = "0"
        Dim Concepto As String = "0"
        Dim Sucursal As String = "0"
        Dim CCosto As String = "0"
        Dim SubCCosto As String = "0"
        Dim TipoCartera As String = "0"

        Dim Saldo As Double
        Dim VPagado As Double
        Dim VPago As Double
        PDocRef = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "IntDocRef")
        If PDocRef = Nothing Then
            PDocRef = "0"
        End If
        'se valida si se aplicara a ala cartera mas antigua
        If ChkAplicarCarteraAnterior.Checked Then

            Strsql = "Select QryCartera.intTransaccion as Transaccion" & vbCrLf
            Strsql += ", QryCartera.IntDocumento as Documento" & vbCrLf
            Strsql += ", intcuota as Cuota" & vbCrLf
            Strsql += ",StrGrupo as Grupo" & vbCrLf
            Strsql += ",QryCartera.StrTipoCartera as TipoCartera" & vbCrLf
            Strsql += ",IntSaldoF as Saldo" & vbCrLf
            Strsql += ",TblGrupos.StrConcepto as Concepto" & vbCrLf
            Strsql += ",TblDocumentos.StrSucursal as Sucursal" & vbCrLf
            Strsql += ",TblDocumentos.StrCCosto as CCosto" & vbCrLf
            Strsql += ",TblDocumentos.StrSubCCosto as  SubCCosto" & vbCrLf

            Strsql += "From QryCartera" & vbCrLf
            Strsql += "Left Join TblGrupos On QryCartera.StrGrupo = TblGrupos.StridGrupo" & vbCrLf
            Strsql += "inner Join TblDocumentos on QryCartera.IntEmpresa = TblDocumentos.IntEmpresa And QryCartera.IntTransaccion = TblDocumentos.IntTransaccion" & vbCrLf
            Strsql += "And QryCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "Where QryCartera.IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And QryCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And QryCartera.IntPeriodo= " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And QryCartera.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
            Strsql += "And TblDocumentos.StrTercero = '" & PTercero & "'" & vbCrLf
            ''Strsql += "And IntDocumento = " & PDocumento & vbCrLf
            Strsql += "Order By QryCartera.IntEdadDoc" & vbCrLf
            Strsql += ", TblGrupos.IntPrioridad" & vbCrLf

        Else
            Strsql = "Select intcuota as Cuota" & vbCrLf
            Strsql += ",StrGrupo as Grupo" & vbCrLf
            Strsql += ",QryCartera.StrTipoCartera as TipoCartera" & vbCrLf
            Strsql += ",IntSaldoF as Saldo" & vbCrLf
            Strsql += ",TblGrupos.StrConcepto as Concepto" & vbCrLf
            Strsql += ",TblDocumentos.StrSucursal as Sucursal" & vbCrLf
            Strsql += ",TblDocumentos.StrCCosto as CCosto" & vbCrLf
            Strsql += ",TblDocumentos.StrSubCCosto as  SubCCosto" & vbCrLf
            Strsql += "From QryCartera" & vbCrLf
            Strsql += "Left Join TblGrupos On QryCartera.StrGrupo = TblGrupos.StridGrupo" & vbCrLf
            Strsql += "inner Join TblDocumentos on QryCartera.IntEmpresa = TblDocumentos.IntEmpresa And QryCartera.IntTransaccion = TblDocumentos.IntTransaccion" & vbCrLf
            Strsql += "And QryCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "Where QryCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And QryCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And QryCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And QryCartera.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
            Strsql += "And QryCartera.IntDocumento = " & PDocumento & vbCrLf
            Strsql += "Order By TblGrupos.IntPrioridad" & vbCrLf
        End If


        Try




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            Dim J As Integer
            Dim BolValidaFecha As Boolean = True

            J = 0


            For J = 0 To Lector.Rows.Count - 1


                Cuota = 1
                Grupo = "0"
                Saldo = 0
                Concepto = "0"
                Try
                    PDocumento = Lector.Rows(J)("Documento")
                Catch ex As Exception

                End Try
                Try
                    Cuota = Lector.Rows(J)("Cuota")
                Catch ex As Exception
                End Try
                Try
                    Grupo = Lector.Rows(J)("Grupo")
                Catch ex As Exception
                End Try
                Try
                    Concepto = Lector.Rows(J)("Concepto")
                Catch ex As Exception
                End Try
                Try
                    Sucursal = Lector.Rows(J)("Sucursal")
                Catch ex As Exception
                End Try

                Try
                    CCosto = Lector.Rows(J)("CCosto")
                Catch ex As Exception
                End Try
                Try
                    SubCCosto = Lector.Rows(J)("SubCCosto")
                Catch ex As Exception
                End Try
                Try
                    TipoCartera = Lector.Rows(J)("TipoCartera")
                Catch ex As Exception

                End Try
                If NaturalezaBanco = 2 Then
                    Concepto = Cl_FuncionesBD.GetClaseCampoString(Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, PDocumento, "StrClase"), "StrConcepto")
                    BolValidaFecha = False

                End If
                Try
                    Saldo = Lector.Rows(J)("Saldo")
                Catch ex As Exception
                End Try
                Dim ValorDes As Double
                If ChkDescuentoFinanciero.Checked = True Then
                    Dim DTDescuentoFin As DataTable
                    DTDescuentoFin = Cl_FuncionesBD.GetDocumentoDescuentoFin(PTransaccion, PDocumento, PFecha)
                    If DTDescuentoFin.Rows.Count > 0 Then
                        Dim ConceptoDesFin As String




                        For i = 0 To DTDescuentoFin.Rows.Count - 1

                            ValorDes = DTDescuentoFin.Rows(i)("Valor")
                            'Saldo = Saldo - ValorDes
                            'PValor = PValor - ValorDes
                            Try
                                ConceptoDesFin = DTDescuentoFin.Rows(i)("Cpto")
                            Catch ex As Exception
                                ConceptoDesFin = "0"
                            End Try

                            CreaDetallePago(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaBanco, ConceptoDesFin, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, ValorDes, Pstrdetalle)
                        Next


                    End If

                    BolValidaFecha = False
                End If


                '[739864] Se hace modificación para que tome el valor parcial ingresado en el pago.
                VPago = PValor

                If Lector.Rows.Count > 1 Then
                    VPago = Saldo
                End If

                If (PValor - VPagado) < Saldo And Lector.Rows.Count > 1 Then
                    VPago = (PValor - VPagado)
                End If

                CreaDetallePago(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaDetalle, Concepto, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, VPago, Pstrdetalle)
                VPagado = VPagado + VPago






            Next J
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

        'se valida que el proceso de mayor valor pagado solo se haga cuando es recibo de caja
        If Cl_FuncionesBD.GetTransaccionCampoByte(TblTrPago.TxtClave.Text, "IntTipoPago") = 1 Then
            VPago = PValor - VPagado
            Concepto = Cl_FuncionesBD.GetEmpresaCampoString("TblConceptoPagoMVPDef")
            CreaDetallePago(PTransaccion, PDocumento, PDocRef, PTercero, NaturalezaDetalle, Concepto, Sucursal, CCosto, SubCCosto, Cuota, Grupo, TipoCartera, VPago, Pstrdetalle)
        End If


    End Sub
    Private Sub CreaDetallePago(ByVal PTransaccion As String, ByVal PDocumento As Long, PDocRef As String, ByVal PTercero As String, ByVal PNaturaleza As Byte, ByVal PConcepto As String, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCCosto As String, ByVal PCuota As Integer, ByVal PGrupo As String, ByVal TipoCartera As String, ByVal PValor As Double, ByVal PstrDetalle As String)
        If PValor = 0 Then
            Exit Sub

        End If
        Dim CuentaPCGA As String
        Dim CuentaNIIF As String
        CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(PConcepto, "StrCuentaPCGA")
        CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(PConcepto, "StrCuentaNIIF")

        Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += ",'" & TblTrPago.TxtClave.Text & "'" & vbCrLf
        Strsql += "," & IntConsecutivo & vbCrLf
        Strsql += "," & Cl_FuncionesBD.GetDetallePagoIdRegistro(TblTrPago.TxtClave.Text, IntConsecutivo) & vbCrLf

        Strsql += ",'" & PTransaccion & "'" & vbCrLf
        Strsql += ",'" & PDocumento & "'" & vbCrLf
        Strsql += "," & PCuota & vbCrLf
        Strsql += ",'" & PGrupo & "'" & vbCrLf
        Strsql += ",'" & TipoCartera & "'" & vbCrLf
        Strsql += ",'" & PConcepto & "'" & vbCrLf
        Strsql += "," & PValor & vbCrLf
        Strsql += ",'" & PDocRef & "'" & vbCrLf
        Strsql += ",'" & PTercero & "'" & vbCrLf
        Strsql += "," & PNaturaleza & vbCrLf
        Strsql += ",'" & CuentaPCGA & "'" & vbCrLf
        Strsql += ",'" & CuentaNIIF & "'" & vbCrLf
        Strsql += ",'" & PSucursal & "'" & vbCrLf
        Strsql += ",'" & PCCosto & "'" & vbCrLf
        Strsql += ",'" & PSubCCosto & "'" & vbCrLf
        Strsql += ",'" & PstrDetalle & "'" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)


    End Sub

    Private Sub CmdProgPagos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdProgPagos.Click

        If Banco.TxtClave.Text = Nothing Then
            Cl_FuncionesForms.MensajeAdvertencia("El campo Banco no puede estar vacío.")
            Banco.Focus()
            Exit Sub
        End If


        Strsql = "Delete From TblRecaudos"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "INSERT INTO TblRecaudos(IntEmpresa,DatFecha,StrBanco,StrReferencia,IntTransaccion,IntValor,StrProcedencia, StrDetalle,StrParametroDoc,StrUsuarioEjecuta)" & vbCrLf
        ',StrMedios,IntNroOperacion,IntAutorizacion,IntCodigoEntidad,IntCodigoSucursal,IntSecuencia,StrCausalDev)"
        Strsql += "SELECT IntEmpresa,DatFecha,'" & Banco.TxtClave.Text & "',intDocumento,IntTransaccion,IntPago,'PP' , strDetalle, StrParametroDoc, StrUsuarioEjecuta" & vbCrLf
        Strsql += "From TblProgramacionPagos" & vbCrLf
        Strsql += "Where DatFecha = '" & DatFechaPago.EditValue & "'" & vbCrLf
        Strsql += "And IntPago <> 0" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        LeerDetalle(True)
    End Sub
End Class