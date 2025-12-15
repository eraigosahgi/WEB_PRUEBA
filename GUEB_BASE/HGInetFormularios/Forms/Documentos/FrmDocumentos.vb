Option Explicit On
Imports FworkHgi
Imports HGInetControladores
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports System.Text
Imports System.Drawing
Imports LibreriaValidacionesHGInet
Imports System.IO
Imports HgiCrmPuntos.PuntosColombia
Imports HgiCrmPuntos.Enumerables
Imports LibreriaGlobalHGInet.Funciones
Imports System.Threading
Imports HGIFe
Imports ConexionDatosHGInet

Public Class FrmDocumentos
    Inherits DevExpress.XtraEditors.XtraForm
    Public FuncionesBd As New Cl_FuncionesBD(Me)
    Public Funciones As New Cl_Funciones(Me)
    Public Informe As New Cl_Informes(Me)
    Public CtrlForma As Ctrl_Documentos
    Public LectorDoc As BindingSource
    Public CmdDoc As Cl_EjecutarSQL
    Public Ninforme As String
    Public ControlesActivar(10) As Cl_Versiones.ControlesHgi
    Public PcamposTab0 As Integer
    Public PcamposTab1 As Integer
    Public PcamposTab2 As Integer
    Public Pcampo1Tab0 As Object
    Public Pcampo1Tab1a As Object
    Public Pcampo1Tab2 As Object
    Public LokProducto1 As New HgiLoockup
    Public CambioValor As Boolean
    Public CambioDescuentoFinanciero As Boolean
    Friend CCosto As Object
    'Public IntTipoFormato As Integer
    Dim e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
    Public Agrego As Boolean
    Public WithEvents FuncionesHardware As New Cl_FuncionesHardware(Cl_VariablesGlobales.PuertoBalanza)
    Public DocumentoG As ConexionDatosHGInet.TblDocumentos = New ConexionDatosHGInet.TblDocumentos()
    Public TransaccionG As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones()
    Public Permisos As CL_Permisos = New CL_Permisos()
    Delegate Sub DelegadoPuertoDoc()
    Dim StrDatoPuerto As String
    Dim POpcion As String
    Dim frm As Object = Nothing
    Public TransaccionFacturaE As Boolean
    Public ImprimiendoLote As Boolean = False
    Public TrdCalculavalores As Thread
    Public Shared Form1 As Form
    Public Shared Proceso As New Cl_FuncionesBD(Form1)
    Public Shared trdCargaSaldosPedidos As Thread = New Thread(DirectCast(Sub() Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, False), ThreadStart))
    Dim Control As BaseEdit
    Dim DxErrorProvider2 As New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Dim GeneroAlerta As Boolean
    Public PermitePagoPOS As Boolean = True
    Dim BolCerrarForm As Boolean
    Public Sub New()
        Me.Text = "Documentos"
        InitializeComponent()
        CtrlForma = New Ctrl_Documentos(Me)

    End Sub
    Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Me.Text = "Documentos"
        InitializeComponent()
        CtrlForma = New Ctrl_Documentos(Me, obj_variables_globales)
        DocumentoG.IntDocumento = PDocumento
        DocumentoG.IntTransaccion = PTransaccion

    End Sub

    Private Sub FrmDocumentos_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        BolCerrarForm = True
        Salir()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim Navegar As New HgiNavegar
        Try
            'Se asigna valor 0 a la variable de intentos de Puntos Colombia
            Ctrl_Documentos.NintentosPuntosColombia = 0
            'CtrlForma.StrSerie = Cl_VariablesGlobales.Serie
            'CtrlForma.StrSerie1 = Cl_VariablesGlobales.Serie1
            Cl_FuncionesForms.CentrarForma(Me)
            Cl_FuncionesForms.RecorreControlesForma(Me, False, 1, Navegar)
            CtrlForma.BolCuotas = False
            TxtDocumento.Text = DocumentoG.IntDocumento
            TblTransaccion.TxtClave.Text = DocumentoG.IntTransaccion
            LblTexto1.Text = ""
            TblTransaccion.Focus()
            Usuario.Text = Cl_VariablesGlobales.Usuario.Usuario


            ControlesActivar(0).pcontrol = Me.CmdGrabar
            ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
            ControlesActivar(1).pcontrol = Me.CmdImprimir
            ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir
            ControlesActivar(2).pcontrol = Me.CmdImprimirLote
            ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
            ControlesActivar(3).pcontrol = Me.CmdEliminar
            ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Eliminar
            ControlesActivar(4).pcontrol = Me.CmdAnular
            ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Anular

            ControlesActivar(5).pcontrol = Me.CmdGestion
            ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Gestion
            ControlesActivar(5).pOculta = True

            ControlesActivar(6).pcontrol = Me.CmdImportar
            ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Editar

            ControlesActivar(7).pcontrol = Me.CmdResumen
            ControlesActivar(7).popcion = Cl_Versiones.AccionFrm.Editar

            ControlesActivar(8).pcontrol = Me.CmdAjustar
            ControlesActivar(8).popcion = Cl_Versiones.AccionFrm.Editar

            ControlesActivar(9).pcontrol = Me.CmdPago
            ControlesActivar(9).popcion = Cl_Versiones.AccionFrm.Editar

            ControlesActivar(10).pcontrol = Me.CmdDIAN
            ControlesActivar(10).popcion = Cl_Versiones.AccionFrm.Editar

            Select Case Cl_VariablesGlobales.IdAplicativo
                Case 1
                    Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10211")
                Case 4
                    Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40211")
                Case Else
                    Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10211")

            End Select

            'Colores por defecto fondos
            PanelDocumento.Appearance.Options.UseBackColor = True
            PanelDocumento.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
            PanelDocumento.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

            PanelBotones.Appearance.Options.UseBackColor = True
            PanelBotones.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
            PanelBotones.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

            PanelTotal.Appearance.Options.UseBackColor = True
            PanelTotal.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
            PanelTotal.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

            PanelTotales1.Appearance.Options.UseBackColor = True
            PanelTotales1.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
            PanelTotales1.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2



            'CtrlForma.HabilitarCamposDocumento1(1, False)
            DgrDetalle.Dock = DockStyle.Fill
            DgrCuotas.Dock = DockStyle.Fill
            DgrDetalle.ListaValidacion = ({"Cantidad", "VrUnitario", "Sucursal", "CCosto", "SubCCosto", "Vendedor", "Tercero", "PDes", "VrDes"})
            DgrImagenes.ListaValidacion = ({"Archivo"})

            'LokProducto1 = Cl_Funciones.GetHgiLookup("TblProductos")
            'LokProducto1.ImmediatePopup = False
            'LokProducto1.ShowPopupShadow = True

            'MessageBox.Show(CmdGestion.Enabled)
            DatFecha.EditValue = Date.Now.Date
            Cl_FuncionesDoc.StrValidaSerie = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie")
            Cl_FuncionesDoc.StrValidaSerie1 = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie1")
            Cl_FuncionesDoc.StrValidaSerie2 = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie2")
            Cl_FuncionesDoc.StrValidaSerie3 = Cl_FuncionesBD.GetEmpresaCampoString("StrValidaSerie3")

            TxtAnoCartera.Text = Cl_VariablesGlobales.AgnoActual
            TxtPeriodoCartera.Text = Cl_VariablesGlobales.PeriodoActual

            TxtDocCostos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            TxtTrCostos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near

            FuncionesHardware.AbrirPuertoSerial()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try


    End Sub

    Private Sub FrmDocumentos_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        'CtrlForma.guardarDoc()
        'CtrlForma.GuardarDet()
    End Sub

    Public Sub TblTransaccion_CambiaCodigo(ByVal Sender As Object) Handles TblTransaccion.CambiaCodigo
        Try


            Dim Transacciones As String
            Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
            If Transacciones <> "NO" Then
                Cl_Versiones.ActivarOpcionesxTransaccion(ControlesActivar, TblTransaccion.TxtClave.Text)
            End If
            CtrlForma.HabilitarCamposDocumento(2, False, True)


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Public Sub transaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
        Try
            'Dim Transacciones As String
            'Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0)

            'If Transacciones <> "NO" Then
            'Cl_Versiones.ActivarOpcionesxTransaccion(ControlesActivar, TblTransaccion.TxtClave.Text)
            'End If
            'TxtDocumento.Enabled = True

            CtrlForma.MuestraCamposParametros()
            Dim documento As Boolean = True
            CtrlForma.ValidaTransaccion(documento)
            DgrDetalle.MDefecto()
            If documento = True Then
                TxtDocumento.Focus()
                TxtDocumento.SelectAll()
            Else
                Exit Sub
            End If


            ''Puntos Colombia
            If TransaccionG.IntManejaPuntos = 1 Then
                'se valida si el manejo de puntos es puntos colombia
                If Cl_VariablesGlobales.TipoPuntos = 2 Then
                    Ctrl_Documentos.TransaccionManejaPuntosColombia = 1
                Else
                    Ctrl_Documentos.TransaccionManejaPuntosColombia = 0
                End If
            End If

            Cl_VariablesGlobales.TipoTransaccion = TransaccionG.IntTipoDocumentoElectronico 'Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntTipoDocumentoElectronico")

            If TransaccionG.IntControlUVT <> 0 Then
                BtnConvertirDoc.Visible = True
                BtnConvertirDoc.Enabled = False
            Else
                BtnConvertirDoc.Visible = False
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetalle_AtualizaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles DgrDetalle.ActualizaFila
        Try
            CtrlForma.ActualizaFila(e)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        Try

            CtrlForma.CambiaColumna(e)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try
            CtrlForma.CambiaFila()

        Catch ex As Exception
            Throw New ApplicationException(ex.Message, ex.InnerException)
            'Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub ValidarGrid(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta1 As Byte = 0
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Dim Valida As Byte = CtrlForma.GbytValidaDescuento

        Try
            'Cl_FuncionesDoc.GStrTransaccion = TblTransaccion.TxtClave.Text
            'Cl_FuncionesDoc.GStrTercero = TblTercero.TxtClave.Text
            'Cl_FuncionesDoc.GStrBodega = TblBodega.TxtClave.Text
            'Cl_FuncionesDoc.GDatFecha = DatFecha.EditValue
            'Cl_FuncionesDoc.GPorDescuento = TxtPorDescuento.EditValue


            Respuesta1 = 0
            Try
                PStrValor = e.Value
            Catch ex As Exception
                PStrValor = Nothing
            End Try

            If PStrValor Is Nothing Then
                Exit Sub
            End If
            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = DgrDetalle.GridView1.Columns(PintColumna).FieldName
            'Cl_FuncionesDoc.ValidaCampos(DgrDetalle, Campo, Respuesta, Mensaje, PStrValor, False, True, True)


            If PstrCampo.ToLower().Equals("producto") Then
                Dim valor As String
                With DgrDetalle.GridView1
                    valor = .ActiveEditor.EditValue()
                End With
                Cl_FuncionesDoc.HabilitaPrecioUnitario(DgrDetalle, CtrlForma.IntValorUnitarioTr, valor)
                If TransaccionG.IntCampoProdDet = 2 Then
                    Dim Precio1 As Double
                    Precio1 = Cl_FuncionesBD.GetProductoPrecioProducto(valor, 1)
                    With DgrDetalle.GridView1
                        .SetRowCellValue(.FocusedRowHandle, "CampoProd", Precio1)
                    End With
                End If
            End If

            If CtrlForma.MintTipoTransaccion = 20 Then
                If PstrCampo.ToLower().Equals("producto") Or PstrCampo.ToLower().Equals("bodega") Or PstrCampo.ToLower().Equals("lote") Then
                    With DgrDetalle.GridView1
                        .SetRowCellValue(.FocusedRowHandle, "Cantidad", 0)
                    End With

                End If
            End If

            'si se realiza un cambio en la columna cantidad envía el valor que tenía para cálculo de inventario
            If PstrCampo.ToLower().Equals("cantidad") Then
                With DgrDetalle.GridView1
                    Cl_FuncionesDoc.IntCantidadAnterior = .ActiveEditor.OldEditValue()
                End With
            End If
            If TransaccionG.IntTipoDocumentoElectronico <> 6 Or PstrCampo.ToLower().Equals("lote") Then
                Cl_FuncionesDoc.ValidaCampos(DgrDetalle, CtrlForma.StrTransaccion, TxtDocumento.Text, TblTercero.TxtClave.Text, TblDependencia1.TxtClave.Text, TblBodega.TxtClave.Text, DatFecha.EditValue, PstrCampo, Respuesta1, Mensaje, PStrValor, True, True, True, TxtPorDescuento1.EditValue, TransaccionG, DocumentoG)

            End If


            TxtReferencia1.Text = DocumentoG.StrReferencia1
            TxtReferencia2.Text = DocumentoG.StrReferencia2
            If Respuesta1 = 1 Then
                With DgrDetalle.GridView1
                    .SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                End With
            End If
            'se valida la respuesta si es 1 alerta, 2 bloqueo 
            Select Case Respuesta1
                Case 1
                    'si es 1 se valida si ya antes genero la alerta para que haga la pausa si ya la genero no la genera nuevamente
                    If GeneroAlerta Then
                        GeneroAlerta = False
                    Else
                        e.ErrorText = Mensaje
                        e.Valid = False
                        GeneroAlerta = True
                    End If

                Case 2
                    e.ErrorText = Mensaje
                    e.Valid = False
            End Select
            DgrDetalle.Valido = e.Valid
            ' Ojo Se quita por caso 296396
            'If Respuesta1 = 0 Then
            'e.ErrorText = ""
            'e.Valid = True
            'End If
            DgrDetalle.ActualizoColumna = True
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Documento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtDocumento.KeyDown

        Try
            'se valida si el documento esta en blanco para que no se ejecute ningun proceso
            If TxtDocumento.Text = "" Then
                TxtDocumento.Focus()
                Exit Sub
            End If
            If e.Shift = True Then
                Select Case e.KeyCode
                    Case Keys.F11
                        If MsgBox("Esta Seguro de Recalcular El Costo de los productos", vbYesNo) = vbYes Then
                            CtrlForma.RecalCularCostoItems()
                        End If
                        Exit Sub
                End Select
            End If

            If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then

                Dim Doc As Double
                Doc = CType(TxtDocumento.EditValue, Long)
                'Doc = TxtDocumento.EditValue
                If e.KeyCode = Keys.Down Then
                    Doc = Doc - 1
                    CambioValor = False
                End If
                If e.KeyCode = Keys.Up Then
                    Doc = Doc + 1
                    CambioValor = False
                End If
                TxtDocumento.Text = CType(Doc, String)
                'TxtDocumento_EditValueChanged.EditValue = Doc
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False)
                'Valida si la transacción maneja Lista de chequeo
                If TransaccionG.IntManLista Then
                    CtrlForma.CambiaFila()
                End If
                ActivaTabTransaccon()
                CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
            End If

            Select Case e.KeyCode

                Case Keys.F6
                    Dim FrmValidacionDocumento As Form = Nothing
                    FrmValidacionDocumento = New FrmValidacionDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue)
                    FrmValidacionDocumento.ShowDialog()


                Case Keys.F7
                    CtrlForma.ProcesoGrabar(DocumentoG, TransaccionG)
                    Dim ruta As Boolean = False
                    frm = New FrmFacturaE(ruta, TblTransaccion.TxtClave.Text)
                    If ruta = True Then
                        frm.MdiParent = Cl_VariablesGlobales.FormaPpal
                        frm.Show()
                    End If


                    '            If Cl_FuncionesForms.MensajeOkCancelar("Está a punto de enviar  a la DIAN  los documentos pendientes por sincronizar.Desea Continuar  con el proceso? ") = Windows.Forms.DialogResult.OK Then
                    '	Select Case CtrlForma.FacturacionE()
                    '		Case "OK"
                    '			Cl_FuncionesForms.MensajeSatisfactorio("Se han sincronizado exitasamente los documentos.")
                    '		Case "sindatos"
                    '			Cl_FuncionesForms.MensajeSatisfactorio("No se encontraron documentos pendientes para sincronizar.")
                    '		Case "Error"
                    '			Cl_FuncionesForms.MensajeSatisfactorio("No se Sincronizaron algunos documentos.")
                    '	End Select

                    'End If
                Case Keys.F8
                    If TransaccionG.IntCargarF8 = 0 Then
                        Cl_FuncionesForms.MensajeCritico("No Esta Permitido Cargar un Documento")
                    Else
                        Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
                        'se valida si el documento ya fue sincronizado a la Dian
                        If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
                            'se valida si el boton de guardar esta activo
                            If CmdGrabar.Enabled Then
                                'se valida si  la transaccion maneja ensamble Para no realizar el proceso caso (639907)
                                'If TransaccionG.IntManEnsamble Then
                                '    'se valida si la transaccion de ensamble controla existencias para que no permita cargar el documento.
                                '    If Cl_FuncionesBD.GetTransaccionCampoInteger(TransaccionG.IntTrEnsamble, "IntControlExistencias") >= 2 Then
                                '        Cl_FuncionesForms.MensajeAdvierte("Las transacciones que manejan ensamble no se pueden cargar con F8")
                                '        Exit Sub
                                '    Else
                                '        CargarDocumento()
                                '    End If


                                'Else
                                '    CargarDocumento()
                                'End If

                                'Caso 664374 - 656345 Se cuenta con un control que si no tiene existencia los componentes elimina los componentes y el producto principal
                                CargarDocumento()

                            End If
                        Else
                            Cl_FuncionesForms.MensajeAdvierte("El documento ya esta sincronizado en la DIAN")
                        End If


                    End If
                Case Keys.F9
                    If CmdGrabar.Enabled And Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
                        CargarPedido()
                    End If
                Case Keys.F11
                    RegrabarDocumentos()

                Case Keys.F12
                    If CmdGrabar.Enabled Then
                        RecalculaVrUnitario()
                    End If
                Case Else

            End Select


            Try
                'Muestra la pestaña de Imagenes
                If TransaccionG.IntImagenes Then
                    HgiImagenes.PicFoto.Image = Nothing
                    TabEncabezado1.TabPages(3).PageVisible = True
                    HgiImagenes.CmdCargarImagen.Visible = False
                    HgiImagenes.CmdEliminarImagen.Visible = False
                    HgiImagenes.CmdVisualizarImagen.Visible = False
                    CtrlForma.GetImagenes()
                Else
                    TabEncabezado1.TabPages(3).PageVisible = False
                End If
            Catch ex As Exception

            End Try


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Public Sub leer(ByVal Sender As Object)
        Documento_TeclaEnter(Sender)
    End Sub

    Public Sub Documento_TeclaEnter(ByVal Sender As Object) Handles TxtDocumento.TeclaEnter
        Try
            'se valida si el numero del documento esta en blanco para que no se ejecute ninguna accion
            If TxtDocumento.Text = "" Then
                TxtDocumento.Focus()
                Exit Sub
            End If

            'Valida primero la configuración de la transacción
            CtrlForma.ValidaTransaccion(False)
            'Carga los datos del documento
            If TxtDocumento.Text = "" Then
                Exit Sub
            Else
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
            End If
            ActivaTabTransaccon()

            CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
            If Cl_VariablesGlobales.ValidaCupo > 0 And TransaccionG.IntTerceroDefecto.ToString() <> DocumentoG.StrTercero.ToString() Then
                Dim ValorPar As Double
                Dim Busq As Double
                ValorPar = Cl_FuncionesBD.ValidaTerceroCupoCartera(DocumentoG.StrTercero, DocumentoG.IntTransaccion, DocumentoG.DatFecha, True, DocumentoG.IntVinculado, True)
                If ValorPar > Busq Then
                    Dim resultado As Respuesta
                    Dim repuesta As List(Of String) = New List(Of String)()
                    repuesta.Add("10")
                    resultado = Cl_FuncionesGenerales.ObtenerMensajeRespuesta(repuesta)
                    Cl_FuncionesForms.MensajeCritico(resultado.Mensaje)
                    If ValorPar = 2 Then 'Cl_VariablesGlobales.ValidaCupo
                        CmdImprimir.Enabled = False
                        CmdImprimirLote.Enabled = False
                        CmdDIAN.Enabled = False
                        CmdPago.Enabled = False
                    End If

                    'ValidacionGrabar(resultado)
                    'CtrlForma.ProcesoGrabar(DocumentoG, TransaccionG)
                End If
            End If



            'Se coloca esta validación aqui ya que si el documento viene con datos
            'No se hace la validacion de puntos colombia porque esta validacion solo estaba en la tecla enter del tercero.
            Dim controlador As New Ctrl_PuntosColombia
            'Si el tercero en puntos colombia ya fue consultado, entonces no se consulta nuevamente
            Cl_VariablesGlobales.TerceroActual = TblTercero.TxtClave.Text
            If Ctrl_Documentos.TerceroPuntosColombia <> controlador.ObtenerTerceroPC(TblTercero.TxtClave.Text) Then
                Ctrl_Documentos.TerceroPuntosColombia = String.Empty
            End If
            ValidaterceroPuntosColombia(False) 'Se coloca en false la variable para que no notifique si tiene o no puntos colombia
            'se reinica la variabel cuando cambia de documento
            CambioDescuentoFinanciero = False

            If TransaccionG.IntPuntoVenta = 1 And TransaccionG.IntControlUVT > 0 Then
                Dim Mensaje As String = String.Empty
                Dim Respuesta As Integer = 0
                Cl_FuncionesDoc.ValidaTopeUVT(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, Mensaje, Respuesta)

                Select Case Respuesta
                    Case 0
                        BtnConvertirDoc.Enabled = False
                    Case 1
                        Cl_FuncionesForms.MensajeCritico(Mensaje)
                        BtnConvertirDoc.Enabled = True
                    Case 2
                        Cl_FuncionesForms.MensajeCritico(Mensaje)
                        CmdImprimir.Enabled = False
                        CmdPago.Enabled = False
                        PermitePagoPOS = False
                        BtnConvertirDoc.Enabled = True
                End Select

                If Respuesta = 0 And PermitePagoPOS = False Then
                    CmdImprimir.Enabled = True
                    PermitePagoPOS = True
                End If

            End If

            If BtnConvertirDoc.Enabled = True And CmdGrabar.Enabled = False Then
                BtnConvertirDoc.Enabled = False
            End If

            '[715731]
            habilitaAnexos(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento)

            If TransaccionG.IntCostoXEtapas = 2 And CmdGrabar.Enabled Then
                GbLiqCostos.Enabled = True
            Else
                GbLiqCostos.Enabled = False
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub Tercero_Cambia(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTercero.Cambia
        TblDependencia1.TxtClave.Text = "0"
        'se asigna el tercero a la variable global
        Cl_VariablesGlobales.StrTerceroDocumento = TblTercero.TxtClave.Text
        TblDependencia1.CampoClave1 = TblTercero.TxtClave.Text
        'CtrlForma.MuestraTexto()
        Cl_VariablesGlobales.TerceroActual = TblTercero.TxtClave.Text
        'CargaVinculados()

    End Sub

    Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles TblTercero.TeclaEnter
        Dim tab As DevExpress.XtraTab.XtraTabPage
        Try
            'Se valida si el tercero esta inactivo para inhabilitar los botones [704689]
            If Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntTEstado") = 0 Then
                'Se inhabilitan las pestañas del encabezado y los botones  
                PanelBotones.Enabled = False
                For Each tab In TabEncabezado1.TabPages(0).TabControl.Controls
                    If tab.Name <> "Datos1A" Then
                        tab.PageEnabled = False
                    End If
                Next
                Exit Sub
            Else
                PanelBotones.Enabled = True
                For Each tab In TabEncabezado1.TabPages(0).TabControl.Controls
                    tab.PageEnabled = True
                Next
            End If

            If Cl_FuncionesBD.GetTerceroCampoByte(TblTercero.TxtClave.Text, "IntActualizaNombre") = 1 Then

                Dim MstrNombre As String
                MstrNombre = InputBox("Nombre del Tercero", "HGInet", Cl_FuncionesBD.GetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre"))
                Cl_FuncionesBD.SetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre", MstrNombre)
                TblTercero.CboDatos.Text = MstrNombre
            End If
            CargaVinculados()

            If CtrlForma.MbytVendedorUsr1 = 1 Then
                TblVendedor.TxtClave.Text = Cl_VariablesGlobales.Usuario.Vendedor
            Else


                TblVendedor.TxtClave.Text = Cl_FuncionesBD.GetTerceroVendedor(TblTercero.TxtClave.Text)
                TblVendedor.TxtClave.SelectAll()
            End If

            ' Carga el plazo y el porcentaje de desc del maestro de terceros en el desc. financiero si IntPlazoDesFinanciero = 1
            If TransaccionG.IntPlazoDesFinanciero = 0 Then
                Select Case CtrlForma.MBytPlazoDoc1
                    Case 0, 1
                        TxtPlazo.Text = Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntPlazo")
                        FechaVence()
                    Case 2
                        TxtPlazo.Text = 0
                    Case Else
                        TxtPlazo.Text = 0
                End Select

                If CtrlForma.GBytDescuento = 1 Then
                    TxtPorDescuento1.Text = Cl_FuncionesBD.GetTerceroCampoDouble(TblTercero.TxtClave.Text, "IntDescuento")
                End If

            Else

                CambioDescuentoFinanciero = False
                TxtPorDescuento1.Text = 0
                TxtPlazo.Text = 0
                FechaVence()
            End If



            If TransaccionG.IntObservacionTercero = 1 Then
                Observaciones.EditValue = Cl_FuncionesBD.GetTerceroCampoString(TblTercero.TxtClave.Text, "StrOtrosDatos")
            End If

            If CboPedido.Enabled = True Then
                If Len(TblTercero.TxtClave.Text) > 0 Then
                    CtrlForma.CargarCboPedido()
                End If
            End If
            CtrlForma.GetImagenes()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        Try

            CtrlForma.ImprimirDoc(0, "")
            CtrlForma.EstablecerFormatosTransaccion(2)
            CtrlForma.CargaConsecutivo(1)
            'ojo Vuelve a llamar el documento para aplicar los permisos
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub TxtCuotas_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.TabEncabezado1.SelectedTabPage = Me.TabEncabezado1.TabPages.Item(1)
    End Sub

    'Private Sub xVence_TeclaEnter(ByVal Sender As Object) Handles DatVence.TeclaEnter
    '    Try
    '        TxtPlazo1.Text = DateDiff(DateInterval.Day, DatFecha.DateTime.Date, DatVence.DateTime.Date)
    '    Catch ex As Exception

    '    End Try

    'End Sub

    Private Sub TxtPlazo_TeclaEnter(ByVal Sender As Object) Handles TxtPlazo.TeclaEnter
        FechaVence()

    End Sub

    Private Sub DgrCuotas_Guardar(ByVal sender As Object) Handles DgrCuotas.Guardar
        Cl_FuncionesGenerales.GuardarCuotas(CtrlForma.CmdCuotas)

    End Sub
    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        Try

            CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
            If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.GuardarDet(True, CtrlForma.CmdDet, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdCuotas, CtrlForma.IntFormato)) = True Then
                'se valida si la transaccion tiene la opcion de creacion de caso
                CtrlForma.ValidacionCreacionCaso()

                'Validación para el almacenamineto de la lista de chequeo
                If TransaccionG.IntManLista Then
                    If Cl_FuncionesBD.GetProductoCampoByte(CtrlForma.PProductoAnt, "IntListaChequeo") Then

                        Dim Frm As FrmListaChequeo = New FrmListaChequeo(CtrlForma.CmdDet.ds.Tables("TB1").Rows(0)("Transaccion").ToString(),
                    CtrlForma.CmdDet.ds.Tables("TB1").Rows(0)("Documento"), CtrlForma.producto, CtrlForma.lote, CtrlForma.talla, CtrlForma.colorLista, CtrlForma.bodega, CtrlForma.serie, CtrlForma.serie1, True, CmdGestion, False, False)
                        Frm.ShowDialog()
                        If Cl_VariablesGlobales.ActualizoConcecutivoListaChequeo Then
                            CtrlForma.CargaConsecutivo(1)
                            'Vuelve a llamar el documento para aplicar los permisos
                            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
                        End If



                    End If
                End If
                If TransaccionG.IntImagenes Then

                    'Valida si la grid de imagenes tiene minimo un registro
                    If Cl_FuncionesGenerales.GetRegistrosImagenes(Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.Text, TxtDocumento.Text) >= 1 Then

                    ElseIf Cl_FuncionesGenerales.GetRegistrosDetalle(Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.Text, TxtDocumento.Text) >= 1 Then

                        Cl_FuncionesForms.MensajeCritico("Para grabar este documento es requerido tener minimo una imagen")
                        'Abre la pestaña de imagenes del encabezado
                        TabEncabezado1.SelectedTabPage = TbImagenes

                    End If

                End If

                If TransaccionG.IntPuntoVenta = 1 And TransaccionG.IntControlUVT > 0 Then
                    Dim PMensaje As String = String.Empty
                    Dim Respuesta As Integer
                    Cl_FuncionesDoc.ValidaTopeUVT(TblTransaccion.TxtClave.Text, TxtDocumento.Text, PMensaje, Respuesta)

                    Select Case Respuesta
                        Case 0
                            BtnConvertirDoc.Enabled = False
                        Case 1
                            Cl_FuncionesForms.MensajeCritico(PMensaje)
                            BtnConvertirDoc.Enabled = True
                        Case 2
                            Cl_FuncionesForms.MensajeCritico(PMensaje)
                            CmdImprimir.Enabled = False
                            CmdPago.Enabled = False
                            PermitePagoPOS = False
                            BtnConvertirDoc.Enabled = True
                    End Select

                    If Respuesta = 0 And PermitePagoPOS = False Then
                        CmdImprimir.Enabled = True
                        PermitePagoPOS = True
                    End If

                    If BtnConvertirDoc.Enabled = True And CmdGrabar.Enabled = False Then
                        BtnConvertirDoc.Enabled = False
                    End If
                End If

            End If
            TxtValor1.EditValue = DocumentoG.IntValor
            TxtDescuento.EditValue = DocumentoG.IntDDescuento
            TxtSubTotal.EditValue = DocumentoG.IntSubtotal
            TxtIva.EditValue = DocumentoG.IntIva
            TxtImpuesto1.EditValue = DocumentoG.IntVrImpuesto1
            TxtTotal.Text = DocumentoG.IntTotal
            TxtRetFte.Text = DocumentoG.IntRetFte
            TxtRetCree.Text = DocumentoG.IntRetCree
            TxtRetIva.EditValue = DocumentoG.IntRetIva
            TxtRetIca.Text = DocumentoG.IntRetIca

            Dim InteresesDoc As Double = 0
            'se valida si la transaccion maneja intereses para ir a consultar
            If TransaccionG.IntManInteres <> 0 Then
                InteresesDoc = Cl_FuncionesGenerales.GetInteresDocumento(Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.Text, TxtDocumento.Text)

            End If

            TxtNeto.Text = DocumentoG.IntNeto + InteresesDoc
            TxtIntereses.Text = DocumentoG.IntIntereses + InteresesDoc
            'Forma.TxtPuntos.Text = PrIntPuntos

            TxtValorPar1.Text = DocumentoG.IntValorPar1
            TxtValorPar2.Text = DocumentoG.IntValorPar2
            TxtValorPar3.Text = DocumentoG.IntValorPar3
            TxtValorPar4.Text = DocumentoG.IntValorPar4
            TxtFletes.Text = DocumentoG.IntFletes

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

                        Cl_FuncionesGenerales.TrdGeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 1, DatFecha.EditValue)
                        'Dim ProcesoInv As New CL_FuncionesInv()
                        'ProcesoInv.KardexDocumento(TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, Me.DatFecha.EditValue, False)
                        'ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 0, 0, 0, 0, Me.DatFecha.EditValue, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 0, False)

                    End If


                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
                'End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown, DgrCuotas.KeyDown, DgrCuotas.EditorKeyDown
        Try
            Cl_VariablesGlobales.StrTransaccionActual = TblTransaccion.TxtClave.Text
            CtrlForma.ValidaTecla(e)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub


    Private Sub CmdGrabar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Try
            '[755447] Se agrega para que valide si esta ejecutando el hilo para contabilizar el ensamble, y no vuelva a realizar el proceso de contabilización.
            If Cl_FuncionesGenerales.ContabilizandoEnsamble Then
                Exit Sub
            End If

            ' Se inactiva el boton imprimir hasta que se termien los procesos de guardado
            ' Caso 699359
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto") = 1 Then
                CmdImprimir.Enabled = False
            End If


            'se realiza validacion si la transacion controla existencias
            If (TransaccionG.IntControlExistencias = 2 Or TransaccionG.IntControlExistencias = 3) And (TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4) Then

                Try

                    Control = TblBodega.TxtClave
                    DxErrorProvider2.SetError(Control, "")
                    DxErrorProvider2.SetIconAlignment(Control, ErrorIconAlignment.BottomRight)

                    If Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, TxtDocumento.Text) > 0 And DocumentoG.IntBodega <> TblBodega.TxtClave.Text Then
                        DxErrorProvider2.SetError(Control, "No se permite cambiar la bodega, el movimiento de la transaccion es salida", ErrorType.Critical)
                        Control.Focus()
                        Exit Sub
                    End If
                Catch ex As Exception

                End Try
                'se valida si existen registros, de ser asi no se permite cambiar la bodega.


            End If

            '706676 - Se agrega proceso para que costee el detalle del documento
            '715294 - Se agrega validacion para validar cuando el documento no tiene detalle y no cambie el tercero.
            If Cl_VariablesGlobales.IntKardexAutomatico = 2 And Cl_FuncionesBD.ValidaDocumento(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento) = True And Cl_FuncionesBD.GetDetalledocumentosRegistros(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, "") > 0 Then

                '715463 - Se quita procesos de hilos y se simplifica la obtencion de los productos del detalle
                Dim j As Integer
                Dim Productos_detalle As DataTable
                Dim Strsql As String

                Strsql = "Select StrProducto" & vbCrLf
                Strsql += "From TblDetalleDocumentos" & vbCrLf
                Strsql += "Inner Join TblProductos on TblDetalleDocumentos.StrProducto = TblProductos.StridProducto" & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "AND IntTransaccion = '" & TransaccionG.IntIdTransaccion & "'" & vbCrLf
                Strsql += "AND IntDocumento = " & DocumentoG.IntDocumento & vbCrLf

                Productos_detalle = Cl_FuncionesBD.GetDetalleDocumentosXProductos(Strsql)

                For j = 0 To Productos_detalle.Rows.Count - 1
                    Try
                        Dim Producto As String
                        Try
                            Producto = Productos_detalle.Rows(j)("StrProducto")
                        Catch ex As Exception
                            Producto = ""
                        End Try

                        'Cl_FuncionesGenerales.TrdGeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 1, DatFecha.EditValue)

                        Cl_FuncionesGenerales.ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 1, 0, 0, 0, DatFecha.EditValue, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 0, False)

                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try
                Next

                'For j = 0 To DgrDetalle.GridView1.RowCount - 1
                '                DgrDetalle.GridView1.FocusedRowHandle = j
                '                With DgrDetalle.GridView1
                '                    Try
                '                        Dim Producto As String
                '                        DgrDetalle.Refresh()
                '                        With DgrDetalle.GridView1
                '                            Try
                '                                Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                '                            Catch ex As Exception
                '                                Producto = ""
                '                            End Try
                '                        End With

                '                        'Cl_FuncionesGenerales.TrdGeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 1, DatFecha.EditValue)


                '			Cl_FuncionesGenerales.ProcesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Producto, 1, 0, 0, 0, DatFecha.EditValue, TblTransaccion.TxtClave.Text, Me.TxtDocumento.EditValue, 0, False)

                '			'TxtValorPar1_TeclaEnter()
                '                        'CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, False)

                '                    Catch ex As Exception
                '                        Cl_Funciones.DesplegarError(ex)
                '                    End Try
                '                    'End If
                '                End With
                '            Next

            End If

            If CtrlForma.ProcesoGrabar(DocumentoG, TransaccionG) Then

                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

                If TransaccionG.IntCasos = 1 Then
                    If Cl_FuncionesGenerales.GetRegistrosDetalle(Cl_VariablesGlobales.EmpresaActual, DocumentoG.IntTransaccion, DocumentoG.IntDocumento) >= 1 Then
                        Dim PSolucion As String = Solucion.Text
                        CtrlForma.LeerEvento(True)
                        If LblNumCaso.Visible = False Then
                            Dim Respuesta As String = ""

                            Try
                                If CtrlForma.dtCasos.Rows.Count > 0 Then

                                    Try
                                        Dim IntAccion As Integer = 0
                                        If CtrlForma.dtCasos.Rows(0)("IntAccion").ToString() <> "" Then
                                            IntAccion = CInt(CtrlForma.dtCasos.Rows(0)("IntAccion").ToString())
                                        End If

                                        'Cl_FuncionesBD.ActualizaCaso(CInt(CtrlForma.dt.Rows(0)("IntIdEvento")), TblEstadoC.TxtClave.Text, TblTercero.CboDatos.Text, TblNivelC.TxtClave.Text,
                                        '                                         TblTipoC.TxtClave.Text, Observaciones.Text, CtrlForma.dt.Rows(0)("StrDiagnostico").ToString(), CtrlForma.dt.Rows(0)("StrArea").ToString(),
                                        '                                         CtrlForma.dt.Rows(0)("StrCausa").ToString(), CtrlForma.dt.Rows(0)("StrVersion").ToString(), PSolucion, DatFecha1.EditValue, CtrlForma.dt.Rows(0)("DatFecha2").ToString(),
                                        '                                         CInt(CtrlForma.dt.Rows(0)("IntReqAccion")), IntAccion, CInt(CtrlForma.dt.Rows(0)("IntSatisfaccion")),
                                        '                                         TblTercero.TxtClave.Text, Detalle.Text, 0, TblEnviar.TxtClave.Text, TblActividad.TxtClave.Text, CboEnvio.EditValue)
                                        If TxtSintoma.Text = "" And Observaciones.Text <> "" Then
                                            CtrlForma.ActualizaSintomaCaso()
                                        End If

                                        If CtrlForma.dtCasos.Rows(0)("StrTercero") <> TblTercero.TxtClave.Text Then
                                            Cl_FuncionesBD.ActualizaTerceroCaso(CtrlForma.dtCasos.Rows(0)("IntIdEvento"), TblTercero.TxtClave.Text)

                                        End If

                                        CtrlForma.LeerEvento(True)

                                    Catch ex As Exception
                                        Cl_Funciones.DesplegarError(ex)
                                    End Try
                                Else
                                    'Valida si se tiene activo el parametro Automático para la creación de casos Automáticamente 
                                    If Cl_VariablesGlobales.CasoAuto Then
                                        Dim fechaproyec As Date
                                        If CtrlForma.GbytDiasProducto Then
                                            fechaproyec = DatFecha1.EditValue
                                        Else
                                            fechaproyec = Nothing
                                        End If
                                        Respuesta = Cl_FuncionesGenerales.CrearCasoDocumento(Observaciones.Text, TblTercero.TxtClave.Text, TblTipoEvento.TxtClave.Text, TblReferencia.TxtClave.Text, TblTercero.CboDatos.Text, TblTransaccion.TxtClave.Text, TxtDocumento.Text, CboEnvio.EditValue, Solucion.Text, fechaproyec)
                                        If Respuesta = "OK" Then
                                            Cl_FuncionesForms.MensajeSatisfactorio("Se creo el caso exitosamente")
                                            CtrlForma.LeerEvento(True)
                                        Else
                                            Cl_FuncionesForms.MensajeCritico("No se creo el caso")
                                        End If
                                    End If

                                End If
                            Catch ex As Exception
                                Cl_Funciones.DesplegarError(ex)
                            End Try
                        End If

                    End If
                End If
                'Validación para el almacenamineto de la lista de chequeo
                If TransaccionG.IntManLista Then
                    If Cl_FuncionesBD.GetProductoCampoByte(CtrlForma.PProductoAnt, "IntListaChequeo") Then

                        Dim Frm As FrmListaChequeo = New FrmListaChequeo(CtrlForma.CmdDet.ds.Tables("TB1").Rows(0)("Transaccion").ToString(),
                    CtrlForma.CmdDet.ds.Tables("TB1").Rows(0)("Documento"), CtrlForma.producto, CtrlForma.lote, CtrlForma.talla, CtrlForma.colorLista, CtrlForma.bodega, CtrlForma.serie, CtrlForma.serie1, True, CmdGestion, False, False)
                        Frm.ShowDialog()
                        If Cl_VariablesGlobales.ActualizoConcecutivoListaChequeo Then
                            CtrlForma.CargaConsecutivo(1)
                            'Vuelve a llamar el documento para aplicar los permisos
                            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
                        End If
                    End If
                End If

                If TransaccionG.IntImagenes Then

                    'Valida si la grid de imagenes tiene minimo un registro
                    If Cl_FuncionesGenerales.GetRegistrosImagenes(Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.Text, TxtDocumento.Text) >= 1 Then

                    ElseIf Cl_FuncionesGenerales.GetRegistrosDetalle(Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.Text, TxtDocumento.Text) >= 1 Then

                        Cl_FuncionesForms.MensajeCritico("Para grabar este documento es requerido tener minimo una imagen")
                        'Abre la pestaña de imagenes del encabezado
                        TabEncabezado1.SelectedTabPage = TbImagenes

                    End If

                End If



                If TransaccionG.IntControlPeriodo Then

                    TrdGeneraSaldospedidos()
                End If

            End If

            If TransaccionG.IntPuntoVenta = 1 And TransaccionG.IntControlUVT > 0 Then
                Dim Mensaje As String = String.Empty
                Dim Respuesta As Integer = 0
                Cl_FuncionesDoc.ValidaTopeUVT(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, Mensaje, Respuesta)

                If Respuesta = 1 Then
                    Cl_FuncionesForms.MensajeCritico(Mensaje)
                ElseIf Respuesta = 2 Then
                    Cl_FuncionesForms.MensajeCritico(Mensaje)
                    CmdImprimir.Enabled = False
                    PermitePagoPOS = False
                End If

                If Respuesta = 0 And PermitePagoPOS = False Then
                    CmdImprimir.Enabled = True
                    PermitePagoPOS = True
                End If
            End If

            '[715731] 
            habilitaAnexos(TblTransaccion.TxtClave.Text, TxtDocumento.Text)

            GC.Collect()
            ' Tiempo de espera para activar el boton imprimir y permitir terminar otros procesos de guardado
            ' Caso 699359
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto") = 1 Then
                Thread.Sleep(3000)
                CmdImprimir.Enabled = True
            End If

            If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntIngresoTicket") And Cl_FuncionesBD.GetDetalledocumentosRegistros(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, "") = 0 Then
                System.Windows.Forms.SendKeys.Send("{F1}")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Public Shared Sub TrdGeneraSaldospedidos()
        Cl_Versiones.EstablecerConfiguracionRegional()
        If trdCargaSaldosPedidos.ThreadState = Threading.ThreadState.Unstarted Or trdCargaSaldosPedidos.ThreadState = Threading.ThreadState.Aborted Or trdCargaSaldosPedidos.ThreadState = Threading.ThreadState.Stopped Then
            trdCargaSaldosPedidos = New Thread(DirectCast(Sub() Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, False), ThreadStart))
            trdCargaSaldosPedidos.IsBackground = True
            trdCargaSaldosPedidos.Start()
        End If


    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        Try
            If CtrlForma.dtCasos.Rows.Count > 0 Then
                Cl_FuncionesForms.MensajeCritico("El documento no se puede eliminar por que tiene un caso asociado.")
                Exit Sub
            End If
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto") = 1 And Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntTipoTransaccion") = 1 And Cl_FuncionesBD.RegistrosDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), Cl_VariablesGlobales.EmpresaActual) > 0 Then
                Dim msg As String
                msg = "Actualmente el Precio1 de los productos registrados en el detalle ya fue afectado, para volver a los valores anteriores debe ajustarse manualmente." & vbCrLf
                msg += "Desea Continuar con el proceso de Eliminación del Documento?"
                If Cl_FuncionesForms.MensajeInterrogacion(msg, True) = DialogResult.No Then
                    Exit Sub
                End If
            End If
            If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text)) Then

                If FuncionesBd.EliminaDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), True) Then
                    CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
                    TxtDocumento.Focus()
                    TblTransaccion.Focus()
                End If

                '[682477] Si estaba cancelado el pedido se cambio el estado de la gestion para indicar que esto se hizo
                If TransaccionG.IntTipoPedido = 2 Then

                    If Cl_FuncionesBD.GetTransaccionCampoString(TransaccionG.IntTransaccionPedido, "IntGestionPedidos") = 1 Then
                        Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, DocumentoG.IntPedido, "IntGestion", 1)
                    Else
                        Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, DocumentoG.IntPedido, "IntGestion", 0)
                    End If

                End If

            Else
                Cl_FuncionesForms.MensajeCritico("Este documento ya fue sincronizado a Facturación Electrónica.")
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub CargarDocumentoHappgi(Transaccion_doc_nuevo As String, Documento_nuevo As String, Transaccion_doc_cargar As String, Documento_cargar As Long, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim Trn As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion_doc_cargar, 0, obj_variables_globales)

        'convierte el DataTable al objeto
        TransaccionG = Trn.DataTableToList(Of TblTransacciones)().FirstOrDefault()

        Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", Transaccion_doc_cargar, Documento_cargar, obj_variables_globales)

        'convierte el DataTable al objeto
        DocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()

        Cl_Versiones.EstablecerConfiguracionRegional()

        TblTercero.TxtClave.Text = DocumentoG.StrTercero
        TblTransaccion.TxtClave.Text = Transaccion_doc_nuevo
        TblBodega.TxtClave.Text = DocumentoG.IntBodega
        TxtDocumento.Text = Documento_nuevo
        DatFecha.EditValue = Date.Now()
        TblMoneda.TxtClave.Text = "0"
        TblSucursal.TxtClave.Text = "0"
        TblCCosto.TxtClave.Text = "0"
        TblSubCCosto.TxtClave.Text = "0"
        TblLocal.TxtClave.Text = "0"
        TblReferencia.TxtClave.Text = "0"
        TblTipoEvento.TxtClave.Text = "0"
        TblTransportador.TxtClave.Text = "0"
        TblParametro1.TxtClave.Text = "0"
        TblBodegaD.TxtClave.Text = "0"
        TblConceptoDocAdicional.TxtClave.Text = "0"
        TblTerceroAux.TxtClave.Text = "0"
        TblVendedor.TxtClave.Text = "0"
        TblBodegaD.TxtClave.Text = "0"
        TblClase.TxtClave.Text = "0"
        TblProductoP.TxtClave.Text = "0"
        TblLoteP.TxtClave.Text = "0"
        TxtTransRef.Text = "0"
        TblConceptoDocAdicional.TxtClave.Text = "0"
        TblFDePagoDian.TxtClave.Text = "0"
        CargarDocumento(False, obj_variables_globales)

        Mensaje = obj_variables_globales.MensajeHappgi

    End Sub

    Public Sub CargarDocumento(Optional ByVal ConvertirFe As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim Strsql As String
        Dim BTransaccion As String
        Dim BDocumento As Long
        Dim Registros As Double
        Dim Msg As String = ""
        Dim ValidacionDocumento As Boolean = False
        Dim PrStrTercero As String
        Dim StrProducto As String
        Dim StrLote As String
        Dim StrTalla As String
        Dim StrColor As String
        Dim StrUbicacion As String
        Dim StrBodega As String
        Dim PrIntCantidad As Double
        Dim PrIntvalorU As Double
        Dim PrPorDescuento As Double
        Dim PrStrSerie As String
        Dim PrStrSerie1 As String
        Dim PrStrSerie2 As String
        Dim PrStrSerie3 As String
        Dim IntFactor As Single
        Dim PDatFecha1 As Date
        Dim PDatFecha2 As Date
        Dim PbolInserta As Boolean
        Dim a As String = ""
        Dim StrDocRef As String
        Dim PintDocumento As Long
        Dim PstrSucursalDet As String
        Dim PstrCCostoDet As String
        Dim PstrSubCCostoDet As String
        Dim PintSaldo As Double
        Dim Vinculado As String
        Dim StrVendedor As String
        Dim StrDescripcion1 As String
        Dim StrUnidad As String
        Dim IntCantidadInv As Double
        Dim ControlExistencias As Byte
        Dim resultado As Respuesta
        Dim Productogratis As Boolean
        Dim ValorBaseImp As Double
        Dim ValorReteFuente As Double
        Dim IniciarBarraCarga As Boolean

        Try

            If Cl_VariablesGlobales.IdAplicativo < 23 And ConvertirFe = False Then
                BTransaccion = TblTransaccion.TxtClave.Text
                BDocumento = TxtDocumento.Text
                'Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 1, "CARGAR DOCUMENTO")
            Else
                BTransaccion = TransaccionG.IntIdTransaccion
                BDocumento = DocumentoG.IntDocumento
            End If

            If BTransaccion <> "" Then
                'se valida si el documento existe
                'Cl_Funciones.IniciarBarrarProgreso("[I] Copiando Documento", True, False)
                If Cl_FuncionesBD.ValidaDocumentoExista(TblTransaccion.TxtClave.Text, TxtDocumento.Text, obj_variables_globales) = 0 Then
                    CtrlForma.ProcesoConvertirFE = ConvertirFe
                    'Cl_Funciones.IniciarBarrarProgreso("[II] Copiando Documento", True, False)
                    If CreaDoc(BTransaccion, BDocumento, False, obj_variables_globales) Then
                    End If
                Else
                    'Cl_Funciones.PararBarraProgreso()
                    If ConvertirFe = False Then
                        Cl_FuncionesForms.MensajeAdvierte("Documento ya Existe")
                    Else
                        'Throw New ApplicationException(String.Format("El Documento {0} en la Transacción {1} ya existe",TxtDocumento.Text,TblTransaccion.TxtClave.Text))
                        Cl_FuncionesForms.MensajeCritico(String.Format("No fue Posible la conversion a Factura Electrónica, El Documento {0} en la Transacción {1} ya existe", TxtDocumento.Text, TblTransaccion.TxtClave.Text))
                        Exit Sub
                    End If
                End If

                'Cl_Funciones.IniciarBarrarProgreso("[III] Copiando Documento", True, False)
                'se realiza consulta para validar si en el detalle del documento existen productos inactivos
                Strsql = "Select Count(*) " & vbCrLf
                Strsql += "From TblDetalleDocumentos" & vbCrLf
                Strsql += "Inner Join Tblproductos On TblDetalleDocumentos.strproducto = tblProductos.StrIdProducto" & vbCrLf
                Strsql += "WHERE IntEmpresa = " & obj_variables_globales.EmpresaActual & vbCrLf
                Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
                Strsql += "AND IntDocumento = " & BDocumento & vbCrLf
                Strsql += "AND TblProductos.IntVigente = 0 " & vbCrLf
                Registros = Cl_FuncionesBD.EjecutaInstruccionRetorna1(Strsql, 1, True, obj_variables_globales)
                'si hay productos inactivos se muestra el mensaje indicando que el documento no sera igual.
                If Registros > 0 Then
                    'Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeInforma("No es posible cargar todos los productos ya que algunos se encuentran inactivos, por lo que los totales del documento no serán iguales.")

                End If

                'Cl_Funciones.IniciarBarrarProgreso("[IV] Copiando Documento", True, False)
                Strsql = "Select IntEmpresa" & vbCrLf
                Strsql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                Strsql += "," & CLng(TxtDocumento.Text) & vbCrLf
                Strsql += ",StrProducto,StrLote,StrTalla,StrColor,StrUbicacion,IntBodega,StrSerie,StrSerie1,StrSerie2,StrSerie3,IntCantidadDoc,IntCantidad,TblDetalleDocumentos.StrUnidad,IntFactor,IntValorUnitario,IntValorTotal,IntPorDescuento, IntDocRefD, DatFecha1,Datfecha2,StrSucursal,StrCCosto,StrSubCCosto,TblDetalleDocumentos.StrDescripcion1 as DetalleDoc,StrTercero,StrVinculado,StrVendedor,IntTipo,IntGratis,IntVlrBaseImpto, IntReteFte, IntRegistroTransporte" & vbCrLf
                Strsql += "From TblDetalleDocumentos" & vbCrLf
                Strsql += "Inner Join Tblproductos on TblDetalleDocumentos.strproducto = tblProductos.StrIdProducto" & vbCrLf
                Strsql += "WHERE IntEmpresa = " & obj_variables_globales.EmpresaActual & vbCrLf
                Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
                Strsql += "AND IntDocumento = " & BDocumento & vbCrLf
                Strsql += "AND TblProductos.IntVigente = 1 " & vbCrLf
                Strsql += "Order by  IntId" & vbCrLf



                Dim Cmd As Cl_EjecutarSQL
                Dim Lector As DataTable
                Cmd = New Cl_EjecutarSQL(obj_variables_globales)
                Lector = New DataTable
                Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")
                Dim J As Integer
                If Lector.Rows.Count = 0 Then
                    'Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeSatisfactorio("El documento no tiene detalle")
                End If
                For J = 0 To Lector.Rows.Count - 1
                    PbolInserta = True
                    Try
                        PintDocumento = TxtDocumento.Text
                        StrProducto = Lector.Rows(J)("StrProducto")
                        StrLote = Lector.Rows(J)("StrLote")
                        StrTalla = Lector.Rows(J)("StrTalla")
                        StrColor = Lector.Rows(J)("StrColor")
                        StrUbicacion = Lector.Rows(J)("StrUbicacion")
                        StrBodega = Lector.Rows(J)("IntBodega")
                        IntFactor = Lector.Rows(J)("IntFactor")
                        If TransaccionG.IntIncrementaSerie Then
                            PrStrSerie = Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), "*", obj_variables_globales) + 1
                        Else
                            PrStrSerie = Lector.Rows(J)("StrSerie")
                        End If

                        PrStrSerie1 = Lector.Rows(J)("StrSerie1")
                        PrStrSerie2 = Lector.Rows(J)("StrSerie2")
                        PrStrSerie3 = Lector.Rows(J)("StrSerie3")
                        PrIntCantidad = Lector.Rows(J)("IntCantidadDoc")
                        IntCantidadInv = Lector.Rows(J)("IntCantidad")
                        StrUnidad = Lector.Rows(J)("StrUnidad")
                        IntFactor = Lector.Rows(J)("IntFactor")
                        PrIntvalorU = Lector.Rows(J)("IntValorUnitario")
                        PrPorDescuento = Lector.Rows(J)("IntPorDescuento")
                        StrDocRef = Lector.Rows(J)("IntDocRefD")
                        PDatFecha1 = If(IsDate(Lector.Rows(J)("DatFecha1")), Lector.Rows(J)("DatFecha1"), obj_variables_globales.FechaNula)
                        PDatFecha2 = If(IsDate(Lector.Rows(J)("DatFecha2")), Lector.Rows(J)("DatFecha2"), obj_variables_globales.FechaNula)
                        PstrSucursalDet = Lector.Rows(J)("StrSucursal")
                        PstrCCostoDet = Lector.Rows(J)("StrCCosto")
                        PstrSubCCostoDet = Lector.Rows(J)("StrSubCCosto")
                        Productogratis = Lector.Rows(J)("IntGratis")
                        ValorBaseImp = Lector.Rows(J)("IntVlrBaseImpto")
                        ValorReteFuente = Lector.Rows(J)("IntReteFte")
                        Try
                            PrStrTercero = Lector.Rows(J)("StrTercero")
                        Catch ex As Exception
                            PrStrTercero = ""
                        End Try
                        Vinculado = Lector.Rows(J)("StrVinculado")
                        Try
                            StrVendedor = Lector.Rows(J)("StrVendedor")
                        Catch ex As Exception
                            StrVendedor = ""
                        End Try

                        Try
                            StrDescripcion1 = CStr(Lector.Rows(J)("DetalleDoc"))
                        Catch ex As Exception
                            StrDescripcion1 = ""
                        End Try
                        'se valida si la transaccion es salida o traslado
                        If TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4 Then
                            ControlExistencias = TransaccionG.IntControlExistencias
                            If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex", obj_variables_globales) = 0 Then
                                ControlExistencias = 0
                            End If
                        End If
                        'se controla si tiene bloqueo en el inventario
                        If ControlExistencias = 2 And ConvertirFe = False Then
                            'Cl_Funciones.IniciarBarrarProgreso("[VI] Copiando Documento", True, False)
                            'se valida el saldo de inventario para el producto
                            PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(StrProducto, StrLote, StrTalla, StrColor, StrBodega, "0", True, True, True, True, obj_variables_globales)
                            'se valida si el producto na maneja kardex
                            If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex", obj_variables_globales) = 0 Then
                                PintSaldo = PrIntCantidad
                            End If
                            If PintSaldo < PrIntCantidad Then
                                a = "Saldo Inexistente para :" & vbCrLf
                                a = a & "Producto " & StrProducto & vbCrLf
                                a = a & "Saldo    " & PintSaldo & vbCrLf
                                a = a & "Cantidad a insertar  " & PrIntCantidad & vbCrLf
                                'Cl_Funciones.PararBarraProgreso()
                                Cl_FuncionesForms.MensajeCritico(a)
                                PbolInserta = False
                                IniciarBarraCarga = True
                            Else
                                If TransaccionG.IntControlFechaLote = 1 And StrLote <> "0" Then
                                    If Cl_FuncionesBD.GetLoteCampoFecha(StrLote, StrProducto, "DatVencimiento", obj_variables_globales) < DocumentoG.DatFecha Then
                                        a = "Lote Vencido para :" & vbCrLf
                                        a = a & "Producto " & StrProducto & vbCrLf
                                        a = a & "Lote    " & StrLote & vbCrLf
                                        'Cl_Funciones.PararBarraProgreso()
                                        Cl_FuncionesForms.MensajeCritico(a)
                                        PbolInserta = False
                                        IniciarBarraCarga = True
                                    End If
                                End If
                            End If
                        End If



                        If (TransaccionG.IntControlExistencias = 3) And ConvertirFe = False Then
                            Dim Respuesta As Byte
                            Dim Pmensaje As String = ""

                            Respuesta = Cl_FuncionesDoc.ValidaCantidad(TransaccionG.IntIdTransaccion, TransaccionG.IntMensajeMAx, TransaccionG.IntMensajeMin, TransaccionG.IntTipoTransaccion, TransaccionG.IntControlExistencias, TransaccionG.IntManEnsamble, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, StrBodega, Respuesta, Pmensaje, PrIntCantidad, TransaccionG.IntCantidadMinima, "0", obj_variables_globales)
                            If Respuesta <> 0 Then
                                'Cl_Funciones.PararBarraProgreso()
                                Cl_FuncionesForms.MensajeCritico(Pmensaje)
                                PbolInserta = False
                                IniciarBarraCarga = True
                            End If
                        End If

                        'If J = 0 Or IniciarBarraCarga = True Then
                        '	Cl_Funciones.IniciarBarrarProgreso("[VII] Copiando Documento", True, False)
                        '	IniciarBarraCarga = False
                        'End If

                        'se valida si se guarda la linea
                        If PbolInserta Then
                            Cl_FuncionesDoc.CreaDetalleDocumentos(TblTransaccion.TxtClave.Text, TxtDocumento.Text, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, StrDocRef, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodega, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, 0, StrDescripcion1, False, 1, Msg, False, Productogratis, ValorBaseImp, ValorReteFuente, StrUbicacion, ConvertirFe, 1, Nothing, False, obj_variables_globales)
                        End If



                    Catch ex As Exception

                    End Try


                Next



                'Actualiza la lista de chaqueo asociada al documento
                Dim dt As DataTable = CtrlForma.GetListaChequeo(BTransaccion, BDocumento, obj_variables_globales)
                If dt.Rows.Count > 0 Then
                    CtrlForma.ActualizaListaChequeo(BTransaccion, BDocumento, TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), obj_variables_globales)
                    'Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeInforma("Lista de chequeo actualizada")
                End If

                'Actualiza el caso relacionado al Documento
                Dim dtCaso As DataTable = Cl_FuncionesBD.GetCasoDocumentos(BTransaccion, BDocumento, obj_variables_globales)
                If dtCaso.Rows.Count > 0 Then
                    'Cl_Funciones.PararBarraProgreso()
                    'If MsgBox("El documento tiene un caso asociado, Desea actualiza el caso?", vbYesNo) = vbYes Then
                    '	CtrlForma.ActualizaTransDocCaso(dtCaso.Rows(0)("IntIdEvento"), TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text))
                    '	Cl_FuncionesForms.MensajeInforma("Caso actualizada")
                    'End If
                End If

                'Se borra los detalles y el documento original POS
                If ConvertirFe = True Then
                    'Cl_Funciones.IniciarBarrarProgreso("[VIII] Copiando Documento", True, False)
                    FuncionesBd.EliminaDocumento(BTransaccion, BDocumento, False,)

                    DocumentoG = New TblDocumentos
                    Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", TblTransaccion.TxtClave.Text, TxtDocumento.Text)
                    'convierte el DataTable al objeto
                    DocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()

                    TransaccionG = New TblTransacciones

                    Dim TransaccionNDt As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", TblTransaccion.TxtClave.Text)
                    TransaccionG = TransaccionNDt.DataTableToList(Of TblTransacciones)().FirstOrDefault()

                    resultado = Cl_FuncionesGenerales.GrabarProcesosDocumento(DocumentoG, TransaccionG, 0, False, False, True, True, False, 0)

                End If

                'realiza los procesos del documento
                If Cl_VariablesGlobales.IdAplicativo < 23 And ConvertirFe = False Then
                    Cl_Funciones.IniciarBarrarProgreso("[IX] Copiando Documento", True, False)
                    CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                    resultado = Cl_FuncionesGenerales.GrabarProcesosDocumento(DocumentoG, TransaccionG, 0, False, False, True, True, False, 0)
                    If resultado.Mensaje = "Documento Grabado correctamente" Then
                        Cl_Funciones.PararBarraProgreso()
                        Cl_FuncionesForms.MensajeInforma("Detalle Documento Cargado")
                    End If
                End If

            End If
            If Cl_VariablesGlobales.IdAplicativo < 23 And ConvertirFe = False Then
                Cl_Funciones.IniciarBarrarProgreso("[X] Finalizando...", True, False)
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
            End If
            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            If ConvertirFe = False Then
                Cl_Funciones.DesplegarError(ex)
            Else
                Throw ex
            End If
        End Try

    End Sub
    ''' <summary>
    ''' Se deben configurar todas las variables que se necesiten para integrar el proceso de carga de pedido desde hagppgi
    ''' </summary>
    ''' <param name="CboPedido_ReadOnly"></param>
    ''' <param name="TransaccionG_IntTransaccionPedido">Transaccion del Pedido</param>
    ''' <param name="Pedido">Pedido</param>
    ''' <param name="KeyCode">codigo de la Tecla, ejemplo F9</param>
    ''' <param name="TransaccionG_IntTipoPedido">Tipo de Pedido</param>
    ''' <param name="Transaccion">Transaccion del documento</param>
    ''' <param name="Documento">Documento</param>
    ''' <param name="Tercero">Tercero</param>
    ''' <param name="TransaccionFacturaE">Si la transacción es de FE</param>
    ''' <param name="Bodega">Bodega</param>
    Public Sub CargarPedidoHappgi(CboPedido_ReadOnly As Boolean, TransaccionG_IntTransaccionPedido As String, Pedido As String, KeyCode As String, TransaccionG_IntTipoPedido As Short, Transaccion As String, ByRef Documento As String, Tercero As String, TransaccionFacturaE As Boolean, Bodega As String, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

        Dim Trn As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion, 0, obj_variables_globales)
        'convierte el DataTable al objeto
        TransaccionG = Trn.DataTableToList(Of TblTransacciones)().FirstOrDefault()
        Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", Transaccion, Documento, obj_variables_globales)
        'convierte el DataTable al objeto
        DocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()
        Cl_Versiones.EstablecerConfiguracionRegional()
        TblTercero.TxtClave.Text = Tercero
        TblTransaccion.TxtClave.Text = Transaccion
        CboPedido.Text = Pedido
        TblBodega.TxtClave.Text = Bodega
        DatFecha.EditValue = Date.Now()
        TblMoneda.TxtClave.Text = "0"
        TblSucursal.TxtClave.Text = "0"
        TblCCosto.TxtClave.Text = "0"
        TblSubCCosto.TxtClave.Text = "0"
        TblLocal.TxtClave.Text = "0"
        TblReferencia.TxtClave.Text = "0"
        TblTipoEvento.TxtClave.Text = "0"
        TblTransportador.TxtClave.Text = "0"
        TblParametro1.TxtClave.Text = "0"
        TblBodegaD.TxtClave.Text = "0"
        TblConceptoDocAdicional.TxtClave.Text = "0"
        TblTerceroAux.TxtClave.Text = "0"
        TblVendedor.TxtClave.Text = "0"
        TblBodegaD.TxtClave.Text = "0"
        TblClase.TxtClave.Text = "0"
        TblProductoP.TxtClave.Text = "0"
        TblLoteP.TxtClave.Text = "0"
        TxtTransRef.Text = "0"
        TblConceptoDocAdicional.TxtClave.Text = "0"
        TblFDePagoDian.TxtClave.Text = "0"
        CtrlForma.MBytPlazoDoc1 = TransaccionG.IntPlazoDoc
        CtrlForma.MBytPlazoDoc1 = TransaccionG.IntPlazoDoc
        Try
            TxtDocumento.Text = Documento
            TransaccionG.IntTransaccionPedido = TransaccionG_IntTransaccionPedido
            CargarPedido(obj_variables_globales)
        Catch ex As Exception
            Mensaje = ex.Message
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try
        Documento = TxtDocumento.Text

    End Sub

    Private Sub CargarPedido(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim BTransaccion As String
        Dim BDocumento As Long
        Dim Cargo As Boolean = True
        Try

            Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

            If Not IsNothing(obj_variables_globales) Then
                IdAplicativo = obj_variables_globales.IdAplicativo
            End If

            BTransaccion = TransaccionG.IntTransaccionPedido

            Dim ValidaPedidos As Boolean = False


            If obj_variables_globales Is Nothing Then
                BDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(BTransaccion, obj_variables_globales)
                Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 1, "CARGAR PEDIDO")
            Else
                BDocumento = CboPedido.Text
            End If

            'Valida si la transaccion de pedidos tiene el parametro de gestion
            If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG.IntTransaccionPedido, "IntGestionPedidos", obj_variables_globales) = 1 Then
                'se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
                'para poder descargar el pedido.
                If ValidarPedido(BTransaccion, BDocumento, obj_variables_globales) >= "1" And TransaccionG.IntTipoPedido = 3 Or TransaccionG.IntTipoPedido = 2 Then
                    ValidaPedidos = True
                Else
                    MsgBox("El Pedido aun no ha sido gestionado", vbOK)
                    Cargo = False
                End If
            Else
                ValidaPedidos = True
            End If

            'Validación de documento referencia
            If TransaccionG.IntValidaDocRef = 1 Then
                Dim j As Long
                j = Cl_FuncionesBD.ValidaDocumentoReferencia(BTransaccion, TblTercero.TxtClave.Text, BDocumento, Cl_FuncionesBD.GetDocumentoCampoInteger(BTransaccion, BDocumento, "IntDocRef", obj_variables_globales), obj_variables_globales)
                If j > 0 Then
                    Cl_FuncionesForms.MensajeCritico("Documento Referencia ya existe para este tercero   Nro. " & j, obj_variables_globales)
                    ValidaPedidos = False
                End If
            End If

            If ValidaPedidos = True Then
                If BTransaccion <> "" Then
                    If CreaDoc(BTransaccion, BDocumento, True, obj_variables_globales) Then
                        CboPedido.Text = BDocumento
                        If IdAplicativo = 1 Or IdAplicativo = 4 Then
                            CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                            If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, True, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, Nothing, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE, obj_variables_globales), False, obj_variables_globales) = False Then
                                Exit Sub
                            End If
                        End If
                        CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, BTransaccion, 0, obj_variables_globales)
                        'asigna el valor 1 en el campo impresiones de la transacción de pedidos
                        Cl_FuncionesBD.SetDocumentoCampoInteger(BTransaccion, BDocumento, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(BTransaccion, BDocumento, "Impresiones", obj_variables_globales) + 1, obj_variables_globales)
                    Else
                        Cargo = False
                    End If

                End If
            End If
            If Cargo And IdAplicativo < 23 Then
                'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion si es factura electronica
                '
                'If TransaccionFacturaE Then
                '    ActualizaCostoDetalleDoc()
                'End If
                'se valida si la transaccion tiene la opcion de creacion de caso
                CtrlForma.ValidacionCreacionCaso(obj_variables_globales)
                'se valida si la transaccion de pedidos maneja anexo para hacer validacion
                If Cl_FuncionesBD.GetTransaccionCampoByte(BTransaccion, "IntManejaAnexos", obj_variables_globales) Then
                    '
                    If MsgBox("Desea cargar Los anexos del pedido a este documento ?", vbYesNo) = vbYes Then
                        CtrlForma.ActualizaDocumentosAnexos(BTransaccion, BDocumento, obj_variables_globales)
                        CtrlForma.LeerAnexos(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False, obj_variables_globales)
                    End If
                End If

                ''Solo debe hacer este proceso para Admin y POS
                If IdAplicativo = 1 Or IdAplicativo = 4 Then
                    'se captura doc y tr para abrie nuevamente el formulario caso 611095
                    Dim docIni As Integer = TxtDocumento.Text
                    transaccion_TeclaEnter(Me)
                    'se asigna nuevamente el numero al docuemento.
                    TxtDocumento.Text = docIni
                    Documento_TeclaEnter(Me)

                End If

                '[682477] Si esta cancelando el pedido se cambio el estado de la gestion para indicar que esto se hizo
                If TransaccionG.IntTipoPedido = 2 Then

                    Cl_FuncionesBD.SetDocumentoCampoInteger(BTransaccion, BDocumento, "IntGestion", 4, obj_variables_globales)

                End If

            End If
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try
    End Sub
    Private Function CreaDoc(ByVal BTransaccion As String, ByVal BDocumento As Long, ByVal BolPedido As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
        Dim StrSql As String
        Dim Fecha As Date
        Dim Vence As Date
        Dim Plazo As Integer
        Dim Msg As String = ""
        Dim Tercero As String


        Try

            Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
            Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
            Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
            Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
            Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
            Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

            If Not IsNothing(obj_variables_globales) Then
                EmpresaActual = obj_variables_globales.EmpresaActual
                FechaInicial = obj_variables_globales.FechaInicial
                FechaFinal = obj_variables_globales.FechaFinal
                AgnoActual = obj_variables_globales.AgnoActual
                PeriodoActual = obj_variables_globales.PeriodoActual
                Usuario = obj_variables_globales.Usuario.Usuario
            End If

            Select Case CtrlForma.MBytPlazoDoc1
                Case 0
                    Plazo = Cl_FuncionesBD.GetTerceroCampoInteger(Cl_FuncionesBD.GetDocumentoCampoString(BTransaccion, BDocumento, "StrTercero", obj_variables_globales), "IntPlazo", obj_variables_globales)
                Case 1
                    Plazo = Cl_FuncionesBD.GetDocumentoPlazo(BTransaccion, BDocumento, obj_variables_globales)
                Case 2
                    Plazo = 0
                Case Else
                    Plazo = 0

            End Select



            Dim Creadocumento As Boolean
            If Cl_FuncionesBD.ValidaFechaPeriodo(Me, Date.Now.Date, False, obj_variables_globales) = False Then
                Fecha = FechaFinal
                Vence = FechaFinal
            Else
                Fecha = Date.Now.Date
                Vence = Date.Now.Date
            End If
            Vence = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, Plazo)
            Creadocumento = True
            If TransaccionG.IntEstado = 0 Then
                Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva", obj_variables_globales)
                Creadocumento = False
            End If

            Tercero = Cl_FuncionesBD.GetDocumentoCampoString(BTransaccion, BDocumento, "StrTercero", obj_variables_globales)
            TblTercero.TxtClave.Text = Tercero
            If Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider, False, obj_variables_globales) = 2 Then
                Creadocumento = False
                TblTercero.Focus()
            End If
            'If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "intTEstado") = 0 Then
            'Cl_FuncionesForms.MensajeCritico("Tercero Inactivo")
            'Creadocumento = False
            'End If



            If Creadocumento = True Then
                If TransaccionG.IntManConsecutivo And TxtDocumento.EditValue = 0 Then
                    TxtDocumento.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(TransaccionG.IntIdTransaccion, obj_variables_globales) + 1
                End If

                StrSql = "Select IntEmpresa" & vbCrLf
                StrSql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                StrSql += "," & CLng(TxtDocumento.Text) & vbCrLf
                StrSql += "," & AgnoActual & vbCrLf
                StrSql += "," & PeriodoActual & vbCrLf
                StrSql += ",'" & Fecha.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "'"
                StrSql += ",'" & Vence.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "'"
                StrSql += ",'" & Plazo & "'"
                StrSql += ",StrFormaDePagoDian ,IntTranAux,IntDocRef, " & vbCrLf
                'Se valida si es llamado desde la creacion del pedido para que tome el numero del pedido
                If BolPedido Then
                    StrSql += BDocumento & vbCrLf
                Else
                    StrSql += "IntPedido" & vbCrLf
                End If
                StrSql += " ,StrTercero,StrDVendedor, IntBodega,IntBodegaDes,IntTurno,IntVinculado,StrTerceroAux,IntDependenciaAux,StrTransportador, StrReferencia , StrReferencia1 ,StrReferencia2 , StrReferencia3 , StrConceptoDocAdicional, StrSucursal , StrCCosto , StrSubCCosto,StrClase,StrMoneda,StrProductoP,StrLoteP,StrLocal,IntTipoDoc,StrTipoEvento,IntCaja,IntCartera,IntCuotas,IntIntervaloCuotas,IntTotalesManual,StrObservaciones,IntValor, InTTotal,IntRetFte,IntRetIva, IntCostoAgregado, IntFletes,IntPorDescuento,DatFecha1,DatFecha2, DatFecha3, DatFecha4"
                StrSql += ",'" & Usuario & "'" & vbCrLf
                StrSql += ",'" & Date.Now.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hora) & "'" & vbCrLf
                StrSql += ",IntValorPar1" & vbCrLf
                StrSql += ",IntValorPar2" & vbCrLf
                StrSql += ",IntValorPar3" & vbCrLf
                StrSql += ",IntValorPar4" & vbCrLf
                StrSql += "," & AgnoActual & vbCrLf
                StrSql += "," & PeriodoActual & vbCrLf
                StrSql += ",StrParametroDoc" & vbCrLf
                StrSql += ",IntConceptoNotasDian" & vbCrLf
                StrSql += ",'" & 0 & "'" & vbCrLf
                StrSql += ",'" & 0 & "'" & vbCrLf
                StrSql += ",'" & 0 & "'" & vbCrLf
                StrSql += "From TblDocumentos" & vbCrLf
                StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
                StrSql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
                StrSql += "AND IntDocumento = " & BDocumento & vbCrLf

                'Creadocumento = Cl_FuncionesBD.TblDocumentosInsertar(StrSql, 1, Msg, Cl_VariablesGlobales.EmpresaActual, BTransaccion, BDocumento, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
                Creadocumento = Cl_FuncionesBD.TblDocumentosInsertar(StrSql, 1, Msg, False, EmpresaActual, TblTransaccion.TxtClave.EditValue, TxtDocumento.EditValue, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)
                Try
                    Dim CmdDescuento = New Cl_EjecutarSQL()

                    If Not IsNothing(obj_variables_globales) Then
                        CmdDescuento.CerrarConexionSQL()
                        CmdDescuento = New Cl_EjecutarSQL(obj_variables_globales)
                    End If

                    Dim dt As DataTable = New DataTable()
                    Dim i As Integer
                    StrSql = Cl_FuncionesBD.GetTblDescuentoFin(BTransaccion, BDocumento, obj_variables_globales)
                    dt = CmdDescuento.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")

                    If dt.Rows.Count > 0 Then
                        For i = 0 To dt.Rows.Count - 1
                            dt.Rows(i)("Fecha") = Cl_FuncionesFecha.SumaFecha(DatFecha.EditValue, DateInterval.Day, dt.Rows(i)("Dias"))
                            Cl_FuncionesBD.CreaDescuentoFin(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), dt.Rows(i)("Fecha"), dt.Rows(i)("DescFin"), dt.Rows(i)("Cpto"), dt.Rows(i)("Dias"), obj_variables_globales)
                        Next
                    End If
                Catch ex As Exception

                End Try
                If Creadocumento Then
                    StrSql = "Update TblDocumentos" & vbCrLf
                    StrSql += "Set DatVencimiento = DatFecha + TblTerceros.intPlazo" & vbCrLf
                    StrSql += ",StrPlazo =  TblTerceros.intPlazo" & vbCrLf
                    StrSql += "From TblDocumentos " & vbCrLf
                    StrSql += "Inner Join TblTerceros On TblDocumentos.strtercero = tblTerceros.StrIdTercero" & vbCrLf
                    StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
                    StrSql += "And IntTransaccion = '" & TblTransaccion.TxtClave.EditValue & "'" & vbCrLf
                    StrSql += "AND IntDocumento = " & TxtDocumento.EditValue & vbCrLf
                    StrSql += "And TblTerceros.intPlazo >0" & vbCrLf
                    ' Cl_Funciones.EjecutaInstruccion(StrSql, 1)

                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                Else
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                End If

            End If
            Return Creadocumento
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try

    End Function

    Private Sub CmdImprimirLote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimirLote.Click
        Dim Docini As Integer
        Dim DocFin As Integer
        Dim Estado As Boolean = False
        Dim formatotmp As Integer = 0
        Dim NumRep As Byte = 0
        Dim NumCopias As Integer = 0
        Try
            ImprimiendoLote = True
            formatotmp = CtrlForma.IntFormato
            CtrlForma.IntFormato = TransaccionG.IntFormatoFactura
            Docini = CInt(Me.TxtDocumento.Text)
            DocFin = CInt(Me.TxtDocumento.Text)
            Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
            Cl_FuncionesForms.RangoImpresionLote("IMPRESION POR LOTE", True, False, False, "", "", Docini, DocFin, Estado, CtrlForma.IntTipoFormato(NumRep), CtrlForma.Destino(NumRep), CtrlForma.IntFormato, CtrlForma.SolicitarImp(NumRep), Cl_VariablesGlobales.RutaDocumentos, False, "", CtrlForma.EnvAnexo, TblTransaccion.TxtClave.Text)
            If Estado Then
                If formatotmp <> CtrlForma.IntFormato Then
                    CtrlForma.EstablecerFormatoImpresion(NumRep, CtrlForma.IntFormato, False)
                End If

                'Proceso para la impresión de Stikers
                Dim Rows As New ArrayList()
                Dim i As Integer
                ' adicina los registros seleccionados a la lista.
                For i = 0 To DgrDetalle.GridView1.SelectedRowsCount() - 1
                    If (DgrDetalle.GridView1.GetSelectedRows()(i) >= 0) Then
                        Rows.Add(DgrDetalle.GridView1.GetDataRow(DgrDetalle.GridView1.GetSelectedRows()(i)))
                    End If
                Next
                ' se valida el numero de copias del formato
                Try
                    NumCopias = Cl_FuncionesBD.GetFormatoCampoInteger(CtrlForma.IntFormato, "IntNrCopias")
                Catch ex As Exception
                    NumCopias = 1
                End Try
                'se valida que minimo tenga una copia 
                If NumCopias = 0 Then
                    NumCopias = 1
                End If
                ' realiza la impresion en lote  segun el numero de copias del formato
                For i = 0 To NumCopias - 1
                    CtrlForma.ImprimirDocLote(NumRep, CInt(Docini), CInt(DocFin), "", Rows, CtrlForma.SolicitarImp(NumRep), CtrlForma.EnvAnexo)
                Next
            End If
            CtrlForma.EstablecerFormato(NumRep, CtrlForma.IntFormato)
            CtrlForma.CargaConsecutivo(1)
            'ojo Vuelve a llamar el documento para aplicar los permisos
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

            ImprimiendoLote = False
        Catch ex As Exception
            ImprimiendoLote = False
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Private Sub RegrabarDocumentos()
        Dim Docini As Integer
        Dim DocFin As Integer
        Dim Estado As Boolean = False
        Dim Procesos As Boolean = False
        Dim Detalle As Boolean = False
        Dim ReprocesarCompraElectronica As Boolean = False
        Dim I As Long
        Dim NumRep As Byte = 0
        Dim TxtCompraElectronica As String
        Try
            'se valida si es compta electronica
            If TransaccionG.IntTipoDocumentoElectronico = 6 Then
                TxtCompraElectronica = "Reprocesar Doc Electrónico"
            Else
                TxtCompraElectronica = ""
            End If

            Docini = CInt(Me.TxtDocumento.Text)
            DocFin = CInt(Me.TxtDocumento.Text)
            Cl_FuncionesForms.RangoImpresionLote("REGRABAR DOCUMENTOS", False, Procesos, Detalle, "Proceso", "Detalle", Docini, DocFin, Estado, CtrlForma.IntTipoFormato(NumRep), CtrlForma.Destino(NumRep), CtrlForma.IntFormato, CtrlForma.SolicitarImp(NumRep), "", ReprocesarCompraElectronica, TxtCompraElectronica)
            If Docini > 0 Then


                For I = Docini To DocFin

                    TxtDocumento.Text = CType(I, String)
                    'Application.DoEvents()
                    'TxtDocumento.EditValue = i

                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

                    If Cl_FuncionesBD.ValidaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
                        If Detalle Then
                            ActualizaDetalleDoc()
                            'Cl_FuncionesBD.ActualizaDetalleDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False, CtrlForma.GBolIvaIncluido)
                        End If
                        CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                        If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(Procesos, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE)) Then
                            '    i += 1
                        Else

                            If Cl_FuncionesForms.MensajeOkCancelar("Documento No Actualizado") = DialogResult.Cancel Then
                                I = DocFin
                            End If

                        End If
                    Else

                    End If
                    'se valida si se activo reprocesar la compra electroónica
                    If ReprocesarCompraElectronica Then
                        CtrlForma.ActualizadetalleCompraElectronica()
                    End If

                Next I
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub EnterFecha() Handles DatFecha.TeclaEnter
        FechaVence()


    End Sub

    Private Sub Pedido_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboPedido.KeyDown

        Pedido_Compartido_KeyDown(CboPedido.Properties.ReadOnly, TransaccionG.IntTransaccionPedido, CboPedido.Text, e.KeyCode, TransaccionG.IntTipoPedido, TblTransaccion.TxtClave.Text, TxtDocumento.Text, TblTercero.TxtClave.Text, TransaccionFacturaE, TblBodega.TxtClave.Text)

        'sE DEBE ELIMINAR ESTE CODIGO LUEGO DE HACER LAS PRUEBAS COMPLETAS ENTRE CARGA DE PEDIDOS DE HAPPGI Y ERP
        'Dim ValidacionDocumento As Boolean = False
        'Dim Condicion As String
        'If CboPedido.Properties.ReadOnly = False Then
        '	Condicion = "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        '	Condicion += "And IntTransaccion = '" & TransaccionG.IntTransaccionPedido & "'" & vbCrLf
        '	Condicion += "And IntDocumento= " & CboPedido.Text
        '	'If e.KeyCode = Keys.F8 Then
        '	'CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, Cl_FuncionesBD.GetTransaccionCampoString(TblTransaccion.TxtClave.Text, "intTransaccionPedido"))
        '	'End If

        '	Select Case e.KeyCode
        '		Case Keys.F8

        '			'Valida si la transaccion de pedidos tiene el parametro de gestion
        '			If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG.IntTransaccionPedido, "IntGestionPedidos") = 1 Then
        '				'se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
        '				'para poder descargar el pedido.
        '				If ValidarPedido(TransaccionG.IntTransaccionPedido, CboPedido.Text) = "1" And (TransaccionG.IntTipoPedido = 3 Or TransaccionG.IntTipoPedido = 2) Then
        '					ValidacionDocumento = True
        '				Else
        '					MsgBox("El Pedido aun no ha sido gestionado", vbOK)
        '				End If
        '			Else
        '				ValidacionDocumento = True
        '			End If

        '			If ValidacionDocumento = True Then
        '				'se valida si el parametro esta activo que controla descargar pedidos por tercero.
        '				If Cl_VariablesGlobales.PedidosSoloTercero Then
        '					'Se valida que el tercero del pedido sea igual al tercero de documento
        '					If Cl_FuncionesBD.GetCampoTablaString("TblDocumentos", "StrTercero", Condicion) = TblTercero.TxtClave.Text Then

        '						CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 0)
        '						'asigna el valor 1 en el campo impresiones de la transacción de pedidos
        '						Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones") + 1)
        '						'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
        '						If TransaccionFacturaE Then
        '							ActualizaDetalleDoc()
        '						End If
        '					Else
        '						Cl_FuncionesForms.MensajeAdvertencia("El Pedido no pertenece al tercero.")
        '					End If
        '				Else
        '					CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 0)
        '					'asigna el valor 1 en el campo impresiones de la transacción de pedidos
        '					Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG.IntTransaccionPedido, CboPedido.Text, "Impresiones") + 1)
        '					'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
        '					If TransaccionFacturaE Then
        '						ActualizaDetalleDoc()
        '					End If
        '				End If


        '			End If

        '		Case Keys.F9
        '			CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 1)


        '		Case Keys.F10

        '			CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, TransaccionG.IntTransaccionPedido, 2)

        '		Case Keys.F11
        '			ActualizarDocumentoPedidoDetalle()
        '	End Select


        'End If
    End Sub
    ''' <summary>
    ''' Evento KeyDown del campo pedido
    ''' se pasa a una función ya que se necesita usar desde el ERP y Happgi
    ''' </summary>
    ''' <param name="CboPedido_ReadOnly">CboPedido.Properties.ReadOnly</param>
    ''' <param name="TransaccionG_IntTransaccionPedido">IntTransaccionPedido</param>
    ''' <param name="Pedido">Pedido</param>
    ''' <param name="KeyCode">KeyCode</param>
    ''' <param name="TransaccionG_IntTipoPedido">IntTipoPedido</param>
    ''' <param name="Transaccion">Transaccion</param>
    ''' <param name="Documento">Documento</param>
    ''' <param name="Tercero">Tercero</param>
    ''' <param name="TransaccionFacturaE">TransaccionFacturaE</param>
    ''' <param name="Bodega">Bodega</param>
    Public Sub Pedido_Compartido_KeyDown(CboPedido_ReadOnly As Boolean, TransaccionG_IntTransaccionPedido As String, Pedido As String, KeyCode As String, TransaccionG_IntTipoPedido As Short, Transaccion As String, Documento As String, Tercero As String, TransaccionFacturaE As Boolean, Bodega As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

        Dim ValidacionDocumento As Boolean = False
        Dim Condicion As String

        Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
        Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
        Dim PedidosSoloTercero As Boolean = Cl_VariablesGlobales.PedidosSoloTercero

        If Not IsNothing(obj_variables_globales) Then
            EmpresaActual = obj_variables_globales.EmpresaActual
            IdAplicativo = obj_variables_globales.IdAplicativo
            PedidosSoloTercero = obj_variables_globales.PedidosSoloTercero
        End If


        If CboPedido_ReadOnly = False Then
            Condicion = "WHERE IntEmpresa=" & EmpresaActual & vbCrLf
            Condicion += "And IntTransaccion = '" & TransaccionG_IntTransaccionPedido & "'" & vbCrLf
            Condicion += "And IntDocumento= " & Pedido
            'If e.KeyCode = Keys.F8 Then
            'CargarDetallePedido(TblTransaccion.TxtClave.Text, TxtDocumento.Text, Cl_FuncionesBD.GetTransaccionCampoString(TblTransaccion.TxtClave.Text, "intTransaccionPedido"))
            'End If

            If Not IsNothing(obj_variables_globales) Then 'Si es WEB, debe ingresar a cargar estos datos
                Dim Trn As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion, 0, obj_variables_globales)
                'convierte el DataTable al objeto
                TransaccionG = Trn.DataTableToList(Of TblTransacciones)().FirstOrDefault()
                Dim Doc As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", Transaccion, Documento, obj_variables_globales)
                'convierte el DataTable al objeto
                DocumentoG = Doc.DataTableToList(Of TblDocumentos)().FirstOrDefault()
                TblTercero.TxtClave.Text = Tercero
                TblTransaccion.TxtClave.Text = Transaccion
                CboPedido.Text = Pedido
                TblBodega.TxtClave.Text = Bodega
                TxtDocumento.Text = Documento
            End If
            'se valida si el documento ya fue sincronizado a la Dian
            If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, obj_variables_globales) Then
                Select Case KeyCode

                    Case Keys.F8

                        'Valida si la transaccion de pedidos tiene el parametro de gestion
                        If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG_IntTransaccionPedido, "IntGestionPedidos", obj_variables_globales) = 1 Then
                            'se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
                            'para poder descargar el pedido.
                            If ValidarPedido(TransaccionG_IntTransaccionPedido, Pedido, obj_variables_globales) = "1" And (TransaccionG_IntTipoPedido = 3 Or TransaccionG_IntTipoPedido = 2) Then
                                ValidacionDocumento = True
                            Else
                                'MsgBox("El Pedido aun no ha sido gestionado", vbOK)
                                Throw New ApplicationException("El Pedido aun no ha sido gestionado")
                            End If
                        Else
                            ValidacionDocumento = True
                        End If

                        If ValidacionDocumento = True Then
                            'se valida si el parametro esta activo que controla descargar pedidos por tercero.
                            If PedidosSoloTercero Then
                                'Se valida que el tercero del pedido sea igual al tercero de documento
                                If Cl_FuncionesBD.GetCampoTablaString("TblDocumentos", "StrTercero", Condicion, obj_variables_globales) = Tercero Then

                                    CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 0, obj_variables_globales)
                                    'asigna el valor 1 en el campo impresiones de la transacción de pedidos
                                    Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones", obj_variables_globales) + 1, obj_variables_globales)
                                    'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
                                    If TransaccionFacturaE Then
                                        If IdAplicativo <> 23 Then 'Si es happgi,no debe ingresar a este metodo
                                            ActualizaDetalleDoc(obj_variables_globales)
                                        End If
                                    End If
                                    'se valida si es happgi para que no realice este proceso
                                    If IdAplicativo <> 23 Then
                                        CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                                    End If
                                Else
                                    Throw New ApplicationException("El Pedido no pertenece al tercero.")
                                    'Cl_FuncionesForms.MensajeAdvertencia("El Pedido no pertenece al tercero.")
                                End If
                            Else
                                CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 0, obj_variables_globales)
                                'asigna el valor 1 en el campo impresiones de la transacción de pedidos
                                Cl_FuncionesBD.SetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(TransaccionG_IntTransaccionPedido, Pedido, "Impresiones", obj_variables_globales) + 1, obj_variables_globales)
                                'actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
                                If TransaccionFacturaE Then
                                    'JAFM Validar si es necesario hacer esto aqui con happgi ActualizaDetalleDoc()
                                End If
                                'se valida si es happgi para que no realice este proceso
                                If IdAplicativo <> 23 Then
                                    CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                                End If

                            End If


                        End If

                    Case Keys.F9
                        CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 1, obj_variables_globales)
                        'se valida si es happgi para que no realice este proceso
                        If IdAplicativo <> 23 Then
                            CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                        End If

                    Case Keys.F10

                        CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 2, obj_variables_globales)
                        'se valida si es happgi para que no realice este proceso
                        If IdAplicativo <> 23 Then
                            CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                        End If
                    Case Keys.F11
                        ActualizarDocumentoPedidoDetalle(obj_variables_globales)
                        'se valida si es happgi para que no realice este proceso
                        If IdAplicativo <> 23 Then
                            CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
                        End If
                End Select

            Else
                If IdAplicativo <> 23 Then
                    Throw New ApplicationException("El documento ya fue sincronizado a la DIAN")
                    'Cl_FuncionesForms.MensajeAdvertencia("El documento ya fue sincronizado a la DIAN")
                End If

            End If


        End If

    End Sub

    Private Sub TxtTransRef_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtTransRef.KeyDown, DocRef1.KeyDown
        If e.KeyCode = Keys.F5 Then
            DocRef1.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TxtTransRef.Text) + 1
        End If
    End Sub

    Private Sub TxtPorDescuento1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtPorDescuento1.KeyDown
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


    Private Sub Vinculado_TeclaEnter(ByVal Sender As Object) Handles TblDependencia1.TeclaEnter
        Try
            If TblDependencia1.TxtClave.Text <> "0" Then
                If CtrlForma.MbytVendedorUsr1 = 0 Then


                    TblVendedor.TxtClave.Text = Cl_FuncionesBD.GetVinculadoCampoString(TblTercero.TxtClave.Text, TblDependencia1.TxtClave.Text, "StrVendedor")
                    TblVendedor.TxtClave.SelectAll()
                End If
            Else
                '722667
                If TblVendedor.TxtClave.Text = "" Then
                    TblVendedor.TxtClave.Text = Cl_FuncionesBD.GetTerceroVendedor(TblTercero.TxtClave.Text) 'Cl_FuncionesBD.GetVinculadoCampoString(TblTercero.TxtClave.Text, TblDependencia1.TxtClave.Text, "StrVendedor")
                    TblVendedor.TxtClave.SelectAll()
                End If
            End If

            Dim bodega_dep As String
            bodega_dep = Cl_FuncionesBD.GetVinculadoCampoString(TblTercero.TxtClave.Text, TblDependencia1.TxtClave.Text, "StrBodega")

            '690476 - si tiene una bodega diferente a 0 en la dependencia esa se pone como definida en el encabezado.
            If bodega_dep <> Nothing Then

                If bodega_dep <> "0" Then
                    TblBodega.TxtClave.Text = bodega_dep
                    TblBodega.TxtClave.SelectAll()
                Else
                    If TransaccionG.StrBodegaDef <> TblBodega.TxtClave.Text Then
                        TblBodega.TxtClave.Text = TransaccionG.StrBodegaDef
                        TblBodega.TxtClave.SelectAll()
                    End If
                End If
            End If


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub ChkIvaIncluido_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ChkIvaIncluido.KeyDown
        Try
            If CmdGrabar.Enabled Then
                If e.KeyCode = Keys.F5 Then
                    If MsgBox("Esta Seguro de Aplicar iva incluido a todos los productos", vbYesNo) = vbYes Then
                        ActualizaDetalleDoc()
                        'Cl_FuncionesBD.ActualizaDetalleDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, CtrlForma.GBolIvaIncluido)
                        CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                        CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
                        CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
                    End If
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub TblBodega_Cambia(sender As Object, e As EventArgs) Handles TblBodega.Cambia
        Cl_VariablesGlobales.BodegaActual = TblBodega.TxtClave.Text
        If Cl_VariablesGlobales.PedidoXBodega Then
            If CboPedido.Enabled = True Then
                If Len(TblTercero.TxtClave.Text) > 0 Then
                    CtrlForma.CargarCboPedido()
                End If
            End If
        End If
    End Sub


    Private Sub Campos1_TeclaEnter(ByVal Sender As Object) Handles TblTercero.TeclaEnter, TblDependencia1.TeclaEnter, DatFecha.TeclaEnter, TxtPlazo.TeclaEnter, TxtTransRef.TeclaEnter, TxtPorDescuento1.TeclaEnter, TxtPeriodoCartera.TeclaEnter, TxtAnoCartera.TeclaEnter, TblVendedor.TeclaEnter, TblTerceroAux.TeclaEnter, TblLocal.TeclaEnter, TblFDePagoDian.TeclaEnter, TblClase.TeclaEnter, TblBodegaD.TeclaEnter, TblBodega.TeclaEnter, DocRef1.TeclaEnter, DatVence.TeclaEnter, ChkIvaIncluido.TeclaEnter, ChkCartera.TeclaEnter, CboPedido.TeclaEnter
        Try
            If Sender.tabindex = PcamposTab0 Then
                CtrlForma.CambiaPagina(1)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Campo_TeclaEnter(ByVal Sender As Object) Handles TblReferencia.TeclaEnter

        Try
            'Valida si la opción parametrizada en Contrato
            If TransaccionG.IntOpControlReferencia = 0 Then
                If Cl_FuncionesBD.TerceroReferenciaValida(TblTercero.TxtClave.Text, TblReferencia.TxtClave.Text, Date.Now.Date) = False Then
                    If Cl_FuncionesBD.GetEmpresaCampoByte("IntCasoValidaContrato") = 1 Then
                        Cl_FuncionesForms.MensajeCritico("Tercero Referencia Invalido")
                        Select Case TransaccionG.IntControlReferencia
                            Case 0, 1
                                If Sender.tabindex = PcamposTab0 Then
                                    CtrlForma.CambiaPagina(1)
                                End If
                            Case 2
                                TblReferencia.Focus()
                        End Select

                    End If
                End If
            Else
                'Valida si la opción parametrizada por Maestro
                If Cl_FuncionesBD.ValidaReferencia(TblTercero.TxtClave.Text, TblReferencia.TxtClave.Text) = False Then
                    Cl_FuncionesForms.MensajeCritico("Tercero Referencia Invalido")
                    Select Case TransaccionG.IntControlReferencia
                        Case 0, 1
                            If Sender.tabindex = PcamposTab0 Then
                                CtrlForma.CambiaPagina(1)
                            End If
                        Case 2
                            TblReferencia.Focus()
                    End Select
                End If
            End If





        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Campos2_TeclaEnter(ByVal Sender As Object) Handles DatFecha3.TeclaEnter, DatFecha4.TeclaEnter, TxtReferencia3.TeclaEnter, TxtReferencia2.TeclaEnter, TxtReferencia1.TeclaEnter, TxtCuotas.TeclaEnter, TxtConceptosDIAN.TeclaEnter, TxtCampo1.TeclaEnter, TblTransportador.TeclaEnter, TblTipoEvento.TeclaEnter, TblSucursal.TeclaEnter, TblSubCCosto.TeclaEnter, TblParametro1.TeclaEnter, TblMoneda.TeclaEnter, TblConceptoDocAdicional.TeclaEnter, TblCCosto.TeclaEnter, DatFecha2.TeclaEnter, DatFecha1.TeclaEnter, CboIntervaloCuotas.TeclaEnter
        Try
            If Sender.tabindex = PcamposTab1 Then
                CtrlForma.CambiaPagina(2)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Campos3_TeclaEnter(ByVal Sender As Object) Handles TxtCostoProd.TeclaEnter, TxtCantidadProd.TeclaEnter, TxtBaseProd.TeclaEnter, TblProductoP.TeclaEnter
        Try
            If Sender.tabindex = PcamposTab2 Then
                CtrlForma.CambiaPagina(3)
            End If

            TblLoteP.CampoClave1 = TblProductoP.TxtClave.Text
            Cl_VariablesGlobales.GStrCampoClave1 = TblProductoP.TxtClave.Text
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub FechaVence()
        Dim dias As Double
        Try
            dias = CType(TxtPlazo.Text, Double)
        Catch ex As Exception
            dias = 0
        End Try

        Try
            DatVence.Text = DateAdd(DateInterval.Day, dias, DatFecha.DateTime.Date)
        Catch ex As Exception

        End Try
        'DatVence1.EditValue = Cl_FuncionesFecha.SumaFecha(DatFecha.EditValue, DateInterval.Day, TxtPlazo1.EditValue)
    End Sub
    Private Function Plazo(ByVal Fecha As Date, ByVal Vence As Date) As Long

        'TxtPlazo1.Text = DateDiff(DateInterval.Day, DatFecha.DateTime.Date, DatVence.DateTime.Date)
        Try
            Return DateDiff(DateInterval.Day, Fecha.Date, Vence.Date)
        Catch ex As Exception
            Return 0
        End Try

    End Function
    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click

        '[770369] Se agrega para que al anular un documento siempre ponga todos los valores de las retenciones en 0
        Dim intTotalesManuales As Integer = 0

        Try
            CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
            If Cl_FuncionesBD.ValidaModificarDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text)) Then
                CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
                If FuncionesBd.AnulaDocumento(Me, TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), 1, True) Then
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text), True)
                    If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, intTotalesManuales, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE)) Then
                    End If
                    'Call Cl_FuncionesBD.AnulaEnsamble(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text))
                    TxtFletes.Text = ""
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text), True)
                    CtrlForma.EliminarDocumentoFE(TblTransaccion.TxtClave.Text, Val(TxtDocumento.Text))
                End If
            Else
                Cl_FuncionesForms.MensajeCritico("Este documento ya fue sincronizado a Facturación Electrónica.")
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub DgrDetalle_NuevaFila(ByVal sender As Object) Handles DgrDetalle.NuevaFila
        Try
            CtrlForma.NuevaFila()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub DgrDetalle_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles DgrDetalle.ValidateRow

        CtrlForma.CalculaValores()


    End Sub
    Private Sub Transaccion_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTransaccion.RecibeFoco
        'TxtDocumento.Enabled = False

    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PTransaccion"></param>
    ''' <param name="PDocumento"></param>
    ''' <param name="PTransaccionPed"></param>
    ''' <param name="PTipo">0: Pedido Actual,1 Pedidos del Tercero</param>
    ''' <remarks></remarks>
    Private Sub CargarDetallePedido(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PTransaccionPed As String, ByVal PTipo As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim PStrPedido As String
        Dim PintTotalizaPedido1 As Byte
        Dim PrStrTercero As String
        Dim StrProducto As String
        Dim StrLote As String
        Dim StrTalla As String
        Dim StrColor As String
        Dim StrLoteInv As String
        Dim StrTallaInv As String
        Dim StrColorInv As String
        Dim StrBodega As String
        Dim StrBodegaInv As String = "0"
        Dim PrIntCantidad As Double
        Dim PrIntvalorU As Double
        Dim PrPorDescuento As Double
        'Dim Registro As Integer
        Dim PrStrSerie As String
        Dim PrStrSerie1 As String
        Dim PrStrSerie2 As String
        Dim PrStrSerie3 As String
        Dim IntFactor As Single
        Dim PDatFecha1 As Date
        Dim PDatFecha2 As Date
        'Dim PDatFecha1 As Nullable(Of DateTime)
        'Dim PDatFecha2 As Nullable(Of DateTime)
        Dim PbolInserta As Boolean
        Dim a As String = ""
        Dim PstrTransaccion As String
        Dim PintDocumento As Long
        Dim PstrSucursal As String
        Dim PstrCCosto As String
        Dim PstrSubCCosto As String
        Dim PstrSucursalDet As String
        Dim PstrCCostoDet As String
        Dim PstrSubCCostoDet As String

        Dim PintSaldo As Double

        Dim Vinculado As String
        Dim StrVendedor As String
        Dim StrDescripcion1 As String
        Dim StrSql As String
        Dim Msg As String = ""
        Dim StrMonedaProd As String


        Dim StrUnidad As String
        Dim IntCantidadInv As Double
        Dim PbolProductoGratis As Boolean
        Dim PintBase As Double
        Dim IntVrCosto As Decimal = 0
        Dim StrUbicacion As String

        Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
        Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
        Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
        Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
        Dim PedidoXLote As Boolean = Cl_VariablesGlobales.PedidoXLote
        Dim PedidoParcial As Boolean = Cl_VariablesGlobales.PedidoParcial
        Dim PedidoXColor As Boolean = Cl_VariablesGlobales.PedidoXColor
        Dim PedidoXTalla As Boolean = Cl_VariablesGlobales.PedidoXTalla
        Dim PedidoXSerie1 As Boolean = Cl_VariablesGlobales.PedidoXSerie1
        Dim PedidoXSerie As Boolean = Cl_VariablesGlobales.PedidoXSerie
        Dim PedidoXVinculado As Boolean = Cl_VariablesGlobales.PedidoXVinculado
        Dim IntKardexAutomatico As Boolean = Cl_VariablesGlobales.IntKardexAutomatico
        Dim PedidoSoloSaldo As Boolean = Cl_VariablesGlobales.PedidoSoloSaldo
        Dim PedidoXBodega As Boolean = Cl_VariablesGlobales.PedidoXBodega
        Dim FechaNula As Date = Cl_VariablesGlobales.FechaNula
        Dim PedidoCargaCeros As Boolean = Cl_VariablesGlobales.PedidoCargaCeros

        If Not IsNothing(obj_variables_globales) Then
            EmpresaActual = obj_variables_globales.EmpresaActual
            IdAplicativo = obj_variables_globales.IdAplicativo
            PeriodoActual = obj_variables_globales.PeriodoActual
            AgnoActual = obj_variables_globales.AgnoActual
            PedidoXLote = obj_variables_globales.PedidoXLote
            PedidoParcial = obj_variables_globales.PedidoParcial
            PedidoXColor = obj_variables_globales.PedidoXColor
            PedidoXTalla = obj_variables_globales.PedidoXTalla
            PedidoXSerie1 = obj_variables_globales.PedidoXSerie1
            PedidoXSerie = obj_variables_globales.PedidoXSerie
            PedidoXVinculado = obj_variables_globales.PedidoXVinculado
            PedidoSoloSaldo = obj_variables_globales.PedidoSoloSaldo
            PedidoXBodega = obj_variables_globales.PedidoXBodega
            IntKardexAutomatico = obj_variables_globales.IntKardexAutomatico
            FechaNula = obj_variables_globales.FechaNula
            PedidoCargaCeros = obj_variables_globales.PedidoCargaCeros
        End If

        Try


            Dim BProducto As String
            BProducto = ""
            'Select Case PTipo
            '	Case 0
            '		If IsNothing(obj_variables_globales) Then 'If IdAplicativo <> 23 Then
            '			a = MsgBox("Desea Cargar El Pedido", vbYesNo)
            '		End If
            '	Case 1
            '		If IsNothing(obj_variables_globales) Then 'If IdAplicativo <> 23 Then
            '			a = MsgBox("Desea Cargar Los Pedidos del Tercero", vbYesNo)
            '		End If
            '	Case 2
            '		Cl_FuncionesForms.CargarTabla("TblProductos", BProducto, "Selección de Producto")
            '		If Len(BProducto) = 0 Then
            '			Exit Sub

            '		End If
            '		If IsNothing(obj_variables_globales) Then 'If IdAplicativo <> 23 Then
            '			a = MsgBox("Desea Cargar Los Pedidos del Tercero para el producto", vbYesNo)
            '		End If

            'End Select

            If Not IsNothing(obj_variables_globales) Then 'If IdAplicativo = 23 Then 'Se agrega la condición de happgi para que no tenga que hacer la pregunta cuando viene del erp
                a = 6
            End If

            ' PintTotalizaPedido1 = Cl_FuncionesBD.GetEmpresaCampoByte("IntTotalizaPedido")
            PintTotalizaPedido1 = 1

            ' Se pode id a los pedidos para poner el orden
            If a = vbYes Then

                'Validación del control de Periodo
                If TransaccionG.IntControlPeriodo = 1 Then
                    'Actualiza los pedidos
                    Dim i As Integer
                    Dim FechaFinal As Date
                    FechaFinal = Cl_FuncionesBD.GetDocumentoCampoFecha(PTransaccionPed, CLng(CboPedido.Text), "DatFecha", obj_variables_globales)
                    Dim mes = Cl_FuncionesFecha.Mes(FechaFinal) - 1
                    For i = mes To PeriodoActual
                        Dim Proceso As New Cl_FuncionesBD(Me)
                        Proceso.GeneraSaldosPedido(0, AgnoActual, i, 0, 0, True, obj_variables_globales)
                    Next i
                End If

                PStrPedido = CboPedido.Text
                StrSql = "SELECT TblSaldoPedidos.IntTransaccion as Transaccion" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrTercero as TerceroEnca" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrProducto as Producto" & vbCrLf
                'StrSql += ",TblDetalleDocumentos.IntId as IntId" & vbCrLf

                If PedidoXLote = True Then
                    StrSql += ",TblSaldoPedidos.StrLote As Lote" & vbCrLf
                Else
                    StrSql += ", TblDetalleDocumentos.StrLote as Lote" & vbCrLf
                End If

                StrSql += ",TblSaldoPedidos.StrTalla As Talla" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrColor As Color" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrUbicacion as Ubicacion" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntValor As Valor" & vbCrLf
                'StrSql += ",Sum(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf

                ' Se agrega para que cuando se descargue pedidos desde Happgi o WMS Happgi, la cantidad que se inserte sea la de IntCantidadDoc del detalle
                'If IsNothing(obj_variables_globales) Then 'If Cl_VariablesGlobales.IdAplicativo <> 23 Or Cl_VariablesGlobales.IdAplicativo <> 28 Then
                If IdAplicativo <> 28 Then
                    StrSql += ",(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf
                Else
                    StrSql += ",TblDetalleDocumentos.IntCantidadDoc As Saldo" & vbCrLf
                End If

                StrSql += ",TblDetalleDocumentos.IntPorDescuento As PorDescuento" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrSerie As Serie" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntDocumento As Documento" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntBodega As Bodega" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrVinculado As Vinculado" & vbCrLf
                'StrSql += ",TblSaldoPedidos.StrDVendedor As Vendedor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrVendedor As Vendedor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrTercero As Tercero" & vbCrLf
                If PedidoXSerie1 = True Then
                    StrSql += ",TblDetalleDocumentos.StrSerie1 As Serie1" & vbCrLf
                End If
                If CtrlForma.MbytManejaSerie2 = 1 Then
                    StrSql += ",TblDetalleDocumentos.StrSerie2 As Serie2" & vbCrLf
                End If
                If CtrlForma.MbytManejaSerie3 = 1 Then
                    StrSql += ",TblDetalleDocumentos.StrSerie3 As Serie3" & vbCrLf
                End If
                StrSql += ",TblDetalleDocumentos.IntFactor As Factor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.DatFecha1 As Fecha1" & vbCrLf
                StrSql += ",TblDetalleDocumentos.DatFecha2 As Fecha2" & vbCrLf

                StrSql += ",min(TblDetalleDocumentos.IntId) As IntId" & vbCrLf
                'StrSql += ",isnull(TblDetalleDocumentos.StrDescripcion1,'') as Descripcion1" & vbCrLf
                StrSql += ",Min(TblDetalleDocumentos.StrDescripcion1) as Descripcion1" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrSucursal as Sucursal" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrCCosto as CCosto" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrSubCCosto as SubCCosto" & vbCrLf

                StrSql += ",TblDetalleDocumentos.IntGratis as Gratis" & vbCrLf
                StrSql += ",SUM (TblDetalleDocumentos.IntVlrBaseImpto) as VlrBaseImpto" & vbCrLf
                StrSql += ",TblDetalleDocumentos. StrUnidad as Unidad " & vbCrLf

                StrSql += "From QrySaldoPedidos As TblSaldoPedidos" & vbCrLf
                StrSql += "Left Join TblDetalleDocumentos On TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDetalleDocumentos.IntDocumento And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf

                '[812484] Se agrega al Join para que consulte correctamente la información cuando no se maneja pedido por Serie, Lote u otra opcion
                StrSql += "And TblSaldoPedidos.intid = TblDetalleDocumentos.IntId" & vbCrLf

                If PedidoXSerie = True Then
                    StrSql += "And TblSaldoPedidos.StrSerie = TblDetalleDocumentos.StrSerie" & vbCrLf
                End If
                If PedidoXLote = True Then
                    StrSql += "And TblSaldoPedidos.Strlote = TblDetalleDocumentos.StrLote" & vbCrLf
                End If
                If PedidoXColor = True Then
                    StrSql += "And TblSaldoPedidos.StrColor = TblDetalleDocumentos.StrColor" & vbCrLf
                End If

                If PedidoXTalla = True Then
                    StrSql += "And TblSaldoPedidos.StrTalla = TblDetalleDocumentos.StrTalla" & vbCrLf
                End If

                If PedidoXVinculado = True Then
                    StrSql += "And TblSaldoPedidos.StrVinculado = TblDetalleDocumentos.StrVinculado" & vbCrLf
                End If

                StrSql += "Where TblSaldoPedidos.IntEmpresa = " & EmpresaActual & vbCrLf
                Select Case PTipo
                    Case 0
                        StrSql += "And TblSaldoPedidos.IntDocumento = " & CLng(CboPedido.Text) & vbCrLf
                    Case 1
                        StrSql += "And TblSaldoPedidos.StrTercero = '" & TblTercero.TxtClave.Text & "'" & vbCrLf
                    Case 2
                        StrSql += "And TblSaldoPedidos.StrTercero = '" & TblTercero.TxtClave.Text & "'" & vbCrLf
                        StrSql += "And TblSaldoPedidos.StrProducto = '" & BProducto & "'" & vbCrLf
                End Select


                StrSql += "And TblSaldoPedidos.IntTransaccion = '" & PTransaccionPed & "'" & vbCrLf
                If PedidoCargaCeros Then
                    StrSql += "And (TblSaldoPedidos.IntSaldoFinal > 0 or (TblSaldoPedidos.IntSaldoFinal = 0 and TblSaldoPedidos.IntSaldoAnterior = 0))" & vbCrLf
                Else
                    StrSql += "And TblSaldoPedidos.IntSaldoFinal > 0 " & vbCrLf
                End If

                StrSql += "And TblSaldoPedidos.IntAno = " & AgnoActual & vbCrLf
                StrSql += "And TblSaldoPedidos.Intperiodo = " & PeriodoActual & vbCrLf
                StrSql += "GROUP BY TblSaldoPedidos.IntTransaccion" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrTercero" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrProducto" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrLote" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrTalla" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrColor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrUbicacion" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntValor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.IntPorDescuento" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrSerie" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntDocumento" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntBodega" & vbCrLf
                StrSql += ",TblSaldoPedidos.StrVinculado" & vbCrLf
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc" & vbCrLf
                StrSql += ",TblSaldoPedidos.IntSaldoFinal" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrVendedor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrTercero" & vbCrLf
                StrSql += ",TblDetalleDocumentos.IntFactor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.DatFecha1" & vbCrLf
                StrSql += ",TblDetalleDocumentos.DatFecha2" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrSucursal" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrCCosto" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrSubCCosto" & vbCrLf
                StrSql += ",TblDetalleDocumentos.IntGratis " & vbCrLf
                StrSql += ",TblDetalleDocumentos. StrUnidad  " & vbCrLf

                If PedidoXSerie1 = True Then
                    StrSql += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
                End If

                If PedidoXLote = False Then
                    StrSql += ", TblDetalleDocumentos.StrLote " & vbCrLf
                End If

                If CtrlForma.MbytManejaSerie2 = 1 Then
                    StrSql += ",TblDetalleDocumentos.StrSerie2" & vbCrLf
                End If

                If CtrlForma.MbytManejaSerie3 = 1 Then
                    StrSql += ",TblDetalleDocumentos.StrSerie3" & vbCrLf
                End If


                ' StrSql += "ORDER BY TblDetalleDocumentos.IntId" & vbCrLf

                StrSql += "ORDER BY Min(TblDetalleDocumentos.IntId)" & vbCrLf

                Dim Cmd As Cl_EjecutarSQL
                Dim Lector As DataTable
                Dim Valida As Boolean
                Cmd = New Cl_EjecutarSQL(obj_variables_globales)

                Lector = New DataTable
                Lector = Cmd.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")
                Dim precioMaestro As Double
                Dim MensajeAlerta As String
                Dim J As Integer

                If Lector.Rows.Count = 0 Then
                    Cl_FuncionesForms.MensajeSatisfactorio("No hay Pedidos Pendientes", obj_variables_globales)
                    Exit Sub
                End If

                'Cl_Funciones.IniciarBarrarProgreso("Insertando " & Lector.Rows.Count & " registros", True, False)

                For J = 0 To Lector.Rows.Count - 1
                    Try
                        'se inicia la variable en cero para cada ciclo
                        PrIntvalorU = 0

                        PstrTransaccion = Lector.Rows(J)("Transaccion")
                        Try
                            PrStrTercero = Lector.Rows(J)("Tercero")
                        Catch ex As Exception
                            PrStrTercero = "0"
                        End Try

                        StrProducto = Lector.Rows(J)("Producto")

                        Try
                            StrBodega = Lector.Rows(J)("Bodega")
                        Catch ex As Exception
                            StrBodega = "0"
                        End Try

                        Try
                            StrLote = Lector.Rows(J)("lote")
                        Catch ex As Exception
                            StrLote = "0"
                        End Try

                        Try
                            StrTalla = Lector.Rows(J)("Talla")
                        Catch ex As Exception
                            StrTalla = "0"
                        End Try

                        Try
                            StrColor = Lector.Rows(J)("Color")
                        Catch ex As Exception
                            StrColor = "0"
                        End Try

                        Try
                            StrUbicacion = Lector.Rows(J)("Ubicacion")
                        Catch ex As Exception
                            StrUbicacion = "0"
                        End Try


                        Try
                            IntFactor = Lector.Rows(J)("Factor")
                        Catch ex As Exception
                            IntFactor = 1
                        End Try

                        PDatFecha1 = If(IsDate(Lector.Rows(J)("Fecha1")), Lector.Rows(J)("Fecha1"), FechaNula)
                        PDatFecha2 = If(IsDate(Lector.Rows(J)("Fecha2")), Lector.Rows(J)("Fecha2"), FechaNula)
                        PintDocumento = Lector.Rows(J)("Documento")



                        PrIntCantidad = Lector.Rows(J)("Saldo")
                        Try
                            PrPorDescuento = Lector.Rows(J)("PorDescuento")
                        Catch ex As Exception
                            PrPorDescuento = 0
                        End Try

                        PrStrSerie = J

                        If PedidoXSerie = True Then
                            PrStrSerie = Lector.Rows(J)("Serie")
                        End If
                        'IntValorUnitarioTr = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntPrecioUnitario")



                        Valida = True
                        If Cl_FuncionesBD.GetTransaccionCampoByte(TransaccionG.IntTransaccionPedido, "IntGestionPedidos", obj_variables_globales) = 1 Then
                            If ValidarPedido(PTransaccionPed, PintDocumento, obj_variables_globales) = "1" And (TransaccionG.IntTipoPedido) = 3 Or (TransaccionG.IntTipoPedido = 2) Then
                                Valida = True
                            Else
                                'MsgBox("El Pedido " & PintDocumento & " no ha sido gestionado", vbOK)
                                Throw New ApplicationException("El Pedido " & PintDocumento & " no ha sido gestionado")
                                Valida = False
                            End If
                        End If
                        If Valida Then

                            PrStrSerie1 = PintDocumento
                            If PedidoXSerie1 = True Then
                                PrStrSerie1 = Lector.Rows(J)("Serie1")

                            End If

                            If CtrlForma.MbytManejaSerie2 = 1 Then
                                PrStrSerie2 = Lector.Rows(J)("Serie2")
                            Else
                                PrStrSerie2 = "0"
                            End If

                            If CtrlForma.MbytManejaSerie3 = 1 Then
                                PrStrSerie3 = Lector.Rows(J)("Serie3")
                            Else
                                PrStrSerie3 = "0"
                            End If


                            Vinculado = Lector.Rows(J)("Vinculado")
                            Try
                                StrVendedor = Lector.Rows(J)("Vendedor")
                            Catch ex As Exception
                                StrVendedor = "0"
                            End Try

                            Try
                                StrDescripcion1 = CStr(Lector.Rows(J)("Descripcion1"))
                            Catch ex As Exception
                                StrDescripcion1 = ""
                            End Try



                            PbolInserta = True
                            If PedidoXBodega Then
                                StrBodegaInv = StrBodega
                            Else
                                StrBodegaInv = TblBodega.TxtClave.Text
                            End If
                            If PedidoSoloSaldo = True And (TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4) Then

                                If PedidoXLote Then
                                    StrLoteInv = StrLote
                                Else
                                    StrLoteInv = "0"
                                End If

                                If PedidoXTalla Then
                                    StrTallaInv = StrTalla
                                Else
                                    StrTallaInv = "0"
                                End If
                                If PedidoXColor Then
                                    StrColorInv = StrColor
                                Else
                                    StrColorInv = "0"
                                End If

                                PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(StrProducto, StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, StrUbicacion, PedidoXLote, PedidoXTalla, PedidoXColor, True, obj_variables_globales)

                                '
                                If (TransaccionG.IntControlExistencias = 3) Then
                                    Dim Respuesta As Byte
                                    Dim Pmensaje As String = ""

                                    Respuesta = Cl_FuncionesDoc.ValidaCantidad(PTransaccion, TransaccionG.IntMensajeMAx, TransaccionG.IntMensajeMin, TransaccionG.IntTipoTransaccion, TransaccionG.IntControlExistencias, TransaccionG.IntManEnsamble, StrProducto, Lector.Rows(J)("Unidad"), StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, Respuesta, Pmensaje, PrIntCantidad, TransaccionG.IntCantidadMinima, "0", obj_variables_globales)
                                    If Respuesta <> 0 Then
                                        Cl_FuncionesForms.MensajeCritico(Pmensaje, obj_variables_globales)
                                        PbolInserta = False
                                    End If
                                End If

                                '787276 - Se añade condición Or dado que se estaba validando inventario cuando la transacción no tenía  este manejo pero el producto tenia manejo de kardex.
                                If Cl_FuncionesBD.GetProductoCampoByte(StrProducto, "IntKardex", obj_variables_globales) = 0 Or TransaccionG.IntControlExistencias = 0 Then
                                    PintSaldo = PrIntCantidad
                                End If
                                If PintSaldo < PrIntCantidad Then


                                    If PedidoParcial = True And PintSaldo > 0 Then
                                        PrIntCantidad = PintSaldo
                                    Else
                                        'Cl_Funciones.PararBarraProgreso()
                                        a = "Saldo Inexistente para el pedido" & vbCrLf
                                        a = a & "Producto: " & StrProducto & " - " & Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrDescripcion", obj_variables_globales) & vbCrLf
                                        a = a & "Saldo:    " & PintSaldo & vbCrLf
                                        a = a & "Pedido:   " & PrIntCantidad & vbCrLf
                                        Cl_FuncionesForms.MensajeCritico(a, obj_variables_globales)
                                        PbolInserta = False

                                        '[755097] Se agrega esta línea para finalizar la iteración actual si el producto no tiene saldo.
                                        'Cl_Funciones.IniciarBarrarProgreso("Insertando " & Lector.Rows.Count & " registros", True, False)
                                        Continue For
                                    End If
                                End If
                            End If

                            If TransaccionG.IntControlFechaLote = 1 And StrLote <> "0" Then
                                If Cl_FuncionesBD.GetLoteCampoFecha(StrLote, StrProducto, "DatVencimiento", obj_variables_globales) < DocumentoG.DatFecha Then
                                    a = "Lote Vencido para :" & vbCrLf
                                    a = a & "Producto " & StrProducto & vbCrLf
                                    a = a & "Lote    " & StrLote & vbCrLf
                                    Cl_FuncionesForms.MensajeCritico(a, obj_variables_globales)
                                    PbolInserta = False
                                End If
                            End If


                            PstrSucursal = Cl_FuncionesBD.GetDocumentoCampoString(PstrTransaccion, PintDocumento, "StrSucursal", obj_variables_globales)
                            PstrCCosto = Cl_FuncionesBD.GetDocumentoCampoString(PstrTransaccion, PintDocumento, "StrCCosto", obj_variables_globales)
                            PstrSubCCosto = Cl_FuncionesBD.GetDocumentoCampoString(PstrTransaccion, PintDocumento, "StrSubCCosto", obj_variables_globales)
                            Try
                                PstrSucursalDet = Lector.Rows(J)("Sucursal")
                            Catch ex As Exception
                                PstrSucursalDet = "0"
                            End Try

                            Try
                                PstrCCostoDet = Lector.Rows(J)("CCosto")
                            Catch ex As Exception
                                PstrCCostoDet = "0"
                            End Try

                            Try
                                PstrSubCCostoDet = Lector.Rows(J)("SubCCosto")
                            Catch ex As Exception
                                PstrSubCCostoDet = "0"
                            End Try

                            Try
                                StrUnidad = Lector.Rows(J)("Unidad")
                            Catch ex As Exception
                                StrUnidad = Cl_FuncionesBD.GetDetalleDocumentosCampoString(PstrTransaccion, PintDocumento, StrProducto, "StrUnidad", False, "0", obj_variables_globales)
                            End Try
                            IntCantidadInv = PrIntCantidad * Cl_FuncionesBD.GetPresentacionCantidad(StrProducto, StrUnidad, obj_variables_globales)

                            Try
                                PbolProductoGratis = Lector.Rows(J)("Gratis")
                            Catch ex As Exception
                                PbolProductoGratis = False
                            End Try

                            Try
                                PintBase = Lector.Rows(J)("VlrBaseImpto")
                            Catch ex As Exception
                                PintBase = 0
                            End Try


                            If CtrlForma.GBytCantidadHoras = 1 Then
                                PrStrSerie = Cl_FuncionesFecha.CantidadHoras(PrIntCantidad)
                            End If

                            If PbolInserta = True Then


                                'Cl_VariablesGlobales.BarraProgresoMensaje1 = "Ingresando registro  " & J & " de" & Lector.Rows.Count & " Registros"

                                'se valida si tiene el producto es gratis
                                If PbolProductoGratis Then
                                    IntVrCosto = 0
                                Else
                                    If IntKardexAutomatico = 1 Then

                                        'se valida el tipo costeo de la transaccion
                                        Select Case TransaccionG.IntTipoCosteo
                                        ' Valor Costo
                                            Case 3
                                                If IntVrCosto = 0 Then
                                                    IntVrCosto = Cl_FuncionesBD.GetInventarioCosto(StrProducto, StrLote, StrBodegaInv, PstrTransaccion, False, obj_variables_globales) * PrIntCantidad
                                                End If
                                        'Costo Doc Referencia
                                            Case 4
                                                Try
                                                    IntVrCosto = Cl_FuncionesBD.GetProductoCostoDocumento(DocumentoG.IntTranAux, DocumentoG.IntDocRef, StrProducto, obj_variables_globales) * PrIntCantidad
                                                Catch ex As Exception
                                                End Try
                                                'otro tipo de costeo
                                            Case Else
                                                IntVrCosto = Cl_FuncionesBD.GetInventarioCosto(StrProducto, StrLote, StrBodegaInv, TransaccionG.IntIdTransaccion, False, obj_variables_globales) * PrIntCantidad
                                        End Select
                                        'se redondea el valor segun los decimales de la transaccion
                                        IntVrCosto = Decimal.Round(IntVrCosto, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                                        'If TransaccionG.IntFactura <> 1 And Gratis Then
                                        '    IntVrCosto = 0
                                        'End If
                                    End If
                                End If

                                If CtrlForma.IntValorUnitarioTr = 7 Then
                                    PrIntvalorU = Cl_FuncionesBD.GetInventarioCostoProducto(StrProducto, StrLote, TblBodega.TxtClave.Text, obj_variables_globales)
                                Else
                                    PrIntvalorU = Cl_FuncionesBD.GetDetalleDocumentosCampoDouble(PstrTransaccion, PintDocumento, StrProducto, "IntValorUnitario", Lector.Rows(J)("IntId"), obj_variables_globales)
                                End If

                                'Si aplicativo es diferente de happgi
                                If IdAplicativo = 1 Or IdAplicativo = 4 Then
                                    precioMaestro = Cl_FuncionesDoc.ProductoVrUnitario(DocumentoG.IntBodega, DocumentoG.StrTercero, DocumentoG.IntVinculado, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, 0, DocumentoG.DatFecha, TransaccionG.IntCapturaTotal, TransaccionG.IntPrecioUnitario, TransaccionG.IntIvaIncluido, PTransaccionPed, obj_variables_globales)

                                    MensajeAlerta = "DIFERENCIA EN PRECIOS." & vbCrLf & vbCrLf & "Producto: " & StrProducto & " - " & Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrDescripcion", obj_variables_globales) & vbCrLf
                                    MensajeAlerta += "Vr Unitario en Pedido: " & PrIntvalorU & vbCrLf & "Precio Producto: " & precioMaestro & vbCrLf & vbCrLf
                                    MensajeAlerta += "¿Desea actualizar el Vr Unitario por Precio del producto?"

                                    If precioMaestro <> PrIntvalorU And Cl_FuncionesBD.GetTransaccionCampoInteger(TransaccionG.IntIdTransaccion, "IntAlertaDiferenciaPrecio", obj_variables_globales) = 1 Then
                                        'Cl_Funciones.PararBarraProgreso()
                                        If Cl_FuncionesForms.MensajeInterrogacion(MensajeAlerta, False) = vbYes Then
                                            PrIntvalorU = precioMaestro
                                        End If
                                        'Cl_Funciones.IniciarBarrarProgreso("Ingresando registro  " & J & " de" & Lector.Rows.Count & " Registros", True, False)
                                    End If
                                End If

                                If CtrlForma.GBytMoneda = 1 Then
                                    StrMonedaProd = Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrMoneda", obj_variables_globales)
                                    If StrMonedaProd <> "01" Then
                                        PrIntvalorU = PrIntvalorU * Cl_FuncionesBD.GetMonedaCambio(StrMonedaProd, DatFecha.DateTime.Date, True, True, obj_variables_globales)
                                    End If
                                End If

                                'Insertar detalle 
                                Dim insertar As Boolean = True

                                'Se agrega ciclo para ingresar detalles si se maneja lotes segun la cantidad pedida y disponibilidad de inv en lotes.
                                While insertar = True
                                    insertar = Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, PintDocumento, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodegaInv, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, IntVrCosto, StrDescripcion1, False, 1, Msg, True, PbolProductoGratis, PintBase, 0, "0", False, 1, Nothing, False, obj_variables_globales)
                                End While



                            End If

                        End If
                    Catch ex As Exception
                        'Cl_Funciones.PararBarraProgreso()
                        'Cl_Funciones.DesplegarError(ex)
                        Throw New ApplicationException(ex.Message, ex.InnerException)
                    End Try
                Next J

                'Si es happgi no debe entrar por aqui
                If IsNothing(obj_variables_globales) Then
                    Cl_Funciones.PararBarraProgreso()

                    '[755097] Se agrega validación para que no realice estos procesos cuando el documento no tiene registros en el detalle.
                    If Cl_FuncionesBD.GetDetalledocumentosRegistros(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, "", obj_variables_globales) = 0 Then
                        Exit Sub
                    End If

                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)

                    Cl_FuncionesBD.ActualizaDetalleDocumento(PTransaccion, PDocumento, False, CtrlForma.GBolIvaIncluido1, obj_variables_globales)
                    'MBytPedido = 1
                    If PintTotalizaPedido1 = 1 Then
                        CtrlForma.LoadObjetos(DocumentoG, TransaccionG, obj_variables_globales)
                        If CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE, obj_variables_globales), False, obj_variables_globales) Then
                            '      CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
                        End If
                        'Documento_TeclaEnter(13)
                    End If
                    'Actualiza el saldo de inventario para los productos descargados.

                    CtrlForma.CalculaValores(obj_variables_globales)
                    CboPedido.Text = PStrPedido
                End If

            End If
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try
    End Sub

    Sub ActualizarDocumentoPedidoDetalle(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim StrSql As String = ""

        Try
            Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

            If Not IsNothing(obj_variables_globales) Then
                EmpresaActual = obj_variables_globales.EmpresaActual
            End If

            'If MsgBox("Desea Actualizar el número de  pedido a todo el documento", vbYesNo) = MsgBoxResult.Yes Then
            StrSql = "UPDATE TblDetalleDocumentos Set IntDocRefD = " & CboPedido.Text & vbCrLf
            StrSql += "Where Intempresa = " & EmpresaActual & vbCrLf
            StrSql += "And  Inttransaccion = '" & DocumentoG.IntTransaccion & "'" & vbCrLf
            StrSql += "And Intdocumento = " & DocumentoG.IntDocumento & vbCrLf
            'End If

            If Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales) = "OK" Then
                CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True, obj_variables_globales)
            End If

        Catch ex As Exception
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try
    End Sub
    Sub Trcalculavalores()
        Try

            TrdCalculavalores = New Thread(DirectCast(Sub() CtrlForma.CalculaValores(), ThreadStart))
            TrdCalculavalores.CurrentCulture = Application.CurrentCulture.Clone
            TrdCalculavalores.IsBackground = True
            TrdCalculavalores.Start()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CmdAjustar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAjustar.Click
        HacerAjuste()
    End Sub
    Private Sub HacerAjuste()
        Dim StrSql As String
        Dim Msg As String = ""
        Dim a As String

        Try
            a = MsgBox("Desea Realizar el Ajuste de Inventario", vbYesNo)
            If a = vbYes Then
                StrSql = "Delete From TblDetalleDocumentos" & vbCrLf
                StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                StrSql += "And IntDocumento = " & CLng(TxtDocumento.Text) & vbCrLf
                If Cl_Funciones.EjecutaInstruccion(StrSql, 1) = "OK" Then

                    ''StrSql = "INSERT INTO TblDetalleDocumentos ( IntEmpresa, IntTransaccion, IntDocumento, StrProducto,StrLote,IntBodega,StrUnidad, IntCantidad,IntCantidadDoc, IntValorUnitario,IntValorTotal,IntSaldoF)"
                    'StrSql = "SELECT TblFisicoInf.IntEmpresa"
                    'StrSql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                    'StrSql += ", " & CLng(TxtDocumento.Text) & vbCrLf
                    'StrSql += ",TblFisicoInf.StrProducto" & vbCrLf
                    'StrSql += ",TblFisicoInf.StrLote" & vbCrLf
                    'StrSql += ",TblFisicoInf.StrTalla" & vbCrLf
                    'StrSql += ",TblFisicoInf.StrColor" & vbCrLf
                    'StrSql += ",'" & TblBodega.TxtClave.Text & "'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",abs(TblFisicoInf.IntDiferencia)" & vbCrLf
                    'StrSql += ",abs(TblFisicoInf.IntDiferencia)" & vbCrLf
                    'StrSql += ",TblProductos.strunidad" & vbCrLf
                    'StrSql += ",1" & vbCrLf
                    'StrSql += ",TblFisicoInf.IntCosto" & vbCrLf
                    'StrSql += ",abs(TblFisicoInf.IntDiferencia) * TblFisicoInf.IntCosto" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",TblFisicoInf.IntCosto" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",0" & vbCrLf
                    'StrSql += ",'" & Date.Now & "'" & vbCrLf
                    'StrSql += ",'" & Date.Now & "'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",'0'" & vbCrLf
                    'StrSql += ",TblFisicoInf.StrUbicacion" & vbCrLf
                    'StrSql += "FROM TblFisicoInf" & vbCrLf
                    'StrSql += "INNER JOIN TblProductos ON TblFisicoInf.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                    'StrSql += "WHERE TblFisicoInf.IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
                    'If TransaccionG.IntTipoTransaccion = 1 Then
                    '	StrSql += "and TblFisicoInf.IntDiferencia > 0" & vbCrLf
                    'Else
                    '	StrSql += "and TblFisicoInf.IntDiferencia < 0" & vbCrLf
                    'End If
                    ''Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                    'Cl_FuncionesBD.TblDetalleDocumentosInsertar(StrSql, 1, Msg, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

                    Cl_FuncionesBD.CreaDetalleDocumentosAjuste(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), TblBodega.TxtClave.Text, TransaccionG.IntTipoTransaccion, Msg)
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), True)
                    CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                    CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    ''' <summary>
    ''' Valida si el tercero posee puntos colombia segun la transacción y configuración de la empresa
    ''' </summary>
    Public Sub ValidaterceroPuntosColombia(Optional Notifica As Boolean = True)
        Cl_FuncionesGenerales.ValidaterceroPuntosColombia(Ctrl_Documentos.TerceroPuntosColombia, Ctrl_Documentos.TerceroTienePuntosColombia, Ctrl_Documentos.PinRedimirPuntosColombia, Ctrl_Documentos.TransaccionManejaPuntosColombia, Ctrl_Documentos.TipoDocumentoPuntosColombia, Ctrl_Documentos.DocumentoConsecutivoActual, TblTransaccion.TxtClave.Text, Ctrl_Documentos.PuntosColombiaDisponible, Ctrl_Documentos.PlataDisponiblePuntosColombia, Ctrl_Documentos.OperacionesPC, Ctrl_Documentos.TokenPuntosColombia, Ctrl_Documentos.ValorPuntosColombia, Notifica)
    End Sub





    Private Sub Tercero_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TblTercero.Validating
        Dim TblValidacion As New HgiComboTabla
        Try
            CtrlForma.MuestraTexto()
            'se valida si la dependencia esta habilitada
            If TblDependencia1.Enabled Then
                'se valida si maneja el bloquedo de dias por dependencia  para enviar el foco del control a la dependencia.
                If Cl_VariablesGlobales.BloqueoDiasXDependencia Then
                    TblValidacion = TblDependencia1
                Else
                    TblValidacion = TblTercero
                End If
            Else
                TblValidacion = TblTercero
            End If

            Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblValidacion.TxtClave, BaseEdit), DxErrorProvider)
            'Tronco
            'No se hace la validacion de puntos colombia porque esta validacion solo estaba en la tecla enter del tercero.
            Dim controlador As New Ctrl_PuntosColombia
            'Si el tercero en puntos colombia ya fue consultado, entonces no se consulta nuevamente
            Cl_VariablesGlobales.TerceroActual = TblTercero.TxtClave.Text
            If Ctrl_Documentos.TerceroPuntosColombia <> controlador.ObtenerTerceroPC(TblTercero.TxtClave.Text) Then
                Ctrl_Documentos.TerceroPuntosColombia = String.Empty
            End If
            If Not ImprimiendoLote Then
                ValidaterceroPuntosColombia()
                'se valida si el campo tercero esta vacio para que se llene
                If TblVendedor.TxtClave.Text = "" Then
                    If CtrlForma.MbytVendedorUsr1 = 1 Then
                        TblVendedor.TxtClave.Text = Cl_VariablesGlobales.Usuario.Vendedor
                    Else


                        TblVendedor.TxtClave.Text = Cl_FuncionesBD.GetTerceroVendedor(TblTercero.TxtClave.Text)
                        TblVendedor.TxtClave.SelectAll()
                    End If
                End If


            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Public Sub QuitarAlertas()
        Try
            Cl_FuncionesDoc.QuitarAlertas(TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider)
        Catch ex As Exception

        End Try


    End Sub

    Private Sub CmdGestion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ElaboraPago()
    End Sub
    Private Sub ElaboraPago()
        Dim FormaPago As Byte
        Dim Banco As String
        Dim Concepto
        Dim Strsql As String
        Dim mintTipoRecibo As String
        Dim MintRecibo As Long
        Dim PrIntvalor As Double
        Dim CuentaPCGA As String
        Dim CuentaNIIF As String
        Try

            If Cl_FuncionesBD.ValidaFechaPeriodo(Me, Date.Now.Date, True) = False Then
                Exit Sub
            End If
            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
                Exit Sub
            End If
            FormaPago = Cl_FuncionesBD.GetDefectoTabla("TblFormasdePago")
            Banco = Cl_FuncionesBD.GetDefectoTabla("TblBancos")
            Concepto = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")
            Try
                mintTipoRecibo = TransaccionG.IntTipoReciboPago
            Catch ex As Exception
                mintTipoRecibo = ""
            End Try

            MintRecibo = Cl_FuncionesBD.GetDocPagosConsecutivo(mintTipoRecibo) + 1
            PrIntvalor = Cl_FuncionesBD.GetCarteraSaldo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "0", "*", "0", 0, 1)
            'PrIntvalor = Cl_FuncionesBD.GetCarteraSaldo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, 1, "*", "0", 0, 1)

            CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaPCGA")
            CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaNIIF")


            If PrIntvalor <= 0 Then
                Cl_FuncionesForms.MensajeCritico("Documento sin saldo en cartera")
                Exit Sub
            Else


                Strsql = " INSERT INTO TblDocPagos ( IntEmpresa, IntTipoRecibo, IntRecibo, DatFecha, StrTercero, IntAno, IntPeriodo, DatFechaPago, StrUsuarioGra )"
                Strsql = Strsql & "  SELECT TblDocumentos.IntEmpresa, '" & mintTipoRecibo & "' AS Expr1, " & MintRecibo & " AS Expr2, '" & Date.Now.Date & "', TblDocumentos.StrTercero, " & Cl_VariablesGlobales.AgnoActual & "," & Cl_VariablesGlobales.PeriodoActual & ",'" & Date.Now.Date & "', '" & Cl_VariablesGlobales.Usuario.Nombre & "' as usuario"
                Strsql = Strsql & " From TblDocumentos"
                Strsql = Strsql & " WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
                Strsql = Strsql & " And TblDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'"
                Strsql = Strsql & " AND TblDocumentos.IntDocumento = " & Me.TxtDocumento.Text
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += ",'" & mintTipoRecibo & "'" & vbCrLf
                Strsql += "," & MintRecibo & vbCrLf
                Strsql += "," & Cl_FuncionesBD.GetForPagoIdRegistro(mintTipoRecibo, MintRecibo) & vbCrLf
                Strsql += "," & FormaPago & vbCrLf
                Strsql += ",'" & Banco & "'" & vbCrLf
                Strsql += ",0"

                Strsql += "," & PrIntvalor
                Strsql += ",1"

                Cl_FuncionesBD.TblForPagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

                Strsql = "SELECT TblCartera.IntEmpresa" & vbCrLf
                Strsql += ", '" & mintTipoRecibo & "' AS Expr1" & vbCrLf
                Strsql += ", " & MintRecibo & " AS Expr2" & vbCrLf
                Strsql += ",ROW_NUMBER() OVER(ORDER BY TblCartera.IntEmpresa DESC) AS Row" & vbCrLf
                Strsql += ", TblCartera.IntTransaccion" & vbCrLf
                Strsql += ", TblCartera.IntDocumento" & vbCrLf
                Strsql += ", TblCartera.IntCuota" & vbCrLf
                'Strsql += ",'0'" & vbCrLf
                Strsql += ", TblCartera.StrGrupo" & vbCrLf
                Strsql += ", TblCartera.StrTipoCartera" & vbCrLf
                Strsql += ", '" & Concepto & "' AS Expr3" & vbCrLf
                Strsql += ", TblCartera.IntSaldoF" & vbCrLf
                Strsql += ", TblDocumentos.IntDocRef" & vbCrLf
                Strsql += ",tblDocumentos.strtercero" & vbCrLf
                Strsql += ",2" & vbCrLf & vbCrLf
                Strsql += ",'" & CuentaPCGA & "'" & vbCrLf & vbCrLf
                Strsql += ",'" & CuentaNIIF & "'" & vbCrLf & vbCrLf
                Strsql += ",'0'" & vbCrLf
                Strsql += ",'0'" & vbCrLf
                Strsql += ",'0'" & vbCrLf
                Strsql += ",''" & vbCrLf
                Strsql += ",0" & vbCrLf
                Strsql += ",0" & vbCrLf

                Strsql += "From QryCartera as TblCartera" & vbCrLf
                Strsql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                Strsql += "WHERE TblCartera.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                Strsql += "AND TblCartera.IntDocumento = " & TxtDocumento.Text & vbCrLf
                Strsql += "AND TblCartera.IntAno= " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "AND TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

                Dim Frm As FrmPagos
                Frm = New FrmPagos(0, "0", 0)
                'Frm.MdiParent = FrmPpalAdmin
                Frm.MdiParent = Cl_VariablesGlobales.FormaPpal
                Frm.Show()

                Frm.TxtDocumento.Enabled = True
                Frm.TblTransaccion.TxtClave.Text = mintTipoRecibo
                Frm.Transaccion_TeclaEnter(Frm.TxtDocumento)



                Frm.TxtDocumento.Text = MintRecibo
                'Frm.Documento.Focus()

                Frm.Documento_TeclaEnter(Frm.TxtDocumento)














                'FrmMPagos.TxtTipoRecibo = mintTipoRecibo
                'FrmMPagos.TxtRecibo = MintRecibo
                'FrmMPagos.TxtRecibo_KeyPress(13)
            End If
        Catch ex As Exception

        End Try

    End Sub



    Private Sub CmdPago_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPago.Click
        ElaboraPago()
    End Sub



    Private Sub DocRef_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles DocRef1.Validating
        Try
            If CtrlForma.ValidaDocRef = False Then
                If TransaccionG.IntTipoDocumentoElectronico = 2 Or TransaccionG.IntTipoDocumentoElectronico = 3 Or TransaccionG.IntTipoDocumentoElectronico = 8 Or TransaccionG.IntTipoDocumentoElectronico = 9 Or TransaccionG.IntTipoDocumentoElectronico = 11 Then
                    If TxtTransRef.Text = "0" And DocRef1.EditValue <> "0" Then
                        TxtTransRef.Focus()
                        Exit Sub
                    End If
                End If

                If DocRef1.EditValue <> 0 Then
                    DocRef1.Focus()
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub



    Private Sub ChkIvaIncluido_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkIvaIncluido.CheckedChanged
        CtrlForma.GBolIvaIncluido1 = ChkIvaIncluido.Checked

    End Sub

    Private Sub CmdResumen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdResumen.Click
        'If XFecha.fecha < gDatFechaI Or XFecha.fecha > gDatFechaF Then
        '    MsgBox("Fecha no pertenece al periodo")
        '    XFecha.SetFocus()
        '    Exit Sub

        'End If
        'ActualizaMovimiento()
        Dim TransaccionW As String
        Try
            Try
                TransaccionW = TransaccionG.IntTrEnsamble
            Catch ex As Exception
                TransaccionW = ""
            End Try


            CtrlForma.CreaResumen(TblTransaccion.TxtClave.Text, TransaccionW, TxtDocumento.EditValue, DatFecha.EditValue, TblTercero.TxtClave.Text, TblBodega.TxtClave.Text, TblVendedor.TxtClave.Text, TxtFletes.EditValue, TxtAnoCartera.Text, TxtPeriodoCartera.Text)
            Cl_FuncionesForms.MensajeSatisfactorio("Resumen Generado")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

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
                'se valida si es facturacion electronica para redondear el porcentaje a 8 decimales
                If TransaccionFacturaE Then
                    TxtPorDescuento1.EditValue = Math.Round(CDbl(TxtPorDescuento1.EditValue), 8)
                End If
                Strsql = "Update TblDetalleDocumentos" & vbCrLf
                Strsql += "Set IntPorDescuento = " & TxtPorDescuento1.EditValue & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                Strsql += "And IntDocumento = " & Val(TxtDocumento.Text) & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
                ActualizaDetalleDoc()
                CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub RecalculaValorDescuento()
        Dim IntValor As Double
        Dim Pordescuento As Double
        Dim IntTotalDocumento As Double = TxtTotal.Text
        'se valida si la transaccion maneja iva incluido para aplicar el valor del descuento del valor1  o del total
        If TransaccionG.IntIvaIncluido Then
            IntTotalDocumento = TxtTotal.Text
        Else
            IntTotalDocumento = TxtValor1.Text
        End If



        Try
            IntValor = CDbl(InputBox("Valor Descuento", "HGInet", 0))
            If IntValor >= 0 Then
                If MsgBox("Esta Seguro de Recalcular El Valor Del Descuento", vbYesNo) = vbYes Then
                    Pordescuento = IntValor / IntTotalDocumento
                    'se valida si es facturacion electronica para redondear el porcentaje a 8 decimales
                    If TransaccionFacturaE Then
                        Pordescuento = Math.Round(Pordescuento, 8)
                    End If
                    TxtPorDescuento1.Text = Pordescuento
                    RecalculaDescuento(False)
                End If
            Else
                Cl_FuncionesForms.MensajeCritico("Valor No Permitido")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub RecalculaVrUnitario()
        Dim Strsql As String
        Dim IntValor As Double
        Try
            Try
                IntValor = CDbl(InputBox("Valor Unitario", "HGInet", 0))

            Catch ex As Exception
                Exit Sub
            End Try

            If IntValor > 0 Then
                If MsgBox("Esta Seguro de Recalcular El Valor Unitario a todos los productos", vbYesNo) = vbYes Then
                    Strsql = "Update TblDetalleDocumentos" & vbCrLf
                    Strsql += "Set IntValorUnitario = " & IntValor & vbCrLf
                    Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                    Strsql += "And IntDocumento = " & Val(TxtDocumento.Text) & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
                    ActualizaDetalleDoc()
                    CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
                    CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(False, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)

                End If
            Else
                Cl_FuncionesForms.MensajeCritico("Valor No Permitido")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CargaVinculados()
        Dim Vinculados As Integer
        TblDependencia1.CampoClave1 = TblTercero.TxtClave.Text
        Vinculados = Cl_FuncionesBD.GetTerceroVinculados(TblTercero.TxtClave.Text)
        If Vinculados <> 1 And TblDependencia1.Enabled = True Then
            TblDependencia1.TxtClave.Text = ""
        End If
    End Sub



    Private Sub DatVence_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatVence.EditValueChanged
        Try
            TxtPlazo.Text = Plazo(DatFecha.DateTime.Date, DatVence.DateTime.Date)
            ' DatFechaDescFin.EditValue = DatVence.EditValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TxtPorDescuento_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TxtPorDescuento1.Validating
        'If CtrlForma.ValidaDescuento(TxtPorDescuento.EditValue, TblTercero.TxtClave.Text, "0") = False Then
        If Cl_FuncionesDoc.ValidaDescuentoMaximo(CtrlForma.GbytValidaDescuento, TxtPorDescuento1.EditValue, TblTercero.TxtClave.Text, "0", "0", TblTransaccion.TxtClave.Text) = False Then
            Dim StrMsg As String
            StrMsg = "Descuento, Sobrepasa el Descuento Máximo"
            DxErrorProvider.SetError(TxtPorDescuento1, "")
            DxErrorProvider.SetIconAlignment(TxtPorDescuento1, ErrorIconAlignment.BottomRight)
            ''Dim busq As Integer = 0
            DxErrorProvider.SetError(TxtPorDescuento1, StrMsg, ErrorType.Critical)
            TxtPorDescuento1.Focus()
        End If
    End Sub


    Private Sub DgrDetalle_Recalcula(ByVal sender As Object) Handles DgrDetalle.Recalcula
        Try
            CtrlForma.Recalcula(sender)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub CmdImportar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImportar.Click
        Dim CostoAlImportar As Byte
        Try
            'Dim Ag As Integer
            'Ag = Cl_VariablesGlobales.AutoGuardar
            'Cl_VariablesGlobales.AutoGuardar = 0
            CostoAlImportar = TransaccionG.IntCostoAlImportar
            Funciones.LeerDeExcel("TblDetalleDocumentos", TblTransaccion.TxtClave.Text, TxtDocumento.Text, TblBodega.TxtClave.Text, False)

            'Dim procesoInv As New CL_FuncionesInv()
            'If Cl_VariablesGlobales.IntKardexAutomatico1 <> 0 Then
            '    Call procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 0, 0, Date.Now.Date, "0", 0, 0, True)
            'End If
            Dim Strsql As String

            Select Case CostoAlImportar
                Case 1
                    Strsql = "UPDATE TblDetalleDocumentos" & vbCrLf
                    Strsql += "SET IntValorUnitario = TblSaldosInv.IntValorFinal" & vbCrLf
                    Strsql += "From TblDetalleDocumentos" & vbCrLf
                    Strsql += "Inner Join QrySaldosInv as TblSaldosInv on TblDetalleDocumentos.IntEmpresa = TblSaldosInv.IntEmpresa And TblDetalleDocumentos.StrProducto = TblSaldosInv.StrProducto And TblDetalleDocumentos.IntBodega = TblSaldosInv.IntBodega" & vbCrLf
                    Strsql += "WHERE TblSaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And TblSaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And TblSaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                    Strsql += "And TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                    Strsql += "AND TblDetalleDocumentos.IntDocumento = " & TxtDocumento.Text & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End Select
            RecalculaDescuento(False)


            'Cl_FuncionesBD.ActualizaDetalleDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False, CtrlForma.GBolIvaIncluido)
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

            'ActualizaDetalleDoc()
            'CtrlForma.LoadObjetos(DocumentoG, TransaccionG)
            'CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(True, False, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, False, CtrlForma.IntFormato, Me, TransaccionFacturaE))

            'CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    ''' <summary>
    ''' Actualiza los saldo de inventario de cada registros en el documento.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ActualizaDetalleDoc(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim j As Integer
        For j = 0 To DgrDetalle.GridView1.RowCount - 1
            DgrDetalle.GridView1.FocusedRowHandle = j
            CtrlForma.CalculaValores(obj_variables_globales)
            If Cl_FuncionesDoc.StrMensajeDescuento <> "" Then
                'Cl_FuncionesForms.MensajeCriticoOk(Cl_FuncionesDoc.StrMensajeDescuento)
                Throw New ApplicationException(Cl_FuncionesDoc.StrMensajeDescuento)
            End If
        Next


    End Sub


    Private Sub Salir()
        Try
            FuncionesHardware.CerrarPuertoSerial()
            FuncionesHardware = Nothing
            Dispose()
            LectorDoc.Dispose()

        Catch ex As Exception

        End Try
        If CtrlForma.GIntActualizaConsecutivo = 1 Then

            If Cl_FuncionesBD.RegistrosDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, Cl_VariablesGlobales.EmpresaActual) = 0 Then
                FuncionesBd.EliminaDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, False)
            End If


        End If



    End Sub






    Private Sub TblProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub CboPedido_TeclaEnter(ByVal Sender As Object) Handles CboPedido.TeclaEnter
        Dim BTransaccion As String
        Dim BDocumento As Long
        Try
            BTransaccion = TransaccionG.IntTransaccionPedido
        Catch ex As Exception
            BTransaccion = ""
        End Try

        BDocumento = CboPedido.EditValue
        Select Case CtrlForma.MBytPlazoDoc1
            Case 0
                'TxtPlazo.EditValue = Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntPlazo")
            Case 1
                TxtPlazo.EditValue = Cl_FuncionesBD.GetDocumentoPlazo(BTransaccion, BDocumento)
            Case 2
                'TxtPlazo.EditValue = 0
            Case Else
                'TxtPlazo.EditValue = 0

        End Select


        FechaVence()

        'DatVence1.EditValue = Cl_FuncionesFecha.SumaFecha(DatFecha.EditValue, DateInterval.Day, TxtPlazo1.EditValue)


    End Sub
    Private Sub TxtDocumento_EditValueChanged(sender As Object, e As EventArgs) Handles TxtDocumento.EditValueChanged

        Try
            'Muestra los campos que se tengan habilitados en los parametros generales
            CtrlForma.MuestraCamposParametros()
            'Deshabilita los controles del documento 
            CtrlForma.HabilitarCamposDocumento(2, False, False)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub CmdGestion1_Click(sender As Object, e As EventArgs) Handles CmdGestion.Click
        Dim Strsql As String

        Try
            If Cl_FuncionesBD.GetDocConCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntGestion") = 0 Then
                Strsql = " UPDATE TblDocumentos" & vbCrLf
                Strsql = Strsql & "  SET IntGestion=1" & vbCrLf
                Strsql = Strsql & " From TblDocumentos" & vbCrLf
                Strsql = Strsql & " WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql = Strsql & " And TblDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                Strsql = Strsql & " AND TblDocumentos.IntDocumento = " & Me.TxtDocumento.Text & vbCrLf
                Strsql += " AND IntGestion = 0 " & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                Cl_FuncionesForms.MensajeSatisfactorio("El pedido ha sido Gestionado")
            Else
                Cl_FuncionesForms.MensajeInforma("El documento ya ha sido gestionado previamente")
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' Validación del documento si esta gestionado
    ''' </summary>
    ''' <param name="BTransaccion">Transacción</param>
    ''' <param name="BDocumento">Documento</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ValidarPedido(ByRef BTransaccion As String, ByRef BDocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
        Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
        Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

        If Not IsNothing(obj_variables_globales) Then
            EmpresaActual = obj_variables_globales.EmpresaActual
        End If

        Dim Lector As New DataTable
        Dim Strsql As String
        Dim resultado As String
        Dim J As Integer
        J = 0
        resultado = 0

        Strsql = "Select IntGestion as Gestion" & vbCrLf
        Strsql += "from TblDocumentos" & vbCrLf
        Strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
        Strsql += "And IntTransaccion = '" & BTransaccion & "'" & vbCrLf
        Strsql += "And IntDocumento = '" & BDocumento & "'" & vbCrLf
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables("TB1")

        For J = 0 To Lector.Rows.Count - 1
            Try
                resultado = Lector.Rows(J)("Gestion")
            Catch ex As Exception
                resultado = 0
            End Try
        Next

        Return resultado
    End Function
    Private Sub CmdProductoP_Click(sender As Object, e As EventArgs) Handles CmdProductoP.Click
        CargarComponentes()
        CtrlForma.ActivaDetProduccion()
    End Sub
    Private Sub CargarComponentes()
        Dim IntCantidadP As Integer = TxtCantidadProd.EditValue
        Try
            ' Call CtrlForma.CreaResumenDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, TblTercero.TxtClave.Text, TblProductoP.TxtClave.Text, 1, 0, 0, TblBodega.TxtClave.Text, 0)
            Cl_FuncionesGenerales.CreaEnsambleDetalle(TblTercero.TxtClave.Text, TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, TblProductoP.TxtClave.Text, IntCantidadP, 0, 0, TblBodega.TxtClave.Text, 1, 0, 0, 0, 1, TxtBaseProd.EditValue, 1, TblTransaccion.TxtClave.Text)
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.EditValue, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub Dato_a_Textobx()
        Try
            escribir(StrDatoPuerto)
        Catch ex As Exception
        End Try

    End Sub

    Private Sub escribir(ByVal Palabra As String)
        Dim Retorno As String
        Dim RetornoVal As Double
        Dim Lectura As Byte

        Try


            If Me.DgrDetalle.InvokeRequired Then
                Dim DelegadoTextBox As New DelegadoPuertoDoc(AddressOf Dato_a_Textobx)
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

    Private Sub DgrDetalle_CambiaRegistros(sender As Object) Handles DgrDetalle.CambiaRegistros
        'Dim DataRowCount As Integer = DgrDetalle.GridView1.DataRowCount
        'Dim I As Integer
        'For I = 0 To DataRowCount - 1
        'DgrDetalle.GridView1.SetRowCellValue(I, "DocRefD", I + 1)
        'Next

    End Sub
    Private Sub EnterFecha(Sender As Object) Handles DatFecha.TeclaEnter

    End Sub

    Private Sub CmdActualizar_Click(sender As Object, e As EventArgs) Handles CmdActualizar.Click
        If Cl_FuncionesBD.GetDetalleEventosSinCerrar(CtrlForma.PIntCaso) > 0 Then
            Try
                CtrlForma.FinalizaActividad(TblEnviar.TxtClave.Text)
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


    End Sub

    Private Sub CmdNuevo_Click(sender As Object, e As EventArgs) Handles CmdNuevo.Click
        Try
            CtrlForma.IniciaActividad()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdActualizaCaso_Click(sender As Object, e As EventArgs) Handles CmdActualizaCaso.Click
        Try
            If CtrlForma.BolCerrado Then
                Cl_FuncionesForms.MensajeCritico("Caso Esta Cerrado")
            Else
                CtrlForma.ActualizaCaso(0)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDet_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetCasos.CambiaFila
        Try
            With DgrDetCasos.GridView1
                TblActividad.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Act")
                Detalle.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Detalle")
                TblEnviar.TxtClave.Text = ""
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrImagenes_Click(sender As Object, e As EventArgs) Handles DgrImagenes.Click
        Try
            CtrlForma.VisualizarImagen()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub btnMostrar_Click(sender As Object, e As EventArgs) Handles btnMostrar.Click
        Try
            Dim archivo As String = DgrImagenes.GridView1.GetFocusedRowCellValue("Archivo")
            Cl_FuncionesArchivos.AbrirArchivoNavegador(archivo, 1)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub TblEstadoC_MouseMove(sender As Object, e As MouseEventArgs) Handles TblEstadoC.MouseMove
        TblEstadoC.TxtClave.ToolTip = TblEstadoC.CboDatos.EditValue
    End Sub

    Private Sub BtnListaChequeo_Click(sender As Object, e As EventArgs) Handles BtnListaChequeo.Click
        Try
            CtrlForma.MostrarListaChequeo(False, False)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub TblNivelC_MouseMove(sender As Object, e As MouseEventArgs) Handles TblNivelC.MouseMove
        TblNivelC.TxtClave.ToolTip = TblNivelC.CboDatos.EditValue
    End Sub

    Private Sub TblTipoC_MouseMove(sender As Object, e As MouseEventArgs) Handles TblTipoC.MouseMove
        TblTipoC.TxtClave.ToolTip = TblTipoC.CboDatos.EditValue
    End Sub


    Private Sub TxtReferencia1_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TxtReferencia1.Validating

        If TransaccionG.IntAlfaRef1 = 1 Then
            If TxtReferencia1.Text = "" Then
                TxtReferencia1.ErrorIconAlignment = ErrorIconAlignment.BottomLeft
                TxtReferencia1.ErrorText = "Valor no Válido"
                TxtReferencia1.Focus()
            End If
        End If
    End Sub


    Private Sub SaldosPorBodegaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaldosPorBodegaToolStripMenuItem.Click
        Dim Strsql As String
        With DgrDetalle.GridView1
            Strsql = Cl_FuncionesBD.GetSaldosProductos(.GetRowCellValue(.FocusedRowHandle, "Producto"), True)
        End With
        Dim frm As New FrmGrillaAct("Saldo por Bodega", Strsql)
        frm.ShowDialog()
    End Sub

    Private Sub DgrImagenes_Guardar(sender As Object) Handles DgrImagenes.Guardar

        CtrlForma.CmdImagenes.GrabarGrid()

    End Sub

    Private Sub TabEncabezado1_SelectedPageChanging(sender As Object, e As DevExpress.XtraTab.TabPageChangingEventArgs) Handles TabEncabezado1.SelectedPageChanging
        Try
            If e.Page().Text = "Casos" Then
                DgrDetalle.Visible = False
                DgrDetCasos.Visible = True
                GroupCasos.Visible = True
                Observaciones.Visible = False
                TxtTasa.Visible = False
                lblTasa.Visible = False
                LblDato1A.Visible = False
                LblDato2A.Visible = False
                LblDato3a.Visible = False
                LblDato4a.Visible = False
            Else
                DgrDetCasos.Visible = False
                DgrDetalle.Visible = True
                GroupCasos.Visible = False
                Observaciones.Visible = True
                Try
                    Select Case CtrlForma.GBytOrigenTasa
                        Case 2
                            TxtTasa.Visible = True
                            lblTasa.Visible = True
                    End Select
                Catch ex As Exception

                End Try

                LblDato1A.Visible = True
                LblDato2A.Visible = True
                LblDato3a.Visible = True
                LblDato4a.Visible = True


            End If
        Catch ex As Exception

        End Try


    End Sub
    Private Sub TblProductoP_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblProductoP.MostrarMaestro
        Try
            If e.KeyCode = Keys.F11 Then
                CL_FuncionesFormulario.TblProductos_MostrarMaestro(TblProductoP.TxtClave.Text)
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Sub DgrDetalle_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrDetalle.MostrarMaestro
        Dim PstrCampo As String = ""
        Dim PProducto As String = ""


        With DgrDetalle.GridView1
            Try
                PstrCampo = .FocusedColumn.FieldName
            Catch ex As Exception

            End Try

            Try
                PProducto = .GetRowCellValue(.FocusedRowHandle, "Producto")
            Catch ex As Exception
                PProducto = ""
            End Try
        End With

        Select Case LCase(PstrCampo)
            Case "producto"
                If e.KeyCode = Keys.F11 Then
                    CL_FuncionesFormulario.TblProductos_MostrarMaestro(PProducto)
                End If
        End Select
    End Sub


    Private Sub TblTercero_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblTercero.MostrarMaestro

        If e.KeyCode = Keys.F11 Then
            Cl_VariablesGlobales.BolMuestraTerceroF11 = True
            CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
            Cl_VariablesGlobales.BolMuestraTerceroF11 = False
        End If

    End Sub

    Private Sub DgrPagos_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrPagos.CambiaColumna
        Dim PstrCampo As String = ""
        DgrPagos.ContextMenuStrip = Nothing
        With DgrPagos.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Transaccion"
                        DgrPagos.ContextMenuStrip = ContextMenuStrip2()
                End Select
            Catch ex As Exception

            End Try
        End With
    End Sub
    ''' <summary>
    ''' evento del clic derecho para abrir documentos
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub VerDocumentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerDocumentoToolStripMenuItem.Click
        Dim transaccion As String = ""
        Dim documento As Long
        Dim TipoTr As Byte

        With DgrPagos.GridView1
            transaccion = CType(.GetRowCellValue(.FocusedRowHandle, "Transaccion"), String)
            documento = CType(.GetRowCellValue(.FocusedRowHandle, "Documento"), Long)
        End With
        Try
            TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
        Catch ex As Exception
            TipoTr = ""
        End Try

        CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
    End Sub

    Private Sub CmdCasos_Click(sender As Object, e As EventArgs) Handles CmdCasos.Click
        Dim Respuesta As String = ""
        Dim fechaproyec As Date
        If CtrlForma.GbytDiasProducto Then
            fechaproyec = DatFecha1.EditValue
        Else
            fechaproyec = Nothing
        End If

        Try
            If CtrlForma.dtCasos.Rows.Count > 0 Then

                Cl_FuncionesForms.MensajeSatisfactorio("El documento ya tiene un caso asociado")
            Else
                '730424 -  se agrega estas validacion para evitar que creen casos en temporales o en el documento 0
                If TransaccionG.IntActualizaConsecutivo = 0 And TxtDocumento.Text = 0 Then
                    Cl_FuncionesForms.MensajeSatisfactorio("En este documento no es posible la creación del caso")
                    Exit Try
                End If

                If TransaccionG.IntActualizaConsecutivo = 1 And Cl_FuncionesBD.GetPendienteDocumento(TxtDocumento.Text) = True Or TxtDocumento.Text = 0 Then
                    Cl_FuncionesForms.MensajeSatisfactorio("En este documento no es posible la creación del caso")
                    Exit Try
                End If

                Respuesta = Cl_FuncionesGenerales.CrearCasoDocumento(Observaciones.Text, TblTercero.TxtClave.Text, TblTipoEvento.TxtClave.Text, TblReferencia.TxtClave.Text, TblTercero.CboDatos.Text, TblTransaccion.TxtClave.Text, TxtDocumento.Text, CboEnvio.EditValue, Solucion.Text, fechaproyec)
                If Respuesta = "OK" Then
                    Cl_FuncionesForms.MensajeSatisfactorio("Se creo el caso exitosamente")
                    CtrlForma.LeerEvento(True)
                Else
                    Cl_FuncionesForms.MensajeCritico("No se creo el caso")
                End If

            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub TblDependencia1_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblDependencia1.Validating
        Try
            Cl_FuncionesDoc.ValidarTercero(TblTercero, TblDependencia1, TblTransaccion.TxtClave.Text, DatFecha.EditValue, TryCast(TblTercero.TxtClave, BaseEdit), DxErrorProvider, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub TxtValorPar1_TeclaEnter()
        Dim respuesta As Boolean = False
        Dim valorOriginal As String = TxtValorPar1.Text
        Dim PorValor1 As Double
        Dim PValorPar1 As Double

        respuesta = Cl_FuncionesDoc.ValidarPorcentajeValor1(TblTransaccion.TxtClave.Text, TxtSubTotal.Text, TxtValorPar1.Text)

        If respuesta Then
            PorValor1 = TransaccionG.IntPorValParametro1
            Cl_FuncionesForms.MensajeCritico("El Valor ingresado sobrepasa el " & (PorValor1 * 100) & "% como porcentaje máximo permitido")
            PValorPar1 = TxtSubTotal.Text * PorValor1
            PValorPar1 = Math.Round(PValorPar1, Cl_VariablesGlobales.DecimalesValorAdmTot)
            TxtValorPar1.Text = PValorPar1
        End If
    End Sub

    Private Sub DgrImagenes_ValidatingEditor(sender As Object, e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrImagenes.ValidatingEditor
        Dim Respuesta1 As Byte = 0
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            PStrValor = e.Value
        Catch ex As Exception
            PStrValor = Nothing
        End Try

        If PStrValor Is Nothing Then
            Exit Sub
        End If

        PintColumna = DgrImagenes.GridView1.FocusedColumn.AbsoluteIndex
        PstrCampo = DgrImagenes.GridView1.Columns(PintColumna).FieldName


        Cl_FuncionesDoc.ValidaCampos(DgrImagenes, CtrlForma.StrTransaccion, TxtDocumento.Text, TblTercero.TxtClave.Text, TblDependencia1.TxtClave.Text, TblBodega.TxtClave.Text, DatFecha.EditValue, PstrCampo, Respuesta1, Mensaje, PStrValor, True, True, True, TxtPorDescuento1.EditValue, TransaccionG, DocumentoG)
        If Respuesta1 = 2 Then
            e.ErrorText = Mensaje
            e.Valid = False
        End If
        DgrImagenes.Valido = e.Valid
        DgrDetalle.ActualizoColumna = True
    End Sub

    Private Sub BtnTrasladar_Click(sender As Object, e As EventArgs) Handles BtnTrasladar.Click
        Dim Producto As String



        If TransaccionG.IntImagenes Then

            'Valida si la grid de imagenes tiene minimo un registro
            If Cl_FuncionesGenerales.GetRegistrosImagenes(Cl_VariablesGlobales.EmpresaActual, TblTransaccion.TxtClave.Text, TxtDocumento.Text) >= 1 Then
                'sen cambia el estado del documento a 3
                With DgrDetalle.GridView1
                    Try
                        'se captura el codigo del producto
                        Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                    Catch ex As Exception
                        Producto = "0"
                    End Try
                End With
                'se valida si tiene el porducto tiene maneja lista de chequeo
                If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntListaChequeo") Then
                    Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 3)
                    CtrlForma.MostrarListaChequeo(True, False)
                Else
                    Cl_FuncionesForms.MensajeAdvierte("El producto no tiene lista de chequeo")
                    Exit Sub
                End If

            Else
                Cl_FuncionesForms.MensajeCritico("Para este documento es requerido tener minimo una imagen")
                'Abre la pestaña de imagenes del encabezado
                TabEncabezado1.SelectedTabPage = TbImagenes
                Exit Sub
            End If

        End If
        'sen cambia el estado del documento a 4
        Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 3)
        'se carga el documento nuevamente.
        CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        'se carga el caso
        CtrlForma.LeerEvento(True)
    End Sub
    ''' <summary>
    ''' click boton recibir del formulario
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BtnRecibir_Click(sender As Object, e As EventArgs) Handles BtnRecibir.Click
        Dim Producto As String

        With DgrDetalle.GridView1
            Try
                'se captura el codigo del producto
                Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
            Catch ex As Exception
                Producto = "0"
            End Try
        End With
        'se valida si tiene asignado una  lista de chequeo
        If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntListaChequeo") Then
            'sen cambia el estado del documento a 4
            Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 4)
            'se carga la lista de quequeo
            CtrlForma.MostrarListaChequeo(True, True)
            'se muestra el lb anulado
            LblAnulado.Visible = False
            'sen cambia el estado del documento a 4
            Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 4)
            'se carga el documento nuevamente
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
            'se carga el caso
            CtrlForma.LeerEvento(True)
        Else
            Cl_FuncionesForms.MensajeAdvierte("El producto no tiene lista de chequeo")
        End If

    End Sub

    Private Sub TxtValorPar1_TeclaEnter_1(Sender As Object) Handles TxtValorPar1.TeclaEnter

        If TransaccionG.IntPuntoVenta = 1 Then
            CambioValor = True
        End If
        TxtValorPar1_TeclaEnter()
    End Sub
    ''' <summary>
    ''' click en el boton terminar
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BtnTerminar_Click(sender As Object, e As EventArgs) Handles BtnTerminar.Click
        Dim Producto As String

        If TransaccionG.IntManLista Then
            With DgrDetalle.GridView1
                Try
                    'se captura el codigo del producto
                    Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                Catch ex As Exception
                    Producto = "0"
                End Try
            End With
            'se valida si tiene asignado una  lista de chequeo
            If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntListaChequeo") Then
                Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 5)
                'se recarga nuevamente el documento.
                'se abre la lista de chequeo
                CtrlForma.MostrarListaChequeo(True, False)
                'sen cambia el estado del documento a 
                Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 5)
                'se recarga nuevamente el documento.
                CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
                'se carga el caso
                CtrlForma.LeerEvento(True)
            Else
                Cl_FuncionesForms.MensajeAdvierte("El producto no tiene lista de chequeo")
            End If
        Else
            Cl_FuncionesBD.SetDocumentoCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntEstado", 5)
            'se recarga nuevamente el documento.
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        End If



    End Sub

    Private Sub DgrAnexos_Guardar(sender As Object) Handles DgrAnexos.Guardar

        If CmdGrabar.Enabled = True Then
            CtrlForma.CmdAnexos.GrabarGrid()
        Else
            CtrlForma.LeerAnexos(TblTransaccion.TxtClave.Text, TxtDocumento.Text)
        End If

    End Sub

    Private Sub CmdDIAN_Click(sender As Object, e As EventArgs) Handles CmdDIAN.Click
        Dim error_envio As Boolean = False
        Try
            'se envia el documento a grabar antes de ser enviado
            If CtrlForma.ProcesoGrabar(DocumentoG, TransaccionG) = False Then
                Exit Sub
            End If

            'se envia al proceso de envio a la Dian.
            Cl_FuncionesGenerales.EnvioDocumentoDian(TransaccionG, DocumentoG)



        Catch ex As Exception
            If ex.Message.Equals("La conversión del tipo 'DBNull' en el tipo 'String' no es válida.") Then
                Cl_FuncionesForms.MensajeCritico("Documento no enviado.")
            Else
                Cl_FuncionesForms.MensajeCritico(ex.Message)
            End If
            error_envio = True
        End Try
        Documento_TeclaEnter(0)

        If CtrlForma.ProcesoConvertirFE = True And error_envio = False Then
            Me.Close()
        End If

    End Sub

    Private Sub TblLoteP_TeclaEnter(Sender As Object) Handles TblLoteP.TeclaEnter
        Dim Lotedoc As String
        Lotedoc = TblLoteP.TxtClave.Text
        If Cl_FuncionesBD.GetLoteCampoString(Lotedoc, TblProductoP.TxtClave.Text, "StrLote") = "" Then
            If MsgBox("Lote No Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
                Dim Lote As New FrmCreacionLote(TblProductoP.TxtClave.Text, Lotedoc, DatFecha.EditValue)
                Lote.ShowDialog()
                'se asigna cero y luego el lote creado para que crgue la descripcion 
                TblLoteP.TxtClave.Text = 0
                TblLoteP.TxtClave.Text = Lotedoc
            End If

        End If
        Campos3_TeclaEnter(Sender)
    End Sub


    Private Sub DgrDetalle_EditorKeyPress(sender As Object, e As KeyPressEventArgs) Handles DgrDetalle.EditorKeyPress
        Dim PstrCampo As String = ""
        Dim PintColumna As Integer
        Dim tecla As String = ""
        Try

            With DgrDetalle.GridView1
                PintColumna = .FocusedColumn.AbsoluteIndex
                PstrCampo = .Columns(PintColumna).FieldName
            End With

        Catch ex As Exception

        End Try

        If e.KeyChar = " " Then
            Select Case LCase(PstrCampo)
                Case "detalle", "fecha1", "fecha2", "Producto"
                Case Else
                    e.KeyChar = " "
            End Select
        End If

    End Sub

    Private Sub TblBodega_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblBodega.Validating
        'se realiza validacion si la transacion controla existencias
        If (TransaccionG.IntControlExistencias = 2 Or TransaccionG.IntControlExistencias = 3) And (TransaccionG.IntTipoTransaccion = 20 Or TransaccionG.IntTipoTransaccion = 4) Then

            Try

                Control = TblBodega.TxtClave
                DxErrorProvider2.SetError(Control, "")
                DxErrorProvider2.SetIconAlignment(Control, ErrorIconAlignment.BottomRight)

                If Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, TxtDocumento.Text) > 0 And DocumentoG.IntBodega <> TblBodega.TxtClave.Text Then
                    DxErrorProvider2.SetError(Control, "No se permite cambiar la bodega, el movimiento de la transaccion es salida", ErrorType.Critical)
                    Control.Focus()
                End If
            Catch ex As Exception

            End Try
            'se valida si existen registros, de ser asi no se permite cambiar la bodega.


        End If
    End Sub

    Sub ActivaTabTransaccon()
        Try
            'Muestra la pestaña de casos
            If TransaccionG.IntCasos Then
                TabEncabezado1.TabPages(4).PageVisible = True
                CtrlForma.LeerEvento(True)
            Else
                TabEncabezado1.TabPages(4).PageVisible = False
            End If

            'Muestra la pestaña de Pagos
            If TransaccionG.IntPagos Then
                TabEncabezado1.TabPages(5).PageVisible = True
                CtrlForma.LeerPagosDoc(TblTransaccion.TxtClave.Text, TxtDocumento.Text)
            Else
                TabEncabezado1.TabPages(5).PageVisible = False
            End If
            'se valida si la transacción maenja anexos
            If TransaccionG.IntManejaAnexos Then
                TabEncabezado1.TabPages(6).PageVisible = True
                CtrlForma.LeerAnexos(TblTransaccion.TxtClave.Text, TxtDocumento.Text)
            Else
                TabEncabezado1.TabPages(6).PageVisible = False
            End If
            'se valida si maneja extencion de salud para la dian
            If TransaccionG.IntExtensionDIAN = 1 Then
                TabEncabezado1.TabPages(7).PageVisible = True
                CtrlForma.LeerExtencionDian(TblTransaccion.TxtClave.Text, TxtDocumento.Text)
            Else
                TabEncabezado1.TabPages(7).PageVisible = False
            End If

            'Carga las imagenes segun la transaccion y el consecutivo.
            If TransaccionG.IntImagenes Then
                HgiImagenes.PicFoto.Image = Nothing
                TabEncabezado1.TabPages(3).PageVisible = True
                HgiImagenes.CmdCargarImagen.Visible = False
                HgiImagenes.CmdEliminarImagen.Visible = False
                HgiImagenes.CmdVisualizarImagen.Visible = False
                CtrlForma.GetImagenes()
            Else
                TabEncabezado1.TabPages(3).PageVisible = False
            End If


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Sub habilitaAnexos(ByVal PTransaccion As String, ByVal PDocumento As String)
        'Habilita anexos
        If Cl_FuncionesBD.ValidaDocumento(TransaccionG.IntIdTransaccion, PDocumento) = False Then
            DgrAnexos.Enabled = False
        Else
            DgrAnexos.Enabled = True
            If CmdGrabar.Enabled = False Then
                CtrlForma.LeerAnexos(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, True)
            Else
                CtrlForma.LeerAnexos(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, False)
            End If
        End If
    End Sub

    Private Sub DgrExtensiones_Guardar(sender As Object) Handles DgrExtensiones.Guardar
        CtrlForma.CmdExtencionesDian.GrabarGrid()
        '' DgrExtensiones.GridView1
    End Sub

    Private Sub BtnImportarExtenciones_Click(sender As Object, e As EventArgs) Handles BtnImportarExtenciones.Click
        Try
            'se envia a la funcion de leer el excel e insertar la informacion
            Funciones.LeerDeExcel("TblExtensionesDian", TblTransaccion.TxtClave.Text, TxtDocumento.Text, "0", False)
            'se carga el grid nuevamente
            CtrlForma.LeerExtencionDian(TblTransaccion.TxtClave.Text, TxtDocumento.Text)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Private Sub LblNumDoc_Click(sender As Object, e As EventArgs) Handles LblNumDoc.Click
        Try
            TxtDocumento.Text = LblNumDoc.Text
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DgrDescuento_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDescuento.CambiaColumna
        CambioDescuentoFinanciero = True

        Dim PstrCampo As String = ""

        '[654492] Se valida dias o fecha par asignar en la Tbldescuentofinanciero
        With DgrDescuento.GridView1
            Try
                PstrCampo = e.FocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Dias"
                        Dim nuevos_dias As Short = Cl_FuncionesFecha.DiasEntreFechas(DocumentoG.DatFecha, .GetRowCellValue(.FocusedRowHandle, "Fecha"), 0)
                        .SetFocusedRowCellValue(PstrCampo, nuevos_dias)
                    Case "DescFin"
                        Dim nueva_fecha As Date = Cl_FuncionesFecha.SumaFecha(DocumentoG.DatFecha, DateInterval.Day, .GetRowCellValue(.FocusedRowHandle, "Dias"))
                        .SetFocusedRowCellValue("Fecha", nueva_fecha)
                    Case "ValorDescFin"
                        'No se calcula el descuento cuando el documento no tiene detalle o el campo porcentaje de descuento esta vacío.
                        If Not Cl_FuncionesBD.GetDocumentoRegistros(TblTransaccion.TxtClave.Text, TxtDocumento.Text) = 0 AndAlso Not Convert.IsDBNull(.GetRowCellValue(.FocusedRowHandle, "DescFin")) Then
                            Dim Valor = Cl_FuncionesBD.GetDocumentoCampoDouble(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntSubtotal") * .GetRowCellValue(.FocusedRowHandle, "DescFin")
                            .SetFocusedRowCellValue("ValorDescFin", Valor)
                        End If
                End Select
            Catch ex As Exception
            End Try

        End With
    End Sub

    Private Sub TblTercero_Leave(sender As Object, e As EventArgs) Handles TblTercero.Leave
        Dim tab As DevExpress.XtraTab.XtraTabPage
        'Se valida si el tercero esta inactivo para inhabilitar los botones [704689]
        If Cl_FuncionesBD.GetTerceroCampoInteger(TblTercero.TxtClave.Text, "IntTEstado") = 0 Then
            'Se inhabilitan las pestañas del encabezado y botones  
            PanelBotones.Enabled = False
            For Each tab In TabEncabezado1.TabPages(0).TabControl.Controls
                If tab.Name <> "Datos1A" Then
                    tab.PageEnabled = False
                End If
            Next
            Exit Sub
        Else
            PanelBotones.Enabled = True
            For Each tab In TabEncabezado1.TabPages(0).TabControl.Controls
                tab.PageEnabled = True
            Next
        End If
    End Sub
    Private Sub TblTerceroAux_Cambia(sender As Object, e As EventArgs) Handles TblTerceroAux.Cambia
        TblDependencia2.TxtClave.Text = "01"
        TblDependencia2.TxtClave.Text = "0"
        TblDependencia2.CampoClave1 = TblTerceroAux.TxtClave.Text
    End Sub

    Private Sub DgrAnexos_KeyDown(sender As Object, e As KeyEventArgs) Handles DgrAnexos.KeyDown
        If e.KeyCode = Keys.Delete Then
            DgrAnexos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
        End If
    End Sub

    Private Sub DgrAnexos_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs) Handles DgrAnexos.PreviewKeyDown
        Dim Strsql As String
        Dim dtP As DataTable = New DataTable()
        Dim cmdP As New Cl_EjecutarSQL
        Dim PermisosExtra As Integer

        Strsql = CL_Permisos.GetPermisos("10211", 0, 1)
        dtP = cmdP.SelectSql(Strsql)
        PermisosExtra = CL_Permisos.GetPermisosExtrasTransaccion(TblTransaccion.TxtClave.Text, 0, 1)

        If PermisosExtra = 0 Then
            DgrAnexos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
        End If

        If dtP.Rows.Count < 1 And PermisosExtra < 0 Then
            DgrAnexos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
            'Cl_FuncionesForms.MensajeCritico("No puede eliminar este registro")
        End If

        If CmdGrabar.Enabled = False Then
            DgrAnexos.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
        End If

    End Sub

    Private Sub TblTerceroAux_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblTerceroAux.MostrarMaestro
        If e.KeyCode = Keys.F11 Then
            CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTerceroAux.TxtClave.Text)
        End If
    End Sub

    Private Sub TxtDocumento_Leave(sender As Object, e As EventArgs) Handles TxtDocumento.Leave
        habilitaAnexos(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento)
    End Sub

    Private Sub TxtTransRef_Leave(sender As Object, e As EventArgs) Handles TxtTransRef.Leave
        Dim tab As DevExpress.XtraTab.XtraTabPage

        If BolCerrarForm = True Then
            Exit Sub
        End If

        If Trim(TxtTransRef.Text) = String.Empty Then
            TxtTransRef.Text = "0"
        End If

        If TransaccionG.IntTipoDocumentoElectronico = 2 Or TransaccionG.IntTipoDocumentoElectronico = 3 Or TransaccionG.IntTipoDocumentoElectronico = 8 Or TransaccionG.IntTipoDocumentoElectronico = 9 Or TransaccionG.IntTipoDocumentoElectronico = 11 Then
            If TxtTransRef.Text = "0" And DocRef1.Text <> "0" Then
                Cl_FuncionesForms.MensajeCritico("La Transacción referencia para una Nota no puede ser 0")
                For Each tab In TabEncabezado1.TabPages(0).TabControl.Controls
                    If tab.Name <> "Datos1A" Then
                        tab.PageEnabled = False
                    End If
                Next
                TxtTransRef.Focus()
            Else
                For Each tab In TabEncabezado1.TabPages(0).TabControl.Controls
                    tab.PageEnabled = True
                Next
            End If
        End If
    End Sub

    Private Sub BtnConvertirDoc_Click(sender As Object, e As EventArgs) Handles BtnConvertirDoc.Click
        Dim FrmConvertir As New FrmConvertirFE("", "", 0, Me.MdiParent, TxtDocumento.Text, TblTransaccion.TxtClave.Text)
        'Dim Msg As String = ""

        'If Me.Name = "FrmDocumentosPos" Then
        '    FrmConvertir.TblTransaccionFE.CampoClave1 = "#FEPOS"
        'Else
        '    FrmConvertir.TblTransaccionFE.CampoClave1 = "#FE"
        'End If
        'FrmConvertir.ShowDialog()

        Dim Doc_origen As String = TxtDocumento.Text
        FrmConvertir.TblTransaccionFE.CampoClave1 = "#FE"
        FrmConvertir.FormOrigen = 0

        'Creacion del nuevo documento en BD y eliminacion del archivo original
        Try
            If TransaccionG.StrTransaccionDef <> "0" Then
                FrmConvertir.TblTransaccionFE.TxtClave.Text = TransaccionG.StrTransaccionDef
                FrmConvertir.CrearDocumento()
                If FrmConvertir.CerrarForm = True Then
                    FrmConvertir.CerrarForm = False
                    Exit Sub
                End If
            Else

                FrmConvertir.ShowDialog()

                If FrmConvertir.CerrarForm = True Then
                    FrmConvertir.CerrarForm = False
                    Exit Sub
                End If

            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(String.Format("No fue Posible la conversion del documento, Detalle - {0}", ex.Message))
            Exit Sub
        End Try

        'Se actualiza el formulario para poner de nuevo la info o llenarla manualmente
        'CtrlForma.LoadFormulario()
        transaccion_TeclaEnter(0)

        'Si el consecutivo que usa es diferente al que tenia antes de hacer la conversion le pone el mismo
        If Doc_origen <> TxtDocumento.Text Then
            TxtDocumento.Text = Doc_origen
        End If

        CtrlForma.LeerDetalle(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        TxtDocumento.Enabled = True
        Documento_TeclaEnter(0)
        TblTransaccion.Focus()
        TxtDocumento.Focus()

        'Se abre el formulario con el documento convertido: 0 - Documento, 1 - POS
        Dim FrmDoc As New FrmDocumentos(FrmConvertir.TblTransaccionFE.TxtClave.Text, CLng(FrmConvertir.Documento))
        FrmDoc.Show()

        FrmDoc.MdiParent = Cl_VariablesGlobales.FormaPpal 'FormPadre
        FrmDoc.TblTransaccion.TxtClave.Text = FrmConvertir.TblTransaccionFE.TxtClave.Text 'TblTransaccion.TxtClave.Text
        FrmDoc.TxtDocumento.Text = FrmConvertir.Documento.ToString()
        FrmDoc.transaccion_TeclaEnter(0)
        FrmDoc.TxtDocumento.Text = FrmConvertir.Documento.ToString()
        FrmDoc.Documento_TeclaEnter(0)

        FrmDoc.CtrlForma.ProcesoConvertirFE = True

        FrmDoc.CtrlForma.LoadObjetos(FrmDoc.DocumentoG, FrmDoc.TransaccionG)
        FrmDoc.Documento_TeclaEnter(0)

    End Sub

    Private Sub DgrDetalle_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs) Handles DgrDetalle.PreviewKeyDown
        'Validación para cuando se tiene activo actualizacion de precio automatico y se trata de eliminar un registro en una tr de entrada
        ' Caso 722629
        Dim Mensaje As String
        If e.KeyCode = Keys.Delete Then

            DgrDetalle.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True

            Mensaje = "Si elimina este registro el precio del producto no se actualizará nuevamente, deberá cambiarlo manualmente en el maestro de productos" & vbCrLf

            If DgrDetalle.GridView1.SelectedRowsCount > 1 Then
                Mensaje = "Si elimina los registros el precio de estos productos no se actualizará nuevamente, deberá cambiarlo manualmente en el maestro de productos" & vbCrLf
            End If

            Mensaje += vbCrLf & "¿Desea continuar con esta acción?"

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaPrecioAuto") = 1 And TransaccionG.IntTipoTransaccion = 1 Then

                If Cl_FuncionesForms.MensajeInterrogacion(Mensaje, False) = vbYes Then
                    DgrDetalle.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
                Else
                    DgrDetalle.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
                End If

            End If
        End If

    End Sub

    Private Sub ContextMenuStrip1_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ContextMenuStrip1.Opening
        Dim Permiso As String = String.Empty

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Permiso = "102118"
            Case 4
                Permiso = "402112"
        End Select

        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, Permiso)
        If CBool(Permisos.Consultar.Tag) = False Then
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub TxtDocCostos_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtDocCostos.KeyDown
        If e.KeyCode = Keys.F5 Then
            TxtDocCostos.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TxtTrCostos.Text) + 1
        End If
    End Sub

    Private Sub TxtTrCostos_Leave(sender As Object, e As EventArgs) Handles TxtTrCostos.Leave
        If Trim(TxtTrCostos.Text) = String.Empty Then
            TxtTrCostos.Text = 0
        End If
    End Sub
End Class