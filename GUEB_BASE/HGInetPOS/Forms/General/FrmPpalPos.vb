Imports FworkHgi
Imports DevExpress.XtraBars.Alerter

Public Class FrmPpalPos
    Dim Versiones As New Cl_Versiones(Me)
    Dim GeneralPos As New Cl_GeneralPos(Me)
    Public tiempoinactivo As Integer = 0

    Private Sub FrmPpalAdmin_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F5 Then
            MsgBox("presionaron F5")
        End If
    End Sub
    Private Sub FrmPpal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ATerParametro1.Caption = Cl_VariablesGlobales.TerParametro1
        AProdParametro1.Caption = Cl_VariablesGlobales.ProdParametro1
        AProdParametro2.Caption = Cl_VariablesGlobales.ProdParametro2
        AProdParametro3.Caption = Cl_VariablesGlobales.ProdParametro3
        APosParametro1.Caption = Cl_VariablesGlobales.PosParametro1
        APosParametro2.Caption = Cl_VariablesGlobales.PosParametro2
        ADocParametro1.Caption = Cl_VariablesGlobales.DocParametro1
        Cl_VariablesGlobales.FormaPpal = Me
        Me.Visible = False
        'Establer permisos y configurar perfil de usuario
        Cl_Funciones.IniciarBarrarProgreso("... Estableciendo configuración del usuario: " & Cl_VariablesGlobales.Usuario.Usuario & " ...", True, False)
        'Prarámetros de empresa y periodo
        'Cl_Versiones.IngresarOpciones()
        'Cl_Versiones.IngresarOpcionesXPerfil()
        'Cl_Versiones.IngresarOpcionesXUsuario()


        'CL_FuncionesPos.MostrarEmpresaYPeriodo()
        Versiones.MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)
        Dim Integridad As New Cl_FuncionesBD(Me)
        Integridad.RevisarDatos1()
        If Cl_FuncionesBD.GetRegistroCampoByte("IntEstado") <> 3 Then
            End
        End If

        Dim versionEjecutables As String
        Dim versionBD As String

        'se captura la version de los ejecutables y de la base de datos modelo
        versionEjecutables = Cl_Funciones.VersionApl(My.Application.Info, 0)
        versionBD = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False)

        If versionEjecutables <> versionBD Then
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico("La versión de los ejecutables es diferente a la base de datos, Favor valide los ejecutables e ingrese nuevamente")
            End
        End If

        TxtUsuarioActivo.Caption = String.Format("Usr:{0}  |", Cl_VariablesGlobales.Usuario.Usuario)
        TxtVersion.Caption = Cl_Funciones.VersionApl(My.Application.Info, 2)
        TxtFecha.Caption = Now
        BarraMenu.ApplicationCaption = Cl_VariablesGlobales.NombreAplicacion & " - " & Cl_VariablesGlobales.NombreVersion

        'Activar opciones del menu Ppal
        Versiones.ActivarMenuPpal(Me)
        Cl_Versiones.AgregarAccesosRapidosXUsuario(Me)
        Cl_Versiones.SetInformacionSistema(Me, True)
        BarraMenu.SelectedPage = Archivos
        'version
        'TxtConectado.Caption = String.Format("Conectado a:{0}  |", Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql) & " - Versión SQL: " & Cl_VariablesGlobales.InformacionSistema.VersionSql1 & " - " & Cl_VariablesGlobales.InformacionSistema.EdicionSql


        TxtEstacion.Caption = "Estación: " & Cl_VariablesGlobales.NombreEstacion

        'Parar barra de progreso e ingresar a la aplicación
        Cl_Funciones.PararBarraProgreso()

        Me.Visible = True
        Dim ChildForm As New Fondo
        ChildForm.ImagenEmpresa.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0)

        'Elegir imagen segun edicion
        Select Case Cl_VariablesGlobales.IdEdicion
            Case 1
                ChildForm.BackgroundImage = Global.HgiNetPos.My.Resources.FondoPOSbasic
            Case 2
                ChildForm.BackgroundImage = Global.HgiNetPos.My.Resources.FondoPOSestan
            Case 3
                ChildForm.BackgroundImage = Global.HgiNetPos.My.Resources.FondoPOSavan
        End Select

        ChildForm.MdiParent = Me
        ChildForm.Show()
        AddHandler AlertaInactividad.ButtonClick, AddressOf alertControl1_ButtonClick


        If Cl_VariablesGlobales.ModoControlSerial = 2 Then
            HACAMBIOCC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        End If
        'Ocultar barra de menus
        'If Cl_FuncionesBD.GetUsuarioGrafico(Cl_VariablesGlobales.Usuario.Usuario) = 1 Then
        'Me.BarraMenu.Minimized = True
        'End If
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Tiempo.Tick
        Cl_Versiones.ValidaTiempo(Tiempo)
        If Cl_VariablesGlobales.RecordarCitas = False Then
            Tiempo.Enabled = False
        End If
    End Sub
    Private Sub FrmPpal_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        'tiempoinactivo = 0
    End Sub
    Private Sub alertControl1_ButtonClick(ByVal sender As Object, ByVal e As AlertButtonClickEventArgs)
        If e.ButtonName = "alertButton1" Then
            End
        ElseIf e.ButtonName = "alertButton2" Then
            tiempoinactivo = 0
        End If
    End Sub
    Private Sub BtnSalir_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnSalir.ItemClick
        Cl_VariablesGlobales.FormaPpal.Close()
        'If Cl_VariablesGlobales.IngresoAplicacion Then
        '    Cl_Versiones.AgregarAccesosRapidosXUsuarioAlaBD(Me)
        '    Cl_Versiones.RegistrarSalidaAplicacion1()
        'End If
        'End
        'Global.System.Windows.Forms.Application.Exit()
        'End
    End Sub
    ''' <summary>
    ''' Ejecutar cualquier opción del menu ppal
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BarraMenu_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarraMenu.ItemClick
        Try
            Select Case e.Item.Name
                Case = "HaDisenoLocal", "MPtoVenta", "MPtoVentaTactil"
                    BarraMenu.Minimized = True
            End Select

            GeneralPos.EjecutarOpcion(e.Item.Name, Me)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub TxtUsuariosCon_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles TxtUsuariosCon.ItemClick
        Cl_Versiones.ActulizaPantalla()

        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
            Dim frm As New FrmDesconectarUsr(Cl_VariablesGlobales.Usuario.Usuario, 0)
            frm.ShowDialog()
        End If
    End Sub
End Class