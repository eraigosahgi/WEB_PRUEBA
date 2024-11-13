Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Public Class FrmIPedidos
	Private CtrlForma As Ctrl_IPedidos
	Public Permisos As CL_Permisos = New CL_Permisos()
	Sub New(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		InitializeComponent()
		CtrlForma = New Ctrl_IPedidos(Me)
		Cl_Versiones.PermisosInforme("10414", Informe, obj_variables_globales)
		'Informe.CboInforme.Properties.Items.Add("Pendientes")
		GrupoReporte.frm = Me



	End Sub



	Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Intervalo.DesactivarIntervalos()


    End Sub




    Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.F11 Then

        End If
    End Sub







    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub









    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""


        ' Valida los permisos del informe seleccionado.
        ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Pendientes"
                'GrupoReporte.VItems1 = 5
                'GrFecha.Visible = True
                'MostrarFiltro(True, 0)
                LblColumna1.Visible = True

                With CboColumna1
                    ''.Properties.Items.Clear()
                    .Properties.Items.Add("Todos")
                    .Properties.Items.Add("Saldos")
                    .Properties.Items.Add("Cumplidos")
                    .Properties.Items.Add("Sobre Pedido")

                End With
                
                CboColumna1.Text = "Todos"
            Case Else

                'Cl_FuncionesForms.NoCampo()
        End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)

	End Sub

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Intervalo.DesactivarIntervalos()
        Select Case Pinforme
			Case "Pendientes"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Tercero"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Pedido"
					Grupo.AGrupoRep(3).Muestra = True
                    Grupo.AGrupoRep(3).Texto = "*"
                    CboColumna1.Text = "Todos"

                End If

				Intervalo.ActivarIntervalo(0)
				Intervalo.ActivarIntervalo(1)
				Intervalo.ActivarIntervalo(2)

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

            Case "Pendientes"
                Pnivel.CboOrdenC.Properties.Items.Add("Saldo")
                Select Case Pnivel.CboNivel.Text
                    Case "Bodega"
                        Pnivel.Combo.Tabla = "TblBodegas"
                        Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
                    Case "Ciudad"
                        Pnivel.Combo.Tabla = "TblCiudades"
                        Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"

                    Case "Clase"
                        Pnivel.Combo.Tabla = "TblClases"
                        Pnivel.Combo.LblNombre.Text = "TblClases.StridClase"

                    Case "CCosto"
                        Pnivel.Combo.Tabla = "TblCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblCCosto.StridCCosto"

                    Case "Sub CCosto"
                        Pnivel.Combo.Tabla = "TblSubCCosto"
                        Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StridSubCCosto"

                    Case "Transaccion"
                        Pnivel.Combo.Tabla = "TblTransacciones"
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.IntTransaccion"
                    Case "Pedido"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.IntDocumento"
                        Pnivel.CboOrdenC.Properties.Items.Add("Fecha")
                        Pnivel.Combo.CboDatos.Visible = False

                    Case "Producto"
                        Pnivel.Combo.Tabla = "TblProductos"
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrProducto"
                        Pnivel.CboOrdenC.Properties.Items.Add("Orden")

                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrTercero"

                    Case "TerceroAux"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero"

                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTipos"
                        Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo"

                    Case "Vendedor"
                        Pnivel.Combo.Tabla = "TblVendedores"
                        Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                    Case "Linea"
                        Pnivel.Combo.Tabla = "TblLineas"
                        Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
                    Case "Grupo"
                        Pnivel.Combo.Tabla = "TblGrupos"
                        Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"

                    Case Cl_VariablesGlobales.DocParametro1
                        Pnivel.Combo.Tabla = "TblDocParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo"

                    Case Cl_VariablesGlobales.TerParametro1
                        Pnivel.Combo.Tabla = "TblTerParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdPParametro"

                    Case Cl_VariablesGlobales.ProdParametro1
                        Pnivel.Combo.Tabla = "TblProdParametro1"
                        Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrIDPParametro1"

                    Case Cl_VariablesGlobales.ProdParametro2
                        Pnivel.Combo.Tabla = "TblProdParametro2"
                        Pnivel.Combo.LblNombre.Text = "TblProdParametro2.StrIDPParametro"

                    Case Cl_VariablesGlobales.ProdParametro3
                        Pnivel.Combo.Tabla = "TblProdParametro3"
                        Pnivel.Combo.LblNombre.Text = "TblProdParametro3.StrIDPParametro"

                    Case Cl_VariablesGlobales.ProdParametro4
                        Pnivel.Combo.Tabla = "TblProdParametro4"
                        Pnivel.Combo.LblNombre.Text = "TblProdParametro4.StrIDPParametro"

                    Case Cl_VariablesGlobales.ProdParametro5
                        Pnivel.Combo.Tabla = "TblProdParametro5"
                        Pnivel.Combo.LblNombre.Text = "TblProdParametro5.StrIDPParametro"

                    Case Cl_VariablesGlobales.ProdParametro6
                        Pnivel.Combo.Tabla = "TblProdParametro6"
                        Pnivel.Combo.LblNombre.Text = "TblProdParametro6.StrIDPParametro"

                    Case "Serie"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrSerie"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Color"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrColor"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Talla"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblSaldoPedidos.StrTalla"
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
                    Case "Moneda"
                        Pnivel.Combo.Tabla = "TblMonedas"
                        Pnivel.Combo.LblNombre.Text = "TblMonedas.StridMoneda"
                    Case "Gestion"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()



                End Select

            Case Else
                Cl_FuncionesForms.NoCampo()

        End Select


    End Sub


    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub
    Private Sub MostrarFiltro(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        Select Case PTipo

            Case 0
                ' ChkFiltro1.Text = "Solo Saldos"
        End Select
        'ChkFiltro1.Visible = Pmostrar

    End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Pendientes"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104141")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("104141")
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