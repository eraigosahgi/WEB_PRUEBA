Imports FworkHgi
Imports HGInetFormularios
Imports HGIFe
Public Class Cl_GeneralAdministrativo
	Dim Forma As Form

	Dim Funciones As Cl_Funciones
	Dim Versiones As Cl_Versiones
	''' <summary>
	''' Ejecuta las opciones de Administrativo
	''' </summary>
	''' <param name="popcion"></param>
	''' <param name="FrmParent"></param>
	''' <remarks></remarks>
	Public Sub EjecutarOpcion(ByVal Popcion As String, ByVal FrmParent As Form)
		'Verificar sie le perfil y usuario tiene esta opción
		Dim Opcion As Boolean = True ' variable para guardar si la opcion pasa o no
		Dim Forma As Form = Nothing
		Dim Formadesplegue As Integer = 0


		Try
			'Si tiene permisos pasa si no 
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, Popcion) Then
				Select Case Popcion
					Case "AActividadEco"
						Forma = New FrmActividadEco
					Case "ABarrios"
						Forma = New FrmBarrios
					Case "ABancos"
						Forma = New FrmBancos
					Case "ACCosto"
						Forma = New FrmCentroCostos
					Case "AClases"
						Forma = New FrmClases
					Case "AClasesDoc"
						Forma = New FrmClasesDoc

					Case "ALineas"
						Forma = New FrmLineas
					Case "AGrupos"
						Forma = New FrmGrupos

					Case "AImpuesto1"
						Forma = New FrmImpuesto1

					Case "ANiveles"
						Forma = New FrmNivelEvento

					Case "ACrmParametro1"
						Forma = New FrmCrmParametro1

					Case "ACrmParametro2"
						Forma = New FrmCrmParametro2

					Case "ACrmParametro3"
						Forma = New FrmCrmParametro3
					Case "ACrmParametro4"
						Forma = New FrmCrmParametro4
					Case "ACrmDescuentos"
						Forma = New FrmDescuentos

					Case "AProductos"
						Forma = New FrmProductos
					Case "AEnsamble"
						Forma = New FrmEnsamble
					Case "AUnidades"
						Forma = New FrmUnidades
					Case "ACategorias"
						Forma = New FrmCategorias
					Case "ACaracteristicasLinea"
						Forma = New FrmCaracteristicasLinea
					Case "ACaracteristica"
						Forma = New FrmCaracteristicas
					Case "AEstaciones"
						Forma = New FrmEstaciones
					Case "AEstablecimientos"
						Forma = New FrmEstablecimientos
					Case "AResultados"
						Forma = New FrmResultados
					Case "AMarcasRef"
						Forma = New FrmReferenciasMarca
					Case "AOportunidadEdades"
						Forma = New FrmOportunidadEdades
					Case "AOportunidadPresupuesto"
						Forma = New FrmOportunidadPresupuesto
					Case "ALineasRef"
						Forma = New FrmReferenciasLinea
					Case "ACampanias"
						Forma = New FrmCorreosCampanias
					Case "ACampaniasSms"
						Forma = New FrmSMSCampanias
					Case "CrmPrioridades"
						Forma = New FrmPrioridadEvento
					Case "ATarifasIva"
						Forma = New FrmTarifasIva

					Case "ATerParametro1"
						Forma = New FrmTerParametro(1)
					Case "ATerParametro2"
						Forma = New FrmTerParametro(2)
					Case "ATerParametro3"
						Forma = New FrmTerParametro(3)
					Case "ATerParametro4"
						Forma = New FrmTerParametro(4)
					Case "ATerParametro5"
						Forma = New FrmTerParametro(5)

					Case "ACategoriasPuntos"
						Forma = New FrmCategoriaPuntos

					Case "AParentesco"
						Forma = New FrmParentesco

					Case "AProdParametro1"
						Forma = New FrmProdParametro1

					Case "AProdParametro2"
						Forma = New FrmProdParametro2

					Case "AProdParametro3"
						Forma = New FrmProdParametro3

					Case "AProdParametro4"
						Forma = New FrmProdParametro4

					Case "AProdParametro5"
						Forma = New FrmProdParametro5

					Case "AProdParametro6"
						Forma = New FrmProdParametro6


					Case "AFormaPago"
						Forma = New FrmFormasdePago

					Case "AMonedas"
						Forma = New FrmMonedas
					Case "ACambioMonedas"
						Forma = New FrmCambioMonedas

					Case "ATerceros"
						Forma = New FrmTerceros
					Case "ACompradores"
						Forma = New FrmCompradores
					Case "ACiudades"
						Forma = New FrmCiudades

					Case "AEmpresas"
						Forma = New FrmEmpresas

					Case "AZonas"
						Forma = New FrmZonas
					Case "ADocParametro1"
						Forma = New FrmDocParametro1
					Case "AVendedores"
						Forma = New FrmVendedores
					Case "ACargos"
						Forma = New FrmCargos

					Case "ASubCCostos"
						Forma = New FrmSubCentroCostos

					Case "ASucursales"
						Forma = New FrmSucursales
					Case "ASubCCosto"
						Forma = New FrmSubCentroCostos
					Case "ATarifasCree"
						Forma = New FrmTarifasCree

					Case "ABodegas"
						Forma = New FrmBodegas

					Case "AUbicaciones"
						Forma = New FrmUbicaciones
					Case "AReteFte"
						Forma = New FrmRteFte

					Case "AEntidadesFin"
						Forma = New FrmEntFinancieras



					Case "ASectores"
						Forma = New FrmSectores

					Case "ACalendario"
						Forma = New FrmCalendarioAdm(Cl_VariablesGlobales.AgnoActual)


					Case "AConceptosPago"
						Forma = New FrmConceptosPago
					Case "AColores"
						Forma = New FrmColores

					Case "ATipos"
						Forma = New FrmTipos
					Case "ATiposCartera"
						Forma = New FrmTiposCartera


					Case "ATiposDoc"
						Forma = New FrmTiposDoc
					Case "ATiposPago"
						'forma = New FrmTiposPago




					Case "ATiposTercero"
						Forma = New FrmTiposTercero



					Case "ATransacciones"
						Forma = New FrmTransacciones
					Case "ATallas"
						Forma = New FrmTallas

						'
						'Movimiento
						'
					Case "MDocumentos"
						Forma = New FrmDocumentos

					Case "MPagos"
						Forma = New FrmPagos(0, "0", 0)

					Case "MCausaciones"
						Forma = New FrmCausaciones

					Case "MconsultaProducto"
						Forma = New FrmConsultaProducto
						Cl_VariablesGlobales.FormaModal = Forma
						Formadesplegue = 1

					Case "MProduccion"
						Forma = New FrmProduccion
						'
						'WMS
						'
					Case "WGestionDoc"
						Forma = New FrmOrdenCompra(0)

					Case "WOrdenCompra"
						Forma = New FrmOrdenCompra(1)

					Case "WRececpcion"
						Forma = New FrmRecepcion

					Case "WPedidos"
						Forma = New FrmOrdenCompra(2)

					Case "WPicking"
						Forma = New FrmPicking

						'
						'FacturaE
						'
					Case "MFacturaE"
						Dim ruta As Boolean = False
						Forma = New FrmFacturaE(ruta)
						If ruta = False Then
							Exit Sub
						End If
					Case "MAutorizaRecepcion"
						Forma = New FrmAutorizar
					Case "MAdquiriente"
						Forma = New FrmAdquiriente()

					Case "MFacturaEPagos"
						Forma = New FrmFactuaEPagos()
					Case "MTomaFisica"
						Forma = New FrmTomaFisica

					Case "MTomaFisicaFecha"
						Forma = New FrmTomaFisicaFecha

					Case "MUbicacionLote"
						Forma = New FrmUbicacionLote

					Case "MValorNetoR"
						Forma = New FrmValorNetoR

					Case "MPresupuesto"
						Forma = New FrmPresupuestoVentas

					Case "MPresupuestoCon"
						Forma = New FrmPresupuestoContable

					Case "MDeterioroCartera"
						Forma = New FrmDeterioroCartera
						'
						'Herramientas
						'
					Case "HUsuarios"
						Forma = New FrmUsuarios
					Case "HPermisosUsuario"
						Forma = New FrmPermisosXUsuario
					Case "HCambioClave"
						Forma = New FrmCambioClave

					Case "HPerfiles"
						Forma = New FrmPerfiles
					Case "HPermisosPerfil"
						Forma = New FrmPermisosXPerfil
					Case "HUsuariosPerfil"
						Forma = New FrmUsuariosXPerfil

					Case "HCambioPeriodo"
						Forma = New FrmCambioPeriodo(True)

					Case "HuCerrado"
						Funciones.SetEstadoPeriodo()
						'CL_FuncionesAdmin.MostrarEmpresaYPeriodo()
						Versiones.MostrarEmpresayPeriodo1(Cl_VariablesGlobales.FormaPpal)
					Case "HuParametrosCia"
						Forma = New FrmOpcionesCompania
					Case "HuParametros"
						Forma = New FrmOpcionesEmpresa
					Case "HuParametrosAno"
						Forma = New FrmOpcionesAno
					Case "HuParametrosCron"
						Forma = New FrmOpcionesCron


					Case "HaFormatos"
						Forma = New FrmFormatosNet

					Case "HaAuditoria"
						Forma = New FrmAuditoria

					Case "HACAMBIOCC"
						Forma = New FrmCambioClaveCompania
					Case "HaConsultas"
						Forma = New FrmConsultas
					Case "HaCopiasSeg"
						Forma = New FrmCopiaSeguridad
					Case "HIContabilidad"
						Forma = New FrmInterfazCon
					Case "HIMovimiento"
						Dim frm As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(x) TypeOf x Is FrmExportarMvto)
						If frm IsNot Nothing Then
							frm.Focus()
							Return
						End If
						Forma = New FrmExportarMvto
						'Forma = New FrmImpoExpo

					Case "HInterfaz"
						Forma = New FrmInterfaz
					Case "IMaestros"
						Forma = New FrmIMaestros
					Case "IDocumentos"
						Forma = New FrmIDocumentos
					Case "ICartera"
						Forma = New FrmICartera
					Case "IInventarios"
						Forma = New FrmIInventario
					Case "IPedidos"
						Forma = New FrmIPedidos
					Case "ITesoreria"
						Forma = New FrmITesoreria
					Case "IProduccion"
						Forma = New FrmIProduccion
					Case "IReporteDocumento"
						Forma = New FrmIReporteDocumentos
					Case "IComisiones"
						Forma = New FrmIComisiones
					Case "ICostos"
						Forma = New FrmICostos
					Case "IPresupuesto"
						Forma = New FrmIGenerador
					Case "ICRM"
						Forma = New FrmICrm
					Case "ITelefonia"
						Forma = New FrmITelefonia
					Case "IMensajeria"
						Forma = New FrmIMensajeria


					Case "IGenerales"
						Forma = New FrmIGenerales
					Case "IFormatos"
						Forma = New FrmIFormatos
					Case "ISeguridad"
						Forma = New FrmISeguridad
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


					Case "BtnHgiContable"
						Cl_FuncionesArchivos.AbrirArchivo("hginetcontable.EXE")

					Case "BtnHgiNomina"
						Cl_FuncionesArchivos.AbrirArchivo("HginetNomina.EXE")

					Case "SoporteRemoto"
						Process.Start("https://www.hgi.com.co/?page_id=2773")

					Case "BtnCambiarPeriodo"
						'Se valida si el formulario de documentos esta activo para  no permitir que se cambie de periodo
						Dim frm As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(x) TypeOf x Is FrmDocumentos)
						If frm IsNot Nothing Then
							Cl_FuncionesForms.MensajeInforma("El formulario de documentos esta activo, cierre el formulario e intente nuevamente ")
							Return
						Else
							'se valida si el formulario de pagos esta activo para que no se cambie de periodo
							Dim frm2 As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(x) TypeOf x Is FrmPagos)
							If frm2 IsNot Nothing Then
								Cl_FuncionesForms.MensajeInforma("El formulario de Pagos esta activo, cierre el formulario e intente nuevamente ")
								Return
							Else
								'se valida si el formulario de causacionesesta activo para que no se cambie de periodo
								Dim frm3 As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(x) TypeOf x Is FrmCausaciones)
								If frm3 IsNot Nothing Then
									Cl_FuncionesForms.MensajeInforma("El formulario de Causación esta activo, cierre el formulario e intente nuevamente")
									Return
								Else
									'se valida si el formulario de FacturaE esta activo para que no se cambie de periodo
									Dim frm4 As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(x) TypeOf x Is FrmFacturaE)
									If frm4 IsNot Nothing Then
										Cl_FuncionesForms.MensajeInforma("El formulario de FacturaE esta activo, cierre el formulario e intente nuevamente")
										Return
									Else
										Forma = New FrmCambioPeriodo
									End If
								End If

							End If

						End If
					Case "BtnLogueo"
						Forma = New FrmLogueo

					Case "OpcGuardarPeriodo"

					Case "OpcConfiguracion"
						'forma = New FrmConfiguracionNom

					Case "AyudaGeneral", "OpcionAyuda"

						Cl_FuncionesArchivos.AbrirArchivoNavegador(My.Application.Info.DirectoryPath & "\ManualHgiAdm.pdf", 1)


					Case "AAcercaDe"
						Forma = New FrmAcercade
						Formadesplegue = 1
					Case "AYoutube"
						Process.Start("https://www.youtube.com/channel/UCOfF3rSSqNnoiZOtIWOJKPQ")
					Case "PHInmuebles"
						Forma = New FrmInmuebles
					Case "PHHorarios"
						Forma = New FrmAperturaLocales
					Case "PHFacturacion"
						Forma = New FrmPhPFacturacion
					Case "PHNovedades"
						Forma = New FrmPhNovedades
					Case "PHAsamblea"
						Forma = New FrmPhAsamblea
					Case "PHQuorum"
						Formadesplegue = 0
						Forma = New FrmPhQuorum
					Case "PHVotaciones"
						Forma = New FrmPhVotaciones

					Case "IPH"
						Forma = New FrmIPh

					Case "PHDocumentos"
						Forma = New FrmUGenDocumentos

					Case "UCBExtracto"
						Forma = New FrmExtractos
					Case "UCBConciliacion"
						Forma = New FrmConciliacionB(1)
					Case "USRegistroCaso"
						Forma = New FrmCaso
					Case "USConsultaCaso"
						Forma = New FrmConsultaCaso1
					Case "USAgenda"
						Forma = New FrmAgenda
					Case "CrmAreas"
						Forma = New FrmAreas
					Case "CrmTipoEvento"
						Forma = New FrmTiposEvento
					Case "CrmActividades"
						Forma = New FrmActividades

					Case "CrmDiagnostico"
						Forma = New FrmDiagnosticos

					Case "CrmEstados"
						Forma = New FrmEstadosEvento

					Case "CrmReferencia"
						Forma = New FrmReferencias

					Case "CrmCausas"
						Forma = New FrmCausasEvento
					Case "AVersiones"
						Forma = New FrmVersiones
					Case "ACompetidores"
						Forma = New FrmCompetidores
					Case "AFuentes"
						Forma = New FrmFuentes


					Case "USContratos"
						Forma = New FrmContratos
						'                        Forma = New FrmLlamadas
					Case "USCDR"
						Forma = New FrmLlamadas

					Case "USGant"
						'Forma = New aca va el nombre del formulario
						Forma = New FrmGantt
					Case "CGCOportunidades"
						Forma = New FrmOportunidades
					Case "CGCGestionTerceros"
						Forma = New FrmGestionTerceros
					Case "CGCEncuestas"
						Forma = New FrmEncuestas
					Case "CGPuntos"
						Forma = New FrmPuntos
					Case "CGOfertas"
						Forma = New FrmOfertas
					Case "UFVisorGerencial"
						Forma = New FrmGrafico(0)
					Case "UFExcel"
						Forma = New FrmExcel
					Case "BCorreos"
						Forma = New FrmEnvioCorreos
					Case "BSms"
						Forma = New FrmEnvioSms
					Case "UProgramacion"
						Forma = New FrmProgramacion
					Case "PCartera"
						Dim Proceso As New Cl_FuncionesBD(Forma)
						Proceso.GeneraCartera(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, True)
						Exit Sub
					Case "Pinventario2"
						Exit Sub
					Case "PInventario"
						Dim Proceso As New CL_FuncionesInv()
						Proceso.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 1, 0, Date.Now.Date, "0", 0, 0, True)
						Proceso = Nothing
						Exit Sub
					Case "PSaldoInicialInv"
						Dim Proceso As New CL_FuncionesInv()
						Proceso.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 1, 1, 0, Date.Now.Date, "0", 0, 0, True)


						'Proceso.CargaSaldoAnteriorInventarioPeriodo(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", True)
						Proceso = Nothing
						Exit Sub
					Case "PPedidos"
						Dim Proceso As New Cl_FuncionesBD(Forma)
						Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, True)
						Exit Sub

					Case "PPuntos"
						Dim Proceso As New Cl_FuncionesBD(Forma)
						Cl_FuncionesBD.GeneraPuntos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True)
						Exit Sub

					Case "UTPagos"
						Forma = New FrmPagosE(1)
					Case "URecaudoEmpresarial"
						Forma = New FrmRecaudoEmpresarial
					Case "UProgramacionPagos"
						Forma = New FrmProgramacionPagos
					Case "UHRegistro"
						Forma = New FrmAplicativos
					Case "UHInformes"
						Forma = New FrmIHgi
					Case "UUGenerales"
						Forma = New FrmUtilidades
					Case "UCambioMvto"
						Forma = New FrmCambioMvto
					Case "UTransporteDatos"
						Forma = New FrmTransporteDatos
					Case "UActivaDocumentos"
						Forma = New FrmActivarDocumentos
					Case "UAsingnarPreciosVenta"
						Forma = New FrmAsignarPrecioVenta
					Case "UGestionDocumental"
						Forma = New FrmGestionDocumental
					Case "UPedidos"
						Forma = New FrmGeneraNovedades
					Case "UAdmonTurno"
						Dim ValidaCaja As Boolean
						Dim Caja As String = ""
						Dim Usuario As String = ""
						Dim Turno As Integer
						ValidaCaja = Cl_FuncionesForms.SelCaja(Caja, Usuario, Turno)
						If ValidaCaja Then
							Forma = New FrmCambioTurno(Caja, Usuario, Turno)
						End If


						'Forma = New FrmSeleccionarCaja(2)
						'Formadesplegue = 1
					Case "URangoIntereses"
						Forma = New FrmRangosIntereses

					Case "UMovCaja"
						'If CL_FuncionesPos.TieneCajasRelacionadas Then
						Forma = New FrmMovCajas
						'End If
					Case "UDecreto551"
						Forma = New FrmIDecreto551
					Case "UImpresionLote"
						Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
						Forma = New FrmImpLote("IMPRESION POR LOTE", True, False, "", False, "", 0, 0, False, 1, 0, 1, False, Cl_VariablesGlobales.RutaDocumentos, False, "", False, "", 1)
						Forma.ControlBox = True
						Forma.Text = "Impresion por Lote"

					Case "UActualizaVendedor"
						Forma = New FrmCambiarVendedor
					Case "UIEdi"
						Forma = New FrmEdi
					Case "UIWap"
						Forma = New FrmWap
					Case "UICartera"
						Forma = New FrmEnvioCartera
					Case "UCMIndicadores"
						Forma = New FrmIndicadores
					Case "UCMMedicion"
						Forma = New FrmMedicion
					Case "UCMAnalisis"
						Forma = New FrmGrafico(1)
					Case "AAcciones"
						Forma = New FrmAcciones


					Case "LblPeriodo", "Maestros", "AParametrosProd", "AParametrosTer"
						Forma = Nothing
					Case "TxtUsuariosCon"
						Cl_Versiones.ActulizaPantalla()
					Case "TxtUsuarioActivo"
						Forma = New FrmLogueo
					Case "BtnSalir"

					Case "Email"
						Process.Start("mailto:soporte@hgi.com.co?subject=asunto")

					Case "Pagina"

						Process.Start("https://www.hgi.com.co")

					Case Else
						Popcion = Popcion
						Forma = Nothing
				End Select
				Try
					Forma.Tag = Popcion
					'Dim Barra As New HgiNavegar
					'If Cl_Versiones.ActivarOperacionesBarra(Barra, popcion) = True Then



					If Formadesplegue = 1 Then
						Formadesplegue = 0
						Forma.ShowDialog()
					Else
						Forma.MdiParent = FrmParent
						Forma.Show()
						'Forma.MdiParent = Cl_VariablesGlobales.FormaPpal


						'Forma.Show(CType(Cl_VariablesGlobales.FormaPpal, System.Windows.Forms.IWin32Window))


					End If
					'End If
				Catch ex As Exception
					'Cl_Funciones.DesplegarError(ex)
				End Try
			Else
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Public Sub New(PForma As Form)
		Forma = PForma
		Funciones = New Cl_Funciones(Forma)
		Versiones = New Cl_Versiones(Forma)
	End Sub
End Class
