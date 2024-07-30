<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CtrHgiImagen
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.PicFoto = New DevExpress.XtraEditors.PictureEdit()
        Me.CmdVisualizarImagen = New FworkHgi.HgiBoton()
        Me.CmdEliminarImagen = New FworkHgi.HgiBoton()
        Me.CmdCargarImagen = New FworkHgi.HgiBoton()
        CType(Me.PicFoto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PicFoto
        '
        Me.PicFoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicFoto.Location = New System.Drawing.Point(1, 0)
        Me.PicFoto.Name = "PicFoto"
        Me.PicFoto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.PicFoto.Properties.ShowMenu = False
        Me.PicFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        Me.PicFoto.Size = New System.Drawing.Size(200, 102)
        ToolTipTitleItem1.Text = "Imagen"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Ingrese la imagen deseada en formatos .bmp,.jpg,.gif."
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.PicFoto.SuperTip = SuperToolTip1
        Me.PicFoto.TabIndex = 108
        Me.PicFoto.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        Me.PicFoto.ToolTipTitle = "Foto Empleado"
        '
        'CmdVisualizarImagen
        '
        Me.CmdVisualizarImagen.DeshabilitaM = True
        Me.CmdVisualizarImagen.Image = Global.FworkHgi.My.Resources.Resources.hgiAuditoriaON
        Me.CmdVisualizarImagen.ImageIndex = 3
        Me.CmdVisualizarImagen.Location = New System.Drawing.Point(35, 107)
        Me.CmdVisualizarImagen.Name = "CmdVisualizarImagen"
        Me.CmdVisualizarImagen.Oculta = False
        Me.CmdVisualizarImagen.P_Edicion = CType(2, Byte)
        Me.CmdVisualizarImagen.Size = New System.Drawing.Size(28, 22)
        Me.CmdVisualizarImagen.TabIndex = 111
        Me.CmdVisualizarImagen.Text = "HgiBoton1"
        '
        'CmdEliminarImagen
        '
        Me.CmdEliminarImagen.DeshabilitaM = True
        Me.CmdEliminarImagen.Image = Global.FworkHgi.My.Resources.Resources.delete
        Me.CmdEliminarImagen.ImageIndex = 1
        Me.CmdEliminarImagen.Location = New System.Drawing.Point(68, 107)
        Me.CmdEliminarImagen.Name = "CmdEliminarImagen"
        Me.CmdEliminarImagen.Oculta = False
        Me.CmdEliminarImagen.P_Edicion = CType(1, Byte)
        Me.CmdEliminarImagen.Size = New System.Drawing.Size(28, 22)
        Me.CmdEliminarImagen.TabIndex = 110
        Me.CmdEliminarImagen.Text = "HgiBoton1"
        '
        'CmdCargarImagen
        '
        Me.CmdCargarImagen.DeshabilitaM = True
        Me.CmdCargarImagen.Image = Global.FworkHgi.My.Resources.Resources.accept
        Me.CmdCargarImagen.ImageIndex = 0
        Me.CmdCargarImagen.Location = New System.Drawing.Point(3, 107)
        Me.CmdCargarImagen.Name = "CmdCargarImagen"
        Me.CmdCargarImagen.Oculta = False
        Me.CmdCargarImagen.P_Edicion = CType(1, Byte)
        Me.CmdCargarImagen.Size = New System.Drawing.Size(28, 22)
        Me.CmdCargarImagen.TabIndex = 109
        Me.CmdCargarImagen.Text = "HgiBoton1"
        '
        'CtrHgiImagen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.CmdVisualizarImagen)
        Me.Controls.Add(Me.CmdEliminarImagen)
        Me.Controls.Add(Me.CmdCargarImagen)
        Me.Controls.Add(Me.PicFoto)
        Me.Name = "CtrHgiImagen"
        Me.Size = New System.Drawing.Size(203, 134)
        CType(Me.PicFoto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PicFoto As DevExpress.XtraEditors.PictureEdit
    Public WithEvents CmdEliminarImagen As FworkHgi.HgiBoton
    Public WithEvents CmdCargarImagen As FworkHgi.HgiBoton
    Public WithEvents CmdVisualizarImagen As FworkHgi.HgiBoton

End Class
