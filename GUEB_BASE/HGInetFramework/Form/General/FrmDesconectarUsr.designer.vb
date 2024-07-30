<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDesconectarUsr
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDesconectarUsr))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.DgrUsuariosConectados = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemCheckEdit3 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BtnDesconectar = New DevExpress.XtraEditors.SimpleButton()
        Me.ChkSeleccionar = New FworkHgi.HgiCheck()
        Me.LblTituloMsj = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.BtnResetearAccesos = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrUsuariosConectados, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCancelar.Location = New System.Drawing.Point(228, 302)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(112, 35)
        Me.BtnCancelar.TabIndex = 1
        Me.BtnCancelar.Text = "Salir"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.DgrUsuariosConectados)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Gradient = True
        Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPpal.GradientOffset = 1.0!
        Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPpal.Grayscale = False
        Me.PanelPpal.Image = Nothing
        Me.PanelPpal.ImageAlpha = 75
        Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPpal.Location = New System.Drawing.Point(3, 103)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(448, 193)
        Me.PanelPpal.TabIndex = 1
        '
        'DgrUsuariosConectados
        '
        Me.DgrUsuariosConectados.Adicionar = True
        Me.DgrUsuariosConectados.AutoGuardar = False
        Me.DgrUsuariosConectados.CamposAnt = True
        Me.DgrUsuariosConectados.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrUsuariosConectados.Defecto = True
        Me.DgrUsuariosConectados.DesactivarEvento = False
        Me.DgrUsuariosConectados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrUsuariosConectados.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrUsuariosConectados.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DgrUsuariosConectados.Location = New System.Drawing.Point(0, 0)
        Me.DgrUsuariosConectados.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrUsuariosConectados.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrUsuariosConectados.MuestraGrupo = False
        Me.DgrUsuariosConectados.MuestraTitulo = False
        Me.DgrUsuariosConectados.Name = "DgrUsuariosConectados"
        Me.DgrUsuariosConectados.P_Edicion = -1
        Me.DgrUsuariosConectados.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemCheckEdit2, Me.RepositoryItemCheckEdit3})
        Me.DgrUsuariosConectados.Size = New System.Drawing.Size(448, 193)
        Me.DgrUsuariosConectados.SoloLectura = False
        Me.DgrUsuariosConectados.SoloLecturaW = False
        Me.DgrUsuariosConectados.TabIndex = 6
        Me.DgrUsuariosConectados.TeclaMaestro = False
        Me.DgrUsuariosConectados.Titulo = Nothing
        Me.DgrUsuariosConectados.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemCheckEdit2
        '
        Me.RepositoryItemCheckEdit2.AutoHeight = False
        Me.RepositoryItemCheckEdit2.Name = "RepositoryItemCheckEdit2"
        '
        'RepositoryItemCheckEdit3
        '
        Me.RepositoryItemCheckEdit3.AutoHeight = False
        Me.RepositoryItemCheckEdit3.Name = "RepositoryItemCheckEdit3"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Image = Global.FworkHgi.My.Resources.Resources.information_32
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label3.Location = New System.Drawing.Point(10, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(41, 36)
        Me.Label3.TabIndex = 128
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(433, 22)
        Me.Label2.TabIndex = 126
        Me.Label2.Text = "Seleccione los usuarios que desea desconectar para liberar los accesos."
        '
        'BtnDesconectar
        '
        Me.BtnDesconectar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnDesconectar.Location = New System.Drawing.Point(107, 302)
        Me.BtnDesconectar.Name = "BtnDesconectar"
        Me.BtnDesconectar.Size = New System.Drawing.Size(103, 35)
        Me.BtnDesconectar.TabIndex = 5
        Me.BtnDesconectar.Text = "Desconectar"
        '
        'ChkSeleccionar
        '
        Me.ChkSeleccionar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ChkSeleccionar.DeshabilitaM = True
        Me.ChkSeleccionar.Location = New System.Drawing.Point(15, 82)
        Me.ChkSeleccionar.Name = "ChkSeleccionar"
        Me.ChkSeleccionar.P_Edicion = -1
        Me.ChkSeleccionar.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.ChkSeleccionar.Properties.Appearance.Options.UseBackColor = True
        Me.ChkSeleccionar.Properties.AutoHeight = False
        Me.ChkSeleccionar.Properties.AutoWidth = True
        Me.ChkSeleccionar.Properties.Caption = "Marcar todos"
        Me.ChkSeleccionar.Size = New System.Drawing.Size(85, 15)
        Me.ChkSeleccionar.TabIndex = 129
        '
        'LblTituloMsj
        '
        Me.LblTituloMsj.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.LblTituloMsj.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloMsj.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloMsj.Location = New System.Drawing.Point(51, 14)
        Me.LblTituloMsj.Name = "LblTituloMsj"
        Me.LblTituloMsj.Size = New System.Drawing.Size(394, 36)
        Me.LblTituloMsj.TabIndex = 127
        Me.LblTituloMsj.Text = "Ha sobrepasado el número de accesos licenciados para esta estación."
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label4.Location = New System.Drawing.Point(3, 8)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(451, 68)
        Me.Label4.TabIndex = 128
        '
        'BtnResetearAccesos
        '
        Me.BtnResetearAccesos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnResetearAccesos.ImageOptions.Image = CType(resources.GetObject("BtnResetearAccesos.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnResetearAccesos.Location = New System.Drawing.Point(406, 302)
        Me.BtnResetearAccesos.Name = "BtnResetearAccesos"
        Me.BtnResetearAccesos.Size = New System.Drawing.Size(39, 35)
        ToolTipTitleItem1.Text = "Resetea todos los accesos para esta estación"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        Me.BtnResetearAccesos.SuperTip = SuperToolTip1
        Me.BtnResetearAccesos.TabIndex = 130
        '
        'FrmDesconectarUsr
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(457, 349)
        Me.Controls.Add(Me.BtnResetearAccesos)
        Me.Controls.Add(Me.ChkSeleccionar)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.LblTituloMsj)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.BtnDesconectar)
        Me.Controls.Add(Me.Label4)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDesconectarUsr"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.Text = "Desconectar Usuario"
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.DgrUsuariosConectados, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSeleccionar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents BtnDesconectar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DgrUsuariosConectados As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemCheckEdit3 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents ChkSeleccionar As HgiCheck
    Friend WithEvents LblTituloMsj As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtnResetearAccesos As DevExpress.XtraEditors.SimpleButton
End Class
