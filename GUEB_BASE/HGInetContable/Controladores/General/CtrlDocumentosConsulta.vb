Imports FworkHgi
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Threading
'Imports System.Linq

Public Class Datos
	Public Property Periodo As Integer
	Public Property Fecha As Date
	Public Property Comprobante As String
	Public Property Documento As Integer
	Public Property Cuenta As String
	Public Property Detalle As String
	Public Property Tercero As String
	Public Property Referencia As String
	Public Property Sucursal As String
	Public Property CCosto As String
	Public Property SubCCosto As String
	Public Property Activo As String
	Public Property Debito As Decimal
	Public Property Credito As Decimal
	Public Property Base As Decimal
	Public Property Base2 As Decimal
End Class

''' <summary>
''' Clae general para controlar los d
''' </summary>
''' <remarks></remarks>
''' 
Public Class CtrlDocumentosConsulta
	Public Forma As FrmDocumentosConsulta
	Public CmdDetalleDoc As New Cl_EjecutarSQL
	Public OperacionForm1 As Cl_Versiones.AccionFrm
	Public Reporte As XtraReport
	Public IntFormato As Integer
	Public Destino As Integer
	Public SeparaDoc As Boolean
	Public IntTipoFormato As Integer
	'Public SolicitarImp As Boolean = False
	Public Ruta As String = ""
	Public trd As Thread
	Public FormatoCargado As Boolean = False

	Dim NumRegistrosNuevos As Long = 250000
	Dim NumRegistrosPrevios As Long

	Public Sub LeerDocumento()
		Dim VActivar As Boolean = True
		Try

			MostrarDetalleDocumento()



		Catch ex As InvalidCastException

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Private Sub MostrarDetalleDocumento()

		Dim listaDatosGrid As New List(Of Datos)
		Dim listaDatosDT As New List(Of Datos)

		'[748410] Se cambia proceso de llenado del grid para evitar desbordamiento de memoria
		Dim DtRegistrosAnteriores As DataTable = New DataTable()

		'Se obtiene un DT con los datos de la consulta
		DtRegistrosAnteriores = ConsultarDatos()

		'Se convierte el DT a Lista
		While DtRegistrosAnteriores.Rows.Count > 0
			For Each row As DataRow In DtRegistrosAnteriores.Rows
				Dim dato As New Datos()

				With dato
					.Periodo = If(Not row.IsNull(0), Convert.ToInt32(row.ItemArray(0)), 0)
					.Fecha = If(Not row.IsNull(1), Convert.ToDateTime(row.ItemArray(1)), DateTime.MinValue)
					.Comprobante = If(Not row.IsNull(2), row.ItemArray(2).ToString(), String.Empty)
					.Documento = If(Not row.IsNull(3), Convert.ToInt32(row.ItemArray(3)), 0)
					.Cuenta = If(Not row.IsNull(4), row.ItemArray(4).ToString(), String.Empty)
					.Detalle = If(Not row.IsNull(5), row.ItemArray(5).ToString(), String.Empty)
					.Tercero = If(Not row.IsNull(6), row.ItemArray(6).ToString(), String.Empty)
					.Referencia = If(Not row.IsNull(7), row.ItemArray(7).ToString(), String.Empty)
					.Sucursal = If(Not row.IsNull(8), row.ItemArray(8).ToString(), String.Empty)
					.CCosto = If(Not row.IsNull(9), row.ItemArray(9).ToString(), String.Empty)
					.SubCCosto = If(Not row.IsNull(10), row.ItemArray(10).ToString(), String.Empty)
					.Activo = If(Not row.IsNull(11), row.ItemArray(11).ToString(), String.Empty)
					.Debito = If(Not row.IsNull(12), Convert.ToDecimal(row.ItemArray(12)), 0.0)
					.Credito = If(Not row.IsNull(13), Convert.ToDecimal(row.ItemArray(13)), 0.0)
					.Base = If(Not row.IsNull(14), Convert.ToDecimal(row.ItemArray(14)), 0.0)
					.Base2 = If(Not row.IsNull(15), Convert.ToDecimal(row.ItemArray(15)), 0.0)

					listaDatosDT.Add(dato)
				End With

			Next
			NumRegistrosPrevios += NumRegistrosNuevos
			DtRegistrosAnteriores = ConsultarDatos()
			listaDatosGrid.AddRange(listaDatosDT)
			listaDatosDT.Clear()
		End While

		'Se llena grid con la informacion de la lista

		Forma.DgrDetallePago.DataSource = listaDatosGrid

		'CmdDetalleDoc.ds.Tables(0).Columns("debito").DefaultValue = 0
		'CmdDetalleDoc.ds.Tables(0).Columns("credito").DefaultValue = 0
		'CmdDetalleDoc.ds.Tables(0).Columns("base").DefaultValue = 0
		'CmdDetalleDoc.ds.Tables(0).Columns("base2").DefaultValue = 0

		''Poner Totales 
		FormatoGridDetalleDoc()
		MostrarTotales()
		Cl_Funciones.PararBarraProgreso()


	End Sub

	''' <summary>
	''' Formato de grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGridDetalleDoc()
		Try
			With Forma.DgrDetallePago.GridView1
				.OptionsView.ShowFooter = True
				'.Columns("Id").Visible = False
				.Columns("Tercero").Tag = "TblTerceros"
				.Columns("Cuenta").Tag = "TblPlanContable"
				.Columns("Sucursal").Tag = "TblSucursales"
				.Columns("CCosto").Tag = "TblCCosto"
				.Columns("SubCCosto").Tag = "TblSubCCosto"
				.Columns("Activo").Tag = "TblConActivos"

				Forma.DgrDetallePago.Formatogrid(False)
				Forma.DgrDetallePago.PonerFormatoColumna("Debito", Cl_VariablesGlobales.RePFormatoValorTot)
				Forma.DgrDetallePago.PonerFormatoColumna("Credito", Cl_VariablesGlobales.RePFormatoValorTot)
				Forma.DgrDetallePago.PonerFormatoColumna("Base", Cl_VariablesGlobales.RePFormatoValorTot)
				Forma.DgrDetallePago.PonerFormatoColumna("Base2", Cl_VariablesGlobales.RePFormatoValorTot)

				'Poner Totales 
				'GridView1.OptionsView.ShowGroupPanel = True
				Forma.DgrDetallePago.MuestraGrupo = True

				Forma.DgrDetallePago.PonerTotalGrid("Debito", 1)
				Forma.DgrDetallePago.PonerTotalGrid("Credito", 1)


				Forma.DgrDetallePago.GridView1.Appearance.FooterPanel.BackColor = Color.LightSteelBlue
				Forma.DgrDetallePago.GridView1.Appearance.FooterPanel.BackColor2 = Color.White
				Forma.DgrDetallePago.GridView1.Appearance.FooterPanel.ForeColor = Color.Black
				Forma.DgrDetallePago.GridView1.Appearance.FooterPanel.BorderColor = Color.Transparent
				'Forma.DgrDetallePago.GridView1.BestFitColumns()

				With Forma.DgrDetallePago.GridView1
					.Columns("Cuenta").Width = 80
					.Columns("Tercero").Width = 80
					.Columns("Detalle").Width = 200
				End With



			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Muestra los totales del documento
	''' </summary>
	''' <remarks></remarks>
	Public Sub MostrarTotales()

		Dim IntDebito As Double
		Dim IntCredito As Double
		Dim IntDif As Double
		Try


			With Forma.DgrDetallePago.GridView1
				IntCredito = .Columns("Credito").SummaryItem.SummaryValue
				IntDebito = .Columns("Debito").SummaryItem.SummaryValue
			End With
			IntDif = IntCredito - IntDebito
			'Forma.TotalDebito.Text = Format(IntDebito, "n2")

			Forma.TxtDebito1.Properties.Mask.EditMask = Cl_VariablesGlobales.RePFormatoValorTot.DisplayFormat.FormatString
			Forma.TotalCredito.Properties.Mask.EditMask = Cl_VariablesGlobales.RePFormatoValorTot.DisplayFormat.FormatString
			Forma.Diferencia1.Properties.Mask.EditMask = Cl_VariablesGlobales.RePFormatoValorTot.DisplayFormat.FormatString

			Forma.TxtDebito1.EditValue = IntDebito
			Forma.TotalCredito.EditValue = IntCredito
			Forma.Diferencia1.Text = IntDif
			If IntDif <> 0 Then
				Forma.Diferencia1.BackColor = Color.Red
			Else
				Forma.Diferencia1.BackColor = Color.White
			End If
		Catch ex As Exception

		End Try
	End Sub

	Function ConsultarDatos() As DataTable
		Dim Strsql As String
		Dim DtResgistrosNuevos As DataTable = New DataTable()

		Strsql = "Select" & vbCrLf
		'Sql += "IntAno As Ano" & vbCrLf
		Strsql += "IntPeriodo As Periodo" & vbCrLf
		'Sql += ",TblConDocumentos.IntEmpresa As Empresa" & vbCrLf
		Strsql += ",TblConDocumentos.DatFecha As Fecha" & vbCrLf
		Strsql += ",TblConDocumentos.StrComprobante As Comprobante" & vbCrLf
		Strsql += ",TblConDocumentos.IntDocumento As Documento" & vbCrLf
		'Sql += ",StrCuenta As Cuenta" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += ",StrCuentaNIIF As Cuenta" & vbCrLf
		Else
			Strsql += ",StrCuentaPCGA As Cuenta" & vbCrLf
		End If
		Strsql += ",StrDetalle As Detalle" & vbCrLf
		Strsql += ",StrTercero As Tercero" & vbCrLf
		Strsql += ",StrReferencia As Referencia" & vbCrLf
		Strsql += ",StrSucursal As Sucursal" & vbCrLf
		Strsql += ",StrCCosto As CCosto" & vbCrLf
		Strsql += ",StrSubCCosto As SubCCosto" & vbCrLf
		Strsql += ",StrActivo As Activo" & vbCrLf

		Strsql += ",IntDebito As Debito" & vbCrLf
		Strsql += ",IntCredito As Credito" & vbCrLf
		Strsql += ",IntBase As Base" & vbCrLf
		Strsql += ",IntBase2 As Base2" & vbCrLf

		Strsql += "From TblConDetalleDocumentos" & vbCrLf
		Strsql += "Inner join TblConDocumentos On TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa And TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante And TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
		Strsql += "Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblConDocumentos.StrComprobante <> '0'" & vbCrLf

		'[748410] Se agrega para que solo consulte determinada cantidad de datos
		'NumRegistrosPrevios: Cantidad de datos previos que no se muestran en la consulta
		'NumRegistrosNuevos: Cantidad de datos que van a ser visibles en la consulta.
		Strsql += "ORDER BY Periodo,comprobante OFFSET " & NumRegistrosPrevios & " ROWS FETCH NEXT " & NumRegistrosNuevos & " ROWS ONLY" & vbCrLf

		DtResgistrosNuevos = CmdDetalleDoc.SelectSqlDataSet(Strsql, "TB1").Tables(0)

		Return DtResgistrosNuevos
	End Function

End Class
