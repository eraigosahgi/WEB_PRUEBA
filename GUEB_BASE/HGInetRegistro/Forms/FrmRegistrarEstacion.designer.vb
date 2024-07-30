<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegistrarEstacion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRegistrarEstacion))
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.BtnRegistrar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.DatFechaReg = New FworkHgi.HgiFecha()
        Me.HgiTextAccesosLibres = New FworkHgi.HgiText()
        Me.HgiTextNroAccesos = New FworkHgi.HgiText()
        Me.TxtPIN = New FworkHgi.HgiText()
        Me.HgiTextNombre = New FworkHgi.HgiText()
        Me.HgiTextIdLicencia = New FworkHgi.HgiText()
        Me.HgiTextSerialAct = New FworkHgi.HgiText()
        CType(Me.DatFechaReg.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaReg.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextAccesosLibres.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextNroAccesos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPIN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextIdLicencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextSerialAct.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Location = New System.Drawing.Point(38, 126)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(44, 13)
        Me.Label17.TabIndex = 117
        Me.Label17.Text = "Nombre"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(184, 242)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(31, 20)
        Me.Label18.TabIndex = 116
        Me.Label18.Text = "Pin"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.Color.Transparent
        Me.Label20.Location = New System.Drawing.Point(38, 149)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(78, 13)
        Me.Label20.TabIndex = 114
        Me.Label20.Text = "Nro Accesos(*)"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.BackColor = System.Drawing.Color.Transparent
        Me.Label21.Location = New System.Drawing.Point(38, 170)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(79, 13)
        Me.Label21.TabIndex = 113
        Me.Label21.Text = "Fecha Registro"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.Transparent
        Me.Label22.Location = New System.Drawing.Point(38, 102)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(78, 13)
        Me.Label22.TabIndex = 112
        Me.Label22.Text = "Nro Estación(*)"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(324, 242)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(163, 20)
        Me.Label15.TabIndex = 103
        Me.Label15.Text = "Serial de Activación(*)"
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Location = New System.Drawing.Point(122, 360)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.Size = New System.Drawing.Size(138, 32)
        Me.BtnRegistrar.TabIndex = 6
        Me.BtnRegistrar.Text = "Registrar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Location = New System.Drawing.Point(352, 360)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(135, 32)
        Me.BtnCancelar.TabIndex = 5
        Me.BtnCancelar.Text = "Cancelar"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(194, 149)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 13)
        Me.Label1.TabIndex = 123
        Me.Label1.Text = "Nro Accesos Libres"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Location = New System.Drawing.Point(445, 102)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(61, 32)
        Me.SimpleButton1.TabIndex = 125
        Me.SimpleButton1.Text = "Cancelar"
        Me.SimpleButton1.Visible = False
        '
        'DatFechaReg
        '
        Me.DatFechaReg.EditValue = Nothing
        Me.DatFechaReg.EnterMoveNextControl = True
        Me.DatFechaReg.Location = New System.Drawing.Point(123, 164)
        Me.DatFechaReg.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaReg.Name = "DatFechaReg"
        Me.DatFechaReg.P_Defecto = CType(0, Byte)
        Me.DatFechaReg.P_HgiNavegar = Nothing
        Me.DatFechaReg.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaReg.Properties.Appearance.Options.UseFont = True
        Me.DatFechaReg.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaReg.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaReg.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaReg.Properties.Mask.EditMask = "g"
        Me.DatFechaReg.Properties.ValidateOnEnterKey = True
        Me.DatFechaReg.Size = New System.Drawing.Size(92, 20)
        Me.DatFechaReg.TabIndex = 126
        '
        'HgiTextAccesosLibres
        '
        Me.HgiTextAccesosLibres.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextAccesosLibres.Enabled = False
        Me.HgiTextAccesosLibres.EnterMoveNextControl = True
        Me.HgiTextAccesosLibres.Location = New System.Drawing.Point(299, 142)
        Me.HgiTextAccesosLibres.Name = "HgiTextAccesosLibres"
        Me.HgiTextAccesosLibres.P_Defecto = CType(0, Byte)
        Me.HgiTextAccesosLibres.P_Edicion = CType(1, Byte)
        Me.HgiTextAccesosLibres.P_HgiNavegar = Nothing
        Me.HgiTextAccesosLibres.P_Muestra = False
        Me.HgiTextAccesosLibres.P_Tabla = Nothing
        Me.HgiTextAccesosLibres.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextAccesosLibres.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextAccesosLibres.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextAccesosLibres.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextAccesosLibres.Size = New System.Drawing.Size(73, 20)
        Me.HgiTextAccesosLibres.TabIndex = 122
        Me.HgiTextAccesosLibres.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextNroAccesos
        '
        Me.HgiTextNroAccesos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextNroAccesos.EnterMoveNextControl = True
        Me.HgiTextNroAccesos.Location = New System.Drawing.Point(122, 142)
        Me.HgiTextNroAccesos.Name = "HgiTextNroAccesos"
        Me.HgiTextNroAccesos.P_Defecto = CType(0, Byte)
        Me.HgiTextNroAccesos.P_Edicion = CType(1, Byte)
        Me.HgiTextNroAccesos.P_HgiNavegar = Nothing
        Me.HgiTextNroAccesos.P_Muestra = False
        Me.HgiTextNroAccesos.P_Tabla = Nothing
        Me.HgiTextNroAccesos.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextNroAccesos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNroAccesos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextNroAccesos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNroAccesos.Size = New System.Drawing.Size(66, 20)
        Me.HgiTextNroAccesos.TabIndex = 6
        Me.HgiTextNroAccesos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtPIN
        '
        Me.TxtPIN.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPIN.Enabled = False
        Me.TxtPIN.EnterMoveNextControl = True
        Me.TxtPIN.Location = New System.Drawing.Point(153, 268)
        Me.TxtPIN.Name = "TxtPIN"
        Me.TxtPIN.P_Defecto = CType(0, Byte)
        Me.TxtPIN.P_Edicion = CType(1, Byte)
        Me.TxtPIN.P_HgiNavegar = Nothing
        Me.TxtPIN.P_Muestra = False
        Me.TxtPIN.P_Tabla = Nothing
        Me.TxtPIN.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.TxtPIN.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPIN.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPIN.Properties.Appearance.Options.UseFont = True
        Me.TxtPIN.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPIN.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPIN.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black
        Me.TxtPIN.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtPIN.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPIN.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPIN.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.TxtPIN.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtPIN.Properties.MaxLength = 6
        Me.TxtPIN.Size = New System.Drawing.Size(104, 28)
        Me.TxtPIN.TabIndex = 3
        Me.TxtPIN.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextNombre
        '
        Me.HgiTextNombre.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextNombre.EnterMoveNextControl = True
        Me.HgiTextNombre.Location = New System.Drawing.Point(122, 120)
        Me.HgiTextNombre.Name = "HgiTextNombre"
        Me.HgiTextNombre.P_Defecto = CType(0, Byte)
        Me.HgiTextNombre.P_Edicion = CType(1, Byte)
        Me.HgiTextNombre.P_HgiNavegar = Nothing
        Me.HgiTextNombre.P_Muestra = False
        Me.HgiTextNombre.P_Tabla = Nothing
        Me.HgiTextNombre.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextNombre.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNombre.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextNombre.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNombre.Size = New System.Drawing.Size(250, 20)
        Me.HgiTextNombre.TabIndex = 2
        Me.HgiTextNombre.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextIdLicencia
        '
        Me.HgiTextIdLicencia.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextIdLicencia.EnterMoveNextControl = True
        Me.HgiTextIdLicencia.Location = New System.Drawing.Point(122, 99)
        Me.HgiTextIdLicencia.Name = "HgiTextIdLicencia"
        Me.HgiTextIdLicencia.P_Defecto = CType(0, Byte)
        Me.HgiTextIdLicencia.P_Edicion = CType(1, Byte)
        Me.HgiTextIdLicencia.P_HgiNavegar = Nothing
        Me.HgiTextIdLicencia.P_Muestra = False
        Me.HgiTextIdLicencia.P_Tabla = Nothing
        Me.HgiTextIdLicencia.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextIdLicencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextIdLicencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextIdLicencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextIdLicencia.Size = New System.Drawing.Size(47, 20)
        Me.HgiTextIdLicencia.TabIndex = 1
        Me.HgiTextIdLicencia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextSerialAct
        '
        Me.HgiTextSerialAct.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextSerialAct.EnterMoveNextControl = True
        Me.HgiTextSerialAct.Location = New System.Drawing.Point(352, 266)
        Me.HgiTextSerialAct.Name = "HgiTextSerialAct"
        Me.HgiTextSerialAct.P_Defecto = CType(0, Byte)
        Me.HgiTextSerialAct.P_Edicion = CType(1, Byte)
        Me.HgiTextSerialAct.P_HgiNavegar = Nothing
        Me.HgiTextSerialAct.P_Muestra = False
        Me.HgiTextSerialAct.P_Tabla = Nothing
        Me.HgiTextSerialAct.Properties.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.HgiTextSerialAct.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseFont = True
        Me.HgiTextSerialAct.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextSerialAct.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextSerialAct.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextSerialAct.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextSerialAct.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiTextSerialAct.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.HgiTextSerialAct.Properties.MaxLength = 6
        Me.HgiTextSerialAct.Size = New System.Drawing.Size(103, 28)
        Me.HgiTextSerialAct.TabIndex = 8
        Me.HgiTextSerialAct.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'FrmRegistrarEstacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(612, 404)
        Me.Controls.Add(Me.DatFechaReg)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.HgiTextAccesosLibres)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.HgiTextNroAccesos)
        Me.Controls.Add(Me.TxtPIN)
        Me.Controls.Add(Me.HgiTextNombre)
        Me.Controls.Add(Me.HgiTextIdLicencia)
        Me.Controls.Add(Me.HgiTextSerialAct)
        Me.Controls.Add(Me.Label15)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(1000, 500)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(628, 281)
        Me.Name = "FrmRegistrarEstacion"
        Me.Text = "Registrar Estación"
        CType(Me.DatFechaReg.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaReg.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextAccesosLibres.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextNroAccesos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPIN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextIdLicencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextSerialAct.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents HgiTextNroAccesos As FworkHgi.HgiText
    Friend WithEvents TxtPIN As FworkHgi.HgiText
    Friend WithEvents HgiTextNombre As FworkHgi.HgiText
    Friend WithEvents HgiTextIdLicencia As FworkHgi.HgiText
    Friend WithEvents HgiTextSerialAct As FworkHgi.HgiText
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents BtnRegistrar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents HgiTextAccesosLibres As FworkHgi.HgiText
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DatFechaReg As FworkHgi.HgiFecha
End Class
