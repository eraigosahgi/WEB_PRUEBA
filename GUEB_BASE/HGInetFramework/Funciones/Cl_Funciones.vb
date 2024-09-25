Option Explicit On
Imports HGInetFormularios
Imports System.Threading
Imports System.Data
Imports System.Data.SqlClient
Imports System.Management
Imports System.IO
Imports LibreriaGlobalHGInet.Peticiones
Imports HgiCrmPuntos.Enumerables
Imports LibreriaGlobalHGInet.General
Imports Newtonsoft.Json
Imports LibreriaGlobalHGInet
Imports System.Net
Imports System.Linq
Imports LibreriaGlobalHGInet.Funciones
Imports System.IO.Compression
Imports LibreriaGlobalHGInet.RegistroLog
Imports LibreriaGlobalHGInet.ObjetosComunes.PagosEnLinea
Imports System.Text.RegularExpressions

''' <summary>
''' Funciones generales de las apliaciones
''' </summary>
''' <remarks></remarks>
''' 
Public Class Cl_Funciones
	Dim Forma As Form
	Dim FuncionesBd As Cl_FuncionesBD
	Dim FuncionesForms As Cl_FuncionesForms


	''' <summary>
	''' Obtiene usuario de Windows
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Usuario Windows</returns>
	''' <remarks>
	''' ??? Por:Juan Carlos Cardona
	''' ??? Fecha:16/03/2009
	''' </remarks>
	Public Shared Function UsuarioWindows() As String
		UsuarioWindows = System.Environment.UserName
	End Function

	''' <summary>
	''' ??? Obtiene clave soporte
	''' </summary>
	''' <param name="Aplicacion">Aplicación</param>
	''' <relation>Utilidades</relation>
	''' <returns>Clave Soporte</returns>
	''' <remarks><see>
	'''    Cl_FuncionesFecha.Dia
	''' </see></remarks>
	Public Shared Function ClaveSoporte(ByVal Aplicacion As Byte) As String
		Dim apl As ApplicationServices.AssemblyInfo
		apl = My.Application.Info
		ClaveSoporte = "HGI" & (apl.Version.Minor + apl.Version.Revision) * Weekday(Today) & Cl_FuncionesFecha.Dia(Today) & apl.Version.Major
		'My.Application.SaveMySettingsOnExit = True


	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Aplicacion"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ClaveEstaciones(ByVal Aplicacion As ApplicationServices.AssemblyInfo) As String
		ClaveEstaciones = "HGI" & (Aplicacion.Version.Minor + Aplicacion.Version.Revision) * Weekday(Today) & Cl_FuncionesFecha.Dia(Today) & Aplicacion.Version.Major & 8
	End Function

	''' <summary>
	''' Obtiene la versión de la aplicación
	''' </summary>
	''' <param name="Aplicacion">Aplicación</param>
	''' <param name="PTipo">0-Solo Numeros, 1-Numeros y puntos, 2-Completa</param>
	''' <relation>Utilidades</relation>
	''' <returns>Versión aplicación</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Function VersionApl(ByVal Aplicacion As ApplicationServices.AssemblyInfo, ByVal PTipo As Byte) As String
		Dim Version As String = ""

		Select Case PTipo
			Case 0
				'Version = Cl_VariablesGlobales.AnoVersion & Aplicacion.Version.Major & Aplicacion.Version.Minor & Aplicacion.Version.Build & Aplicacion.Version.Revision
				Version = Aplicacion.Version.Major & Aplicacion.Version.Minor & Aplicacion.Version.Build & "0" & Aplicacion.Version.Revision
				'Se agrega validacion para Revisiones mayores a 9 no agregue el cero, por cambio en dll de migracion
				If Aplicacion.Version.Revision > 9 Then
					Version = Aplicacion.Version.Major & Aplicacion.Version.Minor & Aplicacion.Version.Build & Aplicacion.Version.Revision
				End If

			Case 1
				'Version = Cl_VariablesGlobales.AnoVersion & "." & Aplicacion.Version.Major & "." & Aplicacion.Version.Minor & "." & Aplicacion.Version.Build & "." & Aplicacion.Version.Revision
				Version = Aplicacion.Version.Major & "." & Aplicacion.Version.Minor & "." & Aplicacion.Version.Build & "." & Aplicacion.Version.Revision
			Case 2
				'Version = "Ver. " & Cl_VariablesGlobales.AnoVersion & "." & Aplicacion.Version.Major
				'Version = "Ver. " & Aplicacion.Version.Major
				Version = "Ver. " & Aplicacion.Version.Major & "." & Aplicacion.Version.Minor
				Select Case Aplicacion.Version.Build
					Case 0
						Version += " - Beta"
					Case 1
						Version += ""
					Case 2
						Version += " - RTM"
					Case Else
						Cl_FuncionesForms.MensajeCritico("Version Inválida")

				End Select
				'If Aplicacion.Version.Build > 0 Then
				'Version += " " & Aplicacion.Version.Build
				'End If
				If Aplicacion.Version.Revision > 0 Then
					Version += " Rev." & Aplicacion.Version.Revision
					'Version += " " & Aplicacion.Version.Revision
				End If
				'captura version desde el proceso de actualizacion
			Case 3
				Version = Aplicacion.Version.Major & "" & Aplicacion.Version.Minor
				'comentario prueba
		End Select


		Return Version
	End Function


	''' <summary>
	''' Lee el archivo de configuración del sistema .ini
	''' </summary>
	''' <param name="Pstrarchivo">Archivo</param>
	''' <param name="Posicion">Posición</param>
	''' <relation>Utilidades</relation>
	''' <returns>Contenido archivo</returns>
	''' <remarks><see>
	'''    Cl_FuncionesArchivos.ValidarArchivo
	''' </see></remarks>
	Public Shared Function LeerArchConfiguracion(ByVal Pstrarchivo As String, ByVal Posicion As Integer) As String
		Dim lreturn As String = "Error"
		Dim j As Integer
		Dim fileReader As System.IO.StreamReader

		fileReader = My.Computer.FileSystem.OpenTextFileReader(Pstrarchivo)
		Try
			If Cl_FuncionesArchivos.ValidarArchivo(Pstrarchivo, False) Then
				For j = 1 To Posicion
					lreturn = fileReader.ReadLine()
				Next
				fileReader.Close()
				lreturn = Mid(lreturn, InStr(lreturn, "=") + 1)
			Else
				lreturn = "Error"
			End If
			Return lreturn
		Catch ex As Exception
			fileReader.Close()
			lreturn = "Error"
			Return lreturn
		End Try
	End Function




	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Pimp"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CapturaPuerto(ByVal Pimp As String)
		Dim StrComando As String
		Dim ProcId As Integer
		StrComando = "net use lpt1 " & Pimp
		Try
			ProcId = Shell(StrComando, vbHide)

			' System.Diagnostics.Process.Start(StrComando)
			Dim processInfo As New System.Diagnostics.ProcessStartInfo()

			processInfo.FileName = "C:\WINDOWS\system32\net"

			'processInfo.Arguments = "use X: \\MYPC\Folder /USER:MYPC\TEST P@ssw0rd"
			processInfo.Arguments = StrComando
			processInfo.ErrorDialog = True
			processInfo.UseShellExecute = False

			System.Diagnostics.Process.Start(processInfo)




			'a = Shell(Environ("COMSPEC") & " /C net use lpt1 " & Pimp, vbHide)
		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub LiberaPuerto()
		Dim StrComando As String
		Dim ProcId As Integer
		StrComando = "net use lpt1 /delete"
		ProcId = Shell(StrComando, vbHide)
		'a = Shell(Environ("COMSPEC") & " /C net use lpt1 /delete", vbHide)
	End Sub



	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="KeyAscii"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub ValidaTextoNumeroYletras(ByRef KeyAscii As Integer)
		Dim VALIDO As Boolean
		VALIDO = True
		If KeyAscii = 13 Then
			VALIDO = True
			System.Windows.Forms.SendKeys.Send("{tab}")
		End If
		If VALIDO = False Then
			KeyAscii = 0
		End If
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="E1"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub ValidaTextoNumeroYletras1(ByRef E1 As System.Windows.Forms.KeyPressEventArgs)
		Dim KeyAscii As Integer
		KeyAscii = Asc(E1.KeyChar)
		Dim VALIDO As Boolean
		VALIDO = True
		If KeyAscii = 13 Then
			VALIDO = True
			System.Windows.Forms.SendKeys.Send("{tab}")
		End If
		If VALIDO = False Then
			KeyAscii = 0
		End If
	End Sub

	''' <summary>
	''' Llama al formulario combo
	''' </summary>
	''' <param name="PTabla">Tabla</param>
	''' <param name="PTipo">!!!</param>
	''' <param name="PCampoClave1">Campo clave 1</param>
	''' <param name="PCampoClave2">Campo clave 2</param>
	''' <param name="PCampodes">Campo descripción</param>
	''' <param name="POrigen">Origen</param>
	''' <relation>Presentación</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.GStrTabla
	'''    Cl_VariablesGlobales.GStrCampoClave1
	'''    Cl_VariablesGlobales.GStrCampoClave2
	'''    Cl_VariablesGlobales.GStrCampoDes
	''' </see></remarks>
	Public Shared Sub LlamarFrmCombo1a(ByVal PTabla As String, ByVal PTipo As String, ByVal PCampoClave1 As String, ByVal PCampoClave2 As String, ByVal PCampodes As String, ByVal POrigen As Byte, Optional ByVal ReCargarData As Boolean = False)
		Cl_VariablesGlobales.GStrTabla = PTabla
		If PTabla <> "QryLotes" And PTabla <> "TblEstado" Then
			Cl_VariablesGlobales.GStrCampoClave1 = PCampoClave1
		End If
		Cl_VariablesGlobales.GStrCampoClave2 = PCampoClave2
		Cl_VariablesGlobales.GStrCampoDes = PCampodes
		Dim frmbusq As New FrmGrillaSel(POrigen, ReCargarData)

		frmbusq.ShowDialog()
	End Sub

	''' <summary>
	''' Llama al formulario FrmCombo
	''' </summary>
	''' <param name="PTabla">Nombre tabla</param>
	''' <param name="PTipo">Tipo de búsqueda: "D" = Descripción "C" = Código</param>
	''' <param name="PCampoClave1">Campo clave 1</param>
	''' <param name="PCampoClave2">Campo clave 2</param>
	''' <param name="PCampodes">Campo descripción</param>
	''' <relation>Presentación</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.GStrTabla
	'''    Cl_VariablesGlobales.GStrCampoClave1
	'''    Cl_VariablesGlobales.GStrCampoClave2
	'''    Cl_VariablesGlobales.GStrCampoDes
	''' </see></remarks>
	Public Shared Sub LlamarFrmComboCia(ByVal PTabla As String, ByVal PTipo As String, ByVal PCampoClave1 As String, ByVal PCampoClave2 As String, ByVal PCampodes As String)
		Dim ObjFrmCombo As New FrmCombo
		Cl_VariablesGlobales.GStrTabla = PTabla
		Cl_VariablesGlobales.GStrCampoClave1 = PCampoClave1
		Cl_VariablesGlobales.GStrCampoClave2 = PCampoClave2
		Cl_VariablesGlobales.GStrCampoDes = PCampodes
		ObjFrmCombo.Tipo = PTipo
		ObjFrmCombo.ShowDialog()



	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="tabla">Nombre tabla</param>
	''' <param name="ptipo">Tipo de búsqueda: "D" = Descripción "C" = Código</param>
	''' <param name="ncampodes">Nombre columna tabla</param>
	''' <relation></relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.GStrTabla
	'''    Cl_VariablesGlobales.GStrCampoDes
	''' </see></remarks>
	Public Shared Sub LlamarFrmLista(ByVal tabla As String, ByVal ptipo As String, Optional ByVal ncampodes As String = "")
		Dim ObjLista As New FrmLista
		Cl_VariablesGlobales.GStrTabla = tabla
		Cl_VariablesGlobales.GStrCampoDes = ncampodes
		ObjLista.Tipo = ptipo
		ObjLista.ShowDialog()
	End Sub

	''' <summary>
	''' !!! Referencias: TeclaMaestro(que no es usado)
	''' </summary>
	''' <param name="tabla"></param>
	''' <param name="ptipo"></param>
	''' <param name="ncampodes"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub LlamarFrmRango(ByVal tabla As String, ByVal ptipo As String, Optional ByVal ncampodes As String = "")
		Dim ObjLista As New FrmRango
		Cl_VariablesGlobales.GStrTabla = tabla
		Cl_VariablesGlobales.GStrCampoDes = ncampodes
		ObjLista.Tipo = ptipo
		ObjLista.ShowDialog()
	End Sub

	''' <summary>
	''' Inicia una barra de progreso
	''' </summary>
	''' <param name="Mensaje">Mensaje</param>
	''' <param name="PMostrarTiempo">True o False</param>
	''' <param name="PControlBarra">True o False</param>
	''' <relation>Controles</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.EstadoBarra
	'''    Cl_VariablesGlobales.BarraProgresoMensaje1
	'''    Cl_VariablesGlobales.BarraProgresoMensaje2
	'''    Cl_VariablesGlobales.BarraProgresoMostrarTiempo
	'''    Cl_VariablesGlobales.BarraProgresoControl1
	'''    Cl_VariablesGlobales.trd
	''' </see></remarks>
	Public Shared Sub IniciarBarrarProgreso(ByVal Mensaje As String, ByVal PMostrarTiempo As Boolean, ByVal PControlBarra As Boolean)
		PararBarraProgreso()
		' Indica si muestra o no la barra de estado (HGInet Cron)
		If Cl_VariablesGlobales.MostrarBarraEstado Then
			Cl_VariablesGlobales.EstadoBarra = 1
			Cl_VariablesGlobales.BarraProgresoMensaje1 = Mensaje
			Cl_VariablesGlobales.BarraProgresoMensaje2 = ""
			Cl_VariablesGlobales.BarraProgresoMostrarTiempo = PMostrarTiempo
			Cl_VariablesGlobales.BarraProgresoControl1 = PControlBarra
			Application.UseWaitCursor = True

			Cl_VariablesGlobales.trdBarra = Nothing
			Cl_VariablesGlobales.trdBarra = New Thread(AddressOf EjecutarBarraProgreso)
			Cl_VariablesGlobales.trdBarra.IsBackground = True
			Cl_VariablesGlobales.trdBarra.Start()
		End If
	End Sub

	''' <summary>
	''' Ejecuta barra de progreso
	''' </summary>
	''' <relation>Presentación</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.BarraProgresoMostrarTiempo
	''' </see></remarks>
	Public Shared Sub EjecutarBarraProgreso()
		Dim ObjFrmBarraP As New FrmProgreso
		ObjFrmBarraP = New FrmProgreso
		If Cl_VariablesGlobales.BarraProgresoMostrarTiempo Then
			ObjFrmBarraP.LblTiempo.Visible = True
			ObjFrmBarraP.TimTiempo.Enabled = True
			ObjFrmBarraP.TimTiempo.Start()
		End If
		ObjFrmBarraP.ShowDialog()
	End Sub

	''' <summary>
	''' Detiene barra de progreso
	''' </summary>
	''' <relation>Controles</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.EstadoBarra
	'''    Cl_VariablesGlobales.BarraProgresoMensaje1
	'''    Cl_VariablesGlobales.BarraProgresoMensaje2
	'''    Cl_VariablesGlobales.BarraProgresoControl1
	'''    Cl_VariablesGlobales.trd
	''' </see></remarks>
	Public Shared Sub PararBarraProgreso()
		Application.UseWaitCursor = False
		Cl_VariablesGlobales.EstadoBarra = 0
		Cl_VariablesGlobales.BarraProgresoMensaje1 = ""
		Cl_VariablesGlobales.BarraProgresoMensaje2 = ""
		Cl_VariablesGlobales.BarraProgresoControl1 = False
		Cl_VariablesGlobales.trdBarra = Nothing

	End Sub

	''' <summary>
	''' Llena un control HgiCombo
	''' </summary>
	''' <param name="combo">Combo</param>
	''' <param name="PstrTabla">Tabla</param>
	''' <param name="PCampodes">Campo descripción</param>
	''' <param name="dt">DataTable</param>
	''' <relation>Controles</relation>
	''' <remarks><see>
	'''    Cl_Funciones.TablaCampo
	'''    Cl_VariablesGlobales.EmpresaActual
	'''    Cl_Versiones.PermisosExtras
	'''    Cl_Versiones.IdAplicacion
	'''    Cl_VariablesGlobales.NombreAplicacion
	'''    Cl_VariablesGlobales.Usuario.Usuario
	'''    CargarDatosCombo
	''' </see></remarks>
	Public Shared Sub LlenarCombo(ByRef combo As HgiCombo, ByRef PstrTabla As String, Optional ByVal PCampodes As String = "", Optional ByVal dt As DataTable = Nothing)
		Dim CClave(0) As String
		Dim cdes As String = ""
		Dim Strsql As String
		Dim dt2 As DataTable = Nothing
		Cl_Funciones.TablaCampo(PstrTabla, CClave, cdes, "", 0)
		If PCampodes <> "" Then
			cdes = PCampodes
		End If

		Try
			Strsql = "Select " & cdes & " From " & PstrTabla & " Order By " & cdes
			Dim cmd As New Cl_EjecutarSQL

			Select Case PstrTabla

				Case "TblActividadesCaso"
					Dim n As Integer

					Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
					Strsql += "Inner Join TblActividadTipoEvento on TblActividadTipoEvento.StrActividad=TblActividades.StrIdActividad " & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "And TblActividadTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
					n = dt2.Rows.Count
					If n = 0 Then
						Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
						Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
						Strsql += "Order By StrDescripcion" & vbCrLf
						dt2 = cmd.SelectSql(Strsql)
					End If
				Case "TblActividadesOportunidad"
					Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblActividadesGestionTer"
					Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=3)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)

				Case "TblCausasCaso"
					Strsql = "SELECT StrDescripcion From TblCausas" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblCausasOportunidad"
					Strsql = "SELECT StrDescripcion From TblCausas" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblCausasTercero"
					Strsql = "SELECT StrDescripcion From TblCausas" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=3)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblCCosto"
					Strsql = "SELECT StrDescripcion From TblCCosto" & vbCrLf
					Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblConceptosNomDIAN"
					Strsql = "Select StrDescripcion From TblConceptosNomDIAN " & vbCrLf
					Strsql += " Order By StrDescripcion " & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblConceptosNotasDIAN"
					Dim Tipo As Int32 = 0
					Select Case Cl_VariablesGlobales.TipoTransaccion
						Case 3, 8, 9, 11
							Tipo = 3
						Case 2
							Tipo = Cl_VariablesGlobales.TipoTransaccion
					End Select

					Strsql = "Select StrDescripcion From TblConceptosNotasDIAN Where IntTipo=" & Tipo & " Order By StrDescripcion " & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblClasesProductos"
					Strsql = "Select StrDescripcion From TblClases" & vbCrLf
					Strsql += "Where (IntTipo=0 Or IntTipo=2)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblClasesCausaciones"
					Strsql = "Select StrDescripcion From TblClases" & vbCrLf
					Strsql += "Where (IntTipo=0 Or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)

				Case "TblDiagnosticosCaso"
					Strsql = "Select StrDescripcion From TblDiagnosticos" & vbCrLf
					Strsql += "Where (IntTipo=0 Or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblDiagnosticosIncap"
					Strsql = "Select StrDescripcion From TblDiagnosticos" & vbCrLf
					Strsql += "Where (IntTipo=0 Or IntTipo=2)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)

				Case "TblEmpresas"

					Strsql = "Select " & cdes & " From " & PstrTabla & vbCrLf
					Strsql += "Where IntIdEmpresa = IntIdEmpresa" & vbCrLf

					Dim PEmpresas As String = "NO"
					If Cl_VariablesGlobales.IdEdicion = 3 Then
						PEmpresas = Cl_Versiones.PermisosEmpresa()
					End If

					If PEmpresas <> "NO" Then
						Strsql += "And IntIdEmpresa In(" & PEmpresas & ")" & vbCrLf
					End If
					dt2 = cmd.SelectSql(Strsql)


				Case "TblEstado"
					Dim n As Integer
					Dim StrCondicion As String = ""

					Dim Estado As String = "NO"

					'se valida si la edicion es avanzada
					If Cl_VariablesGlobales.IdEdicion = 3 Then
						'se captura si tiene opciones extras, si la respuesta es NO, es por uqe no tiene opciones extras.
						Estado = Cl_Versiones.PermisosExtras(8, 0, 0)
					End If

					'se valida si consulta inactivos
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						StrCondicion += "Where IntEstado=1" & vbCrLf
						If Estado <> "NO" Then
							StrCondicion += "And IntIdEstado In(" & Estado & ")" & vbCrLf
						End If
					Else
						If Estado <> "NO" Then
							StrCondicion += "Where  IntIdEstado In(" & Estado & ")" & vbCrLf
						End If

					End If

					Strsql = "Select StrDescripcion From TblEstado" & vbCrLf
					Strsql += "Inner Join TblEstadosXTipoEvento On TblEstadosXTipoEvento.StrEstado=TblEstado.IntIdEstado " & vbCrLf
					If StrCondicion <> "" Then
						Strsql += StrCondicion & vbCrLf
						Strsql += "And  TblEstadosXTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
					Else
						Strsql += "where  TblEstadosXTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
					End If
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
					n = dt2.Rows.Count
					If n = 0 Then
						Strsql = "SELECT StrDescripcion From TblEstado" & vbCrLf
						Strsql += StrCondicion & vbCrLf
						Strsql += "Order By StrDescripcion" & vbCrLf
						dt2 = cmd.SelectSql(Strsql)
					End If

				Case "TblInformes"
					Strsql = "SELECT StrDescripcion FROM TblInformes " & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual
					dt2 = cmd.SelectSql(Strsql)

				Case "TblTercerosAux", "TblTerceros2"
					Strsql = "SELECT Strnombre  FROM TblTerceros " & vbCrLf
					Dim PCombo As New HgiComboTabla
					PCombo.TxtClave.Text = Cl_VariablesGlobales.CondicionTipoTercero
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "Where IntTEstado<>0" & vbCrLf
						Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero")
					Else
						Strsql += "Where  IntDv >=0" & vbCrLf
						Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero")
					End If
					dt2 = cmd.SelectSql(Strsql)

				Case "TblTransaccionesDoc"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =1" & vbCrLf

					'Validar si hay permisos por perfil o usuario por tipo de tercero.
					Dim Ptransacciones As String
					Ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If Ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & Ptransacciones & ")" & vbCrLf
					End If
					Strsql += "Order By StrDescripcion"
					dt2 = cmd.SelectSql(Strsql)

				Case "TblTransaccionesPag"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =2" & vbCrLf

					'Validar si hay permisos por perfil o usuario por transaccion
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					Strsql += "Order By StrDescripcion"
					dt2 = cmd.SelectSql(Strsql)

				Case "TblTransaccionesCau"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =3" & vbCrLf

					'Validar si hay permisos por perfil o usuario por transaccion.
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					Strsql += "Order By StrDescripcion"
					dt2 = cmd.SelectSql(Strsql)

				Case "TblTransaccionesActivar"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf


					'Validar si hay permisos por perfil o usuario por transaccion.
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(11, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					Strsql += "Order By StrDescripcion"
					dt2 = cmd.SelectSql(Strsql)


				Case "TblCompanias"
					Strsql = "Select " & cdes & " From " & PstrTabla & vbCrLf
					Strsql += "INNER JOIN TblProgramas" & vbCrLf
					Strsql += "ON TblCompanias.StrIdCompania = TblProgramas.StrIdCompania" & vbCrLf
					Strsql += "Where IdAplicacion=" & Cl_Versiones.IdAplicacion(Cl_VariablesGlobales.NombreAplicacion) & vbCrLf
					dt2 = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")
				Case "TblCompanias2"
					Strsql = "SELECT * From TblCompanias" & vbCrLf
					Strsql += "Where IntActiva = 1" & vbCrLf
					Strsql += "ORDER BY STRIdCompania " & vbCrLf
					dt2 = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")
				Case "TblAplicativos"
					dt2 = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")

				Case "TblEdiciones"
					dt2 = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")

					'Cajas solo del usuario actual
				Case "TblCajasU"
					Strsql += "Select StrDescripcion" & vbCrLf
					Strsql += "From TblCajas" & vbCrLf
					Strsql += "Inner join TblUsuariosCaja on TblCajas.StrIdCaja=TblUsuariosCaja.StrIdCaja" & vbCrLf
					Strsql += "where TblUsuariosCaja.strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"

				Case "TblFondosPension"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=2 Order By StrDescripcion "
					dt2 = cmd.SelectSql(Strsql)
				Case "TblFondosCesantias"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=2 Order By StrDescripcion "
					dt2 = cmd.SelectSql(Strsql)
				Case "TblFondosSalud"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=1 Order By StrDescripcion "
					dt2 = cmd.SelectSql(Strsql)
				Case "TblFondosCCF"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=4 Order By " & cdes
					dt2 = cmd.SelectSql(Strsql)
				Case "TblFondosRiesgos"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=3 Order By " & cdes
					dt2 = cmd.SelectSql(Strsql)
				Case "TblReferenciasTercero"
					Strsql = "SELECT StrDescripcion From TblReferencias "
					Strsql += " Order By " & cdes
					dt2 = cmd.SelectSql(Strsql)
				Case "TblSubCCosto"
					Strsql = "Select StrDescripcion From TblSubCCosto" & vbCrLf
					Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblSucursales"
					Strsql = "Select StrDescripcion From TblSucursales" & vbCrLf
					Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
					dt2 = cmd.SelectSql(Strsql)
				Case "TblTransacciones", "TblComprobantes"
					Strsql = "Select " & cdes & " From " & PstrTabla
					Strsql = Strsql & " Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual

					If Cl_VariablesGlobales.GStrCampoClave1 = "#FE" Then
						Strsql += "And IntTipoDocumentoElectronico = 1"
					End If
					Strsql = Strsql & " Order By " & cdes
					dt2 = cmd.SelectSql(Strsql)
				Case "TblVinculados"
					Strsql = "Select " & cdes & " From " & PstrTabla
					Strsql = Strsql & " Where StrTercero ='" & combo.Tag & "'"
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "And IntEstado=1" & vbCrLf
					End If
					Strsql = Strsql & " Order By " & cdes
					dt2 = cmd.SelectSql(Strsql)

				Case Nothing
					Strsql = ""
					dt2 = cmd.SelectSql(Strsql)
				Case Else
					dt2 = cmd.SelectSql(Strsql)
			End Select

			Try
				dt = dt2
			Catch ex As Exception

			End Try


			CargarDatosCombo(combo, dt2)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub


	''' <summary>
	''' Llena un control ComboBox
	''' </summary>
	''' <param name="combo">Combo</param>
	''' <param name="PstrTabla">Tabla</param>
	''' <param name="PCampodes">Campo descripción</param>
	''' <param name="dt">!!!</param>
	''' <relation>Controles</relation>
	''' <remarks><see>
	'''    Cl_Funciones.TablaCampo
	'''    Cl_VariablesGlobales.EmpresaActual
	'''    Cl_VariablesGlobales.GStrCampoClave1
	'''    Cl_Versiones.IdAplicacion
	'''    Cl_VariablesGlobales.NombreAplicacion
	'''    Cl_VariablesGlobales.Usuario.Usuario	'''    
	'''    Cl_VariablesGlobales.GStrCampoDes
	'''    Cl_Versiones.PermisosExtras
	''' </see></remarks>
	Public Shared Sub LlenarComboW(ByRef combo As ComboBox, ByRef PstrTabla As String, ByVal PCampodes As String, ByVal dt As DataTable)
		Dim CClave(0) As String
		Dim cdes As String = ""
		Dim Strsql As String
		Cl_Funciones.TablaCampo(PstrTabla, CClave, cdes, "", 0)

		If PCampodes <> "" Then
			cdes = PCampodes
		End If

		Try
			Strsql = "Select " & cdes & " From " & PstrTabla


			Select Case PstrTabla
				Case "TblConActivos", "TblTransacciones", "TblComprobantes"
					Strsql = Strsql & " Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual
				Case "TblVinculados"
					Strsql = Strsql & " Where StrTercero = '" & Cl_VariablesGlobales.GStrCampoClave1 & "'"
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "And IntEstado=1" & vbCrLf

					End If
				Case "TblVotaciones"
					Strsql = Strsql & " Where DatFecha = '" & Cl_VariablesGlobales.GStrCampoClave1 & "'"
			End Select
			Strsql = Strsql & " Order By " & cdes
			Dim cmd As New Cl_EjecutarSQL

			Select Case PstrTabla

				Case "TblActividadesCaso"
					Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
					Strsql += "Inner Join TblActividadTipoEvento on TblActividadTipoEvento.StrActividad=TblActividades.StrIdActividad " & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "And TblActividadTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf

				Case "TblActividadesOportunidad"
					Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
				Case "TblActividadesGestionTer"
					Strsql = "SELECT StrDescripcion From TblActividades" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=3)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
				Case "TblCausasCaso"
					Strsql = "SELECT StrDescripcion From TblCausas" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf

				Case "TblCausasOportunidad"
					Strsql = "SELECT StrDescripcion From TblCausas" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
				Case "TblCausasTercero"
					Strsql = "SELECT StrDescripcion From TblCausas" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=3)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf

				Case "TblClasesProductos"
					Strsql = "SELECT StrDescripcion From TblClases" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
				Case "TblClasesCausaciones"
					Strsql = "SELECT StrDescripcion From TblClases" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf


				Case "TblCompanias"
					Strsql = "Select " & cdes & " From " & PstrTabla & vbCrLf
					Strsql += "INNER JOIN TblProgramas" & vbCrLf
					Strsql += "ON TblCompanias.StrIdCompania = TblProgramas.StrIdCompania " & vbCrLf
					Strsql += "Where IdAplicacion =" & Cl_Versiones.IdAplicacion(Cl_VariablesGlobales.NombreAplicacion) & vbCrLf
					Strsql += "And TblCompanias.IntActiva = 1" & vbCrLf
					If Cl_VariablesGlobales.ModoControlSerial = 2 Then
						Strsql += "And StrNit = '" & Cl_VariablesGlobales.IdNitEmpresa & "'"
					End If
					Strsql += "Order By " & cdes
					combo.DataSource = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")

				Case "TblCompanias2"
					Strsql = "SELECT * From TblCompanias"
					Strsql += " Where IntActiva = 1"
					Strsql += " ORDER BY StrIdCompania "
					combo.DataSource = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")

				Case "TblDiagnosticosCaso"
					Strsql = "SELECT StrDescripcion From TblDiagnosticos" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf
				Case "TblDiagnosticosIncap"
					Strsql = "SELECT StrDescripcion From TblDiagnosticos" & vbCrLf
					Strsql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By StrDescripcion" & vbCrLf

				Case "TblAplicativos"
					combo.DataSource = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")

				Case "TblEdiciones"
					combo.DataSource = cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")

				Case "TblFondosPension"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=2 Order By StrDescripcion "

					'Cajas solo del usuario actual
				Case "TblCajasU"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblCajas" & vbCrLf
					Strsql += "Inner join TblUsuariosCaja on TblCajas.StrIdCaja=TblUsuariosCaja.StrIdCaja" & vbCrLf
					Strsql += "where TblUsuariosCaja.strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
					combo.DataSource = cmd.SelectSql(Strsql)
				Case "TblFondosCesantias"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=2 Order By StrDescripcion "

				Case "TblFondosSalud"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=1 Order By StrDescripcion "


				Case "TblFondosCCF"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=4 Order By " & cdes

				Case "TblFondosRiesgos"
					Strsql = "SELECT StrDescripcion From TblFondos "
					Strsql += " Where IntTipo=3 Order By " & cdes
				Case "TblLotes"
					Strsql = "SELECT StrLote From TblLotes "
					Strsql += "Where StrProducto = '" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
					Strsql += " Order By StrLote "
					cdes = "StrLote"
					Cl_VariablesGlobales.GStrCampoDes = cdes
					combo.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				Case "TblPlanContable"
					Strsql = "SELECT cast(StrIdCuenta as Char(15) ) +      StrDescripcion  as StrIdCuenta From TblPlancontable "
					Strsql += "Where   IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += " Order By StridCuenta "
					cdes = "StrIdCuenta"
					Cl_VariablesGlobales.GStrCampoDes = cdes
					combo.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
					'Documentos 
				Case "TblTransaccionesDoc"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =1" & vbCrLf
					Strsql += "And IntVisible =1" & vbCrLf

					'Validar si hay permisos por perfil o usuario por transaccion
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					combo.DataSource = cmd.SelectSql(Strsql)

					'Pagos
				Case "TblTransaccionesPag"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =2" & vbCrLf
					Strsql += "And IntVisible =1" & vbCrLf

					'Validar si hay permisos por perfil o usuario por transaccion
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					combo.DataSource = cmd.SelectSql(Strsql)

					'Causaciones
				Case "TblTransaccionesCau"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =3" & vbCrLf
					Strsql += "And IntVisible =1" & vbCrLf

					'Validar si hay permisos por perfil o usuario por transaccion.
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					combo.DataSource = cmd.SelectSql(Strsql)

				Case "TblTransaccionesActivar"
					Strsql = "Select StrDescripcion" & vbCrLf
					Strsql += "From TblTransacciones" & vbCrLf
					Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntVisible =1" & vbCrLf

					'Validar si hay permisos por perfil o usuario por transaccion.
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(11, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If
					combo.DataSource = cmd.SelectSql(Strsql)

				Case Else
					combo.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			End Select

			combo.DisplayMember = cdes

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Llena una lista
	''' </summary>
	''' <param name="Lista">Lista</param>
	''' <param name="PstrTabla">Tabla</param>
	''' <param name="PCampodes">Campo descripción</param>
	''' <relation>Controles</relation>
	''' <remarks><see>
	'''    Cl_Funciones.TablaCampo
	'''    Cl_VariablesGlobales.
	'''    SelectSqlDataSet
	''' </see></remarks>
	Public Shared Sub LlenarLista(ByRef Lista As CheckedListBox, ByRef PstrTabla As String, Optional ByVal PCampodes As String = "")
		Dim CClave(0) As String
		Dim cdes As String = ""
		Dim Strsql As String
		Cl_Funciones.TablaCampo(PstrTabla, CClave, cdes, "", 0)
		If PCampodes <> "" Then
			cdes = PCampodes
		End If
		Cl_VariablesGlobales.GStrCampoDes = cdes

		Try
			System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
			Strsql = "Select " & cdes & " From " & PstrTabla
			Dim cmd As New Cl_EjecutarSQL
			Lista.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
			Lista.DisplayMember = cdes

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' !!! Carga con datos un control ComboBox de un proveedor OleDB
	''' </summary>
	''' <param name="pcboLlenar">Control ComboBox</param>
	''' <param name="Strsql">Sentencia SQL</param>
	''' <param name="Pmstrfiltro">!!! No se utiliza</param>
	''' <relation></relation>
	''' <remarks><see>
	'''    SelectSqlOLEDB
	''' </see></remarks>
	Public Shared Sub CargarComboCia(ByRef pcboLlenar As System.Windows.Forms.ComboBox, ByRef Strsql As String, Optional ByRef Pmstrfiltro As String = "")
		Dim cmd As New Cl_EjecutarSQL
		Dim n, i As Int32
		Dim dt As DataTable
		Dim MstrDato As String
		dt = cmd.SelectSqlOLEDB(Strsql)
		n = dt.Rows.Count
		If n = 0 Then
			' No se ha encontrado ningún registro que coincida con la selección
		Else
			For i = 0 To n - 1
				MstrDato = dt.Rows(i).Item(0).ToString
				pcboLlenar.Items.Add(MstrDato)
			Next
		End If
	End Sub

	''' <summary>
	''' Obtiene la descripción de una tabla
	''' </summary>
	''' <param name="ptabla">Tabla</param>
	''' <param name="pvalor">Valor</param>
	''' <param name="pvalor1">Valor</param>
	''' <param name="pdescrpcion">Descripción</param>
	''' <relation>Datos</relation>
	''' <returns></returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.PlanContable
	'''    NombrexClave
	''' </see></remarks>
	Public Shared Function ConsultarDescripcion(ByVal ptabla As String, ByVal pvalor As String, ByVal pvalor1 As String, ByVal pdescrpcion As String) As String

		Select Case ptabla
			Case "TblCompanias2"
				ptabla = "TblCompanias"
			Case "TblCajasU"
				ptabla = "TblCajas"
			Case "TblPlanContable"
				ptabla = Cl_VariablesGlobales.PlanContable



		End Select
		ConsultarDescripcion = NombrexClave(ptabla, pvalor, pvalor1, "C", pdescrpcion)
	End Function

	''' <summary>
	''' !!! Carga datos de un DataTable a un control ComboBox
	''' </summary>
	''' <param name="pcboLlenar">Control ComboBox</param>
	''' <param name="dt">DataTable con datos</param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CargarDatosComboW(ByRef pcboLlenar As ComboBox, ByRef dt As DataTable)
		Dim n, i As Int32
		Dim MstrDato As String
		n = dt.Rows.Count
		If n = 0 Then
			' No se ha encontrado ningún registro que coincida con la selección
		Else
			For i = 0 To n - 1
				MstrDato = dt.Rows(i).Item(0).ToString
				pcboLlenar.Items.Add(MstrDato)
			Next
		End If
	End Sub

	''' <summary>
	''' Carga datos de un DataTable a un control HgiCombo
	''' </summary>
	''' <param name="pcboLlenar">Combo</param>
	''' <param name="dt">DataTable</param>
	''' <relation>Controles</relation>
	''' <remarks></remarks>
	Public Shared Sub CargarDatosCombo(ByRef pcboLlenar As HgiCombo, ByRef dt As DataTable)
		Dim n, i As Int32
		Dim MstrDato As String
		pcboLlenar.Properties.Items.Clear()
		n = dt.Rows.Count
		If n = 0 Then
			' No se ha encontrado ningún registro que coincida con la selección
		Else
			For i = 0 To n - 1
				MstrDato = dt.Rows(i).Item(0).ToString
				pcboLlenar.Properties.Items.Add(MstrDato)
			Next
		End If
	End Sub

	''' <summary>
	''' Consulta código
	''' </summary>
	''' <param name="ptabla">Tabla</param>
	''' <param name="Pvalor">Valor</param>
	''' <param name="Pvalor1">Valor</param>
	''' <param name="Pvalor2">!!!</param>
	''' <param name="pdescrpcion">Descripción</param>
	''' <relation>Datos</relation>
	''' <returns>Código</returns>
	''' <remarks><see>
	'''    NombrexClave
	''' </see></remarks>
	Public Shared Function ConsultarCodigo(ByVal ptabla As String, ByVal Pvalor As String, ByVal Pvalor1 As String, ByVal Pvalor2 As String, ByVal pdescrpcion As String) As String

		Select Case ptabla
			Case "TblCompanias2"
				ptabla = "TblCompanias"
			Case "TblCajasU"
				ptabla = "TblCajas"
		End Select
		ConsultarCodigo = NombrexClave(ptabla, Pvalor, Pvalor1, "D", pdescrpcion)
	End Function

	''' <summary>
	''' Permite asignar el nombre de la tabla que se asocia aun combo box.
	''' </summary>
	''' <param name="Ptabla">Tabla</param>
	''' <param name="PArrclave">???</param>
	''' <param name="Pdes">Descripción</param>
	''' <param name="Pdes1">Descripción</param>
	''' <param name="PAncho">Ancho</param>
	''' <relation>Datos</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub TablaCampo(ByRef Ptabla As String, ByRef PArrclave() As String, ByRef Pdes As String, ByRef Pdes1 As String, ByRef PAncho As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim PClave As String = ""
		PAncho = 45
		Select Case LCase(Ptabla)
			Case LCase("TblPlanContable")
				Ptabla = Cl_VariablesGlobales.PlanContable
				'Validacion Happgi				
				If Not IsNothing(obj_variables_globales) Then
					Ptabla = obj_variables_globales.PlanContable
				End If
				'Case LCase("QryConSaldos")
				'    If Cl_VariablesGlobales.ModoActual1 = 1 Then
				'        Ptabla = "QryConSaldosNIIF"
				'    Else
				'        Ptabla = "QryConSaldosPCGA"

				'    End If


		End Select


		Select Case LCase(Ptabla)

			Case LCase("SysAudit")
				PClave = "IntId"
				Pdes = "IntId"

			Case LCase("TblAcciones")
				PClave = "IntIdAccion"
				Pdes = "StrDescripcion"

			Case LCase("TblActividades"), LCase("TblActividadesCaso"), LCase("TblActividadesOportunidad"), LCase("TblActividadesGestionTer")
				PClave = "StrIdActividad"
				Pdes = "StrDescripcion"

			Case LCase("TblActividadEco")
				PClave = "StrIdActividadEco"
				Pdes = "StrDescripcion"

			Case LCase("TblAgendaEstados")
				'PClave = "StrIdArea"
				PClave = "IntCodigo"
				'Pdes = "StrDescripcion"
				Pdes = "StrNombre"


			Case LCase("TblAnimales")
				PClave = "IdAnimal"
				Pdes = "Nombre"

			Case LCase("TblAreas")
				PClave = "StrIdArea"
				Pdes = "StrDescripcion"

			Case LCase("TblActParametro1")
				PClave = "StrIdParametro1"
				Pdes = "StrDescripcion"

			Case LCase("TblBancos")
				PClave = "StrIdBanco"
				Pdes = "StrDescripcion"

			Case LCase("TblBarrios")
				PClave = "StrIdBarrio"
				Pdes = "StrDescripcion"

			Case LCase("TblBloques")
				PClave = "StrIdBloque"
				Pdes = "StrDescripcion"

			Case LCase("TblBodegas")
				PClave = "IntIdBodega"
				Pdes = "StrBodega"

			Case LCase("TblCajas"), LCase("TblCajasU")
				PClave = "TblCajas.StrIdCaja"
				Pdes = "StrDescripcion"

			Case LCase("TblCaracteristicas")
				Pdes = "StrDescripcion"
				ReDim PArrclave(3)
				PArrclave(0) = "StrIdCaracteristica"
				PArrclave(1) = "IntCaracteristica"
				PArrclave(2) = "StrLinea"
				PArrclave(3) = "IntItem"


			Case LCase("TblCargos")
				PClave = "StrIdCargo"
				Pdes = "StrNombre"
			Case LCase("TblCategoriasProd")
				PClave = "StrIdCategoria"
				Pdes = "StrDescripcion"

			Case LCase("TblCategoriaPuntos")
				PClave = "StrIdCategoriaPuntos"
				Pdes = "StrDescripcion"

			Case LCase("TblCausas"), LCase("TblCausasCaso"), LCase("TblCausasOportunidad"), LCase("TblCausasTercero")
				PClave = "StrIdCausa"
				Pdes = "StrDescripcion"

			Case LCase("TblCCosto")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdCCosto"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"

			Case LCase("TblCiudades")
				PClave = "StrIdCiudad"
				Pdes = "StrDescripcion"

			Case LCase("TblClases"), LCase("TblClasesProductos"), LCase("TblClasesCausaciones")
				PClave = "StrIdClase"
				Pdes = "StrDescripcion"

			Case LCase("TblColores")
				PClave = "StrIdColor"
				Pdes = "TblColores.StrDescripcion"

			Case LCase("TblColoresDoc")
				PClave = "TblColores.StrIdColor"
				Pdes = "TblColores.StrDescripcion"

			Case LCase("TblClasesDoc")
				PClave = "StrIdClaseDoc"
				Pdes = "StrDescripcion"

			Case LCase("TblCompetidores")
				PClave = "IdCompetidor"
				Pdes = "StrDescripcion"

			Case LCase("TblComprobantes")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdComprobante"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"

			Case LCase("TblConActivos")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdActivo"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"

			Case LCase("TblConceptosDocAdicionalDIAN")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblConceptosNom")
				PClave = "StrIdConcepto"
				Pdes = "StrDescripcion"

			Case LCase("TblConceptosNomDIAN")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdCodigoDian"
				PArrclave(1) = "IntOperacion"
				Pdes = "StrDescripcion"

			Case LCase("TblConceptosPago")
				PClave = "StrIdConceptoPago"
				Pdes = "StrDescripcion"

			Case LCase("TblConceptosNotasDIAN")
				PClave = "IntidCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblConDocumentos")
				ReDim PArrclave(2)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "StrComprobante"
				PArrclave(2) = "IntDocumento"

			Case LCase("TblConDetalleDocumentos")
				ReDim PArrclave(3)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "StrComprobante"
				PArrclave(2) = "IntDocumento"
				PArrclave(3) = "IntId"

			Case LCase("TblConGrupos")
				ReDim PArrclave(1)
				PArrclave(0) = "IntIdConGrupo"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"


			Case LCase("TblConsultas")
				PClave = "StrIdConsulta"
				Pdes = "StridConsulta"

			Case LCase("TblCorreosBloqueados")
				PClave = "StrMail"
				Pdes = "StrDescripcion"

			Case LCase("TblCorreosEnvio")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdMail"
				PArrclave(1) = "StrCampania"

			Case LCase("TblContactos")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdContacto"
				PArrclave(1) = "StrTercero"

			Case LCase("TblContactosCargo")
				ReDim PArrclave(2)
				PArrclave(0) = "StrTercero"
				PArrclave(1) = "StrContacto"
				PArrclave(2) = "StrCargo"

			Case LCase("TblContactosReferencia")
				ReDim PArrclave(2)
				PArrclave(0) = "StrTercero"
				PArrclave(1) = "StrContacto"
				PArrclave(2) = "StrReferencia"

			Case LCase("TblCorreosCampanias")
				PClave = "StrIdCampania"
				Pdes = "StrDescripcion"

			Case LCase("TblCrmParametro1")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblCrmParametro2")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblCrmParametro3")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblCrmParametro4")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblDenominaciones")
				PClave = "StrIdDenominacion"
				Pdes = "StrDescripcion"

			Case LCase("TblDependencias")
				PClave = "IntIdVinculado"
				Pdes = "StrNombre"

			Case LCase("TblDepartamento")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblDetalleDocumentos")
				ReDim PArrclave(9)

				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntDocumento"
				PArrclave(3) = "StrProducto"
				PArrclave(4) = "StrLote"
				PArrclave(5) = "StrTalla"
				PArrclave(6) = "StrColor"
				PArrclave(7) = "IntBodega"
				PArrclave(8) = "StrSerie"
				PArrclave(9) = "StrSerie1"

			Case LCase("TblDetalleDocumentosGastos")

				ReDim PArrclave(3)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntDocumento"
				PArrclave(3) = "IntRegistro"

			Case LCase("TblDetalleInformes")
				ReDim PArrclave(2)
				PArrclave(0) = "IntInforme"
				PArrclave(1) = "StrLinea"
				PArrclave(2) = "IntEmpresa"
				Pdes = "StrLinea"

			Case LCase("TblDiagnosticos"), LCase("TblDiagnosticosCaso"), LCase("TblDiagnosticosIncap")
				PClave = "StrIdDiagnostico"
				Pdes = "StrDescripcion"

			Case LCase("TblDispositivos")
				PClave = "StrIdDispositivo"
				Pdes = "StrDescripcion"

			Case LCase("TblDivipola")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblDescuentos")
				PClave = "StrIdDescuento"
				Pdes = "StrDescripcion"




			Case LCase("TblDocumentos"), LCase("TblFacturaE")
				ReDim PArrclave(2)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntDocumento"

			Case LCase("TblDocumentosCuotas")
				ReDim PArrclave(3)

				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntDocumento"
				PArrclave(3) = "IntCuota"


			Case LCase("TblDocumentosPago")

				ReDim PArrclave(4)

				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntDocumento"
				PArrclave(3) = "IntForPago"
				PArrclave(4) = "StrDocref"


			Case LCase("TblDocPagos")

				ReDim PArrclave(2)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTipoRecibo"
				PArrclave(2) = "IntRecibo"

			Case LCase("TblDotaciones")
				PClave = "StrIdDotacion"
				Pdes = "StrDescripcion"

			Case LCase("TblEmpresas")
				PClave = "IntIdEmpresa"
				Pdes = "StrEmpresa"

			Case LCase("TblEncTipoEncuestas")
				PClave = "IntIdTipoEncuesta"
				Pdes = "StrDescripcion"
				'PAncho = 80
			Case LCase("TblEncTipoPreguntas")

				PClave = "IntIdTipoPregunta"
				Pdes = "StrDescripcion"
				'PAncho = 80
			Case LCase("TblEnsamble")

				ReDim PArrclave(3)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "StrProductoPPal"
				PArrclave(2) = "StrProductoSecundario"
				PArrclave(3) = "IntTipo"

			Case LCase("TblEstablecimientos")
				PClave = "StrIdEstablecimiento"
				Pdes = "StrDescripcion"

			Case LCase("TblExtensionesDian")

				ReDim PArrclave(2)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntDocumento"

			Case LCase("TblFacturaSerie")

				ReDim PArrclave(3)
				PArrclave(0) = "StrTercero"
				PArrclave(1) = "StrProducto"
				PArrclave(2) = "StrLocal"
				PArrclave(3) = "StrSerie"

			Case LCase("TblForPagos"), LCase("TblDetallePagos")

				ReDim PArrclave(3)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTipoRecibo"
				PArrclave(2) = "IntRecibo"
				PArrclave(3) = "IntRegistro"

			Case LCase("TblFormatosNet")
				PClave = "IntIdFormato"
				Pdes = "StrNombre"
				PAncho = 80

			Case LCase("TblEmpleados")
				PClave = "StrIdEmpleado"
				Pdes = "StrNombre"
				PAncho = 80

			Case LCase("TblEmpleadosContratos")
				PClave = "StrEmpleado"
				Pdes = "IntContrato"


			Case LCase("TblEmpresas")
				PClave = "IntIdEmpresa"
				Pdes = "StrEmpresa"

			Case LCase("TblEntidades")
				PClave = "StrIdEntidad"
				Pdes = "StrDescripcion"

			Case LCase("TblEscolaridad")
				PClave = "StrIdEscolaridad"
				Pdes = "StrDescripcion"

			Case LCase("TblEstado")
				PClave = "IntIdEstado"
				Pdes = "StrDescripcion"
			Case LCase("TblEstados")
				PClave = "IntIdEstado"
				Pdes = "StrDescripcion"
			Case LCase("TblEValuacion")
				PClave = "IntIdEvaluacion"
				Pdes = "StrEvaluacion"

			Case LCase("TblEventos")
				PClave = "IntIdEvento"
				Pdes = "IntIdEvento"

			Case LCase("TblFisico")

				ReDim PArrclave(7)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntAno"
				PArrclave(2) = "IntPeriodo"
				PArrclave(3) = "IntBodega"
				PArrclave(4) = "StrProducto"
				PArrclave(5) = "StrLote"
				PArrclave(6) = "StrTalla"
				PArrclave(7) = "StrColor"

			Case LCase("TblFisicoFecha")

				ReDim PArrclave(8)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntAno"
				PArrclave(2) = "IntPeriodo"
				PArrclave(3) = "IntBodega"
				PArrclave(4) = "DatFecha"
				PArrclave(5) = "StrProducto"
				PArrclave(6) = "StrLote"
				PArrclave(7) = "StrTalla"
				PArrclave(8) = "StrColor"


			Case LCase("TblFondos"), LCase("TblFondosPension"), LCase("TblFondosCesantias"), LCase("TblFondosSalud"), LCase("TblFondosCCF"), LCase("TblFondosRiesgos")
				PClave = "StrIdFondo"
				Pdes = "StrDescripcion"


			Case LCase("TblFormasDePago")
				PClave = "IntIdFormaPago"
				Pdes = "StrDescripcion"

			Case LCase("TblFormasDePagoDian")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblFuentes")
				PClave = "IdFuente"
				Pdes = "Descripcion"

			Case LCase("TblGrupos")
				PClave = "StrIdGrupo"
				Pdes = "StrDescripcion"

			Case LCase("TblGrupos1")
				PClave = "IdGrupo1"
				Pdes = "Descripcion"

			Case LCase("TblGrupos2")
				PClave = "IdGrupo2"
				Pdes = "Descripcion"

			Case LCase("TblGrupoActivos")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdGrupoActivo"
				PArrclave(1) = "IntEmpresa"

				Pdes = "StrDescripcion"

			Case LCase("TblGruposConcepto")
				PClave = "IntIdGrupo"
				Pdes = "StrDescripcion"

			Case LCase("TblGruposUGPP")
				PClave = "StrIdGrupoUGPP"
				Pdes = "StrDescripcion"

			Case LCase("TblImagenes")

				ReDim PArrclave(3)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "StrTabla"
				PArrclave(2) = "StrIdCodigo"
				PArrclave(3) = "IntOrden"

			Case LCase("TblImpuesto1")
				PClave = "IntIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblInformes")
				ReDim PArrclave(1)
				PArrclave(0) = "IntIdInforme"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"

			Case LCase("TblIvas")
				PClave = "IntIdIva"
				Pdes = "StrDescripcion"

			Case LCase("TblMaximoMinimo")
				ReDim PArrclave(1)
				PArrclave(0) = "StrProducto"
				PArrclave(1) = "IntBodega"

			Case LCase("TblModelosRef")
				PClave = "StrModelo"
				Pdes = "StrNombre"

			Case LCase("TblLineas")
				PClave = "StrIdLinea"
				Pdes = "StrDescripcion"


			Case LCase("TblLineasRef")
				PClave = "IdReferenciaLinea"
				Pdes = "StrDescripcion"

			Case LCase("TblListaChequeo")
				Pdes = "StrDescripcion"
				ReDim PArrclave(1)
				PArrclave(0) = "IntIdItem"
				PArrclave(1) = "StrLinea"


			Case LCase("TblLocales")
				PClave = "StrIdLocal"
				Pdes = "StrDescripcion"

			Case LCase("TblLotes")
				'PClave = "StrLote"
				Pdes = "DatVencimiento"
				ReDim PArrclave(3)
				PArrclave(0) = "StrProducto"
				PArrclave(1) = "StrLote"
				PArrclave(2) = "StrTalla"
				PArrclave(3) = "StrColor"

			Case LCase("QryLotes"), LCase("TblLotesCant")
				PClave = "StrLote"
				Try
					If Cl_FuncionesBD.GetEmpresaCampoString("IntFechaLote", obj_variables_globales) = "0" Then
						Pdes = "DatProduccion"
					Else
						Pdes = "DatVencimiento"
					End If
				Catch ex As Exception

				End Try

						   'Pdes = "StrProducto"

			Case LCase("TblLotesG")
				PClave = "IdLote"
				Pdes = "Descripcion"

			Case LCase("TblMarcasRef")
				PClave = "StrIdReferenciaMarca"
				Pdes = "StrDescripcion"

			Case LCase("TblMMConceptos")
				PClave = "StrIdConcepto"
				Pdes = "StrDescripcion"

			Case LCase("TblMMFormatos")
				PClave = "StrIdFormato"
				Pdes = "StrDescripcion"

			Case LCase("TblMMFormatosValor")
				PClave = "IntValor"
				Pdes = "StrCodigo"
				Pdes1 = "StrDescripcion"

			Case LCase("TblMonedas")
				PClave = "StrIdMoneda"
				Pdes = "StrDescripcion"

			Case LCase("TblNivelEvento")
				PClave = "IntIdNivel"
				Pdes = "StrDescripcion"

			Case LCase("TblOpciones")
				PClave = "IdOpcion"
				Pdes = "Descripcion"
				PAncho = 80
			Case LCase("TblOportunidades")
				PClave = "IdOportunidad"
				Pdes = "Nombre"
				PAncho = 80


			Case LCase("TblParametrosContabilidadAdm")

				ReDim PArrclave(3)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntTransaccion"
				PArrclave(2) = "IntCabeza"
				PArrclave(3) = "IntId"

			Case LCase("TblParametrosContabilidadNom")

				ReDim PArrclave(2)
				PArrclave(0) = "IntId"
				PArrclave(1) = "IntEmpresa"
				PArrclave(2) = "IntTipo"

			Case LCase("TblParentesco")
				PClave = "StrIdParentesco"
				Pdes = "StrDescripcion"

			Case LCase("TblPendientes")
				ReDim PArrclave(1)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntDocumento"

			Case LCase("TblPerfiles")
				PClave = "IdPerfil"
				Pdes = "Descripcion"

			Case LCase("TblParametrosMesas")
				PClave = "StrEstablecimiento"
				Pdes = "StrMesa"

			Case LCase("TblPlanContable"), LCase("TblPlanContablePCGA"), LCase("TblPlanContableNIIF")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdCuenta"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"
				PAncho = 70

			Case LCase("TblPosParametro1")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblPosParametro2")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblPresentacion")
				PClave = "StrUnidad"
				Pdes = "IntCantidad"

				ReDim PArrclave(1)
				PArrclave(0) = "StrProducto"
				PArrclave(1) = "StrUnidad"

			Case LCase("TblProdActividad")

				ReDim PArrclave(2)
				PArrclave(0) = "StrProducto"
				PArrclave(1) = "IntDias"
				PArrclave(2) = "StrActividad"

			Case LCase("TblPromocion")

				ReDim PArrclave(4)
				PArrclave(0) = "DatFechaI"
				PArrclave(1) = "DatFechaF"
				PArrclave(2) = "StrLinea"
				PArrclave(3) = "StrGrupo"
				PArrclave(4) = "StrProducto"

			Case LCase("QryPresentacion"), LCase("QryPresentacionE")
				PClave = "StrUnidad"
				Pdes = "IntCantidad"


			Case LCase("TblProdParametro1")
				PClave = "StrIdPParametro1"
				Pdes = "StrDescripcion"

			Case LCase("TblProductos")
				PClave = "StrIdProducto"
				Pdes = "StrDescripcion"

			Case LCase("TblProductosTercero")
				ReDim PArrclave(3)
				PArrclave(0) = "StrProducto"
				PArrclave(1) = "StrTercero"
				PArrclave(2) = "StrLinea"
				PArrclave(3) = "StrGrupo"
				PArrclave(3) = "StrVinculado"
				Pdes = "StrDescripcion"

			Case LCase("TblProductosEquivalentes")
				ReDim PArrclave(1)
				PArrclave(0) = "StrProducto"
				PArrclave(1) = "StrEquivalente"
				Pdes = "StrEquivalente"

				'PClave = "StrIdProducto"
				'Pdes = "StrDescripcion"


			Case LCase("TblProfesiones")
				PClave = "IntIdProfesion"
				Pdes = "StrNombre"

			Case LCase("TblProvTecnologico")
				PClave = "StrNit"
				Pdes = "StrDescripcion"

			Case LCase("TblPrioridadesEventos")
				PClave = "IntIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblPuesto")
				PClave = "StrIdPuesto"
				Pdes = "StrDescripcion"

			Case LCase("TblSMSCampanias")
				PClave = "StrIdCampania"
				Pdes = "StrDescripcion"

			Case LCase("TblRazas")
				PClave = "IdRaza"
				Pdes = "Descripcion"


			Case LCase("TblReferencias")
				PClave = "StrIdReferencia"
				Pdes = "StrDescripcion"

			Case LCase("TblReferenciasTercero")
				PClave = "StrIdReferencia"
				Pdes = "StrDescripcion"

			Case LCase("TblReferenciaLinea")
				PClave = "StrIdReferenciaLinea"
				Pdes = "StrDescripcion"

			Case LCase("TblReferenciaMarca")
				PClave = "StrIdReferenciaMarca"
				Pdes = "StrDescripcion"



			Case (LCase("TblRegimenLab"))
				PClave = "IntIdRegimen"
				Pdes = "StrDescripcion"

			Case LCase("TblRegimenTrib")
				PClave = "IntIdRegimen"
				Pdes = "StrDescripcion"

			Case LCase("TblResponsabilidadesDIAN")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblResultados")
				PClave = "IdResultado"
				Pdes = "StrDescripcion"

			Case LCase("TblRetencionFte")
				PClave = "IntIdRetencion"
				Pdes = "StrDescripcion"


			Case LCase("TblSectores")
				PClave = "StrIdSector"
				Pdes = "StrDescripcion"


			Case LCase("TblSubCCosto")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdSubCCosto"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"

			Case LCase("TblSucursales")
				ReDim PArrclave(1)
				PArrclave(0) = "StrIdSucursal"
				PArrclave(1) = "IntEmpresa"
				Pdes = "StrDescripcion"


			Case LCase("TblTallas")
				PClave = "StrIdTalla"
				Pdes = "TblTallas.StrDescripcion"

			Case LCase("TblTallasDoc")
				PClave = "TblTallas.StrIdTalla"
				Pdes = "TblTallas.StrDescripcion"

			Case LCase("TblTareas")
				PClave = "StrIdTarea"
				Pdes = "StrDescripcion"

			Case LCase("TblTareasTipos")
				PClave = "StrIdTipoTarea"
				Pdes = "StrDescripcion"

			Case LCase("TblTareasTiposParametros")
				PClave = "IntIdParametro"
				Pdes = "StrParametro"

			Case LCase("TblTarifasArp")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblTarifasCree")
				PClave = "IntIdTarifaCree"
				Pdes = "StrDescripcion"

			Case LCase("TblTelefonos")
				ReDim PArrclave(1)
				PArrclave(0) = "StrTercero"
				PArrclave(1) = "StrTelefono"

			Case LCase("TblTerceros")
				PClave = "StrIdTercero"
				Pdes = "StrNombre"
				PAncho = 80

			Case LCase("TblTerceros2")
				PClave = "StrIdTercero"
				Pdes = "StrNombre"
				PAncho = 80

			Case LCase("TblTercerosAux")
				PClave = "StrIdTercero"
				Pdes = "StrNombre"
				PAncho = 80

			Case LCase("TblTercerosMaestro")
				PClave = "StrIdTercero"
				Pdes = "StrNombre"
				PAncho = 80

			Case LCase("TblTerParametro1")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"
			Case LCase("TblTerParametro2")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblTerParametro3")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblTerParametro4")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblTerParametro5")
				PClave = "StrIdParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblTipos")
				PClave = "StrIdTipo"
				Pdes = "StrDescripcion"

			Case LCase("TblTiposAnimal")
				PClave = "IdTipo"
				Pdes = "Descripcion"

			Case LCase("TblTiposCartera")
				PClave = "StrIdTipoCartera"
				Pdes = "StrDescripcion"

			Case LCase("TblTipoContrato")
				PClave = "IntIdTipoContrato"
				Pdes = "StrDescripcionTipoContrato"

			Case LCase("TblTiposCorreo")
				PClave = "StrIdTipoCorreo"
				Pdes = "StrDescripcion"

			Case LCase("TblTiposCotizantes")
				PClave = "StrIdTipo"
				Pdes = "StrDescripcion"

			Case LCase("TblTiposDoc")
				PClave = "StrIdTipoDoc"
				Pdes = "StrDescripcion"


			Case LCase("TblTiposEvento")
				PClave = "StrIdTipo"
				Pdes = "StrDescripcion"

			Case LCase("TblTiposTercero")
				PClave = "IntIdTipoTercero"
				Pdes = "StrDescripcion"

			Case LCase("TblDescuentosDian")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblTransaccionesActivar")
				Pdes = "StrDescripcion"
				Ptabla = "TblTransaccionesActivar"
				ReDim PArrclave(1)

				PArrclave(0) = "IntIdTransaccion"
				PArrclave(1) = "IntEmpresa"



			Case LCase("TblTransacciones"), LCase("TblTransaccionesDoc"), LCase("TblTransaccionesPag"), LCase("TblTransaccionesCau")
				Pdes = "StrDescripcion"
				If Ptabla <> "TblTransaccionesDoc" Then
					Ptabla = "TblTransacciones"
				End If
				ReDim PArrclave(1)

				PArrclave(0) = "IntIdTransaccion"
				PArrclave(1) = "IntEmpresa"




			Case LCase("TblTransportadores")
				PClave = "StrIdTransportador"
				Pdes = "StrDescripcion"

			Case LCase("TblTurnos")
				PClave = "IntIdTurno"
				Pdes = "StrDescripcion"

			Case LCase("TblTurnoLaboradoPeriodo")
				ReDim PArrclave(4)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntAno"
				PArrclave(2) = "IntPeriodo"
				PArrclave(3) = "StrEmpleado"
				PArrclave(4) = "StrPuesto"

			Case LCase("TblUbicaciones")
				PClave = "StrIdUbicacion"
				Pdes = "StrDescripcion"

			Case LCase("TblUnidades")
				PClave = "StrIdUnidad"
				Pdes = "StrDescripcion"

			Case LCase("TblUsuarios")
				PClave = "StrIdUsuario"
				Pdes = "StrNombre"


			Case LCase("TblVariables")
				PClave = "IntIdVariable"
				Pdes = "StrDescripcion"

			Case LCase("TblVendedores")
				PClave = "StrIdVendedor"
				Pdes = "StrNombre"

			Case LCase("TblVersiones")
				PClave = "StrIdVersion"
				Pdes = "StrDescripcion"

			Case LCase("TblVinculados")
				PClave = "IntIdVinculado"
				Pdes = "StrNombre"
				ReDim PArrclave(1)
				PArrclave(0) = "IntIdVinculado"
				PArrclave(1) = "StrTercero"

			Case LCase("TblVotaciones")
				PClave = "IntIdVotacion"
				Pdes = "StrVotacion"
				ReDim PArrclave(1)
				PArrclave(0) = "IntIdVotacion"
				PArrclave(1) = "DatFecha"

			Case LCase("QryTarAct")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"
			Case LCase("QryTipoAportes"), LCase("QryAplicativos"), LCase("QryEdiciones"), LCase("QryTipoAusentismo")
				PClave = "Codigo"
				Pdes = "Descripcion"

				''TABLAS DE JET
			Case LCase("TblCompanias")
				PClave = "StrIdCompania"
				Pdes = "StrCompania"

			Case LCase("TblCompanias2")
				PClave = "StrIdCompania"
				Pdes = "StrCompania"

			Case LCase("TblAplicativos")
				PClave = "IdAplicativo"
				Pdes = "Aplicatvo"

			Case LCase("TblEdiciones")
				PClave = "IdEdicion"
				Pdes = "Edicion"

			Case Nothing
				Ptabla = Ptabla
				PClave = ""
				Pdes = ""
			Case LCase("TblProductosPr")
			Case LCase("TblProductosPed")
			Case LCase("TblPresupuesto")
				ReDim PArrclave(6)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntAno"
				PArrclave(2) = "StrCuenta"
				PArrclave(3) = "StrSucursal"
				PArrclave(4) = "StrCCosto"
				PArrclave(5) = "StrSubCCosto"
				PArrclave(6) = "StrCuentaNiif"
			Case LCase("TblValorNetoR")
				ReDim PArrclave(5)
				PArrclave(0) = "IntEmpresa"
				PArrclave(1) = "IntAno"
				PArrclave(2) = "IntPeriodo"
				PArrclave(3) = "IntBodega"
				PArrclave(4) = "StrProducto"
				PArrclave(5) = "StrLote"
			Case LCase("QryConSaldos"), LCase("QryConSaldosNIIF"), LCase("QryConSaldosPCGA")
				PClave = "StrReferencia"
				Pdes = "DatFecha"

			Case LCase("TblListaChequeo")
				PClave = "StrIdItem"
				Pdes = "StrDescripcion"

			Case LCase("TblDocParametro1")
				PClave = "StrIdCodigo"
				Pdes = "StrDescripcion"

			Case LCase("TblReferenciaLinea")
				PClave = "StrIdReferenciaLinea"
				Pdes = "StrDescripcion"

			Case LCase("TblReferenciaMarca")
				PClave = "StrIdReferenciaMarca"
				Pdes = "StrDescripcion"

			Case LCase("TblOportunidadesEdades")
				PClave = "StrIdOportunidadesEdades"
				Pdes = "StrDescripcion"

			Case LCase("TblOportunidadesPresupuesto")
				PClave = "StrIdOportunidadesPresupuesto"
				Pdes = "StrDescripcion"

			Case LCase("TblProdParametro2")
				PClave = "StrIdPParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblProdParametro3")
				PClave = "StrIdPParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblProdParametro4")
				PClave = "StrIdPParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblProdParametro5")
				PClave = "StrIdPParametro"
				Pdes = "StrDescripcion"

			Case LCase("TblProdParametro6")
				PClave = "StrIdPParametro"
				Pdes = "StrDescripcion"

			Case LCase("ProductosTercero")
				ReDim PArrclave(3)
				PArrclave(0) = "StrTercero"
				PArrclave(1) = "StrDescripcion"
				PArrclave(2) = "IntPrecio"
				PArrclave(3) = "StrMoneda"

			Case LCase("TblEstacionesPos")
				PClave = "StrIdEstacion"
				Pdes = "StrDescripcion"

			Case LCase("TblCategoriaPuntos")
				PClave = "StrIdCategoriaPuntos"
				Pdes = "StrDescripcion"

			Case LCase("TblZonas")
				PClave = "StrIdZona"
				Pdes = "StrDescripcion"
			Case LCase("TblResponsabilidadesTerceros")
				PClave = "StrTercero"
				Pdes = "StrResponsabilidad"
			Case LCase("TblTipoProcesoPuntosColombia")
				PClave = "IntTipoTransaccion"
				Pdes = "StrDescripcion"
			Case LCase("TblMovimientosCaja")
				PClave = "IntIdRegistroCaja"
				Pdes = "StrIdCaja"

			Case Else
				Ptabla = ""
				'Ptabla = Ptabla
				PClave = ""
				Pdes = ""
		End Select
		If PClave <> "" Then
			If PArrclave(0) = "" Then
				PArrclave(0) = PClave

			End If
		End If

	End Sub

	''' <summary>
	''' ??? Nombre por clave
	''' </summary>
	''' <param name="ptabla">Tabla</param>
	''' <param name="pvalor">Valor</param>
	''' <param name="pvalor1">Valor</param>
	''' <param name="PTipo">Tipo de búsqueda: "D" = Descripción</param>
	''' <param name="pcampodes">Campo descripción</param>
	''' <relation>Utilidades</relation>
	''' <returns>??? Retorna un String con el nombre</returns>
	''' <remarks><see>
	'''    Cl_Funciones.TablaCampo
	'''    SelectSqlTipoDato
	'''    SelectSqlTipoDatoOLDB
	'''    Cl_VariablesGlobales.Usuario.Usuario
	'''    Cl_VariablesGlobales.EmpresaActual
	'''    Cl_Versiones.PermisosExtras
	'''    SelectSql
	'''    SelectSqlOLEDB
	''' </see></remarks>
	Public Shared Function NombrexClave(ByVal ptabla As String, ByVal pvalor As String, ByVal pvalor1 As String, ByVal PTipo As String, ByVal pcampodes As String) As String
		Dim cmd As New Cl_EjecutarSQL
		Dim cmdtipod As New Cl_EjecutarSQL
		Dim n, i As Int32
		Dim dt As DataTable
		Dim MstrDato As String
		Dim Strsql As String
		Dim CClave(0) As String
		Dim cdes As String = ""
		Dim cAux As String
		Dim Tdato As String

		NombrexClave = ""
		Try




			Cl_Funciones.TablaCampo(ptabla, CClave, cdes, "", 0)
			If CClave(0) = "" Then
				Return ""


			End If

			If pcampodes <> "" Then
				cdes = pcampodes

			End If
			If PTipo = "D" Then
				cAux = cdes
				cdes = CClave(0)
				CClave(0) = cAux
			End If


			Select Case ptabla
				Case "TblActividadesCaso", "TblActividadesOportunidad", "TblActividadesGestionTer"
					Tdato = Cl_FuncionesBD.TipoDato("TblActividades", CClave(0))
				Case "TblCajasU"
					Tdato = Cl_FuncionesBD.TipoDato("TblCajas", CClave(0))
				Case "TblCausasCaso", "TblCausasOportunidad", "TblCausasTercero"
					Tdato = Cl_FuncionesBD.TipoDato("TblCausas", CClave(0))
				Case "TblClasesProductos", "TblClasesCausaciones"
					Tdato = Cl_FuncionesBD.TipoDato("TblClases", CClave(0))
				Case "TblCompanias", "TblCompanias2", "TblAplicativos", "TblEdiciones"
					Tdato = cmdtipod.SelectSqlTipoDatoOLDB("Select TOP 1 " & CClave(0) & " FROM " & ptabla)
				Case "TblDiagnosticos", "TblDiagnosticosCaso", "TblDiagnosticosIncap"
					Tdato = Cl_FuncionesBD.TipoDato("TblDiagnosticos", CClave(0))
				Case "TblFondosPension", "TblFondosCesantias", "TblFondosSalud", "TblFondosCCF", "TblFondosRiesgos"
					Tdato = Cl_FuncionesBD.TipoDato("TblFondos", CClave(0))
				Case "TblTareasTipos"
					Tdato = Cl_FuncionesBD.TipoDato("TblTareasTipos", CClave(0))
				Case "TblTercerosAux", "TblTerceros2"
					Tdato = Cl_FuncionesBD.TipoDato("TblTerceros", CClave(0))
				Case "TblTransaccionesDoc", "TblTransaccionesPag", "TblTransaccionesCau", "TblTransaccionesActivar"
					Tdato = Cl_FuncionesBD.TipoDato("TblTransacciones", CClave(0))
				Case "TblTareasTiposParametros"
					Tdato = Cl_FuncionesBD.TipoDato("TblTareasTiposParametros", CClave(0))
				Case "TblVendedores"
					CClave(0) = "StrIdVendedor"
					cdes = "StrNombre"
					Tdato = "String"
				Case Else
					Try

						Tdato = Cl_FuncionesBD.TipoDato(ptabla, CClave(0))
					Catch ex As Exception
						Tdato = "String"
					End Try

			End Select

			NombrexClave = ""
			Strsql = "Select " & cdes & vbCrLf

			Select Case ptabla
				Case "TblActividadesOportunidad", "TblActividadesGestionTer"
					Strsql += "From TblActividades" & vbCrLf
				Case "TblActividadesCaso"
					Strsql += "From TblActividades" & vbCrLf
					Strsql += "Inner Join TblActividadTipoEvento On TblActividadTipoEvento.StrActividad=TblActividades.StrIdActividad " & vbCrLf
				Case "TblCajasU"
					Strsql += "From TblCajas" & vbCrLf
					Strsql += "Inner join TblUsuariosCaja On TblCajas.StrIdCaja=TblUsuariosCaja.StrIdCaja" & vbCrLf
				Case "TblCausasCaso", "TblCausasOportunidad", "TblCausasTercero"
					Strsql += "From TblCausas" & vbCrLf

				Case "TblClasesProductos", "TblClasesCausaciones"
					Strsql += "From TblClases" & vbCrLf

				Case "TblCompanias"
					Strsql = "Select TblCompanias." & cdes & vbCrLf
					Strsql += "From TblCompanias" & vbCrLf
					Strsql += "INNER JOIN TblProgramas" & vbCrLf
					Strsql += "On TblCompanias.StrIdCompania = TblProgramas.StrIdCompania " & vbCrLf

				Case "TblDiagnosticos", "TblDiagnosticosCaso", "TblDiagnosticosIncap"
					Strsql += "From TblDiagnosticos" & vbCrLf

				Case "TblDependencias"
					Strsql += "From TblVinculados" & vbCrLf
					Tdato = "String"
				Case "TblFondosPension", "TblFondosCesantias", "TblFondosSalud", "TblFondosCCF", "TblFondosRiesgos"
					Strsql += "From TblFondos " & vbCrLf
				Case "TblLotes"
					Strsql = "Select StrLote" & vbCrLf
					Strsql += "From TblLotes" & vbCrLf
				Case "TblTercerosAux", "TblTerceros2"
					Strsql += "From TblTerceros" & vbCrLf
				Case "TblTransaccionesDoc", "TblTransaccionesPag", "TblTransaccionesCau", "TblTransaccionesActivar"
					Strsql += "From TblTransacciones" & vbCrLf
				Case "TblTareasTiposParametros"
					Strsql += "From TblTareasTiposParametros" & vbCrLf
				Case "TblReferenciasTercero"
					Strsql += "From TblReferencias" & vbCrLf
					Tdato = "String"
				Case Else
					Strsql += "From " & ptabla & vbCrLf
			End Select

			''case para inner join
			Select Case ptabla
				Case "TblTerceros"
					If Cl_VariablesGlobales.MaestrosXEmpresa = 1 Then
						Strsql += "INNER JOIN TblTercerosXEmpresa On TblTercerosXEmpresa.StrTercero = TblTerceros.StrIdTercero  "
					End If
				Case "TblEstado"
					Strsql += "Inner Join TblEstadosXTipoEvento On TblEstadosXTipoEvento.StrEstado=TblEstado.IntIdEstado " & vbCrLf
			End Select


			If Tdato = "String" Then
				If ptabla <> "TblCompanias" And ptabla <> "TblEdiciones" And ptabla <> "TblAplicativos" Then
					If ptabla = "TblLotes" Then
						Strsql += "Where " & CClave(1) & " COLLATE Latin1_General_CS_AI ='" & pvalor & "'" & vbCrLf
					Else
						'Se realiza la validación del Key Sensity en SQL Server.
						Strsql += "Where " & CClave(0) & " COLLATE Latin1_General_CS_AI ='" & pvalor & "'" & vbCrLf
					End If
				Else
					Strsql += "Where " & CClave(0) & "='" & pvalor & "'" & vbCrLf
				End If
			Else
				Strsql += "Where " & CClave(0) & "=" & Val(pvalor) & "" & vbCrLf
			End If


			'case para condiciones
			Select Case ptabla

				Case "TblAgendaEstados"
					Strsql = Strsql & "And IntTipo = " & pvalor1 & vbCrLf
				Case "TblActividadesCaso"
					Dim Actividad As String = "NO"
					'se valida si la edicion es avanzada
					If Cl_VariablesGlobales.IdEdicion = 3 Then
						'se captura si tiene opciones extras, si la respuesta es NO, es por que no tiene opciones extras.
						Actividad = Cl_Versiones.PermisosExtras(7, 0, 0)
					End If

					If Actividad <> "NO" Then
						Strsql += "And StrIdActividad IN(" & Actividad & ")" & vbCrLf
					End If
				Case "TblCCosto"
					Strsql += "AND IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				Case "TblConActivos"
					Strsql += "AND IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				Case "TblConGrupos"
					Strsql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				Case "TblBodegas"
					Dim PBodegas As String = "NO"
					PBodegas = Cl_Versiones.PermisosExtras(3, 0, 0)
					If PBodegas <> "NO" Then
						Strsql += "And IntIdBodega IN(" & PBodegas & ")" & vbCrLf
					End If
				Case "TblCajasU"
					Strsql += "And TblUsuariosCaja.strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
				Case "TblConActivos", "TblComprobantes"
					Strsql = Strsql & " And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual

				Case "TblCompanias"
					If Cl_Versiones.IdAplicacion(Cl_VariablesGlobales.NombreAplicacion) <> "" Then
						Strsql += "And IdAplicacion =" & Cl_Versiones.IdAplicacion(Cl_VariablesGlobales.NombreAplicacion) & vbCrLf
					End If

					'Strsql += "And TblCompanias.IntActiva = 1" & vbCrLf
				Case "TblConceptosNom"
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "And IntEstado=1" & vbCrLf

					End If
				Case "TblConceptosNomDIAN"
					'If IsNothing(Cl_VariablesGlobales.GStrCampoClave1) = False Then
					'    Strsql += "AND  IntOperacion=" & Cl_VariablesGlobales.GStrCampoClave1 & vbCrLf
					'End If


				Case "TblConceptosNotasDIAN"
					Dim Tipo As Int32 = 0
					Select Case Cl_VariablesGlobales.TipoTransaccion
						Case 3, 8, 9, 11
							Tipo = 3
						Case 2
							Tipo = Cl_VariablesGlobales.TipoTransaccion
					End Select
					Strsql += " and IntTipo=" & Tipo & vbCrLf
				Case "TblEstado"
					Dim Estado As String = "NO"
					'se valida si la edicion es avanzada
					If Cl_VariablesGlobales.IdEdicion = 3 Then
						'se captura si tiene opciones extras, si la respuesta es NO, es por uqe no tiene opciones extras.
						Estado = Cl_Versiones.PermisosExtras(8, 0, 0)
					End If

					'se valida si consulta inactivos
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "And IntEstado=1" & vbCrLf
						If Estado <> "NO" Then
							Strsql += "And IntIdEstado IN(" & Estado & ")" & vbCrLf
						End If
					Else
						If Estado <> "NO" Then
							Strsql += "and  IntIdEstado IN(" & Estado & ")" & vbCrLf
						End If

					End If
				Case "TblInformes"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				Case "TblPlanContable", "TblPlanContableNIIF", "TblPlanContablePCGA"
					Strsql += "And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf


				Case "TblSubCCosto"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Case "TblSucursales"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				Case "TblTercerosAux"
					Dim PCombo As New HgiComboTabla
					PCombo.TxtClave.Text = Cl_VariablesGlobales.CondicionTipoTercero
					Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero")

				Case "TblEmpresas"
					Dim PEmpresas As String
					'se captura si tiene opciones extras, si la respuesta es NO, es por uqe no tiene opciones extras.
					PEmpresas = Cl_Versiones.PermisosEmpresa()
					If PEmpresas <> "NO" Then
						Strsql += "And IntIdEmpresa IN(" & PEmpresas & ")" & vbCrLf
					End If



				Case "TblGrupoActivos"
					Strsql += "And   IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				Case "TblTerceros"

					'se valida si consulta inactivos
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "AND IntTEstado<>0" & vbCrLf

					End If
					Dim respuesta As String
					respuesta = Cl_Versiones.PermisosExtras(2, 0, 0)

					If respuesta <> "NO" Then
						Strsql += "AND IntTipoTercero in(" & respuesta & ")"
					End If

					If respuesta <> "NO" Then
						Strsql += "AND IntTipoTercero in(" & respuesta & ")"

					End If


					'si  esta activo que los maestros son por empresas pasra consultar solo lo dela empresa actual
					If Cl_VariablesGlobales.MaestrosXEmpresa = 1 Then
						'si ya ingreso condicion osea el where

						Strsql += " And TblTercerosXEmpresa.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

					End If

				Case "TblTiposEvento"
					Dim TiposEventos As String = "NO"
					'se valida si la edicion es avanzada
					If Cl_VariablesGlobales.IdEdicion = 3 Then
						TiposEventos = Cl_Versiones.PermisosExtras(9, 0, 0)
					End If

					'se valida si consulta inactivos
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "AND IntEstado=1" & vbCrLf
						If TiposEventos <> "NO" Then
							Strsql += " And StrIdTipo IN(" & TiposEventos & ")" & vbCrLf
						End If
					Else
						If TiposEventos <> "NO" Then
							Strsql += " AND StrIdTipo IN(" & TiposEventos & ")" & vbCrLf
						End If
					End If
				Case "TblTransacciones"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					'                Strsql += "And IntVisible =1" & vbCrLf
					'Validar si hay permisos por perfil o usuario transaccion.
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If

					If pvalor1 = "#ImpLote" Then
						Strsql += "AND IntCausacion = 1 " & vbCrLf
					End If
				Case "TblTransaccionesActivar"
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(11, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If


				Case "TblTransaccionesDoc"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =1" & vbCrLf
					'                Strsql += "And IntVisible =1" & vbCrLf
					'Validar si hay permisos por perfil o usuario por transaccion
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If

				Case "TblTransaccionesPag"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =2" & vbCrLf
					' Strsql += "And IntVisible =1" & vbCrLf
					'Validar si hay permisos por perfil o usuario por transaccion
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If

				Case "TblTransaccionesCau"
					Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And IntCausacion =3" & vbCrLf
					'Strsql += "And IntVisible =1" & vbCrLf
					'Validar si hay permisos por perfil o usuario por transaccion
					Dim ptransacciones As String
					ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
					If ptransacciones <> "NO" Then
						Strsql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
					End If

				Case "TblVinculados"
					Strsql += "And StrTercero = '" & pvalor1 & "'" & vbCrLf
					If Cl_VariablesGlobales.BolConsultaInactivos = False Then
						Strsql += "And IntEstado=1" & vbCrLf

					End If
				Case "TblLotes"
					'Strsql = Strsql & " And StrProducto = '" & pvalor1 & "'"
				Case "TblVotaciones"
					Strsql += " And  DatFecha='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				Case "QryLotes"
					If Len(Cl_VariablesGlobales.GStrCampoClave1) > 0 Then
						Strsql += " And  StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
					End If

				Case Else

			End Select

			Select Case ptabla
				Case "TblActividadesCaso"
					Strsql += "And (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "And TblActividadTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
						'Valida que el tipo Evento si tenga parametrizado actividades.
						Strsql = "Select * " & vbCrLf
						Strsql += "From TblActividadTipoEvento" & vbCrLf
						Strsql += "Where StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
						dt = cmd.SelectSql(Strsql)
						n = dt.Rows.Count
						'Si no tiene actividades parametrizada consulta el codigo de la actividad ingresada.
						If n = 0 Then
							Strsql = "Select " & cdes & vbCrLf
							Strsql += "From TblActividades" & vbCrLf
							Strsql += "Where " & CClave(0) & "='" & pvalor & "'" & vbCrLf
							Strsql += "And (IntTipo=0 or IntTipo=2)" & vbCrLf
							Strsql += "Order By " & cdes

							dt = cmd.SelectSql(Strsql)
							n = dt.Rows.Count
						Else
							n = 0
						End If

					End If

					If n = 0 Then

					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblActividadesOportunidad"
					Strsql += "And (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblActividadesGestionTer"
					Strsql += "And (IntTipo=0 or IntTipo=3)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblCausasCaso"
					Strsql += "And (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblCausasOportunidad"
					Strsql += "And (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblCausasTercero"
					Strsql += "And (IntTipo=0 or IntTipo=3)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblClasesCausaciones"
					Strsql += "And (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblClasesProductos"
					Strsql += "And (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblDiagnosticosCaso"
					Strsql += "And (IntTipo=0 or IntTipo=1)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblDiagnosticosIncap"
					Strsql += "And (IntTipo=0 or IntTipo=2)" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblEstado"

					Strsql += "and  TblEstadosXTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
						'Valida que el tipo Evento si tenga parametrizado actividades.
						Strsql = "Select * " & vbCrLf
						Strsql += "From TblEstadosXTipoEvento" & vbCrLf
						Strsql += "Where StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
						dt = cmd.SelectSql(Strsql)
						n = dt.Rows.Count
						'Si no tiene actividades parametrizada consulta el codigo de la actividad ingresada.
						If n = 0 Then
							Strsql = "Select " & cdes & vbCrLf
							Strsql += "From TblEstado" & vbCrLf
							Strsql += "Where " & CClave(0) & "='" & pvalor & "'" & vbCrLf
							Strsql += "Order By " & cdes

							dt = cmd.SelectSql(Strsql)
							n = dt.Rows.Count
						Else
							n = 0
						End If

					End If

					If n = 0 Then

					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
				Case "TblFondosPension"
					Strsql += " and IntTipo=2 "
					Strsql += "Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If



				Case "TblFondosCesantias"
					Strsql += " and IntTipo=2 Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblFondosSalud"
					Strsql += " and IntTipo=1 Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblFondosCCF"
					Strsql += " and IntTipo=4 Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblFondosRiesgos"
					Strsql += " and IntTipo=3 Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If

				Case "TblCompanias", "TblCompanias2", "TblAplicativos", "TblEdiciones"
					'Strsql = Strsql & " Order By " & cdes
					dt = cmd.SelectSqlOLEDB(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
						' No se ha encontrado ningún registro que coincida con la selección
					Else
						For i = 0 To n - 1
							'MstrDato = dt.Rows(i).Item(i).ToString
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If



				Case Else
					Strsql = Strsql & " Order By " & cdes
					dt = cmd.SelectSql(Strsql)
					n = dt.Rows.Count
					If n = 0 Then
					Else
						For i = 0 To n - 1
							MstrDato = dt.Rows(i).Item(0).ToString
							NombrexClave = MstrDato
						Next
					End If
			End Select
		Catch ex As Exception

		End Try
	End Function

	''' <summary>
	''' ??? Registro tabla clave
	''' </summary>
	''' <param name="PTabla">Tabla</param>
	''' <param name="pvalor">Valor</param>
	''' <param name="pvalor1">Valor</param>
	''' <param name="PTipo">Tipo de búsqueda: "D" = Descripción</param>
	''' <param name="pcampodes">Campo descripción</param>
	''' <param name="PPermiteDatoCero">Valor</param>
	''' <relation></relation>
	''' <returns>???</returns>
	''' <remarks><see>
	'''    Cl_Funciones.TablaCampo
	'''    SelectSqlTipoDato
	'''    Cl_FuncionesBD.GetTablaDato0
	'''    Cl_VariablesGlobales.EmpresaActual
	'''    Cl_VariablesGlobales.RetornaSql
	'''    Cl_Funciones.DesplegarError
	''' </see></remarks>
	Public Shared Function RegistroTablaClave(ByVal PTabla As String, ByVal pvalor As String, ByVal pvalor1 As String, ByVal PTipo As String, ByVal pcampodes As String, PPermiteDatoCero As Byte) As Long
		Dim cmd As New Cl_EjecutarSQL
		Dim cmdtipod As New Cl_EjecutarSQL
		Dim Strsql As String
		Dim CClave(0) As String
		Dim cdes As String = ""
		Dim cAux As String
		Dim TipoDato As String
		Dim Tabla As String
		Dim Documento As Boolean
		Tabla = PTabla


		Select Case Tabla
			Case "TblActividadesCaso", "TblActividadesOportunidad", "TblActividadesGestionTer"
				Tabla = "TblActividades"
			Case "TblCausasCaso", "TblCausasOportunidad", "TblCausasTercero"
				Tabla = "TblCausas"
			Case "TblColoresDoc"
				Tabla = "TblColores"
				Documento = True

			Case "TblClasesProductos", "TblClasesCausaciones"
				Tabla = "TblClases"
			Case "TblDiagnosticos", "TblDiagnosticosCaso", "TblDiagnosticosIncap"
				Tabla = "TblDiagnosticos"
			Case "TblDependencias"
				Tabla = "TblVinculados"

			Case "TblFondosPension", "TblFondosCesantias", "TblFondosSalud", "TblFondosCCF", "TblFondosRiesgos"
				Tabla = "TblFondos"

			Case "TblTallasDoc"
				Tabla = "TblTallas"
				Documento = True

			Case "TblTransaccionesDoc", "TblTransaccionesPag", "TblTransaccionesCau", "TblTransaccionesActivar"
				Tabla = "TblTransacciones"

			Case "TblTareasTiposParametros"
				Tabla = "TblTareasTiposParametros"

			Case "QryPresentacionE"
				Tabla = "QryPresentacion"

		End Select


		Cl_Funciones.TablaCampo(Tabla, CClave, cdes, "", 0)
		If CClave(0) = "" Then
			Return 0
		End If
		If pcampodes <> "" Then
			cdes = pcampodes
		End If
		If PTipo = "D" Then
			cAux = cdes
			cdes = CClave(0)
			CClave(0) = cAux
		End If
		Try
			TipoDato = Cl_FuncionesBD.TipoDato(Tabla, CClave(0))
			'TipoDato = cmdtipod.SelectSqlTipoDato("Select TOP 1 " & CClave(0) & " FROM " & Tabla)

		Catch ex As Exception
			TipoDato = "String"
		End Try


		Strsql = "Select Count(" & cdes & vbCrLf

		Strsql += ")" & vbCrLf

		Strsql += "From " & Tabla & vbCrLf

		Select Case Tabla
			Case "TblColores"
				If Documento = True Then
					Strsql += "Inner Join TblLotes on TblColores.StrIdColor=TblLotes.StrColor " & vbCrLf
				End If

			Case "TblTallas"
				If Documento = True Then
					Strsql += "Inner Join TblLotes on TblTallas.StrIdTalla=TblLotes.StrTalla " & vbCrLf
				End If
		End Select



		If TipoDato = "String" Then
			Strsql += "Where " & CClave(0) & "='" & pvalor & "'" & vbCrLf

		Else
			Strsql += "Where " & CClave(0) & "=" & Val(pvalor) & "" & vbCrLf

		End If
		If PPermiteDatoCero = 0 Then



			If Cl_FuncionesBD.GetTablaDato0(Tabla) Then
				If TipoDato = "String" Then
					Strsql += "And " & CClave(0) & "<> '0'"
				Else
					Strsql += "And " & CClave(0) & "<> 0"
				End If

			End If


		End If

		Select Case Tabla
			Case "TblConActivos", "TblComprobantes", "TblTransacciones"
				Strsql += "And IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual


			Case "TblVinculados"
				Strsql += "And StrTercero = '" & pvalor1 & "'"
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					Strsql += "And IntEstado=1" & vbCrLf

				End If
			Case "TblLotes"
				'Strsql = Strsql & " And StrProducto = '" & pvalor1 & "'"
		End Select

		Select Case PTabla
			Case "TblActividadesCaso"
				Strsql += "And (Inttipo = 0 or IntTipo = 2)" & vbCrLf
				'si esta vacia viene desde productos y no  desde consulta de casos por lo cual no requiere del filtro
				If Cl_VariablesGlobales.CRMTipoEvento <> "" Then
					Strsql += "And TblActividadTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
				End If

			Case "TblActividadesOportunidad"
				Strsql += "And (Inttipo = 0 or IntTipo = 1)" & vbCrLf
			Case "TblActividadesGestionTer"
				Strsql += "And (Inttipo = 0 or IntTipo = 3)" & vbCrLf
			Case "TblCausasCaso"
				Strsql += "And (Inttipo = 0 or IntTipo = 2)" & vbCrLf
			Case "TblCausasOportunidad"
				Strsql += "And (Inttipo = 0 or IntTipo = 1)" & vbCrLf
			Case "TblCausasTercero"
				Strsql += "And (Inttipo = 0 or IntTipo = 3)" & vbCrLf
			Case "TblClasesProductos"
				Strsql += "And (Inttipo = 0 or IntTipo = 2)" & vbCrLf
			Case "TblClasesCausaciones"
				Strsql += "And (Inttipo = 0 or IntTipo = 1)" & vbCrLf
			Case "TblDiagnosticosCaso"
				Strsql += "And (IntTipo=0 or Inttipo = 1)" & vbCrLf
			Case "TblDiagnosticosIncap"
				Strsql += "And (IntTipo=0 or IntTipo = 2)" & vbCrLf
			Case "TblFormasdePago"
				Strsql += "And IntConsulta=1" & vbCrLf
			Case "TblConceptosPago"
				Dim PConceptoPago As String = "NO"
				If Cl_VariablesGlobales.IdEdicion = 3 Then
					PConceptoPago = Cl_Versiones.PermisosExtras(6, 0, 0)
				End If

				If PConceptoPago <> "NO" Then
					Strsql += "And StrIdConceptoPago IN(" & PConceptoPago & ")" & vbCrLf
				End If

			Case "TblPresentacion", "QryPresentacion", "QryPresentacionE"
				Strsql += "And StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf

			Case "TblProductos"
				If Cl_VariablesGlobales.IdEdicion = 3 Then
					Dim PLineas As String = "NO"
					PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)

					If PLineas <> "NO" Then
						Strsql += "And TblProductos.StrLinea IN(" & PLineas & ")" & vbCrLf
					End If
				End If

		End Select

		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Return 0
		End Try


	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="ptabla"></param>
	''' <param name="Porden"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function PrimerRegistroClave(ByVal ptabla As String, ByVal Porden As Byte) As String
		Dim cmd As New Cl_EjecutarSQL
		Dim cmdtipod As New Cl_EjecutarSQL
		Dim n, i As Int32
		Dim dt As DataTable
		Dim MstrDato As String
		Dim Strsql As String
		Dim CClave(0) As String
		Cl_Funciones.TablaCampo(ptabla, CClave, "", "", 0)
		PrimerRegistroClave = ""
		Strsql = "select Top 1 " & CClave(0) & vbCrLf
		Strsql += "From " & ptabla & vbCrLf
		Strsql += "Order By " & CClave(0) & vbCrLf
		If Porden = 1 Then
			Strsql += "Desc" & vbCrLf
		Else
			Strsql += "Asc" & vbCrLf
		End If
		dt = cmd.SelectSql(Strsql)
		n = dt.Rows.Count
		If n = 0 Then
		Else
			For i = 0 To n - 1
				MstrDato = dt.Rows(i).Item(0).ToString
				PrimerRegistroClave = MstrDato
			Next
		End If

	End Function

	''' <summary>
	''' !!! Carga el combo de datos de búsqueda
	''' </summary>
	''' <param name="pcboLlenar">combo a llenar</param>
	''' <param name="dst">Un dataset</param>
	''' <param name="ntabla">nombre de la tabla del dataset</param>
	''' <param name="ncampo">Nombre del campo</param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CargarComboBusqueda(ByRef pcboLlenar As System.Windows.Forms.ComboBox, ByRef dst As DataSet, ByVal ntabla As String, ByVal ncampo As String)
		Dim n, i As Int32
		Dim dt As DataTable
		Dim MstrDato As String
		dt = dst.Tables(ntabla)
		n = dt.Rows.Count
		If n = 0 Then
			' No se ha encontrado ningún registro que coincida con la selección
		Else
			For i = 0 To n - 1
				MstrDato = dt.Rows(i).Item(ncampo).ToString
				pcboLlenar.Items.Add(MstrDato)
			Next
		End If
	End Sub


	'Public Shared Function EjecutaInstruccion(ByVal PStrSql As String, ByVal PbytMensaje As Byte) As String
	'	Dim Cmd As New Cl_EjecutarSQL
	'	Cl_Versiones.EstablecerConfiguracionRegional()
	'	Dim Ejecuta As String

	'	Try
	'		Ejecuta = Cmd.EjecutarSql(PStrSql)

	'		If Ejecuta <> "OK" Then
	'			'Si es una aplicativo diferente del ERP o Servicios Web genera la excepcion para tratarla por este aplicativo 
	'			If (Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30) And PbytMensaje = 1 Then
	'				Throw New ApplicationException(Ejecuta)
	'			Else
	'				If PbytMensaje = 1 Then
	'					Ejecuta = Ejecuta & vbCrLf & vbCrLf & vbCrLf & PStrSql


	'					Cl_FuncionesForms.MensajeError(Ejecuta)
	'				End If
	'			End If


	'		End If
	'		Return Ejecuta
	'	Catch ex As Exception
	'		If (Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30) And PbytMensaje = 1 Then
	'			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
	'		Else
	'			Return ""
	'		End If
	'	End Try
	'End Function
	Public Shared Function EjecutaInstruccion(ByVal PStrSql As String, ByVal PbytMensaje As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Cmd As New Cl_EjecutarSQL()
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL(obj_variables_globales)
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		Cl_Versiones.EstablecerConfiguracionRegional()
		Dim Ejecuta As String

		Try
			Ejecuta = Cmd.EjecutarSql(PStrSql, False, 0, obj_variables_globales)

			If Ejecuta <> "OK" Then
				'Si es una aplicativo diferente del ERP o Servicios Web genera la excepcion para tratarla por este aplicativo 
				If (IdAplicativo >= 23 And IdAplicativo < 30) And PbytMensaje = 1 Then
					Throw New ApplicationException(Ejecuta)
				Else
					If PbytMensaje = 1 Then
						Ejecuta = Ejecuta & vbCrLf & vbCrLf & vbCrLf & PStrSql
						Cl_FuncionesForms.MensajeError(Ejecuta)
					End If
				End If


			End If
			Return Ejecuta
		Catch ex As Exception
			If (IdAplicativo >= 23 And IdAplicativo < 30) And PbytMensaje = 1 Then
				Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
			Else
				Return ""
			End If
		End Try
	End Function
	Public Shared Function EjecutaInstruccionRegistros(ByVal PStrSql As String, ByVal PbytMensaje As Byte) As String
		Dim Cmd As New Cl_EjecutarSQL
		Dim Ejecuta As String = ""
		Dim Registros As Integer
		Dim CodErr As Integer

		Try

			Cmd.EjecutarSqlRegistros(PStrSql, Ejecuta, CodErr, Registros)

			If Ejecuta <> "OK" Then
				If PbytMensaje = 1 Then
					Cl_FuncionesForms.MensajeError(Ejecuta)
				End If

			End If
			Return Registros
		Catch ex As Exception
			Return ""
		End Try
	End Function

	''' <summary>
	''' Ejecuta instrucción Wap
	''' </summary>
	''' <param name="PStrSql">Sentencia SQL</param>
	''' <param name="PbytMensaje">Mensaje</param>
	''' <relation>Datos</relation>
	''' <returns>"OK" si la instrucción Wap se ejecutó con éxito</returns>
	''' <remarks><see>
	'''    EjecutarSql
	'''    Cl_FuncionesForms.MensajeError
	''' </see></remarks>
	Public Shared Function EjecutaInstruccionWap(ByVal PStrSql As String, ByVal PbytMensaje As Byte) As String
		Dim Cmd As New Cl_EjecutarSQL(3)
		Dim Ejecuta As String

		Try
			Ejecuta = Cmd.EjecutarSql(PStrSql)

			If Ejecuta <> "OK" Then
				If PbytMensaje = 1 Then
					Cl_FuncionesForms.MensajeError(Ejecuta)
				End If

			End If
			Return Ejecuta
		Catch ex As Exception
			Return ""
		End Try
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Forma"></param>
	''' <param name="Ptabla"></param>
	''' <param name="Pcombo"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub LlenarComboTablaFija(Forma As Form, ByVal Ptabla As String, ByRef Pcombo As HgiCombo)
		Select Case LCase(Ptabla)
			Case LCase("Estado")
				Pcombo.Properties.Items.Add("Activo")
				Pcombo.Properties.Items.Add("Inactivo")
			Case LCase("EstadoCivil")
				Pcombo.Properties.Items.Add("Casado")
				Pcombo.Properties.Items.Add("Soltero")
				Pcombo.Properties.Items.Add("Separado")
			Case LCase("Sexo")
				Pcombo.Properties.Items.Add("Macho")
				Pcombo.Properties.Items.Add("Hembra")
			Case LCase("AutenticacionSql")
				Pcombo.Properties.Items.Add("Autenticación Windows")
				Pcombo.Properties.Items.Add("Autenticación SQL")
			Case Else
				Cl_FuncionesForms.MensajeCritico("Tabla Fija no Asignada" & vbCrLf & Ptabla)
		End Select
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Forma"></param>
	''' <param name="PTabla"></param>
	''' <param name="Pcodigo"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function TablaFijaNombre(Forma As Form, ByVal PTabla As String, ByVal Pcodigo As Integer) As String
		TablaFijaNombre = ""
		Select Case LCase(PTabla)
			Case LCase("Estado")
				Select Case Pcodigo
					Case 0
						Return "Inactivo"
					Case 1
						Return "Activo"

				End Select
			Case LCase("EstadoCivil")
				Select Case Pcodigo
					Case 1
						Return "Casado"
					Case 2
						Return "Soltero"
					Case 3
						Return "Separado"
				End Select
			Case LCase("Sexo")
				Select Case Pcodigo
					Case 1
						Return "Macho"
					Case 2
						Return "Hembra"
				End Select

			Case LCase("AutenticacionSql")
				Select Case Pcodigo
					Case 0
						Return "Autenticación Windows"
					Case 1
						Return "Autenticación SQL"
				End Select
			Case Else
				Cl_FuncionesForms.MensajeCritico("Tabla Fija no Asignada" & vbCrLf & PTabla)
		End Select
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="forma"></param>
	''' <param name="Ptabla"></param>
	''' <param name="PNombre"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function TablaFijaCodigo(forma As Form, ByVal Ptabla As String, ByVal PNombre As String) As Integer
		TablaFijaCodigo = 0
		Select Case LCase(Ptabla)
			Case LCase("Estado")

				Select Case PNombre
					Case "Inactivo"
						Return 0
					Case "Activo"
						Return 1

				End Select
			Case LCase("EstadoCivil")

				Select Case PNombre
					Case "Casado"
						Return 1
					Case "Soltero"
						Return 2
					Case "Separado"
						Return 3
				End Select
			Case LCase("Sexo")
				Select Case PNombre
					Case "Macho"
						Return 1
					Case "Hembra"
						Return 2
				End Select

			Case LCase("AutenticacionSql")
				Select Case PNombre
					Case "Autenticación Windows"
						Return 0
					Case "Autenticación SQL"
						Return 1
				End Select

			Case Else
				Cl_FuncionesForms.MensajeCritico("Tabla Fija no Asignada" & vbCrLf & Ptabla)
		End Select
	End Function

	''' <summary>
	''' Obtiene el nombre del equipo (Computadora) físico
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Nombre equipo</returns>
	''' <remarks><see>
	'''    Cl_Funciones.DesplegarError
	''' </see></remarks>
	Public Shared Function GetNombreEquipo(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Eq As String
		Try
			Eq = System.Environment.MachineName
		Catch ex As Exception
			Eq = ""
			Cl_Funciones.DesplegarError(ex, "", obj_variables_globales)
		End Try
		Return Eq
	End Function

	''' <summary>
	''' Obtiene el serial de un equipo
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Serial equipo</returns>
	''' <remarks><see>
	'''    ValidaSerial
	'''    Cl_Funciones.GetSerialBoard
	'''    Cl_Funciones.GetSerialBios
	'''    Cl_Funciones.GetSerialDiscoV2
	'''    Cl_Funciones.GetSerialProcesador
	'''    Cl_Funciones.GetNombreEquipo
	'''    Cl_Funciones.DesplegarError
	''' </see></remarks>
	Public Shared Function GetIdEquipo() As String
		Dim ControlSerial As Byte = Cl_VariablesGlobales.ModoControlSerial
		Dim Serial As String
		Try

			Serial = ""
			Select Case ControlSerial
				Case 0
					If ValidaSerial(Serial) = False Then
						Serial = Cl_Funciones.GetSerialBoard
					End If
					If ValidaSerial(Serial) = False Then
						Serial = Cl_Funciones.GetSerialBios()

					End If
					If ValidaSerial(Serial) = False Then
						Serial = Cl_Funciones.GetSerialDisco
					End If
					If ValidaSerial(Serial) = False Then
						Serial = Cl_Funciones.GetSerialProcesador
					End If
				Case 1, 2
					If ValidaSerial(Serial) = False Then
						Serial = Cl_Funciones.GetSerialDisco
					End If
					If ValidaSerial(Serial) = False Then
						Serial = Cl_Funciones.GetSerialTarjRed
					End If
			End Select

			If ValidaSerial(Serial) = False Then
				Serial = Cl_Funciones.GetNombreEquipo
			End If




		Catch ex As Exception
			Serial = ""
			Cl_Funciones.DesplegarError(ex)
		End Try
		'If ValidaSerial(Serial) = False Then
		'Serial = Cl_Funciones.GetSerialProcesador1
		'End If
		Return Serial
	End Function


	''' <summary>
	''' Valida un serial
	''' </summary>
	''' <param name="PSerial">Serial</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el serial es válido</returns>
	''' <remarks><see>
	'''    Cl_FuncionesTexto.TieneCaracteresEspeciales
	'''    Cl_Funciones.DesplegarError
	''' </see></remarks>
	Public Shared Function ValidaSerial(PSerial As String) As Boolean
		Try


			ValidaSerial = True
			Select Case PSerial
				Case "N/A", "", " ", "0", "00000000"
					ValidaSerial = False
			End Select
			If Left(UCase(PSerial), 5) = "TO BE" Then
				ValidaSerial = False
			End If
			'If InStr(">", PSerial) > 0 Then
			'    ValidaSerial = False
			'End If
			'If InStr("Ý", PSerial) > 0 Then
			'    ValidaSerial = False
			'End If
			If Cl_FuncionesTexto.TieneCaracteresEspeciales(PSerial) = True Then
				ValidaSerial = False
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Function

	''' <summary>
	''' Obtiene el serial de la board de un equipo
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Serial de la board del equipo</returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialBoard() As String
		Dim SerialBoard As String = ""

		Try
			Dim mos As New ManagementObjectSearcher("root\CIMV2", "SELECT * FROM Win32_BaseBoard")
			For Each mo As ManagementObject In mos.Get()
				SerialBoard = mo.GetPropertyValue("SerialNumber").ToString
			Next
		Catch ex As Exception
		End Try
		SerialBoard = SerialBoard.Trim

		'SerialBoard = Cl_FuncionesTexto.SoloNumerosYLetras(SerialBoard)
		Return SerialBoard
	End Function

	''' <summary>
	''' Obtiene el serial del procesador de un equipo
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Serial del procesador del equipo</returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialProcesador() As String
		Dim SerialProcesador As String = ""

		Try
			Dim mos As New ManagementObjectSearcher("root\CIMV2", "SELECT * FROM Win32_Processor")
			'Dim mos As New ManagementObjectSearcher("root\CIMV2", "SELECT * FROM Win32_NetworkAdapter")

			For Each mo As ManagementObject In mos.Get()
				SerialProcesador = mo.GetPropertyValue("ProcessorID").ToString
				'SerialBoard = mo.GetPropertyValue("DeviceId").ToString
			Next
		Catch ex As Exception
		End Try
		SerialProcesador = SerialProcesador.Trim
		'SerialBoard = Cl_FuncionesTexto.SoloNumerosYLetras(SerialBoard)

		Return SerialProcesador
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialTarjRed() As String
		Dim SerialTarjetaRed As String = ""

		Try


			'MessageBox.Show(System.Environment.UserName)

			'MessageBox.Show(SystemInformation.ComputerName())

			'Dim disco As New System.Management.ManagementObject("Win32_LogicalDisk.DeviceId='C:'")
			'MessageBox.Show("VolumeSerialNumber = " & disco("VolumeSerialNumber"))

			Dim moa As System.Management.ManagementObject
			Dim moq As System.Management.ObjectQuery = New System.Management.ObjectQuery("select * from Win32_NetworkAdapter")
			Dim mosA As New System.Management.ManagementObjectSearcher(moq)
			For Each moa In mosA.Get()
				'MessageBox.Show("MACAddress = " & moa("MACAddress"))
			Next moa

			Dim mosB As New ManagementObjectSearcher("root\CIMV2", "SELECT * FROM Win32_NetworkAdapter")

			For Each moB As ManagementObject In mosB.Get()
				'SerialBoard = mo.GetPropertyValue("ProcessorID").ToString
				SerialTarjetaRed = moB.GetPropertyValue("DeviceId").ToString
				'MessageBox.Show(SerialTarjetaRed)
				SerialTarjetaRed = moB.GetPropertyValue("PNPDeviceID").ToString
				'MessageBox.Show(SerialTarjetaRed)
				SerialTarjetaRed = moB.GetPropertyValue("MACAddress").ToString
				'MessageBox.Show(SerialTarjetaRed)
				SerialTarjetaRed = moB.GetPropertyValue("PermanentAddress").ToString
				'MessageBox.Show(SerialTarjetaRed)
			Next
		Catch ex As Exception
		End Try
		SerialTarjetaRed = SerialTarjetaRed.Trim
		'SerialBoard = Cl_FuncionesTexto.SoloNumerosYLetras(SerialBoard)

		Return SerialTarjetaRed
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialBoard_V2() As String
		' Get the Windows Management Instrumentation object.
		Dim wmi As Object = GetObject("WinMgmts:")

		' Get the "base boards" (mother boards).
		Dim serial_numbers As String = ""
		Dim mother_boards As Object =
			wmi.InstancesOf("Win32_BaseBoard")
		For Each board As Object In mother_boards
			serial_numbers &= ", " & board.SerialNumber
		Next board
		If serial_numbers.Length > 0 Then serial_numbers =
			serial_numbers.Substring(2)

		Return serial_numbers

	End Function

	''' <summary>
	''' Obtiene el serial del disco duro de un equipo
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Serial del disco duro del equipo</returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialDisco() As String
		Dim Msg As String
		Dim ObjetoWMI As Object
		Dim Disco As Object
		Dim Discos As Object
		GetSerialDisco = ""
		ObjetoWMI = GetObject("WINMGMTS:")
		'Discos = ObjetoWMI.InstancesOf("Win32_PhysicalMedia")
		Discos = ObjetoWMI.InstancesOf("Win32_PhysicalMedia='\\\\.\\PHYSICALDRIVE0")
		For Each Disco In Discos
			Msg = "Caption: " & Disco.caption & vbCrLf
			Msg += "Descripcion" & Disco.Description & vbCrLf
			Msg += "Serie Fabrica: " & Disco.SerialNumber & vbCrLf
			Msg += "Name: " & Disco.name & vbCrLf
			Msg += "Status: " & Disco.Status & vbCrLf
			Msg += "Sku: " & Disco.SKU & vbCrLf
			Msg += "PoweredOn: " & Disco.PoweredOn & vbCrLf
			Msg += "Removable: " & Disco.Removable & vbCrLf
			Msg += "MediaType: " & Disco.MediaType & vbCrLf
			Msg += "Capacity: " & Disco.Capacity & vbCrLf


			'MsgBox(Msg)
			Try
				GetSerialDisco = Disco.serialnumber
			Catch ex As Exception

			End Try




		Next

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialDisco_V2() As String
		Try



			Dim tmpStr2 As String = ""
			Dim myScop As New Management.ManagementScope("\\" & Environment.MachineName & "\root\cimv2")
			'Dim oQuer As New Management.SelectQuery("SELECT * FROM WIN32_DiskDrive")
			Dim oQuer As New Management.SelectQuery("SELECT * FROM Win32_PhysicalMedia")
			'Dim oQuer As New Management.SelectQuery("SELECT * FROM Win32_DiskDrivePhysicalMedia")

			Dim oResult As New Management.ManagementObjectSearcher(myScop, oQuer)

			Dim oIte As Management.ManagementObject
			Dim oPropert As Management.PropertyData
			Try


				Dim disco As New System.Management.ManagementObject("Win32_LogicalDisk.DeviceId='C:'")
				'MessageBox.Show("VolumeSerialNumber = " & disco("VolumeSerialNumber"))



				For Each oIte In oResult.Get()

					For Each oPropert In oIte.Properties

						If Not oPropert.Value Is Nothing AndAlso oPropert.Name = "SerialNumber" Then

							tmpStr2 = oPropert.Value.ToString


							'Return tmpStr2

							'Exit For

						End If

					Next

				Next

			Catch ex As Exception
				'Cl_Funciones.DesplegarError(ex)

			End Try
			tmpStr2 = tmpStr2.Trim

			'tmpStr2 = Cl_FuncionesTexto.SoloNumerosYLetras(tmpStr2)
			Return tmpStr2

		Catch ex As Exception
			Return ""
		End Try
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialDisco_V3() As String
		Try

			Dim Msg As String

			Dim SerialDisco As String = ""
			Dim myScop As New Management.ManagementScope("\\" & Environment.MachineName & "\root\cimv2")
			'Dim oQuer As New Management.SelectQuery("SELECT * FROM WIN32_DiskDrive")

			'Dim oQuer As New Management.SelectQuery("SELECT * FROM Win32_DiskDrivePhysicalMedia")
			'Dim oQuer As New Management.SelectQuery("SELECT * FROM Win32_PhysicalMedia")
			Dim oQuer As New Management.SelectQuery("SELECT * FROM Win32_PhysicalMedia WHERE Tag = '\\\\.\\PHYSICALDRIVE0'")


			Dim oResult As New Management.ManagementObjectSearcher(myScop, oQuer)

			Dim oIte As Management.ManagementObject
			Try


				'Dim disco As New System.Management.ManagementObject("Win32_LogicalDisk.DeviceId='C:'")
				'MessageBox.Show("VolumeSerialNumber = " & disco("VolumeSerialNumber"))


				Msg = ""
				For Each oIte In oResult.Get()
					SerialDisco = oIte.Properties("SerialNumber").Value.ToString
					Try
						Msg = "Caption: " & oIte("Caption1") & vbCrLf
					Catch ex As Exception

					End Try
					Try
						Msg += "Descripcion" & oIte("Description") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "Serie Fabrica: " & oIte("SerialNumber") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "Name: " & oIte("Name") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "Status: " & oIte("Status") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "SKU: " & oIte("SKU") & vbCrLf
					Catch ex As Exception

					End Try


					Try
						Msg += "PoweredOn: " & oIte("PoweredOn") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "Removable: " & oIte("Removable") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "MediaType: " & oIte("MediaType") & vbCrLf
					Catch ex As Exception

					End Try

					Try
						Msg += "Capacity: " & oIte("Capacity") & vbCrLf
					Catch ex As Exception

					End Try

					'    MessageBox.Show(Msg)


				Next

			Catch ex As Exception
				'Cl_Funciones.DesplegarError(ex)

			End Try
			SerialDisco = SerialDisco.Trim

			'tmpStr2 = Cl_FuncionesTexto.SoloNumerosYLetras(tmpStr2)
			Return SerialDisco

		Catch ex As Exception
			Return ""
		End Try
	End Function

	''' <summary>
	''' Obtiene el serial de la BIOS
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Serial de la BIOS</returns>
	''' <remarks></remarks>
	Public Shared Function GetSerialBios() As String
		'Declaramos una coleccion del tipo ArrayList
		Dim SerialBios As String = ""
		Try
			Dim mos2 As New ManagementObjectSearcher("root\CIMV2", "SELECT * FROM Win32_BIOS")
			For Each mo As ManagementObject In mos2.Get()
				SerialBios = mo.GetPropertyValue("SerialNumber").ToString
			Next
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			'Return SerialBios
		End Try
		SerialBios = SerialBios.Trim
		'SerialBios = Cl_FuncionesTexto.SoloNumerosYLetras(SerialBios)

		Return SerialBios
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetFabricanteBoard() As String
		'Declaramos una coleccion del tipo ArrayList
		Dim FabricanteBorad As String = ""
		Dim mos As New ManagementObjectSearcher("root\CIMV2",
										"SELECT * FROM Win32_BaseBoard")
		For Each mo As ManagementObject In mos.Get()
			Try
				FabricanteBorad = mo.GetPropertyValue("Manufacturer").ToString
			Catch
			End Try
		Next
		Return FabricanteBorad
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetModeloBoard() As String
		'Declaramos una coleccion del tipo ArrayList
		Dim ModeloBorad As String = ""
		Dim mos As New ManagementObjectSearcher("root\CIMV2",
										"SELECT * FROM Win32_BaseBoard")
		For Each mo As ManagementObject In mos.Get()
			Try
				ModeloBorad = mo.GetPropertyValue("Product").ToString
			Catch
			End Try
		Next
		Return ModeloBorad
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="NombreProceso"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function NroIntanciasPrograma(ByVal NombreProceso As String) As Integer
		'Obtener un proceso por nombre
		Dim ps() As Process = Process.GetProcessesByName(Process.GetCurrentProcess.ProcessName)
		'Dim ps As Process = Process.GetCurrentProcess()
		'Return ps.Id
		Return ps.Length
		MessageBox.Show(ps.Length)

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Forma"></param>
	''' <param name="NombreProceso"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function DetenerProceso(Forma As Form, ByVal NombreProceso As String) As Boolean
		'Obtener un proceso por nombre
		Dim ps() As Process = Process.GetProcessesByName(NombreProceso)
		If ps.Length > 0 Then
			'MessageBox.Show(Cl_VariablesGlobales.FormaActual,"Hay {0} instancias de Word" & ps.Length)
			'MessageBox.Show(ps(0).MainModule.FileName)
			'MessageBox.Show(ps(0).MainModule.ModuleMemorySize)
			'MessageBox.Show(ps(0).MainWindowTitle)
			MessageBox.Show(ps(0).TotalProcessorTime.Duration.TotalHours)

			Try
				'    Dim procesos() As Process = Process.GetProcessesByName("Mantenimiento")
				'    ' pedir confirmación de lo que se va a hacer...
				'    Dim s As String = String.Format("¿Quieres detener el proceso '{0}' iniciado el: {1}?", "Mantenimiento", procesos(0).StartTime.ToString("dd/MM/yyyy HH:mm:ss"))
				'    If MessageBox.Show(s, "Detener un proceso", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
				ps(0).CloseMainWindow()
				If ps(0).HasExited = False Then
					ps(0).Kill()
					ps(0).Close()
					Return True
				End If

			Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico("Error al detener el proceso:" & vbCrLf & ex.Message)
				Return False
			End Try
		End If
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PBolNegrilla"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function TipoDeletraFuenteInf(ByVal PBolNegrilla As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As System.Drawing.Font
		Dim Fuente As String
		Dim TamFuente As Single
		Try
			Fuente = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre", obj_variables_globales)
			TamFuente = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano", obj_variables_globales)

			If PBolNegrilla Then
				TipoDeletraFuenteInf = New System.Drawing.Font(Fuente, TamFuente, System.Drawing.FontStyle.Bold)
			Else
				TipoDeletraFuenteInf = New System.Drawing.Font(Fuente, TamFuente)
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			TipoDeletraFuenteInf = Nothing


		End Try
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PBolNegrilla"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function TipoDeletraFuenteDoc(ByVal PBolNegrilla As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As System.Drawing.Font
		Dim Fuente As String
		Dim TamFuente As Single

		Fuente = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteDocNom", obj_variables_globales)
		TamFuente = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteDocTam", obj_variables_globales)

		If PBolNegrilla Then
			TipoDeletraFuenteDoc = New System.Drawing.Font(Fuente, TamFuente, System.Drawing.FontStyle.Bold)
		Else
			TipoDeletraFuenteDoc = New System.Drawing.Font(Fuente, TamFuente)
		End If
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PBolNegrilla"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function Tipodeletra(ByVal PBolNegrilla As Boolean) As System.Drawing.Font
		'TipoDeletra = New System.Drawing.Font("Tahoma", 8.25)
		If PBolNegrilla Then
			Tipodeletra = New System.Drawing.Font("Arial", 8, System.Drawing.FontStyle.Bold)
		Else
			Tipodeletra = New System.Drawing.Font("Arial", 15)
		End If
	End Function

	''' <summary>
	''' Valida registro
	''' </summary>
	''' <param name="Ptabla">Tabla</param>
	''' <param name="Pcampo">Campo</param>
	''' <param name="PValor">Valor</param>
	''' <param name="PValor1">Valor</param>
	''' <param name="PCeros">True o False</param>
	''' <param name="PPermiteDatoCero">Valor</param>
	''' <relation></relation>
	''' <returns>True si la validación del registro fue exitosa</returns>
	''' <remarks><see>
	'''    Cl_Funciones.RegistroTabla
	''' </see></remarks>
	Public Shared Function ValidaRegistro(ByVal Ptabla As String, ByVal Pcampo As String, ByVal PValor As String, ByVal PValor1 As String, ByVal PCeros As Boolean, PPermiteDatoCero As Byte) As Boolean
		Dim Registros As Long
		ValidaRegistro = True
		If PCeros = False Then
			PPermiteDatoCero = 1
		End If
		If Ptabla <> "" Then
			'Des = Cl_Funciones.NombrexClave(Ptabla, PValor, PValor1, "0", "")
			Registros = Cl_Funciones.RegistroTablaClave(Ptabla, PValor, PValor1, "0", "", PPermiteDatoCero)

			If Registros = 0 Then
				Return False
			End If
		End If

	End Function

	''' <summary>
	''' ??? (Asigna ancho y tabla al campo)
	''' </summary>
	''' <param name="PstrCampo">Campo</param>
	''' <param name="PintAncho">Ancho</param>
	''' <param name="PstrFomato">Formato</param>
	''' <param name="PIntAlin">!!!</param>
	''' <param name="PStrTablaM">Tabla</param>
	''' <param name="PDes">Descripción</param>
	''' <relation>Datos</relation>
	''' <remarks></remarks>
	Public Shared Sub DatosCampo(ByVal PstrCampo As String, ByRef PintAncho As Integer, ByRef PstrFomato As String, ByRef PIntAlin As Integer, ByRef PStrTablaM As String, ByRef PDes As String)
		Select Case LCase(PstrCampo)
			Case "animal"
				PintAncho = 70
				PStrTablaM = "TblAnimales"
			Case "banco"
				PintAncho = 50
				PStrTablaM = "TblBancos"
			Case "base"
				PintAncho = 70
			Case "bodega"
				PintAncho = 70
				PStrTablaM = "TblBodegas"
			Case "calor"
				PintAncho = 43
			Case "cantidad"
				PintAncho = 65

			Case "ccosto"
				PintAncho = 55
				PStrTablaM = "TblCCosto"
			Case "cpto"
				PintAncho = 45
				PStrTablaM = "TblConceptosPago"
				PDes = "Concepto de pago"

			Case "conceptoded", "concepto"
				PintAncho = 70
				PStrTablaM = "TblConceptosNom"
				PDes = "Concepto de pago"

			Case "cria"
				PintAncho = 37
				PDes = "Codigo de la Cria"
			Case "cuenta"
				PintAncho = 70
				PStrTablaM = "TblPlancontable"
				PDes = "Codigo cuenta contable"
			Case "cuota"
				PintAncho = 50
				PDes = "Cuota"
			Case "datfechahora"
				PintAncho = 100
				PDes = "Fecha y hora"
				PstrFomato = "G"

			Case "descripcion"
				PintAncho = 150
			Case "doc"
				PintAncho = 50
				PDes = "Numero de documento"
			Case "documento"
				PintAncho = 75
				PDes = "Numero de Documento"
			Case "docref"
				PintAncho = 60
				PDes = "Documento Referencia"
			Case "edad"
				PintAncho = 45
				PDes = "Edad"
			Case "ean"
				PintAncho = 90
				PDes = "Codigo Ean Asiganado"
			Case "fecha"
				PintAncho = 78

			Case "fechaparto"
				PintAncho = 77
			Case "fechapalpacion"
				PintAncho = 76
				PDes = "Fecha en que se realizó la palpacion"
			Case "fechapparto"
				PintAncho = 76
				PDes = "Fecha posible de parto"
			Case "fechaprogsecado"
				PintAncho = 76
				PDes = "Fecha programada para el secado del animal"
			Case "fechasecado"
				PintAncho = 76
				PDes = "Fecha Real del secado del animal"
			Case "fechaservicio"
				PintAncho = 76
				PDes = "Fecha del Servicio"
			Case "formato"
				PintAncho = 70

			Case "fpago"
				PintAncho = 50
				PDes = "Forma de pago"
				PStrTablaM = "TblFormasdePago"
			Case "grupo"
				PintAncho = 50
				PDes = "Grupo"
			Case "idformato"
				PintAncho = 70
				PDes = "Codigo del formato"

			Case "marca"
				PintAncho = 48
				PStrTablaM = "TblReferenciaMarca"
			Case "n"
				PintAncho = 30
				PDes = "Naturaleza"
			Case "nombre"
				PintAncho = 150
			Case "observaciones"
				PintAncho = 150
			Case "parto"
				PintAncho = 44
			Case "pdes"
				PintAncho = 50
			Case "peso"
				PintAncho = 45
			Case "producto"
				PintAncho = 70
				PStrTablaM = "TblProductos"
			Case "promedio"
				PintAncho = 70
				PstrFomato = "n2"
			Case "porcentaje", "pje", "tasa"
				PintAncho = 70
				PstrFomato = "p2"
			Case "propietario"
				PintAncho = 70


			Case "reproductor"
				PintAncho = 78
				PDes = "Codigo del reproductor"
			Case "subccosto"
				PintAncho = 75
				PStrTablaM = "TblSubCCosto"
			Case "Saldo"
				PintAncho = 80

			Case "sucursal"
				PintAncho = 60
				PStrTablaM = "TblSucursales"
			Case "tercero"
				PintAncho = 70
				PDes = "Tercero"
				PStrTablaM = "TblTerceros"

			Case "tipo"
				PintAncho = 40
			Case "tr"
				PintAncho = 30
				PDes = "Transacción"
			Case "utilidadponderada"
				PintAncho = 80
				PstrFomato = "p2"
			Case "valor"
				PintAncho = 70

			Case "vendedor"
				PintAncho = 70
				PStrTablaM = "TblVendedores"
			Case "vriva"
				PintAncho = 80
			Case "vrdes"
				PintAncho = 80


			Case "vrtotal"
				PintAncho = 80
			Case "vrunitario"
				PintAncho = 80


			Case Else
				Select Case Left(LCase(PstrCampo), 10)
					Case "porcentaje"
						PintAncho = 70
						PstrFomato = "p2"
					Case Else
						PintAncho = 70
						PStrTablaM = ""
						PDes = PstrCampo
				End Select






		End Select
	End Sub

	''' <summary>
	''' Obtiene datos fijos para combos múltiples
	''' </summary>
	''' <param name="ndatos">Datos</param>
	''' <relation>Utilidades</relation>
	''' <returns>Código, descripción y valor</returns>
	''' <remarks></remarks>
	Public Shared Function GetDatosFijos(ByVal ndatos As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Array
		Dim datos As Cl_Tabla() = Nothing
		datos = New Cl_Tabla(1) {}

		Dim TerParametro2 As String = Cl_VariablesGlobales.TerParametro2
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

		If Not IsNothing(obj_variables_globales) Then
			TerParametro2 = obj_variables_globales.TerParametro2
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		Select Case ndatos
			Case "GanActividades"
				ReDim datos(9)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Servicio", 0)
				datos(2) = New Cl_Tabla(2, "Parto", 0)
				datos(3) = New Cl_Tabla(3, "Primer Celo", 0)
				datos(4) = New Cl_Tabla(4, "Celo", 0)
				datos(5) = New Cl_Tabla(5, "Palpacion", 0)
				datos(6) = New Cl_Tabla(6, "Sincronizacion", 0)
				datos(7) = New Cl_Tabla(7, "Secado", 0)
				datos(8) = New Cl_Tabla(8, "Pre-Parto", 0)
				datos(9) = New Cl_Tabla(9, "SinClasificar", 0)
			Case "AceptacionAdquiriente"
				'ReDim datos(3)
				'datos(0) = New Cl_Tabla(0, "Pendiente", 0)
				'datos(1) = New Cl_Tabla(1, "Aprobado", 0)
				'datos(2) = New Cl_Tabla(2, "Rechazo", 0)
				'datos(3) = New Cl_Tabla(3, "Aprobado tácito", 0)

				ReDim datos(7)
				datos(0) = New Cl_Tabla(0, "Pendiente", 0)
				datos(1) = New Cl_Tabla(1, "Acuse de Recibo", 1)
				datos(2) = New Cl_Tabla(2, "Reclamo de la Factura", 2)
				datos(3) = New Cl_Tabla(3, "Aceptación Tácita", 3)
				datos(4) = New Cl_Tabla(4, "Recibo del Bien y/o prestación serv", 4)
				datos(5) = New Cl_Tabla(5, "Aceptación Expresa", 5)
				datos(6) = New Cl_Tabla(6, "Inscripción de la factura electrónica", 6)
				datos(7) = New Cl_Tabla(7, "Endoso en propiedad", 7)

			Case "ActualizaConsecutivo"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Grabar Documento", 0)
				datos(1) = New Cl_Tabla(1, "Cargar Documento", 0)
				datos(2) = New Cl_Tabla(2, "Imprimir Documento", 0)

			Case "AjusteValor"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Valor 1", 0)
				datos(2) = New Cl_Tabla(2, "Valor 2", 0)
				datos(3) = New Cl_Tabla(3, "Valor 3", 0)
				datos(4) = New Cl_Tabla(4, "Valor 4", 0)

			Case "AIU"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "AIU", 0)
				datos(2) = New Cl_Tabla(2, "Administracion", 0)
				datos(3) = New Cl_Tabla(3, "Imprevistos", 0)
				datos(4) = New Cl_Tabla(4, "Bolsa", 0)
				datos(5) = New Cl_Tabla(5, "Bebidas Azucaradas", 0)

			Case "AsignaFactor"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Dato 3", 0)
				datos(2) = New Cl_Tabla(2, "Lote", 0)

			Case "AplicaValor1Transaccion"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Anticipos", 0)
				datos(2) = New Cl_Tabla(2, "Cargos", 0)
				datos(3) = New Cl_Tabla(3, "Descuentos", 0)
				datos(4) = New Cl_Tabla(99, "AIU", 0)

			Case "AplicaValoresTransaccion"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Anticipos", 0)
				datos(2) = New Cl_Tabla(2, "Cargos", 0)
				datos(3) = New Cl_Tabla(3, "Descuentos", 0)


			Case "Aplicativos"
				ReDim datos(20)
				datos(0) = New Cl_Tabla(1, "HGInet Administrativo", 0)
				datos(1) = New Cl_Tabla(2, "HGInet Contable", 0)
				datos(2) = New Cl_Tabla(3, "HGInet Nómina", 0)
				datos(3) = New Cl_Tabla(4, "HGInet POS", 0)
				datos(4) = New Cl_Tabla(6, "HGInet Ganadero", 0)
				datos(5) = New Cl_Tabla(10, "HGInet Movil", 0)
				datos(6) = New Cl_Tabla(11, "HGInet Servicios Web", 0)
				datos(7) = New Cl_Tabla(12, "HGI CRM", 0)
				datos(8) = New Cl_Tabla(13, "HGInet Factura Electrónica", 0)
				datos(9) = New Cl_Tabla(18, "HGInet Backup", 0)
				datos(10) = New Cl_Tabla(19, "HGInet Email", 0)
				datos(11) = New Cl_Tabla(20, "HGInet SMS", 0)
				datos(12) = New Cl_Tabla(21, "HGInet Pagos Electrónicos", 0)
				datos(13) = New Cl_Tabla(23, "Happgi", 0)
				datos(14) = New Cl_Tabla(24, "Happgi Contable", 0)
				datos(15) = New Cl_Tabla(25, "Happgi Nomina", 0)
				datos(16) = New Cl_Tabla(26, "Happgi POS", 0)
				datos(17) = New Cl_Tabla(26, "HGI Web CRM", 0)
				datos(18) = New Cl_Tabla(30, "HGI Store", 0)
				datos(19) = New Cl_Tabla(31, "Infraestructura", 0)
				datos(20) = New Cl_Tabla(99, "HGI Print", 0)

			Case "AporteEnSLN"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Sin Aporte En SLN", 0)
				datos(1) = New Cl_Tabla(1, "Aporte Tarifa Empleador", 0)
				datos(2) = New Cl_Tabla(2, "Aporte Tarifa Completa", 0)

			Case "AsumecantidadUno"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "No Asume Cantidad", 0)
				datos(1) = New Cl_Tabla(1, "Asume Cantidad", 0)
				datos(2) = New Cl_Tabla(2, "Sugiere Cantidad", 0)
				datos(3) = New Cl_Tabla(3, "Asume Saldo Total Productos", 0)
				datos(4) = New Cl_Tabla(4, "Asume Saldo Total Lotes", 0)

			Case "BloqueoDocumentoInterfaz"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Todos", 0)
				datos(2) = New Cl_Tabla(2, "Solo Interfaz", 0)
				datos(3) = New Cl_Tabla(3, "Solo Importación", 0)


			Case "Borde"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "No", 0)
				datos(1) = New Cl_Tabla(1, "Der", 0)
				datos(2) = New Cl_Tabla(2, "Arr", 0)
				datos(3) = New Cl_Tabla(8, "Aba", 0)

			Case "CampoProdDet"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto", obj_variables_globales), 0)
				datos(2) = New Cl_Tabla(2, "Precio1", 0)

			Case "CampoTexto"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Direccion Tercero", 0)
				datos(2) = New Cl_Tabla(2, "Ciudad Tercero", 0)
			Case "CapturaCantidad"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Cantidad", 0)
				datos(1) = New Cl_Tabla(1, "Peso", 0)


			Case "CapturaPorDscto"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "No", 0)
				datos(1) = New Cl_Tabla(1, "Si", 0)
				datos(2) = New Cl_Tabla(2, "Modifica", 0)

			Case "ClasificacionNoSal"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Mera liberalidad", 0)
				datos(2) = New Cl_Tabla(2, "Pacto colectivo", 0)
				datos(3) = New Cl_Tabla(3, "Contrato", 0)
				datos(4) = New Cl_Tabla(4, "Otrosí", 0)

			Case "Coeficiente"
				ReDim datos(6)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Coeficiente 1", 0)
				datos(2) = New Cl_Tabla(2, "Coeficiente 2", 0)
				datos(3) = New Cl_Tabla(3, "Coeficiente 3", 0)
				datos(4) = New Cl_Tabla(4, "Coeficiente 4", 0)
				datos(5) = New Cl_Tabla(5, "Coeficiente 5", 0)
				datos(6) = New Cl_Tabla(11, "Area", 0)

			Case "ColorEstadoCrm"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Estado", 0)
				datos(2) = New Cl_Tabla(2, "Prioridad", 0)


			Case "CondicionEspecial"
				ReDim datos(6)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Pensionado", 0)
				datos(2) = New Cl_Tabla(2, "Extranjero", 0)
				datos(3) = New Cl_Tabla(3, "Trabajador medio tiempo", 0)
				datos(4) = New Cl_Tabla(4, "Régimen especial FFMM", 0)
				datos(5) = New Cl_Tabla(5, "Régimen de excepción", 0)
				datos(6) = New Cl_Tabla(6, "Acuerdo Cooperativo De Trabajo Asociado", 0)

			Case "ControlReferencia"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Contrato", 0)
				datos(1) = New Cl_Tabla(1, "Maestro", 0)

			Case "CorreosTipoProceso"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Cierre De caja Pos", 0)
				datos(1) = New Cl_Tabla(2, "Proceso Ubicación Lote", 0)

			Case "CostoAgregado"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "No Maneja", 0)
				datos(1) = New Cl_Tabla(1, "Promedio Valor", 0)
				datos(2) = New Cl_Tabla(2, "Promedio Cantidad", 0)


			Case "CostoAValidar"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Costo", 0)
				datos(1) = New Cl_Tabla(1, "Costo + Rentabilidad", 0)

			Case "DescuentoAplicacion"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Prioridad", 0)
				datos(1) = New Cl_Tabla(1, "Mayor", 0)
				datos(2) = New Cl_Tabla(2, "Suma", 0)
				datos(3) = New Cl_Tabla(3, "Compuesto", 0)

			Case "DescuentoPrioridad"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Promocion", 0)
				datos(2) = New Cl_Tabla(2, "Tercero", 0)
				datos(3) = New Cl_Tabla(3, "Producto", 0)
				datos(4) = New Cl_Tabla(4, "Documento", 0)
				datos(5) = New Cl_Tabla(5, "Detalle", 0)

			Case "DescuentoEncabezado"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "No", 0)
				datos(1) = New Cl_Tabla(1, "Si", 0)
				datos(2) = New Cl_Tabla(2, "Solo Tercero", 0)

			Case "DescuentoMaximoPrioridad"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Lote", 0)
				datos(2) = New Cl_Tabla(2, "Línea", 0)
				datos(3) = New Cl_Tabla(3, "Grupo", 0)
				datos(4) = New Cl_Tabla(4, "Producto", 0)

			Case "DestinoIncentivos"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "ValorPar1", 0)
				datos(2) = New Cl_Tabla(2, "ValorPar2", 0)
				datos(3) = New Cl_Tabla(3, "ValorPar3", 0)
				datos(4) = New Cl_Tabla(4, "ValorPar4", 0)

			Case "DiasSem"
				ReDim datos(6)
				datos(0) = New Cl_Tabla(1, "Lunes", 0)
				datos(1) = New Cl_Tabla(2, "Martes", 0)
				datos(2) = New Cl_Tabla(3, "Miercoles", 0)
				datos(3) = New Cl_Tabla(4, "Jueves", 0)
				datos(4) = New Cl_Tabla(5, "Viernes", 0)
				datos(5) = New Cl_Tabla(6, "Sabado", 0)
				datos(6) = New Cl_Tabla(7, "Domingo", 0)

			Case "DiasDelMes"
				ReDim datos(30)
				datos(0) = New Cl_Tabla(1, "01", 0)
				datos(1) = New Cl_Tabla(2, "02", 0)
				datos(2) = New Cl_Tabla(3, "03", 0)
				datos(3) = New Cl_Tabla(4, "04", 0)
				datos(4) = New Cl_Tabla(5, "05", 0)
				datos(5) = New Cl_Tabla(6, "06", 0)
				datos(6) = New Cl_Tabla(7, "07", 0)
				datos(7) = New Cl_Tabla(8, "08", 0)
				datos(8) = New Cl_Tabla(9, "09", 0)
				datos(9) = New Cl_Tabla(10, "10", 0)
				datos(10) = New Cl_Tabla(11, "11", 0)
				datos(11) = New Cl_Tabla(12, "12", 0)
				datos(12) = New Cl_Tabla(13, "13", 0)
				datos(13) = New Cl_Tabla(14, "14", 0)
				datos(14) = New Cl_Tabla(15, "15", 0)
				datos(15) = New Cl_Tabla(16, "16", 0)
				datos(16) = New Cl_Tabla(17, "17", 0)
				datos(17) = New Cl_Tabla(18, "18", 0)
				datos(18) = New Cl_Tabla(19, "19", 0)
				datos(19) = New Cl_Tabla(20, "20", 0)
				datos(20) = New Cl_Tabla(21, "21", 0)
				datos(21) = New Cl_Tabla(22, "22", 0)
				datos(22) = New Cl_Tabla(23, "23", 0)
				datos(23) = New Cl_Tabla(24, "24", 0)
				datos(24) = New Cl_Tabla(25, "25", 0)
				datos(25) = New Cl_Tabla(26, "26", 0)
				datos(26) = New Cl_Tabla(27, "27", 0)
				datos(27) = New Cl_Tabla(28, "28", 0)
				datos(28) = New Cl_Tabla(29, "29", 0)
				datos(29) = New Cl_Tabla(30, "30", 0)
				datos(30) = New Cl_Tabla(31, "31", 0)

			Case "DocRefDian"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "DocRef", 0)
				datos(1) = New Cl_Tabla(1, "Referencia1", 0)
				datos(2) = New Cl_Tabla(2, "Referencia2", 0)
				datos(3) = New Cl_Tabla(3, "Referencia3", 0)
				datos(4) = New Cl_Tabla(4, "Pedido", 0)
				datos(5) = New Cl_Tabla(5, "Ninguno", 0)

			Case "DocRefDianFecha"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Fecha1", 0)
				datos(2) = New Cl_Tabla(2, "Fecha2", 0)
				datos(3) = New Cl_Tabla(3, "Fecha3", 0)
				datos(4) = New Cl_Tabla(4, "Fecha4", 0)



			Case "DocVal"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Cartera", 0)
				datos(2) = New Cl_Tabla(2, "Cartera Inmueble", 0)
				datos(3) = New Cl_Tabla(3, "Cartera Inicial", 0)
				datos(4) = New Cl_Tabla(4, "Cartera I Inmueble", 0)
				datos(5) = New Cl_Tabla(5, "Cartera I Inmueble Cap", 0)
				datos(6) = New Cl_Tabla(6, "Cartera I Inmueble Int", 0)
				datos(7) = New Cl_Tabla(7, "Pagos", 0)
				datos(8) = New Cl_Tabla(8, "Pagos Inmueble", 0)
				'datos(9) = New Cl_Tabla(9, "Vr Grabado", 0)
				'datos(10) = New Cl_Tabla(10, "Vr Excento", 0)
			Case "DP"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "DPP", 0)
				datos(2) = New Cl_Tabla(2, "DPS", 0)
				datos(3) = New Cl_Tabla(3, "Tecnico", 0)
				datos(4) = New Cl_Tabla(4, "Contacto Soporte", 0)



			Case "Ediciones"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(1, "Edición Plus", 0)
				datos(1) = New Cl_Tabla(2, "Edición Estandar", 0)
				datos(2) = New Cl_Tabla(3, "Edición Avanzada", 0)
				datos(3) = New Cl_Tabla(4, "Edición Contador", 0)
				datos(4) = New Cl_Tabla(0, "Edición Express", 0)
				datos(5) = New Cl_Tabla(-1, "Edición Lite", 0)

			Case "EnvioCorreo"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Adminstrativo", 0)
				datos(1) = New Cl_Tabla(1, "Contable", 0)
				datos(2) = New Cl_Tabla(2, "Nomina", 0)

			Case "EnvioCorreoEstado"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Sin Enviar", 0)
				datos(1) = New Cl_Tabla(1, "Enviado", 0)
				datos(2) = New Cl_Tabla(2, "Bloqueado", 0)
				datos(3) = New Cl_Tabla(3, "Error Envio", 0)

			Case "EnvioSMSEstado"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Proceso exitoso", 0)
				datos(1) = New Cl_Tabla(1, "Proceso fallido", 0)
				datos(2) = New Cl_Tabla(2, "Bloqueado", 0)
				datos(3) = New Cl_Tabla(3, "Sin Enviar", 0)

			Case "Estado"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Inactivo", 0)
				datos(1) = New Cl_Tabla(1, "Activo", 0)
				datos(2) = New Cl_Tabla(2, "", 0)

			Case "EstadosCaja"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Apertura", 0)
				datos(1) = New Cl_Tabla(1, "Retiro", 0)
				datos(2) = New Cl_Tabla(2, "Cierre", 0)


			Case "EstadoCitas"
				ReDim datos(11)
				datos(0) = New Cl_Tabla(0, "Libre", 0)
				datos(1) = New Cl_Tabla(1, "Sin Acción", 0)
				datos(2) = New Cl_Tabla(2, "Trabajo", 0)
				datos(3) = New Cl_Tabla(3, "Proceso", 0)
				datos(4) = New Cl_Tabla(4, "Confirmada", 0)
				datos(5) = New Cl_Tabla(5, "Sin Confirmar", 0)
				datos(6) = New Cl_Tabla(6, "Eficaz", 0)
				datos(7) = New Cl_Tabla(7, "Cancelada", 0)
				datos(8) = New Cl_Tabla(8, "Estado 3", 0)
				datos(9) = New Cl_Tabla(9, "Estado 4", 0)
				datos(10) = New Cl_Tabla(10, "Estado 5", 0)
				datos(11) = New Cl_Tabla(11, "No Eficaz", 0)

			Case "EstadoCivil"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "Otro", 0)
				datos(1) = New Cl_Tabla(1, "Casado/a", 0)
				datos(2) = New Cl_Tabla(2, "Separado/a", 0)
				datos(3) = New Cl_Tabla(3, "Soltero/a", 0)
				datos(4) = New Cl_Tabla(4, "Viudo/a", 0)
				datos(5) = New Cl_Tabla(5, "Union Libre/a", 0)

			Case "EstadoDocumento"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "General", 0)
				datos(1) = New Cl_Tabla(2, "Anulado", 0)
				datos(2) = New Cl_Tabla(3, "Traslado", 0)
				datos(3) = New Cl_Tabla(4, "Recibir", 0)
				datos(4) = New Cl_Tabla(5, "Terminar", 0)

			Case "EstadofacturaE"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "No recibido", 0)
				datos(1) = New Cl_Tabla(100, "Recibido Plataforma", 0)
				datos(2) = New Cl_Tabla(200, "Envio DIAN", 0)
				datos(3) = New Cl_Tabla(300, "Validado DIAN", 0)
				datos(4) = New Cl_Tabla(400, "Fallido DIAN", 0)

			Case "EstadoPagosE"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Rechazado", 0)
				datos(1) = New Cl_Tabla(1, "Exitoso", 0)
				datos(2) = New Cl_Tabla(888, "Pendiente Por Iniciar", 0)
				datos(3) = New Cl_Tabla(999, "Pendiente Por Finalizar", 0)
				datos(4) = New Cl_Tabla(1000, "No Iniciado", 0)


			Case "EstadosProcesoPagosE"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Todos", 0)
				datos(1) = New Cl_Tabla(1, "Procesados", 0)
				datos(2) = New Cl_Tabla(2, "Pendientes", 0)

			Case "ExpresadoEn"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(1, "Pesos", 0)
				datos(1) = New Cl_Tabla(1000, "Miles", 0)
				datos(2) = New Cl_Tabla(1000000, "Millones", 0)

			Case "ExtensionDIAN"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Sector Salud", 0)
				datos(2) = New Cl_Tabla(2, "Sector Transporte", 0)

			Case "Factura"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Factura", 0)
				datos(2) = New Cl_Tabla(2, "Pruebas DIAN", 0)

			Case "Fechas"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Fecha1", 0)
				datos(2) = New Cl_Tabla(2, "Fecha2", 0)
				datos(3) = New Cl_Tabla(3, "Fecha3", 0)
				datos(4) = New Cl_Tabla(4, "Fecha4", 0)

			Case "FacturacionElectronica"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Producción", 0)
				datos(2) = New Cl_Tabla(2, "Habilitación", 0)




			Case "Frecuencia"
				ReDim datos(3)
				datos(0) = New Cl_Tabla("cron", "Cronómetro", 0)
				datos(1) = New Cl_Tabla("dia", "Díaria", 0)
				datos(2) = New Cl_Tabla("mes", "Mensual", 0)
				datos(3) = New Cl_Tabla("sem", "Semanal", 0)

			Case "FormaPago"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(1, "Efectivo", 0)
				datos(1) = New Cl_Tabla(2, "Cheque", 0)
				datos(2) = New Cl_Tabla(3, "Transferencia", 0)
				datos(3) = New Cl_Tabla(4, "Tarjeta", 0)
				datos(4) = New Cl_Tabla(5, "Venta Credito", 0)
				datos(5) = New Cl_Tabla(6, "Bono", 0)
				datos(6) = New Cl_Tabla(7, "Vale", 0)
				datos(7) = New Cl_Tabla(8, "Otros", 0)
				datos(8) = New Cl_Tabla(9, "Consignación", 0)

			Case "FormaPagoDian"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Por Cartera", 0)
				datos(1) = New Cl_Tabla(1, "Por Plazo", 0)

			Case "FormaPagoPColombia"
				ReDim datos(9)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "PP - Prepago - Prepayment", 0)
				datos(2) = New Cl_Tabla(2, "IV - Factura - Invoice", 0)
				datos(3) = New Cl_Tabla(3, "PD - Efectivo anticipado - Cash on delivery", 0)
				datos(4) = New Cl_Tabla(4, "PC - Efectivo - Cash", 0)
				datos(5) = New Cl_Tabla(5, "CC - Tarjeta de credito - Credit card", 0)
				datos(6) = New Cl_Tabla(6, "DD - Debito directo - Direct Debit", 0)
				datos(7) = New Cl_Tabla(7, "UN - No indentificado - Unknown", 0)
				datos(8) = New Cl_Tabla(8, "DC - Tarjeta debito - Debit card", 0)
				datos(9) = New Cl_Tabla(9, "Puntos Colombia", 0)

			Case "FormatoConsignacion"
				ReDim datos(13)
				datos(0) = New Cl_Tabla(0, "Occidente", 0)
				datos(1) = New Cl_Tabla(1, "BancolombiaPAB", 0)
				datos(2) = New Cl_Tabla(2, "Bogota", 0)
				datos(3) = New Cl_Tabla(3, "Bancafe", 0)
				datos(4) = New Cl_Tabla(4, "BancolombiaSAP", 0)
				datos(5) = New Cl_Tabla(5, "Caja Social", 0)
				datos(6) = New Cl_Tabla(6, "Davivienda", 0)
				datos(7) = New Cl_Tabla(7, "Santander", 0)
				datos(8) = New Cl_Tabla(8, "AvVillas", 0)
				datos(9) = New Cl_Tabla(9, "Colpatria", 0)
				datos(10) = New Cl_Tabla(10, "BBVA", 0)
				datos(11) = New Cl_Tabla(11, "GNB Sudameris", 0)
				datos(12) = New Cl_Tabla(12, "CorpBanca", 0)
				datos(13) = New Cl_Tabla(13, "Pichincha", 0)

			Case "GestionPedidos"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Bloqueo", 0)

			Case "GraficoAdm"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(0, "Ventas", 0)
				datos(1) = New Cl_Tabla(2, "Indicadores", 0)
				datos(2) = New Cl_Tabla(3, "Documentos", 0)
				datos(3) = New Cl_Tabla(4, "Cartera", 0)
				datos(4) = New Cl_Tabla(5, "Cuenta por Pagar", 0)
				datos(5) = New Cl_Tabla(6, "Pagos", 0)
				datos(6) = New Cl_Tabla(7, "Saldos de Inventario", 0)
				datos(7) = New Cl_Tabla(8, "Saldos de Cartera", 0)
				datos(8) = New Cl_Tabla(9, "Saldos vs Ord. Compra", 0)

			Case "GraficoCon"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Generador de Reportes", 0)
				datos(1) = New Cl_Tabla(1, "Saldos", 0)
			Case "GraficoGan"
				ReDim datos(0)
				datos(0) = New Cl_Tabla(0, "Produccion", 0)
			Case "GraficoNom"
				ReDim datos(0)
				datos(0) = New Cl_Tabla(0, "Evaluacion Desempeño", 0)

			Case "GraficoPos"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ventas", 0)
				datos(1) = New Cl_Tabla(3, "Documentos", 0)
				datos(2) = New Cl_Tabla(4, "Saldos de Inventario", 0)

			Case "GrupoLiquidacion"
				ReDim datos(18)
				datos(0) = New Cl_Tabla(1, "Salarios", 0)
				datos(1) = New Cl_Tabla(2, "Horas Extras", 0)
				datos(2) = New Cl_Tabla(3, "Honorarios", 0)
				datos(3) = New Cl_Tabla(4, "Servicios", 0)
				datos(4) = New Cl_Tabla(5, "Comisiones", 0)
				datos(5) = New Cl_Tabla(6, "Prestaciones Sociales", 0)
				datos(6) = New Cl_Tabla(7, "Viaticos", 0)
				datos(7) = New Cl_Tabla(8, "Cesantias", 0)
				datos(8) = New Cl_Tabla(9, "Otros Ingresos", 0)
				datos(9) = New Cl_Tabla(10, "Gastos de Representación", 0)
				datos(10) = New Cl_Tabla(11, "Aportes Salud", 0)
				datos(11) = New Cl_Tabla(12, "Aportes Obl Pension", 0)
				datos(12) = New Cl_Tabla(13, "Aportes Vol Pension", 0)
				datos(13) = New Cl_Tabla(14, "ReteFuente", 0)
				datos(14) = New Cl_Tabla(15, "compensaciones", 0)
				datos(15) = New Cl_Tabla(16, "Pensiones de jubilación", 0)
				datos(16) = New Cl_Tabla(19, "Otras Deducciones", 0)
				datos(17) = New Cl_Tabla(20, "Aportes a cuentas AFC", 0)
				datos(18) = New Cl_Tabla(99, "No Aplica", 0)

			Case "InterfazAgrupar"
				If Cl_VariablesGlobales.IdAplicativo = 3 Then
					ReDim datos(2)
					datos(0) = New Cl_Tabla(1, "Empleado", 0)
					datos(1) = New Cl_Tabla(2, "Generico", 0)
					datos(2) = New Cl_Tabla(3, "Fondo", 0)
				Else
					ReDim datos(2)
					datos(0) = New Cl_Tabla(1, "Tercero", 0)
					datos(1) = New Cl_Tabla(2, "Generico", 0)
					datos(2) = New Cl_Tabla(3, "Documento", 0)
				End If



			Case "InterfazBase"
				ReDim datos(6)
				datos(0) = New Cl_Tabla(0, "", 0)
				datos(1) = New Cl_Tabla(1, "SubTotal", 0)
				datos(2) = New Cl_Tabla(2, "Iva", 0)
				datos(3) = New Cl_Tabla(3, "Base", 0)
				datos(4) = New Cl_Tabla(4, "Fletes", 0)
				datos(5) = New Cl_Tabla(5, "Base2", 0)
				datos(6) = New Cl_Tabla(6, "Valor P1", 0)

			Case "InterfazDetalle"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(1, "Tercero", 0)
				datos(1) = New Cl_Tabla(2, "TerceroAux", 0)
				datos(2) = New Cl_Tabla(3, "Concepto", 0)
				datos(3) = New Cl_Tabla(4, "Observaciones", 0)
				datos(4) = New Cl_Tabla(5, "Detalle", 0)
				datos(5) = New Cl_Tabla(6, "Nada", 0)

			Case "InterfazDocumento"
				ReDim datos(6)
				datos(0) = New Cl_Tabla(1, "Documento", 0)
				datos(1) = New Cl_Tabla(2, "Dcto Ref", 0)
				datos(2) = New Cl_Tabla(3, "Ref Pago", 0)
				datos(3) = New Cl_Tabla(4, "Dcto Banco", 0)
				datos(4) = New Cl_Tabla(5, "Periodo", 0)
				datos(5) = New Cl_Tabla(6, "Inmueble", 0)
				datos(6) = New Cl_Tabla(7, "Fecha", 0)
			Case "InterfazAdmTercero"
				ReDim datos(5)



				datos(0) = New Cl_Tabla(0, "Generico", 0)
				datos(1) = New Cl_Tabla(1, "Tercero", 0)
				datos(2) = New Cl_Tabla(2, "TerceroDet2", 0)
				datos(3) = New Cl_Tabla(3, "TerceroDet", 0)
				datos(4) = New Cl_Tabla(4, "TerceroAux", 0)
				datos(5) = New Cl_Tabla(5, "TerceroBanco", 0)



			Case "InterfazAdmCauETrValor"
				ReDim datos(20)
				datos(0) = New Cl_Tabla(1, "Valor", 0)
				datos(1) = New Cl_Tabla(2, "Descuento", 0)
				datos(2) = New Cl_Tabla(3, "SubTotal", 0)
				datos(3) = New Cl_Tabla(4, "Total", 0)
				datos(4) = New Cl_Tabla(5, "Iva", 0)
				datos(5) = New Cl_Tabla(6, "Costo", 0)
				datos(6) = New Cl_Tabla(7, "Neto", 0)
				datos(7) = New Cl_Tabla(8, "ReteIva", 0)
				datos(8) = New Cl_Tabla(9, "ReteFte", 0)
				datos(9) = New Cl_Tabla(0, "ReteCree", 0)
				datos(10) = New Cl_Tabla(10, "ReteIca", 0)
				datos(11) = New Cl_Tabla(11, "Fletes", 0)
				datos(12) = New Cl_Tabla(12, "Intereses", 0)
				datos(13) = New Cl_Tabla(13, "Impuesto1", 0)
				datos(14) = New Cl_Tabla(14, "Costo Agr", 0)
				datos(15) = New Cl_Tabla(15, "Valor P1", 0)
				datos(16) = New Cl_Tabla(16, "Valor P2", 0)
				datos(17) = New Cl_Tabla(17, "Valor P3", 0)
				datos(18) = New Cl_Tabla(18, "Valor P4", 0)
				'datos(19) = New Cl_Tabla(19, "Descuento Fin", 0)
				datos(20) = New Cl_Tabla(20, "Cambio", 0)

			Case "InterfazAdmCauDTrValor"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(1, "Valor", 0)
				datos(1) = New Cl_Tabla(3, "SubTotal", 0)
				datos(2) = New Cl_Tabla(5, "Iva", 0)
				datos(3) = New Cl_Tabla(8, "ReteIva", 0)
				datos(4) = New Cl_Tabla(9, "ReteFte", 0)


			Case "InterfazAdmTrValor"
				ReDim datos(21)
				datos(0) = New Cl_Tabla(1, "Valor", 0)
				datos(1) = New Cl_Tabla(2, "Descuento", 0)
				datos(2) = New Cl_Tabla(3, "SubTotal", 0)
				datos(3) = New Cl_Tabla(4, "Total", 0)
				datos(4) = New Cl_Tabla(5, "Iva", 0)
				datos(5) = New Cl_Tabla(6, "Costo", 0)
				datos(6) = New Cl_Tabla(7, "Neto", 0)
				datos(7) = New Cl_Tabla(8, "ReteIva", 0)
				datos(8) = New Cl_Tabla(9, "ReteFte", 0)
				datos(9) = New Cl_Tabla(0, "ReteCree", 0)
				datos(10) = New Cl_Tabla(10, "ReteIca", 0)
				datos(11) = New Cl_Tabla(11, "Fletes", 0)
				datos(12) = New Cl_Tabla(12, "Intereses", 0)
				datos(13) = New Cl_Tabla(13, "Impuesto1", 0)
				datos(14) = New Cl_Tabla(14, "Impuesto2", 0)
				datos(15) = New Cl_Tabla(15, "Costo Agr", 0)
				datos(16) = New Cl_Tabla(16, "Valor P1", 0)
				datos(17) = New Cl_Tabla(17, "Valor P2", 0)
				datos(18) = New Cl_Tabla(18, "Valor P3", 0)
				datos(19) = New Cl_Tabla(19, "Valor P4", 0)
				'datos(19) = New Cl_Tabla(19, "Descuento Fin", 0)
				datos(20) = New Cl_Tabla(20, "Cambio", 0)

			Case "InterfazNomTercero"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(1, "Cedula", 0)
				datos(1) = New Cl_Tabla(2, "F.Pensiones", 0)
				datos(2) = New Cl_Tabla(3, "F.Salud", 0)
				datos(3) = New Cl_Tabla(4, "F.R.L", 0)
				datos(4) = New Cl_Tabla(5, "F.C.C", 0)


			Case "InterfazNomConceptoSS"
				ReDim datos(10)
				datos(0) = New Cl_Tabla(1, "Pension", 0)
				datos(1) = New Cl_Tabla(7, "Fsp Sol", 0)
				datos(2) = New Cl_Tabla(8, "Fsp Sub", 0)
				datos(3) = New Cl_Tabla(2, "Salud", 0)
				datos(4) = New Cl_Tabla(9, "UpcAd", 0)
				datos(5) = New Cl_Tabla(3, "Riesgos", 0)
				datos(6) = New Cl_Tabla(4, "Caja de C.", 0)
				datos(7) = New Cl_Tabla(5, "Sena", 0)
				datos(8) = New Cl_Tabla(6, "Icbf", 0)
				datos(9) = New Cl_Tabla(7, "Esap", 0)
				datos(10) = New Cl_Tabla(8, "MinE", 0)



			Case "InterfazNomConValor"
				ReDim datos(0)
				datos(0) = New Cl_Tabla(1, "Valor", 0)
			Case "Intervalo"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(1, "Mes", 0)
				datos(1) = New Cl_Tabla(2, "Bimestre", 0)
				datos(2) = New Cl_Tabla(3, "Trimestre", 0)
				datos(3) = New Cl_Tabla(4, "Cuatrimestre", 0)
				datos(4) = New Cl_Tabla(6, "Semestre", 0)
				datos(5) = New Cl_Tabla(12, "Año", 0)
			Case "IntervaloCuotas"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Semanal", 0)
				datos(1) = New Cl_Tabla(1, "Catorcenal", 0)
				datos(2) = New Cl_Tabla(2, "Quincenal", 0)
				datos(3) = New Cl_Tabla(3, "Mensual", 0)
				datos(4) = New Cl_Tabla(4, "Quince Dias", 0)
			Case "ListaPrecios"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Precio 1", 0)
				datos(2) = New Cl_Tabla(2, "Precio 2", 0)
				datos(3) = New Cl_Tabla(3, "Precio 3", 0)
				datos(4) = New Cl_Tabla(4, "Precio 4", 0)
				datos(5) = New Cl_Tabla(5, "Precio 5", 0)
				datos(6) = New Cl_Tabla(6, "Precio 6", 0)
				datos(7) = New Cl_Tabla(7, "Precio 7", 0)
				datos(8) = New Cl_Tabla(8, "Precio 8", 0)

			Case "ManejaPuntos"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "No Maneja", 0)
				datos(1) = New Cl_Tabla(1, "Maneja Puntos", 0)
				datos(2) = New Cl_Tabla(2, "Resta Puntos", 0)
				datos(3) = New Cl_Tabla(3, "Manual", 0)
			Case "MuestraLabelDoc"

				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "dato 1", 0)
				datos(2) = New Cl_Tabla(2, "dato 2", 0)
				datos(3) = New Cl_Tabla(3, "dato 3", 0)
				datos(4) = New Cl_Tabla(6, "Parametro 1", 0)

			Case "MesesDelAño"
				ReDim datos(11)
				datos(0) = New Cl_Tabla(1, "01", 0)
				datos(1) = New Cl_Tabla(2, "02", 0)
				datos(2) = New Cl_Tabla(3, "03", 0)
				datos(3) = New Cl_Tabla(4, "04", 0)
				datos(4) = New Cl_Tabla(5, "05", 0)
				datos(5) = New Cl_Tabla(6, "06", 0)
				datos(6) = New Cl_Tabla(7, "07", 0)
				datos(7) = New Cl_Tabla(8, "08", 0)
				datos(8) = New Cl_Tabla(9, "09", 0)
				datos(9) = New Cl_Tabla(10, "10", 0)
				datos(10) = New Cl_Tabla(11, "11", 0)
				datos(11) = New Cl_Tabla(12, "12", 0)

			Case "ModoCon"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "PCGA", 0)
				datos(1) = New Cl_Tabla(1, "NIIF", 0)

			Case "ModoIncentivo"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Día", 0)
				datos(1) = New Cl_Tabla(1, "Semana", 0)


			Case "Modelo3D"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Caja", 0)
				datos(1) = New Cl_Tabla(1, "Cilindro", 0)
				datos(2) = New Cl_Tabla(2, "Cono", 0)
				datos(3) = New Cl_Tabla(3, "Piramide", 0)

			Case "ModeloBiometrico"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "VF380--MB160ID", 0)
				datos(1) = New Cl_Tabla(1, "X628C--K30ID", 0)
				datos(2) = New Cl_Tabla(2, "F500", 0)

			Case "Naturaleza"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "=", 0)
				datos(1) = New Cl_Tabla(1, "Debito", 0)
				datos(2) = New Cl_Tabla(2, "Credito", 0)

			Case "NaturalezaJuridica"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(1, "Pública", 0)
				datos(1) = New Cl_Tabla(2, "Privada", 0)
				datos(2) = New Cl_Tabla(3, "Mixta", 0)
				datos(3) = New Cl_Tabla(4, "Organismos Multilaterales", 0)
				datos(4) = New Cl_Tabla(5, "Entidades de derecho público no sometidas legislación", 0)

			Case "OperadorPasarelaPago"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Zona Virtual", 0)
				datos(1) = New Cl_Tabla(2, "Epayco", 0)
				'datos(1) = New Cl_Tabla(2, "PSE", 0)

			Case "OrCCosto"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "CCosto", 0)
				datos(1) = New Cl_Tabla(1, "CCostoDet", 0)
				datos(2) = New Cl_Tabla(2, "Valor", 0)

			Case "ObservacionesPh"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "General", 0)
				datos(1) = New Cl_Tabla(1, "Pedido", 0)


			Case "OrdenFPH"
				If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
					ReDim datos(1)
					datos(0) = New Cl_Tabla(0, "Local", 0)
					datos(1) = New Cl_Tabla(1, "Tercero", 0)
				Else
					ReDim datos(6)
					datos(0) = New Cl_Tabla(0, "Tercero", 0)
					datos(1) = New Cl_Tabla(1, "Dependencia", 0)
					datos(2) = New Cl_Tabla(2, "SectorTer", 0)
					datos(3) = New Cl_Tabla(3, "SectorDep", 0)
					datos(4) = New Cl_Tabla(4, "Fecha", 0)
					datos(5) = New Cl_Tabla(5, TerParametro2, 0)
					datos(6) = New Cl_Tabla(6, "Vendedor", 0)
				End If


			Case "OrigenPagoE"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Proveedores", 0)
				datos(1) = New Cl_Tabla(2, "Noina", 0)

			Case "OrigenProcesoFacturacion"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "PH", 0)
				datos(2) = New Cl_Tabla(2, "Pedidos", 0)
				datos(3) = New Cl_Tabla(3, "Órdenes de Compra", 0)
				datos(4) = New Cl_Tabla(4, "Contratos", 0)


			Case "ParametrosProductoMovil"
				ReDim datos(17)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Precio 1", 0)
				datos(2) = New Cl_Tabla(2, "Precio 2", 0)
				datos(3) = New Cl_Tabla(3, "Precio 3", 0)
				datos(4) = New Cl_Tabla(4, "Precio 4", 0)
				datos(5) = New Cl_Tabla(5, "Precio 5", 0)
				datos(6) = New Cl_Tabla(6, "Precio 6", 0)
				datos(7) = New Cl_Tabla(7, "Precio 7", 0)
				datos(8) = New Cl_Tabla(8, "Precio 8", 0)
				datos(9) = New Cl_Tabla(9, "Parámetro 1", 0)
				datos(10) = New Cl_Tabla(10, "Parámetro 2", 0)
				datos(11) = New Cl_Tabla(11, "Parámetro 3", 0)
				datos(12) = New Cl_Tabla(12, "Parámetro 4", 0)
				datos(13) = New Cl_Tabla(13, "Parámetro 5", 0)
				datos(14) = New Cl_Tabla(14, "Parámetro 6", 0)
				datos(15) = New Cl_Tabla(15, "Dato 1", 0)
				datos(16) = New Cl_Tabla(16, "Dato 2", 0)
				datos(17) = New Cl_Tabla(17, "Dato 3", 0)

			Case "Periodicidad"
				ReDim datos(7)
				datos(0) = New Cl_Tabla(0, "Semanal", 0)
				datos(1) = New Cl_Tabla(1, "Decadal", 0)
				datos(2) = New Cl_Tabla(2, "Quincenal", 0)
				datos(3) = New Cl_Tabla(3, "Mensual", 0)
				datos(4) = New Cl_Tabla(4, "Trimestral", 0)
				datos(5) = New Cl_Tabla(5, "Semestral", 0)
				datos(6) = New Cl_Tabla(6, "Anual", 0)
				datos(7) = New Cl_Tabla(7, "Otros", 0)
			Case "Personalizacion"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "PH", 0)
				datos(2) = New Cl_Tabla(2, "EDS", 0)
			Case "PlatillaCorreo"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(1, "Nomina", 0)
				datos(1) = New Cl_Tabla(2, "Extracto", 0)
				datos(2) = New Cl_Tabla(3, "Documentos", 0)
			Case "PlatillaEcomerce"
				ReDim datos(1)
				datos(0) = New Cl_Tabla("1", "Plantilla1", 0)
				datos(1) = New Cl_Tabla("2", "Plantilla2", 0)
			Case "PlatillaSmart"
				ReDim datos(2)
				datos(0) = New Cl_Tabla("Plantilla1", "Plantilla1", 0)
				datos(1) = New Cl_Tabla("Plantilla2", "Plantilla2", 0)
				datos(2) = New Cl_Tabla("Plantilla3", "Plantilla3", 0)

			Case "POSDestinoParametro1"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Serie1", 0)

			Case "POSDestinoParametro2"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Serie2", 0)

			Case "PuertoSerial"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Com1", 0)
				datos(2) = New Cl_Tabla(2, "Com2", 0)
				datos(3) = New Cl_Tabla(3, "Com3", 0)
				datos(4) = New Cl_Tabla(4, "Com4", 0)

			Case "PuertoSerialBs"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "4800", 0)
				datos(1) = New Cl_Tabla(1, "9600", 0)
				datos(2) = New Cl_Tabla(2, "14400", 0)
				datos(3) = New Cl_Tabla(3, "19200", 0)
				datos(4) = New Cl_Tabla(4, "38400", 0)

			Case "PuertoSerialBDatos"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "7", 0)
				datos(1) = New Cl_Tabla(1, "8", 0)

			Case "PuertoSerialParidad"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Impar", 0)
				datos(2) = New Cl_Tabla(2, "Par", 0)
				datos(3) = New Cl_Tabla(3, "Marca", 0)
				datos(4) = New Cl_Tabla(4, "Espacio", 0)

			Case "PuertoSerialBParada"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "1", 0)
				datos(1) = New Cl_Tabla(1, "2", 0)


			Case "PuertoSerialCF"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Xon/Xoff", 0)
				datos(2) = New Cl_Tabla(2, "Hardware", 0)

			Case "PuertoSerialTipo"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Bascula", 0)
				datos(1) = New Cl_Tabla(1, "DataLogic", 0)

			Case "PuertoSerialFactor"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(1, "Uno", 0)
				datos(1) = New Cl_Tabla(100, "Cien", 0)
				datos(2) = New Cl_Tabla(1000, "Mil", 0)

			Case "Redondear"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "0", 0)
				datos(1) = New Cl_Tabla(1, "50", 0)
				datos(2) = New Cl_Tabla(2, "100", 0)
				datos(3) = New Cl_Tabla(3, "1.000", 0)
				datos(4) = New Cl_Tabla(4, "10.000", 0)


			Case "RegimenFiscal"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "49- No responsable de IVA", 0)
				datos(2) = New Cl_Tabla(2, "48- Impuesto sobre las ventas – IVA", 0)

			Case "ReporteVis"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Nunca", 0)
				datos(1) = New Cl_Tabla(1, "Solo Valor", 0)
				datos(2) = New Cl_Tabla(2, "Siempre", 0)

			Case "ReporteVal"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "Saldo", 0)
				datos(1) = New Cl_Tabla(1, "Debito", 0)
				datos(2) = New Cl_Tabla(2, "Credito", 0)
				datos(3) = New Cl_Tabla(3, "Valor", 0)
				datos(4) = New Cl_Tabla(4, "Base", 0)
				datos(5) = New Cl_Tabla(5, "Base2", 0)

			Case "SeccionesFormato"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(1, "Encabezado", 0)
				datos(1) = New Cl_Tabla(2, "Detalle", 0)
				datos(2) = New Cl_Tabla(3, "Total", 0)
			Case "SubTipoCotizante"
				ReDim datos(12)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Dependiente pensionado por vejez activo", 0)
				datos(2) = New Cl_Tabla(2, "Independiente pensionado por vejez activo", 0)
				datos(3) = New Cl_Tabla(3, "Cotizante no obligado a cotización a pensiones por edad", 0)
				datos(4) = New Cl_Tabla(4, "Cotizante con requisitos cumplidos para pensión", 0)
				datos(5) = New Cl_Tabla(5, "Cotizante a quien se le ha reconocido indemnización", 0)
				datos(6) = New Cl_Tabla(6, "Cotizante Perteneciente a un régimen exceptuado de pensiones ...", 0)
				datos(7) = New Cl_Tabla(7, "Afiliado al ahorro programado de largo plazo y cotizante al regimen contributivo de salud", 0)
				datos(8) = New Cl_Tabla(8, "Afiliado al ahorro programado de largo plazo y no cotizante al regimen contributivo de salud", 0)
				datos(9) = New Cl_Tabla(9, "Cotizante pensionado con mesada superior a 25 SMMLV", 0)
				datos(10) = New Cl_Tabla(10, "Residente en el exterior afiliado voluntario al sistema general de pensiones... ", 0)
				datos(11) = New Cl_Tabla(11, "Conductores de servicio publico de transporte terrestre automotor individual de pasajeros", 0)
				datos(12) = New Cl_Tabla(12, "Conductores de servicio publico de transporte terrestre automotor individual de pasajeros no obligados a cotizar pensión", 0)

			Case "TareasTipos"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(1, "Copia de seguridad de la base de datos", 0)
				datos(1) = New Cl_Tabla(2, "Limpieza de base de datos", 0)
				datos(2) = New Cl_Tabla(3, "Envío de informe por e-mail", 0)
				datos(3) = New Cl_Tabla(4, "Notificaciones", 0)

			Case "TiempoSincronizacionGps"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Predefinido", 0)
				datos(1) = New Cl_Tabla(5, "5 Minutos", 0)
				datos(2) = New Cl_Tabla(15, "15 Minutos", 0)
				datos(3) = New Cl_Tabla(30, "30 Minutos", 0)
				datos(4) = New Cl_Tabla(60, "1 Hora", 0)

			Case "TipoAccion"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(1, "C", 0)
				datos(1) = New Cl_Tabla(2, "P", 0)
				datos(2) = New Cl_Tabla(3, "M", 0)

			Case "TipoActividad"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Comunes", 0)
				datos(1) = New Cl_Tabla(1, "Oportunidades", 0)
				datos(2) = New Cl_Tabla(2, "Casos", 0)
				datos(3) = New Cl_Tabla(3, "Gestion Terceros", 0)

			Case "TipoAportante"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(1, "Empleador", 0)
				datos(1) = New Cl_Tabla(2, "Independiente", 0)
				datos(2) = New Cl_Tabla(3, "Entidades o universidades publicas con régimen especial en salud", 0)
				datos(3) = New Cl_Tabla(4, "Agremiaciones o asociaciones", 0)
				datos(4) = New Cl_Tabla(5, "Cooperativas y Precooperativas de Trabajo asociado", 0)
				datos(5) = New Cl_Tabla(6, "Misiones diplomáticas consulares o de organismos multilatarales no sometidos a la legislación Colombiana", 0)
				datos(6) = New Cl_Tabla(7, "Organizaciones Administradoras del Programa de Hogares de Bienestar", 0)
				datos(7) = New Cl_Tabla(8, "Pagador de aportes de los concejales municipales, distritales o ediles", 0)
				datos(8) = New Cl_Tabla(9, "Pagador de aportes Contrato sindical", 0)

			Case "TipoAportes"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(1, "PENSION", 0)
				datos(1) = New Cl_Tabla(2, "SALUD", 0)
				datos(2) = New Cl_Tabla(3, "RIEGOS PROFESIONALES", 0)
				datos(3) = New Cl_Tabla(4, "APORTES PARAFISCALES", 0)

			Case "TipoArchivoPlano"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Archivo Original", 0)
				datos(1) = New Cl_Tabla(1, "Archivo Nuevo", 0)

			Case "TipoAusentismo"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Enfermedad General", 0)
				datos(2) = New Cl_Tabla(2, "Licencia de Maternidad", 0)
				datos(3) = New Cl_Tabla(3, "Accidente de Trabajo", 0)
				datos(4) = New Cl_Tabla(4, "Licencia No Remunerada", 0)
				datos(5) = New Cl_Tabla(5, "Ausentismo", 0)

			Case "TipoBloqueo"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Cartera", 0)
				datos(1) = New Cl_Tabla(1, "Contrato", 0)

			Case "TipoCausa"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Comunes", 0)
				datos(1) = New Cl_Tabla(1, "Oportunidades", 0)
				datos(2) = New Cl_Tabla(2, "Casos", 0)
				datos(3) = New Cl_Tabla(3, "Retiros", 0)

			Case "TipoClase"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Comunes", 0)
				datos(1) = New Cl_Tabla(1, "Causaciones", 0)
				datos(2) = New Cl_Tabla(2, "Productos", 0)

			Case "TipoDiagnostico"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Comunes", 0)
				datos(1) = New Cl_Tabla(1, "Casos", 0)
				datos(2) = New Cl_Tabla(2, "Incapacidad", 0)

			Case "TipoDocumentoElectronico"
				ReDim datos(11)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Factura", 0)
				datos(2) = New Cl_Tabla(2, "Nota Débito", 0)
				datos(3) = New Cl_Tabla(3, "Nota Crédito", 0)
				datos(4) = New Cl_Tabla(4, "Contingencia Factura", 0)
				datos(5) = New Cl_Tabla(5, "Factura Exportación", 0)
				datos(6) = New Cl_Tabla(6, "Compra o Nota Electrónica", 0)
				datos(7) = New Cl_Tabla(7, "Documento Soporte", 0)
				datos(8) = New Cl_Tabla(8, "Nota Documento Soporte", 0)
				datos(9) = New Cl_Tabla(9, "Nota Credito No Referenciada", 0)
				datos(10) = New Cl_Tabla(10, "POS electronico", 0)
				datos(11) = New Cl_Tabla(11, "Nota POS electronico", 0)

			Case "TipoDocumentoElectronicoNomina"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Nomina", 0)
				datos(1) = New Cl_Tabla(1, "Ajuste", 0)

			Case "TipoDocumentoElectronicoNominaAjuste"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Reemplazar", 0)
				datos(2) = New Cl_Tabla(2, "Eliminar", 0)

			Case "TipoComisionFormadePago"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Factura", 0)
				datos(1) = New Cl_Tabla(2, "Pago", 0)


			Case "TipoConcepto"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Devengado", 0)
				datos(1) = New Cl_Tabla(2, "Deducción", 0)


			Case "TipoConceptoPago"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(1, "Pago", 0)
				datos(1) = New Cl_Tabla(2, "ReteIva", 0)
				datos(2) = New Cl_Tabla(3, "ReteFte", 0)
				datos(3) = New Cl_Tabla(4, "Nota", 0)
				datos(4) = New Cl_Tabla(5, "Descuento", 0)
				datos(5) = New Cl_Tabla(6, "Otro", 0)
				datos(6) = New Cl_Tabla(7, "Deduccion", 0)
				datos(7) = New Cl_Tabla(8, "Anticipos", 0)
				datos(8) = New Cl_Tabla(9, "Retenido", 0)



			Case "TipoCosteo"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(1, "Valor Documento", 0)
				datos(1) = New Cl_Tabla(2, "Costo", 0)
				datos(2) = New Cl_Tabla(3, "Valor Costo", 0)
				datos(3) = New Cl_Tabla(4, "Costo Doc Referencia", 0)

			Case "TipoContrato"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(1, "Indefinido", 0)
				datos(1) = New Cl_Tabla(2, "Fijo", 0)
				datos(2) = New Cl_Tabla(3, "Terminación/Obra", 0)
				datos(3) = New Cl_Tabla(4, "Convenio Ejecución Sindical", 0)
				datos(4) = New Cl_Tabla(5, "Aprendizaje", 0)
				datos(5) = New Cl_Tabla(6, "Prácticas o Pasantías", 0)
			Case "TipoCuenta"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(1, "Corriente", 0)
				datos(1) = New Cl_Tabla(2, "Ahorros", 0)
				datos(2) = New Cl_Tabla(3, "Virtual", 0)
			Case "TipoFondo"
				ReDim datos(7)
				datos(0) = New Cl_Tabla(0, "SIN TIPO", 0)
				datos(1) = New Cl_Tabla(1, "EPS - (Entidad Promotora de Salud)", 0)
				datos(2) = New Cl_Tabla(2, "AFP - (Admin de Fondos de Pensión)", 0)
				datos(3) = New Cl_Tabla(3, "ARP - (Admin Riesgos Profesionales)", 0)
				datos(4) = New Cl_Tabla(4, "CCF - (Caja de Compensación Familiar)", 0)
				datos(5) = New Cl_Tabla(5, "EAS - (Administradora)", 0)
				datos(6) = New Cl_Tabla(6, "PARAFIS - (Parafiscales)", 0)
				datos(7) = New Cl_Tabla(7, "SES - (Administradora)", 0)

			Case "TipoFormato"
				ReDim datos(19)
				datos(0) = New Cl_Tabla(1, "Documentos", 0)
				datos(1) = New Cl_Tabla(2, "Pagos", 0)
				datos(2) = New Cl_Tabla(3, "Causaciones", 0)
				datos(3) = New Cl_Tabla(4, "Comprobante", 0)
				datos(4) = New Cl_Tabla(5, "Planilla", 0)
				datos(5) = New Cl_Tabla(6, "Caso", 0)
				datos(6) = New Cl_Tabla(7, "Productos", 0)
				datos(7) = New Cl_Tabla(8, "Terceros", 0)
				datos(8) = New Cl_Tabla(9, "Asamblea", 0)
				datos(9) = New Cl_Tabla(10, "Cesantias", 0)
				datos(10) = New Cl_Tabla(11, "LiquidacionDef", 0)
				datos(11) = New Cl_Tabla(12, "Recaudos", 0)
				datos(12) = New Cl_Tabla(13, "Prima", 0)
				datos(13) = New Cl_Tabla(14, "CesantiasAnt", 0)
				datos(14) = New Cl_Tabla(15, "ListaChequeo", 0)
				datos(15) = New Cl_Tabla(16, "CertificadoLaboral", 0)
				datos(16) = New Cl_Tabla(17, "SaldoContable", 0)
				datos(17) = New Cl_Tabla(18, "PagosConAnexo", 0)
				datos(18) = New Cl_Tabla(19, "Ven_Contratos", 0)
				datos(19) = New Cl_Tabla(20, "DocumentosEnsamble", 0)

			Case "TipoId"
				ReDim datos(11)
				datos(0) = New Cl_Tabla("NI", "NI - Numero de Identificación Tributaria", 0)
				datos(1) = New Cl_Tabla("CC", "CC - Cedula de Ciudadania", 0)
				datos(2) = New Cl_Tabla("CE", "CE - Cedula de Extranjería", 0)
				datos(3) = New Cl_Tabla("TI", "TI - Tarjeta de Identidad", 0)
				datos(4) = New Cl_Tabla("TE", "TE - Tarjeta de Extranjería", 0)
				datos(5) = New Cl_Tabla("RC", "RC - Registro Civil", 0)
				datos(6) = New Cl_Tabla("PA", "PA - Pasaporte", 0)
				datos(7) = New Cl_Tabla("CD", "CD - Carné Diplomatico", 0)
				datos(8) = New Cl_Tabla("DE", "DE - Tipo de Documento Extranjero", 0)
				datos(9) = New Cl_Tabla("DI", "DI - Uso definido por la DIAN", 0)
				datos(10) = New Cl_Tabla("PE", "PE - Permiso Especial de Permanencia", 0)
				datos(11) = New Cl_Tabla("PT", "PPT - Permiso por Protección Temporal", 0)

			Case "TipoIncapacidad"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "EG", 0)
				datos(1) = New Cl_Tabla(1, "LM", 0)
				datos(2) = New Cl_Tabla(2, "LNR", 0)
				datos(3) = New Cl_Tabla(3, "AUS", 0)
				datos(4) = New Cl_Tabla(4, "AT", 0)

			Case "TipoInmueble"
				ReDim datos(16)
				datos(0) = New Cl_Tabla(0, "General", 0)
				datos(1) = New Cl_Tabla(1, "Local", 0)
				datos(2) = New Cl_Tabla(2, "Oficina", 0)
				datos(3) = New Cl_Tabla(3, "Casa", 0)
				datos(4) = New Cl_Tabla(4, "Apartamento", 0)
				datos(5) = New Cl_Tabla(5, "Util", 0)
				datos(6) = New Cl_Tabla(6, "Zona Común", 0)
				datos(7) = New Cl_Tabla(7, "Teatro", 0)
				datos(8) = New Cl_Tabla(8, "Auditorio", 0)
				datos(9) = New Cl_Tabla(9, "Parqueadero", 0)
				datos(10) = New Cl_Tabla(10, "Bodega", 0)
				datos(11) = New Cl_Tabla(11, "Carpa", 0)
				datos(12) = New Cl_Tabla(12, "Burbuja", 0)
				datos(13) = New Cl_Tabla(13, "Cajero", 0)
				datos(14) = New Cl_Tabla(14, "Tapete", 0)
				datos(15) = New Cl_Tabla(15, "Consultorio", 0)
				datos(16) = New Cl_Tabla(99, "Otro", 0)


			Case "TipoInventario"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Saldo Inicial", 0)
				datos(1) = New Cl_Tabla(1, "Entrada", 0)
				datos(2) = New Cl_Tabla(3, "No Kardex", 0)
				datos(3) = New Cl_Tabla(4, "Traslado", 0)
				datos(4) = New Cl_Tabla(20, "Salida", 0)

			Case "TipoIva"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Detalle", 0)
				datos(2) = New Cl_Tabla(2, "SubTotal", 0)
				datos(3) = New Cl_Tabla(3, "Valor 1", 0)
			Case "TipoPedido"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Pedido", 0)
				datos(2) = New Cl_Tabla(2, "Cancelación", 0)
				datos(3) = New Cl_Tabla(3, "Descarga", 0)
				datos(4) = New Cl_Tabla(4, "Orden De Compra", 0)
			Case "TipoPersona"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Natural", 0)
				datos(1) = New Cl_Tabla(2, "Jurídica", 0)

			Case "TipoPlanilla"
				ReDim datos(1)
				datos(0) = New Cl_Tabla("E", "E Planilla Empleados Empresas", 0)
				datos(1) = New Cl_Tabla("K", "Planilla Estudiantes", 0)
				'datos(1) = New Cl_Tabla("A", "A Planilla Empleados Adicionales", 0)

				'datos(2) = New Cl_Tabla("S", "S Planilla Empleados de Independientes", 0)
				'datos(3) = New Cl_Tabla("M", "M Planilla Mora", 0)
				'datos(4) = New Cl_Tabla("N", "N Planilla Correcciones", 0)
				'datos(5) = New Cl_Tabla("T", "T Planilla Empleados EBSGP", 0)
				'datos(6) = New Cl_Tabla("F", "F Planilla Pago Aporte Patronal Faltantede una EBSGP", 0)
				'datos(7) = New Cl_Tabla("J", "J Planilla Pago SS en cumplimiento de Sentencia Judicial", 0)


				'datos(1) = New Cl_Tabla("Y", "Y Planilla Independientes Empresas", 0)
				'datos(3) = New Cl_Tabla("I", "I Planilla Independientes", 0)
				'datos(7) = New Cl_Tabla("H", "H Planilla Madres Comunitarias", 0)

			Case "TipoProcesoProduccion"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Costo por Etapas", 0)
				datos(2) = New Cl_Tabla(2, "Relacionar Documentos", 0)

			Case "TipoPuntos"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "HGInet", 0)
				datos(2) = New Cl_Tabla(2, "Puntos Colombia", 0)

			Case "TipoLiquidacion"
				ReDim datos(24)
				datos(0) = Nothing
				datos(1) = New Cl_Tabla(1, "Salario Básico", 1)
				datos(2) = New Cl_Tabla(2, "Valor Fijo Para Salario mensual inferior a Base", 11)
				datos(3) = New Cl_Tabla(3, "Porcentaje a los conceptos Matriculados", 15)
				datos(4) = New Cl_Tabla(4, "Suma porcentaje a las Horas de novedad", 2)
				datos(5) = New Cl_Tabla(5, "Novedades Fijas por Empleado", 0)
				datos(6) = New Cl_Tabla(6, "Porcentaje a los conceptos Matriculados > Base ", 3)
				datos(7) = New Cl_Tabla(7, "Porcentaje a las Horas de novedad", 4)
				datos(8) = New Cl_Tabla(8, "Genera Valor Por Unidad", 6)
				datos(9) = New Cl_Tabla(9, "Reajusta salario al Básico", 7)
				datos(10) = New Cl_Tabla(10, "Valor Para Salario mensual inferior a Base x Hora", 12)
				datos(11) = New Cl_Tabla(11, "Retención en la Fuente Pr 1", 18)
				datos(12) = New Cl_Tabla(12, "Porcentaje al Acumulado Mensual", 8)
				datos(13) = New Cl_Tabla(13, "Porcentaje al Acumulado Mensual > Base", 9)
				datos(14) = New Cl_Tabla(14, "Valor al acumulado mensual inferior a Base", 14)
				datos(15) = New Cl_Tabla(15, "Fondo de solidaridad Pensional", 17)
				datos(16) = New Cl_Tabla(16, "Porcentaje a las Horas de novedad >= Minimo", 5)
				datos(17) = New Cl_Tabla(17, "Valor Para Salario inferior a Base x Hora", 13)
				datos(18) = New Cl_Tabla(18, "Retención en la Fuente Pr 2", 19)
				datos(19) = New Cl_Tabla(19, "Promedio Dominical", 10)
				datos(20) = New Cl_Tabla(20, "Genera Valor x Hora Empleado", 20)
				datos(21) = New Cl_Tabla(21, "Embargos Judiciales", 21)
				datos(22) = New Cl_Tabla(22, "Porcentaje a los conceptos Matriculados Valida Base", 22)
				datos(23) = New Cl_Tabla(23, "Valor Fijo Para Salario Mayor a Base", 23)
				datos(24) = New Cl_Tabla(24, "Porcentaje Mensual a los Conceptos Matriculados", 24)

			Case "TipoOpercionPOS"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Apertura", 0)
				datos(1) = New Cl_Tabla(1, "Retiro Parcial", 0)
				datos(2) = New Cl_Tabla(2, "Cierre", 0)



			Case "TipoPrecioUnitario"
				ReDim datos(8)
				datos(0) = New Cl_Tabla(0, "Sin Precio", 0)
				datos(1) = New Cl_Tabla(1, "Precio Producto Sugerido", 0)
				datos(2) = New Cl_Tabla(2, "Valor Kardex  Sugerido", 0)
				datos(3) = New Cl_Tabla(3, "Precio Producto Fijo", 0)
				datos(4) = New Cl_Tabla(4, "Valor Kardex Fijo", 0)
				datos(5) = New Cl_Tabla(5, "Costo + Porcentaje", 0)
				datos(6) = New Cl_Tabla(6, "Precio Producto Supervisado", 0)
				datos(7) = New Cl_Tabla(7, "Pedido al Costo", 0)
				datos(8) = New Cl_Tabla(8, "Precio Producto Asumido", 0)

			Case "OrigenPrecioUnitario"
				'se valida el aplicativo 1 administrativo , 4 POS
				Select Case IdAplicativo
					Case 1
						ReDim datos(3)
						datos(0) = New Cl_Tabla(0, "Producto", 0)
						datos(1) = New Cl_Tabla(1, "Unidad de Medida", 0)
						datos(2) = New Cl_Tabla(2, "Segun Cantidad", 0)
						datos(3) = New Cl_Tabla(3, "Lote", 0)
					Case 4
						ReDim datos(1)
						datos(0) = New Cl_Tabla(0, "Producto", 0)
						datos(1) = New Cl_Tabla(1, "Unidad de Medida", 0)
				End Select


			Case "TipoResultado"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Venta", 0)
				datos(2) = New Cl_Tabla(2, "Aplazado", 0)
				datos(3) = New Cl_Tabla(3, "Descartado", 0)

			Case "TipoTransaccion"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(1, "Documentos", 0)
				datos(1) = New Cl_Tabla(2, "Pagos", 0)
				datos(2) = New Cl_Tabla(3, "Causaciones", 0)

			Case "TipoTercerosLocal"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Propietario", 0)
				datos(1) = New Cl_Tabla(1, "Arrendatario", 0)
				datos(2) = New Cl_Tabla(2, "Administrador", 0)
				datos(3) = New Cl_Tabla(3, "Representante", 0)
				datos(4) = New Cl_Tabla(4, "Delegado", 0)

			Case "TipoRestriccion"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(1, "Alerta", 0)
				datos(1) = New Cl_Tabla(2, "Bloqueo", 0)

			Case "TipoUsuario"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Usuario Interno", 0)
				datos(1) = New Cl_Tabla(1, "Usuario Externo", 0)

			Case "TipoVinculacion"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Contrato Laboral", 0)
				datos(1) = New Cl_Tabla(1, "Aprendiz sena Etapa Lectiva", 0)
				datos(2) = New Cl_Tabla(2, "Aprendiz sena Etapa Productiva", 0)
				datos(3) = New Cl_Tabla(3, "Estudiante Pasantia", 0)
				datos(4) = New Cl_Tabla(4, "Pensionado", 0)



			Case "UtilidadesAdm"
				ReDim datos(20)
				datos(0) = New Cl_Tabla(0, "Inventario Periodos", 0)
				datos(1) = New Cl_Tabla(1, "Cartera Periodos", 0)
				datos(2) = New Cl_Tabla(2, "Pedidos Periodos", 0)
				datos(3) = New Cl_Tabla(3, "Bodega Detalle", 0)
				datos(4) = New Cl_Tabla(4, "Crea Presentacion", 0)
				datos(5) = New Cl_Tabla(5, "QuitarDV", 0)
				datos(6) = New Cl_Tabla(6, "Guardar Periodos", 0)
				datos(7) = New Cl_Tabla(7, "Abrir Periodos", 0)
				datos(8) = New Cl_Tabla(8, "RecalculaDV", 0)
				datos(9) = New Cl_Tabla(9, "Quita Espacios", 0)
				datos(10) = New Cl_Tabla(10, "Crea Lotes", 0)
				datos(11) = New Cl_Tabla(11, "Abrir Cajon", 0)
				datos(12) = New Cl_Tabla(12, "Crea Dependencias", 0)
				'datos(14) = New Cl_Tabla(14, "Actualiza Cuenta NIIF", 0)
				datos(13) = New Cl_Tabla(13, "Quita Espacios Bodega", 0)
				datos(14) = New Cl_Tabla(14, "Eliminar Documentos Factura E", 0)
				datos(15) = New Cl_Tabla(15, "Exportar Saldos Iniciales Inventarios", 0)
				datos(16) = New Cl_Tabla(16, "Exportar Saldos Iniciales CXC", 0)
				datos(17) = New Cl_Tabla(17, "Exportar Saldos Iniciales CxP", 0)
				datos(18) = New Cl_Tabla(18, "Elimina historico de Movimiento", 0)
				datos(19) = New Cl_Tabla(19, "Desconectar Usuarios", 0)
				datos(20) = New Cl_Tabla(20, "Crea Cuotas", 0)

			Case "UtilidadesCon"
				ReDim datos(7)
				datos(0) = New Cl_Tabla(0, "Guardar Periodos", 0)
				datos(1) = New Cl_Tabla(1, "Abrir Periodos", 0)
				datos(2) = New Cl_Tabla(2, "Actualiza Periodos", 0)
				datos(3) = New Cl_Tabla(3, "QuitarDV", 0)
				datos(4) = New Cl_Tabla(4, "RecalculaDV", 0)
				datos(5) = New Cl_Tabla(5, "Crea Dependencias", 0)
				datos(6) = New Cl_Tabla(6, "Elimina Documentos", 0)
				datos(7) = New Cl_Tabla(7, "Desconectar Usuarios", 0)

			Case "ValidacionF3"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "No Valida cartera ", 0)
				datos(1) = New Cl_Tabla(1, "Valida cartera", 0)
				datos(2) = New Cl_Tabla(2, "Ninguna acción", 0)

			Case "ControlUvt"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Alerta", 0)
				datos(2) = New Cl_Tabla(2, "Bloquea", 0)

			Case "ValidacionReferenciasCrm"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguna", 0)
				datos(1) = New Cl_Tabla(1, "Contrato", 0)
				datos(2) = New Cl_Tabla(2, "Registro", 0)

			Case "ValorBaseConceptoNom"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Basico", 0)
				datos(1) = New Cl_Tabla(1, "IBC SegSocial", 0)
				datos(2) = New Cl_Tabla(2, "Base Inc.", 0)

			Case "ValorBaseConceptoNomRF"
				ReDim datos(1)
				datos(0) = New Cl_Tabla(0, "Base RF", 0)
				datos(1) = New Cl_Tabla(1, "Base RF Mes", 0)

			Case "ValorPagoPasarela"
				ReDim datos(5)
				datos(0) = New Cl_Tabla(0, "Total", 0)
				datos(1) = New Cl_Tabla(1, "Neto", 0)
				datos(2) = New Cl_Tabla(2, "Valor 1", 0)
				datos(3) = New Cl_Tabla(3, "Valor 2", 0)
				datos(4) = New Cl_Tabla(4, "Valor 3", 0)
				datos(5) = New Cl_Tabla(5, "Valor 4", 0)

			Case "ValorIndirectos"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Valor", 0)
				datos(1) = New Cl_Tabla(1, "Debito", 0)
				datos(2) = New Cl_Tabla(2, "Crédito", 0)
				datos(3) = New Cl_Tabla(3, "Saldo", 0)

			Case "VersionFE"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "No Aplica", 0)
				datos(1) = New Cl_Tabla(1, "Versión 1", 0)
				datos(2) = New Cl_Tabla(2, "Versión 2", 0)

			Case "Visibilidad"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(1, "No Visible", 0)
				datos(1) = New Cl_Tabla(2, "Catálogo", 0)
				datos(2) = New Cl_Tabla(3, "Busqueda", 0)
				datos(3) = New Cl_Tabla(4, "Catálogo y Busqueda", 0)
			Case "Vehiculo"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Carro", 0)
				datos(2) = New Cl_Tabla(2, "Moto", 0)
				datos(3) = New Cl_Tabla(3, "Otro", 0)
			Case "Vivienda"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "En Arriendo", 0)
				datos(1) = New Cl_Tabla(1, "Propia", 0)
				datos(2) = New Cl_Tabla(2, "Familiar", 0)
				datos(3) = New Cl_Tabla(3, "En Hipoteca", 0)

			Case "EnvioEmail"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Maestro Tipo Evento", 0)
				datos(1) = New Cl_Tabla(1, "Nunca", 0)
				datos(2) = New Cl_Tabla(2, "Listo", 0)

			Case "Listacaracteristicas"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(1, "Caracteristica 1", 0)
				datos(1) = New Cl_Tabla(2, "Caracteristica 2", 0)
				datos(2) = New Cl_Tabla(3, "Caracteristica 3", 0)
				datos(3) = New Cl_Tabla(4, "Caracteristica 4", 0)
				datos(4) = New Cl_Tabla(5, "Caracteristica 5", 0)

			Case "PerfilBiometrico"
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "UsuarioAdministrador", 0)
				datos(1) = New Cl_Tabla(1, "UsuarioEnrolador", 0)
				datos(2) = New Cl_Tabla(2, "UsuarioNormal", 0)
				datos(3) = New Cl_Tabla(3, "UsuarioSupervisor", 0)
			Case "PerfilBiometrico1"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "UsuarioNormal", 0)
				datos(1) = New Cl_Tabla(1, "UsuarioAdministrador", 0)
				datos(2) = New Cl_Tabla(2, "UsuarioSupervisor", 0)

			Case "OrigenTasaInteres"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Rango", 0)
				datos(2) = New Cl_Tabla(2, "Documento", 0)

			Case "ManejoCalculoInteres"
				ReDim datos(4)
				datos(0) = New Cl_Tabla(0, "Ninguno", 0)
				datos(1) = New Cl_Tabla(1, "Producto", 0)
				datos(2) = New Cl_Tabla(2, "Documento", 0)
				datos(3) = New Cl_Tabla(3, "Cuota Fija", 0)
				datos(4) = New Cl_Tabla(4, "Cuota Variable", 0)

			Case "ProductoEcommerce"
				' Se usa para indicar en el ecommerce cual de los codigos va a mostrar en la vitrina
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Codigo", 0)
				datos(1) = New Cl_Tabla(1, "Cod. Alterno", 0)
				datos(2) = New Cl_Tabla(2, "Cod. Alterno + Codigo", 0)

			Case "PreferenciaTransportadora"
				' Indica la preferencia a la hora de seleccionar las transportadoras para programar envios
				ReDim datos(3)
				datos(0) = New Cl_Tabla(0, "Costo de Envío", 0)
				datos(1) = New Cl_Tabla(1, "Tiempo Entrega", 0)
				datos(2) = New Cl_Tabla(2, "Calificación Transportadora", 0)

			Case "PerfilesComprador"
				' Indica la preferencia a la hora de seleccionar las transportadoras para programar envios
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Cliente", 0)
				datos(1) = New Cl_Tabla(1, "Administrador", 0)

			Case "OpcionEnvioDianPos"
				ReDim datos(2)
				datos(0) = New Cl_Tabla(0, "Manual", 0)
				datos(1) = New Cl_Tabla(1, "Valida Envío", 0)
				datos(2) = New Cl_Tabla(2, "Automático", 0)

			Case Else
				ndatos = ndatos
				ReDim datos(0)




		End Select
		Return datos
	End Function

	''' <summary>
	''' Muestra un mensaje informando que el período de una aplicación de un año se guardó
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período (mes)</param>
	''' <param name="PAplicacion">Aplicación</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones.PararBarraProgreso
	'''    Cl_VariablesGlobales.IdAplicativo
	''' </see></remarks>
	Public Shared Sub MensajePeriodoGuardado(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PAplicacion As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

		If Not IsNothing(obj_variables_globales) Then
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		'Cl_Funciones.PararBarraProgreso()
		If PAplicacion = IdAplicativo And IdAplicativo < 23 Then
			MsgBox("El periodo " & PPeriodo & " de " & PAno & " Esta Guardado", MsgBoxStyle.Exclamation)
		Else
			Select Case PAplicacion
				Case 1
					MsgBox("El periodo Administrativo " & PPeriodo & " de " & PAno & " Esta Guardado", MsgBoxStyle.Exclamation)
				Case 2
					MsgBox("El periodo Contable " & PPeriodo & " de " & PAno & " Esta Guardado", MsgBoxStyle.Exclamation)
				Case 23
					Throw New ApplicationException("El periodo Administrativo " & PPeriodo & " de " & PAno & " Esta Guardado")
				Case 24
					Throw New ApplicationException("El periodo Contable " & PPeriodo & " de " & PAno & " Esta Guardado")
				Case 25
					Throw New ApplicationException("El periodo " & PPeriodo & " de " & PAno & " Esta Guardado")
				Case 26
					Throw New ApplicationException("El periodo " & PPeriodo & " de " & PAno & " Esta Guardado")
				Case Else


			End Select

		End If


	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub XMensajeDocumentoNoPeriodo()
		MsgBox("Documento no Pertenece al periodo", MsgBoxStyle.Information)
	End Sub


	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub SetEstadoPeriodo()
		Dim a As String
		Dim Estado As Byte
		'Dim Strsql As String
		'Dim StrMsg As String


		If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, False) = False Then
			Estado = 0
		Else
			Estado = 1
		End If

		'If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, False) = False Then
		'    Estado = 0
		'Else
		'    Estado = 1
		'End If
		a = Cl_FuncionesBD.SetEstadoAplicacion(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo, Estado)

	End Sub

	''' <summary>
	''' Despliega un mensaje de error
	''' </summary>
	''' <param name="ControlError">Control error</param>
	''' <param name="Psql">Texto</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Sub DesplegarError(ByRef ControlError As System.Exception, Optional Psql As String = "", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim ErrorFinal As String
		'Cl_Funciones.PararBarraProgreso()
		Cl_VariablesGlobales.HayError = True
		Dim Aplicativo_externo As Boolean = False

		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim NombreAplicacion As String = Cl_VariablesGlobales.NombreAplicacion
		Dim NombreVersion As String = Cl_VariablesGlobales.NombreVersion

		If Not IsNothing(obj_variables_globales) Then
			IdAplicativo = obj_variables_globales.IdAplicativo
			NombreAplicacion = obj_variables_globales.NombreAplicacion
			NombreVersion = obj_variables_globales.NombreVersion
		End If

		Try
			ErrorFinal = ""

			'Validacion si la ejecucion es de un aplicativo diferente al ERP
			If (IdAplicativo >= 23 And IdAplicativo < 30) Or IdAplicativo = 11 Then
				Aplicativo_externo = True
				Try
					Cl_VariablesGlobales.MensajeHappgi += IIf(String.IsNullOrEmpty(Cl_VariablesGlobales.MensajeHappgi), String.Empty, ControlError.Message)
				Catch ex As Exception
				End Try
			End If
			Try
				ErrorFinal += "Empresa: " & Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales).ToString & vbCrLf
			Catch ex As Exception

			End Try

			ErrorFinal += "Aplicación: " & NombreAplicacion & "  " & NombreVersion & vbCrLf
			ErrorFinal += "Version: " & Cl_Funciones.VersionApl(My.Application.Info, 2) & vbCrLf
			'ErrorFinal += "Proceso: " & ControlError.StackTrace & vbCrLf
			ErrorFinal += "Fecha: " & Now.ToString & vbCrLf
			ErrorFinal += "Nombre Equipo: " & Cl_Funciones.GetNombreEquipo(obj_variables_globales) & vbCrLf
			ErrorFinal += "Codigo: " & ControlError.GetHashCode().ToString & vbCrLf
			ErrorFinal += "Error: " & ControlError.Message & vbCrLf & vbCrLf
			If Len(Psql) > 0 Then
				ErrorFinal += "Mensaje: " & Psql & vbCrLf

			End If

			ErrorFinal += "Proceso: " & ControlError.TargetSite.ToString & vbCrLf

			If Aplicativo_externo = False Then
				Cl_FuncionesForms.MensajeError(ErrorFinal)
			Else
				Throw New ApplicationException()
			End If

		Catch ex As Exception
			If Aplicativo_externo = False Then
				ErrorFinal = "Fecha: " & Now.ToString & vbCrLf
				ErrorFinal += "Nombre Equipo: " & Cl_Funciones.GetNombreEquipo(obj_variables_globales) & vbCrLf
				ErrorFinal += "Error Nro: " & ControlError.GetHashCode().ToString & vbCrLf
				ErrorFinal += "Error: " & ControlError.Message & vbCrLf
				ErrorFinal += "Proceso: " & ControlError.TargetSite.ToString & vbCrLf
				Cl_FuncionesForms.MensajeError(ErrorFinal)
			Else
				ErrorFinal = "Fecha: " & Now.ToString & vbCrLf
				ErrorFinal += "Error: " & ControlError.Message & vbCrLf
				'ErrorFinal += "Proceso: " & ControlError.TargetSite.ToString & vbCrLf
				Throw New ApplicationException(String.Format("Inconsistencia: {0}", ErrorFinal))
			End If

		End Try

	End Sub
	Public Shared Sub IgnorarError(ByRef ControlError As System.Exception, Optional Psql As String = "")
		Dim ErrorFinal As String
		Cl_Funciones.PararBarraProgreso()
		Cl_VariablesGlobales.HayError = True
		Try
			ErrorFinal = "Empresa: " & Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa").ToString & vbCrLf
			ErrorFinal += "Aplicación: " & Cl_VariablesGlobales.NombreAplicacion & "  " & Cl_VariablesGlobales.NombreVersion & vbCrLf
			ErrorFinal += "Version: " & Cl_Funciones.VersionApl(My.Application.Info, 2) & vbCrLf

			'ErrorFinal += "Proceso: " & ControlError.StackTrace & vbCrLf


			ErrorFinal += "Fecha: " & Now.ToString & vbCrLf
			ErrorFinal += "Nombre Equipo: " & Cl_Funciones.GetNombreEquipo & vbCrLf
			ErrorFinal += "Codigo: " & ControlError.GetHashCode().ToString & vbCrLf
			ErrorFinal += "Error: " & ControlError.Message & vbCrLf & vbCrLf
			If Len(Psql) > 0 Then
				ErrorFinal += "Mensaje: " & Psql & vbCrLf

			End If

			ErrorFinal += "Proceso: " & ControlError.TargetSite.ToString & vbCrLf


			'Cl_FuncionesForms.MensajeError(ErrorFinal)
		Catch ex As Exception
			ErrorFinal = "Fecha: " & Now.ToString & vbCrLf
			ErrorFinal += "Nombre Equipo: " & Cl_Funciones.GetNombreEquipo & vbCrLf
			ErrorFinal += "Error Nro: " & ControlError.GetHashCode().ToString & vbCrLf
			ErrorFinal += "Error: " & ControlError.Message & vbCrLf
			Cl_FuncionesForms.MensajeError(ErrorFinal)
		End Try

	End Sub
	Public Shared Sub DesplegarErrorMensaje(ByRef ControlError As System.Exception, Optional Psql As String = "")
		Dim ErrorFinal As String
		Cl_Funciones.PararBarraProgreso()
		Cl_VariablesGlobales.HayError = True
		Try
			ErrorFinal = Psql & vbCrLf & vbCrLf
			'ErrorFinal = "Empresa: " & Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa").ToString & vbCrLf
			'ErrorFinal += "Aplicación: " & Cl_VariablesGlobales.NombreAplicacion & "  " & Cl_VariablesGlobales.NombreVersion & vbCrLf
			'ErrorFinal += "Version: " & Cl_Funciones.VersionApl(My.Application.Info, 2) & vbCrLf

			'ErrorFinal += "Fecha: " & Now.ToString & vbCrLf
			'ErrorFinal += "Nombre Equipo: " & Cl_Funciones.GetNombreEquipo & vbCrLf
			'ErrorFinal += "Codigo: " & ControlError.GetHashCode().ToString & vbCrLf
			ErrorFinal += ControlError.Message & vbCrLf & vbCrLf
			'If Len(Psql) > 0 Then
			'ErrorFinal += "Mensaje: " & Psql & vbCrLf
			'End If

			'ErrorFinal += "Proceso: " & ControlError.TargetSite.ToString & vbCrLf

			Cl_FuncionesForms.MensajeCritico(ErrorFinal)


			'Cl_FuncionesForms.MensajeError(ErrorFinal)
		Catch ex As Exception
			ErrorFinal = "Fecha: " & Now.ToString & vbCrLf
			ErrorFinal += "Nombre Equipo: " & Cl_Funciones.GetNombreEquipo & vbCrLf
			ErrorFinal += "Error Nro: " & ControlError.GetHashCode().ToString & vbCrLf
			ErrorFinal += "Error: " & ControlError.Message & vbCrLf
			Cl_FuncionesForms.MensajeError(ErrorFinal)
		End Try

	End Sub
	''' <summary>
	''' Muestra un mensaje de error de conexión
	''' </summary>
	''' <param name="PbaseD">!!!</param>
	''' <param name="Perror">Error</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.HayError
	'''    FrmMensajeErrorCon
	''' </see></remarks>
	Public Shared Sub DesplegarErrorConexion(ByVal PbaseD As String, ByVal Perror As String)
		'Cl_VariablesGlobales.HayError = True
		Dim FrmMensaje As New FrmMensajeErrorCon
		FrmMensaje.LblServidor.Text = Perror
		FrmMensaje.ShowDialog()
		Cl_VariablesGlobales.HayError = True
		'Dim FrmMensaje As New FrmMensajeErrorCon
		'FrmMensajeErrorCon.LblServidor.Text = Perror
		'Try
		'FrmMensajeErrorCon.ShowDialog()
		'Catch ex As Exception
		'End Try
	End Sub

	''' <summary>
	''' Carga un control HgiCombo
	''' </summary>
	''' <param name="Combo">Combo</param>
	''' <param name="PStrSql">Sentencia sql</param>
	''' <relation>Controles</relation>
	''' <remarks><see>
	'''    Cl_Funciones.CargarDatosCombo
	''' </see></remarks>
	Public Shared Sub CargarCombo(ByRef Combo As HgiCombo, ByVal PStrSql As String)
		Dim Cmd As New Cl_EjecutarSQL
		Dim dt As New DataTable

		dt = Cmd.SelectSqlDataSetOLEDB(PStrSql, "TB1").Tables("TB1")
		dt = Cmd.SelectSql(PStrSql)
		Cl_Funciones.CargarDatosCombo(Combo, dt)
	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PTabla">Tabla</param>
	''' <param name="Codigo">1 Muestra código, 2 muestra descripción, 3 muestra y guarda descripción</param>
	''' <param name="MuestraId">True o False</param>
	''' <param name="MuestrNombre">True o False</param>
	''' <param name="PMuestraValor">True o False</param>
	''' <param name="PCondicion">Condición</param>
	''' <relation>Presentación</relation>
	''' <returns>Formulario búsqueda</returns>
	''' <remarks><see>
	'''    SqlTabla
	'''    Cl_Funciones.GetDatosFijos1
	'''    SelectSql
	''' </see></remarks>
	Public Shared Function GetHgiLookup(ByVal PTabla As String, Optional ByVal Codigo As Byte = 1, Optional ByVal MuestraId As Boolean = False, Optional ByVal MuestrNombre As Boolean = True, Optional ByVal PMuestraValor As Boolean = False, Optional ByVal PCondicion As String = "") As FworkHgi.HgiLoockup
		Dim loockp As New HgiLoockup
		Dim DisplayMember As String = ""
		Dim ValueMember As String = ""
		Dim StrSql As String = ""
		Dim OpcionDF As String = ""
		Dim NroFilas1 As Integer = 2
		Dim Ptipo As Byte
		Dim NumColumnas As Byte = 2
		'Dim Columnas As Integer
		DisplayMember = "Descripcion"
		ValueMember = "Codigo"
		Select Case PTabla
			Case "AceptacionAdquiriente"
				StrSql = "NO"
				OpcionDF = "AceptacionAdquiriente"
				NroFilas1 = 13


			Case "EstadosCaja"
				StrSql = "NO"
				OpcionDF = "EstadosCaja"
				NroFilas1 = 3
			Case "EstadoCitas"
				StrSql = "NO"
				OpcionDF = "EstadoCitas"
				NroFilas1 = 13

			Case "EstadoPagosE"
				StrSql = "NO"
				OpcionDF = "EstadoPagosE"
				NroFilas1 = 4

			Case "Naturaleza"
				StrSql = "NO"
				OpcionDF = "Naturaleza"


			Case "TblActividades"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblAplicativos"
				StrSql = "NO"
				OpcionDF = "Aplicativos"
				NroFilas1 = 6

			Case "TblBodegas"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblCargos"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblClasesDoc"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblConActivos"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblConceptos"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblConceptosPago"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblCCosto"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblDenominaciones"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblDescuentosDian"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblDotaciones"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblEdiciones"
				StrSql = "NO"
				OpcionDF = "Ediciones"
				NroFilas1 = 3

			Case "TblEmpleados"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblEmpresas"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblEntidades"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblEvaluacion"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblEstado"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblEstados"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblEscolaridad"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblFormasdePago"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblLineas"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "ListaPrecios"
				StrSql = "NO"
				OpcionDF = "ListaPrecios"
				NroFilas1 = 8
			Case "TblMMFormatosValor"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas, PCondicion)
			Case "TblPOSParametro1"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblPOSParametro2"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblPlanContable"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblProductos"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblProfesiones"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblReferencias"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblRegimenTrib"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblSubCCosto"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblSucursales"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblTareasTiposParametros"
				StrSql = SqlTabla(PTabla, Ptipo, Codigo)
				Codigo = 2

			Case "TblTiposDoc"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblTerceros"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblTipoContrato"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblTiposCorreo"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)


			Case "TblTiposEvento"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblTiposTercero"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblTiposCotizantes"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblTransacciones", "TblTransaccionesActivar"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblUsuarios"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblParentesco"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)


			Case "TblPerfiles"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)

			Case "TblParametrosMesas"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
			Case "TblPendientes"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)
				MuestraId = True
			Case "TblVendedores"
				StrSql = SqlTabla(PTabla, Ptipo, NumColumnas)





			Case "TipoIncapacidad"
				StrSql = "NO"
				OpcionDF = PTabla
				'NroFilas = 3
				'NumColumnas = 1




			Case Else
				If Left(PTabla, 3) <> "Tbl" And Left(PTabla, 3) <> "Qry" Then
					StrSql = "NO"
					OpcionDF = PTabla
					NroFilas1 = 6

				Else
					StrSql = "Select * "
					StrSql += " from " & PTabla & vbCrLf

				End If

		End Select

		If StrSql = "NO" Then
			loockp.DataSource = Cl_Funciones.GetDatosFijos(OpcionDF)







		Else
			Dim Cmd As New Cl_EjecutarSQL
			loockp.DataSource = Cmd.SelectSql(StrSql)
		End If
		Select Case Codigo
			Case 1
				loockp.ValueMember = ValueMember
				loockp.DisplayMember = ValueMember
			Case 2, 0
				loockp.ValueMember = ValueMember
				loockp.DisplayMember = DisplayMember
			Case 3
				loockp.ValueMember = DisplayMember
				loockp.DisplayMember = DisplayMember
		End Select


		Try
			With loockp
				.PopulateColumns()
				Try
					.Columns("Codigo").Visible = MuestraId
					.Columns("Descripcion").Visible = MuestrNombre

				Catch ex As Exception

				End Try
				'Try
				'    .Columns("Valor").Visible = PMuestraValor
				'Catch ex As Exception

				'End Try


				.BestFit()
			End With
		Catch ex As Exception

		End Try



		Return loockp

	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="Tabla">Tabla</param>
	''' <param name="PTipo">Tipo</param>
	''' <param name="PColumnas">Columnas</param>
	''' <param name="PCondicion">Condición</param>
	''' <relation>Datos</relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function SqlTabla(ByVal Tabla As String, ByRef PTipo As Byte, ByRef PColumnas As Byte, Optional ByVal PCondicion As String = "") As String
		Dim StrSql As String = ""
		Dim CClave(0) As String
		Dim Des As String = ""
		Dim Val As String = ""
		Dim ConsultaCostoEnF6 As Boolean
		Dim UtilidadPonderada As Boolean

		PTipo = 1
		TablaCampo(Tabla, CClave, Des, Val, 0)
		If Tabla = "" Then
			Return ""
		End If


		StrSql = "Select " & vbCrLf
		StrSql += CClave(0) & " as Codigo " & vbCrLf
		StrSql += "," & Des & " as Descripcion " & vbCrLf
		If Len(Val) > 0 Then

			StrSql += ", " & Val & " as Valor " & vbCrLf
		End If


		Select Case Tabla


			Case "TblProductosPr"
				'Cl_FuncionesBD.QryProductosPed()
				'Cl_FuncionesBD.QrySaldosInvP()
				PColumnas = 6
				StrSql = "Select max(TblProductos.StrIdProducto) as Producto" & vbCrLf
				StrSql += ",MAX(TblProductos.StrDescripcion) as Descripcion" & vbCrLf
				If Cl_VariablesGlobales.BolProductoConsultaCodAlt Then
					StrSql += ",MAX(TblProductos.StrCodAlterno) as CodigoAlt" & vbCrLf
					PColumnas = PColumnas + 1
				End If
				If Cl_VariablesGlobales.InformacionXEmpresa = 0 Then
					StrSql += "  ,MAX(TblSaldosInv.IntEmpresa) as Empresa" & vbCrLf
					PColumnas = PColumnas + 1
				End If
				StrSql += ",TblSaldosInv.IntBodega as Bodega" & vbCrLf
				StrSql += ",SUM(TblSaldosInv.IntCantidadFinal) as Cantidad" & vbCrLf
				StrSql += ",MAX(TblProductos.IntPrecio1) as Precio1" & vbCrLf
				StrSql += ",MAX(TblProductos.IntPrecio2) as Precio2" & vbCrLf
				If Cl_FuncionesBD.GetEmpresaCampoString("IntF6TodasListas") = 1 Then
					StrSql += ",MAX(TblProductos.IntPrecio3) as Precio3" & vbCrLf
					StrSql += ",MAX(TblProductos.IntPrecio4) as Precio4" & vbCrLf
					StrSql += ",MAX(TblProductos.IntPrecio5) as Precio5" & vbCrLf
					StrSql += ",MAX(TblProductos.IntPrecio6) as Precio6" & vbCrLf
					StrSql += ",MAX(TblProductos.IntPrecio7) as Precio7" & vbCrLf
					StrSql += ",MAX(TblProductos.IntPrecio8) as Precio8" & vbCrLf
					PColumnas = PColumnas + 6
				End If
				'If PPedido1 Then
				'StrSql += ",QryProductos.IntSaldoFinal as Pedido" & vbCrLf
				'End If

				Select Case Cl_FuncionesBD.GetEmpresaCampoString("Strf8Dato1")
					Case "Parametro1"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrProductoparametro1")) > 0 Then
							StrSql += ",Max(TblProdParametro1.StrDescripcion) as '" & StrConv(Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrProductoparametro1"), " ", ""), VbStrConv.ProperCase) & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If

					Case "Costo"
						'se valida si tiene seguridad en campos
						If Cl_VariablesGlobales.SeguridadEnCampos = 1 Then
							'se valida si puede consultar el costo
							If Cl_VariablesGlobales.Usuario.ConsultaCosto Then
								StrSql += ",AVG(TblSaldosInv.intValorFinal) as Costo" & vbCrLf
								PColumnas = PColumnas + 1
								ConsultaCostoEnF6 = True
							End If

						Else
							StrSql += ",AVG(TblSaldosInv.intValorFinal) as Costo" & vbCrLf
							PColumnas = PColumnas + 1
							ConsultaCostoEnF6 = True
						End If
					Case "Ubicacion"
						StrSql += ",MAX(TblMaximoMinimo.StrUbicacion )as Ubicacion" & vbCrLf
						PColumnas = PColumnas + 1

					Case "Dato1"
						If Len(Cl_VariablesGlobales.ProdDato1) > 0 Then
							StrSql += ",MAX(TblProductos.StrParam1) as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.ProdDato1, " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato2"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto")) > 0 Then
							StrSql += ",Max(TblProductos.StrParam2) as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Utilidad Ponderada"
						Dim Bodega As New HgiComboTabla

						Bodega.TxtClave.Text = "*"
						Cl_FuncionesBD.QryTmpProductos(Bodega)

						If Cl_VariablesGlobales.IntFormaCosteo = 0 Then
							StrSql += ",CASE WHEN (MAX(TmpProductos.IntValorFinal) = 0) THEN 0 " & vbCrLf
							StrSql += "ELSE MAX((TblProductos.IntPrecio1 / NULLIF(TmpProductos.IntValorFinal,0)) - 1) END AS UtilidadPonderada" & vbCrLf
						Else
							StrSql += ",CASE WHEN MAX(TblProductos.IntPrecio1) = 0 THEN 0 " & vbCrLf
							StrSql += "ELSE MAX((TblProductos.IntPrecio1 - TmpProductos.IntValorFinal) / NULLIF(TblProductos.IntPrecio1,0)) END AS UtilidadPonderada" & vbCrLf
						End If

						PColumnas = PColumnas + 1
						ConsultaCostoEnF6 = True
						UtilidadPonderada = True
				End Select

				Select Case Cl_FuncionesBD.GetEmpresaCampoString("Strf8Dato2")
					Case "Dato1"
						If Len(Cl_VariablesGlobales.ProdDato1) > 0 Then
							StrSql += ",MAX(TblProductos.StrParam1) as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.ProdDato1, " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato2"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto")) > 0 Then
							StrSql += ",Max(TblProductos.StrParam2) as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato3"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")) > 0 Then
							StrSql += ",Max(TblProductos.StrParam3) as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato4"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam4Producto")) > 0 Then
							StrSql += ",Max(TblProductos.StrParam4) as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam4Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Utilidad"
						StrSql += ",MAx(TblProductos.IntPorcentaje) as Porcentaje" & vbCrLf
						PColumnas = PColumnas + 1
					Case "Ubicacion"
						StrSql += ",MAX(TblMaximoMinimo.StrUbicacion) as Ubicacion" & vbCrLf
						PColumnas = PColumnas + 1
				End Select


			Case "TblVendedores"
				StrSql = "Select " & vbCrLf
				StrSql += "TblVendedores.StrIdVendedor as Codigo " & vbCrLf
				StrSql += "," & Des & " as Descripcion " & vbCrLf

			Case "TblPendientes"
				StrSql = "Select IntDocumento As Codigo" & vbCrLf
				PCondicion += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

				If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntTempxUsuario") Then
					PCondicion += "EXCEPT" & vbCrLf
					PCondicion += "SELECT strTemporal FROM TblUsuariosTemporales" & vbCrLf
					PCondicion += "where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					PCondicion += "And StrUsuario <> '" & Cl_VariablesGlobales.GStrCampoDes & "'" & vbCrLf
				End If
				PColumnas = 1

				'StrConv(textbox.text, VbStrConv.ProperCase)
			Case "TblProductosPed"
				Cl_FuncionesBD.QryProductosPedTransaccion()
				Cl_FuncionesBD.QrySaldosInvP()
				PColumnas = 6
				StrSql = "Select TblProductos.StrIdProducto as Producto" & vbCrLf
				StrSql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
				If Cl_VariablesGlobales.BolProductoConsultaCodAlt Then
					StrSql += ",TblProductos.StrCodAlterno as CodigoAlt" & vbCrLf
					PColumnas = PColumnas + 1
				End If

				StrSql += ",TblSaldosInv.IntBodega as Bodega" & vbCrLf
				StrSql += ",TblSaldosInv.IntCantidadFinal as Cantidad" & vbCrLf
				StrSql += ",TblProductos.IntPrecio1 as Precio1" & vbCrLf
				StrSql += ",QryProductos.IntSaldoFinal as Pedido" & vbCrLf


				Select Case Cl_FuncionesBD.GetEmpresaCampoString("Strf8Dato1")
					Case "Parametro1"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrProductoparametro1")) > 0 Then
							StrSql += ",TblProdParametro1.StrDescripcion as '" & StrConv(Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrProductoparametro1"), " ", ""), VbStrConv.ProperCase) & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Costo"
						StrSql += ",TblSaldosInv.intValorFinal as Costo" & vbCrLf
						PColumnas = PColumnas + 1
					Case "Dato1"
						If Len(Cl_VariablesGlobales.ProdDato1) > 0 Then
							StrSql += ",TblProductos.StrParam1 as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.ProdDato1, " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato2"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto")) > 0 Then
							StrSql += ",TblProductos.StrParam2 as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
				End Select

				Select Case Cl_FuncionesBD.GetEmpresaCampoString("Strf8Dato2")
					Case "Dato1"
						If Len(Cl_VariablesGlobales.ProdDato1) > 0 Then
							StrSql += ",TblProductos.StrParam1 as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_VariablesGlobales.ProdDato1, " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato2"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto")) > 0 Then
							StrSql += ",TblProductos.StrParam2 as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato3"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")) > 0 Then
							StrSql += ",TblProductos.StrParam3 as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Dato4"
						If Len(Cl_FuncionesBD.GetEmpresaCampoString("StrParam4Producto")) > 0 Then
							StrSql += ",TblProductos.StrParam4 as '" & Cl_FuncionesTexto.ReemplazaCaracter(Cl_FuncionesBD.GetEmpresaCampoString("StrParam4Producto"), " ", "") & "'" & vbCrLf
							PColumnas = PColumnas + 1
						End If
					Case "Utilidad"
						StrSql += ",TblProductos.IntPorcentaje as Porcentaje" & vbCrLf
						PColumnas = PColumnas + 1
				End Select




				'StrConv(textbox.text, VbStrConv.ProperCase)
			Case "TblLotes"
				StrSql = "Select Distinct(TblLotes.StrLote) as Lote" & vbCrLf
				StrSql += ",MAX(TblLotes.DatVencimiento) as Fecha" & vbCrLf
				PColumnas = 2
			Case "TblLotesCant"
				StrSql = "Select TblLotes.StrLote as Lote" & vbCrLf
				StrSql += ",TblLotes.DatVencimiento as Fecha" & vbCrLf
				StrSql += ",IntBodega as Bodega"
				StrSql += ",IntCantidadFinal as Saldo" & vbCrLf
				PColumnas = 4

			Case "QryConSaldos"
				StrSql = "Select StrReferencia as DocRef" & vbCrLf
				StrSql += ",DatFecha as Fecha" & vbCrLf
				StrSql += ",IntSaldo as Saldo" & vbCrLf
				PColumnas = 3

			Case "TblDetalleDocumentos"
				StrSql = "Select TblDetalleDocumentos.IntTransaccion as Tr" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntDocumento as Doc" & vbCrLf
				StrSql += ",TblDocumentos.DatFecha as Fecha"
				StrSql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
				StrSql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
				StrSql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" & vbCrLf
				StrSql += ",TblDetalleDocumentos.IntValorUnitario as Valor" & vbCrLf
				StrSql += ",TblDetalleDocumentos.strserie as Serie" & vbCrLf
				PColumnas = 9
			Case "ProductosTercero"
				StrSql = "Select TblProductosTercero.StrTercero as Codigo" & vbCrLf
				StrSql += ",TblTerceros.StrNombre as Descripcion" & vbCrLf
				StrSql += ",TblProductosTercero.IntPrecio as Precio"
				StrSql += ",TblProductosTercero.StrMoneda as Moneda" & vbCrLf
				PColumnas = 4




		End Select
		Select Case Tabla

			Case "TblProductos"
				If Cl_VariablesGlobales.BolProductoConsultaCodAlt Then
					StrSql += ",TblProductos.StrCodAlterno as Codigoalt" & vbCrLf
					PColumnas = PColumnas + 1
				End If

				If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntF4ListasDePrecio") = True And (Cl_VariablesGlobales.FormaPpal.ActiveControl.Name = "FrmDocumentosPos" Or Cl_VariablesGlobales.FormaPpal.ActiveControl.Name = "FrmDocumentos") Then

					If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntF4TodasListas") = True Then
						StrSql += ",MAX(TblProductos.IntPrecio1) as Precio1" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio2) as Precio2" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio3) as Precio3" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio4) as Precio4" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio5) as Precio5" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio6) as Precio6" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio7) as Precio7" & vbCrLf
						StrSql += ",MAX(TblProductos.IntPrecio8) as Precio8" & vbCrLf
						PColumnas = PColumnas + 8
					Else
						Select Case Cl_FuncionesBD.GetEmpresaCampoString("Strf4Dato1")
							Case "Precio 1"
								StrSql += ",MAX(TblProductos.IntPrecio1) as Precio1" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 2"
								StrSql += ",MAX(TblProductos.IntPrecio2) as Precio2" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 3"
								StrSql += ",MAX(TblProductos.IntPrecio3) as Precio3" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 4"
								StrSql += ",MAX(TblProductos.IntPrecio4) as Precio4" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 5"
								StrSql += ",MAX(TblProductos.IntPrecio5) as Precio5" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 6"
								StrSql += ",MAX(TblProductos.IntPrecio6) as Precio6" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 7"
								StrSql += ",MAX(TblProductos.IntPrecio7) as Precio7" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 8"
								StrSql += ",MAX(TblProductos.IntPrecio8) as Precio8" & vbCrLf
								PColumnas = PColumnas + 1
							Case ""
						End Select

						Select Case Cl_FuncionesBD.GetEmpresaCampoString("Strf4Dato2")
							Case "Precio 1"
								StrSql += ",MAX(TblProductos.IntPrecio1) as Precio1" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 2"
								StrSql += ",MAX(TblProductos.IntPrecio2) as Precio2" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 3"
								StrSql += ",MAX(TblProductos.IntPrecio3) as Precio3" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 4"
								StrSql += ",MAX(TblProductos.IntPrecio4) as Precio4" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 5"
								StrSql += ",MAX(TblProductos.IntPrecio5) as Precio5" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 6"
								StrSql += ",MAX(TblProductos.IntPrecio6) as Precio6" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 7"
								StrSql += ",MAX(TblProductos.IntPrecio7) as Precio7" & vbCrLf
								PColumnas = PColumnas + 1
							Case "Precio 8"
								StrSql += ",MAX(TblProductos.IntPrecio8) as Precio8" & vbCrLf
								PColumnas = PColumnas + 1
							Case ""
						End Select
					End If
				End If
			Case "TblTerceros", "TblTercerosAux", "TblTerceros2", "TblTercerosMaestro"
				If Cl_VariablesGlobales.BolTerceroConsultaDato1A Then
					StrSql += ",StrDato1 as Dato1" & vbCrLf
					PColumnas = 3
				End If
			Case "TblVinculados"
				StrSql += ",TblVinculados.StrDireccion as Direccion" & vbCrLf
				StrSql += ",TblCiudades.StrDescripcion as Ciudad" & vbCrLf
				StrSql += ",TblVinculados.StrBodega as Bodega" & vbCrLf

				PColumnas = PColumnas + 3

		End Select
		Select Case Tabla
			Case "TblActividadesOportunidad", "TblActividadesGestionTer"
				StrSql += "From TblActividades" & vbCrLf
			Case "TblActividadesCaso"
				StrSql += "From TblActividades" & vbCrLf
				StrSql += "Inner Join TblActividadTipoEvento on TblActividadTipoEvento.StrActividad=TblActividades.StrIdActividad " & vbCrLf
			Case "TblCajasU"
				StrSql += "From TblCajas" & vbCrLf

			Case "TblColoresDoc"
				StrSql += "FROM  TblColores" & vbCrLf
				StrSql += "Inner Join TblLotes on TblColores.StrIdColor=TblLotes.StrColor " & vbCrLf


			Case "TblCausasCaso", "TblCausasOportunidad", "TblCausasTercero"
				StrSql += "From TblCausas" & vbCrLf

			Case "TblClasesProductos", "TblClasesCausaciones"
				StrSql += "From TblClases" & vbCrLf

			Case "TblDiagnosticos", "TblDiagnosticosCaso", "TblDiagnosticosIncap"
				StrSql += "From TblDiagnosticos" & vbCrLf

			Case "TblDependencias"
				StrSql += "from TblVinculados" & vbCrLf

			Case "TblDescuentosDian"
				StrSql += "From TblDescuentosDian" & vbCrLf

			Case "TblLotesCant"
				StrSql += "from TblLotes" & vbCrLf
			Case "TblLotes"
				StrSql += "from TblLotes" & vbCrLf
				StrSql += "group by StrLote" & vbCrLf
			Case "TblProductosPr"
				'se valida si en la consulta se requerie el costo
				If ConsultaCostoEnF6 Then
					StrSql += "from QrySaldosInv as TblSaldosInv" & vbCrLf
				Else
					StrSql += "from QrySaldosInvCant as TblSaldosInv" & vbCrLf
				End If
				StrSql += "Inner join TblProductos on  TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				StrSql += "Inner join TblProdParametro1 on  TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
				StrSql += "Left join TblMaximoMinimo on  TblSaldosInv.StrProducto = TblMaximoMinimo.StrProducto and TblSaldosInv.IntBodega = TblMaximoMinimo.IntBodega" & vbCrLf

				If UtilidadPonderada Then
					StrSql += "INNER JOIN TmpProductos ON TblSaldosInv.StrProducto = TmpProductos.StrProducto " & vbCrLf
				End If
			Case "TblProductosPed"
				StrSql += "from TblProductos" & vbCrLf
				StrSql += "Left join QrySaldosInvP" & Cl_VariablesGlobales.Usuario.Usuario & " as TblSaldosInv on  TblProductos.StrIdProducto = TblSaldosInv.StrProducto" & vbCrLf
				StrSql += "Left join QryProductosPedTransaccion" & Cl_VariablesGlobales.Usuario.Usuario & " as QryProductos on  TblProductos.StrIdProducto = QryProductos.StrProducto" & vbCrLf


				StrSql += "Left join TblProdParametro1 on  TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
			Case "TblProductosTercero"
				StrSql += "from TblProductos" & vbCrLf

			Case "TblFondosPension", "TblFondosCesantias", "TblFondosSalud", "TblFondosCCF", "TblFondosRiesgos"
				StrSql += "From TblFondos " & vbCrLf

			Case "TblReferenciasTercero"
				StrSql += "From TblAplicativos " & vbCrLf
				StrSql += "Inner Join TblReferencias on TblAplicativos.StrReferencia=TblReferencias.StrIdReferencia " & vbCrLf

			Case "TblTallasDoc"
				StrSql += "FROM  TblTallas" & vbCrLf
				StrSql += "Inner Join TblLotes on TblTallas.StrIdTalla=TblLotes.StrTalla " & vbCrLf

			Case "TblTercerosAux", "TblTerceros2", "TblTercerosMaestro"
				StrSql += "FROM  TblTerceros" & vbCrLf

			Case "TblTransaccionesDoc", "TblTransaccionesPag", "TblTransaccionesCau", "TblTransaccionesActivar"
				StrSql += "From TblTransacciones" & vbCrLf
			Case "TblTransaccionesFE"
				StrSql += "From TblTransacciones" & vbCrLf
				StrSql += "Where IntEmpresa = '" & Cl_VariablesGlobales.EmpresaActual & "'" & vbCrLf
				StrSql += "And IntVisible = 1" & vbCrLf
				StrSql += "And IntTipoDocumentoElectronico = 1" & vbCrLf
			Case "QryConSaldos"
				'StrSql += "from TblProductos" & vbCrLf
				If Cl_VariablesGlobales.ModoActual = 1 Then
					StrSql += "From QryConSaldosNIIF as QryConSaldos" & vbCrLf
				Else
					StrSql += "From QryConSaldosPCGA as QryConSaldos" & vbCrLf

				End If
			Case "TblDetalleDocumentos"
				StrSql += "from TblDetalleDocumentos" & vbCrLf
				StrSql += "INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa" & vbCrLf
				StrSql += "INNER JOIN TblTerceros  ON  TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
				StrSql += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
			Case "ProductosTercero"
				StrSql += "from TblProductosTercero" & vbCrLf
				StrSql += "INNER JOIN TblTerceros  ON TblTerceros.StrIdTercero = TblProductosTercero.StrTercero" & vbCrLf
			Case "QryPresentacionE"
				StrSql += "from QryPresentacion" & vbCrLf

			Case "TblTareasTiposParametros"
				StrSql += "From TblTareasTiposParametros " & vbCrLf
			Case "TblVendedores"
				StrSql += "FROM TblVendedores " & vbCrLf
				If CType(Cl_FuncionesBD.GetTransaccionCampoInteger(Cl_VariablesGlobales.GStrCampoDes, "IntVendedorPorCaja"), Boolean) = True Then
					StrSql += "INNER JOIN TblVendedoresCaja ON TblVendedores.StrIdVendedor = TblVendedoresCaja.StrIdVendedor" & vbCrLf
				End If
			Case Else
				StrSql += "from " & Tabla & vbCrLf
				If Len(PCondicion) > 0 Then
					StrSql += PCondicion & vbCrLf

				End If


		End Select


		Select Case Tabla
			Case "TblCajasU"
				StrSql += "Inner join TblUsuariosCaja on TblCajas.StrIdCaja=TblUsuariosCaja.StrIdCaja" & vbCrLf


			Case "TblProductosEquivalentes"
				StrSql += "INNER JOIN TblProductos on TblProductosEquivalentes.StrEquivalente = tblProductos.StrIdProducto" & vbCrLf

			Case "TblProductosTercero"
				StrSql += "INNER JOIN TblProductosTercero  on  TblProductos.StrIdProducto = TblProductosTercero.StrProducto" & vbCrLf

			Case "TblLotesCant"
				StrSql += "Left JOIN QrySaldosInv as TblSaldosInv on (TblLotes.StrProducto = TblSaldosInv.StrProducto" & vbCrLf
				StrSql += "And TblLotes.StrLote = TblSaldosInv.StrLote  And TblLotes.StrTalla = TblSaldosInv.StrTalla And TblLotes.StrColor = TblSaldosInv.StrColor)" & vbCrLf

			Case "TblTerceros"
				If Cl_VariablesGlobales.MaestrosXEmpresa = 1 Then
					StrSql += "INNER JOIN TblTercerosXEmpresa on TblTercerosXEmpresa.StrTercero = TblTerceros.StrIdTercero  "
				End If
			Case "TblVinculados"
				StrSql += "INNER JOIN TblCiudades ON TblVinculados.StrZona = TblCiudades.StrIdCiudad  "

		End Select

		Select Case Tabla
			Case "TblAgendaEstados"
				StrSql += "Where IntTipo=" & Cl_VariablesGlobales.GStrCampoClave1 & vbCrLf
			Case "TblConceptosNomDIAN"
				StrSql += "Where IntOperacion=" & Cl_VariablesGlobales.GStrCampoClave1 & vbCrLf
			Case "TblConceptosNotasDIAN"
				Dim Tipo As Int32 = 0
				Select Case Cl_VariablesGlobales.TipoTransaccion
					Case 3, 8, 9, 11
						Tipo = 3
					Case 2
						Tipo = Cl_VariablesGlobales.TipoTransaccion
				End Select
				StrSql += "Where IntTipo=" & Tipo & vbCrLf
			Case "TblActividadesCaso"
				Dim cmd As New Cl_EjecutarSQL
				Dim dt As DataTable
				Dim n As Integer
				Dim Actividad As String = "NO"
				'se valida si la edicion es avanzada
				If Cl_VariablesGlobales.IdEdicion = 3 Then
					'se captura si tiene opciones extras, si la respuesta es NO, es por que no tiene opciones extras.
					Actividad = Cl_Versiones.PermisosExtras(7, 0, 0)
				End If


				StrSql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
				StrSql += "And TblActividadTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
				dt = cmd.SelectSql(StrSql)
				n = dt.Rows.Count
				If n = 0 Then
					StrSql = "Select " & vbCrLf
					StrSql += CClave(0) & " as Codigo " & vbCrLf
					StrSql += "," & Des & " as Descripcion " & vbCrLf
					StrSql += "From TblActividades" & vbCrLf
					StrSql += "Where (IntTipo=0 or IntTipo=2)" & vbCrLf
				End If
				If Actividad <> "NO" Then
					StrSql += "And StrIdActividad IN(" & Actividad & ")" & vbCrLf
				End If
			Case "TblActividadesOportunidad"
				Dim Actividad As String
				'se captura si tiene opciones extras, si la respuesta es NO, es por que no tiene opciones extras.
				Actividad = Cl_Versiones.PermisosExtras(7, 0, 0)
				StrSql += "Where (IntTipo=0 or IntTipo=1)" & vbCrLf
				If Actividad <> "NO" Then
					StrSql += "And StrIdActividad IN(" & Actividad & ")" & vbCrLf
				End If
			Case "TblActividadesGestionTer"
				StrSql += "Where (IntTipo=0 or IntTipo=3)" & vbCrLf
			Case "TblBodegas"
				StrSql += "Where IntIdbodega = IntIdbodega" & vbCrLf
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "And IntEstado<>2" & vbCrLf
				End If
				Dim PBodegas As String
				PBodegas = Cl_Versiones.PermisosExtras(3, 0, 0)
				If PBodegas <> "NO" Then
					StrSql += "And IntIdbodega IN(" & PBodegas & ")" & vbCrLf
				End If
			Case "TblCajasU"
				StrSql += "Where TblUsuariosCaja.strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
			Case "TblCausasCaso"
				StrSql += "Where (IntTipo=0 or IntTipo=2)"
			Case "TblCausasOportunidad"
				StrSql += "Where (IntTipo=0 or IntTipo=1)"
			Case "TblCausasTercero"
				StrSql += "Where (IntTipo=0 or IntTipo=3)"
			Case "TblClasesCausaciones"
				StrSql += "Where (IntTipo=0 or IntTipo=1)"
			Case "TblClasesProductos"
				StrSql += "Where (IntTipo=0 or IntTipo=2)"

			Case "TblCCosto"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "And IntEstado=1" & vbCrLf
				End If

			Case "TblColoresDoc"
				If Len(Cl_VariablesGlobales.GStrCampoClave1) > 0 Then
					StrSql += "Where StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
					StrSql += " Group by  TblColores.StrIdColor, TblColores.StrDescripcion " & vbCrLf
				End If

			Case "TblComprobantes"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Case "TblConceptosNom"
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntEstado=1" & vbCrLf

				End If
			Case "TblConceptosPago"
				StrSql += "Where StrIdConceptoPago = StrIdConceptoPago" & vbCrLf
				Dim PConceptoPago As String
				PConceptoPago = Cl_Versiones.PermisosExtras(6, 0, 0)
				If PConceptoPago <> "NO" Then
					StrSql += "And StrIdConceptoPago IN(" & PConceptoPago & ")" & vbCrLf
				End If

			Case "TblConActivos"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Case "TblConGrupos"
				StrSql += "Where   IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Case "TblDiagnosticosCaso"
				StrSql += "Where (IntTipo=0 or IntTipo=1)"
			Case "TblDiagnosticosIncap"
				StrSql += "Where (IntTipo=0 or IntTipo=2)"

			Case "TblEmpleados"
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntEstado=1" & vbCrLf
				End If
			Case "TblEmpresas"
				StrSql += "Where IntIdEmpresa = IntIdEmpresa" & vbCrLf

				Dim PEmpresas As String
				PEmpresas = Cl_Versiones.PermisosEmpresa()
				If PEmpresas <> "NO" Then
					StrSql += "And IntIdEmpresa IN(" & PEmpresas & ")" & vbCrLf
				End If

			Case "TblEstado"
				Dim n As Integer
				Dim dt2 As New DataTable
				Dim StrCondicion As String = ""
				Dim cmd As New Cl_EjecutarSQL


				Dim Estado As String
				'se captura si tiene opciones extras, si la respuesta es NO, es por uqe no tiene opciones extras.
				Estado = Cl_Versiones.PermisosExtras(8, 0, 0)
				'se valida si consulta inactivos
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrCondicion += "Where IntEstado=1" & vbCrLf
					If Estado <> "NO" Then
						StrCondicion += "And IntIdEstado IN(" & Estado & ")" & vbCrLf
					End If
				Else
					If Estado <> "NO" Then
						StrCondicion += "Where  IntIdEstado IN(" & Estado & ")" & vbCrLf
					End If

				End If

				StrSql = "Select IntIdEstado as Codigo ,StrDescripcion as Descripcion from TblEstado" & vbCrLf
				StrSql += "Inner Join TblEstadosXTipoEvento on TblEstadosXTipoEvento.StrEstado=TblEstado.IntIdEstado " & vbCrLf
				If StrCondicion <> "" Then
					StrSql += StrCondicion & vbCrLf
					StrSql += "and  TblEstadosXTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
				Else
					StrSql += "where  TblEstadosXTipoEvento.StrTipoEvento='" & Cl_VariablesGlobales.CRMTipoEvento & "'" & vbCrLf
				End If
				StrSql += "Order By StrDescripcion" & vbCrLf
				dt2 = cmd.SelectSql(StrSql)
				n = dt2.Rows.Count
				If n = 0 Then
					StrSql = "Select IntIdEstado as Codigo ,StrDescripcion as Descripcion from TblEstado" & vbCrLf

				End If
			Case "TblFondosPension"
				StrSql += " Where IntTipo=2 Order By StrDescripcion "

			Case "TblFondosCesantias"
				StrSql += "Where IntTipo=2 Order By StrDescripcion "
			Case "TblFondosSalud"
				StrSql += " Where IntTipo=1 Order By StrDescripcion "

			Case "TblFondosCCF"
				StrSql += " Where IntTipo=4 "

			Case "TblFondosRiesgos"
				StrSql += " Where IntTipo=3 "

			Case "TblFormasdePago"
				StrSql += " Where Intconsulta=1 "

			Case "TblFormatosNet"
				If Len(Cl_VariablesGlobales.GStrCampoClave1) > 0 Then
					StrSql += "Where IntTipo='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				End If

			Case "TblGrupoActivos"
				StrSql += "Where   IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Case "TblLotes", "QryLotes"
				If Len(Cl_VariablesGlobales.GStrCampoClave1) > 0 Then
					StrSql += "Where StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				End If

			Case "TblLotesCant"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "And IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += "And TblLotes.StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				StrSql += "And IntBodega='" & Cl_VariablesGlobales.GStrCampoClave2 & "'" & vbCrLf
				StrSql += "And IntCantidadFinal <> 0" & vbCrLf


			Case "TblMMConceptos"
				StrSql += "INNER JOIN TblMMConceptosFormato ON TblMMConceptosFormato.StrConcepto = TblMMConceptos.StrIdConcepto" & vbCrLf
				StrSql += "Where TblMMConceptosFormato.StrFormato='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
			Case "TblMMFormatos"

				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntEstado=1" & vbCrLf
				End If

			Case "TblNivelEvento"

				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntEstado=1" & vbCrLf
				End If
			Case "TblPlanContable", "TblPlanContableNIIF", "TblPlanContablePCGA"
				PTipo = 0
				StrSql += "Where StrIdCuenta<>'0'" & vbCrLf
				StrSql += "And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				'se valida si consulta inactivos
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "And IntEstado=1" & vbCrLf
				End If


			Case "TblPresentacion", "QryPresentacion", "QryPresentacionE"
				StrSql += "Where StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
			Case "TblProductos"
				Dim PLineas As String = "NO"
				If Cl_VariablesGlobales.IdEdicion = 3 Then
					PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)
				End If

				'se valida si consulta inactivos
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntVigente<>0" & vbCrLf
					If PLineas <> "NO" Then
						StrSql += "And StrLinea IN(" & PLineas & ")" & vbCrLf
					End If
				Else
					If PLineas <> "NO" Then
						StrSql += "Where StrLinea IN(" & PLineas & ")" & vbCrLf
					End If
				End If
				StrSql += " Group  By StrIdProducto, StrDescripcion, StrCodAlterno" & vbCrLf
				StrSql += "Order By StrIdProducto, StrDescripcion, StrCodAlterno" & vbCrLf
			Case "TblProductosPr"
				'se valida si la consulta es por empresa.
				If Cl_VariablesGlobales.InformacionXEmpresa = 1 Then
					StrSql += "where  TblSaldosInv.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Else
					Dim PEmpresas As String
					PEmpresas = Cl_Versiones.PermisosEmpresa()
					If PEmpresas <> "NO" Then
						StrSql += "where  TblSaldosInv.IntEmpresa IN (" & PEmpresas & ")" & vbCrLf
					Else
						StrSql += "where  TblSaldosInv.IntEmpresa =TblSaldosInv.IntEmpresa  " & vbCrLf
					End If
				End If
				'721898 - se agrega permisos de opciones extras
				If Cl_VariablesGlobales.IdEdicion = 3 Then
					Dim PLineas As String = "NO"
					PLineas = Cl_Versiones.PermisosExtras(5, 0, 0)

					If PLineas <> "NO" Then
						StrSql += "And TblProductos.StrLinea IN(" & PLineas & ")" & vbCrLf
					End If
				End If

				StrSql += "And TblSaldosinv.IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "And TblSaldosinv.IntPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				If Cl_VariablesGlobales.F6ProductosSinSaldo = False Then
					StrSql += "And TblSaldosInv.IntCantidadFinal <> 0"
				End If

				StrSql += "And TblProductos.IntVigente<>0" & vbCrLf
				If Cl_FuncionesBD.GetEmpresaCampoString("Intf8SoloBodega") = 1 Then
					StrSql += "And TblSaldosinv.IntBodega = '" & Cl_VariablesGlobales.BodegaActual & "'" & vbCrLf
				End If
				StrSql += " Group  By TblSaldosinv.StrProducto,TblSaldosinv.IntBodega" & vbCrLf
				StrSql += "Order By TblSaldosinv.StrProducto,TblSaldosinv.IntBodega" & vbCrLf


			Case "TblProductosPed"
				StrSql += "Where TblSaldosinv.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And TblSaldosinv.IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "And TblSaldosinv.IntPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += "And TblSaldosInv.IntCantidadFinal <> 0" & vbCrLf
				StrSql += "And (QryProductos.IntTransaccion = '" & Cl_VariablesGlobales.StrTransaccionActual & "' or QryProductos.IntTransaccion  is NULL)" & vbCrLf
				StrSql += "And TblProductos.IntVigente<>0" & vbCrLf
				StrSql += "Order By TblSaldosinv.StrProducto,TblSaldosinv.IntBodega" & vbCrLf


			Case "TblProductosEquivalentes"
				StrSql += "Where StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
			Case "TblProductosTercero"
				StrSql += "Where StrTercero='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf

			Case "TblReferenciasTercero"
				StrSql += "Where StrTercero='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				StrSql += "  Group by StrIdReferencia, StrDescripcion " & vbCrLf

			Case "TblSubCCosto"
				StrSql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "And IntEstado=1" & vbCrLf
				End If
			Case "TblSucursales"
				StrSql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "And IntEstado=1" & vbCrLf
				End If
			Case "TblTallasDoc"
				If Len(Cl_VariablesGlobales.GStrCampoClave1) > 0 Then
					StrSql += "Where StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				End If
				StrSql += " Group by  TblTallas.StrIdTalla, TblTallas.StrDescripcion " & vbCrLf
			Case "TblTareasTipos"
				If Cl_VariablesGlobales.IdEdicion <= 2 Then
					StrSql += "Where StrIdTipoTarea= 1 " & vbCrLf
				End If
			Case "TblTerceros", "TblTercerosMaestro"
				Dim ingresa As Boolean
				'se valida si consulta inactivos
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntTEstado<>0" & vbCrLf
					ingresa = True
				End If
				Dim respuesta As String
				respuesta = Cl_Versiones.PermisosExtras(2, 0, 0)
				If ingresa = True Then
					If respuesta <> "NO" Then
						StrSql += "And IntTipoTercero in(" & respuesta & ")"
					End If
				Else
					If respuesta <> "NO" Then
						StrSql += "Where IntTipoTercero in(" & respuesta & ")"
						ingresa = True
					End If
				End If
				'se valida si la tabla es terceros
				If Tabla = "TblTerceros" Then
					'si  esta activo que los maestros son por empresas pasra consultar solo lo dela empresa actual
					If Cl_VariablesGlobales.MaestrosXEmpresa = 1 Then
						'si ya ingreso condicion osea el where
						If ingresa Then
							StrSql += " And TblTercerosXEmpresa.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						Else
							StrSql += "Where TblTercerosXEmpresa.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						End If
					End If
				End If
			Case "TblTercerosAux"
				Dim PCombo As New HgiComboTabla
				PCombo.TxtClave.Text = Cl_VariablesGlobales.CondicionTipoTercero
				'se valida si consulta inactivos
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntTEstado<>0" & vbCrLf
					StrSql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero")
				Else
					StrSql += "Where  IntDv >=0" & vbCrLf
					StrSql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero")
				End If

			Case "TblTiposDoc"
				Dim PTiposDoc As String
				PTiposDoc = Cl_Versiones.PermisosExtras(4, 0, 0)
				StrSql += "Where StrIdTipoDoc = StrIdTipoDoc" & vbCrLf
				If PTiposDoc <> "NO" Then
					StrSql += "And StrIdTipoDoc IN(" & PTiposDoc & ")" & vbCrLf
				End If

			Case "TblTiposEvento"
				Dim TiposEventos As String
				TiposEventos = Cl_Versiones.PermisosExtras(9, 0, 0)
				'se valida si consulta inactivos
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntEstado=1" & vbCrLf
					If TiposEventos <> "NO" Then
						StrSql += " And StrIdTipo IN(" & TiposEventos & ")" & vbCrLf
					End If
				Else
					If TiposEventos <> "NO" Then
						StrSql += " Where StrIdTipo IN(" & TiposEventos & ")" & vbCrLf
					End If
				End If
			Case "TblTransacciones"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntVisible =1" & vbCrLf

				If Cl_VariablesGlobales.GStrCampoClave1 = "#FE" Then
					StrSql += "AND IntTipoDocumentoElectronico = 1 " & vbCrLf
				End If

				If Cl_VariablesGlobales.GStrCampoClave1 = "#FEPOS" Then
					StrSql += "AND IntTipoDocumentoElectronico = 1 " & vbCrLf
					StrSql += "AND IntPuntoVenta = 1 " & vbCrLf
				End If

				If Cl_VariablesGlobales.GStrCampoClave1 = "#ImpLote" Then
					StrSql += "AND IntCausacion = 1 " & vbCrLf
				End If

				Dim ptransacciones As String
				ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
				If ptransacciones <> "NO" Then
					StrSql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
				End If

			Case "TblTransaccionesDoc"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntVisible =1" & vbCrLf
				StrSql += "And  Intcausacion =1" & vbCrLf
				Dim ptransacciones As String
				ptransacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
				If ptransacciones <> "NO" Then
					StrSql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
				End If

			Case "TblTransaccionesActivar"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntVisible =1" & vbCrLf
				Dim ptransacciones As String
				ptransacciones = Cl_Versiones.PermisosExtras(11, 0, 0)
				If ptransacciones <> "NO" Then
					StrSql += "And IntIdTransaccion IN(" & ptransacciones & ")" & vbCrLf
				End If

			Case "TblTransaccionesPag"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntCausacion =2" & vbCrLf
			Case "TblUsuarios"
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "Where IntEstadoUsuario=1" & vbCrLf
				End If
			Case "TblVinculados"
				StrSql += "Where StrTercero='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					StrSql += "And IntEstado=1" & vbCrLf
				End If
			Case "TblVotaciones"
				StrSql += "Where DatFecha='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf

			Case "TblVendedores"

				If CType(Cl_FuncionesBD.GetTransaccionCampoInteger(Cl_VariablesGlobales.GStrCampoDes, "IntVendedorPorCaja"), Boolean) = True And Cl_VariablesGlobales.IdAplicativo = 4 Then
					StrSql += "WHERE TblVendedoresCaja.StrIdCaja ='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				End If

				If Cl_VariablesGlobales.BolConsultaInactivos = False Then
					If CType(Cl_FuncionesBD.GetTransaccionCampoInteger(Cl_VariablesGlobales.GStrCampoDes, "IntVendedorPorCaja"), Boolean) = True And Cl_VariablesGlobales.IdAplicativo = 4 Then
						StrSql += "And IntEstado<>0" & vbCrLf
					Else
						StrSql += "where IntEstado<>0" & vbCrLf
					End If
				End If
				Cl_VariablesGlobales.GStrCampoDes = ""

			Case "QryConSaldos"
				StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "And IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				StrSql += "And StrCuenta='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				StrSql += "And StrTercero='" & Cl_VariablesGlobales.GStrCampoClave2 & "'" & vbCrLf
			Case "TblDetalleDocumentos"
				StrSql += "Where TblDetalleDocumentos.StrProducto ='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
				StrSql += "And TblTransacciones.IntVisible = 1" & vbCrLf
				StrSql += "And TblTransacciones.IntIdTransaccion <> '0' " & vbCrLf
				StrSql += "And TblTransacciones.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And TblDetalleDocumentos.strLote ='" & Cl_VariablesGlobales.GStrCampoClave2 & "'" & vbCrLf
				StrSql += "And TblDetalleDocumentos.IntCantidadDoc <> 0 " & vbCrLf
				StrSql += "ORDER BY TblDocumentos.DatFecha DESC " & vbCrLf
			Case "ProductosTercero"
				StrSql += "Where TblProductosTercero.StrProducto='" & Cl_VariablesGlobales.GStrCampoClave1 & "'" & vbCrLf
			Case "TblInformes"
				StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Case "TblTareasTiposParametros"
				StrSql += "Where (StrIdTipoTarea=" & PColumnas & " )"
			Case Else





		End Select
		SqlTabla = StrSql


		'   




	End Function

	''' <summary>
	''' retorna de la auditoria las tablas que tienen  registros
	''' </summary>
	''' <returns></returns>
	Public Shared Function SqlTablaAutitoria() As String
		Dim StrSql As String = ""

		StrSql = "Select  SUBSTRING(Tabla, 4, Len(Tabla)) As Tabla " & vbCrLf
		StrSql += "FROM " & Cl_VariablesGlobales.BaseDatosAU & vbCrLf
		StrSql += "Group by Tabla " & vbCrLf
		Return StrSql
	End Function

	''' <summary>
	''' Valida si un número es par
	''' </summary>
	''' <param name="PintNumero">Número</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el número es par</returns>
	''' <remarks></remarks>
	Public Shared Function NumeroPar(ByVal PintNumero As Long) As Boolean
		Dim res As Integer
		NumeroPar = False
		res = CInt(PintNumero Mod 2)
		If res = 0 Then
			NumeroPar = True
		Else
			NumeroPar = False
		End If
	End Function

	''' <summary>
	''' Copia un archivo existente en un archivo nuevo
	''' </summary>
	''' <param name="PArchivo">Archivo existente</param>
	''' <param name="PNewArchivo">Archivo nuevo</param>
	''' <param name="PSobreEscribir">True o False</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el archivo </returns>
	''' <remarks></remarks>
	Public Shared Function CopiarArchivo(ByVal PArchivo As String, ByVal PNewArchivo As String, ByVal PSobreEscribir As Boolean) As Boolean

		If System.IO.File.Exists(PArchivo) = True Then
			System.IO.File.Copy(PArchivo, PNewArchivo, PSobreEscribir)
			Return True
		End If


	End Function

	''' <summary>
	''' Obtiene los campos de una tabla
	''' </summary>
	''' <param name="PTabla">Tabla</param>
	''' <param name="PId">True o False</param>
	''' <param name="PCampo1">Campo</param>
	''' <relation>Utilidades</relation>
	''' <returns>Campos de una tabla</returns>
	''' <remarks><see>
	'''    SelectSqlDataSet
	''' </see></remarks>
	Public Shared Function CamposTabla(ByVal PTabla As String, ByRef PId As Boolean, ByRef PCampo1 As String) As String
		Dim Campos As String = ""
		Dim Campo As String
		Dim Ingresa As Boolean
		Dim Strsql As String
		Strsql = " select *"
		Strsql = Strsql & " From " & PTabla

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Columns.Count - 1
			Campo = Lector.Columns(J).ColumnName
			Ingresa = True
			If EsCampoAutoNumerico(1, PTabla, Campo) Then
				Ingresa = False
			End If
			If Campo = PCampo1 Then
				Ingresa = False
			End If
			If UCase(Campo) = "ID" Then
				Ingresa = False
				PId = True
			End If
			If Ingresa Then
				If Len(Campos) > 0 Then
					Campos += ","
				Else
					'PCampo1 = Campo

				End If
				Campos += Campo

			End If
		Next J
		Return Campos
	End Function

	''' <summary>
	''' Valida si la columna de una tabla es del tipo autonumérica
	''' </summary>
	''' <param name="bd">!!!</param>
	''' <param name="Ptabla">Tabla</param>
	''' <param name="PCampo">Columna</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si la columna de la tabla es autonumérica</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales.RetornaSql
	''' </see></remarks>
	Public Shared Function EsCampoAutoNumerico(ByVal bd As Byte, ByVal Ptabla As String, ByVal PCampo As String) As Boolean
		Dim Strsql As String
		Strsql = "SELECT COUNT(TABLE_NAME)"
		Strsql = Strsql & " From INFORMATION_SCHEMA.Columns"
		Strsql = Strsql & " WHERE COLUMNPROPERTY ( OBJECT_ID(QUOTENAME(TABLE_NAME)), COLUMN_NAME, 'IsIdentity') = 1"
		Strsql = Strsql & " AND TABLE_NAME = '" & Ptabla & "'"
		Strsql = Strsql & " AND COLUMN_NAME = '" & PCampo & "'"

		If Cl_VariablesGlobales.RetornaSql(Strsql) > 0 Then
			Return True
		Else
			Return False
		End If

	End Function

	''' <summary>
	''' Muestra un mensaje de Importar
	''' </summary>
	''' <param name="title">Título</param>
	''' <param name="filter">Filtro</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mensaje Importar</returns>
	''' <remarks></remarks>
	Public Shared Function MostarDialogoImportar1(ByVal title As String, ByVal filter As String) As String
		Dim dlg As OpenFileDialog = New OpenFileDialog()
		Dim name As String = title
		Dim n As Integer = name.LastIndexOf(".") + 1
		If n > 0 Then
			name = name.Substring(n, name.Length - n)
		End If
		dlg.Title = "Importar " & title
		dlg.FileName = name
		dlg.Filter = filter
		If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
			Return dlg.FileName
		End If
		Return ""
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Tabla"></param>
	''' <param name="Clave"></param>
	''' <param name="CampoClave"></param>
	''' <param name="CampoDes"></param>
	''' <param name="KeyCode"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function TeclaMaestro(ByVal Tabla As String, ByVal Clave As String, ByVal CampoClave As String, ByVal CampoDes As String, ByVal KeyCode As Integer, PFormadesplegue As Integer, Optional Shift As Boolean = False) As String
		Dim ApCombo As Boolean = True
		TeclaMaestro = ""
		Try

			Select Case Tabla
				Case "TblPlanContable"
					Tabla = Cl_VariablesGlobales.PlanContable
			End Select

			If Len(Tabla) = 0 Then
				Return ""

			End If
			If Tabla = "TblAplicativos" Then
				ApCombo = False
			End If
			If Tabla = "TblEdiciones" Then
				ApCombo = False
			End If

			Select Case KeyCode
				 'Si presionan F4
				Case System.Windows.Forms.Keys.F4

					If ApCombo Then
						Cl_Funciones.LlamarFrmCombo1a(Tabla, "D", CampoClave, "", CampoDes, 0, Shift)
						If Len(Cl_VariablesGlobales.GStrDatoCombo) > 0 Then
							Clave = Cl_VariablesGlobales.GStrDatoCombo
						End If
					End If


					'Si presionan F5
				Case System.Windows.Forms.Keys.F5
					Cl_Funciones.LlamarFrmRango(Tabla, "D", CampoDes)
					If Cl_VariablesGlobales.GStrDatoCombo <> vbNullString Then
						Clave = "-" & Cl_VariablesGlobales.GStrDatoCombo & "-" & Cl_VariablesGlobales.GStrDatoCombo2a
						'CboDatos.Text = "Algunos"
					End If

					'Si presionan F6
				Case System.Windows.Forms.Keys.F6

					If ApCombo Then
						Cl_Funciones.LlamarFrmCombo1a(Tabla, "D", CampoClave, "", CampoDes, 1)
						If Len(Cl_VariablesGlobales.GStrDatoCombo) > 0 Then
							Clave = "(" & Cl_VariablesGlobales.GStrDatoCombo
						End If

					End If

				Case System.Windows.Forms.Keys.F11
					Cl_VariablesGlobales.BolCrearMaestro = False
					Cl_Funciones.MostrarMaestro(Tabla, Clave)
					'Cl_Funcionesformularios()

					KeyCode = KeyCode

				Case System.Windows.Forms.Keys.F12
					Dim frm As New FrmConsultaTercero(Clave)
					frm.ShowDialog()



			End Select






			Return Clave

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CerrarFormularios()
		For Each frm As Form In Application.OpenForms
			If frm.IsMdiChild Then
				'frm.Dispose()
			Else
				frm.Activate()

				'frm.Close()
				'frm.Dispose()

			End If

		Next
	End Sub

	''' <summary>
	''' Valida un símbolo
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el símbolo es "*", "(", ")", "-", ".", "=" o ":"</returns>
	''' <remarks></remarks>
	Public Shared Function ValidaSimbolos(ByVal PTexto As String) As Boolean
		Dim Simbolo As String
		ValidaSimbolos = False
		Simbolo = Microsoft.VisualBasic.Left(PTexto, 1)
		Select Case Simbolo
			Case "*", "(", ")", "-", ".", "=", ":"
				ValidaSimbolos = True
		End Select

	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="Ptabla1">Tabla</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="PBodega">Bodega</param>
	''' <param name="PActualiza">True o False</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones.MostarDialogoImportar1
	'''    Cl_Funciones.IniciarBarrarProgreso
	'''    Cl_Funciones.EjecutaInstruccion
	'''    Cl_Funciones.TablaCampo
	'''    Cl_FuncionesTexto.ReemplazaCaracter
	'''    Cl_FuncionesBD.ValidaRegistroTabla
	'''    Cl_FuncionesForms.MensajedeInconsistencia
	''' </see></remarks>
	Public Sub LeerDeExcel(ByVal Ptabla1 As String, ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PBodega As String, ByVal PActualiza As Boolean, Optional ByVal ruta_archivo As String = "", Optional ByVal PDatFecha As Date = Nothing)


		Dim dt As DataTable = Nothing
		Dim Archivo As String
		Dim ruta As String = ""

		If Cl_VariablesGlobales.IdAplicativo < 23 Then
			Dim extension As String = "Archivos Excel(*.xls)|*.xls"
			extension = "Archivos Excel 2007|*.xlsx|Archivos Excel 2003|*.xls"
			ruta = Cl_Funciones.MostarDialogoImportar1("", extension)
		Else
			If ruta_archivo = "" Then
				Throw New ApplicationException("No se encontró ruta para importar archivo")
			Else
				ruta = ruta_archivo
			End If
		End If


		Archivo = ruta
		If Archivo = Nothing Then
			Exit Sub

		End If

		Cl_Funciones.IniciarBarrarProgreso("... Importando Datos ...", True, False)
		Try
			Dim StrConexion As String
			Dim MyConnection As System.Data.OleDb.OleDbConnection
			Dim DtSet As System.Data.DataSet
			Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
			StrConexion = "provider=Microsoft.Jet.OLEDB.4.0;"
			StrConexion = "provider=Microsoft.ACE.OLEDB.12.0;"
			StrConexion += "Data Source='" & Archivo & "'; "
			'StrConexion += "Extended Properties=Excel 8.0;"
			StrConexion += "Extended Properties=Excel 12.0;"

			MyConnection = New System.Data.OleDb.OleDbConnection(StrConexion)




			'MyConnection = New System.Data.OleDb.OleDbConnection _
			'("provider=Microsoft.Jet.OLEDB.4.0;" & _
			'" Data Source='" & Archivo & "'; " & _
			'"Extended Properties=Excel 8.0;")


			MyCommand = New System.Data.OleDb.OleDbDataAdapter _
				("select * from [" & Ptabla1 & "$]", MyConnection)
			MyCommand.TableMappings.Add("Table", "TestTable")
			DtSet = New System.Data.DataSet
			Try
				MyCommand.Fill(DtSet)
			Catch ex As Exception
				Cl_Funciones.PararBarraProgreso()
				Select Case ex.GetHashCode

					Case 0
					Case 52822235
					Case Else
						If Cl_VariablesGlobales.IdAplicativo < 23 Then
							MessageBox.Show(ex.GetHashCode)
						End If

						Cl_Funciones.DesplegarError(ex)
				End Select

				Exit Sub
			End Try
			Try
				MyConnection.Close()
				dt = DtSet.Tables(0)
			Catch ex As Exception

			End Try


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try



		'Importar los datos a la tabla
		Try
			If dt.Rows.Count Then
				Dim Nroreg As Integer = 0 'Nro de registros del archivo
				Dim NroRegIngresados As Integer = 0    'Nro de registros ingresados
				Dim NroRegActualizados As Integer = 0 ' Nro de registros actualizados
				Dim NroRegNovalidos As Integer = 0 ' Nro de registros actualizados
				Dim NroRegIgnorados As Integer = 0 ' Nro de registros Ignorados
				Dim nroColorigen As Integer = 0
				Dim StrSql As String = ""
				Dim StrSqlI As String = ""
				Dim StrSqlU As String = ""
				Dim i, j As Integer
				Dim campos() As String
				Dim valores() As String
				Dim DatoCelda As String
				Dim tipodato As String = ""
				Dim cmd As New Cl_EjecutarSQL
				Dim camposupd As String = ""
				Dim NCampoClave(0) As String
				Dim Campoclave(0) As String
				Dim PosUnidad As Integer
				Dim vigente As Boolean = True

				Dim ControlExixtenacia As Integer = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntControlExistencias")
				Dim CantidadInv As Double = 0
				Dim CrearDetalle As Boolean = True
				Dim StrMensaje As String = ""


				'Nro de registros a procesar
				Nroreg = dt.Rows.Count
				nroColorigen = dt.Columns.Count

				StrSql = "Delete from tblinconsistencias" & vbCrLf
				StrSql += "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1)


				Cl_Funciones.TablaCampo(Ptabla1, NCampoClave, "", "", 0)

				'Armar el encabezado del sql insert con los campos

				ReDim campos(NCampoClave.Length - 1)

				For j = 0 To NCampoClave.Length - 1
					campos(j) += NCampoClave(j)
				Next

				For i = 0 To dt.Columns.Count - 1
					DatoCelda = Cl_FuncionesTexto.ReemplazaCaracter(dt.Columns(i).ColumnName.ToString, " ", "")
					If Array.IndexOf(NCampoClave, DatoCelda) < 0 Then

						If DatoCelda <> "Foto" Then
							If DatoCelda <> "IntID" Then
								j = UBound(campos) + 1
								ReDim Preserve campos(j)
								campos(j) = DatoCelda

							End If
						End If
					End If
				Next

				Select Case Ptabla1
					Case "TblDetalleDocumentos"
						PosUnidad = j + 1
						ReDim Preserve campos(PosUnidad)
						campos(PosUnidad) = "StrUnidad"
				End Select





				'Armar cada detalle del insert
				i = 0
				j = 0

				ReDim Campoclave(NCampoClave.Length - 1)
				Dim Indice As Integer
				For i = 0 To dt.Rows.Count - 1
					'Segun caso 476064 se agrega validacion de inventario.
					If Ptabla1 = "TblDetalleDocumentos" Then
						If ControlExixtenacia = 2 Then
							Dim bodegainv As String
							Dim talla As String = 0
							Dim lote As String = 0
							Dim color As String = 0

							Try
								'se valida si el produto maneja kardex
								If Cl_FuncionesBD.GetProductoCampoByte(dt.Rows(i)("StrProducto"), "IntKardex") = 1 Then

									Try
										bodegainv = dt.Rows(i)("IntBodega")
									Catch ex As Exception
										bodegainv = PBodega
									End Try
									Try
										talla = dt.Rows(i)("StrTalla")
									Catch ex As Exception
									End Try
									Try
										lote = dt.Rows(i)("StrLote")
									Catch ex As Exception
									End Try
									Try
										color = dt.Rows(i)("StrColor")
									Catch ex As Exception
									End Try

									CantidadInv = Cl_FuncionesBD.GetInventarioSaldo(dt.Rows(i)("StrProducto"), lote, talla, color, bodegainv, "0", False, False, False, True)
									If CantidadInv <= 0 Then
										CrearDetalle = False
										StrMensaje = "El producto: " & dt.Rows(i)("StrProducto") & " No tiene existencias"
										NroRegNovalidos += 1
									Else
										If dt.Rows(i)("IntcantidadDoc") > CantidadInv Then
											CrearDetalle = False
											StrMensaje = "El producto: " & dt.Rows(i)("StrProducto") & " No tiene existencias"
											NroRegNovalidos += 1
										Else
											CrearDetalle = True
										End If

									End If
								Else
									CrearDetalle = True
								End If

							Catch ex As Exception

							End Try
						End If
					Else
						CrearDetalle = True
					End If

					Try
						If CrearDetalle = True Then

							If i >= 66 Then
								i = i
							End If
							ReDim valores(UBound(campos))
							camposupd = ""
							Select Case Ptabla1
								Case "TblDetalleDocumentos"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = "'" & PTransaccion & "'"
									valores(2) = PDocumento
									valores(3) = 0
									valores(4) = 0
									valores(5) = 0
									valores(6) = 0
									valores(7) = "'" & PBodega & "'"
									valores(8) = 0
									valores(9) = 0
								Case "TblDetalleDocumentosGastos"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = "'" & PTransaccion & "'"
									valores(2) = PDocumento
									valores(3) = i

								Case "TblDetallePagos"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = "'" & PTransaccion & "'"
									valores(2) = PDocumento
									valores(3) = i

								Case "TblExtensionesDian"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = "'" & PTransaccion & "'"
									valores(2) = PDocumento

								Case "TblFisico"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = Cl_VariablesGlobales.AgnoActual
									valores(2) = Cl_VariablesGlobales.PeriodoActual
									valores(3) = "'" & PTransaccion & "'"

								Case "TblFisicoFecha"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = Cl_VariablesGlobales.AgnoActual
									valores(2) = Cl_VariablesGlobales.PeriodoActual
									valores(3) = "'" & PTransaccion & "'"
									valores(4) = "'" & PDatFecha & "'"


								Case "TblTurnoLaboradoPeriodo"
									valores(0) = Cl_VariablesGlobales.EmpresaActual
									valores(1) = Cl_VariablesGlobales.AgnoActual
									valores(2) = Cl_VariablesGlobales.PeriodoActual

							End Select
							For j = 0 To dt.Columns.Count - 1
								DatoCelda = Cl_FuncionesTexto.ReemplazaCaracter(dt.Columns(j).ColumnName.ToString, " ", "")

								If DatoCelda <> "Foto" Then
									If DatoCelda <> "IntID" Then
										Try
											Indice = Array.IndexOf(campos, DatoCelda)
											valores(Indice) = "'" & dt.Rows(i)(j) & "'" & vbCrLf
											Select Case Ptabla1
												Case "TblDetalleDocumentos"
													If Indice = 3 Then
														'valores(10) = "'" & Cl_FuncionesBD.GetProductoCampoString(dt.Rows(i)(j), "StrUnidad") & "'"
														valores(PosUnidad) = "'" & Cl_FuncionesBD.GetProductoCampoString(dt.Rows(i)(j), "StrUnidad") & "'"

														vigente = Cl_FuncionesBD.GetProductoCampoByte(dt.Rows(i)(j), "intVigente")
													End If



											End Select

										Catch ex As Exception
											'Exit For
										End Try
									End If
								End If
							Next


							Try


								For j = 0 To UBound(NCampoClave)
									Campoclave(j) = valores(j)
								Next
								'
								If vigente = True Then
									StrSqlI = "Insert into " & Ptabla1 & vbCrLf
									StrSqlI += "("
									StrSqlI += campos(0)
									For j = 1 To UBound(campos)
										StrSqlI += "," & campos(j)
									Next
									StrSqlI += ")" & vbCrLf
									StrSqlI += "Values("
									StrSqlI += valores(0)
									For j = 1 To UBound(valores)
										StrSqlI += "," & valores(j)
									Next
									StrSqlI += ")" & vbCrLf

									j = UBound(NCampoClave) + 1
									StrSqlU = "Update " & Ptabla1 & " set" & vbCrLf
									StrSqlU += campos(j) & "=" & valores(j) & vbCrLf
									For j = UBound(NCampoClave) + 2 To UBound(campos)
										StrSqlU += "," & campos(j) & "=" & valores(j) & vbCrLf
									Next


									StrSqlU += "Where " & campos(0) & "=" & valores(0) & vbCrLf
									For j = 1 To UBound(NCampoClave)
										StrSqlU += "And " & campos(j) & "=" & valores(j) & vbCrLf
									Next
								End If




							Catch ex As Exception
							End Try



							If Len(Campoclave(0)) = 0 Or Campoclave(0) = "''" Then
								NroRegNovalidos += 1
							Else

								If Cl_FuncionesBD.ValidaRegistroTabla(Ptabla1, NCampoClave, Campoclave) Then
									If PActualiza Then
										StrMensaje = cmd.EjecutarSql(StrSqlU)
										If StrMensaje = "OK" Then
											NroRegActualizados += 1
										Else
											NroRegNovalidos += 1
										End If
									Else

										StrMensaje = cmd.EjecutarSql(StrSqlI)
										If StrMensaje = "OK" Then
											NroRegIngresados += 1
										Else
											NroRegNovalidos += 1
										End If
									End If

								Else
									If vigente = True Then
										StrMensaje = cmd.EjecutarSql(StrSqlI)
										If StrMensaje = "OK" Then
											NroRegIngresados += 1
										Else
											NroRegNovalidos += 1
										End If
									Else
										StrMensaje = "Producto Inactivo"
										NroRegNovalidos += 1
									End If
								End If


							End If


						End If
						If StrMensaje <> "OK" Then
							StrMensaje = Cl_FuncionesTexto.ReemplazaCaracter(StrMensaje, "'", "")
							StrSql = "Insert Into TblInconsistencias(StrUsuario,StrMensaje,StrCampo1,StrCampo2)" & vbCrLf
							StrSql += "select '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
							StrSql += ",'" & StrMensaje & "'" & vbCrLf
							StrSql += ",'Registro " & i + 1 & "'" & vbCrLf
							StrSql += ",''" & vbCrLf
							Cl_Funciones.EjecutaInstruccion(StrSql, 1)
						End If
						Cl_VariablesGlobales.BarraProgresoMensaje1 = i & " Registros"
					Catch ex As Exception

					End Try

				Next

				Dim mensaje As String
				Cl_Funciones.PararBarraProgreso()
				mensaje = "Resultado de la importación" & vbCrLf
				mensaje += "Nro de registros procesados: " & Nroreg & vbCrLf
				mensaje += "Nro de registros ingresados: " & NroRegIngresados & vbCrLf
				mensaje += "Nro de registros actualizados: " & NroRegActualizados & vbCrLf
				mensaje += "Nro de registros Ignorados: " & NroRegIgnorados & vbCrLf
				mensaje += "Nro de registros nó validos: " & NroRegNovalidos

				If Cl_VariablesGlobales.IdAplicativo < 23 Then
					Cl_FuncionesForms.MensajeSatisfactorio(mensaje)
				Else
					Cl_VariablesGlobales.MensajeHappgi += IIf(String.IsNullOrEmpty(Cl_VariablesGlobales.MensajeHappgi), String.Empty, mensaje)
				End If


				StrSql = "Select StrCampo1 as Registro" & vbCrLf
				'Strsql += ",StrCampo2 as Tiempo" & vbCrLf
				StrSql += ",StrMensaje as Inconsistencia" & vbCrLf
				StrSql += "from tblinconsistencias" & vbCrLf
				StrSql += "where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'"

				Dim Msg As String
				Msg = "Se detectaron inconsistencias al importar el Archivo" & vbCrLf
				Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
				If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, Msg) = False Then
				End If



			End If
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try



	End Sub

	''' <summary>
	''' Valida si el parámetro PBoolean es True
	''' </summary>
	''' <param name="PBoolean">Booleano</param>
	''' <relation>Utilidades</relation>
	''' <returns>0 si True, 1 si False</returns>
	''' <remarks></remarks>
	Public Shared Function DefaultBoolean(ByVal PBoolean As Boolean) As Integer
		If PBoolean Then
			Return 0
		Else
			Return 1
		End If
	End Function


	'Private Sub Importar1(ByVal PActualiza As Boolean)
	'    Dim dt As DataTable = Nothing

	'    Cl_Funciones.IniciarBarrarProgreso("... Importando Datos ...", True, False)

	'    'Formato a exportar
	'    Select Case HgiRGFormato.SelectedIndex

	'        'Excel
	'        Case 0
	'            Try
	'                Dim MyConnection As System.Data.OleDb.OleDbConnection
	'                Dim DtSet As System.Data.DataSet
	'                Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
	'                MyConnection = New System.Data.OleDb.OleDbConnection _
	'                ("provider=Microsoft.Jet.OLEDB.4.0;" & _
	'                " Data Source='" & TxtRuta.Text & "'; " & _
	'                 "Extended Properties=Excel 8.0;")
	'                MyCommand = New System.Data.OleDb.OleDbDataAdapter _
	'                    ("select * from [" & _tabla1 & "$]", MyConnection)
	'                MyCommand.TableMappings.Add("Table", "TestTable")
	'                DtSet = New System.Data.DataSet
	'                MyCommand.Fill(DtSet)
	'                MyConnection.Close()
	'                dt = DtSet.Tables(0)
	'            Catch ex As Exception
	'                Cl_Funciones.DesplegarError(ex)
	'            End Try

	'        Case 1
	'            Try
	'                Dim ds As New DataSet
	'                ds.ReadXml(TxtRuta.Text)
	'                dt = ds.Tables(0)
	'            Catch ex As Exception
	'                Cl_Funciones.DesplegarError(ex)
	'            End Try
	'        Case 2
	'            Try
	'                Dim ds As New DataSet
	'                ds.ReadXml(TxtRuta.Text)

	'                dt = ds.Tables(0)
	'            Catch ex As Exception
	'                Cl_Funciones.DesplegarError(ex)
	'            End Try
	'        Case Else
	'            dt = Nothing
	'    End Select


	'    'Importar los datos a la tabla
	'    Try
	'        If dt.Rows.Count Then
	'            Dim nroreg As Integer = 0 'Nro de registros del archivo
	'            Dim nroregingresados As Integer = 0 'Nro de registros ingresados
	'            Dim nroregactualizados As Integer = 0 ' Nro de registros actualizados
	'            Dim nroregnovalidos As Integer = 0 ' Nro de registros actualizados
	'            Dim nroregIgnorados As Integer = 0 ' Nro de registros Ignorados
	'            Dim nroColorigen As Integer = 0
	'            Dim sql As String = ""
	'            Dim sql2 As String = ""
	'            Dim i, j As Integer
	'            Dim campos As String = ""
	'            Dim valores As String = ""
	'            Dim fi As String = ""
	'            Dim tipodato As String = ""
	'            Dim cmd As New Cl_EjecutarSQL
	'            Dim camposupd As String = ""
	'            Dim NCampoClave(0) As String
	'            Dim Campoclave(0) As String

	'            'Nro de registros a procesar
	'            nroreg = dt.Rows.Count
	'            nroColorigen = dt.Columns.Count

	'            'Validar si el nro de columnas de origen es el mismo del destino
	'            If ValidarCampoTabla(nroColorigen) Then

	'                Cl_Funciones.TablaCampo(_tabla1, NCampoClave, "", "", 0)

	'                'Armar el encabezado del sql insert con los campos
	'                For i = 0 To dt.Columns.Count - 1
	'                    fi = Cl_FuncionesTexto.ReemplazaCaracter(dt.Columns(i).ColumnName.ToString, " ", "")
	'                    If fi <> "Foto" Then
	'                        If fi <> "IntID" Then
	'                            campos += fi & ","
	'                        End If
	'                    End If
	'                Next


	'                'Armar cada detalle del insert
	'                i = 0
	'                j = 0

	'                ReDim Campoclave(NCampoClave.Length - 1)

	'                For i = 0 To dt.Rows.Count - 1
	'                    camposupd = ""
	'                    valores = ""
	'                    For j = 0 To dt.Columns.Count - 1
	'                        'fi = dt.Columns(j).ColumnName.ToString
	'                        fi = Cl_FuncionesTexto.ReemplazaCaracter(dt.Columns(j).ColumnName.ToString, " ", "")
	'                        If fi <> "Foto" Then
	'                            If fi <> "IntID" Then
	'                                Try
	'                                    Dim k As Integer
	'                                    For k = 0 To NCampoClave.Length - 1
	'                                        If LCase(fi) = LCase(NCampoClave(k)) Then
	'                                            Campoclave(k) = dt.Rows(i)(j)
	'                                        End If
	'                                    Next


	'                                    If dt.Columns(j).ColumnName = "Fecha" Then
	'                                        Try
	'                                            dt.Rows(i)(j) = CDate(dt.Rows(i)(j))
	'                                        Catch ex As Exception
	'                                            dt.Rows(i)(j) = Date.Now.Date
	'                                        End Try
	'                                    End If

	'                                    If Microsoft.VisualBasic.Left(dt.Columns(j).ColumnName, 3) = "Dat" Then
	'                                        Try
	'                                            dt.Rows(i)(j) = CDate(dt.Rows(i)(j))
	'                                        Catch ex As Exception
	'                                            dt.Rows(i)(j) = Date.Now.Date
	'                                        End Try

	'                                    End If


	'                                    If fi <> NCampoClave(0) Then
	'                                        camposupd += fi & "="
	'                                        camposupd += "'" & dt.Rows(i)(j) & "'," & vbCrLf
	'                                    End If
	'                                    If _tabla1 = "TblDetalleInformes" And j = 0 Then
	'                                        valores += Me.Tag & "," & vbCrLf
	'                                    Else
	'                                        valores += "'" & dt.Rows(i)(j) & "'," & vbCrLf
	'                                    End If

	'                                Catch ex As Exception
	'                                    Exit For
	'                                End Try
	'                            End If
	'                        End If
	'                    Next

	'                    Try

	'                        sql = "Insert into " & _tabla1 & vbCrLf
	'                        sql += "(" & Mid(campos, 1, campos.Length - 1) & ")" & vbCrLf
	'                        sql += "values(" & Mid(valores, 1, valores.Length - 3) & ")" & vbCrLf

	'                        sql2 = "Update " & _tabla1 & " set" & vbCrLf
	'                        sql2 += Mid(camposupd, 1, camposupd.Length - 3) & vbCrLf
	'                        sql2 += "Where " & NCampoClave(0) & "='" & Campoclave(0) & "'" & vbCrLf
	'                        For j = 1 To NCampoClave.Length - 1
	'                            sql2 += "And " & NCampoClave(j) & "='" & Campoclave(j) & "'" & vbCrLf
	'                        Next

	'                    Catch ex As Exception
	'                    End Try


	'                    If cmd.EjecutarSql(sql) = "OK" Then
	'                        'If 1 = 2 Then


	'                        nroregingresados += 1
	'                    Else
	'                        If PActualiza Then

	'                            If cmd.EjecutarSql(sql2) = "OK" Then
	'                                nroregactualizados += 1
	'                            Else
	'                                nroregnovalidos += 1
	'                            End If
	'                        Else
	'                            nroregIgnorados += 1
	'                        End If

	'                    End If
	'                    Cl_VariablesGlobales.BarraProgresoMensaje1 = i & " Registros"
	'                Next

	'                Dim mensaje As String
	'                Cl_Funciones.PararBarraProgreso()
	'                mensaje = "Resultado de la importación" & vbCrLf
	'                mensaje += "Nro de registros procesados: " & nroreg & vbCrLf
	'                mensaje += "Nro de registros ingresados: " & nroregingresados & vbCrLf
	'                mensaje += "Nro de registros actualizados: " & nroregactualizados & vbCrLf
	'                mensaje += "Nro de registros Ignorados: " & nroregIgnorados & vbCrLf
	'                mensaje += "Nro de registros nó validos: " & nroregnovalidos

	'                Cl_FuncionesForms.MensajeSatisfactorio(mensaje)


	'            Else
	'                Cl_Funciones.PararBarraProgreso()
	'                Cl_FuncionesForms.MensajeError("El nro de columnas del archivo de origen es diferente al número de columnas de la tabla de destino" & vbCrLf & _
	'                "Favor verifique la versión del programa")
	'            End If

	'        End If
	'    Catch ex As Exception
	'        Cl_Funciones.PararBarraProgreso()
	'        Cl_Funciones.DesplegarError(ex)
	'    End Try


	'End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="clave"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub InfoHardware(ByVal clave As String)
		Dim listview1 As New ListView
		Dim searcher As New ManagementObjectSearcher("select * from " + clave)
		listview1.Items.Clear()
		Dim listv As ListViewGroup
		Try
			For Each objeto As ManagementObject In searcher.[Get]()
				Try
					listv = listview1.Groups.Add(objeto("Name").ToString(), objeto("Name").ToString())
				Catch


					listv = listview1.Groups.Add(objeto("Name").ToString(), objeto("Name").ToString())
				End Try
				If objeto.Properties.Count <= 0 Then
					MessageBox.Show("No hay información al respecto", "Atención")
					Return
				End If

				For Each PropiedadObj As PropertyData In objeto.Properties
					Dim listViewItem1 As New ListViewItem(listv)
					listViewItem1.Text = PropiedadObj.Name

					If PropiedadObj.Value IsNot Nothing AndAlso PropiedadObj.Value.ToString() <> "" Then
						listViewItem1.SubItems.Add(PropiedadObj.Value.ToString())
						listview1.Items.Add(listViewItem1)
						MessageBox.Show(PropiedadObj.Name & vbCrLf & PropiedadObj.Value.ToString())

					Else

					End If
				Next
			Next
		Catch
		End Try
	End Sub
	Public Shared Sub MostrarMaestro(ByVal PTabla As String, ByVal PCodigo1 As String)
		Dim tablasNoValidas As String() = {
			"TblTerceros",
			"TblFormasDePagoDian",
			"TblConceptosNotasDIAN",
			"TblConceptosDocAdicionalDIAN",
			"TblLocales",
			"TblVinculados",
			"TblProductos"
			}

		If Array.IndexOf(tablasNoValidas, PTabla) < 0 Then
			IniciarBarrarProgreso("... Iniciando Maestro...", True, False)
		End If

		Dim BolEjecuta As Boolean = True
		Dim POpcion As String

		'Dim forma As New Windows.Forms.Form
		'Dim forma As New DevExpress.XtraEditors.XtraForm

		Dim forma As Object = Nothing
		Dim formaX1 As Object = Nothing
		Select Case PTabla
			Case "TblActividadEco"
				forma = New FrmActividadEco
			Case "TblAreas"
				forma = New FrmAreas
			Case "TblBarrios"
				forma = New FrmBarrios
			Case "TblBodegas"
				forma = New FrmBodegas
			Case "TblCajas"
				forma = New FrmCajas
			Case "TblCargos"
				forma = New FrmCargos
			Case "TblCalendario"
				forma = New FrmCalendarioAdm(PCodigo1)
			Case "TblCalendarioNom"
				forma = New FrmCalendarioNom(PCodigo1)
			Case "TblCausas", "TblCausasTercero"
				forma = New FrmCausasEvento
			Case "TblCCosto"
				forma = New FrmCentroCostos
			Case "TblCiudades"
				forma = New FrmCiudades
			Case "TblClases", "TblClasesCausaciones"
				forma = New FrmClases
			Case "TblCompetidores"
				forma = New FrmCompetidores
			Case "TblComprobantes"
				forma = New FrmComprobantes
			Case "TblConceptosNom"
				forma = formaX1
				forma = New FrmConceptosNom

			Case "TblConceptosPago"
				forma = New FrmConceptosPago

			Case "TblDocParametro1"
				forma = New FrmDocParametro1

			Case "TblEntidades"
				forma = New FrmEntFinancieras
			Case "TblEmpleados"

				forma = New FrmEmpleados

			Case "TblEncTipoEncuestas"
				forma = New FrmATipoEncuestas
			Case "TblEncTipoPreguntas"
				forma = Nothing
			Case "TblEstado"
				forma = New FrmEstadosEvento
			Case "TblEstados"
				forma = New FrmEstados
			Case "TblFondosPension", "TblFondosCesantias", "TblFondosSalud", "TblFondosCCF"
				forma = New FrmFondos
			Case "TblFormasdePago"
				forma = New FrmFormasdePago
			Case "TblFuentes"
				forma = New FrmFuentes
			Case "TblGrupos"
				forma = New FrmGrupos
			Case "TblGrupoActivos"
				forma = New FrmGruposActivos
			Case "TblConGrupos"
				forma = New FrmGruposContables
			Case "TblImpuesto1"
				forma = New FrmImpuesto1

			Case "TblInformes"
				forma = New FrmInformes
			Case "TblIvas"
				forma = New FrmTarifasIva
			Case "TblMonedas"
				forma = New FrmMonedas
			Case "TblMMConceptos"
				forma = New FrmMMConceptos

			Case "TblMMFormatos"
				forma = New FrmMMFormatos

			Case "TblLineas"
				forma = New FrmLineas
			Case "TblPlanContable"
				forma = New FrmPlanContable
			Case "TblPlanContablePCGA"
				forma = New FrmPlanContable(0)
			Case "TblPlanContableNIIF"
				forma = New FrmPlanContable(1)
			Case "TblProdParametro1"
				forma = New FrmProdParametro1
			Case "TblProfesiones"
				forma = New FrmProfesiones
			Case "TblPuesto"
				forma = New FrmPuesto
			Case "TblReferencias"
				forma = New FrmReferencias
			Case "TblReferenciaLinea"
				forma = New FrmReferenciasLinea
			Case "TblReferenciaMarca"
				forma = New FrmReferenciasMarca
			Case "TblRegimenLab"
				forma = New FrmRegimenLab
			Case "TblResultados"
				forma = New FrmResultados
			Case "TblRetencionFte"
				forma = New FrmRteFte
			Case "TblSectores"
				forma = New FrmSectores
			Case "TblSubCCosto"
				forma = New FrmSubCentroCostos
			Case "TblSucursales"
				forma = New FrmSucursales
			Case "TblTarifasArp"
				forma = New FrmTarifasArp
			Case "TblTarifasCree"
				forma = New FrmTarifasCree
			Case "TblTerParametro1"
				forma = New FrmPosParametro(1)
			Case "TblTerParametro2"
				forma = New FrmPosParametro(2)
			Case "TblTerParametro3"
				forma = New FrmPosParametro(3)
			Case "TblTerParametro4"
				forma = New FrmPosParametro(4)
			Case "TblTerParametro5"
				forma = New FrmPosParametro(5)
			Case "TblTipos"
				forma = New FrmTipos
			Case "TblTiposTercero"
				forma = New FrmTiposTercero
			Case "TblTiposEvento"
				forma = New FrmTiposEvento
			Case "TblTransportadores"
				forma = New FrmTransportadores
			Case "TblTransacciones"
				forma = New FrmTransacciones
			Case "TblTurnos"
				forma = New FrmTurnos
			Case "TblUbicaciones"
				forma = New FrmUbicaciones
			Case "TblUnidades"
				forma = New FrmUnidades
			Case "TblUsuarios"
				forma = New FrmUsuarios
			Case "TblVariables"
				forma = New FrmIndicadores
			Case "TblVendedores"
				forma = New FrmVendedores
			Case "TblVersiones"
				forma = New FrmVersiones
			Case "TblZonas"
				forma = New FrmZonas
			Case Nothing

				PararBarraProgreso()
				PTabla = PTabla
			Case Else
				PararBarraProgreso()
				BolEjecuta = False
				PTabla = PTabla
				forma = New DevExpress.XtraEditors.XtraForm

		End Select

		If BolEjecuta Then
			Dim HgiNavegar1 As New HgiNavegar
			Try

				Try
					POpcion = forma.Tag.ToString
				Catch ex As Exception
					POpcion = ""
				End Try

				If Cl_Versiones.ActivarOperacionesBarra(HgiNavegar1, POpcion) = True Then
					Cl_VariablesGlobales.PCodigo = PCodigo1
					If Cl_VariablesGlobales.BolCrearMaestro = True Then
						forma.HgiText1.text = PCodigo1
					End If

					If ChequeaForma() = 1 Then
						forma.ShowDialog()
					Else
						forma.MdiParent = Cl_VariablesGlobales.FormaPpal
						forma.Show()
					End If

					If Len(PCodigo1) > 0 Then
						If Cl_VariablesGlobales.CampoActual = "Codigo" Then
							forma.hginavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & PCodigo1 & "'"

						Else
							forma.hginavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '%" & PCodigo1 & "%'"
						End If
						forma.hginavegar1.buscar(False)
					End If
				Else
					PararBarraProgreso()
					Cl_FuncionesForms.MensajeAdvertencia("No tiene permisos para este Maestro.")
				End If
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)

			End Try

		End If
		PararBarraProgreso()
	End Sub



	''' <summary>
	''' Constructor de la clase Cl_Funciones
	''' </summary>
	''' <param name="PForma">Form</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Sub New(PForma As Form)
		Forma = PForma
		FuncionesBd = New Cl_FuncionesBD(Forma)
		FuncionesForms = New Cl_FuncionesForms(Forma)

	End Sub
	Public Shared Function xChequeaForma(_form As Form) As Form

		For Each f As Form In Application.OpenForms
			If f.Name = _form.Name Then
				Return f
			End If
		Next

		Return Nothing

	End Function
	Public Shared Function ChequeaForma() As Integer
		Try
			If Cl_VariablesGlobales.BolCrearMaestro = True Then
				Return 1
			End If

			For Each f As Form In Application.OpenForms
				If f.Name = Cl_VariablesGlobales.FormaModal.Name Then
					Return 1
				End If
			Next
			Return 0
		Catch ex As Exception
			Return 0
		End Try

	End Function
	''' <summary>
	''' Redondea el valor del precio 1 del producto.
	''' </summary>
	''' <param name="IntPrecio1"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function RedondearValorProductos(ByRef IntPrecio1 As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim OpcionRedondear As Integer

		OpcionRedondear = Cl_FuncionesBD.GetEmpresaCampoInteger("IntReordenar", obj_variables_globales)

		Select Case OpcionRedondear
			Case 1
				IntPrecio1 = Cl_FuncionesValores.RedondearABase(IntPrecio1, 50, 2)
			Case 2
				IntPrecio1 = Cl_FuncionesValores.RedondearABase(IntPrecio1, 100, 2)
			Case 3
				IntPrecio1 = Cl_FuncionesValores.RedondearABase(IntPrecio1, 1000, 2)
			Case 4
				IntPrecio1 = Cl_FuncionesValores.RedondearABase(IntPrecio1, 10000, 2)
			Case Else
				IntPrecio1 = IntPrecio1
		End Select

		Return IntPrecio1
	End Function
	''' <summary>
	''' Convierte el Archivo recibido en un arrglo de Byte
	''' </summary>
	''' <param name="RutaArchivo">Ruta fisica del Archivo</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ConvertirArchvoByte(ByVal RutaArchivo As String) As Byte()
		Dim bytes As Byte() = New Byte() {}
		Try
			If File.Exists(RutaArchivo) Then
				bytes = File.ReadAllBytes(RutaArchivo)

			End If

			Return bytes
		Catch ex As Exception
			Return bytes
		End Try

	End Function


	''' <summary>
	''' Obtiene url en plataforma de servicios según sea el caso, Ruta facturación electronica o Ruta de validacion de licencia
	''' </summary>
	''' <param name="Version">Versión</param>
	''' <param name="ambiente">Ambiente, Enumerable AmbientesUrl</param>
	''' <returns>URL</returns>
	Public Shared Function ObtenerUrlPS(Version As Integer, ambiente As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		ObtenerUrlPS = ""
		'Validacion Happgi
		Dim StrUrlRutaCloudServices As String = Cl_VariablesGlobales.StrUrlRutaCloudServices
		If Not IsNothing(obj_variables_globales) Then
			StrUrlRutaCloudServices = obj_variables_globales.StrUrlRutaCloudServices
		End If
		Try

			If ambiente = 0 Then
				Cl_FuncionesForms.MensajeAdvertencia("No se encontró Ambiente de Facturación Electrónica")
				Exit Function
			End If

			StrUrlRutaCloudServices = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios", obj_variables_globales)
			'se hace validacion para que despues de  consultar la ruta en el caso que este en blanco o en la base de datos no este el campo se asigna por defecto 
			Select Case StrUrlRutaCloudServices
				Case "", "Error"
					StrUrlRutaCloudServices = "https://cloudservices.hginet.co/"
			End Select

			RegistroLog.EscribirLog(New Exception(String.Format("Método ObtenerUrlPS: StrUrlRutaCloudServices:{0}; Ambiente:{1}; Versión:{2}", StrUrlRutaCloudServices, ambiente, Version)), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)

			Dim Consulta As New ClienteRest(Of String)(String.Format("{0}api/ObtenerUrl?ambiente={1}&version={2}", StrUrlRutaCloudServices, ambiente, Version), 1, "")
			Dim Datos = Consulta.GET()
			If Consulta.CodHttp = 500 Then
				Return ""
			Else
				RegistroLog.EscribirLog(New ApplicationException(Datos), MensajeCategoria.Servicio, MensajeTipo.Exito, MensajeAccion.consulta)
				Return Datos
			End If

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Error al establecer la conexión con:{0}. {1}", StrUrlRutaCloudServices, ex.Message)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
			End If

			RegistroLog.EscribirLog(New ApplicationException(mensaje_error), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
			Throw New ApplicationException(mensaje_error, ex.InnerException)
		End Try

	End Function
	''' <summary>
	''' Se crea Función para consultar las pasarelas de pago en plataforma intermedia
	''' </summary>
	''' <param name="Tercero">Nit del tercero</param>
	''' <param name="Serial">Serial de cloud services</param>
	''' <returns></returns>
	Public Shared Function ObtenerConfiguracionPasarelas(Tercero As String, Serial As String) As List(Of ConfigPasarelas)

		Try

			Dim Consulta As New ClienteRest(Of List(Of ConfigPasarelas))(String.Format("{0}api/ObtenerConfigPasarelas?Tercero={1}&Serial={2}", Cl_VariablesGlobales.StrUrlRutaCloudServices, Tercero, Serial), 1, "")
			Dim Datos = Consulta.GET()
			If Consulta.CodHttp = 500 Then
				Return New List(Of ConfigPasarelas)
			Else
				Return Datos
			End If

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Error al establecer la conexión con:{0}. {1}", Cl_VariablesGlobales.StrUrlRutaCloudServices, ex.Message)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
			End If

			RegistroLog.EscribirLog(New ApplicationException(mensaje_error), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
			Return New List(Of ConfigPasarelas)
		End Try

	End Function


	''' <summary>
	''' Valida si la máquina cuenta con conexión a internet.
	''' </summary>
	''' <returns></returns>
	Public Shared Function ValidarConexionInternet(Optional ByVal CrearLog As Boolean = False) As Boolean

		Try
			'se valida si registra log
			If CrearLog Then
				RegistroLog.EscribirLog(New ApplicationException(String.Format("Haciendo ping Ruta: atila.hgi.com.co")), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)

				Return My.Computer.Network.Ping("atila.hgi.com.co")
			Else
				Return My.Computer.Network.Ping("atila.hgi.com.co")
			End If



		Catch
			'se valida si regisytra log y se hace el ping a google para descartar conexion a internet
			If CrearLog Then
				RegistroLog.EscribirLog(New ApplicationException(String.Format("No se tiene conexion con atila.hgi.com.co")), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)
				Try
					RegistroLog.EscribirLog(New ApplicationException(String.Format("Haciendo ping a google.com.co")), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)
					Return My.Computer.Network.Ping("google.com.co")
				Catch ex As Exception
					If CrearLog Then
						RegistroLog.EscribirLog(New ApplicationException(String.Format("No se pudo hacer ping a google,com.co, validar conexion de internet")), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)
					End If
					Return False
				End Try

			End If
			Return False
		End Try

	End Function


	''' <summary>
	''' Guarda cada transaccion o solicitud con Puntos Colombia
	''' </summary>
	''' <param name="Peticion">Objeto de la peticion</param>
	''' <param name="Respuesta">Objeto de Respuesta</param>
	''' <param name="IdTransaccion">Guid</param>
	''' <param name="IntIdEmpresa">Id de la empresa registrada en el erp</param>
	''' <param name="IntTransaccion">Id de la transaccion con la que se hizo el proceso, ejemplo (25: Transaccion de venta Post)</param>
	''' <param name="IntDocumento">Numero del documento (Consecutivo del erp)</param>
	''' <param name="DatFechaHora">Fecha de la transaccion</param>
	''' <param name="StrCodUnicoTransac">Id que se va a registrar como unico para puntos colombia (DocumentoERP, Documento del Cliente(Cedula), Fecha de la transaccion en el siguinete Formato("yyyyMMddhhmmss") Ejemplo 255_647197_20190519060606</param>
	''' <param name="StrCanal">Web</param>
	''' <param name="StrPuntoVenta">Estacion desde donde se hizo la solicitud</param>
	''' <param name="StrCajero">Usuario del sistema</param>
	''' <param name="IntTipoTransaccion">Tipo de trasaccion segun enumerable, ejemplo(Redimir,Acumular,Cancelar,etc)</param>
	''' <param name="IntValorTotal">Valor total de la transaccion</param>
	''' <param name="StrApi">Url invocada</param>
	''' <param name="IntExitoso">1 si el proceso fue exitoso, 0 si el proceso fallo</param>
	''' <param name="StrIp">Direccion Ip de la estacion de trabajo desde donde se esta trabajando</param>
	''' <param name="StrEstacionID">Estacion desde donde se hizo la solicitud</param>
	Public Shared Sub GuardarTransaccionPC(Peticion As Object, Respuesta As Object, IdTransaccion As Guid, IntIdEmpresa As Integer, IntTransaccion As String, IntDocumento As Integer, DatFechaHora As DateTime, StrCodUnicoTransac As String, StrCanal As String, StrPuntoVenta As String, StrCajero As String, IntTipoTransaccion As Integer, IntValorTotal As Double, StrApi As String, IntExitoso As Integer, StrIp As String, StrEstacionID As String, Optional NumeroDocumento As String = "", Optional TipoDocumento As String = "", Optional PointEranet As Integer = 0, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try

			Dim IdNitEmpresa As String = Cl_VariablesGlobales.IdNitEmpresa
			Dim Compania As Integer = Cl_VariablesGlobales.Compania
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

			If Not IsNothing(obj_variables_globales) Then
				IdNitEmpresa = obj_variables_globales.IdNitEmpresa
				Compania = obj_variables_globales.Compania
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			Try
				StrIp = ObtenerMiIp()
			Catch ex As Exception
			End Try

			Dim Strsql As String
			Strsql = "Insert into TblTransaccionesPuntosColombia"
			Strsql = Strsql & "(IdTransaccion,StrCodUnicoTransac,IntIdEmpresa,IntTransaccion,IntDocumento,DatFechaHora,StrCanal,StrPuntoVenta,StrCajero,IntTipoTransaccion,IntValorTotal,StrApi,IntExitoso,StrIp,StrEstacionID,StrRecordType,IntNumeroRegistro,StrlocationCode,StrEstacionoriginalTransac,IntDocumentoOriginalTransac,StrCajeroOriginalTransac,StrlocationCodeOriginalTransac,DatFechaHoraOriginalTransac,IntpointsEarned,StrdocumentNo,StrapprobationNumber,StrDocumentType,IntTotalPrice,IntBonuspointsEarned,IntPointRedeemed,InttotalCashRedeemed,ResultCode) values("


			'Aqui se valida si la respuesta es exitosa o no ya que dependiendo de una opcion u otra
			'LLega un objeto de respuesta diferente con propiedades propias de cada objeto.
			Dim NumeroAprobacion As String
			Dim Resultado As String
			Dim PuntosGanados As Integer
			Dim BonosGanados As Integer
			Dim RTransaccion As New Cl_EjecutarSQL
			If Not IsNothing(obj_variables_globales) Then
				RTransaccion.CerrarConexionSQL()
				RTransaccion = New Cl_EjecutarSQL(obj_variables_globales)
			End If

			Select Case IntTipoTransaccion
				'Balance
				Case TipoTransaccion.Balance.GetHashCode()
					''StrApi = String.Format("{0}/pos-management/v1/accounts/{1}/balance?DocumentType={2}&partnerCode={3}", StrApi, Peticion.tercero, Peticion.documentType, Peticion.partnerCode)
					'If IntExitoso = 1 Then
					'    NumeroAprobacion = String.Format("'{0}'", Respuesta.segments(0))
					'    Resultado = "00"
					'Else
					'    NumeroAprobacion = "null"
					'    Resultado = Respuesta.resultCode.ToString().Replace("'", "")
					'End If
					'Strsql = Strsql & ",'DD',1,'" & Peticion.transactionIdentifier.locationCode & "',null,null,null,null,null,null,'" & Peticion.documentNo & "'," & NumeroAprobacion & ",'" & Peticion.documentType & "',null,null," & Peticion.mainPointsRedeemed & "," & Peticion.totalCashRedeemed & ",'" & Resultado & "')"
					''Se guarda en Base de datos
					'RTransaccion.EjecutarSql(Strsql)

				'Envio de Pin al cliente
				Case TipoTransaccion.EnvioIdCliente.GetHashCode()

				'Redención
				Case TipoTransaccion.Redencion.GetHashCode()

					StrApi = String.Format("{0}/pos-management/v1/transactions/processredemptionwithcode", StrApi)

					If IntExitoso = 1 Then
						NumeroAprobacion = String.Format("'{0}'", Respuesta.approbationNumber)
						Resultado = "00"
					Else
						NumeroAprobacion = "null"
						Resultado = Respuesta.resultCode.ToString().Replace("'", "")
					End If
					Strsql = Strsql & "'" & IdTransaccion.ToString() & "','" & StrCodUnicoTransac & "'," & IntIdEmpresa & ",'" & IntTransaccion & "'," & IntDocumento & ",'" & DatFechaHora & "','" & StrCanal & "','" & StrPuntoVenta & "','" & StrCajero & "'," & IntTipoTransaccion & "," & IntValorTotal & ",'" & StrApi & "'," & IntExitoso & ",'" & StrIp & "','" & StrEstacionID & "'"
					Strsql = Strsql & ",'D',1,'" & Peticion.transactionIdentifier.locationCode & "',null,null,null,null,null,null,'" & Peticion.documentNo & "'," & NumeroAprobacion & ",'" & Peticion.documentType & "',null,null," & Peticion.mainPointsRedeemed & "," & Peticion.totalCashRedeemed & ",'" & Resultado & "')"
					'Se guarda en Base de datos
					RTransaccion.EjecutarSql(Strsql, False, 0, obj_variables_globales)

				'Acumulación
				Case TipoTransaccion.Acumulacion.GetHashCode()
					StrApi = String.Format("{0}/pos-management/v1/transactions/processsale", StrApi)
					If IntExitoso = 1 Then
						NumeroAprobacion = String.Format("'{0}'", Respuesta.approbationNumber)
						Resultado = "00"
						PuntosGanados = Respuesta.mainBalance.pointsEarned
						BonosGanados = Respuesta.mainBalance.bonusPointsEarned
					Else
						NumeroAprobacion = "null"
						Resultado = Respuesta.errorCode.ToString().Replace("'", "")
						PuntosGanados = 0
						BonosGanados = 0
					End If
					Strsql = Strsql & "'" & IdTransaccion.ToString() & "','" & StrCodUnicoTransac & "'," & IntIdEmpresa & ",'" & IntTransaccion & "'," & IntDocumento & ",'" & DatFechaHora & "','" & StrCanal & "','" & StrPuntoVenta & "','" & StrCajero & "'," & IntTipoTransaccion & "," & IntValorTotal & ",'" & StrApi & "'," & IntExitoso & ",'" & StrIp & "','" & StrEstacionID & "'"
					Strsql = Strsql & ",'D',1,'" & Peticion.transactionIdentifier.locationCode & "',null,null,null,null,null," & PuntosGanados & ",'" & Peticion.documentNo & "'," & NumeroAprobacion & ",'" & Peticion.documentType & "',null," & BonosGanados & ",null,null,'" & Resultado & "')"
					'Se guarda en Base de datos
					RTransaccion.EjecutarSql(Strsql, False, 0, obj_variables_globales)

				'Anulacion
				Case TipoTransaccion.Anulacion.GetHashCode()
					StrApi = String.Format("{0}/pos-management/v1/transactions/cancel", StrApi)
					If IntExitoso = 1 Then
						NumeroAprobacion = String.Format("'{0}'", Respuesta.approbationNumber)
						Resultado = "00"
					Else
						NumeroAprobacion = "null"
						Resultado = Respuesta.errorCode.ToString().Replace("'", "")
					End If
					Strsql = Strsql & "'" & IdTransaccion.ToString() & "','" & StrCodUnicoTransac & "'," & IntIdEmpresa & ",'" & IntTransaccion & "'," & IntDocumento & ",'" & DatFechaHora & "','" & StrCanal & "','" & StrPuntoVenta & "','" & StrCajero & "'," & IntTipoTransaccion & "," & IntValorTotal & ",'" & StrApi & "'," & IntExitoso & ",'" & StrIp & "','" & StrEstacionID & "'"
					Strsql = Strsql & ",'D',1,'" & Peticion.transactionIdentifier.locationCode & "','" & Peticion.originalTransactionIdentifier.terminalId & "','" & Peticion.originalTransactionIdentifier.transactionId & "','" & Peticion.originalTransactionIdentifier.cashierId & "','" & Peticion.originalTransactionIdentifier.locationCode & "','" & Peticion.originalTransactionIdentifier.transactionDate & "'," & PointEranet & ",'" & NumeroDocumento & "'," & NumeroAprobacion & ",'" & TipoDocumento & "',null,null,null,null,'" & Resultado & "')"
					'Se guarda en Base de datos
					RTransaccion.EjecutarSql(Strsql, False, 0, obj_variables_globales)
			End Select

			'Se obtienen la rutas dms para almacenar los archivos            
			Dim Request As String = Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.PuntosColombiaRequest)

			Dim Response As String = Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.PuntosColombiaResponse)
			'Se valida si la ruta existe
			If Not Directory.Exists(Request) Then
				Directory.CreateDirectory(Request)
			End If
			'Se almacena la petición en formato json
			System.IO.File.WriteAllText(String.Format("{0}\{1}.json", Request, IdTransaccion), JsonConvert.SerializeObject(Peticion))
			'Se valida si la ruta existe
			If Not Directory.Exists(Response) Then
				Directory.CreateDirectory(Response)
			End If
			'Se almacena la Respuesta en formato json
			System.IO.File.WriteAllText(String.Format("{0}\{1}.json", Response, IdTransaccion), JsonConvert.SerializeObject(Respuesta))

		Catch ex As Exception
			LogExcepcion.Guardar(New Exception(ex.Message))
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub
	''' <summary>
	''' Retorna la ip del equipo
	''' </summary>
	''' <returns></returns>
	Public Shared Function ObtenerMiIp() As String
		Dim valorIp As String
		valorIp = Dns.GetHostEntry(My.Computer.Name).AddressList.FirstOrDefault(Function(i) i.AddressFamily = Sockets.AddressFamily.InterNetwork).ToString()
		Return valorIp
	End Function
	''' <summary>
	''' Descarga un archivo desde una Url en la ruta que se especifique
	''' </summary>
	''' <param name="PstrUrlPdf">Url del archivo que se va a descargar</param>
	''' <param name="PRutaExp">ruta con el nombre y la extencion del archivo donde se alamacena la informacion</param>
	Public Shared Sub DescargarArchivoDesdeUrl(ByVal PstrUrlPdf As String, ByVal PRutaExp As String)
		Try

			Dim request As HttpWebRequest
			Dim response As HttpWebResponse = Nothing
			Dim StreamRespuesta As Stream

			'OBJETO HTTPWEBREQUEST.
			request = DirectCast(WebRequest.Create(PstrUrlPdf), HttpWebRequest)
			'METODO DE LA PETICION.
			request.Method = "GET"
			'SI SE PERMITE REDIRECCIONAMIENTO.
			request.AllowAutoRedirect = True

			'ACA PUEDE GENERAR UN ERROR EN CASO QUE LA CONEXION CON EL SERVIDOR NO SE REALICE.
			Try
				response = DirectCast(request.GetResponse(), HttpWebResponse)
			Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico(ex.StackTrace.ToString)
				Return
			End Try

			'SI EL SERVIDOR RESPONSE STATUS CODE 200 TENEMOS UNA RESPUESTA.
			If (response.StatusCode = HttpStatusCode.OK) Then

				'Obtenemos el stream de la respuesta.
				StreamRespuesta = response.GetResponseStream()
				'Creamos el archivo abriendo un stream donde se va a guardar el archivo.


				Dim fs As New FileStream(PRutaExp, FileMode.Create)
				'Comenzamos a leer el stream.
				Dim read As Byte() = New Byte(1024 * 4) {}
				Dim count As Integer = StreamRespuesta.Read(read, 0, read.Length)
				While count > 0
					fs.Write(read, 0, count)
					count = StreamRespuesta.Read(read, 0, read.Length)
				End While
				'Cerramos los stream y el response.
				fs.Close()
				StreamRespuesta.Close()
				response.Close()
			Else
				MsgBox("Código del error: " & response.StatusCode & " - Descripción: " & response.StatusDescription)
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try
	End Sub

	''' <summary>
	''' Metodo para obtener la descripcion de un Datos Fijo especifico enviando el codigo que requiere
	''' </summary>
	''' <param name="datos_fijos"></param>
	''' <param name="codigo_datosfijo"></param>
	''' <returns></returns>
	Public Shared Function GetDatosFijosDescripcion(ByVal datos_fijos As Array, ByVal codigo_datosfijo As Integer) As String

		Dim datos As String

		datos = (From item As Cl_Tabla In datos_fijos
				 Where item.Codigo = codigo_datosfijo
				 Select item).FirstOrDefault().Descripcion

		Return datos

	End Function

	''' <summary>
	''' Metodo para obtener el codigo de un Datos Fijo especifico enviando la descripcion que requiere
	''' </summary>
	''' <param name="datos_fijos"></param>
	''' <param name="descripcion_datosfijo"></param>
	''' <returns></returns>
	Public Shared Function GetDatosFijosCodigo(ByVal datos_fijos As Array, ByVal descripcion_datosfijo As String) As Integer

		Dim datos As Integer

		datos = (From item As Cl_Tabla In datos_fijos
				 Where item.Descripcion = descripcion_datosfijo
				 Select item).FirstOrDefault().Codigo

		Return datos

	End Function
	''' <summary>
	''' Funcion que permite validar que la clave si cumpla con los requisitos minimos
	''' </summary>
	''' <param name="PNuevaClave">Clave nueva</param>
	''' <param name="PClaveAnterior">Clave que esta guardada en base de datos</param>
	''' <param name="PClaveAntIngresada">Clave anterior que ingresa el usuario</param>
	''' <param name="PClaveConfirmada">Clave nueva confirmada</param>
	''' <returns></returns>
	Public Shared Function ValidarClave(ByVal PNuevaClave As String, ByVal PClaveAnterior As String, ByVal PClaveAntIngresada As String, ByVal PClaveConfirmada As String, Optional Usuario As String = "")
		Dim cmd As New Cl_EjecutarSQL(1)
		Dim Complejidad As Boolean
		Dim Mayuscula As Boolean
		Dim Numero As Boolean
		Dim CaracterEspecial As Boolean
		Dim Historial As Boolean
		Dim NumContraseñas As Integer
		Dim Longitud As Boolean
		Dim CantidadLongitud As Integer
		Dim dt As DataTable

		Dim DTParametros As DataTable = Cl_FuncionesBD.GetTabla("TblParametrosContraseña", Cl_VariablesGlobales.EmpresaActual)

		If DTParametros.Rows.Count > 0 Then
			Complejidad = DTParametros.Rows(0).ItemArray(1)
			Mayuscula = DTParametros.Rows(0).ItemArray(2)
			Numero = DTParametros.Rows(0).ItemArray(3)
			CaracterEspecial = DTParametros.Rows(0).ItemArray(4)
			Historial = DTParametros.Rows(0).ItemArray(9)
			NumContraseñas = DTParametros.Rows(0).ItemArray(10)
			Longitud = DTParametros.Rows(0).ItemArray(11)
			CantidadLongitud = DTParametros.Rows(0).ItemArray(12)
		End If

		If PClaveAnterior = PNuevaClave Then
			Cl_FuncionesForms.MensajeCritico("La clave nueva debe ser diferente a la que tiene actualmente.")
			Return False
		End If

		If PNuevaClave = String.Empty Then
			Cl_FuncionesForms.MensajeCritico("El campo Clave no puede quedar vacío")
			Return False
		End If

		'Se valida que la clave anterior guardada en bd sea igual a la anterior que ingreso el usuario
		If PClaveAnterior <> PClaveAntIngresada Then
			Cl_FuncionesForms.MensajeCritico("La clave anterior no coincide")
			Return False
		End If

		'Se valida que la clave nueva sea igual a la confirmada
		If PNuevaClave <> PClaveConfirmada Then
			Cl_FuncionesForms.MensajeCritico("La clave nueva no es igual a la confirmada")
			Return False
		End If

		If Usuario = String.Empty Then
			Usuario = Cl_VariablesGlobales.Usuario.Usuario
		End If

		Dim Sql As String = Cl_Versiones.SqlUsuario(Usuario)
		dt = cmd.SelectSql(Sql)

		Try
			Cl_VariablesGlobales.EmpresaActual = dt.Rows(0).Item("IntEmpresa")
		Catch ex As Exception
		End Try

		'Se valida si se tiene configurado Seguridad para contraseñas
		If Cl_FuncionesBD.GetEmpresaCampoInteger("IntSeguridadContraseñas") = True Then
			Try
				'Se validan Requisitos de complejidad
				If Complejidad = True Then

					If Mayuscula = True Then
						Dim regex As New Regex("[A-Z]")

						If regex.IsMatch(PNuevaClave) = False Then
							Cl_FuncionesForms.MensajeCritico("La contraseña debe tener al menos una mayuscula")
							Return False
						End If
					End If


					If Numero = True Then
						Dim regex As New Regex("[0-9]")

						If regex.IsMatch(PNuevaClave) = False Then
							Cl_FuncionesForms.MensajeCritico("La contraseña debe tener al menos un número")
							Return False
						End If
					End If

					If CaracterEspecial = True Then
						Dim regex As New Regex("[\*\+_\-\@\#\.\&\$\!]")

						If regex.IsMatch(PNuevaClave) = False Then
							Cl_FuncionesForms.MensajeCritico("La contraseña debe tener al menos un caracter especial." & vbCrLf & "Como ejemplo: [*@#$!]")
							Return False
						End If
					End If
				End If

				'Se valida historial de la contraseña
				If Historial = True Then

					If ValidarHistorialClave(HgiLibrerias.Cl_Seguridad.Encripta(PNuevaClave), (NumContraseñas + 1), Usuario) = False Then
						Cl_FuncionesForms.MensajeCritico("Debe utilizar una contraseña diferente a las últimas " & NumContraseñas & " utilizadas")
						Return False
					End If
				End If

				'Se valida longitud de la contraseña
				If Longitud = True Then
					Dim regex As New Regex("^.{0," & CantidadLongitud - 1 & "}$")

					If regex.IsMatch(PNuevaClave) = True Then
						Cl_FuncionesForms.MensajeCritico("La contraseña debe tener al menos " & CantidadLongitud & " caracteres")
						Return False
					End If
				End If
			Catch ex As Exception

			End Try
		End If

		Return True

	End Function
	''' <summary>
	''' Valida si una clave ya ha sido utilizada por un usuario en el historial de contraseñas.
	''' </summary>
	''' <param name="PClave">La clave a validar.</param>
	''' <param name="PNumeroClaves">El número de contraseñas recientes a verificar. Si es 0, se verifican todas las contraseñas del historial.</param>
	''' <param name="PUsuario">El nombre de usuario cuyo historial de contraseñas se va a verificar.</param>
	''' <returns>Retorna True si la clave no ha sido utilizada previamente, False en caso contrario.</returns>
	''' <remarks>
	''' Este método realiza una consulta a la base de datos para verificar si la clave proporcionada ha sido utilizada
	''' anteriormente por el usuario. Si el número de contraseñas a verificar es 0, se verifica contra todo el historial
	''' del usuario. De lo contrario, se verifica contra las últimas N contraseñas especificadas.
	''' </remarks>
	Public Shared Function ValidarHistorialClave(ByVal PClave As String, ByVal PNumeroClaves As String, ByVal PUsuario As String)
		Dim Strsql As String = ""

		If PNumeroClaves = 0 Then
			Strsql = "SELECT Strclave" & vbCrLf
			Strsql += "FROM TblUsuariosContraseñas" & vbCrLf
			Strsql += "where StrUsuario ='" & PUsuario & "'" & vbCrLf
			Strsql += "AND Strclave ='" & PClave & "'" & vbCrLf
			Strsql += "ORDER BY DatFechaCreacion DESC" & vbCrLf
		Else
			Strsql = "SELECT Strclave" & vbCrLf
			Strsql += "FROM (" & vbCrLf
			Strsql += "SELECT TOP " & PNumeroClaves & vbCrLf
			Strsql += "StrUsuario, Strclave, DatFechaCreacion" & vbCrLf
			Strsql += "FROM TblUsuariosContraseñas" & vbCrLf
			Strsql += "where StrUsuario ='" & PUsuario & "'" & vbCrLf
			Strsql += "ORDER BY DatFechaCreacion DESC" & vbCrLf
			Strsql += ") AS subconsultaC" & vbCrLf
			Strsql += "WHERE Strclave ='" & PClave & "'" & vbCrLf
		End If


		If Cl_VariablesGlobales.RetornaSql(Strsql) = Nothing Then
			Return True
		End If
		Return False
	End Function

End Class


