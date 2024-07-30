Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmISeguridad
	Private CtrlForma As Ctrl_ISeguridad
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        Dim Opcion As String = "10491"
        InitializeComponent()
        CtrlForma = New Ctrl_ISeguridad(Me)
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Opcion = "10491"
            Case 2
                Opcion = "20491"
            Case 3
                Opcion = "30491"
            Case 4
                Opcion = "40491"
            Case Else
        End Select
        Cl_Versiones.PermisosInforme(Opcion, Informe)

        'Informe.CboInforme.Properties.Items.Add("Parametrizacion Contable")
        GrupoReporte.frm = Me




    End Sub



    Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Intervalo.OptIntervalo.EditValue = "Periodo"
        Intervalo.DesactivarIntervalos()
        LblExpresado.Visible = False
        CboExpresadoEn.Visible = False
    End Sub
    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)

        LblColumna1.Visible = False
        CboColumna1.Visible = False
        CboColumna1.Text = ""
        Informe.CboPlantilla.Text = ""
		Me.RgTipo.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Parametrizacion Contable"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case "Usuarios"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case "Perfiles"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case "Permisos Usuario"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case "Permisos Extras Usuario"
				MostrarCombo1(True, 0)
			Case "Permisos Perfil"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case "Permisos Extras Perfil"
				MostrarCombo1(True, 0)

				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case "Auditoria"
				'PGruponivel.CboOrden.Properties.Items.Add("Saldo")
			Case Else
				Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)
	End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Intervalo.DesactivarIntervalos()
        Select Case Pinforme
            Case "Auditoria"
                
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Tabla"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"

					Grupo.AGrupoRep(2).Campo = "Detalle"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If

				Intervalo.ActivarIntervalo(0)
				Intervalo.ActivarIntervalo(1)
				Intervalo.ActivarIntervalo(2)
			Case "Perfiles"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Perfil"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
				End If

			Case "Permisos Perfil"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Perfil"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Opcion"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If

			Case "Permisos Extras Perfil"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Perfil"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tabla"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If

			Case "Permisos Usuario"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Usuario"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Opcion"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If

			Case "Permisos Extras Usuario"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Usuario"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Tabla"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Usuarios"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Estado"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "1"

					Grupo.AGrupoRep(2).Campo = "Usuario"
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
        Select Case Me.Informe.CboInforme.Text
            Case "Auditoria"
                Select Case Pnivel.CboNivel.Text
                    Case "Aplicacion"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Aplicacion"
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Campo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Campo"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Detalle"
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Fecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Maquina"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Maquina"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Registro"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "ValorClave"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tabla"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Tabla"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tipo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Tipo"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "Usuario"

                    Case ""

                    Case Else

                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)




                End Select
            Case "Perfiles"
                Select Case Pnivel.CboNivel.Text
                    Case "Perfil"
                        Pnivel.Combo.Tabla = "TblPerfiles"
                        Pnivel.Combo.LblNombre.Text = "TblPerfiles.StrIdPerfil"
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select
            Case "Permisos Perfil"
                Select Case Pnivel.CboNivel.Text
                    Case "Opcion"
                        Pnivel.Combo.Tabla = "TblOpciones"
                        Pnivel.Combo.LblNombre.Text = "TblOpciones.IdOpcion"
                    Case "Perfil"
                        Pnivel.Combo.Tabla = "TblPerfiles"
                        Pnivel.Combo.LblNombre.Text = "TblPerfiles.IdPerfil"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select
            Case "Permisos Extras Perfil"
                If CboColumna1.Text = "" Then
                    CboColumna1.Text = "Transacciones"
                End If
                Select Case Pnivel.CboNivel.Text
                    Case "Perfil"
                        Pnivel.Combo.Tabla = "TblPerfiles"
                        Pnivel.Combo.LblNombre.Text = "TblPerfiles.IdPerfil"
                    Case "Tabla"
                        Select Case CboColumna1.Text
                            Case "Transacciones"
                                Pnivel.Combo.Tabla = "TblTransacciones"
                                Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion"
                            Case "Bodegas"
                                Pnivel.Combo.Tabla = "TblBodegas"
                                Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
                            Case "Tipos Tercero"
                                Pnivel.Combo.Tabla = "TblTiposTercero"
								Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"
							Case "Tipos Documento"
								Pnivel.Combo.Tabla = "TblTiposDoc"
								Pnivel.Combo.LblNombre.Text = "TblTiposDoc.StrIdTipoDoc"
							Case "Lineas"
								Pnivel.Combo.Tabla = "TblLineas"
								Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdTLinea"
                            Case Else
                                Cl_FuncionesForms.NoCampo()
                        End Select


                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select
            Case "Permisos Extras Usuario"
                If CboColumna1.Text = "" Then
                    CboColumna1.Text = "Transacciones"
                End If
                Select Case Pnivel.CboNivel.Text
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
                    Case "Tabla"
                        Select Case CboColumna1.Text
                            Case "Transacciones"
                                Pnivel.Combo.Tabla = "TblTransacciones"
                                Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion"
                            Case "Bodegas"
                                Pnivel.Combo.Tabla = "TblBodegas"
                                Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
                            Case "Tipos Tercero"
                                Pnivel.Combo.Tabla = "TblTiposTercero"
								Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"
							Case "Tipos Documento"
								Pnivel.Combo.Tabla = "TblTiposDoc"
								Pnivel.Combo.LblNombre.Text = "TblTiposDoc.StrIdTipoDoc"
							Case "Lineas"
								Pnivel.Combo.Tabla = "TblLineas"
								Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdTLinea"
                            Case Else
                                Cl_FuncionesForms.NoCampo()
                        End Select


                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select
            Case "Permisos Usuario"
                Select Case Pnivel.CboNivel.Text
                    Case "Opcion"
                        Pnivel.Combo.Tabla = "TblOpciones"
                        Pnivel.Combo.LblNombre.Text = "TblOpciones.IdOpcion"
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
                End Select

            Case "Usuarios"
                Select Case Pnivel.CboNivel.Text
                    Case "Area"
                        Pnivel.Combo.Tabla = "TblAreas"
                        Pnivel.Combo.LblNombre.Text = "TblAreas.StrIdArea"
                    Case "Estado"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblUsuarios.IntEstadoUsuario"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Usuario"
                        Pnivel.Combo.Tabla = "TblUsuarios"
                        Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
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
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo
            Case 0
                ChkFiltro1.Text = "Valoriza"

        End Select
        ChkFiltro1.Visible = Pmostrar

    End Sub
    Private Sub MostrarCombo1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo

            Case 0
                With CboColumna1
                    .Properties.Items.Clear()
                    '.Properties.Items.Add("")
                    .Properties.Items.Add("Transacciones")
                    .Properties.Items.Add("Bodegas")
					.Properties.Items.Add("Tipos Tercero")
					.Properties.Items.Add("Tipos Documento")
					.Properties.Items.Add("Lineas")
                    
                End With





        End Select
        LblColumna1.Visible = Pmostrar
        CboColumna1.Visible = Pmostrar
        CboColumna1.EditValue = "Transacciones"
        CboColumna1.Text = "Transacciones"

    End Sub

    Private Sub CboColumna1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboColumna1.SelectedIndexChanged
        If GrupoReporte.Nivel1.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel1)
        End If
        If GrupoReporte.Nivel2.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel2)
        End If
        If GrupoReporte.Nivel3.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel3)
        End If
        If GrupoReporte.Nivel4.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel4)
        End If
        If GrupoReporte.Nivel5.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel5)
        End If
        If GrupoReporte.Nivel6.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel6)
        End If
        If GrupoReporte.Nivel7.CboNivel.Text = "Tabla" Then
            LlenarCombo(GrupoReporte.Nivel7)
        End If

	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Auditoria"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104919")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104919")
							HabilitaCampos()
						End If
					Case 2
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204915")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("204915")
							HabilitaCampos()
						End If
					Case 3
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304915")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("304915")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404915")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404915")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Perfiles"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104912")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104912")
							HabilitaCampos()
						End If
					Case 2
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204912")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("204912")
							HabilitaCampos()
						End If
					Case 3
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304912")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("304912")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404912")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404912")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Permisos Perfil"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104914")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104914")
							HabilitaCampos()
						End If
					Case 2
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204914")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("204914")
							HabilitaCampos()
						End If
					Case 3
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304914")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("304914")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404914")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404914")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Permisos Extras Perfil"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104915")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104915")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Permisos Usuario"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104913")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104913")
							HabilitaCampos()
						End If
					Case 2
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204913")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("204913")
							HabilitaCampos()
						End If
					Case 3
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304913")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("304913")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404913")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404913")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Permisos Extras Usuario"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104916")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104916")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Usuarios"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104911")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104911")
							HabilitaCampos()
						End If
					Case 2
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204911")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("204911")
							HabilitaCampos()
						End If
					Case 3
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304911")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("304911")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404911")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404911")
							HabilitaCampos()
						End If
					Case Else
				End Select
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