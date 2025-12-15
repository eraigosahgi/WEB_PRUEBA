Option Strict Off
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports VB = Microsoft.VisualBasic
Imports System.Xml
Imports System.Windows.Forms
Imports System.Data

Public Class FrmAsistente

    Public FuncionesBd As New Cl_FuncionesBD(Me)
    'Private Utilidad As Cl_Utilidad
    Dim ArchivoConfig As String
    Public dt As DataTable
    Public Lector As BindingSource

    Public StrRutaActualizacion As String
    Public StrRutaCopia As String
    Public StrRutaDatos As String
    Dim StrVersionDatos As String
    Dim StrVersionApl As String
    'Private CtrlForma As Cl_Utilidad
    Dim CopioArchivosIni As Boolean = False
    Dim CopioArchivosFin As Boolean = False
    Dim HizoBackupDatos As Boolean = False
    Dim HizoBackupModelo As Boolean = False
    Dim RestauroModelo As Boolean = False
    Dim InicioProceso As Boolean = False
    Dim CorrioUtilidad1 As Boolean = False
    Dim ModoPrueba As Boolean = False
    Dim ModoMensaje As Boolean = False
    Dim ModoCascada As Boolean = False
    Dim StrArchDatos As String
    Dim StrArchModelo As String
    Private cmd1 As Cl_EjecutarSQL
	Public Solo_Utilidad As Integer = 0

    Property LblItems As Object

     Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        Dim j As Integer
        Dim mensaje As String = ""


        For j = 0 To dt.Rows.Count - 1
            Cl_VariablesGlobales.ServidorSQL = dt.Rows(j)("Servidor")
            Cl_VariablesGlobales.BaseDatosSql = dt.Rows(j)("BaseDatos")
            Cl_VariablesGlobales.ModoAut = dt.Rows(j)("Autenticacion")
            Cl_VariablesGlobales.Compania = dt.Rows(j)("Compania")
            MostrarDatos()
            CopiarBase(dt.Rows(j)("Ruta"))
            If HizoBackupDatos = False Then
                mensaje = "No se pudo realizar la copia de seguridad  a la compañia " & dt.Rows(j)("Compania") & vbCrLf
                mensaje += "la cual tiene asignada la base de datos " & dt.Rows(j)("BaseDatos") & "." & vbCrLf
                mensaje += "Favor validar el inconveniente y repetir el proceso nuevamente." & vbCrLf
                Cl_FuncionesForms.MensajeCriticoOk(mensaje)
                Exit For
            End If
        Next
        Backup.AllowNext = HizoBackupDatos
        'Modificar proceso para que se haga el ciclo con las copias de las bases bd
        'copiarBase()
    End Sub

    Private Sub CopiarBase(ByVal Pstrarchivo As String)
        Dim Base As String = ""
        If Cl_Utilidad.ValidaBaseUtilidad(Base) = False Then
            If Cl_FuncionesForms.MensajeInterrogacion("La Base de Datos " & Base & " No Existe, ¿Desea Crearla?", False) = DialogResult.Yes Then
                Cl_FuncionesBD.Restaurar(TxtDatos.Text, RestaurarHgiArchivo1.TxtArchivo.Text, StrRutaDatos, True, True, 2)
            End If
            Exit Sub
        End If


        HizoBackupDatos = FuncionesBd.HacerCopia(Me, Cl_VariablesGlobales.BaseDatosSql, Pstrarchivo, False, True)


    End Sub

    Private Function CopiarModelo() As Boolean

        HizoBackupModelo = FuncionesBd.HacerCopia(Me, "ModeloNet", StrArchModelo, False, False)
        Return HizoBackupModelo

    End Function

    Private Sub Asistente_CancelClick(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Asistente.CancelClick
        Dim StrMensaje As String
        Dim RestModelo As Boolean
        Dim RestDatos As Boolean
        Try
            Select Case Asistente.SelectedPage.Name
                Case "Bienvenida"
                Case "RestaurarMod", "Backup"
                    If RestauroModelo Then
                        StrMensaje = "Proceso Cancelado" & vbCrLf
                        StrMensaje += "Se procedera a la restauración de la base de datos modelo Anterior" & vbCrLf
                        Cl_FuncionesForms.MensajeAdvertencia(StrMensaje)
                        RestModelo = Cl_FuncionesBD.Restaurar("ModeloNet", StrArchModelo, StrRutaCopia, False, True, 1)


                    End If
                Case "Proceso1"
					If Solo_Utilidad = 0
						StrMensaje = "Proceso Cancelado" & vbCrLf
						StrMensaje += "Se procedera a la restauración de la base de datos modelo Anterior" & vbCrLf
						If InicioProceso Then
							StrMensaje += "y de la base de datos del sistema" & vbCrLf

						End If
						Cl_FuncionesForms.MensajeAdvertencia(StrMensaje)
						RestModelo = Cl_FuncionesBD.Restaurar("ModeloNet", StrArchModelo, StrRutaCopia, False, True, 1)
						If InicioProceso Then
							Dim j As Integer
							Dim mensaje As String = ""
							For j = 0 To dt.Rows.Count - 1
								LblNombreCompaniaActualiza.Text = "Restaurando la base de datos de la compañia " & j + 1 & " de " & dt.Rows.Count
								Cl_VariablesGlobales.ServidorSQL = dt.Rows(j)("Servidor")
								Cl_VariablesGlobales.BaseDatosSql = dt.Rows(j)("BaseDatos")
								Cl_VariablesGlobales.ModoAut = dt.Rows(j)("Autenticacion")
								Cl_VariablesGlobales.Compania = dt.Rows(j)("Compania")
								MostrarDatos()
								RestDatos = Cl_FuncionesBD.Restaurar(Cl_VariablesGlobales.BaseDatosSql, dt.Rows(j)("Ruta"), StrRutaCopia, False, True, 1)
								If RestDatos = False Then
									mensaje = "No se pudo realizar la Restauracion de la compañia " & dt.Rows(j)("Compania") & vbCrLf
									mensaje += "la cual tiene asignada la base de datos " & dt.Rows(j)("BaseDatos") & "." & vbCrLf
									mensaje += "Favor validar el inconveniente y trealziar ." & vbCrLf
									Cl_FuncionesForms.MensajeCriticoOk(mensaje)
									Exit For
								End If
							Next

						End If
					Else
						StrMensaje = "Se procede a cerrar Asistente" & vbCrLf
						Cl_FuncionesForms.MensajeAdvertencia(StrMensaje)
					End If
                    
                Case Else
            End Select
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub




    Private Sub Asistente_NextClick(sender As Object, e As DevExpress.XtraWizard.WizardCommandButtonClickEventArgs) Handles Asistente.NextClick
        Select Case e.Page.Name
            Case "Bienvenida"

                If ActualizarArchivos("20232103") = True Then
                    Exit Sub
                End If

                Cl_Utilidad.CreaCampoCia("TblProgramas", "intNroCompanias", "int", 0, False, 1, False, 0)
                Cl_Utilidad.CreaCampoCia("TblProgramas", "intNroEmpresas", "int", 0, False, 1, False, 0)
                Cl_Utilidad.CreaCampoCia("TblCompanias", "IntCodLicencia", "int", 0, False, 1, False, 0)

                CopiarModelo()

                'CopiaArchivos.AllowNext = CopioArchivos
                If CopioArchivosIni = False Then
                    CopioArchivosIni = CopiarArchivosInicial()
                    'CopioArchivos = HizoBackupModelo1
                    'If CopioArchivos Then
                    'CopiaArchivos.Visible = False
                    'Else
                    'CopiaArchivos.Visible = True
                    'CopiaArchivos.AllowNext = CopioArchivos
                    'End If

                End If
                'CopiaArchivos.AllowNext = CopioArchivos
                RestaurarMod.AllowBack = False

            Case "Backup"
                'ActivaReasignarClaves(Cl_Utilidad.GetVersionModelo())

            Case "Proceso1"
                If CopioArchivosFin = False And Solo_Utilidad = 0 Then
                    CopioArchivosFin = CopiarArchivosFinal()
                    If CopioArchivosFin Then
                        CopiaArchivos1.Visible = False
                    Else
                        CopiaArchivos1.Visible = True
                        'CopiaArchivos1.AllowNext = CopioArchivosFin
                    End If

                End If
                CopiaArchivos1.AllowNext = CopioArchivosFin




        End Select
    End Sub



    Private Sub Asistente_SelectedPageChanged(sender As Object, e As DevExpress.XtraWizard.WizardPageChangedEventArgs) Handles Asistente.SelectedPageChanged
        CambiarModo(ModoPrueba)




    End Sub

    Private Sub TxtCompania_KeyDown(sender As Object, e As KeyEventArgs)

    End Sub

    Private Sub TxtCompania_TextChanged(sender As Object, e As EventArgs)
        MostrarDatos()
    End Sub
    Private Sub MostrarDatos()
        Try

            Cl_Utilidad.BolDatosDef = False
            Cl_Utilidad.BolDatosAgr = False
            Cl_Utilidad.Procesos = 0
            Cl_VariablesGlobales.BaseDatosModelo = "ModeloNet"
            StrVersionDatos = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False)
			If Solo_Utilidad = 0
				StrVersionApl = Cl_Funciones.VersionApl(My.Application.Info, 0)
			End If
            

            'BackupHgiArchivo.TxtArchivo.Text = StrRutaCopia & "\HgiNet-" & Cl_VariablesGlobales.BaseDatosSql & "-" & TxtCompania.Text & "-" & StrVersionDatos & ".Bak"
            'BackupHgiArchivo.TxtArchivo.Text = StrRutaCopia & "\HgiNet-" & Cl_VariablesGlobales.BaseDatosSql & "-" & TxtCompania.Text & ".Bak"
            'RestaurarHgiArchivo.TxtArchivo.Text = StrRutaDatos & "\ModeloNet.Bak"



            StrArchModelo = StrRutaCopia & "\ModeloNet.Bak"

            ''BackupHgiArchivo1.TxtArchivo.Text = StrRutaCopia & "\HgiNet-" & Cl_VariablesGlobales.BaseDatosSql & "-" & TxtCompania.Text & "_" & Date.Now.Date & "_" & Cl_FuncionesFecha.Hora2(Date.Now) & Cl_FuncionesFecha.minuto2(Date.Now) & ".bak"
            RestaurarHgiArchivo1.TxtArchivo.Text = StrRutaDatos & "\ModeloNet.Bak"
            ''StrArchDatos = BackupHgiArchivo1.TxtArchivo.Text
            HgiRuta.TxtArchivo.Text = "C:\HGInetERP\Datos"
            ''LblBaseDatos1.Text = Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql
            LblModelo1.Text = Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosModelo

            TxtServidorM.Text = Cl_VariablesGlobales.ServidorSQL
            TxtServidor.Text = Cl_VariablesGlobales.ServidorSQL
            TxtModelo.Text = Cl_VariablesGlobales.BaseDatosModelo
            TxtDatos.Text = Cl_VariablesGlobales.BaseDatosSql
            Try
                'RgAutenticacion.SelectedIndex = CInt(Cl_FuncionesBD.GetCompaniaString(TxtCompania.Text, "IntAutenticacion"))
            Catch ex As Exception
                'RgAutenticacion.SelectedIndex = 0
            End Try
            If ModoPrueba = False Then
                Backup.AllowNext = False

                Proceso1.AllowNext = False
            End If

        Catch ex As Exception

        End Try


    End Sub

    Private Sub FrmAsistente_DoubleClick(sender As Object, e As EventArgs) Handles Me.DoubleClick

    End Sub

    private Sub FrmAsistente_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.Control
            Case True
                Select Case e.KeyCode
                    Case Keys.F9
                        ModoCascada = Not (ModoCascada)
                        LblCascada.Visible = ModoCascada

                    Case Keys.F11
                        ModoMensaje = Not (ModoMensaje)
                        LblMensaje.Visible = ModoMensaje
                    Case Keys.U

                        ModoPrueba = Not (ModoPrueba)
                        LblPrueba.Visible = ModoPrueba
                        CambiarModo(ModoPrueba)
						If Solo_Utilidad = 1
							Proceso1.AllowBack = False
						End If
                End Select



        End Select
    End Sub


    Private Sub FrmAsistente_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim apl1 As ApplicationServices.AssemblyInfo
        apl1 = My.Application.Info
		If Solo_Utilidad = 0
			Me.Text = "Asistente de Actualización de Base de Datos HGInet " & Cl_Funciones.VersionApl(apl1, 2)
		Else
			Me.Text = "Asistente para el proceso de la Utilidad de Base de Datos HGInet "
		End If
        'Me.Text = ""
        ModoPrueba = False
        ModoMensaje = False
        ModoCascada = False
        Cl_FuncionesForms.CentrarForma(Me)
        Cl_Utilidad.Forma1 = Me

		'Solo muestre la vista para correr el proceso de utilidad
		If Solo_Utilidad = 1
			Backup.Visible = False
            RestaurarMod.Visible = False
            Proceso1.Visible = True
            CopiaArchivos1.Visible = False
            Terminar.AllowBack = False
			Me.Asistente.Pages(0).Visible = False
			Me.Asistente.Pages(1).Visible = False
			Me.Asistente.Pages(2).Visible = False
			Me.Asistente.Pages(3).Visible = True
			Proceso1.AllowBack = False
			'Me.Asistente.Pages.WizardControl.Pages.WizardControl.SelectedPage.Show
		Else

			ArchivoConfig = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.ArchivoDeRegistro, 1)
			If ArchivoConfig <> "Error" Then
				If Cl_FuncionesArchivos.ValidarArchivo(ArchivoConfig & Cl_VariablesGlobales.archivoDatosCia, False) Then
					Cl_VariablesGlobales.rutaBaseCompania = ArchivoConfig
				End If
			End If

			StrRutaActualizacion = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.ArchivoDeRegistro, 5)
			StrRutaCopia = Cl_FuncionesArchivos.GetCarpetaArchivo(StrRutaActualizacion) & "\Copias"
			StrRutaDatos = Cl_FuncionesArchivos.GetCarpetaArchivo(StrRutaActualizacion) & "\Datos"

			If Cl_FuncionesArchivos.ValidarCarpeta(StrRutaActualizacion, False, "") = False Then
				Cl_FuncionesArchivos.CreaCarpeta(StrRutaActualizacion)
			End If
			If Cl_FuncionesArchivos.ValidarCarpeta(StrRutaCopia, False, "") = False Then
				Cl_FuncionesArchivos.CreaCarpeta(StrRutaCopia)
			End If
			If Cl_FuncionesArchivos.ValidarCarpeta(StrRutaDatos, False, "") = False Then
				Cl_FuncionesArchivos.CreaCarpeta(StrRutaDatos)
			End If



			'  TxtServidor.Text = "Proyectos"
			'OptTipo(1).Value = True
			'If OptTipo(1).Value = True Then
			'   TxtModelo.Text = "ModeloSql"
			'End If



			'strbase = GstrArchivoDatos
			Cl_Utilidad.PwCiaCia(Cl_VariablesGlobales.PstrClaveCia)
			Cl_Utilidad.PwCiaCia("Null")

			FileClose(1)
			
		End If

        
        Bienvenida.IntroductionText = "Este Asistente lo guiará a travez del proceso de Actualización del software HGInet" & vbCrLf
        Bienvenida.IntroductionText += "Por Favor Cerciorese que ningún usuario este utilizando un Aplicativo HGInet" & vbCrLf
        Bienvenida.IntroductionText += "Si tiene alguna dificultad en el proceso por favor comuniquese con nuestro soporte técnico." & vbCrLf

        RestaurarMod.DescriptionText = "La base de Datos Modelo Contiene la estructura de datos necesaria para la presente actualización" & vbCrLf
        RestaurarMod.DescriptionText += "Por Favor Haga Click en Restaurar y espere el mensaje de Finalizacion, luego Haga click en siguiente" & vbCrLf

        Backup.DescriptionText = "Es necesario realizar una copia de seguridad de su base de datos" & vbCrLf
        Backup.DescriptionText += "Por Favor Haga Click en Hacer Copia y espere el mensaje de Finalización, luego Haga click en siguiente" & vbCrLf

        Proceso1.DescriptionText = "El sistema se encuentra preparado para realizar cambios de estructura a la base de datos" & vbCrLf
        Proceso1.DescriptionText += "Por Favor Haga Click en Proceso y espere el mensaje de Finalización, luego Haga click en siguiente" & vbCrLf

        Terminar.FinishText = "El Proceso a Finalizado Correctamente" & vbCrLf
        Terminar.FinishText += "Por Favor Haga Click en Finalizar y ejecute el HGInet para su sincronización " & vbCrLf
        Terminar.FinishText += "Muchas Gracias!!!" & vbCrLf
        Terminar.FinishText += "El Equipo HGInet" & vbCrLf




		If Solo_Utilidad = 0
			PropiedadesAplicacion()
		Else
			MostrarDatos()
			Proceso1.Show
		End If

       


        BtnAceptar.Focus()
    End Sub
    Public Sub PropiedadesAplicacion()
        Dim Sql As String = ""
        'Validar que el archivo de registro exita y leerlo
        If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, False) Then
            ArchivoConfig = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 1)
            If ArchivoConfig <> "Error" Then
                'Validar que exista el archivo
                If Cl_FuncionesArchivos.ValidarArchivo(ArchivoConfig & Cl_VariablesGlobales.archivoDatosCia, False) Then
                    Try
                        Cl_VariablesGlobales.rutaBaseCompania = ArchivoConfig
                        Dim cmd As New Cl_EjecutarSQL(2)

                        'Cargar compañias
                        Sql = "SELECT TblCompanias.StrIdCompania As Compania" & vbCrLf
                        Sql += ",TblCompanias.StrCompania As Nombre" & vbCrLf
                        Sql += ",TblCompanias.StrServidor As Servidor" & vbCrLf
                        Sql += ",TblCompanias.StrBaseDatos As BaseDatos" & vbCrLf
                        Sql += ",TblCompanias.intAutenticacion As Autenticacion" & vbCrLf
                        Sql += ",TblCompanias.StrNit as Nit" & vbCrLf
                        Sql += ", '" & StrRutaCopia & "\HgiNet-' +  TblCompanias.StrBaseDatos +'-' +  TblCompanias.StrIdCompania +'" & "_" & Date.Now.Date & "_" & Cl_FuncionesFecha.Hora2(Date.Now) & Cl_FuncionesFecha.minuto2(Date.Now) & ".bak' As Ruta " & vbCrLf
                        Sql += "From TblCompanias" & vbCrLf
                        Sql += "ORDER BY TblCompanias.StrIdCompania"
                        dt = cmd.SelectSqlOLEDB(Sql)

                        'Validar que hayan compañias registradas en el archivo de compañias
                        If dt.Rows.Count > 0 Then
                            Lector = New BindingSource
                            Lector.DataSource = dt

                            Cl_VariablesGlobales.ServidorSQL = dt.Rows(0)("Servidor")
                            Cl_VariablesGlobales.BaseDatosSql = dt.Rows(0)("BaseDatos")
                            Cl_VariablesGlobales.ModoAut = dt.Rows(0)("Autenticacion")
                            Cl_VariablesGlobales.Compania = dt.Rows(0)("Compania")
                            DgrCompanias.DataSource = dt
                            With DgrCompanias
                                .GridView1.Columns("Autenticacion").Visible = False
                                .GridView1.Columns("Nit").Visible = False
                                .GridView1.Columns("Ruta").Width = 400
                            End With

                            Dim StringConexAdo As String = Cl_EjecutarSQL.StringConeccionCia(Cl_VariablesGlobales.rutaBaseCompania)
                            MostrarDatos()
                        Else
                            If Cl_FuncionesForms.MensajeInterrogacion("No existen compañias registradas, Desea registrarlas ahora?", True) = DialogResult.Yes Then
                                Cl_FuncionesArchivos.AbrirArchivo(My.Application.Info.DirectoryPath & "\HgiRegistro.exe")
                                End
                            Else
                                End
                            End If
                        End If
                    Catch ex As Exception
                        Cl_FuncionesForms.MensajeError("Problemas con el archivo de configuración")
                        End
                    End Try
                Else
                    Cl_FuncionesForms.MensajeError("El archivo de base de datos: " & ArchivoConfig & " no existe")
                    End
                End If
            Else
                Cl_FuncionesForms.MensajeError("No se encuentra la Ruta de la base de Datos en el archivo de configuración: " & vbCrLf & My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro)
                End
            End If
        Else
            Cl_FuncionesForms.MensajeError("No se encuentra el archivo de configuración: " & vbCrLf & My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro)
            End
        End If
    End Sub


    Private Sub CmdRestaurar_Click(sender As Object, e As EventArgs) Handles CmdRestaurar.Click
        'If Cl_FuncionesBD.Restaurar("ModeloNet", RestaurarHgiArchivo.TxtArchivo.Text, "", True, True) Then
        'RestaurarMod.AllowNext = True
        'End If

        RestauroModelo = Cl_FuncionesBD.Restaurar("ModeloNet", RestaurarHgiArchivo1.TxtArchivo.Text, HgiRuta.TxtArchivo.Text, ChkMover.Checked, ChkReemplazar.Checked, 1)
        RestaurarMod.AllowNext = RestauroModelo
    End Sub

    Private Sub CmdProceso_Click(sender As Object, e As EventArgs) Handles CmdProceso.Click
        Dim versionEjecutables As String
        Dim versionBDModelo As String

        'se captura la version de los ejecutables y de la base de datos modelo
        versionEjecutables = Cl_Funciones.VersionApl(My.Application.Info, 3)
        Cl_VariablesGlobales.ServidorModelo = TxtServidorM.Text
        Cl_VariablesGlobales.ModoAutModelo = 1
        versionBDModelo = Cl_Utilidad.GetVersionModelo()


        'se compara si estas versiones son diferentes para que no realice el proceso de actualizacion.
		'****se comenta validacion por el cambio de actualizacion a migraciones, siempre que se actualice la base de datos queda 20232 para que el nuevo proceso cargue los cambios
        'If versionEjecutables <> versionBDModelo Then
        '    Cl_FuncionesForms.MensajeCritico("Las versión de la actualización es diferente a la base de datos modelo, Favor valide el proceso y ejecute nuevamente el instalador.")
        '    CmdProceso.Enabled = False
        '    Proceso1.AllowBack = CmdProceso.Enabled
        '    Proceso1.AllowNext = CmdProceso.Enabled
        '    Proceso1.AllowCancel = True
        '    Exit Sub
        'End If

		'Se valida si la utilidad se corre por el proceso de Actualizacion o por el de restaurar: 0 - Actualizacion, 1 - Restaurar
		Dim mensaje As String = ""
		If Solo_Utilidad = 0
			Dim j As Integer
			For j = 0 To dt.Rows.Count - 1
				LblNombreCompaniaActualiza.Text = "Actualizando compañia " & j + 1 & " de " & dt.Rows.Count & "  Bd: " & dt.Rows(j)("BaseDatos")
				Cl_VariablesGlobales.ServidorSQL = dt.Rows(j)("Servidor")
				Cl_VariablesGlobales.BaseDatosSql = dt.Rows(j)("BaseDatos")
				Cl_VariablesGlobales.ModoAut = dt.Rows(j)("Autenticacion")
				Cl_VariablesGlobales.Compania = dt.Rows(j)("Compania")
				Cl_VariablesGlobales.IdNitEmpresa = dt.Rows(j)("Nit")
				MostrarDatos()
				'Se obtiene el estado de la BD
				Dim estado As Integer = Cl_FuncionesBD.GetRegistroCampoByte("IntEstado")
				'Se agrega Validacion para Bd que estan actualizadas de otras versiones
				If (estado <> 1) Or (estado = 1 And StrVersionApl <> StrVersionDatos) Then
					'se coloca la bd en modo unico usuario
					Cl_Utilidad.PonerModoUnicoUsuario()
					Threading.Thread.Sleep(9000)
					'se coloca la bd en multi usuario
					Cl_Utilidad.PonerModoMultiUsuario()

					InicarProcesoUtilidad()
					If CorrioUtilidad1 = False Then
						mensaje = "No se pudo realizar la actualizacion a la compañia " & dt.Rows(j)("Compania") & vbCrLf
						mensaje += "la cual tiene asignada la base de datos " & dt.Rows(j)("BaseDatos") & "." & vbCrLf
						mensaje += "Favor validar el inconveniente y repetir el proceso nuevamente." & vbCrLf
						Cl_FuncionesForms.MensajeCriticoOk(mensaje)

						Exit For
					End If
				End If
				'se coloca la bd en multi usuario
				'Cl_Utilidad.PonerModoMultiUsuario()
			Next
		Else
			InicarProcesoUtilidad()
			If CorrioUtilidad1 = False Then
				mensaje = "No se pudo realizar el proceso de utilidad en la base de datos " & Cl_VariablesGlobales.BaseDatosSql & vbCrLf
				mensaje += "Favor validar el inconveniente y repetir el proceso nuevamente." & vbCrLf
				Cl_FuncionesForms.MensajeCriticoOk(mensaje)

			End If
		End If


        Cl_FuncionesForms.MensajeSatisfactorio(Cl_VariablesGlobales.BarraProgresoMensaje1)

        'Asistente.Enabled = True
        Proceso1.AllowNext = CorrioUtilidad1
        Proceso1.AllowBack = CmdProceso.Enabled
        Proceso1.AllowCancel = CmdProceso.Enabled

    End Sub
    Private Sub InicarProcesoUtilidad()
        Dim Base As String = ""
        Dim PProcesoInicial As Boolean = True

        Cl_Utilidad.BolProceso = False
        Timer1.Interval = 1000
        Timer1.Start()
        CmdProceso.Enabled = False
        Proceso1.AllowBack = False
        Proceso1.AllowNext = False
        Proceso1.AllowCancel = False
        If Cl_Utilidad.ValidaBaseUtilidad(Base) = False Then
            If Cl_FuncionesForms.MensajeInterrogacion("La Base de Datos " & Base & " No Existe, ¿Desea Crearla?", False) = DialogResult.Yes Then
                Cl_FuncionesBD.Restaurar(TxtDatos.Text, RestaurarHgiArchivo1.TxtArchivo.Text, StrRutaDatos, True, True, 2)
            End If
            CmdProceso.Enabled = True
            Proceso1.AllowBack = CmdProceso.Enabled
            Proceso1.AllowNext = CmdProceso.Enabled
            Proceso1.AllowCancel = CmdProceso.Enabled
            Exit Sub
        End If



        If Cl_Utilidad.PreparaProceso(1) = False Then
            CmdProceso.Enabled = True
            Proceso1.AllowBack = CmdProceso.Enabled
            Proceso1.AllowNext = CmdProceso.Enabled
            Proceso1.AllowCancel = CmdProceso.Enabled
            Exit Sub
        End If
        If Cl_Utilidad.Procesos = 0 Then
            Cl_Utilidad.HoraI = Date.Now
            If Cl_Utilidad.PreparaProceso(1) = False Then
                CmdProceso.Enabled = True
                Proceso1.AllowBack = CmdProceso.Enabled
                Proceso1.AllowNext = CmdProceso.Enabled
                Proceso1.AllowCancel = CmdProceso.Enabled
                Exit Sub
            End If


            Cl_Utilidad.Version = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", True)
            Cl_FuncionesBD.SetRegistroCampoInteger("IntEstado", 0)


            Cl_FuncionesBD.SetParametroCiaCampoByte1("IntValAud", 0)

            End If




            While Cl_Utilidad.BolProceso = False
            If Cl_Utilidad.PreparaProceso(1) = False Then
                CmdProceso.Enabled = True
                Proceso1.AllowNext = CmdProceso.Enabled
                Proceso1.AllowBack = CmdProceso.Enabled
                Proceso1.AllowCancel = CmdProceso.Enabled
                'Asistente.Enabled = True
                Exit Sub

            End If

            Try
                LblCiclo1.Text = "Ciclo: " & Cl_Utilidad.Procesos
            Catch ex As Exception

            End Try
            'CorrioUtilidad = Cl_Utilidad.ProcesoDb(CByte(ModoCascada), Me.LstProcesos)
            InicioProceso = True
            CorrioUtilidad1 = Cl_Utilidad.ProcesoDb(ModoCascada, Me.LstProcesos1, PProcesoInicial)
            If ModoMensaje = True Then
                Cl_Utilidad.BolProceso = True
            End If
        End While
        CmdProceso.Enabled = True


    End Sub
    Private Sub LstTabla_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles LstProcesos1.DoubleClick
        'Cl_FuncionesForms.MensajeInformativo(LstProcesos.SelectedItems.Item(0).SubItems(5).Text)
        Cl_FuncionesForms.MensajeError(LstProcesos1.SelectedItems.Item(0).SubItems(5).Text)

    End Sub
    Private Sub LstTablas_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles LstProcesos1.KeyDown
        Dim KeyCode As Short = eventArgs.KeyCode
        Dim Shift As Short = eventArgs.KeyData \ &H10000
        Try

            With LstProcesos1




                If KeyCode = System.Windows.Forms.Keys.Delete And Shift = 1 Then
                    If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar El campo " & .FocusedItem.Text & "." & .FocusedItem.SubItems.Item(1).Text, False) = DialogResult.Yes Then
                        If Cl_Utilidad.EliminaCampo(.FocusedItem.Text, .FocusedItem.SubItems.Item(1).Text) = True Then
                            .Items.RemoveAt((.FocusedItem.Index))
                        End If
                    End If
                End If
                If KeyCode = System.Windows.Forms.Keys.Delete And Shift = 0 Then
                    If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar La tabla " & .FocusedItem.Text, False) = DialogResult.Yes Then
                        If Cl_Utilidad.BorraTabla(.FocusedItem.Text) = True Then
                            .Items.RemoveAt((.FocusedItem.Index))
                        End If
                    End If
                    'KeyCode = Nothing
                End If
                If KeyCode = System.Windows.Forms.Keys.F9 And Shift = 1 Then
                    Cl_Utilidad.QuitarDefaultTabla(.FocusedItem.Text)
                    MsgBox("Default Eliminados para la tabla " & .FocusedItem.Text)
                End If

                If KeyCode = System.Windows.Forms.Keys.Insert And Shift = 1 Then
                    'Call QuitarDefaultTabla(.FocusedItem.Text, CStr(0), 1)
                    'Call QuitarDefaultTabla(.FocusedItem.Text, CStr(0), 1)
                    Cl_Utilidad.ActualizaCampoDefault(.FocusedItem.Text, .FocusedItem.SubItems.Item(1).Text, 0)

                    'MsgBox("Actualizado campo a cero " & .FocusedItem.Text & "." & .FocusedItem.SubItems.Item(1).Text)
                End If

                If KeyCode = System.Windows.Forms.Keys.F10 Then
                    Cl_FuncionesForms.MensajeSatisfactorio(CStr(Cl_FuncionesBD.RegistrosTabla(.FocusedItem.Text)))
                End If
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim hora As TimeSpan
        Cl_Utilidad.HoraF = Date.Now

        hora = Cl_Utilidad.HoraF.Subtract(Cl_Utilidad.HoraI)
        'LblHora.Text = Format(hora, "{h:mm:tt}")
        LblHora.Text = VB.Left(hora.ToString, 8)




        'LblCiclo.Text = Date.Now & " Ciclo " & Procesos
        'LblCiclo.Text = Timer1.GetLifetimeService.ToString & " Ciclo " & Procesos
        'Dim total As Double
        'Dim Segundos As Integer
        'Tiempo += 1


        'If tiempo > 60 Then
        '    total = tiempo \ 60
        '    Segundos = tiempo Mod 60
        '    If tiempo > 120 Then
        '        LblTiempo.Text = total & " minutos - " & Segundos & " segundos"
        '    Else
        '        LblTiempo.Text = total & " minuto - " & Segundos & " segundos"
        '    End If

        'Else
        '    LblTiempo.Text = tiempo & " segundos"
        'End If
    End Sub

    Public Sub New()

        ' Llamada necesaria para el diseñador.
        InitializeComponent()
        'CtrlForma = New Cl_Utilidad(Me)

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub CmdCopia_Click(sender As Object, e As EventArgs) Handles CmdCopia.Click
        CopiarArchivosFinal()
    End Sub
    Private Function CopiarArchivosInicial() As Boolean
        Dim Copio As Boolean
        Copio = True
        LstArchivos.Items.Clear()
        Cl_Funciones.IniciarBarrarProgreso("Preparando Proceso", True, False)



        If Cl_Utilidad.CopiarArchivo("\ModeloNet.Bak", 2) = False Then
            Copio = False
        End If
        Cl_Funciones.PararBarraProgreso()
        If Copio = False Then
            Cl_FuncionesForms.MensajeCritico("No Se pudo copiar El archivo de base de datos modelo")

        End If
        Return Copio



    End Function
    Private Function CopiarArchivosFinal(Optional ByRef Nom_archivo As String = "") As Boolean
        Dim Copio As Boolean
        Copio = True
        LstArchivos.Items.Clear()
        Cl_Funciones.IniciarBarrarProgreso("Generando Archivos de Actualización HGInet ERP", True, False)


        If Cl_Utilidad.CopiarArchivo("\FworkHgi.Dll", 1) = False Then
            Copio = False
			Nom_archivo ="FworkHgi"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiLibrerias.Dll", 1) = False Then
            Copio = False
			Nom_archivo ="HgiLibrerias"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGInetFormularios.Dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetFormularios"
        End If
        If Cl_Utilidad.CopiarArchivo("\LibreriaValidacionesHGInet.Dll", 1) = False Then
            Copio = False
			Nom_archivo ="LibreriaValidacionesHGInet"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetAdministrativo.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetAdministrativo"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetContable.exe.config", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetContable.exe.config"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetContable.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetContable"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetNomina.exe.config", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetNomina.exe.config"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetNomina.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetNomina"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetPos.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetPos"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiActualizacion.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiActualizacion"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiRegistro.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiRegistro"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiRestaurar.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiRestaurar"
        End If
        If Cl_Utilidad.CopiarArchivo("\LibreriaGlobalHGInet.dll", 1) = False Then
            Copio = False
			Nom_archivo ="LibreriaGlobalHGInet"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGInetControladores.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetControladores"
        End If
        If Cl_Utilidad.CopiarArchivo("\ConexionDatosHGInet.dll", 1) = False Then
            Copio = False
			Nom_archivo ="ConexionDatosHGInet"
        End If
        If Cl_Utilidad.CopiarArchivo("\FworkHgi.dll.config", 1) = False Then
            Copio = False
			Nom_archivo ="FworkHgi"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGInetFormularios.dll.config", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetFormularios"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetAdministrativo.exe.config", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetAdministrativo.exe.config"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGInetControladores.dll.config", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetControladores"
        End If

        If Cl_Utilidad.CopiarArchivo("\HGInetFeAPI.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetFeAPI"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiNetBiometria.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HgiNetBiometria"
        End If
        If Cl_Utilidad.CopiarArchivo("\GEN_FONT.dll", 1) = False Then
            Copio = False
			Nom_archivo ="GEN_FONT"
        End If
        If Cl_Utilidad.CopiarArchivo("\GEN_FONT64.dll", 1) = False Then
            Copio = False
			Nom_archivo ="GEN_FONT64"
        End If
        If Cl_Utilidad.CopiarArchivo("\SBPCCOMM.dll", 1) = False Then
            Copio = False
			Nom_archivo ="SBPCCOMM"
        End If
        If Cl_Utilidad.CopiarArchivo("\SBPCCOMM64.dll", 1) = False Then
            Copio = False
			Nom_archivo ="SBPCCOMM64"
        End If
        If Cl_Utilidad.CopiarArchivo("\SBXPCDLL.dll", 1) = False Then
            Copio = False
			Nom_archivo ="SBXPCDLL"
        End If
        If Cl_Utilidad.CopiarArchivo("\SBXPCDLL64.dll", 1) = False Then
            Copio = False
			Nom_archivo ="SBXPCDLL64"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGIBiometricoF500.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGIBiometricoF500"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGInetEmailServicios.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetEmailServicios"
        End If
        If Cl_Utilidad.CopiarArchivo("\Newtonsoft.Json.dll", 1) = False Then
            Copio = False
			Nom_archivo ="Newtonsoft"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGIFe.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGIFe"
        End If
        If Cl_Utilidad.CopiarArchivo("\HGIDataMigraciones.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGIDataMigraciones"
        End If
        If Cl_Utilidad.CopiarArchivo("\HgiAlertaActualizacion.Exe", 1) = False Then
            Copio = False
			Nom_archivo ="HgiAlertaActualizacion"
        End If
		If Cl_Utilidad.CopiarArchivo("\HGICtrlUtilidades.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGICtrlUtilidades"
        End If
		If Cl_Utilidad.CopiarArchivo("\HGInetConvertirXMLUBL.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetConvertirXMLUBL"
        End If
		If Cl_Utilidad.CopiarArchivo("\HGInetMiFacturaElectonicaData.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetMiFacturaElectonicaData"
        End If
		If Cl_Utilidad.CopiarArchivo("\HGInetUBLv2_1.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HGInetUBLv2_1"
        End If
		If Cl_Utilidad.CopiarArchivo("\HgiCrmPuntos.dll", 1) = False Then
            Copio = False
			Nom_archivo ="HgiCrmPuntos"
        End If
		If Cl_Utilidad.CopiarArchivo("\Renci.SshNet.dll", 1) = False Then
            Copio = False
			Nom_archivo ="Renci.SshNet"
        End If
        Cl_Funciones.PararBarraProgreso()
        Return Copio



    End Function


    Private Sub LstArchivos_DoubleClick(sender As Object, e As EventArgs) Handles LstArchivos.DoubleClick
        Cl_FuncionesForms.MensajeError(LstArchivos.SelectedItems.Item(0).SubItems(2).Text)
    End Sub



    Private Sub CambiarModo(PModoPrueba As Boolean)
        
		If Solo_Utilidad = 0
			Bienvenida.AllowNext = True
			'CopiaArchivos.AllowNext = CopioArchivos
			Backup.AllowNext = HizoBackupDatos
			RestaurarMod.AllowNext = RestauroModelo
			Proceso1.AllowNext = CorrioUtilidad1
		
		Else
			RestaurarMod.AllowNext = True
			Proceso1.AllowBack = False
		End If
		

        If PModoPrueba Then
            Bienvenida.AllowNext = True
            'CopiaArchivos.AllowNext = True
            Backup.AllowNext = True
            RestaurarMod.AllowNext = True
            Proceso1.AllowNext = True
        End If
        TxtServidorM.Visible = PModoPrueba
        TxtModelo.Visible = PModoPrueba
        TxtServidor.Visible = PModoPrueba
        TxtDatos.Visible = PModoPrueba

    End Sub

    Private Function Procesos() As Integer
        Throw New NotImplementedException
    End Function

    Private Sub ChkMover_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkMover.CheckedChanged
        HgiRuta.Enabled = ChkMover.Checked
    End Sub

    Private Function ActualizarArchivos(ByVal version As String)
        Try
            Cl_VariablesGlobales.BaseDatosSql = dt.Rows(0)("BaseDatos")

			Dim version_bd As String = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", True)

			If version_bd = "2023210" Or version_bd = "2023212" Or version_bd = "2023211"
				version_bd = "20232101"
			End If

            If version_bd >= version Then
                Backup.Visible = False
                RestaurarMod.Visible = False
                Proceso1.Visible = False
                CopiaArchivos1.Visible = False
                Terminar.AllowBack = False
				Dim nom_archivo As String = String.Empty
				If CopiarArchivosFinal(nom_archivo) = False Then
					Cl_FuncionesForms.MensajeCritico("No se pudo copiar los archivos en la carpeta de Actualizacion, el siguiente archivo " & nom_archivo & " presentó inconsistencias al momento de copiarlo, por favor termine el proceso, valide permisos en la carpeta de actualización y ejecute de nuevo este proceso.")
					'Return False
				End If
				
				'720839 - Si no existe la BDAU la crea
				Cl_VariablesGlobales.BaseDatosAU = Cl_VariablesGlobales.BaseDatosSql & "AU.Dbo.SysAudit"
				'se crea la base de datos auditoria
				Cl_FuncionesBD.CrearBdAuditoria(Cl_VariablesGlobales.BaseDatosSql)

                Return True
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Return False
    End Function
End Class