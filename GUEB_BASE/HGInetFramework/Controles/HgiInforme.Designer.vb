<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HgiInforme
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
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.CmdElimina = New System.Windows.Forms.Button()
        Me.CmdGrabar = New System.Windows.Forms.Button()
        Me.CmdCompartir = New System.Windows.Forms.Button()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.CboInforme = New FworkHgi.HgiCombo()
        Me.ChkAgrupaSeccion1 = New FworkHgi.HgiCheck()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.CboPlantilla = New FworkHgi.HgiCombo()
        Me.Titulo = New FworkHgi.HgiText()
        CType(Me.CboInforme.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkAgrupaSeccion1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPlantilla.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Titulo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CmdElimina
        '
        Me.CmdElimina.Image = Global.FworkHgi.My.Resources.Resources.delete
        Me.CmdElimina.Location = New System.Drawing.Point(454, 46)
        Me.CmdElimina.Name = "CmdElimina"
        Me.CmdElimina.Size = New System.Drawing.Size(31, 20)
        Me.CmdElimina.TabIndex = 13
        Me.CmdElimina.TabStop = False
        Me.CmdElimina.UseVisualStyleBackColor = True
        Me.CmdElimina.Visible = False
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Image = Global.FworkHgi.My.Resources.Resources.save
        Me.CmdGrabar.Location = New System.Drawing.Point(317, 22)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Size = New System.Drawing.Size(31, 21)
        Me.CmdGrabar.TabIndex = 12
        Me.CmdGrabar.TabStop = False
        Me.CmdGrabar.UseVisualStyleBackColor = True
        '
        'CmdCompartir
        '
        Me.CmdCompartir.Image = Global.FworkHgi.My.Resources.Resources.settings
        Me.CmdCompartir.Location = New System.Drawing.Point(380, 22)
        Me.CmdCompartir.Name = "CmdCompartir"
        Me.CmdCompartir.Size = New System.Drawing.Size(31, 20)
        Me.CmdCompartir.TabIndex = 17
        Me.CmdCompartir.TabStop = False
        Me.CmdCompartir.UseVisualStyleBackColor = True
        '
        'CmdEliminar
        '
        Me.CmdEliminar.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CmdEliminar.BackgroundImage = Global.FworkHgi.My.Resources.Resources.Ayuda
        Me.CmdEliminar.DeshabilitaM = True
        Me.CmdEliminar.ImageOptions.Image = Global.FworkHgi.My.Resources.Resources.delete
        Me.CmdEliminar.Location = New System.Drawing.Point(349, 22)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = -1
        Me.CmdEliminar.Size = New System.Drawing.Size(29, 20)
        ToolTipItem1.Text = "Elimina Plantilla"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdEliminar.SuperTip = SuperToolTip1
        Me.CmdEliminar.TabIndex = 30
        Me.CmdEliminar.TabStop = False
        '
        'CboInforme
        '
        Me.CboInforme.EnterMoveNextControl = True
        Me.CboInforme.Location = New System.Drawing.Point(77, 1)
        Me.CboInforme.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboInforme.Name = "CboInforme"
        Me.CboInforme.P_Defecto = CType(0, Byte)
        Me.CboInforme.P_Edicion = -1
        Me.CboInforme.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboInforme.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboInforme.Properties.Appearance.Options.UseFont = True
        Me.CboInforme.Properties.Appearance.Options.UseForeColor = True
        Me.CboInforme.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboInforme.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboInforme.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboInforme.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboInforme.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboInforme.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboInforme.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboInforme.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboInforme.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboInforme.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboInforme.Size = New System.Drawing.Size(334, 20)
        Me.CboInforme.TabIndex = 9
        Me.CboInforme.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'ChkAgrupaSeccion1
        '
        Me.ChkAgrupaSeccion1.DeshabilitaM = True
        Me.ChkAgrupaSeccion1.Location = New System.Drawing.Point(412, 0)
        Me.ChkAgrupaSeccion1.Name = "ChkAgrupaSeccion1"
        Me.ChkAgrupaSeccion1.P_Edicion = -1
        Me.ChkAgrupaSeccion1.Properties.AutoHeight = False
        Me.ChkAgrupaSeccion1.Properties.AutoWidth = True
        Me.ChkAgrupaSeccion1.Properties.Caption = "Agrupa Sección"
        Me.ChkAgrupaSeccion1.Size = New System.Drawing.Size(96, 19)
        ToolTipItem2.Text = "Las secciones seleccionadas y no activas, generan un agrupamiento por el campo se" &
    "leccionado."
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkAgrupaSeccion1.SuperTip = SuperToolTip2
        Me.ChkAgrupaSeccion1.TabIndex = 16
        Me.ChkAgrupaSeccion1.TabStop = False
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(1, 2)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = -1
        Me.HgiLabel1.Size = New System.Drawing.Size(42, 20)
        Me.HgiLabel1.TabIndex = 8
        Me.HgiLabel1.Text = "Informe"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(1, 43)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = -1
        Me.HgiLabel3.Size = New System.Drawing.Size(32, 20)
        Me.HgiLabel3.TabIndex = 15
        Me.HgiLabel3.Text = "Titulo"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(1, 23)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = -1
        Me.HgiLabel2.Size = New System.Drawing.Size(45, 20)
        Me.HgiLabel2.TabIndex = 10
        Me.HgiLabel2.Text = "Plantilla"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboPlantilla
        '
        Me.CboPlantilla.EnterMoveNextControl = True
        Me.CboPlantilla.Location = New System.Drawing.Point(77, 22)
        Me.CboPlantilla.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPlantilla.Name = "CboPlantilla"
        Me.CboPlantilla.P_Defecto = CType(0, Byte)
        Me.CboPlantilla.P_Edicion = -1
        Me.CboPlantilla.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPlantilla.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboPlantilla.Properties.Appearance.Options.UseFont = True
        Me.CboPlantilla.Properties.Appearance.Options.UseForeColor = True
        Me.CboPlantilla.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPlantilla.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboPlantilla.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPlantilla.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboPlantilla.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboPlantilla.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboPlantilla.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPlantilla.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboPlantilla.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPlantilla.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPlantilla.Properties.Sorted = True
        Me.CboPlantilla.Size = New System.Drawing.Size(239, 20)
        Me.CboPlantilla.TabIndex = 11
        Me.CboPlantilla.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'Titulo
        '
        Me.Titulo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Titulo.EnterMoveNextControl = True
        Me.Titulo.Location = New System.Drawing.Point(77, 43)
        Me.Titulo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Titulo.Name = "Titulo"
        Me.Titulo.P_Defecto = CType(1, Byte)
        Me.Titulo.P_Edicion = -1
        Me.Titulo.P_HgiNavegar = Nothing
        Me.Titulo.P_Muestra = True
        Me.Titulo.P_Tabla = Nothing
        Me.Titulo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Titulo.Properties.Appearance.Options.UseFont = True
        Me.Titulo.Properties.Appearance.Options.UseTextOptions = True
        Me.Titulo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Titulo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Titulo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Titulo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Titulo.Size = New System.Drawing.Size(334, 20)
        Me.Titulo.TabIndex = 14
        Me.Titulo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiInforme
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.Controls.Add(Me.CmdEliminar)
        Me.Controls.Add(Me.CmdCompartir)
        Me.Controls.Add(Me.CboInforme)
        Me.Controls.Add(Me.ChkAgrupaSeccion1)
        Me.Controls.Add(Me.HgiLabel1)
        Me.Controls.Add(Me.CmdGrabar)
        Me.Controls.Add(Me.HgiLabel3)
        Me.Controls.Add(Me.CmdElimina)
        Me.Controls.Add(Me.HgiLabel2)
        Me.Controls.Add(Me.CboPlantilla)
        Me.Controls.Add(Me.Titulo)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "HgiInforme"
        Me.Size = New System.Drawing.Size(509, 69)
        CType(Me.CboInforme.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkAgrupaSeccion1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPlantilla.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Titulo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents CboPlantilla As FworkHgi.HgiCombo
    Public WithEvents CboInforme As FworkHgi.HgiCombo
    Public WithEvents CmdElimina As System.Windows.Forms.Button
    Public WithEvents CmdGrabar As System.Windows.Forms.Button
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Public WithEvents Titulo As FworkHgi.HgiText
    Public WithEvents ChkAgrupaSeccion1 As FworkHgi.HgiCheck
    Public WithEvents CmdCompartir As System.Windows.Forms.Button
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton

End Class
