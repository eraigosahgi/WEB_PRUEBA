Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array
Imports System.IO
Imports Newtonsoft.Json
Imports System.Data.SqlClient

''' <summary>
''' Clase utilizada para contabilizar
''' </summary>
''' <remarks></remarks>
Public Class Cl_Contabilizacion
	Dim Forma As Form
	Dim FuncionesBd As Cl_FuncionesBD
	Public Structure DatosPlanoContable
		Dim fecha As CampoPlano
		Dim Comprobante As CampoPlano
		Dim Documento As CampoPlano
		Dim CuentaNIIF As CampoPlano
		Dim CuentaPCGA As CampoPlano
		Dim Referencia As CampoPlano
		Dim Tercero As CampoPlano
		Dim Tercero2 As CampoPlano
		Dim Sucursal As CampoPlano
		Dim CCosto As CampoPlano
		Dim SubCCosto As CampoPlano
		Dim Detalle As CampoPlano
		Dim Debito As CampoPlano
		Dim Credito As CampoPlano
		Dim Base As CampoPlano
		Dim Base2 As CampoPlano
		Dim ActivoFijo As CampoPlano
		Dim Estado As CampoPlano

		''' <summary>
		''' Constructor
		''' </summary>
		''' <param name="PDestino">Destino</param>
		''' <relation>Negocio</relation>
		''' <remarks></remarks>
		Public Sub New(ByVal PDestino As String)
			Select Case PDestino
				Case "Hgi"
					fecha.Tamano = 10
					Comprobante.Tamano = 5
					Documento.Tamano = 10
					CuentaNIIF.Tamano = 20
					CuentaPCGA.Tamano = 20
					Referencia.Tamano = 50
					Tercero.Tamano = 15
					Tercero2.Tamano = 15
					Sucursal.Tamano = 50
					CCosto.Tamano = 50
					SubCCosto.Tamano = 50
					Detalle.Tamano = 500
					Debito.Tamano = 15
					Debito.Alin = 1
					Credito.Tamano = 15
					Credito.Alin = 1
					Base.Tamano = 15
					Base.Alin = 1
					Base2.Tamano = 15
					Base2.Alin = 1
					ActivoFijo.Tamano = 6
			End Select
		End Sub
	End Structure

	Public Shared MintTipo As String = ""
	Public Shared IntOrigen As Integer
	Public Shared IntSeccion As Integer
	Public Shared VComp As String
	Public Shared Cmd As Cl_EjecutarSQL
	Public Shared Lector As DataTable
	Public Shared J As Integer


	Public Shared MstrValorA As String
	Public Shared MstrBase1 As String
	Public Shared MstrBase2a As String
	Public Shared MstrForpago As String = "0"
	Public Shared MstrBanco As String = "0"
	Public Shared MstrConceptoPago As String = "0"
	Public Shared MstrConcepto As String

	Public Shared MstrRegimen As String
	Public Shared MstrSucursal1 As String
	Public Shared MstrCCosto As String
	Public Shared MstrSubCCosto As String
	Public Shared MstrActivo As String
	Public Shared IntEstado As String
	Dim MintProcesarInterfaz As Byte

	Public Shared MstrDocumentoAg As String
	Public Shared MStrCuentaPCGA As String
	Public Shared MStrCuentaNIIF As String

	Public Shared MstrNaturaleza As String
	Public Shared StrConcepto As String
	Public Shared mStrTercero As String
	Public Shared mStrTercero2 As String
	Public Shared mStrAgrupar As String
	Public Shared MStrDocRef As String
	Public Shared MstrDetalle As String
	Public Shared MstrFecha1 As String

	Dim MdatFecha1 As Date
	Dim MdatFecha2 As Date
	Public Shared Strsql As String

	Public Shared GintDecimalesCon1 As Integer

	Public Shared StrDocumento As String

	Public Shared HapDocumentos As DataTable
	Public Shared HapDetalles As DataTable
	Public Shared Hapdetalle_proceso As DataRow
	Public Shared Proceso_Happgiweb As Boolean = False
	Public Shared Mensaje_Happgiweb As String
	Public Shared AgrDocFec As Boolean = False

	''' <summary>
	''' Contabiliza
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PSucursal">Sucursal</param>
	''' <param name="PCCosto">Centro de costo</param>
	''' <param name="PSubCCosto">Subcentro de costo</param>
	''' <param name="PApl">Aplicación</param>
	''' <param name="PTipo">Tipo</param>
	''' <param name="PGrupo">Grupo</param>
	''' <param name="PFecha">Fecha</param>
	''' <param name="PDestino">0 Plano; 1 Contabilidad; 2 Tersoreria</param>
	''' <param name="PDestinoNom">???</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    GeneraInterfazContable
	'''    InsertaDocumentosPlano
	'''    InsertaDocumentosContabilidad
	'''    InsertaDocumentosTesoreria
	'''    Cl_Funciones
	'''    Cl_FuncionesForms
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesContables
	''' </see></remarks>
	Public Shared Function Contabiliza(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PTransaccion As HgiComboTabla, ByVal PDocumento As Long, ByVal PConcepto As String, ByVal PSucursal As HgiComboTabla, ByVal PCCosto As HgiComboTabla, ByVal PSubCCosto As HgiComboTabla, ByVal PEmpleado As HgiComboTabla, ByVal PApl As Integer, ByVal PTipo As Integer, ByVal PGrupo As Integer, ByVal PFecha As Date, ByVal PDestino As Byte, ByVal PDestinoNom As Byte, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, ByVal PPlano As StreamWriter, Optional ByVal PTercero As String = "0", Optional ByVal PFechaInicial As String = "0", Optional ByVal PFechaFinal As String = "0", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean

		Try
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

			If Not IsNothing(obj_variables_globales) Then
				IdAplicativo = obj_variables_globales.IdAplicativo
				Usuario = obj_variables_globales.Usuario.Usuario
			End If

			AgrDocFec = False
			GintDecimalesCon1 = Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesCon", obj_variables_globales)
			'GintDecimalesCon1 = 2
			If (IdAplicativo >= 23 And IdAplicativo < 30) And (Proceso_Happgiweb = False) Then
				Proceso_Happgiweb = True
			ElseIf (IdAplicativo = 11) Then
				Proceso_Happgiweb = True
			End If

			Call GeneraInterfazContable(PAno, PPeriodo, PTransaccion, PDocumento, PConcepto, PApl, PTipo, PGrupo, PFecha, PDestinoNom, PGeneral, PVacaciones, PRetirados, PFechaInicial, PFechaFinal, obj_variables_globales)
			If Cl_FuncionesBD.GetEstadoAplicacion(False, PAno, PPeriodo, 2, 0, obj_variables_globales) = 0 Then
				Select Case PDestino
					Case 0
						Call InsertaDocumentosPlano(PAno, PPeriodo, PPlano, PSucursal, PCCosto, PSubCCosto, PEmpleado, obj_variables_globales)
						PPlano.Close()
					Case 1
						Call InsertaDocumentosContabilidad1(PAno, PPeriodo, PSucursal, PCCosto, PSubCCosto, PEmpleado, 1, obj_variables_globales)
					Case 2
						Call InsertaDocumentosTesoreria(PAno, PPeriodo, PSucursal, PCCosto, PSubCCosto, PEmpleado, PTransaccion, PDocumento, PTercero, obj_variables_globales)
				End Select

			Else
				If IdAplicativo < 8 And Proceso_Happgiweb = False Then
					'Cl_Funciones.PararBarraProgreso()
					'Cl_FuncionesForms.MensajeCritico("La Contabilidad ya  Esta Guardada", obj_variables_globales)
					Throw New ApplicationException("La Contabilidad ya  Esta Guardada")
				ElseIf Proceso_Happgiweb = True Then
					Throw New ApplicationException("La Contabilidad ya Esta Guardada")
				End If

			End If



			'MintDiferencia = CreditosDocumento(Pcomp, PintDocumentoI) - DebitosDocumento(Pcomp, PintDocumentoI)
			Dim PbytCuadra As Byte
			PbytCuadra = Cl_FuncionesBD.GetEmpresaCampoByte("IntConCuadra", obj_variables_globales)
			Dim sql As String
			sql = "select IntEmpresa as Empresa,StrComprobante as Comprobante,IntDocumento as Documento" & vbCrLf
			sql += "from tblinterfaz" & vbCrLf
			sql += "Where StrUsuario = '" & Usuario & "'" & vbCrLf
			sql += "Group by IntEmpresa ,StrComprobante ,IntDocumento " & vbCrLf

			Dim Cmd As New Cl_EjecutarSQL(obj_variables_globales)
			'If Not IsNothing(obj_variables_globales) Then
			'	Cmd.CerrarConexionSQL(obj_variables_globales)
			'	Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			'End If

			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(sql, "TB1", True, obj_variables_globales).Tables("TB1")

			Dim J As Integer
			For J = 0 To Lector.Rows.Count - 1
				Cl_FuncionesContables.CuadraDocumento(Lector.Rows(J)("Comprobante"), Lector.Rows(J)("Documento"), PbytCuadra, AgrDocFec, obj_variables_globales)
				If PDocumento > 0 Then

					'If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaDescuadrado") = 1 Then

					If Cl_FuncionesContables.CreditosDocumento(Lector.Rows(J)("Comprobante"), Lector.Rows(J)("Documento"), obj_variables_globales) <> Cl_FuncionesContables.DebitosDocumento(Lector.Rows(J)("Comprobante"), Lector.Rows(J)("Documento"), obj_variables_globales) Then
						If IdAplicativo < 8 Then
							Dim a As String
							a = "Documento Contablemente Descuadrado " & vbCrLf
							a = a & "Comprobante: " & Lector.Rows(J)("Comprobante") & vbCrLf
							a = a & "Documento:   " & Lector.Rows(J)("Documento") & vbCrLf
							If Not IsNothing(Hapdetalle_proceso) Then
								Hapdetalle_proceso.Item("Contabilizado") = 0
								Dim msg1 As String = String.Format("{0} - {1}", a.Replace(vbCrLf, " "), Hapdetalle_proceso.Item("Resultado"))
								Hapdetalle_proceso.Item("Resultado") = msg1
							ElseIf Proceso_Happgiweb = True Then
								Mensaje_Happgiweb = a.Replace(vbCrLf, " ")
							Else
								'Cl_Funciones.PararBarraProgreso()
								'Cl_FuncionesForms.MensajeCritico(a)
								Throw New ApplicationException(a)
							End If
						End If

						If Cl_FuncionesBD.GetEmpresaCampoByte("IntDescuadreInterfaz", obj_variables_globales) Then
							Cl_FuncionesBD.EliminaDocumentoCon(Lector.Rows(J)("Comprobante"), Lector.Rows(J)("Documento"), False, True, obj_variables_globales)
							Return False
						End If


					End If
					'End If

				End If

			Next J



			sql = "Delete from TblInterfaz"
			sql = sql & " Where StrUsuario = '" & Usuario & "'"
			Call Cl_Funciones.EjecutaInstruccion(sql, 1, obj_variables_globales)


			'Si no se genera inconsistencia se toma como proceso correcto
			If Not IsNothing(Hapdetalle_proceso) Then
				If String.IsNullOrEmpty(Hapdetalle_proceso.Item("Resultado")) Then
					Hapdetalle_proceso.Item("Contabilizado") = 1
					Hapdetalle_proceso.Item("Resultado") = "Documento contabilizado correctamente"
				Else
					Hapdetalle_proceso.Item("Contabilizado") = 0
				End If
			End If

			Return True
		Catch ex As ArgumentException
			'If Not IsNothing(Hapdetalle_proceso) Then
			'	Hapdetalle_proceso.Item("Contabilizado") = 0
			'	Hapdetalle_proceso.Item("Resultado") = ex
			'ElseIf Proceso_Happgiweb = True Then
			'	Throw New ApplicationException(ex.Message)
			'Else
			'	Cl_Funciones.DesplegarError(ex)
			'End If
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		Catch ex As Exception
			'If Not IsNothing(Hapdetalle_proceso) Then
			'	Hapdetalle_proceso.Item("Contabilizado") = 0
			'	Hapdetalle_proceso.Item("Resultado") = ex
			'ElseIf Proceso_Happgiweb = True Then
			'	Throw New ApplicationException(ex.Message)
			'Else
			'	Cl_Funciones.DesplegarError(ex)
			'End If
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try




	End Function

	''' <summary>
	''' Genera interfaz contable
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PApl">Aplicación</param>
	''' <param name="PTipo">Tipo</param>
	''' <param name="PGrupo">Grupo</param>
	''' <param name="PFecha">Fecha</param>
	''' <param name="PDestinoNom">1 Contabilidad; 2 Tesorería</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	'''    Cl_FuncionesBD
	'''    DetalleInterfazDocumentos
	'''    DetalleInterfazPagos
	'''    DetalleInterfazCausacion
	'''    DetalleInterfazNomina
	''' </see></remarks>
	Public Shared Sub GeneraInterfazContable(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PTransaccion As HgiComboTabla, ByVal PDocumento As Long, ByVal PConcepto As String, ByVal PApl As Integer, ByVal PTipo As Integer, ByVal PGrupo As Integer, ByVal PFecha As Date, ByVal PDestinoNom As Integer, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, ByVal PStrFechaInicial As String, ByVal PStrFechaFinal As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String

		Try

			Dim Pasavalorcero As Byte = Cl_VariablesGlobales.Pasavalorcero
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

			If Not IsNothing(obj_variables_globales) Then
				Pasavalorcero = obj_variables_globales.Pasavalorcero
				EmpresaActual = obj_variables_globales.EmpresaActual
				Usuario = obj_variables_globales.Usuario.Usuario
			End If

			Strsql = "DELETE  From Tblinterfaz" & vbCrLf
			Strsql += "Where StrUsuario = '" & Usuario & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Select Case PApl
				Case 1
					Strsql = " select  IntEmpresa as Empresa" & vbCrLf
					Strsql += ",IntTransaccion as Transaccion" & vbCrLf
					Strsql += ",IntCabeza as Cabeza" & vbCrLf
					Strsql += ",IntValor as Valor" & vbCrLf
					Strsql += ",StrFPago as FormaPago" & vbCrLf
					Strsql += ",IntTipoTercero as TipoTercero" & vbCrLf
					Strsql += ",IntResp05 as Resp05" & vbCrLf
					Strsql += ",IntRegimenTercero as Regimen" & vbCrLf
					Strsql += ",StrParametro1Tercero as TerParametro1" & vbCrLf
					Strsql += ",StrTarActividad as TarActividad" & vbCrLf
					Strsql += ",StrLinea as Clase" & vbCrLf
					Strsql += ",StrCartera as Cartera" & vbCrLf
					Strsql += ",StrVendedor as Vendedor" & vbCrLf
					Strsql += ",StrIva as Iva" & vbCrLf
					Strsql += ",StrImpuesto1 as Impuesto1" & vbCrLf
					Strsql += ",StrImpuesto2 as Impuesto2" & vbCrLf
					Strsql += ",StrIRetFte as RetFte"
					Strsql += ",StrSucursalF as SucursalF" & vbCrLf
					Strsql += ",StrCCostoF as CCostoF" & vbCrLf
					Strsql += ",IntPorcentaje as Porcentaje" & vbCrLf
					Strsql += ",StrNaturaleza as Naturaleza" & vbCrLf
					Strsql += ",StrCuentaPCGA as CuentaPCGA" & vbCrLf
					Strsql += ",StrCuentaNIIF as CuentaNIIF" & vbCrLf
					Strsql += ",StrSucursal as Sucursal" & vbCrLf
					Strsql += ",StrCCosto as CCosto" & vbCrLf
					Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
					Strsql += ",StrDocumento as Documento" & vbCrLf
					Strsql += ",StrDocRef as DocRef" & vbCrLf
					Strsql += ",StrNit as Tercero" & vbCrLf
					Strsql += ",StrTercero2 as Tercero2" & vbCrLf
					Strsql += ",StrAgrupar as Agrupar" & vbCrLf
					Strsql += ",StrDetalle as Detalle" & vbCrLf
					Strsql += ",IntBase as Base" & vbCrLf
					Strsql += ",IntBase2 as Base2" & vbCrLf
					Strsql += "from TblParametrosContabilidadAdm " & vbCrLf
					Strsql += "Where intempresa = " & EmpresaActual & vbCrLf
					'Strsql += "And intVigente = 1" & vbCrLf
					Strsql += "And intVigente = " & PGrupo & vbCrLf
					'Strsql = Strsql & " And intPorcentaje <> 0"
					Strsql += Cl_FuncionesBD.GetCondCombo(PTransaccion, "IntTransaccion", obj_variables_globales) & vbCrLf
					'Strsql = Strsql & " And IntTransaccion = '" & PTransaccion & "'"
				Case 3
					Strsql = "Select  IntEmpresa as Empresa" & vbCrLf
					Strsql += ",IntTipo as Cabeza" & vbCrLf
					Strsql += ",IntSeccion as Seccion" & vbCrLf
					Strsql += ",StrConcepto as Concepto" & vbCrLf
					Strsql += ",IntValor as Valor" & vbCrLf
					Strsql += ",StrEPPF as EPPF" & vbCrLf
					Strsql += ",StrSucursal as Sucursal" & vbCrLf
					Strsql += ",StrCCosto as CCosto" & vbCrLf
					Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
					Strsql += ",IntPorcentaje as Porcentaje" & vbCrLf
					Strsql += ",StrNaturaleza as Naturaleza" & vbCrLf
					'Strsql += ",isnull(StrCuenta,'') as Cuenta" & vbCrLf
					Strsql += ",StrCuentaPCGA as CuentaPCGA" & vbCrLf
					Strsql += ",StrCuentaNIIF as CuentaNIIF" & vbCrLf
					Strsql += ",StrNit as Tercero" & vbCrLf
					Strsql += ",StrTercero2 as Tercero2" & vbCrLf
					Strsql += ",IntRegimen as Regimen" & vbCrLf
					Strsql += ",StrSucursalCon as SucursalCon" & vbCrLf
					Strsql += ",StrCCostoCon as CCostoCon" & vbCrLf
					Strsql += ",StrSubCCostoCon as SubCCostoCon" & vbCrLf
					Strsql += ",StrDetalle as Detalle" & vbCrLf
					Strsql += ",IntBase as Base" & vbCrLf
					Strsql += ",StrAgrupar as Agrupar" & vbCrLf
					Strsql += "From TblParametrosContabilidadNom " & vbCrLf
					Strsql += "Where intempresa = " & EmpresaActual & vbCrLf
					Strsql += "And intVigente = " & PGrupo & vbCrLf
					Strsql += "And IntDestino = " & PDestinoNom & vbCrLf
					Select Case PTipo
						Case 1
							Strsql += "And intTipo in(1,2)" & vbCrLf
						Case 2
							Strsql += "And intTipo in(3)" & vbCrLf
					End Select
			End Select

			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			'If Not IsNothing(obj_variables_globales) Then
			'	Cmd.CerrarConexionSQL(obj_variables_globales)
			'	Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			'End If

			Lector = New DataTable
			Lector = Cmd.SelectSql(Strsql, obj_variables_globales)
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				Dim I As Integer
				Select Case PApl
					Case 1
						VComp = Cl_FuncionesBD.GetTransaccionCampoString(Lector.Rows(J)("Transaccion"), "StrComprobante", obj_variables_globales)
						IntOrigen = Cl_FuncionesBD.GetTransaccionCampoByte(Lector.Rows(J)("Transaccion"), "IntCausacion", obj_variables_globales)
					Case 3
						VComp = PTransaccion.TxtClave.Text
						IntOrigen = Lector.Rows(J)("Cabeza")
				End Select
				For I = 0 To Lector.Columns.Count - 1
					Try
						If IsDBNull(Lector.Rows(J)(I)) Then
							Lector.Rows(J)(I) = ""
						End If
					Catch ex As Exception
						'Lector.Rows(J)(I) = ""
					End Try

				Next I
				If IsDBNull(Lector.Rows(J)("CuentaNIIF")) Then
					Lector.Rows(J)("CuentaNIIF") = 0
				End If
				If IsDBNull(Lector.Rows(J)("CuentaPCGA")) Then
					Lector.Rows(J)("CuentaPCGA") = 0
				End If
				If IsDBNull(Lector.Rows(J)("Regimen")) Then
					Lector.Rows(J)("Regimen") = 0
				End If
				If IsDBNull(Lector.Rows(J)("Sucursal")) Then
					Lector.Rows(J)("Sucursal") = 0
				End If
				If IsDBNull(Lector.Rows(J)("CCosto")) Then
					Lector.Rows(J)("CCosto") = 0
				End If
				If IsDBNull(Lector.Rows(J)("SubCCosto")) Then
					Lector.Rows(J)("SubCCosto") = 0
				End If

				If IsDBNull(Lector.Rows(J)("Detalle")) Then
					Lector.Rows(J)("Detalle") = 0
				End If
				Select Case PApl
					Case 1
						If IsDBNull(Lector.Rows(J)("Base2")) Then
							Lector.Rows(J)("Base2") = 0
						End If
						If IntOrigen = 1 Then
							Call DetalleInterfazDocumentos(PAno, PPeriodo, PDocumento, PStrFechaInicial, PStrFechaFinal, obj_variables_globales)
						End If
						If IntOrigen = 2 Then
							Call DetalleInterfazPagos(PAno, PPeriodo, PDocumento, PStrFechaInicial, PStrFechaFinal, obj_variables_globales)
						End If
						If IntOrigen = 3 Then
							Call DetalleInterfazCausacion(PAno, PPeriodo, PDocumento, PStrFechaInicial, PStrFechaFinal, obj_variables_globales)
						End If
					Case 3
						Call DetalleInterfazNomina(PAno, PPeriodo, PDocumento, PConcepto, PFecha, PDestinoNom, PGeneral, PVacaciones, PRetirados, obj_variables_globales)
				End Select


				'' Nomina
				If IntOrigen = 4 Then

				End If
				' aBASTO
				If IntOrigen = 5 Then

				End If

			Next J


			Strsql = "DELETE  From Tblinterfaz where intvalor = 0"
			'Strsql = Strsql & " And StrCuenta is null"
			If Pasavalorcero Then
				Strsql += " And IntEstado <> 2"
			End If
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Strsql = "Update tblinterfaz set intNaturaleza = 1,"
			Strsql = Strsql & " intvalor = abs(intvalor)"
			Strsql = Strsql & " where intvalor < 0"
			Strsql = Strsql & " And IntNaturaleza = 2"

			If IsNothing(Hapdetalle_proceso) Then
				Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			Else
				Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)
				If mensaje <> "OK" And Proceso_Happgiweb = False Then
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), mensaje)
				ElseIf mensaje <> "OK" And Proceso_Happgiweb = True Then
					Throw New ApplicationException(mensaje)
				End If
			End If


			Strsql = "Update tblinterfaz set intNaturaleza = 2,"
			Strsql = Strsql & " intvalor = abs(intvalor)"
			Strsql = Strsql & " where intvalor < 0"
			Strsql = Strsql & " And IntNaturaleza = 1"

			If IsNothing(Hapdetalle_proceso) Then
				Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
			Else
				Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)
				If mensaje <> "OK" And Proceso_Happgiweb = False Then
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), mensaje)
				ElseIf mensaje <> "OK" And Proceso_Happgiweb = True Then
					Throw New ApplicationException(mensaje)
				End If
			End If

			Dim IntRegistros As Integer = 0
			IntRegistros = Cl_FuncionesBD.GetInterfazRegistros(obj_variables_globales)
			If IntRegistros = 0 Then
				Dim Pcomprobante As String = ""
				Pcomprobante = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion.TxtClave.Text, "StrComprobante", obj_variables_globales)
				If Pcomprobante <> "0" And Pcomprobante <> "" Then
					Cl_FuncionesBD.EliminaDocumentoCon(Pcomprobante, PDocumento, False, False, obj_variables_globales)
				End If



			End If


			'If MintProcesarInterfaz = 1 Then
			'    Screen.MousePointer = vbDefault
			'    MensajeCritico("Proceso no generado")
			'End If
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' Detalle interfaz documentos
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    DatoInvalidoTr
	'''    EvaluaTerceroTransacciones
	'''    GetQryInterfaz
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub DetalleInterfazDocumentos(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PintDocumento As Long, ByVal PStrFechaInicial As String, ByVal PStrFechaFinal As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim BytCabeza As Byte
		Dim StrCondicion As String
		Dim StrCondicion1 As String = ""
		Dim PintMensaje As Byte
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
			End If

			MintTipo = 0
			BytCabeza = Lector.Rows(J)("Cabeza")
			MstrSucursal1 = "'" & Lector.Rows(J)("Sucursal") & "'"

			Select Case Lector.Rows(J)("Sucursal")
				Case "="
					Select Case BytCabeza
						Case 0
							MstrSucursal1 = "TblDetalleDocumentos.StrSucursal"
						Case 1
							MstrSucursal1 = "TblDocumentos.StrSucursal"
						Case 2
							MstrSucursal1 = "TblDocumentos.StrSucursal"
					End Select
				Case "=C"
					MstrSucursal1 = "TblDocumentos.StrSucursal"
			End Select

			Select Case Lector.Rows(J)("Documento")
				Case "Fecha"
					'730548
					'Si todos los documentos del Dia estan anulados, se mostrara anulado el comprobante
					IntEstado = "CASE Sum(CASE IntEstado When 0 THEN 0  ELSE 1 END) When COUNT(IntEstado) Then 2 ElSE 0 END"
					'730926 - Se identifica que tiene una parametrizacion de agrupacion por fecha para que cuadre los documentos si hay diferencias.
					AgrDocFec = True
				Case Else
					IntEstado = "max(IntEstado)"
			End Select

			MstrCCosto = "TblDocumentos.StrCCosto"
			MstrCCosto = "'" & Lector.Rows(J)("CCosto") & "'"
			Select Case Lector.Rows(J)("CCosto")
				Case "="
					Select Case BytCabeza
						Case 0
							MstrCCosto = "TblDetalleDocumentos.StrCCosto"
						Case 1, 2
							MstrCCosto = "TblDocumentos.StrCCosto"
					End Select
				Case "=C"
					MstrCCosto = "TblDocumentos.StrCCosto"
			End Select

			MstrSubCCosto = "'" & Lector.Rows(J)("SubCCosto") & "'"
			Select Case Lector.Rows(J)("SubCCosto")
				Case "="
					Select Case BytCabeza
						Case 0
							MstrSubCCosto = "TblDetalleDocumentos.StrSubCCosto"
						Case 1, 2
							MstrSubCCosto = "TblDocumentos.StrSubCCosto"
					End Select
				Case "=C"
					MstrSubCCosto = "TblDocumentos.StrSubCCosto"
			End Select

			MstrActivo = "0"
			If BytCabeza = 0 Then
				MstrActivo = "LTRIM(RTRIM(TblDetalleDocumentos.StrActivoFijo))"
			Else
				MstrActivo = "0"
			End If

			MstrForpago = "0"
			If BytCabeza = 2 Then
				MstrForpago = Lector.Rows(J)("FormaPago")
			End If

			MstrValorA = 0
			PintMensaje = 0
			Select Case BytCabeza
				Case 0, 1
					Select Case Lector.Rows(J)("Valor")
						Case "Valor"
							MstrValorA = "Sum(TblDetalleDocumentos.IntValorTotal)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntValor)"
								MintTipo = 1
							End If
							'If BytCabeza = 2 Then
							'    MstrValorA = "Sum(QryDocumentosPago.IntPago)"
							'    MintTipo = 2
							'End If
						Case "Descuento"
							MstrValorA = "Sum(TblDetalleDocumentos.IntValorDescuento)"
							'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintCabeza = 1 Then
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.InTDDescuento)"
								MintTipo = 1
							End If
						Case "Descuento Fin"
							MstrValorA = "0"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntValDescuentoFin)"
								MintTipo = 1
							End If

						Case "SubTotal"
							MstrValorA = "Sum(TblDetalleDocumentos.IntValorTotal) - Sum(TblDetalleDocumentos.IntValorDescuento)"
							If BytCabeza = 1 Then
								'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintCabeza = 1 Then
								'If MintdETALLE = 0 Then
								MstrValorA = "(Sum(TblDocumentos.InTSubtotal))"
								MintTipo = 1
								'End If
							End If
						Case "Iva"
							MstrValorA = "(Sum(TblDetalleDocumentos.IntValorIva))"
							'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintCabeza = 1 Then
							If BytCabeza = 1 Then
								MstrValorA = "(Sum(TblDocumentos.InTIva))"
								MintTipo = 1
							End If

						Case "Total"
							MstrValorA = "Sum(TblDetalleDocumentos.IntValorTotal) + Sum(TblDetalleDocumentos.IntValorIVA) - Sum(TblDetalleDocumentos.IntValorDescuento)"
							'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintCabeza = 1 Then
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.InTTotal)"
								MintTipo = 1
							End If
						Case "Costo"
							'MstrValor = "Sum(round(TblDetalleDocumentos.IntValorCosto,0))"
							MstrValorA = "Sum(TblDetalleDocumentos.IntValorCosto)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntOtrosCobros)"
								MintTipo = 1
							End If
						Case "Costo Agr"
							If BytCabeza = 1 Then

							Else
								PintMensaje = 1
								'MensajeCritico ("El Valor  " & LarrRegistro(6) & " no se puede calcular por cada Clase")
							End If
							MstrValorA = "Sum(TblDocumentos.IntCostoAgregado)"
							MintTipo = 1


						Case "Neto"
							'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintManSerie = 1 Then
							If BytCabeza = 1 Then

							Else
								PintMensaje = 1

							End If
							MstrValorA = "Sum(TblDocumentos.InTNeto)"
							MintTipo = 1
						Case "ReteFte"



							MstrValorA = "(Sum(TblDetalleDocumentos.IntReteFte))"
							If BytCabeza = 1 Then
								MstrValorA = "(Sum(TblDocumentos.InTRetFte))"
								MintTipo = 1
							End If
							StrCondicion1 = " And TblDocumentos.InTRetFte <> 0"


						Case "ReteCree"
							If BytCabeza = 1 Then
							Else
								PintMensaje = 1
							End If

							MstrValorA = "Sum(TblDocumentos.InTRetCree)"
							MintTipo = 1
							StrCondicion1 = " And TblDocumentos.InTRetCree <> 0"




						Case "ReteIva"
							'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Then
							If BytCabeza = 1 Then
							Else
								PintMensaje = 1
							End If
							MstrValorA = "Sum(TblDocumentos.InTRetIva)"
							MintTipo = 1
						Case "ReteIca"
							'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Then
							If BytCabeza = 1 Then
							Else
								PintMensaje = 1
							End If
							MstrValorA = "Sum(TblDocumentos.InTRetIca)"
							MintTipo = 1
						Case "Fletes"
							If BytCabeza = 1 Then
								'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Then
							Else
								PintMensaje = 1
							End If
							MstrValorA = "Sum(TblDocumentos.InTFletes)"
							MintTipo = 1
						Case "Intereses"
							If BytCabeza = 1 Then
								'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Then
							Else
								PintMensaje = 1
							End If
							MstrValorA = "Sum(TblDocumentos.InTIntereses)"
							MintTipo = 1
						Case "Impuesto1"


							MstrValorA = "Sum(TblDetalleDocumentos.IntVrImpuesto1)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntVrImpuesto1)"
								MintTipo = 1
							End If
						Case "Impuesto2"

							MstrValorA = "Sum(TblDetalleDocumentos.IntVrImpuesto2)"
							If BytCabeza = 1 Then
								MstrValorA = String.Empty
							End If
						Case "Valor P1"
							MstrValorA = "Sum(TblDocumentos.IntValorPar1)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntValorPar1)"
								MintTipo = 1
							End If
						Case "Valor P2"
							MstrValorA = "Sum(TblDocumentos.IntValorPar2)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntValorPar2)"
								MintTipo = 1
							End If
						Case "Valor P3"
							MstrValorA = "Sum(TblDocumentos.IntValorPar3)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntValorPar3)"
								MintTipo = 1
							End If
						Case "Valor P4"
							MstrValorA = "Sum(TblDocumentos.IntValorPar4)"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntValorPar4)"
								MintTipo = 1
							End If
						Case "Cambio"
							If BytCabeza = 1 Then
								MstrValorA = "Sum(TblDocumentos.IntCambio)"
								MintTipo = 1
							End If

						Case Else
							DatoInvalidoTr()


					End Select
				Case 2
					Select Case Lector.Rows(J)("Valor")
						Case "Valor"
							MstrValorA = "Sum(QryDocumentosPago.IntPago)"
							MintTipo = 2
						Case "Cambio"
							MstrValorA = "Sum(TblDocumentos.IntCambio)"
							MintTipo = 2
						Case Else
							DatoInvalidoTr()


					End Select
			End Select

			'If PintMensaje = 1 Then
			'    a = ("El Valor  " & LarrRegistro(6) & " no se puede calcular por cada Clase")
			'    a = a & vbCrLf
			'    a = a & "Tipo:       " & LarrRegistro(3) & vbCrLf
			'    a = a & "transaccion:" & LarrRegistro(4) & vbCrLf
			'    MensajeCritico(a)
			'End If
			MstrBase1 = 0
			MstrBase2a = 0

			MstrBanco = "0"
			MstrConceptoPago = "0"
			Lector.Rows(J)("Base") = Trim(Lector.Rows(J)("Base"))
			Select Case Lector.Rows(J)("Base")

				Case "SubTotal"
					MstrBase1 = "Sum(TblDetalleDocumentos.IntValorTotal) - Sum(TblDetalleDocumentos.IntValorDescuento)"
					'If Len(LarrRegistro(4)) = 0 Then
					'If Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0 Then
					If BytCabeza = 1 Then
						MstrBase1 = "Sum(TblDocumentos.InTSubtotal)"
					End If
				Case "Iva"
					MstrBase1 = "Sum(TblDetalleDocumentos.IntValorIva) "
					'If Len(LarrRegistro(4)) = 0 Then
					'If Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0 Then
					'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintManSerie = 1 Then
					If BytCabeza = 1 Then

						MstrBase1 = "Sum(TblDocumentos.InTIva)"
					End If
				Case "Fletes"
					If BytCabeza = 1 Then

						MstrBase1 = "Sum(TblDocumentos.InTFletes)"
					End If
				Case "Valor P1"
					If BytCabeza = 1 Then
						MstrBase1 = "Sum(TblDocumentos.IntValorPar1)"
					End If
				Case "Base"
					If BytCabeza = 1 Then
						MstrBase1 = Lector.Rows(J)("Base")
						DatoInvalidoTr()
					Else
						MstrBase1 = "Sum(TblDetalleDocumentos.IntVlrBaseImpto) "
					End If

				Case ""
					MstrBase1 = 0
				Case "0"
					MstrBase1 = 0
				Case Else
					MstrBase1 = Lector.Rows(J)("Base")
					DatoInvalidoTr()


			End Select





			Lector.Rows(J)("Base2") = Trim(Lector.Rows(J)("Base2"))

			Select Case Lector.Rows(J)("Base2")

				Case "SubTotal"
					MstrBase2a = "Sum(TblDetalleDocumentos.IntValorTotal) - Sum(TblDetalleDocumentos.IntValorDescuento)"
					'If Len(LarrRegistro(4)) = 0 Then
					'If Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0 Then
					If BytCabeza = 1 Then
						MstrBase2a = "Sum(TblDocumentos.InTSubtotal)"
					End If
				Case "Iva"
					MstrBase2a = "Sum(TblDetalleDocumentos.IntValorIva) "
					'If Len(LarrRegistro(4)) = 0 Then
					'If Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0 Then
					'If (Len(LarrRegistro(5)) = 0 And Len(LarrRegistro(23)) = 0) Or MintManSerie = 1 Then
					If BytCabeza = 1 Then

						MstrBase2a = "Sum(TblDocumentos.InTIva)"
					End If
				Case "Fletes"
					If BytCabeza = 1 Then

						MstrBase2a = "Sum(TblDocumentos.InTFletes)"
					End If
				Case "Base"
					If BytCabeza = 1 Then
						MstrBase2a = Lector.Rows(J)("Base")
						DatoInvalidoTr()
					Else
						MstrBase2a = "Sum(TblDetalleDocumentos.IntVlrBaseImpto) "
					End If
				Case ""
					MstrBase2a = 0
				Case "0"
					MstrBase2a = 0
				Case Else
					MstrBase2a = Lector.Rows(J)("Base2")
					DatoInvalidoTr()


			End Select

			EvaluaTerceroTransacciones(1, BytCabeza, obj_variables_globales)

			MstrForpago = "0"
			MstrBanco = "0"
			MstrConceptoPago = "0"


			MstrValorA = "(" & MstrValorA & ") * " & Lector.Rows(J)("Porcentaje")

			'MstrValor = "Round(" & MstrValor & "," & GintDecimalesCon & ")"
			'MstrBase1 = "Round(" & MstrBase1 & "," & GintDecimalesCon & ")"

			Select Case Lector.Rows(J)("CuentaPCGA")
				Case "="
					MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
				Case Else
					MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
			End Select


			Select Case Lector.Rows(J)("CuentaNIIF")
				Case "="
					MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"
				Case Else
					MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"
			End Select



			Select Case Lector.Rows(J)("Naturaleza")
				Case "0"
					MstrNaturaleza = Lector.Rows(J)("Naturaleza")
				Case Else
					MstrNaturaleza = Lector.Rows(J)("Naturaleza")
			End Select
			Select Case MintTipo
				Case 1



					'  encabezado

					Strsql = GetQryInterfaz(PAno, PPeriodo, MintTipo, IntSeccion, obj_variables_globales)

					'Strsql = Strsql & " FROM (TblCiudades INNER JOIN TblTerceros ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) INNER JOIN TblDocumentos ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero"
					Strsql += "FROM  TblDocumentos" & vbCrLf

					Strsql += "Left Join TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
					Strsql += "Inner join TblTerceros As TblTerceroAux ON TblTerceroAux.StrIdTercero = TblDocumentos.StrTerceroAux" & vbCrLf
					Strsql += "Left Join TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
					Strsql += "Left Join TblActividadEco ON TblTerceros.StrActividadEco = TblActividadEco.StrIdActividadEco" & vbCrLf

					'If  Not IsNothing(Hapdetalle_proceso)

					'Strsql += "Left Join TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
					'Strsql += "Left Join TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
					'Strsql += "Left Join TblActividadEco ON TblTerceros.StrActividadEco = TblActividadEco.StrIdActividadEco" & vbCrLf

					'End If

					'Strsql += "Left Join TblTarifasCree ON TblActividadEco.IntTarifaCree = TblTarifasCree.IntIdTarifaCree" & vbCrLf
					StrCondicion = "WHERE TblDocumentos.IntEmpresa = " & EmpresaActual & vbCrLf

					If PStrFechaInicial = "0" And PStrFechaFinal = "0" Then
						StrCondicion += "AND TblDocumentos.Intano = " & AgnoActual & vbCrLf
						StrCondicion += "AND TblDocumentos.IntPeriodo = " & PeriodoActual & vbCrLf
					Else
						StrCondicion += "AND cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & PStrFechaInicial & "' AND '" & PStrFechaFinal & "'" & vbCrLf

					End If

					If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
						StrCondicion += "And TblDocumentos.IntDocumento not in (Select IntDocumento From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
					End If

					Dim PCombo As New HgiComboTabla

					PCombo.TxtClave.Text = Lector.Rows(J)("TipoTercero")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


					PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntRegimen", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("TarActividad")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblActividadEco.IntTarifaCree", obj_variables_globales)



					PCombo.TxtClave.Text = Lector.Rows(J)("Clase")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrClase", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Vendedor")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrDVendedor", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Cartera")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.IntCartera", obj_variables_globales)
					'If Lector.Rows(J)("Cartera") <> "*" Then
					'StrCondicion = StrCondicion & " And TblDocumentos.IntCartera = " & Lector.Rows(J)("Cartera")
					'End If

					'If Lector.Rows(J)("FormaPago") = "" Or Lector.Rows(J)("FormaPago") = "*" Then
					'Else
					'    StrCondicion = StrCondicion & " And TblDocumentos.IntFormapago = " & Lector.Rows(J)("FormaPago")
					'End If
					PCombo.TxtClave.Text = Lector.Rows(J)("SucursalF")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrSucursal", obj_variables_globales)


					PCombo.TxtClave.Text = Lector.Rows(J)("CCostoF")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrCCosto", obj_variables_globales)

					If PintDocumento > 0 Then
						StrCondicion += " And TblDocumentos.intDocumento = " & PintDocumento
					End If

					Strsql += StrCondicion
					Strsql += " GROUP BY TblDocumentos.IntTransaccion"
					If UCase(Left(MstrDocumentoAg, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & StrDocumento
					End If
					If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrDocRef
					End If
					If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrAgrupar
					End If
					If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrTercero
					End If
					If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrTercero2
					End If
					If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrCuentaPCGA
					End If
					If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrCuentaNIIF
					End If

					If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrFecha1
					End If
					If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrSucursal1
					End If
					If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrCCosto
					End If
					If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrSubCCosto
					End If
					If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrNaturaleza
					End If
					If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrDetalle
					End If
					If UCase(Left(MstrBase1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrBase1
					End If
					If UCase(Left(MstrBase2a, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrBase2a
					End If



					Strsql += " HAVING TblDocumentos.IntTransaccion= '" & Lector.Rows(J)("Transaccion") & "'" & vbCrLf
				Case 0




					' detalle 

					Strsql = GetQryInterfaz(PAno, PPeriodo, MintTipo, IntSeccion, obj_variables_globales)

					'Dim happgi As Boolean = true



					'Strsql = Strsql & " FROM TblLineas INNER JOIN (TblCiudades INNER JOIN (TblGrupos INNER JOIN (TblTerceros INNER JOIN (TblProductos INNER JOIN (TblDocumentos INNER JOIN TblDetalleDocumentos ON (TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento) AND (TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion) AND (TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa)) ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto) ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero) ON TblGrupos.StrIdGrupo = TblProductos.StrGrupo) ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) ON TblLineas.StrIdLinea = TblProductos.StrLinea"
					Strsql += "FROM TblDetalleDocumentos" & vbCrLf
					Strsql += "inner join TblDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento " & vbCrLf
					Strsql += "Inner join TblTerceros ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
					Strsql += "Inner join TblCiudades ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad" & vbCrLf
					Strsql += "Inner join TblTerceros As TblTerceroAux ON TblTerceroAux.StrIdTercero = TblDocumentos.StrTerceroAux" & vbCrLf

					If IsNothing(Hapdetalle_proceso) Then

						Strsql += "Inner Join TblProductos On TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
						Strsql += "Inner Join TblGrupos ON TblGrupos.StrIdGrupo = TblProductos.StrGrupo" & vbCrLf
						Strsql += "Inner join TblLineas ON TblLineas.StrIdLinea = TblProductos.StrLinea" & vbCrLf


					End If

					StrCondicion = "Where TblDocumentos.IntTransaccion= '" & Lector.Rows(J)("Transaccion") & "'" & vbCrLf
					StrCondicion += "And TblDocumentos.intempresa = " & EmpresaActual & vbCrLf

					If PStrFechaInicial = "0" And PStrFechaFinal = "0" Then
						StrCondicion += "AND TblDocumentos.Intano = " & AgnoActual & vbCrLf
						StrCondicion += "AND TblDocumentos.IntPeriodo = " & PeriodoActual & vbCrLf
					Else
						StrCondicion += "AND cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & PStrFechaInicial & "' AND '" & PStrFechaFinal & "'" & vbCrLf

					End If
					If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
						StrCondicion += "And TblDocumentos.IntDocumento not in (Select IntDocumento From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
					End If

					'If PintReprocesa = 0 Then
					'  StrCondicion = StrCondicion & " And TblDocumentos.intExportado = 0"
					'End If
					If PintDocumento > 0 Then
						StrCondicion += "And TblDocumentos.intDocumento = " & PintDocumento & vbCrLf

					End If

					Dim PCombo As New HgiComboTabla
					PCombo.TxtClave.Text = Lector.Rows(J)("Clase")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblProductos.StrClase", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("TipoTercero")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


					PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntRegimen", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Vendedor")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrDVendedor", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Iva")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblProductos.IntIva", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("RetFte")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblProductos.IntRetencion", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Impuesto1")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblProductos.IntImpuesto1", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("Impuesto2")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblProductos.IntImpuesto2", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("SucursalF")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDetalleDocumentos.StrSucursal", obj_variables_globales)

					PCombo.TxtClave.Text = Lector.Rows(J)("CCostoF")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDetalleDocumentos.StrCCosto", obj_variables_globales)






					StrCondicion += StrCondicion1



					Strsql += StrCondicion
					Strsql += " GROUP BY TblDocumentos.IntTransaccion"
					If UCase(Left(MstrDocumentoAg, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & StrDocumento
					End If
					If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrDocRef
					End If
					If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrAgrupar
					End If
					If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrTercero
					End If
					If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrTercero2
					End If
					If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrCuentaPCGA
					End If
					If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrCuentaNIIF
					End If

					If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrFecha1
					End If
					If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrSucursal1
					End If
					If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrCCosto
					End If
					If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrSubCCosto
					End If
					Strsql = Strsql & ", TblDetalleDocumentos.StrActivoFijo"
					If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrNaturaleza
					End If
					If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrDetalle
					End If
					If UCase(Left(MstrBase1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrBase1
					End If
					If UCase(Left(MstrBase2a, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrBase2a
					End If

				Case 2



					'  Pago

					Strsql = GetQryInterfaz(PAno, PPeriodo, MintTipo, IntSeccion, obj_variables_globales)
					Strsql += "FROM  QryDocumentosPago" & vbCrLf
					Strsql += "Inner join TblDocumentos On QryDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa And QryDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion And QryDocumentosPago.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
					Strsql += "Inner join TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
					Strsql += "Inner join TblTerceros As TblTerceroAux ON TblTerceroAux.StrIdTercero = TblDocumentos.StrTerceroAux" & vbCrLf
					If IsNothing(Hapdetalle_proceso) Then
						StrCondicion = "Where QryDocumentosPago.intano = " & AgnoActual & vbCrLf
						StrCondicion += "And QryDocumentosPago.intperiodo = " & PeriodoActual & vbCrLf
						StrCondicion += "And QryDocumentosPago.intempresa = " & EmpresaActual & vbCrLf
					Else
						StrCondicion = "Where QryDocumentosPago.intempresa = " & EmpresaActual & vbCrLf
						StrCondicion += "And QryDocumentosPago.IntTransaccion = " & Lector.Rows(J)("Transaccion") & vbCrLf
					End If

					If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
						StrCondicion += "And QryDocumentosPago.IntDocumento not in (Select IntDocumento From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
					End If


					Dim PCombo As New HgiComboTabla
					PCombo.TxtClave.Text = Lector.Rows(J)("FormaPago")
					StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "QryDocumentosPago.IntForPago", obj_variables_globales)


					'If Lector.Rows(J)("FormaPago") = "" Or Lector.Rows(J)("FormaPago") = "*" Then
					'Else
					'    StrCondicion = StrCondicion & " And TblDocumentos.IntFormapago = " & Lector.Rows(J)("FormaPago")
					'End If

					If PintDocumento > 0 Then
						StrCondicion += " And QryDocumentosPago.intDocumento = " & PintDocumento
					End If

					Strsql += StrCondicion
					Strsql += " GROUP BY QryDocumentosPago.IntTransaccion"
					If UCase(Left(MstrDocumentoAg, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & StrDocumento
					End If
					If BytCabeza = 2 Then
						Strsql = Strsql & ", " & MStrDocRef
					Else
						If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
							Strsql = Strsql & ", " & MStrDocRef
						End If
					End If

					If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrAgrupar
					End If
					If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrTercero
					End If
					If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & mStrTercero2
					End If
					If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrCuentaPCGA
					End If
					If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MStrCuentaNIIF
					End If

					If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrFecha1
					End If
					If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrSucursal1
					End If
					If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrCCosto
					End If
					If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrSubCCosto
					End If
					If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrNaturaleza
					End If
					If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrDetalle
					End If
					If UCase(Left(MstrBase1, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrBase1
					End If
					If UCase(Left(MstrBase2a, 3)) = UCase("tbl") Then
						Strsql = Strsql & ", " & MstrBase2a
					End If



					Strsql += " HAVING QryDocumentosPago.IntTransaccion= '" & Lector.Rows(J)("Transaccion") & "'" & vbCrLf

			End Select
			'If PBolExporto = False Then

			''********proceso para validar si es happgi

			If Not IsNothing(Hapdetalle_proceso) Then


				Strsql = Strsql.Replace("TblDocumentos", "TMPInterfazTblDocumentos")
				'Strsql = Strsql.Replace("TblTerceros","TMPInterfazTblDocumentos")
				Strsql = Strsql.Replace("TblDetalleDocumentos", "TMPInterfazTblDetalleDocumentos")

				If Strsql.Contains("QryDocumentosPago") Then
					Strsql = Strsql.Replace("QryDocumentosPago.IntPago", "TMPInterfazTblDocumentosPago.IntValor")
					Strsql = Strsql.Replace("QryDocumentosPago", "TMPInterfazTblDocumentosPago")
				End If

				'Strsql = Strsql.Replace("StrIdTercero","StrTercero")

				''** Se cambia por el valor que tiene el documento
				If Strsql.Contains("TMPInterfazTblDocumentos.strNombre") Then

					Strsql = Strsql.Replace(", TMPInterfazTblDocumentos.strNombre", "")
					Strsql = Strsql.Replace("TMPInterfazTblDocumentos.strNombre", String.Format("'{0}'", Hapdetalle_proceso("strNombre")))

				End If

				If Strsql.Contains("TMPInterfazTblDocumentos.strNombre") Then

					Strsql = Strsql.Replace(", TMPInterfazTblDocumentos.strNombre", "")
					Strsql = Strsql.Replace("TMPInterfazTblDocumentos.strNombre", String.Format("'{0}'", Hapdetalle_proceso("strNombre")))

				End If



				'TblProductos.IntIva
				If Strsql.Contains("TblProductos.IntIva") Then
					Strsql = Strsql.Replace("TblProductos.IntIva", "TMPInterfazTblDetalleDocumentos.IntIdIva")
				End If

				'TblProductos.IntImpuesto1
				If Strsql.Contains("TblProductos.IntImpuesto1") Then
					Strsql = Strsql.Replace("TblProductos.IntImpuesto1", "TMPInterfazTblDetalleDocumentos.IntIdImpuesto1")
				End If

				'TblProductos.IntImpuesto2
				If Strsql.Contains("TblProductos.IntImpuesto2") Then
					Strsql = Strsql.Replace("TblProductos.IntImpuesto2", "TMPInterfazTblDetalleDocumentos.IntIdImpuesto2")
				End If

				'TblProductos.StrClase
				If Strsql.Contains("TblProductos.StrClase") Then
					Strsql = Strsql.Replace("TblProductos.StrClase", "TMPInterfazTblDetalleDocumentos.StrClase_det")
				End If

				'TblProductos.IntRetencion
				If Strsql.Contains("TblProductos.IntRetencion") Then
					Strsql = Strsql.Replace("TblProductos.IntRetencion", "TMPInterfazTblDetalleDocumentos.IntIdRetencion")
				End If

				'TMPInterfazTblDocumentos.IntRegimen
				If Strsql.Contains("TMPInterfazTblDocumentos.IntRegimen") Then
					Strsql = Strsql.Replace("TMPInterfazTblDocumentos.IntRegimen", "TblTerceros.IntRegimen")
				End If

				Dim resp_ejc As String = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)

				If resp_ejc <> "OK" Then
					Hapdetalle_proceso.Item("Contabilizado") = 0
					Hapdetalle_proceso.Item("Resultado") = resp_ejc

				End If

			Else

				If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
					ErrorExportacion(1)

				End If

			End If


		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' Detalle interfaz nómina
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="Pconcepto">Concepto</param>
	''' <param name="PFecha">Fecha</param>
	''' <param name="PDestino">Destino</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    DetalleInterfazNominaConceptos
	'''    DetalleInterfazNominaPagos
	'''    DetalleInterfazNominaSeguridadSocial
	''' </see></remarks>
	Public Shared Sub DetalleInterfazNomina(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PDocumento As Long, ByVal Pconcepto As String, ByVal PFecha As Date, ByVal PDestino As Integer, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		' Nomina
		Try
			MstrFecha1 = "'" & PFecha & "'"
			StrDocumento = PDocumento
			If IntOrigen = 1 Then
				DetalleInterfazNominaConceptos(PAno, PPeriodo, Pconcepto, PGeneral, PVacaciones, PRetirados, obj_variables_globales)
			End If
			If IntOrigen = 2 Then
				DetalleInterfazNominaPagos(PAno, PPeriodo, Pconcepto, PDestino, PGeneral, PVacaciones, PRetirados, obj_variables_globales)
			End If
			If IntOrigen = 3 Then
				DetalleInterfazNominaSeguridadSocial(PAno, PPeriodo, PGeneral, PVacaciones, PRetirados, False, obj_variables_globales)
			End If
		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Detalle interfaz nómina conceptos
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PConcepto">Concepto</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    EvaluaTerceroNomina
	'''    GetQryInterfaz
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    ErrorExportacion
	''' </see></remarks>
	Public Shared Sub DetalleInterfazNominaConceptos(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PConcepto As String, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim IntPorcentaje As Single
		Try

			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
			End If

			IntSeccion = 1
			MintTipo = 0
			MstrConcepto = Lector.Rows(J)("Concepto")

			Select Case Lector.Rows(J)("Concepto")
				Case "=", "*"
					MstrConcepto = "TblLiquidacion.StrConcepto"
				Case Else
					If Lector.Rows(J)("Concepto") = "0" Then
						MstrSucursal1 = "0"
					Else
						MstrConcepto = "TblLiquidacion.StrConcepto"
					End If
			End Select





			Select Case Lector.Rows(J)("Valor")

				Case "Valor"
					MstrValorA = "Sum(ABS(TblLiquidacion.InTValor))"
				Case Else
					MstrValorA = "Sum(ABS(TblLiquidacion.InTValor))"
					'DatoInvalidoNom()



			End Select
			IntPorcentaje = Lector.Rows(J)("Porcentaje")
			MstrValorA = MstrValorA & " * " & IntPorcentaje


			EvaluaTerceroNomina(1)
			MStrCuentaPCGA = Lector.Rows(J)("CuentaPCGA")
			MStrCuentaNIIF = Lector.Rows(J)("CuentaNIIF")

			MStrDocRef = "TblLiquidacion.intDocumento"
			MstrBase1 = "0"
			MstrBase2a = "0"

			MstrConceptoPago = PConcepto
			Select Case Lector.Rows(J)("Base")
				Case "Base"
					MstrBase1 = "Sum(ABS(TblLiquidacion.InTBase))"
				Case Else



			End Select

			MstrActivo = "0"
			MstrForpago = "0"
			MstrBanco = "0"
			MstrConceptoPago = PConcepto
			IntEstado = "0"
			Strsql = GetQryInterfaz(PAno, PPeriodo, 2, IntSeccion, obj_variables_globales)

			'Strsql = Strsql & " FROM ((TblEmpleados INNER JOIN TblLiquidacion ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado) INNER JOIN TblFondos AS TblFondoPensiones ON TblEmpleados.StrFondoPensiones = TblFondoPensiones.StrIdFondo) INNER JOIN TblFondos AS TblFondoSalud ON TblEmpleados.StrFondoSalud = TblFondoSalud.StrIdFondo"
			Strsql += "FROM TblLiquidacion" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "INNER JOIN TblFondos AS TblFondoPensiones ON TblEmpleados.StrFondoPensiones = TblFondoPensiones.StrIdFondo" & vbCrLf
			Strsql += "INNER JOIN TblFondos AS TblFondoSalud ON TblEmpleados.StrFondoSalud = TblFondoSalud.StrIdFondo" & vbCrLf
			Strsql += "INNER JOIN TblConceptosNom  ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf

			Strsql += "WHERE TblLiquidacion.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblLiquidacion.IntAno = " & AgnoActual & vbCrLf
			Strsql += "And TblLiquidacion.IntPeriodo = " & PeriodoActual & vbCrLf
			Strsql += Cl_FuncionesBD.CondicionEstadoEmpleados(PGeneral, PVacaciones, PRetirados)


			Dim PCombo As New HgiComboTabla
			PCombo.TxtClave.Text = Lector.Rows(J)("Concepto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblLiquidacion.StrConcepto", obj_variables_globales)


			PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.IntRegimen", obj_variables_globales)


			PCombo.TxtClave.Text = Lector.Rows(J)("Sucursal")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrSucursal", obj_variables_globales)



			PCombo.TxtClave.Text = Lector.Rows(J)("CCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrCCosto", obj_variables_globales)





			PCombo.TxtClave.Text = Lector.Rows(J)("SubCCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrSubCCosto", obj_variables_globales)



			Strsql = Strsql & " GROUP BY TblLiquidacion.IntEmpresa" & vbCrLf
			If UCase(Left(VComp, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & VComp
			End If

			If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrAgrupar
			End If
			If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrFecha1
			End If

			If UCase(Left(StrDocumento, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & StrDocumento
			End If

			If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrDocRef
			End If

			If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero
			End If
			If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero2
			End If

			If UCase(Left(MstrRegimen, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrRegimen
			End If

			If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSucursal1
			End If

			If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrCCosto
			End If

			If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSubCCosto
			End If

			If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrDetalle
			End If
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				ErrorExportacion(4)
			End If



		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub

	''' <summary>
	''' Detalle interfaz nómina pagos
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PConcepto">Concepto</param>
	''' <param name="PDestino">Destino</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    EvaluaTerceroNomina
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    GetQryInterfaz
	'''    Cl_Funciones
	'''    ErrorExportacion
	''' </see></remarks>
	Public Shared Sub DetalleInterfazNominaPagos(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PConcepto As String, ByVal PDestino As Integer, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim IntPorcentaje As Single
		Dim StrGroupBy1 As String = ""
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
			End If

			MintTipo = 0
			IntSeccion = Lector.Rows(J)("Seccion")
			Select Case Lector.Rows(J)("Valor")
				Case "Neto"
					MstrValorA = "Sum(Abs(TblNetos.InTValorNetos))"
			End Select
			MstrValorA = "Sum(Abs(TblNetos.InTValorNetos))"
			IntPorcentaje = Lector.Rows(J)("Porcentaje")
			MstrValorA = MstrValorA & " * " & IntPorcentaje

			EvaluaTerceroNomina(2, obj_variables_globales)

			If Lector.Rows(J)("CuentaPCGA") = "=" Then
				MStrCuentaPCGA = "TblBancos.StrCuentaPCGA"
			Else
				MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
			End If

			If Lector.Rows(J)("CuentaNIIF") = "=" Then
				MStrCuentaNIIF = "TblBancos.StrCuentaNIIF"
			Else
				MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"
			End If

			MstrBase1 = "0"
			MstrBase2a = "0"
			If PDestino = 2 Then
				MstrForpago = "TblNetos.IntFormaPago"
				MstrBanco = "TblNetos.StrBancoOr"
			Else
				MstrForpago = "0"
				MstrBanco = "0"


			End If



			Select Case Lector.Rows(J)("Base")
				Case "Base"
					MstrBase1 = "Sum(ABS(TblLiquidacion.InTBase))"

			End Select
			MstrActivo = "0"
			IntEstado = 0

			MstrConceptoPago = PConcepto

			Strsql = GetQryInterfaz(PAno, PPeriodo, 1, IntSeccion, obj_variables_globales)
			'Strsql = Strsql & " FROM TblBancos INNER JOIN (TblEmpleados INNER JOIN TblNetos ON TblEmpleados.StrIdEmpleado = TblNetos.StrEmpleado) ON TblBancos.StridBanco = TblNetos.StrBancoOr"
			Strsql += "FROM TblNetos" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "INNER JOIN TblBancos ON TblNetos.StrBancoOr = TblBancos.StridBanco" & vbCrLf
			Strsql += "Where TblNetos.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += "And TblNetos.IntAno = " & AgnoActual & vbCrLf
			Strsql += "And TblNetos.IntPeriodo = " & PeriodoActual & vbCrLf
			Strsql += Cl_FuncionesBD.CondicionEstadoEmpleados(PGeneral, PVacaciones, PRetirados)
			Dim PCombo As New HgiComboTabla
			PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.IntRegimen", obj_variables_globales)
			PCombo.TxtClave.Text = Lector.Rows(J)("Sucursal")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrSucursal", obj_variables_globales)
			PCombo.TxtClave.Text = Lector.Rows(J)("CCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrCCosto", obj_variables_globales)



			PCombo.TxtClave.Text = Lector.Rows(J)("SubCCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrSubCCosto", obj_variables_globales)


			'Strsql = Strsql & " GROUP BY TblEmpleados.StrIdEmpleado"
			'Strsql = Strsql & " GROUP BY TblNetos.IntFormapago"
			If UCase(Left(VComp, 3)) = UCase("tbl") Then
				AgregarGroupBy(StrGroupBy1, VComp)
			End If

			If UCase(Left(StrDocumento, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & StrDocumento
				AgregarGroupBy(StrGroupBy1, StrDocumento)
			End If

			If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & MstrFecha1
				AgregarGroupBy(StrGroupBy1, MstrFecha1)
			End If

			If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
				AgregarGroupBy(StrGroupBy1, MStrCuentaPCGA)
			End If

			If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
				AgregarGroupBy(StrGroupBy1, MStrCuentaNIIF)
			End If


			If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & MStrDocRef
				AgregarGroupBy(StrGroupBy1, MStrDocRef)
			End If

			If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & mStrTercero
				AgregarGroupBy(StrGroupBy1, mStrTercero)
			End If
			If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & mStrTercero2
				AgregarGroupBy(StrGroupBy1, mStrTercero2)
			End If

			If UCase(Left(MstrRegimen, 3)) = UCase("tbl") Then
				'AgregarGroupBy(StrGroupBy1, MstrRegimen)


			End If

			If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & MstrSucursal
				AgregarGroupBy(StrGroupBy1, MstrSucursal1)
			End If

			If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & MstrCCosto
				AgregarGroupBy(StrGroupBy1, MstrCCosto)
			End If

			If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & MstrSubCCosto
				AgregarGroupBy(StrGroupBy1, MstrSubCCosto)
			End If

			If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
				'Strsql = Strsql & ", " & MstrDetalle
				AgregarGroupBy(StrGroupBy1, MstrDetalle)
			End If
			If UCase(Left(MstrForpago, 3)) = UCase("tbl") Then
				AgregarGroupBy(StrGroupBy1, MstrForpago)
			End If
			If UCase(Left(MstrBanco, 3)) = UCase("tbl") Then
				AgregarGroupBy(StrGroupBy1, MstrBanco)
			End If
			Strsql = Strsql & StrGroupBy1
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				ErrorExportacion(4)
			End If
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' Agregar Group By
	''' </summary>
	''' <param name="PStrGroupBy">Group By</param>
	''' <param name="PstrAgregar">Campo agregar</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Private Shared Sub AgregarGroupBy(ByRef PStrGroupBy As String, ByVal PstrAgregar As String)
		If Len(PStrGroupBy) = 0 Then
			PStrGroupBy = "Group by " & PstrAgregar
		Else
			PStrGroupBy += "," & PstrAgregar


		End If

	End Sub

	''' <summary>
	''' Detalle interfaz nómina seguridad social
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesForms
	'''    EvaluaTerceroNomina
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub DetalleInterfazNominaSeguridadSocial(ByVal PAno As Integer, ByVal PPeriodo As Integer, PGeneral As Byte, PVacaciones As Byte, PRetirados As Byte, Optional ByVal RegistroPensionSLN As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim IntPorcentaje As Single
		Dim AporteSln As Byte
		Try
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				MesActual = obj_variables_globales.MesActual
			End If

			AporteSln = Cl_FuncionesBD.GetEmpresaCampoInteger("IntAportesSLN", obj_variables_globales)

			MintTipo = 0
			Select Case Lector.Rows(J)("Concepto")
				Case "Pension"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotP))"
				Case "Fsp Sol"
					MstrValorA = "Sum(Abs(TblPlu2.IntApoFspsSol))"
				Case "Fsp Sub"
					MstrValorA = "Sum(Abs(TblPlu2.IntApoFspsSub))"
				Case "Salud"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotS))"
				Case "UpcAd"
					MstrValorA = "Sum(Abs(TblPlu2.IntUpcAdic))"
				Case "Riesgos"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotRp))"
				Case "Caja de C."
					MstrValorA = "Sum(Abs(TblPlu2.IntCotCC))"
				Case "Icbf"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotIcbf))"
				Case "Sena"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotSena))"
				Case "Esap"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotEsap))"
				Case "MinE"
					MstrValorA = "Sum(Abs(TblPlu2.IntCotMen))"
				Case Else
					Throw New ApplicationException("Concepto no Valido " & Lector.Rows(J)("Concepto"))
					'Cl_FuncionesForms.MensajeCritico("Concepto no Valido " & Lector.Rows(J)("Concepto"), obj_variables_globales)

			End Select

			'Select Case LarrRegistro(5)
			'   Case "Neto"
			'      MstrValor = "Sum(Abs(TblNetos.InTValorNetos))"
			'End Select
			If AporteSln = 1 And RegistroPensionSLN = True And Lector.Rows(J)("Concepto") = "Pension" Then
				IntPorcentaje = 1
			Else
				IntPorcentaje = Lector.Rows(J)("Porcentaje")
			End If


			MstrValorA = MstrValorA & " * " & IntPorcentaje

			EvaluaTerceroNomina(3, obj_variables_globales)

			If Lector.Rows(J)("CuentaPCGA") = "=" Then
				MStrCuentaPCGA = "TblBancos.StrCuentaPCGA"
			Else
				MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
			End If
			If Lector.Rows(J)("CuentaNIIF") = "=" Then
				MStrCuentaNIIF = "TblBancos.StrCuentaNIIF"
			Else
				MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"
			End If

			MstrBase1 = "0"
			MstrBase2a = "0"
			MstrActivo = "0"
			MstrForpago = "0"
			MstrBanco = "0"
			MstrConceptoPago = "0"
			Select Case Lector.Rows(J)("Base")
				Case "Base"
					MstrBase1 = "Sum(ABS(TblLiquidacion.InTBase))"
					MstrBase1 = "0"

			End Select



			'Strsql = "INSERT INTO TblInterfaz (IntEmpresa,IntAno,IntPeriodo, StrSucursal,strcc,strSubcc,StrCuenta, StrComprobante, StrFecha, StrDocumento, StrDocRef, StrNit, StrDetalleD, IntNaturaleza, IntValorD, IntBaseD,StrUsuario )"
			'Strsql = Strsql & " SELECT " & Cl_VariablesGlobales.EmpresaActual & "," & PAno & "," & PPeriodo & "," & MstrSucursal & " , " & MstrCCosto & " , " & MstrSubCCosto & " , " & MStrCuenta & ", " & VComp & ", '" & MstrFecha & "'  AS Expr6, " & MstrDocumento & "  AS Expr7, " & mStrDocRef & " AS Expr8," & mStrTercero & " as Expr9, " & MstrDetalle & " AS Expr10, " & MstrNaturaleza & " AS Expr11," & MstrValor & " AS SumaDeIntValor," & MstrBase & " AS SumaDeIntbase,'" & Cl_VariablesGlobales.Usuario.Usuario & "'"
			Strsql = GetQryInterfaz(PAno, PPeriodo, 3, IntSeccion, obj_variables_globales)
			'Strsql = Strsql & " FROM ((TblFondos AS TblFondoCC INNER JOIN (TblFondos AS TblFondoSalud INNER JOIN (TblFondos AS TblFondoPensiones INNER JOIN (TblEmpleados INNER JOIN TblPlu2 ON TblEmpleados.StrIdEmpleado = TblPlu2.StrEmpleado) ON TblFondoPensiones.StrIdFondo = TblPlu2.StrCodAfp) ON TblFondoSalud.StrIdFondo = TblPlu2.StrCodEps) ON TblFondoCC.StrIdFondo = TblPlu2.StrCodCCf) INNER JOIN TblEmpresas ON TblPlu2.IntEmpresa = TblEmpresas.IntIdEmpresa) INNER JOIN TblFondos AS TblFondoRp ON TblEmpresas.StrArp = TblFondoRp.StrIdFondo"
			Strsql += "FROM TblPlu2 " & vbCrLf
			Strsql += "Inner Join TblEmpleados ON TblEmpleados.StrIdEmpleado = TblPlu2.StrEmpleado" & vbCrLf
			Strsql += "INNER JOIN TblEmpresas ON TblPlu2.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
			Strsql += "Left Join TblFondos as TblFondoPensiones ON TblPlu2.StrCodAfp = TblFondoPensiones.StrIdFondo" & vbCrLf
			Strsql += "Left Join TblFondos as TblFondoSalud ON TblPlu2.StrCodEps = TblFondoSalud.StrIdFondo" & vbCrLf
			Strsql += "Left Join TblFondos as TblFondoCC ON TblPlu2.StrCodCCf = TblFondoCC.StrIdFondo" & vbCrLf
			Strsql += "Left join TblFondos AS TblFondoRp ON TblFondoRp.StrIdFondo = TblEmpresas.StrArp" & vbCrLf

			Strsql += " Where TblPlu2.IntEmpresa = " & EmpresaActual & vbCrLf
			Strsql += " And TblPlu2.IntAno = " & AgnoActual & vbCrLf
			Strsql += " And TblPlu2.Intmes = " & MesActual & vbCrLf

			If Lector.Rows(J)("Concepto") = "Pension" Then
				If AporteSln > 0 And RegistroPensionSLN = True Then
					Strsql += " And TblPlu2.SLN = 'X' " & vbCrLf
				Else
					Strsql += " And TblPlu2.SLN is null " & vbCrLf
				End If
			End If

			Strsql += Cl_FuncionesBD.CondicionEstadoEmpleados(PGeneral, PVacaciones, PRetirados)
			Dim PCombo As New HgiComboTabla

			PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.IntRegimen", obj_variables_globales)



			PCombo.TxtClave.Text = Lector.Rows(J)("Sucursal")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrSucursal", obj_variables_globales)




			PCombo.TxtClave.Text = Lector.Rows(J)("CCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrCCosto", obj_variables_globales)



			PCombo.TxtClave.Text = Lector.Rows(J)("SubCCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblEmpleados.StrSubCCosto", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("EPPF")
			Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblPlu2.ExoneracionParaf", obj_variables_globales)


			Strsql = Strsql & " GROUP BY TblPlu2.IntEmpresa"
			If UCase(Left(VComp, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & VComp
			End If
			If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrAgrupar
			End If

			If UCase(Left(StrDocumento, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & StrDocumento
			End If

			If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrFecha1
			End If

			If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrCuentaPCGA
			End If
			If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrCuentaNIIF
			End If


			If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrDocRef
			End If

			If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero
			End If

			If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero2
			End If

			If UCase(Left(MstrRegimen, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrRegimen
			End If

			If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSucursal1
			End If

			If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrCCosto
			End If

			If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSubCCosto
			End If

			If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrDetalle
			End If
			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				ErrorExportacion(4)
			End If
			'se valida para repetir el proceso con la SLN por el 100%
			If AporteSln > 0 And RegistroPensionSLN = False And Lector.Rows(J)("Concepto") = "Pension" Then
				DetalleInterfazNominaSeguridadSocial(PAno, PPeriodo, PGeneral, PVacaciones, PRetirados, True, obj_variables_globales)

			End If

		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub

	''' <summary>
	''' Evalúa tercero nómina
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Private Shared Sub EvaluaTerceroNomina(POrigen1 As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		mStrTercero = "0"
		Select Case Lector.Rows(J)("Tercero")
			Case "Cedula"


				If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt", obj_variables_globales) = 1 Then
					mStrTercero = "TblEmpleados.StrIdentificacion"
				Else
					mStrTercero = "TblEmpleados.StrIdEmpleado"
				End If
			Case "F.Salud"
				mStrTercero = "TblEmpleados.StrFondoSalud"
				mStrTercero = "TblFondoSalud.Strnit"

			Case "F.Pensiones"
				mStrTercero = "TblEmpleados.StrFondoPensiones"
				mStrTercero = "TblFondoPensiones.Strnit"
			Case "F.Cesantias"
				mStrTercero = "TblEmpleados.StrFondoCesantias"
				mStrTercero = "TblFondoCesantias.Strnit"
			Case "F.R.L"
				mStrTercero = "TblEmpleados.StrFondoCesantias"
				mStrTercero = "TblFondoRP.Strnit"
			Case "F.C.C"
				mStrTercero = "TblEmpleados.StrFondoCesantias"
				mStrTercero = "TblFondoCC.Strnit"
			Case "General"
				mStrTercero = "0"
			Case Else
				mStrTercero = "'" & Lector.Rows(J)("Tercero") & "'"
				'a = "Tercero Invalido " & LarrRegistro(12)
				'MensajeCritico (a)
				'Case "F.R.P"
				'   mStrTercero = "TblEmpleados.StrFondoRiesgosP"

		End Select

		mStrTercero2 = "0"
		Select Case Lector.Rows(J)("Tercero2")
			Case "Cedula"
				mStrTercero2 = "TblEmpleados.StrIdentificacion"
				mStrTercero2 = "TblEmpleados.StrIdEmpleado"
			Case "F.Salud"
				mStrTercero2 = "TblEmpleados.StrFondoSalud"
				mStrTercero2 = "TblFondoSalud.Strnit"

			Case "F.Pensiones"
				mStrTercero2 = "TblEmpleados.StrFondoPensiones"
				mStrTercero2 = "TblFondoPensiones.Strnit"
			Case "F.Cesantias"
				mStrTercero2 = "TblEmpleados.StrFondoCesantias"
				mStrTercero2 = "TblFondoCesantias.Strnit"
			Case "F.R.L"
				mStrTercero2 = "TblEmpleados.StrFondoCesantias"
				mStrTercero2 = "TblFondoRP.Strnit"
			Case "F.C.C"
				mStrTercero2 = "TblEmpleados.StrFondoCesantias"
				mStrTercero2 = "TblFondoCC.Strnit"
			Case "General"
				mStrTercero2 = "0"
			Case Else
				mStrTercero2 = "'" & Lector.Rows(J)("Tercero2") & "'"


		End Select

		mStrAgrupar = "''"

		Select Case Lector.Rows(J)("Agrupar")
			Case "Empleado"
				mStrAgrupar = "TblEmpleados.StrIdEmpleado"
			Case "Generico"
				mStrAgrupar = "'999'"
			Case Else
				mStrAgrupar = mStrTercero
		End Select
		MStrDocRef = "0"


		Select Case Lector.Rows(J)("Regimen")
			Case "="
				MstrRegimen = "TblEmpleados.IntRegimen"
			Case "*", "0"
				MstrRegimen = "0"
			Case Else

				MstrRegimen = "TblEmpleados.IntRegimen"

		End Select



		Select Case Lector.Rows(J)("SucursalCon")
			Case "=", "*"
				Select Case POrigen1
					Case 1
						MstrSucursal1 = "TblLiquidacion.StrSucursal"
					Case Else
						MstrSucursal1 = "TblEmpleados.StrSucursal"
				End Select


			Case Else
				MstrSucursal1 = "'" & Lector.Rows(J)("SucursalCon") & "'"
		End Select


		Select Case Lector.Rows(J)("CCostoCon")
			Case "=", "*"
				Select Case POrigen1
					Case 1
						MstrCCosto = "TblLiquidacion.StrCCosto"
					Case Else
						MstrCCosto = "TblEmpleados.StrCCosto"
				End Select


			Case Else
				MstrCCosto = "'" & Lector.Rows(J)("CCostoCon") & "'"
		End Select

		Select Case Lector.Rows(J)("SubCCostoCon")
			Case "=", "*"
				Select Case POrigen1
					Case 1
						MstrSubCCosto = "TblLiquidacion.StrSubCCosto"
					Case Else
						MstrSubCCosto = "TblEmpleados.StrSubCCosto"
				End Select
				'MstrSubCCosto = "TblEmpleados.StrSubCCosto"
			Case Else
				MstrSubCCosto = "'" & Lector.Rows(J)("SubCCostoCon") & "'"
		End Select

		MstrNaturaleza = Lector.Rows(J)("Naturaleza")
		MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
		MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"

		MstrDetalle = "'" & Lector.Rows(J)("Detalle") & "'"

		Select Case Lector.Rows(J)("Detalle")
			Case "Detalle", "Observaciones"
				Select Case POrigen1
					Case 1
						MstrDetalle = "TblLiquidacion.StrObservaciones"
					Case Else
						MstrDetalle = "''"
				End Select


			Case "Concepto"
				Select Case POrigen1
					Case 1
						MstrDetalle = "TblConceptosNom.StrDescripcion"
					Case Else
						MstrDetalle = "''"
				End Select

			Case "Nada"
				MstrDetalle = "''"
			Case "Tercero"
				MstrDetalle = "TblEmpleados.StrNombre"

			Case Else
				MstrDetalle = "'" & Lector.Rows(J)("Detalle") & "'"


		End Select
	End Sub

	''' <summary>
	''' Detalle interfaz pagos
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    EvaluaTerceroPagos
	'''    DatoInvalidoTr
	'''    InterfazPagosBanco
	'''    InterfazPagosDetalle
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub DetalleInterfazPagos(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PintDocumento As Long, ByVal PStrFechaInicial As String, ByVal PStrFechaFinal As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try


			EvaluaTerceroPagos()
			MstrActivo = "0"

			Lector.Rows(J)("Base") = Trim(Lector.Rows(J)("Base"))
			MstrBase1 = 0
			MstrBase2a = "0"
			MstrForpago = "0"
			MstrBanco = "0"
			MstrConceptoPago = "0"
			Select Case Lector.Rows(J)("Base")

				Case "Base"
					MstrBase1 = "Sum(TblDetallePagos.IntBase)"
				Case "Base2"
					MstrBase1 = "Sum(TblDetallePagos.IntBase2)"
				Case ""
				Case "0"

				Case Else
					DatoInvalidoTr()

			End Select

			Select Case Lector.Rows(J)("Base2")

				Case "Base"
					MstrBase2a = "Sum(TblDetallePagos.IntBase)"
				Case "Base2"
					MstrBase2a = "Sum(TblDetallePagos.IntBase2)"
				Case ""
				Case "0"

				Case Else
					DatoInvalidoTr()

			End Select

			Select Case Lector.Rows(J)("Cabeza")
				Case 1
					MstrValorA = "Sum(Tblforpagos.InTvalor)"
					MstrBase1 = 0

					Call InterfazPagosBanco(PAno, PPeriodo, PintDocumento, PStrFechaInicial, PStrFechaFinal, obj_variables_globales)
				Case Else
					MstrValorA = "Sum(TblDetallePagos.IntPago)"
					StrConcepto = Lector.Rows(J)("Valor")
					Call InterfazPagosDetalle(PAno, PPeriodo, PintDocumento, PStrFechaInicial, PStrFechaFinal, obj_variables_globales)
			End Select



		Catch ex As Exception
			'If Proceso_Happgiweb = True Then
			'	Throw New ApplicationException(ex.Message)
			'Else
			'	Cl_Funciones.DesplegarError(ex)
			'End If
			Throw New ApplicationException(ex.Message)
		End Try

	End Sub

	''' <summary>
	''' Detalle interfaz causación
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    DatoInvalidoTr
	'''    EvaluaTerceroTransacciones
	'''    GetQryInterfaz
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	'''    ErrorExportacion
	''' </see></remarks>
	Public Shared Sub DetalleInterfazCausacion(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PintDocumento As Long, ByVal PStrFechaInicial As String, ByVal PStrFechaFinal As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrCondicion As String
		MintTipo = 0

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		MintTipo = Lector.Rows(J)("Cabeza")

		If MintTipo = 1 Then

			Select Case Lector.Rows(J)("Valor")
				Case "Valor"
					MstrValorA = "Sum(TblDocumentos.InTvalor)"
				Case "Descuento"
					MstrValorA = "Sum(TblDocumentos.InTDDescuento)"
				Case "SubTotal"
					MstrValorA = "(Sum(TblDocumentos.InTSubtotal))"
				Case "Iva"
					MstrValorA = "(Sum(TblDocumentos.InTIva))"
				Case "Total"
					MstrValorA = "Sum(TblDocumentos.InTTotal)"
				Case "Neto"
					MstrValorA = "Sum(TblDocumentos.InTNeto)"
				Case "ReteFte"
					MstrValorA = "Sum(TblDocumentos.InTRetFte)"
				Case "ReteIca"
					MstrValorA = "Sum(TblDocumentos.InTRetIca)"
				Case "ReteCree"
					MstrValorA = "Sum(TblDocumentos.InTRetCree)"
				Case "ReteIva"
					MstrValorA = "Sum(TblDocumentos.InTRetIva)"
				Case "Valor P1"
					MstrValorA = "Sum(TblDocumentos.IntValorPar1)"
				Case "Valor P2"
					MstrValorA = "Sum(TblDocumentos.IntValorPar2)"
				Case Else
					DatoInvalidoTr()




			End Select
		Else

			Select Case Lector.Rows(J)("Valor")
				Case "Valor", "SubTotal"
					MstrValorA = "Sum(TblDetalleDocumentosGastos.IntValor)"
				Case "Iva"
					MstrValorA = "Sum(TblDetalleDocumentosGastos.IntVrIva)"
				Case "ReteFte"
					MstrValorA = "Sum(TblDetalleDocumentosGastos.IntVrRet)"
				Case "ReteIva"
					MstrValorA = "Sum(TblDetalleDocumentosGastos.IntVrRIva)"
				Case "ReteIca"
					MstrValorA = "Sum(TblDetalleDocumentosGastos.IntVrRIca)"
				Case Else
					DatoInvalidoTr()


			End Select
		End If
		MstrBase1 = "0"
		MstrBase2a = "0"
		MstrForpago = "0"
		MstrBanco = "0"
		MstrConceptoPago = "0"

		Lector.Rows(J)("Base") = Trim(Lector.Rows(J)("Base"))
		If MintTipo = 1 Then


			Select Case Lector.Rows(J)("Base")

				Case "SubTotal"
					MstrBase1 = "Sum(TblDocumentos.InTSubtotal)"
				Case "Iva"
					MstrBase1 = "Sum(TblDocumentos.InTIva)"
				Case "Base"
					MstrBase1 = "Sum(TblDocumentos.InTOtrosCobros)"


				Case ""
					MstrBase1 = 0
				Case "0"
					MstrBase1 = 0
				Case Else
					DatoInvalidoTr()

			End Select
		Else
			Select Case Lector.Rows(J)("Base")
				Case "Base"
					MstrBase1 = "Sum(TblDetalleDocumentosGastos.IntBase)"
				Case "Base2"
					MstrBase1 = "Sum(TblDetalleDocumentosGastos.IntBase2)"
				Case "SubTotal"
					MstrBase1 = "Sum(TblDetalleDocumentosGastos.IntValor)"
				Case "Iva"
					MstrBase1 = "Sum(TblDetalleDocumentosGastos.IntVrIva)"
				Case Else
					'MstrBase1 = Lector.Rows(J)("Base")

			End Select

		End If



		Lector.Rows(J)("Base2") = Trim(Lector.Rows(J)("Base2"))
		If MintTipo = 1 Then


			Select Case Lector.Rows(J)("Base2")

				Case "SubTotal"
					MstrBase2a = "Sum(TblDocumentos.InTSubtotal)"
				Case "Iva"
					MstrBase2a = "Sum(TblDocumentos.InTIva)"
				Case "Base"
					MstrBase2a = "Sum(TblDocumentos.InTOtrosCobros)"


				Case ""
					MstrBase2a = 0
				Case "0"
					MstrBase2a = 0
				Case Else
					DatoInvalidoTr()

			End Select
		Else
			Select Case Lector.Rows(J)("Base2")
				Case "Base"
					MstrBase2a = "Sum(TblDetalleDocumentosGastos.IntBase)"
				Case "Base2"
					MstrBase2a = "Sum(TblDetalleDocumentosGastos.IntBase2)"
			End Select

		End If
		EvaluaTerceroTransacciones(3, 1, obj_variables_globales)
		MstrValorA = "(" & MstrValorA & ") *" & Lector.Rows(J)("Porcentaje")
		'MstrValor = "Round(" & MstrValor & "," & GintDecimalesCon & ")"
		'MstrBase1 = "Round(" & MstrBase1 & "," & GintDecimalesCon & ")"


		MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
		Select Case Lector.Rows(J)("CuentaPCGA")
			Case "="
				If MintTipo = 1 Then
				Else
					MStrCuentaPCGA = "TblDetalleDocumentosGastos.StrCuentaPCGA"
				End If
		End Select

		MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"
		Select Case Lector.Rows(J)("CuentaNIIF")
			Case "="
				If MintTipo = 1 Then
				Else
					MStrCuentaNIIF = "TblDetalleDocumentosGastos.StrCuentaNIIF"
				End If
		End Select



		MstrNaturaleza = Lector.Rows(J)("Naturaleza")
		Select Case Lector.Rows(J)("Naturaleza")
			Case "0"
				If MintTipo = 1 Then
				Else
					MstrNaturaleza = "TblDetalleDocumentosGastos.IntNaturaleza"
				End If
		End Select




		MstrSucursal1 = "'" & Lector.Rows(J)("Sucursal") & "'"
		Select Case Lector.Rows(J)("Sucursal")
			Case "="
				If MintTipo = 1 Then
					MstrSucursal1 = "TblDocumentos.StrSucursal"
				Else
					MstrSucursal1 = "TblDetalleDocumentosGastos.StrSucursal"
				End If

		End Select

		MstrCCosto = "'" & Lector.Rows(J)("CCosto") & "'"
		Select Case Lector.Rows(J)("CCosto")
			Case "="
				If MintTipo = 1 Then
					MstrCCosto = "TblDocumentos.StrCCosto"
				Else
					MstrCCosto = "TblDetalleDocumentosGastos.StrCCosto"
				End If


		End Select

		MstrSubCCosto = "'" & Lector.Rows(J)("SubCCosto") & "'"
		Select Case Lector.Rows(J)("SubCCosto")
			Case "="
				If MintTipo = 1 Then
					MstrSubCCosto = "TblDocumentos.StrSubCCosto"
				Else
					MstrSubCCosto = "TblDetalleDocumentosGastos.StrSubCcosto"
				End If

		End Select

		MstrActivo = "0"
		If MintTipo = 1 Then
			MstrActivo = "0"
		Else
			MstrActivo = "TblDetalleDocumentosGastos.StrActivo"
		End If




		MstrForpago = "0"
		MstrBanco = "0"
		MstrConceptoPago = "0"
		IntEstado = "MAX(TblDocumentos.IntEstado)"

		If MintTipo = 1 Then

			Strsql = GetQryInterfaz(PAno, PPeriodo, MintTipo, IntSeccion, obj_variables_globales)

			'Strsql += "FROM (TblCiudades INNER JOIN TblTerceros ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) INNER JOIN TblDocumentos ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
			'Strsql += "FROM TblDocumentos "
			'Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero"
			'Strsql += "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad "

			Strsql += "FROM  TblDocumentos" & vbCrLf
			Strsql += "Left Join TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += "Left Join TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
			Strsql += "Left Join TblActividadEco ON TblTerceros.StrActividadEco = TblActividadEco.StrIdActividadEco" & vbCrLf
			'Strsql += "Left Join TblTarifasCree ON TblActividadEco.IntTarifaCree = TblTarifasCree.IntIdTarifaCree" & vbCrLf

			StrCondicion = "Where TblDocumentos.intempresa = " & EmpresaActual & vbCrLf

			If PStrFechaInicial = "0" And PStrFechaFinal = "0" Then
				StrCondicion += "And TblDocumentos.intano = " & AgnoActual & vbCrLf
				StrCondicion += "And TblDocumentos.intperiodo = " & PeriodoActual & vbCrLf
			Else
				StrCondicion += "AND cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & PStrFechaInicial & "' AND '" & PStrFechaFinal & "'" & vbCrLf
			End If

			If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
				StrCondicion += "And TblDocumentos.IntDocumento not in (Select IntDocumento From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
			End If

			Dim PCombo As New HgiComboTabla

			PCombo.TxtClave.Text = Lector.Rows(J)("TipoTercero")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


			PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntRegimen", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("TarActividad")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblActividadEco.IntTarifaCree", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("SucursalF")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrSucursal", obj_variables_globales)


			PCombo.TxtClave.Text = Lector.Rows(J)("CCostoF")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrCCosto", obj_variables_globales)


			PCombo.TxtClave.Text = Lector.Rows(J)("Clase")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrClase", obj_variables_globales)


			If PintDocumento > 0 Then
				StrCondicion = StrCondicion & " And TblDocumentos.intDocumento = " & PintDocumento
			End If
			Strsql = Strsql & StrCondicion

			Strsql = Strsql & " GROUP BY TblDocumentos.IntTransaccion"
			If UCase(Left(StrDocumento, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & StrDocumento
			End If
			If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrDocRef
			End If
			If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrAgrupar
			End If
			If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero
			End If
			If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero2
			End If

			If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrCuentaPCGA
			End If
			If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrCuentaNIIF
			End If

			If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrFecha1
			End If
			If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSucursal1
			End If
			If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrCCosto
			End If
			If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSubCCosto
			End If
			If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrNaturaleza
			End If
			If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrDetalle
			End If




			Strsql = Strsql & " HAVING TblDocumentos.IntTransaccion= '" & Lector.Rows(J)("Transaccion") & "'"
		Else



			' Genera detalle por Detalle de documento
			'    MstrSucursal = ""
			'    MstrCCosto = ""
			'    MstrSubCCosto = ""


			Strsql = GetQryInterfaz(PAno, PPeriodo, MintTipo, IntSeccion, obj_variables_globales)
			Strsql = Strsql & " FROM TblTerceros INNER JOIN (TblDocumentos INNER JOIN TblDetalleDocumentosGastos ON (TblDocumentos.IntDocumento = TblDetalleDocumentosGastos.IntDocumento) AND (TblDocumentos.IntTransaccion = TblDetalleDocumentosGastos.IntTransaccion) AND (TblDocumentos.IntEmpresa = TblDetalleDocumentosGastos.IntEmpresa)) ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero"
			StrCondicion = " Where TblDocumentos.IntTransaccion= '" & Lector.Rows(J)("Transaccion") & "'" & vbCrLf
			StrCondicion += " And TblDocumentos.intempresa = " & EmpresaActual & vbCrLf

			If PStrFechaInicial = "0" And PStrFechaFinal = "0" Then
				StrCondicion += "And TblDocumentos.intano = " & AgnoActual & vbCrLf
				StrCondicion += "And TblDocumentos.intperiodo = " & PeriodoActual & vbCrLf
			Else
				StrCondicion += "AND cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & PStrFechaInicial & "' AND '" & PStrFechaFinal & "'" & vbCrLf
			End If
			'If PintReprocesa = 0 Then
			'StrCondicion = StrCondicion & " And TblDocumentos.intExportado = 0"
			'End If

			If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
				StrCondicion += "And TblDocumentos.IntDocumento not in (Select IntDocumento From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
			End If

			If PintDocumento > 0 Then
				StrCondicion += "And TblDocumentos.intDocumento = " & PintDocumento & vbCrLf
			End If

			Dim PCombo As New HgiComboTabla

			PCombo.TxtClave.Text = Lector.Rows(J)("TipoTercero")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


			PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntRegimen", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)

			PCombo.TxtClave.Text = Lector.Rows(J)("TarActividad")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblActividadEco.IntTarifaCree", obj_variables_globales)



			If IsNothing(Hapdetalle_proceso) Then
				PCombo.TxtClave.Text = Lector.Rows(J)("Iva")
				StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDetalleDocumentosGastos.IntTIva", obj_variables_globales)
			End If

			If IsNothing(Hapdetalle_proceso) Then
				PCombo.TxtClave.Text = Lector.Rows(J)("RetFte")
				StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDetalleDocumentosGastos.IntTRet", obj_variables_globales)
			End If

			PCombo.TxtClave.Text = Lector.Rows(J)("Clase")
			StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblDocumentos.StrClase", obj_variables_globales)



			Strsql = Strsql & StrCondicion
			Strsql += "GROUP BY TblDetalleDocumentosGastos.StrCuentaPCGA,TblDetalleDocumentosGastos.StrCuentaNIIF,TblDetalleDocumentosGastos.StrReferencia,TblDetalleDocumentosGastos.intnaturaleza,TblDetalleDocumentosGastos.StrSucursal,TblDetalleDocumentosGastos.StrCcosto,TblDetalleDocumentosGastos.StrSubCcosto,TblDetalleDocumentosGastos.StrActivo"
			Strsql += ",TblDetalleDocumentosGastos.IntRegistro"
			If UCase(Left(StrDocumento, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & StrDocumento
			End If
			If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrDocRef
			End If
			If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrAgrupar
			End If
			If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero
			End If
			If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & mStrTercero2
			End If

			If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrCuentaPCGA
			End If
			If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MStrCuentaNIIF
			End If

			If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrFecha1
			End If
			If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSucursal1
			End If
			If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrCCosto
			End If
			If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrSubCCosto
			End If

			If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrNaturaleza
			End If
			If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
				Strsql = Strsql & ", " & MstrDetalle
			End If
			', TblDetalleDocumentosGastos.StrCuenta, TblDocumentos.DatFecha"
			', " & MstrDocumento & " , " & mStrDocRef & " , " & mStrAgrupar & "," & mStrTercero & "," & MstrFecha & "," & MstrDetalle & ",TblDetalleDocumentosGastos.IntNaturaleza"





		End If


		If Not IsNothing(Hapdetalle_proceso) Then

			Strsql = Strsql.Replace("TblDocumentos", "TMPInterfazTblDocumentos")
			Strsql = Strsql.Replace("TblDetalleDocumentosGastos", "TMPInterfazTblDetalleDocumentos")

			Dim resp_ejc As String = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)

			If resp_ejc <> "OK" Then
				Hapdetalle_proceso.Item("Contabilizado") = 0
				Hapdetalle_proceso.Item("Resultado") += "' '" + resp_ejc

			End If

			StrCondicion = StrCondicion.Replace("TblDocumentos", "TMPInterfazTblDocumentos")
			StrCondicion = StrCondicion.Replace("TblDetalleDocumentosGastos", "TMPInterfazTblDetalleDocumentos")

		Else

			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				ErrorExportacion(3)
			End If
			Strsql = "update TblDocumentos" & vbCrLf
			Strsql += "Set TblDocumentos.intExportado = 1" & vbCrLf
			'Strsql += "From (TblCiudades INNER JOIN TblTerceros ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) INNER JOIN TblDocumentos ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
			Strsql += "FROM  TblDocumentos" & vbCrLf
			Strsql += "Left Join TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += "Left Join TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
			Strsql += "Left Join TblActividadEco ON TblTerceros.StrActividadEco = TblActividadEco.StrIdActividadEco" & vbCrLf


			Strsql += StrCondicion

		End If



		Strsql += StrCondicion
		'Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
	End Sub

	''' <summary>
	''' Evalúa tercero pagos
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Private Shared Sub EvaluaTerceroPagos()
		Try

			mStrTercero = "0"
			Select Case Lector.Rows(J)("Tercero")
				Case "Zona"
					mStrTercero = "TblCiudades.StrIdCiudad"
					mStrTercero = "TblCiudades.StrZona"
				Case "Generico"
					mStrTercero = "'999'"
				Case "Nit"
					mStrTercero = "TblTerceros.IntIdentificacion"

				Case "Tercero"
					mStrTercero = "TblTerceros.StrIdTercero"
				Case "Documento"
					mStrTercero = "TblDocPagos.IntRecibo"
				Case "TerceroDet"
					mStrTercero = "TblDetallePAgos.StrTercero"
				Case "TerceroDet2"
					mStrTercero2 = "TblDetallePAgos.StrTercero2"

				Case "Ninguno"

			End Select

			mStrTercero2 = "0"
			Select Case Lector.Rows(J)("Tercero2")
				Case "Zona"
					mStrTercero2 = "TblCiudades.StrIdCiudad"
					mStrTercero2 = "TblCiudades.StrZona"
				Case "Generico"
					mStrTercero2 = "'999'"
				Case "Nit"
					mStrTercero2 = "TblTerceros.IntIdentificacion"

				Case "Tercero"
					mStrTercero2 = "TblTerceros.StrIdTercero"
				Case "Documento"
					mStrTercero2 = "TblDocPagos.IntRecibo"
				Case "TerceroDet"
					mStrTercero2 = "TblDetallePAgos.StrTercero"
				Case "TerceroDet2"
					mStrTercero2 = "TblDetallePAgos.StrTercero2"

				Case "Ninguno"

			End Select
			MstrNaturaleza = "''"
			MStrCuentaPCGA = "''"
			MStrCuentaNIIF = "''"

			mStrAgrupar = "''"
			Select Case Lector.Rows(J)("Agrupar")
				Case "Zona"
					mStrAgrupar = "TblCiudades.StrIdCiudad"
					mStrAgrupar = "TblCiudades.StrZona"
				Case "Generico"
					mStrAgrupar = "'999'"
				Case "Tercero"
					mStrAgrupar = "TblTerceros.StrIdTercero"
				Case "Documento"
					mStrAgrupar = "TblDocPagos.IntRecibo"

			End Select
			StrDocumento = "0"
			Select Case Lector.Rows(J)("Documento")
				Case "Zona"
					StrDocumento = "TblCiudades.StrZona"
				Case "Generico"
					StrDocumento = "'999'"
				Case "Tercero"
					StrDocumento = "TblTerceros.StrIdTercero"
				Case "Documento", "Fecha"
					StrDocumento = "TblDocPagos.IntRecibo"
				Case "Dcto Ref"
					StrDocumento = "Tbldetallepagos.IntDocumento"
				Case "Dcto Banco"
					StrDocumento = "Tblforpagos.strdocumento"


				Case "Ninguno"
				Case Else



			End Select

			MStrDocRef = "0"
			Select Case Lector.Rows(J)("DocRef")
				Case "Zona"
					MStrDocRef = "TblCiudades.StrIdCiudad"
					MStrDocRef = "TblCiudades.StrZona"
				Case "Generico"
					MStrDocRef = "'999'"
				Case "Tercero"
					MStrDocRef = "TblTerceros.StrIdTercero"
				Case "Documento"
					MStrDocRef = "TblDocPagos.IntRecibo"
				Case "Dcto Ref"
					MStrDocRef = "Tbldetallepagos.IntDocumento"
				Case "Ref Pago"
					MStrDocRef = "Tbldetallepagos.IntDocRef"
				Case "Dcto Banco"
					MStrDocRef = "Tblforpagos.StrDocumento"
				Case "Inmueble"
					MStrDocRef = "TblDocumentos.StrLocal"
				Case "Ninguno"
				Case Else



			End Select
			MstrDetalle = "'" & Lector.Rows(J)("Detalle") & "'"
			Select Case Lector.Rows(J)("Detalle")
				Case "Concepto"
					MstrDetalle = "TblConceptosPago.strDescripcion"
				Case "Observaciones"
					MstrDetalle = "TblDocPagos.strObservaciones"
				Case "Tercero"
					MstrDetalle = "TblTerceros.strNombre"
				Case "Nada"
					MstrDetalle = "'" & "" & "'"
				Case "Detalle"
					MstrDetalle = "TblDetallePagos.strDetalle"

				Case Else
					MstrDetalle = "'" & Lector.Rows(J)("Detalle") & "'"


			End Select
			MstrFecha1 = "TblDocPagos.DatFecha"
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub

	''' <summary>
	''' Interfaz pagos banco
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    GetQryInterfaz
	'''    Cl_Funciones
	'''    ErrorExportacion
	''' </see></remarks>
	Private Shared Sub InterfazPagosBanco(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PintDocumento As Long, ByVal PFechaInicial As String, ByVal PFechaFinal As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrCondicion As String

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			MesActual = obj_variables_globales.MesActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		MstrValorA = "(" & MstrValorA & ") *" & Lector.Rows(J)("Porcentaje")
		'If DecimalesInterfazEmpresa(Gintempresa) = False Then
		'MstrValor = "Round(" & MstrValor & ",0)"
		'MstrBase = "Round(" & MstrBase & ",0)"
		'MstrValor = "Round(" & MstrValor & "," & GintDecimalesCon & ")"
		'MstrBase1 = "Round(" & MstrBase1 & "," & GintDecimalesCon & ")"
		'End If

		If Lector.Rows(J)("Naturaleza") = 0 Then
			MstrNaturaleza = "TblForPagos.Intnaturaleza"
		Else
			MstrNaturaleza = Lector.Rows(J)("Naturaleza")
		End If

		Select Case Lector.Rows(J)("Tercero")
			Case "TerceroBanco"
				mStrTercero = "TblBancos.StrTercero"
			Case Else
				'mStrTercero = "0"
				mStrTercero = mStrTercero

		End Select

		MStrCuentaPCGA = "0"
		If Lector.Rows(J)("CuentaPCGA") = "=" Then
			MStrCuentaPCGA = "TblBancos.StrCuentaPCGA"
		Else
			MStrCuentaPCGA = "'" & Lector.Rows(J)("CuentaPCGA") & "'"
		End If


		MStrCuentaNIIF = "0"
		If Lector.Rows(J)("CuentaNIIF") = "=" Then
			MStrCuentaNIIF = "TblBancos.StrCuentaNIIF"
		Else
			MStrCuentaNIIF = "'" & Lector.Rows(J)("CuentaNIIF") & "'"
		End If



		MstrSucursal1 = "'" & Lector.Rows(J)("Sucursal") & "'"

		If Lector.Rows(J)("CCosto") = "=" Then
			MstrCCosto = "TblBancos.StrCCosto"
		Else

			MstrCCosto = "'" & Lector.Rows(J)("CCosto") & "'"
		End If



		MstrSubCCosto = "'" & Lector.Rows(J)("SubCCosto") & "'"
		If MstrSucursal1 = "=" Then
			MstrSucursal1 = 0
		End If
		If MstrCCosto = "=" Then
			MstrCCosto = 0
		End If
		If MstrSubCCosto = "=" Then
			MstrSubCCosto = 0
		End If

		'MstrSucursal = 0
		'MstrCCosto = 0
		'MstrSubCCosto = 0



		StrCondicion = " Where TblDocPagos.IntEmpresa  =  " & EmpresaActual & vbCrLf

		If PFechaInicial = "0" And PFechaFinal = "0" Then
			StrCondicion += "AND  TblDocPagos.IntAno = " & AgnoActual

			If IdAplicativo = 3 Then
				StrCondicion = StrCondicion & " And TblDocPagos.intPeriodo = " & MesActual
			Else
				StrCondicion = StrCondicion & " And TblDocPagos.intPeriodo = " & PeriodoActual
			End If
		Else
			StrCondicion += "AND cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & PFechaInicial & "' AND '" & PFechaFinal & "'" & vbCrLf
		End If
		'If PintReprocesa = 0 Then
		'StrCondicion = StrCondicion & " And TblDocPagos.intExportado = 0"
		'End If

		StrCondicion = StrCondicion & " And TblDocPagos.IntTipoRecibo =  '" & Lector.Rows(J)("Transaccion") & "'"
		If PintDocumento > 0 Then
			StrCondicion = StrCondicion & " And TblDocPagos.IntRecibo =  " & PintDocumento

		End If

		If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
			StrCondicion = StrCondicion & " And TblDocPagos.IntRecibo not in (Select TblPendientes.IntDocumento  From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
		End If

		' Strsql = "INSERT INTO TblInterfaz (IntEmpresa,IntAno,IntPeriodo, StrSucursal,StrCC,StrSubCC, StrCuenta, StrComprobante, StrFecha, StrDocumento, StrDocRef, StrNit, StrDetalled, IntNaturaleza, IntValorD, IntBaseD, StrItem, strtransaccion,StrUsuario )"
		'Strsql = Strsql & " SELECT " & Cl_VariablesGlobales.EmpresaActual & "," & PAno & "," & PPeriodo & "," & MstrSucursal & "," & MstrCCosto & "," & MstrSubCCosto & ", " & MStrCuenta & ", '" & VComp & "' AS Expr4, " & MstrFecha & ", " & MstrDocumento & " AS Expr6," & mStrDocRef & ", " & mStrTercero & ", " & MstrDetalle & "," & MstrNaturaleza & " AS Expr8, " & MstrValor & " AS SumaDeIntValor, 0 AS Expr9, 'Item' AS Expr10,'" & Lector.Rows(J)("Transaccion") & "' AS Expr11,'" & Cl_VariablesGlobales.Usuario.Usuario & "' AS Expr12"
		Strsql = GetQryInterfaz(PAno, PPeriodo, 1, IntSeccion, obj_variables_globales)
		If IsNothing(Hapdetalle_proceso) Then
			Strsql = Strsql & " FROM (TblCiudades INNER JOIN TblTerceros ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) INNER JOIN (TblDocPagos INNER JOIN (TblBancos INNER JOIN Tblforpagos ON TblBancos.StrIdBanco = Tblforpagos.StrBanco) ON (TblDocPagos.IntRecibo = Tblforpagos.IntRecibo) AND (TblDocPagos.IntTipoRecibo = Tblforpagos.IntTipoRecibo) AND (TblDocPagos.IntEmpresa = Tblforpagos.IntEmpresa)) ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero"
		Else
			Strsql = Strsql & " FROM TblTerceros
								right join  TMPInterfazTblDocumentos on TMPInterfazTblDocumentos.StrTercero = TblTerceros.StrIdTercero
								right join TMPInterfazTblDocumentosPago on TMPInterfazTblDocumentosPago.IntEmpresa = TMPInterfazTblDocumentos.Intempresa
								and TMPInterfazTblDocumentosPago.IntTipoRecibo  =  TMPInterfazTblDocumentos.IntTipoRecibo  
								and TMPInterfazTblDocumentosPago.IntRecibo = TMPInterfazTblDocumentos.IntRecibo"
		End If

		Dim PCombo As New HgiComboTabla

		PCombo.TxtClave.Text = Lector.Rows(J)("TipoTercero")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero", obj_variables_globales)

		PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


		PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntRegimen", obj_variables_globales)

		PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)


		PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


		PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)



		Strsql = Strsql & StrCondicion & vbCrLf


		'Strsql += "GROUP BY TblBancos.StrCtaContable"
		Strsql += "GROUP BY TblDocPagos.IntAno"
		If UCase(Left(StrDocumento, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & StrDocumento
		End If
		If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MStrDocRef
		End If
		If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & mStrAgrupar
		End If
		If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & mStrTercero
		End If

		If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & mStrTercero2
		End If

		If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MStrCuentaPCGA
		End If
		If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MStrCuentaNIIF
		End If


		If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrFecha1
		End If
		If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrSucursal1
		End If
		If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrCCosto
		End If
		If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrSubCCosto
		End If
		If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrNaturaleza
		End If
		If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrDetalle
		End If

		Strsql = Strsql & " Order by  " & mStrAgrupar

		If Not IsNothing(Hapdetalle_proceso) Then

			Strsql = Strsql.Replace("TblDocPagos", "TMPInterfazTblDocumentos")
			Strsql = Strsql.Replace("Tblforpagos", "TMPInterfazTblDocumentosPago")
			Strsql = Strsql.Replace("TblBancos", "TMPInterfazTblDocumentosPago")
			Strsql = Strsql.Replace("TblForPagos", "TMPInterfazTblDocumentosPago")

			Dim resp_ejc As String = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)

			If resp_ejc <> "OK" Then
				Hapdetalle_proceso.Item("Contabilizado") = 0
				Hapdetalle_proceso.Item("Resultado") = resp_ejc
			End If

		Else

			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				ErrorExportacion(2)
			End If

			Strsql = "update TblDocPagos"
			Strsql = Strsql & " Set TblDocPagos.IntExportado = 1"
			Strsql = Strsql & " From (TblCiudades INNER JOIN TblTerceros ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) INNER JOIN (TblDocPagos INNER JOIN (TblBancos INNER JOIN Tblforpagos ON TblBancos.StrIdBanco = Tblforpagos.StrBanco) ON (TblDocPagos.IntRecibo = Tblforpagos.IntRecibo) AND (TblDocPagos.IntTipoRecibo = Tblforpagos.IntTipoRecibo) AND (TblDocPagos.IntEmpresa = Tblforpagos.IntEmpresa)) ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero "
			Strsql = Strsql & StrCondicion
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		End If

	End Sub

	''' <summary>
	''' Interfaz pagos detalle
	''' </summary>
	''' <param name="Pano">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="PintDocumento">Documento</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	'''    ErrorExportacion
	''' </see></remarks>
	Private Shared Sub InterfazPagosDetalle(ByVal Pano As Integer, ByVal PPeriodo As Integer, ByVal PintDocumento As Long, ByVal PFechaInicial As String, ByVal PFechaFinal As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrCondicion As String

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If

		If Lector.Rows(J)("CuentaPCGA") = "=" Then
			MStrCuentaPCGA = "TblDetallePagos.StrCuentaPCGA"
		Else
			MStrCuentaPCGA = Lector.Rows(J)("CuentaPCGA")
		End If
		If Lector.Rows(J)("CuentaNIIF") = "=" Then
			MStrCuentaNIIF = "TblDetallePagos.StrCuentaNIIF"
		Else
			MStrCuentaNIIF = Lector.Rows(J)("CuentaNIIF")
		End If



		If Lector.Rows(J)("Naturaleza") = 0 Then
			MstrNaturaleza = "TblDetallePagos.Intnaturaleza"
		Else
			MstrNaturaleza = Lector.Rows(J)("Naturaleza")
		End If

		Select Case Lector.Rows(J)("Sucursal")
			Case "=", "*"
				MstrSucursal1 = "TblDetallePagos.StrSucursal"
			Case Else
				MstrSucursal1 = "'" & Lector.Rows(J)("Sucursal") & "'"
		End Select

		Select Case Lector.Rows(J)("CCosto")
			Case "=", "*"
				MstrCCosto = "TblDetallePagos.StrCCosto"
			Case Else
				MstrCCosto = "'" & Lector.Rows(J)("CCosto") & "'"

		End Select

		Select Case Lector.Rows(J)("SubCCosto")
			Case "=", "*"
				MstrSubCCosto = "TblDetallePagos.StrSubCCosto"
			Case Else
				MstrSubCCosto = "'" & Lector.Rows(J)("SubCCosto") & "'"
		End Select


		MstrValorA = "(" & MstrValorA & ") *" & Lector.Rows(J)("Porcentaje")
		'MstrValor = "Round(" & MstrValor & "," & GintDecimalesCon & ")"
		'MstrBase1 = "Round(" & MstrBase1 & "," & GintDecimalesCon & ")"


		StrCondicion = "WHERE TblDocPagos.IntEmpresa  =  " & EmpresaActual & vbCrLf
		If PFechaInicial = "0" And PFechaFinal = "0" Then
			StrCondicion += "AND TblDocPagos.IntAno = " & AgnoActual
			If IdAplicativo = 3 Then
				StrCondicion = StrCondicion & " AND TblDocPagos.intPeriodo = " & MesActual
			Else
				StrCondicion = StrCondicion & " AND TblDocPagos.intPeriodo = " & PeriodoActual
			End If
		Else
			StrCondicion += "AND cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & PFechaInicial & "' AND '" & PFechaFinal & "'" & vbCrLf
		End If

		'If PintReprocesa = 0 Then
		' StrCondicion = StrCondicion & " And TblDocPagos.intExportado = 0"
		'End If
		StrCondicion = StrCondicion & " And TblDocPagos.IntTipoRecibo =  '" & Lector.Rows(J)("Transaccion") & "'"

		If PintDocumento > 0 Then
			StrCondicion = StrCondicion & " And TblDocPagos.IntRecibo =  " & PintDocumento

		End If
		StrCondicion = StrCondicion & " And TblDetallePagos.IntNaturaleza in (1,2)"

		If Cl_FuncionesBD.GetTransaccionCampoInteger(Lector.Rows(J)("Transaccion"), "IntActualizaConsecutivo", obj_variables_globales) = 1 Then
			StrCondicion = StrCondicion & "And TblDocPagos.IntRecibo not in (Select TblPendientes.IntDocumento  From TblPendientes Where IntEmpresa = " & EmpresaActual & ")" & vbCrLf
		End If


		IntEstado = "Max(TblDocPagos.IntEstado)"

		'Strsql = "INSERT INTO TblInterfaz (IntEmpresa,IntAno,IntPeriodo, StrSucursal,StrCC,StrSubCC, StrCuenta, StrComprobante, StrFecha, StrDocumento, StrDocRef, StrNit, StrDetalleD, IntNaturaleza, IntValorD, IntBaseD, StrItem, strtransaccion,StrUsuario )"
		'Strsql = Strsql & " SELECT " & Cl_VariablesGlobales.EmpresaActual & "," & Pano & "," & PPeriodo & "," & MstrSucursal & "," & MstrCCosto & "," & MstrSubCCosto & ", " & MStrCuenta & " , '" & VComp & "' AS Expr4, " & MstrFecha & ", " & MstrDocumento & " AS Expr6," & mStrDocRef & ", " & mStrTercero & ", " & MstrDetalle & ", " & MstrNaturaleza & ", " & MstrValor & " AS SumaDeIntValor, " & MstrBase & " AS Expr9, 'Item' AS Expr10,'" & Lector.Rows(J)("Transaccion") & "' AS Expr11,'" & Cl_VariablesGlobales.Usuario.Usuario & "' AS Expr12"
		Strsql = GetQryInterfaz(Pano, PPeriodo, 2, IntSeccion, obj_variables_globales)
		Strsql += "FROM TblDetallePagos" & vbCrLf

		Strsql += "lEFT JOIN  TblDocPagos ON  TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa And TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo " & vbCrLf

		'se valida si trae la tabla tercero para agregar el join de terceros					  
		If mStrTercero = "TblTerceros.StrIdTercero" And Not IsNothing(Hapdetalle_proceso) Then
			Strsql += "LEFT JOIN  TBLTERCEROS ON  TbldOCPagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		End If

		If IsNothing(Hapdetalle_proceso) Then
			Strsql += "LEFT JOIN  TBLTERCEROS ON  TbldOCPagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += "LEFT JOIN  TBLConceptosPago ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPAgo " & vbCrLf
			Strsql += "lEFT JOIN  TblDocumentos ON  TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion And  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		End If

		Dim PCombo As New HgiComboTabla

		PCombo.TxtClave.Text = Lector.Rows(J)("TipoTercero")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntTipoTercero", obj_variables_globales)

		PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


		PCombo.TxtClave.Text = Lector.Rows(J)("Regimen")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntRegimen", obj_variables_globales)

		PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)


		PCombo.TxtClave.Text = Lector.Rows(J)("Resp05")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.IntResp05", obj_variables_globales)


		PCombo.TxtClave.Text = Lector.Rows(J)("TerParametro1")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(PCombo, "TblTerceros.StrParametro1", obj_variables_globales)

		Strsql = Strsql & StrCondicion
		Strsql = Strsql & " GROUP BY  " & StrDocumento
		If UCase(Left(mStrAgrupar, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & mStrAgrupar
		End If
		If UCase(Left(mStrTercero, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & mStrTercero
		End If

		If UCase(Left(mStrTercero2, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & mStrTercero2
		End If


		If UCase(Left(MStrCuentaPCGA, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MStrCuentaPCGA
		End If

		If UCase(Left(MStrCuentaNIIF, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MStrCuentaNIIF
		End If


		If UCase(Left(MstrFecha1, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrFecha1
		End If
		If UCase(Left(MStrDocRef, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MStrDocRef
		End If
		If UCase(Left(MstrSucursal1, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrSucursal1
		End If
		If UCase(Left(MstrCCosto, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrCCosto
		End If
		If UCase(Left(MstrSubCCosto, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrSubCCosto
		End If
		If UCase(Left(MstrNaturaleza, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrNaturaleza
		End If
		If UCase(Left(MstrDetalle, 3)) = UCase("tbl") Then
			Strsql = Strsql & ", " & MstrDetalle
		End If
		Strsql = Strsql & " Order by " & mStrAgrupar

		If Not IsNothing(Hapdetalle_proceso) Then

			Strsql = Strsql.Replace("TblDocPagos", "TMPInterfazTblDocumentos")
			Strsql = Strsql.Replace("TbldOCPagos", "TMPInterfazTblDocumentos")
			Strsql = Strsql.Replace("TblConceptosPago.strDescripcion", "TMPInterfazTblDetalleDocumentos.StrDesConcepto")
			Strsql = Strsql.Replace("TblDetallePagos", "TMPInterfazTblDetalleDocumentos")
			Strsql = Strsql.Replace("Tbldetallepagos", "TMPInterfazTblDetalleDocumentos")
			Strsql = Strsql.Replace("TblDetallePAgos", "TMPInterfazTblDetalleDocumentos")

			Dim resp_ejc As String = Cl_Funciones.EjecutaInstruccion(Strsql, 0, obj_variables_globales)

			If resp_ejc <> "OK" Then
				Hapdetalle_proceso.Item("Contabilizado") = 0
				Hapdetalle_proceso.Item("Resultado") = resp_ejc

			End If

		Else

			If Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales) <> "OK" Then
				ErrorExportacion(2)
			End If

			Strsql = "update  TblDocPagos "
			Strsql = Strsql & " Set TblDocPagos.IntExportado = 1"
			Strsql = Strsql & " From (TblCiudades INNER JOIN TblTerceros ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad) INNER JOIN (TblDocPagos INNER JOIN (TblConceptosPago INNER JOIN TblDetallePagos ON TblConceptosPago.StrIdConceptoPago = TblDetallePagos.StrConcepto) ON (TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo) AND (TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo) AND (TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa)) ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero "
			Strsql = Strsql & StrCondicion
			Call Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

		End If


	End Sub


	''' <summary>
	''' Inserta el documento a contabilidad
	''' </summary>
	''' <param name="PintAno">año del documento</param>
	''' <param name="PintPeriodo">periodo del documento</param>
	''' <param name="PSucursal">sucursal</param>
	''' <param name="PCCosto">centro de costo</param>
	''' <param name="PSubCCosto">subcentro </param>
	''' <param name="PEmpleado">empleado</param>
	''' <param name="IntTipo">Indica el tipo de documento 0 si es manual, 1 si es interfazado desde el sistema  2 si es importado por archivo plano</param>
	''' <returns></returns>
	Public Shared Function InsertaDocumentosContabilidad1(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PSucursal As HgiComboTabla, ByVal PCCosto As HgiComboTabla, ByVal PSubCCosto As HgiComboTabla, ByVal PEmpleado As HgiComboTabla, ByVal IntTipo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim strsql As String
		Dim msg As String
		InsertaDocumentosContabilidad1 = False

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim DecimalesValorCon As Byte = Cl_VariablesGlobales.DecimalesValorCon
		Dim Pasavalorcero As Byte = Cl_VariablesGlobales.Pasavalorcero

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			Usuario = obj_variables_globales.Usuario.Usuario
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			DecimalesValorCon = obj_variables_globales.DecimalesValorCon
			Pasavalorcero = obj_variables_globales.Pasavalorcero
		End If

		strsql = "select StrComprobante as Comprobante,IntDocumento as Documento, StrCuentaNIIF as CuentaNIIF,StrCuentaPCGA as CuentaPCGA,DatFecha as Fecha" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where cast(left(DatFecha,11) as datetime) not BETWEEN '" & FechaInicial & "'" & vbCrLf
		strsql += "And '" & FechaFinal & "'" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, StrCuentaNIIF, StrCuentaPCGA,DatFecha" & vbCrLf

		msg = "Los Siguientes Registros no Pueden ingresarse a la contabilidad" & vbCrLf
		msg += "La Fecha esta por fuera del Periodo Actual" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "Fecha", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If



		'strsql = " select StrComprobante as Comprobante,IntDocumento as Documento, isnull(StrCuentaNIIF,'') as CuentaNIIF" & vbCrLf
		'strsql += "From TblInterfaz" & vbCrLf
		'strsql += "Where isnull(StrCuentaNIIF,'') Not in " & vbCrLf
		'strsql += "(select StrIdCuenta " & vbCrLf
		'strsql += "From TblPlanContableNIIF)" & vbCrLf
		'strsql += "And StrUsuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		'strsql += "Group By StrComprobante,IntDocumento, StrCuentaNIIF" & vbCrLf

		'msg = "Las Siguientes Cuentas no Pueden ingresarse a la contabilidad" & vbCrLf
		'msg += "La  Cuenta No Existe" & vbCrLf
		'msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
		'If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg) = False Then
		'    Exit Sub
		'End If
		Cl_FuncionesBD.QryPlanContableND(0, obj_variables_globales)
		strsql = "Select StrComprobante as Comprobante,IntDocumento as Documento, isnull(StrCuentaPCGA,'') as CuentaPCGA" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE ISNULL(LEN(StrCuentaPCGA),'') > 0 AND ISNULL(StrCuentaPCGA,'') IN" & vbCrLf
		strsql += "(select Cuenta " & vbCrLf
		strsql += "From QryPlanContableNDPCGA)" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, StrCuentaPCGA" & vbCrLf
		msg = "Las Siguientes Cuentas no Pueden ingresarse a la contabilidad" & vbCrLf
		msg += "La Cuenta no es de Detalle" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "CuentaPCGA", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If


		strsql = "Select StrComprobante as Comprobante,IntDocumento as Documento, isnull(StrCuentaPCGA,'') as CuentaPCGA" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where isnull(StrCuentaPCGA,'') Not in " & vbCrLf
		strsql += "(select StrIdCuenta " & vbCrLf
		strsql += "From TblPlanContablePCGA  " & vbCrLf
		strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
		strsql += " And IntEstado = 1" & ")" & vbCrLf
		strsql += " And IntEmpresa = " & EmpresaActual & vbCrLf
		msg = "Las Siguientes Cuentas no Pueden ingresarse a la contabilidad PCGA" & vbCrLf
		msg += "La cuenta no existe o esta inactiva " & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "CuentaNIIF", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If

		strsql = "Select StrComprobante As Comprobante,IntDocumento As Documento, isnull(StrCuentaNIIF,'') as CuentaNIIF" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where isnull(StrCuentaNIIF,'') Not in " & vbCrLf
		strsql += "(select StrIdCuenta " & vbCrLf
		strsql += "From TblPlanContableNIIF " & vbCrLf
		strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
		strsql += " And IntEstado = 1" & ")" & vbCrLf
		strsql += " And IntEmpresa = " & EmpresaActual & vbCrLf
		msg = "Las Siguientes Cuentas no Pueden ingresarse a la contabilidad NIIF" & vbCrLf
		msg += "La cuenta no existe o esta inactiva " & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "CuentaNIIF", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If

		Cl_FuncionesBD.QryPlanContableND(0, obj_variables_globales)
		strsql = "Select StrComprobante as Comprobante,IntDocumento as Documento, isnull(StrCuentaPCGA,'') as CuentaPCGA" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where isnull(LEN(StrCuentaPCGA),'') > 0 AND ISNULL(StrCuentaPCGA,'') in " & vbCrLf
		strsql += "(select Cuenta " & vbCrLf
		strsql += "From QryPlanContableNDPCGA)" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, StrCuentaPCGA" & vbCrLf
		msg = "Las Siguientes Cuentas no Pueden ingresarse a la contabilidad PCGA" & vbCrLf
		msg += "La Cuenta no es de Detalle" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "CuentaPCGA", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If
		Cl_FuncionesBD.QryPlanContableND(1, obj_variables_globales)
		strsql = "Select StrComprobante as Comprobante,IntDocumento as Documento, isnull(StrCuentaNIIF,'') as CuentaNIIF" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where isnull(LEN(StrCuentaNIIF),'') > 0 AND ISNULL(StrCuentaNIIF,'') in " & vbCrLf
		strsql += "(select Cuenta " & vbCrLf
		strsql += "From QryPlanContableNDNIIF)" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, StrCuentaNIIF" & vbCrLf
		msg = "Las Siguientes Cuentas no Pueden ingresarse a la contabilidad NIIF" & vbCrLf
		msg += "La Cuenta no es de Detalle" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "CuentaNIIF", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
		End If

		strsql = " select StrComprobante as Comprobante,IntDocumento as Documento, Strtercero as Tercero" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where StrTercero Not in " & vbCrLf
		strsql += "(select StrIdTercero " & vbCrLf
		strsql += "From TblTerceros)" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, Strtercero" & vbCrLf

		msg = "Los Siguientes Terceros no Pueden ingresase a la contabilidad" & vbCrLf
		msg += "Bien porque no estan Creadas o porque no son Terceros Activos" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "Tercero", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If

		strsql = "Delete from tblCondocumentos" & vbCrLf
		strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
		strsql += "And IntAno = " & PintAno & vbCrLf
		strsql += "And IntPeriodo = " & PintPeriodo & vbCrLf
		strsql += "And cast(IntEmpresa as nvarchar) + '-' + cast(StrComprobante as nvarchar) + '-' + cast(IntDocumento as nvarchar) " & vbCrLf
		strsql += "in (select cast(IntEmpresa  as nvarchar) + '-' + cast(StrComprobante as nvarchar) + '-' + cast(IntDocumento as nvarchar)" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE StrUsuario = '" & Usuario & "') " & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)

		strsql = "select intEmpresa as Empresa,StrComprobante as Comprobante ,IntDocumento as Documento,intano as ano,intperiodo as Periodo" & vbCrLf
		strsql += "From TblConDocumentos" & vbCrLf
		strsql += "Where cast(IntEmpresa as nvarchar) + '-' +  cast(StrComprobante as nvarchar) + '-' + cast(IntDocumento as nvarchar) " & vbCrLf
		strsql += "in (select cast(IntEmpresa  as nvarchar) + '-' + cast(StrComprobante as nvarchar) + '-' + cast(IntDocumento as nvarchar)" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE StrUsuario = '" & Usuario & "') " & vbCrLf

		msg = "Los Siguientes Documentos Existen en otro periodo contable" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "Comprobante", "Documento", "Periodo", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If

		strsql = "select StrComprobante,IntIdTransaccion " & vbCrLf
		strsql += "From TblTransacciones" & vbCrLf
		strsql += "Where IntEmpresa =" & EmpresaActual & vbCrLf
		strsql += "And IntEstado = 1" & vbCrLf
		strsql += "And strcomprobante in(" & vbCrLf
		strsql += "Select StrComprobante" & vbCrLf
		strsql += "from tbltransacciones" & vbCrLf
		strsql += "Where IntEmpresa =" & EmpresaActual & vbCrLf
		strsql += "And StrComprobante > '0'" & vbCrLf
		strsql += "And IntEstado = 1" & vbCrLf
		strsql += "Group by StrComprobante " & vbCrLf
		strsql += "having Count(*) > 1)" & vbCrLf
		strsql += "Order by StrComprobante" & vbCrLf

		msg = "Las Siguientes Transacciones tienen parametrizado El mismo Comprobante Contable" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf

		If IsNothing(Hapdetalle_proceso) And Proceso_Happgiweb = False Then
			If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
				Exit Function
			End If
		Else
			Dim mensaje As String = ""
			If (Proceso_Happgiweb = True) Then
				mensaje = Cl_FuncionesForms.MensajeInconsistenciaHappgi(strsql, msg, "StrComprobante", "IntIdTransaccion", "IntIdTransaccion", obj_variables_globales)
				If mensaje <> "" Then
					Throw New ApplicationException(mensaje)
				End If
			Else
				mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
				If mensaje <> "OK" Then
					Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
					Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
				End If
			End If
			'Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0)
			'If mensaje <> "OK" And Proceso_Happgiweb = False Then
			'	Dim msg1 As String = String.Format("{0} - {1}", msg.Replace(vbCrLf, ". "), mensaje)
			'	Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), msg1)
			'ElseIf mensaje <> "OK" Then
			'	Throw New ApplicationException(mensaje)
			'End If
		End If

		strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, DatFecha, IntAno, IntPeriodo, IntTipo, IntEstado )" & vbCrLf
		strsql += "SELECT IntEmpresa, StrComprobante, IntDocumento, DatFecha,IntAno,IntPeriodo, " & IntTipo & ", Max(IntEstado)" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE StrUsuario = '" & Usuario & "'" & vbCrLf
		strsql += "GROUP BY IntEmpresa,IntAno,IntPeriodo,StrComprobante, IntDocumento, DatFecha" & vbCrLf
		strsql += "ORDER BY IntDocumento" & vbCrLf

		'Se valida si es happgi y pueda continuar, segun la validacion
		Dim continuar As Boolean = False
		If IsNothing(Hapdetalle_proceso) Then

			If Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales) = "OK" Then
				continuar = True
			End If
		Else
			Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 0, obj_variables_globales)
			If mensaje <> "OK" Then
				Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), mensaje)
			Else
				continuar = True
			End If
		End If
		If continuar = True Then
			strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA,StrCuentaNIIF, StrReferencia, StrTercero,StrTercero2, StrSucursal,StrCCosto,StrSubCCosto,IntBase, StrDetalle, IntDebito, IntCredito,  StrActivo, DatFecha,IntBase2 )" & vbCrLf
			strsql += "SELECT IntEmpresa, StrComprobante, IntDocumento" & vbCrLf
			strsql += ",TblInterfaz.StrCuentaPCGA" & vbCrLf
			strsql += ",TblInterfaz.StrCuentaNIIF" & vbCrLf
			strsql += ",TblInterfaz.StrDocRef" & vbCrLf
			strsql += ",TblInterfaz.StrTercero" & vbCrLf
			strsql += ",TblInterfaz.StrTercero2" & vbCrLf
			strsql += ",TblInterfaz.StrSucursal" & vbCrLf
			strsql += ",TblInterfaz.StrCCosto" & vbCrLf
			strsql += ",TblInterfaz.StrSubCCosto" & vbCrLf
			'strsql += ",TblInterfaz.IntBase" & vbCrLf
			strsql += ",Round(TblInterfaz.IntBase," & DecimalesValorCon & ")" & vbCrLf
			strsql += ",TblInterfaz.StrDetalle" & vbCrLf
			strsql += ",Round(TblInterfaz.IntValor," & DecimalesValorCon & ")" & vbCrLf
			strsql += ",0 AS Expr2" & vbCrLf
			strsql += ",TblInterfaz.StrActivo" & vbCrLf
			strsql += ",TblInterfaz.DatFecha" & vbCrLf
			strsql += ",TblInterfaz.IntBase2" & vbCrLf
			strsql += "From TblInterfaz" & vbCrLf
			strsql += "WHERE TblInterfaz.IntNaturaleza=1" & vbCrLf

			'strsql += "And TblInterfaz.IntValor <> 0" & vbCrLf
			If Not PSucursal Is Nothing Then

				strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
			End If
			If Not PCCosto Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
			End If
			If Not PSubCCosto Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
			End If
			If Not PEmpleado Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
			End If
			strsql += "And TblInterfaz.StrUsuario = '" & Usuario & "'" & vbCrLf
			Dim mensaje As String = Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)
			If mensaje <> "OK" And Not IsNothing(Hapdetalle_proceso) Then
				Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), mensaje)
			End If

			strsql = "INSERT INTO TblConDetalleDocumentos (IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA,StrCuentaNIIF, StrReferencia, StrTercero,StrTercero2, StrSucursal,StrCCosto,StrSubCCosto,IntBase, StrDetalle, IntDebito, IntCredito, StrActivo, DatFecha,IntBase2 )" & vbCrLf
			strsql += "SELECT IntEmpresa, StrComprobante, IntDocumento" & vbCrLf
			strsql += ",TblInterfaz.StrCuentaPCGA" & vbCrLf
			strsql += ",TblInterfaz.StrCuentaNIIF" & vbCrLf
			strsql += ",TblInterfaz.StrDocRef" & vbCrLf
			strsql += ",TblInterfaz.StrTercero" & vbCrLf
			strsql += ",TblInterfaz.StrTercero2" & vbCrLf
			strsql += ",TblInterfaz.StrSucursal" & vbCrLf
			strsql += ",TblInterfaz.StrCCosto" & vbCrLf
			strsql += ",TblInterfaz.StrSubCCosto" & vbCrLf
			'strsql += ",TblInterfaz.IntBase" & vbCrLf
			strsql += ",Round(TblInterfaz.IntBase," & DecimalesValorCon & ")" & vbCrLf
			strsql += ",TblInterfaz.StrDetalle" & vbCrLf
			strsql += ",0 AS Expr2" & vbCrLf
			'strsql += ",Round(TblInterfaz.IntValor,0)" & vbCrLf
			strsql += ",Round(TblInterfaz.IntValor," & DecimalesValorCon & ")" & vbCrLf
			'strsql += ",TblInterfaz.IntValor" & vbCrLf
			strsql += ",TblInterfaz.StrActivo" & vbCrLf
			strsql += ",TblInterfaz.DatFecha" & vbCrLf
			strsql += ",TblInterfaz.IntBase2" & vbCrLf
			strsql += "From TblInterfaz" & vbCrLf
			strsql += "WHERE TblInterfaz.IntNaturaleza=2" & vbCrLf
			'se valida si pasa los registros con valor cero en la interfaz
			If Pasavalorcero = 0 Then
				strsql += "And TblInterfaz.IntValor <> 0" & vbCrLf
			End If

			If Not PSucursal Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
			End If
			If Not PCCosto Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
			End If
			If Not PSubCCosto Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
			End If
			If Not PEmpleado Is Nothing Then
				strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
			End If
			strsql += "And TblInterfaz.StrUsuario = '" & Usuario & "'" & vbCrLf
			mensaje = Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)
			If mensaje <> "OK" And Not IsNothing(Hapdetalle_proceso) Then
				Hapdetalle_proceso("Resultado") = String.Format("{0} - {1}", Hapdetalle_proceso("Resultado"), mensaje)
			End If
		End If
		InsertaDocumentosContabilidad1 = True
	End Function

	''' <summary>
	''' Inserta documentos tesorería
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <param name="PSucursal">Sucursal</param>
	''' <param name="PCCosto">Centro de costo</param>
	''' <param name="PSubCCosto">Subcentro de costo</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Sub InsertaDocumentosTesoreria(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PSucursal As HgiComboTabla, ByVal PCCosto As HgiComboTabla, ByVal PSubCCosto As HgiComboTabla, ByVal PEmpleado As HgiComboTabla, ByVal PTransaccion As HgiComboTabla, ByVal PDocumento As Long, ByVal PTercero As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim strsql As String
		Dim msg As String

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim ModoActual As Byte = Cl_VariablesGlobales.ModoActual
		Dim PlanContable As String = Cl_VariablesGlobales.PlanContable
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim InterfazEnlinea As Boolean = Cl_VariablesGlobales.InterfazEnlinea

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			Usuario = obj_variables_globales.Usuario.Usuario
			ModoActual = obj_variables_globales.ModoActual
			PlanContable = obj_variables_globales.PlanContable
			AgnoActual = obj_variables_globales.AgnoActual
			MesActual = obj_variables_globales.MesActual
			InterfazEnlinea = obj_variables_globales.InterfazEnlinea
		End If

		strsql = "select StrComprobante as Comprobante,IntDocumento as Documento, DatFecha as Fecha" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where cast(left(DatFecha,11) as datetime) not BETWEEN '" & FechaInicial & "'" & vbCrLf
		strsql += "And '" & FechaFinal & "'" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, DatFecha" & vbCrLf

		msg = "Los Siguientes Registros no Pueden ingresase a la Tesoreria" & vbCrLf
		msg += "La Fecha esta por fuera del Periodo Actual" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
		If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
			Exit Sub
		End If

		strsql = "Select StrComprobante as Comprobante,IntDocumento as Documento" & vbCrLf
		If ModoActual = 1 Then
			strsql += ",isnull(StrCuentaNIIF,'') as Cuenta" & vbCrLf
		Else
			strsql += ",isnull(StrCuentaPCGA,'') as Cuenta" & vbCrLf
		End If
		strsql += "From TblInterfaz" & vbCrLf

		If ModoActual = 1 Then
			strsql += "Where isnull(StrCuentaNIIF,'') Not in " & vbCrLf
		Else
			strsql += "Where isnull(StrCuentaPCGA,'') Not in " & vbCrLf
		End If
		strsql += "(select StrIdCuenta " & vbCrLf
		strsql += "From " & PlanContable & vbCrLf

		strsql += ")And StrUsuario ='" & Usuario & "'" & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento" & vbCrLf
		If ModoActual = 1 Then
			strsql += ",StrCuentaNIIF" & vbCrLf
		Else
			strsql += ",StrCuentaPCGA" & vbCrLf
		End If


		msg = "Las Siguientes Cuentas no Pueden ingresase a la Tesoreria" & vbCrLf
		msg += "Bien sea porque no estan Creadas o porque no son Cuentas de Detalle" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
		If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
			Exit Sub
		End If




		strsql = "select StrComprobante as Comprobante,IntDocumento as Documento, Strtercero as Tercero" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "Where StrTercero Not in " & vbCrLf
		strsql += "(select StrIdTercero " & vbCrLf
		strsql += "From TblTerceros)" & vbCrLf
		strsql += "And StrUsuario ='" & Usuario & "'"
		strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
		strsql += "Group By StrComprobante,IntDocumento, Strtercero" & vbCrLf

		msg = "Los Siguientes Terceros no Pueden ingresase a la Tesoreria" & vbCrLf
		msg += "Bien porque no estan Creadas o porque no son Terceros Activos" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
		If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
			Exit Sub
		End If



		strsql = "Delete from tblDocPagos" & vbCrLf
		strsql += "Where IntEmpresa = " & EmpresaActual & vbCrLf
		strsql += "And IntAno = " & PintAno & vbCrLf
		strsql += "And IntPeriodo = " & PintPeriodo & vbCrLf
		strsql += "And cast(IntEmpresa as nvarchar) + cast(IntTipoRecibo as nvarchar) + cast(IntRecibo as nvarchar) " & vbCrLf
		strsql += "in (select cast(IntEmpresa  as nvarchar) + cast(StrComprobante as nvarchar) + cast(IntDocumento as nvarchar)" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE StrUsuario = '" & Usuario & "') " & vbCrLf
		Call Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales)




		strsql = "select intEmpresa as Empresa,IntTipoRecibo as Comprobante ,IntRecibo as Documento,intano as ano,intperiodo as Periodo" & vbCrLf
		strsql += "From TblDocPagos" & vbCrLf
		strsql += "Where cast(IntEmpresa as nvarchar) + '-' +  cast(IntTipoRecibo as nvarchar) + '-' + cast(IntRecibo as nvarchar) " & vbCrLf
		strsql += "in (select cast(IntEmpresa  as nvarchar) + '-' + cast(StrComprobante as nvarchar) + '-' + cast(IntDocumento as nvarchar)" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE StrUsuario = '" & Usuario & "') " & vbCrLf

		msg = "Los Siguientes Documentos Existen en otro periodo contable" & vbCrLf
		msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
		If Cl_FuncionesForms.MensajedeInconsistencia(strsql, msg, True, obj_variables_globales) = False Then
			Exit Sub
		End If





		strsql = "INSERT INTO TblDocPagos( IntEmpresa, IntTipoRecibo, IntRecibo,DatFecha,DatFechaPAgo,StrTercero,IntAno,IntPeriodo)" & vbCrLf
		strsql += "SELECT IntEmpresa" & vbCrLf
		strsql += ",StrComprobante" & vbCrLf
		strsql += ",IntDocumento" & vbCrLf
		strsql += ",DatFecha" & vbCrLf
		strsql += ",DatFecha" & vbCrLf
		'strsql += ",min(StrTercero)" & vbCrLf
		strsql += ",'" & PTercero & "'" & vbCrLf
		strsql += ",IntAno" & vbCrLf
		strsql += ",IntPeriodo" & vbCrLf
		strsql += "From TblInterfaz" & vbCrLf
		strsql += "WHERE StrUsuario = '" & Usuario & "'" & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
		strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
		strsql += "GROUP BY IntEmpresa,IntAno,IntPeriodo,StrComprobante, IntDocumento, DatFecha" & vbCrLf
		strsql += "ORDER BY IntDocumento" & vbCrLf
		If Cl_Funciones.EjecutaInstruccion(strsql, 1, obj_variables_globales) = "OK" Then



			strsql = "SELECT IntEmpresa" & vbCrLf
			strsql += ",StrComprobante" & vbCrLf
			strsql += ",IntDocumento" & vbCrLf
			strsql += ",ROW_NUMBER() OVER(ORDER BY IntEmpresa DESC) AS Row" & vbCrLf
			strsql += ",IntForPago" & vbCrLf
			strsql += ",StrBanco" & vbCrLf
			strsql += ",StrDocRef" & vbCrLf
			strsql += ",IntValor" & vbCrLf
			strsql += ",IntNaturaleza" & vbCrLf
			strsql += "From TblInterfaz" & vbCrLf
			strsql += "WHERE TblInterfaz.IntSeccion=0" & vbCrLf
			strsql += "And TblInterfaz.IntValor <> 0" & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
			strsql += "And TblInterfaz.StrUsuario = '" & Usuario & "'" & vbCrLf


			Cl_FuncionesBD.TblForPagosInsertar(strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)




			strsql = "SELECT IntEmpresa" & vbCrLf
			strsql += ",StrComprobante" & vbCrLf
			strsql += ",IntDocumento" & vbCrLf
			strsql += ",ROW_NUMBER() OVER(ORDER BY IntEmpresa DESC) AS Row" & vbCrLf
			strsql += ",0" & vbCrLf
			strsql += ",0" & vbCrLf
			strsql += ",0" & vbCrLf
			strsql += ",'0'" & vbCrLf
			strsql += ",'0'" & vbCrLf
			strsql += ",StrConcepto" & vbCrLf
			strsql += ",IntValor" & vbCrLf
			strsql += ",StrDocRef" & vbCrLf
			strsql += ",StrTercero" & vbCrLf
			strsql += ",IntNaturaleza" & vbCrLf
			strsql += ",StrCuentaPCGA" & vbCrLf
			strsql += ",StrCuentaNIIF" & vbCrLf
			strsql += ",StrSucursal" & vbCrLf
			strsql += ",StrCCosto" & vbCrLf
			strsql += ",StrSubCCosto" & vbCrLf
			strsql += ",StrDetalle" & vbCrLf
			strsql += ",0" & vbCrLf
			strsql += ",0" & vbCrLf



			strsql += "From TblInterfaz" & vbCrLf
			'strsql += "WHERE TblInterfaz.IntOrigen=2" & vbCrLf
			strsql += "WHERE TblInterfaz.IntSeccion=1" & vbCrLf
			strsql += "And TblInterfaz.IntValor <> 0" & vbCrLf
			strsql += "And TblInterfaz.StrUsuario = '" & Usuario & "'" & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
			strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
			Cl_FuncionesBD.TblDetallePagosInsertar(strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales)


			'realiza el interfaz a contabilidad del  documento.
			If InterfazEnlinea Then
				Dim l As String = PTransaccion.TxtClave.Text


				Cl_Contabilizacion.Contabiliza(AgnoActual, MesActual, PTransaccion, PDocumento, "", Nothing, Nothing, Nothing, Nothing, 1, 2, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales)

			End If
		End If



	End Sub

	''' <summary>
	''' Inserta documentos plano
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Período</param>
	''' <param name="PPlano">Plano</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Sub InsertaDocumentosPlano(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PPlano As StreamWriter, ByVal PSucursal As HgiComboTabla, ByVal PCCosto As HgiComboTabla, ByVal PSubCCosto As HgiComboTabla, ByVal PEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Strsql As String
		Dim Linea As String
		Dim MiRegistro As DatosPlanoContable
		Dim Separador As String = ","
		MiRegistro = New DatosPlanoContable("Hgi")

		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

		If Not IsNothing(obj_variables_globales) Then
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
		Strsql += ",StrComprobante as Comprobante" & vbCrLf
		Strsql += ",IntDocumento as Documento" & vbCrLf
		Strsql += ",TblInterfaz.DatFecha as Fecha" & vbCrLf
		'Strsql += ",StrCuenta as Cuenta" & vbCrLf
		'If Cl_VariablesGlobales.ModoActual1 = 1 Then
		'Strsql += ",isnull(StrCuentaNIIF,'') as Cuenta" & vbCrLf
		'Else
		'Strsql += ",isnull(StrCuentaPCGA,'') as Cuenta" & vbCrLf

		'End If

		Strsql += ",isnull(StrCuentaNIIF,'') as CuentaNIIF" & vbCrLf
		Strsql += ",isnull(StrCuentaPCGA,'') as CuentaPCGA" & vbCrLf

		Strsql += ",StrDocRef as DocRef" & vbCrLf
		Strsql += ",StrTercero as Tercero" & vbCrLf
		Strsql += ",StrTercero2 as Tercero2" & vbCrLf
		Strsql += ",StrSucursal as Sucursal" & vbCrLf
		Strsql += ",StrCCosto as CCosto" & vbCrLf
		Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
		Strsql += ",StrActivo as Activo" & vbCrLf
		Strsql += ",StrDetalle as Detalle" & vbCrLf
		Strsql += ",IntNaturaleza as Naturaleza" & vbCrLf
		Strsql += ",IntValor as Valor" & vbCrLf
		Strsql += ",IntBase as Base" & vbCrLf
		Strsql += ",TblInterfaz.IntBase2" & vbCrLf
		Strsql += ",TblInterfaz.IntEstado as Estado" & vbCrLf
		Strsql += "From TblInterfaz" & vbCrLf
		Strsql += "Where TblInterfaz.StrUsuario = '" & Usuario & "'" & vbCrLf
		'Strsql += "And TblInterfaz.IntValor <> 0" & vbCrLf
		If Not PSucursal Is Nothing Then
			Strsql += Cl_FuncionesBD.GetCondCombo(PSucursal, "TblInterfaz.StrSucursal", obj_variables_globales) & vbCrLf
		End If
		If Not PCCosto Is Nothing Then
			Strsql += Cl_FuncionesBD.GetCondCombo(PCCosto, "TblInterfaz.StrCCosto", obj_variables_globales) & vbCrLf
		End If
		If Not PSubCCosto Is Nothing Then
			Strsql += Cl_FuncionesBD.GetCondCombo(PSubCCosto, "TblInterfaz.StrSubCCosto", obj_variables_globales) & vbCrLf
		End If
		If Not PEmpleado Is Nothing Then
			Strsql += Cl_FuncionesBD.GetCondCombo(PEmpleado, "TblInterfaz.StrTercero", obj_variables_globales) & vbCrLf
		End If

		Strsql += "Order by StrComprobante,IntDocumento " & vbCrLf

		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim J As Integer
		Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		'If Not IsNothing(obj_variables_globales) Then
		'	Cmd.CerrarConexionSQL(obj_variables_globales)
		'	Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		'End If

		Lector = New DataTable
		Lector = Cmd.SelectSql(Strsql, obj_variables_globales)
		J = 0

		'Cl_Funciones.IniciarBarrarProgreso(" ... Generando Plano Contable ... ", True)
		For J = 0 To Lector.Rows.Count - 1

			With MiRegistro
				Try


					.fecha.Valor = Lector.Rows(J)("Fecha")
					.Comprobante.Valor = Lector.Rows(J)("Comprobante")
					.Documento.Valor = Lector.Rows(J)("Documento")
					.CuentaNIIF.Valor = Lector.Rows(J)("CuentaNIIF")
					.CuentaPCGA.Valor = Lector.Rows(J)("CuentaPCGA")
					.Referencia.Valor = Lector.Rows(J)("DocRef")
					.Tercero.Valor = Lector.Rows(J)("Tercero")
					.Tercero2.Valor = Lector.Rows(J)("Tercero2")
					.Sucursal.Valor = Lector.Rows(J)("Sucursal")
					.CCosto.Valor = Lector.Rows(J)("CCosto")
					.SubCCosto.Valor = Lector.Rows(J)("SubCCosto")
					Try
						.Detalle.Valor = Lector.Rows(J)("Detalle")
					Catch ex As Exception
						.Detalle.Valor = ""
					End Try


					If Lector.Rows(J)("Naturaleza") = 1 Then
						.Debito.Valor = Lector.Rows(J)("Valor")
						.Credito.Valor = 0
					Else
						.Debito.Valor = 0
						.Credito.Valor = Lector.Rows(J)("Valor")
					End If
					.Base.Valor = Lector.Rows(J)("Base")
					.ActivoFijo.Valor = Lector.Rows(J)("Activo")

					.Estado.Valor = Lector.Rows(J)("Estado")

					Linea = ""
					Linea = FormateaCampo(.fecha)
					Linea = Linea & Separador & FormateaCampo(.Comprobante)
					Linea = Linea & Separador & FormateaCampo(.Documento)
					Linea = Linea & Separador & FormateaCampo(.CuentaNIIF)
					Linea = Linea & Separador & FormateaCampo(.CuentaPCGA)
					Linea = Linea & Separador & FormateaCampo(.Referencia)
					Linea = Linea & Separador & FormateaCampo(.Tercero)
					Linea = Linea & Separador & FormateaCampo(.Tercero2)
					Linea = Linea & Separador & FormateaCampo(.Sucursal)
					Linea = Linea & Separador & FormateaCampo(.CCosto)
					Linea = Linea & Separador & FormateaCampo(.SubCCosto)
					Linea = Linea & Separador & FormateaCampo(.Detalle)
					Linea = Linea & Separador & FormateaCampo(.Debito)
					Linea = Linea & Separador & FormateaCampo(.Credito)
					Linea = Linea & Separador & FormateaCampo(.Base)
					Linea = Linea & Separador & FormateaCampo(.Base2)
					Linea = Linea & Separador & FormateaCampo(.ActivoFijo)
					Linea = Linea & Separador & FormateaCampo(.Estado)

					PPlano.WriteLine(Linea)
					PPlano.Flush()
					'Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros"
				Catch ex As Exception

				End Try
			End With


		Next J

		'PPlano1.Close()




	End Sub

	''' <summary>
	''' Evalúa tercero transacciones
	''' </summary>
	''' <param name="PintOrigen">Origen</param>
	''' <param name="PCabeza">Cabeza</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Sub EvaluaTerceroTransacciones(ByVal PintOrigen As Byte, ByVal PCabeza As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		mStrTercero = "0"

		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

		If Not IsNothing(obj_variables_globales) Then
			FechaFinal = obj_variables_globales.FechaFinal
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Select Case Lector.Rows(J)("Tercero")
			Case "Zona"
				mStrTercero = "TblCiudades.StrIdCiudad"
				mStrTercero = "TblCiudades.StrZona"
			Case "Generico"
				mStrTercero = "'999'"
			Case "Tercero"
				mStrTercero = "TblTerceros.StrIdTercero"
			Case "Nit"
				mStrTercero = "TblTerceros.IntIdentificacion"
			Case "Dato1"
				mStrTercero = "TblTerceros.strDato1"
			Case "Documento"
				mStrTercero = "TblDocumentos.IntDocumento"
			Case "TerceroAux"
				mStrTercero = "TblDocumentos.StrTerceroAux"
			Case "Ninguno"
				mStrTercero = ""
			Case "TerceroDet"
				Select Case PintOrigen
					Case 1
						mStrTercero = "TblDetalleDocumentos.StrTercero"
					Case 3
						mStrTercero = "TblDetalleDocumentosGastos.StrTercero"
					Case Else
						mStrTercero = "0"
				End Select
			Case Else
				mStrTercero = "'" & Lector.Rows(J)("Tercero") & "'"
		End Select

		mStrTercero2 = "0"
		Select Case Lector.Rows(J)("Tercero2")
			Case "Zona"
				mStrTercero2 = "TblCiudades.StrIdCiudad"
				mStrTercero2 = "TblCiudades.StrZona"
			Case "Generico"
				mStrTercero2 = "'999'"
			Case "Tercero"
				mStrTercero2 = "TblTerceros.StrIdTercero"
			Case "Nit"
				mStrTercero2 = "TblTerceros.IntIdentificacion"
			Case "Dato1"
				mStrTercero2 = "TblTerceros.strDato1"
			Case "Documento"
				mStrTercero2 = "TblDocumentos.IntDocumento"
			Case "TerceroAux"
				mStrTercero2 = "TblDocumentos.StrTerceroAux"
			Case "Ninguno"
				mStrTercero2 = ""
			Case "TerceroDet"
				mStrTercero2 = "TblDetalleDocumentosGastos.StrTercero"
			Case "TerceroDet2"
				mStrTercero2 = "TblDetalleDocumentosGastos.StrTercero2"
			Case Else
		End Select
		MStrCuentaPCGA = "''"
		MStrCuentaNIIF = "''"

		MstrNaturaleza = "''"

		mStrAgrupar = "''"
		Select Case Lector.Rows(J)("Agrupar")
			Case "Zona"
				mStrAgrupar = "TblCiudades.StrIdCiudad"
				mStrAgrupar = "TblCiudades.StrZona"
			Case "Generico"
				mStrAgrupar = "'999'"
			Case "Tercero"
				mStrAgrupar = "TblTerceros.StrIdTercero"
			Case "Dato1"
				mStrAgrupar = "TblTerceros.strDato1"
			Case "Documento"
				mStrAgrupar = "TblDocumentos.IntDocumento"

		End Select
		StrDocumento = "0"
		MstrDocumentoAg = "0"
		MstrFecha1 = "'" & FechaFinal & "'"
		Select Case Lector.Rows(J)("Documento")
			Case "Zona"
				StrDocumento = "TblCiudades.StrIdCiudad"
				StrDocumento = "TblCiudades.StrZona"
				MstrDocumentoAg = "TblCiudades.StrZona"
			Case "Generico"
				StrDocumento = "'999'"
				MstrDocumentoAg = ""
			Case "Tercero"
				StrDocumento = "TblTerceros.StrIdTercero"
				MstrDocumentoAg = "TblTerceros.StrIdTercero"
			Case "Documento"
				StrDocumento = "TblDocumentos.IntDocumento"
				MstrDocumentoAg = "TblDocumentos.IntDocumento"
				MstrFecha1 = "TblDocumentos.DatFecha"
			Case "Periodo"
				StrDocumento = AgnoActual & PeriodoActual
				MstrDocumentoAg = ""
				'mStrDocRef = "TblDocPagos.IntRecibo"
			Case "Fecha"
				StrDocumento = " convert(varchar,TblDocumentos.DatFecha,112) "
				MstrDocumentoAg = "TblDocumentos.DatFecha"
			Case "Ninguno"
				MstrDocumentoAg = ""
			Case "Inmueble"
				StrDocumento = "TblDocumentos.StrLocal"
				MstrDocumentoAg = "TblDocumentos.StrLocal"
			Case Else
		End Select


		MStrDocRef = "0"
		Select Case Lector.Rows(J)("DocRef")
			Case "Zona"
				MStrDocRef = "TblCiudades.StrIdCiudad"
				MStrDocRef = "TblCiudades.StrZona"
			Case "Generico"
				MStrDocRef = "'999'"
			Case "Tercero"
				MStrDocRef = "TblTerceros.StrIdTercero"
			Case "Documento"
				MStrDocRef = "TblDocumentos.IntDocumento"

			Case "Dcto Ref"
				MStrDocRef = "TblDocumentos.IntDocRef"

				'If PintOrigen = 1 And PCabeza = 2 Then
				'	MStrDocRef = "min(QryDocumentosPago.StrDocRef)"
				'End If
			Case "Ref Pago"
				If PintOrigen = 3 Then
					MStrDocRef = "TblDetalleDocumentosGastos.strReferencia"
				End If
				If PintOrigen = 1 And PCabeza = 2 Then
					MStrDocRef = "QryDocumentosPago.StrDocRef"
				End If
			Case "Periodo"
				MStrDocRef = PeriodoActual
			Case "Inmueble"
				MStrDocRef = "TblDocumentos.StrLocal"

			Case Else
		End Select

		MstrDetalle = "'" & Lector.Rows(J)("Detalle") & "'"



		Select Case Lector.Rows(J)("Detalle")

			Case "Tercero"
				MstrDetalle = "TblTerceros.strNombre"
			Case "TerceroAux"
				MstrDetalle = "TblTerceroAux.strNombre"
			Case "Detalle"
				Select Case PintOrigen
					Case 1
						If PCabeza = 0 Then
							MstrDetalle = "TblDetalleDocumentos.StrDescripcion1"
						End If
					Case 3
						MstrDetalle = "TblDetalleDocumentosGastos.strdetalle"
				End Select


			Case "Observaciones"
				MstrDetalle = "TblDocumentos.strObservaciones"
			Case "Nada"
				MstrDetalle = "'" & "" & "'"

		End Select




	End Sub

	''' <summary>
	''' Dato inválido transacción
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesForms
	'''    Cl_Funciones
	''' </see></remarks>
	Private Shared Sub DatoInvalidoTr()
		Dim a As String
		Try
			a = "Dato Invalido: " & vbCrLf
			a += "Valor: " & Lector.Rows(J)("Valor") & vbCrLf
			a += "Base: " & Lector.Rows(J)("Base") & vbCrLf

			a += "Transacción: " & Lector.Rows(J)("Transaccion") & vbCrLf

			'If Proceso_Happgiweb = True Then
			'	Throw New ApplicationException(a)
			'Else
			'	Cl_FuncionesForms.MensajeCritico(a)
			'End If
			Throw New ApplicationException(a)

		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
			'If Proceso_Happgiweb = True Then
			'	Throw New ApplicationException(ex.Message)
			'Else
			'	Cl_Funciones.DesplegarError(ex)
			'End If
		End Try

	End Sub

	''' <summary>
	''' Dato inválido nom
	''' </summary>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesForms
	'''    Cl_Funciones
	''' </see></remarks>
	Private Sub DatoInvalidoNom()
		Dim a As String
		Try

			a = "Dato Invalido:" & vbCrLf
			a += " Valor: " & Lector.Rows(J)("Valor") & vbCrLf
			a += " Base: " & Lector.Rows(J)("Base") & vbCrLf
			a += " Concepto: " & Lector.Rows(J)("Concepto") & vbCrLf

			Cl_FuncionesForms.MensajeCritico(a)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

	''' <summary>
	''' Error exportación
	''' </summary>
	''' <param name="PintTipo1">Tipo</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesForms
	'''    Cl_Funciones
	''' </see></remarks>
	Private Shared Sub ErrorExportacion(ByVal PintTipo1 As Byte)
		Dim a As String = ""
		Try
			Select Case PintTipo1
				Case 1, 2, 3


					a = "Mal definida la exportación de datos en el siguiente registro" & vbCrLf
					a = a & vbCrLf
					a = a & vbCrLf
					a = a & "Transaccion:        " & Lector.Rows(J)("Transaccion") & vbCrLf
					a = a & "Seccion:        " & Lector.Rows(J)("Cabeza") & vbCrLf
					Try
						a = a & "Clase: " & Lector.Rows(J)("Clase") & vbCrLf
					Catch ex As Exception

					End Try

					a = a & "Valor: " & Lector.Rows(J)("Valor") & vbCrLf
					a = a & "C/D:         " & Lector.Rows(J)("Naturaleza") & vbCrLf
					a = a & "Cuenta:      " & Lector.Rows(J)("Cuenta") & vbCrLf
					a = a & "Sucursal:  " & Lector.Rows(J)("Sucursal") & vbCrLf
					a = a & "CCosto:  " & Lector.Rows(J)("CCosto") & vbCrLf
					Try
						a = a & "Agrupación:  " & Lector.Rows(J)("Agrupar") & vbCrLf
					Catch ex As Exception

					End Try

				Case 4
					a = "Mal definida la exportación de datos en el siguiente registro" & vbCrLf
					a = a & vbCrLf
					a = a & vbCrLf
					a = a & "Concepto:        " & Lector.Rows(J)("Concepto") & vbCrLf
					a = a & "Seccion:        " & Lector.Rows(J)("Cabeza") & vbCrLf
					Try
						a = a & "Clase: " & Lector.Rows(J)("Clase") & vbCrLf
					Catch ex As Exception

					End Try

					a = a & "Valor: " & Lector.Rows(J)("Valor") & vbCrLf
					a = a & "C/D:         " & Lector.Rows(J)("Naturaleza") & vbCrLf
					a = a & "Cuenta:      " & Lector.Rows(J)("Cuenta") & vbCrLf
					a = a & "Sucursal:  " & Lector.Rows(J)("Sucursal") & vbCrLf
					a = a & "CCosto:  " & Lector.Rows(J)("CCosto") & vbCrLf
					Try
						a = a & "Agrupación:  " & Lector.Rows(J)("Agrupar") & vbCrLf
					Catch ex As Exception

					End Try

			End Select

			Throw New ApplicationException(a)
			'Cl_FuncionesForms.MensajeCritico(a)
		Catch ex As Exception
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try


	End Sub

	''' <summary>
	''' Get query interfaz
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PPeriodo">Período</param>
	''' <param name="POrigen">Origen</param>
	''' <param name="PSeccion">Sección</param>
	''' <relation>Negocio</relation>
	''' <returns>Datos</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Function GetQryInterfaz(ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal POrigen As Byte, ByVal PSeccion As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim Strsql As String

		If MStrCuentaPCGA = "" Then
			MStrCuentaPCGA = "0"

		End If

		If MStrCuentaNIIF = "" Then
			MStrCuentaNIIF = "0"
		End If
		'MstrDetalle = "Left(" & MstrDetalle & ", 100)"

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim DecimalesValorCon As Byte = Cl_VariablesGlobales.DecimalesValorCon
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			DecimalesValorCon = obj_variables_globales.DecimalesValorCon
			Usuario = obj_variables_globales.Usuario.Usuario
		End If

		MstrValorA = "Round(" & MstrValorA & "," & DecimalesValorCon & ")"
		'MstrValorA = MstrValorA
		Strsql = "INSERT INTO TblInterfaz (IntEmpresa,IntOrigen,IntSeccion,StrComprobante,IntDocumento,IntAno,IntPeriodo,DatFecha,StrCuentaPCGA,StrCuentaNIIF,StrDocRef, StrTercero,StrTercero2,StrSucursal,StrCCosto,StrSubCCosto, StrActivo,StrDetalle, IntNaturaleza, IntValor, IntBase, IntBase2,StrUsuario,IntForPago,StrBanco,StrConcepto, IntEstado)" & vbCrLf
		Strsql += "SELECT " & EmpresaActual & vbCrLf
		Strsql += "," & POrigen & vbCrLf
		Strsql += "," & PSeccion & vbCrLf
		Strsql += ",'" & VComp & "'" & vbCrLf
		Strsql += "," & StrDocumento & vbCrLf
		Strsql += "," & PAno & vbCrLf
		Strsql += "," & PPeriodo & vbCrLf
		Strsql += "," & MstrFecha1 & vbCrLf
		Strsql += "," & MStrCuentaPCGA & vbCrLf
		Strsql += "," & MStrCuentaNIIF & vbCrLf

		Strsql += "," & MStrDocRef & vbCrLf
		Strsql += "," & mStrTercero & vbCrLf
		Strsql += "," & mStrTercero2 & vbCrLf
		Strsql += "," & MstrSucursal1 & vbCrLf
		Strsql += "," & MstrCCosto & vbCrLf
		Strsql += "," & MstrSubCCosto & vbCrLf
		Strsql += "," & MstrActivo & vbCrLf
		Strsql += "," & MstrDetalle & vbCrLf
		Strsql += "," & MstrNaturaleza & vbCrLf
		Strsql += "," & MstrValorA & vbCrLf
		Strsql += "," & MstrBase1 & vbCrLf
		Strsql += "," & MstrBase2a & vbCrLf
		Strsql += ",'" & Usuario & "'" & vbCrLf
		Strsql += "," & MstrForpago & vbCrLf
		Strsql += "," & MstrBanco & vbCrLf
		Strsql += ",'" & MstrConceptoPago & "'" & vbCrLf
		If IntEstado Is Nothing Then
			Strsql += ", 0"
		Else
			Strsql += "," & IntEstado & vbCrLf
		End If



		Return Strsql
	End Function

	''' <summary>
	''' Exportar movimiento
	''' </summary>
	''' <param name="PComprobante">Comprobante</param>
	''' <param name="PDocumentoI">Documento inicial</param>
	''' <param name="PDocumentoF">Documento final</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub ExportarMvto(ByVal PComprobante As HgiComboTabla, ByVal PDocumentoI As Long, ByVal PDocumentoF As Long)
		Dim Strsql As String
		Try

			'importa los movimientos debitos de las cuentas
			Strsql = "Insert into tblinterfaz(IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, StrCuentaNIIF,StrCuentaPCGA, StrDocRef, StrTercero,StrTercero2, StrSucursal, StrCCosto, StrSubCCosto,StrActivo, StrDetalle, IntNaturaleza, IntValor, IntBase, IntBase2, StrUsuario, IntEstado)" & vbCrLf
			Strsql += "Select TblConDetalleDocumentos.IntEmpresa" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.strComprobante" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntDocumento" & vbCrLf
			Strsql += ",TblConDocumentos.IntAno" & vbCrLf
			Strsql += ",TblConDocumentos.IntPeriodo" & vbCrLf
			Strsql += ",TblConDocumentos.DatFecha" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA" & vbCrLf

			Strsql += ",TblConDetalleDocumentos.StrReferencia" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrTercero" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrTercero2" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrSucursal" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCCosto" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrSubCCosto" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrActivo" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrDetalle" & vbCrLf
			Strsql += ",'1'" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntDebito" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntBase" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntBase2" & vbCrLf
			Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += ",TblConDocumentos.IntEstado" & vbCrLf
			Strsql += "From TblConDetalleDocumentos" & vbCrLf
			Strsql += "inner join TblConDocumentos On TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante And TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
			Strsql += "Where TblConDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblConDocumentos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblConDocumentos.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(PComprobante, "TblConDocumentos.StrComprobante") & vbCrLf
			Strsql += "And TblConDocumentos.IntDocumento >= " & PDocumentoI & vbCrLf
			Strsql += "And TblConDocumentos.IntDocumento <= " & PDocumentoF & vbCrLf
			Strsql += "And TblConDetalleDocumentos.IntDebito <> 0" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			'importa los movimeintos creditos de las cuentas
			Strsql = "Insert into tblinterfaz(IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, StrCuentaNIIF,StrCuentaPCGA, StrDocRef, StrTercero,StrTercero2, StrSucursal, StrCCosto, StrSubCCosto,StrActivo, StrDetalle, IntNaturaleza, IntValor, IntBase, IntBase2, StrUsuario, IntEstado)" & vbCrLf
			Strsql += "Select TblConDetalleDocumentos.IntEmpresa" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.strComprobante" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntDocumento" & vbCrLf
			Strsql += ",TblConDocumentos.IntAno" & vbCrLf
			Strsql += ",TblConDocumentos.IntPeriodo" & vbCrLf
			Strsql += ",TblConDocumentos.DatFecha" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrReferencia" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrTercero" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrTercero2" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrSucursal" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrCCosto" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrSubCCosto" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrActivo" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.StrDetalle" & vbCrLf
			Strsql += ",'2'" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntCredito" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntBase" & vbCrLf
			Strsql += ",TblConDetalleDocumentos.IntBase2" & vbCrLf
			Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Strsql += ",TblConDocumentos.IntEstado" & vbCrLf
			Strsql += "From TblConDetalleDocumentos" & vbCrLf
			Strsql += "inner join TblConDocumentos On TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante And TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
			Strsql += "Where TblConDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblConDocumentos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblConDocumentos.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(PComprobante, "TblConDocumentos.StrComprobante") & vbCrLf
			Strsql += "And TblConDocumentos.IntDocumento >= " & PDocumentoI & vbCrLf
			Strsql += "And TblConDocumentos.IntDocumento <= " & PDocumentoF & vbCrLf
			Strsql += "And TblConDetalleDocumentos.IntCredito <> 0" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			If Cl_VariablesGlobales.Pasavalorcero Then
				''importa los movimientos o comprobantes que fueron anulados osea que tienen movimeinto debito y credito en cero
				Strsql = "Insert into tblinterfaz(IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, StrCuentaNIIF,StrCuentaPCGA, StrDocRef, StrTercero,StrTercero2, StrSucursal, StrCCosto, StrSubCCosto,StrActivo, StrDetalle, IntNaturaleza, IntValor, IntBase, IntBase2, StrUsuario, IntEstado)" & vbCrLf
				Strsql += "Select TblConDetalleDocumentos.IntEmpresa" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.strComprobante" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.IntDocumento" & vbCrLf
				Strsql += ",TblConDocumentos.IntAno" & vbCrLf
				Strsql += ",TblConDocumentos.IntPeriodo" & vbCrLf
				Strsql += ",TblConDocumentos.DatFecha" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA" & vbCrLf

				Strsql += ",TblConDetalleDocumentos.StrReferencia" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrTercero" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrTercero2" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrSucursal" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrCCosto" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrSubCCosto" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrActivo" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.StrDetalle" & vbCrLf
				Strsql += ",'1'" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.IntDebito" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.IntBase" & vbCrLf
				Strsql += ",TblConDetalleDocumentos.IntBase2" & vbCrLf
				Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				Strsql += ",TblConDocumentos.IntEstado" & vbCrLf
				Strsql += "From TblConDetalleDocumentos" & vbCrLf
				Strsql += "inner join TblConDocumentos On TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante And TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
				Strsql += "Where TblConDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And TblConDocumentos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And TblConDocumentos.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Strsql += Cl_FuncionesBD.GetCondCombo(PComprobante, "TblConDocumentos.StrComprobante") & vbCrLf
				Strsql += "And TblConDocumentos.IntDocumento >= " & PDocumentoI & vbCrLf
				Strsql += "And TblConDocumentos.IntDocumento <= " & PDocumentoF & vbCrLf
				Strsql += "And TblConDetalleDocumentos.IntDebito = 0" & vbCrLf
				Strsql += "And TblConDetalleDocumentos.IntCredito = 0" & vbCrLf

				Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			End If

		Catch ex As Exception

		End Try



	End Sub


	''' <summary>
	''' Constructor de la clase
	''' </summary>
	''' <param name="PForma">Forma</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub New(PForma As Form)
		Forma = PForma
		FuncionesBd = New Cl_FuncionesBD(Forma)

	End Sub

	Public Shared Sub ProcesoHappgi_local(ByVal documentos As DataTable, ByVal tipo_documento As Integer)

		Dim respuesta As Boolean = False
		Dim i As Integer = 0

		Try
			If IsDBNull(documentos) Or documentos.Rows.Count = 0 Then
				Throw New ApplicationException("No se encontró información para contabilizar")
			End If

			HapDocumentos = documentos.Copy()

			For Each item As DataRow In HapDocumentos.Rows
				Hapdetalle_proceso = item
				Dim combotransaccion As HgiComboTabla = New HgiComboTabla

				If tipo_documento = 0 Or tipo_documento = 2 Then
					combotransaccion.TxtClave.Text = item("IntTransaccion")
				ElseIf tipo_documento = 1 Then
					combotransaccion.TxtClave.Text = item("IntTipoRecibo")
				End If

				Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", combotransaccion.TxtClave.Text)

				If IsDBNull(Transaccion) Or Transaccion.Rows.Count = 0 Then
					Hapdetalle_proceso("Resultado") = String.Format("No se encontró la Transacción {0}.", combotransaccion.TxtClave.Text)
				Else

					If Transaccion.Rows(0).Item("IntCausacion") <> 1 And tipo_documento = 0 Then
						Cl_FuncionesBD.SetTransaccionCamposInt(combotransaccion.TxtClave.Text, "IntCausacion", 1)
						'Hapdetalle_proceso("Resultado") = String.Format("La Transacción {0} no es tipo Documento.", combotransaccion.TxtClave.Text)
					ElseIf Transaccion.Rows(0).Item("IntCausacion") <> 2 And tipo_documento = 1 Then
						Cl_FuncionesBD.SetTransaccionCamposInt(combotransaccion.TxtClave.Text, "IntCausacion", 2)
						'Hapdetalle_proceso("Resultado") = String.Format("La Transacción {0} no es tipo Pago.", combotransaccion.TxtClave.Text)
					ElseIf Transaccion.Rows(0).Item("IntCausacion") <> 3 And tipo_documento = 2 Then
						Cl_FuncionesBD.SetTransaccionCamposInt(combotransaccion.TxtClave.Text, "IntCausacion", 3)

					End If
					Dim parametrosconta As DataTable = Cl_FuncionesBD.GetTabla("TblParametrosContabilidadAdm", combotransaccion.TxtClave.Text)
					If IsDBNull(parametrosconta) Or parametrosconta.Rows.Count = 0 Then
						Hapdetalle_proceso("Resultado") = String.Format("No se encontró parametrización de la Transacción {0}.", combotransaccion.TxtClave.Text)
					End If

				End If

				Dim fecha_doc As DateTime = item("DatFecha")
				If fecha_doc < Cl_VariablesGlobales.FechaInicial Or fecha_doc > Cl_VariablesGlobales.FechaFinal Then
					If String.IsNullOrEmpty(Hapdetalle_proceso("Resultado")) Then
						Hapdetalle_proceso("Resultado") = String.Format("El documento {0} de la Transacción {1} no pertenece al periodo actual", item("IntDocumento"), combotransaccion.TxtClave.Text)
					Else
						Hapdetalle_proceso("Resultado") = String.Format("{0} El documento {1} de la Transacción {2} no pertenece al periodo actual", Hapdetalle_proceso("Resultado"), item("IntDocumento"), combotransaccion.TxtClave.Text)
					End If

				End If

				If String.IsNullOrEmpty(Hapdetalle_proceso("Resultado")) Then
					respuesta = Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, combotransaccion, item("IntDocumento"), "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0")
				End If

				If respuesta = True And Hapdetalle_proceso("Contabilizado") = 1 Then
					'"Documento contabilizado correctamente"
					documentos.Rows(i).Item("Contabilizado") = 1
				Else
					documentos.Rows(i).Item("Contabilizado") = 0
				End If
				documentos.Rows(i).Item("Resultado") = Hapdetalle_proceso("Resultado")
				i += 1
				Hapdetalle_proceso = Nothing
			Next

		Catch ex As Exception
			Cl_FuncionesForms.MensajeError(ex.Message)
			Throw ex
		End Try

	End Sub

	Public Shared Sub ProcesoHappgi_web(ByVal PDocumento As Long, ByVal Ptransaccion As String, ByVal objetoconexion As Object, ByRef msg_excepcion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Proceso_Happgiweb = True
		Mensaje_Happgiweb = String.Empty
		Dim respuesta As Boolean = False

		'Cl_VariablesGlobales.ServidorSQL = objetoconexion.BD_Servidor
		'Cl_VariablesGlobales.BaseDatosSql = objetoconexion.BD_Nombre
		'Cl_VariablesGlobales.ModoAut = 1
		'Cl_VariablesGlobales.UsrSql = objetoconexion.BD_Usuario
		'Cl_VariablesGlobales.PwdSql = objetoconexion.BD_Clave
		'Cl_VariablesGlobales.IdAplicativo = 23
		'Cl_VariablesGlobales.Usuario.Usuario = objetoconexion.App_Usuario
		'Cl_VariablesGlobales.AgnoActual = objetoconexion.App_Parametros.UsuarioAnyo
		'Cl_VariablesGlobales.PeriodoActual = objetoconexion.App_Parametros.UsuarioPeriodo
		'Cl_VariablesGlobales.EmpresaActual = objetoconexion.App_Parametros.UsuarioCodigoEmpresa
		'Cl_VariablesGlobales.FechaInicial = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
		'Cl_VariablesGlobales.FechaFinal = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")

		Dim combotransaccion As HgiComboTabla = New HgiComboTabla
		combotransaccion.TxtClave.Text = Ptransaccion
		Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", combotransaccion.TxtClave.Text, 0, obj_variables_globales)

		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual

		If Not IsNothing(obj_variables_globales) Then
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
		End If

		Try
			Contabiliza(AgnoActual, PeriodoActual, combotransaccion, PDocumento, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Now.Date, 1, 0, 0, 0, 0, Nothing, "0", "0", "0", obj_variables_globales)
			msg_excepcion = Mensaje_Happgiweb
		Catch ex As Exception
			Throw New ApplicationException(ex.Message)
		End Try

	End Sub




End Class
