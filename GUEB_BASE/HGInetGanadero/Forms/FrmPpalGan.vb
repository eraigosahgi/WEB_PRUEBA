Imports FworkHgi
Imports DevExpress.XtraBars.Alerter

Public Class FrmPpalGan
    Dim Versiones As New Cl_Versiones(Me)
    Public tiempoinactivo As Integer = 0

    Private Sub FrmPpal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_VariablesGlobales.FormaPpal = Me
        Me.Visible = False
        'Establer permisos y configurar perfil de usuario
        Cl_Funciones.IniciarBarrarProgreso("... Estableciendo configuración del usuario: " & Cl_VariablesGlobales.Usuario.Usuario & " ...", True, False)
        'Prarámetros de empresa y periodo

        'Cl_Versiones.IngresarOpciones()
        'Cl_Versiones.IngresarOpcionesXPerfil()
        'Cl_Versiones.IngresarOpcionesXUsuario()



        Dim Integridad As New Cl_FuncionesBD(Me)
        Integridad.RevisarDatos1()
        If Cl_FuncionesBD.GetRegistroCampoByte("IntEstado") <> 3 Then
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
                'ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminBasic
            Case 2
                'ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminEstan
            Case 3
                'ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminAvan
        End Select
        ChildForm.MdiParent = Me
        ChildForm.Show()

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

    Private Sub BtnSalir_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnSalir.ItemClick
        Cl_VariablesGlobales.FormaPpal.Close()
        'If Cl_VariablesGlobales.IngresoAplicacion Then
        '    Cl_Versiones.AgregarAccesosRapidosXUsuarioAlaBD(Me)
        '    Cl_Versiones.RegistrarSalidaAplicacion()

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
            Cl_GeneralGanadero.EjecutarOpcion(e.Item.Name, Me)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub


    Private Sub AlertaInactividad_ButtonClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.Alerter.AlertButtonClickEventArgs) Handles AlertaInactividad.ButtonClick
        'Volver a recordar la cita 
        If e.ButtonName = "alertButton1" Then
            'MsgBox(e.Info.Tag.ToString)
            e.AlertForm.Close()
            'No volver a recordar la cita
        ElseIf e.ButtonName = "alertButton2" Then
            Cl_FuncionesBD.SetNoRecordarCita1(CInt(e.Info.Tag))
            e.AlertForm.Close()
            tiempoinactivo = 0
        End If
    End Sub



    Private Sub PPedidos_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles PPedidos.ItemClick

    End Sub

    Public Sub New()

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
End Class