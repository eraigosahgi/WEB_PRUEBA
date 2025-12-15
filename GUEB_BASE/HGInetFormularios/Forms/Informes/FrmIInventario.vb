Imports FworkHgi
Imports System.Threading
Public Class FrmIInventario
	Public MiFuncionesForms As New Cl_FuncionesForms(Me)
	Private CtrlForma As Ctrl_Inventarios
	Public Permisos As CL_Permisos = New CL_Permisos()
	Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_Inventarios(Me)
		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 1
				Cl_Versiones.PermisosInforme("10413", Informe)
			Case 4
				Cl_Versiones.PermisosInforme("40413", Informe)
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
	Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
		If e.KeyCode = Keys.F11 Then

		End If
	End Sub

	Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
		Try
			Cl_FuncionesForms.CursorEspera(Me)
			CtrlForma.GenerarInforme()
			Cl_FuncionesForms.CursorNoEspera(Me)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub


	Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
		RgTipo1.Visible = False
		RgTipo2.Visible = False
		Cl_VariablesGlobales.GStrCampoClave1 = Nothing
		Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
		Informe.CboPlantilla.Text = ""
		ChkFiltro1.Visible = False
		ChkFiltro2.Visible = False
		ChkFiltro3.Visible = False
		ChkFiltro4.Visible = False

		LblColumna1.Visible = False
		CboColumna1.Visible = False
		CboColumna1.Text = ""

		LblCombo2.Visible = False
		CboColumna2.Visible = False
		CboColumna2.Text = ""

		LblCombo3.Visible = False
		CboColumna3.Visible = False
		CboColumna3.Text = ""
		CboColumna4.Visible = False



		LblTexto1.Visible = False
		TxtTexto1.Visible = False



		Intervalo1.OptIntervalo.Enabled = False
		Intervalo1.OptIntervalo.SelectedIndex = 0

		'Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Diferencias en Físico", "Diferencias en Físico Por Fecha"
				MostrarFiltro1(True, 4)
				MostrarFiltro2(True, 3)
				MostrarFiltro3(True, 4)
				With RgTipo1
					.Visible = True
					.Properties.Items(0).Description = "Faltantes"
					.Properties.Items(1).Description = "Sobrantes"
					.Properties.Items(2).Description = "Ambos"
					.Properties.Items(2).Enabled = True
				End With

			Case "Kardex"
				MostrarFiltro1(True, 5)
				Intervalo1.OptIntervalo.Enabled = True
				'GrupoReporte.VItems1 = 5

			Case "Rotación de Inventarios"
				Intervalo1.OptIntervalo.Enabled = True
			Case "Productos Sin Movimiento"
				MostrarFiltro1(True, 2)
				MostrarTexto1(True, 2)


			Case "Máximos y Mínimos"
				With RgTipo1
					.Visible = True
					.Properties.Items(0).Description = "Debajo del Mín"
					.Properties.Items(1).Description = "Sobre el Máx"
					.Properties.Items(2).Description = "Todos"
					'    .Properties.Items(2).Enabled = False


				End With
				With RgTipo2
					.Visible = True


				End With


				MostrarTexto1(True, 1)
				MostrarFiltro1(True, 1)
				MostrarFiltro2(True, 0)
				MostrarFiltro3(True, 1)
				MostrarFiltro4(True, 1)
			Case "Saldos"
				MostrarFiltro1(True, 0)
				MostrarFiltro2(True, 0)
				MostrarFiltro3(True, 0)
				MostrarFiltro4(True, 0)
				MostrarCombo1(True, 0)
				MostrarCombo2(True, 0)
				MostrarCombo3(True, 0)
				MostrarCombo4(True, 0)
				MostrarTexto1(True, 0)
			Case "Ensamble"
				MostrarCombo1(True, 1)
			Case "Saldos Vs Pedidos"
				MostrarFiltro1(True, 3)
				MostrarFiltro2(True, 1)
				MostrarFiltro3(True, 3)
			Case "Movimiento"
				Intervalo1.OptIntervalo.Enabled = True
			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)
	End Sub
	Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
		Informe.Titulo.Text = Pinforme
		Select Case Pinforme
			Case "Diferencias en Físico", "Diferencias en Físico Por Fecha"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Bodega"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro2.Checked = True
				End If
				'se valida para activar la fecha cuando  es el informe de diferencia en fisico por fecha
				If Pinforme = "Diferencias en Físico Por Fecha" Then
					Intervalo1.ActivarIntervalo(2)
					Intervalo1.FechaI.EditValue = Date.Now.Date
					Intervalo1.FechaF.EditValue = Date.Now.Date
				End If


			Case "Kardex"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					If Cl_VariablesGlobales.CostoXBodega = 1
						Grupo.AGrupoRep(1).Campo = "Bodega"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = Cl_FuncionesBD.GetDefectoTabla("TblBodegas")
						Grupo.AGrupoRep(2).Campo = "Producto"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(3).Campo = "Documento"
						Grupo.AGrupoRep(3).Muestra = True
						Grupo.AGrupoRep(3).Texto = "*"
					Else
						Grupo.AGrupoRep(1).Campo = "Producto"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If
				End If
			Case "Productos Sin Movimiento"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Transaccion"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Saldos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Bodega"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					ChkFiltro1.Checked = True
					ChkFiltro2.Checked = True
					ChkFiltro4.Checked = True
					CboColumna4.EditValue = "Costo"
					TxtTexto1.EditValue = 0
				End If

			Case "Ultimo Costo"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Bodega"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If

			Case "Máximos y Mínimos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Bodega"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					TxtTexto1.EditValue = 3
					ChkFiltro3.Checked = True
				End If
			Case "Rotación de Inventarios"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Bodega"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					TxtTexto1.EditValue = 3
				End If
			Case "Ensamble"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Producto"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Componente"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
				End If
			Case "Saldos Vs Pedidos"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Linea"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(4).Campo = "Transaccion"
					Grupo.AGrupoRep(4).Muestra = False
					Grupo.AGrupoRep(4).Texto = "*"
				End If
			Case "Movimiento"
				If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
					Grupo.AGrupoRep(1).Campo = "Bodega"
					Grupo.AGrupoRep(1).Muestra = True
					Grupo.AGrupoRep(1).Texto = "*"
					Grupo.AGrupoRep(2).Campo = "Producto"
					Grupo.AGrupoRep(2).Muestra = True
					Grupo.AGrupoRep(2).Texto = "*"
					Grupo.AGrupoRep(3).Campo = "Documento"
					Grupo.AGrupoRep(3).Muestra = True
					Grupo.AGrupoRep(3).Texto = "*"
					Grupo.AGrupoRep(4).Campo = "Lote"
					Grupo.AGrupoRep(4).Muestra = True
					Grupo.AGrupoRep(4).Texto = "*"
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
			Case "Diferencias en Físico", "Diferencias en Físico Por Fecha"
				Select Case Pnivel.CboNivel.Text
					Case ""
					Case "Linea"
						Pnivel.Combo.Tabla = "TblLineas"
						Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGrupos"
						Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "Imprimir"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblFisicoInf.IntImprimir"
						Pnivel.Combo.CboDatos.Visible = False
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblFisicoInf.IntBodega"
					Case Cl_VariablesGlobales.DesLote
						Pnivel.Combo.Tabla = "QryLotes"
						Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrLote"
					Case Cl_VariablesGlobales.DesTalla
						Pnivel.Combo.Tabla = "TblTallas"
						Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrTalla"
					Case Cl_VariablesGlobales.DesColor
						Pnivel.Combo.Tabla = "TblColores"
						Pnivel.Combo.LblNombre.Text = "TblFisicoInf.StrColor"

					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
			Case "Kardex"

				Pnivel.CboOrdenC.Properties.Items.Add("Fecha")
				Select Case Pnivel.CboNivel.Text
					Case "Transaccion"
						Pnivel.Combo.Tabla = "TblTransacciones"
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
					Case "Terceros"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrTercero"
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntBodega"
					Case "Linea"
						Pnivel.Combo.Tabla = "TblLineas"
						Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"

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

					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGrupos"
						Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case Cl_VariablesGlobales.DesLote
						Pnivel.Combo.Tabla = "TblLotes"
						Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote"
					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case "CCosto"
						Pnivel.Combo.Tabla = "TblCcosto"
						Pnivel.Combo.LblNombre.Text = "TblCcosto.StrIdCcosto"
					Case "Moneda"
						Pnivel.Combo.Tabla = "TblMonedas"
						Pnivel.Combo.LblNombre.Text = "TblMonedas.StrIdMoneda"
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						'Cl_FuncionesForms.MensajeCritico("Campo no definido para el informe " & Pnivel.CboNivel.Text)

						Pnivel.CboNivel.Text = ""
						Pnivel.ChkMuestra.Checked = False
						Pnivel.Combo.TxtClave.Text = ""


				End Select
			Case "Productos Sin Movimiento", "Movimiento"
				Pnivel.CboOrdenC.Properties.Items.Add("Fecha")
				Select Case Pnivel.CboNivel.Text
					Case "Transaccion"
						Pnivel.Combo.Tabla = "TblTransacciones"
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
					Case "Terceros"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrTercero"
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntBodega"
					Case "Linea"
						Pnivel.Combo.Tabla = "TblLineas"
						Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGrupos"
						Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case Cl_VariablesGlobales.DesLote
						Pnivel.Combo.Tabla = "QryLotes"
						Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote"

					Case Cl_VariablesGlobales.DesColor
						Pnivel.Combo.Tabla = "TblColores"
						Pnivel.Combo.LblNombre.Text = "TblColores.StrIdColor"

					Case Cl_VariablesGlobales.DesTalla
						Pnivel.Combo.Tabla = "TblTallas"
						Pnivel.Combo.LblNombre.Text = "TblTallas.StrIdTalla"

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

					Case "SKU"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblLotes.StrSKU"
						Pnivel.Combo.CboDatos.Visible = False

					Case "Documento"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntDocumento"
						Pnivel.Combo.CboDatos.Visible = False
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()


				End Select
			Case "Máximos y Mínimos"
				Select Case Pnivel.CboNivel.Text
					Case ""
					Case "Linea"
						Pnivel.Combo.Tabla = "TblLineas"
						Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGrupos"
						Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblMaxmininf.StrProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblMaxmininf.IntBodega"
					Case "Tipo"
						Pnivel.Combo.Tabla = "TblTipos"
						Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo"
					Case "Proveedor"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblProveedores.StrIdTercero"
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
			Case "Saldos", "Rotación de Inventarios", "Ultimo Costo"
				Pnivel.CboOrdenC.Properties.Items.Add("Cantidad")
				Select Case Pnivel.CboNivel.Text
					Case "Clase"
						Pnivel.Combo.Tabla = "TblClases"
						Pnivel.Combo.LblNombre.Text = "TblClases.StrIdClase"
					Case "CodAlterno"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrCodAlterno"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
					Case "Estado"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblProductos.IntVigente"
						Pnivel.Combo.CboDatos.Visible = False

					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGrupos"
						Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
					Case "Linea"
						Pnivel.Combo.Tabla = "TblLineas"
						Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
					Case Cl_VariablesGlobales.DesLote
						Pnivel.Combo.Tabla = "TblLotes"
						Pnivel.Combo.Tabla = "QryLotes"
						'Pnivel.Combo.LblNombre.Text = "QrySaldosInv.StrLote"
						Pnivel.Combo.LblNombre.Text = "TblLotes.StrLote"
					Case "LoteFecha"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblLotes.DatVencimiento"
						Pnivel.Combo.TxtClave.Width = 70
						Pnivel.Combo.CboDatos.Visible = False

					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")

					Case "Proveedor"
						Pnivel.Combo.Tabla = "TblTerceros"
						Pnivel.Combo.LblNombre.Text = "TblProveedores.StrIdTercero"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")


					Case "ProductoEn"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "Tarifa Iva"
						Pnivel.Combo.Tabla = "TblIvas"
						Pnivel.Combo.LblNombre.Text = "TblIvas.IntIdIva"

					Case "Tipo"
						Pnivel.Combo.Tabla = "TblTipos"
						Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo"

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

					Case "SKU"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblLotes.StrSKU"
						Pnivel.Combo.CboDatos.Visible = False

					Case Cl_VariablesGlobales.DesTalla
						Pnivel.Combo.Tabla = "TblTallas"
						Pnivel.Combo.LblNombre.Text = "TblTallas.StrIdTalla"
					Case Cl_VariablesGlobales.DesColor
						Pnivel.Combo.Tabla = "TblColores"
						Pnivel.Combo.LblNombre.Text = "TblColores.StrIdColor"
					Case "Ubicacion", "Ubic_Lote", "UbicacionInv"
						Pnivel.Combo.Tabla = "tblubicaciones"
						Pnivel.Combo.LblNombre.Text = "tblubicaciones.StrIdUbicacion"
					Case "Transaccion"
						Pnivel.Combo.Tabla = "TblTransacciones"
						Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion"

					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
			Case "Ensamble"
				Pnivel.CboOrdenC.Properties.Items.Add("Cantidad")
				Pnivel.CboOrdenC.Properties.Items.Add("Ensamble")
				Select Case Pnivel.CboNivel.Text
					Case "Componente"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblComponentes.StrIdProducto"
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"

					Case "Tipo"
						Pnivel.Combo.Tabla = ""
						Pnivel.Combo.LblNombre.Text = "TblEnsamble.IntTipo"


					Case ""


					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select
			Case "Saldos Vs Pedidos"
				'Pnivel.CboOrdenC.Properties.Items.Add("Cantidad")
				Select Case Pnivel.CboNivel.Text

					Case "Linea"
						Pnivel.Combo.Tabla = "TblLineas"
						Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
					Case "Grupo"
						Pnivel.Combo.Tabla = "TblGrupos"
						Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
					Case "Producto"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "ProductoPpal"
						Pnivel.Combo.Tabla = "TblProductos"
						Pnivel.Combo.LblNombre.Text = "TblEnsamble.StrProductoPpal"
						Pnivel.CboOrdenC.Properties.Items.Add("Orden")
					Case "Bodega"
						Pnivel.Combo.Tabla = "TblBodegas"
						Pnivel.Combo.LblNombre.Text = "TblBodegas.IntIdBodega"
					Case "Transaccion"
						Pnivel.Combo.Tabla = "TblTransacciones"
						Pnivel.Combo.LblNombre.Text = ""

					Case "Ubicacion"
						Pnivel.Combo.Tabla = "tblubicaciones"
						Pnivel.Combo.LblNombre.Text = "tblubicaciones.StrIdUbicacion"

					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()

				End Select

			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select




	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">0: Saldos , 1: Maximos y Minimos, 2: Prod sin Movimiento, , 3: Saldos Vs Pedidos, 4: Diferencias en Fisico, 5: Kardex</param>
	''' <remarks></remarks>
	Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro1
			.SuperTip = Cl_Versiones.GetHgiSuperToolTip("")
			Select Case PTipo
				Case 0
					.Text = "Saldo Positivo"
				Case 1
					.Text = "Incluye Pedidos"
				Case 2
					.Text = "Solo Saldos"
				Case 3
					.Text = "Solo Pedidos"
				Case 4
					.Text = "Fisico"
					.SuperTip = Cl_Versiones.GetHgiSuperToolTip("Genera informe únicamente con los productos registrados en la toma física")
				Case 5
					.Text = "Solo Cantidad"
					.SuperTip = Cl_Versiones.GetHgiSuperToolTip("Genera informe de kardex no valorizado")
			End Select
			.Visible = Pmostrar
		End With





	End Sub
	Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro2
			Select Case PTipo
				Case 0
					.Text = "Saldo Negativo"
				Case 1
					.Text = "Dif Negativa"
				Case 3
					.Text = "Solo Diferencias"
					.SuperTip = Cl_Versiones.GetHgiSuperToolTip("Genera informe solo con las diferencias encontradas")

			End Select
			.Visible = Pmostrar


		End With

	End Sub
	Private Sub MostrarFiltro3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo
			Case 0
				ChkFiltro3.Text = "Sin Saldo"
			Case 1
				ChkFiltro3.Text = "Saldo Positivo"
			Case 3
				ChkFiltro3.Text = "Componentes"
			Case 4
				ChkFiltro3.Text = "Observaciones"

		End Select
		ChkFiltro3.Visible = Pmostrar

	End Sub
	Private Sub MostrarFiltro4(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo
			Case 0
				ChkFiltro4.Text = "Valoriza"
			Case 1
				ChkFiltro4.Text = "Reorden + Mínimo"

		End Select
		ChkFiltro4.Visible = Pmostrar

	End Sub
	Private Sub MostrarCombo1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo

			Case 0
				With CboColumna1
					.Properties.Items.Clear()
					.Properties.Items.Add("")
					.Properties.Items.Add("CodAlterno")
					.Properties.Items.Add("Ean")
					.Properties.Items.Add("Grupo")
					.Properties.Items.Add("Unidad")
					.Properties.Items.Add("Lote")
					.Properties.Items.Add("Ubicacion")
					.Properties.Items.Add("Ubic_Lote")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato1)
					.Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"))
					.Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto"))
					.Text = ""
				End With

			Case 1

				With CboColumna1
					.Properties.Items.Clear()
					.Properties.Items.Add("")
					.Properties.Items.Add("Ubicacion")
				End With
		End Select
		LblColumna1.Visible = Pmostrar
		CboColumna1.Visible = Pmostrar

	End Sub
	Private Sub MostrarCombo2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo

			Case 0
				With CboColumna2
					.Properties.Items.Clear()
					.Properties.Items.Add("")
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Precio1")
					.Properties.Items.Add("Precio2")
					.Properties.Items.Add("Precio3")
					.Properties.Items.Add("Precio4")
					.Properties.Items.Add("Precio5")
					.Properties.Items.Add("Precio6")
					.Properties.Items.Add("Precio7")
					.Properties.Items.Add("Precio8")
					.Properties.Items.Add("PrecioCompra")
					.Properties.Items.Add("Ubicacion")
					.Text = ""
				End With





		End Select
		LblCombo2.Visible = Pmostrar
		CboColumna2.Visible = Pmostrar

	End Sub
	Private Sub MostrarCombo3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo

			Case 0
				With CboColumna3
					.Properties.Items.Clear()
					.Properties.Items.Add("")
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Precio1")
					.Properties.Items.Add("Precio2")
					.Properties.Items.Add("Precio3")
					.Properties.Items.Add("Precio4")
					.Properties.Items.Add("Precio5")
					.Properties.Items.Add("Precio6")
					.Properties.Items.Add("Precio7")
					.Properties.Items.Add("Precio8")
					.Properties.Items.Add("PrecioCompra")
					.Properties.Items.Add("Ubicacion")
					.Text = ""
				End With





		End Select
		LblCombo3.Visible = Pmostrar
		CboColumna3.Visible = Pmostrar

	End Sub
	Private Sub MostrarCombo4(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo

			Case 0
				With CboColumna4
					.Properties.Items.Clear()
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Precio1")
					.Properties.Items.Add("Precio2")
					.Properties.Items.Add("Precio3")
					.Properties.Items.Add("Precio4")
					.Properties.Items.Add("Precio5")
					.Properties.Items.Add("Precio6")
					.Properties.Items.Add("Precio7")
					.Properties.Items.Add("Precio8")
					.Properties.Items.Add("PrecioCompra")
					.Properties.Items.Add("Ubicacion")
				End With





		End Select
		'LblCombo4.Visible = Pmostrar
		CboColumna4.Visible = Pmostrar

	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="Pmostrar"></param>
	''' <param name="PTipo">1: Maximos y Minimos, 2: Prod sin Movimiento </param>
	''' <remarks></remarks>
	Private Sub MostrarTexto1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)

		Select Case PTipo
			Case 0
				LblTexto1.Text = "Cantidad < "
				TxtTexto1.EditValue = 0
			Case 1
				LblTexto1.Text = "Prom Meses "
				TxtTexto1.EditValue = 3
			Case 2
				LblTexto1.Text = "Dias "
				TxtTexto1.EditValue = 0


		End Select
		LblTexto1.Visible = Pmostrar
		TxtTexto1.Visible = Pmostrar

	End Sub

	Private Sub RgTipo2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgTipo2.SelectedIndexChanged
		If RgTipo2.EditValue = 3 Then
			HgiGroup1.Visible = True
		Else
			HgiGroup1.Visible = False
		End If

	End Sub

	Private Sub TblTabla_TeclaEnter(Sender As Object) Handles TblTabla.TeclaEnter
		TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTabla.TxtClave.Text) + 1
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Diferencias en Físico"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104134")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104134")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404134")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404134")
							HabilitaCampos()
						End If
					Case Else
				End Select
			Case "Diferencias en Físico Por Fecha"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041392")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("1041392")
					HabilitaCampos()
				End If

			Case "Kardex"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104131")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104131")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404131")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404131")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Rotación de Inventarios"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104135")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104135")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404135")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404135")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Productos Sin Movimiento"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104136")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104136")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404136")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404136")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Máximos y Mínimos"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104133")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104133")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404133")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404133")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Saldos"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104132")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104132")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404132")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404132")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Ultimo Costo"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041391")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("1041391")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404138")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404138")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Ensamble"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104137")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104137")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404137")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404137")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Saldos Vs Pedidos"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104138")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104138")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404138")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404138")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Movimiento"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104139")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104139")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404139")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404139")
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
			HgiGroup1.Enabled = False
		Else
			GrupoReporte.Enabled = True
			GroupBox1.Enabled = True
			HgiGroup1.Enabled = True
		End If

		If CBool(Permisos.Consultar.Tag) = False Then
			Intervalo1.Enabled = False
		Else
			Intervalo1.Enabled = True
		End If
	End Sub
End Class