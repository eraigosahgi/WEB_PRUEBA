Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Repository


Public Class FrmListaChequeo

    Inherits DevExpress.XtraEditors.XtraForm
    Public linea As String = ""

#Region "Variables Básicas"

    Private CtrlForma As Ctrl_ListaChequeo = New Ctrl_ListaChequeo(Me)
    Dim FuncionesForms As Cl_FuncionesForms = New Cl_FuncionesForms(Me)
    Public Transaccion As String
    Public Documento As Integer
    Public Producto As String
    Public Lote As String
    Public Talla As String
    Public Color As String
    Public Bodega As String
    Public Serie As String
    Public Serie1 As String
    Public MostrarFRM As Boolean
	Public ActualizarListaChequeo As Boolean = False
	Public CmdGestion1 As FworkHgi.HgiBoton
    Public PActivaCampos As Boolean
    Public PTerminaProceso As Boolean
    Public FinalizaDocumento As Boolean = False

#End Region

    ''' <summary>
    ''' parametros para la lista de chequeo
    ''' </summary>
    ''' <param name="PTransaccion">codigo de la tranmsaccion</param>
    ''' <param name="PDocumento">número de documento</param>
    ''' <param name="PProducto">codigo del producto</param>
    ''' <param name="PLote">lote</param>
    ''' <param name="PTalla">talla</param>
    ''' <param name="PColor">color</param>
    ''' <param name="PBodega">bodega</param>
    ''' <param name="PSerie">serie</param>
    ''' <param name="PSerie1">serie 1</param>
    ''' <param name="Mostrar"></param>
    ''' <param name="ActivaCampos">si el documento se esta trasladando o terminando el proceso para activar los campos</param>
    Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Integer, ByVal PProducto As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByVal PBodega As String, ByVal PSerie As String, ByVal PSerie1 As String, ByVal Mostrar As Boolean, ByVal PGestion1 As FworkHgi.HgiBoton, ByVal ActivaCampos As Boolean, ByVal TerminaProceso As Boolean)
        InitializeComponent()
        Transaccion = PTransaccion
        Documento = PDocumento
        Producto = PProducto
        Lote = PLote
        Talla = PTalla
        Color = PColor
        Bodega = PBodega
        Serie = PSerie
        Serie1 = PSerie1
        MostrarFRM = Mostrar
        CmdGestion1 = PGestion1
        PActivaCampos = ActivaCampos
        PTerminaProceso = TerminaProceso
    End Sub

    Private Sub FrmInicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Permisos As CL_Permisos = New CL_Permisos()

        TblProdParametro1.titulo = Cl_VariablesGlobales.ProdParametro1
        MostrarCampos()
        CtrlForma.CargaGrid()
        '' If PTrasladar = True Then
        CtrlForma.LeerEvento(False)
            ''End If
            'Valida si el usuario tiene gestion en los documentos.
            Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10211")
                If CBool(Permisos.Gestion.Tag) = False Then
                    'Valida si el documento ya se imprimio
                    If Cl_FuncionesBD.GetDocumentoCampoInteger(Transaccion, Documento, "Impresiones") > 0 Then
                        CmdGrabar.Enabled = False
                        CmdEliminar.Enabled = False
                    End If
                End If
            Case 4
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "40211")
                If CBool(Permisos.Gestion.Tag) = False Then
                    If Cl_FuncionesBD.GetDocumentoCampoInteger(Transaccion, Documento, "Impresiones") > 0 Then
                        CmdGrabar.Enabled = False
                        CmdEliminar.Enabled = False
                    End If
                End If
        End Select

        If MostrarFRM = False Then
            Close()
        End If
    End Sub

    Private Sub CmdGrabar_Click(sender As Object, e As EventArgs) Handles CmdGrabar.Click
        Try
            If ActualizarListaChequeo = False Then
                CtrlForma.GrabarListaChequeo()
                Cl_FuncionesForms.MensajeSatisfactorio("Se grabo correctamente la lista")
            Else
                CtrlForma.EditarListaChequeo()
                Cl_FuncionesForms.MensajeSatisfactorio("Se actualizo correctamente la lista")
            End If


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdImprimir_Click(sender As Object, e As EventArgs) Handles CmdImprimir.Click
        Try
            If Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, Documento, "StrObservaciones") <> Nothing Then
                ActualizaconsecutivoDocumento()
                CtrlForma.ActualizaCampo()
                CtrlForma.EstablecerFormato(True)
                CtrlForma.ImprimirDocumento(0)
                Me.Close()
            Else
                Cl_FuncionesForms.MensajeCritico("El campo Observación del documento debe tener información.")
                Me.Close()
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub CmdEliminar_Click(sender As Object, e As EventArgs) Handles CmdEliminar.Click
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar la lista de chequeo", False) = DialogResult.No Then
            Exit Sub
        End If
        If Cl_FuncionesBD.EliminarListaChequeo(Transaccion, Documento) Then
            ActualizarListaChequeo = False
            Cl_FuncionesForms.MensajeSatisfactorio("Se Elimino correctamente la lista")
        End If

        CtrlForma.CargaGrid()
    End Sub

    Private Sub DgrListaChequeo_Personaliza(sender As Object, e As DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs) Handles DgrListaChequeo.PersonalizaCelda
        Dim Columna As Integer
        Dim Item As Integer
        Columna = e.Column.AbsoluteIndex
        Item = e.RowHandle

        If Columna > 1 And Item >= 0 Then

            Dim RepItem As New RepositoryItemLookUpEdit()
            Dim dt As DataTable = Cl_FuncionesBD.GetCaracteristicas(Columna - 1, Item + 1, linea)
            With RepItem

                .DataSource = dt
                .ValueMember = "Codigo"
                .DisplayMember = "Descripcion"
                .BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
                .DropDownRows = dt.Rows.Count
                .SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete
                .AutoSearchColumnIndex = 1
                Try
                    .ForceInitialize()
                    .PopulateColumns()

                    .Columns(0).Visible = False
                Catch ex As Exception

                End Try
            End With

            e.RepositoryItem = RepItem
        End If
	End Sub
	Private Sub MostrarCampos()
        TblBodega.Enabled = PActivaCampos
        TblTrasportador.Enabled = PActivaCampos
        TxtContacto.Enabled = PActivaCampos
        LblContacto.Enabled = PActivaCampos
        TxtNGuia.Enabled = PActivaCampos
        LblNGuia.Enabled = PActivaCampos
        DatFecha.Enabled = PActivaCampos
        LblFecha.Enabled = PActivaCampos
        LblNumCaso.Enabled = PActivaCampos
        Group1Casos.Enabled = PActivaCampos
        Group2Casos.Enabled = PActivaCampos
    End Sub

    Private Sub CmdNuevo_Click(sender As Object, e As EventArgs) Handles CmdNuevo.Click
        Try
            CtrlForma.IniciaActividad()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub DgrDet_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetCasos.CambiaFila
        Try
            With DgrDetCasos.GridView1
                TblActividad.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Act")
                Detalle.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Detalle")
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdActualizar_Click(sender As Object, e As EventArgs) Handles CmdActualizar.Click
        'crea la actividad del caso
        If Cl_FuncionesBD.GetDetalleEventosSinCerrar(CtrlForma.PIntCaso) > 0 Then
            Try
                CtrlForma.FinalizaActividad()
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try

            Try
                If CtrlForma.BolCerrado Then
                    Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
                Else
                    CtrlForma.ActualizaCaso(0)
                End If
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Else
            CtrlForma.ActualizaCaso(1)
        End If
        'Graba y actualiza la lista de chequeo
        Try
            If ActualizarListaChequeo = False Then
                CtrlForma.GrabarListaChequeo()
                Cl_FuncionesForms.MensajeSatisfactorio("Se grabo correctamente la lista")
            Else
                CtrlForma.EditarListaChequeo()
                Cl_FuncionesForms.MensajeSatisfactorio("Se actualizo correctamente la lista")
            End If


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        'realiza la impresion del documento
        If PTerminaProceso = False Then
            Try

                CtrlForma.EstablecerFormato(True)
                If CtrlForma.ImprimirDocumento(0) Then
                    FinalizaDocumento = True
                    CtrlForma.ActualizaCampo()
                End If
                Me.Close()
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Else
            Me.Close()
        End If

    End Sub

    ''' <summary>
    ''' Actualiza el concecutivo cuando tiene al imprimir
    ''' </summary>
    Public Sub ActualizaconsecutivoDocumento()
        Dim PDocumento As Long
        Dim DocAct As Long
        Dim docTmp As String = "-1"
        Dim StrSql As String
        Cl_VariablesGlobales.ActualizoConcecutivoListaChequeo = False
        'se valida si tiene concecutivo al imprimir
        If Cl_FuncionesBD.GetTransaccionCampoInteger(Transaccion, "IntActualizaConsecutivo") = 1 Then
            'se valida si el documento es temporal.
            If Cl_FuncionesBD.GetPendienteDocumento(Documento) Then
                'Almacena el documento temporal
                docTmp = Documento
                PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion) + 1

                If Cl_FuncionesBD.ValidaDocumento(Transaccion, PDocumento) Then
                    Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")

                    Exit Sub
                Else

                    'actualiza el documento temporal con el nuevo consecutivo
                    DocAct = Documento
                    StrSql = "UPDATE TblDocumentos Set IntDocumento = " & PDocumento & vbCrLf
                    StrSql += ",DatFechaGra  = '" & Now & "'" & vbCrLf
                    StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    StrSql += "AND IntTransaccion = '" & Transaccion & "'" & vbCrLf
                    StrSql += "And IntDocumento = " & DocAct & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)

                    'valida si genera documento auxiliar para cambiar el documnto
                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "intGenDocumento") = 1 Then
                        Dim TransaccionW As String
                        TransaccionW = Cl_FuncionesBD.GetTransaccionCampoString(Transaccion, "IntTransaccionGenDocumento")
                        StrSql = "UPDATE TblDocumentos SET IntDocumento = " & PDocumento & vbCrLf
                        StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                        StrSql += "AND IntTransaccion = '" & TransaccionW & "'" & vbCrLf
                        StrSql += "And IntDocumento = " & Transaccion & vbCrLf
                        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                    End If

                    'valida si la transaccion majena caso 
                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntCasos") = 1 Then
                        Cl_FuncionesBD.ActualziaConcecutivoDocumentoCaso(Transaccion, PDocumento, DocAct)
                    End If

                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntPuntoVenta") = 1 Then
                        Dim TransaccionPago As String
                        TransaccionPago = Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoReciboPago")
                        Cl_FuncionesBD.ActualizaDocumentoPagoPos(TransaccionPago, PDocumento, DocAct)
                    End If

                    Documento = PDocumento

                    Cl_VariablesGlobales.ActualizoConcecutivoListaChequeo = True


                End If

            End If
        End If




    End Sub

    Private Sub CmdImprimirTraslado_Click_1(sender As Object, e As EventArgs) Handles CmdImprimirTraslado.Click
        'se cambia el valor a verdadedro para que establesca el formado de traslado
        PActivaCampos = True
        CtrlForma.EstablecerFormato(True)
        If CtrlForma.ImprimirDocumento(0) Then
            CtrlForma.ActualizaCampo()
        End If
        Me.Close()
    End Sub
End Class