Imports FworkHgi
Imports System.Threading
Public Class FrmIOtros
	Private CtrlForma As Ctrl_IOtros
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IOtros(Me)
        Cl_Versiones.PermisosInforme("30452", Informe)

        'Informe.CboInforme.Properties.Items.Add("Contratos")

        GrupoReporte.frm = Me

    End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme





        Select Case Pinforme
            Case "Contratos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Empleado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
				End If
			Case Else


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
		Intervalo.OptIntervalo.Enabled = True

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Contratos"
                Intervalo.OptIntervalo.EditValue = "Periodo"
                

            Case Else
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
            Case "Contratos"
                Select Case Pnivel.CboNivel.Text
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
                    Case "Contrato"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblEmpleadosContratos.IntContrato"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tipo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblEmpleadosContratos.IntTipoContrato"
                        Pnivel.Combo.CboDatos.Visible = False
                    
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
			Case "Contratos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304521")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("304521")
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