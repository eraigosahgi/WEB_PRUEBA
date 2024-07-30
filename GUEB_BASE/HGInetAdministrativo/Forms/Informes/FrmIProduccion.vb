Imports FworkHgi
Imports System.Threading
Public Class FrmIProduccion
	Public MiFuncionesForms As New Cl_FuncionesForms(Me)
	Public Permisos As CL_Permisos = New CL_Permisos()
    Private CtrlForma As Ctrl_IProduccion
    Friend ChkFiltro2 As Object

    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IProduccion(Me)
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.PermisosInforme("10416", Informe)

            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select


        GrupoReporte.frm = Me


    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Informe.CboInforme.Focus()

    End Sub
    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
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

        LblColumna1.Visible = False
        CboColumna1.Visible = False
        CboColumna1.Text = ""

        Intervalo.OptIntervalo.Enabled = False
		Intervalo.OptIntervalo.SelectedIndex = 0

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Explosion de Materiales"
                'CtrlForma.MostrarFiltro1A(True, 4)

            Case "Produccion vs Ensamble"
                Intervalo.OptIntervalo.Enabled = True

            Case Else
				Cl_FuncionesForms.NoCampo()
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)
	End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
			Case "Explosion de Materiales"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Tercero"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Pedido"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Producto"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
				End If


				Intervalo.ActivarIntervalo(0)
				Intervalo.ActivarIntervalo(1)
                Intervalo.ActivarIntervalo(2)

            Case "Produccion vs Ensamble"
                If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                    Grupo.AGrupoRep(1).Campo = "Transaccion"
                    Grupo.AGrupoRep(1).Muestra = True
                    Grupo.AGrupoRep(1).Texto = "*"
                    Grupo.AGrupoRep(2).Campo = "Documento"
                    Grupo.AGrupoRep(2).Muestra = True
                    Grupo.AGrupoRep(2).Texto = "*"
                    Grupo.AGrupoRep(3).Campo = "ProductoP"
                    Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                    Grupo.AGrupoRep(4).Campo = "ProductoSec"
                    Grupo.AGrupoRep(4).Muestra = True
                    Grupo.AGrupoRep(4).Texto = "*"

                    Intervalo.ActivarIntervalo(1)
                    Intervalo.Enabled = True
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

            Case "Explosion de Materiales"
                Pnivel.CboOrdenC.Properties.Items.Add("Saldo")

                Select Case Pnivel.CboNivel.Text
                    Case "Bodega"
                        Pnivel.Combo.Tabla = "TblBodegas"
                        Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
                    Case "Ciudad"
                        Pnivel.Combo.Tabla = "TblCiudades"
                        Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.IntTransaccion"
                    Case "Pedido"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrTercero"
                    Case "Producto"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")
                    Case "ProductoSec"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblProductosSec.StrIdProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")
                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                    Case "Linea"
                        Pnivel.Combo.Tabla = "TblLineas"
                        Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
                    Case "Grupo"
                        Pnivel.Combo.Tabla = "TblGrupos"
                        Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
                    Case "Serie"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrSerie"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Lote"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrLote"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Despacho"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDespachado.IntDocumento"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Dependencia"
                        Pnivel.Combo.Tabla = "TblDependencias"
                        'Pnivel1.Combo.LblNombre.Text = "TblSaldoPedidos.IntVinculado"
                        Pnivel.Combo.LblNombre.Text = "TblVinculados.IntIdVinculado"

                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
                    Case "TipoEvento"
                        Pnivel.Combo.Tabla = "TblTiposEvento"
                        Pnivel.Combo.LblNombre.Text = "TblTiposEvento.StrIdTipo"
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
                    Case "Gestion"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()



                End Select

            Case "Produccion vs Ensamble"

                Select Case Pnivel.CboNivel.Text
                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntidTransaccion"
                    Case "Documento"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
                    Case "ProductoP"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")
                    Case "ProductoSec"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblProductosSec.StrIdProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")
                    Case Else
                        Cl_FuncionesForms.NoCampo()

                End Select
            Case Else
                        Cl_FuncionesForms.NoCampo()

                End Select


    End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
            Case "Explosion de Materiales"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104161")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104161")
                    HabilitaCampos()
                End If
            Case "Produccion vs Ensamble"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104162")
                If CBool(Permisos.Gestion.Tag) = False Then
                    Informe.CargarPermisos("104162")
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