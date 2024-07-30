Imports FworkHgi
Imports HGInetFormularios
Imports HgiNetAdministrativo
Imports HGIFe
Public Class Cl_GeneralPos
    Dim Forma As Form
    Dim Funciones As Cl_Funciones
    Dim FuncionesPos As CL_FuncionesPOS
    Dim Versiones As Cl_Versiones
    ''' <summary>
    ''' Ejecuta las opciones de Administrativo
    ''' </summary>
    ''' <param name="popcion"></param>
    ''' <param name="FrmParent"></param>
    ''' <remarks></remarks>
    Public Sub EjecutarOpcion(ByVal Popcion As String, ByVal FrmParent As Form)
        'Verificar sie le perfil y usuario tiene esta opción
        Dim opcion As Boolean = True ' variable para guardar si la opcion pasa o no
        Dim forma As Form = Nothing
        Dim formadesplegue As Integer = 0

        Try
            'Si tiene permisos pasa si no 
            If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, Popcion) Then
                Select Case Popcion

                    Case "AActividadEco"
                        forma = New FrmActividadEco
                    Case "ADenominaciones"
                        forma = New FrmDenominaciones
                    Case "ALineas"
                        forma = New FrmLineas

                    Case "AGrupos"
                        forma = New FrmGrupos

                    Case "AUnidades"
                        forma = New FrmUnidades
                    Case "AEnsamble"
                        forma = New FrmEnsamble

                    Case "ATarifasIva"
                        forma = New FrmTarifasIva

                    Case "AEstaciones"
                        forma = New FrmEstaciones
                    Case "AEstablecimientos"
                        forma = New FrmEstablecimientos
                    Case "AClases"
                        forma = New FrmClases

                    Case "AColores"
                        forma = New FrmColores

                    Case "AClasesDoc"
                        forma = New FrmClasesDoc
                    Case "AImpuesto1"
                        forma = New FrmImpuesto1

                    Case "ATallas"
                        forma = New FrmTallas

                    Case "ATarifasCree"
                        forma = New FrmTarifasCree
                    Case "ATiposTercero"
                        forma = New FrmTiposTercero

                    Case "ATipos"
                        forma = New FrmTipos
                    Case "ATiposDoc"
                        forma = New FrmTiposDoc

                    Case "AFormaPago"
                        forma = New FrmFormasdePago

                    Case "AMonedas"
                        forma = New FrmMonedas

                    Case "ATerceros"
                        forma = New FrmTerceros

                    Case "ATerParametro1"
                        forma = New FrmTerParametro(1)

                    Case "ACiudades"
                        forma = New FrmCiudades

                    Case "AEmpresas"
                        forma = New FrmEmpresas

                    Case "AProdParametro1"
                        forma = New FrmProdParametro1
                    Case "AProdParametro2"
                        forma = New FrmProdParametro2

                    Case "AProdParametro3"
                        forma = New FrmProdParametro3

                    Case "APosParametro1"
                        forma = New FrmPosParametro(1)
                    Case "APosParametro2"
                        forma = New FrmPosParametro(2)

                    Case "AZonas"
                        forma = New FrmZonas
                    Case "ADocParametro1"
                        forma = New FrmDocParametro1
                    Case "AVendedores"
                        'forma = New FrmPagoDoc
                        forma = New FrmVendedores
                    Case "ASubCCostos"
                        forma = New FrmSubCentroCostos

                    Case "ASucursales"
                        forma = New FrmSucursales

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

                    Case "ACajas"
                        forma = New FrmCajas

                        'Movimientos

                    Case "MMovCaja"
                        If FuncionesPos.TieneCajasRelacionadas1 Then
                            forma = New FrmMovCajas
                        End If
                    Case "MPtoVenta"
                        'forma = New FrmSeleccionarCaja1(1)

                        If Cl_VariablesGlobales.Usuario.UsuarioIni <> "" Then
                            Cl_FuncionesForms.MensajeCritico("No se puede realizar esta acción debido a que otro usuario se encuentra activo en su sesión." & vbCrLf & vbCrLf & "USUARIO: " & Cl_VariablesGlobales.Usuario.Usuario.ToUpper & vbCrLf & vbCrLf & "Finalice el proceso que está realizando o cierre la sesión de dicho usuario.")
                            Exit Sub
                        End If

                        Dim ValidaCaja As Boolean
                        Dim Caja As String = ""
                        Dim Usuario As String = ""
                        Dim Turno As Integer
                        Dim Tr As String = ""
                        ValidaCaja = Cl_FuncionesForms.SelCaja(Caja, Usuario, Turno, Tr)
                        If ValidaCaja Then
                            'forma = New FrmCambioTurno(Caja, Usuario, Turno)
                            forma = New FrmDocumentosPos(Caja, Turno, Tr)
                            Cl_VariablesGlobales.FormaModal = forma
                            'formadesplegue = 1

                        End If
                    Case "MPtoVentaTactil"
                        Dim ValidaCaja As Boolean
                        Dim Caja As String = String.Empty
                        Dim Usuario As String = String.Empty
                        Dim Establecimiento As String = String.Empty
                        Dim Turno As Integer
                        Dim Transaccion As String = String.Empty
                        ValidaCaja = Cl_FuncionesForms.SelCaja(Caja, Usuario, Turno, Transaccion, Establecimiento)
                        If ValidaCaja Then
                            If Cl_VariablesGlobales.ManejoMesas Then
                                forma = New FrmMostrarMesas(Caja, Turno, Transaccion, Establecimiento, Usuario)
                            Else
                                forma = New FrmDocPosTatil(Caja, Turno)
                            End If
                            'Cl_VariablesGlobales.FormaModal = forma
                            'formadesplegue = 1
                        End If

                    Case "MDocumentos"
                        forma = New FrmDocumentos
                    Case "MPagos"
                        forma = New FrmPagos(0, "0", 0)
                    Case "MTomaFisica"
                        forma = New FrmTomaFisica
                    Case "MTomaFisicaFecha"
                        forma = New FrmTomaFisicaFecha
                    Case "MconsultaProducto"
                        forma = New FrmConsultaProducto
                        Cl_VariablesGlobales.FormaModal = forma
                        'formadesplegue = 1

                    Case "MFacturaE"
                        Dim ruta As Boolean = False
                        forma = New FrmFacturaE(ruta)
                        If ruta = False Then
                            Exit Sub
                        End If
                    Case "MAutorizaRecepcion"
                        forma = New FrmAutorizar
                    Case "MAdquiriente"
                        forma = New FrmAdquiriente()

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
                        'CL_FuncionesPos.MostrarEmpresaYPeriodo()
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
                    Case "HACAMBIOCC"
                        forma = New FrmCambioClaveCompania
                    Case "HIContabilidad"
                        forma = New FrmInterfazCon
                    Case "HInterfaz"
                        forma = New FrmInterfaz
                    Case "HIMovimiento"
                        forma = New FrmExportarMvto
                    Case "HaConsultas"
                        forma = New FrmConsultas
                    Case "HaCopiasSeg"
                        forma = New FrmCopiaSeguridad
                    Case "HaDisenoLocal"
                        Dim StrEstablecimiento As String = ""

                        Cl_FuncionesForms.CargarTabla("TblEstablecimiento", StrEstablecimiento, "CARGAR ESTABLECIMIENTOS")
                        If StrEstablecimiento = "" Then
                            Exit Sub
                        End If
                        forma = New FrmDisenoLocal1(StrEstablecimiento)
                        'Cl_VariablesGlobales.FormaModal = forma
                        'formadesplegue = 1

                    Case "IMaestros"
                        forma = New FrmIMaestros
                    Case "IDocumentos"
                        forma = New FrmIDocumentos
                    Case "IPtoVenta"
                        forma = New FrmIPtoVenta
                    Case "IInventarios"
                        forma = New FrmIInventario
                    Case "ICartera"
                        forma = New FrmICartera
                    Case "ICostos"
                        forma = New FrmICostos
                    Case "ISeguridad"
                        forma = New FrmISeguridad
                    Case "IReporteDocumento"
                        Forma = New FrmIReporteDocumentos

                    Case "OpcIE"
                        Cl_FuncionesArchivos.AbrirArchivoNavegador("http://www.hgi.com.co", 0)

                    Case "UGVisor"
                        forma = New FrmGrafico(0)
                    Case "UTransporteDatos"
                        forma = New FrmTransporteDatos
                    Case "UActivaDocumentos"
                        forma = New FrmActivarDocumentos
                    Case "UGenerales"
                        forma = New FrmUtilidades

                    Case "UAsingnarPreciosVenta"
                        forma = New FrmAsignarPrecioVenta

                    Case "UPuntos"
                        forma = New FrmPuntos

                    Case "UOfertas"
                        forma = New FrmOfertas

                    Case "OpcPowerP"
                        Cl_FuncionesArchivos.AbrirArchivo("POWERPNT.EXE")
                    Case "OpcExcel"
                        Cl_FuncionesArchivos.AbrirArchivo("EXCEL.EXE")
                    Case "OpcWord"
                        Cl_FuncionesArchivos.AbrirArchivo("WINWORD.EXE")
                    Case "OpcCalc"
                        Cl_FuncionesArchivos.AbrirArchivo("CALC.EXE")

                    Case "BtnCambiarPeriodo"
                        forma = New FrmCambioPeriodo

                    Case "HCambioPeriodo"
                        forma = New FrmCambioPeriodo(True)

                    Case "BtnHgiContable"
                        Cl_FuncionesArchivos.AbrirArchivo("hginetcontable.EXE")

                    Case "BtnHgiNomina"
                        Cl_FuncionesArchivos.AbrirArchivo("HginetNomina.EXE")

                    Case "SoporteRemoto"
                        Process.Start("https://www.hgi.com.co/?page_id=2773")

                    Case "OpcGuardarPeriodo"

                    Case "OpcConfiguracion"
                        'forma = New FrmConfiguracionNom

                    Case "AyudaGeneral", "OpcionAyuda"
                        Cl_FuncionesArchivos.AbrirArchivoNavegador(My.Application.Info.DirectoryPath & "\ManualHgiPos.pdf", 1)




                    Case "AAcercaDe"
                        forma = New FrmAcercade
                        'formadesplegue = 1
                    Case "AYoutube"
                        Process.Start("https://www.youtube.com/channel/UCOfF3rSSqNnoiZOtIWOJKPQ")
                    Case "PInventario"
                        Dim Proceso As New CL_FuncionesInv()
                        Proceso.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 1, 0, Date.Now.Date, "0", 0, 0, True)
                        Exit Sub
                    Case "PSaldoInicialInv"
                        Dim Proceso As New CL_FuncionesInv()
                        Proceso.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 1, 1, 0, Date.Now.Date, "0", 0, 0, True)
                        Exit Sub
                    Case "PCartera"
                        Dim Proceso As New Cl_FuncionesBD(forma)
                        Proceso.GeneraCartera(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, True)
                        Exit Sub
                    Case "PPuntos"
                        Dim Proceso As New Cl_FuncionesBD(forma)
                        Cl_FuncionesBD.GeneraPuntos(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True)
                        Exit Sub
                    Case "LblPeriodo"
                        forma = Nothing
                    Case "TxtUsuarioActivo"
                        forma = New FrmLogueo
                        'formadesplegue = 1

                    Case "Email"
                        Process.Start("mailto:soporte@hgi.com.co?subject=asunto")

                    Case "Pagina"

                        Process.Start("https://www.hgi.com.co")

                    Case Else
                        Popcion = Popcion
                        forma = Nothing


                End Select
                Try
                    forma.Tag = Popcion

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
                'End
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub New(PForma As Form)
        Forma = PForma
        Funciones = New Cl_Funciones(Forma)
        FuncionesPos = New CL_FuncionesPOS(Forma)
        Versiones = New Cl_Versiones(Forma)

    End Sub
End Class
