Imports FworkHgi
Imports DevExpress.XtraBars.Alerter

Public Class FrmPpalNomina
    Dim Versiones As New Cl_Versiones(Me)
    Dim GeneralNomina As New Ctrl_GeneralNomina(Me)
    Public tiempoinactivo As Integer = 0

    Private Sub FrmPpal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_VariablesGlobales.FormaPpal = Me
        Me.Visible = False

        'Establevr permisos y configurar perfil de usuario
        Cl_Funciones.IniciarBarrarProgreso("... Estableciendo configuración del usuario: " & Cl_VariablesGlobales.Usuario.Usuario & " ...", True, False)
        'Prarámetros de empresa y periodo
        'Cl_Versiones.IngresarOpciones()
        'Cl_Versiones.IngresarOpcionesXPerfil()
        'Cl_Versiones.IngresarOpcionesXUsuario()
        'Cl_Versiones.IngresarUsuariosXPerfil()

        'Verificar integridad de la base de datos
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
            'Parar barra de progreso
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico("La versión de los ejecutables es diferente a la base de datos, Favor valide los ejecutables e ingrese nuevamente")
            End
        End If

        'Setear empresa y Periodo
        'CL_FuncionesNomina.MostrarEmpresaYPeriodo()
        Versiones.MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)
        'Activar opciones del menu Ppal
        Cl_Versiones.SetInformacionSistema(Me, True)
        Versiones.ActivarMenuPpal(Me)
        Cl_Versiones.AgregarAccesosRapidosXUsuario(Me)
        BarraMenu.SelectedPage = Archivos

        'Parar barra de progreso e ingresar a la aplicación
        Cl_Funciones.PararBarraProgreso()

        Me.Visible = True
        Dim ChildForm As New Fondo
        ChildForm.ImagenEmpresa.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0)

        'Elegir imagen segun edicion
        Select Case Cl_VariablesGlobales.IdEdicion
            Case 1
                ChildForm.BackgroundImage = Global.HgiNetNomina.My.Resources.FondoNomiBasic
            Case 2
                ChildForm.BackgroundImage = Global.HgiNetNomina.My.Resources.FondoNomiEstan
            Case 3
                ChildForm.BackgroundImage = Global.HgiNetNomina.My.Resources.FondoNomiAvan
        End Select
        Periodo.Width = 350
        ChildForm.MdiParent = Me
        ChildForm.Show()
        AddHandler AlertaInactividad.ButtonClick, AddressOf alertControl1_ButtonClick

        If Cl_VariablesGlobales.ModoControlSerial = 2 Then
            HCambioCC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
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
        'Cl_Versiones.AgregarAccesosRapidosXUsuarioAlaBD(Me)
        'Cl_Versiones.RegistrarSalidaAplicacion()
        'End If


        'Application.Exit()

        'End
    End Sub
    ''' <summary>
    ''' Ejecutar cualquier opción del menu ppal
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BarraMenu_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarraMenu.ItemClick
        GeneralNomina.EjecutarOpcion(e.Item.Name, Me)
    End Sub
    Public Shared Sub ActualizaVariables()
        Cl_VariablesGlobalesNomina.GintSalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSalarioMinimo")
        Cl_VariablesGlobalesNomina.gIntMes = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntMes")
    End Sub

    Private Sub TxtUsuariosCon_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles TxtUsuariosCon.ItemClick
        Cl_Versiones.ActulizaPantalla()

        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
            Dim frm As New FrmDesconectarUsr(Cl_VariablesGlobales.Usuario.Usuario, 0)
            frm.ShowDialog()
        End If
    End Sub
End Class