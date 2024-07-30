Imports FworkHgi
Imports System.Threading
Public Class FrmIPrestaciones
	Private CtrlForma As Ctrl_IPrestaciones
	Public Permisos As CL_Permisos = New CL_Permisos()

    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IPrestaciones(Me)
        Cl_Versiones.PermisosInforme("30431", Informe)
        'Informe.CboInforme.Properties.Items.Add("Prima de Servicios")
        'Informe.CboInforme.Properties.Items.Add("Cesantias")
        'Informe.CboInforme.Properties.Items.Add("Vacaciones")

        GrupoReporte.frm = Me

    End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme

        Select Case Pinforme
            Case "Prima de Servicios"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
				End If
			Case "Cesantias"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Fondo"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "CesantiasPl"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
				End If
            Case "Consolidado"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
				End If
            Case "Vacaciones"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Periodo"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					CboColumna1.EditValue = "Ninguna"
					ChkFiltro1.Checked = True
				End If

            Case "Liquidacion Def"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
				End If
            Case Else

                Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)

        End Select

    End Sub

    Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me


    End Sub




    





    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub
    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        Intervalo.OptIntervalo.Enabled = True
        Intervalo.DesactivarIntervalo(1)
        Intervalo.DesactivarIntervalo(2)

        ChkFiltro1.Visible = False
        ChkFiltro2.Visible = False
        ChkFiltro3.Visible = False
        LblColumna1A.Visible = False
		CboColumna1.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Cesantias"
                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(0)
            Case "Consolidado"
                Intervalo.ActivarIntervalo(2)
                'Intervalo.ActivarIntervalo(1)
				Intervalo.DesactivarIntervalo(0)
				MostrarFiltro1(True, 1)
            Case "Prima de Servicios"
                Intervalo.ActivarIntervalo(0)
				MostrarFiltro1(True, 1)
            Case "Liquidacion Def"
                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(0)
            Case "Vacaciones"
                'Intervalo.OptIntervalo.EditValue = "Periodo"
                'Intervalo.OptIntervalo.Enabled = True
                Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(0)

                MostrarFiltro1(True, 0)
                MostrarFiltro2(True, 0)
                MostrarColumna1(True, 0)



            Case Else
                Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)
        End Select

        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Pnivel.Combo.TxtClave.Text = "*"
        Pnivel.Combo.CboDatos.Visible = True
        Pnivel.Combo.Tabla = ""
        Pnivel.Combo.LblNombre.Text = ""
        Pnivel.CboOrdenC.Properties.Items.Clear()
        Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
        Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")
        Select Case Me.Informe.CboInforme.Text
            Case "Prima de Servicios"
                Select Case Pnivel.CboNivel.Text
                    Case "Empleado"
                        Pnivel.Combo.Tabla = "TblEmpleados"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
                    Case "Cargo"
                        Pnivel.Combo.Tabla = "TblCargos"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strCargo"
                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strCCosto"
                    Case "SubCCosto"
                        Pnivel.Combo.Tabla = "TblSubCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strSubCCosto"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strSucursal"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select
            Case "Cesantias", "CesantiasPl"
                Select Case Pnivel.CboNivel.Text
                    Case "Empleado"
                        Pnivel.Combo.Tabla = "TblEmpleados"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strIdEmpleado"
                    Case "Cargo"
                        Pnivel.Combo.Tabla = "TblCargos"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strCargo"
                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strCCosto"
                    Case "SubCCosto"
                        Pnivel.Combo.Tabla = "TblSubCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strSubCCosto"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strSucursal"
                    Case "Fondo"
                        Pnivel.Combo.Tabla = "TblFondos"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strFondoCesantias"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                End Select
            Case "Consolidado"
                Select Case Pnivel.CboNivel.Text
                    Case "Empleado"
                        Pnivel.Combo.Tabla = "TblEmpleados"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strIdEmpleado"
                    Case "Cargo"
                        Pnivel.Combo.Tabla = "TblCargos"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strCargo"
                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strCCosto"
                    Case "SubCCosto"
                        Pnivel.Combo.Tabla = "TblSubCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strSubCCosto"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strSucursal"
                    Case "Regimen"
                        Pnivel.Combo.Tabla = "TblRegimenLab"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.IntRegimen"

                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                End Select
            Case "Vacaciones"
                Select Case Pnivel.CboNivel.Text
                    Case "Empleado"
                        Pnivel.Combo.Tabla = "TblEmpleados"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strIdEmpleado"
                    Case "Periodo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblVacaciones.IntPeriodo"

                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)

                End Select

            Case "Liquidacion Def"
                Select Case Pnivel.CboNivel.Text
                    Case "Empleado"
                        Pnivel.Combo.Tabla = "TblEmpleados"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.strIdEmpleado"
                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto"
                    Case "SubCCosto"
                        Pnivel.Combo.Tabla = "TblSubCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
                    Case "Sucursal"
                        Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)

                End Select
            Case Else
                Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
        End Select


    End Sub
    ''' <summary>
    ''' </summary>
    ''' <param name="Pmostrar"></param>
    ''' <param name="PTipo">0: Con Saldos</param>
    ''' <remarks></remarks>
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro1
            Select Case PTipo
                Case 0
                    .Text = "Pendientes"
				Case 1
					.Text = "Liquidadas para NominaE"


            End Select
            .Visible = Pmostrar
        End With

    End Sub

    Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro2
            Select Case PTipo
                Case 0
                    .Text = "Disfrutadas"


            End Select
            .Visible = Pmostrar
        End With

    End Sub
    Private Sub MostrarColumna1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With CboColumna1
            .Properties.Items.Clear()
            Select Case PTipo
                Case 0
                    .Properties.Items.Add("Causacion")
                    .Properties.Items.Add("Disfrute")
                    .Properties.Items.Add("Ninguna")
                    .EditValue = "Ninguna"


            End Select
            .Visible = Pmostrar
        End With
        LblColumna1A.Visible = Pmostrar


    End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Cesantias"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304312")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304312")
					HabilitaCampos()
				End If
			Case "Consolidado"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304315")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304315")
					HabilitaCampos()
				End If
			Case "Prima de Servicios"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304311")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304311")
					HabilitaCampos()
				End If
			Case "Liquidacion Def"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304314")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304314")
					HabilitaCampos()
				End If
			Case "Vacaciones"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304313")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304313")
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

	Private Sub ChkFiltro1_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFiltro1.CheckedChanged
		If ChkFiltro1.Checked = True
			If Informe.CboInforme.Text = "Consolidado"
				 Intervalo.DesactivarIntervalo(2)
				 Intervalo.DesactivarIntervalo(1)
				 Intervalo.ActivarIntervalo(0)
				 Intervalo.OptIntervalo.EditValue = "Periodo"
			End If
			
		Else
			If Informe.CboInforme.Text = "Consolidado"
				Intervalo.ActivarIntervalo(2)
				Intervalo.DesactivarIntervalo(0)
				'Intervalo.ActivarIntervalo(1)
				MostrarFiltro1(True, 1)
			End If

		End If
	End Sub
End Class