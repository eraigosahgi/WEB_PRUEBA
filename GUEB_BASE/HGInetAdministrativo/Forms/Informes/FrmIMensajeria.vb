Imports FworkHgi
Imports System.Threading
Public Class FrmIMensajeria
	Private CtrlForma As Ctrl_IMensajeria
	Public Permisos As CL_Permisos = New CL_Permisos()

	Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_IMensajeria(Me)
		Me.Text = "Informes Mensajería"
		Cl_Versiones.PermisosInforme("10433", Informe)
		GrupoReporte.frm = Me
	End Sub

    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        'Intervalo.OptIntervalo.SelectedIndex = 2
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
    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        'GrupoReporte.VItems1 = 7
		Intervalo.OptIntervalo.SelectedIndex = 0

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Correos Bloqueados", "Correos Enviados"
				Intervalo.OptIntervalo.SelectedIndex = 2
			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)

	End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Try


            Informe.Titulo.Text = Pinforme
            Select Case Pinforme
				Case "Correos Bloqueados"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Tercero"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"

						Grupo.AGrupoRep(2).Campo = "Email"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"
					End If
				Case "Correos Enviados"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then

						Grupo.AGrupoRep(1).Campo = "TipoTercero"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"

						Grupo.AGrupoRep(2).Campo = "Tercero"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"

						Grupo.AGrupoRep(3).Campo = "Detalle"
						Grupo.AGrupoRep(3).Muestra = True
						Grupo.AGrupoRep(3).Texto = "*"
					End If
				Case Else
					Cl_FuncionesForms.NoCampo()

			End Select
        Catch ex As Exception

        End Try

    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Pnivel.Combo.TxtClave.Text = "*"
        Pnivel.Combo.CboDatos.Visible = True
        Pnivel.Combo.Visible = True
        Pnivel.Combo.Tabla = ""
        Pnivel.Combo.LblNombre.Text = ""
        Pnivel.CboOrdenC.Properties.Items.Clear()
        Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
        Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")
        Select Case Informe.CboInforme.Text
            Case "Correos Bloqueados"
                Select Case Pnivel.CboNivel.Text
                    
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Email"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblCorreosBloqueados.StrMail"
                    
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
				End Select

			Case "Correos Enviados"
				Select Case Pnivel.CboNivel.Text

					Case "Tercero"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
					Case "TipoTercero"
						Pnivel.Combo.Tabla = "TblTiposTercero"
						Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"
					Case "Ciudad"
						Pnivel.Combo.Tabla = "TblCiudades"
						Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"

					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
				End Select
            
            Case Else

                Cl_FuncionesForms.NoCampo()

        End Select
    End Sub
    Private Sub MostrarFiltro(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro1.Visible = False
        Select Case PTipo
            Case 0
                ChkFiltro1.Text = "Vigentes"

        End Select
        ChkFiltro1.Visible = Pmostrar
    End Sub

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Correos Bloqueados"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104331")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104331")
					HabilitaCampos()
				End If
			Case "Correos Enviados"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104332")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104332")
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