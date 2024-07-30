Imports FworkHgi
Imports System.Threading
Public Class FrmITelefonia
	Private CtrlForma As Ctrl_ITelefonia
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_ITelefonia(Me)
        Me.Text = "Informes Telefonía"
        Cl_Versiones.PermisosInforme("10432", Informe)
        'Informe.CboInforme.Properties.Items.Add("Agenda")
        'Informe.CboInforme.Properties.Items.Add("Casos")
        'Informe.CboInforme.Properties.Items.Add("Oportunidades")
        'Informe.CboInforme.Properties.Items.Add("Contratos")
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
            Case "Llamadas"
                Intervalo.OptIntervalo.SelectedIndex = 2
            Case "Servicio"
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
				Case "Llamadas"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Fecha"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"

						Grupo.AGrupoRep(2).Campo = "Detalle"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"
					End If
				Case "Servicio"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Fecha"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"

						Grupo.AGrupoRep(2).Campo = "Detalle"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"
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
            Case "Llamadas"
                Select Case Pnivel.CboNivel.Text
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Cdr.Calldate"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Origen"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Cdr.src"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Destino"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Cdr.Dst"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = ""
                    Case "Canal"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Canal"
                    Case "Contexto"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Dcontext"
                    Case "Estado"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Disposition"

                    Case "Tercero Dst"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosDst.StrIdTercero"
                    Case "Tercero Org"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosOrg.StrIdTercero"


                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Servicio"
                Select Case Pnivel.CboNivel.Text
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblNoServicio.DatFecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblNoServicio.StrTercero"
                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblNoServicio.StrReferencia"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "QryTipoBloqueo"
                        Pnivel.Combo.LblNombre.Text = "TblNoServicio.IntTipo"


                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblNoServicio.DatFecha"
                        Pnivel.Combo.CboDatos.Visible = False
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
			Case "Llamadas"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104321")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104321")
					HabilitaCampos()
				End If
			Case "Servicio"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104322")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104322")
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