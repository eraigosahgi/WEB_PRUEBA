Imports FworkHgi
Imports System.Threading
Public Class FrmICertificados
	Private CtrlForma As Ctrl_ICertificados
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_ICertificados(Me)
        Cl_Versiones.PermisosInforme("30451", Informe)
        'Informe.CboInforme.Properties.Items.Add("Carta Laboral")
        'Informe.CboInforme.Properties.Items.Add("Certificado de Ingresos")
		CtrlForma.EstablecerFormato()
        GrupoReporte.frm = Me

    End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
		GrTextos.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Try
            Select Case Pinforme
				Case "Carta Laboral"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Empleado"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
					End If
				Case "Certificado de Ingresos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Empleado"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
					End If
                Case Else


            End Select
        Catch ex As Exception

        End Try

        

    End Sub

    Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me


    End Sub





    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Try
            Cl_FuncionesForms.CursorEspera(Me)
            CtrlForma.GenerarInforme()
            Cl_FuncionesForms.CursorNoEspera(Me)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
		Informe.CboPlantilla.Text = ""
        Select Case Informe.CboInforme.Text

            Case "Carta Laboral"
                TxtCiudad.Text = "Se Expide en " & Cl_FuncionesBD.GetCiudadCampoString(Cl_FuncionesBD.GetEmpresaCampoString("strciudad"), "StrDescripcion")
                TxtCiudad.Text += " a " & Cl_FuncionesFecha.MesNombre(Month(Date.Now), False) & " " & Cl_FuncionesFecha.Dia(Date.Now) & " de " & Year(Date.Now)
                GrupoReporte.Niveles = 1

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
            Case "Carta Laboral", "Certificado de Ingresos"
                Select Case Pnivel.CboNivel.Text
                    Case "Empleado"
                        Pnivel.Combo.Tabla = "TblEmpleados"
                        Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
                    Case ""

                    Case Else


                End Select

            Case Else
        End Select


    End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Carta Laboral"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304511")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304511")
					HabilitaCampos()
				End If
			Case "Certificado de Ingresos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304512")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304512")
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
			GrTextos.Enabled = False

		Else
			GrupoReporte.Enabled = True
			GrTextos.Enabled = True
		End If
	End Sub

End Class