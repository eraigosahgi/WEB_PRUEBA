<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HgiNavegar
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HgiNavegar))
        Me.ToolTipComandos = New System.Windows.Forms.ToolTip()
        Me.CmdPrimero = New System.Windows.Forms.Button()
        Me.ListaImagenes = New System.Windows.Forms.ImageList()
        Me.CmdSalir = New System.Windows.Forms.Button()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.CmdImprimir = New System.Windows.Forms.Button()
        Me.CmdGrabar = New System.Windows.Forms.Button()
        Me.CmdNuevo = New System.Windows.Forms.Button()
        Me.CmdUltimo = New System.Windows.Forms.Button()
        Me.CmdEditar = New System.Windows.Forms.Button()
        Me.CmdSiguiente = New System.Windows.Forms.Button()
        Me.CmdEliminar = New System.Windows.Forms.Button()
        Me.CmdAnterior = New System.Windows.Forms.Button()
        Me.CmdBuscar = New System.Windows.Forms.Button()
        Me.ToolTipFiltrado = New System.Windows.Forms.ToolTip()
        Me.Defectox = New FworkHgi.HgiCheck()
        Me.Lector = New System.Windows.Forms.BindingSource()
        Me.GroupHgiNavegar = New DevExpress.XtraEditors.GroupControl()
        Me.CheckFiltro = New FworkHgi.HgiCheck()
        Me.TxtNroRegistro = New FworkHgi.HgiText()
        Me.LblRegistro = New FworkHgi.HgiText()
        Me.DatFechaAct = New FworkHgi.HgiFecha()
        CType(Me.Defectox.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Lector, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupHgiNavegar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupHgiNavegar.SuspendLayout()
        CType(Me.CheckFiltro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNroRegistro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LblRegistro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAct.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAct.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolTipComandos
        '
        Me.ToolTipComandos.IsBalloon = True
        Me.ToolTipComandos.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.ToolTipComandos.ToolTipTitle = "Hgi"
        '
        'CmdPrimero
        '
        Me.CmdPrimero.BackColor = System.Drawing.SystemColors.Window
        Me.CmdPrimero.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdPrimero.Font = New System.Drawing.Font("Microsoft Sans Serif", 5.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdPrimero.ForeColor = System.Drawing.SystemColors.Control
        Me.CmdPrimero.ImageIndex = 12
        Me.CmdPrimero.ImageList = Me.ListaImagenes
        Me.CmdPrimero.Location = New System.Drawing.Point(176, 0)
        Me.CmdPrimero.Name = "CmdPrimero"
        Me.CmdPrimero.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdPrimero.Size = New System.Drawing.Size(25, 34)
        Me.CmdPrimero.TabIndex = 5
        Me.CmdPrimero.TabStop = False
        Me.CmdPrimero.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdPrimero, "Primero")
        Me.CmdPrimero.UseVisualStyleBackColor = False
        '
        'ListaImagenes
        '
        Me.ListaImagenes.ImageStream = CType(resources.GetObject("ListaImagenes.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ListaImagenes.TransparentColor = System.Drawing.Color.Transparent
        Me.ListaImagenes.Images.SetKeyName(0, "delete.ico")
        Me.ListaImagenes.Images.SetKeyName(1, "edit.ico")
        Me.ListaImagenes.Images.SetKeyName(2, "HgiAnterior.ico")
        Me.ListaImagenes.Images.SetKeyName(3, "HgiAsc.ico")
        Me.ListaImagenes.Images.SetKeyName(4, "HgiBuscar.ico")
        Me.ListaImagenes.Images.SetKeyName(5, "HgiDesc.ico")
        Me.ListaImagenes.Images.SetKeyName(6, "HgiDesFiltrar.ico")
        Me.ListaImagenes.Images.SetKeyName(7, "HgiEditar.ico")
        Me.ListaImagenes.Images.SetKeyName(8, "HgiError.ico")
        Me.ListaImagenes.Images.SetKeyName(9, "HgiFiltrar.ico")
        Me.ListaImagenes.Images.SetKeyName(10, "HgiImprimir.ico")
        Me.ListaImagenes.Images.SetKeyName(11, "HgiNuevo.ico")
        Me.ListaImagenes.Images.SetKeyName(12, "HgiPrimero.ico")
        Me.ListaImagenes.Images.SetKeyName(13, "HgiSalir.ico")
        Me.ListaImagenes.Images.SetKeyName(14, "HgiSiguiente.ico")
        Me.ListaImagenes.Images.SetKeyName(15, "HgiUltimo.ico")
        Me.ListaImagenes.Images.SetKeyName(16, "printer.ico")
        Me.ListaImagenes.Images.SetKeyName(17, "save.ico")
        Me.ListaImagenes.Images.SetKeyName(18, "undo.ico")
        '
        'CmdSalir
        '
        Me.CmdSalir.BackColor = System.Drawing.SystemColors.Window
        Me.CmdSalir.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdSalir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdSalir.ImageIndex = 13
        Me.CmdSalir.ImageList = Me.ListaImagenes
        Me.CmdSalir.Location = New System.Drawing.Point(451, 0)
        Me.CmdSalir.Name = "CmdSalir"
        Me.CmdSalir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdSalir.Size = New System.Drawing.Size(34, 34)
        Me.CmdSalir.TabIndex = 14
        Me.CmdSalir.TabStop = False
        Me.CmdSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdSalir, "Salir")
        Me.CmdSalir.UseVisualStyleBackColor = False
        '
        'CmdCancelar
        '
        Me.CmdCancelar.BackColor = System.Drawing.SystemColors.Window
        Me.CmdCancelar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdCancelar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdCancelar.ImageIndex = 18
        Me.CmdCancelar.ImageList = Me.ListaImagenes
        Me.CmdCancelar.Location = New System.Drawing.Point(385, 0)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdCancelar.Size = New System.Drawing.Size(34, 34)
        Me.CmdCancelar.TabIndex = 4
        Me.CmdCancelar.TabStop = False
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdCancelar, "Cancelar")
        Me.CmdCancelar.UseVisualStyleBackColor = False
        '
        'CmdImprimir
        '
        Me.CmdImprimir.BackColor = System.Drawing.SystemColors.Window
        Me.CmdImprimir.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdImprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdImprimir.ImageIndex = 10
        Me.CmdImprimir.ImageList = Me.ListaImagenes
        Me.CmdImprimir.Location = New System.Drawing.Point(418, 0)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdImprimir.Size = New System.Drawing.Size(34, 34)
        Me.CmdImprimir.TabIndex = 13
        Me.CmdImprimir.TabStop = False
        Me.CmdImprimir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdImprimir, "Imprimir")
        Me.CmdImprimir.UseVisualStyleBackColor = False
        '
        'CmdGrabar
        '
        Me.CmdGrabar.BackColor = System.Drawing.SystemColors.Window
        Me.CmdGrabar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdGrabar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdGrabar.ImageIndex = 17
        Me.CmdGrabar.ImageList = Me.ListaImagenes
        Me.CmdGrabar.Location = New System.Drawing.Point(70, 0)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdGrabar.Size = New System.Drawing.Size(34, 34)
        Me.CmdGrabar.TabIndex = 2
        Me.CmdGrabar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdGrabar, "Guardar")
        Me.CmdGrabar.UseVisualStyleBackColor = False
        '
        'CmdNuevo
        '
        Me.CmdNuevo.AccessibleDescription = "ss"
        Me.CmdNuevo.BackColor = System.Drawing.SystemColors.Window
        Me.CmdNuevo.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdNuevo.ForeColor = System.Drawing.Color.White
        Me.CmdNuevo.ImageKey = "HgiNuevo.ico"
        Me.CmdNuevo.ImageList = Me.ListaImagenes
        Me.CmdNuevo.Location = New System.Drawing.Point(2, 0)
        Me.CmdNuevo.Name = "CmdNuevo"
        Me.CmdNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdNuevo.Size = New System.Drawing.Size(34, 34)
        Me.CmdNuevo.TabIndex = 0
        Me.CmdNuevo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdNuevo, "Nuevo")
        Me.CmdNuevo.UseVisualStyleBackColor = False
        '
        'CmdUltimo
        '
        Me.CmdUltimo.BackColor = System.Drawing.SystemColors.Window
        Me.CmdUltimo.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdUltimo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdUltimo.ImageIndex = 15
        Me.CmdUltimo.ImageList = Me.ListaImagenes
        Me.CmdUltimo.Location = New System.Drawing.Point(358, 0)
        Me.CmdUltimo.Name = "CmdUltimo"
        Me.CmdUltimo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdUltimo.Size = New System.Drawing.Size(27, 34)
        Me.CmdUltimo.TabIndex = 10
        Me.CmdUltimo.TabStop = False
        Me.CmdUltimo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdUltimo, "Último")
        Me.CmdUltimo.UseVisualStyleBackColor = False
        '
        'CmdEditar
        '
        Me.CmdEditar.BackColor = System.Drawing.SystemColors.Window
        Me.CmdEditar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdEditar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdEditar.ImageIndex = 7
        Me.CmdEditar.ImageList = Me.ListaImagenes
        Me.CmdEditar.Location = New System.Drawing.Point(36, 0)
        Me.CmdEditar.Name = "CmdEditar"
        Me.CmdEditar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdEditar.Size = New System.Drawing.Size(34, 34)
        Me.CmdEditar.TabIndex = 1
        Me.CmdEditar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdEditar, "Editar")
        Me.CmdEditar.UseVisualStyleBackColor = False
        '
        'CmdSiguiente
        '
        Me.CmdSiguiente.BackColor = System.Drawing.SystemColors.Window
        Me.CmdSiguiente.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdSiguiente.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdSiguiente.ImageIndex = 14
        Me.CmdSiguiente.ImageList = Me.ListaImagenes
        Me.CmdSiguiente.Location = New System.Drawing.Point(332, 0)
        Me.CmdSiguiente.Name = "CmdSiguiente"
        Me.CmdSiguiente.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdSiguiente.Size = New System.Drawing.Size(27, 34)
        Me.CmdSiguiente.TabIndex = 9
        Me.CmdSiguiente.TabStop = False
        Me.CmdSiguiente.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdSiguiente, "Siguiente")
        Me.CmdSiguiente.UseVisualStyleBackColor = False
        '
        'CmdEliminar
        '
        Me.CmdEliminar.BackColor = System.Drawing.SystemColors.Window
        Me.CmdEliminar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdEliminar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdEliminar.ImageIndex = 0
        Me.CmdEliminar.ImageList = Me.ListaImagenes
        Me.CmdEliminar.Location = New System.Drawing.Point(103, 0)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdEliminar.Size = New System.Drawing.Size(34, 34)
        Me.CmdEliminar.TabIndex = 3
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdEliminar, "Eliminar")
        Me.CmdEliminar.UseVisualStyleBackColor = False
        '
        'CmdAnterior
        '
        Me.CmdAnterior.BackColor = System.Drawing.SystemColors.Window
        Me.CmdAnterior.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdAnterior.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdAnterior.ImageIndex = 2
        Me.CmdAnterior.ImageList = Me.ListaImagenes
        Me.CmdAnterior.Location = New System.Drawing.Point(200, 0)
        Me.CmdAnterior.Name = "CmdAnterior"
        Me.CmdAnterior.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdAnterior.Size = New System.Drawing.Size(25, 34)
        Me.CmdAnterior.TabIndex = 6
        Me.CmdAnterior.TabStop = False
        Me.CmdAnterior.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolTipComandos.SetToolTip(Me.CmdAnterior, "Anterior")
        Me.CmdAnterior.UseVisualStyleBackColor = False
        '
        'CmdBuscar
        '
        Me.CmdBuscar.BackColor = System.Drawing.SystemColors.Window
        Me.CmdBuscar.ImageIndex = 4
        Me.CmdBuscar.ImageList = Me.ListaImagenes
        Me.CmdBuscar.Location = New System.Drawing.Point(138, 0)
        Me.CmdBuscar.Name = "CmdBuscar"
        Me.CmdBuscar.Size = New System.Drawing.Size(34, 34)
        Me.CmdBuscar.TabIndex = 11
        Me.ToolTipComandos.SetToolTip(Me.CmdBuscar, "Buscar")
        Me.CmdBuscar.UseVisualStyleBackColor = False
        '
        'ToolTipFiltrado
        '
        Me.ToolTipFiltrado.IsBalloon = True
        Me.ToolTipFiltrado.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.ToolTipFiltrado.ToolTipTitle = "Filtrado"
        '
        'Defectox
        '
        Me.Defectox.DeshabilitaM = True
        Me.Defectox.Location = New System.Drawing.Point(435, 40)
        Me.Defectox.Name = "Defectox"
        Me.Defectox.P_Edicion = 1
        Me.Defectox.Properties.AutoHeight = False
        Me.Defectox.Properties.AutoWidth = True
        Me.Defectox.Properties.Caption = "Defecto"
        Me.Defectox.Size = New System.Drawing.Size(59, 19)
        Me.Defectox.TabIndex = 49
        Me.Defectox.TabStop = False
        Me.ToolTipFiltrado.SetToolTip(Me.Defectox, "Selecciona este Registro Como Valor por defecto en otros formularios")
        Me.Defectox.Visible = False
        '
        'Lector
        '
        '
        'GroupHgiNavegar
        '
        Me.GroupHgiNavegar.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.GroupHgiNavegar.Appearance.ForeColor = System.Drawing.Color.Transparent
        Me.GroupHgiNavegar.Appearance.Options.UseBackColor = True
        Me.GroupHgiNavegar.Appearance.Options.UseForeColor = True
        Me.GroupHgiNavegar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.GroupHgiNavegar.CaptionLocation = DevExpress.Utils.Locations.Bottom
        Me.GroupHgiNavegar.Controls.Add(Me.Defectox)
        Me.GroupHgiNavegar.Controls.Add(Me.CheckFiltro)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdBuscar)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdAnterior)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdEliminar)
        Me.GroupHgiNavegar.Controls.Add(Me.TxtNroRegistro)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdSiguiente)
        Me.GroupHgiNavegar.Controls.Add(Me.LblRegistro)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdEditar)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdUltimo)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdNuevo)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdGrabar)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdImprimir)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdCancelar)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdSalir)
        Me.GroupHgiNavegar.Controls.Add(Me.CmdPrimero)
        Me.GroupHgiNavegar.Controls.Add(Me.DatFechaAct)
        Me.GroupHgiNavegar.Location = New System.Drawing.Point(0, 0)
        Me.GroupHgiNavegar.Name = "GroupHgiNavegar"
        Me.GroupHgiNavegar.Size = New System.Drawing.Size(490, 57)
        Me.GroupHgiNavegar.TabIndex = 17
        '
        'CheckFiltro
        '
        Me.CheckFiltro.DeshabilitaM = True
        Me.CheckFiltro.Location = New System.Drawing.Point(3, 36)
        Me.CheckFiltro.Name = "CheckFiltro"
        Me.CheckFiltro.P_Edicion = -1
        Me.CheckFiltro.Properties.AutoHeight = False
        Me.CheckFiltro.Properties.AutoWidth = True
        Me.CheckFiltro.Properties.Caption = "Mensaje de Filtro"
        Me.CheckFiltro.Size = New System.Drawing.Size(103, 19)
        Me.CheckFiltro.TabIndex = 15
        Me.CheckFiltro.Visible = False
        '
        'TxtNroRegistro
        '
        Me.TxtNroRegistro.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtNroRegistro.EnterMoveNextControl = True
        Me.TxtNroRegistro.Location = New System.Drawing.Point(231, 7)
        Me.TxtNroRegistro.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtNroRegistro.Name = "TxtNroRegistro"
        Me.TxtNroRegistro.P_Defecto = CType(0, Byte)
        Me.TxtNroRegistro.P_Edicion = -1
        Me.TxtNroRegistro.P_HgiNavegar = Nothing
        Me.TxtNroRegistro.P_Muestra = False
        Me.TxtNroRegistro.P_Tabla = ""
        Me.TxtNroRegistro.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtNroRegistro.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtNroRegistro.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtNroRegistro.Properties.Appearance.Options.UseBackColor = True
        Me.TxtNroRegistro.Properties.Appearance.Options.UseFont = True
        Me.TxtNroRegistro.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNroRegistro.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtNroRegistro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNroRegistro.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtNroRegistro.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtNroRegistro.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtNroRegistro.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtNroRegistro.Properties.AppearanceFocused.BackColor = System.Drawing.Color.Gray
        Me.TxtNroRegistro.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtNroRegistro.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtNroRegistro.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtNroRegistro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNroRegistro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNroRegistro.Size = New System.Drawing.Size(35, 20)
        Me.TxtNroRegistro.TabIndex = 7
        Me.TxtNroRegistro.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblRegistro
        '
        Me.LblRegistro.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.LblRegistro.EnterMoveNextControl = True
        Me.LblRegistro.Location = New System.Drawing.Point(266, 7)
        Me.LblRegistro.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblRegistro.Name = "LblRegistro"
        Me.LblRegistro.P_Defecto = CType(0, Byte)
        Me.LblRegistro.P_Edicion = -1
        Me.LblRegistro.P_HgiNavegar = Nothing
        Me.LblRegistro.P_Muestra = False
        Me.LblRegistro.P_Tabla = ""
        Me.LblRegistro.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.LblRegistro.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRegistro.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LblRegistro.Properties.Appearance.Options.UseBackColor = True
        Me.LblRegistro.Properties.Appearance.Options.UseFont = True
        Me.LblRegistro.Properties.Appearance.Options.UseForeColor = True
        Me.LblRegistro.Properties.Appearance.Options.UseTextOptions = True
        Me.LblRegistro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblRegistro.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.LblRegistro.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.LblRegistro.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.LblRegistro.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.LblRegistro.Properties.AppearanceFocused.BackColor = System.Drawing.Color.Gray
        Me.LblRegistro.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.LblRegistro.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.LblRegistro.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.LblRegistro.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.LblRegistro.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.LblRegistro.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.LblRegistro.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.LblRegistro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.LblRegistro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblRegistro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.LblRegistro.Size = New System.Drawing.Size(60, 20)
        Me.LblRegistro.TabIndex = 8
        Me.LblRegistro.TabStop = False
        Me.LblRegistro.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'DatFechaAct
        '
        Me.DatFechaAct.EditValue = Nothing
        Me.DatFechaAct.EnterMoveNextControl = True
        Me.DatFechaAct.Location = New System.Drawing.Point(231, 8)
        Me.DatFechaAct.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaAct.Name = "DatFechaAct"
        Me.DatFechaAct.P_Defecto = CType(1, Byte)
        Me.DatFechaAct.P_HgiNavegar = Nothing
        Me.DatFechaAct.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFechaAct.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFechaAct.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaAct.Properties.Appearance.Options.UseBackColor = True
        Me.DatFechaAct.Properties.Appearance.Options.UseFont = True
        Me.DatFechaAct.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.DatFechaAct.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.DatFechaAct.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFechaAct.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFechaAct.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.DatFechaAct.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFechaAct.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaAct.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaAct.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaAct.Properties.NullValuePrompt = "Null"
        Me.DatFechaAct.Size = New System.Drawing.Size(75, 20)
        Me.DatFechaAct.TabIndex = 50
        '
        'HgiNavegar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.Controls.Add(Me.GroupHgiNavegar)
        Me.MaximumSize = New System.Drawing.Size(490, 55)
        Me.MinimumSize = New System.Drawing.Size(490, 55)
        Me.Name = "HgiNavegar"
        Me.Size = New System.Drawing.Size(490, 55)
        CType(Me.Defectox.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Lector, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupHgiNavegar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupHgiNavegar.ResumeLayout(False)
        Me.GroupHgiNavegar.PerformLayout()
        CType(Me.CheckFiltro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNroRegistro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LblRegistro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAct.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAct.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents ToolTipComandos As System.Windows.Forms.ToolTip
    Public WithEvents Lector As System.Windows.Forms.BindingSource
    Friend WithEvents ListaImagenes As System.Windows.Forms.ImageList
    Friend WithEvents ToolTipFiltrado As System.Windows.Forms.ToolTip
    Public WithEvents CmdPrimero As System.Windows.Forms.Button
    Public WithEvents CmdSalir As System.Windows.Forms.Button
    Public WithEvents CmdCancelar As System.Windows.Forms.Button
    Public WithEvents CmdImprimir As System.Windows.Forms.Button
    Public WithEvents CmdGrabar As System.Windows.Forms.Button
    Public WithEvents CmdNuevo As System.Windows.Forms.Button
    Public WithEvents CmdUltimo As System.Windows.Forms.Button
    Public WithEvents CmdEditar As System.Windows.Forms.Button
    Public WithEvents CmdSiguiente As System.Windows.Forms.Button
    Public WithEvents CmdEliminar As System.Windows.Forms.Button
    Public WithEvents CmdAnterior As System.Windows.Forms.Button
    Public WithEvents CmdBuscar As System.Windows.Forms.Button
    Friend WithEvents CheckFiltro As FworkHgi.HgiCheck
    Public WithEvents GroupHgiNavegar As DevExpress.XtraEditors.GroupControl
    Public WithEvents Defectox As FworkHgi.HgiCheck
    Public WithEvents DatFechaAct As FworkHgi.HgiFecha
    Public WithEvents LblRegistro As FworkHgi.HgiText
    Public WithEvents TxtNroRegistro As FworkHgi.HgiText

End Class
