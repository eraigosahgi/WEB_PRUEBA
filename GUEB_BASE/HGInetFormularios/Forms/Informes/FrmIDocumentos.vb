Imports FworkHgi
Imports System.Threading
Public Class FrmIDocumentos
	Private CtrlForma As Ctrl_IDocumentos
	Public Permisos As CL_Permisos = New CL_Permisos()


	Sub New()
		InitializeComponent()
		CtrlForma = New Ctrl_IDocumentos(Me)
		Select Case Cl_VariablesGlobales.IdAplicativo
			Case 1
				Cl_Versiones.PermisosInforme("10411", Informe)
			Case 4
				Cl_Versiones.PermisosInforme("40411", Informe)
			Case Else
		End Select

		GrupoReporte.frm = Me


	End Sub
	Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		Informe.frm = Me
		Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
		Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
		Intervalo.OptIntervalo.SelectedIndex = 0
		Informe.CboInforme.Focus()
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
		ChkFiltro1.Visible = False
		ChkFiltro2A.Visible = False
		ChkFiltro3.Visible = False
		LblColumna1.Visible = False
		CboColumna1.Visible = False
		SpnAncho1.Visible = False
		LblColumna2.Visible = False
		CboColumna2.Visible = False
		SpnAncho2.Visible = False
		LblColumna3.Visible = False
		CboColumna3.Visible = False
		SpnAncho3.Visible = False
		LblColumna4.Visible = False
		CboColumna4.Visible = False
		SpnAncho4.Visible = False
		LblColumna5.Visible = False
		CboColumna5.Visible = False
		SpnAncho5.Visible = False
		LblColumna6.Visible = False
		CboColumna6.Visible = False
		SpnAncho6.Visible = False
		LblColumna7.Visible = False
		CboColumna7.Visible = False
		SpnAncho7.Visible = False
		LblColumna8.Visible = False
		CboColumna8.Visible = False
		SpnAncho8.Visible = False
		LblColumna9.Visible = False
		CboColumna9.Visible = False
		SpnAncho9.Visible = False

		'Valida los permisos del informe seleccionado.
		ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Documentos", "DocumentosT"
				'GrupoReporte.Niveles = 4
				LblColumna1.Visible = True
				CboColumna1.Visible = True
				LblColumna1.Text = "Col 3"

				LblColumna2.Visible = True
				CboColumna2.Visible = True
				LblColumna2.Text = "Col 6"

				LblColumna3.Visible = True
				CboColumna3.Visible = True
				LblColumna4.Visible = True
				CboColumna4.Visible = True
				LblColumna5.Visible = True
				CboColumna5.Visible = True
				LblColumna6.Visible = True
				CboColumna6.Visible = True
				LblColumna7.Visible = True
				CboColumna7.Visible = True
				LblColumna8.Visible = True
				CboColumna8.Visible = True
				LblColumna9.Visible = True
				CboColumna9.Visible = True
				With CboColumna1
					.Properties.Items.Clear()
					.Properties.Items.Add("Vence")
					.Properties.Items.Add("Doc Ref")
					.Properties.Items.Add("Pedido")
					.Properties.Items.Add("Referencia")
					.Properties.Items.Add("Referencia1")
					.Properties.Items.Add("Referencia2")
					.Properties.Items.Add("Referencia3")
				End With


				With CboColumna2
					.Properties.Items.Clear()
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Neto")
					.Properties.Items.Add("Documentos")
				End With

				With CboColumna3
					.Properties.Items.Clear()
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Dscto")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")
					.Properties.Items.Add("RetFte")
					.Properties.Items.Add("RetCree")
					.Properties.Items.Add("RetIva")
					.Properties.Items.Add("RetIca")
					.Properties.Items.Add("CostoA")
					.Properties.Items.Add("Neto")
					.Properties.Items.Add("Intereses")
				End With





				With CboColumna4
					.Properties.Items.Clear()
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("Dscto")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")
					.Properties.Items.Add("RetFte")
					.Properties.Items.Add("RetCree")
					.Properties.Items.Add("RetIva")
					.Properties.Items.Add("RetIca")
					.Properties.Items.Add("CostoA")
					.Properties.Items.Add("Neto")
					.Properties.Items.Add("Intereses")


				End With



				'With CboColumna5.Properties.Items
				'    .Clear()
				'    .Add("Valor")
				'    .Add("Dscto")
				'    .Add("SubTotal")
				'    .Add("Costo")
				'    .Add("Iva")
				'    .Add("RetFte")
				'    .Add("RetIva")
				'    .Add("RetIca")
				'    .Add("CostoA")
				'    .Add("Neto")
				'    .Add("Total")
				'    .Add("Intereses")
				'End With
				AgregarCamposColumna(CboColumna5)
				AgregarCamposColumna(CboColumna6)
				AgregarCamposColumna(CboColumna7)
				AgregarCamposColumna(CboColumna8)
				AgregarCamposColumna(CboColumna9)



				MostrarFiltro1(True, 3)
				MostrarFiltro2(True, 3)
				MostrarFiltro3(True, 1)


			Case "Detalle"
				LblColumna1.Visible = True
				CboColumna1.Visible = True
				SpnAncho1.Visible = True
				LblColumna1.Text = "Col 5"

				LblColumna2.Visible = True
				CboColumna2.Visible = True
				SpnAncho2.Visible = True
				LblColumna2.Text = "Col 6"

				LblColumna3.Visible = True
				CboColumna3.Visible = True
				SpnAncho3.Visible = True
				LblColumna3.Text = "Col 7"

				LblColumna4.Visible = True
				CboColumna4.Visible = True
				SpnAncho4.Visible = True
				LblColumna4.Text = "Col 8"


				LblColumna5.Visible = True
				CboColumna5.Visible = True
				SpnAncho5.Visible = True
				LblColumna5.Text = "Col 9"

				LblColumna6.Visible = True
				CboColumna6.Visible = True
				SpnAncho6.Visible = True
				LblColumna6.Text = "Col 10"

				LblColumna7.Visible = True
				CboColumna7.Visible = True
				SpnAncho7.Visible = True
				LblColumna8.Visible = True
				CboColumna8.Visible = True
				SpnAncho8.Visible = True
				LblColumna9.Visible = True
				CboColumna9.Visible = True
				SpnAncho9.Visible = True

				With CboColumna1
					.Properties.Items.Clear()
					.Properties.Items.Add("Tercero")
					.Properties.Items.Add("Detalle")
					.Properties.Items.Add("Observacion")
				End With
				With CboColumna2
					.Properties.Items.Clear()
					.Properties.Items.Add("Cantidad")
					.Properties.Items.Add("Factor")
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("")
				End With
				With CboColumna3
					.Properties.Items.Clear()
					.Properties.Items.Add("Factor")
					.Properties.Items.Add("VrUnitario")
					.Properties.Items.Add("Terceros")
					.Properties.Items.Add("Valor")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")
					.Properties.Items.Add("Descuento")
					.Properties.Items.Add("ImptoPlastico")
					.Properties.Items.Add("")
				End With
				With CboColumna4
					.Properties.Items.Clear()
					.Properties.Items.Add("Factor")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")
					.Properties.Items.Add("Descuento")
					.Properties.Items.Add("ImptoPlastico")
					.Properties.Items.Add("")
				End With
				With CboColumna5
					.Properties.Items.Clear()
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")
					.Properties.Items.Add("Costo")
					.Properties.Items.Add("Cantidad")
					.Properties.Items.Add("Factor")
					.Properties.Items.Add("Total")
					.Properties.Items.Add("Telefono")
					.Properties.Items.Add("Fax")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Descuento")
					.Properties.Items.Add("ImptoPlastico")
					.Properties.Items.Add("")

				End With
				With CboColumna6
					.Properties.Items.Clear()
					.Properties.Items.Add("Factor")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")
					.Properties.Items.Add("Total")
					.Properties.Items.Add("Telefono")
					.Properties.Items.Add("Fax")
					.Properties.Items.Add("ImptoPlastico")
					.Properties.Items.Add("")

				End With
				With CboColumna7
					.Properties.Items.Clear()
					.Properties.Items.Add("Email")
					.Properties.Items.Add("Celular")
					.Properties.Items.Add("Ref1")
					.Properties.Items.Add("Ref2")
					.Properties.Items.Add("Ref3")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato1)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato3)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie1)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie2)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie3)
					.Properties.Items.Add("Fecha1")
					.Properties.Items.Add("Fecha2")
					.Properties.Items.Add("Peso")
					.Properties.Items.Add("ImptoPlastico")
					.Properties.Items.Add("")

				End With
				With CboColumna8
					.Properties.Items.Clear()
					.Properties.Items.Add("Email")
					.Properties.Items.Add("Celular")
					.Properties.Items.Add("Ref1")
					.Properties.Items.Add("Ref2")
					.Properties.Items.Add("Ref3")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato1)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato3)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie1)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie2)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie3)
					.Properties.Items.Add("Fecha1")
					.Properties.Items.Add("Fecha2")
					.Properties.Items.Add("Peso")
					.Properties.Items.Add("")

				End With
				With CboColumna9
					.Properties.Items.Clear()
					.Properties.Items.Add("Email")
					.Properties.Items.Add("Celular")
					.Properties.Items.Add("Ref1")
					.Properties.Items.Add("Ref2")
					.Properties.Items.Add("Ref3")
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato1)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato2)
					.Properties.Items.Add(Cl_VariablesGlobales.ProdDato3)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie1)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie2)
					.Properties.Items.Add(Cl_VariablesGlobales.Serie3)
					.Properties.Items.Add("Fecha1")
					.Properties.Items.Add("Fecha2")
					.Properties.Items.Add("Peso")
					.Properties.Items.Add("")
				End With

				'ChkTerceros1.Visible = True
				MostrarFiltro1(True, 0)
				MostrarFiltro2(True, 0)
				'GrupoReporte.VItems1 = 6
			Case "DetalleT"
				LblColumna1.Visible = True
				CboColumna1.Visible = True
				LblColumna1.Text = "Col 2"
				LblColumna2.Visible = True
				CboColumna2.Visible = True
				LblColumna2.Text = "Col 3"

				With CboColumna1
					.Properties.Items.Clear()
					.Properties.Items.Add("Cantidad")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Total")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")

				End With

				With CboColumna2
					.Properties.Items.Clear()
					.Properties.Items.Add("Cantidad")
					.Properties.Items.Add("SubTotal")
					.Properties.Items.Add("Total")
					.Properties.Items.Add("Iva")
					.Properties.Items.Add("Impuesto1")
					.Properties.Items.Add("Impuesto2")

				End With

				With CboColumna3
					.Properties.Items.Clear()
				End With
				With CboColumna4
					.Properties.Items.Clear()
				End With
				With CboColumna5
					.Properties.Items.Clear()
				End With
				With CboColumna6
					.Properties.Items.Clear()
				End With
				With CboColumna7
					.Properties.Items.Clear()
				End With
				With CboColumna8
					.Properties.Items.Clear()
				End With
				With CboColumna9
					.Properties.Items.Clear()
				End With


				'ChkTerceros1.Visible = True
				MostrarFiltro1(True, 0)
				MostrarFiltro2(True, 0)
				'GrupoReporte.VItems1 = 6

			Case "Consecutivos"
				MostrarFiltro1(True, 1)
				'GrupoReporte.VItems1 = 4
			Case "Cuadre"
				LblColumna1.Visible = True
				CboColumna1.Visible = True
				LblColumna1.Text = "Col 6"
				MostrarFiltro1(True, 4)
				MostrarFiltro2(True, 4)

				With CboColumna1
					.Properties.Items.Clear()
					.Properties.Items.Add("Total")
					.Properties.Items.Add("Neto")

				End With
				'GrupoReporte.VItems1 = 4
			Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
				LblColumna6.Visible = True
				CboColumna6.Visible = True
				'LblColumna7.Visible = True
				'CboColumna7.Visible = True
				'LblColumna8.Visible = True
				'CboColumna8.Visible = True
				'LblColumna9.Visible = True
				'CboColumna9.Visible = True

				AgregarCamposColumna6Comprobantediario(CboColumna6)
				AgregarCamposColumna(CboColumna7)
				AgregarCamposColumna(CboColumna8)
				AgregarCamposColumna(CboColumna9)

				MostrarFiltro1(True, 6)
				MostrarFiltro2(True, 5)
				'GrupoReporte.VItems1 = 4
			Case "Documentos-Pago"
				MostrarFiltro1(True, 2)
				'GrupoReporte.VItems1 = 4

			Case "Documentos-Detalle"
				MostrarFiltro1(True, 2)
				'GrupoReporte.VItems1 = 4
			Case "Comparativo"
			Case "Comparativo Cantidad"
				'TblTransaccion2.Visible = False
				'TblTransaccion3.Visible = False
				'HgiLabel5.Visible = False
				'HgiLabel2.Visible = False
				'HgiLabel3.Visible = False
				'HgiLabel4.Visible = False
				'SpnDocumento1.Visible = False
				'SpnDocumento2.Visible = False
				'SpnDocumento3.Visible = False
				'CboCompara.Visible = False
			Case "Horas"
			Case "Cierre Diario"
				MostrarFiltro1(True, 5)
			Case "Documentos Activos"
			Case "Admon Turno"
				LblColumna2.Visible = True
				CboColumna2.Visible = True
				LblColumna2.Text = "Col 6"

				LblColumna3.Visible = True
				CboColumna3.Visible = True
				LblColumna3.Text = "Col 7"

				With CboColumna2
					.Properties.Items.Clear()
					.Properties.Items.Add("Vendedor")
					.Properties.Items.Add("Fecha")
					.Properties.Items.Add("Inicial")
					.Properties.Items.Add("Final")
				End With

				With CboColumna3
					.Properties.Items.Clear()
					.Properties.Items.Add("Vendedor")
					.Properties.Items.Add("Fecha")
					.Properties.Items.Add("Inicial")
					.Properties.Items.Add("Final")
				End With
			Case "Puntos Colombia"

			Case "Compras Electronicas"
				MostrarFiltro1(True, 2)
			Case "Formas De Pago"

			Case Else
				Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)
		End Select
		CtrlForma.CargarComboLista(Informe.CboInforme.Text)
	End Sub
	Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
		Try
			Dim Tipo As Byte = 0

			Select Case Me.Informe.CboInforme.Text
				Case "Comparativo"
					Tipo = 1
			End Select

			If Tipo = 1 Then
				GrFiltros.Visible = False
				GrCampos.Visible = False
				GrDocumentos.Visible = True
			Else
				GrFiltros.Visible = True
				GrCampos.Visible = True
				GrDocumentos.Visible = False
			End If


			Informe.Titulo.Text = Pinforme

			Intervalo.ActivarIntervalo(0)

			Select Case Pinforme
				Case "Documentos", "DocumentosT"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"
						'Grupo.AGrupoRep(1).Alto = 30

						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"
						CboColumna1.Text = "Doc Ref"
						CboColumna2.Text = "Valor"
						CboColumna3.Text = "Dscto"
						CboColumna4.Text = "Subtotal"
						CboColumna5.Text = "Iva"
						CboColumna6.Text = "Total"
						CboColumna7.Text = ""
						CboColumna8.Text = ""
						CboColumna9.Text = ""
					End If
				Case "Detalle"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(3).Campo = "Producto"
						Grupo.AGrupoRep(3).Muestra = True
						Grupo.AGrupoRep(3).Texto = "*"
						CboColumna1.Text = ""
						SpnAncho1.EditValue = 0
						CboColumna2.Text = "Cantidad"
						SpnAncho2.EditValue = 80
						CboColumna3.Text = "VrUnitario"
						SpnAncho3.EditValue = 80
						CboColumna4.Text = "SubTotal"
						SpnAncho4.EditValue = 80
						CboColumna5.Text = "Iva"
						SpnAncho5.EditValue = 80
						CboColumna6.Text = "Total"
						SpnAncho6.EditValue = 80
						CboColumna7.Text = ""
						SpnAncho7.EditValue = 0
						CboColumna8.Text = ""
						SpnAncho8.EditValue = 0
						CboColumna9.Text = ""
						SpnAncho9.EditValue = 0
					End If

				Case "DetalleT"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Producto"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna1.Text = "Cantidad"
						CboColumna2.Text = "SubTotal"
					End If
				Case "Comparativo"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Producto"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
					End If
				Case "Comparativo Cantidad"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If


				Case "Consecutivos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = False
						Grupo.AGrupoRep(2).Texto = "*"
					End If
				Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*V"
						Grupo.AGrupoRep(2).Campo = "Tarifa Iva"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna6.Text = "Total"
						CboColumna7.Text = ""
						CboColumna8.Text = ""
						CboColumna9.Text = ""
					End If
					Intervalo.ActivarIntervalo(1)
					Intervalo.FechaI.EditValue = Date.Now.Date
					Intervalo.FechaF.EditValue = Date.Now.Date
				Case "Cuadre"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna1.Text = "Total"
					End If
				Case "Documentos-Pago"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If

				Case "Documentos-Detalle"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If
				Case "Horas"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Fecha"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Transaccion"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If

				Case "Cierre Diario"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Caja"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(3).Campo = "FormaPago"
						Grupo.AGrupoRep(3).Muestra = True
						Grupo.AGrupoRep(3).Texto = "*"
						Grupo.AGrupoRep(4).Campo = "Transaccion"
						Grupo.AGrupoRep(4).Muestra = False
						Grupo.AGrupoRep(4).Texto = "*"
					End If
					Intervalo.ActivarIntervalo(1)
					Intervalo.FechaI.EditValue = Date.Now.Date
					Intervalo.FechaF.EditValue = Date.Now.Date
				Case "Documentos Activos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If
				Case "Admon Turno"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Caja"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Turno"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna2.Text = "Inicial"
						CboColumna3.Text = "Final"
					End If
					Intervalo.ActivarIntervalo(1)
					Intervalo.FechaI.EditValue = Date.Now.Date
					Intervalo.FechaF.EditValue = Date.Now.Date
				Case "Puntos Colombia"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"
						'Grupo.AGrupoRep(1).Alto = 30

						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"
						CboColumna1.Text = "Doc Ref"
						CboColumna2.Text = "Valor"
						CboColumna3.Text = "redimidos"
						CboColumna4.Text = "acumulados"
						CboColumna5.Text = "Estatus"
						CboColumna6.Text = "Tipo"
						CboColumna7.Text = ""
						CboColumna8.Text = ""
						CboColumna9.Text = ""
					End If
				Case "Compras Electronicas"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Documento"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If

				Case "Formas De Pago"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Transaccion"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "FormaPago"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If

				Case Else
					Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text)

			End Select

		Catch ex As Exception

		End Try
	End Sub
	Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
		Try



			Pnivel.Combo.TxtClave.Text = "*"
			Pnivel.Combo.CboDatos.Visible = True
			Pnivel.Combo.Tabla = ""
			Pnivel.Combo.LblNombre.Text = ""
			Pnivel.CboOrdenC.Properties.Items.Clear()
			Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
			Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")

			Select Case Me.Informe.CboInforme.Text
				Case "Documentos", "DocumentosT", "Horas"
					Pnivel.CboOrdenC.Properties.Items.Add("Total")

					Select Case Pnivel.CboNivel.Text
						Case "Año"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(year,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Mes"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(month,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Dia"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(Day,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "DiaSem"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(weekday,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Bodega"
							Pnivel.Combo.Tabla = "TblBodegas"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodega"
						Case "BodegaAux"
							Pnivel.Combo.Tabla = "TblBodegas"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodegaDes"
						Case "Caja"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Cartera"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCartera"
							Pnivel.Combo.CboDatos.Visible = False

						Case "CCosto"
							Pnivel.Combo.Tabla = "TblCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto"
						Case "Ciudad"
							Pnivel.Combo.Tabla = "TblCiudades"
							Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
						Case "Clase"
							Pnivel.Combo.Tabla = "TblClases"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrClase"

						Case "Dependencia"
							Pnivel.Combo.Tabla = "TblDependencias"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado"
						Case "Documento"
							Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3")
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "DocRef"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Fecha"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.DatFecha"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Fecha1"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.DatFecha1"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Fecha2"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.DatFecha2"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Fecha3"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.DatFecha3"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Fecha4"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.DatFecha4"
							Pnivel.Combo.CboDatos.Visible = False

						Case "FormaPago"
							Pnivel.Combo.Tabla = "TblFormasDePago"
							Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago"
						Case "Gestionado"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Imprimir"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.Impresiones"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Inmueble"
							Pnivel.Combo.Tabla = "TblLocales"
							Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"

						Case "Pedido"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntPedido"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Regimen"
							Pnivel.Combo.Tabla = "TblRegimenTrib"
							Pnivel.Combo.LblNombre.Text = "TblRegimenTrib.IntIdRegimen"

						Case "Referencia"
							Pnivel.Combo.Tabla = "TblReferencias"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia"
						Case "Referencia1"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia1"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Referencia2"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia2"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Referencia3"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia3"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Sector"
							Pnivel.Combo.Tabla = "TblSectores"
							Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"
						Case "SectorDep"
							Pnivel.Combo.Tabla = "TblSectores"
							Pnivel.Combo.LblNombre.Text = "TblSectoresDep.StrIdSector"


						Case "SubCCosto"
							Pnivel.Combo.Tabla = "TblSubCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto"
						Case "Sucursal"
							Pnivel.Combo.Tabla = "TblSucursales"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal"
						Case "Supervisor"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblSupervisores.StrIDVendedor"
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "TerceroAux"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero"
						Case "TipoEvento"
							Pnivel.Combo.Tabla = "TblTiposEvento"
							Pnivel.Combo.LblNombre.Text = "TblTiposEvento.StrIdTipo"
						Case "TipoTercero"
							Pnivel.Combo.Tabla = "TblTiposTercero"
							Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"


						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "Usuario"
							Pnivel.Combo.Tabla = "TblUsuarios"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrUsuarioGra"
							'Case "Vendedor"
							'   Pnivel.Combo.Tabla = "TblVendedores"
							'  Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrDVendedor"
						Case "Vendedor"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
						Case "Zona"
							Pnivel.Combo.Tabla = "TblZonas"
							Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona"
						Case Cl_VariablesGlobales.DocParametro1
							Pnivel.Combo.Tabla = "TblDocParametro1"
							Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo"
						Case Cl_VariablesGlobales.TerParametro1
							Pnivel.Combo.Tabla = "TblTerParametro1"
							Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"
						Case Cl_VariablesGlobales.TerParametro2
							Pnivel.Combo.Tabla = "TblTerParametro2"
							Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro"

						Case Cl_VariablesGlobales.TerParametro3
							Pnivel.Combo.Tabla = "TblTerParametro3"
							Pnivel.Combo.LblNombre.Text = "TblTerParametro3.StrIdParametro"

						Case Cl_VariablesGlobales.TerParametro4
							Pnivel.Combo.Tabla = "TblTerParametro4"
							Pnivel.Combo.LblNombre.Text = "TblTerParametro4.StrIdParametro"

						Case Cl_VariablesGlobales.TerParametro5
							Pnivel.Combo.Tabla = "TblTerParametro5"
							Pnivel.Combo.LblNombre.Text = "TblTerParametro5.StrIdParametro"

						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)



					End Select
				Case "Detalle", "DetalleT"

					Select Case Pnivel.CboNivel.Text
						Case "Año"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(year,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Mes"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(month,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Dia"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(Day,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "DiaSem"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "DatePart(weekday,TblDocumentos.DatFecha)"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Barrio"
							Pnivel.Combo.Tabla = "TblBarrios"
							Pnivel.Combo.LblNombre.Text = "TblBarrios.StrIdBarrio"

						Case "Caja"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Bodega"
							Pnivel.Combo.Tabla = "TblBodegas"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodega"
						Case "BodegaDet"
							Pnivel.Combo.Tabla = "TblBodegas"
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntBodega"


						Case "CCosto"
							Pnivel.Combo.Tabla = "TblCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto"
						Case "CcostoDet"
							Pnivel.Combo.Tabla = "TblCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrCCosto"
						Case "Ciudad"
							Pnivel.Combo.Tabla = "TblCiudades"
							Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"

						Case "CiudadDepDet"
							Pnivel.Combo.Tabla = "TblCiudades"
							Pnivel.Combo.LblNombre.Text = "TblCiudadesDepDet.StrIdCiudad"
						Case "Clase"
							Pnivel.Combo.Tabla = "TblClases"
							Pnivel.Combo.LblNombre.Text = "TblClases.StridClase"


						Case "DocRef"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef"
							Pnivel.Combo.CboDatos.Visible = False


						Case "DocRefD"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntDocRefD"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False



						Case "Dependencia"
							Pnivel.Combo.Tabla = "TblDependencias"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado"
						Case "DependenciaDet"
							Pnivel.Combo.Tabla = "TblDependencias"
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrVinculado"
						Case "Detalle"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntId"
							Pnivel.Combo.TxtClave.Text = "*"
							'Pnivel.Combo.TxtClave.Enabled = False

							Pnivel.Combo.CboDatos.Visible = False

						Case "Fecha1"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.DatFecha1"

							Pnivel.Combo.CboDatos.Visible = False

						Case "Gratis"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntGratis"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Grupo"
							Pnivel.Combo.Tabla = "TblGrupos"
							Pnivel.Combo.LblNombre.Text = "TblGrupos.StridGrupo"
						Case "Inmueble"
							Pnivel.Combo.Tabla = "TblLocales"
							Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"


						Case "Linea"
							Pnivel.Combo.Tabla = "TblLineas"
							Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
						Case Cl_VariablesGlobales.DesLote 'Lote
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrLote"
							Pnivel.Combo.CboDatos.Visible = False


						Case "Producto"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
							Pnivel.CboOrdenC.Properties.Items.Add("Orden")

						Case "ProductoP"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductosP.StrIdProducto"


						Case "Pedido"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntPedido"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Proveedor"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblProveedores.StrIdTercero"

						Case "Referencia"
							Pnivel.Combo.Tabla = "TblReferencias"
							Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
						Case "Sector"
							Pnivel.Combo.Tabla = "TblSectores"
							Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"
						Case "SectorDep"
							Pnivel.Combo.Tabla = "TblSectores"
							Pnivel.Combo.LblNombre.Text = "TblSectoresDep.StrIdSector"

						Case "Serie"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSerie"
							Pnivel.Combo.CboDatos.Visible = False

						Case "Sucursal"
							Pnivel.Combo.Tabla = "TblSucursales"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal"
						Case "SucursalDet"
							Pnivel.Combo.Tabla = "TblSucursales"
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSucursal"

						Case "SubCCosto"
							Pnivel.Combo.Tabla = "TblSubCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto"
						Case "SubCCostoDet"
							Pnivel.Combo.Tabla = "TblSubCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSubCCosto"

						Case "Tarifa Iva"
							Pnivel.Combo.Tabla = "TblIvas"
							Pnivel.Combo.LblNombre.Text = "TblProductos.IntIva"

						Case "Tarifa Impuesto1"
							Pnivel.Combo.Tabla = "TblImpuesto1"
							Pnivel.Combo.LblNombre.Text = "TblProductos.IntImpuesto1"

						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "TerceroAux"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero"
						Case "TerceroDet"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTercerosDet.StrIdTercero"
						Case "Tipo"
							Pnivel.Combo.Tabla = "TblTipos"
							Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo"
						Case "TipoTercero"
							Pnivel.Combo.Tabla = "TblTiposTercero"
							Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"

						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "Unidad"
							Pnivel.Combo.Tabla = "TblUnidades"
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrUnidad"
						Case "Usuario"
							Pnivel.Combo.Tabla = "TblUsuarios"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrUsuarioGra"




						Case "Vendedor"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
						Case "VendedorDet"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblVendedoresDet.StrIdVendedor"
						Case "Zona"
							Pnivel.Combo.Tabla = "TblZonas"
							Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona"
						Case Cl_VariablesGlobales.DocParametro1
							Pnivel.Combo.Tabla = "TblDocParametro1"
							Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo"
						Case Cl_VariablesGlobales.TerParametro1
							Pnivel.Combo.Tabla = "TblTerParametro1"
							Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"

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

						Case Cl_VariablesGlobales.Serie1
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSerie1"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Imprimir"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.Impresiones"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Gestionado"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion"
							Pnivel.Combo.CboDatos.Visible = False
						Case "TerceroD"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero"
						Case ""
						Case Cl_VariablesGlobales.Serie2
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSerie2"
							Pnivel.Combo.CboDatos.Visible = False
						Case Cl_VariablesGlobales.ProdParametro1
							Pnivel.Combo.Tabla = "TblProdParametro1"
							Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrIDPParametro1"
						Case "Talla"
							Pnivel.Combo.Tabla = "TblTallas"
							Pnivel.Combo.LblNombre.Text = "TblTallas.StrIdTalla"
						Case "Color"
							Pnivel.Combo.Tabla = "TblColores"
							Pnivel.Combo.LblNombre.Text = "TblColores.StrIdColor"
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)




					End Select
				Case "Comparativo Cantidad"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False

						Case ""
					End Select

				Case "Consecutivos"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							'Pnivel.Combo.LblNombre.Text = "QryDocs.IntTransaccion"
							Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion"
						Case "Documento"
							Pnivel.Combo.Tabla = ""
							'Pnivel.Combo.LblNombre.Text = "QryDocs.IntDocumento"
							Pnivel.Combo.LblNombre.Text = "IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False

						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


					End Select
				Case "Comparativo"
				Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "Tarifa Iva"
							Pnivel.Combo.Tabla = "TblIvas"
							Pnivel.Combo.LblNombre.Text = "TblIvas.IntIdIva"
						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Establecimiento"
							Pnivel.Combo.Tabla = "TblEstablecimientos"
							Pnivel.Combo.LblNombre.Text = "TblEstablecimientos.StrIdEstablecimiento"
						Case "Caja"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Linea"
							Pnivel.Combo.Tabla = "TblLineas"
							Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
						Case "Grupo"
							Pnivel.Combo.Tabla = "TblGrupos"
							Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
						Case "Tipo"
							Pnivel.Combo.Tabla = "TblTipos"
							Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo"
						Case "Producto"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Case "Usuario"
							Pnivel.Combo.Tabla = "TblUsuarios"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrUsuarioGra"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


					End Select
				Case "Cuadre"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntTransaccion"
						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Caja"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntCaja"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Usuario"
							Pnivel.Combo.Tabla = "TblUsuarios"
							Pnivel.Combo.LblNombre.Text = "QryDocumentos.StrUsuario"


						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


					End Select
				Case "Documentos-Pago"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "QryDocumentosPago.IntTransaccion"
						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "QryDocumentosPago.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "FormaPago"
							Pnivel.Combo.Tabla = "TblFormasDePago"
							Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago"
						Case "Bodega"
							Pnivel.Combo.Tabla = "TblBodegas"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodega"
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "Usuario"
							Pnivel.Combo.Tabla = "TblUsuarios"
							Pnivel.Combo.LblNombre.Text = "TblUsuarios.StrIdUsuario"
						Case "Vendedor"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"

						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select
				Case "Documentos-Detalle"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "QryDocumentosDetalle.IntTransaccion"

						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "QryDocumentosDetalle.IntDocumento"

							Pnivel.Combo.CboDatos.Visible = False
						Case "Bodega"
							Pnivel.Combo.Tabla = "TblBodegas"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodega"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select
				Case "Cierre Diario"
					Select Case Pnivel.CboNivel.Text
						Case "Caja"
							Pnivel.Combo.Tabla = "TblEstacionesPos"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja"
						Case "Documento"
							Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3")
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "FormaPago"
							Pnivel.Combo.Tabla = "TblFormasDePago"
							Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago"
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select
				Case "Documentos Activos"
					Select Case Pnivel.CboNivel.Text
						Case "Documento"
							Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3")
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntTransaccion"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select
				Case "Admon Turno"
					Select Case Pnivel.CboNivel.Text
						Case "Caja"
							Pnivel.Combo.Tabla = "TblCajas"
							Pnivel.Combo.LblNombre.Text = "TblCajas.StrIdCaja"
						Case "Producto"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Case "Turno"
							Pnivel.Combo.Tabla = "TblTurnos"
							Pnivel.Combo.LblNombre.Text = "TblTurnos.IntIdTurno"
						Case "Vendedor"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select
				Case "Puntos Colombia"
					' Pnivel.CboOrdenC.Properties.Items.Add("Total")

					Select Case Pnivel.CboNivel.Text
						Case "CCosto"
							Pnivel.Combo.Tabla = "TblCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto"
						Case "Ciudad"
							Pnivel.Combo.Tabla = "TblCiudades"
							Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
						Case "Documento"
							Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3")
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case "SubCCosto"
							Pnivel.Combo.Tabla = "TblSubCCosto"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto"
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "Estatus"
							'Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3")
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "tbltransaccionespuntoscolombia.IntExitoso"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Tipo de Proceso"
							Pnivel.Combo.Tabla = "TblTipoProcesoPuntosColombia"
							Pnivel.Combo.LblNombre.Text = "TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select

				Case "Compras Electronicas"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "Documento"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento"
							Pnivel.Combo.CboDatos.Visible = False
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select

				Case "Formas De Pago"
					Select Case Pnivel.CboNivel.Text
						Case "Transaccion"
							Pnivel.Combo.Tabla = "TblTransacciones"
							Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion"
						Case "FormaPago"
							Pnivel.Combo.Tabla = "TblFormasDePago"
							Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
					End Select
				Case Else
					Informe.CboInforme.Text = Informe.CboInforme.Text
					Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
			End Select

		Catch ex As Exception

		End Try

	End Sub
	Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro1
			.Visible = False
			Select Case PTipo
				Case 0
					.Text = "Tercero"
				Case 1
					.Text = "Faltantes"
				Case 2
					.Text = "Solo Diferencias"
				Case 3
					.Text = "Solo Anulados"
					'cuadre
				Case 4
					.Text = "Por Hora"
				Case 5
					.Text = "Mostrar Detalle"
					'comprobante diario
				Case 6
					.Text = "Mostrar Columnas Encabezado"

			End Select
			.Visible = Pmostrar
		End With

	End Sub
	Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		With ChkFiltro2A
			.Visible = False
			Select Case PTipo
				Case 0
					.Text = "Solo Cantidad 0"
				Case 3
					.Text = "Cod Tercero"
				Case 4
					.Text = "Solo Tr Cuadre"
				Case 5
					.Text = "Por Hora"
			End Select
			.Visible = Pmostrar
		End With

	End Sub
	Private Sub MostrarFiltro3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		ChkFiltro3.Visible = False
		Select Case PTipo
			Case 0
				ChkFiltro3.Text = "Fecha Vence"
			Case 1
				ChkFiltro3.Text = "Nombre Ccial"
		End Select
		ChkFiltro3.Visible = Pmostrar
	End Sub

	Private Sub ChkFiltro1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkFiltro1.CheckedChanged
		Select Case Me.Informe.CboInforme.Text
			Case "Cuadre"
				Intervalo.MuestraHora = ChkFiltro1.Checked
			Case "Comprobante Informe Diario"
				If ChkFiltro1.Checked Then
					LblColumna7.Visible = True
					CboColumna7.Visible = True
					LblColumna8.Visible = True
					CboColumna8.Visible = True
					LblColumna9.Visible = True
					CboColumna9.Visible = True
				Else
					LblColumna7.Visible = False
					CboColumna7.Visible = False
					LblColumna8.Visible = False
					CboColumna8.Visible = False
					LblColumna9.Visible = False
					CboColumna9.Visible = False
				End If
		End Select


	End Sub
	Private Sub AgregarCamposColumna(ByVal Pcolumna As HgiCombo)
		With Pcolumna.Properties.Items
			.Clear()
			.Add("Valor")
			.Add("Dscto")
			.Add("SubTotal")
			.Add("Costo")
			.Add("Iva")
			.Add("Impuesto1")
			.Add("Impuesto2")
			.Add("RetFte")
			.Add("RetCree")
			.Add("RetIva")
			.Add("RetIca")
			.Add("CostoA")
			.Add("Neto")
			.Add("Total")
			.Add("Intereses")
			.Add("Valor1")
			.Add("Valor2")
			.Add("Valor3")
			.Add("Valor4")
			.Add("FPago")
		End With
	End Sub

	Private Sub AgregarCamposColumna6Comprobantediario(ByVal Pcolumna As HgiCombo)
		With Pcolumna.Properties.Items
			.Clear()
			.Add("Valor")
			.Add("Dscto")
			.Add("SubTotal")
			.Add("Costo")
			.Add("Iva")
			.Add("Impuesto1")
			.Add("Total")
		End With
	End Sub

	Private Sub CboColumna1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboColumna1.SelectedIndexChanged, CboColumna2.SelectedIndexChanged, CboColumna3.SelectedIndexChanged, CboColumna4.SelectedIndexChanged, CboColumna5.SelectedIndexChanged, CboColumna6.SelectedIndexChanged, CboColumna6.SelectedIndexChanged, CboColumna6.SelectedIndexChanged, CboColumna7.SelectedIndexChanged, CboColumna8.SelectedIndexChanged, CboColumna9.SelectedIndexChanged
		PonerTagColumna(sender)


	End Sub
	Private Sub PonerTagColumna(ByRef Pcolumna As HgiCombo)
		Pcolumna.Tag = Nothing
		Select Case Informe.CboInforme.Text
			Case "Detalle"
				Select Case Pcolumna.Text

					Case "Email"
						Pcolumna.Tag = "TblTerceros.StrMail"
					Case "Celular"
						Pcolumna.Tag = "TblTerceros.StrCelular"
					Case Cl_VariablesGlobales.ProdDato1
						Pcolumna.Tag = "TblProductos.StrParam1"
					Case Cl_VariablesGlobales.ProdDato2
						Pcolumna.Tag = "TblProductos.StrParam2"
					Case Cl_VariablesGlobales.ProdDato3
						Pcolumna.Tag = "TblProductos.StrParam3"
					Case "Telefono"
						Pcolumna.Tag = "TblTerceros.StrTelefono"
					Case "Fax"
						Pcolumna.Tag = "TblTerceros.StrFax"

					Case "Detalle"
					Case "Total", "Tercero", "Cantidad", "VrUnitario", "SubTotal", "Iva"
					Case ""
					Case Else
						Pcolumna.Tag = Nothing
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
			Case "Documentos"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104111")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104111")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404111")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404111")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "DocumentosT"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104112")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104112")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404112")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404112")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Detalle"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104113")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104113")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404113")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404113")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "DetalleT"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104114")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104114")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404114")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404114")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Consecutivos"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104116")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104116")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404116")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404116")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Cuadre"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104119")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104119")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404119")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404119")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Comprobante Informe Diario"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104117")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104117")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404117")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404117")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Comprobante Informe Diario-T"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104118")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104118")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404118")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404118")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Documentos-Pago"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041191")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("1041191")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "4041191")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("4041191")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Documentos-Detalle"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041192")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("1041192")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "4041192")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("4041192")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Comparativo"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104115")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104115")
							HabilitaCampos()
						End If
					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404115")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("404115")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Comparativo Cantidad"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104115A")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("104115A")
							HabilitaCampos()
						End If
					Case Else
				End Select

			Case "Horas"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041193")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("1041193")
					HabilitaCampos()
				End If

			Case "Cierre Diario"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041194")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("1041194")
					HabilitaCampos()
				End If

			Case "Documentos Activos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041195")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("1041195")
					HabilitaCampos()
				End If
			Case "Admon Turno"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041196")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("1041196")
					HabilitaCampos()
				End If
			Case "Compras Electronicas"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "1041199")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("1041199")
					HabilitaCampos()
				End If

			Case "Formas De Pago"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "10411A")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("10411A")
							HabilitaCampos()
						End If

					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "4041193")
						If CBool(Permisos.Gestion.Tag) = False Then
							Informe.CargarPermisos("4041193")
							HabilitaCampos()
						End If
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
			GrCampos.Enabled = False
		Else
			GrupoReporte.Enabled = True
			GrCampos.Enabled = True
		End If

		If CBool(Permisos.Consultar.Tag) = False Then
			Intervalo.Enabled = False
		Else
			Intervalo.Enabled = True
		End If
	End Sub



	Private Sub CboColumna3_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles CboColumna3.Validating
		If CboColumna3.Text <> "" And CboColumna2.Text = CboColumna3.Text Then
			Cl_FuncionesForms.MensajeCritico("En las columnas 6 y 7 esta el mismo campo")
			CboColumna3.Focus()
		End If
	End Sub

	Private Sub CboColumna2_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles CboColumna2.Validating
		If CboColumna2.Text <> "" And CboColumna2.Text = CboColumna3.Text Then
			Cl_FuncionesForms.MensajeCritico("En las columnas 6 y 7 esta el mismo campo")
			CboColumna2.Focus()
		End If
	End Sub

	Private Sub ChkFiltro2A_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFiltro2A.CheckedChanged
		Select Case Me.Informe.CboInforme.Text
			Case "Comprobante Informe Diario"
				Intervalo.MuestraHora = ChkFiltro2A.Checked
		End Select

	End Sub
End Class