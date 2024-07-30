Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPLiquidacion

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPLiquidacion))
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblEmpleados = New FworkHgi.HgiComboTabla()
        Me.CmdGeneraNetos = New FworkHgi.HgiBoton()
        Me.CmdLiquidar = New FworkHgi.HgiBoton()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.ChkTodos = New DevExpress.XtraEditors.CheckEdit()
        Me.TxtConsecutivo = New FworkHgi.HgiText()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.XmCCosto = New FworkHgi.HgiComboTabla()
        Me.XmSucursal = New FworkHgi.HgiComboTabla()
        Me.TblFormaPago = New FworkHgi.HgiComboTabla()
        Me.TblBanco = New FworkHgi.HgiComboTabla()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.ChkLiquidaPrestamos = New DevExpress.XtraEditors.CheckEdit()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkTodos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtConsecutivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.ChkLiquidaPrestamos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.ChkLiquidaPrestamos)
        Me.PanelPpal.Controls.Add(Me.TblEmpleados)
        Me.PanelPpal.Controls.Add(Me.CmdGeneraNetos)
        Me.PanelPpal.Controls.Add(Me.CmdLiquidar)
        Me.PanelPpal.Controls.Add(Me.CmdEliminar)
        Me.PanelPpal.Controls.Add(Me.ChkTodos)
        Me.PanelPpal.Controls.Add(Me.TxtConsecutivo)
        Me.PanelPpal.Controls.Add(Me.TblSubCCosto)
        Me.PanelPpal.Controls.Add(Me.XmCCosto)
        Me.PanelPpal.Controls.Add(Me.XmSucursal)
        Me.PanelPpal.Controls.Add(Me.TblFormaPago)
        Me.PanelPpal.Controls.Add(Me.TblBanco)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 37)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(523, 252)
        Me.PanelPpal.TabIndex = 17
        '
        'TblEmpleados
        '
        Me.TblEmpleados._EsConsulta = True
        Me.TblEmpleados._EsGrid = False
        Me.TblEmpleados._EsPersonaliza = False
        Me.TblEmpleados._EsTactil = False
        Me.TblEmpleados.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleados.CampoClave1 = Nothing
        Me.TblEmpleados.CampoDes = Nothing
        Me.TblEmpleados.Location = New System.Drawing.Point(3, 109)
        Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados.Name = "TblEmpleados"
        Me.TblEmpleados.P_Edicion = CType(1, Byte)
        Me.TblEmpleados.P_STT = Nothing
        Me.TblEmpleados.P_Tooltip = Nothing
        Me.TblEmpleados.PReadOnly = False
        Me.TblEmpleados.Size = New System.Drawing.Size(328, 20)
        Me.TblEmpleados.TabIndex = 5
        Me.TblEmpleados.Tabla = "TblEmpleados"
        Me.TblEmpleados.titulo = "Empleado"
        '
        'CmdGeneraNetos
        '
        Me.CmdGeneraNetos.DeshabilitaM = True
        Me.CmdGeneraNetos.Location = New System.Drawing.Point(393, 73)
        Me.CmdGeneraNetos.Name = "CmdGeneraNetos"
        Me.CmdGeneraNetos.Oculta = False
        Me.CmdGeneraNetos.P_Edicion = CType(1, Byte)
        Me.CmdGeneraNetos.Size = New System.Drawing.Size(108, 25)
        Me.CmdGeneraNetos.TabIndex = 9
        Me.CmdGeneraNetos.TabStop = False
        Me.CmdGeneraNetos.Text = "Genera Netos"
        Me.CmdGeneraNetos.Visible = False
        '
        'CmdLiquidar
        '
        Me.CmdLiquidar.DeshabilitaM = True
        Me.CmdLiquidar.Location = New System.Drawing.Point(223, 135)
        Me.CmdLiquidar.Name = "CmdLiquidar"
        Me.CmdLiquidar.Oculta = False
        Me.CmdLiquidar.P_Edicion = CType(1, Byte)
        Me.CmdLiquidar.Size = New System.Drawing.Size(108, 25)
        Me.CmdLiquidar.TabIndex = 6
        Me.CmdLiquidar.Text = "Liquidar"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.DeshabilitaM = True
        Me.CmdEliminar.Location = New System.Drawing.Point(393, 104)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = CType(1, Byte)
        Me.CmdEliminar.Size = New System.Drawing.Size(108, 25)
        Me.CmdEliminar.TabIndex = 10
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.Text = "Elimina Liquidacion"
        '
        'ChkTodos
        '
        Me.ChkTodos.Location = New System.Drawing.Point(377, 33)
        Me.ChkTodos.Name = "ChkTodos"
        Me.ChkTodos.Properties.Caption = "Todos"
        Me.ChkTodos.Size = New System.Drawing.Size(46, 19)
        Me.ChkTodos.TabIndex = 8
        Me.ChkTodos.Visible = False
        '
        'TxtConsecutivo
        '
        Me.TxtConsecutivo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtConsecutivo.EnterMoveNextControl = True
        Me.TxtConsecutivo.Location = New System.Drawing.Point(372, 7)
        Me.TxtConsecutivo.Name = "TxtConsecutivo"
        Me.TxtConsecutivo.P_Defecto = CType(0, Byte)
        Me.TxtConsecutivo.P_Edicion = CType(1, Byte)
        Me.TxtConsecutivo.P_HgiNavegar = Nothing
        Me.TxtConsecutivo.P_Muestra = True
        Me.TxtConsecutivo.P_Tabla = ""
        Me.TxtConsecutivo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtConsecutivo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtConsecutivo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtConsecutivo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtConsecutivo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtConsecutivo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtConsecutivo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtConsecutivo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtConsecutivo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtConsecutivo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtConsecutivo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtConsecutivo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtConsecutivo.Size = New System.Drawing.Size(51, 20)
        Me.TxtConsecutivo.TabIndex = 7
        Me.TxtConsecutivo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtConsecutivo.Visible = False
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = False
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto._EsTactil = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(3, 87)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = CType(1, Byte)
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(328, 20)
        Me.TblSubCCosto.TabIndex = 4
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub CCosto"
        '
        'XmCCosto
        '
        Me.XmCCosto._EsConsulta = True
        Me.XmCCosto._EsGrid = False
        Me.XmCCosto._EsPersonaliza = False
        Me.XmCCosto._EsTactil = False
        Me.XmCCosto.BackColor = System.Drawing.Color.Transparent
        Me.XmCCosto.CampoClave1 = Nothing
        Me.XmCCosto.CampoDes = Nothing
        Me.XmCCosto.Location = New System.Drawing.Point(3, 66)
        Me.XmCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.XmCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.XmCCosto.Name = "XmCCosto"
        Me.XmCCosto.P_Edicion = CType(1, Byte)
        Me.XmCCosto.P_STT = Nothing
        Me.XmCCosto.P_Tooltip = Nothing
        Me.XmCCosto.PReadOnly = False
        Me.XmCCosto.Size = New System.Drawing.Size(328, 20)
        Me.XmCCosto.TabIndex = 3
        Me.XmCCosto.Tabla = "TblCCosto"
        Me.XmCCosto.titulo = "CCosto"
        '
        'XmSucursal
        '
        Me.XmSucursal._EsConsulta = True
        Me.XmSucursal._EsGrid = False
        Me.XmSucursal._EsPersonaliza = False
        Me.XmSucursal._EsTactil = False
        Me.XmSucursal.BackColor = System.Drawing.Color.Transparent
        Me.XmSucursal.CampoClave1 = Nothing
        Me.XmSucursal.CampoDes = Nothing
        Me.XmSucursal.Location = New System.Drawing.Point(3, 45)
        Me.XmSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.XmSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.XmSucursal.Name = "XmSucursal"
        Me.XmSucursal.P_Edicion = CType(1, Byte)
        Me.XmSucursal.P_STT = Nothing
        Me.XmSucursal.P_Tooltip = Nothing
        Me.XmSucursal.PReadOnly = False
        Me.XmSucursal.Size = New System.Drawing.Size(328, 20)
        Me.XmSucursal.TabIndex = 2
        Me.XmSucursal.Tabla = "TblSucursales"
        Me.XmSucursal.titulo = "Sucursal"
        '
        'TblFormaPago
        '
        Me.TblFormaPago._EsConsulta = False
        Me.TblFormaPago._EsGrid = False
        Me.TblFormaPago._EsPersonaliza = False
        Me.TblFormaPago._EsTactil = False
        Me.TblFormaPago.BackColor = System.Drawing.Color.Transparent
        Me.TblFormaPago.CampoClave1 = Nothing
        Me.TblFormaPago.CampoDes = Nothing
        Me.TblFormaPago.Location = New System.Drawing.Point(3, 24)
        Me.TblFormaPago.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblFormaPago.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblFormaPago.Name = "TblFormaPago"
        Me.TblFormaPago.P_Edicion = CType(1, Byte)
        Me.TblFormaPago.P_STT = Nothing
        Me.TblFormaPago.P_Tooltip = Nothing
        Me.TblFormaPago.PReadOnly = False
        Me.TblFormaPago.Size = New System.Drawing.Size(328, 20)
        Me.TblFormaPago.TabIndex = 1
        Me.TblFormaPago.Tabla = "TblFormasDePago"
        Me.TblFormaPago.titulo = "Forma de Pago"
        '
        'TblBanco
        '
        Me.TblBanco._EsConsulta = False
        Me.TblBanco._EsGrid = False
        Me.TblBanco._EsPersonaliza = False
        Me.TblBanco._EsTactil = False
        Me.TblBanco.BackColor = System.Drawing.Color.Transparent
        Me.TblBanco.CampoClave1 = Nothing
        Me.TblBanco.CampoDes = Nothing
        Me.TblBanco.Location = New System.Drawing.Point(3, 3)
        Me.TblBanco.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBanco.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBanco.Name = "TblBanco"
        Me.TblBanco.P_Edicion = CType(1, Byte)
        Me.TblBanco.P_STT = Nothing
        Me.TblBanco.P_Tooltip = Nothing
        Me.TblBanco.PReadOnly = False
        Me.TblBanco.Size = New System.Drawing.Size(328, 20)
        Me.TblBanco.TabIndex = 0
        Me.TblBanco.Tabla = "TblBancos"
        Me.TblBanco.titulo = "Banco"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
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
        'ChkLiquidaPrestamos
        '
        Me.ChkLiquidaPrestamos.Location = New System.Drawing.Point(3, 141)
        Me.ChkLiquidaPrestamos.Name = "ChkLiquidaPrestamos"
        Me.ChkLiquidaPrestamos.Properties.Caption = "Liquida prestamos en Vacaciones"
        Me.ChkLiquidaPrestamos.Size = New System.Drawing.Size(195, 19)
        Me.ChkLiquidaPrestamos.TabIndex = 11
        '
        'FrmPLiquidacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(527, 300)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPLiquidacion"
        Me.Opacity = 0R
        Me.Text = "Proceso de Liquidación de Nómina"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.ChkTodos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtConsecutivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.ChkLiquidaPrestamos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents XmSucursal As FworkHgi.HgiComboTabla
    Friend WithEvents TblFormaPago As FworkHgi.HgiComboTabla
    Friend WithEvents TblBanco As FworkHgi.HgiComboTabla
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents XmCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TxtConsecutivo As FworkHgi.HgiText
    Friend WithEvents ChkTodos As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
    Friend WithEvents CmdLiquidar As FworkHgi.HgiBoton
    Friend WithEvents TblEmpleados As FworkHgi.HgiComboTabla
    Friend WithEvents CmdGeneraNetos As FworkHgi.HgiBoton
    Friend WithEvents ChkLiquidaPrestamos As DevExpress.XtraEditors.CheckEdit

End Class
