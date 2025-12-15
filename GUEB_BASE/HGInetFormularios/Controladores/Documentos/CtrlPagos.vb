Imports FworkHgi
Imports ConexionDatosHGInet
Imports HGInetControladores
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports System.Threading
Imports System.Drawing
Imports System.Windows.Forms
Imports HGIFe
Imports LibreriaGlobalHGInet

Public Class CtrlPagos
	Public forma As FrmPagos

	Dim LECTORCartera As BindingSource
	Dim cmdCartera As New Cl_EjecutarSQL
	Dim LECTORBanco As BindingSource
	Public cmdBanco As New Cl_EjecutarSQL
	Dim LECTORDetallePago As BindingSource
	Public CmdDetallePago As New Cl_EjecutarSQL
	'Public Reporte As XtraReport
	Public Reporte As InformeDocumentosHgi
	Public SubReporteAnexo As SubInformeCartera
	Public SubReporteDetalleDoc As SubInformeDetalleDoc
	Dim GrupoDetalle As Boolean = False
	Public Destino As Integer
	Public SeparaDoc As Boolean
    Public ImprimeAnexo As Boolean
    Public EnvAnexo As Boolean
    Public IntTipoFormato As Integer
	Public SolicitarImp As Boolean = False
	Public trd As Thread
	Public FormatoCargado As Boolean = False
	Public FpagoAnt As String
	Public BancoAnt As String
	Public IntFormato As Integer
	Public GIntActualizaConsecutivo As Byte
	Public GIntBloqueaPagosNoTercero As Byte
	Dim StrTransaccion As String
	Dim MbytDependencia As Byte
	Dim AplicaA As Byte
	Dim EstadoTr As Byte
	Public IntTurno As Integer = 0
	Public StrCaja As String = ""
	Public IntOrigen As Byte
	Public refrescaCartera As Boolean = False
    Public DocPagosG As ConexionDatosHGInet.TblDocPagos = New ConexionDatosHGInet.TblDocPagos()
    Public TransaccionG As New ConexionDatosHGInet.TblTransacciones
    Dim InterfazContable As Boolean = True
    Friend WithEvents FormatoBtnAnexo As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
	Public CmdAnexos As New Cl_EjecutarSQL()

	''' <summary>
	''' Establecer formato de impresión
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		Dim Pformato3 As Byte()
		'Reporte = New XtraReport
		Reporte = New InformeDocumentosHgi

		SubReporteAnexo = New SubInformeCartera
		Try
			If FormatoDestinoRuta Then
				'Formato 
				IntFormato = Cl_FuncionesBD.GetTransaccionCampoLong(forma.TblTransaccion.TxtClave.Text, "IntFormatoFactura")
			End If

			If FormatoDestinoRuta Then
				'Destino
				Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")

				'Separa Doc
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")


			End If

			'Informe Ppal
			ImprimeAnexo = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera")
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")



			IntTipoFormato = 2


			If ImprimeAnexo Then
				'Subreporte Anexo
				Cl_VariablesGlobales.TipoAnexo(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipoCartera")
				Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato1")
				Dim Pstrem3 As New MemoryStream(Pformato3)
				SubReporteAnexo.LoadLayout(Pstrem3)
			End If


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

	Public Sub EstablecerFormatoImpresion2(Optional ByVal FormatoDestinoRuta As Boolean = True)


		Dim Pformato1 As Byte()
		Dim Pformato2 As Byte()
		Dim Pformato3 As Byte()
		Try


			Reporte = New InformeDocumentosHgi
			SubReporteDetalleDoc = New SubInformeDetalleDoc
			SubReporteAnexo = New SubInformeCartera


			Try


				If FormatoDestinoRuta Then
					'Destino
					Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")

				End If



				'Separa Doc
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")

				Cl_VariablesGlobales.TipoAnexo(0) = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipoCartera")

				ImprimeAnexo = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitImprimeCartera")

				'Informe Ppal
				Pformato1 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
				'Subreporte Detalle
				Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato2")


				'Tipode formato
				IntTipoFormato = 18

				'Si se arma el datalle en el grupo
				GrupoDetalle = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitDetalleGrupo")


				'Crar memory strem a partir de array de bytes
				Dim Pstrem1 As New MemoryStream(Pformato1)
				Dim Pstrem2 As New MemoryStream(Pformato2)
				Reporte.LoadLayout(Pstrem1)
				SubReporteDetalleDoc.LoadLayout(Pstrem2)

				If ImprimeAnexo Then
					'Subreporte Cartera
					Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato1")
					Dim Pstrem3 As New MemoryStream(Pformato3)
					SubReporteAnexo.LoadLayout(Pstrem3)
				End If

				Try
					FormatoCargado = True
					trd.Abort()
				Catch ex As Exception

				End Try


			Catch ex As ArgumentNullException
				FormatoCargado = True
			Catch ex As ThreadAbortException
				FormatoCargado = True
				'MsgBox("termine de cargar el formato")
			Catch ex As Exception
				'trd.Abort()
				'Cl_Funciones.PararBarraProgreso()
				Throw ex
			End Try
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Imprime el documento actual
	''' </summary>
	''' <remarks></remarks>
	Public Sub ImprimirPago(NumRep As Byte)
		Dim PDocumento As Long
		Dim StrSql As String
		Dim i As Integer = 0

		'Obtiene el número de veces que se va a imprimir el informe.
		Dim NroCopias = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntNrCopias")
		Try
            Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")

            For i = 0 To NroCopias - 1


				If Cl_VariablesGlobales.GrabarAlImprimir Then
					''se valida si el documento  ya fue impreso y no lo regraba
					If forma.CmdGrabar.Enabled Then
						ProcesoGuardar(DocPagosG, TransaccionG, False)
					End If

				End If

				'Valida si la interfaz contable tiene documentos descuadreados para que no imprima el documento
				If InterfazContable = False Then
					Exit Sub
				End If

				'Verificar que el formato este cargado si no esperar a que se carge
				If GIntActualizaConsecutivo = 1 Then
					If forma.TxtDocumento.Text = Cl_VariablesGlobales.NroEstacion Or Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) Then




						PDocumento = Cl_FuncionesBD.GetDocPagosConsecutivo(StrTransaccion) + 1
						If Cl_FuncionesBD.ValidaDocPago(forma.TblTransaccion.TxtClave.Text, PDocumento) Then
							Cl_FuncionesForms.MensajeCritico("Documento ya Asignado, Revisar Consecutivo")
							forma.TxtDocumento.Focus()
							Exit Sub
						Else
							StrSql = "UPDATE TblDocPagos SET IntRecibo = " & PDocumento & vbCrLf
							StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							StrSql += "AND IntTipoRecibo = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
							StrSql += "And IntRecibo = " & forma.TxtDocumento.EditValue & vbCrLf
							Cl_Funciones.EjecutaInstruccion(StrSql, 1)
							forma.TxtDocumento.Text = PDocumento
							'Grabar(False)
							If Cl_VariablesGlobales.InterfazEnlinea Then
								Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.TblTransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 2, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
							End If
							'Dim ProcesoC As New Cl_Contabilizacion
							'ProcesoC.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, forma.Transaccion, forma.Documento.Text, "0", Nothing, Nothing, Nothing, 1, 2, Now.Date, 1, 0, Nothing)
						End If
					End If
				End If
				Do While FormatoCargado = False
				Loop
				Dim Informe As New Cl_Informes(forma)
				Dim Documento As Long
				Documento = CLng(forma.TxtDocumento.Text)
				Try
					If IntTipoFormato = 18 Then
						Dim Rows As New ArrayList()
						Informe.ImprimeDocumentoSubReporte1(GetSqlImprimePagoEncabezado(forma.TxtDocumento.Text), Cl_FuncionesFormatos.GetSqlPago(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, IntFormato), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte, SubReporteDetalleDoc, SubReporteAnexo, ImprimeAnexo, Destino, forma.TxtDocumento.Text, IntFormato, Rows, forma.TblTransaccion.TxtClave.Text)
					Else
						Informe.ImprimeDocumentoPagoSubReporte(GetSqlImprimePago(forma.TxtDocumento.Text), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte, SubReporteAnexo, ImprimeAnexo, Destino, forma.TxtDocumento.Text, forma.TblTransaccion.TxtClave.Text, True, Nothing, IntFormato)
					End If

					'Forma.Informe.ImprimeDocumento(GetSqlDoc(Documento), GetSqlDetalleDoc(Documento, PCondicionDet, Agrupa(NumRep)), GetSqlAnexo(NumRep, IntFormato, Documento), Reporte(NumRep), SubReporteDetalleDoc(NumRep), SubReporteAnexo(NumRep), ImprimeAnexo(NumRep), Destino(NumRep), Forma.TxtDocumento.Text)
					Cl_FuncionesBD.SetDocPagoCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones", Cl_FuncionesBD.GetDocPagosCampoInteger(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, "Impresiones") + 1)
				Catch ex As Exception
					Throw ex
				End Try
			Next
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' Sql del pago
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlImprimePago(ByVal Ndoc As Long) As String
		Try

			Return Cl_FuncionesFormatos.GetSqlPago(forma.TblTransaccion.TxtClave.Text, Ndoc, IntFormato)
		Catch ex As Exception
			Return ""
		End Try
	End Function
	''' <summary>
	''' Sql del pago
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetSqlImprimePagoEncabezado(ByVal Ndoc As Long) As String
		Try

			Return Cl_FuncionesFormatos.GetSqlPagoEncabezado(forma.TblTransaccion.TxtClave.Text, Ndoc, IntFormato)
		Catch ex As Exception
			Return ""
		End Try
	End Function
	Public Function GetSqlAnexo(ByVal NumRep As Byte, ByVal PintFormato As Integer, ByVal PDocumento As Long) As String

		Return Cl_FuncionesFormatos.GetSqlAnexo(forma, NumRep, PintFormato, forma.TblTransaccion.TxtClave.Text, PDocumento)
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
        Dim SqlDetalleDoc(1) As String
        Dim SqlAnexoDoc(1) As String
        Dim Doc As Integer = 0
        Dim Tra As String
        Try
            Tra = forma.TblTransaccion.TxtClave.Text

            Ndoc = DocFinal - DocInicio + 1
            Doc = DocInicio
            Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & DocInicio & " a " & DocFinal
            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
            If IntTipoFormato = 18 Then
                Array.Resize(SqlDoc, Ndoc)
                Array.Resize(SqlDetalleDoc, Ndoc)
                Array.Resize(SqlAnexoDoc, Ndoc)
            Else
                Array.Resize(SqlDoc, Ndoc)
            End If

            For i = 0 To Ndoc - 1

                If IntTipoFormato = 18 Then
                    SqlDoc(i) = GetSqlImprimePagoEncabezado(Doc)
                    SqlDetalleDoc(i) = Cl_FuncionesFormatos.GetSqlPago(forma.TblTransaccion.TxtClave.Text, Doc, IntFormato)
                    If ImprimeAnexo Then
                        SqlAnexoDoc(i) = GetSqlAnexo(0, IntFormato, Doc)
                    Else
                        SqlAnexoDoc(i) = ""
                    End If
                Else
                    SqlDoc(i) = GetSqlImprimePago(Doc)
                End If

                Doc += 1
            Next i
            If IntTipoFormato = 18 Then
                Dim Rows As New ArrayList()
                Informe.ImprimeDocumentoLote2SubReportes(SqlDoc, SqlDetalleDoc, SqlAnexoDoc, Reporte, SubReporteDetalleDoc, SubReporteAnexo, forma.TblTransaccion.TxtClave.Text, DocInicio, DocFinal, IntFormato, Destino, ImprimeAnexo, False, Rows, "1", EnvAnexo)
            Else
                Informe.ImprimePagosLote(SqlDoc, Reporte, Tra, DocInicio, DocFinal, Destino, SeparaDoc, True, IntFormato, "1", EnvAnexo)
            End If


        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LimpiarDatos()
		forma.TblTercero.TxtClave.Text = "0"
		forma.TblDependencia.TxtClave.Text = "0"
		forma.TblMoneda.TxtClave.Text = "0"
		forma.DatFecha.EditValue = Date.Now.Date
		forma.DatFechaPago.EditValue = Date.Now.Date
		forma.Observaciones.Text = ""
		forma.TxtBeneficiario.Text = ""
	End Sub
	Public Sub LeerDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim VActivar As Boolean = True
		Try

			HabilitarCamposDocumento(2, False)
			If Cl_FuncionesBD.ValidaDocPago(PTransaccion, PDocumento) Then
				MostrarPago(PTransaccion, PDocumento, PFoco)
				VActivar = True

                If Cl_FuncionesBD.GetDocPagosCampoInteger(PTransaccion, PDocumento, "Impresiones") > 0 Or Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intCausacion") <> 2 Then
                    VActivar = False
                End If
                If EstadoTr = 0 Then
					VActivar = False
				End If
                If forma.CmdManejo.Tag = True And Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intCausacion") = 2 Then
                    VActivar = True
                End If
                If Cl_FuncionesBD.ValidaDocPagoPeriodo(forma, PTransaccion, PDocumento, False) = False Then
					VActivar = False
				End If
                If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
                    VActivar = False
                End If
                If Cl_FuncionesBD.GetDocPagosCampoInteger(StrTransaccion, PDocumento, "IntGestion") = 1 Then
                    VActivar = False
                End If


            Else
				MostrarPago(PTransaccion, PDocumento, PFoco)
				LimpiarDatos()
				If PFoco Then
					If ValidaConsecutivoDocumento(PFoco) Then
						forma.TblTercero.Focus()
					Else
						forma.TxtDocumento.Focus()
					End If

				End If
				VActivar = True
			End If
            HabilitarCamposDocumento(2, VActivar)

            'Se valida si activa el boton de gestion 
            Dim permiso As String
            If Cl_VariablesGlobales.IdAplicativo = 1 Then
                permiso = "10212"
            Else
                permiso = "40212"
            End If

            forma.Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, permiso)
            If CBool(forma.Permisos.Gestion.Tag) = True And Cl_FuncionesBD.GetDocPagosCampoInteger(StrTransaccion, PDocumento, "IntEstado") <> 2 Then
                forma.CmdGestion.Enabled = True
            Else
                forma.CmdGestion.Enabled = False
            End If
            'forma.Refresh()
        Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub MostrarPago(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim PagoDoc As TblDocPagos = New TblDocPagos
		Try
			'obtiene la información de la transacción
			Dim Pago As DataTable = Cl_FuncionesBD.GetTabla("TblDocPagos", PTransaccion, PDocumento)

			'convierte el DataTable al objeto
			PagoDoc = Pago.DataTableToList(Of TblDocPagos)().FirstOrDefault()

			Try
				forma.TblTercero.TxtClave.Text = PagoDoc.StrTercero
			Catch ex As Exception
				forma.TblTercero.TxtClave.Text = "0"
			End Try
			Try
				forma.TblDependencia.TxtClave.Text = PagoDoc.IntVinculado
			Catch ex As Exception
				forma.TblDependencia.TxtClave.Text = "0"
			End Try
			Try
				forma.DatFecha.EditValue = PagoDoc.DatFecha
			Catch ex As Exception
				forma.DatFecha.EditValue = Date.Now.Date
			End Try
			Try
				forma.DatFechaPago.EditValue = PagoDoc.DatFechaPago
			Catch ex As Exception
				forma.DatFechaPago.EditValue = Date.Now.Date
			End Try
			Try
				forma.TxtBeneficiario.Text = PagoDoc.StrBeneficiario
			Catch ex As Exception
				forma.TxtBeneficiario.Text = ""
			End Try
			Try
				forma.TblMoneda.TxtClave.Text = PagoDoc.StrMoneda
			Catch ex As Exception
				forma.TblMoneda.TxtClave.Text = "0"
			End Try
			Try
				forma.Observaciones.Text = PagoDoc.StrObservaciones
			Catch ex As Exception
				forma.Observaciones.Text = ""
			End Try
			Try
				forma.TblParametro1.TxtClave.Text = PagoDoc.StrParametroDoc
			Catch ex As Exception
				forma.TblParametro1.TxtClave.Text = "0"
			End Try
			Try
				forma.TblVendedor.TxtClave.Text = PagoDoc.StrVendedor
			Catch ex As Exception
				forma.TblVendedor.TxtClave.Text = "0"
			End Try
			Try
				forma.CboPosFechados.EditValue = PagoDoc.IntPosFechado
			Catch ex As Exception
				forma.CboPosFechados.EditValue = 0
			End Try







			If forma.ConsultaDoc Then
				'Parametro
				If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntManCartera") = 0 Then
					MostrarCartera(forma.TblTercero.TxtClave.Text, forma.TblDependencia.TxtClave.Text)
				Else
					forma.DgrCartera.DataSource = Nothing
				End If

			Else
				MostrarCartera(forma.TblTercero.TxtClave.Text, forma.TblDependencia.TxtClave.Text)
			End If

            If Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntManejaAnexos") = 1 Then
				forma.TabPagoCartera.TabPages(1).PageVisible = True
				LeerAnexos(PTransaccion, PDocumento)
			Else
				forma.TabPagoCartera.TabPages(1).PageVisible = False
			End If

			MostrarBanco(PTransaccion, PDocumento, PFoco)
			MostrarDetallePago(PTransaccion, PDocumento, PFoco)
            MostrarTotales()


            If Not PagoDoc Is Nothing Then
                'Cambiar por PagoDoc.IntGestion
                If Cl_FuncionesBD.GetDocPagosCampoInteger(PTransaccion, PDocumento, "IntGestion") = 1 Then
                    forma.LblAnulado.Text = "Pago Aprobado"
                    forma.LblAnulado.Appearance.ForeColor = System.Drawing.Color.MediumSeaGreen
                    forma.LblAnulado.Font = New Font("Tahoma", 24)
                    forma.LblAnulado.Visible = True

                ElseIf PagoDoc.IntEstado = 2 Then
                    forma.LblAnulado.Text = "Documento Anulado"
                    forma.LblAnulado.Appearance.ForeColor = System.Drawing.Color.Red
                    forma.LblAnulado.Font = New Font("Tahoma", 28)
                    forma.LblAnulado.Visible = True
                Else
                    forma.LblAnulado.Visible = False
                End If
            Else
                forma.LblAnulado.Visible = False
            End If


        Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub MostrarTotales()
		Dim IntBanco As Decimal
		Dim IntPago As Decimal
		Dim IntDif As Decimal
		IntBanco = Cl_FuncionesBD.GetPagoTotalBanco(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text)
		IntPago = Cl_FuncionesBD.GetPagoTotalDetalle(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text)
		IntDif = (IntBanco - IntPago)
		IntDif = Decimal.Round(IntDif, Cl_VariablesGlobales.DecimalesValorAdmTot, MidpointRounding.AwayFromZero)
		'forma.TotalBanco1.Text = Format(IntBanco, "#,0")
		forma.TxtTotalBanco1.EditValue = IntBanco
		forma.TxtTotalPago1.EditValue = IntPago
		forma.TxtDiferencia.Text = IntDif
		If Math.Abs(IntDif) >= 1 Then
			forma.TxtDiferencia.BackColor = Color.Red
		Else
			forma.TxtDiferencia.BackColor = Color.White
		End If
	End Sub

	Private Sub TraerCampoCartera(PFila As Integer, ByVal Pcampo As String, ByVal Ptipo As Byte, PValor As Double)
		Try
			With forma.DgrDetallePago.GridView1
				Select Case Ptipo
					Case 0
						.SetRowCellValue(.FocusedRowHandle, Pcampo, forma.DgrCartera.GridView1.GetRowCellDisplayText(PFila, Pcampo))
					Case 1
						.SetRowCellValue(.FocusedRowHandle, Pcampo, CDbl(forma.DgrCartera.GridView1.GetRowCellDisplayText(PFila, Pcampo)))
					Case 2
						.SetRowCellValue(.FocusedRowHandle, Pcampo, PValor)
				End Select

			End With
		Catch ex As Exception

		End Try

	End Sub

	Public Sub MostrarCartera(ByVal PTercero As String, ByVal PDependencia As String)
		Dim StrSql As String
		Dim StrCondicion As String = ""
        refrescaCartera = False
        If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntEdadxFechaPago") = 1 Then
            Cl_FuncionesBD.QryCarteraEdad(forma.DatFechaPago.EditValue)
        Else
            Cl_FuncionesBD.QryCarteraEdad(forma.DatFecha.EditValue)
        End If

        StrSql = Cl_FuncionesBD.GetCartera(PTercero, PDependencia, forma.TblTransaccion.TxtClave.Text, AplicaA, 1)

		forma.DgrCartera.DataSource = cmdCartera.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		With forma.DgrCartera.GridView1
			.OptionsView.ShowFooter = True
			.Columns("Inmueble").Visible = False
			.Columns("Empresa").Visible = False
			If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
				.Columns("Inmueble").Visible = True

			End If


			.Columns("Cuota").Caption = forma.CuotaTexto
			.Columns("Cuota").Visible = forma.BolCuotaVis
			.Columns("Grupo").Caption = forma.GrupoTexto
			.Columns("Grupo").Visible = forma.BolGrupoVis
			.Columns("Tc").Visible = forma.TipoCartera
			forma.DgrCartera.Formatogrid(False)


			.Columns("Doc").DisplayFormat.FormatString = ""
			'.BestFitColumns()
			forma.DgrCartera.AltoAnchoGrid(390, 390, 4)
			forma.DgrCartera.PonerTotalGrid("Valor", 1)
			.Columns("Tc").Width = 30
		End With

	End Sub


	Public Sub MostrarBanco(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim StrSql1 As String
		Dim StrCondicion As String = ""
		Try


			StrSql1 = "Select IntEmpresa As Empresa" & vbCrLf
			StrSql1 += ", IntTipoRecibo As Transaccion" & vbCrLf
			StrSql1 += ", IntRecibo As Documento" & vbCrLf
			StrSql1 += ", IntRegistro As IdRegistro" & vbCrLf
			StrSql1 += ", IntForPago As FPago" & vbCrLf
			StrSql1 += ", StrBanco As Banco" & vbCrLf
			StrSql1 += ", StrDocumento As DocRef" & vbCrLf
			StrSql1 += ", IntValor As Valor" & vbCrLf
			StrSql1 += ", IntNaturaleza As N" & vbCrLf
			StrSql1 += ", IntTurno As Turno" & vbCrLf
			StrSql1 += ", StrCaja as Caja" & vbCrLf
			StrSql1 += "From TblForPagos" & vbCrLf
			StrSql1 += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql1 += "And IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
        StrSql1 += "And IntRecibo = " & PDocumento & vbCrLf
			forma.DgrBanco.DataSource = cmdBanco.SelectSqlDataSet(StrSql1, "TB1").Tables("TB1")
			cmdBanco.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			cmdBanco.ds.Tables("TB1").Columns("Transaccion").DefaultValue = PTransaccion
			cmdBanco.ds.Tables("TB1").Columns("Documento").DefaultValue = PDocumento
			cmdBanco.ds.Tables("TB1").Columns("Caja").DefaultValue = Cl_VariablesGlobales.NroEstacion
			cmdBanco.ds.Tables("TB1").Columns("Turno").DefaultValue = IntTurno
			Try
				cmdBanco.ds.Tables("TB1").Columns("FPago").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblFormasdePago")
			Catch ex As Exception
				cmdBanco.ds.Tables("TB1").Columns("FPago").DefaultValue = 0
			End Try

			cmdBanco.ds.Tables("TB1").Columns("Banco").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblBancos")
			cmdBanco.ds.Tables("TB1").Columns("N").DefaultValue = Cl_FuncionesBD.GetTransaccionNaturaleza(forma.TblTransaccion.TxtClave.Text, True)
			cmdBanco.ds.Tables("TB1").Columns("DocRef").DefaultValue = "0"
			cmdBanco.ds.Tables("TB1").Columns("Valor").DefaultValue = 0

			With forma.DgrBanco.GridView1
				'.BestFitColumns()
				.OptionsView.ShowFooter = True
				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				.Columns("IdRegistro").Visible = False
				.Columns("Caja").Visible = False
				.Columns("Turno").Visible = False
                .Columns("FPago").Tag = "TblFormasdePago"
                .Columns("Banco").Tag = "TblBancos"
				forma.DgrBanco.GridView1.Columns("N").ColumnEdit = forma.LokNaturaleza
				'forma.DgrBanco.SetOpcionesDocumento()
				forma.DgrBanco.Formatogrid(False)
				'.Columns("Valor").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValor.DisplayFormat.FormatString
				forma.DgrBanco.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
				'.BestFitColumns()
				forma.DgrBanco.AltoAnchoGrid(390, 390, 4)
				.Columns("FPago").DisplayFormat.FormatString = ""
				forma.DgrBanco.PonerTotalGrid("Valor", 1)
			End With
			If PFoco Then
				forma.DgrBanco.GridView1.FocusedColumn = forma.DgrBanco.GridView1.Columns("FPago")
				forma.DgrBanco.Focus()
				forma.DgrBanco.GridView1.MoveLast()
			End If
			forma.DgrBanco.Refresh()
		Catch ex As Exception

		End Try
	End Sub
	Public Sub MostrarDetallePago(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PFoco As Boolean)
		Dim StrSql As String
		Dim StrCondicion As String = ""
		StrSql = Cl_FuncionesBD.SqlDetallePago(PTransaccion, PDocumento)

		With CmdDetallePago

			forma.DgrDetallePago.DataSource = .SelectSqlDataSet(StrSql, "TB1").Tables(0)

			.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			.ds.Tables(0).Columns("Transaccion").DefaultValue = PTransaccion
			.ds.Tables(0).Columns("Documento").DefaultValue = PDocumento
			'cmdDetallePago.ds.Tables(0).Columns("Id").DefaultValue = forma.DgrDetallePago.GridView1.RowCount
			.ds.Tables(0).Columns("Tr").DefaultValue = "0"
			.ds.Tables(0).Columns("Doc").DefaultValue = 0
			.ds.Tables(0).Columns("Cuota").DefaultValue = 1
			.ds.Tables(0).Columns("Tc").DefaultValue = 0
			.ds.Tables(0).Columns("Cuenta").DefaultValue = 0
			.ds.Tables(0).Columns(Cl_VariablesGlobales.TitCuentaAux).DefaultValue = 0
			.ds.Tables(0).Columns("Cpto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")

			.ds.Tables(0).Columns("Grupo").DefaultValue = 0
			'cmdDetallePago.ds.Tables(0).Columns("Edad").DefaultValue = 0
			.ds.Tables(0).Columns("N").DefaultValue = Cl_FuncionesBD.GetTransaccionNaturaleza(forma.TblTransaccion.TxtClave.Text, False)
			.ds.Tables(0).Columns("Tercero").DefaultValue = forma.TblTercero.TxtClave.Text
			.ds.Tables(0).Columns("Tercero2").DefaultValue = "0"
			.ds.Tables(0).Columns("DocRef").DefaultValue = 0
			.ds.Tables(0).Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSucursales")
			.ds.Tables(0).Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblCCosto")
			.ds.Tables(0).Columns("SubCCosto").DefaultValue = Cl_FuncionesBD.GetDefectoTabla("TblSubCCosto")
			.ds.Tables(0).Columns("Valor").DefaultValue = 0
			.ds.Tables(0).Columns("Base").DefaultValue = 0
			.ds.Tables(0).Columns("Base2").DefaultValue = 0
		End With

		forma.DgrDetallePago.GridView1.Columns("N").ColumnEdit = forma.LokNaturaleza
		FormatoGridDetallePago()
		If PFoco Then
			forma.DgrDetallePago.GridView1.FocusedColumn = forma.DgrDetallePago.GridView1.Columns("Tr")
			forma.DgrDetallePago.GridView1.MoveLast()
			forma.DgrDetallePago.Focus()
		End If
		'forma.DgrDetallePago.Refresh()
		CambiaFilaDetallePago()
	End Sub
	Public Sub FormatoGridDetallePago()
		Try
			With forma.DgrDetallePago.GridView1

				.OptionsView.ShowFooter = True

				.Columns("Empresa").Visible = False
				.Columns("Transaccion").Visible = False
				.Columns("Documento").Visible = False
				.Columns("Cuota").Visible = forma.BolCuotaVis
				.Columns("Cuota").Caption = forma.CuotaTexto
				.Columns("Grupo").Visible = forma.BolGrupoVis
				.Columns("Grupo").Caption = forma.GrupoTexto
				.Columns("Tc").Visible = forma.TipoCartera
				.Columns("IdRegistro").Visible = False


				.Columns("Tr").Tag = "TblTransacciones"
				.Columns("Cpto").Tag = "TblConceptosPago"
				.Columns("Tc").Tag = "TblTiposCartera"
				.Columns("Tercero").Tag = "TblTerceros"
				.Columns("Tercero2").Tag = "TblTerceros"
				.Columns("Cuenta").Tag = Cl_VariablesGlobales.PlanContable
				.Columns(Cl_VariablesGlobales.TitCuentaAux).Tag = Cl_VariablesGlobales.PlanContableAux
				.Columns("Sucursal").Tag = "TblSucursales"
				.Columns("CCosto").Tag = "TblCCosto"
				.Columns("SubCCosto").Tag = "TblSubCCosto"
				.Columns("Tercero").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntNit")
				.Columns("Tercero2").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntTercero2Detalle")
				.Columns("Cuenta").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntCuenta")
				.Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntCuenta")
				If Cl_VariablesGlobales.ModoGral <> 2 Then
					.Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = False

				End If

				'.Columns("N").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.Transaccion.TxtClave.Text, "IntCuenta")
				.Columns("Sucursal").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntCuenta")
				.Columns("CCosto").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntCuenta")
				.Columns("SubCCosto").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntCuenta")
				.Columns("Base").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntBase")
				.Columns("Base2").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntBase")
				.Columns("Detalle").Visible = Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntDetalle")
				forma.DgrDetallePago.SetOpcionesDocumento()
				forma.DgrDetallePago.Formatogrid(False)
				.Columns("Tc").Width = 30
				.Columns("Detalle").Width = 100
				'.Columns("Valor").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValor
				'.Columns("Base").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValor
				.Columns("Doc").DisplayFormat.FormatString = ""

				'DgrDetallePago, 850, 850, 6)
				forma.DgrDetallePago.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
				forma.DgrDetallePago.PonerTotalGrid("Valor", 1)
			End With
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Public Function ProcesoGuardar(ByRef PDocPago As Object, ByRef TransaccionG As Object, ByVal PParcial As Boolean)
		Dim respuesta As Boolean = False

		LoadObjetos(DocPagosG, TransaccionG)
		respuesta = ValidacionGrabar(Cl_FuncionesGenerales.GrabarPago(DocPagosG, TransaccionG, PParcial, False, cmdBanco, CmdDetallePago))

		MostrarCartera(forma.TblTercero.TxtClave.Text, forma.TblDependencia.TxtClave.Text)
		MostrarTotales()

		Return respuesta
	End Function

	Public Function ValidaConsecutivoDocumento(ByVal Foco As Boolean) As Boolean
		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntManConsecutivo") = 1 Then
			Select Case GIntActualizaConsecutivo
				Case 1
					If forma.TxtDocumento.Text <> Cl_VariablesGlobales.NroEstacion And Cl_FuncionesBD.GetPendienteDocumento(forma.TxtDocumento.EditValue) = False Then
						Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
						If Foco Then
							forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
						End If
						Return False
					End If
				Case Else
					If forma.TxtDocumento.Text <> CType(Cl_FuncionesBD.GetDocPagosConsecutivo(forma.TblTransaccion.TxtClave.Text), String) + 1 Then
						If Foco Then
							Cl_FuncionesForms.MensajeCritico("Consecutivo Invalido")
							forma.TxtDocumento.Text = CType(Cl_FuncionesBD.GetDocPagosConsecutivo(forma.TblTransaccion.TxtClave.Text), String) + 1


							Return False
						End If
					End If
			End Select
		End If
		Return True





	End Function
	Private Function ValidaFechaDocumento1(ByVal Foco As Boolean) As Boolean
		Dim FechaDoc1 As Date

		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntContFecha") = 1 Then
			FechaDoc1 = Cl_FuncionesBD.GetDocPagosCampoFecha(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text - 1, "DatFecha")
			If Cl_FuncionesFecha.Fecha(FechaDoc1) > Cl_FuncionesFecha.Fecha(forma.DatFecha.EditValue) Then

				Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
				forma.DatFecha.Focus()
				Return False

			End If
		End If
		If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntBloqueoFecha") = 1 Then
			FechaDoc1 = Now.Date
			If Cl_FuncionesFecha.Fecha(FechaDoc1) <> Cl_FuncionesFecha.Fecha(forma.DatFecha.EditValue) Then
				Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
				forma.DatFecha.Focus()
				Return False
			End If
		End If

		Return True
	End Function
	''' <summary>
	''' Carga la cartera
	''' </summary>
	''' <param name="POrigen"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function CargarCartera(ByVal POrigen As Byte, PFila As Integer) As Boolean
		Dim Tipo As String
		Dim Tr As String
		Dim Doc As Long
		Dim DTDescuentoFin As DataTable = New DataTable
		Dim i As Integer
		Try
			If forma.DgrDetallePago.SoloLecturaW = True Then
				Return False

			End If
			forma.BolCargarDoc = True
			With forma.DgrCartera.GridView1
				'Tipo = .GetRowCellDisplayText(.FocusedRowHandle, "Cuota")
				Tipo = .GetRowCellDisplayText(PFila, "Cuota")
				Tr = .GetRowCellDisplayText(PFila, "Tr")
				Try
					Doc = .GetRowCellDisplayText(PFila, "Doc")
				Catch ex As Exception
					If ex.Message = "La conversión de la cadena """" en el tipo 'Long' no es válida." Then
						Cl_FuncionesForms.MensajeCritico("No se selecciono ningun documento")
						forma.BolCargarDoc = False
					Else
						Cl_Funciones.DesplegarError(ex)
						forma.BolCargarDoc = False
					End If
				End Try

				DTDescuentoFin = Cl_FuncionesBD.GetDocumentoDescuentoFin(Tr, Doc, forma.DatFechaPago.EditValue)
				If DTDescuentoFin.Rows.Count > 0 Then


					If Cl_FuncionesForms.MensajeInterrogacion("Carga descuento Financiero", False) = DialogResult.Yes Then

						For i = 0 To DTDescuentoFin.Rows.Count - 1

							CargarCarteraDoc(POrigen, PFila, DTDescuentoFin.Rows(i)("Valor"), DTDescuentoFin.Rows(i)("Cpto"))


						Next
					Else
						CargarCarteraDoc(POrigen, PFila, 0, "")

					End If
				Else
					CargarCarteraDoc(POrigen, PFila, 0, "")
				End If


				' MAnejo Para unicentro se quita el 10 de agosto de 2013 por duplicidad en la cuota 3                
				'If Tipo = Cl_VariablesGlobales.TipoManejo1 Then
				'    If forma.DatFechaPago.EditValue <= Cl_FuncionesBD.GetDocumentoCampoFecha(Tr, Doc, "DatVencimiento") Then
				'        CargarCarteraDoc(Cl_VariablesGlobales.TipoManejo1)
				'    End If

				'End If


			End With


			forma.BolCargarDoc = False

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			forma.BolCargarDoc = False
		End Try
	End Function
	''' <summary>
	''' Carga La cartera de un documento
	''' </summary>
	''' <param name="POrigen"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function CargarCarteraDoc(ByVal POrigen As Byte, Pfila As Integer, PValorDF As Double, ByVal PstCptoDescFin As String) As Boolean

		Dim Tr As String
		Dim Doc As Long
		Dim Concepto As String
		Dim CuentaPCGA As String
		Dim CuentaNIIF As String
		Dim Tipo As String
		Dim Grupo As String






		Try
			forma.BolCargarDoc = True
			With forma.DgrCartera.GridView1
				Tr = .GetRowCellDisplayText(Pfila, "Tr")
				If Len(Tr) = 0 Then

					Exit Function
				End If
			End With

			forma.DgrDetallePago.GridView1.AddNewRow()
			TraerCampoCartera(Pfila, "Tr", 0, 0)
			TraerCampoCartera(Pfila, "Doc", 1, 0)
			TraerCampoCartera(Pfila, "DocRef", 0, 0)
			TraerCampoCartera(Pfila, "Cuota", 0, 0)
			TraerCampoCartera(Pfila, "Grupo", 0, 0)
			TraerCampoCartera(Pfila, "Tc", 0, 0)
			If PValorDF > 0 Then
				TraerCampoCartera(Pfila, "Valor", 2, PValorDF)
			Else
				TraerCampoCartera(Pfila, "Valor", 1, 0)


			End If

			TraerCampoCartera(Pfila, "Edad", 1, 0)
			With forma.DgrDetallePago.GridView1
				Tr = .GetRowCellDisplayText(.FocusedRowHandle, "Tr")
				Doc = .GetRowCellDisplayText(.FocusedRowHandle, "Doc")
				Tipo = .GetRowCellDisplayText(.FocusedRowHandle, "Cuota")
				Grupo = .GetRowCellDisplayText(.FocusedRowHandle, "Grupo")
				Select Case forma.OrigenConceptoPago
					Case 0
						Concepto = Cl_FuncionesBD.GetClaseCampoString(Cl_FuncionesBD.GetDocumentoCampoString(Tr, Doc, "StrClase"), "StrConcepto")
						If PValorDF > 0 Then
							Concepto = PstCptoDescFin

						End If
					Case 1
						Concepto = Cl_FuncionesBD.GetTipoCampoString(Tipo, "StrConcepto")
						If POrigen = Cl_VariablesGlobales.TipoManejo Then
							Concepto = Cl_FuncionesBD.GetTipoCampoString(Tipo, "StrConceptoAux")
						End If
					Case 2
						Concepto = Cl_FuncionesBD.GetGrupoCampoString(Grupo, "StrConcepto")
						If PValorDF > 0 Then
							Concepto = PstCptoDescFin

						End If
					Case Else
						Concepto = PstCptoDescFin


				End Select

				'Busco el documento que maestro tiene asignado para que lo cargue en el detalle con el mismo
				.SetRowCellValue(.FocusedRowHandle, "Sucursal", Cl_FuncionesBD.GetDocumentoCampoString(Tr,Doc, "StrSucursal"))
				.SetRowCellValue(.FocusedRowHandle, "CCosto", Cl_FuncionesBD.GetDocumentoCampoString(Tr,Doc, "StrCCosto"))
				.SetRowCellValue(.FocusedRowHandle, "SubCCosto", Cl_FuncionesBD.GetDocumentoCampoString(Tr,Doc, "StrSubCCosto"))

				forma.ActualizaCartera = Cl_FuncionesBD.GetConceptoPagoCampoInteger(Concepto, "IntCartera")

				CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "strCuentaPCGA")
				CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "strCuentaNIIF")

				.SetRowCellValue(.FocusedRowHandle, "Tercero", forma.TblTercero.TxtClave.Text)
				.SetRowCellValue(.FocusedRowHandle, "Cpto", Concepto)
				'.SetRowCellValue(.FocusedRowHandle, "CuentaPCGA", CuentaPCGA)
				'.SetRowCellValue(.FocusedRowHandle, "CuentaNIIF", CuentaNIIF)
				If Cl_VariablesGlobales.ModoActual = 1 Then
					.SetRowCellValue(.FocusedRowHandle, "Cuenta", CuentaNIIF)
					.SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, CuentaPCGA)
				Else
					.SetRowCellValue(.FocusedRowHandle, "Cuenta", CuentaPCGA)
					.SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, CuentaNIIF)
				End If
				'si al descargar la cartera la transaccion aplica a cxc  toma naturaleza 2
				If Cl_FuncionesBD.GetTransaccionCampoInteger(Tr, "IntCxC") = 1 Then
					.SetRowCellValue(.FocusedRowHandle, "N", 2)
				End If
				'si al descargar la cartera la transaccion aplica a cXP  toma naturaleza 1
				If Cl_FuncionesBD.GetTransaccionCampoInteger(Tr, "IntCxP") = 1 Then
					.SetRowCellValue(.FocusedRowHandle, "N", 1)
				End If
				If POrigen = Cl_VariablesGlobales.TipoManejo Or PValorDF > 0 Then
					.SetRowCellValue(.FocusedRowHandle, "N", Cl_FuncionesBD.GetTransaccionNaturaleza(forma.TblTransaccion.TxtClave.Text, True))
				End If
			End With
			forma.DgrDetallePago.Focus()
			CargarCarteraDoc = True
			If Cl_Funciones.ValidaRegistro("TblConceptosPago", "StrIdConcepto", Concepto, 0, True, Cl_VariablesGlobales.BytPermiteDatoCeroDoc) = False Then
				CargarCarteraDoc = False
			End If
			forma.BolCargarDoc = False
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			forma.BolCargarDoc = False
		End Try
	End Function
	Public Sub LlenarBanco()
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim StrSql As String
		Dim PintTipo As Byte
		Dim PstrBanco As String
		Dim PStrDocumento As String = ""
		Dim Pintvalor As Double
		Dim PrintNaturaleza As Byte
		Dim DocumentoRef As Integer
		Try
			Try
				DocumentoRef = Cl_FuncionesBD.GetTransaccionCampoInteger(forma.TblTransaccion.TxtClave.Text, "IntDocRefF9")
			Catch ex As Exception

			End Try

			With forma.DgrBanco.GridView1
				PstrBanco = .GetRowCellValue(.FocusedRowHandle, "Banco")
			End With

			StrSql = "Delete from TblForPAgos" & vbCrLf
			StrSql += "where intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And intTipoRecibo = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And intRecibo = " & forma.TxtDocumento.Text & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)


			StrSql = "Select IntCuota as Cuota ,IntPago as Valor ,IntNaturaleza as N,StrConcepto as Concepto ,IntDocumento as Documento,  IntDocRef as DocRef " & vbCrLf
			StrSql += "from TblDetallePagos " & vbCrLf
			StrSql += "where intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And intTipoRecibo = '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
			StrSql += "And intRecibo = " & forma.TxtDocumento.Text & vbCrLf
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1

				PintTipo = 1
				Select Case DocumentoRef
					Case 0
						PStrDocumento = "0"
					Case 1
						PStrDocumento = Lector.Rows(J)("DocRef")
					Case 2
						PStrDocumento = Lector.Rows(J)("Documento")
					Case 3
						PStrDocumento = forma.TxtDocumento.Text
				End Select

				Pintvalor = Lector.Rows(J)("Valor")
				If Lector.Rows(J)("N") = 1 Then
					PrintNaturaleza = 2
				End If
				If Lector.Rows(J)("N") = 2 Then
					PrintNaturaleza = 1
				End If
				StrSql = "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += ", '" & forma.TblTransaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += ", " & forma.TxtDocumento.Text & vbCrLf
				StrSql += ", " & Cl_FuncionesBD.GetForPagoIdRegistro(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text) & vbCrLf
				StrSql += ", " & PintTipo & vbCrLf
				StrSql += ", '" & PstrBanco & "'" & vbCrLf
				StrSql += ", '" & PStrDocumento & "'" & vbCrLf
				StrSql += ", " & Pintvalor & vbCrLf
				StrSql += ", " & PrintNaturaleza & vbCrLf
				Cl_FuncionesBD.TblForPagosInsertar(StrSql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
			Next J
			LeerDocumento(forma.TblTransaccion.TxtClave.Text, forma.TxtDocumento.Text, True)
		Catch ex As Exception

		End Try
	End Sub
    Public Sub CambiaFilaDetallePago(Optional Fila As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs = Nothing)
        'GuardarDetallePago()


        MostrarTablasDetallePago()
        'With forma.DgrDetallePago.GridView1
        '    If .Columns("CCosto").OptionsColumn.AllowFocus = False Then
        '        forma.DgrDetallePago.SetVrDefectoGrid("CCosto", 0, False, False)
        '    End If
        'End With
        If refrescaCartera = True Then

            If forma.ConsultaDoc Then
                'Parametro
                If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntManCartera") = 0 Then
                    MostrarCartera(forma.TblTercero.TxtClave.Text, forma.TblDependencia.TxtClave.Text)
                End If

            Else
                MostrarCartera(forma.TblTercero.TxtClave.Text, forma.TblDependencia.TxtClave.Text)
            End If

        Else
            refrescaCartera = True
        End If

        Dim VCuenta As String
        Dim VCuentaAux As String
        Dim Sucursal As String
        Dim Ccosto As String
        Dim SubCcosto As String
        Dim Vcampo As String = ""

        If Fila Is Nothing Then
            Exit Sub
        End If

        With forma.DgrDetallePago.GridView1
            Try
                'Vcampo = .PrevFocusedColumn.FieldName
            Catch ex As Exception
            End Try

            If forma.BolValidacionDato0 = True Then
                'forma.BolValidacionDato0 = False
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

            'Se valida si no se permite dato 0 y si no se esta insertando una fila nueva
            If Cl_FuncionesBD.GetTransaccionCampoByte(forma.TblTransaccion.TxtClave.Text, "IntNoPermite0") And forma.BolDescargandoDoc = False Then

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

            End If
        End With

    End Sub
    Public Sub CambiaFilaBanco()
		Try
			'GuardarBanco()
			MostrarTablasBanco()
		Catch ex As Exception

		End Try

	End Sub
	Public Sub MostrarTablasDetallePago()
		Try
			With forma.DgrDetallePago.GridView1
				forma.TblConceptos.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cpto")
				forma.TblCuenta.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
				forma.TblTerceroDet.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
			End With
		Catch ex As Exception

		End Try
	End Sub
	Public Sub MostrarTablasBanco()
		Try
			With forma.DgrBanco.GridView1
				forma.TblConceptos.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "FPago")
				forma.TblCuenta.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Banco")

			End With

		Catch ex As Exception

		End Try

	End Sub
	Public Sub HabilitarCamposDocumento(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		HabilitarEncabezado(Paccion, PHabilita)
		HabilitarBotones(Paccion, PHabilita)
		HabilitarDetalle(Paccion, forma.CmdGrabar.Enabled)
		HabilitarTotales(Paccion, forma.CmdGrabar.Enabled)

	End Sub
	Public Sub HabilitarEncabezado(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		For Each PControl In forma.PanelEncabezado.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
		Next
	End Sub
	Public Sub HabilitarDetalle(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		For Each PControl In forma.PanelBanco.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
		Next
		For Each PControl In forma.PanelCartera.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
		Next
		For Each PControl In forma.PanelPagos.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
		Next
	End Sub
	Public Sub HabilitarBotones(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		'Cl_Versiones.ActivarOpcionesxForm(forma.ControlesActivar, "1021")
		'forma.PanelBotones1.Enabled = PHabilita
		Dim PControl As Object
		For Each PControl In forma.PanelBotones1.Controls
			If PControl.tag = True Then
				'MessageBox.Show(PControl.name)
				Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
			End If
		Next
		If Paccion = 2 Then
			If Cl_VariablesGlobales.Reimprimir Then
				If forma.CmdImprimir.Tag = True Then
					forma.CmdImprimir.Enabled = True
					If Cl_VariablesGlobales.IdEdicion >= forma.CmdImprimirLote.P_Edicion Then
						forma.CmdImprimirLote.Enabled = True
					End If

				End If
			End If

		End If
	End Sub
	Public Sub HabilitarTotales(ByVal Paccion As Byte, ByVal PHabilita As Boolean)
		Dim PControl As Object
		For Each PControl In forma.PanelTotales.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, Paccion, PHabilita)
		Next
		For Each PControl In forma.PanelTotales.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, 1, True)
		Next
		For Each PControl In forma.PanelTotales.Controls
			Cl_FuncionesForms.HabilitaControl(PControl, 2, False)
		Next
	End Sub

	''' <summary>
	''' Iniciar hilo para establer el formato de impresión
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = Application.CurrentCulture.Clone
		trd.IsBackground = True
		trd.Start()
	End Sub
	Public Sub EstablecerFormato2(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion2)
		trd.CurrentCulture = Application.CurrentCulture.Clone
		trd.IsBackground = True
		trd.Start()
	End Sub

	Public Sub ValidaTransaccion()
		forma.TxtDocumento.Enabled = True
		StrTransaccion = forma.TblTransaccion.TxtClave.Text
		Try
			IntFormato = Cl_FuncionesBD.GetTransaccionCampoLong(forma.TblTransaccion.TxtClave.Text, "IntFormatoFactura")
			MbytDependencia = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntVinculado")
			AplicaA = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntTipoPago")
			If Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "intCausacion") <> 2 Then
				If Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntRevCartera") = 0 Then

					Cl_FuncionesForms.MensajeCritico("Transaccion invalida")
					forma.TblTransaccion.Focus()
					Exit Sub
				End If
			End If



			forma.BolCuotaVis = False
			forma.BolGrupoVis = False
			'If Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntTipoPago") = 1 Then
			Dim TipoCartera As Byte

			Select Case AplicaA
				Case 1
					TipoCartera = Cl_FuncionesBD.GetEmpresaCampoInteger("IntCalculaCartera")
				Case 2
					TipoCartera = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormaCarteraCXP")

			End Select
			Select Case TipoCartera
				Case 1
					forma.BolCuotaVis = True
					forma.CuotaTexto = "Cuota"
				Case 2
					forma.BolGrupoVis = True
					forma.GrupoTexto = "Grupo"
					forma.BolCuotaVis = True
					forma.CuotaTexto = "Tipo"
				Case 3
					forma.BolCuotaVis = True
					forma.CuotaTexto = "Tipo"


			End Select


			If Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipo") = 18 Then
				EstablecerFormato2()
			Else
				EstablecerFormato()
			End If

			'forma.Documento.Text = Cl_FuncionesBD.GetDocPagosConsecutivo(StrTransaccion) + 1

			forma.TxtBeneficiario.Enabled = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntBeneficiario")
			forma.TblMoneda.Enabled = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntMonedaPago")
			forma.GintTipoReciboAux = Cl_FuncionesBD.GetTransaccionCampoString(StrTransaccion, "IntTipoReciboAux")
			forma.OrigenConceptoPago = Cl_FuncionesBD.GetTransaccionCampoString(StrTransaccion, "IntOrigenConceptoPago")
			forma.TipoPago = Cl_FuncionesBD.GetTransaccionCampoString(StrTransaccion, "IntTipoPago")
			GIntActualizaConsecutivo = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntActualizaConsecutivo")
			GIntBloqueaPagosNoTercero = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntBloqueaPagoNoTercero")
			EstadoTr = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntEstado")
			forma.TblParametro1.titulo = Cl_VariablesGlobales.DocParametro1
			forma.TblParametro1.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntParametro1")
			forma.TblVendedor.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntVendedor")
			'GIntBloqueaPagosNoTercero = 0
			CargaConsecutivo()




			If Len(forma.GintTipoReciboAux) > 0 And forma.GintTipoReciboAux <> "0" Then
				forma.LblPosfechados.Visible = True
				forma.CboPosFechados.Visible = True
			Else
				forma.LblPosfechados.Visible = False
				forma.CboPosFechados.Visible = False
			End If

			forma.TblDependencia.Enabled = MbytDependencia
			forma.CmdImportar.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntImportar")
			forma.CmdIntereses.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntManInteres")
            forma.CmdImprimirLote.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntImpresionLote")
            forma.CmdGestion.Visible = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntGestionPagos")
            forma.LbLTituloTransaccion.Text = StrTransaccion
            forma.TxtDocumento.Enabled = True
			forma.TxtDocumento.Focus()
			forma.TxtDocumento.SelectAll()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub CargaConsecutivo()
		Try
			forma.LblNumDoc.Visible = False
			If GIntActualizaConsecutivo = 1 Then
				forma.TxtDocumento.Text = CInt(Cl_VariablesGlobales.NroEstacion)
				forma.LblNumDoc.Text = Cl_FuncionesBD.GetDocPagosConsecutivo(StrTransaccion)
				forma.LblNumDoc.Visible = True
			Else
				forma.TxtDocumento.Text = Cl_FuncionesBD.GetDocPagosConsecutivo(StrTransaccion) + 1
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	''' <summary>
	''' Imprime el formarto de informe que se parametrizo en la transacción
	''' </summary>
	''' <remarks></remarks>
	Public Sub EstablecerFormatosTransaccion()
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable()
		Dim Strsql As String
		Try

			Strsql = Cl_FuncionesBD.GetTblFormatosTransaccion(forma.TblTransaccion.TxtClave.Text)
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				Try
					IntFormato = Lector.Rows(J)("Formato")
					'toma el nuevo formato de impresión.
					If Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipo") = 18 Then
						EstablecerFormatoImpresion2(False)
					Else
						EstablecerFormatoImpresion(False)
					End If

					ImprimirPago(0)
				Catch ex As Exception

				End Try
			Next J

			'vuele a tomar el formato original de documento.
			If Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntTipo") = 18 Then
				EstablecerFormatoImpresion2()
			Else
				EstablecerFormatoImpresion(False)
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub
	Public Sub LoadObjetos(ByRef PDocPago As TblDocPagos, ByRef TransaccionG As TblTransacciones)

		Try
			'se valida el estado del usaurio para saber si se continua con el proceso
			If Cl_Versiones.VerificarEstadoUsuario(Cl_VariablesGlobales.FormaPpal, "MDocumentos") Then

				PDocPago.IntEmpresa = Cl_VariablesGlobales.EmpresaActual
				PDocPago.IntTipoRecibo = forma.TblTransaccion.TxtClave.Text
				PDocPago.IntRecibo = If(forma.TxtDocumento.Text = "", 0, Convert.ToDouble(forma.TxtDocumento.Text))
				PDocPago.DatFecha = If(IsDate(forma.DatFecha.EditValue), forma.DatFecha.EditValue, Cl_VariablesGlobales.FechaNula)
				PDocPago.StrTercero = forma.TblTercero.TxtClave.Text
				PDocPago.IntVinculado = forma.TblDependencia.TxtClave.Text
				PDocPago.StrMoneda = forma.TblMoneda.TxtClave.Text
				PDocPago.StrObservaciones = forma.Observaciones.Text
				PDocPago.IntAno = Cl_VariablesGlobales.AgnoActual
				PDocPago.IntPeriodo = Cl_VariablesGlobales.PeriodoActual
				PDocPago.DatFechaPago = If(IsDate(forma.DatFechaPago.EditValue), forma.DatFechaPago.EditValue, Cl_VariablesGlobales.FechaNula)
				PDocPago.StrBeneficiario = forma.TxtBeneficiario.Text
				PDocPago.IntPago = If(forma.TxtTotalPago1.Text = "", 0, CDbl(forma.TxtTotalPago1.Text))
				PDocPago.IntDiferencia = If(forma.TxtDiferencia.Text = "", 0, CDbl(forma.TxtDiferencia.Text))
				PDocPago.IntCaja = Cl_VariablesGlobales.NroEstacion
				PDocPago.StrParametroDoc = forma.TblParametro1.TxtClave.Text
				PDocPago.StrVendedor = If(forma.TblVendedor.TxtClave.Text = "", "0", forma.TblVendedor.TxtClave.Text)
				PDocPago.IdSeguridad = New Guid()
				PDocPago.IntPosFechado = forma.CboPosFechados.EditValue
				'obtiene la información de la transacción
				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PDocPago.IntTipoRecibo)

				'convierte el DataTable al objeto
				TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()
			Else
				Global.System.Windows.Forms.Application.Exit()
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub


	Public Function ValidacionGrabar(ByVal respuesta As Respuesta) As Boolean
		Dim retorna As Boolean
		Try
			InterfazContable = True

			For Each item As String In respuesta.IdRespuesta
				Select Case item
					Case 1
						MostrarTotales()
						retorna = True

					Case 2
						Cl_FuncionesForms.MensajeCritico("Fecha no pertenece al Periodo")
						forma.DatFecha.Focus()
						retorna = False

					Case 3
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
						forma.DatFecha.Focus()
						retorna = False

					Case 4
						Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
						forma.DatFecha.Focus()
						retorna = False

					Case 5
						Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)
						retorna = False

					Case 6
						Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
						forma.TblTransaccion.Focus()
						retorna = False
					Case 13
						InterfazContable = False
					Case 18
						Cl_FuncionesForms.MensajeCritico("Solo es permitido realizar cambios al documento Original")
						retorna = False

				End Select
			Next


			Return retorna


		Catch ex As Exception
			Throw ex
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

			Strsql = Cl_FuncionesGenerales.SqlLeerAnexos(forma.TblTransaccion.TxtClave.Text,forma.TxtDocumento.Text)


			With forma.DgrAnexos
				.DataSource = Nothing
				.DataSource = CmdAnexos.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				CmdAnexos.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				CmdAnexos.ds.Tables(0).Columns("Transaccion").DefaultValue = forma.TblTransaccion.TxtClave.Text
				CmdAnexos.ds.Tables(0).Columns("Documento").DefaultValue = forma.TxtDocumento.Text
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
    Public Sub NoPermiteCero(ByVal Pcampo As String, ByVal Fila As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
        With forma.DgrDetallePago.GridView1
            forma.BolValidacionDato0 = True
            .FocusedColumn = .Columns(Pcampo)
            forma.DgrDetallePago.GridView1.FocusedRowHandle = Fila.PrevFocusedRowHandle

            .SetColumnError(.Columns(Pcampo), "Este campo no puede estar en 0", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
            Cl_FuncionesForms.MensajeCritico("Campo " & Pcampo & " no puede estar en 0." & vbCrLf & "Valide por favor.")
        End With
    End Sub


End Class
