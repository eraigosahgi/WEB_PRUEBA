Imports FworkHgi
Imports HGInetFormularios
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Threading
Imports HGIFe

''' <summary>
''' Clae general para controlar los d
''' </summary>
''' <remarks></remarks>
Public Class CtrlConDocumentos
	Public Forma As FrmConDocumentos
	Public FuncionesBd As New Cl_FuncionesBD(Forma)
	Public CmdDetalleDoc As New Cl_EjecutarSQL
	Public OperacionForm As Cl_Versiones.AccionFrm
	'Public Reporte As XtraReport
	Public Reporte As InformeDocumentosHgi
	Public SubReporteAnexo As SubInformeCartera
	Public ImprimeAnexo As Boolean
	Public IntFormato As Integer
	Public Destino As Integer
	Public SeparaDoc As Boolean
	Public IntTipoFormato As Integer
	Public trd As Thread
	Public FormatoCargado As Boolean = False
	Public SolicitarImp As Boolean = False


	''' <summary>
	''' Leer el documento requerido
	''' </summary>
	''' <param name="PComprobante"></param>
	''' <param name="PDocumento"></param>
	''' <remarks></remarks>
	Public Sub LeerDocumento(ByVal PComprobante As String, ByVal PDocumento As Long, ByVal Foco As Boolean)
		Dim VActivar As Boolean = True
		Try
			'Validar si el documento existe  
			'HabilitarCamposDocumento(2, False)
			If Cl_FuncionesContables.ExisteDoc(PComprobante, PDocumento, Forma.DatFecha1, OperacionForm) Then
				'MostrarDetalleDocumento(PComprobante, PDocumento, Foco)
				OperacionForm = Cl_Versiones.AccionFrm.Editar
				VActivar = True
                If Forma.CmdGestion.Tag = True Then
                    VActivar = True
                End If

                Select Case Cl_VariablesGlobales.BloqueoDocumentoInterfaz
                    Case 1
                        If Cl_FuncionesBD.GetConDocumentoCampoInteger(PComprobante, PDocumento, "IntTipo") > 0 Then
                            VActivar = False
                        End If
                    Case 2
                        If Cl_FuncionesBD.GetConDocumentoCampoInteger(PComprobante, PDocumento, "IntTipo") = 1 Then
                            VActivar = False
                        End If
                    Case 3
                        If Cl_FuncionesBD.GetConDocumentoCampoInteger(PComprobante, PDocumento, "IntTipo") = 2 Then
                            VActivar = False
                        End If
                End Select


                If Cl_FuncionesBD.ValidaDocConPeriodo(Forma, PComprobante, PDocumento, False) = False Then
					VActivar = False
				End If
				If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
					VActivar = False
				End If

				HabilitarCamposDocumento(2, VActivar)
                MostrarDetalleDocumento(PComprobante, PDocumento, Foco)
                LeerEncabezado(PComprobante, PDocumento, Foco)


                If Cl_FuncionesBD.GetConDocumentoCampoInteger(PComprobante, PDocumento, "IntEstado") = 2 Then
                    Forma.LblAnulado.Visible = True
                Else
                    Forma.LblAnulado.Visible = False
                End If
            Else

				'Si no existe es nuevo     
				If ValidaConsecutivoDocumento() Then
					OperacionForm = Cl_Versiones.AccionFrm.Nuevo
					MostrarDetalleDocumento(PComprobante, PDocumento, Foco)
					LimpiarDatos(Foco)
					VActivar = True
				Else
					Forma.Documento.Focus()
					VActivar = False
				End If
                Forma.LblAnulado.Visible = False

            End If


			HabilitarCamposDocumento(2, VActivar)
			'MostrarTotales()

		Catch ex As InvalidCastException

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Limpia los datos del formulario
	''' </summary>
	''' <remarks></remarks>
	Private Sub LimpiarDatos(ByVal Pfoco As Boolean)
		'Forma.DatFecha1.EditValue = ""
		If Pfoco Then
			'Forma.DatFecha1.EditValue = Date.Now.Date
			Forma.DatFecha1.Focus()
		End If
        Forma.TxtObservaciones.Text = Nothing

    End Sub

	''' <summary>
	''' Carga el detalle del documento
	''' </summary>
	''' <param name="PComprobante"></param>
	''' <param name="PDocumento"></param>
	''' <remarks></remarks>
	Public Sub MostrarDetalleDocumento(ByVal PComprobante As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim Sql As String = ""
		Dim StrCondicion As String = ""
		Sql += "Select" & vbCrLf
		Sql += "IntId as Id" & vbCrLf
		Sql += ",IntEmpresa as Empresa" & vbCrLf
		Sql += ",StrComprobante as Comprobante" & vbCrLf
		Sql += ",IntDocumento as Documento" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Sql += ",StrCuentaNIIF as Cuenta" & vbCrLf
			Sql += ",StrCuentaPCGA as " & Cl_VariablesGlobales.TitCuentaAux & vbCrLf

		Else
			Sql += ",StrCuentaPCGA as Cuenta" & vbCrLf
			Sql += ",StrCuentaNIIF as " & Cl_VariablesGlobales.TitCuentaAux & vbCrLf

		End If

		Sql += ",StrDetalle as Detalle" & vbCrLf
		Sql += ",StrTercero as Tercero" & vbCrLf
		Sql += ",StrTercero2 as Tercero2" & vbCrLf
		Sql += ",StrReferencia as Referencia" & vbCrLf
		Sql += ",StrSucursal as Sucursal" & vbCrLf
		Sql += ",StrCCosto as CCosto" & vbCrLf
		Sql += ",StrSubCCosto as SubCCosto" & vbCrLf
		Sql += ",StrActivo as Activo" & vbCrLf
		Sql += ",DatFecha as Fecha" & vbCrLf
		Sql += ",IntDebito as Debito" & vbCrLf
		Sql += ",IntCredito as Credito" & vbCrLf
		Sql += ",IntBase as Base" & vbCrLf
		Sql += ",IntBase2 as Base2" & vbCrLf

		Sql += "From TblConDetalleDocumentos" & vbCrLf
		Sql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Sql += "And StrComprobante = '" & PComprobante & "'" & vbCrLf
		Sql += "And IntDocumento = " & PDocumento & vbCrLf
		Sql += "Order by IntId" & vbCrLf

		Forma.DgrDetalle.DataSource = CmdDetalleDoc.SelectSqlDataSet(Sql, "TB1").Tables(0)
		CmdDetalleDoc.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
		CmdDetalleDoc.ds.Tables(0).Columns("Comprobante").DefaultValue = PComprobante
		'CmdDetalleDoc.ds.Tables(0).Columns("Referencia").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("Documento").DefaultValue = PDocumento
		CmdDetalleDoc.ds.Tables(0).Columns("Tercero").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("Tercero2").DefaultValue = 0

		CmdDetalleDoc.ds.Tables(0).Columns("Sucursal").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("CCosto").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("SubCCosto").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("Activo").DefaultValue = 0
		Try
			CmdDetalleDoc.ds.Tables(0).Columns("Fecha").DefaultValue = Forma.DatFecha1.EditValue
		Catch ex As Exception

		End Try

		CmdDetalleDoc.ds.Tables(0).Columns("Debito").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("Credito").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("Base").DefaultValue = 0
		CmdDetalleDoc.ds.Tables(0).Columns("Base2").DefaultValue = 0





		'Poner Totales 







		Forma.DgrDetalle.GridView1.Columns("Fecha").Visible = False
		FormatoGridDetalleDoc()

		MostrarTotales()
		If PFoco Then
			'CmdDetalleDoc.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			Forma.DgrDetalle.GridView1.MoveLast()


			'Forma.DgrDetallePago.GridView1.FocusedRowHandle = Forma.DgrDetallePago.GridView1.RowCount

			Forma.DgrDetalle.GridView1.FocusedColumn = Forma.DgrDetalle.GridView1.Columns("Cuenta")
			Forma.DgrDetalle.Focus()
			'System.Windows.Forms.Application.DoEvents()
			'System.Windows.Forms.SendKeys.Send("{DOWN}")
			'System.Windows.Forms.SendKeys.Send("{DOWN}")







		End If
		Forma.DgrDetalle.SetOpcionesDocumento()

		'FormatoGridDetalleDoc()

	End Sub

	''' <summary>
	''' Formato de grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGridDetalleDoc()
		Try
			With Forma.DgrDetalle.GridView1
				.OptionsView.ShowFooter = True
				'.Columns("Id").Visible = False
				.Columns("Empresa").Visible = False
				.Columns("Comprobante").Visible = False
				.Columns("Documento").Visible = False
				.Columns("Id").Visible = False
				'.Columns("Base2").Visible = False
				.Columns("Fecha").Visible = False

				.Columns("Tercero2").Visible = Forma.CapTercero2
				.Columns("Tercero").Tag = "TblTerceros"
				.Columns("Tercero2").Tag = "TblTerceros"
				.Columns("Referencia").Tag = "QryConSaldos"
				.Columns("Cuenta").Tag = Cl_VariablesGlobales.PlanContable
				Try
					.Columns(Cl_VariablesGlobales.TitCuentaAux).Tag = Cl_VariablesGlobales.PlanContableAux
				Catch ex As Exception

				End Try


				.Columns("Sucursal").Tag = "TblSucursales"
				.Columns("CCosto").Tag = "TblCCosto"
				.Columns("SubCCosto").Tag = "TblSubCCosto"
				.Columns("Activo").Tag = "TblConActivos"

				.Columns("Referencia").CustomizationCaption = "OK"

				'.Columns("Tercero").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTerceros")
				'.Columns("Cuenta").ColumnEdit = Cl_Funciones.GetHgiLookup("TblPlanContable")
				'.Columns("Sucursal").ColumnEdit = Cl_Funciones.GetHgiLookup("TblSucursales")
				'.Columns("CCosto").ColumnEdit = Cl_Funciones.GetHgiLookup("TblCCosto")
				'.Columns("SubCCosto").ColumnEdit = Cl_Funciones.GetHgiLookup("TblSubCCosto")
				'.Columns("Activo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblConActivos")

				'Forma.DgrDetallePago, False)

				'Forma.DgrDetallePago.PonerFormatoColumna("Debito", Cl_VariablesGlobales.RePFormatoValorTot)
				'Forma.DgrDetallePago.PonerFormatoColumna("Credito", Cl_VariablesGlobales.RePFormatoValorTot)
				'Forma.DgrDetallePago.PonerFormatoColumna("Base", Cl_VariablesGlobales.RePFormatoValorTot)
				'Forma.DgrDetallePago.PonerFormatoColumna("Base2", Cl_VariablesGlobales.RePFormatoValorTot)

				Forma.DgrDetalle.PonerFormatoColumna("Debito", Cl_VariablesGlobales.RepFormatoCalculadoraV)
				Forma.DgrDetalle.PonerFormatoColumna("Credito", Cl_VariablesGlobales.RepFormatoCalculadoraV)
				Forma.DgrDetalle.PonerFormatoColumna("Base", Cl_VariablesGlobales.RepFormatoCalculadoraV)
				Forma.DgrDetalle.PonerFormatoColumna("Base2", Cl_VariablesGlobales.RepFormatoCalculadoraV)

				Forma.DgrDetalle.PonerTotalGrid("Debito", 1)
				Forma.DgrDetalle.PonerTotalGrid("Credito", 1)


				Forma.DgrDetalle.GridView1.Appearance.FooterPanel.BackColor = Color.LightSteelBlue
				Forma.DgrDetalle.GridView1.Appearance.FooterPanel.BackColor2 = Color.White
				Forma.DgrDetalle.GridView1.Appearance.FooterPanel.ForeColor = Color.Black
				Forma.DgrDetalle.GridView1.Appearance.FooterPanel.BorderColor = Color.Transparent

				With Forma.DgrDetalle.GridView1
					.Columns("Cuenta").Width = 80

					Try
						.Columns(Cl_VariablesGlobales.TitCuentaAux).Width = 80
					Catch ex As Exception

					End Try

					If Cl_VariablesGlobales.ModoGral <> 2 Then
						.Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = False

					End If

					.Columns("Tercero").Width = 80
					.Columns("Tercero2").Width = 80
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

		Dim IntDebito1 As Decimal
		Dim IntCredito1 As Decimal
		Dim IntDif1 As Decimal
		Try


			With Forma.DgrDetalle.GridView1
				IntCredito1 = .Columns("Credito").SummaryItem.SummaryValue
				IntDebito1 = .Columns("Debito").SummaryItem.SummaryValue
			End With
			IntDif1 = IntCredito1 - IntDebito1
			'Forma.TotalDebito.Text = Format(IntDebito, "n2")

			'Forma.TotalDebito.Properties.Mask.EditMask = Cl_VariablesGlobales.FormatoValor.DisplayFormat.FormatString
			'Forma.TotalCredito.Properties.Mask.EditMask = Cl_VariablesGlobales.FormatoValor.DisplayFormat.FormatString
			'Forma.Diferencia1.Properties.Mask.EditMask = Cl_VariablesGlobales.FormatoValor.DisplayFormat.FormatString

			Forma.TxtTotalDebito.EditValue = IntDebito1
			Forma.TxtTotalCredito.EditValue = IntCredito1
			Forma.TxtDiferencia.Text = IntDif1
			If IntDif1 <> 0 Then
				Forma.TxtDiferencia.BackColor = Color.Red

			Else
				Forma.TxtDiferencia.BackColor = Color.White
			End If
		Catch ex As Exception

		End Try
	End Sub



	''' <summary>
	''' Graba el docuemtno actual
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function Grabar() As Boolean
		If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, Forma.DatFecha1.Text, True) = False Then
			Forma.DatFecha1.Focus()
			Return False
		End If
		If ValidaFechaDocumento(True) = False Then
			Forma.DatFecha1.Focus()
			Return False
		End If

		If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
			Forma.DatFecha1.Focus()
			Return False
		End If
		GuardarDoc()
		Return True
	End Function

	''' <summary>
	''' Guarda o actualiza el documento
	''' </summary>
	''' <remarks></remarks>
	Private Sub GuardarDoc()
		Dim Sql As String = ""
		If OperacionForm = Cl_Versiones.AccionFrm.Nuevo Then
            Sql += "Insert into TblConDocumentos(IntEmpresa,StrComprobante,IntDocumento,IntAno,IntPeriodo,DatFecha,StrObservaciones)" & vbCrLf
            Sql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Sql += ",'" & Forma.Comprobante.TxtClave.Text & "'" & vbCrLf
			Sql += "," & Forma.Documento.Text & vbCrLf
			Sql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Sql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Sql += ",'" & Forma.DatFecha1.EditValue & "'"
            Sql += ",'" & Forma.TxtObservaciones.Text & "'"

        End If


		If OperacionForm = Cl_Versiones.AccionFrm.Editar Then
			Sql += "Update TblConDocumentos" & vbCrLf
			Sql += "Set IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Sql += ",IntPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Sql += ",DatFecha ='" & Forma.DatFecha1.Text & "'" & vbCrLf
            Sql += ",StrObservaciones ='" & Forma.TxtObservaciones.Text & "'" & vbCrLf
            Sql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Sql += "And StrComprobante = '" & Forma.Comprobante.TxtClave.Text & "'" & vbCrLf
			Sql += "And IntDocumento = " & Forma.Documento.Text

			Cl_Funciones.EjecutaInstruccion(Sql, 1)
			Sql += "Update TblConDetalleDocumentos" & vbCrLf
			Sql += "Set DatFecha ='" & Forma.DatFecha1.Text & "'" & vbCrLf
			Sql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Sql += "And StrComprobante = '" & Forma.Comprobante.TxtClave.Text & "'" & vbCrLf
			Sql += "And IntDocumento = " & Forma.Documento.Text
		End If

		Dim result As String
		result = Cl_Funciones.EjecutaInstruccion(Sql, 0)
		If result = "OK" Then

			GuardarDetalleDoc()
		Else
			Cl_FuncionesForms.MensajeError(result)

		End If
		If OperacionForm = Cl_Versiones.AccionFrm.Nuevo Then
			LeerDocumento(Forma.Comprobante.TxtClave.Text, Forma.Documento.Text, True)
			OperacionForm = Cl_Versiones.AccionFrm.Editar
			'Documento_TeclaEnter(sender)
		End If

	End Sub

	''' <summary>
	''' Guarda el detalle doc
	''' </summary>
	''' <remarks></remarks>
	Public Sub GuardarDetalleDoc()
		CmdDetalleDoc.GrabarGrid()

		'Dim str As String
		'Try
		'    If CmdDetalleDoc.ds.HasChanges Then

		'        str = CmdDetalleDoc.ActualizarDatosDataSet(cmdDetalleDoc.ds, "TB1")
		'        If str = "OK" Then
		'            'MostrarDetalleDocumento(Forma.Comprobante.TxtClave.Text, Forma.Documento.Text)
		'        Else
		'            Cl_FuncionesForms.MensajeError(str)
		'        End If
		'    End If
		'Catch ex As Exception
		'    Cl_Funciones.DesplegarError(ex)
		'End Try
	End Sub

	''' <summary>
	''' Valida el consecutivo 
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function ValidaConsecutivoDocumento() As Boolean
		Dim consecutivo As String
		If Forma.IntControlConsecutivo = 0 Then
			Return True
		End If

		If Cl_FuncionesBD.GetDocumentoConConsecutivo(Forma.Comprobante.TxtClave.Text) Then
			consecutivo = Cl_FuncionesBD.GetDocumentoConConsecutivo(Forma.Comprobante.TxtClave.Text) + 1
			If Forma.Documento.Text <> consecutivo Then
				Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
				Forma.Documento.Text = consecutivo
				Return False
			End If
		End If
		Return True
	End Function

	''' <summary>
	''' Valida que la fecha este en el perido
	''' </summary>
	''' <param name="Foco"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function ValidaFechaDocumento(ByVal Foco As Boolean) As Boolean
		Dim FechaDoc As Date
		If Cl_FuncionesBD.GetComprobanteCampoByte(Forma.Comprobante.TxtClave.Text, "IntContFecha") = 1 Then
			FechaDoc = Cl_FuncionesBD.GetConDocumentoCampoFecha(Forma.Comprobante.TxtClave.Text, Forma.Documento.Text - 1, "DatFecha")
			If Cl_FuncionesFecha.Fecha(FechaDoc) > Cl_FuncionesFecha.Fecha(Forma.DatFecha1.EditValue) Then
				Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
				Forma.DatFecha1.Focus()
				Return False
			End If
		End If

		Return True
	End Function

	''' <summary>
	''' Carga Valores por defecto
	''' </summary>
	''' <remarks></remarks>
	Public Sub ValoresDefecto()
		LeerDocumento("0", 0, False)

		Forma.DgrDetalle.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
	End Sub
	Public Sub HabilitarCamposDocumento(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'    Exit Sub
		'HabilitarEncabezado(Paccion, PHabilita)
		HabilitarBotones(Paccion, PHabilita)
		HabilitarDetalle(Paccion, Forma.CmdGrabar.Enabled)
		'HabilitarTotales(Paccion, Forma.CmdGrabar.Enabled)
		HabilitarTotales(1, True)





	End Sub
	'Public Sub HabilitarEncabezado(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
	'    For Each pcontrol In forma.PanelEncabezado.Controls
	'        Cl_FuncionesForms.HabilitarControles(pcontrol, Paccion, PHabilita)
	'    Next
	'End Sub
	Public Sub HabilitarDetalle(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		For Each pcontrol In Forma.PanelDetalle.Controls
			Cl_FuncionesForms.HabilitaControl(pcontrol, Paccion, PHabilita)
		Next
	End Sub

	Public Sub HabilitarBotones(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Cl_Versiones.ActivarOpcionesxForm(forma.ControlesActivar, "1021")

		For Each pcontrol In Forma.PanelBotones.Controls
			If pcontrol.tag = True Then
				Cl_FuncionesForms.HabilitaControl(pcontrol, Paccion, PHabilita)
			End If
		Next
		If Paccion = 2 Then
			If Cl_VariablesGlobales.Reimprimir Then
				If Forma.CmdImprimir.Tag = True Then
					Forma.CmdImprimir.Enabled = True
					Forma.CmdImprimirLote.Enabled = True
				End If
			End If

		End If
	End Sub
	Public Sub HabilitarTotales(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		For Each pcontrol In Forma.PanelTotales.Controls
			Cl_FuncionesForms.HabilitaControl(pcontrol, Paccion, PHabilita)
		Next
		'For Each pcontrol In Forma.PanelTotales.Controls
		'Cl_FuncionesForms.HabilitarControles(pcontrol, 1, False)
		'Next

	End Sub
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		'Reporte = New XtraReport
		Reporte = New InformeDocumentosHgi

		Try
			If FormatoDestinoRuta Then
				'Formato 
				IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoDocumentoCon")


			End If

			If FormatoDestinoRuta Then
				'Destino
				Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
				'Separa Doc
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")


			End If

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
			ImprimeAnexo = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera")
			IntTipoFormato = 4

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Reporte.LoadLayout(Pstrem1)


			'Terminar hilo
			trd.Abort()
		Catch ex As ArgumentNullException
			FormatoCargado = True
		Catch ex As ThreadAbortException
			FormatoCargado = True

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub ImprimirDocumento(NumRep As Byte)

		'Verificar que el formato este cargado si no esperar a que se carge
		Try
			Do While FormatoCargado = False
			Loop
			Dim Informe As New Cl_Informes(Forma)
			Dim Documento As Long
			Documento = CLng(Forma.Documento.Text)
            Informe.ImprimeDocumentoPagoSubReporte(GetSqlImprimeDocumento(Forma.Documento.Text), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte, SubReporteAnexo, ImprimeAnexo, Destino, Forma.Documento.Text, Forma.Comprobante.TxtClave.Text, True, Nothing, IntFormato)
            'suma una impresion mas al comprobante
            Cl_FuncionesBD.SetConDocumentoCampoInteger(Forma.Comprobante.TxtClave.Text, Forma.Documento.Text, "Impresiones", Cl_FuncionesBD.GetConDocumentoCampoInteger(Forma.Comprobante.TxtClave.Text, Forma.Documento.Text, "Impresiones") + 1)
        Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Function GetSqlImprimeDocumento(ByVal Ndoc As Long) As String
		Try
			Return Cl_FuncionesFormatos.GetSqlComprobante(Forma.Comprobante.TxtClave.Text, Ndoc, IntFormato)
		Catch ex As Exception
			Return ""
		End Try
	End Function
	Public Function GetSqlAnexo(ByVal NumRep As Byte, ByVal PintFormato As Integer, ByVal PDocumento As Long) As String

		Return Cl_FuncionesFormatos.GetSqlAnexo(Forma, NumRep, PintFormato, Forma.Comprobante.TxtClave.Text, PDocumento)
	End Function
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = Application.CurrentCulture.Clone
		trd.IsBackground = True
		trd.Start()
	End Sub

	''' <summary>
	''' Imprimir documentos en lote
	''' </summary>
	''' <param name="DocInicio"></param>
	''' <param name="DocFinal"></param>
	''' <remarks></remarks>
	Public Sub ImprimirDocLote(ByVal DocInicio As Integer, ByVal DocFinal As Integer)
		Dim Informe As New Cl_Informes(Forma)
		Dim i As Integer = 0
		Dim Ndoc As Integer = 0
		Dim SqlDoc(1) As String
		Dim Doc As Integer = 0
		Dim Tra As String
		Try
			Tra = Forma.Comprobante.TxtClave.Text

			Ndoc = DocFinal - DocInicio + 1
			Doc = DocInicio
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & DocInicio & " a " & DocFinal
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
			Array.Resize(SqlDoc, Ndoc)
			For i = 0 To Ndoc - 1
				SqlDoc(i) = GetSqlImprimeComprobante(Doc)
				Doc += 1
			Next i
			Informe.ImprimePagosLote(SqlDoc, Reporte, Tra, DocInicio, DocFinal, Destino, SeparaDoc, True, IntFormato, "2")

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Sql del Comprobante
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlImprimeComprobante(ByVal Ndoc As Long) As String
		Try

			Return Cl_FuncionesFormatos.GetSqlComprobante(Forma.Comprobante.TxtClave.Text, Ndoc, IntFormato)
		Catch ex As Exception
			Return ""
		End Try
	End Function

    Public Function LeerEncabezado(ByVal PComprobante As String, ByVal Pdocumento As Long, ByVal Foco As Boolean) As Boolean
        Dim StrSql As String
        If Forma.Comprobante.TxtClave.Text = "" Then
            Exit Function
        End If
        Try
            StrSql = "Select IntEmpresa As Empresa" & vbCrLf
            StrSql += ",StrObservaciones As Observaciones" & vbCrLf

            StrSql += "FROM TblConDocumentos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And StrComprobante = '" & PComprobante & "'" & vbCrLf
            StrSql += "And IntDocumento = " & Pdocumento & vbCrLf
            Forma.LectorDoc = New BindingSource
            Forma.CmdDoc = New Cl_EjecutarSQL(1)

            With Forma

                .TxtObservaciones.DataBindings.Clear()

                .LectorDoc.DataSource = Forma.CmdDoc.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

                'Enlace de datos
                .TxtObservaciones.DataBindings.Add(New Binding("Text", Forma.LectorDoc, "Observaciones", True))

            End With
        Catch ex As Exception
            Throw ex
        End Try

    End Function
End Class
