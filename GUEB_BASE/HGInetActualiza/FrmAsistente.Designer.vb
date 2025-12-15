<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAsistente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAsistente))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.Asistente = New DevExpress.XtraWizard.WizardControl()
        Me.Backup = New DevExpress.XtraWizard.WizardPage()
        Me.DgrCompanias = New FworkHgi.HgiGrid()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.Bienvenida = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.Terminar = New DevExpress.XtraWizard.CompletionWizardPage()
        Me.RestaurarMod = New DevExpress.XtraWizard.WizardPage()
        Me.LblModelo1 = New System.Windows.Forms.Label()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.HgiRuta = New FworkHgi.HgiArchivo()
        Me.ChkMover = New FworkHgi.HgiCheck()
        Me.ChkReemplazar = New FworkHgi.HgiCheck()
        Me.RestaurarHgiArchivo1 = New FworkHgi.HgiArchivo()
        Me.CmdRestaurar = New DevExpress.XtraEditors.SimpleButton()
        Me.Proceso1 = New DevExpress.XtraWizard.WizardPage()
        Me.ChkReasignarClaves = New FworkHgi.HgiCheck()
        Me.ChkReiniciaIndices = New FworkHgi.HgiCheck()
        Me.LblNombreCompaniaActualiza = New FworkHgi.HgiLabel()
        Me.LblCascada = New FworkHgi.HgiLabel()
        Me.LblMensaje = New FworkHgi.HgiLabel()
        Me.LblPrueba = New FworkHgi.HgiLabel()
        Me.LblHora = New FworkHgi.HgiLabel()
        Me.TxtDatos = New FworkHgi.HgiText()
        Me.TxtServidor = New FworkHgi.HgiText()
        Me.TxtModelo = New FworkHgi.HgiText()
        Me.TxtServidorM = New FworkHgi.HgiText()
        Me.LblCiclo1 = New FworkHgi.HgiLabel()
        Me.LblItems1 = New FworkHgi.HgiLabel()
        Me.ChkNoValidar1 = New FworkHgi.HgiCheck()
        Me.LblMensajeProceso1 = New FworkHgi.HgiLabel()
        Me.ChkDatos = New FworkHgi.HgiCheck()
        Me.CmdProceso = New FworkHgi.HgiBoton()
        Me.LstProcesos1 = New System.Windows.Forms.ListView()
        Me.NTabla = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.NCampo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.NAccion = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.NTipo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.NTamaño = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.NResultado = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.CopiaArchivos1 = New DevExpress.XtraWizard.WizardPage()
        Me.HgiGroup3 = New FworkHgi.HgiGroup()
        Me.LstArchivos = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.CmdCopia = New DevExpress.XtraEditors.SimpleButton()
        Me.Timer1 = New System.Windows.Forms.Timer()
        CType(Me.Asistente, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Asistente.SuspendLayout()
        Me.Backup.SuspendLayout()
        CType(Me.DgrCompanias, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RestaurarMod.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.ChkMover.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkReemplazar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Proceso1.SuspendLayout()
        CType(Me.ChkReasignarClaves.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkReiniciaIndices.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDatos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtServidor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtModelo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtServidorM.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkNoValidar1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkDatos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CopiaArchivos1.SuspendLayout()
        Me.HgiGroup3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Asistente
        '
        Me.Asistente.CancelButtonCausesValidation = True
        Me.Asistente.CancelText = "&Cancelar"
        Me.Asistente.Controls.Add(Me.Backup)
        Me.Asistente.Controls.Add(Me.Bienvenida)
        Me.Asistente.Controls.Add(Me.Terminar)
        Me.Asistente.Controls.Add(Me.RestaurarMod)
        Me.Asistente.Controls.Add(Me.Proceso1)
        Me.Asistente.Controls.Add(Me.CopiaArchivos1)
        Me.Asistente.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Asistente.FinishText = "&Finalizar"
        Me.Asistente.HeaderImage = CType(resources.GetObject("Asistente.HeaderImage"), System.Drawing.Image)
        Me.Asistente.HelpButtonCausesValidation = True
        Me.Asistente.Image = CType(resources.GetObject("Asistente.Image"), System.Drawing.Image)
        Me.Asistente.Location = New System.Drawing.Point(0, 0)
        Me.Asistente.Name = "Asistente"
        Me.Asistente.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.Bienvenida, Me.RestaurarMod, Me.Backup, Me.Proceso1, Me.CopiaArchivos1, Me.Terminar})
        Me.Asistente.PreviousButtonCausesValidation = True
        Me.Asistente.ShowHeaderImage = True
        Me.Asistente.Size = New System.Drawing.Size(835, 511)
        Me.Asistente.Text = "Anterior"
        '
        'Backup
        '
        Me.Backup.AllowNext = False
        Me.Backup.Controls.Add(Me.DgrCompanias)
        Me.Backup.Controls.Add(Me.BtnAceptar)
        Me.Backup.DescriptionText = "Subtítulo de la página: debería guiar al usuario para completar la tarea de hgi"
        Me.Backup.Name = "Backup"
        Me.Backup.Size = New System.Drawing.Size(803, 366)
        Me.Backup.Text = "Copia de Base de Datos"
        '
        'DgrCompanias
        '
        Me.DgrCompanias.Adicionar = True
        Me.DgrCompanias.AutoGuardar = False
        Me.DgrCompanias.CamposAnt = True
        Me.DgrCompanias.Defecto = True
        Me.DgrCompanias.DesactivarEvento = True
        Me.DgrCompanias.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrCompanias.Location = New System.Drawing.Point(19, 23)
        Me.DgrCompanias.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrCompanias.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrCompanias.MuestraGrupo = False
        Me.DgrCompanias.MuestraTitulo = True
        Me.DgrCompanias.Name = "DgrCompanias"
        Me.DgrCompanias.P_Edicion = 1
        Me.DgrCompanias.Size = New System.Drawing.Size(653, 312)
        Me.DgrCompanias.SoloLectura = True
        Me.DgrCompanias.SoloLecturaW = False
        Me.DgrCompanias.TabIndex = 14
        Me.DgrCompanias.TeclaMaestro = False
        Me.DgrCompanias.Titulo = "Compañias"
        Me.DgrCompanias.ValidaCeros = False
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(678, 23)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(103, 24)
        Me.BtnAceptar.TabIndex = 6
        Me.BtnAceptar.Text = "Hacer Copia"
        '
        'Bienvenida
        '
        Me.Bienvenida.AccessibleDescription = "Prueba"
        Me.Bienvenida.IntroductionText = "Este Asistente le orientará para realizar de una manera adecuada el proceso de ac" &
    "tualización de la base de datos"
        Me.Bienvenida.Name = "Bienvenida"
        Me.Bienvenida.Size = New System.Drawing.Size(618, 378)
        Me.Bienvenida.Text = "Bienvenido al asistente de Actualización de HGInet"
        '
        'Terminar
        '
        Me.Terminar.Name = "Terminar"
        Me.Terminar.Size = New System.Drawing.Size(618, 378)
        '
        'RestaurarMod
        '
        Me.RestaurarMod.Controls.Add(Me.LblModelo1)
        Me.RestaurarMod.Controls.Add(Me.HgiGroup2)
        Me.RestaurarMod.Name = "RestaurarMod"
        Me.RestaurarMod.Size = New System.Drawing.Size(803, 366)
        Me.RestaurarMod.Text = "Restauracion Base de Datos Modelo"
        '
        'LblModelo1
        '
        Me.LblModelo1.AutoSize = True
        Me.LblModelo1.BackColor = System.Drawing.Color.Transparent
        Me.LblModelo1.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblModelo1.ForeColor = System.Drawing.Color.Black
        Me.LblModelo1.Location = New System.Drawing.Point(151, 47)
        Me.LblModelo1.Name = "LblModelo1"
        Me.LblModelo1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblModelo1.Size = New System.Drawing.Size(41, 13)
        Me.LblModelo1.TabIndex = 13
        Me.LblModelo1.Text = "Modelo"
        Me.LblModelo1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.HgiRuta)
        Me.HgiGroup2.Controls.Add(Me.ChkMover)
        Me.HgiGroup2.Controls.Add(Me.ChkReemplazar)
        Me.HgiGroup2.Controls.Add(Me.RestaurarHgiArchivo1)
        Me.HgiGroup2.Controls.Add(Me.CmdRestaurar)
        Me.HgiGroup2.Location = New System.Drawing.Point(150, 59)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = 1
        Me.HgiGroup2.Size = New System.Drawing.Size(525, 101)
        Me.HgiGroup2.TabIndex = 9
        Me.HgiGroup2.TabStop = False
        '
        'HgiRuta
        '
        Me.HgiRuta.Archivos = "Archivos de Copia (*.Bak)|*.Bak|Todos los archivos (*.*)|*.*"
        Me.HgiRuta.Enabled = False
        Me.HgiRuta.EsCopia = False
        Me.HgiRuta.Location = New System.Drawing.Point(63, 68)
        Me.HgiRuta.Margin = New System.Windows.Forms.Padding(4)
        Me.HgiRuta.Name = "HgiRuta"
        Me.HgiRuta.Size = New System.Drawing.Size(455, 21)
        Me.HgiRuta.TabIndex = 7
        Me.HgiRuta.TipoDialogo = CType(3, Byte)
        Me.HgiRuta.Titulo = "Ruta"
        '
        'ChkMover
        '
        Me.ChkMover.DeshabilitaM = True
        Me.ChkMover.Location = New System.Drawing.Point(6, 70)
        Me.ChkMover.Name = "ChkMover"
        Me.ChkMover.P_Edicion = 1
        Me.ChkMover.Properties.AutoHeight = False
        Me.ChkMover.Properties.AutoWidth = True
        Me.ChkMover.Properties.Caption = "Mover"
        Me.ChkMover.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
        Me.ChkMover.Size = New System.Drawing.Size(50, 19)
        Me.ChkMover.TabIndex = 1
        '
        'ChkReemplazar
        '
        Me.ChkReemplazar.DeshabilitaM = True
        Me.ChkReemplazar.Location = New System.Drawing.Point(6, 43)
        Me.ChkReemplazar.Name = "ChkReemplazar"
        Me.ChkReemplazar.P_Edicion = 1
        Me.ChkReemplazar.Properties.AutoHeight = False
        Me.ChkReemplazar.Properties.AutoWidth = True
        Me.ChkReemplazar.Properties.Caption = "Reemplazar"
        Me.ChkReemplazar.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
        Me.ChkReemplazar.Size = New System.Drawing.Size(76, 19)
        Me.ChkReemplazar.TabIndex = 0
        '
        'RestaurarHgiArchivo1
        '
        Me.RestaurarHgiArchivo1.Archivos = "Archivos de Copia (*.Bak)|*.Bak|Todos los archivos (*.*)|*.*"
        Me.RestaurarHgiArchivo1.EsCopia = True
        Me.RestaurarHgiArchivo1.Location = New System.Drawing.Point(6, 14)
        Me.RestaurarHgiArchivo1.Name = "RestaurarHgiArchivo1"
        Me.RestaurarHgiArchivo1.Size = New System.Drawing.Size(512, 21)
        Me.RestaurarHgiArchivo1.TabIndex = 4
        Me.RestaurarHgiArchivo1.TipoDialogo = CType(0, Byte)
        Me.RestaurarHgiArchivo1.Titulo = "Archivo "
        '
        'CmdRestaurar
        '
        Me.CmdRestaurar.Location = New System.Drawing.Point(416, 41)
        Me.CmdRestaurar.Name = "CmdRestaurar"
        Me.CmdRestaurar.Size = New System.Drawing.Size(103, 24)
        Me.CmdRestaurar.TabIndex = 6
        Me.CmdRestaurar.Text = "Restaurar"
        '
        'Proceso1
        '
        Me.Proceso1.Controls.Add(Me.ChkReasignarClaves)
        Me.Proceso1.Controls.Add(Me.ChkReiniciaIndices)
        Me.Proceso1.Controls.Add(Me.LblNombreCompaniaActualiza)
        Me.Proceso1.Controls.Add(Me.LblCascada)
        Me.Proceso1.Controls.Add(Me.LblMensaje)
        Me.Proceso1.Controls.Add(Me.LblPrueba)
        Me.Proceso1.Controls.Add(Me.LblHora)
        Me.Proceso1.Controls.Add(Me.TxtDatos)
        Me.Proceso1.Controls.Add(Me.TxtServidor)
        Me.Proceso1.Controls.Add(Me.TxtModelo)
        Me.Proceso1.Controls.Add(Me.TxtServidorM)
        Me.Proceso1.Controls.Add(Me.LblCiclo1)
        Me.Proceso1.Controls.Add(Me.LblItems1)
        Me.Proceso1.Controls.Add(Me.ChkNoValidar1)
        Me.Proceso1.Controls.Add(Me.LblMensajeProceso1)
        Me.Proceso1.Controls.Add(Me.ChkDatos)
        Me.Proceso1.Controls.Add(Me.CmdProceso)
        Me.Proceso1.Controls.Add(Me.LstProcesos1)
        Me.Proceso1.DescriptionText = "Este Proceso Permite Realizar los cambios necesarios a la base de datos para la a" &
    "ctualizacion realizada"
        Me.Proceso1.Name = "Proceso1"
        Me.Proceso1.Size = New System.Drawing.Size(803, 366)
        Me.Proceso1.Text = "Cambios estructura de Datos"
        '
        'ChkReasignarClaves
        '
        Me.ChkReasignarClaves.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ChkReasignarClaves.DeshabilitaM = True
        Me.ChkReasignarClaves.Location = New System.Drawing.Point(200, -2)
        Me.ChkReasignarClaves.Name = "ChkReasignarClaves"
        Me.ChkReasignarClaves.P_Edicion = 1
        Me.ChkReasignarClaves.Properties.AutoHeight = False
        Me.ChkReasignarClaves.Properties.AutoWidth = True
        Me.ChkReasignarClaves.Properties.Caption = "Reasignar Claves"
        Me.ChkReasignarClaves.Size = New System.Drawing.Size(103, 19)
        ToolTipItem1.Text = "Al marcar esta casilla, se reorganizaran las claves primarias de todas las tablas" &
    "." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Esto puede aumentar el tiempo del proceso de actualización"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkReasignarClaves.SuperTip = SuperToolTip1
        Me.ChkReasignarClaves.TabIndex = 26
        Me.ChkReasignarClaves.Visible = False
        '
        'ChkReiniciaIndices
        '
        Me.ChkReiniciaIndices.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ChkReiniciaIndices.DeshabilitaM = True
        Me.ChkReiniciaIndices.Location = New System.Drawing.Point(88, -1)
        Me.ChkReiniciaIndices.Name = "ChkReiniciaIndices"
        Me.ChkReiniciaIndices.P_Edicion = 1
        Me.ChkReiniciaIndices.Properties.AutoHeight = False
        Me.ChkReiniciaIndices.Properties.AutoWidth = True
        Me.ChkReiniciaIndices.Properties.Caption = "Reiniciar Indices"
        Me.ChkReiniciaIndices.Size = New System.Drawing.Size(97, 19)
        Me.ChkReiniciaIndices.TabIndex = 25
        '
        'LblNombreCompaniaActualiza
        '
        Me.LblNombreCompaniaActualiza.Location = New System.Drawing.Point(3, 338)
        Me.LblNombreCompaniaActualiza.Name = "LblNombreCompaniaActualiza"
        Me.LblNombreCompaniaActualiza.P_Defecto = CType(0, Byte)
        Me.LblNombreCompaniaActualiza.P_Edicion = 1
        Me.LblNombreCompaniaActualiza.Size = New System.Drawing.Size(0, 13)
        Me.LblNombreCompaniaActualiza.TabIndex = 24
        Me.LblNombreCompaniaActualiza.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblCascada
        '
        Me.LblCascada.Location = New System.Drawing.Point(342, 2)
        Me.LblCascada.Name = "LblCascada"
        Me.LblCascada.P_Defecto = CType(0, Byte)
        Me.LblCascada.P_Edicion = 1
        Me.LblCascada.Size = New System.Drawing.Size(41, 13)
        Me.LblCascada.TabIndex = 23
        Me.LblCascada.Text = "Cascada"
        Me.LblCascada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblCascada.Visible = False
        '
        'LblMensaje
        '
        Me.LblMensaje.Location = New System.Drawing.Point(389, 3)
        Me.LblMensaje.Name = "LblMensaje"
        Me.LblMensaje.P_Defecto = CType(0, Byte)
        Me.LblMensaje.P_Edicion = 1
        Me.LblMensaje.Size = New System.Drawing.Size(40, 13)
        Me.LblMensaje.TabIndex = 22
        Me.LblMensaje.Text = "Mensaje"
        Me.LblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblMensaje.Visible = False
        '
        'LblPrueba
        '
        Me.LblPrueba.Location = New System.Drawing.Point(435, 2)
        Me.LblPrueba.Name = "LblPrueba"
        Me.LblPrueba.P_Defecto = CType(0, Byte)
        Me.LblPrueba.P_Edicion = 1
        Me.LblPrueba.Size = New System.Drawing.Size(34, 13)
        Me.LblPrueba.TabIndex = 21
        Me.LblPrueba.Text = "Prueba"
        Me.LblPrueba.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblPrueba.Visible = False
        '
        'LblHora
        '
        Me.LblHora.Location = New System.Drawing.Point(44, 5)
        Me.LblHora.Name = "LblHora"
        Me.LblHora.P_Defecto = CType(0, Byte)
        Me.LblHora.P_Edicion = 1
        Me.LblHora.Size = New System.Drawing.Size(23, 13)
        Me.LblHora.TabIndex = 20
        Me.LblHora.Text = "Hora"
        Me.LblHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblHora.Visible = False
        '
        'TxtDatos
        '
        Me.TxtDatos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDatos.EnterMoveNextControl = True
        Me.TxtDatos.Location = New System.Drawing.Point(610, 314)
        Me.TxtDatos.Name = "TxtDatos"
        Me.TxtDatos.P_Defecto = CType(0, Byte)
        Me.TxtDatos.P_Edicion = 1
        Me.TxtDatos.P_HgiNavegar = Nothing
        Me.TxtDatos.P_Muestra = False
        Me.TxtDatos.P_Tabla = "0"
        Me.TxtDatos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDatos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDatos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDatos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDatos.Size = New System.Drawing.Size(104, 20)
        Me.TxtDatos.TabIndex = 19
        Me.TxtDatos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtDatos.Visible = False
        '
        'TxtServidor
        '
        Me.TxtServidor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtServidor.EnterMoveNextControl = True
        Me.TxtServidor.Location = New System.Drawing.Point(449, 314)
        Me.TxtServidor.Name = "TxtServidor"
        Me.TxtServidor.P_Defecto = CType(0, Byte)
        Me.TxtServidor.P_Edicion = 1
        Me.TxtServidor.P_HgiNavegar = Nothing
        Me.TxtServidor.P_Muestra = False
        Me.TxtServidor.P_Tabla = "0"
        Me.TxtServidor.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtServidor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtServidor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtServidor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtServidor.Size = New System.Drawing.Size(161, 20)
        Me.TxtServidor.TabIndex = 18
        Me.TxtServidor.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtServidor.Visible = False
        '
        'TxtModelo
        '
        Me.TxtModelo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtModelo.EnterMoveNextControl = True
        Me.TxtModelo.Location = New System.Drawing.Point(610, 294)
        Me.TxtModelo.Name = "TxtModelo"
        Me.TxtModelo.P_Defecto = CType(0, Byte)
        Me.TxtModelo.P_Edicion = 1
        Me.TxtModelo.P_HgiNavegar = Nothing
        Me.TxtModelo.P_Muestra = False
        Me.TxtModelo.P_Tabla = "0"
        Me.TxtModelo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtModelo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtModelo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtModelo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtModelo.Size = New System.Drawing.Size(104, 20)
        Me.TxtModelo.TabIndex = 17
        Me.TxtModelo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtModelo.Visible = False
        '
        'TxtServidorM
        '
        Me.TxtServidorM.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtServidorM.EnterMoveNextControl = True
        Me.TxtServidorM.Location = New System.Drawing.Point(449, 294)
        Me.TxtServidorM.Name = "TxtServidorM"
        Me.TxtServidorM.P_Defecto = CType(0, Byte)
        Me.TxtServidorM.P_Edicion = 1
        Me.TxtServidorM.P_HgiNavegar = Nothing
        Me.TxtServidorM.P_Muestra = False
        Me.TxtServidorM.P_Tabla = "0"
        Me.TxtServidorM.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtServidorM.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtServidorM.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtServidorM.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtServidorM.Size = New System.Drawing.Size(161, 20)
        Me.TxtServidorM.TabIndex = 16
        Me.TxtServidorM.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtServidorM.Visible = False
        '
        'LblCiclo1
        '
        Me.LblCiclo1.Location = New System.Drawing.Point(3, 6)
        Me.LblCiclo1.Name = "LblCiclo1"
        Me.LblCiclo1.P_Defecto = CType(0, Byte)
        Me.LblCiclo1.P_Edicion = 1
        Me.LblCiclo1.Size = New System.Drawing.Size(22, 13)
        Me.LblCiclo1.TabIndex = 15
        Me.LblCiclo1.Text = "Ciclo"
        Me.LblCiclo1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblItems1
        '
        Me.LblItems1.Location = New System.Drawing.Point(416, 317)
        Me.LblItems1.Name = "LblItems1"
        Me.LblItems1.P_Defecto = CType(0, Byte)
        Me.LblItems1.P_Edicion = 1
        Me.LblItems1.Size = New System.Drawing.Size(27, 13)
        Me.LblItems1.TabIndex = 14
        Me.LblItems1.Text = "Items"
        Me.LblItems1.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.LblItems1.Visible = False
        '
        'ChkNoValidar1
        '
        Me.ChkNoValidar1.DeshabilitaM = True
        Me.ChkNoValidar1.Location = New System.Drawing.Point(722, 2)
        Me.ChkNoValidar1.Name = "ChkNoValidar1"
        Me.ChkNoValidar1.P_Edicion = 1
        Me.ChkNoValidar1.Properties.AutoHeight = False
        Me.ChkNoValidar1.Properties.AutoWidth = True
        Me.ChkNoValidar1.Properties.Caption = "No Validar"
        Me.ChkNoValidar1.Size = New System.Drawing.Size(68, 19)
        Me.ChkNoValidar1.TabIndex = 13
        '
        'LblMensajeProceso1
        '
        Me.LblMensajeProceso1.Location = New System.Drawing.Point(3, 304)
        Me.LblMensajeProceso1.Name = "LblMensajeProceso1"
        Me.LblMensajeProceso1.P_Defecto = CType(0, Byte)
        Me.LblMensajeProceso1.P_Edicion = 1
        Me.LblMensajeProceso1.Size = New System.Drawing.Size(40, 13)
        Me.LblMensajeProceso1.TabIndex = 12
        Me.LblMensajeProceso1.Text = "Mensaje"
        Me.LblMensajeProceso1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkDatos
        '
        Me.ChkDatos.DeshabilitaM = True
        Me.ChkDatos.Location = New System.Drawing.Point(544, 0)
        Me.ChkDatos.Name = "ChkDatos"
        Me.ChkDatos.P_Edicion = 1
        Me.ChkDatos.Properties.AutoHeight = False
        Me.ChkDatos.Properties.AutoWidth = True
        Me.ChkDatos.Properties.Caption = "Datos"
        Me.ChkDatos.Size = New System.Drawing.Size(48, 19)
        Me.ChkDatos.TabIndex = 11
        Me.ChkDatos.Visible = False
        '
        'CmdProceso
        '
        Me.CmdProceso.DeshabilitaM = True
        Me.CmdProceso.Location = New System.Drawing.Point(720, 297)
        Me.CmdProceso.Name = "CmdProceso"
        Me.CmdProceso.Oculta = False
        Me.CmdProceso.P_Edicion = 1
        Me.CmdProceso.Size = New System.Drawing.Size(71, 28)
        Me.CmdProceso.TabIndex = 10
        Me.CmdProceso.Text = "Proceso"
        '
        'LstProcesos1
        '
        Me.LstProcesos1.Activation = System.Windows.Forms.ItemActivation.OneClick
        Me.LstProcesos1.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.LstProcesos1.AllowColumnReorder = True
        Me.LstProcesos1.BackColor = System.Drawing.SystemColors.Window
        Me.LstProcesos1.CheckBoxes = True
        Me.LstProcesos1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.NTabla, Me.NCampo, Me.NAccion, Me.NTipo, Me.NTamaño, Me.NResultado})
        Me.LstProcesos1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LstProcesos1.FullRowSelect = True
        Me.LstProcesos1.GridLines = True
        Me.LstProcesos1.HotTracking = True
        Me.LstProcesos1.HoverSelection = True
        Me.LstProcesos1.LabelEdit = True
        Me.LstProcesos1.Location = New System.Drawing.Point(3, 21)
        Me.LstProcesos1.Name = "LstProcesos1"
        Me.LstProcesos1.Size = New System.Drawing.Size(788, 271)
        Me.LstProcesos1.TabIndex = 9
        Me.LstProcesos1.UseCompatibleStateImageBehavior = False
        Me.LstProcesos1.View = System.Windows.Forms.View.Details
        '
        'NTabla
        '
        Me.NTabla.Text = "Tabla"
        Me.NTabla.Width = 150
        '
        'NCampo
        '
        Me.NCampo.Text = "Campo"
        Me.NCampo.Width = 150
        '
        'NAccion
        '
        Me.NAccion.Text = "Accion"
        Me.NAccion.Width = 80
        '
        'NTipo
        '
        Me.NTipo.Text = "Tipo"
        Me.NTipo.Width = 80
        '
        'NTamaño
        '
        Me.NTamaño.Text = "Tamaño"
        Me.NTamaño.Width = 50
        '
        'NResultado
        '
        Me.NResultado.Text = "Resultado"
        Me.NResultado.Width = 250
        '
        'CopiaArchivos1
        '
        Me.CopiaArchivos1.Controls.Add(Me.HgiGroup3)
        Me.CopiaArchivos1.DescriptionText = "Se Copiaran los archivos necesarios para la Actualizacion del sistema HGINET"
        Me.CopiaArchivos1.Name = "CopiaArchivos1"
        Me.CopiaArchivos1.Size = New System.Drawing.Size(803, 366)
        Me.CopiaArchivos1.Text = "Copia de Archivos"
        '
        'HgiGroup3
        '
        Me.HgiGroup3.Controls.Add(Me.LstArchivos)
        Me.HgiGroup3.Controls.Add(Me.CmdCopia)
        Me.HgiGroup3.Location = New System.Drawing.Point(6, 11)
        Me.HgiGroup3.Name = "HgiGroup3"
        Me.HgiGroup3.P_Edicion = 1
        Me.HgiGroup3.Size = New System.Drawing.Size(689, 307)
        Me.HgiGroup3.TabIndex = 10
        Me.HgiGroup3.TabStop = False
        '
        'LstArchivos
        '
        Me.LstArchivos.Activation = System.Windows.Forms.ItemActivation.OneClick
        Me.LstArchivos.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.LstArchivos.AllowColumnReorder = True
        Me.LstArchivos.BackColor = System.Drawing.SystemColors.Window
        Me.LstArchivos.CheckBoxes = True
        Me.LstArchivos.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader3, Me.ColumnHeader6})
        Me.LstArchivos.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LstArchivos.FullRowSelect = True
        Me.LstArchivos.GridLines = True
        Me.LstArchivos.HotTracking = True
        Me.LstArchivos.HoverSelection = True
        Me.LstArchivos.LabelEdit = True
        Me.LstArchivos.Location = New System.Drawing.Point(6, 16)
        Me.LstArchivos.Name = "LstArchivos"
        Me.LstArchivos.Size = New System.Drawing.Size(664, 255)
        Me.LstArchivos.TabIndex = 10
        Me.LstArchivos.UseCompatibleStateImageBehavior = False
        Me.LstArchivos.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Archivo"
        Me.ColumnHeader1.Width = 200
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Carpeta"
        Me.ColumnHeader3.Width = 300
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "Resultado"
        Me.ColumnHeader6.Width = 150
        '
        'CmdCopia
        '
        Me.CmdCopia.Location = New System.Drawing.Point(567, 277)
        Me.CmdCopia.Name = "CmdCopia"
        Me.CmdCopia.Size = New System.Drawing.Size(103, 24)
        Me.CmdCopia.TabIndex = 6
        Me.CmdCopia.Text = "Copiar"
        '
        'Timer1
        '
        '
        'FrmAsistente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(835, 511)
        Me.Controls.Add(Me.Asistente)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Name = "FrmAsistente"
        Me.Text = "Asistente de Actualizacion HGInet"
        CType(Me.Asistente, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Asistente.ResumeLayout(False)
        Me.Backup.ResumeLayout(False)
        CType(Me.DgrCompanias, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RestaurarMod.ResumeLayout(False)
        Me.RestaurarMod.PerformLayout()
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.ChkMover.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkReemplazar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Proceso1.ResumeLayout(False)
        Me.Proceso1.PerformLayout()
        CType(Me.ChkReasignarClaves.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkReiniciaIndices.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDatos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtServidor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtModelo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtServidorM.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkNoValidar1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkDatos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CopiaArchivos1.ResumeLayout(False)
        Me.HgiGroup3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Asistente As DevExpress.XtraWizard.WizardControl
    Friend WithEvents Bienvenida As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents Backup As DevExpress.XtraWizard.WizardPage
    Friend WithEvents Terminar As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents RestaurarMod As DevExpress.XtraWizard.WizardPage
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CmdRestaurar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Proceso1 As DevExpress.XtraWizard.WizardPage
    Public WithEvents LstProcesos1 As System.Windows.Forms.ListView
    Public WithEvents NTabla As System.Windows.Forms.ColumnHeader
    Public WithEvents NCampo As System.Windows.Forms.ColumnHeader
    Public WithEvents NAccion As System.Windows.Forms.ColumnHeader
    Public WithEvents NTipo As System.Windows.Forms.ColumnHeader
    Public WithEvents NTamaño As System.Windows.Forms.ColumnHeader
    Friend WithEvents NResultado As System.Windows.Forms.ColumnHeader
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents CopiaArchivos1 As DevExpress.XtraWizard.WizardPage
    Friend WithEvents CmdCopia As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LstArchivos As System.Windows.Forms.ListView
    Public WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Public WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader6 As System.Windows.Forms.ColumnHeader
    Public WithEvents LblModelo1 As System.Windows.Forms.Label
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents RestaurarHgiArchivo1 As FworkHgi.HgiArchivo
    Friend WithEvents CmdProceso As FworkHgi.HgiBoton
    Public WithEvents ChkDatos As FworkHgi.HgiCheck
    Public WithEvents LblMensajeProceso1 As FworkHgi.HgiLabel
    Public WithEvents ChkNoValidar1 As FworkHgi.HgiCheck
    Public WithEvents LblItems1 As FworkHgi.HgiLabel
    Public WithEvents LblCiclo1 As FworkHgi.HgiLabel
    Public WithEvents TxtServidorM As FworkHgi.HgiText
    Public WithEvents TxtModelo As FworkHgi.HgiText
    Public WithEvents TxtDatos As FworkHgi.HgiText
    Public WithEvents TxtServidor As FworkHgi.HgiText
    Public WithEvents LblHora As FworkHgi.HgiLabel
    Friend WithEvents HgiGroup3 As FworkHgi.HgiGroup
    Public WithEvents LblPrueba As FworkHgi.HgiLabel
    Public WithEvents LblCascada As FworkHgi.HgiLabel
    Public WithEvents LblMensaje As FworkHgi.HgiLabel
    Friend WithEvents ChkReemplazar As FworkHgi.HgiCheck
    Friend WithEvents ChkMover As FworkHgi.HgiCheck
    Friend WithEvents HgiRuta As FworkHgi.HgiArchivo
    Friend WithEvents DgrCompanias As FworkHgi.HgiGrid
    Public WithEvents LblNombreCompaniaActualiza As FworkHgi.HgiLabel
    Public WithEvents ChkReiniciaIndices As FworkHgi.HgiCheck
    Public WithEvents ChkReasignarClaves As FworkHgi.HgiCheck
End Class
