Imports FworkHgi
Imports System.Threading
Public Class FrmILiquidacion
	Private CtrlForma As Ctrl_ILiquidacion
	Public Permisos As CL_Permisos = New CL_Permisos()
	Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_ILiquidacion(Me)
		Cl_Versiones.PermisosInforme("30421", Informe)
		'Informe.CboInforme.Properties.Items.Add("Relacion de Pagos")
		'Informe.CboInforme.Properties.Items.Add("Novedades")
		'Informe.CboInforme.Properties.Items.Add("Prenómina")
		'Informe.CboInforme.Properties.Items.Add("Saldos")
		'Informe.CboInforme.Properties.Items.Add("Liquidacion")
		GrupoReporte.frm = Me

	End Sub

	Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
		Informe.Titulo.Text = Pinforme
		ChkObservacion.Visible = False
		Select Case Pinforme
			Case "Novedades"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Concepto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro1.Checked = True
					ChkFiltro2.Checked = True
				End If
			Case "Novedades Turno"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Turno"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Concepto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro1.Checked = True
					ChkFiltro2.Checked = True
				End If
			Case "Liquidacion"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Concepto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Ausentismo"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "TipoAusentismo"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Prenómina"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Concepto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro1.Checked = True
					ChkObservacion.Visible = True
					If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
						MostrarCombo1(True, 0, LblCombo1A)
					End If

				End If
			Case "Relacion de Pagos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Banco"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro1.Checked = True
				End If
			Case "Saldos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Concepto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Empleados Turno"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Puesto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro1.Checked = True
				End If
			Case Else
				Cl_FuncionesForms.NoCampo()

		End Select

	End Sub

	Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		Informe.frm = Me


	End Sub
	Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
		If e.KeyCode = Keys.F11 Then

		End If
	End Sub
	Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
		Cl_FuncionesForms.CursorEspera(Me)
		CtrlForma.GenerarInforme()
		Cl_FuncionesForms.CursorNoEspera(Me)
	End Sub
	Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
		Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
		Informe.CboPlantilla.Text = ""
		ChkFiltro1.Visible = False
		ChkFiltro2.Visible = False
		ChkFiltro3.Visible = False
		ChkFiltro4.Visible = False
		LblCombo1A.Visible = False
		CboCombo1A.Visible = False

		Intervalo.OptIntervalo.Enabled = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Ausentismo", "Saldos", "Empleados Turno"
				Intervalo.OptIntervalo.Enabled = True
			Case "Liquidacion"
				Intervalo.OptIntervalo.Enabled = True
				MostrarFiltro1(True, 2)
			Case "Prenómina"
				MostrarFiltro1(True, 1)
				MostrarFiltro2(True, 1)
				MostrarFiltro3(True, 1)
			Case "Novedades"
				MostrarFiltro1(True, 0)
				MostrarFiltro2(True, 0)
				MostrarFiltro3(True, 2)
			Case "Novedades Turno"
				MostrarFiltro1(True, 0)
				MostrarFiltro2(True, 0)
			Case "Relacion de Pagos"
				Intervalo.OptIntervalo.Enabled = True
				MostrarFiltro1(True, 1)
				MostrarFiltro2(True, 1)
				MostrarFiltro3(True, 1)
				MostrarFiltro4(True, 0)

			Case Else
				Cl_FuncionesForms.NoCampo()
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
			Case "Novedades", "NovedadesTurno", "Liquidacion", "Ausentismo", "Empleados Turno"
				Select Case Pnivel.CboNivel.Text
					Case "Año"

						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblCalendarioNom.IntAno"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Cargo"
						Pnivel.Combo.Tabla = "TblCargos"
						Pnivel.Combo.LblNombre.Text = "TblCargos.StrIdCargo "
					Case "CCosto"
						Pnivel.Combo.Tabla = "TblCCosto"
						Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto"
					Case "Concepto"
						Pnivel.Combo.Tabla = "TblConceptosNom"
						Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto"
					Case "Contrato"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblLiquidacion.intContrato"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Empleado"
						Pnivel.Combo.Tabla = "TblEmpleados"
						Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGruposConcepto"
						Pnivel.Combo.LblNombre.Text = "TblGruposConcepto.IntIdGrupo"
					Case "Periodo"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblCalendarioNom.IntPeriodo"
						Pnivel.Combo.CboDatos.Visible = False

					Case "Sucursal"
						Pnivel.Combo.Tabla = "TblSucursales"
						Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
					Case "SubCCosto"
						Pnivel.Combo.Tabla = "TblSubCCosto"
						Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
					Case "TipoAusentismo"
						Pnivel.Combo.Tabla = "QryTipoAusentismo"
						Pnivel.Combo.LblNombre.Text = "QryTipoAusentismo.Codigo"
					Case "Puesto"
						Pnivel.Combo.Tabla = "TblPuesto"
						Pnivel.Combo.LblNombre.Text = "TblPuesto.StrIdPuesto"
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
				Select Case Pnivel.CboNivel.Text
					'    Case "Empleado"
					'        Pnivel.Combo.Tabla = "TblEmpleados"
					'        Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
					'    Case "Sucursal"
					'        Pnivel.Combo.Tabla = "TblSucursales"
					'        Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrSucursal"
					'    Case "CCosto"
					'        Pnivel.Combo.Tabla = "TblCCosto"
					'        Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrCCosto"
					'    Case "SubCCosto"
					'        Pnivel.Combo.Tabla = "TblSubCCosto"
					'        Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrSubCCosto"
					'    Case "Concepto"
					'        Pnivel.Combo.Tabla = "TblConceptosNom"
					'        Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto"
					'    Case ""
					'    Case Else


				End Select
			Case "Prenómina"
				Select Case Pnivel.CboNivel.Text
					Case "Empleado"
						Pnivel.Combo.Tabla = "TblEmpleados"
						Pnivel.Combo.LblNombre.Text = "QryLiquidacion.StrEmpleado"
					Case "Concepto"
						Pnivel.Combo.Tabla = "TblConceptosNom"
						Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto"
					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "QryLiquidacion.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Sucursal"
						Pnivel.Combo.Tabla = "TblSucursales"
						Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
					Case "CCosto"
						Pnivel.Combo.Tabla = "TblCCosto"
						Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto"
					Case "SubCCosto"
						Pnivel.Combo.Tabla = "TblSubCCosto"
						Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
					Case "Cargo"
						Pnivel.Combo.Tabla = "TblCargos"
						Pnivel.Combo.LblNombre.Text = "TblCargos.StrIdCargo"
					Case ""

					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
			Case "Relacion de Pagos"
				Pnivel.CboOrdenC.Properties.Items.Add("Neto")
				Select Case Pnivel.CboNivel.Text
					Case "Empleado"
						Pnivel.Combo.Tabla = "TblEmpleados"
						Pnivel.Combo.LblNombre.Text = "TblNetos.StrEmpleado"
					Case "Banco"
						Pnivel.Combo.Tabla = "TblBancos"
						Pnivel.Combo.LblNombre.Text = "TblNetos.StrBancoOr"
					Case "Entidad"
						Pnivel.Combo.Tabla = "TblEntidades"
						Pnivel.Combo.LblNombre.Text = "TblNetos.StrEntidadF"
					Case "FormaPago"
						Pnivel.Combo.Tabla = "tblFormasdePago"
						Pnivel.Combo.LblNombre.Text = "TblNetos.IntFormaPago"
					Case "Cargo"
						Pnivel.Combo.Tabla = "TblCargos"
						Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrCargo"
					Case "Sucursal"
						Pnivel.Combo.Tabla = "TblSucursales"
						Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
					Case "CCosto"
						Pnivel.Combo.Tabla = "TblCCosto"
						Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto"
					Case "SubCCosto"
						Pnivel.Combo.Tabla = "TblSubCCosto"
						Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select

			Case "Saldos"
				Select Case Pnivel.CboNivel.Text
					Case "Concepto"
						Pnivel.Combo.Tabla = "TblConceptosNom"
						Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto"
					Case "Empleado"
						Pnivel.Combo.Tabla = "TblEmpleados"
						Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
					Case "Sucursal"
						Pnivel.Combo.Tabla = "TblSucursales"
						Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
					Case "CCosto"
						Pnivel.Combo.Tabla = "TblCCosto"
						Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto"
					Case "SubCCosto"
						Pnivel.Combo.Tabla = "TblSubCCosto"
						Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblSaldosNom.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Periodo"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblSaldosNom.IntPeriodo"
						Pnivel.Combo.CboDatos.Visible = False


					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select

			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select


	End Sub
	Private Sub MostrarCombo1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte, ByRef PLabeL As HgiLabel)
		With CboCombo1A
			Select Case PTipo
				Case 0
					PLabeL.Text = "Novedad"
					.Text = "Nomina"

			End Select
			PLabeL.Visible = Pmostrar
			.Visible = Pmostrar
		End With

	End Sub
	''' <summary>
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">0: Novedades,1: Novedades</param>
	''' <remarks></remarks>
	Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro1
			.SuperTip = Nothing
			Select Case PTipo
				Case 0
					.Text = "Generales"
				Case 1
					.Text = "General"
				Case 2
					.Text = "Solo contratos activos"
					.SuperTip = Cl_Versiones.GetHgiSuperToolTip("Se mostrará únicamente la información de los contratos activos.", "Solo contratos activos")
					'.Cursor = Cursors.Hand
			End Select
			.Visible = Pmostrar
		End With

	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">0: Novedades, 1:Vacaciones</param>
	''' <remarks></remarks>
	Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro2
			Select Case PTipo
				Case 0
					.Text = "Del Periodo"
				Case 1
					.Text = "Vacaciones"
			End Select
			.Visible = Pmostrar
		End With

	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">0: Novedades, 1: Retirados</param>
	''' <remarks></remarks>
	Private Sub MostrarFiltro3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro3
			Select Case PTipo
				Case 0
					.Text = "Generales"
				Case 1
					.Text = "Retirados"
				Case 2
					.Text = "Periodo Actual"
			End Select
			.Visible = Pmostrar

		End With

	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">0: Firma</param>
	''' <remarks></remarks>
	Private Sub MostrarFiltro4(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro4
			Select Case PTipo
				Case 0
					.Text = "Firma"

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
			Case "Liquidacion"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304215")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304215")
					HabilitaCampos()
				End If
			Case "Ausentismo"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304216")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304216")
					HabilitaCampos()
				End If
			Case "Saldos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304214")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304214")
					HabilitaCampos()
				End If
			Case "Prenómina"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304213")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304213")
					HabilitaCampos()
				End If
			Case "Novedades"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304212")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304212")
					HabilitaCampos()
				End If
			Case "Novedades Turno"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304217")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304212")
					HabilitaCampos()
				End If
			Case "Relacion de Pagos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304211")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304211")
					HabilitaCampos()
				End If
			Case "Empleados Turno"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304218")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304218")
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