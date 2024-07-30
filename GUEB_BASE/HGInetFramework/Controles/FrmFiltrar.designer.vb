<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFiltrar
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFiltrar))
        Me.FilterControl1 = New DevExpress.XtraEditors.FilterControl
        Me.BtnBuscar = New DevExpress.XtraEditors.SimpleButton
        Me.ImageCollection1 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.BtnLimpiarBusqueda = New DevExpress.XtraEditors.SimpleButton
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FilterControl1
        '
        Me.FilterControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.FilterControl1.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.FilterControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.FilterControl1.Location = New System.Drawing.Point(0, 0)
        Me.FilterControl1.Name = "FilterControl1"
        Me.FilterControl1.NodeSeparatorHeight = 1
        Me.FilterControl1.ShowGroupCommandsIcon = True
        Me.FilterControl1.ShowOperandTypeIcon = True
        Me.FilterControl1.Size = New System.Drawing.Size(386, 239)
        Me.FilterControl1.TabIndex = 0
        Me.FilterControl1.Text = "FilterControl1"
        '
        'BtnBuscar
        '
        Me.BtnBuscar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnBuscar.ImageIndex = 0
        Me.BtnBuscar.ImageList = Me.ImageCollection1
        Me.BtnBuscar.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.BtnBuscar.Location = New System.Drawing.Point(12, 255)
        Me.BtnBuscar.Name = "BtnBuscar"
        Me.BtnBuscar.Size = New System.Drawing.Size(150, 35)
        Me.BtnBuscar.TabIndex = 1
        Me.BtnBuscar.Text = "Buscar"
        '
        'ImageCollection1
        '
        Me.ImageCollection1.ImageStream = CType(resources.GetObject("ImageCollection1.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection1.Images.SetKeyName(0, "HgiBuscar.ico")
        Me.ImageCollection1.Images.SetKeyName(1, "HgiDesFiltrar.ico")
        '
        'BtnLimpiarBusqueda
        '
        Me.BtnLimpiarBusqueda.ImageIndex = 1
        Me.BtnLimpiarBusqueda.ImageList = Me.ImageCollection1
        Me.BtnLimpiarBusqueda.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.BtnLimpiarBusqueda.Location = New System.Drawing.Point(224, 255)
        Me.BtnLimpiarBusqueda.Name = "BtnLimpiarBusqueda"
        Me.BtnLimpiarBusqueda.Size = New System.Drawing.Size(150, 35)
        Me.BtnLimpiarBusqueda.TabIndex = 2
        Me.BtnLimpiarBusqueda.Text = "Limpiar Busqueda"
        '
        'FrmFiltrar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 312)
        Me.Controls.Add(Me.BtnLimpiarBusqueda)
        Me.Controls.Add(Me.BtnBuscar)
        Me.Controls.Add(Me.FilterControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFiltrar"
        Me.Text = "Buscar Registros"
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents FilterControl1 As DevExpress.XtraEditors.FilterControl
    Friend WithEvents BtnBuscar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ImageCollection1 As DevExpress.Utils.ImageCollection
    Friend WithEvents BtnLimpiarBusqueda As DevExpress.XtraEditors.SimpleButton
End Class
