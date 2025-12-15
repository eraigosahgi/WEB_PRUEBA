Imports FworkHgi
Imports System.Threading
Public Class FrmISaldosContables
	Private CtrlForma As Ctrl_ISaldosContables
	Public Permisos As CL_Permisos = New CL_Permisos()

	Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_ISaldosContables(Me)
		Cl_Versiones.PermisosInforme("3046", Informe)

		GrupoReporte.frm = Me

	End Sub

	Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
		Informe.Titulo.Text = Pinforme

		Select Case Pinforme
			Case "Saldo Contable"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Cuenta"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Empleado"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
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
		Intervalo.DesactivarIntervalo(2)

		ChkFiltro1.Visible = False
		ChkFiltro2.Visible = False
		ChkFiltro3.Visible = False
		LblColumna1A.Visible = False
		CboColumna1.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Saldo Contable"
				Intervalo.ActivarIntervalo(0)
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
			Case "Saldo Contable"
				Select Case Pnivel.CboNivel.Text
					Case "Empleado"
						Pnivel.Combo.Tabla = "TblEmpleados"
						Pnivel.Combo.LblNombre.Text = "TblEmpleados.strIdEmpleado"
					Case "Cuenta"
						Pnivel.Combo.Tabla = "TblPlanContable"
						Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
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
			Case "Saldo Contable"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "30461")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("30461")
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