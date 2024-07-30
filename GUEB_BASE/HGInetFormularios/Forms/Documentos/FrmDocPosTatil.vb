Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports System.Drawing
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports System.IO
Imports HGIFe

Public Class FrmDocPosTatil
    Inherits DevExpress.XtraEditors.XtraForm
    Public FuncionesBd As New Cl_FuncionesBD(Me)
    Public FuncionesPos As New CL_FuncionesPOS(Me)
    Public Informe As New Cl_Informes(Me)
    Public CtrlForma As Ctrl_DocPosTatil
    Public Ninforme As String
    Public ControlesActivar(5) As Cl_Versiones.ControlesHgi
    'Public turno1 As Integer = 0
    'Public idcaja As String = ""
    Dim plazoTercero As Integer = 0
    Public CambioValor As Boolean
    Public CreaDetalle As Boolean
    Dim e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
    Public Agrego As Boolean
    Public WithEvents FuncionesHardware As New Cl_FuncionesHardware(Cl_VariablesGlobales.PuertoBalanza)
    Delegate Sub DelegadoPuertoPos()
    Dim StrDatoPuerto As String
    Public Cargar As Boolean = True
    Public Transaccion As String = String.Empty
    Public Tercero As String = String.Empty
    Public Vendedor As String = String.Empty
    Public Bodega As String = String.Empty
    Public BGrupo As Boolean = False
    Public BRegresar As Boolean = False
    Public Permisos As CL_Permisos = New CL_Permisos()

    Public DocumentoG As TblDocumentos
    Public TransaccionG As TblTransacciones
    Public TransaccionFacturaE As Boolean
    Public Celda_Actual As String
    Dim cantidadImpresiones As Integer
    Dim EsUsuarioGestion As Boolean
	Public MesasUsuarioAsig As String = String.Empty
    Public PermitePagoPOS As Boolean = True
    Dim InactivoBtnDian As Boolean

    Public Sub New(ByVal PStrcaja As String, ByVal PIntTurno As Integer, Optional ByVal PStrTransaccion As String = "", Optional ByVal PDocumento As Integer = 0)
        'turno1 = pturno
        'idcaja = pidcaja
        InitializeComponent()
        CtrlForma = New Ctrl_DocPosTatil(Me)
        DocumentoG = New TblDocumentos()
        TransaccionG = New TblTransacciones()
        CtrlForma.StrCaja = PStrcaja
        CtrlForma.Intturno = PIntTurno
        Transaccion = PStrTransaccion
        CtrlForma.IntNumDocumento = PDocumento
        'GalleryControl1.Size = New Size(304, 390)
        CtrlForma.setGalleryOptions()

    End Sub



    Private Sub FrmPtoVenta_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FuncionesPos.RegistrarOperacionSalidaCaja(CtrlForma.StrCaja, CtrlForma.Intturno)
        Salir()


    End Sub

    Private Sub FrmCaja_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CtrlForma.LoadFormulario()
        If Cl_VariablesGlobales.ManejoMesas = False Then
            BtnTransaccion.Focus()
        Else
            BtnTransaccion.Visible = False
            HgiBoton1_Click(sender, e)
        End If

        TxtNeto.Width = 0
        FuncionesHardware.AbrirPuertoSerial()
        LblCaja.Text = "CAJA NRO: " & CtrlForma.StrCaja
        'Asigna el nombre del usuario que grabó el documento
        LblUsuario.Text = " USUARIO:  " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, TxtDocumento.Text, "StrUsuarioGra"), "strNombre")
        ValidaPermisos()
        DgrDetalle.eventoKeydown = False

    End Sub

#Region "Eventos Encabezado del Documento"

    Private Sub Transaccion_TeclaEnter(ByVal Sender As Object)
        Try
            TxtDocumento.Enabled = True
            CtrlForma.ValidaTransaccion()
            TxtDocumento.Focus()
            TxtDocumento.SelectAll()
            DgrDetalle.Enabled = True

        Catch
        End Try
    End Sub

    Private Sub Transaccion_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs)
        TxtDocumento.Enabled = False

    End Sub

#End Region

#Region "Eventos GridView-Detalle Documento"





    Private Sub GridView1_FocusedColumnChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
        CtrlForma.CambiaColumna(e)
    End Sub
    Private Sub GridView1_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs)
        Dim VRespuesta As Boolean = True
        Dim VValor As String
        Dim VCampo As String
        Dim VColumna As Integer
        Dim VTabla As String
        Try
            VValor = e.Value.ToString
            VColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            VCampo = DgrDetalle.GridView1.Columns(VColumna).FieldName
            VTabla = DgrDetalle.GridView1.Columns(VColumna).Tag
            VRespuesta = Cl_Funciones.ValidaRegistro(VTabla, VCampo, VValor, "", False, Cl_VariablesGlobales.BytPermiteDatoCeroDoc)
            If VValor = "*" Or VValor = "=" Then
                VRespuesta = True
            End If

            If VRespuesta = False Then
                e.Valid = False
            End If

        Catch ex As Exception
        End Try
    End Sub



#End Region

#Region "Eventos Botones"
    Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click
        Salir()
        Me.Close()

    End Sub

    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        Try
            CtrlForma.ImprimirDoc(0, "")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Try
            CtrlForma.Grabar(True, False)
            CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
            leerusuarioDocumento()
			If TransaccionG.IntPuntoVenta = 1 And TransaccionG.IntControlUVT > 0
				Dim Mensaje As String = String.Empty
				Dim Respuesta As Integer = 0
				Cl_FuncionesDoc.ValidaTopeUVT(TransaccionG.IntIdTransaccion, TxtDocumento.Text, Mensaje , Respuesta)

				If Respuesta = 1
					Cl_FuncionesForms.MensajeCritico(Mensaje)
				ElseIf Respuesta = 2
					Cl_FuncionesForms.MensajeCritico(Mensaje)
					CmdImprimir.Enabled = False
					CmdPago.Enabled = False
					PermitePagoPOS = False
				End If

				If Respuesta = 0 And PermitePagoPOS = False
					CmdImprimir.Enabled = True
					CmdPago.Enabled = True
					PermitePagoPOS = True
				End If

			End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar1.Click
        CtrlForma.Eliminar()
        CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
        CtrlForma.CmdDet.ds = New DataSet()
        DgrDetalle.DataSource = New DataTable()
        CtrlForma.LoadFormulario()
        GalleryControl1.Gallery.Groups(0).Items.Clear()
    End Sub


    Private Sub CmdRetiro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRetiro.Click
        CtrlForma.RetiroParcialCaja()
    End Sub

    Private Sub CmdCerrarCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCerrarCaja.Click
        CtrlForma.CierreCaja()
    End Sub

    Private Sub CmdEstadoCaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEstadoCaja1.Click
        CtrlForma.EstadoCaja()
    End Sub


    Private Sub CmdPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPago.Click
        Try
            If CmdGrabar.Enabled Then
                CtrlForma.Grabar(True, False)
                CtrlForma.PagoDocumento()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

#End Region





    Private Sub HgiText1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtDocumento.KeyDown
        Try
            If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
                ' CtrlForma.EstablecerFormato(0, True)
                Dim Doc As Double
                Doc = CType(TxtDocumento.Text, Long)
                If e.KeyCode = Keys.Down Then
                    Doc = Doc - 1
                    CambioValor = False
                End If
                If e.KeyCode = Keys.Up Then
                    Doc = Doc + 1
                    CambioValor = False
                End If
				If Not String.IsNullOrEmpty(MesasUsuarioAsig) 
					 If Not MesasUsuarioAsig.Contains(Doc) 
						Dim doc_temp As Double = Cl_FuncionesBD.GetPendienteDocumentoDouble(TxtDocumento.Text)
						If doc_temp <> 0
							Cl_FuncionesForms.MensajeCritico(String.Format("Mesa {0} no permitida",Doc))
							TxtDocumento.Text =	CtrlForma.IntNumDocumento
							TxtDocumento.Focus()
							Exit Sub
						End If
					End If
				End If
                TxtDocumento.Text = CType(Doc, String)
                CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, False)
                leerusuarioDocumento()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub HgiText1_TeclaEnter(ByVal Sender As Object) Handles TxtDocumento.TeclaEnter
        Try
            'se valida si el numero del documento esta en blanco para que no se ejecute ninguna accion
            If TxtDocumento.Text = "" Then
                TxtDocumento.Focus()
                Exit Sub
            End If

			If Not String.IsNullOrEmpty(MesasUsuarioAsig) 
					If Not MesasUsuarioAsig.Contains(CType(TxtDocumento.Text, String)) 
						Dim doc_temp As Double = Cl_FuncionesBD.GetPendienteDocumentoDouble(TxtDocumento.Text)
						If doc_temp <> 0
							Cl_FuncionesForms.MensajeCritico(String.Format("Mesa {0} no permitida",TxtDocumento.Text))
							TxtDocumento.Text =	CtrlForma.IntNumDocumento
							TxtDocumento.Focus()
							Exit Sub
						End If
					End If
			End If

            CtrlForma.EstablecerFormato(0, True)
            CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
            Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionG, DocumentoG, Transaccion, TxtDocumento.Text)

            leerusuarioDocumento()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetalle_AtualizaFila(sender As Object, e As RowObjectEventArgs) Handles DgrDetalle.ActualizaFila
        CtrlForma.ActualizaFila(e)
    End Sub

    Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        CtrlForma.CambiaColumna(e)
    End Sub

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try
            CtrlForma.CambiaFila()
			If TransaccionG.IntPuntoVenta = 1 And TransaccionG.IntControlUVT > 0
				Dim Mensaje As String = String.Empty
				Dim Respuesta As Integer = 0
				Cl_FuncionesDoc.ValidaTopeUVT(TransaccionG.IntIdTransaccion, TxtDocumento.Text, Mensaje , Respuesta)

				If Respuesta = 1
					Cl_FuncionesForms.MensajeCritico(Mensaje)
				ElseIf Respuesta = 2
					Cl_FuncionesForms.MensajeCritico(Mensaje)
					CmdImprimir.Enabled = False
					CmdPago.Enabled = False
					PermitePagoPOS = False
				End If

				If Respuesta = 0 And PermitePagoPOS = False
					CmdImprimir.Enabled = True
					CmdPago.Enabled = True
					PermitePagoPOS = True
				End If

			End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CtrlForma.GuardarDet1()
        With DgrDetalle.GridView1
            Try

                Dim Producto As String
                DgrDetalle.Refresh()
                With DgrDetalle.GridView1
                    Try
                        Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                    Catch ex As Exception
                        Producto = ""
                    End Try



                End With
                If Cl_VariablesGlobales.IntKardexAutomatico = 1 Then
                    Dim ProcesoInv As New CL_FuncionesInv()
                    ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 1, 0, 0, 0, Me.DatFecha.EditValue, Transaccion, Me.TxtDocumento.EditValue, 0, False)

                End If


            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
            'End If
        End With

    End Sub



    Private Sub DgrDetalle_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.TeclaFuncion
        CtrlForma.ValidaTecla(e)


    End Sub
    Public Sub ValidarGrid(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Byte = 0
        Dim PStrValor As String
        Dim Campo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try

            Respuesta = 0
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            Campo = DgrDetalle.GridView1.Columns(PintColumna).FieldName

            'si se realiza un cambio en las columnas, cambia la cantidad a cero
            If Campo.ToLower().Equals("producto") Or Campo.ToLower().Equals("bodega") Or Campo.ToLower().Equals("lote") Then

                With DgrDetalle.GridView1
                    .SetRowCellValue(.FocusedRowHandle, "Cantidad", 0)
                End With

            End If

            'si se realiza un cambio en la columna cantidad envía el valor que tenía para cálculo de inventario
            If Campo.ToLower().Equals("cantidad") Then
                With DgrDetalle.GridView1
                    Cl_FuncionesDoc.IntCantidadAnterior = .ActiveEditor.OldEditValue()
                End With
            End If

            Cl_FuncionesDoc.ValidaCampos(DgrDetalle, CtrlForma.StrTransaccion, TxtDocumento.Text, Tercero, "0", Bodega, DatFecha.EditValue, Campo, Respuesta, Mensaje, PStrValor, False, True, True, TxtPorDescuento.EditValue, TransaccionG, DocumentoG)
            If Respuesta = 1 Then
                With DgrDetalle.GridView1
                    .SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                End With
            End If
            If Respuesta = 2 Then
                e.ErrorText = Mensaje
                e.Valid = False


            End If
            DgrDetalle.ActualizoColumna = True
            CtrlForma.CalculaValores(CtrlForma.MBytManejaEnsamble)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub CmdAbrirCajon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAbrirCajon.Click
        Cl_FuncionesBD.AbrirCajon(False)
    End Sub

    ''' <summary>
    ''' Calcula fecha de vencimiento de acuerdo al plazo del tercero.
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <remarks></remarks>
    Private Sub FechaVence()
        Dim dias As Double
        Try
            dias = CType(plazoTercero, Double)
        Catch ex As Exception
            dias = 0
        End Try

    End Sub

    Private Sub DgrDetalle_Recalcula(ByVal sender As Object) Handles DgrDetalle.Recalcula
        CtrlForma.Recalcula(sender)
    End Sub

    Private Sub DgrDetalle_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles DgrDetalle.ValidateRow
        CtrlForma.CalculaValores(CtrlForma.MBytManejaEnsamble)
    End Sub
    Private Sub Salir()
        Try
            FuncionesHardware.CerrarPuertoSerial()
            FuncionesHardware = Nothing
        Catch ex As Exception

        End Try

        FuncionesPos.RegistrarOperacionSalidaCaja(CtrlForma.StrCaja, CtrlForma.Intturno)
        If TxtValor.EditValue = 0 Then
            If Cl_FuncionesBD.RegistrosDocumento(Transaccion, TxtDocumento.EditValue, Cl_VariablesGlobales.EmpresaActual) = 0 Then
                FuncionesBd.EliminaDocumento(Transaccion, TxtDocumento.EditValue, False)
            End If

        End If


    End Sub

    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
        Try
            CtrlForma.Grabar(False, False)
            If FuncionesBd.AnulaDocumento(Me, Transaccion, CDbl(TxtDocumento.Text), 1, True) Then
                CtrlForma.LeerDocumento(Transaccion, Val(TxtDocumento.Text), True)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Private Sub CmdRecaudos_Click(sender As Object, e As EventArgs) Handles CmdRecaudos.Click
        CtrlForma.Recaudos()
    End Sub

    Private Sub Dato_a_Textobx()
        Try
            escribir(StrDatoPuerto)
        Catch ex As Exception
        End Try

    End Sub
    Private Sub FuncionesHardware_RecibeDatoPuerto(sender As Object, e As EventArgs) Handles FuncionesHardware.RecibeDatoPuerto

        Try

            StrDatoPuerto = FuncionesHardware.LeerDato
            If DgrDetalle.SoloLecturaW = False Then
                escribir(StrDatoPuerto)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub escribir(ByVal Palabra As String)
        Dim Retorno As String
        Dim RetornoVal As Double
        Dim Lectura As Byte

        Try


            If Me.DgrDetalle.InvokeRequired Then
                Dim DelegadoTextBox As New DelegadoPuertoPos(AddressOf Dato_a_Textobx)
                Me.Invoke(DelegadoTextBox)
            Else
                If Cl_FuncionesTexto.BuscaCaracter(Palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoPesa) Then
                    Lectura = 1
                    Palabra = Cl_FuncionesTexto.ReemplazaCaracter(Palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoPesa, "")
                    Retorno = LTrim(RTrim(Palabra))

                Else
                    Lectura = 0
                    Palabra = Cl_FuncionesTexto.ReemplazaCaracter(Palabra, Cl_VariablesGlobales.PuertoBalanza.ComandoLector, "")
                    Retorno = LTrim(RTrim(Palabra))

                End If

                With DgrDetalle.GridView1
                    If .IsNewItemRow(.FocusedRowHandle) And Lectura = 0 Then
                        If Agrego = False Then
                            .AddNewRow()
                            Agrego = True
                        End If
                    End If
                    If Lectura = 1 Then
                        RetornoVal = CtrlForma.GintSignoCantidad * CDbl(Retorno) / Cl_VariablesGlobales.PuertoBalanza.FactorPuerto
                        'FuncionesHardware.EscribirPuertoSerial("S334" & vbCr)


                        .SetRowCellValue(.FocusedRowHandle, "Cantidad", RetornoVal)
                        System.Windows.Forms.SendKeys.Send("{ENTER}")
                    Else
                        .SetRowCellValue(.FocusedRowHandle, "Producto", Retorno)
                        e = New DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs(Retorno)
                        DgrDetalle.Validar(DgrDetalle.GridView1, e)
                        If DgrDetalle.Valido Then
                            System.Windows.Forms.SendKeys.Send("{ENTER}")
                            System.Windows.Forms.SendKeys.Send("{ENTER}")
                            Agrego = False
                            'StrDato = "S334" & vbCr
                            'FuncionesHardware.EscribirPuertoSerial1(StrDato)
                        Else
                            'Agrego = True
                            'StrDato = "S339" & vbCr

                            FuncionesHardware.EscribirPuertoSerial("S334" & vbCr)


                        End If
                    End If



                End With

            End If
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub

    Private Sub TxtPorDescuento_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtPorDescuento.KeyDown
        If e.KeyCode = Keys.F5 Then
            If CmdGrabar.Enabled Then
                RecalculaDescuento(True)
            End If

        End If
        If e.KeyCode = Keys.F6 Then
            If CmdGrabar.Enabled Then
                RecalculaValorDescuento()
            End If
        End If

    End Sub

    Private Sub RecalculaDescuento(PMensaje As Boolean)
        Dim Strsql As String
        Dim BolEjecuta As Boolean
        Try
            BolEjecuta = False
            If PMensaje Then
                If CtrlForma.GbytValidaDescuento = 0 Then
                    If MsgBox("Esta Seguro de Recalcular descuento a todos los productos", vbYesNo) = vbYes Then
                        BolEjecuta = True
                    End If
                Else
                    Cl_FuncionesForms.MensajeCritico("El Parametro 'Valida descuento' de la transacción, no Permite el recálculo del descuento")
                End If
            Else
                BolEjecuta = True
            End If
            If BolEjecuta Then
                Strsql = "Update TblDetalleDocumentos" & vbCrLf
                Strsql += "Set IntPorDescuento = " & TxtPorDescuento.EditValue & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And IntTransaccion = '" & Transaccion & "'" & vbCrLf
                Strsql += "And IntDocumento = " & Val(TxtDocumento.Text) & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                CtrlForma.LeerDocumento(Transaccion, TxtDocumento.EditValue, True)
                ActualizaDetalleDoc()
                CtrlForma.Grabar(False, False)
                CtrlForma.LeerDocumento(Transaccion, TxtDocumento.EditValue, True)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub RecalculaValorDescuento()
        Dim IntValor As Double
        Dim IntTotalDocumento As Double = DgTotal.Text
        Dim Pordescuento As Double


        Try
            IntValor = CDbl(InputBox("Valor Descuento", "HGInet", 0))
            If IntValor >= 0 Then
                If MsgBox("Esta Seguro de Recalcular El Valor Del Descuento", vbYesNo) = vbYes Then
                    Pordescuento = IntValor / IntTotalDocumento
                    TxtPorDescuento.Text = Pordescuento
                    RecalculaDescuento(False)
                End If
            Else
                Cl_FuncionesForms.MensajeCritico("Valor No Permitido")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ActualizaDetalleDoc()
        'CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Dim j As Integer
        For j = 0 To DgrDetalle.GridView1.RowCount - 1
            DgrDetalle.GridView1.FocusedRowHandle = j
            CtrlForma.CalculaValores(0)
            If Cl_FuncionesDoc.StrMensajeDescuento <> "" Then
                Cl_FuncionesForms.MensajeCriticoOk(Cl_FuncionesDoc.StrMensajeDescuento)
            End If
        Next


    End Sub
    Private Sub TblTransaccion_CambiaCodigo(Sender As Object)
        Try
            If Transaccion <> "" And Cargar = True Then
                Cargar = False
                TxtDocumento.Enabled = True
                CtrlForma.ValidaTransaccion()
                TxtDocumento.Focus()
                TxtDocumento.SelectAll()
                DgrDetalle.Enabled = True
                CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Private Sub TblTercero_CambiaCodigo(Sender As Object)
        CmdGrabar.Focus()
    End Sub

    Private Sub GalleryControl1_Gallery_ItemClick(sender As Object, e As DevExpress.XtraBars.Ribbon.GalleryItemClickEventArgs) Handles GalleryControl1.Gallery.ItemClick
        Dim i As Integer
        Dim MValor As String = ""
        Dim Pgrupo As Integer
        Dim Grupo As String = "*"
        ''se valida si grabar esta habilitado para  realziar el proceso de consulta de los items
        If CmdGrabar.Enabled Then

            If CreaDetalle = True Then
                Try
                    CtrlForma.registroTactil(e.Item.Description)
                    CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Else
                Try
                    Cl_Funciones.IniciarBarrarProgreso(" ... Cargando Productos ...", True, False)

                    If BGrupo = False Then
                        For i = 0 To CtrlForma.CmdLinea.ds.Tables("TB1").Rows.Count
                            If CtrlForma.CmdLinea.ds.Tables("TB1").Rows(i)("Descripcion") = e.Item.Caption Then
                                MValor = CtrlForma.CmdLinea.ds.Tables("TB1").Rows(i)("Linea")
                                Pgrupo = CtrlForma.CmdLinea.ds.Tables("TB1").Rows(i)("VerGrupo")
                                Exit For
                            End If
                        Next
                    Else
                        For i = 0 To CtrlForma.CmdGrupo.ds.Tables("TB1").Rows.Count
                            If CtrlForma.CmdGrupo.ds.Tables("TB1").Rows(i)("Descripcion") = e.Item.Caption Then
                                MValor = CtrlForma.CmdGrupo.ds.Tables("TB1").Rows(i)("Linea")
                                Grupo = CtrlForma.CmdGrupo.ds.Tables("TB1").Rows(i)("Grupo")
                                Exit For
                            End If
                        Next
                    End If

                    If Pgrupo = 1 And BGrupo = False Then
                        CtrlForma.CargarGrupos(MValor)
                        CreaDetalle = False
                        BGrupo = True
                        BRegresar = True
                    Else
                        CtrlForma.CargarProductos(MValor, Grupo)
                        CreaDetalle = True
                        'Valida ingreso por categoria o por Grupo
                        If BGrupo Then
                            BRegresar = False
                        Else
                            BRegresar = True
                        End If

                    End If

                    Cl_Funciones.PararBarraProgreso()
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            End If

        End If

    End Sub

    Private Sub CmdRegresar_Click(sender As Object, e As EventArgs) Handles CmdRegresar.Click
        If BRegresar = False Then
            CtrlForma.CargarPanel(CtrlForma.CmdGrupo.ds.Tables("TB1"))
            BRegresar = True
        Else
            CtrlForma.LeerCategorias()
            BGrupo = False
        End If

        CreaDetalle = False
    End Sub

    Private Sub HgiBoton1_Click(sender As Object, e As EventArgs) Handles BtnTransaccion.Click
        If Cl_VariablesGlobales.ManejoMesas = False Then
            Transaccion = Cl_Funciones.TeclaMaestro("TblTransacciones", "", "", "", 115, 0)
        End If

        LblTransaccion.Text = Cl_FuncionesBD.GetTransaccionCampoString(Transaccion, "StrDescripcion")
        Cargar = False
        TxtDocumento.Enabled = True
        CtrlForma.ValidaTransaccion()
        If CtrlForma.MBytPuntodeVenta <> 0 Then
            TxtDocumento.Focus()
            TxtDocumento.SelectAll()
            DgrDetalle.Enabled = True
            CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
        Else
            BtnTransaccion.Focus()
        End If

    End Sub

    Private Sub DgrDetalle_DoubleClick(sender As Object, e As EventArgs) Handles DgrDetalle.DoubleClick
        Dim Msg As String = String.Empty

        With DgrDetalle.GridView1
            If .GetSelectedCells.Length > 0 Then
                'se captura la cantidad de impresiones
                Try
                    cantidadImpresiones = .GetRowCellValue(.FocusedRowHandle, "Impresion")
                Catch ex As Exception
                    cantidadImpresiones = 0
                End Try
                'si la cantidad de impresiones es cero se puede eliminar de lo contrario no lo permitiria
                If cantidadImpresiones = 0 Then
                    Msg = " Esta seguro de Eliminar la Fila Seleccionada?"
                    If MessageBox.Show(Msg, "HGI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then

                        .DeleteSelectedRows()
                        .RefreshData()
                        CtrlForma.Grabar(False, True)
                        CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
                    End If
                Else
                    'se valida si es el usuario que tiene permisos de gestion que etsa realizando la funcion

                    If EsUsuarioGestion Then
                        Msg = " Esta seguro de Eliminar la Fila Seleccionada ? , esta ya fue enviada a comanda"
                        If MessageBox.Show(Msg, "HGI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then

                                .DeleteSelectedRows()
                                .RefreshData()
                                CtrlForma.Grabar(False, True)
                                CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
                            End If
                        Else

                            Cl_FuncionesForms.MensajeInforma("El Items ya fue enviado a comanda ")
                        End If
                    End If

                End If


        End With
    End Sub

    Public Sub TxtValorPar1_TeclaEnter()
        Dim respuesta As Boolean = False
        Dim valorOriginal As String = TxtValorPar1.Text
        Dim PorValor1 As Double
        Dim PValorPar1 As Double

        respuesta = Cl_FuncionesDoc.ValidarPorcentajeValor1(Transaccion, TxtSubTotal.Text, TxtValorPar1.Text)

        If respuesta Then
            PorValor1 = Cl_FuncionesBD.GetTransaccionCampoDouble(Transaccion, "IntPorValParametro1")
            Cl_FuncionesForms.MensajeCritico("El Valor ingresado sobrepasa el " & (PorValor1 * 100) & "% como porcentaje máximo permitido")
            PValorPar1 = TxtSubTotal.Text * PorValor1
            PValorPar1 = Math.Round(PValorPar1, Cl_VariablesGlobales.DecimalesValorAdmTot)
            TxtValorPar1.Text = PValorPar1
        End If
    End Sub

    Private Sub CmdComanda_Click(sender As Object, e As EventArgs) Handles CmdComanda.Click
        Try
            CtrlForma.EstablecerFormatosTransaccion(2, True)
            CtrlForma.EstablecerFormato(0, True)
            Cl_FuncionesForms.MensajeSatisfactorio("Se imprimió la Comanda satisfactoriamente")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
    End Sub

    Private Sub TxtValorPar1_TeclaEnter_1(Sender As Object) Handles TxtValorPar1.TeclaEnter
        CambioValor = True
        TxtValorPar1_TeclaEnter()
        CtrlForma.Grabar(False, True)
    End Sub

    Private Sub HgiPrefactura_Click(sender As Object, e As EventArgs) Handles HgiPrefactura.Click
        Try
            'se graba el documento
            CtrlForma.Grabar(True, False)

            If TransaccionG.IntFormato2 <> 0 Then
                CtrlForma.IntFormato = TransaccionG.IntFormato2

                CtrlForma.ImprimirDoc(0, "", 1, 1, True)
            Else
                Cl_FuncionesForms.MensajeInforma("La transacción no tiene configurado formato de prefactura")
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub BtnCrearCuenta_Click(sender As Object, e As EventArgs) Handles BtnCrearCuenta.Click
        Try
            'se valida que existan registros
            If CtrlForma.CmdDet.ds.Tables("TB1").Rows.Count > 0 Then
                Dim DtDocSeleccionados As DataTable = New DataTable
                Dim DocumentoNuevo As Long = 0
                DtDocSeleccionados = CtrlForma.CmdDet.ds.Tables("TB1").Select("Items = True").CopyToDataTable
                If CtrlForma.SepararCuenta(DtDocSeleccionados, DocumentoNuevo) Then
                    Cl_FuncionesForms.MensajeInforma("Se creo la nueva Factura Documento: " & DocumentoNuevo)
                End If
                LblNumDoc.Text = DocumentoNuevo
                Dim a As New Object
                HgiText1_TeclaEnter(a)
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub BtnCrearCuenta_GotFocus(sender As Object, e As EventArgs) Handles BtnCrearCuenta.GotFocus
        SendKeys.Send("{TAB}")
    End Sub

    Private Sub BtnTeclado1_Click(sender As Object, e As EventArgs) Handles BtnTeclado1.Click
        ColocarNumeroTeclado(1)
    End Sub
    Private Sub BtnTeclado2_Click(sender As Object, e As EventArgs) Handles BtnTeclado2.Click
        ColocarNumeroTeclado(2)
    End Sub
    Private Sub BtnTeclado3_Click(sender As Object, e As EventArgs) Handles BtnTeclado3.Click
        ColocarNumeroTeclado(3)
    End Sub

    Private Sub BtnTeclado4_Click(sender As Object, e As EventArgs) Handles BtnTeclado4.Click
        ColocarNumeroTeclado(4)
    End Sub
    Private Sub BtnTeclado5_Click(sender As Object, e As EventArgs) Handles BtnTeclado5.Click
        ColocarNumeroTeclado(5)
    End Sub
    Private Sub BtnTeclado6_Click(sender As Object, e As EventArgs) Handles BtnTeclado6.Click
        ColocarNumeroTeclado(6)
    End Sub
    Private Sub BtnTeclado7_Click(sender As Object, e As EventArgs) Handles BtnTeclado7.Click
        ColocarNumeroTeclado(7)
    End Sub
    Private Sub BtnTeclado8_Click(sender As Object, e As EventArgs) Handles BtnTeclado8.Click
        ColocarNumeroTeclado(8)
    End Sub
    Private Sub BtnTeclado9_Click(sender As Object, e As EventArgs) Handles BtnTeclado9.Click
        ColocarNumeroTeclado(9)
    End Sub
    Private Sub BtnTeclado0_Click(sender As Object, e As EventArgs) Handles BtnTeclado0.Click
        ColocarNumeroTeclado(0)
    End Sub

    Private Sub BtnTecladoBorrar_Click(sender As Object, e As EventArgs) Handles BtnTecladoBorrar.Click
        BorrarNumerosTeclado()
    End Sub

    Private Sub BtnBorrarParcial_Click(sender As Object, e As EventArgs) Handles BtnBorrarParcial.Click
        BorrarNumerosParcialTeclado()
    End Sub
    Public Sub ColocarNumeroTeclado(nuevo_calor As Integer)
        Try


            DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns(Celda_Actual)
            DgrDetalle.GridView1.ShowEditor()

            Dim valor_actual As Integer = DgrDetalle.GridView1.GetRowCellValue(DgrDetalle.GridView1.FocusedRowHandle, Celda_Actual)
            valor_actual = valor_actual & nuevo_calor
            DgrDetalle.GridView1.SetFocusedRowCellValue(Celda_Actual, valor_actual)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub BorrarNumerosTeclado()
        Try


            DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns(Celda_Actual)
            DgrDetalle.GridView1.ShowEditor()

            DgrDetalle.GridView1.SetFocusedRowCellValue(Celda_Actual, 0)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub BorrarNumerosParcialTeclado()
        Try


            DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns(Celda_Actual)
            DgrDetalle.GridView1.ShowEditor()

            Dim valor_actual As Integer = DgrDetalle.GridView1.GetRowCellValue(DgrDetalle.GridView1.FocusedRowHandle, Celda_Actual)
            valor_actual = valor_actual
            Dim valor_actual_string As String
            valor_actual_string = valor_actual
            valor_actual_string = valor_actual_string.Substring(0, valor_actual_string.Length() - 1)
            If valor_actual_string = String.Empty Then
                valor_actual_string = "0"
            End If
            valor_actual = Convert.ToInt32(valor_actual_string)
            DgrDetalle.GridView1.SetFocusedRowCellValue(Celda_Actual, valor_actual_string)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DgrDetalle_EditorKeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        Dim Msg As String = String.Empty

        Try
            'se valida si se presiono la tecla borrar

            If e.KeyCode = Keys.Delete And DgrDetalle.SoloLectura = False And DgrDetalle.SoloLecturaW = False Then
                'se valida si tiene permitido eliminar registros
                If CmdEliminar1.Enabled Then

                    With DgrDetalle.GridView1
                        If .GetSelectedCells.Length > 0 Then
                            'se captura la cantidad de impresiones
                            Try
                                cantidadImpresiones = .GetRowCellValue(.FocusedRowHandle, "Impresion")
                            Catch ex As Exception
                                cantidadImpresiones = 0
                            End Try
                            'si la cantidad de impresiones es cero se puede eliminar de lo contrario no lo permitiria
                            If cantidadImpresiones = 0 Then
                                'se envia true en la propiedad para que permita ingresar al veneto 
                                DgrDetalle.eventoKeydown = True
                                DgrDetalle.HgiGrid_EditorKeyDown1(sender, e)
                                DgrDetalle.eventoKeydown = False
                            Else
                                'se valida si es el usuario que tiene permisos de gestion que etsa realizando la funcion

                                If EsUsuarioGestion Then
                                    Msg = " Esta seguro de Eliminar la Fila Seleccionada ? , esta ya fue enviada a comanda"
                                    If MessageBox.Show(Msg, "HGI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then

                                        .DeleteSelectedRows()
                                        .RefreshData()
                                        CtrlForma.Grabar(False, True)
                                        CtrlForma.LeerDocumento(Transaccion, TxtDocumento.Text, True)
                                    End If
                                Else

                                    Cl_FuncionesForms.MensajeInforma("El Items ya fue enviado a comanda ")
                                End If
                            End If

                        End If
                    End With



                Else
                    Cl_FuncionesForms.MensajeInforma("No se tiene permitido eliminar registros")
                End If

            End If

        Catch ex As Exception

        End Try

    End Sub

    Sub leerusuarioDocumento()
        'Se asigna el nombre del usuario que grabó el documento
        Try
            LblUsuario.Text = " USUARIO:  " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, TxtDocumento.Text, "StrUsuarioGra"), "strNombre") 'Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, TxtDocumento.Text, "StrUsuarioGra")
        Catch ex As Exception
            LblUsuario.Text = " USUARIO:  " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, TxtDocumento.Text, "StrUsuarioGra"), "strNombre") 'Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, TxtDocumento.Text, "StrUsuarioGra")
        End Try

    End Sub

    ''' <summary>
    ''' Valida los permisos para validar si puede eliminar registros.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ValidaPermisos()

        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "40214")
        If CBool(Permisos.Gestion.Tag) = False Then
            EsUsuarioGestion = False
        Else
            EsUsuarioGestion = True
        End If


    End Sub

    Private Sub CmdDIAN_Click(sender As Object, e As EventArgs) Handles CmdDIAN.Click
        Dim error_envio As Boolean = False
        Try
            'se envia el documento a grabar antes de ser enviado
            If CtrlForma.Grabar(True, False) Then
                'se envia al proceso de envio a la Dian.
                Cl_FuncionesGenerales.EnvioDocumentoDian(TransaccionG, DocumentoG, error_envio)
            End If

        Catch ex As Exception
            If ex.Message.Equals("La conversión del tipo 'DBNull' en el tipo 'String' no es válida.") Then
                Cl_FuncionesForms.MensajeCritico("Documento no enviado.")
            Else
                Cl_FuncionesForms.MensajeCritico(ex.Message)
            End If
            error_envio = True
        End Try
        HgiText1_TeclaEnter(0)
    End Sub

    Private Sub TxtDocumento_EditValueChanged(sender As Object, e As EventArgs) Handles TxtDocumento.EditValueChanged
        CmdDIAN.Enabled = False
    End Sub
End Class