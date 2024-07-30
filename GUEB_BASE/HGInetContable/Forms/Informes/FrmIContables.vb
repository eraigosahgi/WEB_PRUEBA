Imports FworkHgi
Imports System.Threading
Public Class FrmIContables
	Private CtrlForma As Ctrl_IContables
	Public Permisos As CL_Permisos = New CL_Permisos()

    Sub New()

        InitializeComponent()
        CtrlForma = New Ctrl_IContables(Me)
        Cl_Versiones.PermisosInforme("20412", Informe)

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
        ChkFiltro1.Visible = False
        Intervalo.OptIntervalo.Enabled = False

		Intervalo.OptIntervalo.SelectedIndex = 0

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Balance de Prueba", "Inventario y Balance"
                'GrupoReporte.VItems1 = 6
            Case "Auxiliar"
                'GrupoReporte.VItems1 = 7
                Intervalo.OptIntervalo.Enabled = True
                MostrarFiltro1(True, 1)
                ChkFiltro1.Checked = False
            Case "Comprobante Diario", "Caja Diario"
                'GrupoReporte.VItems1 = 6
                MostrarFiltro1(True, 0)
                ChkFiltro1.Checked = False


            Case "Cuenta y Razon"
                'GrupoReporte.VItems1 = 6
                MostrarFiltro1(True, 0)
                ChkFiltro1.Checked = False
            Case "Libro Mayor"

                'GrupoReporte.VItems1 = 4

            Case Else


        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)
    End Sub


    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
            Case "Balance de Prueba", "Inventario y Balance"
                If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                    Grupo.AGrupoRep(1).Campo = "Nivel1"
                    Grupo.AGrupoRep(1).Muestra = True
                    Grupo.AGrupoRep(1).Texto = "*"
                    Grupo.AGrupoRep(2).Campo = "Nivel2"
                    Grupo.AGrupoRep(2).Muestra = True
                    Grupo.AGrupoRep(2).Texto = "*"
                    Grupo.AGrupoRep(3).Campo = "Nivel3"
                    Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                    Grupo.AGrupoRep(4).Campo = "Nivel4"
                    Grupo.AGrupoRep(4).Muestra = True
                    Grupo.AGrupoRep(4).Texto = "*"
                    Grupo.AGrupoRep(5).Campo = "Cuenta"
                    Grupo.AGrupoRep(5).Muestra = True
                    Grupo.AGrupoRep(5).Texto = "*"
                End If
            Case "Libro Mayor"
                If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                    Grupo.AGrupoRep(1).Campo = "Nivel1"
                    Grupo.AGrupoRep(1).Muestra = True
                    Grupo.AGrupoRep(1).Texto = "*"
                    Grupo.AGrupoRep(2).Campo = "Nivel2"
                    Grupo.AGrupoRep(2).Muestra = True
                    Grupo.AGrupoRep(2).Texto = "*"
                    Grupo.AGrupoRep(3).Campo = "Nivel3"
                    Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                End If

            Case "Auxiliar"
                If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                    Grupo.AGrupoRep(1).Campo = "Nivel1"
                    Grupo.AGrupoRep(1).Muestra = True
                    Grupo.AGrupoRep(1).Texto = "*"
                    Grupo.AGrupoRep(2).Campo = "Nivel2"
                    Grupo.AGrupoRep(2).Muestra = True
                    Grupo.AGrupoRep(2).Texto = "*"
                    Grupo.AGrupoRep(3).Campo = "Nivel3"
                    Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                    Grupo.AGrupoRep(4).Campo = "Cuenta"
                    Grupo.AGrupoRep(4).Muestra = True
                    Grupo.AGrupoRep(4).Texto = "*"
                    Grupo.AGrupoRep(5).Campo = "Tercero"
                    Grupo.AGrupoRep(5).Muestra = True
                    Grupo.AGrupoRep(5).Texto = "*"
                    Grupo.AGrupoRep(6).Campo = "Documento"
                    Grupo.AGrupoRep(6).Muestra = True
                    Grupo.AGrupoRep(6).Texto = "*"
                End If
            Case "Comprobante Diario"
                If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                    Grupo.AGrupoRep(1).Campo = "Comprobante"
                    Grupo.AGrupoRep(1).Muestra = True
                    Grupo.AGrupoRep(1).Texto = "*"
                    Grupo.AGrupoRep(2).Campo = "Nivel1"
                    Grupo.AGrupoRep(2).Muestra = True
                    Grupo.AGrupoRep(2).Texto = "*"
                    Grupo.AGrupoRep(3).Campo = "Nivel2"
                    Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                    Grupo.AGrupoRep(4).Campo = "Nivel3"
                    Grupo.AGrupoRep(4).Muestra = True
                    Grupo.AGrupoRep(4).Texto = "*"
                    Grupo.AGrupoRep(5).Campo = "Cuenta"
                    Grupo.AGrupoRep(5).Muestra = True
                    Grupo.AGrupoRep(5).Texto = "*"
                End If
            Case "Caja Diario", "Cuenta y Razon"
                If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                    Grupo.AGrupoRep(1).Campo = "Nivel1"
                    Grupo.AGrupoRep(1).Muestra = True
                    Grupo.AGrupoRep(1).Texto = "*"
                    Grupo.AGrupoRep(2).Campo = "Nivel2"
                    Grupo.AGrupoRep(2).Muestra = True
                    Grupo.AGrupoRep(2).Texto = "*"
                    Grupo.AGrupoRep(3).Campo = "Nivel3"
                    Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                    Grupo.AGrupoRep(4).Campo = "Cuenta"
                    Grupo.AGrupoRep(4).Muestra = True
                    Grupo.AGrupoRep(4).Texto = "*"
                    Grupo.AGrupoRep(5).Campo = "Comprobante"
                    Grupo.AGrupoRep(5).Muestra = True
                    Grupo.AGrupoRep(5).Texto = "*"
                End If

            Case Else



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
                Case "Balance de Prueba", "Inventario y Balance", "Libro Mayor"
                    Select Case Pnivel.CboNivel.Text

                        Case "Nivel1"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_1.strIdCuenta"
                        Case "Nivel2"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_2.strIdCuenta"
                        Case "Nivel3"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_4.strIdCuenta"
                        Case "Nivel4"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_6.strIdCuenta"
                        Case "Nivel5"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_8.strIdCuenta"
                        Case "Nivel6"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_10.strIdCuenta"
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                        Case "Tercero2"
                            Pnivel.Combo.Tabla = "TblTerceros"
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
                        Case "Referencia"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConSaldos.strReferencia"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Detalle"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = ""
                            Pnivel.Combo.CboDatos.Visible = False
                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                    End Select
                Case "Auxiliar"
                    Pnivel.CboOrdenC.Properties.Items.Add("Fecha")

                    Select Case Pnivel.CboNivel.Text

                        Case "Nivel1"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_1.strIdCuenta"
                        Case "Nivel2"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_2.strIdCuenta"
                        Case "Nivel3"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_4.strIdCuenta"
                        Case "Nivel4"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_6.strIdCuenta"
                        Case "Nivel5"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_8.strIdCuenta"
                        Case "Nivel6"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_10.strIdCuenta"
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                        Case "Tercero2"
                            Pnivel.Combo.Tabla = "TblTerceros"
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
                        Case "Documento"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "QryConDetalleDocumentos.IntDocumento"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Referencia"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "QryConDetalleDocumentos.StrReferencia"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Detalle"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = ""
                            Pnivel.Combo.CboDatos.Visible = False

                        Case "Comprobante"
                            Pnivel.Combo.Tabla = "TblComprobantes"
                            Pnivel.Combo.LblNombre.Text = "TblComprobantes.strIdComprobante"
                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                    End Select

                Case "Comprobante Diario", "Caja Diario", "Cuenta y Razon"
                    Select Case Pnivel.CboNivel.Text

                        Case "Nivel1"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_1.strIdCuenta"
                        Case "Nivel2"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_2.strIdCuenta"
                        Case "Nivel3"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_4.strIdCuenta"
                        Case "Nivel4"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_6.strIdCuenta"
                        Case "Nivel5"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_8.strIdCuenta"
                        Case "Nivel6"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable_10.strIdCuenta"
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
                        Case "Comprobante"
                            Pnivel.Combo.Tabla = "TblComprobantes"
                            Pnivel.Combo.LblNombre.Text = "TblComprobantes.strIdComprobante"
                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                    End Select
                Case Else
                    '    Cl_FuncionesForms.NoInforme()
            End Select



        Catch ex As Exception

        End Try

    End Sub
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro1
            Select Case PTipo
                Case 0
                    .Text = "Saldos"
                Case 1
                    .Text = "Base"
            End Select
            .Visible = Pmostrar
        End With
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Balance de Prueba"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204121")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204121")
					HabilitaCampos()
				End If
			Case "Inventario y Balance"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204124")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204124")
					HabilitaCampos()
				End If
			Case "Auxiliar"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204122")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204122")
					HabilitaCampos()
				End If
			Case "Comprobante Diario"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204123")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204123")
					HabilitaCampos()
				End If
			Case "Caja Diario"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204126")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204126")
					HabilitaCampos()
				End If
			Case "Cuenta y Razon"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204127")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204127")
					HabilitaCampos()
				End If
			Case "Libro Mayor"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204125")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204125")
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