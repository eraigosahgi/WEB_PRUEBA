Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmICostos
	Private CtrlForma As Ctrl_ICostos
	Public Permisos As CL_Permisos = New CL_Permisos()
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_ICostos(Me)

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.PermisosInforme("10422", Informe)
            Case 4
                Cl_Versiones.PermisosInforme("40422", Informe)
            Case Else
        End Select
        'Informe.CboInforme.Properties.Items.Add("Utilidad Operativa")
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
        MostrarFiltro1(False, 0)
        'MostrarTexto1(True, 0)

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Utilidad Operativa"
				MostrarFiltro1(True, 0)
				'MostrarTexto1(True, 0)


			Case Else
				Cl_FuncionesForms.NoInforme()
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)

	End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
			Case "Utilidad Operativa"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Producto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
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
            Case "Utilidad Operativa"
                Pnivel.CboOrdenC.Properties.Items.Add("Cantidad")
                Pnivel.CboOrdenC.Properties.Items.Add("VrTotal")
                Pnivel.CboOrdenC.Properties.Items.Add("CostoTotal")
                Pnivel.CboOrdenC.Properties.Items.Add("UtTotal")
                Pnivel.CboOrdenC.Properties.Items.Add("Porcentaje")
                Select Case Pnivel.CboNivel.Text
                    Case "Producto"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")
                    Case "Linea"
                        Pnivel.Combo.Tabla = "TblLineas"
                        Pnivel.Combo.LblNombre.Text = "TblProductos.StrLinea"
                    Case "Grupo"
                        Pnivel.Combo.Tabla = "TblGrupos"
                        Pnivel.Combo.LblNombre.Text = "TblProductos.StrGrupo"
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Unidad"
                        Pnivel.Combo.Tabla = "TblUnidades"
                        Pnivel.Combo.LblNombre.Text = "TblUnidades.StrIdUnidad"
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                    Case "VendedorDetalle"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedoresDetalle.StrIdVendedor"
                    Case "Bodega"
                        Pnivel.Combo.Tabla = "TblBodegas"
                        Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
                    Case "BodegaDet"
                        Pnivel.Combo.Tabla = "TblBodegas"
                        Pnivel.Combo.LblNombre.Text = "TblBodegasDet.IntIdBodega"
                    Case Cl_VariablesGlobales.TerParametro1
                        Pnivel.Combo.Tabla = "TblTerParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"
                    Case Cl_VariablesGlobales.TerParametro2
                        Pnivel.Combo.Tabla = "TblTerParametro2"
						Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro"
					Case "CCosto"
						Pnivel.Combo.Tabla = "TblCCosto"
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto"
					Case "SubCCosto"
						Pnivel.Combo.Tabla = "TblSubCCosto"
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto"
					Case "Sucursal"
						Pnivel.Combo.Tabla = "TblSucursales"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal"
                    Case "Lote"
                        Pnivel.Combo.Tabla = "TblLotes"
                        Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote"
                    Case "Ciudad"
                        Pnivel.Combo.Tabla = "TblCiudades"
                        Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad "
                    Case "Dependencia"
                        Pnivel.Combo.Tabla = "TblDependencias"
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado"
                    Case "Zona"
                        Pnivel.Combo.Tabla = "TblZonas"
                        Pnivel.Combo.LblNombre.Text = "TblZonas.strIdzona"
                    Case ""

                    Case Else

                        Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)



                End Select

            Case Else
                Cl_FuncionesForms.NoInforme()
                Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)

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
                ChkFiltro1.Text = "Solo Kardex"
            Case Else
        End Select
        ChkFiltro1.Visible = Pmostrar

    End Sub

    Private Sub MostrarTexto1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo
            Case 0
                LblTexto1.Text = "Solo Kardex"
            Case Else
        End Select
        LblTexto1.Visible = Pmostrar
        TxtTexto1.Visible = Pmostrar

	End Sub
    ''' <summary>
    ''' Valida los permisos del informe seleccionado.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ValidaPermisos()



        Select Case Informe.CboInforme.Text
            Case "Utilidad Operativa"
                Select Case Cl_VariablesGlobales.IdAplicativo
                    Case 1
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104221")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("104221")
                            HabilitaCampos()
                        End If
                    Case 4
                        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404221")
                        If CBool(Permisos.Gestion.Tag) = False Then
                            Informe.CargarPermisos("404221")
                            HabilitaCampos()
                        End If

                End Select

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