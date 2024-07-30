<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HgiArchivosInterfaz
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
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.HgiBtnBuscarRuta = New FworkHgi.HgiBoton()
        Me.HgiRGFormato = New FworkHgi.HgiRadioGrupo()
        Me.HgiRGOperacion = New FworkHgi.HgiRadioGrupo()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiBtnAceptar = New FworkHgi.HgiBoton()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.ChkActualizar = New FworkHgi.HgiCheck()
        Me.TxtRuta = New FworkHgi.HgiText()
        CType(Me.HgiRGFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiRGOperacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkActualizar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtRuta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HgiBtnBuscarRuta
        '
        Me.HgiBtnBuscarRuta.DeshabilitaM = True
        Me.HgiBtnBuscarRuta.Location = New System.Drawing.Point(322, 54)
        Me.HgiBtnBuscarRuta.Name = "HgiBtnBuscarRuta"
        Me.HgiBtnBuscarRuta.Oculta = False
        Me.HgiBtnBuscarRuta.P_Edicion = -1
        Me.HgiBtnBuscarRuta.Size = New System.Drawing.Size(36, 23)
        ToolTipTitleItem1.Appearance.Image = Global.FworkHgi.My.Resources.Resources.Ayuda
        ToolTipTitleItem1.Appearance.Options.UseImage = True
        ToolTipTitleItem1.ImageOptions.Image = Global.FworkHgi.My.Resources.Resources.Ayuda
        ToolTipTitleItem1.Text = "Seleccionar Origen o Destino"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Seleccionar la ruta de origen o destino para importar o exportar los datos de la " &
    "tabla seleccionada en el formato elegido."
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.HgiBtnBuscarRuta.SuperTip = SuperToolTip1
        Me.HgiBtnBuscarRuta.TabIndex = 8
        Me.HgiBtnBuscarRuta.Text = "..."
        '
        'HgiRGFormato
        '
        Me.HgiRGFormato.DeshabilitaM = True
        Me.HgiRGFormato.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.HgiRGFormato.Location = New System.Drawing.Point(113, 12)
        Me.HgiRGFormato.Name = "HgiRGFormato"
        Me.HgiRGFormato.P_Edicion = -1
        Me.HgiRGFormato.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiRGFormato.Properties.Appearance.Options.UseBackColor = True
        Me.HgiRGFormato.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(New Decimal(New Integer() {0, 0, 0, 0}), "Excel(.xls)"), New DevExpress.XtraEditors.Controls.RadioGroupItem(New Decimal(New Integer() {1, 0, 0, 0}), "Xml(.xml)")})
        Me.HgiRGFormato.Size = New System.Drawing.Size(124, 40)
        Me.HgiRGFormato.TabIndex = 3
        '
        'HgiRGOperacion
        '
        Me.HgiRGOperacion.DeshabilitaM = True
        Me.HgiRGOperacion.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.HgiRGOperacion.Location = New System.Drawing.Point(2, 12)
        Me.HgiRGOperacion.Name = "HgiRGOperacion"
        Me.HgiRGOperacion.P_Edicion = -1
        Me.HgiRGOperacion.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiRGOperacion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiRGOperacion.Properties.Columns = 1
        Me.HgiRGOperacion.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(New Decimal(New Integer() {0, 0, 0, 0}), "Exportar"), New DevExpress.XtraEditors.Controls.RadioGroupItem(New Decimal(New Integer() {1, 0, 0, 0}), "Importar")})
        Me.HgiRGOperacion.Size = New System.Drawing.Size(105, 40)
        Me.HgiRGOperacion.TabIndex = 1
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(2, 0)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = -1
        Me.HgiLabel1.Size = New System.Drawing.Size(49, 13)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Operación"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(3, 64)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = -1
        Me.HgiLabel2.Size = New System.Drawing.Size(23, 13)
        Me.HgiLabel2.TabIndex = 6
        Me.HgiLabel2.Text = "Ruta"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(113, 0)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = -1
        Me.HgiLabel3.Size = New System.Drawing.Size(115, 13)
        Me.HgiLabel3.TabIndex = 2
        Me.HgiLabel3.Text = "Formato Destino/Origen"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiBtnAceptar
        '
        Me.HgiBtnAceptar.DeshabilitaM = True
        Me.HgiBtnAceptar.Location = New System.Drawing.Point(266, 80)
        Me.HgiBtnAceptar.Name = "HgiBtnAceptar"
        Me.HgiBtnAceptar.Oculta = False
        Me.HgiBtnAceptar.P_Edicion = -1
        Me.HgiBtnAceptar.Size = New System.Drawing.Size(92, 27)
        ToolTipTitleItem2.Appearance.Image = Global.FworkHgi.My.Resources.Resources.Ayuda
        ToolTipTitleItem2.Appearance.Options.UseImage = True
        ToolTipTitleItem2.ImageOptions.Image = Global.FworkHgi.My.Resources.Resources.Ayuda
        ToolTipTitleItem2.Text = "Comenzar Operación"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Confirma la operación a realizar."
        SuperToolTip2.Items.Add(ToolTipTitleItem2)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.HgiBtnAceptar.SuperTip = SuperToolTip2
        Me.HgiBtnAceptar.TabIndex = 9
        Me.HgiBtnAceptar.Text = "Generar"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = False
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(266, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.Size = New System.Drawing.Size(75, 12)
        Me.HgiGrid1.SoloLectura = False
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 5
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        Me.HgiGrid1.Visible = False
        '
        'ChkActualizar
        '
        Me.ChkActualizar.DeshabilitaM = True
        Me.ChkActualizar.Location = New System.Drawing.Point(243, 10)
        Me.ChkActualizar.Name = "ChkActualizar"
        Me.ChkActualizar.P_Edicion = 1
        Me.ChkActualizar.Properties.AutoHeight = False
        Me.ChkActualizar.Properties.AutoWidth = True
        Me.ChkActualizar.Properties.Caption = "Actualizar"
        Me.ChkActualizar.Size = New System.Drawing.Size(69, 19)
        ToolTipItem3.Text = "Actualiza los Registros existentes en la tabla"
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.ChkActualizar.SuperTip = SuperToolTip3
        Me.ChkActualizar.TabIndex = 4
        '
        'TxtRuta
        '
        Me.TxtRuta.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtRuta.EnterMoveNextControl = True
        Me.TxtRuta.Location = New System.Drawing.Point(40, 56)
        Me.TxtRuta.Name = "TxtRuta"
        Me.TxtRuta.P_Defecto = CType(0, Byte)
        Me.TxtRuta.P_Edicion = -1
        Me.TxtRuta.P_HgiNavegar = Nothing
        Me.TxtRuta.P_Muestra = False
        Me.TxtRuta.P_Tabla = ""
        Me.TxtRuta.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtRuta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtRuta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtRuta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtRuta.Size = New System.Drawing.Size(281, 20)
        Me.TxtRuta.TabIndex = 7
        Me.TxtRuta.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiArchivosInterfaz
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.Controls.Add(Me.TxtRuta)
        Me.Controls.Add(Me.ChkActualizar)
        Me.Controls.Add(Me.HgiRGFormato)
        Me.Controls.Add(Me.HgiLabel3)
        Me.Controls.Add(Me.HgiGrid1)
        Me.Controls.Add(Me.HgiRGOperacion)
        Me.Controls.Add(Me.HgiLabel1)
        Me.Controls.Add(Me.HgiBtnAceptar)
        Me.Controls.Add(Me.HgiLabel2)
        Me.Controls.Add(Me.HgiBtnBuscarRuta)
        Me.Name = "HgiArchivosInterfaz"
        Me.Size = New System.Drawing.Size(367, 107)
        CType(Me.HgiRGFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiRGOperacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkActualizar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtRuta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents HgiBtnBuscarRuta As FworkHgi.HgiBoton
    Public WithEvents HgiRGOperacion As FworkHgi.HgiRadioGrupo
    Private WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Private WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Private WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Private WithEvents HgiBtnAceptar As FworkHgi.HgiBoton
    Public WithEvents HgiRGFormato As FworkHgi.HgiRadioGrupo
    Friend WithEvents ChkActualizar As FworkHgi.HgiCheck
    Friend WithEvents TxtRuta As FworkHgi.HgiText

End Class
