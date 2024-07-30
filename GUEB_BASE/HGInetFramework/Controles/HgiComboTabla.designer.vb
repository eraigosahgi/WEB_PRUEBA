<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HgiComboTabla
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.CboDatos = New FworkHgi.HgiCombo()
        Me.TxtClave = New FworkHgi.HgiText()
        Me.LblNombre = New FworkHgi.HgiLabel()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboDatos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
        '
        'CboDatos
        '
        Me.CboDatos.EnterMoveNextControl = True
        Me.CboDatos.Location = New System.Drawing.Point(126, 0)
        Me.CboDatos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboDatos.Name = "CboDatos"
        Me.CboDatos.P_Defecto = CType(1, Byte)
        Me.CboDatos.P_Edicion = -1
        Me.CboDatos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboDatos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 7.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboDatos.Properties.Appearance.Options.UseBackColor = True
        Me.CboDatos.Properties.Appearance.Options.UseFont = True
        Me.CboDatos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.CboDatos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.CboDatos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboDatos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboDatos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.CboDatos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboDatos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboDatos.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboDatos.Size = New System.Drawing.Size(84, 20)
        Me.CboDatos.TabIndex = 4
        Me.CboDatos.TipoDato = FworkHgi.HgiCombo.TipoDatos.Let_Num
        '
        'TxtClave
        '
        Me.TxtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtClave.EnterMoveNextControl = True
        Me.TxtClave.Location = New System.Drawing.Point(80, 0)
        Me.TxtClave.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtClave.Name = "TxtClave"
        Me.TxtClave.P_Defecto = CType(1, Byte)
        Me.TxtClave.P_Edicion = -1
        Me.TxtClave.P_HgiNavegar = Nothing
        Me.TxtClave.P_Muestra = True
        Me.TxtClave.P_Tabla = ""
        Me.TxtClave.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtClave.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtClave.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtClave.Properties.Appearance.Options.UseBackColor = True
        Me.TxtClave.Properties.Appearance.Options.UseFont = True
        Me.TxtClave.Properties.Appearance.Options.UseForeColor = True
        Me.TxtClave.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtClave.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtClave.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtClave.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtClave.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtClave.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
        Me.TxtClave.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.TxtClave.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtClave.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtClave.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtClave.Size = New System.Drawing.Size(43, 20)
        Me.TxtClave.TabIndex = 3
        Me.TxtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblNombre
        '
        Me.LblNombre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblNombre.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblNombre.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNombre.Appearance.Options.UseBackColor = True
        Me.LblNombre.Appearance.Options.UseFont = True
        Me.LblNombre.Appearance.Options.UseTextOptions = True
        Me.LblNombre.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblNombre.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
        Me.LblNombre.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblNombre.Location = New System.Drawing.Point(0, 0)
        Me.LblNombre.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblNombre.Name = "LblNombre"
        Me.LblNombre.P_Defecto = CType(0, Byte)
        Me.LblNombre.P_Edicion = 1
        Me.LblNombre.Size = New System.Drawing.Size(74, 20)
        Me.LblNombre.TabIndex = 2
        Me.LblNombre.Text = "Nombre"
        Me.LblNombre.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiComboTabla
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Transparent
        Me.Controls.Add(Me.CboDatos)
        Me.Controls.Add(Me.TxtClave)
        Me.Controls.Add(Me.LblNombre)
        Me.MaximumSize = New System.Drawing.Size(500, 20)
        Me.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Name = "HgiComboTabla"
        Me.Size = New System.Drawing.Size(217, 20)
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboDatos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblNombre As FworkHgi.HgiLabel
    Public WithEvents TxtClave As FworkHgi.HgiText
    Public WithEvents CboDatos As FworkHgi.HgiCombo
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider

#Region "Upgrade Support"
    <System.Runtime.InteropServices.ProgId("EnterEventArgs_NET.EnterEventArgs")> Public NotInheritable Class EnterEventArgs
        Inherits System.EventArgs
        Public hWndOfControl As Integer
        Public Sub New(ByRef hWndOfControl As Integer)
            MyBase.New()
            Me.hWndOfControl = hWndOfControl
        End Sub
    End Class
    <System.Runtime.InteropServices.ProgId("CambiaEventArgs_NET.CambiaEventArgs")> Public NotInheritable Class CambiaEventArgs
        Inherits System.EventArgs
        Public hWndOfControl As Integer
        Public Sub New(ByRef hWndOfControl As Integer)
            MyBase.New()
            Me.hWndOfControl = hWndOfControl
        End Sub
    End Class
#End Region

End Class