Imports FworkHgi
Imports HGInetFormularios

Public Class Ctrl_GeneralNomina
	Dim Forma As Form
	Dim Funciones As Cl_Funciones
	Dim Versiones As Cl_Versiones
	Public Shared DatFechaAF As Date
	Public Shared DiasAdicionales As Integer = 0

	Public Sub EjecutarOpcion(ByVal popcion As String, ByVal FrmParent As Form)
		'Verificar sie le perfil y usuario tiene esta opción
		Dim opcion As Boolean = True ' variable para guardar si la opcion pasa o no
		Dim forma As Form = Nothing
		Dim formadesplegue As Integer = 0

		Try
            'Si tiene permisos pasa si no 
            If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, popcion) Then
                Select Case popcion
                    Case "AActividadEco"
                        forma = New FrmActividadEco
                    Case "ABancos"
                        forma = New FrmBancos
                    Case "ACalendario"
                        forma = New FrmCalendarioNom(Cl_VariablesGlobales.AgnoActual)
                    Case "ACargos"
                        forma = New FrmCargos
                    Case "ACCostos"
                        forma = New FrmCentroCostos
                    Case "ACiudades"
                        forma = New FrmCiudades
                    Case "AClasesDoc"
                        forma = New FrmClasesDoc
                    Case "AConceptos"
                        forma = New FrmConceptosNom
                    Case "AEmpleados"
                        forma = New FrmEmpleados
                    Case "AEvaluacion"
                        forma = New FrmEvaluacion
                    Case "ADiagnostico"
                        forma = New FrmDiagnosticos
                    Case "AEmpresas"
                        forma = New FrmEmpresas
                    Case "AEntidadesFin"
                        forma = New FrmEntFinancieras
                    Case "AInstituciones"
                        forma = New FrmInstEducativas

                    Case "AFondos"
                        forma = New FrmFondos
                    Case "AFormaPago"
                        forma = New FrmFormasdePago
                    Case "AGruposUGPP"
                        forma = New FrmGruposUGPP

                    Case "ARegimenes"
                        forma = New FrmRegimenLab
                    Case "AReteFte"
                        forma = New FrmRteFuente
                    Case "AReteFteMin"
                        forma = New FrmRteFuenteMin
                    Case "ASucursales"
                        forma = New FrmSucursales
                    Case "ASubCCostos"
                        forma = New FrmSubCentroCostos
                    Case "ATarifasArp"
                        forma = New FrmTarifasArp
                    Case "ATitulos"
                        forma = New FrmTitulos
                    Case "ATiposDoc"
                        forma = New FrmTiposDoc
                    Case "ATurnos"
                        forma = New FrmTurnos
                    Case "APuesto"
                        forma = New FrmPuesto
                    Case "AEscolaridad"
                        forma = New FrmEscolaridad
                    Case "ADotaciones"
                        forma = New FrmDotaciones
                    Case "HCambioCC"
                        forma = New FrmCambioClaveCompania
                    Case "HInterfaz"
                        forma = New FrmInterfaz


                    Case "MEmpleado"

                        forma = New FrmNovedades(1)

                    Case "MConcepto"

                        forma = New FrmNovedades(2)

                    Case "MConEmpl"
                        forma = New FrmNovedades(3)
                    Case "MPrestamos"
                        forma = New FrmPrestamos
                    Case "MSaldos"
                        forma = New FrmNsaldos
                    Case "MTiempoLab"
                        forma = New FrmNTiempo
                    Case "MCesantias"
                        forma = New FrmNCesantias
                    Case "MPrimaS"
                        forma = New FrmNPrimaServicios
                    'nominaE
                    Case "NEnvio"
                        forma = New FrmEnvioNomina

                    Case "MIncapacidades"
                        forma = New FrmNIncapacidades
                    Case "MLiquidacion"
                        forma = New FrmLiquidacion(1)
                    Case "MDesempeno"
                        forma = New FrmDesempeno

                    Case "PLiqPeriodo"
                        forma = New FrmPLiquidacion
                    Case "PPrima"
                        forma = New FrmPPrima
                    Case "PVacaciones"
                        forma = New FrmPVacaciones
                    Case "PVacacionesMasiva"
                        forma = New FrmPVacacionesMasiva
                    Case "PCesantias"
                        forma = New FrmPCesantias
                    Case "PCesantiasAnt"
                        forma = New FrmPCesantiasAnt
                    Case "PLiqDefinitiva"
                        forma = New FrmPLiquidacionDef
                    Case "PLiqDefinitivaMasiva"
                        forma = New FrmPLiquidacionDefMasiva
                    Case "PSaldoContable"
                        forma = New FrmPSaldoContable
                    Case "IMaestros"
                        forma = New FrmIMaestros
                    Case "INomina"
                        forma = New FrmILiquidacion
                    Case "IPlanilla"
                        forma = New FrmIPlanillaPago
                    Case "IPrestaciones"
                        forma = New FrmIPrestaciones
                    Case "ISaldoContable"
                        forma = New FrmISaldosContables
                    Case "ICertificados"
                        forma = New FrmICertificados
                    Case "IOtros"
                        forma = New FrmIOtros

                    Case "ISegSocial"
                        forma = New FrmISeguridadSocial
                    Case "ISeguridad"
                        forma = New FrmISeguridad








                        '
                        'Herramientas
                        '
                    Case "HUsuarios"
                        forma = New FrmUsuarios
                    Case "HPermisosUsuario"
                        forma = New FrmPermisosXUsuario
                    Case "HCambioClave"
                        forma = New FrmCambioClave

                    Case "HPerfiles"
                        forma = New FrmPerfiles
                    Case "HPermisosPerfil"
                        forma = New FrmPermisosXPerfil
                    Case "HUsuariosPerfil"
                        forma = New FrmUsuariosXPerfil

                    Case "HuCerrado"
                        Funciones.SetEstadoPeriodo()
                        'CL_FuncionesNomina.MostrarEmpresaYPeriodo()
                        Versiones.MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)

                    Case "HuParametros"
                        forma = New FrmOpcionesEmpresa
                    Case "HuParametrosAno"
                        forma = New FrmOpcionesAno
                    Case "HuParametrosCia"
                        forma = New FrmOpcionesCompania
                    Case "HaFormatos"
                        forma = New FrmFormatosNet

                    Case "HaAuditoria"
                        forma = New FrmAuditoria
                    Case "HConsultas"
                        forma = New FrmConsultas
                    Case "HCopiasSeg"
                        forma = New FrmCopiaSeguridad

                    Case "HEContabilidad"
                        forma = New FrmInterfazCon
                    Case "HETesoreria"
                        forma = New FrmIntTesoreria

                    Case "HParContabilidad"
                        forma = New FrmParInterfazCon
                    Case "HINovedades"
                        forma = New FrmImpNovedades
                    Case "HICesantias"
                        forma = New FrmExpCesantias

                    Case "UPlanillaU"
                        forma = New FrmPlanillaUnica

                    Case "UPagosElectronicos"
                        forma = New FrmPagosE(2)
                    Case "UCambioMvto"
                        forma = New FrmCambioMvto
                    Case "UCambioSalario"
                        forma = New FrmCambioSalario
                    Case "UCambioEmpresaEmpl"
                        forma = New FrmCambioEmpresaEmpl

                    Case "UCambioDeCompania"
                        forma = New FrmCambioEmpleadoCia
                    Case "UGenerarFactura"
                        forma = New FrmGenerarFactura

                    Case "UGenPRetFte"
                        forma = New FrmCalculoRet
                    Case "UGestionCorreos"
                        forma = New FrmEnvioCorreos
                    Case "UVisor"
                        forma = New FrmGrafico(3)
                    Case "UGestionDocumental"
                        forma = New FrmGestionDocumental
                    Case "UPlanillaUGPP"
                        forma = New FrmGeneracionUGPP
                    Case "UBiometrico"
                        forma = New FrmInterfazBiometrico

                    Case "OpcIE"
                        Process.Start("https://www.hgi.com.co")

                    Case "OpcPowerP"
                        Cl_FuncionesArchivos.AbrirArchivo("POWERPNT.EXE")
                    Case "OpcExcel"
                        Cl_FuncionesArchivos.AbrirArchivo("EXCEL.EXE")
                    Case "OpcWord"
                        Cl_FuncionesArchivos.AbrirArchivo("WINWORD.EXE")
                    Case "OpcCalc"
                        Cl_FuncionesArchivos.AbrirArchivo("CALC.EXE")


                    Case "BtnHgiAdministrativo"
                        Cl_FuncionesArchivos.AbrirArchivo("hginetadministrativo.EXE")

                    Case "BtnHgiContable"
                        Cl_FuncionesArchivos.AbrirArchivo("HginetContable.EXE")

                    Case "SoporteRemoto"
                        Process.Start("https://www.hgi.com.co/?page_id=2773")

                    Case "BtnCambiarPeriodo"
                        forma = New FrmCambioPeriodo

                    Case "OpcGuardarPeriodo"

                    Case "OpcConfiguracion"
                        'forma = New FrmConfiguracionNom

                    Case "AyudaGeneral", "OpcionAyuda"

                        Cl_FuncionesArchivos.AbrirArchivoNavegador(My.Application.Info.DirectoryPath & "\ManualHgiNom.pdf", 1)

                    Case "AAcercaDe"
                        forma = New FrmAcercade
                        formadesplegue = 1
                    Case "AYoutube"
                        Process.Start("https://www.youtube.com/channel/UCOfF3rSSqNnoiZOtIWOJKPQ")
                    Case "LblPeriodo"
                        forma = Nothing
                    Case "Email"
                        Process.Start("mailto:soporte@hgi.com.co?subject=asunto")

                    Case "Pagina"

                        Process.Start("https://www.hgi.com.co")
                    Case ""
                    Case Else
                        popcion = popcion
                        forma = Nothing
                End Select
                Try
                    forma.Tag = popcion

                    If formadesplegue = 1 Then
                        formadesplegue = 0
                        forma.ShowDialog()
                    Else
                        forma.MdiParent = FrmParent
                        forma.Show()
                    End If
                Catch ex As Exception
                    'Cl_Funciones.DesplegarError(ex)
                End Try
            Else
                Global.System.Windows.Forms.Application.Exit()
                'Cl_FuncionesForms.MensajeCritico("No tiene permisos necesarios para esta opción")
            End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	'''' <summary>
	'''' Opción para activar el menu ppal
	'''' </summary>
	'''' <param name="Frm">De tipo menuppal</param>
	'''' <remarks>
	'''' Por:   Juan Cardona 
	'''' Fecha: 09/11/2009
	'''' </remarks>
	'Public Shared Sub ActivarMenuPpal(ByRef Frm As FrmPpal)
	'    Dim Opciones As FworkHgi.Cl_Versiones.OpcionesHgi()
	'    Dim cmd As New Cl_EjecutarSQL
	'    Dim dt As DataTable
	'    Dim sql As String = ""
	'    Dim i, j, n, m As Integer
	'    Dim opcionid As String = ""
	'    Dim ncontrol As String = ""
	'    Dim pagina As DevExpress.XtraBars.Ribbon.RibbonPage

	'    'Verificar las opciones que tiene activa tanto en grupos como en usuarios
	'    Opciones = Cl_Versiones.OpcionesSegunVersion(Cl_VariablesGlobales.NroAplicacion)
	'    m = Opciones.GetLength(0)

	'    sql += "SELECT TblOpciones.IdOpcion AS opcionid" & vbCrLf
	'    sql += "FROM TblOpciones" & vbCrLf
	'    sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
	'    sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
	'    sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND TblOpcXPerfil.Activado=1 AND TblUsuariosXPerfil.Activado=1" & vbCrLf
	'    sql += "UNION" & vbCrLf
	'    sql += "SELECT TblOpciones.IdOpcion as opcionid" & vbCrLf
	'    sql += "FROM TblOpcXUsuario" & vbCrLf
	'    sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
	'    sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND Activado=1"
	'    dt = cmd.SelectSql(sql)
	'    n = dt.Rows.Count
	'    If n > 0 Then
	'        For i = 0 To n - 1
	'            opcionid = dt.Rows(i).Item("opcionid")
	'            'Validar que esta opción si sea de la versión
	'            For j = 0 To m - 1
	'                If opcionid = Opciones(j).idOpcion Then
	'                    ncontrol = Opciones(j).nControl
	'                    'Validar las páginas
	'                    Try
	'                        For Each pagina In Frm.BarraMenu.Pages
	'                            If pagina.Name = ncontrol Then
	'                                pagina.Visible = True
	'                                Exit For
	'                            End If
	'                        Next pagina
	'                    Catch ex As Exception
	'                    End Try

	'                    'Validar los botones de la barra de menú
	'                    Try
	'                        Frm.BarraMenu.Items(ncontrol).Visibility = DevExpress.XtraBars.BarItemVisibility.Always
	'                        Frm.BarraMenu.Items(ncontrol).LargeImageIndex = Frm.BarraMenu.Items(ncontrol).ImageIndex
	'                        Exit For
	'                    Catch ex As Exception

	'                    End Try

	'                    'Validar la barra de Trabajo
	'                    Try
	'                        Frm.BarTrabajo.Items(ncontrol).Visible = True
	'                    Catch ex As Exception
	'                    End Try
	'                End If
	'            Next
	'        Next
	'    End If

	'    'Agregar accesos directos  a la barra de acceso rapida por usuario
	'    Cl_GeneralNomina.AgregarAccesosRapidosXUsuario(Frm)
	'End Sub

	'''' <summary>
	'''' Agregar accesos rapido por usuario
	'''' </summary>
	'''' <param name="Frm"></param>
	'''' <remarks></remarks>
	'Public Shared Sub AgregarAccesosRapidosXUsuario(ByRef Frm As FrmPpal)
	'    Dim Opciones As FworkHgi.Cl_Versiones.OpcionesHgi()
	'    Dim cmd As New Cl_EjecutarSQL
	'    Dim dt As DataTable
	'    Dim sql As String = ""
	'    Dim i, j, n, m As Integer
	'    Dim opcionid As String = 0
	'    Dim ncontrol As String = ""
	'    Dim opcion As DevExpress.XtraBars.BarItem
	'    'Verificar las opciones que tiene activa tanto en grupos como en usuarios
	'    Opciones = Cl_Versiones.OpcionesVersion
	'    m = Opciones.GetLength(0)
	'    sql += "SELECT TblOpciones.IdOpcion AS opcionid" & vbCrLf
	'    sql += "FROM TblOpciones" & vbCrLf
	'    sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
	'    sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
	'    sql += "INNER JOIN TblOpcRapXUsuario ON TblOpcRapXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
	'    sql += "WHERE TblOpcRapXUsuario.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND TblOpcXPerfil.Activado=1 AND TblUsuariosXPerfil.Activado=1" & vbCrLf
	'    sql += "UNION" & vbCrLf
	'    sql += "SELECT TblOpciones.IdOpcion AS opcionid" & vbCrLf
	'    sql += "FROM TblOpcXUsuario" & vbCrLf
	'    sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
	'    sql += "INNER JOIN TblOpcRapXUsuario ON TblOpcRapXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
	'    sql += "WHERE TblOpcRapXUsuario.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND Activado=1"
	'    dt = cmd.SelectSql(sql)
	'    n = dt.Rows.Count
	'    If n > 0 Then
	'        For i = 0 To n - 1
	'            opcionid = dt.Rows(i).Item("opcionid")
	'            'validar que esta opcion si sea de la version
	'            For j = 0 To m - 1
	'                If opcionid = Opciones(j).idOpcion Then
	'                    ncontrol = Opciones(j).ncontrol
	'                    'Validar las páginas
	'                    Try
	'                        opcion = Frm.BarraMenu.Items(ncontrol)
	'                        'Agragar controles a barra
	'                        Frm.BarraMenu.Toolbar.ItemLinks.Add(opcion)
	'                        opcion.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
	'                    Catch ex As Exception
	'                    End Try
	'                End If
	'            Next
	'        Next
	'    End If
	'End Sub

	'''' <summary>
	'''' Agregar y/o quitar accesos rapidos por usuario
	'''' </summary>
	'''' <param name="Frm"></param>
	'''' <remarks></remarks>

	'Public Shared Sub AgregarAccesosRapidosXUsuarioAlaBD(ByRef Frm As FrmPpal)
	'    Dim Opciones As FworkHgi.Cl_Versiones.OpcionesHgi()
	'    Dim cmd As New Cl_EjecutarSQL
	'    Dim sql As String = ""
	'    Dim i, j, m As Integer
	'    Dim opcionid As Integer = 0
	'    Dim ncontrol As String = ""
	'    'Verificar las opciones que tiene activa tanto en grupos como en usuarios
	'    Opciones = Cl_Versiones.OpcionesVersion
	'    m = Opciones.GetLength(0)

	'    'Borrar las que tiene
	'    sql = ""
	'    sql += "Delete From TblOpcRapXUsuario" & vbCrLf
	'    sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
	'    Try
	'        cmd.EjecutarSql(sql)
	'    Catch ex As Exception
	'    End Try

	'    If Frm.BarraMenu.Toolbar.ItemLinks.Count > 0 Then
	'        For i = 0 To Frm.BarraMenu.Toolbar.ItemLinks.Count - 1
	'            ncontrol = Frm.BarraMenu.Toolbar.ItemLinks.Item(i).Item.Name
	'            'validar que esta opcion si sea de la version
	'            For j = 0 To m - 1
	'                If ncontrol = Opciones(j).nControl Then
	'                    opcionid = Opciones(j).idOpcion
	'                    'Validar las páginas
	'                    Try
	'                        sql = ""
	'                        sql += "Insert Into TblOpcRapXUsuario (Opcion,Usuario)" & vbCrLf
	'                        sql += "Values('" & opcionid & "','" & Cl_VariablesGlobales.Usuario.Usuario & "')"
	'                        cmd.EjecutarSql(sql)
	'                    Catch ex As Exception
	'                    End Try
	'                End If
	'            Next
	'        Next
	'    End If
	'End Sub

	Public Shared Function TurnoHoras(ByVal PintTurno As Short, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim PDatHoraI As Date
		Dim PdatHoraF As Date
		Try


			PDatHoraI = TurnoHoraI(PintTurno, obj_variables_globales)
			PdatHoraF = TurnoHoraF(PintTurno, obj_variables_globales)
			If PDatHoraI > PdatHoraF Then
				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(System.DateTime.FromOADate(Today.ToOADate + 1) & " " & PdatHoraF)
			Else

				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(Today & " " & PdatHoraF)
			End If

			'TurnoHoras = Cl_FuncionesFecha.HorasDiurnas(PDatHoraI, PdatHoraF)
			TurnoHoras = Cl_FuncionesFecha.HorasDiurnas(PDatHoraI, PdatHoraF, obj_variables_globales) + Cl_FuncionesFecha.HorasNocturnas(PDatHoraI, PdatHoraF, obj_variables_globales)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function
	Public Shared Function TurnoHorasDiurnas(ByVal PintTurno As Short) As Double
		Dim PDatHoraI As Date
		Dim PdatHoraF As Date
		Try


			PDatHoraI = TurnoHoraI(PintTurno)
			PdatHoraF = TurnoHoraF(PintTurno)
			If PDatHoraI > PdatHoraF Then
				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(System.DateTime.FromOADate(Today.ToOADate + 1) & " " & PdatHoraF)
			Else

				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(Today & " " & PdatHoraF)
			End If

			TurnoHorasDiurnas = Cl_FuncionesFecha.HorasDiurnas(PDatHoraI, PdatHoraF)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function
	Public Shared Function TurnoHorasNocturnas(ByVal PintTurno As Short, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim PDatHoraI As Date
		Dim PdatHoraF As Date
		Try


			PDatHoraI = TurnoHoraI(PintTurno, obj_variables_globales)
			PdatHoraF = TurnoHoraF(PintTurno, obj_variables_globales)
			If PDatHoraI > PdatHoraF Then
				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(System.DateTime.FromOADate(Today.ToOADate + 1) & " " & PdatHoraF)
			Else

				PDatHoraI = CDate(Today & " " & PDatHoraI)
				PdatHoraF = CDate(Today & " " & PdatHoraF)
			End If

			TurnoHorasNocturnas = Cl_FuncionesFecha.HorasNocturnas(PDatHoraI, PdatHoraF, obj_variables_globales)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function
	Public Shared Function TurnoHoraI(ByVal PintCodigo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String
		Strsql = "select IntHoraI  from tblTurnos"
		Strsql = Strsql & " where IntIdturno = " & PintCodigo
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
	End Function
	Public Shared Function TurnoHoraF(ByVal PintCodigo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String
		Strsql = "select IntHoraF  from tblTurnos"
		Strsql = Strsql & " where IntIdturno = " & PintCodigo
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
	End Function
	Public Shared Function HorasEntreFechasEmpleado(ByVal PstrEmpleado As String, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, ByVal PAumenta As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Intdias As Integer
		Dim Horas As Decimal
		Dim Turno As Integer
		Horas = 0
		'ojo net
		'Intdias = PDatFechaF - (PDatFechaI - 1)
		'Intdias = DateDiff(DateInterval.Day, PDatFechaI, PDatFechaI)
		Intdias = Cl_FuncionesFecha.DiasEntreFechas(PDatFechaI, PDatFechaF, PAumenta)

		Turno = EmpleadoTurno(PstrEmpleado, obj_variables_globales)

		Dim horas_base_turno As Double = Cl_FuncionesBD.GetTurnoCampoInteger(Turno, "InthorasBase", obj_variables_globales)
		Dim horas_turno As Double = TurnoHoras(Turno, obj_variables_globales)

		If horas_turno <> horas_base_turno Then
			horas_turno = horas_base_turno
		End If

		Horas = Intdias * horas_turno
		Return Horas
	End Function
	Public Shared Function EmpleadoTurno(ByVal PstrEmpleado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim Strsql As String
		Strsql = "select IntTurno  from tblempleados where StrIdEmpleado = '" & PstrEmpleado & "'"
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)

	End Function
	Public Shared Function XCalendarioHorasEmpleado(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrEmpleado As String) As Integer
		Dim Strsql As String
		Strsql = "select inthoras  from TblCalendarioNom" & vbCrLf
		Strsql += "where intano = " & PintAno & vbCrLf
		Strsql += "and intperiodo = " & PintPeriodo & vbCrLf
		Return Cl_VariablesGlobales.RetornaSql(Strsql)
	End Function
	Public Shared Function CalendarioHorasEmpleado(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrEmpleado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double

		Dim IntCalendarioHoras As Double
		Dim IntTurno As Integer
		Dim IntHorasTurno As Double
		Dim dias_calendario As Integer

		dias_calendario = Cl_FuncionesBD.GetCalendarioNomCampoDouble(PintAno, PintPeriodo, "IntDias", obj_variables_globales)

		IntTurno = Cl_FuncionesBD.GetEmpleadoCampoInteger(PstrEmpleado, "IntTurno", obj_variables_globales)

		IntHorasTurno = Decimal.Round(Cl_FuncionesBD.GetTurnoCampoInteger(IntTurno, "InthorasBase", obj_variables_globales) * dias_calendario, 5, MidpointRounding.AwayFromZero)

		IntCalendarioHoras = Cl_FuncionesBD.GetCalendarioNomCampoDouble(PintAno, PintPeriodo, "Inthoras", obj_variables_globales)

		If IntHorasTurno <> IntCalendarioHoras Then
			CalendarioHorasEmpleado = IntHorasTurno
		Else
			CalendarioHorasEmpleado = IntCalendarioHoras
		End If

		'CalendarioHorasEmpleado = IntCalendarioHoras * IntHorasTurno / IntHorasTurno '8

	End Function

	Public Shared Sub RestaHorasEmpleadoNovedadTurno(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PstrEmpleado As String, ByVal Phoras As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim Strsql As String
		Strsql = "update TblLiquidacion" & vbCrLf
		Strsql += "set IntHoras=IntHoras - " & Phoras & vbCrLf
		Strsql += "where TblLiquidacion.StrConcepto = '" & Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoBasicoTurno", obj_variables_globales) & "'" & vbCrLf
		Strsql += "and intano = " & PintAno & vbCrLf
		Strsql += "and intperiodo = " & PintPeriodo & vbCrLf
		Strsql += "and TblLiquidacion.StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

	End Sub

	Public Shared Function DiasEntreFechasVac(ByRef PDatFechaI As Date, ByRef PDatFechaF As Date, ByVal PDatFechaRetiro As Date, ByRef IntdiasPeriodo As Short, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Short
		Dim IntdiasVac As Short

		Dim Horas As Short = 0
		Dim DatFechaIPeriodo As Date
		Dim DatFechaFPeriodo As Date

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If


		DatFechaIPeriodo = FechaInicial
		DatFechaFPeriodo = FechaFinal

		IntdiasPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(AgnoActual, PeriodoActual, "IntDias", obj_variables_globales)
		If PDatFechaRetiro >= DatFechaIPeriodo And PDatFechaRetiro <= DatFechaFPeriodo Then
			IntdiasPeriodo = (PDatFechaRetiro.ToOADate - DatFechaIPeriodo.ToOADate) + 1
			DatFechaFPeriodo = PDatFechaRetiro

		End If

		IntdiasVac = IntdiasPeriodo



		Try

			Horas = 0

			If PDatFechaI > DatFechaIPeriodo Then
				If PDatFechaF > DatFechaFPeriodo Then
					Try
						IntdiasVac = DatFechaFPeriodo.ToOADate - PDatFechaI.ToOADate + 1
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try
				Else
					Try
						IntdiasVac = PDatFechaF.ToOADate - PDatFechaI.ToOADate + 1
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try


				End If
			Else
				If PDatFechaF > DatFechaFPeriodo Then
					Try
						' ojo se cambia porque parece  invertido
						' caso 224126
						IntdiasVac = DatFechaFPeriodo.ToOADate - DatFechaIPeriodo.ToOADate + 1
						IntdiasVac = IntdiasPeriodo
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
						IntdiasVac = DatFechaFPeriodo.ToOADate - DatFechaIPeriodo.ToOADate + 1
					End Try
				Else
					Try
						IntdiasVac = PDatFechaF.ToOADate - DatFechaIPeriodo.ToOADate + 1
						'IntdiasVac = DatFechaFPeriodo.ToOADate - PDatFechaF.ToOADate
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try


				End If


			End If




			Return IntdiasVac
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function

	Public Shared Function XHorasEntreFechasVac(ByRef PDatFechaI As Date, ByRef PDatFechaF As Date, ByVal PDatFechaRetiro As Date) As Short
		Dim IntdiasVac As Short
		Dim IntdiasPeriodo As Short
		Dim Horas As Short = 0
		Dim DatFechaIPeriodo As Date
		Dim DatFechaFPeriodo As Date

		'DatFechaIPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
		'DatFechaFPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")
		DatFechaIPeriodo = Cl_VariablesGlobales.FechaInicial
		DatFechaFPeriodo = Cl_VariablesGlobales.FechaFinal

		IntdiasPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntDias")
		If PDatFechaRetiro >= DatFechaIPeriodo And PDatFechaRetiro <= DatFechaFPeriodo Then
			IntdiasPeriodo = (PDatFechaRetiro.ToOADate - DatFechaIPeriodo.ToOADate) + 1

		End If

		IntdiasVac = IntdiasPeriodo



		Try

			Horas = 0

			If PDatFechaI > DatFechaIPeriodo Then
				If PDatFechaF > DatFechaFPeriodo Then
					Try
						IntdiasVac = DatFechaFPeriodo.ToOADate - PDatFechaI.ToOADate + 1
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try
				Else
					Try
						IntdiasVac = PDatFechaF.ToOADate - PDatFechaI.ToOADate + 1
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try


				End If
			Else
				If PDatFechaF > DatFechaFPeriodo Then
					Try
						IntdiasVac = DatFechaFPeriodo.ToOADate - DatFechaIPeriodo.ToOADate + 1
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try
				Else
					Try
						IntdiasVac = PDatFechaF.ToOADate - DatFechaIPeriodo.ToOADate + 1
					Catch ex As Exception
						IntdiasVac = IntdiasPeriodo
					End Try


				End If


			End If



			Horas = (IntdiasPeriodo - IntdiasVac) * 8
			Return Horas
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function
	''' <summary>
	''' retorna los dias de vacaciones en el peroido de nomina
	''' </summary>
	''' <param name="Pano">año</param>
	''' <param name="PPeriodo">perido</param>
	''' <param name="PDatFechaVacI">fecha inical de vacaiones</param>
	''' <param name="PDatFechaVacF">fecha final de vacaciones</param>
	''' <param name="Dia31enPeroido">retornará 1 si dentro del perido se encuentra el 31</param>
	''' <returns></returns>
	Public Shared Function GetDiasVacacionesPeriodo(ByVal Pano As Integer, ByVal PPeriodo As Integer, ByRef PDatFechaVacI As Date, ByRef PDatFechaVacF As Date, ByRef Dia31enPeroido As Integer) As Short
		Dim IntDiasVac As Short
		Dim Dias As Short = 0
		Dim DatFechaIPeriodo As Date
		Dim DatFechaFPeriodo As Date
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		DatFechaIPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(Pano, PPeriodo, "DatFechaInicial")
		DatFechaFPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(Pano, PPeriodo, "DatFechaFinal")
		DiasAdicionales = 0
		'IntdiasPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntDias")
		'IntdiasVac = IntdiasPeriodo
		Try
			Dias = 0
			If PDatFechaVacI <= DatFechaFPeriodo Then
				If PDatFechaVacF >= DatFechaIPeriodo Then


					If PDatFechaVacI >= DatFechaIPeriodo Then
						DatFechaI = PDatFechaVacI
					Else
						DatFechaI = DatFechaIPeriodo
					End If

					If PDatFechaVacF <= DatFechaFPeriodo Then
						DatFechaF = PDatFechaVacF
					Else
						DatFechaF = DatFechaFPeriodo
					End If


					Try
						'IntDiasVac = DatFechaFPeriodo.ToOADate - PDatFechaVacI.ToOADate + 1
						IntDiasVac = Cl_FuncionesFecha.DiasEntreFechas(DatFechaI, DatFechaF, 1)
						'Valida si la fecha final es febrero
						If DatFechaF.Month = 2 Then
							'Obtiene la fecha con el ultimo dia del mes
							Dim datfechaFMes As Date = New Date(DatFechaFPeriodo.Year, DatFechaFPeriodo.Month, Date.DaysInMonth(DatFechaFPeriodo.Year, DatFechaFPeriodo.Month))
							'Valida si la fecha final de las vacaciones es igual a la fecha final del periodo
							If DatFechaF = datfechaFMes Then
								DiasAdicionales = 30 - DatFechaF.Day
								IntDiasVac += DiasAdicionales
							End If
						End If
					Catch ex As Exception
						IntDiasVac = 0
					End Try
				End If
			End If
			'se valida si la fecha inicial o final del perido de vacaciones es 31
			If Cl_FuncionesFecha.Dia(DatFechaI) = 31 Or Cl_FuncionesFecha.Dia(DatFechaF) = 31 Then
				Dia31enPeroido = 1
			End If

			Dias = IntDiasVac
			Return Dias
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function
	''calcula la fecha Inicial o final de las vacaciones de cada uno de los periodos
	Public Shared Function GetFechaVacaciones(ByVal Pano As Integer, ByVal PPeriodo As Integer, ByRef PDatFechaVacI As Date, ByRef PDatFechaVacF As Date, ByVal PTipofechas As Integer) As Date
		Dim DatFechaIPeriodo As Date
		Dim DatFechaFPeriodo As Date
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		DatFechaIPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(Pano, PPeriodo, "DatFechaInicial")
		DatFechaFPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoDate(Pano, PPeriodo, "DatFechaFinal")
		'IntdiasPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntDias")
		'IntdiasVac = IntdiasPeriodo
		Try

			If PDatFechaVacI <= DatFechaFPeriodo Then
				If PDatFechaVacF >= DatFechaIPeriodo Then


					If PDatFechaVacI >= DatFechaIPeriodo Then
						DatFechaI = PDatFechaVacI
					Else
						DatFechaI = DatFechaIPeriodo
					End If

					If PDatFechaVacF <= DatFechaFPeriodo Then
						DatFechaF = PDatFechaVacF
					Else
						DatFechaF = DatFechaFPeriodo
					End If
				End If
			End If
			Select Case PTipofechas
				Case 0
					Return DatFechaI
				Case 1
					Return DatFechaF
			End Select

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Function



	Public Shared Function XValidaCalendarioNom(Forma As Form, ByVal PintAno As Integer, ByRef PintPeriodo As Integer, ByRef PBolMensaje As Boolean) As Boolean
		Dim Strsql As String
		Dim cmd As New Cl_EjecutarSQL
		Dim Dt As DataTable
		Dim Msg As String
		XValidaCalendarioNom = False
		Msg = "Periodo no ha sido Creado" & vbCrLf
		Msg += "Año " & PintAno & vbCrLf
		Msg += "Periodo " & PintPeriodo & vbCrLf


		Strsql = "SELECT * FROM TBLCalendarioNom WHERE intano = " & PintAno
		Strsql = Strsql & " And intPeriodo = " & PintPeriodo
		Dt = cmd.SelectSql(Strsql)
		If Dt.Rows.Count > 0 Then
			XValidaCalendarioNom = True
		End If
		If XValidaCalendarioNom = False Then
			If PBolMensaje Then
				Cl_FuncionesForms.MensajeCritico(Msg)

			End If
		End If

	End Function
	Public Shared Function ConceptoPeriodicidad(ByVal StrCodconcepto As String) As Byte
		Dim Strsql As String
		Strsql = "select intperiodicidad  from TblConceptosNom where Stridconcepto = '" & StrCodconcepto & "'"
		Return Cl_VariablesGlobales.RetornaSql(Strsql)
	End Function
	''' <summary>
	''' Calcula los acumulados dentro de un intervalo
	''' </summary>
	''' <param name="PBytContrato">contrato 0= Todos</param>
	''' <param name="PPagos">Hace la consulta sobre QryAcumuadosPag</param>'' 
	''' <param name="PBytTipoSalario">1 Fijo, 2 Variable, 0 Asignado</param>
	''' <param name="PDivideMeses">Toma el promedio de meses</param>
	''' <param name="PFechaIni">Fecha Inicial</param>
	''' <param name="PFechaFin">Fecha Final</param>
	''' <param name="PValidaDestajo">Hace validacion Por Dias</param>'' '' 
	''' <param name="PAumenta">Aumenta 1 dia a la fecha para el calculo de los dias</param>'' '' 
	''' <remarks></remarks>
	Public Shared Sub LeerAcumulados(ByVal CboEmpleado As HgiComboTabla, ByVal PBytContrato As Integer, PPagos As Boolean, ByVal PBytTipoSalario As Byte, ByVal PDivideMeses As Byte, ByVal PFechaIni As Date, ByVal PFechaFin As Date, ByVal PValidaDestajo As Boolean, PAumenta As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Meses As Byte
		Dim AnoI As Integer
		Dim AnoF As Integer
		Dim MesI As Integer
		Dim MesF As Integer
		Dim BolXdias As Boolean
		Dim j As Integer
		Dim StrDias As String = ""
		Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			'Cmd.CerrarConexionSQL(obj_variables_globales)
			'Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If
		Dim Dt As New DataTable

		Try
			BolXdias = False
			If PValidaDestajo Then
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo", obj_variables_globales) Then
					BolXdias = True
				End If
			End If

			AnoI = Year(PFechaIni)
			MesI = Month(PFechaIni)
			AnoF = Year(PFechaFin)
			MesF = Month(PFechaFin)
			'Meses = ((AnoF - AnoI) * 12) + (MesF - MesI)
			Meses = Cl_FuncionesFecha.MesesEntreFechas(PFechaIni, PFechaFin, True)
			Dim IntDiasmes As Short
			IntDiasmes = 30

			If Meses = 1 And MesI <> 2 And MesF <> 2 Then
				IntDiasmes = Cl_FuncionesFecha.DiasMes(MesF)
			End If


			Strsql = "Delete  From TblAcumulado" & vbCrLf
			Strsql += "Where IntContrato = IntContrato" & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)



			Strsql = "Insert Into TblAcumulado(StrEmpleado,IntContrato,IntDiasH,IntValor1,IntValor2,IntValor3,IntValor4,IntValor5,IntValor6,IntValor7,IntValor8,IntValor9,IntValor10)" & vbCrLf
			Strsql += "SELECT StrEmpleado " & vbCrLf
			Strsql += ",IntContrato" & vbCrLf
			Strsql += ",isnull(Round(Sum(intDias),0),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor1),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor2),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor3),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor4),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor5),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor6),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor7),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor8),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor9),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor10),0)" & vbCrLf

			If PPagos Then
				Strsql += "FROM QryAcumuladosPag as QryAcumulados" & vbCrLf
			Else
				Strsql += "FROM QryAcumulados" & vbCrLf
			End If

			Strsql += "INNER JOIN  TblEmpleados  ON QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf

			If AnoI <> AnoF Then
				Strsql += "Where ((IntAno = " & AnoI & vbCrLf
				Strsql += "And IntMes >= " & MesI & ")" & vbCrLf
				Strsql += "or (IntAno = " & AnoF & vbCrLf
				Strsql += "And IntMes <= " & MesF & "))" & vbCrLf
			Else
				Strsql += "Where IntAno >= " & AnoI & vbCrLf
				Strsql += "And IntAno <= " & AnoF & vbCrLf
				Strsql += "And IntMes >= " & MesI & vbCrLf
				Strsql += "And IntMes <= " & MesF & vbCrLf
			End If

			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)
			Strsql += "And IntEmpresaE = " & EmpresaActual & vbCrLf
			If PBytTipoSalario = 1 Then
				Strsql += " And StrTipoSalario = 'F'" & vbCrLf
			End If
			If PBytTipoSalario = 2 Then
				Strsql += " And StrTipoSalario = 'V'" & vbCrLf
			End If
			If PBytContrato > 0 Then
				Strsql += " And IntContrato = " & PBytContrato & vbCrLf
			Else
				Strsql += " And IntContrato = IntContratoActual" & vbCrLf
			End If
			Strsql += "GROUP BY StrEmpleado,IntContrato" & vbCrLf
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			If Meses = 1 Then
				DatFechaAF = PFechaFin
				Call DiasEmpleadosMes(CboEmpleado, MesI, PBytTipoSalario, obj_variables_globales)
			Else
				Call DiasEmpleados(CboEmpleado, PFechaIni, PFechaFin, 0, PBytTipoSalario, PAumenta, obj_variables_globales)
				'Call DiasEmpleados(CboEmpleado, PFechaIni, PFechaFin, 0, PBytTipoSalario, PAumenta1)
			End If

			Strsql = "Update TblAcumulado" & vbCrLf
			Strsql += "Set IntDiasH = IntDiasH" & vbCrLf
			If BolXdias Then
				StrDias = "IntDiasH"
			Else
				StrDias = "IntDiasF"
			End If

			For j = 1 To 10
				Select Case PDivideMeses
					Case 0
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & ")" & vbCrLf
					Case 1
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & " / " & StrDias & ") * 30" & vbCrLf
					Case 2
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & ")" & vbCrLf
				End Select

			Next
			Strsql += "From TblAcumulado " & vbCrLf
			Strsql += "Inner Join  TblEmpleados On TblAcumulado.strEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			'Strsql += "INNER JOIN  QryAcumulados  ON QryAcumulados.StrEmpleado = TblAcumulado.StrEmpleado" & vbCrLf
			'Strsql += "Where  IntDiasH <> 0" & vbCrLf
			Strsql += "Where  " & StrDias & " <> 0" & vbCrLf
			Strsql += "And IntEmpresaE = " & EmpresaActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblAcumulado.StrEmpleado", obj_variables_globales) & vbCrLf
			Strsql += "And TblAcumulado.IntContrato = IntContratoActual" & vbCrLf

			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub
	Public Shared Sub LeerAcumuladosLiquidacion(ByVal CboEmpleado As HgiComboTabla, ByVal PBytContrato As Integer, PPagos As Boolean, ByVal PBytTipoSalario As Byte, ByVal PDivideMeses As Byte, ByVal PFechaIni As Date, ByVal PFechaFin As Date, ByVal PValidaDestajo As Boolean, PAumenta As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Meses As Byte
		Dim AnoI As Integer
		Dim AnoF As Integer
		Dim MesI As Integer
		Dim MesF As Integer
		Dim BolXdias As Boolean
		Dim j As Integer
		Dim StrDias As String = ""
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		Try
			BolXdias = False
			If PValidaDestajo Then
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo", obj_variables_globales) Then
					BolXdias = True

				End If

			End If
			AnoI = Year(PFechaIni)
			MesI = Month(PFechaIni)
			AnoF = Year(PFechaFin)
			MesF = Month(PFechaFin)
			'Meses = ((AnoF - AnoI) * 12) + (MesF - MesI)
			Meses = DateDiff(DateInterval.Month, PFechaIni, PFechaFin)
			Meses = Cl_FuncionesFecha.MesesEntreFechas(PFechaIni, PFechaFin, True)
			Dim IntDiasmes As Short
			IntDiasmes = 30

			If Meses = 1 Then
				IntDiasmes = Cl_FuncionesFecha.DiasMes(MesF)
			End If


			Strsql = "Delete  From TblAcumulado" & vbCrLf
			Strsql += "Where IntContrato = IntContrato" & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)



			Strsql = "SELECT StrEmpleado as Empleado, IntContrato as Contrato " & vbCrLf
			If PPagos Then
				Strsql += "FROM QryAcumuladosPag as QryAcumulados" & vbCrLf
			Else
				Strsql += "FROM QryAcumulados" & vbCrLf
			End If
			Strsql += "INNER JOIN  TblEmpleados  ON QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			If AnoI <> AnoF Then
				Strsql += "Where ((IntAno = " & AnoI & vbCrLf
				Strsql += "And IntMes >= " & MesI & ")" & vbCrLf
				Strsql += "or (IntAno = " & AnoF & vbCrLf
				Strsql += "And IntMes <= " & MesF & "))" & vbCrLf
			Else

				Strsql += "Where IntAno >= " & AnoI & vbCrLf
				Strsql += "And IntAno <= " & AnoF & vbCrLf
				Strsql += "And IntMes >= " & MesI & vbCrLf
				Strsql += "And IntMes <= " & MesF & vbCrLf
			End If
			Strsql += "And IntContrato = IntContratoActual" & vbCrLf
			Strsql += "And IntEmpresaE = " & EmpresaActual & vbCrLf

			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)



			Dt = Cmd.SelectSql(Strsql)

			'If Dt.Rows.Count > 0 Then
			'    For j = 0 To Dt.Rows.Count - 1

			'        Dim empleado As String = Dt.Rows(j).Item("Empleado")
			'        Dim contrato As String = Dt.Rows(j).Item("Contrato")

			'        Strsql = "Delete  From TblAcumulado" & vbCrLf
			'        Strsql += "Where StrEmpleado = '" & empleado & "'" & vbCrLf
			'        Strsql += "And IntContrato = " & contrato & vbCrLf
			'        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			'    Next
			'End If

			Strsql = "Insert Into TblAcumulado(StrEmpleado,IntContrato,IntDiasH, IntDiasF,IntValor1,IntValor2,IntValor3,IntValor4,IntValor5,IntValor6,IntValor7,IntValor8,IntValor9,IntValor10)" & vbCrLf
			Strsql += "SELECT StrEmpleado " & vbCrLf
			Strsql += ",IntContrato" & vbCrLf
			Strsql += ",isnull(Round(Sum(intDias),0),0)" & vbCrLf
			Strsql += ",isnull(Round(Sum(intDias),0),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor1),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor2),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor3),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor4),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor5),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor6),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor7),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor8),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor9),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor10),0)" & vbCrLf
			If PPagos Then
				Strsql += "FROM QryAcumuladosPag as QryAcumulados" & vbCrLf
			Else

				Strsql += "FROM QryAcumulados" & vbCrLf
			End If

			Strsql += "INNER JOIN  TblEmpleados  ON QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			If AnoI <> AnoF Then
				Strsql += "Where ((IntAno = " & AnoI & vbCrLf
				Strsql += "And IntMes >= " & MesI & ")" & vbCrLf
				Strsql += "or (IntAno = " & AnoF & vbCrLf
				Strsql += "And IntMes <= " & MesF & "))" & vbCrLf
			Else
				Strsql += "Where IntAno >= " & AnoI & vbCrLf
				Strsql += "And IntAno <= " & AnoF & vbCrLf
				Strsql += "And IntMes >= " & MesI & vbCrLf
				Strsql += "And IntMes <= " & MesF & vbCrLf
			End If
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)
			Strsql += "And IntEmpresaE = " & EmpresaActual & vbCrLf
			If PBytTipoSalario = 1 Then
				Strsql += " And StrTipoSalario = 'F'" & vbCrLf
			End If
			If PBytTipoSalario = 2 Then
				Strsql += " And StrTipoSalario = 'V'" & vbCrLf
			End If
			If PBytContrato > 0 Then
				Strsql += " And IntContrato = " & PBytContrato & vbCrLf
			Else
				Strsql += " And IntContrato = IntContratoActual" & vbCrLf
			End If
			Strsql += "GROUP BY StrEmpleado,IntContrato" & vbCrLf
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Strsql = "Update TblAcumulado" & vbCrLf
			Strsql += "Set IntDiasH = IntDiasH" & vbCrLf
			If BolXdias Then
				StrDias = Meses * IntDiasmes
			Else
				StrDias = "IntDiasF"
			End If

			For j = 1 To 10
				Select Case PDivideMeses
					Case 0
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & ")" & vbCrLf
					Case 1
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & " / " & StrDias & ") * 30" & vbCrLf
					Case 2
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & ")" & vbCrLf
				End Select

			Next
			Strsql += "From TblAcumulado " & vbCrLf
			Strsql += "Inner Join  TblEmpleados On TblAcumulado.strEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "INNER JOIN  QryAcumulados  ON QryAcumulados.StrEmpleado = TblAcumulado.StrEmpleado" & vbCrLf
			'Strsql += "Where  IntDiasH <> 0" & vbCrLf
			Strsql += "Where  " & StrDias & " <> 0" & vbCrLf
			Strsql += "And IntEmpresaE = " & EmpresaActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblAcumulado.StrEmpleado", obj_variables_globales) & vbCrLf
			Strsql += "And TblAcumulado.IntContrato = IntContratoActual" & vbCrLf

			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Public Shared Sub XLeerAcumulados(ByVal CboEmpleado As HgiComboTabla, ByVal PBytContrato As Byte, PPagos As Boolean, ByVal PBytTipoSalario As Byte, ByVal PDivideMeses As Byte, ByVal PFechaIni As Date, ByVal PFechaFin As Date, ByVal PValidaDestajo As Boolean, PAumenta As Byte)
		Dim Strsql As String
		Dim Meses1 As Byte
		Dim AnoI As Integer
		Dim AnoF As Integer
		Dim MesI As Integer
		Dim MesF As Integer
		Dim BolXdias As Boolean
		Dim j As Integer
		Dim StrDias As String = ""
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable

		Try
			BolXdias = False
			If PValidaDestajo Then
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntDestajo") Then
					BolXdias = True

				End If

			End If

			'If PbytResta1mes = 1 Then
			'    PFechaIni = DateAdd(DateInterval.Month, -1, PFechaIni)
			'    PFechaFin = DateAdd(DateInterval.Month, -1, PFechaFin)
			'End If
			AnoI = Year(PFechaIni)
			MesI = Month(PFechaIni)
			AnoF = Year(PFechaFin)
			MesF = Month(PFechaFin)
			'Meses = ((AnoF - AnoI) * 12) + (MesF - MesI) + 1

			Meses1 = Cl_FuncionesFecha.MesesEntreFechas(PFechaIni, PFechaFin, True)
			Dim IntDiasmes As Short
			IntDiasmes = 30
			If Meses1 = 1 Then
				IntDiasmes = Cl_FuncionesFecha.DiasMes(MesF)
			End If


			Strsql = "Delete  From TblAcumulado" & vbCrLf
			Strsql += "Where IntContrato = IntContrato" & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado")
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)



			Strsql = "SELECT StrEmpleado as Empleado, IntContrato as Contrato " & vbCrLf
			If PPagos Then
				Strsql += "FROM QryAcumuladosPag as QryAcumulados" & vbCrLf
			Else
				Strsql += "FROM QryAcumulados" & vbCrLf
			End If
			Strsql += "INNER JOIN  TblEmpleados  ON QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			If AnoI <> AnoF Then
				Strsql += "Where ((IntAno = " & AnoI & vbCrLf
				Strsql += "And IntMes >= " & MesI & ")" & vbCrLf
				Strsql += "or (IntAno = " & AnoF & vbCrLf
				Strsql += "And IntMes <= " & MesF & "))" & vbCrLf
			Else

				Strsql += "Where IntAno >= " & AnoI & vbCrLf
				Strsql += "And IntAno <= " & AnoF & vbCrLf
				Strsql += "And IntMes >= " & MesI & vbCrLf
				Strsql += "And IntMes <= " & MesF & vbCrLf
			End If
			Strsql += "And IntContrato = IntContratoActual" & vbCrLf
			Strsql += "And IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado")



			Dt = Cmd.SelectSql(Strsql)

			If Dt.Rows.Count > 0 Then
				For j = 0 To Dt.Rows.Count - 1

					Dim empleado As String = Dt.Rows(j).Item("Empleado")
					Dim contrato As String = Dt.Rows(j).Item("Contrato")

					Strsql = "Delete  From TblAcumulado" & vbCrLf
					Strsql += "Where StrEmpleado = '" & empleado & "'" & vbCrLf
					Strsql += "And IntContrato = " & contrato & vbCrLf
					Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
				Next
			End If

			Strsql = "Insert Into TblAcumulado(StrEmpleado,IntContrato,IntDiasH,IntValor1,IntValor2,IntValor3,IntValor4,IntValor5,IntValor6,IntValor7,IntValor8,IntValor9,IntValor10)" & vbCrLf
			Strsql += "SELECT StrEmpleado " & vbCrLf
			Strsql += ",IntContrato" & vbCrLf
			Strsql += ",isnull(Sum(intDias),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor1),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor2),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor3),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor4),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor5),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor6),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor7),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor8),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor9),0)" & vbCrLf
			Strsql += ",isnull(Sum(intValor10),0)" & vbCrLf
			If PPagos Then
				Strsql += "FROM QryAcumuladosPag as QryAcumulados" & vbCrLf
			Else

				Strsql += "FROM QryAcumulados" & vbCrLf
			End If

			Strsql += "INNER JOIN  TblEmpleados  ON QryAcumulados.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			If AnoI <> AnoF Then
				Strsql += "Where ((IntAno = " & AnoI & vbCrLf
				Strsql += "And IntMes >= " & MesI & ")" & vbCrLf
				Strsql += "or (IntAno = " & AnoF & vbCrLf
				Strsql += "And IntMes <= " & MesF & "))" & vbCrLf
			Else
				Strsql += "Where IntAno >= " & AnoI & vbCrLf
				Strsql += "And IntAno <= " & AnoF & vbCrLf
				Strsql += "And IntMes >= " & MesI & vbCrLf
				Strsql += "And IntMes <= " & MesF & vbCrLf
			End If
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado")
			Strsql += "And IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			If PBytTipoSalario = 1 Then
				Strsql += " And StrTipoSalario = 'F'" & vbCrLf
			End If
			If PBytTipoSalario = 2 Then
				Strsql += " And StrTipoSalario = 'V'" & vbCrLf
			End If
			If PBytContrato > 0 Then
				Strsql += " And IntContrato = " & PBytContrato & vbCrLf
			Else
				Strsql += " And IntContrato = IntContratoActual" & vbCrLf
			End If
			Strsql += "GROUP BY StrEmpleado,IntContrato" & vbCrLf
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			If Meses1 = 1 Then
				DatFechaAF = PFechaFin
				Call DiasEmpleadosMes(CboEmpleado, MesI, PBytTipoSalario)
			Else
				Call DiasEmpleados(CboEmpleado, PFechaIni, PFechaFin, 0, PBytTipoSalario, PAumenta)
				'Call DiasEmpleados(CboEmpleado, PFechaIni, PFechaFin, 0, PBytTipoSalario, PAumenta1)
			End If

			Strsql = "Update TblAcumulado" & vbCrLf
			Strsql += "Set IntDiasH = IntDiasH" & vbCrLf
			If BolXdias Then
				StrDias = "IntDiasH"
			Else
				StrDias = "IntDiasF"
			End If

			For j = 1 To 10
				Select Case PDivideMeses
					Case 0
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & ")" & vbCrLf
					Case 1
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & " / " & StrDias & ") * 30" & vbCrLf
					Case 2
						Strsql += ",IntValor" & j & " = (TblAcumulado.IntValor" & j & ")" & vbCrLf
				End Select

			Next
			Strsql += "From TblAcumulado " & vbCrLf
			Strsql += "Inner Join  TblEmpleados On TblAcumulado.strEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "INNER JOIN  QryAcumulados  ON QryAcumulados.StrEmpleado = TblAcumulado.StrEmpleado" & vbCrLf
			'Strsql += "Where  IntDiasH <> 0" & vbCrLf
			Strsql += "Where  " & StrDias & " <> 0" & vbCrLf
			Strsql += "And IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblAcumulado.StrEmpleado") & vbCrLf
			Strsql += "And TblAcumulado.IntContrato = IntContratoActual" & vbCrLf

			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Shared Sub DiasEmpleadosMes(ByVal CboEmpleado As HgiComboTabla, ByRef PdatMes As Short, ByRef PBytTipoSalario As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim Empleado As String
		Strsql = "Update TblAcumulado set IntDiasF = 30" & vbCrLf
		Strsql += "From TblAcumulado" & vbCrLf
		Strsql += "Inner Join TblEmpleados on TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Where StrEmpleado = StrEmpleado" & vbCrLf
		Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

		If PBytTipoSalario = 1 Then
			Strsql += "And StrTipoSalario = 'F'" & vbCrLf
		End If
		If PBytTipoSalario = 2 Then
			Strsql += "And StrTipoSalario = 'V'" & vbCrLf
		End If

		Strsql += "And IntContrato = IntContratoActual" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Dim PintDias As Short
		Dim PrdatFechaI As Date
		Dim PrdatFechaF As Date
		Dim FechaIngreso As Date

		PrdatFechaI = CDate(AgnoActual & "-" & PdatMes & "-01")
		PrdatFechaF = Cl_FuncionesFecha.UltimaFechaMes(PdatMes, True)

		Strsql = "SELECT StrEmpleado as Empleado,datFecIngreso as Fecha" & vbCrLf
		Strsql += "From TblEmpleadosContratos" & vbCrLf
		Strsql += "Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
		Strsql += "WHERE datFecIngreso >= '" & PrdatFechaI & "'" & vbCrLf
		Strsql += "And datFecIngreso <= '" & PrdatFechaF & "'" & vbCrLf
		Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

		If PBytTipoSalario = 1 Then
			Strsql += "And StrTipoSalario = 'F'" & vbCrLf
		End If

		If PBytTipoSalario = 2 Then
			Strsql += "And StrTipoSalario = 'V'" & vbCrLf
		End If

		Dt = Cmd.SelectSql(Strsql, obj_variables_globales)
		For j = 0 To Dt.Rows.Count - 1

			Empleado = Dt.Rows(j).Item("Empleado")

			If Empleado = "1069462326" Then
				Empleado = Empleado
			End If

			FechaIngreso = Dt.Rows(j).Item("Fecha")

			If FechaIngreso >= PrdatFechaI Then
				PrdatFechaI = FechaIngreso
				PrdatFechaF = DatFechaAF
			Else
				PrdatFechaF = Dt.Rows(j).Item("Fecha")
			End If

			'PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, System.DateTime.FromOADate(PrdatFechaF.ToOADate - 1), False)
			PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PrdatFechaF, 1)

			If PintDias <= 0 Then
				PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaF, PrdatFechaI, 1)
			End If

			'Si es febrero se agregan 2 dias ya que la cuenta es de 28
			If PrdatFechaI.Month = 2 And PrdatFechaF.Month = 2 Then
				PintDias += 2
			End If

			'PintDias = 30 - PintDias
			Strsql = "Update TblAcumulado set IntDiasF = " & PintDias & vbCrLf
			Strsql += "From TblAcumulado" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And IntContrato = IntContratoActual" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Next
		PrdatFechaI = CDate(AgnoActual & "-" & PdatMes & "-01")
		PrdatFechaF = Cl_FuncionesFecha.UltimaFechaMes(PdatMes, False, obj_variables_globales)

		Strsql = " SELECT StrEmpleado as Empleado,datFecRetiro as Fecha" & vbCrLf
		Strsql += "From TblEmpleadosContratos" & vbCrLf
		Strsql += "Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
		Strsql += "WHERE TblEmpleadosContratos.IntEstado = 0" & vbCrLf
		Strsql += "AND datFecRetiro >= '" & PrdatFechaI & "'" & vbCrLf
		Strsql += "And datFecRetiro <= '" & PrdatFechaF & "'" & vbCrLf
		If PBytTipoSalario = 1 Then
			Strsql += "And StrTipoSalario = 'F'" & vbCrLf
		End If
		If PBytTipoSalario = 2 Then
			Strsql += "And StrTipoSalario = 'V'" & vbCrLf
		End If

		Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			Empleado = Dt.Rows(j).Item("Empleado")
			PrdatFechaF = Dt.Rows(j).Item("Fecha")

			PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PrdatFechaF, 1)

			If PintDias <= 0 Then
				PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaF, PrdatFechaI, 1)
			End If
			If PintDias > 30 Then
				PintDias = 30
			End If

			Strsql = "Update TblAcumulado set IntDiasF = " & PintDias & vbCrLf
			Strsql += "From TblAcumulado" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And IntContrato = IntContratoActual" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		Next



		' INGRESOS Y RETIROS EN EL MES


		PrdatFechaI = CDate(AgnoActual & "-" & PdatMes & "-01")
		PrdatFechaF = Cl_FuncionesFecha.UltimaFechaMes(PdatMes, False, obj_variables_globales)

		Strsql = "SELECT StrIdEmpleado as Empleado,datFecIngreso as FechaIng,datFecRetiro as FechaRet" & vbCrLf
		Strsql += "From TblEmpleadosContratos" & vbCrLf
		Strsql += "Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado And TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
		Strsql += "WHERE TblEmpleadosContratos.IntEstado = 0" & vbCrLf
		Strsql += "And datFecIngreso >= '" & PrdatFechaI & "'" & vbCrLf
		Strsql += "And datFecIngreso <= '" & PrdatFechaF & "'" & vbCrLf
		Strsql += "AND datFecRetiro >= '" & PrdatFechaI & "'" & vbCrLf
		Strsql += "And datFecRetiro <= '" & PrdatFechaF & "'" & vbCrLf
		If PBytTipoSalario = 1 Then
			Strsql = Strsql & " And StrTipoSalario = 'F'"
		End If
		If PBytTipoSalario = 2 Then
			Strsql = Strsql & " And StrTipoSalario = 'V'"
		End If

		Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrEmpleado", obj_variables_globales)

		Dt = Cmd.SelectSql(Strsql)
		For j = 0 To Dt.Rows.Count - 1

			Empleado = Dt.Rows(j).Item("Empleado")
			If Empleado = "1039447221" Then
				Empleado = Empleado
			End If
			PrdatFechaI = Dt.Rows(j).Item("FechaIng")
			PrdatFechaF = Dt.Rows(j).Item("FechaRet")

			PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PrdatFechaF, 0)
			If PintDias <= 0 Then
				PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaF, PrdatFechaI, 1)
			End If
			If PintDias > 0 Then
				If PintDias > 30 Then
					PintDias = 30
				End If
			Else
				PintDias = 30 + PintDias + 1
			End If

			Strsql = "Update TblAcumulado set IntDiasF = " & PintDias & vbCrLf
			Strsql += "From TblAcumulado" & vbCrLf
			Strsql += "Inner Join TblEmpleados on TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE StrEmpleado = '" & Empleado & "'" & vbCrLf
			Strsql += "And IntContrato = IntContratoActual" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


		Next


	End Sub
	Public Shared Sub DiasEmpleados(ByVal CboEmpleado As HgiComboTabla, ByRef PDatFechaI As Date, ByRef PDatFechaF As Date, ByRef PbytFecIngreso As Byte, ByRef PBytTipoSalario As Integer, ByVal PAumenta As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim PrdatFechaI As Date
		'Dim PrDatFechaF As Date
		Dim PrDatFechaIng As Date
		Dim PintDias As Short
		'Dim PintMeses As Short
		Dim Empleado As String
		'Dim Msg As String
		Try


			Strsql = "Select StrIdEmpleado as Empleado" & vbCrLf
			Strsql += ",TblEmpleadosContratos.DatFecIngreso as FechaIngreso" & vbCrLf
			Strsql += "From TblEmpleados" & vbCrLf
			Strsql += "Inner Join TblEmpleadosContratos on TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += "Where StrIdEmpleado = StrIdEmpleado" & vbCrLf

			Strsql += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "StrIdEmpleado", obj_variables_globales)
			If PBytTipoSalario = 1 Then
				Strsql += " And StrTipoSalario = 'F'" & vbCrLf
			End If
			If PBytTipoSalario = 2 Then
				Strsql += " And StrTipoSalario = 'V'" & vbCrLf
			End If

			'msg = "Los Siguientes Cuentas no se han encontrado en el plan Contable y Tienen Cuentas de Detalle" & vbCrLf
			'msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, msg) = False Then
			'    Exit Sub
			'End If

			Dt = Cmd.SelectSql(Strsql)
			For j = 0 To Dt.Rows.Count - 1
				Try
					Empleado = Dt.Rows(j).Item("Empleado")
					If Empleado = "201451" Then
						Empleado = Empleado
					End If
					PrdatFechaI = PDatFechaI
					PrDatFechaIng = Dt.Rows(j).Item("FechaIngreso")
					If PrDatFechaIng > PrdatFechaI Then
						PrdatFechaI = PrDatFechaIng
					End If
					Try
						If PrdatFechaI > PDatFechaF Then
							Dim Msg As String
							Msg = "Empleado: " & Empleado & vbCrLf
							Msg += "Fecha Inicial: " & PrdatFechaI & vbCrLf
							Msg += "Fecha Final: " & PDatFechaF & vbCrLf
							Msg += "Validar Fechas (Ingreso)" & vbCrLf
							'Cl_FuncionesForms.MensajeAlertaOk(Msg)

						End If

						'PintMeses = Cl_FuncionesFecha.MesesEntreFechas(PrdatFechaI, PDatFechaF, True)
						'If PintMeses = 12 Then
						'	PintDias = 360
						'Else
						'	PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PDatFechaF, PAumenta)
						'                  End If
						PintDias = Cl_FuncionesFecha.DiasEntreFechasMes(PrdatFechaI, PDatFechaF, PAumenta)
						If Month(PDatFechaF) = 2 And Cl_FuncionesFecha.Dia(PDatFechaF) = 28 Then
							PintDias = PintDias + 2
						End If
					Catch ex As Exception
						PintDias = 0
					End Try

					Strsql = "Update TblAcumulado set IntDiasF = " & PintDias & vbCrLf
					Strsql += "From TblAcumulado" & vbCrLf
					Strsql += "Inner Join TblEmpleados on TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
					Strsql += "WHERE StrEmpleado = '" & Empleado & "'" & vbCrLf
					Strsql += "And IntContrato = IntContratoActual" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)

				End Try

			Next
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Shared Function GetLiquidacionGrupoMes(ByVal PStrEmpleado As String, ByRef PintAno As Short, ByRef PintMes As Short, ByRef PbytGrupo As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		GetLiquidacionGrupoMes = 0
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If
		Try


			Strsql = "SELECT Sum(TblLiquidacion.intValor) AS SumaDeintValor1" & vbCrLf
			'Strsql += "FROM TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)" & vbCrLf
			Strsql += "FROM TblLiquidacion "
			Strsql += "INNER JOIN TblCalendarioNom ON TblCalendarioNom.IntEmpresa=TblLiquidacion.IntEmpresa and TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
			Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto " & vbCrLf
			Strsql += "Where TblLiquidacion.IntEmpresa=" & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.StrEmpleado='" & PStrEmpleado & "'" & vbCrLf
			Strsql += "AND TblCalendarioNom.IntAno= " & PintAno & vbCrLf
			Strsql += "AND TblCalendarioNom.IntMes=" & PintMes & vbCrLf
			Strsql += "AND TblLiquidacion.StrConcepto In (select StridConcepto From TblConceptosNom Where IntGrupo =" & PbytGrupo & ")" & vbCrLf
			Dt = Cmd.SelectSql(Strsql)
			For j = 0 To Dt.Rows.Count - 1
				GetLiquidacionGrupoMes = Dt.Rows(j).Item(0)
			Next
		Catch ex As Exception
			GetLiquidacionGrupoMes = 0
		End Try
	End Function
	Public Shared Function GetLiquidacionGrupoRango(ByVal PStrEmpleado As String, ByRef PFechaI As Date, ByRef PFechaF As Date, ByRef PbytGrupo As Byte, ByVal PPromedio As Byte) As Double
		Dim Cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		Dim j As Integer
		Dim Strsql As String
		Dim AnoI As Integer
		Dim AnoF As Integer
		Dim MesI As Integer
		Dim MesF As Integer
		Dim Meses As Integer
		Meses = Cl_FuncionesFecha.MesesEntreFechas(PFechaI, PFechaF, True)

		GetLiquidacionGrupoRango = 0
		Try
			AnoI = PFechaI.Year
			AnoF = PFechaF.Year
			MesI = PFechaI.Month
			MesF = PFechaF.Month

			Strsql = "SELECT Sum(TblLiquidacion.intValor)" & vbCrLf
			Strsql += ",Count(TblLiquidacion.intValor) " & vbCrLf
			'Strsql += "FROM TblCalendarioNom INNER JOIN (TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StrIdConcepto = TblLiquidacion.StrConcepto) ON (TblCalendarioNom.IntPeriodo = TblLiquidacion.IntPeriodo) AND (TblCalendarioNom.IntAno = TblLiquidacion.IntAno)" & vbCrLf
			Strsql += "FROM TblLiquidacion "
			Strsql += "INNER JOIN TblCalendarioNom ON TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa and TblLiquidacion.IntAno = TblCalendarioNom.IntAno And TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
			Strsql += "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto " & vbCrLf
			Strsql += "Where TblLiquidacion.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.StrEmpleado='" & PStrEmpleado & "'" & vbCrLf
			If AnoI <> AnoF Then
				Strsql += "And ((TblCalendarioNom.IntAno = " & AnoI & vbCrLf
				Strsql += "And TblCalendarioNom.IntMes >= " & MesI & ")" & vbCrLf
				Strsql += "or (TblCalendarioNom.IntAno = " & AnoF & vbCrLf
				Strsql += "And TblCalendarioNom.IntMes <= " & MesF & "))" & vbCrLf
			Else

				Strsql += "And TblCalendarioNom.IntAno >= " & AnoI & vbCrLf
				Strsql += "And TblCalendarioNom.IntAno <= " & AnoF & vbCrLf
				Strsql += "And TblCalendarioNom.IntMes >= " & MesI & vbCrLf
				Strsql += "And TblCalendarioNom.IntMes <= " & MesF & vbCrLf
			End If
			'Strsql += "AND TblCalendarioNom.IntAno= " & PintAno & vbCrLf
			'Strsql += "AND TblCalendarioNom.IntMes=" & PintMes & vbCrLf
			Strsql += "AND TblLiquidacion.StrConcepto In (select StridConcepto From TblConceptosNom Where IntGrupo =" & PbytGrupo & ")" & vbCrLf
			Dt = Cmd.SelectSql(Strsql)
			For j = 0 To Dt.Rows.Count - 1
				If PPromedio = 1 Then
					Try
						GetLiquidacionGrupoRango = Dt.Rows(j).Item(0) / Meses
					Catch ex As Exception
						GetLiquidacionGrupoRango = 0
					End Try


				Else
					GetLiquidacionGrupoRango = Dt.Rows(j).Item(0)

				End If

			Next
		Catch ex As Exception
			GetLiquidacionGrupoRango = 0
		End Try
	End Function

	Public Shared Function RetencionFtePorcentaje(ByVal Pintvalor As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Strsql = "select IntPorcentaje" & vbCrLf
		Strsql += "From TblRetFuente" & vbCrLf
		Strsql += "Where IntValor1 <= " & Pintvalor & vbCrLf
		Strsql += "And IntValor2 >= " & Pintvalor & vbCrLf
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
	End Function
	Public Shared Function RetencionMinFte(ByVal Pintvalor As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Strsql = "select Top 1 IntRetencion" & vbCrLf
		Strsql += "From TblRetMinFuente" & vbCrLf
		Strsql += "Where IntBase <= " & Pintvalor & vbCrLf
		Strsql += "Order By IntBase Desc" & vbCrLf

		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
	End Function
	Public Shared Function ValidaNovedad(ByVal PstrEmpleado As String, ByRef PStrConcepto As String, ByRef PintAno As Short, ByRef PintPeriodo As Short, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Strsql As String
		Dim cmd As New Cl_EjecutarSQL
		Dim Dt As New DataTable
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		End If

		ValidaNovedad = False
		Strsql = "select *  from TblNovedadesP" & vbCrLf
		Strsql += "where IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & PintAno & vbCrLf
		Strsql += "And IntPeriodo = " & PintPeriodo & vbCrLf
		Strsql += "And StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
		Strsql += "And StrConcepto = '" & PStrConcepto & "'" & vbCrLf

		Dt = cmd.SelectSql(Strsql, obj_variables_globales)
		If Dt.Rows.Count > 0 Then
			ValidaNovedad = True

		End If
	End Function
	Public Shared Function RetencionFteUVTSuma(ByVal Pintvalor As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Strsql = "select IntUvtSuma" & vbCrLf
		Strsql += "From TblRetFuente" & vbCrLf
		Strsql += "where IntValor1 <= " & Pintvalor & vbCrLf
		Strsql += "And IntValor2 >= " & Pintvalor & vbCrLf
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)



	End Function
	Public Shared Function RetencionFteUVTResta(ByVal Pintvalor As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		Strsql = "select IntUvtResta" & vbCrLf
		Strsql += "From TblRetFuente " & vbCrLf
		Strsql += "where IntValor1 <= " & Pintvalor & vbCrLf
		Strsql += "And IntValor2 >= " & Pintvalor & vbCrLf
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)

	End Function

	Public Shared Function TurnoHorasBase(ByVal PintCodigo As Short, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim Strsql As String
		TurnoHorasBase = 0
		Strsql = "select IntHorasBase  from tblTurnos"
		Strsql = Strsql & " where IntIdturno = " & PintCodigo
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)

	End Function
	Public Shared Function GetTurnoCampoByte(ByVal PCodigo As Short, ByVal PCampo As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Byte
		Dim Strsql As String
		'Strsql = "select IntTrabajaFestivos  from tblTurnos"
		Strsql = "SELECT isnull(" & PCampo & ",0)" & vbCrLf
		Strsql += "from tblTurnos" & vbCrLf
		Strsql += "where IntIdturno = " & PCodigo & vbCrLf

		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Return 0
		End Try

	End Function

	Public Shared Function EmpresaConcepto(ByVal PintEmpresa As Short, ByRef PstrIdConcepto As String, ByRef PbytValida As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String
		Dim cmd As New Cl_EjecutarSQL
		'Validacion Happgi		
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim Dt As New DataTable
		Dim j As Long
		Dim a As String
		EmpresaConcepto = ""
		Strsql = "select StrCHoras" & PstrIdConcepto & "  from tblEmpresas "
		Strsql = Strsql & " where IntIdempresa = " & PintEmpresa
		Dt = cmd.SelectSql(Strsql, obj_variables_globales)
		For j = 0 To Dt.Rows.Count - 1
			If IsDBNull(Dt.Rows(j).Item(0)) Then
				EmpresaConcepto = ""
			Else
				EmpresaConcepto = Dt.Rows(j).Item(0)
			End If
		Next
		If PbytValida = 1 Then
			If ConceptoNombre(EmpresaConcepto, obj_variables_globales) = "" Then
				a = "Concepto No Esta Parametrizado" & vbCrLf & PstrIdConcepto
				Cl_FuncionesForms.MensajeCritico(a)
			End If

		End If

	End Function
	Public Shared Function ConceptoNombre(ByVal StrCodconcepto As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String
		Strsql = "select strdescripcion  from TblConceptosNom where Stridconcepto = '" & StrCodconcepto & "'"
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
	End Function

	Public Shared Sub ActualizaVacaciones(ByVal PStrEmpleado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim Strsql As String
		Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
		Dim j As Long
		Dim Empleado As String
		Dim Contrato As Integer
		Dim Periodo As Integer
		Try
			Strsql = "select StrEmpleado as Empleado" & vbCrLf
			Strsql += ",IntContrato as Contrato" & vbCrLf
			Strsql += ",IntPeriodo as Periodo" & vbCrLf
			Strsql += ",IntDiasCausados as Causados" & vbCrLf
			Strsql += ",IntDiasLiquidados as Liquidados" & vbCrLf
			Strsql += ",IntDiasPendientes as Pendientes" & vbCrLf
			Strsql += "From TblVacaciones  " & vbCrLf

			If PStrEmpleado <> "*" Then
				Strsql += "where  TblVacaciones.strEmpleado = '" & PStrEmpleado & "'" & vbCrLf
			End If

			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1", True, obj_variables_globales).Tables(0)

			For j = 0 To Lector.Rows.Count - 1

				Empleado = Lector.Rows(j).Item("Empleado")
				Contrato = Lector.Rows(j).Item("Contrato")
				Periodo = Lector.Rows(j).Item("Periodo")
				Lector.Rows(j).Item("Liquidados") = Cl_FuncionesBD.GetVacacionesDetLiquidadas(Empleado, Contrato, Periodo, obj_variables_globales)
				Lector.Rows(j).Item("Pendientes") = Lector.Rows(j).Item("Causados") - Lector.Rows(j).Item("Liquidados")
				Cmd.ActualizarDatosDataSet2("TB1", False, obj_variables_globales)

			Next
		Catch ex As Exception
			Throw ex
		End Try







	End Sub
	Public Shared Function EmpleadoContratoFechaIngreso(ByVal PstrEmpleado As String, ByRef PBytContrato As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Date
		Dim Strsql As String
		Dim Fecha As Date
		EmpleadoContratoFechaIngreso = System.DateTime.FromOADate(0)
		Strsql = "select DatFecingreso" & vbCrLf
		Strsql += "From tblempleadosContratos" & vbCrLf
		Strsql += "Where StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
		Strsql += "And intContrato = " & PBytContrato & vbCrLf
		Try
			Fecha = Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
			Return Fecha.Date
		Catch ex As Exception

		End Try

	End Function
	Public Function EmpleadoContratoFechaRetiro(ByVal PstrEmpleado As String, ByRef PBytContrato As Byte) As Date
		Dim Strsql As String
		EmpleadoContratoFechaRetiro = System.DateTime.FromOADate(0)
		Strsql = "select DatFecRetiro  from tblempleadosContratos "
		Strsql = Strsql & " where StrEmpleado = '" & PstrEmpleado & "'"
		Strsql = Strsql & " And intContrato = " & PBytContrato
		Return Cl_VariablesGlobales.RetornaSql(Strsql)
	End Function
	Public Shared Function EmpleadoContratoActual(ByVal StrCodEmpleado As String) As Byte
		Dim Strsql As String
		Strsql = "select IntContratoActual  "
		Strsql += "From tblempleados where StrIdEmpleado = '" & StrCodEmpleado & "'"
		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			Return 0
		End Try


	End Function
	Public Shared Function UltimoConsecutivoVacaciones(ByVal PStrEmpleado As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Integer
		Dim Strsql As String
		Strsql = "select max(IntPeriodo)  from tblVacaciones "
		Strsql = Strsql & " where StrEmpleado = '" & PStrEmpleado & "'"

		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception
			Return 0
		End Try


	End Function
	Public Shared Function ConsecutivoVacaciones(ByVal PStrEmpleado As String, ByRef PdatFecha As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Short
		Dim Strsql As String
		Strsql = "select IntPeriodo  from tblVacaciones "
		Strsql = Strsql & " where StrEmpleado = '" & PStrEmpleado & "'"
		Strsql = Strsql & " And DatFechaInicial = '" & PdatFecha & "'"
		Return Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
	End Function

	''' <summary>
	''' Valida si el empleado tiene variacion en los ultimos 3 meses
	''' </summary>
	''' <param name="PintAno"></param>
	''' <remarks></remarks>
	Public Shared Sub Salario3Meses(ByVal PintAno As Integer, ByVal PintMes As Integer)
		Dim Strsql As String
		Strsql = "SELECT StrEmpleado ,QryAcumulados.intano" & vbCrLf
		Strsql += ",sum(CASE intmes When " & PintMes - 2 & " THEN (IntValor1)  ELSE 0 END) AS '" & PintMes - 2 & "'" & vbCrLf
		Strsql += ",sum(CASE intmes When " & PintMes - 1 & " THEN (IntValor1)  ELSE 0 END) AS '" & PintMes - 1 & "'" & vbCrLf
		Strsql += ",sum(CASE intmes When " & PintMes & " THEN (IntValor1)  ELSE 0 END) AS '" & PintMes & "'" & vbCrLf
		Strsql += "FROM TblEmpleados INNER JOIN QryAcumulados ON TblEmpleados.StrIdEmpleado =  QryAcumulados.StrEmpleado" & vbCrLf
		Strsql += "Where IntAno >=" & PintAno & vbCrLf
		Strsql += "And IntAno <= " & PintAno & vbCrLf
		Strsql += "And IntMes > " & PintMes - 3 & " And IntMes <= " & PintMes & vbCrLf
		Strsql += "group by StrEmpleado,intano" & vbCrLf

		Cl_FuncionesBD.ActualizaConsulta("QryPrAno", Strsql)

		Strsql = "Update TblAcumulado" & vbCrLf
		Strsql += "Set intValor1 = QryPrAno.[" & PintMes & "]" & vbCrLf
		Strsql += "FROM QryPrAno " & vbCrLf
		Strsql += "INNER JOIN TblAcumulado ON QryPrAno.StrEmpleado = TblAcumulado.StrEmpleado" & vbCrLf
		Strsql += "INNER JOIN TblEmpleados ON QryPrAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Where (QryPrAno.[" & PintMes - 2 & "] + QryPrAno.[" & PintMes - 1 & "] + QryPrAno.[" & PintMes & "]) / 3 = QryPrAno.[" & PintMes & "]" & vbCrLf
		Strsql += "And TblEmpleados.StrTipoSalario = 'F'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)





	End Sub


	Public Sub New(PForma As Form)
		Forma = PForma
		Funciones = New Cl_Funciones(Forma)
		Versiones = New Cl_Versiones(Forma)

	End Sub
End Class
