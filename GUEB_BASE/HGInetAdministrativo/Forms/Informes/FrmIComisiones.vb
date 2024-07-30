Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmIComisiones
	Private CtrlForma As Ctrl_IComisiones
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IComisiones(Me)
        Cl_Versiones.PermisosInforme("10421", Informe)
        'Informe.CboInforme.Properties.Items.Add("Comisiones")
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
			Case "Comisiones", "Comisiones FP"
				MostrarFiltro1(True, 1)
				MostrarFiltro2(True, 1)
			Case "Recaudo"
				MostrarFiltro1(False, 1)
				MostrarFiltro2(False, 1)
			Case Else
				Cl_FuncionesForms.NoInforme()
		End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
			Case "Comisiones", "Comisiones FP"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Vendedor"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tercero"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Documento"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
					ChkFiltro1.Checked = True
					ChkFiltro2.Checked = True
				End If
			Case "Recaudo"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Vendedor"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tercero"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Documento"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
					ChkFiltro2.Checked = True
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
			Case "Comisiones", "Comisiones FP", "Recaudo"
				Select Case Pnivel.CboNivel.Text
					Case "Transaccion"
						Pnivel.Combo.Tabla = "TblTransacciones"
						Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion"
					Case "Documento", "DocumentoP"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblComisiones.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Pago"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblComisiones.IntRecibo"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Fpago"
                        Pnivel.Combo.Tabla = "TblFormasdePago"
                        Pnivel.Combo.LblNombre.Text = "TblFormasdePago.IntIdFormaPago"

					Case "Tercero"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
					Case "TerceroDet"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblTercerosDet.StrIdTercero"
					Case "Vendedor"
						Pnivel.Combo.Tabla = "TblVendedores"
						Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
					Case "Tipo"
						Pnivel.Combo.Tabla = "TblTipos"
						Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo"

					Case "Ciudad"
						Pnivel.Combo.Tabla = "TblCiudades"
						Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
					Case "Zona"
						Pnivel.Combo.Tabla = "TblZonas"
						Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona"
					Case ""

					Case Else

						Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)



				End Select
            
            Case Else
                Cl_FuncionesForms.NoInforme()

        End Select


    End Sub


    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro1.Visible = False
        Select Case PTipo
            Case 1
                ChkFiltro1.Text = "Ventas"

        End Select
        ChkFiltro1.Visible = Pmostrar
    End Sub
    Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        ChkFiltro2.Visible = False
        Select Case PTipo
            
            Case 1
                ChkFiltro2.Text = "Recaudos"
        End Select
        ChkFiltro2.Visible = Pmostrar
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Comisiones"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104211")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104211")
					HabilitaCampos()
				End If
			Case "Comisiones FP"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104212")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104212")
					HabilitaCampos()
				End If
			Case "Recaudo"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104212")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104212")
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