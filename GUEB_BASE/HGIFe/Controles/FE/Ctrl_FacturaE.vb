Imports FworkHgi
'Imports HGInetFeAPI
Imports ConexionDatosHGInet
Imports System.IO
Imports System.Runtime.Serialization
Imports System.IO.Compression
Imports System.Text.RegularExpressions
Imports DevExpress.Office.Utils
Imports LibreriaGlobalHGInet.Error
Imports [Error] = HGInetFeAPI.ServicioNotaDebito.Error
Imports LibreriaGlobalHGInet.RegistroLog
Imports System.Windows.Forms
Imports System.Threading
Imports HGInetFeAPI
Imports HGInetConvertirXMLUBL.Controladores
Imports Newtonsoft.Json

Public Class Ctrl_FacturaE
	Public Shared Forma As FrmFacturaE
	Public Shared Forma1 As FrmAdquiriente
	Public Shared RespuestaDocumento As List(Of ServicioFactura.DocumentoRespuesta) = New List(Of ServicioFactura.DocumentoRespuesta)()
	Public Shared RespuestaNotasCredito As List(Of ServicioNotaCredito.DocumentoRespuesta) = New List(Of ServicioNotaCredito.DocumentoRespuesta)()
	Public Shared RespuestaNotasDebito As List(Of ServicioNotaDebito.DocumentoRespuesta) = New List(Of ServicioNotaDebito.DocumentoRespuesta)()
	Private Shared ListaFacturaConsulta As List(Of ServicioFactura.FacturaConsulta) = New List(Of ServicioFactura.FacturaConsulta)
	Private Shared ListaNCConsulta As List(Of ServicioNotaCredito.NotaCreditoConsulta) = New List(Of ServicioNotaCredito.NotaCreditoConsulta)
	Private Shared ListaNDConsulta As List(Of ServicioNotaDebito.NotaDebitoConsulta) = New List(Of ServicioNotaDebito.NotaDebitoConsulta)
	Public Shared Ambiente As Integer
	Public Shared DatosEmpresa As ServicioEmpresas.Empresa = New ServicioEmpresas.Empresa
	Public Shared TransaccionG As TblTransacciones = New TblTransacciones
	Public Shared Crearlog As Boolean = False
	Public Shared NumF As Byte = 0
	Public Shared FormatoCargado(NumF) As Boolean
	Public Shared trd(NumF) As Thread
	Public Shared ImprimeAnexo(NumF) As Boolean
	Public Shared IntTipoFormato(NumF) As Integer
	Public Shared GrupoDetalle(NumF) As Boolean
	Public Shared Agrupa(NumF) As Boolean
	Public Shared AgrupaDetalle(NumF) As Boolean
	Public Shared AnexoSoloTr(NumF) As Boolean
	Public Shared ActualizaVal(NumF) As Byte
	Public Shared Destino(NumF) As Integer
	Public Shared SeparaDoc(NumF) As Boolean
	Public Shared SolicitarImp(NumF) As Boolean
	Public Shared NroRegDocumentos(NumF) As Integer
	Public Shared Reporte(NumF) As InformeDocumentosHgi
	Public Shared SubReporteDetalleDoc(NumF) As SubInformeDetalleDoc
	Public Shared SubReporteAnexo(NumF) As SubInformeCartera
	Public Shared informe As Cl_Informes = New Cl_Informes(New Form)

	Public Sub New(ByVal form As FrmFacturaE)
		Forma = form
	End Sub
	Public Sub New(ByVal form As FrmAdquiriente)
		Forma1 = form
	End Sub


	Public Function SqlFacturaE(ByVal Ptransaccion As String, ByVal Enviar As Integer) As String
		Dim StrSql As String = String.Empty
		Try

			StrSql = "Select TblFacturaE.IntEmpresa as Empresa" & vbCrLf
			StrSql += ",TblFacturaE.IntEnviar as Enviar" & vbCrLf
			StrSql += ",TblFacturaE.IntTransaccion as Transaccion" & vbCrLf

			StrSql += ",TblFacturaE.IntDocumento as Documento" & vbCrLf

			If Enviar = 0 Then
				StrSql += ",TblFacturaE.IdSeguridad as IdSeguridad" & vbCrLf
				StrSql += ",TblFacturaE.StrMensaje as Mensaje" & vbCrLf
				StrSql += ",TblFacturaE.IntEstado as Estado" & vbCrLf
				StrSql += ",TblFacturaE.IntProceso as ProcesoCod" & vbCrLf
				StrSql += ",TblFacturaE.StrProcesoDes as Proceso" & vbCrLf
				StrSql += ",TblFacturaE.DatFechaProceso as FechaProceso" & vbCrLf
				StrSql += ",TblFacturaE.StrFacturaEGuid as FacturaEGuid" & vbCrLf
				StrSql += ",TblFacturaE.DatFechaEnvio as FechaEnvio" & vbCrLf
				StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" & vbCrLf
				StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
				StrSql += ",TblFacturaE.IntAceptacionAdquiriente as AceptacionAdquiriente" & vbCrLf
				StrSql += ",TblFacturaE.StrMotivoRechazo as Observación" & vbCrLf
				StrSql += ",IntProcesoFinalizado as ProcesoFinalizado" & vbCrLf
				StrSql += ",TblFacturaE.StrRutaPDF as RutaPDF" & vbCrLf
				StrSql += ",TblFacturaE.StrRutaXML as RutaXML" & vbCrLf
				StrSql += ",TblFacturaE.StrUrlAnexos as RutaAnexo" & vbCrLf
				StrSql += ",TblFacturaE.StrUrlAuditoria as RutaAuditoria" & vbCrLf
				'StrSql += ",TblFacturaE.Strmensaje as Mensaje" & vbCrLf
			Else
				StrSql += ",TblDocumentos.DatFecha as Fecha_Doc" & vbCrLf
				StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" & vbCrLf
				StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
				StrSql += ",TblDocumentos.IntNeto as Valor" & vbCrLf
				StrSql += ",TblFacturaE.Strmensaje as Mensaje" & vbCrLf
				StrSql += ",TblFacturaE.IdSeguridad as IdSeguridad" & vbCrLf
				StrSql += ",TblFacturaE.StrRutaPDF as RutaPDF" & vbCrLf
			End If

			StrSql += "From TblFacturaE" & vbCrLf
			StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" & vbCrLf
			StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			StrSql += "WHERE TblFacturaE.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblFacturaE.IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			If Enviar = 1 Then
				StrSql += "And (TblFacturaE.IntProceso <= 2 or TblFacturaE.IntProceso = 92 or TblFacturaE.IntProceso = 93 or TblFacturaE.IntProceso = 94)" & vbCrLf
				StrSql += "And TblFacturaE.IntEstado = 0" & vbCrLf
			Else
				StrSql += "And TblFacturaE.IntProceso > 0" & vbCrLf
				StrSql += "And TblFacturaE.IntEstado > 0" & vbCrLf

				StrSql += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.DatFechaI.Text & "' AND '" & Forma.DatFechaF.Text & "'" & vbCrLf

			End If
			StrSql += "Order By TblFacturaE.IntDocumento Desc"

		Catch ex As Exception

			Throw ex
		End Try

		Return StrSql

	End Function


	Public Shared Function EnviarFacturaE(ByVal DtFacturaE As DataTable, ByVal PstrTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim i As Integer = 0
		Dim LotePeticion = 0
		Dim CantidadEnvioDoc As Integer = 100
		Dim ListaFacturaE As List(Of ServicioFactura.Factura) = New List(Of ServicioFactura.Factura)()
		Dim ListaNotasCredito As List(Of ServicioNotaCredito.NotaCredito) = New List(Of ServicioNotaCredito.NotaCredito)()
		Dim ListaNotasDebito As List(Of ServicioNotaDebito.NotaDebito) = New List(Of ServicioNotaDebito.NotaDebito)()
		RespuestaDocumento = New List(Of ServicioFactura.DocumentoRespuesta)()
		Dim ObjetorespuestaDoc As Object
		Dim TerceroObligado As TblTerceros = New TblTerceros
		Dim TerceroAdquiriente As TblTerceros = New TblTerceros
		Dim Mensaje As Boolean
		Dim logo As String = ""
		Try

			Dim StrUrlProvFacturaE As String = Cl_VariablesGlobales.StrUrlProvFacturaE
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim RutaDocumentos As String = Cl_VariablesGlobales.RutaDocumentos
			Dim IdNitEmpresa As String = Cl_VariablesGlobales.IdNitEmpresa
			Dim Compania As Integer = Cl_VariablesGlobales.Compania

			If Not IsNothing(obj_variables_globales) Then
				StrUrlProvFacturaE = obj_variables_globales.StrUrlProvFacturaE
				EmpresaActual = obj_variables_globales.EmpresaActual
				IdAplicativo = obj_variables_globales.IdAplicativo
				RutaDocumentos = obj_variables_globales.RutaDocumentos
				IdNitEmpresa = obj_variables_globales.IdNitEmpresa
				Compania = obj_variables_globales.Compania
			End If

			'se valida el ppalicativo desde el cual se esta generando el porceso
			If IdAplicativo = 1 Or IdAplicativo = 4 Then
				Mensaje = True
			End If

			'se obtiene la tabla de tercero con los datos del obligado a facturar
			TerceroObligado = ObternerDatosTblTerceros(Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("se obtiene la tabla de tercero con los datos del obligado a facturar"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If
			'Se asegura que sea la misma transaccion con la que se inicio proceso
			If Not TransaccionG.IntIdTransaccion.Equals(PstrTransaccion) Then
				'obtiene la información de la transacción
				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PstrTransaccion, 0, obj_variables_globales)

				'convierte el DataTable al objeto
				TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

			End If


			'se captura el logo
			Try
				Dim LogoEmpresa As Drawing.Image
				LogoEmpresa = Cl_VariablesGlobales.LogoEmpresa
				logo = Convert.ToBase64String(Cl_FuncionesBD.Imagen_Bytes(LogoEmpresa))
			Catch ex As Exception

			End Try

			'Genera proceso de CUFE, PDF y Anexos si la transaccion lo permite
			Try
				'solo se hace si es factura, notas, exportacion o contingencia
				Select Case TransaccionG.IntTipoDocumentoElectronico
					Case 1, 2, 3, 4, 5, 9, 10, 11
						GeneraFacturaE(DtFacturaE, TransaccionG, DatosEmpresa.VersionDian, DatosEmpresa.PinSoftware, TerceroObligado.StrIdTercero, Crearlog, obj_variables_globales)
						If Crearlog Then
							RegistroLog.EscribirLog(New Exception("Termina procesos de  CUFE y PDF"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
						End If
				End Select

			Catch ex As Exception
				If Crearlog Then
					RegistroLog.EscribirLog(New Exception("no se realiza procesos de  CUFE y PDF"), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)
				End If
				Throw ex
			End Try
			If Mensaje Then
				Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Enviando Documentos a la Plataforma de Factura Electrónica ... "

				Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
			End If


			For i = 0 To DtFacturaE.Rows.Count - 1

				If DtFacturaE.Rows(i)("Enviar") = True Then

					'obtiene la información del Documento
					Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"), obj_variables_globales)
					'convierte el DataTable al objeto
					Dim DocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

					'se obtiene la tabla de tercero con los datos del adquiriente
					TerceroAdquiriente = ObternerDatosTblTerceros(DocumentoG.StrTercero, obj_variables_globales)
					If Crearlog Then
						RegistroLog.EscribirLog(New Exception("se obtiene la tabla de tercero con los datos del adquiriente"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If
					'se valida si la dependencia del documento es diferente de cero y la transaccion tiene 
					'envio email para adjuntar el otro correo de la dependencia
					If DocumentoG.IntVinculado <> "0" And TransaccionG.IntEmailDependencia = 1 Then
						Dim Pcondicion As String
						Pcondicion = "Where StrTercero = '" & DocumentoG.StrTercero & "'" & vbCrLf
						Pcondicion += "AND IntIdVinculado ='" & DocumentoG.IntVinculado & "'" & vbCrLf

						TerceroAdquiriente.StrMailFE = String.Format("{0};{1}", TerceroAdquiriente.StrMailFE, Cl_FuncionesBD.GetCampoTablaString("TblVinculados", "StrMail", Pcondicion, obj_variables_globales))
					End If

					LotePeticion += 1

					'Validar el tipo de Documento
					If TransaccionG.IntTipoDocumentoElectronico < 2 Or TransaccionG.IntTipoDocumentoElectronico > 3 And TransaccionG.IntTipoDocumentoElectronico <> 8 And TransaccionG.IntTipoDocumentoElectronico <> 9 And TransaccionG.IntTipoDocumentoElectronico <> 11 Then
						'Tipo Factura
						Dim tipo_doc As Integer = TransaccionG.IntTipoDocumentoElectronico

						Dim ObjetoFacturaE As ServicioFactura.Factura = New ServicioFactura.Factura()
						ObjetoFacturaE.IdentificacionIntegrador = "811021438"

						'se valida tipo de documento electronico
						Select Case TransaccionG.IntTipoDocumentoElectronico
							'contingencia
							Case 4
								tipo_doc = 1
								ObjetoFacturaE.TipoOperacion = 1
								'Se cambia a la fecha actual cuando es contingencia por si se hizo antes,solo para el envio a la DIAN
								'DocumentoG.DatFecha = Date.Now
								DocumentoG.DatVencimiento = DocumentoG.DatFecha
								'factura de exportacion
							Case 5
								tipo_doc = 1
								ObjetoFacturaE.TipoOperacion = 2
								ObjetoFacturaE.Trm = New ServicioFactura.TasaCambio()

								'******Cambiar esto para mayo de 2024 cuando este en firme V1.9
								If Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoG.StrMoneda, "StrCodigoMonedaIso", obj_variables_globales) <> "COP" Then
									ObjetoFacturaE.Trm.Moneda = "COP" 'Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoOriG.StrMoneda, "StrCodigoMonedaIso")'
									ObjetoFacturaE.Trm.FechaTrm = DocumentoG.DatFecha
									ObjetoFacturaE.Trm.Valor = Decimal.Round(Cl_FuncionesBD.GetMonedaCambio(DocumentoG.StrMoneda, DocumentoG.DatFecha, True, True, obj_variables_globales), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
								Else
									'obtiene la información del Documento original en la otra moneda
									Dim DocumentoOri As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", DocumentoG.IntTranAux, DtFacturaE.Rows(i)("Documento"), obj_variables_globales)
									'convierte el DataTable al objeto
									Dim DocumentoOriG As TblDocumentos = DocumentoOri.DataTableToList(Of TblDocumentos)().FirstOrDefault()

									Try
										ObjetoFacturaE.Trm.Moneda = Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoOriG.StrMoneda, "StrCodigoMonedaIso", obj_variables_globales) '"COP"'
										ObjetoFacturaE.Trm.FechaTrm = DocumentoG.DatFecha
										ObjetoFacturaE.Trm.Valor = Decimal.Round(Cl_FuncionesBD.GetMonedaCambio(DocumentoOriG.StrMoneda, DocumentoG.DatFecha, True, True, obj_variables_globales), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
										ObjetoFacturaE.Trm.SubTotalCop = DocumentoOriG.IntSubtotal
										ObjetoFacturaE.Trm.TotalBrutoFacturaCop = DocumentoOriG.IntTotal
										ObjetoFacturaE.Trm.TotalNetoFacturaCop = DocumentoOriG.IntNeto
										ObjetoFacturaE.Trm.FctConvCop = DocumentoOriG.IntValor
										ObjetoFacturaE.Trm.DescuentoDetalleCop = DocumentoOriG.IntDDescuento
										ObjetoFacturaE.Trm.TotIvaCop = DocumentoOriG.IntIva
										ObjetoFacturaE.Trm.VlrPagarCop = DocumentoOriG.IntNeto
										ObjetoFacturaE.Trm.TotIncCop = DocumentoOriG.IntVrImpuesto1
										ObjetoFacturaE.Trm.ReteFueCop = DocumentoOriG.IntRetFte
										ObjetoFacturaE.Trm.ReteIvaCop = DocumentoOriG.IntRetIva
									Catch ex As Exception
										Throw New ApplicationException(String.Format("Inconsitencia obteniendo la informacion de exportacion del documento {0} validar que si cuente con la informacion correcta para Factura Electrónica de exportación", DocumentoG.IntDocumento))
									End Try

								End If

							 'Documento Soporte
							Case 7
								tipo_doc = 1
								ObjetoFacturaE.TipoOperacion = 3
								ObjetoFacturaE.DocumentoRef = DocumentoG.IntDocRef
								If Not String.IsNullOrWhiteSpace(logo) Then
									Dim formato As ServicioFactura.Formato = New ServicioFactura.Formato()
									Dim formato_campo As ServicioFactura.FormatoCampo = New ServicioFactura.FormatoCampo()
									Dim CamposPredeterminados As List(Of ServicioFactura.FormatoCampo) = New List(Of ServicioFactura.FormatoCampo)
									formato_campo.Ubicacion = "campo1"
									formato_campo.Valor = logo
									CamposPredeterminados.Add(formato_campo)
									formato.CamposPredeterminados = CamposPredeterminados
									ObjetoFacturaE.DocumentoFormato = formato

								End If
							'Pos Electronico
							Case 10
								tipo_doc = 1
								ObjetoFacturaE.TipoOperacion = 5
								ObjetoFacturaE.DatosPos = New ServicioFactura.InformacionPos()
								ObjetoFacturaE.DatosPos.DatosSoftware = New ServicioFactura.FabricanteSoftwarePos()
								ObjetoFacturaE.DatosPos.DatosSoftware.NombreApellido = "HERRAMIENTAS DE GESTION INFORMATICA S.A.S"
								ObjetoFacturaE.DatosPos.DatosSoftware.RazonSocial = "HERRAMIENTAS DE GESTION INFORMATICA S.A.S"
								ObjetoFacturaE.DatosPos.DatosSoftware.NombreSoftware = "HGIPOS"
								ObjetoFacturaE.DatosPos.DatosComprador = New ServicioFactura.InfoComprador()
								ObjetoFacturaE.DatosPos.DatosComprador.NombreApellido = TerceroAdquiriente.StrNombre '"PruebaPOS"
								ObjetoFacturaE.DatosPos.DatosComprador.Codigo = TerceroAdquiriente.StrIdTercero '"43456789"
								ObjetoFacturaE.DatosPos.DatosComprador.Puntos = TerceroAdquiriente.InTPuntos
								ObjetoFacturaE.DatosPos.DatosPuntoVenta = New ServicioFactura.InfoPuntoVenta()
								ObjetoFacturaE.DatosPos.DatosPuntoVenta.Cajero = DocumentoG.StrUsuarioGra '"Cajero Prueba"
								ObjetoFacturaE.DatosPos.DatosPuntoVenta.CodigoVenta = DocumentoG.IntDocumento.ToString()

								'obtiene la información de la cuidad
								Dim Caja As DataTable = Cl_FuncionesBD.GetTabla("TblCajas", DocumentoG.IntCaja, 0, obj_variables_globales)
								'convierte el DataTable al objeto
								Dim CajaG As TblCajas = Caja.DataTableToList(Of TblCajas)().FirstOrDefault()
								ObjetoFacturaE.DatosPos.DatosPuntoVenta.PlacaCaja = CajaG.StrPlacaCaja
								ObjetoFacturaE.DatosPos.DatosPuntoVenta.SubTotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D 'DocumentoG.IntSubtotal.ToString()
								ObjetoFacturaE.DatosPos.DatosPuntoVenta.TipoCaja = CajaG.StrTipoCaja '"caja registradora"
								ObjetoFacturaE.DatosPos.DatosPuntoVenta.UbicacionCaja = CajaG.StrUbicacionCaja 'CiudadG.StrDescripcion'"Medellin Centro comercial"

						End Select



						ObjetoFacturaE.DataKey = getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
						ObjetoFacturaE.CodigoRegistro = DtFacturaE.Rows(i)("IdSeguridad").ToString()
						ObjetoFacturaE.Documento = DtFacturaE.Rows(i)("Documento")
						ObjetoFacturaE.NumeroResolucion = TransaccionG.StrNumResolucion
						ObjetoFacturaE.Prefijo = TransaccionG.StrPrefijo
						ObjetoFacturaE.Cufe = DocumentoG.StrFacturaECufe

						ObjetoFacturaE.FechaVence = DocumentoG.DatVencimiento
						ObjetoFacturaE.Nota = DocumentoG.StrObservaciones
						ObjetoFacturaE.Moneda = Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoG.StrMoneda, "StrCodigoMonedaIso", obj_variables_globales)

						If TerceroAdquiriente.IntSms = 1 Then
							TerceroAdquiriente.StrTelefono = TerceroAdquiriente.StrCelular
							ObjetoFacturaE.EnvioSms = TerceroAdquiriente.IntSms
						End If


						If (ObjetoFacturaE.Moneda = "" Or String.IsNullOrEmpty(ObjetoFacturaE.Moneda)) Then
							Throw New ApplicationException(String.Format("La moneda con codigo {0} no tiene parametrización ISO necesaria para Factura Electrónica", DocumentoG.StrMoneda))
						End If


						Dim Tercero As Object = DatosTercero(TerceroObligado, tipo_doc, obj_variables_globales)
						If Tercero.Identificacion <> "" Then
							ObjetoFacturaE.DatosObligado = Tercero
						Else
							Return False
							Exit Function
						End If

						Dim Tercero1 As Object = DatosTercero(TerceroAdquiriente, tipo_doc, obj_variables_globales)
						If Tercero1.Identificacion <> "" Then
							ObjetoFacturaE.DatosAdquiriente = Tercero1
							If Not String.IsNullOrEmpty(TerceroAdquiriente.StrLineaNegocio) Then
								ObjetoFacturaE.LineaNegocio = TerceroAdquiriente.StrLineaNegocio
							End If
						Else
							Return False
							Exit Function
						End If

						ObjetoFacturaE.Valor = Decimal.Round(DocumentoG.IntValor, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						ObjetoFacturaE.ValorSubtotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D

						'Se debe Validar la version del Facturador y las opciones de la Transaccion
						If (DatosEmpresa.VersionDian = 1) Then
							ObjetoFacturaE.ValorDescuento = Decimal.Round(DocumentoG.IntDDescuento, TransaccionG.IntDecimalesTotales) + 0.00D
							ObjetoFacturaE.Fecha = DocumentoG.DatFecha
							ObjetoFacturaE.FormaPago = GetFormaPago(1)
							ObjetoFacturaE.TerminoPago = GetTerminosPago(0)
						Else
							'Determinar la opcion que tiene y los valores que debe llenar
							If TransaccionG.IntValParametro1 = 1 Or TransaccionG.IntAplicaValParametro2 = 1 Or TransaccionG.IntAplicaValParametro3 = 1 Or TransaccionG.IntAplicaValParametro4 = 1 Or DocumentoG.IntIntereses > 0 Or DocumentoG.IntFletes > 0 Then
								Parametros(ObjetoFacturaE, tipo_doc, DocumentoG)
							End If
							Dim hora As DateTime = DocumentoG.DatFechaGra
							Dim fecha_doc As DateTime = New DateTime(DocumentoG.DatFecha.Year, DocumentoG.DatFecha.Month, DocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second)
							ObjetoFacturaE.Fecha = fecha_doc

							'Se debe agregar la Forma que el cliente indique la opcion segun listados de la DIAN
							If TransaccionG.IntFormaPagoDian = 0 Then
								If DocumentoG.IntCartera = 0 Then
									ObjetoFacturaE.FormaPago = GetFormaPago(5)
								Else
									ObjetoFacturaE.FormaPago = GetFormaPago(6)
								End If
							Else
								If DocumentoG.StrPlazo = "0" Then
									ObjetoFacturaE.FormaPago = GetFormaPago(5)
								Else
									ObjetoFacturaE.FormaPago = GetFormaPago(6)
								End If

							End If
							ObjetoFacturaE.TerminoPago = DocumentoG.StrFormaDePagoDian
						End If

						ObjetoFacturaE.ValorIva = Decimal.Round(DocumentoG.IntIva, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						ObjetoFacturaE.ValorReteIva = Decimal.Round(DocumentoG.IntRetIva, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						ObjetoFacturaE.ValorImpuestoConsumo = Decimal.Round(DocumentoG.IntVrImpuesto1, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						ObjetoFacturaE.ValorReteFuente = Decimal.Round(DocumentoG.IntRetFte, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						ObjetoFacturaE.ValorReteIca = Decimal.Round(DocumentoG.IntRetIca, TransaccionG.IntDecimalesTotales) + 0.00D
						'se hace la validacion si dentro del los parametros existe alguno que sea anticipo
						If TransaccionG.IntAplicaValParametro1 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro1 = 1 Then
							ObjetoFacturaE.Total = Decimal.Round((DocumentoG.IntTotal + (DocumentoG.IntValorPar1 * -1)), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						Else
							If TransaccionG.IntAplicaValParametro2 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro2 Then
								ObjetoFacturaE.Total = Decimal.Round((DocumentoG.IntTotal + (DocumentoG.IntValorPar2 * -1)), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
							Else
								If TransaccionG.IntAplicaValParametro3 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro3 Then
									ObjetoFacturaE.Total = Decimal.Round((DocumentoG.IntTotal + (DocumentoG.IntValorPar3 * -1)), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
								Else
									If TransaccionG.IntAplicaValParametro4 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro4 Then
										ObjetoFacturaE.Total = Decimal.Round((DocumentoG.IntTotal + (DocumentoG.IntValorPar4 * -1)), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
									Else
										ObjetoFacturaE.Total = Decimal.Round(DocumentoG.IntTotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D

									End If
								End If
							End If
						End If



						ObjetoFacturaE.Neto = Decimal.Round(DocumentoG.IntNeto, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00D
						ObjetoFacturaE.VersionAplicativo = Cl_Funciones.VersionApl(My.Application.Info, 2)
						ObjetoFacturaE.Plazo = DocumentoG.StrPlazo
						ObjetoFacturaE.IdentificacionProveedor = Cl_FuncionesBD.GetTerceroCampoString(DocumentoG.StrTercero, "StrProvTecnologico", obj_variables_globales)

						Select Case TransaccionG.IntValorPagoPasarela
							Case 0
								ObjetoFacturaE.ValorPagar = Decimal.Round(DocumentoG.IntTotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
							Case 1
								ObjetoFacturaE.ValorPagar = Decimal.Round(DocumentoG.IntNeto, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
							Case 2
								ObjetoFacturaE.ValorPagar = Decimal.Round(DocumentoG.IntValor1, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
							Case 3
								ObjetoFacturaE.ValorPagar = Decimal.Round(DocumentoG.IntValor2, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
							Case 4
								ObjetoFacturaE.ValorPagar = Decimal.Round(DocumentoG.IntValor3, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
							Case 5
								ObjetoFacturaE.ValorPagar = Decimal.Round(DocumentoG.IntValor4, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						End Select

						'ObjetoFacturaE.LineaNegocio = "Prueba Linea de negocio"

						'valida si llena Documentos Referencia
						If (TransaccionG.IntDocRefDian <> 5) Or (TransaccionG.InDespatchReference <> 5) Or (TransaccionG.IntReceiptDocument <> 5) Or (TransaccionG.IntAdditionalReference <> 5) Or (ObjetoFacturaE.TipoOperacion = 1) Then

							'Valida si maneja documento adicional y es un documento de contingencia
							'If (TransaccionG.IntAdditionalReference = 5 And ObjetoFacturaE.TipoOperacion = 1) Then
							'	Throw New ApplicationException("No se encontró parametrización de documento adicional para el tipo de documento electónico Contingencia")
							'	Return False
							'	Exit Function
							'End If

							Try
								GenerarDocumentoRef(ObjetoFacturaE, tipo_doc, DocumentoG, TransaccionG)
							Catch ex As Exception
								Throw ex
								Return False
								Exit Function
							End Try

						End If
						'se valida si el tipo de documento electromnico es difernete a documento soporte
						If TransaccionG.IntTipoDocumentoElectronico <> 7 Then
							Dim formato As ServicioFactura.Formato = New ServicioFactura.Formato()
							formato.Codigo = -1
							formato.ArchivoPdf = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(DtFacturaE.Rows(i)("RutaPDF")))
							ObjetoFacturaE.DocumentoFormato = formato

							'validacion si la transaccion permite anexos
							If TransaccionG.IntManejaAnexos = 1 Then
								'obtiene la información del Documento
								Dim Anexos As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentosAnexos", DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"))


								'Proceso para los Anexos
								If (Anexos.Rows().Count > 0) Then
									Dim anexo As ServicioFactura.Anexo = New ServicioFactura.Anexo()
									Dim archivo As String
									Dim ruta_destino As String = LibreriaGlobalHGInet.Dms.ObtenerCarpeta(RutaDocumentos, IdNitEmpresa, Compania, EmpresaActual, LibreriaGlobalHGInet.Dms.DmsTipo.Documento, True)
									Dim archivo_destino As String = String.Format("{0}-{1}.zip", TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento)
									'Valida si el documento ya existe
									LibreriaGlobalHGInet.General.Archivo.Borrar(String.Format("{0}/{1}", ruta_destino, archivo_destino))
									'Creo el Archivo ZIP
									Dim zippedFile As ZipArchive = ZipFile.Open(String.Format("{0}/{1}", ruta_destino, archivo_destino), ZipArchiveMode.Update)
									Dim j As Integer
									For j = 0 To Anexos.Rows().Count - 1

										archivo = Path.GetFileName(Anexos.Rows(j)("StrArchivo"))
										'Guardo el archivo en el ZIP
										zippedFile.CreateEntryFromFile(String.Format("{0}/{1}", ruta_destino, archivo), archivo)

									Next
									zippedFile.Dispose()
									anexo.Archivo = Convert.ToBase64String(File.ReadAllBytes(String.Format("{0}/{1}", ruta_destino, archivo_destino)))
									anexo.Anotacion = "Documento Anexo"
									ObjetoFacturaE.ArchivoAnexos = anexo
								Else
									If IdAplicativo = 1 Or IdAplicativo = 4 Then
										If Cl_FuncionesForms.MensajeInterrogacion("No se encontro Formatos de Anexo. Desea Continuar?", False) = DialogResult.No Then
											Return False
											Exit Function
										End If
									End If

								End If
							End If
						End If


						'Determina el calculo de los impuestos
						Dim excluido As Boolean = False
						If (ObjetoFacturaE.DatosObligado.Responsabilidades.Exists(Function(resp) (resp = "O-16") = True) And TransaccionG.IntTipoDocumentoElectronico <> 7) Then
							excluido = True
						End If
						Dim excento As Boolean = False
						If (TerceroAdquiriente.IntRegimen.Equals(3)) Or (ObjetoFacturaE.DatosObligado.Responsabilidades.Exists(Function(resp) (resp = "O-19") = True) And TransaccionG.IntTipoDocumentoElectronico <> 7) Then
							excento = True
						End If
						Dim CalculoIva As Integer

						If excento = True Then
							CalculoIva = 1
						End If

						If excluido = True Then
							CalculoIva = 2
						End If

						Dim transporte As Boolean

						Dim ListaDetalleDoc As Object = LlenarListaDetalleDoc(DocumentoG, CalculoIva, TransaccionG, tipo_doc, transporte)
						ObjetoFacturaE.DocumentoDetalles = ListaDetalleDoc
						'Se agrega validacion por si es AIU en el detalle se actualiza el subtotal
						If (ObjetoFacturaE.ValorSubtotal <> Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero) And TransaccionG.IntSumValaTotal) Then
							ObjetoFacturaE.ValorSubtotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						End If

						'ObjetoFacturaE.DocumentoDetalles = LlenarListaDetalleDoc(DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"))

						'Cuotas del documento
						ObjetoFacturaE.Cuotas = LeerCuotas(DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"), obj_variables_globales)

						'Extensiones segun el sector
						If TransaccionG.IntExtensionDIAN = 1 Then
							'obtiene la información del Documento
							Dim Extension As DataTable = Cl_FuncionesBD.GetTabla("TblExtensionesDian", DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"), obj_variables_globales)


							'Proceso para la Extension de Salud
							If (Extension.Rows().Count > 0) Then
								Dim salud As ServicioFactura.Salud = New ServicioFactura.Salud()

								salud.CamposSector = New List(Of ServicioFactura.CampoValor)

								For Each row As DataRow In Extension.Rows

									Dim consecutivo_columnas As Integer = 1
									Dim j As Integer
									'se hace limite para que inicie en la posición 4 y termine en la 21 
									For j = 4 To row.ItemArray.Length - 1

										Dim campos As ServicioFactura.CampoValor = New ServicioFactura.CampoValor
										campos.Descripcion = consecutivo_columnas.ToString
										Try
											campos.Valor = row.Item(j)
										Catch ex As Exception
											campos.Valor = ""
										End Try

										salud.CamposSector.Add(campos)
										consecutivo_columnas += 1
									Next

								Next row
								'                   

								ObjetoFacturaE.SectorSalud = salud

							End If

						ElseIf TransaccionG.IntExtensionDIAN = 2 And transporte = True Then

							'Tipo De Factura Transporte
							ObjetoFacturaE.TipoOperacion = 4

						End If


						ListaFacturaE.Add(ObjetoFacturaE)

						Try
							'valida que el paquete por enviar no sea mayor a 100 si lo es hace envio de paquetes por esa cantidad
							If DtFacturaE.Rows.Count > CantidadEnvioDoc Then
								If LotePeticion = CantidadEnvioDoc Then
									'Tipo Factura
									If Crearlog Then
										RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", Cl_VariablesGlobales.StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
									End If
									'se envia para que coloque la factura en el estado 94 y de esta forma no permita modificaciones
									ActualizaEstadoAntesDeEnvioDian(ListaFacturaE, "En proceso de envió a la DIAN. Por favor no hacer modificación de este documento.", PstrTransaccion)

									RespuestaDocumento = HGInetFeAPI.Ctl_Factura.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaFacturaE)
									ObjetorespuestaDoc = RespuestaDocumento
									ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
									If Crearlog Then
										RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
									End If
									'se inicializa de nuevo la variable y la lista
									LotePeticion = 0
									ListaFacturaE = New List(Of ServicioFactura.Factura)()
								ElseIf i = DtFacturaE.Rows.Count - 1 Then
									'Tipo Factura
									If Crearlog Then
										RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
									End If
									'se envia para que coloque la factura en el estado 94 y de esta forma no permita modificaciones
									ActualizaEstadoAntesDeEnvioDian(ListaFacturaE, "En proceso de envió a la DIAN. Por favor no hacer modificación de este documento.", PstrTransaccion)

									RespuestaDocumento = HGInetFeAPI.Ctl_Factura.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), ListaFacturaE)
									ObjetorespuestaDoc = RespuestaDocumento
									ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
									If Crearlog Then
										RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
									End If
								End If
							ElseIf i = DtFacturaE.Rows.Count - 1 Then
								'Tipo Factura
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								'se envia para que coloque la factura en el estado 94 y de esta forma no permita modificaciones
								ActualizaEstadoAntesDeEnvioDian(ListaFacturaE, "En proceso de envió a la DIAN. Por favor no hacer modificación de este documento.", PstrTransaccion)

								RespuestaDocumento = HGInetFeAPI.Ctl_Factura.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaFacturaE)
								ObjetorespuestaDoc = RespuestaDocumento
								ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
							End If
						Catch ex As Exception

							If RespuestaDocumento.Count = 0 Then
								ActualizaEstadoAntesDeEnvioDian(ListaFacturaE, "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo", PstrTransaccion, obj_variables_globales)

								'For Each item As ServicioFactura.Factura In ListaFacturaE

								'    Dim respuesta As ServicioFactura.DocumentoRespuesta = New ServicioFactura.DocumentoRespuesta
								'    respuesta.Documento = item.Documento
								'    respuesta.CodigoRegistro = item.CodigoRegistro
								'    respuesta.IdProceso = 94
								'    respuesta.IdEstado = 0
								'    respuesta.Error = New ServicioFactura.Error()
								'    respuesta.Error.Mensaje = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo"

								'    RespuestaDocumento.Add(respuesta)

								'Next
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("No se pudo enviar el documento. Proceso envio  " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
								End If
							Else
								ObjetorespuestaDoc = RespuestaDocumento
								ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
							End If


							Throw New ApplicationException(ex.Message)

						End Try


						'si es tipo nota credito o nota documento soporte
					ElseIf TransaccionG.IntTipoDocumentoElectronico = 3 Or TransaccionG.IntTipoDocumentoElectronico = 8 Or TransaccionG.IntTipoDocumentoElectronico = 9 Or TransaccionG.IntTipoDocumentoElectronico = 11 Then
						'Tipo Nota Crédito
						Dim tipo_doc As Integer = TransaccionG.IntTipoDocumentoElectronico

						Dim ObjetoNotasCredito As ServicioNotaCredito.NotaCredito = New ServicioNotaCredito.NotaCredito()
						ObjetoNotasCredito.IdentificacionIntegrador = "811021438"

						If TransaccionG.IntTipoDocumentoElectronico = 8 Then
							tipo_doc = 3
							ObjetoNotasCredito.TipoOperacion = 3
							ObjetoNotasCredito.DocumentoRef = DocumentoG.IntDocRef
							If Not String.IsNullOrWhiteSpace(logo) Then
								Dim formato As ServicioNotaCredito.Formato = New ServicioNotaCredito.Formato()
								Dim formato_campo As ServicioNotaCredito.FormatoCampo = New ServicioNotaCredito.FormatoCampo()
								Dim CamposPredeterminados As List(Of ServicioNotaCredito.FormatoCampo) = New List(Of ServicioNotaCredito.FormatoCampo)
								formato_campo.Ubicacion = "campo1"
								formato_campo.Valor = logo
								CamposPredeterminados.Add(formato_campo)
								formato.CamposPredeterminados = CamposPredeterminados
								ObjetoNotasCredito.DocumentoFormato = formato

							End If
						End If
						If TransaccionG.IntTipoDocumentoElectronico = 11 Then
							tipo_doc = 3
							ObjetoNotasCredito.TipoOperacion = 5
							ObjetoNotasCredito.DocumentoRef = DocumentoG.IntDocRef
						End If
						ObjetoNotasCredito.DataKey = getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
						ObjetoNotasCredito.CodigoRegistro = DtFacturaE.Rows(i)("IdSeguridad").ToString()
						ObjetoNotasCredito.Documento = DtFacturaE.Rows(i)("Documento")

						ObjetoNotasCredito.NumeroResolucion = TransaccionG.StrNumResolucion
						ObjetoNotasCredito.Cufe = DocumentoG.StrFacturaECufe
						ObjetoNotasCredito.FechaFactura = Cl_FuncionesBD.GetDocumentoCampoFecha(DocumentoG.IntTranAux.ToString(), DocumentoG.IntDocRef, "DatFecha", obj_variables_globales)
						'***agregar validacion si es un documento no referenciado
						If TransaccionG.IntTipoDocumentoElectronico <> 9 Then
							ObjetoNotasCredito.DocumentoRef = DocumentoG.IntDocRef
							ObjetoNotasCredito.CufeFactura = Cl_FuncionesBD.GetDocumentoCampoString(DocumentoG.IntTranAux.ToString(), DocumentoG.IntDocRef, "StrFacturaECufe", obj_variables_globales)
							'755173 - Se agrega el prefijo del documento que se va afectar
							Try
								ObjetoNotasCredito.PrefijoFactura = Cl_FuncionesBD.GetTransaccionCampoString(DocumentoG.IntTranAux.ToString(), "StrPrefijo", obj_variables_globales)
							Catch ex As Exception

							End Try

						Else
							tipo_doc = 3
							ObjetoNotasCredito.TipoOperacion = 22
							ObjetoNotasCredito.FechaFinFactura = New DateTime(ObjetoNotasCredito.FechaFactura.Year, ObjetoNotasCredito.FechaFactura.Month, 1).AddMonths(1).AddDays(-1)
						End If

						ObjetoNotasCredito.Nota = DocumentoG.StrObservaciones
						ObjetoNotasCredito.Moneda = Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoG.StrMoneda, "StrCodigoMonedaIso", obj_variables_globales)
						ObjetoNotasCredito.Prefijo = TransaccionG.StrPrefijo

						If TerceroAdquiriente.IntSms = 1 Then
							TerceroAdquiriente.StrTelefono = TerceroAdquiriente.StrCelular
							ObjetoNotasCredito.EnvioSms = TerceroAdquiriente.IntSms
						End If

						If (ObjetoNotasCredito.Moneda = "" Or String.IsNullOrEmpty(ObjetoNotasCredito.Moneda)) Then
							Throw New ApplicationException(String.Format("La moneda con codigo {0} no tiene parametrización ISO necesaria para Factura Electrónica", DocumentoG.StrMoneda))
						Else
							If (ObjetoNotasCredito.Moneda <> "COP") Then
								If (Cl_FuncionesBD.GetMonedaCambio(DocumentoG.StrMoneda, DocumentoG.DatFecha, True, True) = 1) Then
									Throw New ApplicationException(String.Format("No se encontró la tasa de cambio para la moneda {0} seleccionada", ObjetoNotasCredito.Moneda))
								Else
									ObjetoNotasCredito.Trm = New ServicioNotaCredito.TasaCambio()
									ObjetoNotasCredito.Trm.Moneda = "COP"
									ObjetoNotasCredito.Trm.FechaTrm = DocumentoG.DatFecha
									ObjetoNotasCredito.Trm.Valor = Decimal.Round(Cl_FuncionesBD.GetMonedaCambio(DocumentoG.StrMoneda, DocumentoG.DatFecha, True, True, obj_variables_globales), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)

								End If
							End If
						End If

						Dim Tercero As Object = DatosTercero(TerceroObligado, tipo_doc, obj_variables_globales)
						If Tercero.Identificacion <> "" Then
							ObjetoNotasCredito.DatosObligado = Tercero
						Else
							Return False
							Exit Function
						End If

						Dim Tercero1 As Object = DatosTercero(TerceroAdquiriente, tipo_doc, obj_variables_globales)
						If Tercero.Identificacion <> "" Then
							ObjetoNotasCredito.DatosAdquiriente = Tercero1
						Else
							Return False
							Exit Function
						End If

						ObjetoNotasCredito.Valor = Decimal.Round(DocumentoG.IntValor, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.ValorSubtotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)

						'Se debe Validar la version del Facturador y las opciones de la Transaccion
						If (DatosEmpresa.VersionDian = 1) Then
							ObjetoNotasCredito.ValorDescuento = Decimal.Round(DocumentoG.IntDDescuento, TransaccionG.IntDecimalesTotales)
							ObjetoNotasCredito.Concepto = "2"
							ObjetoNotasCredito.Fecha = DocumentoG.DatFecha

						Else
							'Determinar la opcion que tiene y los valores que debe llenar
							If TransaccionG.IntValParametro1 = 1 Or TransaccionG.IntAplicaValParametro2 = 1 Or TransaccionG.IntAplicaValParametro3 = 1 Or TransaccionG.IntAplicaValParametro4 = 1 Or DocumentoG.IntIntereses > 0 Or DocumentoG.IntFletes > 0 Then
								Parametros(ObjetoNotasCredito, tipo_doc, DocumentoG)
							End If
							ObjetoNotasCredito.Concepto = DocumentoG.IntConceptoNotasDian.ToString
							Dim hora As DateTime = DocumentoG.DatFechaGra
							Dim fecha_doc As DateTime = New DateTime(DocumentoG.DatFecha.Year, DocumentoG.DatFecha.Month, DocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second)
							ObjetoNotasCredito.Fecha = fecha_doc
						End If

						ObjetoNotasCredito.ValorIva = Decimal.Round(DocumentoG.IntIva, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.ValorReteIva = Decimal.Round(DocumentoG.IntRetIva, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.ValorImpuestoConsumo = Decimal.Round(DocumentoG.IntVrImpuesto1, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.ValorReteFuente = Decimal.Round(DocumentoG.IntRetFte, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.ValorReteIca = Decimal.Round(DocumentoG.IntRetIca, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.Total = Decimal.Round(DocumentoG.IntTotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.Neto = Decimal.Round(DocumentoG.IntNeto, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasCredito.VersionAplicativo = Cl_Funciones.VersionApl(My.Application.Info, 2)

						'valida si llena Documentos Referencia
						If (TransaccionG.IntDocRefDian <> 5) Or (TransaccionG.InDespatchReference <> 5) Or (TransaccionG.IntReceiptDocument <> 5) Or (TransaccionG.IntAdditionalReference <> 5) Then

							Try
								GenerarDocumentoRef(ObjetoNotasCredito, tipo_doc, DocumentoG, TransaccionG)
							Catch ex As Exception
								Return False
								Exit Function
							End Try

						End If
						'se valida que sea diferente de nota documento soporte 
						If TransaccionG.IntTipoDocumentoElectronico <> 8 Then
							Dim formatoNC As ServicioNotaCredito.Formato = New ServicioNotaCredito.Formato()
							formatoNC.Codigo = -1
							formatoNC.ArchivoPdf = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(DtFacturaE.Rows(i)("RutaPDF")))
							ObjetoNotasCredito.DocumentoFormato = formatoNC
						End If



						'Determina el calculo de los impuestos
						Dim excluido As Boolean = False
						If (ObjetoNotasCredito.DatosObligado.Responsabilidades.Exists(Function(resp) (resp = "O-16") = True) And TransaccionG.IntTipoDocumentoElectronico <> 8) Then
							excluido = True
						End If
						Dim excento As Boolean = False
						If (TerceroAdquiriente.IntRegimen.Equals(3)) Or (ObjetoNotasCredito.DatosObligado.Responsabilidades.Exists(Function(resp) (resp = "O-19") = True) And TransaccionG.IntTipoDocumentoElectronico <> 8) Then
							excento = True
						End If
						Dim CalculoIva As Integer

						If excento = True Then
							CalculoIva = 1
						End If

						If excluido = True Then
							CalculoIva = 2
						End If

						Dim ListaDetalleDoc As Object = LlenarListaDetalleDoc(DocumentoG, CalculoIva, TransaccionG, tipo_doc, False, obj_variables_globales)
						ObjetoNotasCredito.DocumentoDetalles = ListaDetalleDoc
						'Se agrega validacion por si es AIU en el detalle se actualiza el subtotal
						If (ObjetoNotasCredito.ValorSubtotal <> Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)) Then
							ObjetoNotasCredito.ValorSubtotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						End If

						If TransaccionG.IntExtensionDIAN > 0 Then
							'obtiene la información del Documento
							Dim Extension As DataTable = Cl_FuncionesBD.GetTabla("TblExtensionesDian", DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"), obj_variables_globales)


							'Proceso para la Extension de Salud
							If (Extension.Rows().Count > 0) Then
								Dim salud As ServicioNotaCredito.Salud = New ServicioNotaCredito.Salud()

								salud.CamposSector = New List(Of ServicioNotaCredito.CampoValor)

								For Each row As DataRow In Extension.Rows

									Dim consecutivo_columnas As Integer = 1
									Dim j As Integer

									For j = 4 To row.ItemArray.Length - 1

										Dim campos As ServicioNotaCredito.CampoValor = New ServicioNotaCredito.CampoValor
										campos.Descripcion = consecutivo_columnas.ToString
										campos.Valor = row.Item(j)
										salud.CamposSector.Add(campos)
										consecutivo_columnas += 1
									Next

								Next row
								'                   

								ObjetoNotasCredito.SectorSalud = salud

							End If

						End If

						Try
							ListaNotasCredito.Add(ObjetoNotasCredito)
							'valida que el paquete por enviar no sea mayor a 100 si lo es hace envio de paquetes por esa cantidad
							If DtFacturaE.Rows.Count > CantidadEnvioDoc Then
								If LotePeticion = CantidadEnvioDoc Then
									'Tipo Nota Crédito
									RespuestaNotasCredito = HGInetFeAPI.Ctl_NotaCredito.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNotasCredito)
									ObjetorespuestaDoc = RespuestaNotasCredito
									ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
									LotePeticion = 0
									ListaNotasCredito = New List(Of ServicioNotaCredito.NotaCredito)()
								ElseIf i = DtFacturaE.Rows.Count - 1 Then
									'Tipo Nota Crédito
									RespuestaNotasCredito = HGInetFeAPI.Ctl_NotaCredito.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNotasCredito)
									ObjetorespuestaDoc = RespuestaNotasCredito
									ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
								End If
							ElseIf i = DtFacturaE.Rows.Count - 1 Then
								'Tipo Nota Crédito
								RespuestaNotasCredito = HGInetFeAPI.Ctl_NotaCredito.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNotasCredito)
								ObjetorespuestaDoc = RespuestaNotasCredito
								ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
							End If
						Catch ex As Exception

							If RespuestaNotasCredito.Count = 0 Then

								For Each item As ServicioNotaCredito.NotaCredito In ListaNotasCredito

									Dim respuesta As ServicioNotaCredito.DocumentoRespuesta = New ServicioNotaCredito.DocumentoRespuesta
									respuesta.Documento = item.Documento
									respuesta.CodigoRegistro = item.CodigoRegistro
									respuesta.IdProceso = 94
									respuesta.IdEstado = 0
									respuesta.Error = New ServicioNotaCredito.Error()
									respuesta.Error.Mensaje = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo"

									RespuestaNotasCredito.Add(respuesta)

								Next
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("No se pudo enviar documento. Proceso envio " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
							End If

							ObjetorespuestaDoc = RespuestaDocumento
							ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion)
							Throw New ApplicationException(ex.Message)


						End Try



					ElseIf TransaccionG.IntTipoDocumentoElectronico = 2 Then
						'Tipo Nota Débito
						Dim tipo_doc As Integer = TransaccionG.IntTipoDocumentoElectronico

						Dim ObjetoNotasDebito As ServicioNotaDebito.NotaDebito = New ServicioNotaDebito.NotaDebito()
						ObjetoNotasDebito.IdentificacionIntegrador = "811021438"

						ObjetoNotasDebito.DataKey = getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
						ObjetoNotasDebito.CodigoRegistro = DtFacturaE.Rows(i)("IdSeguridad").ToString()
						ObjetoNotasDebito.Documento = DtFacturaE.Rows(i)("Documento")
						ObjetoNotasDebito.DocumentoRef = DocumentoG.IntDocRef
						ObjetoNotasDebito.NumeroResolucion = TransaccionG.StrNumResolucion
						ObjetoNotasDebito.Cufe = DocumentoG.StrFacturaECufe
						ObjetoNotasDebito.CufeFactura = Cl_FuncionesBD.GetDocumentoCampoString(DocumentoG.IntTranAux.ToString(), DocumentoG.IntDocRef, "StrFacturaECufe", obj_variables_globales)
						ObjetoNotasDebito.FechaFactura = Cl_FuncionesBD.GetDocumentoCampoFecha(DocumentoG.IntTranAux.ToString(), DocumentoG.IntDocRef, "DatFecha", obj_variables_globales)
						ObjetoNotasDebito.Nota = DocumentoG.StrObservaciones
						ObjetoNotasDebito.Moneda = Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoG.StrMoneda, "StrCodigoMonedaIso", obj_variables_globales)
						ObjetoNotasDebito.Prefijo = TransaccionG.StrPrefijo

						If TerceroAdquiriente.IntSms = 1 Then
							TerceroAdquiriente.StrTelefono = TerceroAdquiriente.StrCelular
							ObjetoNotasDebito.EnvioSms = TerceroAdquiriente.IntSms
						End If

						If (ObjetoNotasDebito.Moneda = "" Or String.IsNullOrEmpty(ObjetoNotasDebito.Moneda)) Then
							Throw New ApplicationException(String.Format("La moneda con codigo {0} no tiene parametrización ISO necesaria para Factura Electrónica", DocumentoG.StrMoneda))
						Else
							If (ObjetoNotasDebito.Moneda <> "COP") Then
								If (Cl_FuncionesBD.GetMonedaCambio(DocumentoG.StrMoneda, DocumentoG.DatFecha, True, True, obj_variables_globales) = 1) Then
									Throw New ApplicationException(String.Format("No se encontró la tasa de cambio para la moneda {0} seleccionada", ObjetoNotasDebito.Moneda))
								Else
									ObjetoNotasDebito.Trm = New ServicioNotaDebito.TasaCambio()
									ObjetoNotasDebito.Trm.Moneda = "COP"
									ObjetoNotasDebito.Trm.FechaTrm = DocumentoG.DatFecha
									ObjetoNotasDebito.Trm.Valor = Decimal.Round(Cl_FuncionesBD.GetMonedaCambio(DocumentoG.StrMoneda, DocumentoG.DatFecha, True, True, obj_variables_globales), TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)

								End If
							End If
						End If

						Dim Tercero As Object = DatosTercero(TerceroObligado, tipo_doc, obj_variables_globales)
						If Tercero.Identificacion <> "" Then
							ObjetoNotasDebito.DatosObligado = Tercero
						Else
							Return False
							Exit Function
						End If

						Dim Tercero1 As Object = DatosTercero(TerceroAdquiriente, tipo_doc, obj_variables_globales)
						If Tercero.Identificacion <> "" Then
							ObjetoNotasDebito.DatosAdquiriente = Tercero1
						Else
							Return False
							Exit Function
						End If

						ObjetoNotasDebito.Valor = Decimal.Round(DocumentoG.IntValor, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.ValorSubtotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)

						'Se debe Validar la version del Facturador y las opciones de la Transaccion
						If (DatosEmpresa.VersionDian = 1) Then
							ObjetoNotasDebito.ValorDescuento = Decimal.Round(DocumentoG.IntDDescuento, TransaccionG.IntDecimalesTotales)
							ObjetoNotasDebito.Concepto = "3"
							ObjetoNotasDebito.Fecha = DocumentoG.DatFecha
						Else
							'Determinar la opcion que tiene y los valores que debe llenar
							If TransaccionG.IntValParametro1 = 1 Or TransaccionG.IntAplicaValParametro2 = 1 Or TransaccionG.IntAplicaValParametro3 = 1 Or TransaccionG.IntAplicaValParametro4 = 1 Or DocumentoG.IntIntereses > 0 Or DocumentoG.IntFletes > 0 Then
								Parametros(ObjetoNotasDebito, tipo_doc, DocumentoG)
							End If
							ObjetoNotasDebito.Concepto = DocumentoG.IntConceptoNotasDian.ToString
							Dim hora As DateTime = DocumentoG.DatFechaGra
							Dim fecha_doc As DateTime = New DateTime(DocumentoG.DatFecha.Year, DocumentoG.DatFecha.Month, DocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second)
							ObjetoNotasDebito.Fecha = fecha_doc
						End If

						ObjetoNotasDebito.ValorIva = Decimal.Round(DocumentoG.IntIva, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.ValorReteIva = Decimal.Round(DocumentoG.IntRetIva, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.ValorImpuestoConsumo = Decimal.Round(DocumentoG.IntVrImpuesto1, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.ValorReteFuente = Decimal.Round(DocumentoG.IntRetFte, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.ValorReteIca = Decimal.Round(DocumentoG.IntRetIca, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.Total = Decimal.Round(DocumentoG.IntTotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.Neto = Decimal.Round(DocumentoG.IntNeto, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						ObjetoNotasDebito.VersionAplicativo = Cl_Funciones.VersionApl(My.Application.Info, 2)

						'valida si llena Documentos Referencia
						If (TransaccionG.IntDocRefDian <> 5) Or (TransaccionG.InDespatchReference <> 5) Or (TransaccionG.IntReceiptDocument <> 5) Or (TransaccionG.IntAdditionalReference <> 5) Then

							Try
								GenerarDocumentoRef(ObjetoNotasDebito, tipo_doc, DocumentoG, TransaccionG)
							Catch ex As Exception
								Return False
								Exit Function
							End Try

						End If

						Dim formatoND As ServicioNotaDebito.Formato = New ServicioNotaDebito.Formato()
						formatoND.Codigo = -1
						formatoND.ArchivoPdf = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(DtFacturaE.Rows(i)("RutaPDF")))
						ObjetoNotasDebito.DocumentoFormato = formatoND

						'Determina el calculo de los impuestos
						Dim excluido As Boolean = False
						If (ObjetoNotasDebito.DatosObligado.Responsabilidades.Exists(Function(resp) (resp = "O-16") = True)) Then
							excluido = True
						End If
						Dim excento As Boolean = False
						If (TerceroAdquiriente.IntRegimen.Equals(3)) Or (ObjetoNotasDebito.DatosObligado.Responsabilidades.Exists(Function(resp) (resp = "O-19") = True)) Then
							excento = True
						End If
						Dim CalculoIva As Integer

						If excento = True Then
							CalculoIva = 1
						End If

						If excluido = True Then
							CalculoIva = 2
						End If

						Dim ListaDetalleDoc As Object = LlenarListaDetalleDoc(DocumentoG, CalculoIva, TransaccionG, tipo_doc, False, obj_variables_globales)
						ObjetoNotasDebito.DocumentoDetalles = ListaDetalleDoc
						'Se agrega validacion por si es AIU en el detalle se actualiza el subtotal
						If (ObjetoNotasDebito.ValorSubtotal <> Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)) Then
							ObjetoNotasDebito.ValorSubtotal = Decimal.Round(DocumentoG.IntSubtotal, TransaccionG.IntDecimalesTotales, MidpointRounding.AwayFromZero)
						End If


						If TransaccionG.IntExtensionDIAN > 0 Then
							'obtiene la información del Documento
							Dim Extension As DataTable = Cl_FuncionesBD.GetTabla("TblExtensionesDian", DtFacturaE.Rows(i)("Transaccion"), DtFacturaE.Rows(i)("Documento"), obj_variables_globales)


							'Proceso para la Extension de Salud
							If (Extension.Rows().Count > 0) Then
								Dim salud As ServicioNotaDebito.Salud = New ServicioNotaDebito.Salud()

								salud.CamposSector = New List(Of ServicioNotaDebito.CampoValor)

								For Each row As DataRow In Extension.Rows

									Dim consecutivo_columnas As Integer = 1
									Dim j As Integer

									For j = 4 To row.ItemArray.Length - 1

										Dim campos As ServicioNotaDebito.CampoValor = New ServicioNotaDebito.CampoValor
										campos.Descripcion = consecutivo_columnas.ToString
										campos.Valor = row.Item(j)
										salud.CamposSector.Add(campos)
										consecutivo_columnas += 1
									Next

								Next row
								'                   

								ObjetoNotasDebito.SectorSalud = salud

							End If

						End If

						ListaNotasDebito.Add(ObjetoNotasDebito)

						Try

							'valida que el paquete por enviar no sea mayor a 100 si lo es hace envio de paquetes por esa cantidad
							If DtFacturaE.Rows.Count > CantidadEnvioDoc Then
								If LotePeticion = CantidadEnvioDoc Then
									'Tipo Nota Débito
									RespuestaNotasDebito = HGInetFeAPI.Ctl_NotaDebito.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNotasDebito)
									ObjetorespuestaDoc = RespuestaNotasDebito
									ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
									LotePeticion = 0
									ListaNotasDebito = New List(Of ServicioNotaDebito.NotaDebito)()
								ElseIf i = DtFacturaE.Rows.Count - 1 Then
									'Tipo Nota Débito
									RespuestaNotasDebito = HGInetFeAPI.Ctl_NotaDebito.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNotasDebito)
									ObjetorespuestaDoc = RespuestaNotasDebito
									ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
								End If
							ElseIf i = DtFacturaE.Rows.Count - 1 Then
								'Tipo Nota Débito
								RespuestaNotasDebito = HGInetFeAPI.Ctl_NotaDebito.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNotasDebito)
								ObjetorespuestaDoc = RespuestaNotasDebito
								ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
							End If

						Catch ex As Exception

							If RespuestaNotasDebito.Count = 0 Then

								For Each item As ServicioNotaDebito.NotaDebito In ListaNotasDebito

									Dim respuesta As ServicioNotaDebito.DocumentoRespuesta = New ServicioNotaDebito.DocumentoRespuesta
									respuesta.Documento = item.Documento
									respuesta.CodigoRegistro = item.CodigoRegistro
									respuesta.IdProceso = 94
									respuesta.IdEstado = 0
									respuesta.Error = New [Error]()
									respuesta.Error.Mensaje = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo"

									RespuestaNotasDebito.Add(respuesta)

								Next

							End If

							ObjetorespuestaDoc = RespuestaDocumento
							ActualizarFacturaE(ObjetorespuestaDoc, PstrTransaccion, False, obj_variables_globales)
							Throw New ApplicationException(ex.Message)

						End Try


					End If
					'End If
				End If

			Next
			Return True
		Catch ex As Exception
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("error en proceso de envio. Proceso Envio " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
			End If

			Throw New ApplicationException(ex.Message)
			Return False

		End Try
	End Function
	''' <summary>
	''' Encripta el serial de la empresa en SHA1
	''' </summary>
	''' <param name="strSerial">Serial de la empresa</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function getSHA1Hash(ByVal strSerial As String) As String

		Dim sha1Obj As New Security.Cryptography.SHA1CryptoServiceProvider
		Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strSerial)

		bytesToHash = sha1Obj.ComputeHash(bytesToHash)

		Dim strResult As String = ""

		For Each b As Byte In bytesToHash
			strResult += b.ToString("x2")
		Next

		Return strResult

	End Function
#Region "Datos Tercero"


	''' <summary>
	''' Obtiene los datos del Obigado y/o del  adquiriente para el envio a Factura Electronica
	''' </summary>
	''' <param name="TerceroG">TblTerceros</param>
	''' <param name="TipoDoc">Tipo Documento: 1-Factura, 2-Nota Debito, 3-Nota Credito</param>
	''' <returns>Objeto dinamico con la informacion del tercero</returns>
	''' <remarks></remarks>
	Public Shared Function DatosTercero(ByVal TerceroG As TblTerceros, ByVal TipoDoc As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object

		Dim Tercero As Object

		If TipoDoc = 1 Then
			Tercero = New ServicioFactura.Tercero()
		ElseIf TipoDoc = 2 Then
			Tercero = New ServicioNotaDebito.Tercero()
		Else
			Tercero = New ServicioNotaCredito.Tercero()
		End If


		Try
			If (TerceroG.StrTipoId = "CC" Or TerceroG.StrTipoId = "NI") Then
				'valida que la identificacion no contenga caracteres especiales
				If (LibreriaGlobalHGInet.Formato.Texto.ValidarExpresion(7, TerceroG.StrIdTercero) = False) Then
					Dim mensaje_error As String = (String.Format("La identificación {0} no esta bien formado", TerceroG.StrIdTercero))
					Throw New ApplicationException(mensaje_error)
					Tercero.Identificacion = String.Empty
					Return Tercero
				End If

				'valida que no contenga 0 al inicio
				If (LibreriaGlobalHGInet.Formato.Texto.ValidarExpresion(6, TerceroG.StrIdTercero) = False) Then
					Dim mensaje_error As String = (String.Format("La identificacion {0} no esta bien formado", TerceroG.StrIdTercero))
					Throw New ApplicationException(mensaje_error)
					Tercero.Identificacion = String.Empty
					Return Tercero
				End If

				If (TerceroG.StrTipoId <> "PA") Then
					Dim numero_doc As Match = Regex.Match(TerceroG.StrIdTercero, "\d+")
					Tercero.Identificacion = numero_doc.Value
				Else
					Tercero.Identificacion = TerceroG.StrIdTercero
				End If

			Else
				Tercero.Identificacion = TerceroG.StrIdTercero
			End If


			Tercero.IdentificacionDv = TerceroG.IntDv
			Tercero.TipoIdentificacion = Cl_FuncionesBD.GetTipoDoc(TerceroG.StrTipoId)
			'Tipo de persona en el ERP 1=Natura 2=Jurido
			If TerceroG.IntTipoPersona = 1 Then
				'Tipo de persona en Fecturaciòn E 1=Jurido 2=Natura
				Tercero.TipoPersona = 2
			Else
				Tercero.TipoPersona = 1
			End If

			'Regimen de IVA para V1: 0 - Simplificado, 2 - Comun
			If TerceroG.IntRegimen = 2 Or TerceroG.IntRegimen = 4 Then
				Tercero.Regimen = 2
				Tercero.CodigoTributo = "01"
			ElseIf TerceroG.IntRegimen = 7 Then '51 - Agente retención impoconsumo de bienes inmuebles equivale en tributo a Impuesto Nacional al Consumo en V2
				Tercero.Regimen = 0
				Tercero.CodigoTributo = "04"
			Else
				Tercero.Regimen = 0
				Tercero.CodigoTributo = "ZZ"
			End If

			Tercero.NombreComercial = TerceroG.StrNombreComercial

			'Regimen Fiscal: 04 - Regimen Simple, 05 - Regimen Ordinario
			Tercero.RegimenFiscal = TerceroG.IntRegimenFiscal.ToString()

			'Responsabilidades
			Dim ListaResponsabilidades As List(Of String) = New List(Of String)
			Dim RegimenIVA As DataTable = Cl_FuncionesBD.GetTabla("TblRegimenTrib", TerceroG.IntRegimen, 0, obj_variables_globales)
			Dim CodRegimenIVA As String = String.Format("{0}{1}", "O-", RegimenIVA.Rows(0)("StrCodigoDian"))
			ListaResponsabilidades.Add(CodRegimenIVA)
			If TerceroG.IntResp07 = 1 Then
				ListaResponsabilidades.Add("O-07")
				If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
					Tercero.CodigoTributo = "06"
				End If
			End If
			If TerceroG.IntResp09 = 1 Then
				ListaResponsabilidades.Add("O-09")
				If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
					Tercero.CodigoTributo = "05"
				End If
			End If
			If TerceroG.IntGranContribuyente = 1 Then
				ListaResponsabilidades.Add("O-13")
			End If
			If TerceroG.IntAutoRetenedor = 1 Then
				ListaResponsabilidades.Add("O-15")
			End If

			'Tributos
			Dim TributoTercero As DataTable = Cl_FuncionesBD.GetTabla("TblResponsabilidadesTerceros", TerceroG.StrIdTercero, 0, obj_variables_globales)
			Dim Tributo As String
			Dim i As Integer
			For i = 0 To TributoTercero.Rows.Count - 1
				Tributo = TributoTercero.Rows(i)("StrResponsabilidad")
				ListaResponsabilidades.Add(String.Format("{0}{1}", "O-", Tributo))
				'Se valida si no se lleno la propiedad tributo para que lo hago segun las responsabilidades
				If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
					Select Case Tributo
						Case "07"
							Tercero.CodigoTributo = "06"
						Case "08"
							Tercero.CodigoTributo = "21"
						Case "09"
							Tercero.CodigoTributo = "05"
						Case "33"
							Tercero.CodigoTributo = "04"
						Case "46"
							Tercero.CodigoTributo = "01"
					End Select
				End If
			Next i
			Tercero.Responsabilidades = ListaResponsabilidades
			'Si ninguna de las opciones llenan la propiedad se pone IVA por Defecto.
			If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
				Tercero.CodigoTributo = "01"
			End If

			'obtiene la información de la cuidad
			Dim Ciudad As DataTable = Cl_FuncionesBD.GetTabla("TblCiudades", TerceroG.StrCiudad, 0, obj_variables_globales)
			'convierte el DataTable al objeto
			Dim CiudadG As TblCiudades = Ciudad.DataTableToList(Of TblCiudades)().FirstOrDefault()

			If (CiudadG.StrCodigoPaisIso.Equals("CO")) Then
				Tercero.CodigoDepartamento = CiudadG.StrDepartamento
				Tercero.Departamento = Cl_FuncionesBD.GetCampoTablaString("Tbldepartamento", "strDescripcion", " where stridCodigo = " & CiudadG.StrDepartamento, obj_variables_globales)
				Tercero.CodigoCiudad = CiudadG.StrDivipola
				Tercero.Ciudad = Cl_FuncionesBD.GetCampoTablaString("TblDivipola", "strDescripcion", " where stridCodigo = " & CiudadG.StrDivipola, obj_variables_globales)
			Else
				Tercero.CodigoDepartamento = String.Empty
				Tercero.Departamento = String.Empty
				Tercero.CodigoCiudad = String.Empty
				Tercero.Ciudad = CiudadG.StrDescripcion
			End If


			Tercero.CodigoPostal = TerceroG.StrCodPostal
			Tercero.Direccion = TerceroG.StrDireccion
			Tercero.Telefono = TerceroG.StrTelefono
			Tercero.Email = TerceroG.StrMailFE
			Tercero.PaginaWeb = TerceroG.StrWeb
			Tercero.CodigoPais = CiudadG.StrCodigoPaisIso
			Tercero.RazonSocial = TerceroG.StrNombre
			Tercero.PrimerApellido = TerceroG.StrApellido1
			Tercero.SegundoApellido = TerceroG.StrApellido2
			Tercero.PrimerNombre = TerceroG.StrNombre1
			Tercero.SegundoNombre = TerceroG.StrNombre2

			If (TerceroG.StrActividadEco <> "0" And TerceroG.StrActividadEco <> "01") Then
				Tercero.ActividadEconomica = TerceroG.StrActividadEco
			End If

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Información del tercero {0} presenta inconsistencia. {1}", TerceroG.StrIdTercero, ex.Message)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
			End If

			Throw New ApplicationException(mensaje_error, ex.InnerException)

		End Try

		Return Tercero

	End Function
	''' <summary>
	''' Nit del tercero
	''' </summary>
	''' <param name="PTercero"></param>
	''' <returns></returns>
	Public Shared Function ObternerDatosTblTerceros(ByVal PTercero As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As TblTerceros

		'obtiene la información del Tercero
		Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", PTercero, 0, obj_variables_globales)
		Dim TerceroG As TblTerceros = Nothing
		If TTercero.Rows.Count > 0 Then
			'convierte el DataTable al objeto
			TerceroG = TTercero.DataTableToList(Of TblTerceros)().FirstOrDefault()
			Return TerceroG
		Else
			Cl_FuncionesForms.MensajeCriticoOk("El tercero " & PTercero & " No se encuentra creado en el sistema")

			Return TerceroG
		End If
	End Function
#End Region

#Region "Detalle Documento"

	''' <summary>
	''' Llena la lista de detalle del documento
	''' </summary>
	''' <param name="DocumentoG">Tbl del documento que se esta enviando</param>
	''' <param name="CalculoIVA">Opcion del Calculo de IVA en el Detalle: 0 - IVA, 1 - Excento, 2 - Excluido</param>
	''' <param name="TransaccionG">Tbl de la Transaccion en la que se hizo el documento</param>
	''' <param name="TipoDoc">Tipo del documento a Enviar: 1 - Factura, 2 - Nota Debito, 3 - Nota Credito</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function LlenarListaDetalleDoc(ByRef DocumentoG As TblDocumentos, ByVal CalculoIVA As Integer, ByVal TransaccionG As TblTransacciones, ByVal TipoDoc As Integer, Optional ByRef Transporte As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object
		Dim strsql As String
		Dim dt As DataTable = New DataTable()
		Dim SqlFacturacionE As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		If Not IsNothing(obj_variables_globales) Then
			SqlFacturacionE.CerrarConexionSQL()
			SqlFacturacionE = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim ListaDetalleDoc As Object
		Dim intManejaInteres As Byte
		Dim BolAgrupadetalle As Boolean
		Dim CamposAdicionales As Boolean
		Dim IvaTercero As Integer = CalculoIVA

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim DecimalesCantidad As Byte = Cl_VariablesGlobales.DecimalesCantidad
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			DecimalesCantidad = obj_variables_globales.DecimalesCantidad
		End If


		If TipoDoc = 1 Then
			ListaDetalleDoc = New List(Of ServicioFactura.DocumentoDetalle)
		ElseIf TipoDoc = 2 Then
			ListaDetalleDoc = New List(Of ServicioNotaDebito.DocumentoDetalle)
		Else
			ListaDetalleDoc = New List(Of ServicioNotaCredito.DocumentoDetalle)
		End If
		'se consulta para saber el manejo del interes
		Cl_FuncionesBD.GetParInteres(DocumentoG.IntTransaccion, intManejaInteres, 0, obj_variables_globales)
		Dim i As Integer = 0
		Try
			'valida si agrupa el detalle
			If Cl_FuncionesBD.GetTransaccionCampoByte(DocumentoG.IntTransaccion, "IntAgrupaDetalle", obj_variables_globales) = 0 Then

				strsql = "SELECT  ROW_NUMBER() OVER(ORDER BY strproducto DESC) AS Codigo," & vbCrLf
				strsql += "TblDetalleDocumentos.StrProducto AS ProductoCodigo," & vbCrLf
				strsql += "TblProductos.StrDescripcion AS ProductoNombre," & vbCrLf
				strsql += "TblProductos.Strauxiliar AS CodigoEAN," & vbCrLf
				strsql += "TblProductos.IntAIU AS AIU," & vbCrLf
				strsql += "TblProductos.StrProductoPpal AS ProductoPpal," & vbCrLf
				strsql += "TblProductos.IntPeso AS Peso," & vbCrLf
				strsql += "TblUnidades.StrCodigoDIAN AS UndDian," & vbCrLf
				strsql += "TblDetalleDocumentos.StrDescripcion1 AS ProductoDescripcion," & vbCrLf
				If TransaccionG.IntValidaCantidadFactor = 1 Then
					'se valida si el factor en el documento es cero para que tome  la cantidad
					strsql += "case When  TblDetalleDocumentos.IntFactor = 0 Then TblDetalleDocumentos.IntCantidadDoc else TblDetalleDocumentos.IntFactor End  AS Cantidad, " & vbCrLf
					If TransaccionG.IntGratis = 0 Then
						strsql += "Case When TblDetalleDocumentos.IntFactor <> 0 then  TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntFactor
                                     when TblDetalleDocumentos.IntCantidadDoc = 0 then 0 else TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntCantidadDoc  end AS ValorUnitario,  " & vbCrLf
					Else
						strsql += "Case When TblDetalleDocumentos.IntFactor <> 0 then  TblDetalleDocumentos.IntVlrBaseImpto / TblDetalleDocumentos.IntFactor
                                     when TblDetalleDocumentos.IntCantidadDoc = 0 then 0 else TblDetalleDocumentos.IntVlrBaseImpto / TblDetalleDocumentos.IntCantidadDoc  end AS ValorUnitario,  " & vbCrLf
					End If
				Else
					strsql += "TblDetalleDocumentos.IntCantidadDoc AS Cantidad, " & vbCrLf
					If TransaccionG.IntGratis = 0 Then
						strsql += "Case When TblDetalleDocumentos.IntCantidadDoc=0 then 0 else TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntCantidadDoc end AS ValorUnitario, " & vbCrLf
					Else
						strsql += "Case When TblDetalleDocumentos.IntCantidadDoc=0 then 0 else (Case When TblDetalleDocumentos.IntGratis=0 then TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntCantidadDoc
									else TblDetalleDocumentos.IntVlrBaseImpto / TblDetalleDocumentos.IntCantidadDoc end) end AS ValorUnitario, " & vbCrLf
					End If

				End If

				If TransaccionG.IntLote = 1 Then
					strsql += "TblDetalleDocumentos.StrLote AS Lote," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntManSerie = 1 And TransaccionG.IntIncrementaSerie = 0 Then
					strsql += "TblDetalleDocumentos.StrSerie AS Serie," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntManSerie1 = 1 Then
					strsql += "TblDetalleDocumentos.StrSerie1 AS Serie1," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntManSerie2 = 1 Then
					strsql += "TblDetalleDocumentos.StrSerie2 AS Serie2," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntManSerie3 = 1 Then
					strsql += "TblDetalleDocumentos.StrSerie3 AS Serie3," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntGratis = 1 Then
					strsql += "TblDetalleDocumentos.IntGratis As Gratis," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntColor = 1 Then
					strsql += "TblDetalleDocumentos.StrColor As Color," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntTalla = 1 Then
					strsql += "TblDetalleDocumentos.StrTalla As Talla," & vbCrLf
					CamposAdicionales = True
				End If

				If TransaccionG.IntExtensionDIAN = 2 Then
					strsql += "TblDetalleDocumentos.IntRegistroTransporte As Remesa," & vbCrLf
					CamposAdicionales = True
				End If

				strsql += "TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento AS ValorSubTotal," & vbCrLf
				strsql += "(select TblImpuesto1.intValor  from TblProductos i inner join TblImpuesto1 ON i.IntImpuesto1 = TblImpuesto1.IntIdCodigo where StrIdProducto = TblProductos.StrIdProducto) * 100 AS ImpconsumoPorcentaje," & vbCrLf
				strsql += "TblDetalleDocumentos.IntVrImpuesto1 AS ValorImpuestoConsumo,  " & vbCrLf
				strsql += "(select TblImpuesto1.intValor  from TblProductos i inner join TblImpuesto1 ON i.IntImpuesto2 = TblImpuesto1.IntIdCodigo where StrIdProducto = TblProductos.StrIdProducto) * 100 AS Impconsumo2Porcentaje," & vbCrLf
				strsql += "TblDetalleDocumentos.IntVrImpuesto2 AS ValorImpuestoConsumo2,  " & vbCrLf
				strsql += "case when tblterceros.IntContratoEstabilidad = 0 then  TblIvas.intValor * 100 else  TblIvas.intValor2 * 100 end AS IvaPorcentaje, " & vbCrLf
				strsql += "TblDetalleDocumentos.IntValorIva AS IvaValor, " & vbCrLf
				If TransaccionG.IntGratis = 0 Then
					strsql += "Case When TblDetalleDocumentos.IntReteFte=0 then 0 else ROUND(TblDetalleDocumentos.IntReteFte / (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento), 6) * 100 end AS ReteFuentePorcentaje, " & vbCrLf
				Else
					strsql += "Case When TblDetalleDocumentos.IntReteFte=0 then 0 else (Case When TblDetalleDocumentos.IntGratis=0 then ROUND(TblDetalleDocumentos.IntReteFte / (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento), 3) * 100 
								else ROUND(TblDetalleDocumentos.IntReteFte / (TblDetalleDocumentos.IntVlrBaseImpto - TblDetalleDocumentos.IntValorDescuento), 3) * 100 end) 
								end AS ReteFuentePorcentaje," & vbCrLf
				End If
				strsql += "TblDetalleDocumentos.IntReteFte as ReteFuenteValor, " & vbCrLf
				strsql += "TblDetalleDocumentos.IntPorDescuento * 100 as DescuentoPorcentaje, " & vbCrLf
				strsql += "TblDetalleDocumentos.IntValorDescuento As DescuentoValor, " & vbCrLf
				strsql += "TblDetalleDocumentos.IntVlrBaseImpto As VlrBaseImpto, " & vbCrLf
				strsql += "TblDetalleDocumentos.StrTercero As TerceroDet ," & vbCrLf
				strsql += "TblDetalleDocumentos.IntBienCubierto As BienCubierto " & vbCrLf

				strsql += "FROM   TblDetalleDocumentos" & vbCrLf
				strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
				strsql += "INNER JOIN  TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
				strsql += "INNER JOIN  TblUnidades ON TblProductos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
				strsql += "INNER JOIN  Tblterceros On TblTerceros.StrIdTercero =  '" & DocumentoG.StrTercero & "'" & vbCrLf

				strsql += "Where TblDetalleDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
				strsql += "And (TblDetalleDocumentos.IntTransaccion = '" & DocumentoG.IntTransaccion & "')" & vbCrLf
				strsql += " AND (TblDetalleDocumentos.IntDocumento = " & DocumentoG.IntDocumento & ")" & vbCrLf
				'si es 1 es porque no va a sumar en el detalle el interés y se excluye
				If intManejaInteres = 1 Then
					strsql += "And TblProductos.StrTipo <> '2'" & vbCrLf
				End If
				'si es ph valida que no se tenga el porducto marcado como incentivo y se excluye
				If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
					strsql += "And TblProductos.IntIncentivo =0" & vbCrLf
				End If
			Else
				BolAgrupadetalle = True
				strsql = "SELECT ROW_NUMBER() OVER(ORDER BY TblProductos.StrProductoPpal DESC) AS Codigo, " & vbCrLf
				strsql += "TblProductos.StrProductoPpal AS ProductoCodigo," & vbCrLf
				strsql += "Min(TblProductos.Strauxiliar) AS CodigoEAN," & vbCrLf
				strsql += "Min(TblUnidades.StrCodigoDIAN) AS UndDian," & vbCrLf
				strsql += "Min(TblProductos.IntAIU) AS AIU," & vbCrLf
				strsql += "Min(TblProductos.IntPeso) AS Peso," & vbCrLf
				strsql += "(select a.StrDescripcion from TblProductos a" & vbCrLf
				strsql += "where StrIdProducto = StrProductoPpal" & vbCrLf
				strsql += "and  StrProductoPpal = TblProductos.StrProductoPpal) ProductoNombre," & vbCrLf
				strsql += "Case When min(TblDetalleDocumentos.StrProducto)<>min(TblProductos.StrProductoPpal) then null else min(TblDetalleDocumentos.StrDescripcion1)  end AS ProductoDescripcion," & vbCrLf
				strsql += "sum(TblDetalleDocumentos.IntCantidadDoc) AS Cantidad, " & vbCrLf
				strsql += "Case When sum(TblDetalleDocumentos.IntCantidadDoc)=0 then 0 else sum(TblDetalleDocumentos.IntValorTotal) / Round(sum(TblDetalleDocumentos.IntCantidadDoc), " & DecimalesCantidad & ") end AS ValorUnitario, " & vbCrLf
				strsql += "Round(Round(sum(TblDetalleDocumentos.IntValorTotal) / sum(TblDetalleDocumentos.IntCantidadDoc),2) * sum(TblDetalleDocumentos.IntCantidadDoc) - sum(TblDetalleDocumentos.IntValorDescuento),2) AS ValorSubTotal," & vbCrLf
				strsql += "(select TblImpuesto1.intValor from TblProductos i inner join TblImpuesto1 ON i.IntImpuesto1 = TblImpuesto1.IntIdCodigo where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) * 100 AS ImpconsumoPorcentaje," & vbCrLf
				strsql += "sum(TblDetalleDocumentos.IntVrImpuesto1) AS ValorImpuestoConsumo," & vbCrLf
				strsql += "(select TblImpuesto1.intValor from TblProductos i inner join TblImpuesto1 ON i.IntImpuesto2 = TblImpuesto1.IntIdCodigo where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) * 100 AS Impconsumo2Porcentaje," & vbCrLf
				strsql += "sum(TblDetalleDocumentos.IntVrImpuesto2) AS ValorImpuestoConsumo2," & vbCrLf
				strsql += "(select TblIvas.intValor from TblProductos a inner join TblIvas ON a.IntIva = TblIvas.IntIdIva  where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) * 100 AS IvaPorcentaje," & vbCrLf
				strsql += "sum(TblDetalleDocumentos.IntValorIva) AS IvaValor," & vbCrLf
				strsql += "Case When sum(TblDetalleDocumentos.IntReteFte)=0 then 0 else ROUND(sum(TblDetalleDocumentos.IntReteFte) / (sum(TblDetalleDocumentos.IntValorTotal) - sum(TblDetalleDocumentos.IntValorDescuento)), 4) * 100 end AS ReteFuentePorcentaje," & vbCrLf
				strsql += "sum(TblDetalleDocumentos.IntReteFte) as ReteFuenteValor," & vbCrLf
				strsql += "case when sum(TblDetalleDocumentos.IntValorDescuento) = 0 then 0 else (sum(TblDetalleDocumentos.IntValorDescuento) / sum(TblDetalleDocumentos.IntValorTotal)) * 100 end as DescuentoPorcentaje, " & vbCrLf
				strsql += "sum(TblDetalleDocumentos.IntValorDescuento) As DescuentoValor, " & vbCrLf
				strsql += "Min(TblDetalleDocumentos.StrTercero) As TerceroDet , " & vbCrLf
				strsql += "Min(TblDetalleDocumentos.IntBienCubierto) As  BienCubierto " & vbCrLf

				strsql += "FROM   TblDetalleDocumentos" & vbCrLf
				strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				strsql += "INNER JOIN  TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
				strsql += "INNER JOIN TblImpuesto1 ON TblProductos.IntImpuesto1 = TblImpuesto1.IntIdCodigo" & vbCrLf
				strsql += "INNER JOIN  TblUnidades ON TblProductos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf

				strsql += "Where TblDetalleDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf
				strsql += "And (TblDetalleDocumentos.IntTransaccion = '" & DocumentoG.IntTransaccion & "')" & vbCrLf
				strsql += " AND (TblDetalleDocumentos.IntDocumento = " & DocumentoG.IntDocumento & ")" & vbCrLf
				'si es 1 es porque no va a sumar en el detalle el interés y se excluye
				If intManejaInteres = 1 Then
					strsql += "And TblProductos.StrTipo <> '2'" & vbCrLf
				End If
				'si es ph valida que no se tenga el porducto marcado como incentivo y se excluye
				If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
					strsql += "And TblProductos.IntIncentivo =0" & vbCrLf
				End If
				strsql += "Group by TblProductos.StrProductoPpal" & vbCrLf

			End If

			dt = SqlFacturacionE.SelectSqlDataSet(strsql, "TB1", True, obj_variables_globales).Tables("TB1")
			Dim Detalledoc As Object
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("Se consulta el detalle del documento"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If
			If dt.Rows.Count = 0 Then
				Throw New ApplicationException("No se encontro items en el detalle")
			End If

			For i = 0 To dt.Rows.Count - 1


				If TipoDoc = 1 Then
					Detalledoc = New ServicioFactura.DocumentoDetalle()
				ElseIf TipoDoc = 2 Then
					Detalledoc = New ServicioNotaDebito.DocumentoDetalle()
				Else
					Detalledoc = New ServicioNotaCredito.DocumentoDetalle()
				End If

				Detalledoc.Codigo = dt.Rows(i)("Codigo")
				Detalledoc.ProductoCodigo = dt.Rows(i)("ProductoCodigo")
				Detalledoc.ProductoNombre = dt.Rows(i)("ProductoNombre")
				'validacion para manejo de dia sin IVA
				Try
					If dt.Rows(i)("BienCubierto") = 1 Then
						Detalledoc.ProductoDescripcion = "Bienes Cubiertos"
					Else
						Try
							Detalledoc.ProductoDescripcion = dt.Rows(i)("ProductoDescripcion")
						Catch ex As Exception
							Detalledoc.ProductoDescripcion = ""
						End Try
					End If

				Catch ex As Exception
					Detalledoc.ProductoDescripcion = ""
				End Try


				If DatosEmpresa.VersionDian = 2 Then
					Try
						Detalledoc.UnidadCodigo = dt.Rows(i)("UndDian")
					Catch ex As Exception
						Detalledoc.UnidadCodigo = ""
					End Try

				End If

				Detalledoc.Cantidad = Decimal.Round(dt.Rows(i)("Cantidad"), DecimalesCantidad)
				'se valida si la transaccion tiene agrupa detalle
				If TransaccionG.IntAgrupaDetalle Then
					Detalledoc.ValorUnitario = Decimal.Round((dt.Rows(i)("ValorUnitario")), 6) + 0.00D
				Else
					Detalledoc.ValorUnitario = Decimal.Round(dt.Rows(i)("ValorUnitario"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				End If


				Dim bolsa = dt.Rows(i)("AIU")
				If bolsa = 4 And Detalledoc.ValorUnitario = 0 Then
					Detalledoc.ProductoGratis = True
					Detalledoc.ProductoGratisPrecioRef = "03"
				End If

				Detalledoc.Aiu = dt.Rows(i)("AIU")
				If Detalledoc.Aiu = 2 Then

					If String.IsNullOrEmpty(Detalledoc.ProductoDescripcion) Then
						Detalledoc.ProductoDescripcion = "Contrato de AIU por concepto de :"
					Else
						Detalledoc.ProductoDescripcion = String.Format("Contrato de AIU por concepto de :{0}", dt.Rows(i)("ProductoDescripcion"))
					End If

				End If

				If TransaccionG.IntGratis <> 0 Then
					Dim gratis = dt.Rows(i)("Gratis")
					If gratis = True Then
						Detalledoc.ProductoGratis = True
						Detalledoc.ProductoGratisPrecioRef = "01"
					End If
				End If

				Detalledoc.ValorSubtotal = Decimal.Round(dt.Rows(i)("ValorSubTotal"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				'Si es forma AIU pero el Valor1 no suma al subtotal se le resta este al detalle para que el valor coincida con el subtotal del encabezado
				If TransaccionG.IntValParametro1 = 1 And TransaccionG.IntAplicaValParametro1 = 99 And TransaccionG.IntSumValaTotal = 0 Then
					If TransaccionG.IntPorOrigen1 = 0 Then
						Detalledoc.ValorSubtotal = Decimal.Round(Detalledoc.ValorSubtotal - (Detalledoc.ValorSubtotal * TransaccionG.IntPorValParametro1), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
						Detalledoc.ValorUnitario = Decimal.Round(Detalledoc.ValorUnitario - (Detalledoc.ValorUnitario * TransaccionG.IntPorValParametro1), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
					Else 'if (Cl_FuncionesBD.GetProductoCampoDouble(Detalledoc.ProductoCodigo,"IntPorcentaje") > 0)
						Dim porcentaje_producto = Decimal.Round(Cl_FuncionesBD.GetProductoCampoDouble(Detalledoc.ProductoCodigo, "IntPorcentaje"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
						If porcentaje_producto > 0 Then
							Detalledoc.ValorSubtotal = Decimal.Round(Detalledoc.ValorSubtotal - (Detalledoc.ValorSubtotal * porcentaje_producto), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
							Detalledoc.ValorUnitario = Decimal.Round(Detalledoc.ValorUnitario - (Detalledoc.ValorUnitario * porcentaje_producto), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
						End If
					End If

				End If
				Detalledoc.ImpoConsumoPorcentaje = Decimal.Round(dt.Rows(i)("ImpconsumoPorcentaje"), 2, MidpointRounding.AwayFromZero) + 0.00D
				Detalledoc.ValorImpuestoConsumo = Decimal.Round(dt.Rows(i)("ValorImpuestoConsumo"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D

				Try
					Detalledoc.ImpoConsumo2Porcentaje = Decimal.Round(dt.Rows(i)("Impconsumo2Porcentaje"), 2, MidpointRounding.AwayFromZero) + 0.00D
				Catch ex As Exception
					Detalledoc.ImpoConsumo2Porcentaje = 0.00D
				End Try

				Try
					Detalledoc.ValorImpuestoConsumo2 = Decimal.Round(dt.Rows(i)("ValorImpuestoConsumo2"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				Catch ex As Exception
					Detalledoc.ValorImpuestoConsumo2 = 0.00D
				End Try

				If TransaccionG.IntManImpuesto2 = 1 And Detalledoc.Aiu = 5 Then
					Detalledoc.ProductoContenido = Decimal.Round(dt.Rows(i)("Peso"), 2, MidpointRounding.AwayFromZero) + 0.00D
				End If

				If TransaccionG.IntManImpuesto2 = 0 And Detalledoc.Aiu = 5 Then
					Detalledoc.Aiu = 0
				End If

				Detalledoc.IvaValor = Decimal.Round(dt.Rows(i)("IvaValor"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				If Detalledoc.IvaValor > 0 Then
					Detalledoc.IvaPorcentaje = Decimal.Round(dt.Rows(i)("IvaPorcentaje"), 2, MidpointRounding.AwayFromZero) + 0.00D
					If BolAgrupadetalle Then
						Detalledoc.IvaValor = Detalledoc.ValorSubtotal * (Detalledoc.IvaPorcentaje / 100)
						Detalledoc.IvaValor = Decimal.Round(Detalledoc.IvaValor, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
					End If
				Else
					Detalledoc.IvaPorcentaje = Decimal.Round(0, 2)
				End If
				If DocumentoG.IntRetFte > 0 Then
					Detalledoc.ReteFuentePorcentaje = Decimal.Round(dt.Rows(i)("ReteFuentePorcentaje"), 6, MidpointRounding.AwayFromZero)
					Detalledoc.ReteFuenteValor = Decimal.Round(dt.Rows(i)("ReteFuenteValor"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				Else
					Detalledoc.ReteFuentePorcentaje = Decimal.Round(0, 2)
					Detalledoc.ReteFuenteValor = Decimal.Round(0, TransaccionG.IntDecimalesDet) + 0.00D
				End If

				Detalledoc.DescuentoPorcentaje = Decimal.Round(dt.Rows(i)("DescuentoPorcentaje"), 6)
				Detalledoc.DescuentoValor = Decimal.Round(dt.Rows(i)("DescuentoValor"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				Try
					Detalledoc.ProductoCodigoEAN = dt.Rows(i)("CodigoEAN")
				Catch ex As Exception
					Detalledoc.ProductoCodigoEAN = ""
				End Try

				If CamposAdicionales Then
					If TransaccionG.IntExtensionDIAN <> 2 Then
						Campos_Adicionales(Detalledoc, TipoDoc, dt, i, False)
					Else
						If dt.Rows(i)("Remesa") = False Then
							Campos_Adicionales(Detalledoc, TipoDoc, dt, i, False)
						Else
							Campos_Adicionales(Detalledoc, TipoDoc, dt, i, True)
							Try
								'***Informacion tomada del Anexo Tecnico del RNDC
								'Caso-766488
								'El <Value> del tercer campo es el valor del flete y debe ser un entero (sin decimales).
								'Dim subtotal As Decimal = Decimal.Truncate(Detalledoc.ValorSubtotal)
								Detalledoc.CamposAdicionales(2).Valor = Decimal.Round(Detalledoc.ValorSubtotal, 0, MidpointRounding.AwayFromZero).ToString()
							Catch ex As Exception

							End Try

							Transporte = True
						End If

					End If

				End If

				'Dim tarifaIva = Cl_FuncionesBD.GetIvaTarifa(Cl_FuncionesBD.GetProductoCampoString(dt.Rows(i)("ProductoCodigo"), "IntIva"))

				If Cl_FuncionesBD.GetProductoCampoByte(dt.Rows(i)("ProductoCodigo"), "IntProductoExcluido", obj_variables_globales) = 1 Or IvaTercero = 2 Then
					CalculoIVA = 2
				ElseIf Detalledoc.IvaPorcentaje = 0 Or IvaTercero = 1 Then
					CalculoIVA = 1
				Else
					CalculoIVA = 0
				End If

				Detalledoc.CalculaIVA = CalculoIVA

				'se valida si la transaccion tiene marcado que maneja mandatario
				If TransaccionG.IntMandatario = 1 Then
					'Si el tercero del Detalle es diferente de cero se llena la informacion del Mandantario
					If (dt.Rows(i)("TerceroDet") <> 0) Then
						'se obtiene la tabla de tercero con los datos del Mandatario a facturar
						Dim TerceroMandatario As TblTerceros = ObternerDatosTblTerceros(Cl_FuncionesBD.GetEmpresaCampoString(dt.Rows(i)("TerceroDet"), obj_variables_globales), obj_variables_globales)
						Dim Tercero As Object = DatosTercero(TerceroMandatario, TipoDoc)
						If Tercero.Identificacion <> "" Then
							Detalledoc.DatosMandatario = Tercero
						End If
					End If
				End If

				ListaDetalleDoc.Add(Detalledoc)

			Next
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("Se llena el detalle del documento"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If
			'Se hace validacion si se maneja el Val1 para el calculo de AIU
			If TransaccionG.IntValParametro1 = 1 And TransaccionG.IntAplicaValParametro1 = 99 Then

				If TipoDoc = 1 Then
					Dim Detalle As ServicioFactura.DocumentoDetalle = New ServicioFactura.DocumentoDetalle()
					Detalledoc = Detalle
				ElseIf TipoDoc = 2 Then
					Dim Detalle As ServicioNotaDebito.DocumentoDetalle = New ServicioNotaDebito.DocumentoDetalle()
					Detalledoc = Detalle
				Else
					Dim Detalle As ServicioNotaCredito.DocumentoDetalle = New ServicioNotaCredito.DocumentoDetalle()
					Detalledoc = Detalle
				End If

				Detalledoc.Codigo = ListaDetalleDoc.Count + 1
				Detalledoc.ProductoCodigo = "AIU"
				Detalledoc.ProductoNombre = "Utilidad AIU"

				Detalledoc.Cantidad = 1
				Detalledoc.ValorUnitario = Decimal.Round(DocumentoG.IntValorPar1, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				Detalledoc.ValorSubtotal = Decimal.Round(DocumentoG.IntValorPar1, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				Detalledoc.ImpoConsumoPorcentaje = Decimal.Round(0, 2)
				Detalledoc.ValorImpuestoConsumo = Decimal.Round(0, 2) + 0.00D
				Detalledoc.IvaPorcentaje = Decimal.Round((Convert.ToDecimal(Cl_VariablesGlobales.TarIvaTarifa(obj_variables_globales) * 100)), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
				Detalledoc.IvaValor = Decimal.Round((Convert.ToDecimal(Cl_FuncionesBD.getIvaGeneral(DocumentoG.IntTransaccion, DocumentoG.StrTercero, DocumentoG.IntValorPar1, obj_variables_globales))), 2, MidpointRounding.AwayFromZero) + 0.00D
				Detalledoc.ReteFuentePorcentaje = Decimal.Round(0, 2)
				Detalledoc.ReteFuenteValor = Decimal.Round(0, 2)
				Detalledoc.DescuentoPorcentaje = Decimal.Round(0, 2)
				Detalledoc.DescuentoValor = Decimal.Round(0, 2)
				Detalledoc.UnidadCodigo = "94"
				Try
					Detalledoc.ProductoCodigoEAN = ""
				Catch ex As Exception
					Detalledoc.ProductoCodigoEAN = ""
				End Try

				If (TransaccionG.IntSumValaTotal = 1) Then
					DocumentoG.IntSubtotal += Detalledoc.ValorSubtotal
				End If


				Detalledoc.Aiu = 1
				Detalledoc.CalculaIVA = 0
				Detalledoc.OcultarItem = 1

				ListaDetalleDoc.Add(Detalledoc)

			End If


		Catch ex As Exception
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("Error en el detalle del documento. Proceso LlenarListaDetalleDo " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
			End If
			Throw New ApplicationException(String.Format("El detalle del documento es inválido.{0}", ex.Message))
		End Try

		Return ListaDetalleDoc
	End Function
#End Region

#Region "Actualización FacturaE"

	''' <summary>
	''' Actualiza la tabla FacturaE con los datos de la respuesta
	''' </summary>
	''' <param name="Respuesta">respuesta</param>
	''' <remarks></remarks>
	Private Shared Sub ActualizarFacturaE(ByVal Respuesta As Object, ByVal PstrTransaccion As String, Optional ByVal Impresion As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = String.Empty
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			For Each item As Object In Respuesta
				Dim Actualizar As Boolean = False

				Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", PstrTransaccion, item.Documento, obj_variables_globales)

				Try
					If (DatosEmpresa.VersionDian = 1) Then
						If item.IdProceso > 2 Then
							Actualizar = True
						End If
					Else
						If (item.IdProceso > 2 And item.IdProceso < 92) And item.CodigoRegistro.ToString() = FacturaE.Rows(0)("IdSeguridad").ToString() Then
							Actualizar = True
						Else
							If item.IdProceso > 94 And item.CodigoRegistro.ToString() = FacturaE.Rows(0)("IdSeguridad").ToString() Then
								Actualizar = True
							End If
						End If

						If Actualizar = False And Impresion = True Then
							Actualizar = True
						End If

					End If

					If Actualizar = False Then
						StrSql = "Update TblFacturaE" & vbCrLf

						If IsNothing(item.Error) Then
							If item.IdProceso = 94 Then
								Actualizar = True
								StrSql += "set IntProceso = " & item.IdProceso & vbCrLf
							End If
						Else
							Actualizar = True
							item.Error.Mensaje = item.Error.Mensaje.Replace("'", "")
							StrSql += "Set StrMensaje ='" & item.Error.Mensaje & "'" & vbCrLf
							If item.IdProceso = 94 Or Cl_FuncionesBD.GetFacturaECampoString(PstrTransaccion, item.Documento, "IntProceso", obj_variables_globales) = 94 Then
								StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
							End If
						End If
					Else
						StrSql = "Update TblFacturaE" & vbCrLf
						StrSql += "Set DatFechaEnvio ='" & item.FechaRecepcion & "'" & vbCrLf
						StrSql += ",DatFechaProceso ='" & item.FechaUltimoProceso & "'" & vbCrLf
						StrSql += ",StrFacturaEGuid ='" & item.IdDocumento & "'" & vbCrLf
						StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
						StrSql += ",IntEstado = " & item.IdEstado & vbCrLf
						StrSql += ",StrProcesoDes ='" & item.DescripcionProceso & "'" & vbCrLf
						StrSql += ",IntAceptacionAdquiriente =" & item.Aceptacion & vbCrLf
						StrSql += ",StrMotivoRechazo ='" & item.MotivoRechazo & "'" & vbCrLf
						StrSql += ",StrRutaXML ='" & item.UrlXmlUbl & "'" & vbCrLf
						StrSql += ",StrRutaPDF ='" & item.UrlPdf & "'" & vbCrLf
						StrSql += ",StrUrlAnexos ='" & item.UrlAnexo & "'" & vbCrLf

						Try
							StrSql += ",IntVersionFe =" & item.IdVersionDian & vbCrLf
						Catch ex As Exception

						End Try


						If Not String.IsNullOrEmpty(item.UrlAuditoria) Then
							StrSql += ",StrUrlAuditoria ='" & item.UrlAuditoria & "'" & vbCrLf
						End If
						StrSql += ",IntProcesoFinalizado =" & item.ProcesoFinalizado & vbCrLf
						If Not IsNothing(item.Error.Mensaje) And item.IdProceso <> 90 Then
							If item.IdProceso > 5 Then
								StrSql += ",StrMensaje = ' ' " & vbCrLf
							Else
								item.Error.Mensaje = item.Error.Mensaje.Replace("'", "")
								StrSql += ",StrMensaje ='" & item.Error.Mensaje & "'" & vbCrLf
							End If
						Else

							StrSql += ",StrMensaje ='Respuesta DIAN: " & item.EstadoDian.Descripcion & " - Cod. " & item.EstadoDian.CodigoRespuesta & "'" & vbCrLf
						End If
					End If
				Catch ex As Exception

				End Try

				StrSql += "From TblFacturaE" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += "And InTtransaccion ='" & PstrTransaccion & "'" & vbCrLf
				StrSql += "And IntDocumento =" & item.Documento & vbCrLf

				If Actualizar = True Then
					Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
				End If


				'If item.IdProceso > 0 Then
				'    'asigna el valor 1 en el campo impresiones de la transacción
				'    Cl_FuncionesBD.SetDocumentoCampoInteger(PstrTransaccion, item.Documento, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(PstrTransaccion, item.Documento, "Impresiones") + 1)
				'End If
			Next
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("se actualiza el estado de los documentos en tblfacturaE"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
			End If

		Catch ex As Exception
			Throw New ApplicationException(ex.Message)

		End Try

	End Sub
	''' <summary>
	''' Actualiza el esatdo de las facturas en tblfactura  al estado 94 ya sea antes del envio o si no hay respuesta
	''' </summary>
	''' <param name="ListaFacturaE">lista de factura E</param>
	''' <param name="Mensaje">Mensaje que se mostrará</param>
	''' <param name="PstrTransaccion">Codigo de la transaccion</param>
	Private Shared Sub ActualizaEstadoAntesDeEnvioDian(ByVal ListaFacturaE As List(Of ServicioFactura.Factura), ByVal Mensaje As String, ByVal PstrTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim ObjetoRespuestaDoc As Object
		Try
			For Each item As ServicioFactura.Factura In ListaFacturaE

				Dim respuesta As ServicioFactura.DocumentoRespuesta = New ServicioFactura.DocumentoRespuesta
				respuesta.Documento = item.Documento
				respuesta.CodigoRegistro = item.CodigoRegistro
				respuesta.IdProceso = 94
				respuesta.IdEstado = 0
				respuesta.Error = New ServicioFactura.Error()
				respuesta.Error.Mensaje = Mensaje

				RespuestaDocumento.Add(respuesta)

			Next

			ObjetoRespuestaDoc = RespuestaDocumento
			ActualizarFacturaE(ObjetoRespuestaDoc, PstrTransaccion, False, obj_variables_globales)

		Catch ex As Exception
			Throw ex
		End Try
	End Sub

#End Region

#Region "Actualiza Estado FacturasE"

	Public Shared Sub ActualizaEstado(ByVal Tabla As DataTable, ByVal PstrTransaccion As String, Optional ByVal Imprimir As Boolean = False)

		Dim ListaRespuesta As List(Of ServicioDocumento.DocumentoRespuesta) = New List(Of ServicioDocumento.DocumentoRespuesta)
		Dim ObjetoRespuestaDoc As Object
		Try
			Dim tipo_doc As Integer
			If TransaccionG.IntTipoDocumentoElectronico > 3 Then
				tipo_doc = 1
			Else
				tipo_doc = TransaccionG.IntTipoDocumentoElectronico
			End If

			If IsNothing(Cl_VariablesGlobales.StrUrlProvFacturaE) Then
				Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(1, TransaccionG.IntEstadoFacturaE)
			End If

			Dim ruta_servicio As String = String.Empty

			If (Cl_VariablesGlobales.StrUrlProvFacturaE.Contains("habilitacion")) Then
				ruta_servicio = Cl_VariablesGlobales.StrUrlProvFacturaE
			Else
				ruta_servicio = "views"
			End If

			ListaRespuesta = HGInetFeAPI.Ctl_Documentos.ObtenerPorCodigoRegistro(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), ListaDocumentos(Tabla, Imprimir), tipo_doc)
			ObjetoRespuestaDoc = ListaRespuesta

			'Valida si la lista no esta vacia
			If Not IsNothing(ListaRespuesta) Then
				ActualizarFacturaE(ObjetoRespuestaDoc, PstrTransaccion, Imprimir)
			End If
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try

	End Sub
	''' <summary>
	''' Crea la lista de documentos cocatenada por comas
	''' </summary>
	''' <param name="Tabla">tabla</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function ListaDocumentos(ByVal Tabla As DataTable, ByVal Imprimir As Boolean) As String
		Dim documentos As String = String.Empty
		Dim i As Integer = 0
		Try
			For i = 0 To Tabla.Rows.Count - 1
				'99=Termina Proceso
				If Imprimir = False Then

					If Tabla.Rows(i)("ProcesoCod") <> 99 Then
						If documentos.Length = 0 Then
							documentos = String.Format("{0}", Tabla.Rows(i)("IdSeguridad"))
						Else
							documentos = String.Format("{0},{1}", documentos, Tabla.Rows(i)("IdSeguridad"))
						End If
					End If
				Else
					If documentos.Length = 0 Then
						documentos = String.Format("{0}", Tabla.Rows(i)("IdSeguridad"))
					Else
						documentos = String.Format("{0},{1}", documentos, Tabla.Rows(i)("IdSeguridad"))
					End If
				End If
			Next
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try
		Return documentos
	End Function

#End Region


	''' <summary>
	''' Leer las cuotas del documento
	''' </summary>
	''' <param name="Ptransaccion">Transaccion</param>
	''' <param name="Pdocumento">Documento</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function LeerCuotas(ByVal Ptransaccion As String, ByVal Pdocumento As Long, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As List(Of ServicioFactura.Cuota)

		Dim strsql As String
		Dim dt As DataTable = New DataTable()
		Dim SqlCuotas As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		If Not IsNothing(obj_variables_globales) Then
			SqlCuotas.CerrarConexionSQL()
			SqlCuotas = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim ListaCuotas As List(Of ServicioFactura.Cuota) = New List(Of ServicioFactura.Cuota)
		Dim i As Integer = 0
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Try
			strsql = "Select IntCuota as Cuota" & vbCrLf
			strsql += ",DatVencimiento as Vence" & vbCrLf
			strsql += ",IntValor as Valor" & vbCrLf
			strsql += "From TblDocumentosCuotas " & vbCrLf
			strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
			strsql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
			strsql += "And IntDocumento = " & Pdocumento & vbCrLf
			strsql += "Order by intCuota" & vbCrLf
			dt = SqlCuotas.SelectSqlDataSet(strsql, "TB1", True, obj_variables_globales).Tables("TB1")

			For i = 0 To dt.Rows.Count - 1
				Dim cuota As ServicioFactura.Cuota = New ServicioFactura.Cuota()

				cuota.Codigo = dt.Rows(i)("Cuota")
				cuota.Valor = dt.Rows(i)("Valor")
				cuota.FechaVence = dt.Rows(i)("Vence")

				ListaCuotas.Add(cuota)
			Next

		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try

		Return ListaCuotas
	End Function

    Public Shared Sub Adquiriente(ByVal Tipo As Integer, ByVal DatFechaI As Date, ByVal DatFechaF As Date, ByVal ProcesadoERP As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim StrSql As String
        Dim NitempresaFE As String = ""
        Dim SerialFacturaFE As String = ""
        Dim documentos As String = ""
        Dim LotePeticion As Integer = 0
        Dim SerialesActualizar As String = ""

        Try
            NitempresaFE = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)
            SerialFacturaFE = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales)
            Select Case Tipo
                Case 1
                    'Factura
                    ListaFacturaConsulta = Ctl_Factura.ObtenerFacturaPorAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF, ProcesadoERP)
                    For Each item As ServicioFactura.FacturaConsulta In ListaFacturaConsulta
                        If IsNothing(item.Error) And item.Aceptacion <> 2 Then
                            StrSql = "SELECT '" & item.CodigoRegistro & "'" & vbCrLf
                            StrSql += ",'0'" & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ",'" & item.IdentificacionFacturador & "'" & vbCrLf
                            StrSql += ",'" & item.DatosFactura.Fecha & "'" & vbCrLf
                            StrSql += "," & obj_variables_globales.EmpresaActual & vbCrLf
                            StrSql += "," & item.IdProceso & vbCrLf
                            StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
                            'StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
                            StrSql += ",'" & item.UrlAcuse & "'" & vbCrLf
                            StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
                            StrSql += "," & Tipo & vbCrLf
                            StrSql += ",0" & vbCrLf
                            'se valida si se grabo el registro
                            If GrabarDocAdquiernte(StrSql, obj_variables_globales) Then
                                'se suma una al lote de peticion para enviara a ctualziar
                                LotePeticion += 1
                                If SerialesActualizar = "" Then
                                    SerialesActualizar = item.CodigoRegistro
                                Else
                                    SerialesActualizar += "," & item.CodigoRegistro
                                End If


                                'se valida si e lote de peticion es 100
                                If LotePeticion = 100 Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                    'se reinician las variables de lotepoeticion y seriales
                                    LotePeticion = 0
                                    SerialesActualizar = ""
                                    'si no es igual a 100 se valida si es la ultima iterecion para enviar la peticion
                                ElseIf item Is ListaFacturaConsulta.Last Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                End If
                            Else

                                ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "", 0)

                            End If
                        End If
                    Next

                Case 2
                    'Nota Débito
                    ListaNDConsulta = Ctl_NotaDebito.ObtenerNotaDebitoPorAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF)
                    For Each item As ServicioNotaDebito.NotaDebitoConsulta In ListaNDConsulta

                        If IsNothing(item.Error) And item.Aceptacion <> 2 Then
                            StrSql = "SELECT '" & item.CodigoRegistro & "'" & vbCrLf
                            StrSql += ",'0'" & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ",'" & item.IdentificacionFacturador & "'" & vbCrLf
                            StrSql += ",'" & item.FechaUltimoProceso & "'" & vbCrLf
                            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrSql += "," & item.IdProceso & vbCrLf
                            StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
                            'StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
                            StrSql += ",'" & item.UrlAcuse & "'" & vbCrLf
                            StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
                            StrSql += "," & Tipo & vbCrLf
                            StrSql += ",0" & vbCrLf

                            'se valida si se grabo el registro
                            If GrabarDocAdquiernte(StrSql) Then
                                'se suma una al lote de peticion para enviara a ctualziar
                                LotePeticion += 1
                                If SerialesActualizar = "" Then
                                    SerialesActualizar = item.CodigoRegistro
                                Else
                                    SerialesActualizar += "," & item.CodigoRegistro
                                End If


                                'se valida si e lote de peticion es 100
                                If LotePeticion = 100 Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                    'se reinician las variables de lotepoeticion y seriales
                                    LotePeticion = 0
                                    SerialesActualizar = ""
                                    'si no es igual a 100 se valida si es la ultima iterecion para enviar la peticion
                                ElseIf item Is ListaNDConsulta.Last Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                End If
                            Else

                                ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "", 0)

                            End If
                        End If

                    Next
                Case 3
                    'Nota Crédito
                    ListaNCConsulta = Ctl_NotaCredito.ObtenerNotaCreditoPorAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF)
                    For Each item As ServicioNotaCredito.NotaCreditoConsulta In ListaNCConsulta

                        If IsNothing(item.Error) And item.Aceptacion <> 2 Then
                            StrSql = "SELECT '" & item.CodigoRegistro & "'" & vbCrLf
                            StrSql += ",'0'" & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ",'" & item.IdentificacionFacturador & "'" & vbCrLf
                            StrSql += ",'" & item.FechaUltimoProceso & "'" & vbCrLf
                            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrSql += "," & item.IdProceso & vbCrLf
                            StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
                            ' StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
                            StrSql += ",'" & item.UrlAcuse & "'" & vbCrLf
                            StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
                            StrSql += "," & Tipo & vbCrLf
                            StrSql += ",0" & vbCrLf

                            'se valida si se grabo el registro
                            If GrabarDocAdquiernte(StrSql) Then
                                'se suma una al lote de peticion para enviara a ctualziar
                                LotePeticion += 1
                                If SerialesActualizar = "" Then
                                    SerialesActualizar = item.CodigoRegistro
                                Else
                                    SerialesActualizar += "," & item.CodigoRegistro
                                End If


                                'se valida si e lote de peticion es 100
                                If LotePeticion = 100 Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                    'se reinician las variables de lotepoeticion y seriales
                                    LotePeticion = 0
                                    SerialesActualizar = ""
                                    'si no es igual a 100 se valida si es la ultima iterecion para enviar la peticion
                                ElseIf item Is ListaNCConsulta.Last Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                End If
                            Else

                                ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "", 0)

                            End If
                        End If

                    Next

            End Select
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' Actualiza el estado de los documentos en FActurae indicando que ya estan descargados
    ''' </summary>
    ''' <param name="RutaFacturaE">Sito al cual se envia la peticion</param>
    ''' <param name="SerialFacturaFE">serial del facturador</param>
    ''' <param name="NitempresaFE">Nit facturador</param>
    ''' <param name="IdDocumentos">Id de documentos separados por comas</param>
    Public Shared Sub ActualizarEstadoDocumentos(ByVal RutaFacturaE As String, ByVal SerialFacturaFE As String, ByVal NitempresaFE As String, ByVal IdDocumentos As String)
		Dim TrdActualiza As Thread
		Cl_Versiones.EstablecerConfiguracionRegional()
		TrdActualiza = New Thread(DirectCast(Sub() Ctl_Factura.ActualizarEstadoProcesoERP(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, IdDocumentos), ThreadStart))
		TrdActualiza.IsBackground = True
		TrdActualiza.Start()

	End Sub
    ''' <summary>
    ''' Graba los documentos del adquieriente
    ''' </summary>
    ''' <param name="PStrsql">Consulto SQL con el Value</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GrabarDocAdquiernte(ByVal PStrsql As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim StrSql As String
        Dim Strmensaje As String

        'StrSql = "INSERT INTO TblDocumentosAdquiriente(StrIdRegistro,IntTransaccion,IntDocumento,IntDocAdquiriente,StrTercero,DatFecha,IntEmpresa,IntProcesoDian,StrProcesoDes,StrMotivoRechazo,StrRutaAcuse,IntTipo,IntEstado)" & vbCrLf
        StrSql = "INSERT INTO TblDocumentosAdquiriente(StrIdRegistro,IntTransaccion,IntDocumento,IntDocAdquiriente,StrTercero,DatFecha,IntEmpresa,IntProcesoDian,StrProcesoDes,StrRutaAcuse,StrRutaXML,IntTipo,IntEstado)" & vbCrLf

        StrSql += PStrsql
        Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)

        If Strmensaje = "OK" Then
            Return True
        Else
            Return False
        End If
    End Function



    ''' <summary>
    ''' Actualiza el documento del adquiriente
    ''' </summary>
    ''' <param name="IdRegistro">id documento de la plataforma</param>
    ''' <param name="Transaccion">transaccion</param>
    ''' <param name="Documento">documento</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ActualizaDocAdquiernte(ByVal IdRegistro As String, ByVal Transaccion As String, ByVal Documento As Integer, Optional Mensaje As String = "", Optional ByVal IntEstado As Byte = 1, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String
		Dim Strmensaje As String

		StrSql = "Update TblDocumentosAdquiriente" & vbCrLf
		StrSql += "Set IntTransaccion='" & Transaccion & "'" & vbCrLf
		StrSql += ",IntDocumento=" & Documento & vbCrLf
		If Mensaje = "" Then
			StrSql += ",IntEstado=" & IntEstado & vbCrLf
		Else
			'Se valida si el documento esta rechazado en plataforma y ponerlo como procesado
			If Mensaje.Contains("se encuentra rechazado") Then
				StrSql += ",IntEstado=  " & IntEstado & vbCrLf
			End If

		End If
		StrSql += ",StrMotivoRechazo='" & Mensaje & "'" & vbCrLf
		StrSql += "Where StrIdRegistro='" & IdRegistro & "'" & vbCrLf
		If IntEstado = 0 Then
			StrSql += "And IntTransaccion = '0'" & vbCrLf
			StrSql += "And IntDocumento = 0" & vbCrLf
		End If
		Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)

		If Strmensaje = "OK" Then
			Return True
		Else
			Return False
		End If
	End Function

	Public Shared Sub actualizaTotalFacturaElectronica(ByVal Transaccion As String, ByVal Documento As Integer, ByVal Factura As ServicioFactura.FacturaConsulta, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim StrSql As String

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
			End If

			StrSql = "Update TblDocumentos" & vbCrLf
			StrSql += "Set IntControl=" & Factura.DatosFactura.Total & vbCrLf
			StrSql += " ,IntValor = " & Factura.DatosFactura.Valor & vbCrLf
			StrSql += " ,IntDDescuento = " & Factura.DatosFactura.ValorDescuento & vbCrLf
			StrSql += " ,IntSubTotal = " & Factura.DatosFactura.ValorSubtotal & vbCrLf
			StrSql += " ,IntIva = " & Factura.DatosFactura.ValorIva & vbCrLf
			StrSql += " ,IntVrImpuesto1 = " & Factura.DatosFactura.ValorImpuestoConsumo & vbCrLf
			StrSql += " ,IntTotal = " & Factura.DatosFactura.Total & vbCrLf

			StrSql += "where IntEmpresa = " & EmpresaActual
			StrSql += "And IntTransaccion = '" & Transaccion & "'" & vbCrLf
			StrSql += "AND IntDocumento = " & Documento & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)
		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' retorna la consulta de los documentos recibidos en plataforma como adquiriente
	''' </summary>
	''' <param name="Tipo">Tipo de documento a consulatr , factura, nota ....</param>
	''' <param name="DatFechaI">fecha inicial desde la que se consulta</param>
	''' <param name="DatFechaF">fecha Final desde la que se consulta</param>
	''' <param name="StrEstado">0 consulta todos los documentos por el rango, 1 los pendientes por crear, 2 los documentos gestionados</param>
	''' <returns></returns>
	Public Shared Function SqlConsultaDocAdquiriente(ByVal Tipo As Integer, ByVal DatFechaI As Date, ByVal DatFechaF As Date, ByVal StrEstado As Integer) As String
		Dim StrSql As String = String.Empty

		StrSql = "Select IntGestion as Gestion"
		StrSql += ",StrIdRegistro as IdDocumento" & vbCrLf
		StrSql += ",IntTransaccion as Transaccion" & vbCrLf
		StrSql += ",IntDocumento as Documento" & vbCrLf
		StrSql += ",IntDocAdquiriente as DocAdquiriente" & vbCrLf
		StrSql += ",StrTercero as Tercero" & vbCrLf
		StrSql += ", T.StrNombre NombreTercero " & vbCrLf
		StrSql += ",DatFecha As Fecha" & vbCrLf
		StrSql += ",IntEmpresa As Empresa" & vbCrLf
		StrSql += ",IntProcesoDian ProcesoCod " & vbCrLf
		'StrSql += "StrProcesoDes Proceso" & vbCrLf
		StrSql += ",StrMotivoRechazo As Mensaje" & vbCrLf
		StrSql += ",StrRutaAcuse As RutaAcuse" & vbCrLf
		StrSql += ",StrRutaXML As RutaXML" & vbCrLf
		StrSql += ",IntTipo As Tipo" & vbCrLf
		StrSql += ",IntEstado As Estado" & vbCrLf
		StrSql += "From TblDocumentosAdquiriente" & vbCrLf
		StrSql += "LEFT join tblterceros t  On TblDocumentosAdquiriente.StrTercero = T.Stridtercero" & vbCrLf
		Select Case StrEstado
			Case 0
				StrSql += "Where IntTipo= " & Tipo & vbCrLf
				StrSql += "And DatFecha >= '" & DatFechaI & "'" & vbCrLf
				StrSql += "And DatFecha <= '" & DatFechaF & "'" & vbCrLf
				StrSql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

			Case 1
				StrSql += "Where IntTipo= " & Tipo & vbCrLf
				StrSql += "And IntEstado = 0" & vbCrLf
				StrSql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntestadoEvento in (3,4,5)"

			Case 2
				StrSql += "Where IntEstado > 0" & vbCrLf
				StrSql += "And DatFecha >= '" & DatFechaI & "'"
				StrSql += "And DatFecha <= '" & DatFechaF & "'"
				StrSql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				'StrSql += "And Inttransaccion <>  '0'" & vbCrLf
		End Select

		StrSql += "Order By  DatFecha ASC" & vbCrLf

		Return StrSql
	End Function

	Public Shared Sub CrearDocumento(ByVal DtFacturaE As DataTable, ByVal Transaccion As String, Optional ByVal Emitidas As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim i As Integer = 0
		Dim Serie As Integer = 0
		Dim Msg As String = String.Empty
		Dim Tipo As Integer = 0
		Dim FuncionesBD As Cl_FuncionesBD = New Cl_FuncionesBD(Forma1)
		Dim Msg_error As String = String.Empty
		Dim RutaExp As String = ""
        Dim ruta_servicio As String = String.Empty

        Dim NroEstacion As String = Cl_VariablesGlobales.NroEstacion
		Dim AgnoActual As String = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As String = Cl_VariablesGlobales.PeriodoActual
		Dim EmpresaActual As String = Cl_VariablesGlobales.EmpresaActual
		Dim RutaDocumentos As String = Cl_VariablesGlobales.RutaDocumentos
        If Not IsNothing(obj_variables_globales) Then
            NroEstacion = obj_variables_globales.NroEstacion
            AgnoActual = obj_variables_globales.AgnoActual
            PeriodoActual = obj_variables_globales.PeriodoActual
            EmpresaActual = obj_variables_globales.EmpresaActual
            RutaDocumentos = obj_variables_globales.RutaDocumentos
        End If

        Dim Serial_Facturador As String = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales)
        Dim Nit_facturador As String = Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales)

        Try
			'obtiene la información de la transacción
			Dim strTransaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion, 0, obj_variables_globales)

            'convierte el DataTable al objeto
            TransaccionG = strTransaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

            Dim LotePeticion As Integer = 0
            Dim SerialesActualizar As String = String.Empty

            '811087 - Se ajusta para que se envie a los sitios de HGI
            ruta_servicio = Cl_VariablesGlobales.StrUrlProvFacturaE

            '         If (Cl_VariablesGlobales.StrUrlProvFacturaE.Contains("habilitacion")) Then
            '	ruta_servicio = Cl_VariablesGlobales.StrUrlProvFacturaE
            'Else
            '	ruta_servicio = "views"
            'End If

            If DtFacturaE.Rows.Count > 0 Then
				For i = 0 To DtFacturaE.Rows.Count - 1
                    Dim IdDocumento As String = String.Empty
                    If Emitidas = False Then
						Tipo = DtFacturaE.Rows(i)("Tipo")
					Else
						If TransaccionG.IntTipoDocumentoElectronico = 1 Or (TransaccionG.IntTipoDocumentoElectronico > 3 Or TransaccionG.IntTipoDocumentoElectronico < 8) Then
							Tipo = 1
						End If

						If TransaccionG.IntTipoDocumentoElectronico = 8 Then
							Tipo = 3
						End If

					End If

					Dim ObjetoDoc As Object

					Select Case Tipo
						Case 1
							'Factura
							Dim consulta As List(Of ServicioFactura.FacturaConsulta)

                            If Emitidas = False Then
                                IdDocumento = DtFacturaE.Rows(i)("IdDocumento")
                                consulta = Ctl_Factura.ObtenerPorIdSeguridadAdquiriente(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), DtFacturaE.Rows(i)("IdDocumento"))
                            Else
                                'consulta = Ctl_Factura.ObtenerPorIdSeguridadAdquiriente(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), DtFacturaE.Rows(i)("FacturaEGuid"), True)
                                consulta = New List(Of ServicioFactura.FacturaConsulta)
								ObjetoDoc = Ctl_ConvertirXMLUbl.Convertir(DtFacturaE.Rows(i)("RutaXML"), Tipo)
								Dim obj_json As String = JsonConvert.SerializeObject(ObjetoDoc)
								Dim factura_consulta As ServicioFactura.FacturaConsulta = New ServicioFactura.FacturaConsulta
								factura_consulta.Documento = ObjetoDoc.Documento
								factura_consulta.DatosFactura = New ServicioFactura.Factura
								factura_consulta.DatosFactura = JsonConvert.DeserializeObject(Of ServicioFactura.Factura)(obj_json)

								consulta.Add(factura_consulta)
							End If

                            '811087 - se agregan variables para evitar la doble asignacion
                            Dim item As ServicioFactura.FacturaConsulta = New ServicioFactura.FacturaConsulta

                            For Each item In consulta
                                Try
                                    If item.Aceptacion = 2 And Emitidas = False Then
                                        Msg_error = "El documento se encuentra rechazado en la plataforma de Factura Electrónica"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
                                        Exit Try
                                    End If
                                    ' se setea la variable ruta exp
                                    RutaExp = ""
                                    'Se valida si el facturador existe en el sistema.
                                    Dim TTercero As DataTable
                                    If Emitidas = False Then
                                        TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.IdentificacionFacturador, 0, obj_variables_globales)
                                    Else
                                        TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.DatosFactura.DatosAdquiriente.Identificacion, 0, obj_variables_globales)
                                    End If

                                    If TTercero.Rows.Count = 0 And Emitidas = True Then

                                        Dim Forma As New HGInetFormularios.FrmTerceros

                                        Dim nombres As String = String.Empty
                                        Dim apellidos As String = String.Empty
                                        If IsNothing(item.DatosFactura.DatosAdquiriente.PrimerApellido) Then
                                            apellidos = item.DatosFactura.DatosAdquiriente.RazonSocial
                                        Else
                                            nombres = String.Format("{0} {1}", item.DatosFactura.DatosAdquiriente.PrimerNombre, item.DatosFactura.DatosAdquiriente.SegundoNombre)
                                            apellidos = String.Format("{0} {1}", item.DatosFactura.DatosAdquiriente.PrimerApellido, item.DatosFactura.DatosAdquiriente.SegundoApellido)
                                        End If
                                        Forma.MdiParent = Forma.ParentForm
                                        Forma.Show()
                                        Forma.CrearComprador(item.DatosFactura.DatosAdquiriente.TipoIdentificacion, item.DatosFactura.DatosAdquiriente.Identificacion, nombres, apellidos, item.DatosFactura.DatosAdquiriente.Email, item.DatosFactura.DatosAdquiriente.Telefono, item.DatosFactura.DatosAdquiriente.Direccion, item.DatosFactura.DatosAdquiriente.CodigoCiudad, item.DatosFactura.DatosAdquiriente.CodigoPostal)
                                        Forma.Guardar()
                                        Forma.Dispose()
                                        'Forma.Close()
                                        Forma.Hide()

                                        TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.DatosFactura.DatosAdquiriente.Identificacion, 0, obj_variables_globales)

                                    End If

                                    If TTercero.Rows.Count > 0 Then

                                        Dim documento As Double

                                        If Emitidas = False Then
                                            documento = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion, obj_variables_globales) + 1
                                        Else
                                            documento = item.Documento
                                        End If

                                        '[727629]
                                        'Se valida que ya el doc ref no este creado.
                                        If TransaccionG.IntValidaDocRef = 1 And Emitidas = False Then
                                            Dim j As Long
                                            j = Cl_FuncionesBD.ValidaDocumentoReferencia(Transaccion, item.IdentificacionFacturador, documento, item.DatosFactura.Documento, obj_variables_globales)
                                            If j > 0 Then
                                                Msg_error = "Documento Referencia ya existe para este tercero   Nro. " & j
                                                ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
                                                Exit Try
                                            End If
                                        End If

                                        'se valida si la fecha del documento pertenece al periodo
                                        If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, item.DatosFactura.Fecha, False, obj_variables_globales) Then

                                            Dim tercero_doc As String
                                            If Emitidas = False Then
                                                tercero_doc = item.IdentificacionFacturador
                                            Else
                                                tercero_doc = item.DatosFactura.DatosAdquiriente.Identificacion
                                            End If

                                            Dim Cartera As Integer = If(item.DatosFactura.FormaPago = 2, 1, 0)
                                            Dim Medio_de_pago As String = item.DatosFactura.TerminoPago.ToString()

                                            If Cl_FuncionesBD.CreaDocumento(1, Msg, Transaccion, documento, item.DatosFactura.Fecha, item.DatosFactura.FechaVence, Medio_de_pago, "0", item.DatosFactura.Documento, 0, tercero_doc, 0, "0", 0, "0", "0", "0", "0", "0", If(Cl_FuncionesBD.GetTerceroCampoString(item.DatosFactura.DatosAdquiriente.Identificacion, "StrSucursal") <> "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosFactura.DatosAdquiriente.Identificacion, "StrSucursal", obj_variables_globales), TransaccionG.StrSucursalesDef), TransaccionG.StrCCostoDef, TransaccionG.StrSubCCostoDef, item.DatosFactura.DatosAdquiriente.Identificacion, "0", "0", TransaccionG.StrBodegaDef, TransaccionG.StrBodegaDDef, 0, Cartera, 1, 1, "", 0, item.DatosFactura.Fecha, item.DatosFactura.FechaVence, "0", "01", "0", "0", 0, Nothing, 0, "0", 0, 0, 0, 0, 0, 0, NroEstacion, 0, 0, 0, 0, item.DatosFactura.Fecha.Year, item.DatosFactura.Fecha.Month, False, "0", Date.Now, 0, 0, 0, 0, obj_variables_globales) Then
                                                actualizaTotalFacturaElectronica(Transaccion, documento, item, obj_variables_globales)
                                                'se inserta en el documento el cufe de la factura
                                                Cl_FuncionesBD.ActualizaDocumentoCampoString(Transaccion, documento, "StrFacturaEcufe", item.DatosFactura.Cufe, obj_variables_globales)
                                                For Each detalle As ServicioFactura.DocumentoDetalle In item.DatosFactura.DocumentoDetalles
                                                    Serie += 1

                                                    Dim producto As String

                                                    If Emitidas = False Then
                                                        producto = Cl_FuncionesBD.GetTerceroProductoReferencia(item.IdentificacionFacturador, detalle.ProductoCodigo, obj_variables_globales)
                                                    Else
                                                        producto = Cl_FuncionesBD.GetProductoCampoString(detalle.ProductoCodigo, "StridProducto", obj_variables_globales)
                                                    End If


                                                    'Si no lo obtiene de la tabla TblProductosTercero lo busca como equivalente
                                                    If String.IsNullOrEmpty(producto) Then
                                                        producto = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True, obj_variables_globales)
                                                    End If

                                                    Dim Bodega As String = TransaccionG.StrBodegaDef

                                                    Try
                                                        If Not String.IsNullOrEmpty(detalle.Bodega) Then
                                                            Dim bodega_obj As String = Cl_FuncionesBD.GetBodegaCampoString(detalle.Bodega, "IntIdBodega", obj_variables_globales)

                                                            If Not String.IsNullOrWhiteSpace(bodega_obj) Then

                                                                If Bodega <> bodega_obj Then
                                                                    Bodega = bodega_obj
                                                                End If
                                                            End If

                                                        End If
                                                    Catch ex As Exception

                                                    End Try

                                                    If Cl_FuncionesBD.GetProductoCampoString(producto, "StridProducto", obj_variables_globales) <> Nothing Then
                                                        Creardetalledocumentos(Transaccion, documento, producto, Bodega, Serie, "0", "0", "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad", obj_variables_globales), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoCodigo & "-" & detalle.ProductoNombre, detalle.ProductoGratis, detalle.ProductoGratisPrecioRef, item.Documento.ToString(), item.IdentificacionFacturador, detalle.ValorImpuestoConsumo2, obj_variables_globales)
                                                    Else
                                                        Creardetalledocumentos(Transaccion, documento, "0", Bodega, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad", obj_variables_globales), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoNombre, detalle.ProductoGratis, detalle.ProductoGratisPrecioRef, item.Documento.ToString(), item.IdentificacionFacturador, detalle.ValorImpuestoConsumo2, obj_variables_globales)
                                                        'Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, documento, "0", Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad"), "0", "0", "0", item.DatosFactura.Documento, item.IdentificacionFacturador, detalle.Cantidad, detalle.Cantidad, detalle.ValorUnitario, Serie, "0", detalle.ProductoCodigo, "0", 1, Date.Now, Date.Now, "0", 0, detalle.DescuentoValor, detalle.DescuentoPorcentaje, "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosFactura.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", 0, 0, detalle.ProductoNombre, True, 1, Msg)
                                                        'Cl_FuncionesForms.MensajeCritico("el Producto: " & producto & " No existe en el sistama.")
                                                        'Msg_error = "el Producto: " & detalle.ProductoCodigo & " No existe en el sistema."
                                                        'ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                                        ' FuncionesBD.EliminaDocumento(Transaccion, documento, False)
                                                        'Exit Try
                                                    End If

                                                Next
                                                Dim procesar_inventario As Integer = 1
                                                'Si la transaccion tiene como saldo inicial o no Kardex no procesa inventario
                                                If Emitidas = True Then

                                                    If TransaccionG.IntTipoTransaccion = 0 Or TransaccionG.IntTipoTransaccion = 3 Then
                                                        procesar_inventario = 0
                                                    End If
                                                End If
                                                Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, procesar_inventario, AgnoActual, PeriodoActual, False, False, obj_variables_globales)
                                                If Emitidas = False Then
                                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento, "", 1, obj_variables_globales)
                                                Else
                                                    If Cl_FuncionesBD.ValidaDocumento(Transaccion, documento, obj_variables_globales) = True Then
                                                        DtFacturaE.Rows(i)("EstadoFacturaE") = 1
                                                        Dim StrSql As String

                                                        StrSql = "Update TMPTablaFacturaE" & vbCrLf
                                                        StrSql += "Set IntEstadoFacturaE='" & 1 & "'" & vbCrLf
                                                        StrSql += "where IntEmpresa = " & EmpresaActual
                                                        StrSql += "And IntTransaccion ='" & Transaccion & "'" & vbCrLf
                                                        StrSql += "And IntDocumento = " & documento & vbCrLf
                                                        Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)
                                                    End If

                                                End If

                                                If Emitidas = False Then

                                                    If String.IsNullOrEmpty(item.UrlPdf) Then
                                                        Throw New ApplicationException("La ruta del PDF esta en blanco")
                                                        CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosFactura.Documento, RutaExp, obj_variables_globales)
                                                    Else
                                                        RutaExp = (Cl_VariablesGlobales.RutaDocumentos & "\" & Transaccion & "-" & documento & ".pdf")

                                                        If obj_variables_globales Is Nothing Then
                                                            Cl_Funciones.DescargarArchivoDesdeUrl(item.UrlPdf, RutaExp)
                                                        End If

                                                        CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosFactura.Documento, RutaExp, obj_variables_globales)
                                                    End If

                                                    Try
                                                        ActualizarEstadoDocumentos(ruta_servicio, Serial_Facturador, Nit_facturador, item.CodigoRegistro)
                                                    Catch ex As Exception

                                                    End Try
                                                End If


                                            End If
                                        Else

                                            Msg_error = "la fecha del documento  " & item.DatosFactura.Documento & " no pertenece al periodo."
                                            If Emitidas = False Then
                                                ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
                                            Else
                                                Throw New ApplicationException(Msg_error)
                                                DtFacturaE.Rows(i)("Mensaje") = Msg_error
                                            End If


                                        End If
                                    ElseIf Emitidas = False Then
                                        Msg_error = "El tercero " & item.IdentificacionFacturador & " No se encuentra creado en el sistema"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
                                    End If

                                Catch ex As Exception
                                    If String.IsNullOrEmpty(Msg_error) Then
                                        Msg_error = ex.Message
                                    End If
                                    'Cl_FuncionesForms.MensajeError(ex.Message)
                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
                                End Try

                            Next

                        Case 2
							'Nota Débito
							Dim consulta As List(Of ServicioNotaDebito.NotaDebitoConsulta)

							If Emitidas = False Then
								consulta = Ctl_NotaDebito.ObtenerPorIdSeguridadAdquiriente(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), DtFacturaE.Rows(i)("IdDocumento"))
							Else
								consulta = Ctl_NotaDebito.ObtenerPorIdSeguridadAdquiriente(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), DtFacturaE.Rows(i)("FacturaEGuid"),)
							End If

							For Each item As ServicioNotaDebito.NotaDebitoConsulta In consulta
								Try

									If item.Aceptacion = 2 Then
										Msg_error = "El documento se encuentra rechazado en la plataforma de Factura Electrónica"
										ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
										Exit Try
									End If

									'Se valida si el facturador existe en el sistema.
									Dim TTercero As DataTable
									If Emitidas = False Then
										TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.IdentificacionFacturador, 0, obj_variables_globales)
									Else
										TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.DatosNotaDebito.DatosAdquiriente.Identificacion, 0, obj_variables_globales)
									End If

									If TTercero.Rows.Count > 0 Then

										Dim documento As Double

										If Emitidas = False Then
											documento = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion, obj_variables_globales) + 1
										Else
											documento = item.Documento
										End If

										'Obtiene la informaciòn del documento referencia
										Dim docReferencia As New DataTable


										If IsNothing(item.DatosNotaDebito.CufeFactura) Or item.DatosNotaDebito.CufeFactura = "" Then
											Msg_error = "La nota debito no tiene el cufe de la factura electronica, no se puede procesar el documento."
											ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)

										Else
											docReferencia = Cl_FuncionesBD.GetDocAdquiriente(item.DatosNotaDebito.CufeFactura, obj_variables_globales)
											If docReferencia.Rows.Count > 0 Then

												If Cl_FuncionesBD.CreaDocumento(1, Msg, Transaccion, documento, item.DatosNotaDebito.FechaFactura, item.DatosNotaDebito.Fecha, "1", docReferencia.Rows(0)("IntTransaccion"), docReferencia.Rows(0)("IntDocumento"), 0, item.DatosNotaDebito.DatosAdquiriente.Identificacion, 0, Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "StrVendedor", obj_variables_globales), 0, "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "StrSucursal", obj_variables_globales), "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "IntIdentificacion", obj_variables_globales), "0", "0", 0, "0", 0, 1, 1, 1, "", 0, item.DatosNotaDebito.Fecha, item.DatosNotaDebito.FechaFactura, "0", "01", "0", "0", 0, Nothing, 0, "0", 0, 0, 0, 0, 0, 0, NroEstacion, 0, 0, 0, 0, item.DatosNotaDebito.Fecha.Year, item.DatosNotaDebito.Fecha.Month, False, "0", Date.Now, 0) Then
													For Each detalle As ServicioNotaDebito.DocumentoDetalle In item.DatosNotaDebito.DocumentoDetalles
														Serie += 1
														'se valida que el producto si exista en la base de datos.
														'Dim producto As String = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True)
														Dim producto As String

														If Emitidas = False Then
															producto = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True, obj_variables_globales)
														Else
															producto = Cl_FuncionesBD.GetProductoCampoString(detalle.ProductoCodigo, "StridProducto", obj_variables_globales)
														End If

														If Cl_FuncionesBD.GetProductoCampoString(producto, "StridProducto", obj_variables_globales) <> Nothing Then
															'Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, documento, producto, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), "0", "0", "0", item.DatosNotaDebito.Documento, item.DatosNotaDebito.DatosAdquiriente.Identificacion, detalle.Cantidad, detalle.Cantidad, detalle.ValorUnitario, Serie, "0", "0", "0", 1, Date.Now, Date.Now, "0", 0, 0, 0, "01", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", 0, 0, detalle.ProductoCodigo & "-" & detalle.ProductoDescripcion, True, 1, Msg)
															Creardetalledocumentos(Transaccion, documento, producto, TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad", obj_variables_globales), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoCodigo & "-" & detalle.ProductoNombre, detalle.ProductoGratis, detalle.ProductoGratisPrecioRef, item.Documento.ToString(), item.IdentificacionFacturador, detalle.ValorImpuestoConsumo2, obj_variables_globales)
														Else
															Creardetalledocumentos(Transaccion, documento, "0", TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad", obj_variables_globales), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoNombre, detalle.ProductoGratis, detalle.ProductoGratisPrecioRef, item.Documento.ToString(), item.IdentificacionFacturador, detalle.ValorImpuestoConsumo2, obj_variables_globales)
															'Cl_FuncionesForms.MensajeCritico("el Producto: " & producto & " No existe en el sistama.")
															'Msg_error = "el Producto: " & producto & " No existe en el sistema."
															' ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
															'FuncionesBD.EliminaDocumento(Transaccion, documento, False)
															'Exit Try
														End If
													Next
													Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, 1, AgnoActual, PeriodoActual, False, True, obj_variables_globales)

													If Emitidas = False Then
														ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento, "", 1, obj_variables_globales)
													Else
														If Cl_FuncionesBD.ValidaDocumento(Transaccion, documento, obj_variables_globales) = True Then
															DtFacturaE.Rows(i)("EstadoFacturaE") = 1
															Dim StrSql As String

															StrSql = "Update TMPTablaFacturaE" & vbCrLf
															StrSql += "Set IntEstadoFacturaE='" & 1 & "'" & vbCrLf
															StrSql += "where IntEmpresa = " & EmpresaActual
															StrSql += "And IntTransaccion ='" & Transaccion & "'" & vbCrLf
															StrSql += "And IntDocumento = " & documento & vbCrLf
															Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)
														End If

													End If

                                                    If String.IsNullOrEmpty(item.UrlPdf) Then
                                                        Cl_FuncionesForms.MensajeCritico("La ruta del PDF esta en blanco")
                                                        CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosNotaDebito.Documento, RutaExp, obj_variables_globales)
                                                    Else
                                                        RutaExp = (RutaDocumentos & "\" & Transaccion & "-" & documento & ".pdf")

                                                        If obj_variables_globales Is Nothing Then
                                                            Cl_Funciones.DescargarArchivoDesdeUrl(item.UrlPdf, RutaExp)
                                                        End If

                                                        CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosNotaDebito.Documento, RutaExp, obj_variables_globales)
                                                    End If

                                                    Try
                                                        ActualizarEstadoDocumentos(ruta_servicio, Serial_Facturador, Nit_facturador, item.CodigoRegistro)
                                                    Catch ex As Exception

                                                    End Try
                                                End If
											Else
												'Cl_FuncionesForms.MensajeCritico("La factura aun No ha sido procesada electrónicamente.")
												Msg_error = "La factura aun no ha sido procesada electrónicamente."
												ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
											End If

										End If




									Else
										Msg_error = "El tercero " & item.IdentificacionFacturador & " No se encuentra creado en el sistema"
										ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
									End If


								Catch ex As Exception
									If String.IsNullOrEmpty(Msg_error) Then
										Msg_error = ex.Message
									End If
									'Cl_FuncionesForms.MensajeError(ex.Message)
									ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
								End Try

							Next
						Case 3
							'Nota Crédito
							Dim consulta As List(Of ServicioNotaCredito.NotaCreditoConsulta)

							If Emitidas = False Then
								consulta = Ctl_NotaCredito.ObtenerPorIdSeguridadAdquiriente(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), DtFacturaE.Rows(i)("IdDocumento"))
							Else
								consulta = Ctl_NotaCredito.ObtenerPorIdSeguridadAdquiriente(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), DtFacturaE.Rows(i)("FacturaEGuid"))
							End If

							For Each item As ServicioNotaCredito.NotaCreditoConsulta In consulta
								Try

									If item.Aceptacion = 2 Then
										Msg_error = "El documento se encuentra rechazado en la plataforma de Factura Electrónica"
										ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
										Exit Try
									End If

									'Se valida si el facturador existe en el sistema.
									Dim TTercero As DataTable
									If Emitidas = False Then
										TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.IdentificacionFacturador, 0, obj_variables_globales)
									Else
										TTercero = Cl_FuncionesBD.GetTabla("TblTerceros", item.DatosNotaCredito.DatosAdquiriente.Identificacion, 0, obj_variables_globales)
									End If

									If TTercero.Rows.Count > 0 Then

										Dim documento As Double

										If Emitidas = False Then
											documento = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion, obj_variables_globales) + 1
										Else
											documento = item.Documento
										End If

										'Obtiene la informaciòn del documento referencia
										Dim docReferencia As New DataTable

										'se valida si no hay cufe de la factura
										If IsNothing(item.DatosNotaCredito.CufeFactura) Or item.DatosNotaCredito.CufeFactura = "" Then
											Msg_error = "La nota credito no tiene el cufe de la factura electronica, no se puede procesar el documento."
											ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)

										Else
											docReferencia = Cl_FuncionesBD.GetDocAdquiriente(item.DatosNotaCredito.CufeFactura, obj_variables_globales)

											If docReferencia.Rows.Count > 0 Then

												If Cl_FuncionesBD.CreaDocumento(1, Msg, Transaccion, documento, item.DatosNotaCredito.FechaFactura, item.DatosNotaCredito.Fecha, "1", docReferencia.Rows(0)("IntTransaccion"), docReferencia.Rows(0)("IntDocumento"), 0, item.DatosNotaCredito.DatosAdquiriente.Identificacion, 0, Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "StrVendedor", obj_variables_globales), 0, "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "StrSucursal", obj_variables_globales), "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "IntIdentificacion", obj_variables_globales), "0", "0", 0, "0", 0, 1, 1, 1, "", 0, item.DatosNotaCredito.FechaFactura, item.DatosNotaCredito.Fecha, "0", "01", "0", "0", 0, Nothing, 0, "0", 0, 0, 0, 0, 0, 0, NroEstacion, 0, 0, 0, 0, item.DatosNotaCredito.Fecha.Year, item.DatosNotaCredito.Fecha.Month, False, "0", Date.Now, 0, 0, 0, 0, obj_variables_globales) Then
													For Each detalle As ServicioNotaCredito.DocumentoDetalle In item.DatosNotaCredito.DocumentoDetalles
														Serie += 1
														'se valida que el producto si exista en la base de datos.
														'Dim producto As String = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True)
														Dim producto As String

														If Emitidas = False Then
															producto = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True, obj_variables_globales)
														Else
															producto = Cl_FuncionesBD.GetProductoCampoString(detalle.ProductoCodigo, "StridProducto", obj_variables_globales)
														End If

														If Cl_FuncionesBD.GetProductoCampoString(producto, "StridProducto", obj_variables_globales) <> Nothing Then
															Creardetalledocumentos(Transaccion, documento, producto, TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad", obj_variables_globales), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoCodigo & "-" & detalle.ProductoNombre, detalle.ProductoGratis, detalle.ProductoGratisPrecioRef, item.Documento.ToString(), item.IdentificacionFacturador, detalle.ValorImpuestoConsumo2, obj_variables_globales)
															' Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, documento, producto, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), "0", "0", "0", item.DatosNotaCredito.Documento, item.DatosNotaCredito.DatosAdquiriente.Identificacion, detalle.Cantidad, detalle.Cantidad, detalle.ValorUnitario, Serie, "0", "0", "0", 1, Date.Now, Date.Now, "0", 0, 0, 0, "01", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", 0, 0, detalle.ProductoCodigo & "-" & detalle.ProductoDescripcion, True, 1, Msg)
														Else
															Creardetalledocumentos(Transaccion, documento, "0", TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad", obj_variables_globales), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoNombre, detalle.ProductoGratis, detalle.ProductoGratisPrecioRef, item.Documento.ToString(), item.IdentificacionFacturador, detalle.ValorImpuestoConsumo2, obj_variables_globales)
															'Cl_FuncionesForms.MensajeCritico("el Producto: " & producto & " No existe en el sistama.")
															'Msg_error = "el Producto: " & producto & " No existe en el sistema."
															'ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)

														End If

													Next
													Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, 1, AgnoActual, PeriodoActual, False, False, obj_variables_globales)

													If Emitidas = False Then
														ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento, "", 1, obj_variables_globales)
													Else
														If Cl_FuncionesBD.ValidaDocumento(Transaccion, documento, obj_variables_globales) = True Then
															DtFacturaE.Rows(i)("EstadoFacturaE") = 1
															Dim StrSql As String

															StrSql = "Update TMPTablaFacturaE" & vbCrLf
															StrSql += "Set IntEstadoFacturaE='" & 1 & "'" & vbCrLf
															StrSql += "where IntEmpresa = " & EmpresaActual
															StrSql += "And IntTransaccion ='" & Transaccion & "'" & vbCrLf
															StrSql += "And IntDocumento = " & documento & vbCrLf
															Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)
														End If

													End If

													If String.IsNullOrEmpty(item.UrlPdf) Then
														Cl_FuncionesForms.MensajeCritico("La ruta del PDF esta en blanco")
														CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosNotaCredito.Documento, RutaExp, obj_variables_globales)
													Else
                                                        RutaExp = (Cl_VariablesGlobales.RutaDocumentos & "\" & Transaccion & "-" & documento & ".pdf")

                                                        If obj_variables_globales Is Nothing Then
                                                            Cl_Funciones.DescargarArchivoDesdeUrl(item.UrlPdf, RutaExp)
                                                        End If

                                                        CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosNotaCredito.Documento, RutaExp, obj_variables_globales)
                                                    End If

                                                    Try
                                                        ActualizarEstadoDocumentos(ruta_servicio, Serial_Facturador, Nit_facturador, item.CodigoRegistro)
                                                    Catch ex As Exception

                                                    End Try


                                                    Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, 1, AgnoActual, PeriodoActual, 0, True, obj_variables_globales)
													If Emitidas = False Then
														ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento, "", 1, obj_variables_globales)
													End If
												End If
											Else
												'Cl_FuncionesForms.MensajeCritico("La factura aun No ha sido procesada electrónicamente.")
												Msg_error = "La factura aun No ha sido procesada electrónicamente."
												ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
												Exit Try
											End If
										End If





									Else
										Msg_error = "El tercero " & item.IdentificacionFacturador & " No se encuentra creado en el sistema"
										ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
									End If

								Catch ex As Exception
									If String.IsNullOrEmpty(Msg_error) Then
										Msg_error = ex.Message
									End If
									'Cl_FuncionesForms.MensajeError(ex.Message)
									ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error, 1, obj_variables_globales)
								End Try

							Next

					End Select

				Next
			End If

		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	Public Shared Sub Creardetalledocumentos(ByVal PTransaccion As String, ByVal PDocumento As String, PProducto As String, PstrBodega As String, PstrSerie As String, PstrSerie1 As String,
											  PstrSerie2 As String, PstrSerie3 As String, cantidad As Double, PStrUnidad As String, PintPrecio1 As Double, MintVrTotal As Double, MintPorDescuento As Double,
											 MintValDescuento As Double, MIntIva As Double, MIntImpuesto1A As Double, PintValorCosto As Double, PDescripcion1 As String, PGratis As Boolean, PValorBaseImpuesto As Double, ByVal Doc_Origen As String, ByVal Id_Obligado As String, ByVal MIntImpuesto2A As Double, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Try
			Strsql = "SELECT " & EmpresaActual & vbCrLf
			Strsql += ",'" & PTransaccion & "'" & vbCrLf
			Strsql += "," & PDocumento & vbCrLf
			Strsql += ",'" & PProducto & "' " & vbCrLf
			Strsql += ",'0' " & vbCrLf
			Strsql += ",'0' " & vbCrLf
			Strsql += ",'0' " & vbCrLf
			Strsql += ",'" & PstrBodega & "' " & vbCrLf
			Strsql += ",'" & PstrSerie & "'" & vbCrLf
			Strsql += ",'" & PstrSerie1 & "'" & vbCrLf
			Strsql += ",'" & PstrSerie2 & "'" & vbCrLf
			Strsql += ",'" & PstrSerie3 & "'" & vbCrLf
			Strsql += "," & cantidad & vbCrLf
			Strsql += "," & cantidad & vbCrLf
			Strsql += ",'" & PStrUnidad & "'" & vbCrLf
			Strsql += "," & 1 & vbCrLf
			Strsql += "," & PintPrecio1 & vbCrLf
			Strsql += "," & MintVrTotal & vbCrLf
			Strsql += "," & MintPorDescuento & vbCrLf
			Strsql += "," & MintValDescuento & vbCrLf
			Strsql += "," & MIntIva & vbCrLf
			Strsql += "," & MIntImpuesto1A & vbCrLf
			Strsql += "," & MIntImpuesto2A & vbCrLf
			Strsql += "," & PintValorCosto & vbCrLf
			Strsql += "," & PintPrecio1 & vbCrLf
			Strsql += ",'0' " & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += ",Null" & vbCrLf
			Strsql += ",Null" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & PDescripcion1 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += ",'" & PGratis & "'" & vbCrLf
			Strsql += ",'" & PValorBaseImpuesto & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf

			Dim mensaje_error As String = String.Empty
			Dim respuesta As Boolean
			respuesta = Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, True, mensaje_error, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)

			If respuesta = False Then
				Throw New ApplicationException("No se pudo Insertar detalle del documento " & Doc_Origen & " del facturador " & Id_Obligado & " con el siguiente mensaje de inconsistencia: " & mensaje_error)
			End If

		Catch ex As Exception
			Throw ex
		End Try
	End Sub



	Private Shared Function GetFormaPago(ByVal Pformapago As Integer) As Integer

		Select Case Pformapago
			Case 1
				'Efectivo
				GetFormaPago = 10
			'Case 2
			'	'Cheque
			'	GetFormaPago = 20
			'Case 3
			'	'Transferencia bancaria
			'	GetFormaPago = 41
			'Case 4
			'	'Tarjeta crédito
			'	GetFormaPago = 54
			Case 2
				'Instrumento no definido(Por defecto para V2 cuando es a Credito)
				GetFormaPago = 1
			'Case 2
			'	'Factura electrónica esperando que el adquirente la ACEPTE
			'	GetFormaPago = 24
			'Case 9
			'	'Consignación bancaria
			'	GetFormaPago = 42
			'Case 2
			'	'Servicio de pago en línea
			'	GetFormaPago = 68
			Case 5
				'Contado V2
				GetFormaPago = 1
			Case 6
				'Credito V2
				GetFormaPago = 2
			Case Else
				'Factura electrónica esperando que el adquirente la ACEPTE
				GetFormaPago = 10
		End Select

		Return GetFormaPago
	End Function

	Private Shared Function GetTerminosPago(ByVal Pterminopago As Integer) As Integer

		Select Case Pterminopago
			Case 1
				'Fin de mes
				GetTerminosPago = 2
			Case 2
				'Fecha fija
				GetTerminosPago = 3
			Case 2
				'Pago contra entrega
				GetTerminosPago = 14
			Case 2
				'Factoring
				GetTerminosPago = 78
			Case Else
				'Fecha fija
				GetTerminosPago = 3
		End Select

		Return GetTerminosPago
	End Function

	''' <summary>
	''' Valida parametros activos de la Transaccion para gestionar los valores
	''' </summary>
	''' <param name="DocumentoFE">Objeto del documento Electronico que se esta procesando</param>
	''' <param name="TipoDoc">Indica el tipo de documento que se esta procesando</param>
	''' <param name="DocumentoG">Documento guardado en Bd</param>
	Public Shared Sub Parametros(ByRef DocumentoFE As Object, ByVal TipoDoc As Integer, ByVal DocumentoG As TblDocumentos)

		If TransaccionG.IntSumValaTotal = 1 Then
			If TransaccionG.IntValParametro1 = 1 Then
				GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro1, DocumentoG.IntValorPar1, TransaccionG.IntPorValParametro1, TransaccionG.StrDescDianVal1, TransaccionG.StrValParametro1, DocumentoG.IntSubtotal)
			End If
			If TransaccionG.IntValParametro2 = 1 Then
				GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro2, DocumentoG.IntValorPar2, TransaccionG.IntPorValParametro2, TransaccionG.StrDescDianVal2, TransaccionG.StrValParametro2, DocumentoG.IntSubtotal)
			End If
			If TransaccionG.IntValParametro3 = 1 Then
				GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro3, DocumentoG.IntValorPar3, TransaccionG.IntPorValParametro3, TransaccionG.StrDescDianVal3, TransaccionG.StrValParametro3, DocumentoG.IntSubtotal)
			End If
			If TransaccionG.IntValParametro4 = 1 Then
				GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro4, DocumentoG.IntValorPar4, TransaccionG.IntPorValParametro4, TransaccionG.StrDescDianVal4, TransaccionG.StrValParametro4, DocumentoG.IntSubtotal)
			End If

		End If

		If DocumentoG.IntIntereses > 0 Then
			GenerarValoresPar(DocumentoFE, TipoDoc, 2, DocumentoG.IntIntereses, 0, "", "Intereses", DocumentoG.IntSubtotal)
		End If

		If DocumentoG.IntFletes > 0 Then
			GenerarValoresPar(DocumentoFE, TipoDoc, 2, DocumentoG.IntFletes, 0, "", "Flete", DocumentoG.IntSubtotal)
		End If
		If Crearlog Then
			RegistroLog.EscribirLog(New Exception(" se Valida parametros activos de la Transaccion para gestionar los valores "), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
		End If
	End Sub

	''' <summary>
	''' Genera los valores segun parametros de la transaccion
	''' </summary>
	''' <param name="DocumentoFE">Objeto del documento Electronico que se esta procesando</param>
	''' <param name="TipoDoc">Indica el tipo de documento que se esta procesando</param>
	''' <param name="AplicaValor">opciones: 1 - Anticipos, 2 - Cargos, 3 - Descuentos, 99 - AIU</param>
	''' <param name="Valor">Valor ingresado en el documento</param>
	''' <param name="Porcentaje">Porcentaje que se aplico</param>
	''' <param name="CodDescuento">Codigo de Descuento DIAN solo para opcion de Descuento</param>
	''' <param name="Descripcion">Descripcion de la Aplicacion</param>
	Public Shared Sub GenerarValoresPar(ByRef DocumentoFE As Object, ByVal TipoDoc As Integer, ByVal AplicaValor As Integer, ByVal Valor As Decimal, ByVal Porcentaje As Decimal, ByVal CodDescuento As String, ByVal Descripcion As String, ByVal Subtotal As Decimal)

		Dim anticipo As Object
		Dim cargo As Object
		Dim descuento As Object

		If TipoDoc = 1 Then

			Try
				If DocumentoFE.Anticipos = Nothing Then
					DocumentoFE.Anticipos = New List(Of ServicioFactura.Anticipo)
				End If
			Catch ex As Exception
			End Try
			anticipo = New ServicioFactura.Anticipo

			Try
				If DocumentoFE.Cargos = Nothing Then
					DocumentoFE.Cargos = New List(Of ServicioFactura.Cargo)
				End If
			Catch ex As Exception
			End Try
			cargo = New ServicioFactura.Cargo

			Try
				If DocumentoFE.Descuentos = Nothing Then
					DocumentoFE.Descuentos = New List(Of ServicioFactura.Descuento)
				End If
			Catch ex As Exception
			End Try
			descuento = New ServicioFactura.Descuento

		ElseIf TipoDoc = 3 Then

			Try
				If DocumentoFE.Anticipos = Nothing Then
					DocumentoFE.Anticipos = New List(Of ServicioNotaCredito.Anticipo)
				End If
			Catch ex As Exception
			End Try
			anticipo = New ServicioNotaCredito.Anticipo

			Try
				If DocumentoFE.Cargos = Nothing Then
					DocumentoFE.Cargos = New List(Of ServicioNotaCredito.Cargo)
				End If
			Catch ex As Exception
			End Try
			cargo = New ServicioNotaCredito.Cargo

			Try
				If DocumentoFE.Descuentos = Nothing Then
					DocumentoFE.Descuentos = New List(Of ServicioNotaCredito.Descuento)
				End If
			Catch ex As Exception
			End Try
			descuento = New ServicioNotaCredito.Descuento

		Else

			Try
				If DocumentoFE.Anticipos = Nothing Then
					DocumentoFE.Anticipos = New List(Of ServicioNotaDebito.Anticipo)
				End If
			Catch ex As Exception
			End Try
			anticipo = New ServicioNotaDebito.Anticipo

			Try
				If DocumentoFE.Cargos = Nothing Then
					DocumentoFE.Cargos = New List(Of ServicioNotaDebito.Cargo)
				End If
			Catch ex As Exception
			End Try
			cargo = New ServicioNotaDebito.Cargo

			Try
				If DocumentoFE.Descuentos = Nothing Then
					DocumentoFE.Descuentos = New List(Of ServicioNotaDebito.Descuento)
				End If
			Catch ex As Exception
			End Try
			descuento = New ServicioNotaDebito.Descuento


		End If


		If AplicaValor = 1 Then
			anticipo.Codigo = DocumentoFE.Documento
			anticipo.Valor = Decimal.Round(Math.Abs(Valor), 6)
			DocumentoFE.Anticipos.Add(anticipo)
			DocumentoFE.ValorAnticipo += anticipo.Valor

		ElseIf AplicaValor = 2 Then

			cargo.Valor = Decimal.Round(Valor, 6)
			cargo.Porcentaje = Decimal.Round(Porcentaje * 100, 2)
			cargo.Descripcion = Descripcion
			DocumentoFE.Cargos.Add(cargo)
			DocumentoFE.ValorCargo += cargo.Valor

		ElseIf AplicaValor = 3 Then

			descuento.Codigo = CodDescuento
			descuento.Valor = Decimal.Round(Math.Abs(Valor), 6)
			If Porcentaje = 0 And descuento.Valor > 0 Then
				descuento.Porcentaje = Decimal.Round((descuento.Valor / Subtotal) * 100, 2)
			Else
				descuento.Porcentaje = Decimal.Round(Math.Abs(Porcentaje) * 100, 2)
			End If
			DocumentoFE.Descuentos.Add(descuento)
			DocumentoFE.ValorDescuento += descuento.Valor

		End If

		If Crearlog Then
			RegistroLog.EscribirLog(New Exception("Se Genera los valores segun parametros de la transaccion "), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
		End If
	End Sub

	Public Shared Sub CargarParametrosEnvio(ByVal PstrTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim StrUrlProvFacturaE As String = String.Empty

			Ambiente = Cl_FuncionesBD.GetTransaccionCampoInteger(PstrTransaccion, "IntEstadoFacturaE", obj_variables_globales)
			If Ambiente = 0 Then
				Cl_FuncionesForms.MensajeCritico("La Transacción no tiene configurada facturación electrónica")
				Exit Sub
			End If

			If Crearlog Then
				If Cl_Funciones.ValidarConexionInternet(True) Then
					RegistroLog.EscribirLog(New ApplicationException(String.Format("Se tiene conexion a internet")), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)
				End If
			End If


			If Not IsNothing(obj_variables_globales) Then
				obj_variables_globales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(1, Ambiente)
				StrUrlProvFacturaE = obj_variables_globales.StrUrlProvFacturaE
			Else
				Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(1, Ambiente)
				StrUrlProvFacturaE = Cl_VariablesGlobales.StrUrlProvFacturaE
			End If

			If StrUrlProvFacturaE = "" Then
				If Crearlog Then
					RegistroLog.EscribirLog(New Exception(String.Format("Error al obtener la ruta del servicio: peticion realizada a {0}; Ambiente:{1}", Cl_VariablesGlobales.StrUrlRutaCloudServices, Ambiente)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)

				End If
				Exit Sub

			Else
				If Crearlog Then
					RegistroLog.EscribirLog(New Exception(String.Format("Se obtiene la ruta del servicio {0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
				End If


				'obtiene la información de la transacción
				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PstrTransaccion, 0, obj_variables_globales)

				'convierte el DataTable al objeto
				TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

				If TransaccionG.IntTipoDocumentoElectronico = 0 Then
					Throw New ApplicationException("La Transacción no tiene configurado tipo de Documento Electrónico")
					Exit Sub
				End If

				'Se obtiene los datos de la empresa en FE
				Try
					DatosEmpresa = Ctl_Empresas.Obtener(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
					If Crearlog Then
						RegistroLog.EscribirLog(New Exception(String.Format("Se consulta la empresa en Plataforma Ruta: {0};  Empresa: {1}", Cl_VariablesGlobales.StrUrlProvFacturaE, DatosEmpresa.Identificacion & " " & DatosEmpresa.RazonSocial)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If
				Catch ex As Exception
					If Crearlog Then
						RegistroLog.EscribirLog(New Exception(String.Format("Error Consultando Empresa en {0}.  {1}", StrUrlProvFacturaE, ex.Message)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If
					Dim mensaje_error As String = String.Format("Error Consultando Empresa en {0}.  {1}", StrUrlProvFacturaE, ex.Message)

					If ex.InnerException IsNot Nothing Then
						mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
					End If

					'LogExcepcion.Guardar(New Exception(mensaje_error))
					Throw New ApplicationException(mensaje_error, ex.InnerException)
				End Try

				If DatosEmpresa.VersionDian = 0 Then
					Throw New ApplicationException("No se encontró información del Facturador Electrónico")
					Exit Sub
				ElseIf DatosEmpresa.VersionDian = 2 Then
					'Determinar la opcion de parametros que tiene y los valores que debe llenar
					Dim parametros As Boolean = True
					If TransaccionG.IntSumValaTotal = 1 Then
						If TransaccionG.IntValParametro1 = 1 And TransaccionG.IntAplicaValParametro1 = 0 Then
							parametros = False
						End If
						If TransaccionG.IntValParametro2 = 1 And TransaccionG.IntAplicaValParametro2 = 0 Then
							parametros = False
						End If
						If TransaccionG.IntValParametro3 = 1 And TransaccionG.IntAplicaValParametro3 = 0 Then
							parametros = False
						End If
						If TransaccionG.IntValParametro4 = 1 And TransaccionG.IntAplicaValParametro4 = 0 Then
							parametros = False
						End If
					End If
					If parametros = False Then
						Throw New ApplicationException("La Transacción no tiene configurado los valores de los parametros correctamente ")
						Exit Sub
					End If
					If TransaccionG.IntMandatario = 1 And TransaccionG.IntTerceroDet = 0 Then
						Throw New ApplicationException("La Transacción tiene configurado Mandatario y el Tercero del detalle no esta activo ")
						Exit Sub
					End If
				ElseIf DatosEmpresa.VersionDian = 1 And TransaccionG.IntTipoDocumentoElectronico = 4 Then
					Throw New ApplicationException("La Transacción configurada como contingencia no aplica para la version del facturador")
					Exit Sub
				End If

				Select Case DatosEmpresa.ValidacionVersion
					Case 1
						Dim Serial As String = Cl_FuncionesBD.GetRegistroCampoString("StrSerial", False)

						If Serial = String.Empty Or Not Serial.Count = 6 Then
							Cl_FuncionesBD.ActualizaValidacionesRegistro(1)
						End If
					Case 2
						Cl_FuncionesBD.ActualizaValidacionesRegistro(0)
				End Select
			End If
		Catch ex As Exception
			Throw ex

		End Try


	End Sub

	Public Shared Sub GenerarDocumentoRef(ByRef DocumentoFE As Object, ByVal TipoDoc As Integer, ByVal DocumentoG As TblDocumentos, ByVal TransaccionG As TblTransacciones)

		Try

			Dim despacho As Object = Nothing
			Dim recepcion As Object = Nothing
			Dim DocAdicional As Object = Nothing


			If TipoDoc = 1 Then

				If TransaccionG.IntDocRefDian <> 5 Then
					DocumentoFE.OrderReference = New ServicioFactura.ReferenciaAdicional
				End If

				If TransaccionG.InDespatchReference <> 5 Then
					DocumentoFE.DespatchDocument = New List(Of ServicioFactura.ReferenciaAdicional)
					despacho = New ServicioFactura.ReferenciaAdicional
				End If

				If TransaccionG.IntReceiptDocument <> 5 Then
					DocumentoFE.ReceiptDocument = New List(Of ServicioFactura.ReferenciaAdicional)
					recepcion = New ServicioFactura.ReferenciaAdicional
				End If

				If TransaccionG.IntAdditionalReference <> 5 Or DocumentoFE.TipoOperacion = 1 Then
					DocumentoFE.DocumentosReferencia = New List(Of ServicioFactura.ReferenciaAdicional)
					DocAdicional = New ServicioFactura.ReferenciaAdicional
				End If

			ElseIf TipoDoc = 2 Then

				If TransaccionG.IntDocRefDian <> 5 Then
					DocumentoFE.OrderReference = New ServicioNotaDebito.ReferenciaAdicional
				End If

				If TransaccionG.InDespatchReference <> 5 Then
					DocumentoFE.DespatchDocument = New List(Of ServicioNotaDebito.ReferenciaAdicional)
					despacho = New ServicioNotaDebito.ReferenciaAdicional
				End If

				If TransaccionG.IntReceiptDocument <> 5 Then
					DocumentoFE.ReceiptDocument = New List(Of ServicioNotaDebito.ReferenciaAdicional)
					recepcion = New ServicioNotaDebito.ReferenciaAdicional
				End If

				If TransaccionG.IntAdditionalReference <> 5 Then
					DocumentoFE.DocumentosReferencia = New List(Of ServicioNotaDebito.ReferenciaAdicional)
					DocAdicional = New ServicioNotaDebito.ReferenciaAdicional
				End If

			Else

				If TransaccionG.IntDocRefDian <> 5 Then
					DocumentoFE.OrderReference = New ServicioNotaCredito.ReferenciaAdicional
				End If

				If TransaccionG.InDespatchReference <> 5 Then
					DocumentoFE.DespatchDocument = New List(Of ServicioNotaCredito.ReferenciaAdicional)
					despacho = New ServicioNotaCredito.ReferenciaAdicional
				End If

				If TransaccionG.IntReceiptDocument <> 5 Then
					DocumentoFE.ReceiptDocument = New List(Of ServicioNotaCredito.ReferenciaAdicional)
					recepcion = New ServicioNotaCredito.ReferenciaAdicional
				End If

				If TransaccionG.IntAdditionalReference <> 5 Then
					DocumentoFE.DocumentosReferencia = New List(Of ServicioNotaCredito.ReferenciaAdicional)
					DocAdicional = New ServicioNotaCredito.ReferenciaAdicional
				End If

			End If

			If TransaccionG.IntDocRefDian <> 5 Then


				Select Case TransaccionG.IntDocRefDian
					Case 0
						DocumentoFE.OrderReference.Documento = DocumentoG.IntDocRef.ToString
					Case 1
						DocumentoFE.OrderReference.Documento = DocumentoG.StrReferencia1
					Case 2
						DocumentoFE.OrderReference.Documento = DocumentoG.StrReferencia2
					Case 3
						DocumentoFE.OrderReference.Documento = DocumentoG.StrReferencia3
					Case 4
						DocumentoFE.OrderReference.Documento = DocumentoG.IntPedido
				End Select

			End If

			If TransaccionG.InDespatchReference <> 5 Then

				'Valida si maneja documento despacho
				Select Case TransaccionG.InDespatchReference
					Case 0
						despacho.Documento = DocumentoG.IntDocRef.ToString
					Case 1
						despacho.Documento = DocumentoG.StrReferencia1
					Case 2
						despacho.Documento = DocumentoG.StrReferencia2
					Case 3
						despacho.Documento = DocumentoG.StrReferencia3
					Case 4
						despacho.Documento = DocumentoG.IntPedido
				End Select

				DocumentoFE.DespatchDocument.Add(despacho)

			End If


			If TransaccionG.IntReceiptDocument <> 5 Then

				'Valida si maneja documento despacho
				Select Case TransaccionG.IntReceiptDocument
					Case 0
						recepcion.Documento = DocumentoG.IntDocRef.ToString
					Case 1
						recepcion.Documento = DocumentoG.StrReferencia1
					Case 2
						recepcion.Documento = DocumentoG.StrReferencia2
					Case 3
						recepcion.Documento = DocumentoG.StrReferencia3
					Case 4
						recepcion.Documento = DocumentoG.IntPedido
				End Select

				DocumentoFE.ReceiptDocument.Add(recepcion)

			End If

			If TransaccionG.IntAdditionalReference <> 5 Or DocumentoFE.TipoOperacion = 1 Then

				'Valida si maneja documento despacho
				Select Case TransaccionG.IntAdditionalReference
					Case 0
						DocAdicional.Documento = DocumentoG.IntDocRef.ToString
					Case 1
						DocAdicional.Documento = DocumentoG.StrReferencia1
					Case 2
						DocAdicional.Documento = DocumentoG.StrReferencia2
					Case 3
						DocAdicional.Documento = DocumentoG.StrReferencia3
					Case 4
						DocAdicional.Documento = DocumentoG.IntPedido
					Case 5
						DocAdicional.Documento = String.Format("{0}{1}", TransaccionG.StrPrefijo, DocumentoG.IntDocumento)
				End Select
				If (TransaccionG.IntFechaAdditionalReference <> 0) Then
					Select Case TransaccionG.IntFechaAdditionalReference
						Case 1
							DocAdicional.FechaReferencia = DocumentoG.DatFecha1
						Case 2
							DocAdicional.FechaReferencia = DocumentoG.DatFecha2
						Case 3
							DocAdicional.FechaReferencia = DocumentoG.DatFecha3
						Case 4
							DocAdicional.FechaReferencia = DocumentoG.DatFecha4
					End Select
				Else
					DocAdicional.FechaReferencia = DocumentoG.DatFecha
				End If
				If ((String.IsNullOrEmpty(DocAdicional.Documento) Or DocAdicional.Documento = "0") And DocumentoFE.TipoOperacion = 1) Then
					Throw New ApplicationException("El documento adicional para el tipo de documento electónico Contingencia debe tener informacion")
					Exit Sub
				End If

				If (String.IsNullOrEmpty(DocumentoG.StrConceptoDocAdicional) Or DocumentoG.StrConceptoDocAdicional = "0") Then
					DocAdicional.CodigoReferencia = "03"
				Else
					DocAdicional.CodigoReferencia = DocumentoG.StrConceptoDocAdicional
				End If

				DocumentoFE.DocumentosReferencia.Add(DocAdicional)

			End If

		Catch ex As Exception
			Throw ex
		End Try

	End Sub


	Public Shared Sub Campos_Adicionales(ByRef Detalledoc As Object, ByVal TipoDoc As Integer, ByVal Detalle As DataTable, ByVal i As Integer, ByVal transporte As Boolean)

		Dim campo_lote As Object
		Dim campo_serie As Object
		Dim campo_serie1 As Object
		Dim campo_serie2 As Object
		Dim campo_serie3 As Object
		Dim campo_talla As Object
		Dim campo_color As Object


		If TipoDoc = 1 Then

			Detalledoc.CamposAdicionales = New List(Of ServicioFactura.CampoValor)
			campo_lote = New ServicioFactura.CampoValor
			campo_serie = New ServicioFactura.CampoValor
			campo_serie1 = New ServicioFactura.CampoValor
			campo_serie2 = New ServicioFactura.CampoValor
			campo_serie3 = New ServicioFactura.CampoValor
			campo_talla = New ServicioFactura.CampoValor
			campo_color = New ServicioFactura.CampoValor
		ElseIf TipoDoc = 2 Then

			Detalledoc.CamposAdicionales = New List(Of ServicioNotaDebito.CampoValor)
			campo_lote = New ServicioNotaDebito.CampoValor
			campo_serie = New ServicioNotaDebito.CampoValor
			campo_serie1 = New ServicioNotaDebito.CampoValor
			campo_serie2 = New ServicioNotaDebito.CampoValor
			campo_serie3 = New ServicioNotaDebito.CampoValor
			campo_talla = New ServicioNotaDebito.CampoValor
			campo_color = New ServicioNotaDebito.CampoValor
		Else

			Detalledoc.CamposAdicionales = New List(Of ServicioNotaCredito.CampoValor)
			campo_lote = New ServicioNotaCredito.CampoValor
			campo_serie = New ServicioNotaCredito.CampoValor
			campo_serie1 = New ServicioNotaCredito.CampoValor
			campo_serie2 = New ServicioNotaCredito.CampoValor
			campo_serie3 = New ServicioNotaCredito.CampoValor
			campo_talla = New ServicioNotaCredito.CampoValor
			campo_color = New ServicioNotaCredito.CampoValor
		End If

		If TransaccionG.IntLote = 1 And transporte = False Then
			campo_lote.Valor = Detalle.Rows(i)("Lote")
			campo_lote.Descripcion = Cl_VariablesGlobales.DesLote
			Detalledoc.CamposAdicionales.add(campo_lote)
		End If

		If TransaccionG.IntManSerie = 1 And TransaccionG.IntIncrementaSerie = 0 And transporte = False Then
			campo_serie.Valor = Detalle.Rows(i)("Serie")
			campo_serie.Descripcion = Cl_VariablesGlobales.Serie
			Detalledoc.CamposAdicionales.add(campo_serie)
		End If

		If TransaccionG.IntManSerie1 = 1 Then
			campo_serie1.Valor = Detalle.Rows(i)("Serie1")
			campo_serie1.Descripcion = Cl_VariablesGlobales.Serie1
			If transporte = True Then
				campo_serie1.Descripcion = "01"
				Detalledoc.CamposAdicionales.add(campo_serie1)
			Else
				If Not String.IsNullOrWhiteSpace(campo_serie1.Valor) And campo_serie1.Valor <> "0" Then
					Detalledoc.CamposAdicionales.add(campo_serie1)
				End If

			End If
		End If

		If TransaccionG.IntManSerie2 = 1 Then
			campo_serie2.Valor = Detalle.Rows(i)("Serie2")
			campo_serie2.Descripcion = Cl_VariablesGlobales.Serie2
			If transporte = True Then
				campo_serie2.Descripcion = "02"
				Detalledoc.CamposAdicionales.add(campo_serie2)
				campo_serie3.Descripcion = "03"
				Detalledoc.CamposAdicionales.add(campo_serie3)
			Else
				If Not String.IsNullOrWhiteSpace(campo_serie2.Valor) And campo_serie2.Valor <> "0" Then
					Detalledoc.CamposAdicionales.add(campo_serie2)
				End If

			End If

		End If

		If TransaccionG.IntManSerie3 = 1 And transporte = False Then
			campo_serie3.Valor = Detalle.Rows(i)("Serie3")
			campo_serie3.Descripcion = Cl_VariablesGlobales.Serie3
			Detalledoc.CamposAdicionales.add(campo_serie3)
		End If

		If TransaccionG.IntTalla = 1 And transporte = False Then
			campo_talla.Valor = Detalle.Rows(i)("Talla")
			campo_talla.Descripcion = Cl_VariablesGlobales.DesTalla
			Detalledoc.CamposAdicionales.add(campo_talla)
		End If

		If TransaccionG.IntColor = 1 And transporte = False Then
			campo_color.Valor = Detalle.Rows(i)("Color")
			campo_color.Descripcion = Cl_VariablesGlobales.DesColor
			Detalledoc.CamposAdicionales.add(campo_color)
		End If



	End Sub


	Public Sub ValidaCrearLog()
		If Forma.ChkLog.Checked Then
			Crearlog = True
		Else
			Crearlog = False
		End If
	End Sub


	Public Shared Sub CrearRegistroGestionDocumental(ByVal PstrTransaccion As String, PintDocumento As Long, ByVal PstrTercero As String, ByVal PstrDccRef As String, ByVal PStrRUta As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSQL As String = ""
		Dim TipoDocumento As String = "0"
		Dim ClaseDocumento As String = "0"

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim TipoDocGestionDocumental As String = Cl_VariablesGlobales.TipoDocGestionDocumental
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			TipoDocGestionDocumental = obj_variables_globales.TipoDocGestionDocumental
		End If

		Try
			StrSQL = "Delete from  TblGestionDocumentos"
			StrSQL += " Where intempresa = " & EmpresaActual
			StrSQL += " And inttransaccion = '" & PstrTransaccion & "'"
			StrSQL += " And intdocumento = " & PintDocumento
			Cl_Funciones.EjecutaInstruccion(StrSQL, 1, obj_variables_globales)

			If String.IsNullOrEmpty(PStrRUta) Then
				Exit Sub
			End If
			StrSQL = "INSERT INTO TblGestionDocumentos (IntEmpresa,StrDocumento, StrTipoDoc , StrTercero, StrArchivo, DatFecha , IntTransaccion, IntDocumento)" & vbCrLf

			StrSQL += "SELECT " & EmpresaActual & vbCrLf
			StrSQL += " ,'Factura " & PstrDccRef & "'" & vbCrLf
			StrSQL += " ,'" & TipoDocGestionDocumental & "'" & vbCrLf
			StrSQL += " ,'" & PstrTercero & "'" & vbCrLf
			StrSQL += " ,'" & PStrRUta & "'" & vbCrLf
			StrSQL += ", '" & DateTime.Now() & "'" & vbCrLf
			StrSQL += " ,'" & PstrTransaccion & "'" & vbCrLf
			StrSQL += " ," & PintDocumento & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSQL, 1, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try

	End Sub



	''' <summary>
	''' Proceso para Generar Facturacion Electronica
	''' </summary>
	''' <param name="DtFacturaE">Datatable de los documentos seleccionados para enviar</param>
	''' <param name="PTransaccionG">Tbl de la transaccion</param>
	Public Shared Sub GeneraFacturaE(ByVal DtFacturaE As DataTable, ByVal PTransaccionG As TblTransacciones, ByVal VersionDian As Integer, ByVal PinSoftware As String, ByVal Ident_Obligado As String, ByVal BolCrearLog As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = String.Empty
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Dim error_impresion As Boolean = False

		If PTransaccionG.IntFormatoFactura > 0 Then

			'Genera el informe en PDF

			EstablecerFormatoImpresion(0, PTransaccionG.IntFormatoFactura, True, obj_variables_globales)

			If BolCrearLog Then
				RegistroLog.EscribirLog(New Exception("Se inica proceso de creacion de cufes"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If
			CalculoCufe(DtFacturaE, PTransaccionG, VersionDian, PinSoftware, Ident_Obligado, BolCrearLog, obj_variables_globales)

			For i = 0 To DtFacturaE.Rows.Count - 1

				'obtiene la información del Documento
				Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", PTransaccionG.IntIdTransaccion, DtFacturaE.Rows(i)("Documento"), obj_variables_globales)
				'convierte el DataTable al objeto
				Dim DocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

				Try
					ProcesosImprimirDoc(0, "", PTransaccionG.IntFormatoFactura, DocumentoG, PTransaccionG, ActualizaVal(0), True, Reporte(NumF), SubReporteDetalleDoc(NumF), SubReporteAnexo(NumF), obj_variables_globales)
					'se valida si el formato esta cargado
					Do While FormatoCargado(0) = False
						RegistroLog.EscribirLog(New Exception("no se realizo la carga del formato correctamente"), MensajeCategoria.Auditoria, MensajeTipo.Error, MensajeAccion.consulta)
						EstablecerFormatoImpresion(0, PTransaccionG.IntFormatoFactura, True, obj_variables_globales)
					Loop
					'se setea la ruta de exportacion para evitar si hay error en la generacion no quede asignada
					Cl_Informes.RutaExp = ""
					informe.ImprimeDocumentoSubReporte1(Cl_FuncionesDoc.GetSqlDoc(DocumentoG, PTransaccionG, PTransaccionG.IntFormatoFactura, False, obj_variables_globales), Cl_FuncionesDoc.GetSqlDetalleDoc(DocumentoG, PTransaccionG, "", Agrupa(0), PTransaccionG.IntFormatoFactura, AgrupaDetalle(0), obj_variables_globales), Cl_FuncionesDoc.GetSqlAnexoDoc(0, PTransaccionG.IntFormatoFactura, DocumentoG, PTransaccionG, 0, obj_variables_globales), Reporte(0), SubReporteDetalleDoc(0), SubReporteAnexo(0), ImprimeAnexo(0), 3, DocumentoG.IntDocumento, PTransaccionG.IntFormatoFactura, New ArrayList(), PTransaccionG.IntIdTransaccion, False, False, True, obj_variables_globales)

					ProcesosImprimirDoc(0, "", PTransaccionG.IntFormatoFactura, DocumentoG, PTransaccionG, ActualizaVal(0), False, Reporte(NumF), SubReporteDetalleDoc(NumF), SubReporteAnexo(NumF), obj_variables_globales)


				Catch ex As Exception
					'Codigo unico del mensaje de error
					Select Case Runtime.InteropServices.Marshal.GetHRForException(ex)
						Case -2147024829
							Cl_FuncionesForms.MensajeCritico("No se tiene Acceso a la ruta donde se almacenará los Documentos")
						Case -2147024893
							Cl_FuncionesForms.MensajeCritico(ex.Message & " para la creación del PDF de la factura electrónica")
						Case -2147023570
							Cl_FuncionesForms.MensajeCritico(ex.Message & " para crear el PDF en la Ruta:" & Cl_VariablesGlobales.RutaDocumentos)
						Case Else
							'Cl_Funciones.DesplegarError(ex)
					End Select

					RegistroLog.EscribirLog(ex, MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta, String.Format("Proceso de impresion Transaccion: {0}, Documento: {1}", DocumentoG.IntTransaccion, DocumentoG.IntDocumento))

					'StrSql = "Delete From TblFacturaE" & vbCrLf
					StrSql = "Update TblFacturaE" & vbCrLf
					StrSql += "Set Strmensaje ='" & ex.Message & "'" & vbCrLf
					StrSql += ", IntEnviar =" & 0 & vbCrLf
					StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
					StrSql += "And IntTransaccion ='" & DocumentoG.IntTransaccion & "'" & vbCrLf
					StrSql += "And IntDocumento ='" & DocumentoG.IntDocumento & "'" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

					'DtFacturaE.Rows.RemoveAt(i)
					DtFacturaE.Rows(i)("Mensaje") = ex.Message
					DtFacturaE.Rows(i)("Enviar") = False
					error_impresion = True

					If DtFacturaE.Rows.Count = 1 Then
						'Throw ex
						Exit Sub
					End If

					'Exit Sub
				End Try

				If Cl_Informes.RutaExp = "" Then
					Cl_FuncionesForms.MensajeAdvertencia("No se pudo realizar la Generación del PDF.")
				Else

					'Actualiza la ruta del PDF creado.
					StrSql = "Update TblFacturaE" & vbCrLf
					StrSql += "Set StrRutaPDF ='" & Cl_Informes.RutaExp & "'" & vbCrLf
					StrSql += ", Strmensaje ='" & "'" & vbCrLf
					StrSql += "From TblFacturaE" & vbCrLf
					StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
					StrSql += "And IntTransaccion ='" & DocumentoG.IntTransaccion & "'" & vbCrLf
					StrSql += "And IntDocumento ='" & DocumentoG.IntDocumento & "'" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
					DtFacturaE.Rows(i)("RutaPDF") = Cl_Informes.RutaExp
					DtFacturaE.Rows(i)("Mensaje") = ""
					'End If
				End If




				'Actuliza el campo de retención en la fuente cuando es Cero
				'Modificación por la Facturación Electrónica
				If DocumentoG.IntRetFte = 0 And PTransaccionG.IntFactura = 1 And PTransaccionG.IntPuntoVenta = 0 And DtFacturaE.Rows(i)("Enviar") = True Then
					Cl_FuncionesBD.ActualizaDocumentoDetalleCampoDouble(PTransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, "IntReteFte", 0, obj_variables_globales)
				End If
			Next

			'Valido si la transaccion genera anexos y Tiene Facturacion Electronica
			If PTransaccionG.IntManejaAnexos = 1 Then
				AnexoFacturaE(DtFacturaE, PTransaccionG, obj_variables_globales)
			End If

		Else
			Cl_FuncionesForms.MensajeAdvertencia("La transacción no tiene formato asociado.")
		End If



	End Sub
	Public Shared Sub ProcesosImprimirDoc(ByVal NumRep As Byte, ByVal PCondicionDet As String, ByVal IntFormato As Integer, ByRef PDocumentoG As TblDocumentos, ByRef PTransaccionG As TblTransacciones, ByVal PActualizaVal As Byte, ByVal PProcesoInicial As Boolean, ByRef PReporte As InformeDocumentosHgi, ByRef PSubReporteDetalleDoc As SubInformeDetalleDoc, ByRef PSubReporteAnexo As SubInformeCartera, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim dt As DataTable = New DataTable()

		Try
			'se valida si los procesos  a realizar es los que se ejecutan antes de imprimir o despues de imprimir
			If PProcesoInicial Then
				'Actualiza los valores del documentop con las valores del documento cuando tiene actualiza valores
				If PActualizaVal = 1 Then
					Call Cl_FuncionesDoc.ActualizaDocValores(PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, 1, obj_variables_globales)
				End If
			Else

				'Valida si se tiene documento de pedido descargado.
				If PDocumentoG.IntPedido <> "0" Then
					Dim TransPedido As String = Cl_FuncionesBD.GetTransaccionCampoString(PDocumentoG.IntTransaccion, "intTransaccionPedido", obj_variables_globales)
					Dim docPedido As String = PDocumentoG.IntPedido

					'consulta si el documento tiene caso
					dt = Cl_FuncionesBD.GetCasoDocumentos(TransPedido, docPedido)
					If dt.Rows.Count > 0 Then
						ActualizaEstadoCaso(dt.Rows(0)("IntIdEvento"))
						Cl_FuncionesBD.ActualizaDocumentoCampoString(TransPedido, docPedido, "Datfecha2", Date.Now.Date(), obj_variables_globales)
					End If
				End If


				If Cl_FuncionesBD.GetTransaccionCampoByte(PDocumentoG.IntTransaccion, "IntEmailAuto", obj_variables_globales) = 1 Then
					informe.ImprimeDocumentoParaEnvio(IntFormato, Cl_FuncionesDoc.GetSqlDoc(PDocumentoG, PTransaccionG, IntFormato, True, obj_variables_globales), Cl_FuncionesDoc.GetSqlDetalleDoc(PDocumentoG, PTransaccionG, PCondicionDet, Agrupa(NumRep), IntFormato, AgrupaDetalle(NumRep), obj_variables_globales), Cl_FuncionesDoc.GetSqlAnexoDoc(NumRep, IntFormato, PDocumentoG, PTransaccionG, 0, obj_variables_globales), PReporte, PSubReporteDetalleDoc, PSubReporteAnexo, 1, 4, PDocumentoG.StrTercero, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, "", obj_variables_globales)
				End If


			End If





		Catch ex As Exception
			RegistroLog.EscribirLog(ex, MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta, String.Format("ProcesosImprimirDoc el Formato: {0}, Transaccion: {1}, Documento: {2}", IntFormato, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento))
			Throw ex
		End Try
	End Sub



	''' <summary>
	''' Actualiza el estado del caso
	''' </summary>
	''' <param name="NumCaso">Número de Caso</param>
	''' <remarks></remarks>
	Public Shared Sub ActualizaEstadoCaso(ByVal NumCaso As String)
		Dim Sql As String = ""
		If Cl_FuncionesBD.ValidaEditarCaso(NumCaso) = False Then
			Exit Sub
		End If
		Dim Dt As New DataTable
		Dt = Cl_FuncionesBD.GetCaso(NumCaso)
		Cl_FuncionesBD.CreaDetalleEvento(NumCaso, True, Dt.Rows(0)("IntNivel"), Dt.Rows(0)("IntEstado"), Dt.Rows(0)("StrTipoEvento"), "")

		Try
			Sql = "Update TblEventos" & vbCrLf
			Sql += "Set IntEstado=" & Cl_FuncionesBD.GetEmpresaCampoInteger("TblEstadosCierre") & vbCrLf
			If Cl_FuncionesBD.GetEstadoCampoString(Cl_FuncionesBD.GetEmpresaCampoInteger("TblEstadosCierre"), "IntEditar") = "0" Then
				Sql += ", DatFechaCerro = '" & Date.Now & "'" & vbCrLf
				Sql += ", DatFechaUltAct = '" & Date.Now & "'" & vbCrLf
			End If
			Sql += ",StrUsuarioCerro = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Sql += "Where IntIdEvento = " & NumCaso & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Sql, 1)
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Proceso para generar los Anexos de la Factura Electronica
	''' </summary>
	''' <param name="PTransaccionG">Objeto Bd de trnasaccion del proceso</param>
	''' <param name="DtFacturaE">Datatable de los documentos a generar</param>
	Public Shared Sub AnexoFacturaE(ByVal DtFacturaE As DataTable, ByVal PTransaccionG As TblTransacciones, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim StrSql As String = String.Empty
		Dim Lector As New DataTable
		Dim Cmd As New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim Pformato As Integer
		Dim PLinea As String
		Dim J As Integer
		Dim Forma = New Form
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim RutaDocumentos As String = Cl_VariablesGlobales.RutaDocumentos
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			RutaDocumentos = obj_variables_globales.RutaDocumentos
		End If


		StrSql = Cl_FuncionesBD.GetTblFormatosTransaccion(PTransaccionG.IntIdTransaccion, obj_variables_globales)
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1", True, obj_variables_globales).Tables("TB1")


		'recorro segun la cantidad de formatos que tenga
		For J = 0 To Lector.Rows.Count - 1

			Pformato = Lector.Rows(J)("Formato")
			Try
				PLinea = Lector.Rows(J)("Linea")
			Catch ex As Exception
				PLinea = String.Empty
			End Try


			Dim informe2 As Cl_Informes = New Cl_Informes(New Form)
			EstablecerFormatoImpresion(0, Pformato, True, obj_variables_globales)

			For i = 0 To DtFacturaE.Rows.Count - 1


				If DtFacturaE.Rows(i)("Enviar") = True Then

					Dim cont As Integer = 0

					'obtiene la información del Documento
					Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", PTransaccionG.IntIdTransaccion, DtFacturaE.Rows(i)("Documento"), obj_variables_globales)
					'convierte el DataTable al objeto
					Dim DocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()


					If Cl_FuncionesBD.GetDocumentoRegistros(PTransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, PLinea, obj_variables_globales) > 0 Then

						Try
							cont += 1
							'En el numero del documento hay que poner la variable incrmentable del for para que el nombre sea diferente
							informe2.ImprimeDocumentoSubReporte1(Cl_FuncionesFormatos.GetSqlDocumentos(PTransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, Pformato, False, obj_variables_globales), Cl_FuncionesFormatos.GetSqlDetDoc(PTransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, "", 0, Pformato, AgrupaDetalle(0), obj_variables_globales), Cl_FuncionesFormatos.GetSqlAnexo(Forma, 0, Pformato, PTransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, obj_variables_globales), Reporte(0), SubReporteDetalleDoc(0), SubReporteAnexo(0), ImprimeAnexo(0), 2, String.Format("{0} - {1}", DocumentoG.IntDocumento, cont), Pformato, New ArrayList(), PTransaccionG.IntIdTransaccion, False, False, True, obj_variables_globales)

						Catch ex As Exception
							'Codigo unico del mensaje de error
							Select Case Runtime.InteropServices.Marshal.GetHRForException(ex)
								Case -2147024829
									Cl_FuncionesForms.MensajeCritico("No se tiene Acceso a la ruta donde se almacenará los Documentos")
								Case -2147024893
									Cl_FuncionesForms.MensajeCritico(ex.Message & " para la creación del PDF de la factura electrónica")
								Case -2147023570
									Cl_FuncionesForms.MensajeCritico(ex.Message & " para crear el PDF en la Ruta:" & RutaDocumentos)
								Case Else
									Cl_Funciones.DesplegarError(ex)
							End Select

							StrSql = "Delete From TblFacturaE" & vbCrLf
							StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
							StrSql += "And IntTransaccion ='" & PTransaccionG.IntIdTransaccion & "'" & vbCrLf
							StrSql += "And IntDocumento ='" & DocumentoG.IntDocumento & "'" & vbCrLf

							Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

							Exit Sub
						End Try

						'Creo el registro en BD
						StrSql = "INSERT INTO TblDocumentosAnexos (IntEmpresa, IntTransaccion, IntDocumento, StrArchivo) " & vbCrLf
						StrSql += "SELECT '" & EmpresaActual & "'" & vbCrLf
						StrSql += ",'" & DocumentoG.IntTransaccion & "'" & vbCrLf
						StrSql += ",'" & DocumentoG.IntDocumento & "'" & vbCrLf
						StrSql += ",'" & Cl_Informes.RutaExp & "'" & vbCrLf

						Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)

					End If

				End If

			Next

		Next J




	End Sub

	''' <summary>
	''' Proceso para hacer el calculo del CUFE
	''' </summary>
	''' <param name="DtFacturaE"></param>
	''' <param name="PTransaccionG"></param>
	Private Shared Sub CalculoCufe(ByVal DtFacturaE As DataTable, ByVal PTransaccionG As TblTransacciones, ByVal VersionDian As Integer, ByVal PinSoftware As String, ByVal Ident_Obligado As String, ByVal BolCrearLog As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = String.Empty
		Dim ambiente_Dian As String
		Dim ListaRespuesta As List(Of HGInetFeAPI.ServicioDocumento.DocumentoCufe) = New List(Of HGInetFeAPI.ServicioDocumento.DocumentoCufe)
		Dim total As Decimal
		Dim doc As Integer = 0
		Try
			Dim StrUrlProvFacturaE As String = Cl_VariablesGlobales.StrUrlProvFacturaE

			If Not IsNothing(obj_variables_globales) Then
				StrUrlProvFacturaE = obj_variables_globales.StrUrlProvFacturaE
			End If

			For i = 0 To DtFacturaE.Rows.Count - 1

				doc = 0
				'obtiene la información del Documento
				Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", PTransaccionG.IntIdTransaccion, DtFacturaE.Rows(i)("Documento"), obj_variables_globales)
				'convierte el DataTable al objeto
				Dim PDocumentoG As TblDocumentos = Documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()

				doc = PDocumentoG.IntDocumento

				'obtiene la información del Tercero
				Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", PDocumentoG.StrTercero, 0, obj_variables_globales)
				'convierte el DataTable al objeto
				Dim TerceroG As TblTerceros = TTercero.DataTableToList(Of TblTerceros)().FirstOrDefault()

				Dim TipoId As String = Cl_FuncionesBD.GetTipoDoc(TerceroG.StrTipoId)
				'se hace la validacion si dentro del los parametros existe alguno que sea anticipo
				If PTransaccionG.IntAplicaValParametro1 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro1 Then
					total = Decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar1 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00D
				Else
					If PTransaccionG.IntAplicaValParametro2 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro2 Then
						total = Decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar2 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00D
					Else
						If PTransaccionG.IntAplicaValParametro3 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro3 Then
							total = Decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar3 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00D
						Else
							If PTransaccionG.IntAplicaValParametro4 = 1 And TransaccionG.IntSumValaTotal = 1 And TransaccionG.IntValParametro4 Then
								total = Decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar4 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00D
							Else
								total = Decimal.Round(PDocumentoG.IntTotal, 2, MidpointRounding.AwayFromZero) + 0.00D

							End If
						End If
					End If
				End If


				Dim subtotal As Decimal = Decimal.Round(PDocumentoG.IntSubtotal, 2, MidpointRounding.AwayFromZero) + 0.00D
				Dim iva As Decimal
				If PTransaccionG.IntIva = 1 Then
					iva = Cl_FuncionesBD.GetDocumentoIvaCalc(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, "0", obj_variables_globales)
					iva = Decimal.Round(iva, 2, MidpointRounding.AwayFromZero) + 0.00D
				Else
					iva = Decimal.Round(PDocumentoG.IntIva, 2, MidpointRounding.AwayFromZero) + 0.00D
				End If

				Dim imp1 As Decimal = Decimal.Round(PDocumentoG.IntVrImpuesto1, 2, MidpointRounding.AwayFromZero) + 0.00D
				'Se debe informar es ICA "Impuesto de Industria, Comercio y Aviso" 
				Dim ica As Decimal = Decimal.Round(0, 2) + 0.00D 'Decimal.Round(PDocumentoG.IntRetIca, 2)
				Dim CufeFactura As String = ""
				'se hace validacion si es nota  debito o credito para que consulte el cufe de la factura
				If PTransaccionG.IntTipoDocumentoElectronico = 2 Or PTransaccionG.IntTipoDocumentoElectronico = 3 Then
					CufeFactura = Cl_FuncionesBD.GetDocumentoCampoString(PDocumentoG.IntTranAux.ToString(), PDocumentoG.IntDocRef, "StrFacturaECufe", obj_variables_globales)
				End If

				If CufeFactura = "" Then
					CufeFactura = "0"
				End If
				If PTransaccionG.StrClaveTecnicaDIAN = "" Then
					PTransaccionG.StrClaveTecnicaDIAN = "0"
				End If

				'Se hace validacion si se maneja el Val1 para el calculo de AIU
				If PTransaccionG.IntValParametro1 = 1 And PTransaccionG.IntAplicaValParametro1 = 99 And PTransaccionG.IntSumValaTotal Then
					subtotal += Decimal.Round(PDocumentoG.IntValorPar1, 2, MidpointRounding.AwayFromZero)
				End If

				'Valida a que ambiente de la DIAN en V2 se envia el documento y lo determina plataforma FE
				If Cl_VariablesGlobales.StrUrlProvFacturaE.Contains("app") Then
					ambiente_Dian = "1"
				Else
					ambiente_Dian = "2"
				End If

				'Enviar los documentos creados
				If PTransaccionG.IntTipoDocumentoElectronico = 1 Or PTransaccionG.IntTipoDocumentoElectronico = 4 Or PTransaccionG.IntTipoDocumentoElectronico = 5 Then
					'Tipo Factura

					Dim hora As DateTime = PDocumentoG.DatFechaGra
					Dim fecha_doc As DateTime = New DateTime(PDocumentoG.DatFecha.Year, PDocumentoG.DatFecha.Month, PDocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second)

					'Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
					CalculoImpconsumoCUFE(imp1, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)

					Dim fecha As String = fecha_doc.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet)
					Dim hora_ As String = fecha_doc.AddHours(5).ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_hora_zona)
					Dim fec_hor As String = String.Format("{0}{1}", fecha, hora_)

					Dim documento_cufe As HGInetFeAPI.ServicioDocumento.DocumentoCufe = New HGInetFeAPI.ServicioDocumento.DocumentoCufe()
					documento_cufe.Documento = PDocumentoG.IntDocumento
					documento_cufe.Prefijo = PTransaccionG.StrPrefijo
					If (PTransaccionG.IntTipoDocumentoElectronico <> 4) Then
						documento_cufe.ClaveTecnica = PTransaccionG.StrClaveTecnicaDIAN
					Else
						documento_cufe.ClaveTecnica = PinSoftware
					End If

					documento_cufe.Fecha = fecha_doc
					documento_cufe.DocumentoTipo = 1
					documento_cufe.IdVersionDian = VersionDian
					documento_cufe.IdentificacionAdquiriente = PDocumentoG.StrTercero.Trim
					documento_cufe.IdentificacionObligado = Ident_Obligado
					documento_cufe.DataKey = getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
					documento_cufe.ValorSubtotal = subtotal
					documento_cufe.ValorIva = iva
					documento_cufe.ValorIca = ica
					documento_cufe.ValorImpuestoConsumo = imp1
					documento_cufe.Total = total

					ListaRespuesta.Add(documento_cufe)

					'PDocumentoG.StrFacturaECufe = LibreriaGlobalHGInet.HgiNet.Controladores.Ctl_CalculoCufe.CufeFacturaV2(PTransaccionG.StrClaveTecnicaDIAN,
					'                                                                                                      PTransaccionG.StrPrefijo,
					'                                                                                                      PDocumentoG.IntDocumento.ToString(),
					'                                                                                                      fec_hor,Ident_Obligado,
					'                                                                                                      ambiente_Dian, PDocumentoG.StrTercero,
					'                                                                                                      total, subtotal, iva,
					'                                                                                                      imp1, ica,True)


				ElseIf PTransaccionG.IntTipoDocumentoElectronico = 3 Or PTransaccionG.IntTipoDocumentoElectronico = 9 Or PTransaccionG.IntTipoDocumentoElectronico = 10 Or PTransaccionG.IntTipoDocumentoElectronico = 11 Then
					'Tipo Nota Crédito

					'Falta agregar pin_sw por la clave tecnica
					Dim hora As DateTime = PDocumentoG.DatFechaGra
					Dim fecha_doc As DateTime = New DateTime(PDocumentoG.DatFecha.Year, PDocumentoG.DatFecha.Month, PDocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second)

					'Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
					CalculoImpconsumoCUFE(imp1, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)


					Dim fecha As String = fecha_doc.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet)
					Dim hora_ As String = fecha_doc.AddHours(5).ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_hora_zona)
					Dim fec_hor As String = String.Format("{0}{1}", fecha, hora_)

					Dim documento_cufe As HGInetFeAPI.ServicioDocumento.DocumentoCufe = New HGInetFeAPI.ServicioDocumento.DocumentoCufe()
					documento_cufe.Documento = PDocumentoG.IntDocumento
					documento_cufe.Prefijo = PTransaccionG.StrPrefijo
					documento_cufe.ClaveTecnica = PinSoftware
					documento_cufe.Fecha = fecha_doc
					documento_cufe.DocumentoTipo = 3 'PTransaccionG.IntTipoDocumentoElectronico
					documento_cufe.IdVersionDian = VersionDian
					documento_cufe.IdentificacionAdquiriente = PDocumentoG.StrTercero
					documento_cufe.IdentificacionObligado = Ident_Obligado
					documento_cufe.DataKey = getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
					documento_cufe.ValorSubtotal = subtotal
					documento_cufe.ValorIva = iva
					documento_cufe.ValorIca = ica
					documento_cufe.ValorImpuestoConsumo = imp1
					documento_cufe.Total = total

					ListaRespuesta.Add(documento_cufe)

					'PDocumentoG.StrFacturaECufe = LibreriaGlobalHGInet.HgiNet.Controladores.Ctl_CalculoCufe.CufeNotaCreditoV2(PinSoftware,
					'                                                                                                      PTransaccionG.StrPrefijo,
					'                                                                                                      PDocumentoG.IntDocumento.ToString(),
					'                                                                                                      fec_hor,Ident_Obligado,
					'                                                                                                      ambiente_Dian, PDocumentoG.StrTercero,
					'                                                                                                      total, subtotal, iva,
					'                                                                                                      imp1, ica,True)

				ElseIf PTransaccionG.IntTipoDocumentoElectronico = 2 Then
					'Tipo Nota Débito
					'Falta agregar pin_sw por la clave tecnica
					Dim hora As DateTime = PDocumentoG.DatFechaGra
					Dim fecha_doc As DateTime = New DateTime(PDocumentoG.DatFecha.Year, PDocumentoG.DatFecha.Month, PDocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second)

					'Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
					CalculoImpconsumoCUFE(imp1, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento, obj_variables_globales)


					Dim fecha As String = fecha_doc.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet)
					Dim hora_ As String = fecha_doc.AddHours(5).ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_hora_zona)
					Dim fec_hor As String = String.Format("{0}{1}", fecha, hora_)

					Dim documento_cufe As HGInetFeAPI.ServicioDocumento.DocumentoCufe = New HGInetFeAPI.ServicioDocumento.DocumentoCufe()
					documento_cufe.Documento = PDocumentoG.IntDocumento
					documento_cufe.Prefijo = PTransaccionG.StrPrefijo
					documento_cufe.ClaveTecnica = PinSoftware
					documento_cufe.Fecha = fecha_doc
					documento_cufe.DocumentoTipo = PTransaccionG.IntTipoDocumentoElectronico
					documento_cufe.IdVersionDian = VersionDian
					documento_cufe.IdentificacionAdquiriente = PDocumentoG.StrTercero
					documento_cufe.IdentificacionObligado = Ident_Obligado
					documento_cufe.DataKey = getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
					documento_cufe.ValorSubtotal = subtotal
					documento_cufe.ValorIva = iva
					documento_cufe.ValorIca = ica
					documento_cufe.ValorImpuestoConsumo = imp1
					documento_cufe.Total = total

					ListaRespuesta.Add(documento_cufe)

					'PDocumentoG.StrFacturaECufe = LibreriaGlobalHGInet.HgiNet.Controladores.Ctl_CalculoCufe.CufeNotaDebitoV2(PinSoftware,
					'                                                                                                          PTransaccionG.StrPrefijo,
					'                                                                                                          PDocumentoG.IntDocumento.ToString(),
					'                                                                                                          fec_hor,Ident_Obligado,
					'                                                                                                          ambiente_Dian, PDocumentoG.StrTercero,
					'                                                                                                          total, subtotal, iva,
					'                                                                                                          imp1, ica,True)

				End If



			Next


			Try
				If BolCrearLog Then
					RegistroLog.EscribirLog(New Exception(String.Format("Se Envia a plataforma para calculo de cufe Ruta: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
				End If
				ListaRespuesta = HGInetFeAPI.Ctl_Documentos.CalcularCufe(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaRespuesta)

			Catch ex As Exception
				'Codigo unico del mensaje de error
				Select Case Runtime.InteropServices.Marshal.GetHRForException(ex)
					Case -2146233083
						Cl_FuncionesForms.MensajeCritico("No fue posible la generacion del CUFE, por favor intentar luego.")
						Throw ex
					Case Else
						Throw ex
				End Select
			End Try

			For Each item As HGInetFeAPI.ServicioDocumento.DocumentoCufe In ListaRespuesta

				If (IsNothing(item.Error) And Not IsNothing(item.Cufe)) Then

					Cl_FuncionesBD.ActualizaDocumentoCampoString(PTransaccionG.IntIdTransaccion, item.Documento, "StrFacturaECufe", item.Cufe, obj_variables_globales)
					Cl_FuncionesBD.ActualizaFacturaECampo(PTransaccionG.IntIdTransaccion, item.Documento, "StrCodigoQR", item.QR, obj_variables_globales)
				Else
					Throw New Exception(String.Format("Se presentó inconsistencia generando el CUFE del documento: {0},{1}", item.Documento, item.Error.Mensaje))
					If BolCrearLog Then
						RegistroLog.EscribirLog(New Exception(String.Format("Se presentó inconsistencia generando el CUFE del documento: {0},{1}", item.Documento, item.Error.Mensaje)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If
				End If

			Next
			If BolCrearLog Then
				RegistroLog.EscribirLog(New Exception("Se actualizan Qr y Cufe en TblDocumentos"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If






		Catch ex As Exception
			RegistroLog.EscribirLog(ex, MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta, String.Format("Generando CUFE Transaccion: {1}, Documento: {2}", PTransaccionG.IntIdTransaccion, doc))
			Throw ex
		End Try

	End Sub

	''' <summary>
	''' Encripta el serial de la empresa en SHA512
	''' </summary>
	''' <param name="strSerial">Serial de la empresa mas el nit de la compañia</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function getSHA512Hash(ByVal strSerial As String) As String

		Dim sha512Obj As New Security.Cryptography.SHA512CryptoServiceProvider
		Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strSerial)

		bytesToHash = sha512Obj.ComputeHash(bytesToHash)

		Dim strResult As String = ""

		For Each b As Byte In bytesToHash
			strResult += b.ToString("x2")
		Next

		Return strResult

	End Function


	Public Shared Sub CalculoImpconsumoCUFE(ByRef imp1 As Decimal, ByVal transaccion As String, ByVal documento As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		Dim StrSql As String = String.Empty
		'Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
		StrSql = "SELECT  sum(d.IntVrImpuesto1) AS Imp_Bolsa" & vbCrLf
		StrSql += "FROM   TblDetalleDocumentos d" & vbCrLf
		StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" & vbCrLf
		StrSql += "Where d.IntEmpresa = " & EmpresaActual & vbCrLf
		StrSql += "And (d.IntTransaccion = '" & transaccion & "')" & vbCrLf
		StrSql += " AND (d.IntDocumento = " & documento & ")" & vbCrLf
		StrSql += " AND (p.IntAIU = " & 4 & ")" & vbCrLf
		StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
		StrSql += " And (p.IntImpuesto1 = " & 0 & ")" & vbCrLf
		'strsql += "Group by d.StrProducto" & vbCrLf

		Dim Bolsa As Decimal = 0
		Try
			Bolsa = Decimal.Round(Cl_VariablesGlobales.RetornaSql(StrSql, True, obj_variables_globales), 2)
		Catch ex As Exception
			Bolsa = 0
		End Try

		If Bolsa > 0 Then
			imp1 = imp1 - Bolsa
		End If

		StrSql = "SELECT  sum(d.IntVrImpuesto1) AS Imp_Bolsa" & vbCrLf
		StrSql += "FROM   TblDetalleDocumentos d" & vbCrLf
		StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" & vbCrLf
		StrSql += "Where d.IntEmpresa = " & EmpresaActual & vbCrLf
		StrSql += "And (d.IntTransaccion = '" & transaccion & "')" & vbCrLf
		StrSql += " AND (d.IntDocumento = " & documento & ")" & vbCrLf
		StrSql += " AND (p.IntAIU <> " & 4 & ")" & vbCrLf
		StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
		StrSql += " And (p.IntImpuesto1 = " & 0 & ")" & vbCrLf
		'strsql += "Group by d.StrProducto" & vbCrLf

		Dim Imp_consumo_nominal As Decimal = 0
		Try
			Imp_consumo_nominal = Decimal.Round(Cl_VariablesGlobales.RetornaSql(StrSql, True, obj_variables_globales), 2)
		Catch ex As Exception
			Imp_consumo_nominal = 0
		End Try

		If Imp_consumo_nominal > 0 Then
			imp1 = imp1 - Imp_consumo_nominal
		End If

		StrSql = "SELECT  sum(d.IntVrImpuesto2) AS Imp_Consumo2" & vbCrLf
		StrSql += "FROM   TblDetalleDocumentos d" & vbCrLf
		StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" & vbCrLf
		StrSql += "Where d.IntEmpresa = " & EmpresaActual & vbCrLf
		StrSql += "And (d.IntTransaccion = '" & transaccion & "')" & vbCrLf
		StrSql += " AND (d.IntDocumento = " & documento & ")" & vbCrLf
		StrSql += " AND (p.IntAIU <> " & 5 & ")" & vbCrLf
		'StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
		StrSql += " And (p.IntImpuesto2 > " & 0 & ")" & vbCrLf
		'strsql += "Group by d.StrProducto" & vbCrLf

		Dim Imp_consumo2 As Decimal = 0
		Try
			Imp_consumo2 = Decimal.Round(Cl_VariablesGlobales.RetornaSql(StrSql, True, obj_variables_globales), 2)
		Catch ex As Exception
			Imp_consumo2 = 0
		End Try

		If Imp_consumo2 > 0 Then
			imp1 = imp1 - Imp_consumo2
		End If


		StrSql = "SELECT  sum(d.IntVrImpuesto2) AS Imp_Consumo2" & vbCrLf
		StrSql += "FROM   TblDetalleDocumentos d" & vbCrLf
		StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" & vbCrLf
		StrSql += "Where d.IntEmpresa = " & EmpresaActual & vbCrLf
		StrSql += "And (d.IntTransaccion = '" & transaccion & "')" & vbCrLf
		StrSql += " AND (d.IntDocumento = " & documento & ")" & vbCrLf
		StrSql += " AND (p.IntAIU = " & 5 & ")" & vbCrLf
		StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
		StrSql += " And (p.IntImpuesto2 = " & 0 & ")" & vbCrLf
		'strsql += "Group by d.StrProducto" & vbCrLf

		Dim Imp_consumo2_nominal As Decimal = 0
		Try
			Imp_consumo2_nominal = Decimal.Round(Cl_VariablesGlobales.RetornaSql(StrSql, True, obj_variables_globales), 2)
		Catch ex As Exception
			Imp_consumo2_nominal = 0
		End Try

		If Imp_consumo2_nominal > 0 Then
			imp1 = imp1 - Imp_consumo2_nominal
		End If

	End Sub

	''' <summary>
	''' Establecer formato de impreción
	''' </summary>
	''' <remarks></remarks>
	Public Shared Sub EstablecerFormatoImpresion(ByVal NumRep As Byte, ByVal PIntFormato As Integer, ByVal FormatoDestinoRuta As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)


		Dim Pformato1 As Byte()
		Dim Pformato2 As Byte()
		Dim Pformato3 As Byte()
		Try


			Reporte(NumRep) = New InformeDocumentosHgi
			SubReporteDetalleDoc(NumRep) = New SubInformeDetalleDoc
			SubReporteAnexo(NumRep) = New SubInformeCartera


			Try


				If FormatoDestinoRuta Then
					'Destino
					Destino(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntDestino", obj_variables_globales)

				End If

				'Nro de registros
				Try
					NroRegDocumentos(0) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntNroRegistros", obj_variables_globales)
				Catch ex As Exception
					NroRegDocumentos(0) = 0
				End Try


				'Separa Doc
				SeparaDoc(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitSeparaDoc", obj_variables_globales)

				Cl_VariablesGlobales.TipoAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntTipoCartera", obj_variables_globales)

				ImprimeAnexo(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitImprimeCartera", obj_variables_globales)
				AnexoSoloTr(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAnexoSoloTr", obj_variables_globales)
				ActualizaVal(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntActualizaValores", obj_variables_globales)
				Agrupa(NumRep) = Cl_FuncionesBD.GetFormatoCampoInteger(PIntFormato, "IntAgrupa", obj_variables_globales)
				AgrupaDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "IntAgrupaDetalle", obj_variables_globales)

				'Informe Ppal
				Pformato1 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato", obj_variables_globales)
				'Subreporte Detalle
				Pformato2 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato2", obj_variables_globales)


				'Tipode formato
				IntTipoFormato(NumRep) = 1

				'Si se arma el datalle en el grupo
				GrupoDetalle(NumRep) = Cl_FuncionesBD.GetFormatoCampoBoolean(PIntFormato, "BitDetalleGrupo", obj_variables_globales)


				'Crar memory strem a partir de array de bytes
				Dim Pstrem1 As New MemoryStream(Pformato1)
				Dim Pstrem2 As New MemoryStream(Pformato2)
				Reporte(NumRep).LoadLayout(Pstrem1)
				SubReporteDetalleDoc(NumRep).LoadLayout(Pstrem2)

				If ImprimeAnexo(NumRep) Then
					'Subreporte Cartera
					Pformato3 = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato1", obj_variables_globales)
					Dim Pstrem3 As New MemoryStream(Pformato3)
					SubReporteAnexo(NumRep).LoadLayout(Pstrem3)
				End If

				Try
					FormatoCargado(NumRep) = True
					trd(NumRep).Abort()
				Catch ex As Exception

				End Try


			Catch ex As ArgumentNullException
				FormatoCargado(NumRep) = True
			Catch ex As ThreadAbortException
				FormatoCargado(NumRep) = True
				'MsgBox("termine de cargar el formato")
			Catch ex As Exception
				'trd.Abort()
				'Cl_Funciones.PararBarraProgreso()
				Throw ex
			End Try
		Catch ex As Exception
			RegistroLog.EscribirLog(ex, MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta, String.Format("Estableciendo Formato de impresion NumRep: {0}, Formato: {1}, Destino: {2}", NumRep, PIntFormato, FormatoDestinoRuta))
			Throw ex
		End Try
	End Sub


	Public Shared Function MarcarComoEnviadas(ByVal DtFacturaE As DataTable, ByVal PstrTransaccion As String) As Boolean
		Dim StrSql
		Try
			For i = 0 To DtFacturaE.Rows.Count - 1
				StrSql = "Update TblFacturaE" & vbCrLf
				StrSql += " Set  IntEstado = 600 " & vbCrLf
				StrSql += ",StrMensaje =' Marcado como enviado'" & vbCrLf
				StrSql += ",IntProceso = 8" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And InTtransaccion ='" & PstrTransaccion & "'" & vbCrLf
				StrSql += "And IntDocumento =" & DtFacturaE.Rows(i)("Documento") & vbCrLf

				Cl_Funciones.EjecutaInstruccion(StrSql, 1)
			Next

			Return True
		Catch ex As Exception
			Throw ex
			Return False
		End Try

	End Function

	Public Shared Function MarcarComoPendientes(ByVal DtFacturaE As DataTable, ByVal PstrTransaccion As String) As Boolean
		Dim StrSql
		Try
			For i = 0 To DtFacturaE.Rows.Count - 1
				If DtFacturaE.Rows(i)("Estado") = 600 Or DtFacturaE.Rows(i)("Mensaje") = " Marcado como enviado" Then

					StrSql = "Update TblFacturaE" & vbCrLf
					StrSql += " Set  IntEstado = 0 " & vbCrLf
					StrSql += ",StrMensaje = NULL" & vbCrLf
					StrSql += ",IntProceso = 0" & vbCrLf
					StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "And InTtransaccion ='" & PstrTransaccion & "'" & vbCrLf
					StrSql += "And IntDocumento =" & DtFacturaE.Rows(i)("Documento") & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1)
				End If
			Next

			Return True
		Catch ex As Exception
			Throw ex
			Return False
		End Try

	End Function


	Public Shared Sub ObtenerDocumentosFacturador(ByVal fecha_inicio As Date, ByVal fecha_fin As Date, ByVal Tipodoc As String)

		Dim ListaRespuesta As List(Of ServicioDocumento.DocumentoRespuesta) = New List(Of ServicioDocumento.DocumentoRespuesta)
		'Dim ObjetoRespuestaDoc As Object
		Dim StrSql As String
		Try
			Dim tipo_doc As Integer
			Dim resolucion_valida As Boolean = True
			tipo_doc = CInt(Tipodoc)
			If TransaccionG.IntTipoDocumentoElectronico <> tipo_doc Then
				Cl_FuncionesForms.MensajeCritico("La transacción seleccionada no coincide con el tipo de documento a descargar, por favor intentar de nuevo.")
				Exit Sub
			End If

			If tipo_doc = 1 Or (tipo_doc > 3 Or tipo_doc < 8) Then
				tipo_doc = 1
			End If

			If tipo_doc = 8 Then
				tipo_doc = 3
			End If

			Dim ruta_servicio As String = String.Empty

			If (Cl_VariablesGlobales.StrUrlProvFacturaE.Contains("habilitacion")) Then
				ruta_servicio = Cl_VariablesGlobales.StrUrlProvFacturaE
			Else
				ruta_servicio = "views"
			End If

			ListaRespuesta = HGInetFeAPI.Ctl_Documentos.ObtenerPorFechaElaboracion(ruta_servicio, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), fecha_inicio, fecha_fin, tipo_doc)
			'ObjetoRespuestaDoc = ListaRespuesta

			'Se Elimina Tabla temporal y se crea de nuevo independiente del resultado de la informacion del servicio
			Cl_FuncionesBD.EliminaTablaFacturaETMP()
			Cl_FuncionesBD.CrearTablaFacturaETMP()

			For Each item As ServicioDocumento.DocumentoRespuesta In ListaRespuesta

				If Cl_FuncionesBD.ValidaDocumento(TransaccionG.IntIdTransaccion, item.Documento) = False Then

					resolucion_valida = True
					'Valida la resolucion cuando sea un documento Tipo factura
					If tipo_doc = 1 And item.NumeroResolucion <> TransaccionG.StrNumResolucion Then
						resolucion_valida = False
					End If

					If item.IdEstado = 300 And resolucion_valida = True Then
						'Forma.Transaccion
						StrSql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
						StrSql += ",'" & TransaccionG.IntIdTransaccion & "'" & vbCrLf
						'StrSql += ",0" & vbCrLf
						StrSql += "," & item.Documento & vbCrLf
						Dim UserID As New System.Guid()
						Try
							UserID = Guid.Parse(item.CodigoRegistro)
						Catch ex As Exception
							UserID = Guid.NewGuid
						End Try

						StrSql += ",'" & UserID.ToString() & "'" & vbCrLf
						StrSql += ",'" & item.IdDocumento & "'" & vbCrLf
						StrSql += ",'" & item.FechaRecepcion & "'" & vbCrLf
						'StrSql += ",'" & item.IdentificacionObligado & "'" & vbCrLf
						StrSql += "," & item.IdProceso & vbCrLf
						StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
						StrSql += "," & item.IdEstado & vbCrLf
						StrSql += ",'" & item.FechaUltimoProceso & "'" & vbCrLf
						StrSql += "," & item.Aceptacion & vbCrLf
						'StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf

						StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
						StrSql += "," & item.ProcesoFinalizado & vbCrLf
						StrSql += ",'" & item.UrlPdf & "'" & vbCrLf
						StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
						StrSql += ",'" & item.UrlAnexo & "'" & vbCrLf
						StrSql += ",'" & item.UrlAuditoria & "'" & vbCrLf
						StrSql += ",'" & "'" & vbCrLf
						StrSql += ",0" & vbCrLf
						StrSql += ",2" & vbCrLf
						StrSql += ",0" & vbCrLf
						StrSql += ",'" & "'" & vbCrLf

						GrabarDocDescargado(StrSql, False)

						If Forma.ChkSeleccionarConsultados.Enabled = False Then
							Forma.ChkSeleccionarConsultados.Enabled = True
							Forma.RadioGroupMarca.Enabled = True
						End If

					End If

				End If

			Next

			'Valida si la lista no esta vacia
			'If Not IsNothing(ListaRespuesta) Then
			'    ActualizarFacturaE(ObjetoRespuestaDoc, PstrTransaccion)
			'End If
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try

	End Sub

	Public Shared Function GrabarDocDescargado(ByVal PStrsql As String, ByVal tabla_real As Boolean)
		Dim StrSql As String
		Dim Strmensaje As String

		'StrSql = "INSERT INTO TblDocumentosAdquiriente(StrIdRegistro,IntTransaccion,IntDocumento,IntDocAdquiriente,StrTercero,DatFecha,IntEmpresa,IntProcesoDian,StrProcesoDes,StrMotivoRechazo,StrRutaAcuse,IntTipo,IntEstado)" & vbCrLf
		If tabla_real = False Then
			StrSql = "INSERT INTO TMPTablaFacturaE(IntEmpresa,IntTransaccion,IntDocumento,IdSeguridad,StrFacturaEGuid,DatFechaEnvio,IntProceso,StrProcesoDes,IntEstado,DatFechaProceso,IntAceptacionAdquiriente,StrMotivoRechazo,IntProcesoFinalizado,StrRutaPDF,StrRutaXML,StrUrlAnexos,StrUrlAuditoria,Strmensaje,IntEnviar,IntVersionFe,IntEstadoFacturaE,StrCodigoQR)" & vbCrLf
		Else
			StrSql = "INSERT INTO TblFacturaE(IntEmpresa,IntTransaccion,IntDocumento,IdSeguridad,StrFacturaEGuid,DatFechaEnvio,IntProceso,StrProcesoDes,IntEstado,DatFechaProceso,IntAceptacionAdquiriente,StrMotivoRechazo,IntProcesoFinalizado,StrRutaPDF,StrRutaXML,StrUrlAnexos,StrUrlAuditoria,Strmensaje,IntEnviar,IntVersionFe,IntEstadoFacturaE,StrCodigoQR)" & vbCrLf
		End If


		StrSql += PStrsql
		Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

		If Strmensaje = "OK" Then
			Return True
		Else
			Return False
		End If
	End Function

	Public Function SqlTmpFacturaE(ByVal Ptransaccion As String, ByVal Enviar As Integer) As String
		Dim StrSql As String = String.Empty
		Try

			'StrSql = "Select * " & vbCrLf

			StrSql = "Select IntEmpresa as Empresa" & vbCrLf
			StrSql += ",IntEnviar as Enviar" & vbCrLf
			StrSql += ",IntTransaccion as Transaccion" & vbCrLf

			StrSql += ",IntDocumento as Documento" & vbCrLf

			StrSql += ",IdSeguridad as IdSeguridad" & vbCrLf
			StrSql += ",StrMensaje as Mensaje" & vbCrLf
			StrSql += ",IntEstado as Estado" & vbCrLf
			StrSql += ",IntProceso as ProcesoCod" & vbCrLf
			StrSql += ",StrProcesoDes as Proceso" & vbCrLf
			StrSql += ",DatFechaEnvio as FechaEnvio" & vbCrLf
			StrSql += ",DatFechaProceso as FechaProceso" & vbCrLf
			StrSql += ",StrFacturaEGuid as FacturaEGuid" & vbCrLf
			' StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" & vbCrLf
			'StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
			StrSql += ",IntAceptacionAdquiriente as AceptacionAdquiriente" & vbCrLf
			StrSql += ",StrMotivoRechazo as Observación" & vbCrLf
			StrSql += ",IntProcesoFinalizado as ProcesoFinalizado" & vbCrLf
			StrSql += ",StrRutaPDF as RutaPDF" & vbCrLf
			StrSql += ",StrRutaXML as RutaXML" & vbCrLf
			StrSql += ",StrUrlAnexos as RutaAnexo" & vbCrLf
			StrSql += ",StrUrlAuditoria as RutaAuditoria" & vbCrLf
			StrSql += ",IntEstadoFacturaE as EstadoFacturaE" & vbCrLf

			'StrSql += ",TblDocumentos.DatFecha as Fecha_Doc" & vbCrLf
			'         StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" & vbCrLf
			'         StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
			'         StrSql += ",TblDocumentos.IntNeto as Valor" & vbCrLf
			'         StrSql += ",Strmensaje as Mensaje" & vbCrLf
			'StrSql += ",IdSeguridad as IdSeguridad" & vbCrLf
			'StrSql += ",TblFacturaE.StrRutaPDF as RutaPDF" & vbCrLf

			StrSql += "From TMPTablaFacturaE" & vbCrLf

			StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf

			StrSql += "Order By IntDocumento Desc"

		Catch ex As Exception

			Throw ex
		End Try

		Return StrSql

	End Function




End Class
