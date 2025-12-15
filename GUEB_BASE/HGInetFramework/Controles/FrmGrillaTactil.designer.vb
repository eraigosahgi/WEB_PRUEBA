<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGrillaTactil
	Inherits DevExpress.XtraEditors.XtraForm

	'Form reemplaza a Dispose para limpiar la lista de componentes.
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGrillaTactil))
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.Panel1 = New System.Windows.Forms.Panel()
		Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
		Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel1.SuspendLayout()
		Me.SuspendLayout()
		'
		'DgrDetalle
		'
		Me.DgrDetalle.Adicionar = True
		Me.DgrDetalle.AutoGuardar = False
		Me.DgrDetalle.CamposAnt = True
		Me.DgrDetalle.Defecto = True
		Me.DgrDetalle.EmbeddedNavigator.Buttons.Append.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.CancelEdit.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.Edit.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.EndEdit.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.First.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.Last.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.Next.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.Prev.Visible = False
		Me.DgrDetalle.EmbeddedNavigator.Buttons.Remove.Visible = False
		Me.DgrDetalle.Location = New System.Drawing.Point(0, 0)
		Me.DgrDetalle.LookAndFeel.SkinName = "Black"
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrDetalle.MuestraGrupo = False
		Me.DgrDetalle.MuestraTitulo = False
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = CType(1, Byte)
		Me.DgrDetalle.Size = New System.Drawing.Size(340, 186)
		Me.DgrDetalle.SoloLectura = False
		Me.DgrDetalle.SoloLecturaW = False
		Me.DgrDetalle.TabIndex = 1
		Me.DgrDetalle.TeclaMaestro = False
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.UseEmbeddedNavigator = True
		Me.DgrDetalle.ValidaCeros = True
		'
		'Panel1
		'
		Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
		Me.Panel1.Controls.Add(Me.BtnCancelar)
		Me.Panel1.Controls.Add(Me.BtnAceptar)
		Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.Panel1.Location = New System.Drawing.Point(0, 216)
		Me.Panel1.Name = "Panel1"
		Me.Panel1.Size = New System.Drawing.Size(611, 50)
		Me.Panel1.TabIndex = 64
		'
		'BtnCancelar
		'
		Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
		Me.BtnCancelar.Location = New System.Drawing.Point(242, 6)
		Me.BtnCancelar.Name = "BtnCancelar"
		Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
		Me.BtnCancelar.TabIndex = 3
		Me.BtnCancelar.Text = "Cancelar"
		'
		'BtnAceptar
		'
		Me.BtnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK
		Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
		Me.BtnAceptar.Name = "BtnAceptar"
		Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
		Me.BtnAceptar.TabIndex = 2
		Me.BtnAceptar.Text = "Aceptar"
		'
		'FrmGrillaTactil
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.AutoValidate = System.Windows.Forms.AutoValidate.Disable
		Me.ClientSize = New System.Drawing.Size(611, 266)
		Me.Controls.Add(Me.Panel1)
		Me.Controls.Add(Me.DgrDetalle)
		Me.Cursor = System.Windows.Forms.Cursors.Arrow
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Name = "FrmGrillaTactil"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "Seleccionar Datos"
		CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel1.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
	Friend WithEvents Panel1 As System.Windows.Forms.Panel
	Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
End Class
