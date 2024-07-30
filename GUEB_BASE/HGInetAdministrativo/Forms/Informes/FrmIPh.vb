Imports FworkHgi
Imports System.Threading
Public Class FrmIPh
	Private CtrlForma As Ctrl_IPH
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IPH(Me)
        Cl_Versiones.PermisosInforme("10441", Informe)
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

        LblColumna1.Visible = False
        CboColumna1.Visible = False

        LblColumna2.Visible = False
        CboColumna2.Visible = False

        LblColumna3.Visible = False
        CboColumna3.Visible = False

        LblColumna4.Visible = False
        CboColumna4.Visible = False

        LblColumna5.Visible = False
        CboColumna5.Visible = False

        LblColumna6.Visible = False
        CboColumna6.Visible = False

        LblColumna7.Visible = False
        CboColumna7.Visible = False

        LblColumna8.Visible = False
		CboColumna8.Visible = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Asambleas"
			Case "Inmuebles"
			Case "Novedades"
			Case "Facturacion"
			Case "Facturacion Local"

				LblColumna1.Visible = True
				CboColumna1.Visible = True
				LblColumna1.Text = "Col 1"


				LblColumna2.Visible = True
				CboColumna2.Visible = True
				LblColumna2.Text = "Col 2"

				LblColumna3.Visible = True
				CboColumna3.Visible = True
				LblColumna3.Text = "Col 3"

				LblColumna4.Visible = True
				CboColumna4.Visible = True
				LblColumna4.Text = "Col 4"


				LblColumna5.Visible = True
				CboColumna5.Visible = True
				LblColumna5.Text = "Col 5"

				LblColumna6.Visible = True
				CboColumna6.Visible = True
				LblColumna6.Text = "Col 6"

				LblColumna7.Visible = True
				CboColumna7.Visible = True
				LblColumna7.Text = "Col 7"

				LblColumna8.Visible = True
				CboColumna8.Visible = True
				LblColumna8.Text = "Col 8"
				'With CboColumna1
				'    .Properties.Items.Clear()
				'    .Properties.Items.Add("Vence")
				'End With
			Case "Votaciones"
			Case Else
				Cl_FuncionesForms.NoCampo()

		End Select

		CtrlForma.CargarComboLista(Informe.CboInforme.Text)

	End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
			Case "Asambleas"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Asamblea"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(1).OrdenC = "Codigo"
				End If
			Case "Facturacion"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Producto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(1).OrdenC = "Codigo"

					Grupo.AGrupoRep(2).Campo = "Inmueble"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(2).OrdenC = "Codigo"
				End If
			Case "Facturacion Local"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Inmueble"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(1).OrdenC = "Codigo"
					'CboColumna1.Text = "Valor"
				End If
			Case "Inmuebles"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Inmueble"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(1).OrdenC = "Codigo"
				End If
			Case "Novedades"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Producto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(1).OrdenC = "Codigo"

					Grupo.AGrupoRep(2).Campo = "Detalle"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(2).OrdenC = "Codigo"
				End If
			Case "Votaciones"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Asamblea"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(1).OrdenC = "Codigo"

					Grupo.AGrupoRep(2).Campo = "Votacion"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(2).OrdenC = "Codigo"

					Grupo.AGrupoRep(3).Campo = "Voto"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
					Grupo.AGrupoRep(3).OrdenC = "Codigo"
				End If
            Case Else
                Cl_FuncionesForms.NoCampo()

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
            Case "Asambleas"
                Select Case Pnivel.CboNivel.Text
                    Case "Asamblea"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAsambleas.DatIdFecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"
                    Case ""

                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Facturacion", "Facturacion Local"
                Select Case Pnivel.CboNivel.Text
                    Case "Producto"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblLocales.IntTipoLocal"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Inmuebles"
                Select Case Pnivel.CboNivel.Text
                    Case "Arrendatario"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrArrendatario"
                    Case "Propietario"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrPropietario"
                    Case "Propietarios"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblLocalesPropietarios.StrPropietario"
                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblLocales.IntTipoLocal"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Novedades"
                Select Case Pnivel.CboNivel.Text
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Producto"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblNovedades.IntDocumento"
                    Case "Detalle"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = ""
                        Pnivel.Combo.CboDatos.Visible = False

                    Case ""

                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Votaciones"
                Select Case Pnivel.CboNivel.Text
                    Case "Asamblea"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAsambleas.DatIdFecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Inmueble"
                        Pnivel.Combo.Tabla = "TblLocales"
                        Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"
                    Case "Votacion"
                        Pnivel.Combo.Tabla = "TblVotaciones"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblVotaciones.IntIdVotacion"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Voto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Votos")
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = ""
                        Pnivel.Combo.CboDatos.Visible = False

                    Case ""

                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select





    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Asambleas"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104415")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104415")
					HabilitaCampos()
				End If
			Case "Inmuebles"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104411")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104411")
					HabilitaCampos()
				End If
			Case "Novedades"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104412")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104412")
					HabilitaCampos()
				End If
			Case "Facturacion"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104413")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104413")
					HabilitaCampos()
				End If
			Case "Facturacion Local"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104414")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104414")
					HabilitaCampos()
				End If
			Case "Votaciones"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104416")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104416")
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
	End Sub
End Class