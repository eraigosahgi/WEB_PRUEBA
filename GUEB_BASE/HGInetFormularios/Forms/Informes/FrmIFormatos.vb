Imports FworkHgi
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports System.IO

Public Class FrmIFormatos
	Dim CMDFORNom As New Cl_EjecutarSQL
	'impresion

	Public Reporte As XtraReport
	Public Destino As Integer
	Public IntFormato As Integer
	Public FormatoCargado As Boolean = False
	'Public trd1 As Thread
	'Public IntTipoFormato As Integer




	Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		RgrTipoInforme.SelectedIndex = 1
		RgrTipoInforme.SelectedIndex = 0
		CmdImprimir.Enabled = False
		Cl_FuncionesForms.CentrarForma(Me)
	End Sub



	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub



	Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click

		Select Case RgrTipoInforme.EditValue
			Case 1
				ImprimirTercero(TblTabla)
			Case 2
				ImprimirProducto(TblTabla.TxtClave.Text)
		End Select
	End Sub

	Private Sub ImprimirTercero(ByVal Tabla As HgiComboTabla)

		Dim StrCond As String = ""
		If ChkFiltrosMaestro.Checked Then
			StrCond = "And StrIdTercero in (Select StrIdTercero" & vbCrLf
			StrCond += "From TblTerceros" & vbCrLf
			StrCond += "Where StrIdTercero = StrIdTercero" & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblMaestro1, "IntTipoTercero") & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblMaestro2, "StrVendedor") & vbCrLf
			If RgrEstado.EditValue < 2 Then
				StrCond += "And IntTEstado = " & RgrEstado.EditValue & vbCrLf

			End If
			StrCond += ")"
		End If

		If ChkFiltrosDocumento.Checked Then
			StrCond = "And StrIdTercero in (Select StrTercero" & vbCrLf
			StrCond += "From TblDocumentos" & vbCrLf
			StrCond += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "IntTransaccion") & vbCrLf
			StrCond += "And IntDocumento >= " & LblTxtDocI1.Txt.EditValue & vbCrLf
			StrCond += "And IntDocumento <= " & LblTxtDocF1.Txt.EditValue & vbCrLf


			StrCond += ")"
		End If

		If ChkFiltrosInmueble.Checked Then

			'If ChkPropietarioPpal.Checked Or ChkArrendatario.Checked Or ChkAdministrador.Checked Or ChkDelegado.Checked Or ChkPropietario.Checked Then


			StrCond += "And (StrIdTercero in (Select StrIdLocal" & vbCrLf
			StrCond += "From TblLocales" & vbCrLf
			StrCond += "Where StrIdLocal = StrIdLocal" & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblInmueble, "StrIdLocal") & vbCrLf
			StrCond += ")" & vbCrLf





			If ChkPropietarioPpal.Checked Then
				StrCond += "Or StrIdTercero in (Select StrPropietario" & vbCrLf
				StrCond += "From TblLocales" & vbCrLf
				StrCond += "Where StrIdLocal = StrIdLocal" & vbCrLf
				StrCond += Cl_FuncionesBD.GetCondCombo(TblInmueble, "StrIdLocal") & vbCrLf
				StrCond += ")" & vbCrLf
			End If
			If ChkArrendatario.Checked Then

				StrCond += "or StrIdTercero in (Select StrArrendatario" & vbCrLf
				StrCond += "From TblLocales" & vbCrLf
				StrCond += "Where StrIdLocal = StrIdLocal" & vbCrLf
				StrCond += Cl_FuncionesBD.GetCondCombo(TblInmueble, "StrIdLocal") & vbCrLf
				StrCond += ")"
			End If
			If ChkAdministrador.Checked Then


				StrCond += "or StrIdTercero in (Select StrAdministrador" & vbCrLf
				StrCond += "From TblLocales" & vbCrLf
				StrCond += "Where StrIdLocal = StrIdLocal" & vbCrLf
				StrCond += Cl_FuncionesBD.GetCondCombo(TblInmueble, "StrIdLocal") & vbCrLf
				StrCond += ")"
			End If
			If ChkDelegado.Checked Then


				StrCond += "or StrIdTercero in (Select StrDelegado" & vbCrLf
				StrCond += "From TblLocales" & vbCrLf
				StrCond += "Where StrIdLocal = StrIdLocal" & vbCrLf
				StrCond += Cl_FuncionesBD.GetCondCombo(TblInmueble, "StrIdLocal") & vbCrLf
				StrCond += ")"

			End If
			If ChkPropietario.Checked Then


				StrCond += "or StrIdTercero in (Select StrPropietario" & vbCrLf
				StrCond += "From TblLocalesPropietarios" & vbCrLf
				StrCond += "Where StrLocal = StrLocal" & vbCrLf
				StrCond += Cl_FuncionesBD.GetCondCombo(TblInmueble, "StrLocal") & vbCrLf
				StrCond += ")"
			End If

			StrCond += ")"
		End If

		'End If






		'Verificar que el formato este cargado si no esperar a que se carge
		Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
		If FormatoCargado Then


			Dim Informe As New Cl_Informes(Me)
			Try
				Informe.ImprimeDato(GetSqlImprimeTercero(Tabla, StrCond), Reporte, Destino, IntFormato)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub
	Public Function GetSqlImprimeTercero(ByVal PTercero As HgiComboTabla, ByVal PSql1 As String) As String

		Try
			Return Cl_FuncionesBD.GetSqlTercero(PTercero, PSql1)

		Catch ex As Exception
			Return ""
		End Try
	End Function

	Private Sub ImprimirProducto(ByVal PProduto As String)
		Dim Tabla As New HgiComboTabla
		Tabla.Tabla = "TblProductos"
		Tabla.TxtClave.Text = PProduto

		Dim StrCond As String = ""
		If ChkFiltrosMaestro.Checked Then
			StrCond = "And StrIdProducto in (Select StrIdProducto" & vbCrLf
			StrCond += "From TblProductos" & vbCrLf
			StrCond += "Where StrIdProducto = StrIdProducto" & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblMaestro1, "StrLinea") & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblMaestro2, "StrGrupo") & vbCrLf
			If RgrEstado.EditValue < 2 Then
				StrCond += "And IntVigente = " & RgrEstado.EditValue & vbCrLf

			End If
			StrCond += ")"
		End If

		If ChkFiltrosDocumento.Checked Then
			StrCond = "And StrIdProducto in (Select StrProducto" & vbCrLf
			StrCond += "From TblDetalleDocumentos" & vbCrLf
			StrCond += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCond += Cl_FuncionesBD.GetCondCombo(TblTransaccion, "IntTransaccion") & vbCrLf
			StrCond += "And IntDocumento >= " & LblTxtDocI1.Txt.EditValue & vbCrLf
			StrCond += "And IntDocumento <= " & LblTxtDocF1.Txt.EditValue & vbCrLf


			StrCond += ")"
		End If

		'Verificar que el formato este cargado si no esperar a que se carge
		Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
		If FormatoCargado Then
			Dim Informe As New Cl_Informes(Me)
			Try
				'Se valida si el lote ingresado existe
				If CboLote.Enabled Then
					If Cl_FuncionesBD.GetLoteCampoString(CboLote.Text, TblTabla.TxtClave.Text, "StrLote") = String.Empty AndAlso CboLote.Text <> "" Then
						Cl_FuncionesForms.MensajeAdvierte(String.Format("El lote {0} no pertenece al producto {1}.", CboLote.Text, TblTabla.TxtClave.Text) & vbCrLf & vbCrLf & "Valide porfavor.")
						Exit Sub
					End If
				End If

				Informe.ImprimeDato(GetSqlImprimeProducto(Tabla, StrCond), Reporte, Destino, IntFormato)

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		End If
	End Sub
	Public Function GetSqlImprimeProducto(ByVal PProducto As HgiComboTabla, ByVal PSql1 As String) As String

		Try

			Dim StrLote As String

			If CboLote.Text = "" Or TblTabla.TxtClave.Text = "*" Then
				StrLote = "0"
			Else
				StrLote = CboLote.Text
			End If

			Return Cl_FuncionesBD.GetSqlProducto(PProducto, PSql1, StrLote, "0", "0")

		Catch ex As Exception
			Return ""
		End Try
	End Function

	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


		'Dim IntFormato As Integer
		Dim Pformato As Byte()

		Reporte = New XtraReport

		Try
			IntFormato = CboFormato.EditValue

			If FormatoDestinoRuta Then
				'Destino
				Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")


			End If

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")

			' IntTipoFormato = 2

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Reporte.LoadLayout(Pstrem1)


			'Terminar hilo
			FormatoCargado = True

			Cl_VariablesGlobales.trd.Abort()
			Cl_VariablesGlobales.trd = Nothing
		Catch ex As ArgumentNullException
			Cl_VariablesGlobales.trd.Abort()
			Cl_VariablesGlobales.trd = Nothing


			FormatoCargado = True
		Catch ex As ThreadAbortException
			Cl_VariablesGlobales.trd.Abort()
			Cl_VariablesGlobales.trd = Nothing
			FormatoCargado = True

		Catch ex As Exception
			Cl_VariablesGlobales.trd.Abort()
			Cl_VariablesGlobales.trd = Nothing
			Cl_Funciones.DesplegarError(ex)
			FormatoCargado = True
		End Try
	End Sub
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		CmdImprimir.Enabled = FormatoCargado
		CmdImprimir.Enabled = True
		Cl_VariablesGlobales.trd = New Thread(AddressOf EstablecerFormatoImpresion)
		Cl_VariablesGlobales.trd.IsBackground = True
		Cl_VariablesGlobales.trd.Start()
		'Do Until FormatoCargado = True
		'Loop
		'CmdImprimir.Enabled = FormatoCargado
	End Sub



	Private Sub RgrTipoInforme_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgrTipoInforme.SelectedIndexChanged
		Dim Strsql As String
		Dim PTipo As Integer
		ChkFiltrosMaestro.Enabled = False
		ChkFiltrosDocumento.Enabled = False
		ChkFiltrosInmueble.Enabled = False

		ChkFiltrosMaestro.Checked = False
		ChkFiltrosDocumento.Checked = False
		ChkFiltrosInmueble.Checked = False


		Select Case RgrTipoInforme.EditValue
			Case 1
				ChkFiltrosMaestro.Enabled = True
				ChkFiltrosDocumento.Enabled = True
				ChkFiltrosInmueble.Enabled = True
				PTipo = 8
				TblTabla.Tabla = "TblTerceros"
				TblTabla.titulo = "Terceros"
				TblTabla.TxtClave.Text = "*"

				TblMaestro1.Tabla = "TblTiposTercero"
				TblMaestro1.titulo = "Tipo Tercero"
				TblMaestro1.TxtClave.Text = "*"

				TblMaestro2.Tabla = "TblVendedores"
				TblMaestro2.titulo = "Vendedor"
				TblMaestro2.TxtClave.Text = "*"

				CboLote.Visible = False
				LblLote.Visible = False

			Case 2
				ChkFiltrosMaestro.Enabled = True
				ChkFiltrosDocumento.Enabled = True
				'ChkFiltrosInmueble.Enabled = True
				PTipo = 7
				TblTabla.Tabla = "TblProductos"
				TblTabla.titulo = "Productos"
				TblTabla.TxtClave.Text = "*"

				TblMaestro1.Tabla = "TblLineas"
				TblMaestro1.titulo = "Linea"
				TblMaestro1.TxtClave.Text = "*"

				TblMaestro2.Tabla = "TblGrupos"
				TblMaestro2.titulo = "Grupo"
				TblMaestro2.TxtClave.Text = "*"

				CboLote.Visible = True
				LblLote.Visible = True
		End Select
		Strsql = "Select IntIdFormato as Formato,StrNombre as Nombre "
		Strsql += "From TblFormatosNet "
		Strsql += "where IntTipo = " & PTipo
		CboFormato.Text = ""
		'With CboFormato

		'    .Properties.DataSource = Nothing
		'    .Properties.DisplayMember = "Nombre"
		'    .Properties.ValueMember = "Formato"

		'    .Properties.DataSource = CMDFORNom.SelectSql(Strsql)


		'End With

		Cl_Funciones.CargarCombo(CboFormato, Strsql)
	End Sub

	Private Sub CboFormato_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboFormato.SelectedIndexChanged
		EstablecerFormato()
	End Sub

	Private Sub ChkFiltrosTercero_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkFiltrosMaestro.CheckedChanged, ChkFiltrosDocumento.CheckedChanged, ChkFiltrosInmueble.CheckedChanged
		GrFiltrosMaestro.Enabled = ChkFiltrosMaestro.Checked
		GrFiltrosDocumento.Enabled = ChkFiltrosDocumento.Checked
		GrFiltrosInmueble.Enabled = ChkFiltrosInmueble.Checked

		If Not RgrTipoInforme.EditValue = 2 Then
			Exit Sub
		End If

		If TblTabla.TxtClave.Text = "*" Or TblTabla.TxtClave.Text = String.Empty Then
			CboLote.Enabled = False
			CboLote.Text = String.Empty
			Exit Sub
		End If

		If ChkFiltrosMaestro.Checked Then
			If CboLote.Properties.Items.Count <= 0 Then
				ActualizaComboLote()
			End If
			CboLote.Enabled = True
			CboLote.SelectedIndex = 0
		Else
			CboLote.Text = String.Empty
		End If
	End Sub

	Private Sub TblTabla_Cambia(sender As Object, e As EventArgs) Handles TblTabla.Cambia

		'Valida que se este imprimiendo producto
		If Not RgrTipoInforme.EditValue = 2 Then
			Exit Sub
		End If

		If Not ChkFiltrosMaestro.Checked Then
			Exit Sub
		End If

		If TblTabla.TxtClave.Text = "*" Or TblTabla.TxtClave.Text = String.Empty Then
			CboLote.Enabled = False
		Else
			CboLote.Enabled = True
			'Se agrega para solo valide el texto pasado medio segundo
			'Para evitar que este validando el texto cada que se ingresa un digito
			TimerDigitacion.Stop()
			TimerDigitacion.Start()
		End If
	End Sub

	Private Sub TblTabla_Leave(sender As Object, e As EventArgs) Handles TblTabla.Leave

		'Valida que se este imprimiendo producto
		If Not RgrTipoInforme.EditValue = 2 Then
			Exit Sub
		End If

		If Not ChkFiltrosMaestro.Checked Then
			Exit Sub
		End If

		ActualizaComboLote()
	End Sub
	Public Sub ActualizaComboLote()
		Dim Strsql As String

		If Not (TblTabla.TxtClave.Text = "*" Or TblTabla.TxtClave.Text = String.Empty) Then
			Strsql = "SELECT DISTINCT StrLote FROM TblLotes" & vbCrLf
			Strsql += "WHERE StrProducto = '" & TblTabla.TxtClave.Text & "'" & vbCrLf

			If Cl_FuncionesBD.GetEmpresaCampoString("IntFechaLote") Then
				Strsql += "AND DatVencimiento >= GETDATE()" & vbCrLf
			End If
			Cl_Funciones.CargarCombo(CboLote, Strsql)

			If CboLote.Properties.Items.Count > 0 Then
				CboLote.SelectedIndex = 0
			Else
				CboLote.Text = String.Empty
			End If
		End If
	End Sub

	Private Sub TimerDigitacion_Tick(sender As Object, e As EventArgs) Handles TimerDigitacion.Tick
		TimerDigitacion.Stop()

		If Not Cl_Funciones.NombrexClave("TblProductos", TblTabla.TxtClave.Text, "0", "0", "") = String.Empty Then
			ActualizaComboLote()
		Else
			CboLote.Properties.Items.Clear()
		End If
	End Sub
End Class