Option Explicit On
'Option Strict On
Imports FworkHgi
Imports HGInetFormularios
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Threading
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe
Imports LibreriaGlobalHGInet

Public Class CtrlCausaciones
	Public forma As FrmCausaciones


	Dim Informe As New Cl_Informes(forma)
	Dim rep As New DevExpress.XtraReports.UI.XtraReport
	'Public Reporte As XtraReport
	Public Reporte As InformeDocumentosHgi
	Public SubReporteAnexo As SubInformeCartera
	Public Destino As Integer
	Public ImprimeAnexo As Boolean
	Public EnvAnexo As Boolean
	Public SeparaDoc As Boolean
	Public IntFormato As Integer
	Public IntTipoFormato As Integer
	Public SolicitarImp As Boolean = False
	Public trd As Thread
	Public FormatoCargado As Boolean = False
	Friend WithEvents FormatoBtnAnexo As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Public CmdAnexos As New Cl_EjecutarSQL()
	Dim bolValidaDatoCero As Boolean
	''' <summary>
	''' Establecer formato de impresión
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		'Reporte = New XtraReport
		Reporte = New InformeDocumentosHgi

		Try
			If FormatoDestinoRuta Then
				'Formato 
				IntFormato = Cl_FuncionesBD.GetTransaccionCampoInteger(forma.Transaccion.TxtClave.Text, "IntFormatoFactura")
			End If

			If FormatoDestinoRuta Then
				'Destino
				Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")

				'Separa Doc
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")

				'Ruta

			End If

			'Informe Ppal
			ImprimeAnexo = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera")
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")

			IntTipoFormato = 3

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

	''' <summary>
	''' Imprime el documentos actual
	''' </summary>
	''' <remarks></remarks>
	Public Sub ImprimirCausacion(NumRep As Byte)
		Dim Informe As New Cl_Informes(forma)
		Dim Documento As Long
		Dim i As Integer = 0
		'Obtiene el número de veces que se va a imprimir el informe.
		Try
			Dim NroCopias = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntNrCopias")
			Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")

			For i = 0 To NroCopias - 1

				If Cl_VariablesGlobales.GrabarAlImprimir Then
					Grabar()
				End If

				If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntActualizaConsecutivo") = 1 Then
					ActualizaconsecutivoDocumento()
				End If

				'Valida si la interfaz contable tiene documentos descuadreados para que no imprima el documento
				If forma.InterfazContable = False Then
					Exit Sub
				End If

				Documento = CLng(forma.Documento.Text)
				Try
					Informe.ImprimeDocumentoPagoSubReporte(GetSqlImprimeCausacion(Documento), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte, SubReporteAnexo, ImprimeAnexo, Destino, forma.Documento.Text, forma.Transaccion.TxtClave.Text, True, Nothing, IntFormato)
					Cl_FuncionesBD.SetDocumentoCampoInteger(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.Text), "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.Text), "Impresiones") + 1)
				Catch ex As Exception
					Throw ex
				End Try
			Next

		Catch ex As Exception
			Throw ex
		End Try



	End Sub

	''' <summary>
	''' Sql para imprimir la causación
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlImprimeCausacion(ByVal Ndoc As Long) As String
		Try
			Return Cl_FuncionesFormatos.GetSqlCausacion(forma.Transaccion.TxtClave.Text, Ndoc, IntFormato)
		Catch ex As Exception
			Return ""
		End Try
	End Function
	Public Function GetSqlAnexo(ByVal NumRep As Byte, ByVal PintFormato As Integer, ByVal PDocumento As Long) As String

		Return Cl_FuncionesFormatos.GetSqlAnexo(forma, NumRep, PintFormato, forma.Transaccion.TxtClave.Text, PDocumento)
	End Function

	Public Sub CambiaColumnaDetalle(ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
		Try
			Dim VCampo As String
			Dim VCuenta As String
			Dim VCuentaAux As String
			Dim PermiteDatoCero As Boolean
			Dim Mensaje As String = ""
			Dim RespuestaDato0 As Boolean

			ActualizaDatos()
			PermiteDatoCero = Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntNoPermite0") 'forma.TransaccionG.IntNoPermite0

			If forma.BolValidacionDato0 = True Then
				Exit Sub
			End If

			With forma.DgrDetalle.GridView1
				Try
					VCampo = Columna.PrevFocusedColumn.FieldName
				Catch ex As Exception
					VCampo = ""
				End Try

				Try
					VCuenta = CStr(.GetRowCellValue(.FocusedRowHandle, "Cuenta"))
				Catch ex As Exception
					VCuenta = "0"
				End Try

				Try
					VCuentaAux = CStr(.GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux))
				Catch ex As Exception
					VCuentaAux = "0"
				End Try



				Select Case VCampo
					Case "Cuenta"
						forma.DgrDetalle.SetVrDefectoGrid("Serie", CStr(forma.DgrDetalle.GridView1.RowCount), True, False, False)
						VCuenta = CStr(.GetRowCellValue(.FocusedRowHandle, "Cuenta"))
						If Len(VCuenta) > 0 Then

							If Cl_FuncionesBD.ValidaCuentaNivel(VCuenta, False, Mensaje, False, False) = False Then
								.FocusedColumn = .Columns("Cuenta")
								.SetColumnError(.Columns("Cuenta"), Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
							End If
						End If

						If PermiteDatoCero Then


							If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSucursal") Then
								.FocusedColumn = .Columns("Sucursal")
								Exit Sub
							End If

							If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntCCosto") Then
								.FocusedColumn = .Columns("CCosto")
								Exit Sub
							End If

							If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") Then
								.FocusedColumn = .Columns("SubCCosto")
								Exit Sub
							End If

						End If


					Case "Sucursal", "CCosto", "SubCCosto"
						If PermiteDatoCero Then
							If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "Int" & VCampo) Then
								RespuestaDato0 = forma.validaDato0(VCampo, CStr(.GetRowCellValue(.FocusedRowHandle, VCampo)))
								forma.BolValidacionDato0 = False
							End If

							'Se valida el campo para realizar el cambio de foco al siguiente que este en 0
							If VCampo = "Sucursal" And RespuestaDato0 = True Then
								If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") And CStr(.GetRowCellValue(.FocusedRowHandle, "SubCCosto")) = 0 Then
									forma.BolValidacionDato0 = True
									.FocusedColumn = .Columns("SubCCosto")
									forma.BolValidacionDato0 = False
								End If
								If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntCCosto") And CStr(.GetRowCellValue(.FocusedRowHandle, "CCosto")) = 0 Then
									forma.BolValidacionDato0 = True
									.FocusedColumn = .Columns("CCosto")
									forma.BolValidacionDato0 = False
								End If
							End If

							If VCampo = "CCosto" And RespuestaDato0 = True Then
								If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") And CStr(.GetRowCellValue(.FocusedRowHandle, "SubCCosto")) = 0 Then
									forma.BolValidacionDato0 = True
									.FocusedColumn = .Columns("SubCCosto")
									forma.BolValidacionDato0 = False
								End If
							End If
						End If

						'Case "Valor"
						'Dim VBase As Double
						'Try
						'    VBase = Cl_FuncionesBD.BaseCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), .GetRowCellDisplayText(.FocusedRowHandle, "Valor"))
						'Catch ex As Exception
						'    VBase = 0
						'End Try
						'.SetRowCellValue(.FocusedRowHandle, "Base", VBase)

						'Case "Base"
						'If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaValorConBase") = 1 Then


						'    Dim VValor As Double
						'    Try
						'        VValor = Cl_FuncionesBD.ValorCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), .GetRowCellDisplayText(.FocusedRowHandle, "Base"))
						'    Catch ex As Exception
						'        VValor = 0
						'    End Try
						'    .SetRowCellValue(.FocusedRowHandle, "Valor", VValor)
						'End If
				End Select
				If Len(VCuenta) > 0 And Len(VCuentaAux) > 0 Then
					.Columns("Tercero").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntTercero")
					.Columns("Sucursal").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSucursal")
					.Columns("CCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntCCosto")
					.Columns("SubCCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto")
					.Columns("Activo").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntActivoFijo")
					.Columns("Referencia").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntReferencia")
					.Columns("Base").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntBase")
					.Columns("Base2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntBase2")
				Else
					.Columns("Tercero").OptionsColumn.AllowFocus = True
					.Columns("Sucursal").OptionsColumn.AllowFocus = True
					.Columns("CCosto").OptionsColumn.AllowFocus = True
					.Columns("SubCCosto").OptionsColumn.AllowFocus = True
					.Columns("Activo").OptionsColumn.AllowFocus = True
					.Columns("Referencia").OptionsColumn.AllowFocus = True
					.Columns("Base").OptionsColumn.AllowFocus = True
					.Columns("Base2").OptionsColumn.AllowFocus = True
				End If


			End With
			MostrarTbl()


		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
		End Try




	End Sub

	Public Sub CambiaFilaDetalle(ByVal Fila As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
		Dim VCuenta As String
		Dim VCuentaAux As String
		Dim Sucursal As String
		Dim Ccosto As String
		Dim SubCcosto As String


		With forma.DgrDetalle.GridView1

			If forma.BolValidacionDato0 = True Then
				Exit Sub
			End If

			Try
				VCuenta = CStr(.GetRowCellValue(Fila.PrevFocusedRowHandle, "Cuenta"))
			Catch ex As Exception
				VCuenta = "0"
			End Try
			Try
				VCuentaAux = CStr(.GetRowCellValue(Fila.PrevFocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux))
			Catch ex As Exception
				VCuentaAux = "0"
			End Try

			Try
				Sucursal = CStr(.GetRowCellValue(Fila.PrevFocusedRowHandle, "Sucursal"))
			Catch ex As Exception
				Sucursal = "0"
			End Try

			Try
				Ccosto = CStr(.GetRowCellValue(Fila.PrevFocusedRowHandle, "CCosto"))
			Catch ex As Exception
				Ccosto = "0"
			End Try

			Try
				SubCcosto = CStr(.GetRowCellValue(Fila.PrevFocusedRowHandle, "SubCCosto"))
			Catch ex As Exception
				SubCcosto = "0"
			End Try

			If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntNoPermite0") Then

				If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSucursal") Then
					If Sucursal = "0" Then
						NoPermiteCero("Sucursal", Fila)
						forma.BolValidacionDato0 = False
						Exit Sub
					End If
				End If

				If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntCCosto") Then
					If Ccosto = "0" Then
						NoPermiteCero("CCosto", Fila)
						forma.BolValidacionDato0 = False
						Exit Sub
					End If
				End If

				If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") Then
					If SubCcosto = "0" Then
						NoPermiteCero("SubCCosto", Fila)
						forma.BolValidacionDato0 = False
						Exit Sub
					End If
				End If
				Dim c As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(.FocusedColumn, .FocusedColumn)
				CambiaColumnaDetalle(c)
			End If
		End With

	End Sub
	Public Sub MostrarTbl()

		With forma.DgrDetalle.GridView1
			forma.TblCuenta.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Cuenta"))
			forma.TblTerceroDet.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Tercero"))
			forma.TblCentrosCostoDet.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "CCosto"))
			forma.TblSubCentrosCostoDet.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "SubCCosto"))
			forma.TblActivoDet.TxtClave.Text = CStr(.GetRowCellValue(.FocusedRowHandle, "Activo"))

		End With
	End Sub
	Public Sub HabilitarCamposDocumento(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		HabilitarEncabezado(Paccion, PHabilita)
		HabilitarBotones(Paccion, PHabilita)
		HabilitarDetalle(Paccion, forma.CmdGrabar.Enabled)
		HabilitarTotales(Paccion, forma.CmdGrabar.Enabled)

		Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", forma.Transaccion.TxtClave.Text)

		'convierte el DataTable al objeto
		Dim TransaccionG As TblTransacciones = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

		forma.TblParametro1.titulo = Cl_VariablesGlobales.DocParametro1
		forma.TblParametro1.Visible = TransaccionG.IntParametro1
		forma.TblSucursal.Visible = TransaccionG.IntManSucursal
		forma.TblCCosto.Visible = TransaccionG.IntManCCosto
		forma.TblSubCCosto.Visible = TransaccionG.IntManSubCCosto
		'asigna el nombre a los campos de valor

		forma.TxtValorPar1.Enabled = True
		forma.TxtValorPar1.Visible = TransaccionG.IntValParametro1
		forma.LblValorPar1.Visible = TransaccionG.IntValParametro1
		Try
			forma.LblValorPar1.Text = TransaccionG.StrValParametro1
		Catch ex As Exception
			forma.LblValorPar1.Text = ""
		End Try


		forma.TxtValorPar2.Enabled = True
		forma.TxtValorPar2.Visible = TransaccionG.IntValParametro2
		forma.LblValorPar2.Visible = TransaccionG.IntValParametro2
		Try
			forma.LblValorPar2.Text = TransaccionG.StrValParametro2
		Catch ex As Exception
			forma.LblValorPar2.Text = ""
		End Try

		'se valida si la transacción maenja anexos
		If TransaccionG.IntManejaAnexos = 1 Then
			forma.TabCausacion.TabPages(1).PageVisible = True
			LeerAnexos(forma.Transaccion.TxtClave.Text, forma.Documento.Text)
		Else
			forma.TabCausacion.TabPages(1).PageVisible = False
		End If




	End Sub
	Public Sub HabilitarEncabezado(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		For Each PControl In forma.PanelEncabezado.Controls
			Cl_FuncionesForms.HabilitaControl(CType(PControl, Control), Paccion, PHabilita)
		Next
	End Sub
	Public Sub HabilitarDetalle(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		For Each PControl In forma.PanelDetalle.Controls
			Cl_FuncionesForms.HabilitaControl(CType(PControl, Control), Paccion, PHabilita)
		Next
	End Sub
	Public Sub HabilitarBotones(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Cl_Versiones.ActivarOpcionesxForm(forma.ControlesActivar, "1021")
		Dim PControl As Object

		For Each PControl In forma.PanelBotones.Controls
			If PControl.tag = True Then
				Cl_FuncionesForms.HabilitaControl(CType(PControl, Control), Paccion, PHabilita)
			End If
		Next
		If Paccion = 2 Then
			If Cl_VariablesGlobales.Reimprimir Then
				If forma.CmdImprimir.Tag = True Then
					forma.CmdImprimir.Enabled = True
					'forma.CmdImprimirLote.Enabled = True
				End If
			End If

		End If
	End Sub
	Public Sub HabilitarTotales(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		For Each PControl In forma.PanelTotales1.Controls
			Cl_FuncionesForms.HabilitaControl(CType(PControl, Control), Paccion, PHabilita)
		Next
		'  For Each pcontrol In forma.PanelTotales1.Controls
		'Cl_FuncionesForms.HabilitarControles(pcontrol, 1, True)
		'Next
		'For Each pcontrol In forma.PanelTotales1.Controls
		' Cl_FuncionesForms.HabilitarControles(pcontrol, 2, False)
		' Next
	End Sub
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = Application.CurrentCulture.Clone
		trd.IsBackground = True
		trd.Start()
	End Sub

	Public Sub ActualizaDatos()
		Dim Ret As String
		Dim Tercero As String = forma.TblTercero.TxtClave.Text
		Dim Sucursal As String
		Dim VRet As Double
		Dim VIva As Double
		Dim VRIva As Double
		Dim VRetIca As Double
		Dim Base As Double
		Dim DecimalesDetTr As Byte


		With forma.DgrDetalle.GridView1
			'VCampo = Columna.PrevFocusedColumn.FieldName
			'VCuenta = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
			Try
				'VRet = .GetRowCellValue(.FocusedRowHandle, "Valor") * Cl_FuncionesBD.GetRetencionFtePor(.GetRowCellValue(.FocusedRowHandle, "Ret"), Cl_FuncionesBD.GetTerceroTipoPersona(.GetRowCellValue(.FocusedRowHandle, "Tercero")), Cl_FuncionesBD.GetTerceroRegimen(.GetRowCellValue(.FocusedRowHandle, "Tercero")))
				Base = CDbl(.GetRowCellValue(.FocusedRowHandle, "Valor"))
				Ret = CStr(.GetRowCellValue(.FocusedRowHandle, "Ret"))
				Tercero = CStr(.GetRowCellValue(.FocusedRowHandle, "Tercero"))
				Sucursal = CStr(.GetRowCellValue(.FocusedRowHandle, "Sucursal"))

				If Cl_FuncionesBD.NoManejaBasesReteFteTercero(Tercero) = 1 Then
					VRet = Cl_FuncionesBD.GetRetencionEnlaFte(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.Text), 1, Ret, Base, 0, Tercero)
				ElseIf Base > Cl_FuncionesBD.GetRetencionFteCampoInteger(Ret, "IntBase") Then
					VRet = Cl_FuncionesBD.GetRetencionEnlaFte(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.Text), 1, Ret, Base, 0, Tercero)
				End If

				If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntReteIcaDetalle") Then
					VRetIca = Cl_FuncionesBD.GetRetenciondeIca(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.Text), Base, 0, Sucursal, Tercero)
				Else
					VRetIca = 0
				End If
				VRetIca = Math.Round(VRetIca, Cl_VariablesGlobales.DecimalesValorAdmDet1)
				forma.DgrDetalle.SetVrDefectoGrid("VrRetIca", CStr(VRetIca), False, True, False)


				VRet = Math.Round(VRet, Cl_VariablesGlobales.DecimalesValorAdmDet1)
				forma.DgrDetalle.SetVrDefectoGrid("VrRet", CStr(VRet), False, True, False)

			Catch ex As Exception
				'    .SetRowCellValue(.FocusedRowHandle, "VrRet", 0)
			End Try
			Try
				If GetTerceroIva(Tercero, forma.Transaccion.TxtClave.Text) = True Then

					'VIva = Base * GetIvaTarifa(CStr(.GetRowCellValue(.FocusedRowHandle, "Iva")))
					VIva = Base * Cl_FuncionesBD.GetIvaTarifa(CStr(.GetRowCellValue(.FocusedRowHandle, "Iva")))
				End If
				VIva = Math.Round(VIva, Cl_VariablesGlobales.DecimalesValorAdmDet1)
				forma.DgrDetalle.SetVrDefectoGrid("VrIva", CStr(VIva), False, True, False)
				'.SetRowCellValue(.FocusedRowHandle, "VrIva", VIva)
			Catch ex As Exception
				'.SetRowCellValue(.FocusedRowHandle, "VrIva", 0)
			End Try

			Try


				If Cl_FuncionesBD.NoManejaBasesReteivaTercero(Tercero) = 1 Then
					VRIva = Cl_FuncionesBD.GetRetencionDeIva(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.EditValue), Base, 0, Tercero, VIva, VRet, Ret)
					VRIva = Math.Round(VRIva, Cl_VariablesGlobales.DecimalesValorAdmDet1)
					'forma.DgrDetalle.SetVrDefectoGrid("VrRIva", CStr(VRIva), False, True, False)
				Else
					VRIva = Cl_FuncionesBD.GetRetencionDeIva(forma.Transaccion.TxtClave.Text, CLng(forma.Documento.EditValue), Base, 0, Tercero, VIva, VRet, Ret)
					VRIva = Math.Round(VRIva, Cl_VariablesGlobales.DecimalesValorAdmDet1)
					'forma.DgrDetalle.SetVrDefectoGrid("VrRIva", CStr(VRIva), False, True, False)
				End If
				forma.DgrDetalle.SetVrDefectoGrid("VrRIva", CStr(VRIva), False, True, False)
			Catch ex As Exception

			End Try



		End With
	End Sub

	Public Function ValidaFechaDocumento(ByVal Foco As Boolean) As Boolean
		Dim FechaDoc As Date

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntContFecha") = 1 Then
			FechaDoc = Cl_FuncionesBD.GetDocumentoCampoFecha(forma.Transaccion.TxtClave.Text, forma.Documento.Text - 1, "DatFecha")
			If Cl_FuncionesFecha.Fecha(FechaDoc) > Cl_FuncionesFecha.Fecha(forma.DatFecha.DateTime.Date) Then
				Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
				forma.DatFecha.Focus()
				Return False

			End If
		End If
		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntBloqueoFecha") = 1 Then
			FechaDoc = Cl_FuncionesFecha.Fecha(forma.DatFecha.EditValue)
			If Cl_FuncionesFecha.Fecha(FechaDoc) <> Cl_FuncionesFecha.Fecha(Date.Now) Then
				Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
				forma.DatFecha.Focus()
				Return False
			End If
		End If


		Return True
	End Function
	Public Function ValidaConsecutivoDocumento(ByVal Foco As Boolean) As Boolean

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntManConsecutivo") = 1 Then
			Select Case forma.GIntActualizaConsecutivo
				Case 5
					'If forma.Documento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then
					'    Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
					'    If Foco Then
					'        forma.Documento.Text = Cl_VariablesGlobales.NroEstacion
					'    End If
					'    Return False
					'End If
				Case Else
					If CDbl(forma.Documento.Text) <> CDbl(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.Transaccion.TxtClave.Text)) + 1 And (forma.Documento.Text) <> Cl_VariablesGlobales.NroEstacion Then
						If forma.Documento.Text <> 0 Then
							Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
							If Foco Then
								forma.Documento.Text = CStr(Cl_FuncionesBD.GetDocumentoConsecutivo(forma.Transaccion.TxtClave.Text) + 1)

							End If

							Return False
						End If

					End If
			End Select

		End If
		Return True
	End Function

	Public Shared Function GetTerceroIva(ByVal PstrTercero As String, ByVal PTransaccion As String) As Boolean
		Try

			If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntFactura") = 1 And Cl_FuncionesBD.GetTerceroCampoInteger(PstrTercero, "intregimen") <> 3 Then
				Return True
			Else
				Return Cl_FuncionesBD.GetRetRegimenCampoBoolean(PstrTercero, PTransaccion, "IntIva")
			End If




		Catch ex As Exception

		End Try



	End Function


	Public Shared Function GetIvaTarifa1(ByVal PCodigo As String) As Double
		Dim Strsql As String
		Strsql = "select IntValor  from tblIvas where Intidiva = '" & PCodigo & "'"
		Try
			Return CDbl(Cl_VariablesGlobales.RetornaSql(Strsql))
		Catch ex As Exception
			Return 0
		End Try

	End Function

	''' <summary>
	''' Imprimir documentos en lote
	''' </summary>
	''' <param name="DocInicio"></param>
	''' <param name="DocFinal"></param>
	''' <remarks></remarks>
	Public Sub ImprimirDocLote(ByVal DocInicio As Integer, ByVal DocFinal As Integer, Optional ByVal EnvAnexo As Boolean = False)
		Dim Informe As New Cl_Informes(forma)
		Dim i As Integer = 0
		Dim Ndoc As Integer = 0
		Dim SqlDoc(1) As String
		Dim Doc As Integer = 0
		Dim Tra As String
		Try
			Tra = forma.Transaccion.TxtClave.Text

			Ndoc = DocFinal - DocInicio + 1
			Doc = DocInicio
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & DocInicio & " a " & DocFinal
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Array.Resize(SqlDoc, Ndoc)
			For i = 0 To Ndoc - 1
				SqlDoc(i) = GetSqlImprimeCausacion(Doc)
				Doc += 1
			Next i
			Informe.ImprimePagosLote(SqlDoc, Reporte, Tra, DocInicio, DocFinal, Destino, SeparaDoc, True, IntFormato, "1", EnvAnexo)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub


	Public Function Grabar() As Boolean
		Dim TransaccionG As TblTransacciones = New TblTransacciones
		Dim DocumentoG As TblDocumentos = New TblDocumentos
		Try


			forma.InterfazContable = True
			If Cl_FuncionesBD.ValidaFechaPeriodo(forma, forma.DatFecha.Text, True) = False Then
				Exit Function
			End If
			If forma.ValidaDocRef Then
				Dim j As Long
				j = Cl_FuncionesBD.ValidaDocumentoReferencia(forma.Transaccion.TxtClave.Text, forma.TblTercero.TxtClave.Text, forma.Documento.Text, forma.TxtDocRef1.EditValue)
				If j > 0 Then
					Cl_FuncionesForms.MensajeCritico("Documento Referencia ya existe para este tercero   Nro. " & j)
					forma.TxtDocRef1.Focus()

					Return False
				End If
			End If
			If ValidaFechaDocumento(True) = False Then
				forma.DatFecha.Focus()
				Return False
			End If

			If forma.EstadoTr = 0 Then
				Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
				Cl_Funciones.PararBarraProgreso()
				forma.DatFecha.Focus()
				Return False
			End If
			If forma.TxtValorPar1.Text = "" Then
				forma.TxtValorPar1.Text = 0
			End If
			If forma.TxtValorPar2.Text = "" Then
				forma.TxtValorPar2.Text = 0
			End If

			forma.GuardarDetalle()
			If Cl_FuncionesBD.TotalizaDocumentoGastos(forma.Transaccion.TxtClave.Text, forma.Documento.Text, forma.TblTercero.TxtClave.Text, forma.TblClase.TxtClave.Text, forma.TxtDocRef1.Text, forma.DatFecha.EditValue, forma.DatVence.EditValue, forma.TxtObservaciones.Text, forma.TblParametro1.TxtClave.Text, TransaccionG.IntTotalesManual, forma.TblSucursal.TxtClave.Text, forma.TblCCosto.TxtClave.Text, forma.TblSubCCosto.TxtClave.Text, forma.TxtValorPar1.Text, forma.TxtValorPar2.Text, forma.DocumentoG) = False Then
				Return False
			End If

			'se optienen los datos de la transaccion antes de crear las cuotas
			Try
				Cl_FuncionesBD.GetTblTransaccion_TblDocumento(TransaccionG, DocumentoG, forma.Transaccion.TxtClave.Text, forma.DocumentoG.IntDocumento)
			Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico(ex.Message)
			End Try
			'se crea las cuotas del documento
			If Cl_FuncionesBD.GeneraCuotasDocumento(DocumentoG, TransaccionG) = False Then
				Return False
			End If
			forma.MostrarTotales()

			Dim permite_cont As Boolean = True

			If TransaccionG.IntActualizaConsecutivo = 1 And Cl_FuncionesBD.GetPendienteDocumento(forma.Documento.Text) Then
				permite_cont = False
			End If

			'Proceso.GenerarCartera(Cl_VariablesGlobales.FechaFinal, Date.Now.Date, TblTercero.TxtClave.Text, Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, CLng(Documento.Text), True)
			If Cl_VariablesGlobales.InterfazEnlinea And permite_cont = True Then

				If Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.Transaccion, forma.DocumentoG.IntDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 3, 1, Now.Date, 1, 0, 0, 0, 0, Nothing) = False Then
					forma.InterfazContable = False
				End If
			End If
			Return True
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try



	End Function

	Public Sub LeerAnexos(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Strsql As String




		Dim Boton1 As New DevExpress.XtraEditors.Controls.EditorButton
		FormatoBtnAnexo = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
		FormatoBtnAnexo.Buttons.Add(Boton1)
		FormatoBtnAnexo.Buttons.Item(0).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.SpinUp
		FormatoBtnAnexo.Buttons.Item(0).ToolTip = "Cargar Archivo"
		FormatoBtnAnexo.Buttons.Item(0).Visible = True
		FormatoBtnAnexo.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat

		FormatoBtnAnexo.Buttons.Item(1).Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.OK
		FormatoBtnAnexo.Buttons.Item(1).ToolTip = "Visualizar Archivo"
		FormatoBtnAnexo.Buttons.Item(1).Visible = True

		Try
			'Strsql = "Select  IntEmpresa as Empresa " & vbCrLf
			'Strsql += ", IntTransaccion as Transaccion" & vbCrLf
			'Strsql += ", IntDocumento as Documento" & vbCrLf
			'Strsql += ",StrDescripcion as Descripcion" & vbCrLf
			'Strsql += ",StrArchivo as ArchivoAnexo" & vbCrLf
			'Strsql += " From TblDocumentosAnexos" & vbCrLf
			'Strsql += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
			'Strsql += " And IntTransaccion  = '" & PTransaccion & "'"
			'Strsql += " And IntDocumento  = " & PDocumento

			Strsql = Cl_FuncionesGenerales.SqlLeerAnexos(forma.Transaccion.TxtClave.Text, forma.Documento.Text)


			With forma.DgrAnexos
				.DataSource = Nothing
				.DataSource = CmdAnexos.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				CmdAnexos.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				CmdAnexos.ds.Tables(0).Columns("Transaccion").DefaultValue = forma.Transaccion.TxtClave.Text
				CmdAnexos.ds.Tables(0).Columns("Documento").DefaultValue = forma.Documento.Text
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Transaccion").Visible = False
				.GridView1.Columns("Documento").Visible = False
				.PonerFormatoColumna("ArchivoAnexo", FormatoBtnAnexo)
			End With
			forma.DgrAnexos.GridView1.Columns("ArchivoAnexo").Width = 300
			forma.DgrAnexos.GridView1.Columns("Descripcion").Width = 100
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	''' <summary>
	''' evento que se ejecuta cuando se presiona el boton para busrcar los archivos
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub BuscarAnexo(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles FormatoBtnAnexo.ButtonClick

		Dim Archivo As String
		Try
			With forma.DgrAnexos.GridView1
				Archivo = .GetRowCellValue(.FocusedRowHandle, "ArchivoAnexo")
			End With
		Catch ex As Exception
			Archivo = ""
		End Try
		Try
			Select Case e.Button.Index
				Case 0
					Archivo = BuscarArchivoAnexo(Archivo)
					With forma.DgrAnexos.GridView1
						.SetRowCellValue(.FocusedRowHandle, "ArchivoAnexo", Archivo)
					End With


				Case 1
					Cl_FuncionesArchivos.AbrirArchivoNavegador(Archivo, 1)
			End Select
		Catch ex As Exception

		End Try



	End Sub

	Private Function BuscarArchivoAnexo(ByVal Archivo As String) As String

		Dim StrArchivos As String
		StrArchivos = "Archivos Pdf (*.Pdf)|*.Pdf|Todos los archivos (*.*)|*.*"
		'LblArchivo.Text = PTitulo
		Try
			With Me

				forma.OpenFileDialog1.FileName = ""
				forma.OpenFileDialog1.Filter = StrArchivos
				forma.OpenFileDialog1.ShowDialog()
				Try
					'Copie el archivo a una nueva carpeta, sobrescribiendo el archivo existente.
					Dim rutaDestino As String = Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & forma.OpenFileDialog1.SafeFileName
					My.Computer.FileSystem.CopyFile(
				forma.OpenFileDialog1.FileName,
				rutaDestino,
				Microsoft.VisualBasic.FileIO.UIOption.AllDialogs,
				Microsoft.VisualBasic.FileIO.UICancelOption.DoNothing)

					Archivo = rutaDestino
				Catch ex As Exception
					Archivo = Dms.ObtenerCarpeta(Cl_VariablesGlobales.RutaDocumentos, Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & forma.OpenFileDialog1.SafeFileName
				End Try

			End With
		Catch ex As Exception

		End Try
		Return Archivo
	End Function

	Public Sub CargaConsecutivo(Optional ByVal opcion As Integer = 0)
		Dim transaccion As String = forma.Transaccion.TxtClave.Text
		Try
			forma.LblNumDoc.Visible = False

			If opcion = 0 Then
				If Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "IntActualizaConsecutivo") = 1 Then
					forma.Documento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
					forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(transaccion)
					forma.LblNumDoc.Visible = True
				Else
					'si la transaccion controla el consecutivo se asigna cero y cuando graba toma el consecutivo
					If Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "IntManConsecutivo") Then
						forma.Documento.Text = 0
						'forma.CambioValor = False
						forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(transaccion)
						forma.LblNumDoc.Visible = True
					Else
						'si no controla el consecutivo, le sugiere el siguiente numero
						forma.Documento.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(transaccion) + 1
						' forma.CambioValor = False
					End If

				End If
			Else
				If Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "IntActualizaConsecutivo") = 1 Then
					forma.Documento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
					forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(transaccion)
					forma.LblNumDoc.Visible = True
				End If
				'If AsignaConcecutivo And PDocumentoG.IntDocumento = 0 Then
				'    PDocumentoG.IntDocumento = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(PDocumentoG.IntTransaccion), String) + 1
				'End If
			End If

		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Sub ActualizaconsecutivoDocumento()
		Dim PDocumento As Long
		Dim DocAct As Long
		Dim docTmp As String = "-1"
		Dim StrSql As String

		If Cl_FuncionesBD.GetPendienteDocumento(forma.Documento.EditValue) Then
			'Almacena el documento temporal
			docTmp = forma.Documento.Text
			PDocumento = Cl_FuncionesBD.GetDocumentoConsecutivo(forma.Transaccion.TxtClave.Text) + 1
			If Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntControlRangos") = 1 Then
				If Cl_FuncionesDoc.ValidaRangoFactura1(forma.Transaccion.TxtClave.Text, PDocumento) = False Then
					Exit Sub
				End If
			End If
			If Cl_FuncionesBD.ValidaDocumento(forma.Transaccion.TxtClave.Text, PDocumento) Then
				Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
				forma.Documento.Focus()
				Exit Sub
			Else

				'actualiza el documento temporal con el nuevo consecutivo
				DocAct = forma.Documento.EditValue
				StrSql = "UPDATE TblDocumentos Set IntDocumento = " & PDocumento & vbCrLf
				StrSql += ",DatFechaGra  = '" & Now & "'" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "AND IntTransaccion = '" & forma.Transaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntDocumento = " & DocAct & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1)

				forma.DocumentoG.IntDocumento = PDocumento

				If forma.TransaccionG.IntManejaAnexos = 1 Then
					StrSql = "UPDATE TblDocumentosAnexos Set IntDocumento = " & PDocumento & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "AND IntTransaccion = '" & forma.Transaccion.TxtClave.Text & "'" & vbCrLf
					StrSql += "And IntDocumento = " & DocAct & vbCrLf
					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If

				'valida  si tienen interfaz en linea
				If Cl_VariablesGlobales.InterfazEnlinea Then
					forma.InterfazContable = Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.Transaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
				End If


				forma.Documento.Text = PDocumento




				If forma.TransaccionG.IntGenDocumentoCar = 1 Then
					'Elimina el documento que fue creado con el consecutivo temporal
					forma.FuncionesBd.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.Transaccion.TxtClave.Text, "IntTransaccionGenDocumento"), DocAct, False)
					forma.FuncionesBd.EliminaDocumento(Cl_FuncionesBD.GetTransaccionCampoString(forma.Transaccion.TxtClave.Text, "IntTransaccionGenDocumento"), PDocumento, False)
					'Cl_FuncionesGenerales.CreaCredito(forma.Transaccion.TxtClave.Text, PDocumento, forma.AnoCartera.Text, forma.TxtPeriodoCartera.Text)
				End If

			End If
		End If
		forma.Documento.Focus()
	End Sub

	Public Sub NoPermiteCero(ByVal Pcampo As String, ByVal Fila As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
		With forma.DgrDetalle.GridView1
			forma.BolValidacionDato0 = True
			.FocusedColumn = .Columns(Pcampo)
			forma.DgrDetalle.GridView1.FocusedRowHandle = Fila.PrevFocusedRowHandle

			.SetColumnError(.Columns(Pcampo), "Este campo no puede estar en 0", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
			Cl_FuncionesForms.MensajeCritico("Campo " & Pcampo & " no puede estar en 0." & vbCrLf & "Valide por favor.")
			.ShowEditor()
		End With
	End Sub

End Class
