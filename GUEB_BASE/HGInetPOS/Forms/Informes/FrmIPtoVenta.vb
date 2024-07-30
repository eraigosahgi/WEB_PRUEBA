Imports FworkHgi
Imports System.Threading
Public Class FrmIPtoVenta
	Private CtrlForma As Ctrl_IPtoVenta
	Public Permisos As CL_Permisos = New CL_Permisos()
	Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_IPtoVenta(Me)
		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 4
				Cl_Versiones.PermisosInforme("40414", Informe)
			Case Else
		End Select


		GrupoReporte.frm = Me


	End Sub



	Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		Informe.frm = Me
		Informe.CboInforme.Focus()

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

	Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub


	Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
		Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
		Informe.CboPlantilla.Text = ""
		ChkFiltro1.Visible = False
		LblTexto1.Visible = False
		TxtTexto1.Visible = False
		Intervalo.OptIntervalo.Enabled = False
		Intervalo.OptIntervalo.SelectedIndex = 0

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Caja", "Detalle Caja"
				Intervalo.OptIntervalo.Enabled = True
				MostrarFiltro1(True, 0)
				'MostrarTexto1(True, 1)
			Case "Denominacion"
				Intervalo.OptIntervalo.Enabled = True
				MostrarFiltro1(True, 0)
			Case "Cuadre Caja"
				Intervalo.OptIntervalo.Enabled = False
				Intervalo.OptIntervalo.SelectedIndex = 2

			Case Else
				Cl_FuncionesForms.NoInforme()
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)
	End Sub
	Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
		Informe.Titulo.Text = Pinforme
		Select Case Pinforme
			Case "Caja", "Detalle Caja"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Caja"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					ChkFiltro1.Checked = True
				End If
			Case "Denominacion"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Caja"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tipo"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Denominacion"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If
			Case "Cuadre Caja"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Caja"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Usuario"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "FormaPago"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If
			Case Else
				Cl_FuncionesForms.NoInforme()
		End Select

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
			Case "Caja"
				Select Case Pnivel.CboNivel.Text
					Case ""
					Case "Caja"
						Pnivel.Combo.Tabla = "TblCajas"
						Pnivel.Combo.LblNombre.Text = "TblCajas.StrIdCaja"
					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Turno"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleMovCaja.IntIdRegCaja"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Detalle"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleMovCaja.IdDetReg"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TbProductos.StrIdProducto"
					Case "Total"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = ""
						Pnivel.Combo.CboDatos.Visible = False
					Case "Usuario"
						Pnivel.Combo.Tabla = "TblUsuarios"
						Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
					Case "FormaPago"
						Pnivel.Combo.Tabla = "TblFormasdePago"
						Pnivel.Combo.LblNombre.Text = "TblFormasdePago.IntIdFormaPago"
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select

			Case "Denominacion"
				Select Case Pnivel.CboNivel.Text
					Case ""
					Case "Caja"
						Pnivel.Combo.Tabla = "TblCajas"
						Pnivel.Combo.LblNombre.Text = "TblCajas.StrIdCaja"
					Case "Turno"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleMovCaja.IntIdRegCaja"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Detalle"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleMovCaja1.IdDetReg"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Usuario"
						Pnivel.Combo.Tabla = "TblUsuarios"
						Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
					Case "Denominacion"
						Pnivel.Combo.Tabla = "TblDenominaciones"
						Pnivel.Combo.LblNombre.Text = "TblDenominaciones.StrIdDenominacion"
					Case "Tipo"
						Pnivel.Combo.Tabla = "QryEstadosCaja"
						Pnivel.Combo.LblNombre.Text = "QryEstadosCaja.codigo"
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select

			Case "Detalle Caja"
				Select Case Pnivel.CboNivel.Text
					Case ""
					Case "Caja"
						Pnivel.Combo.Tabla = "TblCajas"
						Pnivel.Combo.LblNombre.Text = "TblCajas.StrIdCaja"
					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Turno"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleMovCaja.IntIdRegCaja"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Detalle"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleMovCaja.IdDetReg"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Total"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = ""
						Pnivel.Combo.CboDatos.Visible = False
					Case "Usuario"
						Pnivel.Combo.Tabla = "TblUsuarios"
						Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select

			Case "Cuadre Caja"
				Select Case Pnivel.CboNivel.Text
					Case ""
					Case "Caja"
						Pnivel.Combo.Tabla = "TblCajas"
						Pnivel.Combo.LblNombre.Text = "TblCajas.StrIdCaja"
					Case "Usuario"
						Pnivel.Combo.Tabla = "TblUsuarios"
						Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
					Case "FormaPago"
						Pnivel.Combo.Tabla = "TblFormasdePago"
						Pnivel.Combo.LblNombre.Text = "TblFormasdePago.IntIdFormaPago"
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
			Case Else
				Cl_FuncionesForms.NoInforme()
		End Select




	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">0: Saldos , 1: Maximos y Minimos, 2: Prod sin Movimiento</param>
	''' <remarks></remarks>
	Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro1
			Select Case PTipo
				Case 0
					.Text = "Abierta"

			End Select
			.Visible = Pmostrar
		End With





	End Sub



	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">1: Maximos y Minimos, 2: Prod sin Movimiento </param>
	''' <remarks></remarks>
	Private Sub MostrarTexto1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)

		Select Case PTipo

			Case 1
				LblTexto1.Text = "Prom Meses "
				TxtTexto1.EditValue = 3
			Case 2
				LblTexto1.Text = "Dias "
				TxtTexto1.EditValue = 0


		End Select
		LblTexto1.Visible = Pmostrar
		TxtTexto1.Visible = Pmostrar

	End Sub

	Private Sub ChkFiltro1_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFiltro1.CheckedChanged
		If ChkFiltro1.Checked = True Then
			Intervalo.Enabled = False
		Else
			Intervalo.Enabled = True
		End If
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Caja"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404141")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("404141")
					HabilitaCampos()
				End If
			Case "Denominacion"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404142")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("404142")
					HabilitaCampos()
				End If
			Case "Detalle Caja"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404143")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("404143")
					HabilitaCampos()
				End If
			Case "Cuadre Caja"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404144")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("404144")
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