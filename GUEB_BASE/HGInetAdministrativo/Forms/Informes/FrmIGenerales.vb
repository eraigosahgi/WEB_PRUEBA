Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmIGenerales
	Private CtrlForma As Ctrl_IGenerales
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IGenerales(Me)
        Cl_Versiones.PermisosInforme("10451", Informe)
        'Informe.CboInforme.Properties.Items.Add("Parametrizacion Contable")
        GrupoReporte.frm = Me



    End Sub



    Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Intervalo.OptIntervalo.EditValue = "Periodo"


    End Sub






    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        Intervalo.Visible = True
        Me.RgTipo.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Parametrizacion Contable"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")

			Case Else
				Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)

		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)

	End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
			Case "Parametrizacion Contable"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Transaccion"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"

					Grupo.AGrupoRep(2).Campo = "Detalle"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
            Case Else
                Cl_FuncionesForms.NoCampo(Pinforme)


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
        'Pnivel.Combo.CboDatos.Visible = True
        'Pnivel.Combo.TxtClave.Visible = True
        Select Case Me.Informe.CboInforme.Text
            Case "Parametrizacion Contable"
                Select Case Pnivel.CboNivel.Text
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntidTransaccion"
                    Case "Cuenta"
                        Pnivel.Combo.Tabla = "TblPlanContable"
                        Pnivel.Combo.LblNombre.Text = "TblPlanContable.StridCuenta"
                    Case "Clase"
                        Pnivel.Combo.Tabla = "TblClases"
                        Pnivel.Combo.LblNombre.Text = "TblClases.StridClase"
                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblCCosto.StridCCosto"
                    Case "Naturaleza"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblParametrosContabilidadAdm.StrNaturaleza"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.CboDatos.Visible = False
                        'Pnivel.Combo.TxtClave.Visible = False
                    Case ""

                    Case Else

                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)



                End Select

            Case Else
                Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)

        End Select


    End Sub


    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Parametrizacion Contable"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104511")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104511")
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