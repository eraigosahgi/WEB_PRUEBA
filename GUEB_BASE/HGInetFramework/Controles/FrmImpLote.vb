Imports LibreriaGlobalHGInet
Imports FworkHgi
Imports HGIFe
Imports ConexionDatosHGInet
Imports System.Linq
Imports System.IO
Imports System.Threading

Public Class FrmImpLote
    Public Desde As Integer
    Public Hasta As Integer
    Public Estado As Boolean = False
    Public TipoFormato As Integer
    Public Destino As Integer
    Public Formato As Integer
    Public SolicitarImp As Boolean
    Public EnvAnexo As Boolean
    Public Ruta As String
    Public Cond1 As Boolean
    Public Cond2 As Boolean
    Public Transaccion As String
    Dim NumF As Byte = 0
    Public DocumentoG As ConexionDatosHGInet.TblDocumentos = New ConexionDatosHGInet.TblDocumentos()
    Public TransaccionG As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones()
    Public Reporte(NumF) As InformeDocumentosHgi
    Public SubReporteDetalleDoc(NumF) As SubInformeDetalleDoc
    Public SubReporteAnexo(NumF) As SubInformeCartera

    Public ImprimeAnexo(NumF) As Boolean
    Public Agrupa(NumF) As Boolean
    Public AgrupaDetalle(NumF) As Boolean
    Public AnexoSoloTr(NumF) As Boolean
    Public ActualizaVal(NumF) As Byte
    Public SeparaDoc(NumF) As Boolean
    Public IntFormato As Integer
    Public IntTipoFormato(NumF) As Integer
    Public GrupoDetalle(NumF) As Boolean
    Public FormatoCargado(NumF) As Boolean
    Public NroRegDocumentos(NumF) As Integer

    Public Contador As Integer


    ''' <summary>
    ''' Constructor por defecto
    ''' </summary>
    ''' <param name="pDesde"></param>
    ''' <param name="pHasta"></param>
    ''' <param name="pEstado"></param>
    ''' <remarks></remarks>
    Public Sub New(ByVal PTitulo As String, ByVal POpciones1 As Boolean, ByRef Cond1 As Boolean, ByRef TCond1 As String, ByRef Cond2 As Boolean, ByRef TCond2 As String, ByRef pDesde As Integer, ByRef pHasta As Integer, ByRef pEstado As Boolean, ByRef PTipoFormato1 As Integer, ByRef pDestino As Integer, ByRef pFormato As Integer, ByRef pSolicitarImp As Boolean, ByRef pRuta As String, ByRef Cond3 As Boolean, ByRef TCond3 As String, Optional ByVal pEnvAnexo As Boolean = False, Optional ByVal pTransaccion As String = "", Optional TipoVista As Integer = 0)
        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        LblTitulo.Text = PTitulo
        GrOpciones.Visible = POpciones1
        ChkOpcion1.Text = TCond1
        ChkOpcion1.Checked = Cond1

        ChkOpcion2.Text = TCond2
        ChkOpcion2.Checked = Cond2

        ChkOpcion3.Text = TCond3
        ChkOpcion3.Checked = Cond3

        ChkOpcion1.Visible = False
        If Len(TCond1) > 0 Then
            ChkOpcion1.Visible = True
        End If

        ChkOpcion2.Visible = False
        If Len(TCond2) > 0 Then
            ChkOpcion2.Visible = True
        End If

        ChkOpcion3.Visible = False
        If Len(TCond3) > 0 Then
            ChkOpcion3.Visible = True
        End If

        Desde = pDesde
        Hasta = pHasta
        SpinDesde.Value = Desde
        SpinHasta.Value = Hasta
        TipoFormato = PTipoFormato1
        Destino = pDestino
        Formato = pFormato
        SolicitarImp = pSolicitarImp
        EnvAnexo = pEnvAnexo
        Transaccion = pTransaccion
        Ruta = Dms.ObtenerCarpeta(pRuta, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento)

        'Valores por defecto
        Estado = False

        'Formato
        EstablecerFormatos()
        HgiCMFormato.EditValue = Formato
        'Destino
        Dim Ite As New DevExpress.XtraEditors.Controls.ImageComboBoxItem





        HgiDestino.Properties.Items.Clear()


        Ite = New DevExpress.XtraEditors.Controls.ImageComboBoxItem
        Ite.Description = "Vista Previa"
        Ite.ImageIndex = 0
        Ite.Value = 0
        HgiDestino.Properties.Items.Add(Ite)

        Ite = New DevExpress.XtraEditors.Controls.ImageComboBoxItem
        Ite.Description = "Impresión Directa"
        Ite.ImageIndex = 1
        Ite.Value = 1
        HgiDestino.Properties.Items.Add(Ite)


        Ite = New DevExpress.XtraEditors.Controls.ImageComboBoxItem
        Ite.Description = "Archivo PDF"
        Ite.ImageIndex = 2
        Ite.Value = 2
        HgiDestino.Properties.Items.Add(Ite)

        'Ite = New DevExpress.XtraEditors.Controls.ImageComboBoxItem
        'Ite.Description = "Archivo Imagen"
        'Ite.ImageIndex = 3
        'Ite.Value = 3
        'HgiDestino.Properties.Items.Add(Ite)


        Select Case TipoFormato
            Case 1, 2
                Ite = New DevExpress.XtraEditors.Controls.ImageComboBoxItem
                Ite.Description = "Mail"
                Ite.ImageIndex = 4
                Ite.Value = 4
                HgiDestino.Properties.Items.Add(Ite)

        End Select

        HgiDestino.SelectedIndex = 1
        HgiDestino.SelectedIndex = Destino
        'Ruta
        HgiTextRuta.Text = Ruta
        'FolderBrowserDialog1.RootFolde = Ruta
        Cond1 = Cond1
        ChkOpcion1.Checked = Cond1

        Cond2 = Cond2
        ChkOpcion2.Checked = Cond2

        Cond3 = Cond3
        ChkOpcion3.Checked = Cond3

        'Se cambia el tamaño del formulario cuando se llama desde documentos
        If TipoVista = 0 Then
            Me.Height = 290
            TblTransaccion.Visible = False
            TblTercero.Visible = False
            TblVendedor.Visible = False
            TblCiudad.Visible = False
            Intervalo.Visible = False
            Label2.Visible = False
            SpinDesde.Location = New Point(75, 65)
            SpinHasta.Location = New Point(255, 65)
            LabelControl1.Location = New Point(36, 65)
            LabelControl2.Location = New Point(217, 65)
            LabelControl2.Visible = True
            ChkOpcion1.Location = New Point(36, 94)
            ChkOpcion2.Location = New Point(36, 110)
            ChkOpcion3.Location = New Point(36, 126)
            GrOpciones.Location = New Point(14, 101)
            GbFiltros.Location = New Point(14, 34)
            Panel1.Location = New Point(6, 224)
            Panel1.Dock = DockStyle.Bottom
            Panel1.BorderStyle = BorderStyle.None
            LblTitulo.BorderStyle = BorderStyle.None
            LblTitulo.Dock = DockStyle.Top
            RgTipoRango.Visible = False
            BtnAceptar.ImageOptions.Image = Nothing
            BtnCancelar.ImageOptions.Image = Nothing
        Else
            TblTransaccion.CampoClave1 = "#ImpLote"
            TblTransaccion.TxtClave.Text = "0"
            TblTercero.TxtClave.Text = "*"
            TblVendedor.TxtClave.Text = "*"
            TblCiudad.TxtClave.Text = "*"
            Intervalo.OptIntervalo.SelectedIndex = 1
            Intervalo.Location = New Point(209, 157)
            HgiTextRuta.Text = pRuta
        End If
        ' TblTransaccion.Focus()

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Desde = 0
        Hasta = 0
        Estado = False
        Cond1 = False
        Cond2 = False
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Try
            If TblTransaccion.Visible = True Then
                Ruta = HgiTextRuta.Text
                Cl_VariablesGlobales.RutaDocumentos = Ruta

                If HgiCMFormato.Text = String.Empty Then
                    Cl_FuncionesForms.MensajeAdvierte("Seleccione el formato de impresión")
                    HgiCMFormato.Focus()
                    Exit Sub
                End If

                If TblTransaccion.TxtClave.Text = String.Empty Then
                    Cl_FuncionesForms.MensajeAdvierte("Debe ingresar la transacción.")
                    TblTransaccion.Focus()
                    Exit sub
                End If
            End If

            If HgiDestino.SelectedIndex = 2 Then
                If Not Cl_FuncionesArchivos.ValidarCarpeta(Ruta, False, "") Then
                    If Cl_FuncionesForms.MensajeInterrogacion("La Carpeta para la exportacion  no Existe o no Tiene Permisos de Acceso, Desea Crearla", False) = DialogResult.Yes Then
                        If Cl_FuncionesArchivos.CreaCarpeta(Ruta) Then
                        End If
                    Else
                        Exit Sub
                    End If
                End If
            End If


            'Validar que no sea mayor que la anterior
            If SpinDesde.Value > SpinHasta.Value Then
                Cl_FuncionesForms.MensajeAdvertencia("El rango de documentos no es válido")
                SpinDesde.Focus()
            Else
                If TblTransaccion.Visible = True Then
                    GenerarImpresion()
                    Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
                    Exit Sub
                End If

                Desde = SpinDesde.Value
                Hasta = SpinHasta.Value
                Estado = True
                Destino = HgiDestino.SelectedIndex
                Formato = HgiCMFormato.EditValue
                SolicitarImp = HgiCheckSolicitarImpresora.Checked
                Ruta = HgiTextRuta.Text
                Cond1 = ChkOpcion1.Checked
                Cond2 = ChkOpcion2.Checked
                EnvAnexo = chkEnviaAnexo.Checked

                Me.Close()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    ''' <summary>
    ''' Carga el combo de formatos con los formatos disponibles segun el tipo de documento
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub EstablecerFormatos()
        Dim CMDFOR As New Cl_EjecutarSQL
        Dim SQL As String
        SQL = "Select IntIdFormato as Formato,StrNombre as Nombre from TblFormatosNet " & vbCrLf
        Select Case TipoFormato
            Case 18, 2
                SQL += "where IntTipo in (18,2) " & vbCrLf
            Case 1, 20
                SQL += "where IntTipo in (1,20) " & vbCrLf
            Case Else
                SQL += "where IntTipo = " & TipoFormato & vbCrLf
        End Select


        HgiCMFormato.Properties.DisplayMember = "Formato"
        HgiCMFormato.Properties.ValueMember = "Formato"
        HgiCMFormato.Properties.DataSource = Nothing
        HgiCMFormato.Properties.DataSource = CMDFOR.SelectSql(SQL)
        HgiCMFormato.Properties.DropDownRows = CMDFOR.dt.Rows.Count
    End Sub


    Private Sub HgiCIDestino_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiDestino.SelectedIndexChanged
        Dim tipoTr As Integer = 0

        If TblTransaccion.Visible = True Then
            Transaccion = TblTransaccion.TxtClave.Text
        End If


        If Transaccion <> "" Then
            tipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntCausacion")
        End If

        'Cambiar controles segun destino
        Select Case HgiDestino.SelectedIndex
            Case 0
                HgiCheckSolicitarImpresora.Visible = False
                HgiBtnSolicitarRuta.Visible = False
                HgiTextRuta.Visible = False
                Label1.Visible = False
                chkEnviaAnexo.Visible = False
            Case 1
                HgiCheckSolicitarImpresora.Visible = False
                HgiBtnSolicitarRuta.Visible = False
                HgiTextRuta.Visible = False
                Label1.Visible = False
                chkEnviaAnexo.Visible = False
            Case 2
                'Se agrega esta opcion para generar los documentos con el nombre que se maneja en FacturaE
                'If Cl_FuncionesBD.GetEmpresaCampoInteger("IntEstadoFacturaE") <> 0 Then
                '	HgiCheckSolicitarImpresora.Visible = True
                '	HgiCheckSolicitarImpresora.Text = "Nombre FacturaE"
                '	HgiCheckSolicitarImpresora.ToolTip = "Genera los Archivos PDF con los Nombres de Factura Electrónica"
                'Else
                '	HgiCheckSolicitarImpresora.Visible = False
                'End If
                chkEnviaAnexo.Checked = False
                HgiBtnSolicitarRuta.Visible = True
                HgiTextRuta.Visible = True
                Label1.Visible = True
                chkEnviaAnexo.Visible = False

                If Not Cl_VariablesGlobales.FormaPpal.ActiveMdiChild.Name = "FrmDocumentosPos" Then
                    chkEnviaAnexo.Visible = True
                End If

                chkEnviaAnexo.Text = "Exporta Anexo"
                chkEnviaAnexo.SuperTip = Cl_Versiones.GetHgiSuperToolTip("Exporta los anexos que tengan adjuntos los documentos", "Exporta Anexo")
            Case 3, 4
                chkEnviaAnexo.Checked = False
                HgiCheckSolicitarImpresora.Visible = False
                HgiBtnSolicitarRuta.Visible = False
                HgiTextRuta.Visible = False
                Label1.Visible = False
                chkEnviaAnexo.Text = "Envia Anexo"
                chkEnviaAnexo.SuperTip = Cl_Versiones.GetHgiSuperToolTip("Si el documento tiene anexos, los envia adjunto en el correo", "Envia Anexo")

                If tipoTr = 1 Then
                    chkEnviaAnexo.Visible = True
                End If

                If tipoTr <> 1 Or Cl_VariablesGlobales.FormaPpal.ActiveMdiChild.Name = "FrmDocumentosPos" Then
                    chkEnviaAnexo.Visible = False
                End If
            Case Else

        End Select


    End Sub

    Private Sub HgiBtnSolicitarRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnSolicitarRuta.Click
        With FolderBrowserDialog1
            .SelectedPath = HgiTextRuta.Text
            .ShowDialog()
            HgiTextRuta.Text = .SelectedPath & "\"
        End With
    End Sub

    Public Function GenerarImpresion()

        Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
        Dim Strsql As String
        Dim StrSqlCondicion As String
        Dim DTDocumentos As DataTable
        Dim NumCopias As Integer
        Dim i As Integer

        'Valida la fecha
        Select Case True
            Case Intervalo.FechaI.Text < "1900-01-01"
                Cl_FuncionesForms.MensajeAdvierte("Fecha Inicial no esta bien formada")
                Intervalo.FechaI.Focus()
                Return False
            Case Intervalo.FechaF.Text < "1900-01-01"
                Cl_FuncionesForms.MensajeAdvierte("Fecha Final no esta bien formada")
                Intervalo.FechaF.Focus()
                Return False
            Case Intervalo.FechaF.Text < Intervalo.FechaI.Text
                Cl_FuncionesForms.MensajeAdvierte("Fecha Final no puede ser inferior a la fecha Inicial")
                Intervalo.FechaI.Focus()
                Return False
        End Select

        Strsql = "SELECT IntTransaccion AS Transaccion" & vbCrLf
        Strsql += ",TblDocumentos.IntDocumento AS Documento" & vbCrLf
        Strsql += ",TblDocumentos.StrTercero AS Tercero" & vbCrLf
        Strsql += ",TblDocumentos.DatFecha AS Fecha" & vbCrLf
        Strsql += ",TblTerceros.StrCiudad AS Ciudad" & vbCrLf
        Strsql += ",TblDocumentos.StrDVendedor AS Vendedor" & vbCrLf
        Strsql += "FROM TblDocumentos" & vbCrLf
        Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        StrSqlCondicion = "WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSqlCondicion += "AND TblDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf

        If TblTercero.TxtClave.Text <> "*" Then
            StrSqlCondicion += "AND TblDocumentos.StrTercero = '" & TblTercero.TxtClave.Text & "'" & vbCrLf
        End If

        If TblVendedor.TxtClave.Text <> "*" Then
            StrSqlCondicion += "AND TblDocumentos.StrDVendedor = '" & TblVendedor.TxtClave.Text & "'" & vbCrLf
        End If

        If TblCiudad.TxtClave.Text <> "*" And TblTercero.TxtClave.Text = "*" Then
            StrSqlCondicion += "AND TblTerceros.StrCiudad = '" & TblCiudad.TxtClave.Text & "'" & vbCrLf
        End If

        If RgTipoRango.SelectedIndex = 0 Then
            StrSqlCondicion += "And TblDocumentos.IntDocumento BETWEEN '" & SpinDesde.Text & "' And '" & SpinHasta.Text & "'" & vbCrLf
        Else
            Select Case Intervalo.OptIntervalo.SelectedIndex
                Case 0
                    StrSqlCondicion += "And TblDocumentos.DatFecha BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' And '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
                Case 1
                    StrSqlCondicion += "And TblDocumentos.DatFecha BETWEEN '" & Intervalo.FechaI.Text & "' And '" & Intervalo.FechaF.Text & "'" & vbCrLf
                Case 2
                    StrSqlCondicion += "And TblDocumentos.DatFecha = '" & Intervalo.FechaI.Text & "'" & vbCrLf
            End Select
        End If
        StrSqlCondicion += "AND TblDocumentos.IntDocumento NOT IN (SELECT IntDocumento FROM TblPendientes)" & vbCrLf
        Strsql += StrSqlCondicion

        DTDocumentos = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        If DTDocumentos.Rows.Count <= 0 Then
            Cl_FuncionesForms.MensajeAdvierte("No existen documentos para los filtros seleccionados.")
            Return False
        End If

        ' se valida el numero de copias del formato
        Try

            NumCopias = Cl_FuncionesBD.GetFormatoCampoInteger(HgiCMFormato.Text, "IntNrCopias")
        Catch ex As Exception
            NumCopias = 1
        End Try

        For i = 0 To NumCopias - 1
            ImprimirDocLote(0, DTDocumentos, False, StrSqlCondicion, chkEnviaAnexo.Checked)
        Next

        Return True
    End Function
    Public Sub ImprimirDocLote(ByVal NumRep As Byte, ByVal documentos As DataTable, ByVal PNomFacturaE As Boolean, ByVal PCondicion As String, Optional ByVal EnvAnexo As Boolean = False)
        Dim Informe As New Cl_Informes(Me)
        Dim i As Integer = 0
        Dim Ndoc As Integer = 0
        Dim SqlDoc(1) As String
        Dim SqlDetalleDoc(1) As String
        Dim SqlAnexoDoc(1) As String
        Dim Doc As Integer = 0
        Dim Anexos As DataTable
        Dim TransaccionFacturaE As Boolean

        Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", TblTransaccion.TxtClave.Text)
        Dim Documento As DataTable

        'convierte el DataTable al objeto
        TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

        'convierte el DataTable al objeto
        TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

        EstablecerFormatoImpresion(0, HgiCMFormato.Text, False)

        IntFormato = HgiCMFormato.Text

        Ndoc = documentos.Rows.Count

        'Se valida si la transaccion es tipo documento electronico
        If TransaccionG.IntTipoDocumentoElectronico <> 0 And TransaccionG.IntTipoDocumentoElectronico <> 6 Then
            If TransaccionG.IntEstadoFacturaE <> 0 Then
                TransaccionFacturaE = True

            End If
        ElseIf TransaccionFacturaE = True Then
            TransaccionFacturaE = False

        End If

        Try


            Array.Resize(SqlDoc, Ndoc)
            Array.Resize(SqlDetalleDoc, Ndoc)
            Array.Resize(SqlAnexoDoc, Ndoc)

            For i = 0 To Ndoc - 1
                Doc = documentos.Rows(i)("Documento")
                Documento = Cl_FuncionesBD.GetTabla("TblDocumentos", TblTransaccion.TxtClave.Text, Doc)

                'convierte el DataTable al objeto
                DocumentoG = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

                'Se llena la tabla con los anexos del documento actual
                Anexos = Cl_FuncionesBD.GetTabla("TblDocumentosAnexos", TblTransaccion.TxtClave.Text, Doc)

                ' Se valida el desitno selecionado  y si se tiene activa la alerta
                If TransaccionG.IntAlertaAnexos = 1 And (Destino = 0 Or Destino = 1) Then
                    ' Se valida si el documento actual tiene anexos
                    If Anexos.Rows.Count > 0 Then
                        Cl_Funciones.PararBarraProgreso()
                        'Si no se imprime el documento se pasa a la siguiete iteracion del ciclo
                        If MsgBox("El documento " & Doc & " contiene Anexos." & vbLf & "Esta seguro de imprimir el documento?", vbQuestion + vbYesNo) = vbNo Then
                            Continue For
                        End If
                    End If
                End If

                Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & " " & i & " de " & Ndoc
                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, False, False)
                If Cl_FuncionesBD.ValidaDocumento(TblTransaccion.TxtClave.Text, Doc) Then
                    Select Case TransaccionG.IntTipoDocumentoElectronico
                    'se valida si es documento soporte 
                        Case 7, 8
                            Dim Archivo As String = Cl_FuncionesBD.GetFacturaECampoString(DocumentoG.IntTransaccion, DocumentoG.IntDocumento, "StrRutaPdf")
                            'Se valida si trajo ruta de archivo
                            If IsNothing(Archivo) Then
                                Cl_FuncionesForms.MensajeInforma("Documento sin enviar a la Plataforma de Factura Electrónica")
                            Else
                                Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 0)
                            End If
                            'si es cualqueir otro tipo de documento
                        Case Else
                            SqlDoc(i) = Cl_FuncionesDoc.GetSqlDoc(DocumentoG, TransaccionG, DocumentoG.IntDocumento, True)
                            If IntTipoFormato(NumRep) = 20 Then

                                SqlDetalleDoc(i) = Cl_FuncionesFormatos.GetSqlDetDocEnsamble(DocumentoG.IntTransaccion, DocumentoG.IntDocumento, "", Agrupa(NumRep), IntFormato)
                            Else
                                SqlDetalleDoc(i) = Cl_FuncionesDoc.GetSqlDetalleDoc(DocumentoG, TransaccionG, "", Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep))
                            End If

                            If ImprimeAnexo(NumRep) Then
                                SqlAnexoDoc(i) = Cl_FuncionesDoc.GetSqlAnexoDoc(NumRep, HgiCMFormato.Text, DocumentoG, TransaccionG)
                            Else
                                SqlAnexoDoc(i) = ""
                            End If


                            If String.IsNullOrEmpty(Cl_FuncionesBD.GetDocumentoCampoString(TblTransaccion.TxtClave.Text, Doc, "StrFacturaECufe")) And TransaccionFacturaE = True Then
                                Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
                            ElseIf Cl_FuncionesBD.GetDocumentoCampoString(TblTransaccion.TxtClave.Text, Doc, "StrFacturaECufe") = "0" And TransaccionFacturaE = True Then
                                Cl_FuncionesForms.MensajeAdvertencia("Documento sin enviar a la Plataforma de Factura Electrónica")
                            End If
                    End Select
                    Cl_Funciones.PararBarraProgreso()

                Else
                    Cl_FuncionesForms.MensajeAdvertencia("El Documento " & Doc & " no existe")
                    Cl_Funciones.PararBarraProgreso()
                    Exit Sub
                End If
            Next i

            Cl_Funciones.PararBarraProgreso()
            Dim Envio As Integer
            Envio = Cl_FuncionesBD.GetCorreoEnvio
            Select Case TransaccionG.IntTipoDocumentoElectronico
                Case 7, 8
                Case Else
                    Informe.ImprimeDocumentoLote2SubReportes(SqlDoc, SqlDetalleDoc, SqlAnexoDoc, Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), TblTransaccion.TxtClave.Text, documentos.Rows(0)("Documento"), documentos.Rows(documentos.Rows.Count - 1)("Documento"), IntFormato, HgiDestino.EditValue, ImprimeAnexo(NumRep), Envio, Nothing, "1", PNomFacturaE, EnvAnexo, documentos)
                    Informe.FinalizaImpresionLote(HgiDestino.EditValue, Envio)
            End Select

            Dim StrSql As String
            StrSql = "Update TblDocumentos" & vbCrLf
            StrSql += "Set Impresiones = Impresiones + 1" & vbCrLf
            StrSql += "FROM TblDocumentos" & vbCrLf
            StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += PCondicion
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        Catch ex As Exception

        End Try
    End Sub
    Public Function EstablecerFormatoImpresion(ByVal NumRep As Byte, ByVal PIntFormato As Integer, ByVal FormatoDestinoRuta As Boolean) As Boolean






        Dim Pformato1 As Byte()
        Dim Pformato2 As Byte()
        Dim Pformato3 As Byte()
        Try


            Reporte(NumRep) = New InformeDocumentosHgi
            SubReporteDetalleDoc(NumRep) = New SubInformeDetalleDoc
            SubReporteAnexo(NumRep) = New SubInformeCartera


            Try


                If FormatoDestinoRuta Then
                    'Destino
                    Destino = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntDestino")

                End If

                'Nro de registros
                Try
                    NroRegDocumentos(0) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntNroRegistros")
                Catch ex As Exception
                    NroRegDocumentos(0) = 0
                End Try


                'Separa Doc
                SeparaDoc(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitSeparaDoc")

                Cl_VariablesGlobales.TipoAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntTipoCartera")

                ImprimeAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitImprimeCartera")
                AnexoSoloTr(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAnexoSoloTr")
                ActualizaVal(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntActualizaValores")
                Agrupa(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntAgrupa")
                AgrupaDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAgrupaDetalle")

                'Informe Ppal
                Pformato1 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato")
                'Subreporte Detalle
                Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato2")


                'Tipode formato
                IntTipoFormato(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntTipo")

                'Si se arma el datalle en el grupo
                GrupoDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitDetalleGrupo")


                'Crar memory strem a partir de array de bytes
                Dim Pstrem1 As New MemoryStream(Pformato1)
                Dim Pstrem2 As New MemoryStream(Pformato2)
                Reporte(NumRep).LoadLayout(Pstrem1)
                SubReporteDetalleDoc(NumRep).LoadLayout(Pstrem2)

                If ImprimeAnexo(NumRep) Then
                    'Subreporte Cartera
                    Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato1")
                    Dim Pstrem3 As New MemoryStream(Pformato3)
                    SubReporteAnexo(NumRep).LoadLayout(Pstrem3)
                End If

                'Try
                '    FormatoCargado(NumRep) = True
                '    trd(NumRep).Abort()
                'Catch ex As Exception

                'End Try


            Catch ex As ArgumentNullException
                FormatoCargado(NumRep) = True
            Catch ex As ThreadAbortException
                FormatoCargado(NumRep) = True
                'MsgBox("termine de cargar el formato")
            Catch ex As Exception
                'trd.Abort()
                'Cl_Funciones.PararBarraProgreso()
                Throw ex
            End Try
        Catch ex As Exception
            'Se valida si ya se hizo el proceso
            If Contador = 0 Then
                'se asigna 1 para indicar que ya se hizo el porceso
                Contador = 1
                If ex.Message = "Índice fuera de los límites de la matriz." Then
                    'se envia para agregar la cantidad de formatos que tiene la transaccion
                    RedimensionarFormatosTransaccion()
                    'se trata de repetir el proceso.
                    EstablecerFormatoImpresion(NumRep, PIntFormato, FormatoDestinoRuta)
                End If
            End If

            Throw ex
        End Try
    End Function
    Public Sub RedimensionarFormatosTransaccion()
        Try
            NumF = Cl_FuncionesBD.GetFormatosTransaccion(TblTransaccion.TxtClave.Text)

            ReDim Reporte(NumF)
            ReDim SubReporteDetalleDoc(NumF)
            ReDim SubReporteAnexo(NumF)
            ReDim ImprimeAnexo(NumF)
            ReDim AnexoSoloTr(NumF)
            ReDim Cl_VariablesGlobales.TipoAnexo(NumF)
            ReDim ActualizaVal(NumF)
            ReDim Agrupa(NumF)
            ReDim AgrupaDetalle(NumF)
            'ReDim Destino
            ReDim SeparaDoc(NumF)
            'ReDim SolicitarImp(NumF)
            ReDim IntTipoFormato(NumF)
            ReDim GrupoDetalle(NumF)
            'ReDim trd(NumF)
            ReDim FormatoCargado(NumF)
            ReDim NroRegDocumentos(NumF)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub TblTransaccion_CambiaCodigo(Sender As Object) Handles TblTransaccion.CambiaCodigo

        Dim Formato As String = Cl_FuncionesBD.GetTransaccionCampoLong(TblTransaccion.TxtClave.Text, "IntFormatoFactura")

        If TblTransaccion.TxtClave.Text = String.Empty Or TblTransaccion.TxtClave.Text = "*" Then
            Cl_FuncionesForms.MensajeAdvertencia("El campo transacción es obligatorio")
            TblTransaccion.Focus()
            Exit Sub
        End If

        'If Formato <> 0 Then
        '    HgiCMFormato.Text = Formato
        '    HgiCMFormato.DeselectAll()
        'End If

        SpinDesde.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text)
        SpinHasta.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text)
    End Sub

    Private Sub RgTipoRango_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgTipoRango.SelectedIndexChanged
        Dim doc As String = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text)
        If RgTipoRango.SelectedIndex = 0 Then
            Intervalo.Visible = False
            SpinDesde.Visible = True
            SpinHasta.Visible = True
            LabelControl1.Visible = True
            LabelControl2.Visible = True
            SpinDesde.Text = doc
            SpinHasta.Text = doc
        Else
            Intervalo.Visible = True
            SpinDesde.Visible = False
            SpinHasta.Visible = False
            LabelControl1.Visible = False
            LabelControl2.Visible = False
            SpinDesde.Text = 0
            SpinHasta.Text = 0
        End If

    End Sub
End Class