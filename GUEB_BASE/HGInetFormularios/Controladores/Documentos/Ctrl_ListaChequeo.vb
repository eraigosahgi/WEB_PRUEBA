Imports FworkHgi
Imports DevExpress.XtraEditors.Repository
Imports System.Threading
Imports System.IO
Imports HGIFe

Public Class Ctrl_ListaChequeo
    Private Forma As FrmListaChequeo
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    Public Reporte As InformeDocumentosHgi
    Public Destino As Integer
    Public SeparaDoc As Boolean
    Public IntTipoFormato As Integer
    Public SubReporteDetalleDoc As SubInformeDetalleDoc
    Public impresion As Integer = 0
    Public dt As DataTable = New DataTable()
    Public dtCasos As DataTable = New DataTable()
    Public PIntCaso As Integer = 0
    Public BolCerrado As Boolean

    Public Sub New(ByVal form As FrmListaChequeo)
        Forma = form
    End Sub

    Public Sub CargaGrid()
        Dim Detalle As DataTable = New DataTable()

        CargaEncabezado()

        Detalle = Cl_FuncionesBD.GetDetalleListaChequeo(Forma.Transaccion, Forma.Documento, Forma.Producto)

        If Detalle.Rows.Count > 0 Then
            Forma.ActualizarListaChequeo = True
        End If

        If Detalle.Rows.Count > 0 And Forma.MostrarFRM = True Then
            Forma.MostrarFRM = False
            Exit Sub
        ElseIf Detalle.Rows.Count = 0 Then
            Detalle = Cl_FuncionesBD.GetCaracteristicasXLinea(Forma.Producto)
        End If


        Forma.DgrListaChequeo.DataSource = Detalle
        Forma.MostrarFRM = True

        With Forma.DgrListaChequeo.GridView1
            .Columns("IntIdItem").Visible = False
            .Columns("IntIdItem").Width = 150
            'Se asigna el ComboBox a la grid
            .Columns("caracteristicas1").Width = 130
            .Columns("caracteristicas2").Width = 130
            .Columns("caracteristicas3").Width = 130
            .Columns("caracteristicas4").Width = 130
            .Columns("caracteristicas5").Width = 130
        End With

        HabilitaBotones()
    End Sub
    Public Sub CargaEncabezado()
        Try
            Dim td As DataTable = Cl_FuncionesBD.GetEncabezadoListaChequeo(Forma.Transaccion, Forma.Documento, Forma.Producto)
            If td.Rows.Count > 0 Then
                Forma.HgiGroup4.Text = td.Rows(0)("DescripcionLinea")
                Try
                    Forma.TxtNotas.Text = td.Rows(0)("Notas")
                Catch ex As Exception
                    Forma.TxtNotas.Text = ""
                End Try
                Try
                    Forma.TxtOtrasCarac.Text = td.Rows(0)("Descripcion")
                Catch ex As Exception
                    Forma.TxtOtrasCarac.Text = ""
                End Try
                Try
                    Forma.TxtReferencia.Text = td.Rows(0)("Referencia")
                Catch ex As Exception
                    Forma.TxtReferencia.Text = ""
                End Try
                Try
                    Forma.TxtReferencia2.Text = td.Rows(0)("Referencia1")
                Catch ex As Exception
                    Forma.TxtReferencia2.Text = ""
                End Try
                Try
                    Forma.linea = td.Rows(0)("CodigoLinea")
                Catch ex As Exception
                    Forma.linea = ""
                End Try

                Try
                    Forma.TblProdParametro1.TxtClave.Text = td.Rows(0)("Parametro1")
                Catch ex As Exception
                    Forma.TblProdParametro1.TxtClave.Text = "0"
                End Try

                If td.Rows(0)("CodigoLinea") = "02" Then
                    Forma.LblReferencia1.Text = "Num. Tapa"
                ElseIf td.Rows(0)("CodigoLinea") = "01" Then
                    Forma.LblReferencia1.Text = "Peso"
                End If

                Try
                    Forma.TblBodega.TxtClave.Text = td.Rows(0)("BodegaDes")
                Catch ex As Exception
                    Forma.TblBodega.TxtClave.Text = "0"
                End Try

                Try
                    Forma.TblTrasportador.TxtClave.Text = td.Rows(0)("Transportador")
                Catch ex As Exception
                    Forma.TblTrasportador.TxtClave.Text = "0"
                End Try
                Try
                    Forma.TxtContacto.Text = td.Rows(0)("Contacto")
                Catch ex As Exception
                    Forma.TxtContacto.Text = ""
                End Try
                Try
                    Forma.TxtNGuia.Text = td.Rows(0)("NGuia")
                Catch ex As Exception
                    Forma.TxtNGuia.Text = ""
                End Try
                Try
                    Forma.DatFecha.EditValue = td.Rows(0)("Fecha")
                Catch ex As Exception
                    Forma.DatFecha.EditValue = Nothing
                End Try


            End If
        Catch ex As Exception

        End Try

    End Sub




    Public Sub GrabarListaChequeo()

        Dim i As Integer = 0
        Dim dt As DataTable = Forma.DgrListaChequeo.DataSource
        Dim StrSql As String = ""

        Try

            If dt.Rows.Count = 0 Then
                Cl_FuncionesForms.MensajeAdvertencia("Se debe tener minimo un Item a evaluar")
            Else
                For i = 0 To dt.Rows.Count - 1

                    StrSql = "Insert Into TblDetalleListaChequeo(IntEmpresa,IntTransaccion,IntDocumento,StrProducto,StrLote" & vbCrLf
                    StrSql += ",StrTalla,StrColor,IntBodega,StrSerie,StrSerie1,IntItem,StrNotas,StrDescripcion,StrReferencia," & vbCrLf
                    StrSql += "StrReferencia1,StrPParametro1,StrCaracteristica1,StrCaracteristica2,StrCaracteristica3, " & vbCrLf
                    StrSql += "StrCaracteristica4,StrCaracteristica5,IntBodegaDes,StrTransportador,StrContacto,StrNGuia,DatFecha)" & vbCrLf
                    StrSql += " Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    StrSql += ",'" & Forma.Transaccion & "'" & vbCrLf
                    StrSql += "," & Forma.Documento & vbCrLf
                    StrSql += ",'" & Forma.Producto & "'" & vbCrLf
                    StrSql += ",'" & Forma.Lote & "'" & vbCrLf
                    StrSql += ",'" & Forma.Talla & "'" & vbCrLf
                    StrSql += ",'" & Forma.Color & "'" & vbCrLf
                    StrSql += ",'" & Forma.Bodega & "'" & vbCrLf
                    StrSql += ",'" & Forma.Serie & "'" & vbCrLf
                    StrSql += ",'" & Forma.Serie1 & "'" & vbCrLf
                    StrSql += ",'" & dt.Rows(i)("intIdItem").ToString() & "'" & vbCrLf
                    StrSql += ",'" & Forma.TxtNotas.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TxtOtrasCarac.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TxtReferencia.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TxtReferencia2.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TblProdParametro1.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",'" & dt.Rows(i)("caracteristicas1").ToString() & "'" & vbCrLf
                    StrSql += ",'" & dt.Rows(i)("caracteristicas2").ToString() & "'" & vbCrLf
                    StrSql += ",'" & dt.Rows(i)("caracteristicas3").ToString() & "'" & vbCrLf
                    StrSql += ",'" & dt.Rows(i)("caracteristicas4").ToString() & "'" & vbCrLf
                    StrSql += ",'" & dt.Rows(i)("caracteristicas5").ToString() & "'" & vbCrLf
                    StrSql += ",'" & Forma.TblBodega.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TblTrasportador.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TxtContacto.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.TxtNGuia.Text & "'" & vbCrLf
                    StrSql += ",'" & Forma.DatFecha.EditValue & "'" & vbCrLf

                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)

                Next
                Forma.ActualizarListaChequeo = True
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub EditarListaChequeo()
        Dim i As Integer = 0
        Dim dt As DataTable = Forma.DgrListaChequeo.DataSource
        Dim StrSql As String = ""

        'se valida si esta actualziando desde el boton finalizar para que solo tome los campos del traslado
        If Forma.CmdGrabar.Enabled = False Then

            Try

                StrSql = "UPDATE TblDetalleListaChequeo" & vbCrLf
                StrSql += "SEt StrTransportador = '" & Forma.TblTrasportador.TxtClave.Text & "'" & vbCrLf
                StrSql += ",IntBodegaDes = '" & Forma.TblBodega.TxtClave.Text & "'" & vbCrLf
                StrSql += ",StrContacto = '" & Forma.TxtContacto.Text & "'" & vbCrLf
                StrSql += ",StrNGuia = '" & Forma.TxtNGuia.Text & "'" & vbCrLf
                StrSql += ",DatFecha = '" & Forma.DatFecha.EditValue & "'" & vbCrLf
                StrSql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "AND IntTransaccion='" & Forma.Transaccion & "'" & vbCrLf
                StrSql += "AND IntDocumento=" & Forma.Documento & vbCrLf


                Cl_Funciones.EjecutaInstruccion(StrSql, 1)


            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Else

            Try
                For i = 0 To dt.Rows.Count - 1
                    StrSql = "UPDATE TblDetalleListaChequeo" & vbCrLf
                    StrSql += "SET StrNotas = '" & Forma.TxtNotas.Text & "'" & vbCrLf
                    StrSql += ",StrDescripcion = '" & Forma.TxtOtrasCarac.Text & "'" & vbCrLf
                    StrSql += ",StrReferencia = '" & Forma.TxtReferencia.Text & "'" & vbCrLf
                    StrSql += ",StrReferencia1 = '" & Forma.TxtReferencia2.Text & "'" & vbCrLf
                    StrSql += ",StrPParametro1 = '" & Forma.TblProdParametro1.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",StrCaracteristica1 = '" & dt.Rows(i)("caracteristicas1").ToString() & "'" & vbCrLf
                    StrSql += ",StrCaracteristica2 = '" & dt.Rows(i)("caracteristicas2").ToString() & "'" & vbCrLf
                    StrSql += ",StrCaracteristica3 = '" & dt.Rows(i)("caracteristicas3").ToString() & "'" & vbCrLf
                    StrSql += ",StrCaracteristica4 = '" & dt.Rows(i)("caracteristicas4").ToString() & "'" & vbCrLf
                    StrSql += ",StrCaracteristica5 = '" & dt.Rows(i)("caracteristicas5").ToString() & "'" & vbCrLf
                    StrSql += ",IntBodegaDes = '" & Forma.TblBodega.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",StrTransportador = '" & Forma.TblTrasportador.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",StrContacto = '" & Forma.TxtContacto.Text & "'" & vbCrLf
                    StrSql += ",StrNGuia = '" & Forma.TxtNGuia.Text & "'" & vbCrLf
                    StrSql += ",DatFecha = '" & Forma.DatFecha.EditValue & "'" & vbCrLf
                    StrSql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    StrSql += "AND IntTransaccion='" & Forma.Transaccion & "'" & vbCrLf
                    StrSql += "AND IntDocumento=" & Forma.Documento & vbCrLf
                    StrSql += "AND IntItem = '" & dt.Rows(i)("IntIdItem").ToString() & "'" & vbCrLf

                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                Next

            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try


        End If
    End Sub
    ''' <summary>
    ''' Imprime la lista de chequeo  con el formato que se tenga parametrizado.
    ''' </summary>
    ''' <param name="NumRep">Numero o docigo del formato </param>
    ''' <returns></returns>
    Public Function ImprimirDocumento(NumRep As Byte) As Boolean

        'Verificar que el formato este cargado si no esperar a que se carge
        Dim Informe As New Cl_Informes(Forma)
        Dim subreporte As New SubInformeCartera()
        Try
            If Cl_FuncionesBD.GetDocumentoCampoString(Forma.Transaccion, Forma.Documento, "StrObservaciones") <> Nothing Then
                Do While FormatoCargado = False
                Loop

                Try
                    Dim Rows As New ArrayList()
                    Dim j As Integer = 0
                    ' adicina los registros seleccionados a la lista.
                    For j = 0 To Forma.DgrListaChequeo.GridView1.SelectedRowsCount() - 1
                        If (Forma.DgrListaChequeo.GridView1.GetSelectedRows()(j) >= 0) Then
                            Rows.Add(Forma.DgrListaChequeo.GridView1.GetDataRow(Forma.DgrListaChequeo.GridView1.GetSelectedRows()(j)))
                        End If
                    Next

                    Informe.ImprimeDocumentoSubReporte1(GetSqlImprimeDocumento(), GetSqlDetalleLista(), "", Reporte, SubReporteDetalleDoc, subreporte, False, Destino, Forma.Transaccion, IntFormato, Rows)
                    ''Actualiza el estado del documento.
                    'If Forma.PActivaCampos Then
                    '    Cl_FuncionesBD.SetDocumentoCampoInteger(Forma.Transaccion, Forma.Documento, "IntEstado", 3)
                    'End If
                Catch ex As Exception
                    Throw ex
                End Try
                Return True
            Else
                Cl_FuncionesForms.MensajeCritico("El campo Observación del documento debe tener información.")
                Return False
            End If
        Catch ex As Exception
            Throw ex
            Return False
        End Try
    End Function
    Public Function GetSqlImprimeDocumento() As String
        Try
            Return Cl_FuncionesFormatos.GetSqlDocumentos(Forma.Transaccion, Forma.Documento, IntFormato)
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Function GetSqlDetalleLista() As String
        Return Cl_FuncionesFormatos.GetSqlListachequeo(Forma.Transaccion, Forma.Documento)
    End Function

    Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
        FormatoCargado = False
        trd = New Thread(AddressOf EstablecerFormatoImpresion)
        trd.CurrentCulture = Application.CurrentCulture.Clone
        trd.IsBackground = True
        trd.Start()
    End Sub
    Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


        'Dim IntFormato As Integer
        Dim Pformato As Byte()
        Dim Pformato2 As Byte()
        'Reporte = New XtraReport
        Reporte = New InformeDocumentosHgi
        SubReporteDetalleDoc = New SubInformeDetalleDoc()

        Try
            If FormatoDestinoRuta Then
                'Formato 
                If Forma.PActivaCampos = True Then
                    IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoTraslado")
                Else
                    IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoChequeo")
                End If



            End If

            If FormatoDestinoRuta Then
                'Destino
                Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
                'Separa Doc
                SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")


            End If

            'Informe Ppal
            Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
            Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato2")

            IntTipoFormato = 15





            'Crar memory strem a partir de array de bytes
            Dim Pstrem2 As New MemoryStream(Pformato2)
            SubReporteDetalleDoc.LoadLayout(Pstrem2)

            'Crar memory strem a partir de array de bytes
            Dim Pstrem1 As New MemoryStream(Pformato)
            Reporte.LoadLayout(Pstrem1)


            'Terminar hilo
            trd.Abort()
        Catch ex As ArgumentNullException
            FormatoCargado = True
        Catch ex As ThreadAbortException
            FormatoCargado = True

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub HabilitaBotones()

        If Forma.CmdGestion1.Tag = False Then
            impresion = Cl_FuncionesBD.GetDetalleListaChequeoCampoInteger(Forma.Transaccion, Forma.Documento, "Impresiones")
            If impresion > 0 Then
                Forma.CmdGrabar.Enabled = False
                Forma.CmdEliminar.Enabled = False
            End If
        End If


    End Sub
    ''' <summary>
    ''' actualiza las impresiones de la lista de cueque y los documentos sumandole 1
    ''' </summary>
    Public Sub ActualizaCampo()
        Dim StrSql As String = ""
        'actualiza 
        Try
            StrSql = "UPDATE TblDetalleListaChequeo SET Impresiones = " & impresion + 1 & vbCrLf
            StrSql += "WHERE IntTransaccion = '" & Forma.Transaccion & "'" & vbCrLf
            StrSql += "And IntDocumento = " & Forma.Documento & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        Catch ex As Exception

        End Try
        Try
            If Forma.FinalizaDocumento Then
                StrSql = "UPDATE TblDocumentos SET Impresiones = " & impresion + 1 & vbCrLf
                StrSql += "WHERE IntTransaccion = '" & Forma.Transaccion & "'" & vbCrLf
                StrSql += "And IntDocumento = " & Forma.Documento & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            End If

        Catch ex As Exception

        End Try

    End Sub

    Public Sub LeerEvento(ByVal Foco As Boolean)
        Try

            dtcasos = Cl_FuncionesBD.GetCasoDocumentos(Forma.Transaccion, Forma.Documento)

            With Forma
                .CboEnvio.DataBindings.Clear()

                With .CboEnvio
                    .DataBindings.Add("EditValue", dtCasos, "IntEnvioEmail")
                    .Properties.DisplayMember = "Descripcion"
                    .Properties.ValueMember = "Codigo"
                    .Properties.DataSource = Cl_Funciones.GetDatosFijos("EnvioEmail")
                    .Inicializa1()
                End With

            End With

            If dtCasos.Rows.Count > 0 Then
                PIntCaso = CInt(dtCasos.Rows(0)("IntIdEvento"))

                Forma.TblTipoC.TxtClave.Text = dtCasos.Rows(0)("StrTipoEvento")
                Forma.TblEstadoC.TxtClave.Text = dtCasos.Rows(0)("IntEstado")
                Forma.TblNivelC.TxtClave.Text = dtCasos.Rows(0)("IntNivel")


                Forma.CboEnvio.ItemIndex = dtCasos.Rows(0)("IntEnvioEmail")
                Forma.LblNumCaso.Text = "Caso Número: " & PIntCaso
                Forma.LblNumCaso.Visible = True

                BolCerrado = False
                If Cl_FuncionesBD.GetEstadoCampoString(Forma.TblEstadoC.TxtClave.Text, "IntEditar") = "0" Then
                    BolCerrado = True
                End If

                Forma.CmdActualizaCaso.Enabled = Not BolCerrado
                Forma.CmdNuevo.Enabled = Not BolCerrado
                Forma.CmdActualizar.Enabled = Not BolCerrado

                ''LeerDetEvento(True, CInt(dt.Rows(0)("IntIdEvento")))
            Else
                Forma.TblTipoC.TxtClave.Text = ""
                Forma.TblEstadoC.TxtClave.Text = ""
                Forma.TblNivelC.TxtClave.Text = ""
                ''Forma.TxtSintoma.Text = ""
                ' Forma.Solucion.Text = ""
                Forma.Group1Casos.Text = "Caso"
                Forma.LblNumCaso.Visible = False
                Forma.CboEnvio.ItemIndex = 0
                Forma.CmdActualizaCaso.Enabled = True
                Forma.CmdNuevo.Enabled = True
                Forma.CmdActualizar.Enabled = True
                ' LeerDetEvento(True, -1)
            End If


        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' crea una actividad
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub IniciaActividad()
        Try
            Forma.Detalle.Text = ""
            If Cl_FuncionesBD.ValidaCaso(PIntCaso) = False Then
                Exit Sub
            End If

            TomaCaso(PIntCaso)

            If Cl_FuncionesBD.GetDetalleEventosSinCerrar(PIntCaso) > 0 Then
                Cl_FuncionesForms.MensajeCritico("Evento con Actividades Pendientes")
                Exit Sub
            End If
            If Cl_FuncionesBD.GetEventoSinAtender1(PIntCaso) > 0 Then
                Cl_FuncionesForms.MensajeCritico("Evento Sin Atender")
                Exit Sub
            End If

            CreaDetalleEvento(PIntCaso, False)
            LeerDetEvento(True, PIntCaso)
            Forma.TblActividad.Focus()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' Actualiza el caso para que sea atendido
    ''' </summary>
    ''' <param name="PIntCaso">Codigo del caso</param>
    ''' <remarks></remarks>
    Private Sub TomaCaso(ByVal PIntCaso As Integer)

        Try
            If Cl_FuncionesBD.GetEventoSinAtender1(PIntCaso) Then
                Cl_FuncionesBD.TomaCaso(PIntCaso)
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Crea el detalle de los casos
    ''' </summary>
    ''' <param name="PIntCaso">codigo del caso</param>
    ''' <param name="PFinalizaAct">si se actualiza el caso</param>
    ''' <remarks></remarks>
    Private Sub CreaDetalleEvento(ByVal PIntCaso As Integer, PFinalizaAct As Boolean)

        Try
            Cl_FuncionesBD.CreaDetalleEvento(PIntCaso, PFinalizaAct, Forma.TblNivelC.TxtClave.Text, Forma.TblEstadoC.TxtClave.Text, Forma.TblTipoC.TxtClave.Text, "")
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' Obtiene las actividades del caso
    ''' </summary>
    ''' <param name="Foco">se ubica en la linea de la actividad</param>
    ''' <remarks></remarks>
    Public Sub LeerDetEvento(ByVal Foco As Boolean, ByVal PIntCaso As Integer)
        Try
            Dim StrCondicion As String = ""

            StrCondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And IntEvento = " & PIntCaso & vbCrLf

            Forma.DgrDetCasos.DataSource = Cl_FuncionesBD.LeerDetEvento(StrCondicion).Tables(0)
            With Forma.DgrDetCasos.GridView1
                .Columns("Detalle").Visible = False
                Forma.DgrDetCasos.SetOpcionesDocumento()
                Forma.DgrDetCasos.Formatogrid(False)
                .Columns("Fecha").Width = 130
                .Columns("FechaF").Width = 130
                .Columns("NivD").Width = 60
                .Columns("ActD").Width = 60
                .Columns("Tipo").Visible = False
                .Columns("Niv").Visible = False
                .Columns("Act").Visible = False
                .Columns("Est").Visible = False
                'Forma.DgrDetCasos.AltoAnchoGrid(610, 610, 9)
                .Columns("Caso").DisplayFormat.FormatString = "#"
                .Columns("Caso").Visible = False
                .Columns("Consecutivo").Visible = False
                .Columns("Fecha").DisplayFormat.FormatString = "G"
                .Columns("FechaF").DisplayFormat.FormatString = "G"
                .Columns("ActD").Caption = "Act"
                .Columns("EstD").Caption = "Est"
                .Columns("NivD").Caption = "Niv"
                .Columns("TipoD").Caption = "Tipo"
                '.BestFitColumns()
            End With

            If Foco = True Then
                Forma.DgrDetCasos.GridView1.FocusedColumn = Forma.DgrDetCasos.GridView1.Columns("Actividad")
                Forma.DgrDetCasos.GridView1.MoveLast()
                Forma.DgrDetCasos.Focus()

            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Graba la actividad
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FinalizaActividad()

        Dim IntConsecutivo As Integer
        Try
            With Forma.DgrDetCasos.GridView1
                IntConsecutivo = .GetRowCellDisplayText(.FocusedRowHandle, "Consecutivo")
            End With

            Cl_FuncionesBD.FinalizaActividad(PIntCaso, Forma.Detalle.Text, Forma.TblActividad.TxtClave.Text, IntConsecutivo, Forma.TblEnviar.TxtClave.Text)
            LeerDetEvento(True, PIntCaso)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub


    ''' <summary>
    ''' Actualiza los casos
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ActualizaCaso(ByVal PEscalamiento As Byte)
        Dim Sintoma As String
        Dim Solicita As String
        Dim Solucion As String
        Dim Ptercero As String

        Ptercero = Cl_FuncionesBD.GetDocumentoCampoString(Forma.Transaccion, Forma.Documento, "StrTercero")

        Try
            Dim IntAccion As Integer = 0
            If dtCasos.Rows(0)("IntAccion").ToString() <> "" Then
                IntAccion = CInt(dtCasos.Rows(0)("IntAccion").ToString())
            End If

            Try
                Sintoma = dtCasos.Rows(0)("StrDescripcion")
            Catch ex As Exception
                sintoma = ""
            End Try
            Try
                solicita = dtCasos.Rows(0)("StrSolicito")
            Catch ex As Exception
                solicita = ""
            End Try
            Try
                Solucion = dtCasos.Rows(0)("StrSolucion")
            Catch ex As Exception
                Solucion = ""
            End Try

            If Cl_FuncionesBD.ValidaCaso(PIntCaso) = False Then
                Exit Sub
            End If

            Cl_FuncionesBD.ValidacionesActualizaCaso(PIntCaso, PEscalamiento, Forma.TblEstadoC.TxtClave.Text, Solicita, Forma.TblNivelC.TxtClave.Text,
                                         Forma.TblTipoC.TxtClave.Text, Sintoma, dtCasos.Rows(0)("StrDiagnostico").ToString(), dtCasos.Rows(0)("StrArea").ToString(),
                                         dtCasos.Rows(0)("StrCausa").ToString(), dtCasos.Rows(0)("StrVersion").ToString(), Solucion, dtCasos.Rows(0)("DatFechaProy").ToString(), dtCasos.Rows(0)("DatFecha2").ToString(), "00:00:00", "00:00:00",
                                         CInt(dtCasos.Rows(0)("IntReqAccion")), IntAccion, CInt(dtCasos.Rows(0)("IntSatisfaccion")), Ptercero, Forma.Detalle.Text, Forma.TblEnviar.TxtClave.Text, Forma.TblActividad.TxtClave.Text,
                                                       "", "", "00:00:00", "0", 0, Forma.CboEnvio.EditValue)

            LeerEvento(True)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class
