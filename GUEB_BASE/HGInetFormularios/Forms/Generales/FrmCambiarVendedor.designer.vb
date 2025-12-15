Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCambiarVendedor

    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambiarVendedor))
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.ChkSms = New FworkHgi.HgiCheck()
        Me.TblVendedorDestino = New FworkHgi.HgiComboTabla()
        Me.TblVendedor = New FworkHgi.HgiComboTabla()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.TblParametro1 = New FworkHgi.HgiComboTabla()
        Me.TblBarrio = New FworkHgi.HgiComboTabla()
        Me.TblSectores = New FworkHgi.HgiComboTabla()
        Me.TblCiudad = New FworkHgi.HgiComboTabla()
        Me.TblTipoTercero = New FworkHgi.HgiComboTabla()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkSms.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.ChkSms)
        Me.PanelPpal.Controls.Add(Me.TblVendedorDestino)
        Me.PanelPpal.Controls.Add(Me.TblVendedor)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.CmdGenerar)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = Dna2.Forms.Corner.None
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(581, 248)
        Me.PanelPpal.TabIndex = 1
        '
        'ChkSms
        '
        Me.ChkSms.DeshabilitaM = True
        Me.ChkSms.Location = New System.Drawing.Point(441, 169)
        Me.ChkSms.Name = "ChkSms"
        Me.ChkSms.P_Edicion = 1
        Me.ChkSms.Properties.AutoHeight = False
        Me.ChkSms.Properties.AutoWidth = True
        Me.ChkSms.Properties.Caption = "Actualiza Dependencia"
        Me.ChkSms.Size = New System.Drawing.Size(130, 19)
        Me.ChkSms.TabIndex = 3
        '
        'TblVendedorDestino
        '
        Me.TblVendedorDestino._EsConsulta = False
        Me.TblVendedorDestino._EsGrid = False
        Me.TblVendedorDestino._EsPersonaliza = False
        Me.TblVendedorDestino._EsTactil = False
        Me.TblVendedorDestino.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedorDestino.CampoClave1 = Nothing
        Me.TblVendedorDestino.CampoDes = Nothing
        Me.TblVendedorDestino.Location = New System.Drawing.Point(12, 27)
        Me.TblVendedorDestino.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblVendedorDestino.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblVendedorDestino.Name = "TblVendedorDestino"
        Me.TblVendedorDestino.P_Edicion = 1
        Me.TblVendedorDestino.P_STT = Nothing
        Me.TblVendedorDestino.P_Tooltip = Nothing
        Me.TblVendedorDestino.PReadOnly = False
        Me.TblVendedorDestino.Size = New System.Drawing.Size(362, 22)
        Me.TblVendedorDestino.TabIndex = 1
        Me.TblVendedorDestino.Tabla = "TblVendedores"
        Me.TblVendedorDestino.titulo = "&Cambiar Por"
        '
        'TblVendedor
        '
        Me.TblVendedor._EsConsulta = False
        Me.TblVendedor._EsGrid = False
        Me.TblVendedor._EsPersonaliza = False
        Me.TblVendedor._EsTactil = False
        Me.TblVendedor.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedor.CampoClave1 = Nothing
        Me.TblVendedor.CampoDes = Nothing
        Me.TblVendedor.Location = New System.Drawing.Point(12, 4)
        Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblVendedor.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblVendedor.Name = "TblVendedor"
        Me.TblVendedor.P_Edicion = 1
        Me.TblVendedor.P_STT = Nothing
        Me.TblVendedor.P_Tooltip = Nothing
        Me.TblVendedor.PReadOnly = False
        Me.TblVendedor.Size = New System.Drawing.Size(362, 22)
        Me.TblVendedor.TabIndex = 0
        Me.TblVendedor.Tabla = "TblVendedores"
        Me.TblVendedor.titulo = "&Actual"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.TblParametro1)
        Me.HgiGroup2.Controls.Add(Me.TblBarrio)
        Me.HgiGroup2.Controls.Add(Me.TblSectores)
        Me.HgiGroup2.Controls.Add(Me.TblCiudad)
        Me.HgiGroup2.Controls.Add(Me.TblTipoTercero)
        Me.HgiGroup2.Location = New System.Drawing.Point(12, 53)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = 1
        Me.HgiGroup2.Size = New System.Drawing.Size(423, 161)
        Me.HgiGroup2.TabIndex = 2
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Filtros"
        '
        'TblParametro1
        '
        Me.TblParametro1._EsConsulta = True
        Me.TblParametro1._EsGrid = False
        Me.TblParametro1._EsPersonaliza = False
        Me.TblParametro1._EsTactil = False
        Me.TblParametro1.BackColor = System.Drawing.Color.Transparent
        Me.TblParametro1.CampoClave1 = Nothing
        Me.TblParametro1.CampoDes = Nothing
        Me.TblParametro1.Location = New System.Drawing.Point(6, 102)
        Me.TblParametro1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblParametro1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblParametro1.Name = "TblParametro1"
        Me.TblParametro1.P_Edicion = 1
        Me.TblParametro1.P_STT = Nothing
        Me.TblParametro1.P_Tooltip = Nothing
        Me.TblParametro1.PReadOnly = False
        Me.TblParametro1.Size = New System.Drawing.Size(410, 20)
        Me.TblParametro1.TabIndex = 4
        Me.TblParametro1.Tabla = "TblTerparametro1"
        Me.TblParametro1.titulo = "Parametro1"
        '
        'TblBarrio
        '
        Me.TblBarrio._EsConsulta = True
        Me.TblBarrio._EsGrid = False
        Me.TblBarrio._EsPersonaliza = False
        Me.TblBarrio._EsTactil = False
        Me.TblBarrio.BackColor = System.Drawing.Color.Transparent
        Me.TblBarrio.CampoClave1 = Nothing
        Me.TblBarrio.CampoDes = Nothing
        Me.TblBarrio.Location = New System.Drawing.Point(6, 80)
        Me.TblBarrio.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBarrio.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBarrio.Name = "TblBarrio"
        Me.TblBarrio.P_Edicion = 1
        Me.TblBarrio.P_STT = Nothing
        Me.TblBarrio.P_Tooltip = Nothing
        Me.TblBarrio.PReadOnly = False
        Me.TblBarrio.Size = New System.Drawing.Size(410, 20)
        Me.TblBarrio.TabIndex = 3
        Me.TblBarrio.Tabla = "TblBarrios"
        Me.TblBarrio.titulo = "Barrio"
        '
        'TblSectores
        '
        Me.TblSectores._EsConsulta = True
        Me.TblSectores._EsGrid = False
        Me.TblSectores._EsPersonaliza = False
        Me.TblSectores._EsTactil = False
        Me.TblSectores.BackColor = System.Drawing.Color.Transparent
        Me.TblSectores.CampoClave1 = Nothing
        Me.TblSectores.CampoDes = Nothing
        Me.TblSectores.Location = New System.Drawing.Point(6, 58)
        Me.TblSectores.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSectores.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSectores.Name = "TblSectores"
        Me.TblSectores.P_Edicion = 1
        Me.TblSectores.P_STT = Nothing
        Me.TblSectores.P_Tooltip = Nothing
        Me.TblSectores.PReadOnly = False
        Me.TblSectores.Size = New System.Drawing.Size(410, 20)
        Me.TblSectores.TabIndex = 2
        Me.TblSectores.Tabla = "TblSectores"
        Me.TblSectores.titulo = "Sectores"
        '
        'TblCiudad
        '
        Me.TblCiudad._EsConsulta = True
        Me.TblCiudad._EsGrid = False
        Me.TblCiudad._EsPersonaliza = False
        Me.TblCiudad._EsTactil = False
        Me.TblCiudad.BackColor = System.Drawing.Color.Transparent
        Me.TblCiudad.CampoClave1 = Nothing
        Me.TblCiudad.CampoDes = Nothing
        Me.TblCiudad.Location = New System.Drawing.Point(6, 37)
        Me.TblCiudad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCiudad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCiudad.Name = "TblCiudad"
        Me.TblCiudad.P_Edicion = 1
        Me.TblCiudad.P_STT = Nothing
        Me.TblCiudad.P_Tooltip = Nothing
        Me.TblCiudad.PReadOnly = False
        Me.TblCiudad.Size = New System.Drawing.Size(410, 20)
        Me.TblCiudad.TabIndex = 1
        Me.TblCiudad.Tabla = "TblCiudades"
        Me.TblCiudad.titulo = "Ciudad"
        '
        'TblTipoTercero
        '
        Me.TblTipoTercero._EsConsulta = True
        Me.TblTipoTercero._EsGrid = False
        Me.TblTipoTercero._EsPersonaliza = False
        Me.TblTipoTercero._EsTactil = False
        Me.TblTipoTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTipoTercero.CampoClave1 = Nothing
        Me.TblTipoTercero.CampoDes = Nothing
        Me.TblTipoTercero.Location = New System.Drawing.Point(6, 15)
        Me.TblTipoTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipoTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipoTercero.Name = "TblTipoTercero"
        Me.TblTipoTercero.P_Edicion = 1
        Me.TblTipoTercero.P_STT = Nothing
        Me.TblTipoTercero.P_Tooltip = Nothing
        Me.TblTipoTercero.PReadOnly = False
        Me.TblTipoTercero.Size = New System.Drawing.Size(410, 20)
        Me.TblTipoTercero.TabIndex = 0
        Me.TblTipoTercero.Tabla = "TblTiposTercero"
        Me.TblTipoTercero.titulo = "Tipo Tercero"
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(441, 194)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = 1
        Me.CmdGenerar.Size = New System.Drawing.Size(77, 25)
        Me.CmdGenerar.TabIndex = 4
        Me.CmdGenerar.Text = "Actualizar"
        '
        'ColorWithAlpha1
        '
        Me.ColorWithAlpha1.Alpha = 255
        Me.ColorWithAlpha1.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha1.Parent = Nothing
        '
        'ColorWithAlpha2
        '
        Me.ColorWithAlpha2.Alpha = 255
        Me.ColorWithAlpha2.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha2.Parent = Nothing
        '
        'ColorWithAlpha3
        '
        Me.ColorWithAlpha3.Alpha = 255
        Me.ColorWithAlpha3.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha3.Parent = Nothing
        '
        'ColorWithAlpha4
        '
        Me.ColorWithAlpha4.Alpha = 255
        Me.ColorWithAlpha4.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha4.Parent = Nothing
        '
        'ColorWithAlpha5
        '
        Me.ColorWithAlpha5.Alpha = 255
        Me.ColorWithAlpha5.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha5.Parent = Nothing
        '
        'PanelTitulo
        '
        Me.PanelTitulo.BackColor = System.Drawing.Color.Transparent
        Me.PanelTitulo.Border = True
        Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelTitulo.Controls.Add(Me.LblTitulo)
        Me.PanelTitulo.CornerRadius = 20
        Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelTitulo.Gradient = True
        Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelTitulo.GradientOffset = 1.0!
        Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelTitulo.Grayscale = False
        Me.PanelTitulo.Image = Nothing
        Me.PanelTitulo.ImageAlpha = 75
        Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(581, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmCambiarVendedor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(593, 316)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCambiarVendedor"
        Me.Opacity = 0R
        Me.Text = "Cambiar Vendedor"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.ChkSms.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents TblTipoTercero As FworkHgi.HgiComboTabla
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents TblCiudad As FworkHgi.HgiComboTabla
    Friend WithEvents TblParametro1 As FworkHgi.HgiComboTabla
    Friend WithEvents TblBarrio As FworkHgi.HgiComboTabla
    Friend WithEvents TblSectores As FworkHgi.HgiComboTabla
    Friend WithEvents TblVendedorDestino As HgiComboTabla
    Friend WithEvents TblVendedor As HgiComboTabla
    Friend WithEvents ChkSms As HgiCheck
End Class
