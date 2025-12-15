Imports FworkHgi
Imports HGInetFormularios

Public Class Cl_GeneralContable
	Dim Forma As Form
	Dim Funciones As Cl_Funciones
	Dim Versiones As Cl_Versiones
	Public Sub EjecutarOpcion(ByVal popcion As String, ByVal FrmParent As Form)
		'Verificar sie le perfil y usuario tiene esta opción
		Dim opcion As Boolean = True ' variable para guardar si la opcion pasa o no
		Dim forma As Form = Nothing
		Dim formadesplegue As Integer = 0


		Try
			'Si tiene permisos pasa si no 
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, popcion) Then
				Select Case popcion
					Case "AComprobantes"
						forma = New FrmComprobantes
						'forma = New FrmAplicativos
					Case "APlanContable"
						forma = New FrmPlanContable(Cl_VariablesGlobales.ModoActual)
					Case "AActivos"
						forma = New FrmActivos

					Case "AGruposActivos"
						forma = New FrmGruposActivos
					Case "AGruposContables"
						forma = New FrmGruposContables
					Case "AActParametro1"
						forma = New FrmActParametro1
					Case "AUbicaciones"
						forma = New FrmUbicaciones

					Case "AUnidades"
						forma = New FrmUnidades

					Case "ATarifasIva"
						forma = New FrmTarifasIva

					Case "AClases"
						forma = New FrmClases

					Case "ATiposTercero"
						forma = New FrmTiposTercero

					Case "ATipos"
						forma = New FrmTipos

					Case "AFormaPago"
						forma = New FrmFormasdePago

					Case "AMonedas"
						forma = New FrmMonedas

					Case "ATerceros"
						forma = New FrmTerceros
					Case "ACiudades"
						forma = New FrmCiudades
					Case "AEmpresas"
						forma = New FrmEmpresas
					Case "AZonas"
						forma = New FrmZonas
					Case "AVendedores"
						forma = New FrmVendedores
					Case "ASucursales"
						forma = New FrmSucursales

					Case "ACCosto"
						forma = New FrmCentroCostos

					Case "ASubCCosto"
						forma = New FrmSubCentroCostos


					Case "ABodegas"
						forma = New FrmBodegas

					Case "AReteFte"
						forma = New FrmRteFte

					Case "AEntidadesFin"
						forma = New FrmEntFinancieras

					Case "ABancos"
						forma = New FrmBancos

					Case "ACalendario"
						forma = New FrmCalendarioAdm(Cl_VariablesGlobales.AgnoActual)


					Case "ATiposPago"
						'forma = New FrmTiposPago
					Case "AConceptosPago"
						forma = New FrmConceptosPago

					Case "ATransacciones"
						forma = New FrmTransacciones

					Case "AProductos"
						forma = New FrmProductos

					Case "MDocumentos"
						forma = New FrmConDocumentos


					Case "MDocConsulta"
						'[748410] Se agrega para evitar abrir varios formularios y evitar desbordamiento de memoria
						Dim frm As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(x) TypeOf x Is FrmDocumentosConsulta)
						If frm IsNot Nothing Then
							Cl_FuncionesForms.MensajeAdvierte("Ya tiene abierta la consulta de movimientos, para volverla generar debe cerrarla.")
							Return
						End If
						Cl_Funciones.IniciarBarrarProgreso("...Cargando Datos...", True, False)
						forma = New FrmDocumentosConsulta

					Case "MPresupuesto"
						forma = New FrmPresupuesto

					Case "MCertificados"
						forma = New FrmCertificados





					Case "PActMovimiento"
						Dim Proceso As New Cl_FuncionesContables(FrmPpalContable)
						Proceso.ActualizaMovimiento(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1, True)
						Exit Sub
					Case "PIndirectos"
						forma = New FrmPIndirectos
					Case "PDepreciacion"
						forma = New FrmPDepreciacion

					Case "PRetiroActivos"
						forma = New FrmPRetiroActivos
					Case "PDiferidos"
						forma = New FrmPDiferidos
					Case "PDistribucionCosto"
						forma = New FrmPDistribucion
					Case "PCierreAnual"
						forma = New FrmPCierreAnual
					Case "PCruce"
						forma = New FrmPCruce
					Case "PApertura"
						forma = New FrmPAperturaNIIF

					Case "PInstrumentosF"
						forma = New FrmPInstrumentosF

					Case "PAjusteSaldosAdm"
						forma = New FrmPAjusteSaldosAdm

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
						'CL_FuncionesContable.MostrarEmpresaYPeriodo()
						Versiones.MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)

					Case "HuParametros"
						forma = New FrmOpcionesEmpresa
					Case "HuParametrosAno"
						forma = New FrmOpcionesAno

					Case "HaFormatos"
						forma = New FrmFormatosNet

					Case "HaAuditoria"
						forma = New FrmAuditoria
					Case "HaCambioCC"
						forma = New FrmCambioClaveCompania
					Case "HuParametrosCia"
						forma = New FrmOpcionesCompania

					Case "HaConsultas"
						forma = New FrmConsultas

					Case "HaCopiasSeg"
						forma = New FrmCopiaSeguridad

					Case "HEImportar"
						forma = New FrmImpMvto
					Case "HInterfaz"
						forma = New FrmInterfaz
					Case "AInformes"
						forma = New FrmInformes
					Case "HEInterfazCloud"
						forma = New FrmIntefazCloud

					Case "HGGeneradorRep"
						forma = New FrmGeneradorRep
					Case "IMaestros"
						forma = New FrmIMaestros

					Case "IContables"
						forma = New FrmIContables
					Case "IAdministrativos"
						forma = New FrmIAdministrativos
					Case "ITributarios"
						forma = New FrmITributarios
					Case "IGenerador"
						forma = New FrmIGenerador
					Case "ISeguridad"
						forma = New FrmISeguridad


					Case "ICartera"
						'forma = New FrmICartera

					Case "IInventarios"
						'forma = New FrmIInventario
					Case "UMDefinicion"
						forma = New FrmUMMDefinicion
					Case "UMGeneracion"
						forma = New FrmUMMGeneracion

					Case "UGVisorContable"
						forma = New FrmGrafico(1)
					Case "UGConciliacionAdm"
						forma = New FrmConciliacionAdm
					Case "UFExcel"
						forma = New FrmExcel

					Case "UUGenerales"
						forma = New FrmUtilidades
					Case "UConsolidar"
						Dim Proceso As New CL_FuncionesContable
						Proceso.Consolidar(Cl_VariablesGlobales.FormaPpal, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
						Exit Sub
					Case "UCambioMvto"
						forma = New FrmCambioMvto
					Case "UIndicadores"
						forma = New FrmIndicadores
					Case "UMediciones"
						forma = New FrmMedicion
					Case "UCTransporteDatos"

						forma = New FrmTransporteDatosCon

					Case "UCActivarFormato"
						forma = New FrmActivar
					Case "UCUnirEmpresas"
						If Cl_VariablesGlobales.ModoControlSerial = 2 Then
							Cl_FuncionesForms.MensajeInforma("Esta funcionalidad no esta disponible en modo Cloud")
						Else
							forma = New FrmUnirEmpresas
						End If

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


					Case "BtnHgiAdmin"
						Cl_FuncionesArchivos.AbrirArchivo("hginetAdministrativo.EXE")

					Case "BtnHgiNomina"
						Cl_FuncionesArchivos.AbrirArchivo("HginetNomina.EXE")

					Case "SoporteRemoto"
						Process.Start("https://www.hgi.com.co/?page_id=2773")

					Case "BtnCambiarPeriodo"
						Try
							Cl_Funciones.CerrarFormularios()

						Catch ex As Exception

						End Try


						forma = New FrmCambioPeriodo

					Case "OpcGuardarPeriodo"

					Case "OpcConfiguracion"
						'forma = New FrmConfiguracionNom

					Case "AyudaGeneral", "OpcionAyuda"
						Cl_FuncionesArchivos.AbrirArchivoNavegador(My.Application.Info.DirectoryPath & "\ManualHgiCon.pdf", 1)

					Case "AAcercaDe"
						forma = New FrmAcercade
						formadesplegue = 1
					Case "AYoutube"
						Process.Start("https://www.youtube.com/channel/UCOfF3rSSqNnoiZOtIWOJKPQ")
					Case "PHInmuebles"
						forma = New FrmInmuebles
					Case "PHHorarios"
						'forma = New FrmAperturaLocales
					Case "PHFacturacion"
						'forma = New FrmPhPFacturacion
					Case "PHNovedades"
						'forma = New FrmPhNovedades
					Case "IPH"
						'forma = New FrmIPH

					Case "PHDocumentos"
						'forma = New FrmUPDocumentos
					Case "UCBExtracto"
						forma = New FrmExtractos
					Case "UCBConciliacion"
						forma = New FrmConciliacionB(2)
					Case "USRegistroCaso"
						'forma = New FrmCaso
					Case "USConsultaCaso"
						'forma = New FrmConsultaCaso
					Case "USAgenda"
						'forma = New FrmAgenda
					Case "ICRM"
						'forma = New FrmICrm
					Case "USContratos"
						'forma = New FrmContratos

					Case "UFVOportunidades"
						forma = New FrmOportunidades
					Case "UFVEstadisticas"
						'forma = New FrmGraficos
					Case "UProgramacion"
						'forma = New FrmProgramacion

					Case "PCartera"

					Case "PInventario"

						Exit Sub
					Case "UTPagos"
						'  forma = New FrmPagosE
					Case "LblPeriodo"
						forma = Nothing
					Case "BtnSalir"
						forma = Nothing
					Case "Email"
						Process.Start("mailto:soporte@hgi.com.co?subject=asunto")

					Case "Pagina"

						Process.Start("https://www.hgi.com.co")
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
				'Cl_FuncionesForms.MensajeCritico("No tiene permisos necesarios para esta opción")
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message.ToString)
		End Try
	End Sub

	Public Sub New(PForma As Form)
		Forma = PForma
		Funciones = New Cl_Funciones(Forma)
		Versiones = New Cl_Versiones(Forma)

	End Sub
End Class
