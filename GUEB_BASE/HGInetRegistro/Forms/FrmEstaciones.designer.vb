<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEstaciones
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEstaciones))
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmdActualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiTextAccesosLibres = New FworkHgi.HgiText()
        Me.HgiTextFechaRegistro = New FworkHgi.HgiText()
        Me.HgiTextNroAccesos = New FworkHgi.HgiText()
        Me.HgiTextPIN = New FworkHgi.HgiText()
        Me.HgiTextNombre = New FworkHgi.HgiText()
        Me.HgiTextEstId = New FworkHgi.HgiText()
        Me.HgiTextSerialAct = New FworkHgi.HgiText()
        Me.HgiTextIdPrograma = New FworkHgi.HgiText()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        CType(Me.HgiTextAccesosLibres.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextFechaRegistro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextNroAccesos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextPIN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextEstId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextSerialAct.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextIdPrograma.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Location = New System.Drawing.Point(23, 128)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(44, 13)
        Me.Label17.TabIndex = 98
        Me.Label17.Text = "Nombre"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Location = New System.Drawing.Point(23, 150)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(25, 13)
        Me.Label18.TabIndex = 97
        Me.Label18.Text = "PIN"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.Color.Transparent
        Me.Label20.Location = New System.Drawing.Point(23, 180)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(78, 13)
        Me.Label20.TabIndex = 95
        Me.Label20.Text = "Nro Accesos(*)"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.BackColor = System.Drawing.Color.Transparent
        Me.Label21.Location = New System.Drawing.Point(23, 202)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(79, 13)
        Me.Label21.TabIndex = 94
        Me.Label21.Text = "Fecha Registro"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.Transparent
        Me.Label22.Location = New System.Drawing.Point(23, 95)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(78, 13)
        Me.Label22.TabIndex = 93
        Me.Label22.Text = "Nro Estación(*)"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(19, 239)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(140, 16)
        Me.Label15.TabIndex = 84
        Me.Label15.Text = "Serial de Activación(*)"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(179, 180)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 13)
        Me.Label1.TabIndex = 125
        Me.Label1.Text = "Nro Accesos Libres"
        '
        'CmdActualizar
        '
        Me.CmdActualizar.Location = New System.Drawing.Point(384, 187)
        Me.CmdActualizar.Name = "CmdActualizar"
        Me.CmdActualizar.Size = New System.Drawing.Size(61, 32)
        Me.CmdActualizar.TabIndex = 128
        Me.CmdActualizar.Text = "Actualizar"
        '
        'HgiTextAccesosLibres
        '
        Me.HgiTextAccesosLibres.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextAccesosLibres.Enabled = False
        Me.HgiTextAccesosLibres.EnterMoveNextControl = True
        Me.HgiTextAccesosLibres.Location = New System.Drawing.Point(284, 177)
        Me.HgiTextAccesosLibres.Name = "HgiTextAccesosLibres"
        Me.HgiTextAccesosLibres.P_Defecto = CType(0, Byte)
        Me.HgiTextAccesosLibres.P_Edicion = CType(1, Byte)
        Me.HgiTextAccesosLibres.P_HgiNavegar = Nothing
        Me.HgiTextAccesosLibres.P_Muestra = True
        Me.HgiTextAccesosLibres.P_Tabla = ""
        Me.HgiTextAccesosLibres.Properties.Appearance.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextAccesosLibres.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextAccesosLibres.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextAccesosLibres.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextAccesosLibres.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextAccesosLibres.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextAccesosLibres.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextAccesosLibres.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextAccesosLibres.Properties.ReadOnly = True
        Me.HgiTextAccesosLibres.Size = New System.Drawing.Size(73, 20)
        Me.HgiTextAccesosLibres.TabIndex = 124
        Me.HgiTextAccesosLibres.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextFechaRegistro
        '
        Me.HgiTextFechaRegistro.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextFechaRegistro.Enabled = False
        Me.HgiTextFechaRegistro.EnterMoveNextControl = True
        Me.HgiTextFechaRegistro.Location = New System.Drawing.Point(107, 199)
        Me.HgiTextFechaRegistro.Name = "HgiTextFechaRegistro"
        Me.HgiTextFechaRegistro.P_Defecto = CType(0, Byte)
        Me.HgiTextFechaRegistro.P_Edicion = CType(1, Byte)
        Me.HgiTextFechaRegistro.P_HgiNavegar = Nothing
        Me.HgiTextFechaRegistro.P_Muestra = True
        Me.HgiTextFechaRegistro.P_Tabla = ""
        Me.HgiTextFechaRegistro.Properties.Appearance.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextFechaRegistro.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextFechaRegistro.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextFechaRegistro.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextFechaRegistro.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextFechaRegistro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextFechaRegistro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextFechaRegistro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextFechaRegistro.Properties.ReadOnly = True
        Me.HgiTextFechaRegistro.Size = New System.Drawing.Size(122, 20)
        Me.HgiTextFechaRegistro.TabIndex = 92
        Me.HgiTextFechaRegistro.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextNroAccesos
        '
        Me.HgiTextNroAccesos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextNroAccesos.EnterMoveNextControl = True
        Me.HgiTextNroAccesos.Location = New System.Drawing.Point(107, 173)
        Me.HgiTextNroAccesos.Name = "HgiTextNroAccesos"
        Me.HgiTextNroAccesos.P_Defecto = CType(0, Byte)
        Me.HgiTextNroAccesos.P_Edicion = CType(1, Byte)
        Me.HgiTextNroAccesos.P_HgiNavegar = Nothing
        Me.HgiTextNroAccesos.P_Muestra = True
        Me.HgiTextNroAccesos.P_Tabla = ""
        Me.HgiTextNroAccesos.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextNroAccesos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextNroAccesos.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextNroAccesos.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextNroAccesos.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextNroAccesos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNroAccesos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextNroAccesos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNroAccesos.Size = New System.Drawing.Size(66, 20)
        Me.HgiTextNroAccesos.TabIndex = 91
        Me.HgiTextNroAccesos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextPIN
        '
        Me.HgiTextPIN.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextPIN.Enabled = False
        Me.HgiTextPIN.EnterMoveNextControl = True
        Me.HgiTextPIN.Location = New System.Drawing.Point(107, 147)
        Me.HgiTextPIN.Name = "HgiTextPIN"
        Me.HgiTextPIN.P_Defecto = CType(0, Byte)
        Me.HgiTextPIN.P_Edicion = CType(1, Byte)
        Me.HgiTextPIN.P_HgiNavegar = Nothing
        Me.HgiTextPIN.P_Muestra = True
        Me.HgiTextPIN.P_Tabla = ""
        Me.HgiTextPIN.Properties.Appearance.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextPIN.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextPIN.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextPIN.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextPIN.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextPIN.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextPIN.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextPIN.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextPIN.Properties.ReadOnly = True
        Me.HgiTextPIN.Size = New System.Drawing.Size(106, 20)
        Me.HgiTextPIN.TabIndex = 88
        Me.HgiTextPIN.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextNombre
        '
        Me.HgiTextNombre.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextNombre.EnterMoveNextControl = True
        Me.HgiTextNombre.Location = New System.Drawing.Point(107, 121)
        Me.HgiTextNombre.Name = "HgiTextNombre"
        Me.HgiTextNombre.P_Defecto = CType(0, Byte)
        Me.HgiTextNombre.P_Edicion = CType(1, Byte)
        Me.HgiTextNombre.P_HgiNavegar = Nothing
        Me.HgiTextNombre.P_Muestra = True
        Me.HgiTextNombre.P_Tabla = ""
        Me.HgiTextNombre.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextNombre.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextNombre.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextNombre.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextNombre.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextNombre.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNombre.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextNombre.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNombre.Size = New System.Drawing.Size(250, 20)
        Me.HgiTextNombre.TabIndex = 87
        Me.HgiTextNombre.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextEstId
        '
        Me.HgiTextEstId.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextEstId.EnterMoveNextControl = True
        Me.HgiTextEstId.Location = New System.Drawing.Point(107, 92)
        Me.HgiTextEstId.Name = "HgiTextEstId"
        Me.HgiTextEstId.P_Defecto = CType(0, Byte)
        Me.HgiTextEstId.P_Edicion = CType(1, Byte)
        Me.HgiTextEstId.P_HgiNavegar = Nothing
        Me.HgiTextEstId.P_Muestra = True
        Me.HgiTextEstId.P_Tabla = ""
        Me.HgiTextEstId.Properties.Appearance.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextEstId.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextEstId.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextEstId.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextEstId.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextEstId.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextEstId.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextEstId.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextEstId.Properties.ReadOnly = True
        Me.HgiTextEstId.Size = New System.Drawing.Size(47, 20)
        Me.HgiTextEstId.TabIndex = 86
        Me.HgiTextEstId.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextSerialAct
        '
        Me.HgiTextSerialAct.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextSerialAct.EditValue = "XXXXXXXXXXXXX"
        Me.HgiTextSerialAct.Enabled = False
        Me.HgiTextSerialAct.EnterMoveNextControl = True
        Me.HgiTextSerialAct.Location = New System.Drawing.Point(165, 234)
        Me.HgiTextSerialAct.Name = "HgiTextSerialAct"
        Me.HgiTextSerialAct.P_Defecto = CType(0, Byte)
        Me.HgiTextSerialAct.P_Edicion = CType(1, Byte)
        Me.HgiTextSerialAct.P_HgiNavegar = Nothing
        Me.HgiTextSerialAct.P_Muestra = True
        Me.HgiTextSerialAct.P_Tabla = ""
        Me.HgiTextSerialAct.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiTextSerialAct.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextSerialAct.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseFont = True
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextSerialAct.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextSerialAct.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextSerialAct.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextSerialAct.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiTextSerialAct.Properties.ReadOnly = True
        Me.HgiTextSerialAct.Size = New System.Drawing.Size(266, 24)
        Me.HgiTextSerialAct.TabIndex = 83
        Me.HgiTextSerialAct.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextIdPrograma
        '
        Me.HgiTextIdPrograma.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextIdPrograma.EnterMoveNextControl = True
        Me.HgiTextIdPrograma.Location = New System.Drawing.Point(107, 313)
        Me.HgiTextIdPrograma.Name = "HgiTextIdPrograma"
        Me.HgiTextIdPrograma.P_Defecto = CType(0, Byte)
        Me.HgiTextIdPrograma.P_Edicion = CType(1, Byte)
        Me.HgiTextIdPrograma.P_HgiNavegar = Nothing
        Me.HgiTextIdPrograma.P_Muestra = True
        Me.HgiTextIdPrograma.P_Tabla = ""
        Me.HgiTextIdPrograma.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextIdPrograma.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextIdPrograma.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextIdPrograma.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextIdPrograma.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextIdPrograma.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextIdPrograma.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextIdPrograma.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextIdPrograma.Size = New System.Drawing.Size(55, 20)
        Me.HgiTextIdPrograma.TabIndex = 100
        Me.HgiTextIdPrograma.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(0, 291)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.TabIndex = 127
        '
        'FrmEstaciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = Global.HgiRegistro.My.Resources.Resources.HGIedicionEstaciones
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(491, 353)
        Me.Controls.Add(Me.CmdActualizar)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.HgiTextAccesosLibres)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.HgiTextFechaRegistro)
        Me.Controls.Add(Me.HgiTextNroAccesos)
        Me.Controls.Add(Me.HgiTextPIN)
        Me.Controls.Add(Me.HgiTextNombre)
        Me.Controls.Add(Me.HgiTextEstId)
        Me.Controls.Add(Me.HgiTextSerialAct)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.HgiTextIdPrograma)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(507, 392)
        Me.MinimizeBox = False
        Me.Name = "FrmEstaciones"
        Me.Text = "Edición de Estaciones"
        CType(Me.HgiTextAccesosLibres.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextFechaRegistro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextNroAccesos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextPIN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextEstId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextSerialAct.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextIdPrograma.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

End Sub
    Friend WithEvents HgiTextIdPrograma As FworkHgi.HgiText
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents HgiTextFechaRegistro As FworkHgi.HgiText
    Friend WithEvents HgiTextNroAccesos As FworkHgi.HgiText
    Friend WithEvents HgiTextPIN As FworkHgi.HgiText
    Friend WithEvents HgiTextNombre As FworkHgi.HgiText
    Friend WithEvents HgiTextEstId As FworkHgi.HgiText
    Friend WithEvents HgiTextSerialAct As FworkHgi.HgiText
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents HgiTextAccesosLibres As FworkHgi.HgiText
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents CmdActualizar As DevExpress.XtraEditors.SimpleButton
End Class
