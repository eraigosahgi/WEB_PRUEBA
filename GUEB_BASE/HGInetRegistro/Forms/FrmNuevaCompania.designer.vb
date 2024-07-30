<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNuevaCompania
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem3 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmNuevaCompania))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.BtnSiguiente = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnAtras = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.TxtLicencia = New FworkHgi.HgiText()
        Me.HgiTextRUC = New FworkHgi.HgiText()
        Me.HgiTextTelefono = New FworkHgi.HgiText()
        Me.HgiTextDireccion = New FworkHgi.HgiText()
        Me.HgiTextid = New FworkHgi.HgiText()
        Me.TxtCompania = New FworkHgi.HgiText()
        Me.HgiTextNombre = New FworkHgi.HgiText()
        Me.DefaultLookAndFeel1 = New DevExpress.LookAndFeel.DefaultLookAndFeel(Me.components)
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        CType(Me.TxtLicencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextRUC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextid.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCompania.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(56, 91)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Compañia"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Location = New System.Drawing.Point(56, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Nit/CC"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Location = New System.Drawing.Point(56, 133)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Nombre"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Location = New System.Drawing.Point(56, 154)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Dirección"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Location = New System.Drawing.Point(56, 179)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Teléfono"
        '
        'BtnSiguiente
        '
        Me.BtnSiguiente.Location = New System.Drawing.Point(119, 329)
        Me.BtnSiguiente.Name = "BtnSiguiente"
        Me.BtnSiguiente.Size = New System.Drawing.Size(101, 23)
        Me.BtnSiguiente.TabIndex = 14
        Me.BtnSiguiente.Text = "Siguiente >"
        '
        'BtnAtras
        '
        Me.BtnAtras.Location = New System.Drawing.Point(12, 329)
        Me.BtnAtras.Name = "BtnAtras"
        Me.BtnAtras.Size = New System.Drawing.Size(101, 23)
        Me.BtnAtras.TabIndex = 20
        Me.BtnAtras.TabStop = False
        Me.BtnAtras.Text = "< Atras"
        '
        'BtnSalir
        '
        Me.BtnSalir.Location = New System.Drawing.Point(395, 329)
        Me.BtnSalir.Name = "BtnSalir"
        Me.BtnSalir.Size = New System.Drawing.Size(101, 23)
        Me.BtnSalir.TabIndex = 8
        Me.BtnSalir.TabStop = False
        Me.BtnSalir.Text = "Salir"
        '
        'TxtLicencia
        '
        Me.TxtLicencia.EnterMoveNextControl = True
        Me.TxtLicencia.Location = New System.Drawing.Point(148, 70)
        Me.TxtLicencia.Name = "TxtLicencia"
        Me.TxtLicencia.P_Defecto = CType(0, Byte)
        Me.TxtLicencia.P_Edicion = CType(1, Byte)
        Me.TxtLicencia.P_HgiNavegar = Nothing
        Me.TxtLicencia.P_Muestra = False
        Me.TxtLicencia.P_Tabla = ""
        Me.TxtLicencia.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtLicencia.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtLicencia.Properties.Appearance.Options.UseBackColor = True
        Me.TxtLicencia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtLicencia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtLicencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtLicencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtLicencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtLicencia.Size = New System.Drawing.Size(50, 20)
        ToolTipTitleItem1.Text = "HgiNet"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Código numérico que identificará la compañia al ingreso de la aplicación(1-100)"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.TxtLicencia.SuperTip = SuperToolTip1
        Me.TxtLicencia.TabIndex = 1
        Me.TxtLicencia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.TxtLicencia, "Código numérico que identificará la compañia al ingreso de la aplicación")
        '
        'HgiTextRUC
        '
        Me.HgiTextRUC.EditValue = ""
        Me.HgiTextRUC.EnterMoveNextControl = True
        Me.HgiTextRUC.Location = New System.Drawing.Point(170, 243)
        Me.HgiTextRUC.Name = "HgiTextRUC"
        Me.HgiTextRUC.P_Defecto = CType(0, Byte)
        Me.HgiTextRUC.P_Edicion = CType(1, Byte)
        Me.HgiTextRUC.P_HgiNavegar = Nothing
        Me.HgiTextRUC.P_Muestra = False
        Me.HgiTextRUC.P_Tabla = ""
        Me.HgiTextRUC.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiTextRUC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextRUC.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextRUC.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextRUC.Properties.Appearance.Options.UseFont = True
        Me.HgiTextRUC.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextRUC.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextRUC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextRUC.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextRUC.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextRUC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiTextRUC.Size = New System.Drawing.Size(274, 22)
        ToolTipTitleItem2.Text = "Registro Unico de Compañias"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Esta es la clave para registrar y editar la compañia adquirida, y debe ser de uso" & _
    " exclusvo del cliente. "
        SuperToolTip2.Items.Add(ToolTipTitleItem2)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.HgiTextRUC.SuperTip = SuperToolTip2
        Me.HgiTextRUC.TabIndex = 13
        Me.HgiTextRUC.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.HgiTextRUC, "Clave suministrada en la adquisición del Software")
        '
        'HgiTextTelefono
        '
        Me.HgiTextTelefono.EnterMoveNextControl = True
        Me.HgiTextTelefono.Location = New System.Drawing.Point(148, 176)
        Me.HgiTextTelefono.Name = "HgiTextTelefono"
        Me.HgiTextTelefono.P_Defecto = CType(0, Byte)
        Me.HgiTextTelefono.P_Edicion = CType(1, Byte)
        Me.HgiTextTelefono.P_HgiNavegar = Nothing
        Me.HgiTextTelefono.P_Muestra = False
        Me.HgiTextTelefono.P_Tabla = ""
        Me.HgiTextTelefono.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextTelefono.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextTelefono.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextTelefono.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextTelefono.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextTelefono.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextTelefono.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextTelefono.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextTelefono.Size = New System.Drawing.Size(270, 20)
        Me.HgiTextTelefono.TabIndex = 11
        Me.HgiTextTelefono.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.HgiTextTelefono, "Teléfono")
        '
        'HgiTextDireccion
        '
        Me.HgiTextDireccion.EnterMoveNextControl = True
        Me.HgiTextDireccion.Location = New System.Drawing.Point(148, 154)
        Me.HgiTextDireccion.Name = "HgiTextDireccion"
        Me.HgiTextDireccion.P_Defecto = CType(0, Byte)
        Me.HgiTextDireccion.P_Edicion = CType(1, Byte)
        Me.HgiTextDireccion.P_HgiNavegar = Nothing
        Me.HgiTextDireccion.P_Muestra = False
        Me.HgiTextDireccion.P_Tabla = ""
        Me.HgiTextDireccion.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextDireccion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDireccion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDireccion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextDireccion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDireccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDireccion.Size = New System.Drawing.Size(270, 20)
        Me.HgiTextDireccion.TabIndex = 9
        Me.HgiTextDireccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.HgiTextDireccion, "Dirección")
        '
        'HgiTextid
        '
        Me.HgiTextid.EnterMoveNextControl = True
        Me.HgiTextid.Location = New System.Drawing.Point(148, 112)
        Me.HgiTextid.Name = "HgiTextid"
        Me.HgiTextid.P_Defecto = CType(0, Byte)
        Me.HgiTextid.P_Edicion = CType(1, Byte)
        Me.HgiTextid.P_HgiNavegar = Nothing
        Me.HgiTextid.P_Muestra = False
        Me.HgiTextid.P_Tabla = ""
        Me.HgiTextid.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextid.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextid.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextid.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextid.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextid.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextid.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextid.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextid.Size = New System.Drawing.Size(117, 20)
        Me.HgiTextid.TabIndex = 5
        Me.HgiTextid.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.HgiTextid, "Identificación del Cliente sin espacios ni guiones")
        '
        'TxtCompania
        '
        Me.TxtCompania.EnterMoveNextControl = True
        Me.TxtCompania.Location = New System.Drawing.Point(148, 91)
        Me.TxtCompania.Name = "TxtCompania"
        Me.TxtCompania.P_Defecto = CType(0, Byte)
        Me.TxtCompania.P_Edicion = CType(1, Byte)
        Me.TxtCompania.P_HgiNavegar = Nothing
        Me.TxtCompania.P_Muestra = False
        Me.TxtCompania.P_Tabla = ""
        Me.TxtCompania.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCompania.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCompania.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCompania.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCompania.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCompania.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCompania.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCompania.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCompania.Size = New System.Drawing.Size(50, 20)
        ToolTipTitleItem3.Text = "HgiNet"
        ToolTipItem3.LeftIndent = 6
        ToolTipItem3.Text = "Código numérico que identificará la compañia al ingreso de la aplicación(1-100)"
        SuperToolTip3.Items.Add(ToolTipTitleItem3)
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.TxtCompania.SuperTip = SuperToolTip3
        Me.TxtCompania.TabIndex = 3
        Me.TxtCompania.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.TxtCompania, "Código numérico que identificará la compañia al ingreso de la aplicación")
        '
        'HgiTextNombre
        '
        Me.HgiTextNombre.EnterMoveNextControl = True
        Me.HgiTextNombre.Location = New System.Drawing.Point(148, 133)
        Me.HgiTextNombre.Name = "HgiTextNombre"
        Me.HgiTextNombre.P_Defecto = CType(0, Byte)
        Me.HgiTextNombre.P_Edicion = CType(1, Byte)
        Me.HgiTextNombre.P_HgiNavegar = Nothing
        Me.HgiTextNombre.P_Muestra = False
        Me.HgiTextNombre.P_Tabla = ""
        Me.HgiTextNombre.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextNombre.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextNombre.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextNombre.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextNombre.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextNombre.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNombre.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextNombre.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextNombre.Size = New System.Drawing.Size(270, 20)
        Me.HgiTextNombre.TabIndex = 7
        Me.HgiTextNombre.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.HgiTextNombre, "Nombre de la Compañía")
        '
        'DefaultLookAndFeel1
        '
        Me.DefaultLookAndFeel1.LookAndFeel.SkinName = "Black"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(116, 246)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 16)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "RUC"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Location = New System.Drawing.Point(56, 70)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 13)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Licencia"
        '
        'FrmNuevaCompania
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImage = Global.HgiRegistro.My.Resources.Resources.HGIruc1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(506, 364)
        Me.Controls.Add(Me.TxtLicencia)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.BtnSalir)
        Me.Controls.Add(Me.BtnSiguiente)
        Me.Controls.Add(Me.BtnAtras)
        Me.Controls.Add(Me.HgiTextRUC)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.HgiTextTelefono)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.HgiTextDireccion)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.HgiTextid)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TxtCompania)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.HgiTextNombre)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(600, 600)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(507, 322)
        Me.Name = "FrmNuevaCompania"
        Me.Text = "Registrar Nueva Compañía"
        CType(Me.TxtLicencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextRUC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextid.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCompania.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HgiTextNombre As FworkHgi.HgiText
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TxtCompania As FworkHgi.HgiText
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents HgiTextid As FworkHgi.HgiText
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents HgiTextDireccion As FworkHgi.HgiText
    Friend WithEvents HgiTextTelefono As FworkHgi.HgiText
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents BtnSiguiente As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnAtras As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiTextRUC As FworkHgi.HgiText
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents DefaultLookAndFeel1 As DevExpress.LookAndFeel.DefaultLookAndFeel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TxtLicencia As FworkHgi.HgiText
    Friend WithEvents Label7 As System.Windows.Forms.Label
End Class
