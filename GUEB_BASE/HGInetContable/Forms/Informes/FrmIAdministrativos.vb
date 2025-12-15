Imports FworkHgi
Imports System.Threading
Public Class FrmIAdministrativos
	Private CtrlForma As Ctrl_IAdministrativos
	Public Permisos As CL_Permisos = New CL_Permisos()

    Sub New()

        InitializeComponent()
        CtrlForma = New Ctrl_IAdministrativos(Me)
        Cl_Versiones.PermisosInforme("20413", Informe)
        'Informe.CboInforme.Properties.Items.Add("Documentos")
        'Informe.CboInforme.Properties.Items.Add("Documentos Año")
        'Informe.CboInforme.Properties.Items.Add("Activos Fijos")
        'Informe.CboInforme.Properties.Items.Add("Diferidos")
        'Informe.CboInforme.Properties.Items.Add("Consecutivos")
        'Informe.CboInforme.Properties.Items.Add("Hojas Registrados")
        GrupoReporte.frm = Me


    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Intervalo.OptIntervalo.EditValue = "Periodo"
        Informe.CboInforme.Focus()

    End Sub
    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub
    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""

        MostrarFiltro1(False, 1)
        MostraRegistradas(False)
		GrupoReporte.Enabled = True

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Documentos", "Documentos Año"
                'GrupoReporte.VItems1 = 7
                MostrarFiltro1(True, 1)
            Case "Activos Fijos", "Diferidos"
                'GrupoReporte.VItems1 = 4
            Case "Consecutivos"
                MostrarFiltro1(True, 2)
                'GrupoReporte.VItems1 = 4

            Case "Hojas Registrados"
                MostrarFiltro1(True, 3)
                MostraRegistradas(True)

                GrupoReporte.Niveles = 1
                GrupoReporte.Enabled = False
                TxtTIzq.Text = 700
                TxtTSup.Text = 30
                TxtPIzq.Text = 700
                TxtPSup.Text = 45
            Case "Saldos por Edades"
                Intervalo.OptIntervalo.Enabled = True
            Case Else
                Cl_FuncionesForms.NoCampo()


        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)
    End Sub


    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Intervalo.DesactivarIntervalos()
        Select Case Pinforme
            Case "Documentos"
                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(2)
                Intervalo.ActivarIntervalo(0)

				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Comprobante"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Documento"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Detalle"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If
            Case "Documentos Año"

                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(2)
				Intervalo.ActivarIntervalo(0)
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Periodo"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Comprobante"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Documento"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If
            Case "Activos Fijos"

				Intervalo.ActivarIntervalo(0)
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Sucursal"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Grupo"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Activo"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If
            Case "Diferidos"
                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(2)
				Intervalo.ActivarIntervalo(0)
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Sucursal"
					Grupo.AGrupoRep(1).Muestra = False
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tercero"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Diferido"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If
            Case "Consecutivos"
                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(2)
				Intervalo.ActivarIntervalo(0)
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Comprobante"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Documento"
					Grupo.AGrupoRep(2).Muestra = False
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Hojas Registrados"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Muestra = True
				End If
			Case "Saldos por Edades"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Cuenta"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tercero"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Referencia"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If

				Intervalo.ActivarIntervalo(0)
				Intervalo.ActivarIntervalo(1)
				Intervalo.ActivarIntervalo(2)


            Case Else
                Cl_FuncionesForms.NoCampo()



        End Select
    End Sub

    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Try


            Pnivel.Combo.TxtClave.Text = "*"
            Pnivel.Combo.CboDatos.Visible = True
            Pnivel.Combo.Tabla = ""
            Pnivel.Combo.LblNombre.Text = ""
            Pnivel.CboOrdenC.Properties.Items.Clear()
            Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
            Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")

            Select Case Me.Informe.CboInforme.Text

                Case "Documentos", "Documentos Año"
                    Select Case Pnivel.CboNivel.Text
                        Case "Comprobante"
                            Pnivel.Combo.Tabla = "TblComprobantes"
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.strComprobante"
                        Case "Periodo"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntPeriodo"
                        Case "Documento"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntDocumento"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
                        Case "Detalle"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.Id"
                            Pnivel.Combo.CboDatos.Visible = False

                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                        Case "Tercero2"
                            Pnivel.Combo.Tabla = "TblTerceros2"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros2.strIdTercero"
                        Case "Sucursal"
                            Pnivel.Combo.Tabla = "TblSucursales"
                            Pnivel.Combo.LblNombre.Text = "TblSucursales.strIdSucursal"
                        Case "CCosto"
                            Pnivel.Combo.Tabla = "TblCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto"
                        Case "SubCCosto"
                            Pnivel.Combo.Tabla = "TblSubCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblSubCCosto.strIdSubCCosto"
                        Case "Activo"
                            Pnivel.Combo.Tabla = "TblConActivos"
                            Pnivel.Combo.LblNombre.Text = "TblConActivos.strIdActivo"


                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                    End Select
                Case "Activos Fijos"
                    Select Case Pnivel.CboNivel.Text
                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                        Case "Sucursal"
                            Pnivel.Combo.Tabla = "TblSucursales"
                            Pnivel.Combo.LblNombre.Text = "TblSucursales.strIdSucursal"
                        Case "CCosto"
                            Pnivel.Combo.Tabla = "TblCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto"
                        Case "SubCCosto"
                            Pnivel.Combo.Tabla = "TblSubCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblSubCCosto.strIdSubCCosto"
                        Case "Activo"
                            Pnivel.Combo.Tabla = "TblConActivos"
                            Pnivel.Combo.LblNombre.Text = "TblConActivos.strIdActivo"
                        Case "ActivoPpal"
                            Pnivel.Combo.Tabla = "TblConActivos"
                            Pnivel.Combo.LblNombre.Text = "TblConActivosPpal.StrIdActivo"
                        Case "Grupo"
                            Pnivel.Combo.Tabla = "TblGrupoActivos"
                            Pnivel.Combo.LblNombre.Text = "TblGrupoActivos.StrIdGrupoActivo"


                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                    End Select
                Case "Diferidos"
                    Select Case Pnivel.CboNivel.Text
                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                        Case "Sucursal"
                            Pnivel.Combo.Tabla = "TblSucursales"
                            Pnivel.Combo.LblNombre.Text = "TblSucursales.strIdSucursal"
                        Case "CCosto"
                            Pnivel.Combo.Tabla = "TblCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto"
                        Case "SubCCosto"
                            Pnivel.Combo.Tabla = "TblSubCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblSubCCosto.strIdSubCCosto"
                        Case "Diferido"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblParDiferidos.StrDocumento"


                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                    End Select
                Case "Consecutivos"
                    Select Case Pnivel.CboNivel.Text
                        Case "Comprobante"
                            Pnivel.Combo.Tabla = "TblComprobantes"
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.strComprobante"
                        Case "Documento"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntDocumento"
                            Pnivel.Combo.CboDatos.Visible = False

                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                    End Select
                Case "Hojas Registrados"

                Case "Saldos por Edades"
                    Select Case Pnivel.CboNivel.Text
                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero"
                        Case "Referencia"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "QryConSaldos.StrReferencia"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                    End Select

                Case Else
                    Cl_FuncionesForms.NoCampo()
            End Select



        Catch ex As Exception

        End Try

    End Sub
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro1
            Select Case PTipo
                Case 1
                    .Text = "Descuadrados"
                Case 2
                    .Text = "Faltantes"
                Case 3
                    .Text = "Datos Empresa"


            End Select
            .Visible = Pmostrar
        End With
        
    End Sub
    Private Sub MostraRegistradas(ByVal Pmostrar As Boolean)
        LblDesde.Visible = Pmostrar
        LblHasta.Visible = Pmostrar
        LblIzq.Visible = Pmostrar
        LblLibro.Visible = Pmostrar
        LblPagina.Visible = Pmostrar
        LblSup.Visible = Pmostrar
		LblTexto.Visible = Pmostrar
		LblPag.Visible = Pmostrar
        TxtDesde.Visible = Pmostrar
        TxtHasta.Visible = Pmostrar
        TxtPIzq.Visible = Pmostrar
        TxtPSup.Visible = Pmostrar
        TxtTexto.Visible = Pmostrar
        TxtTIzq.Visible = Pmostrar
		TxtTSup.Visible = Pmostrar
		TxtPag.Visible = Pmostrar
    End Sub

	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Documentos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204131")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204131")
					HabilitaCampos()
				End If
			Case "Documentos Año"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204132")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204132")
					HabilitaCampos()
				End If
			Case "Activos Fijos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204133")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204133")
					HabilitaCampos()
				End If
			Case "Diferidos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204134")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204134")
					HabilitaCampos()
				End If
			Case "Consecutivos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204135")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204135")
					HabilitaCampos()
				End If
			Case "Hojas Registrados"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204136")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204136")
					HabilitaCampos()
				End If
			Case "Saldos por Edades"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204137")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204137")
					HabilitaCampos()
				End If
			Case Else

		End Select

	End Sub
	''' <summary>
	''' Habilita los campos del formulario segun los permisos.
	''' </summary>
	''' <remarks></remarks>
	Private Sub HabilitaCampos()

		If CBool(Permisos.Editar.Tag) = False Then
			GrupoReporte.Enabled = False
			GroupBox1.Enabled = False
		Else
			GrupoReporte.Enabled = True
			GroupBox1.Enabled = True
		End If
		If CBool(Permisos.Consultar.Tag) = False Then
			Intervalo.Enabled = False
		Else
			Intervalo.Enabled = True
		End If
	End Sub


End Class