Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.IO

Public Class FrmFormatosNet
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Public CMD As Cl_EjecutarSQL

    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim StrSQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

    ''' <summary>
    ''' Formnato que estan editando en cada momento
    ''' </summary>
    ''' <remarks></remarks>
    Public FormatoActual As String

    ''' <summary>
    ''' Ruta donde se exportará e importaran los formatos
    ''' </summary>
    ''' <remarks></remarks>
    Public ruta As String
#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
        ActivarOpciones()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()

        Try
            Me.Text = "Diseñador de Documentos"
            StrSQL = "SELECT" & vbCrLf
            StrSQL += "IntIdFormato as IdFormato" & vbCrLf
            StrSQL += ",StrNombre as Nombre" & vbCrLf
            StrSQL += ",ByteFormato as Formato" & vbCrLf
            StrSQL += ",ByteFormato2 as FormatoDetalle" & vbCrLf
            StrSQL += ",ByteFormato1 as FormatoCartera" & vbCrLf
            StrSQL += ",IntTipo as Tipo" & vbCrLf
            StrSQL += ",IntDestino as Destino" & vbCrLf
            StrSQL += ",BitImprimeCartera as ImprimeCartera" & vbCrLf
			StrSQL += ",IntActualizaValores as ActualizaValores" & vbCrLf
            StrSQL += ",IntStickers as Stickers" & vbCrLf
            StrSQL += ",IntImprimeImagenes as ImprimeImagenes" & vbCrLf
			StrSQL += ",IntAgrupa as Agrupa" & vbCrLf
			StrSQL += ",IntAgrupaDetalle as AgrupaDetalle" & vbCrLf
			StrSQL += ",BitSeparaDoc as SeparaDoc" & vbCrLf
            StrSQL += ",BitDetalleGrupo as DetalleGrupo" & vbCrLf
            StrSQL += ",IntNroRegistros as NroRegistros" & vbCrLf
            StrSQL += ",IntTipoCartera as TipoCartera" & vbCrLf
            StrSQL += ",IntAnexoSoloTr as AnexoSoloTr" & vbCrLf
			StrSQL += ",StrMarcaAgua as MarcaAgua" & vbCrLf
			StrSQL += ",IntNrCopias as NrCopias" & vbCrLf
            StrSQL += "FROM TblFormatosNet" & vbCrLf
            Select Case Cl_VariablesGlobales.IdAplicativo
                Case 1
                    'StrSQL += "Where IntTipo in (1,2,3,6,7)" & vbCrLf
                Case 2
                    'StrSQL += "Where IntTipo in (4)" & vbCrLf
                Case 3
                    'StrSQL += "Where IntTipo in (5)" & vbCrLf
            End Select



            CMD = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = CMD.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
            LECTOR.MoveFirst()

            'Enlace de datos
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "IdFormato", True))
            HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
            HgiMemoFormato.DataBindings.Add(New Binding("EditValue", LECTOR, "Formato", True))
            HgiMemoFormato1.DataBindings.Add(New Binding("EditValue", LECTOR, "FormatoCartera", True))
            HgiMemoFormato2.DataBindings.Add(New Binding("EditValue", LECTOR, "FormatoDetalle", True))
            CboTipoFormato.DataBindings.Add(New Binding("EditValue", LECTOR, "Tipo", True))
            CboDestino.DataBindings.Add(New Binding("SelectedIndex", LECTOR, "Destino", True))
            ChkAnexo.DataBindings.Add(New Binding("Checked", LECTOR, "ImprimeCartera", True))
			ChkActualizaVal.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaValores", True))
            ChkStickers.DataBindings.Add(New Binding("Checked", LECTOR, "Stickers", True))
            ChkImprimeImagenes.DataBindings.Add(New Binding("Checked", LECTOR, "ImprimeImagenes", True))
			ChkAgrupa.DataBindings.Add(New Binding("Checked", LECTOR, "Agrupa", True))
			ChkAgrupaDetalle.DataBindings.Add(New Binding("Checked", LECTOR, "AgrupaDetalle", True))
			CboTipoAnexo.DataBindings.Add(New Binding("SelectedIndex", LECTOR, "TipoCartera", True))
            ChkSoloTransaccion.DataBindings.Add(New Binding("Checked", LECTOR, "AnexoSoloTr", True))
            HgiCheckSeparaDoc.DataBindings.Add(New Binding("Checked", LECTOR, "SeparaDoc", True))
            HgiCheckDetalleGrupo.DataBindings.Add(New Binding("Checked", LECTOR, "DetalleGrupo", True))
            HgiTextNroReg.DataBindings.Add(New Binding("EditValue", LECTOR, "NroRegistros", True))
			TxtMarcaAgua.DataBindings.Add(New Binding("Text", LECTOR, "MarcaAgua", True))
			TxtNrCopias.DataBindings.Add(New Binding("Text", LECTOR, "NrCopias", True))
            CMD.ds.Tables(0).Columns("Destino").DefaultValue = 0
            CMD.ds.Tables(0).Columns("ImprimeCartera").DefaultValue = 0
            CMD.ds.Tables(0).Columns("SeparaDoc").DefaultValue = 0
            CMD.ds.Tables(0).Columns("DetalleGrupo").DefaultValue = 0
            CMD.ds.Tables(0).Columns("NroRegistros").DefaultValue = 0


            'Filtro por defecto del Buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

            'Transacción
            With CboTipoFormato
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoFormato")
                .Inicializa1()
            End With

            'Enlazar grid
            HgiGrid1.DataSource = LECTOR

            HgiNavegar1.frm = Me
            HgiNavegar1.AsignarForma()
            Cl_FuncionesForms.CentrarForma(Me)
            FormatoGrid()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub


    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
    End Sub

#End Region

#Region "Eventos Propios de la forma"



    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub

    Private Sub BtnDesingEncabezado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDesingEncabezado.Click
        FormatoActual = "Encabezado"
        DiseñarFormato()
    End Sub

    Private Sub BtnExportarEncabezado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnExportarEncabezado.Click
        FormatoActual = "Encabezado"
        ExportarFormato()
    End Sub

    Private Sub BtnImportarEncabezado_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImportarEncabezado.Click
        FormatoActual = "Encabezado"
        ImportarFormato()
    End Sub

    Private Sub BtnDiseñarDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDiseñarDetalle.Click
        FormatoActual = "Detalle"
        DiseñarFormato()
    End Sub

    Private Sub BtnExportarDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnExportarDetalle.Click
        FormatoActual = "Detalle"
        ExportarFormato()
    End Sub

    Private Sub BtnImportarDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImportarDetalle.Click
        FormatoActual = "Detalle"
        ImportarFormato()
    End Sub

    Private Sub BtnDiseñarAnexo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDiseñarFormato.Click
        FormatoActual = "Anexo"
        DiseñarFormato()
    End Sub

    Private Sub BtnExportarAnexo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnExportarAnexo.Click
        FormatoActual = "Anexo"
        ExportarFormato()
    End Sub

    Private Sub BtnImportarAnexo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImportarAnexo.Click
        FormatoActual = "Anexo"
        ImportarFormato()
    End Sub

    ''' <summary>
    ''' Guarda los formatos
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Guardar()
        If HgiNavegar1.Operacion = HgiNavegar.Accion.Nuevo Then
            'Encabezado
            If Not IsArray(HgiMemoFormato.Text) Then
                CrearInforme(CType(CboTipoFormato.EditValue, Byte))
            End If
            'Detalle
            If Not IsArray(HgiMemoFormato2.Text) Then
                CrearInformeDetalle()
            End If
            'Cartera
            If Not IsArray(HgiMemoFormato1.Text) Then
                CrearInformeAnexo()
            End If
        End If
        HgiNavegar1.Guardar()
    End Sub

    ''' <summary>
    ''' Crear informe ppal
    ''' </summary>
    ''' <param name="Tipo"></param>
    ''' <remarks></remarks>
    Public Sub CrearInforme(ByVal Tipo As Byte)
        Dim clinf As New Cl_Informes(Me)
        Dim stream As New MemoryStream()
        clinf.CrearInforme2(Tipo)
        clinf.Inf.SaveLayout(stream)
        Me.HgiMemoFormato.EditValue = stream.ToArray
    End Sub

    ''' <summary>
    ''' Crear detalle de informe
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CrearInformeDetalle()
        Dim stream As New MemoryStream()
        Dim clinf As New Cl_Informes(Me)
        clinf.CrearInformeDetalleDoc()
        clinf.Inf.SaveLayout(stream)
        Me.HgiMemoFormato2.EditValue = stream.ToArray
    End Sub

    ''' <summary>
    ''' Crear informe Cartera
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CrearInformeAnexo()
        Dim stream As New MemoryStream()
        Dim clinf As New Cl_Informes(Me)
        clinf.CrearInformeCartera()
        clinf.Inf.SaveLayout(stream)
        Me.HgiMemoFormato1.EditValue = stream.ToArray
    End Sub

    ''' <summary>
    ''' Exportar formato
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ExportarFormato()
        SaveFileDialog1.FileName = HgiTextDescripcion.Text & ".repx"
        SaveFileDialog1.ShowDialog()
        ruta = SaveFileDialog1.FileName
        If ruta <> HgiTextDescripcion.Text & ".repx" Then
            Select Case FormatoActual
                Case "Encabezado"
                    Cl_FuncionesArchivos.GuardarArchivos(CType(Me.HgiMemoFormato.EditValue, Byte()), ruta)
                Case "Detalle"
                    Cl_FuncionesArchivos.GuardarArchivos(CType(Me.HgiMemoFormato2.EditValue, Byte()), ruta)
                Case "Anexo"
                    Cl_FuncionesArchivos.GuardarArchivos(CType(Me.HgiMemoFormato1.EditValue, Byte()), ruta)
                Case Else

            End Select
            Cl_FuncionesForms.MensajeSatisfactorio("El formato se exporto satisfactoriamente en:" & ruta)
        End If
    End Sub

    ''' <summary>
    ''' Importar Formato
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ImportarFormato()
        OpenFileDialog1.FileName = ""
        ruta = ""
        OpenFileDialog1.ShowDialog()
        ruta = OpenFileDialog1.FileName
        If ruta <> "" Then
            Select Case FormatoActual
                Case "Encabezado"
                    Me.HgiMemoFormato.EditValue = Cl_FuncionesArchivos.LeerArchivos1(ruta)
                Case "Detalle"
                    Me.HgiMemoFormato2.EditValue = Cl_FuncionesArchivos.LeerArchivos1(ruta)
                Case "Anexo"
                    Me.HgiMemoFormato1.EditValue = Cl_FuncionesArchivos.LeerArchivos1(ruta)
                Case Else
            End Select
            Cl_FuncionesForms.MensajeSatisfactorio("El formato se importo satisfactoriamente de:" & ruta)
        End If
    End Sub

    ''' <summary>
    ''' Diseñar el formato correspondiente
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DiseñarFormato()
        Dim FRM As New Frm_DesingInf
        Try
            Try
                FRM.PFormato = CInt(HgiText1.Text)
                FRM.Tabla = TblTabla
                FRM.Documento = CLng(TxtDocumento.Text)

            Catch ex As Exception

            End Try

            FRM.ObjFrmReportes = Me
            FRM.ShowDialog()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

#End Region

    Public Sub ActivarCampos(ByVal activar As Boolean)
        Try
            HgiNavegar1.ActivarCampos(activar)
            Cl_FuncionesForms.RecorreControlesTab(TabEncabezado, activar, 2, HgiNavegar1)
            Cl_FuncionesForms.RecorreControlesTab(TabDetalle, activar, 2, HgiNavegar1)
            Cl_FuncionesForms.RecorreControlesTab(TabAnexo, activar, 2, HgiNavegar1)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub HgiComboMTipo_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboTipoFormato.EditValueChanged
        ActivarOpciones()
    End Sub

    Private Sub HgiCheckCartera_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAnexo.CheckedChanged
        ActivarOpciones()
    End Sub


    ''' <summary>
    ''' Activa las opciones según el tipo de documento
    ''' </summary>
    ''' <remarks></remarks>

    Public Sub ActivarOpciones()
        HgiCheckDetalleGrupo.Visible = False
        Me.TabDetalle.PageVisible = False
        Me.ChkAnexo.Visible = False
		Me.ChkAgrupa.Visible = False
		Me.ChkAgrupaDetalle.Visible = False
		Me.TabAnexo.PageVisible = False
        HgiTextNroReg.Visible = False
        LblNroRegistros.Visible = False
        Select Case CInt(CboTipoFormato.EditValue)
            Case 1, 18
                Me.ChkAnexo.Visible = True
				Me.ChkAgrupa.Visible = True
				Me.ChkAgrupaDetalle.Visible = True
				Me.TabDetalle.PageVisible = True
				HgiCheckDetalleGrupo.Visible = False
				HgiTextNroReg.Visible = True
				LblNroRegistros.Visible = True
				If ChkAnexo.Checked Then
					Me.TabAnexo.PageVisible = True
				Else
					Me.TabAnexo.PageVisible = False
				End If
            Case 2
                Me.ChkAnexo.Visible = True
				Me.ChkAgrupa.Visible = True
				Me.ChkAgrupaDetalle.Visible = True
				HgiCheckDetalleGrupo.Visible = False
                HgiTextNroReg.Visible = True
                LblNroRegistros.Visible = True
                If ChkAnexo.Checked Then
                    Me.TabAnexo.PageVisible = True
                Else
                    Me.TabAnexo.PageVisible = False
                End If
            Case 15
                Me.ChkAnexo.Visible = True
				Me.ChkAgrupa.Visible = True
				Me.ChkAgrupaDetalle.Visible = True
				Me.TabDetalle.PageVisible = True
                HgiCheckDetalleGrupo.Visible = False
                HgiTextNroReg.Visible = True
                LblNroRegistros.Visible = True
            Case 20

                Me.TabDetalle.PageVisible = True
                HgiCheckDetalleGrupo.Visible = False
                HgiTextNroReg.Visible = True
                LblNroRegistros.Visible = True
                ChkActualizaVal.Visible = False
                ChkStickers.Visible = False
                ChkImprimeImagenes.Visible = False

        End Select
        Select Case CInt(CboTipoFormato.EditValue)
            Case 1, 2, 3, 18, 20
                TblTabla.Tabla = "TblTransacciones"
				TblTabla.titulo = "Transaccion"
				TblTabla.Visible = True
				LblDocumento.Visible = True
				TxtDocumento.Visible = True
            Case 4
                TblTabla.Tabla = "TblComprobantes"
                TblTabla.titulo = "Comprobante"
                TblTabla.Visible = True
                LblDocumento.Visible = True
                TxtDocumento.Visible = True
			Case 5, 10, 11, 13, 14, 16, 17
				TblTabla.Tabla = "TblEmpleados"
				TblTabla.titulo = "Empleado"
				TblTabla.Visible = True
				LblDocumento.Visible = False
				TxtDocumento.Visible = False
            Case 6
                TblTabla.Tabla = "TblEventos"
                TblTabla.titulo = "Caso"
                TblTabla.Visible = True
                LblDocumento.Visible = False
                TxtDocumento.Visible = False
            Case 7
                TblTabla.Tabla = "TblProductos"
                TblTabla.titulo = "Producto"
                TblTabla.Visible = True
                LblDocumento.Visible = False
                TxtDocumento.Visible = False
            Case 8, 9, 19
                TblTabla.Tabla = "TblTerceros"
                TblTabla.titulo = "Tercero"
                TblTabla.Visible = True
                LblDocumento.Visible = False
                TxtDocumento.Visible = False
            Case 12
                TblTabla.Tabla = "TblDetalleMovCaja"
                TblTabla.titulo = "Movimientos"
                TblTabla.Visible = False
                LblDocumento.Visible = True
                TxtDocumento.Visible = True
                LblDocumento.Text = "nro"
            Case 15
                TblTabla.Tabla = "TblTransacciones"
                TblTabla.titulo = "Transaccion"
                TblTabla.Visible = True
                LblDocumento.Visible = True
				TxtDocumento.Visible = True
            Case Else


        End Select



    End Sub

    Private Sub CboTipoAnexo_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboTipoAnexo.EditValueChanged
        Try
            ChkSoloTransaccion.Visible = False
            Select Case CboTipoAnexo.SelectedIndex
                Case 0, 1
                    ChkSoloTransaccion.Visible = True
            End Select

        Catch ex As Exception

        End Try
    End Sub



    Private Sub CboTipoAnexo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboTipoAnexo.SelectedIndexChanged
        Try

        Catch ex As Exception

        End Try
    End Sub
End Class