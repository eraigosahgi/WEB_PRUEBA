Imports DevExpress.Utils
Imports FworkHgi
'Imports DevExpress.XtraBars.Alerter


Public Class FrmPpalAdmin
	Dim Versiones As New Cl_Versiones(Me)
	Dim GeneralAdministrativo As New Cl_GeneralAdministrativo(Me)
	Public tiempoinactivo As Integer = 0

	Private Sub FrmPpalAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
		'If Cl_Versiones.RegistrarSalidaAplicacion() = False Then
		'e.Cancel = True
		'End If

	End Sub



	Private Sub FrmPpal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_VariablesGlobales.FormaPpal = Me
		Me.Visible = False

		'Cl_VariablesGlobales.objfrmClave.Dispose()
		'Cl_VariablesGlobales.objfrmClave.Close()


		ATerParametro1.Caption = Cl_VariablesGlobales.TerParametro1
		ATerParametro2.Caption = Cl_VariablesGlobales.TerParametro2
		ATerParametro3.Caption = Cl_VariablesGlobales.TerParametro3
		ATerParametro4.Caption = Cl_VariablesGlobales.TerParametro4
		ATerParametro5.Caption = Cl_VariablesGlobales.TerParametro5
		AProdParametro1.Caption = Cl_VariablesGlobales.ProdParametro1
		AProdParametro2.Caption = Cl_VariablesGlobales.ProdParametro2
		AProdParametro3.Caption = Cl_VariablesGlobales.ProdParametro3
		AProdParametro4.Caption = Cl_VariablesGlobales.ProdParametro4
		AProdParametro5.Caption = Cl_VariablesGlobales.ProdParametro5
		AProdParametro6.Caption = Cl_VariablesGlobales.ProdParametro6
		ADocParametro1.Caption = Cl_VariablesGlobales.DocParametro1
		ACrmParametro1.Caption = Cl_VariablesGlobales.CRMParametro1
		ACrmParametro2.Caption = Cl_VariablesGlobales.CRMParametro2
		ACrmParametro3.Caption = Cl_VariablesGlobales.CRMParametro3
		ACrmParametro4.Caption = Cl_VariablesGlobales.CRMParametro4
		'Establer permisos y configurar perfil de usuario
		Cl_Funciones.IniciarBarrarProgreso("... Estableciendo configuración del usuario: " & Cl_VariablesGlobales.Usuario.Usuario & " ...", True, False)

		Versiones.MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)
		Dim Integridad As New Cl_FuncionesBD(Me)
		Dim Estado As Byte
		Integridad.RevisarDatos1()
		Estado = Cl_FuncionesBD.GetRegistroCampoByte("IntEstado")
		If Estado <> 3 Then
			End
		End If

		Dim versionEjecutables As String
		Dim versionBD As String
		'se captura la version de los ejecutables y de la base de datos modelo
		versionEjecutables = Cl_Funciones.VersionApl(My.Application.Info, 0)
		versionBD = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False)

		If versionEjecutables <> versionBD Then
			'se para barra de proceso en el caso que la version no sean igual
			Cl_Funciones.PararBarraProgreso()
			'se muestra mensaje indicando que las versiones no son iguales y no continua el proceso
			Cl_FuncionesForms.MensajeCritico("La versión de los ejecutables es diferente a la base de datos, Favor valide los Archivos e ingrese nuevamente")
			End
		End If


		TxtUsuarioActivo.Caption = String.Format("Usr:{0}  |", Cl_VariablesGlobales.Usuario.Usuario)
		TxtVersion.Caption = Cl_Funciones.VersionApl(My.Application.Info, 2)
		TxtFecha.Caption = Now
		BarraMenu.ApplicationCaption = Cl_VariablesGlobales.NombreAplicacion & " - " & Cl_VariablesGlobales.NombreVersion

		'Activar opciones del menu Ppal
		Versiones.ActivarMenuPpal(Me)
		'Me.Visible = True
		'Me.ActivateMdiChild(Me)
		Cl_Versiones.AgregarAccesosRapidosXUsuario(Me)
		Cl_Versiones.SetInformacionSistema(Me, True)
		BarraMenu.SelectedPage = Archivos
		'version
		'TxtConectado.Caption = String.Format("Conectado a:{0}  |", Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql) & " - Versión SQL: " & Cl_VariablesGlobales.InformacionSistema.VersionSql1 & " - " & Cl_VariablesGlobales.InformacionSistema.EdicionSql


		TxtEstacion.Caption = "Estación: " & Cl_VariablesGlobales.NombreEstacion

		'Parar barra de progreso e ingresar a la aplicación
		Cl_Funciones.PararBarraProgreso()

		Me.Visible = True
		Me.Focus()
		Dim ChildForm As New FrmFondo
		ChildForm.ImagenEmpresa.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0)

		'Elegir imagen segun edicion
		Select Case Cl_VariablesGlobales.IdEdicion
			Case -1
				ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminFactura
			Case 1, 0
				ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminBasic
			Case 2
				ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminEstan
			Case 3
				ChildForm.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.FondoAdminAvan
		End Select
		'FuncionesHardware.AbrirPuertoSerial()
		ChildForm.MdiParent = Me
		ChildForm.Show()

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

	Private Sub BtnSalir_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnSalir.ItemClick
		Cl_VariablesGlobales.FormaPpal.Close()

	End Sub
	''' <summary>
	''' Ejecutar cualquier opción del menu ppal
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub BarraMenu_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarraMenu.ItemClick
		Try
			GeneralAdministrativo.EjecutarOpcion(e.Item.Name, Me)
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

	Private Sub TxtUsuariosCon_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles TxtUsuariosCon.ItemClick
		Cl_Versiones.ActulizaPantalla()

		If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
			Dim frm As New FrmDesconectarUsr(Cl_VariablesGlobales.Usuario.Usuario, 0)
			frm.ShowDialog()
		End If
	End Sub

	Public Sub TraerFondoAlFrente()
		For Each Formulario As Form In My.Application.OpenForms
			Dim s = Formulario.Name
			If Formulario.Name = "FrmFondo" Then
				Formulario.Focus()
			End If
		Next
	End Sub

	Private Sub TxtEstacion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles TxtEstacion.ItemClick
		TraerFondoAlFrente()
	End Sub
End Class