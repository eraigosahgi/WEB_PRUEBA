<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMensajeErrorGrid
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
        Me.BtnCopiarPortapapeles = New System.Windows.Forms.Button()
        Me.Aceptar = New System.Windows.Forms.Button()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.LblMensaje = New FworkHgi.HgiLabel()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnCopiarPortapapeles
        '
        Me.BtnCopiarPortapapeles.Location = New System.Drawing.Point(595, 12)
        Me.BtnCopiarPortapapeles.Name = "BtnCopiarPortapapeles"
        Me.BtnCopiarPortapapeles.Size = New System.Drawing.Size(77, 34)
        Me.BtnCopiarPortapapeles.TabIndex = 3
        Me.BtnCopiarPortapapeles.Text = "Exportar a Excel"
        Me.BtnCopiarPortapapeles.UseVisualStyleBackColor = True
        '
        'Aceptar
        '
        Me.Aceptar.Location = New System.Drawing.Point(595, 61)
        Me.Aceptar.Name = "Aceptar"
        Me.Aceptar.Size = New System.Drawing.Size(77, 34)
        Me.Aceptar.TabIndex = 0
        Me.Aceptar.Text = "Aceptar"
        Me.Aceptar.UseVisualStyleBackColor = True
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 110)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.Size = New System.Drawing.Size(684, 315)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 5
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'LblMensaje
        '
        Me.LblMensaje.Appearance.Font = New System.Drawing.Font("Microsoft New Tai Lue", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMensaje.Appearance.ForeColor = System.Drawing.Color.Red
        Me.LblMensaje.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.LblMensaje.Appearance.TextOptions.HotkeyPrefix = DevExpress.Utils.HKeyPrefix.None
        Me.LblMensaje.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.Word
        Me.LblMensaje.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LblMensaje.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.LblMensaje.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblMensaje.Location = New System.Drawing.Point(12, 12)
        Me.LblMensaje.Name = "LblMensaje"
        Me.LblMensaje.P_Defecto = CType(0, Byte)
        Me.LblMensaje.P_Edicion = CType(1, Byte)
        Me.LblMensaje.Size = New System.Drawing.Size(568, 83)
        Me.LblMensaje.TabIndex = 6
        Me.LblMensaje.Text = "Mensaje"
        Me.LblMensaje.TextAlign = System.Drawing.ContentAlignment.TopLeft
        '
        'FrmMensajeErrorGrid
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(684, 425)
        Me.Controls.Add(Me.LblMensaje)
        Me.Controls.Add(Me.HgiGrid1)
        Me.Controls.Add(Me.Aceptar)
        Me.Controls.Add(Me.BtnCopiarPortapapeles)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMensajeErrorGrid"
        Me.Text = "Hgi Inconsistencia de Datos"
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnCopiarPortapapeles As System.Windows.Forms.Button
    Friend WithEvents Aceptar As System.Windows.Forms.Button
    Public WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents LblMensaje As FworkHgi.HgiLabel
End Class
