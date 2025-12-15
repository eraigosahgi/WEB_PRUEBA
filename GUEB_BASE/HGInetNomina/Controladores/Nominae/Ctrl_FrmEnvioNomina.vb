Imports FworkHgi
Imports System.Text.RegularExpressions
Imports HGInetFeAPI
Imports ConexionDatosHGInet
Imports System.Linq
Imports LibreriaGlobalHGInet.RegistroLog
Imports HGIFe

Public Class Ctrl_FrmEnvioNomina
	Public Shared Forma As FrmEnvioNomina
	Public Shared DatosEmpresa As ServicioEmpresas.Empresa = New ServicioEmpresas.Empresa


	Public Shared Crearlog As Boolean = False


	Public Sub New(ByVal form As FrmEnvioNomina)
		Forma = form
	End Sub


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

	Public Sub LLenarTabla(ByVal Ajuste As Boolean, ByVal DtNominaE As DataTable, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = String.Empty
		Try

			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				MesActual = obj_variables_globales.MesActual
			End If

			If Ajuste = False Then
				StrSql = "INSERT INTO [TblNominaDian]      ([IntEmpresa] ,[IntAno] ,[IntMes] ,[StrEmpleado] ,[IntContrato] ,[StrDocumento] ,[intValorPagos] ,[intValorDeducciones] ,[intValorNetos] ,[IntEnviar])" & vbCrLf
				StrSql += "SELECT " & EmpresaActual & vbCrLf
				StrSql += "," & AgnoActual & vbCrLf
				StrSql += "," & MesActual & vbCrLf
				StrSql += ",E.StrIdEmpleado" & vbCrLf
				StrSql += ",N.IntContrato" & vbCrLf
				StrSql += ",cast (" & AgnoActual & MesActual & " as varchar)+ cast( max (IntId) as varchar)" & vbCrLf
				'+ cast(intDocumento as varchar)
				StrSql += ",SuM(N.intValorPagos) " & vbCrLf
				StrSql += ",SuM(N.intValorDeducciones) " & vbCrLf
				StrSql += ",SuM(N.intValorNetos) " & vbCrLf
				StrSql += ",0 " & vbCrLf
				StrSql += "  From TblNetos N " & vbCrLf
				StrSql += "Inner Join TblEmpleados E On N.StrEmpleado = E.StrIdEmpleado And  N.IntEmpresa = E.IntEmpresaE " & vbCrLf
				StrSql += "Inner Join TblCalendarioNom c on c.IntEmpresa = n.IntEmpresa And  c.IntAno = n.IntAno And c.IntPeriodo = n.IntPeriodo  " & vbCrLf
				StrSql += "Where N.IntEmpresa=" & EmpresaActual & vbCrLf
				StrSql += "And N.intano = " & AgnoActual & vbCrLf
				StrSql += "And C.Intmes = " & MesActual & vbCrLf
				StrSql += " And n.StrEmpleado Not in (Select strempleado from TblNominaDian" & vbCrLf
				StrSql += "Where IntEmpresa=" & EmpresaActual & vbCrLf
				StrSql += "And intano = " & AgnoActual & vbCrLf
				StrSql += "And Intmes = " & MesActual & vbCrLf
				StrSql += "And IntContrato = n.IntContrato" & vbCrLf
				StrSql += ") " & vbCrLf
				StrSql += "Group By E.StrIdEmpleado, N.IntContrato " & vbCrLf

				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			Else
				Dim i As Integer

				For i = 0 To DtNominaE.Rows.Count - 1

					StrSql = "Update TblNominaDian  set TblNominaDian.intValorPagos = (SELECT SuM(N.intValorPagos) From TblNetos N
								Inner Join TblEmpleados E On N.StrEmpleado = E.StrIdEmpleado And N.IntEmpresa = E.IntEmpresaE
								Inner Join TblCalendarioNom c on c.IntEmpresa = n.IntEmpresa And  c.IntAno = n.IntAno And c.IntPeriodo = n.IntPeriodo" & vbCrLf
					StrSql += "Where N.IntEmpresa= " & EmpresaActual & vbCrLf
					StrSql += "And N.intano = " & AgnoActual & vbCrLf
					StrSql += "And C.Intmes = " & MesActual & vbCrLf
					StrSql += "And N.StrEmpleado = '" & DtNominaE.Rows(i)("Empleado") & "'" & vbCrLf
					StrSql += "and N.IntContrato = " & DtNominaE.Rows(i)("Contrato") & ")" & vbCrLf

					StrSql += ", TblNominaDian.intValorDeducciones = (SELECT SuM(N.intValorDeducciones)
								From TblNetos N
								Inner Join TblEmpleados E On N.StrEmpleado = E.StrIdEmpleado And N.IntEmpresa = E.IntEmpresaE
								Inner Join TblCalendarioNom c on c.IntEmpresa = n.IntEmpresa And  c.IntAno = n.IntAno And c.IntPeriodo = n.IntPeriodo " & vbCrLf
					StrSql += "Where N.IntEmpresa= " & EmpresaActual & vbCrLf
					StrSql += "And N.intano = " & AgnoActual & vbCrLf
					StrSql += "And C.Intmes = " & MesActual & vbCrLf
					StrSql += "And N.StrEmpleado = '" & DtNominaE.Rows(i)("Empleado") & "'" & vbCrLf
					StrSql += "and N.IntContrato = " & DtNominaE.Rows(i)("Contrato") & ")" & vbCrLf

					StrSql += ", TblNominaDian.intValorNetos =  (SELECT SuM(N.intValorNetos)
								From TblNetos N
								Inner Join TblEmpleados E On N.StrEmpleado = E.StrIdEmpleado And N.IntEmpresa = E.IntEmpresaE
								Inner Join TblCalendarioNom c on c.IntEmpresa = n.IntEmpresa And  c.IntAno = n.IntAno And c.IntPeriodo = n.IntPeriodo" & vbCrLf
					StrSql += "Where N.IntEmpresa= " & EmpresaActual & vbCrLf
					StrSql += "And N.intano = " & AgnoActual & vbCrLf
					StrSql += "And C.Intmes = " & MesActual & vbCrLf
					StrSql += "And N.StrEmpleado = '" & DtNominaE.Rows(i)("Empleado") & "'" & vbCrLf
					StrSql += "and N.IntContrato = " & DtNominaE.Rows(i)("Contrato") & ")" & vbCrLf

					StrSql += "From TblNominaDian" & vbCrLf
					StrSql += "where  TblNominaDian.IntEmpresa = " & EmpresaActual & vbCrLf
					StrSql += "And TblNominaDian.IntAno = " & AgnoActual & vbCrLf
					StrSql += "And TblNominaDian.IntMes = " & MesActual & vbCrLf
					StrSql += "And TblNominaDian.StrEmpleado = '" & DtNominaE.Rows(i)("Empleado") & "'" & vbCrLf
					StrSql += "And TblNominaDian.StrDocumento = " & DtNominaE.Rows(i)("Documento") & vbCrLf

					Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

				Next

			End If



			'Cl_Funciones.EjecutaInstruccion(StrSql, 1,obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Sub EliminarRegistros(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = String.Empty
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If
		Try
			StrSql = "Delete TblNominaDian	 " & vbCrLf
			StrSql += "Where IntEmpresa=" & EmpresaActual & vbCrLf
			StrSql += "And intano = " & AgnoActual & vbCrLf
			StrSql += "And Intmes = " & MesActual & vbCrLf
			StrSql += "	and IntProceso < = 2"

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Retorna el sql con los registros de los empelados que estan en nominae del periodo
	''' </summary>
	''' <param name="Pendiente">Indica si carga solo los empleados que estan pendiente de envio</param>
	''' <returns></returns>
	Public Function SqlDatos(ByVal Pendiente As Boolean, Optional ByVal Todos As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim StrSql As String = String.Empty
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim Semestre As Integer = 1
		Dim Prestaciones As Boolean = False
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
		Else
			Try
				Prestaciones = Forma.ChkPrestaciones.Checked
			Catch ex As Exception

			End Try
		End If

		Try
			'Se coloca dentro del try para mirar luego este proceso en happgi
			If Prestaciones = True Then
				Dim TblEmpleados As New HgiComboTabla
				TblEmpleados.TxtClave.Text = "*"
				Semestre = Cl_FuncionesFecha.Intervalo(FechaInicial, 6)
				CL_FuncionesNomina.GeneraPrestacionesNominaE(FechaFinal, TblEmpleados, False, False, obj_variables_globales)
			Else
				StrSql = "Delete" & vbCrLf
				StrSql += "From TblPrestacionesNominaE" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			End If
		Catch ex As Exception

		End Try


		Try
			StrSql = "SELECT  [IntEnviar] Enviar,
			TblNominaDian.[IntEmpresa] as Empresa,
			TblNominaDian.[IntAno]  As Ano,
            TblNominaDian.[IntMes] As Mes,
            TblNominaDian.[StrEmpleado] Empleado,
            [StrNombre] Nombre,
            [IntContrato] Contrato ,
            [StrDocumento] Documento,
			[DatFechaEnvio] FechaEnv," & vbCrLf
			If Prestaciones = False Then
				StrSql += "[intValorPagos] Pagos," & vbCrLf
			Else
				StrSql += "(TblNominaDian.[intValorPagos] + ISNULL(P.IntCesantiasValor,0) + ISNULL(P.IntCesantiasIntereses,0) + ISNULL(P.IntVacacionesValor,0) + ISNULL(P.IntPrimaValor,0)) as Pagos," & vbCrLf
			End If
			StrSql += " [intValorDeducciones] Deducciones ," & vbCrLf
			If Prestaciones = False Then
				StrSql += " [intValorNetos] NetoPagado ," & vbCrLf
			Else
				StrSql += "((TblNominaDian.[intValorPagos] + ISNULL(P.IntCesantiasValor,0) + ISNULL(P.IntCesantiasIntereses,0) + ISNULL(P.IntVacacionesValor,0) + ISNULL(P.IntPrimaValor,0)) - TblNominaDian.[intValorDeducciones]) as NetoPagado," & vbCrLf
			End If
			StrSql += "[StrRutaPDF] RutaPDF ,
			[StrRutaXML] RutaXML ,
			[StrUrlAuditoria] RutaAuditoria ,
            IntVariacionNomina as  VariacionNomina, 
            [Strmensaje] Mensaje,   
			TblNominaDian.[StrEmpleado] EmpleadoPre,
            [StrNombre] NombrePre" & vbCrLf

			If Prestaciones = True Then
				StrSql += ", ISNULL(P.IntCesantiasValor,0) as Cesantias  " & vbCrLf
				StrSql += ", ISNULL(P.IntCesantiasIntereses,0) as Intereses   " & vbCrLf
				StrSql += ", ISNULL(P.IntVacacionesValor,0) as Vacaciones   " & vbCrLf
				StrSql += ", ISNULL(P.IntPrimaValor,0) as Prima   " & vbCrLf
			Else
				StrSql += ", 0 as Cesantias   " & vbCrLf
				StrSql += ", 0 as Intereses   " & vbCrLf
				StrSql += ", 0 as Vacaciones   " & vbCrLf
				StrSql += ", 0 as Prima   " & vbCrLf
			End If
			StrSql += ", IntProceso as Proceso   " & vbCrLf
			StrSql += " From [TblNominaDian] " & vbCrLf
			StrSql += "Inner Join TblEmpleados E On TblNominaDian.StrEmpleado = E.StrIdEmpleado And  TblNominaDian.IntEmpresa = E.IntEmpresaE " & vbCrLf
			If Prestaciones = True Then
				'StrSql += "Inner Join TblPrestaciones P On TblNominaDian.StrEmpleado = P.StrEmpleado " & vbCrLf
				StrSql += "left Join TblPrestacionesNominaE P On TblNominaDian.StrEmpleado = P.StrEmpleado And  TblNominaDian.IntEmpresa = P.IntEmpresa  And TblNominaDian.IntAno = P.IntAno " & " And P.IntMes =" & MesActual & vbCrLf
			End If
			StrSql += "Where TblNominaDian.IntEmpresa=" & EmpresaActual & vbCrLf
			StrSql += "And TblNominaDian.intano = " & AgnoActual & vbCrLf
			StrSql += "And TblNominaDian.Intmes = " & MesActual & vbCrLf
			'Se valida si consulta todos los registros o por el contrario solo los pendientes o los enviados
			If Todos = False Then
				If Pendiente Then
					StrSql += "And (TblNominaDian.IntProceso < = 2 Or TblNominaDian.IntProceso In ( 92 , 93, 94 ))"
				Else
					StrSql += "And (TblNominaDian.IntProceso > 2 And TblNominaDian.IntProceso <> 92 And TblNominaDian.IntProceso <> 93 And TblNominaDian.IntProceso <> 94)"
				End If
			End If


		Catch ex As Exception

		End Try
		Return StrSql
	End Function

	Public Shared Function EnviarNominaE(ByVal DtNominaE As DataTable, ByVal tipo_doc As Integer, Optional ByVal IdSetDian As String = "", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean


		Dim i As Integer = 0
		Dim LotePeticion = 0
		Dim CantidadEnvioDoc As Integer = 100
		Dim ListaNominaE As List(Of ServicioNomina.Nomina) = New List(Of ServicioNomina.Nomina)()
		Dim ListaAjusteNominaE As List(Of ServicioAjusteNomina.NominaAjuste) = New List(Of ServicioAjusteNomina.NominaAjuste)()
		Dim RespuestaDocumento As List(Of ServicioNomina.DocumentoRespuesta) = New List(Of ServicioNomina.DocumentoRespuesta)()
		Dim RespuestaDocumentoAjus As List(Of ServicioAjusteNomina.DocumentoRespuesta) = New List(Of ServicioAjusteNomina.DocumentoRespuesta)()
		Dim ObjetorespuestaDoc As Object
		Dim Empleador As TblTerceros = New TblTerceros
		Dim Trabajador As TblEmpleados = New TblEmpleados
		Dim logo As String = ""
		Dim CHKPrestaciones As Boolean = False
		'Validacion Happgi
		Dim IdAplicativo As String = Cl_VariablesGlobales.IdAplicativo
		Dim LogoEmpresa As Image
		Dim StrUrlProvFacturaE As String = Cl_VariablesGlobales.StrUrlProvFacturaE
		If Not IsNothing(obj_variables_globales) Then
			IdAplicativo = obj_variables_globales.IdAplicativo
			LogoEmpresa = obj_variables_globales.LogoEmpresa
			StrUrlProvFacturaE = IIf(String.IsNullOrEmpty(obj_variables_globales.StrUrlProvFacturaE), Cl_VariablesGlobales.StrUrlProvFacturaE, obj_variables_globales.StrUrlProvFacturaE)
		Else
			LogoEmpresa = Cl_VariablesGlobales.LogoEmpresa
			CHKPrestaciones = Forma.ChkPrestaciones.Checked
		End If


		Try

			Cl_Versiones.EstablecerConfiguracionRegional()

			'se obtiene la tabla de tercero con los datos del Empleador
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("se obtiene la tabla de tercero con los datos del obligado a facturar"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If
			Empleador = ObternerDatosTblTerceros(Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), obj_variables_globales)

			'Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Enviando Documentos a la Plataforma de Factura Electrónica ... "
			'Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			Try
				logo = Convert.ToBase64String(Cl_FuncionesBD.Imagen_Bytes(LogoEmpresa))
			Catch ex As Exception

			End Try

			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("se Convierte el logo"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
			End If
			For i = 0 To DtNominaE.Rows.Count - 1

				'obtiene la información del Documento
				If Crearlog Then
					RegistroLog.EscribirLog(New Exception("obtiene la información del Documento"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
				End If
				'si es ajuste y es happgi se envia a crear campo IntReenvio
				If tipo_doc = 1 And IdAplicativo = 23 Then
					Cl_FuncionesBD.CreaCampo("TblNominaDian", "IntReenvio", "smallint", "", "0", 0, False, False, obj_variables_globales)
				End If
				Dim Documento As DataTable = Cl_FuncionesBD.GetTabla("TblNominaDian", DtNominaE.Rows(i)("Empleado"), DtNominaE.Rows(i)("Documento"), obj_variables_globales)
				'convierte el DataTable al objeto
				Dim DocumentoG As TblNominaDian = Documento.DataTableToList(Of TblNominaDian)().FirstOrDefault()

				If Crearlog Then
					RegistroLog.EscribirLog(New Exception(String.Format("se obtiene la tabla de la nomina liquidad con los datos del trabajador {0}", DtNominaE.Rows(i)("Empleado"))), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
				End If

				LotePeticion += 1

				If tipo_doc = 0 Then

					Dim ObjetoNominaE As ServicioNomina.Nomina = New ServicioNomina.Nomina()

					'Se agrega validación por si es happgi integrador grupo sof
					If Not IsNothing(obj_variables_globales) Then
						ObjetoNominaE.IdentificacionIntegrador = "900802574"
					Else
						ObjetoNominaE.IdentificacionIntegrador = "811021438"
					End If

					ObjetoNominaE.Documento = DocumentoG.StrDocumento
					ObjetoNominaE.Prefijo = "NP" 'string.Empty
					'If (Forma.CboSucursal.TxtClave.EditValue <> "*") Then
					'    ObjetoNominaE.Prefijo = Forma.CboSucursal.TxtClave.EditValue
					'Else
					'    ObjetoNominaE.Prefijo = "NP" 'string.Empty
					'End If
					ObjetoNominaE.VariacionNomina = DtNominaE.Rows(i)("VariacionNomina")
					ObjetoNominaE.NumeroResolucion = IdSetDian
					ObjetoNominaE.DataKey = Ctrl_FacturaE.getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
					ObjetoNominaE.CodigoRegistro = DocumentoG.IdSeguridad.ToString()
					ObjetoNominaE.Moneda = "COP" 'Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoG.StrMoneda, "StrCodigoMonedaIso")
					ObjetoNominaE.FechaGen = LibreriaGlobalHGInet.Funciones.Fecha.GetFecha()
					'Se suma uno por que el listado para la DIAN inicia desde 1 y en el erp desde 0
					ObjetoNominaE.PeriodoNomina = Cl_FuncionesBD.GetEmpresaCampoInteger("IntInTerValo", obj_variables_globales) + 1

					ObjetoNominaE.DevengadosTotal = Decimal.Round(DocumentoG.intValorPagos, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
					ObjetoNominaE.DeduccionesTotal = Decimal.Round(DocumentoG.intValorDeducciones, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
					ObjetoNominaE.ComprobanteTotal = Decimal.Round(DocumentoG.intValorNetos, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					'Se debe sumar lo liquidado de prestaciones a los valores como se muestra en el formulario
					If CHKPrestaciones = True Then
						Dim prestaciones As Decimal = DtNominaE.Rows(i)("Cesantias") + DtNominaE.Rows(i)("Intereses") + DtNominaE.Rows(i)("Vacaciones") + DtNominaE.Rows(i)("Prima")
						ObjetoNominaE.DevengadosTotal += Decimal.Round(prestaciones, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						ObjetoNominaE.ComprobanteTotal = ObjetoNominaE.DevengadosTotal - ObjetoNominaE.DeduccionesTotal
					End If

					ObjetoNominaE.FechasPagos = ObternerFechasPago(obj_variables_globales)

					If Not String.IsNullOrWhiteSpace(logo) Then
						Dim formato As ServicioNomina.Formato = New ServicioNomina.Formato()
						Dim formato_campo As ServicioNomina.FormatoCampo = New ServicioNomina.FormatoCampo()
						Dim CamposPredeterminados As List(Of ServicioNomina.FormatoCampo) = New List(Of ServicioNomina.FormatoCampo)
						formato_campo.Ubicacion = "campo1"
						formato_campo.Valor = logo
						CamposPredeterminados.Add(formato_campo)
						formato.CamposPredeterminados = CamposPredeterminados
						ObjetoNominaE.DocumentoFormato = formato

					End If


					'Se obtiene el Empleador
					Dim Tercero As Object = DatosEmpleador(Empleador, tipo_doc, obj_variables_globales)
					If Tercero.Identificacion <> "" Then
						ObjetoNominaE.DatosEmpleador = Tercero
					Else
						Return False
						Exit Function
					End If

					'se obtiene la tabla de TblEmpleados con los datos del adquiriente
					Dim _trabajador As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleados", DocumentoG.StrEmpleado, 0, obj_variables_globales)
					Trabajador = _trabajador.DataTableToList(Of TblEmpleados)().FirstOrDefault()

					ObjetoNominaE.DatosTrabajador = ObternerDatosTrabajador(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

					If Crearlog Then
						RegistroLog.EscribirLog(New Exception("se llena la informacion del empleado con los datos del trabajador"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If

					ObjetoNominaE.DatosPeriodo = ObternerDatosPeriodo(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

					If Trabajador.IntTipoCuenta = 0 Then
						Trabajador.IntTipoCuenta = 2
					End If

					ObjetoNominaE.DatosPago = New ServicioNomina.Pago
					ObjetoNominaE.DatosPago.Forma = 1
					ObjetoNominaE.DatosPago.Metodo = Trabajador.InTFormaPago
					ObjetoNominaE.DatosPago.TipoCuenta = Cl_Funciones.GetDatosFijosDescripcion(Cl_Funciones.GetDatosFijos("TipoCuenta"), Trabajador.IntTipoCuenta)
					ObjetoNominaE.DatosPago.NumeroCuenta = Trabajador.StrCuentaBancaria

					Try

						Dim banco As DataTable = Cl_FuncionesBD.GetTabla("TblEntidades", Trabajador.StrEntidadF, 0, obj_variables_globales)
						Dim entidad As TblBancos = banco.DataTableToList(Of TblBancos)().FirstOrDefault()

						ObjetoNominaE.DatosPago.Banco = entidad.StrDescripcion

					Catch ex As Exception

					End Try

					ObjetoNominaE.DatosDevengados = ObternerDatosConceptosDevengados(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

					ObjetoNominaE.DatosDeducciones = ObternerDatosConceptosDeduccion(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

					ObjetoNominaE.VersionAplicativo = Cl_Funciones.VersionApl(My.Application.Info, 2)


					ListaNominaE.Add(ObjetoNominaE)

					If Crearlog Then
						RegistroLog.EscribirLog(New Exception("Se agrega a la lista de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If
					Try
						'valida que el paquete por enviar no sea mayor a 100 si lo es hace envio de paquetes por esa cantidad
						If DtNominaE.Rows.Count > CantidadEnvioDoc Then
							If LotePeticion = CantidadEnvioDoc Then
								'Tipo Factura
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								RespuestaDocumento = HGInetFeAPI.Ctl_Nomina.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNominaE)
								ObjetorespuestaDoc = RespuestaDocumento
								ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc)
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								'se inicializa de nuevo la variable y la lista
								LotePeticion = 0
								ListaNominaE = New List(Of ServicioNomina.Nomina)()
							ElseIf i = DtNominaE.Rows.Count - 1 Then
								'Tipo Factura
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								RespuestaDocumento = HGInetFeAPI.Ctl_Nomina.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNominaE)
								ObjetorespuestaDoc = RespuestaDocumento
								ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc, obj_variables_globales)
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
							End If
						ElseIf i = DtNominaE.Rows.Count - 1 Then
							'Tipo Factura
							If Crearlog Then
								RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
							End If
							RespuestaDocumento = HGInetFeAPI.Ctl_Nomina.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaNominaE)
							Try
								If RespuestaDocumento.Count > 0 Then

									If Crearlog Then
										RegistroLog.EscribirLog(New Exception(RespuestaDocumento(0).Error.Mensaje), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
									End If
								Else
									If Crearlog Then
										RegistroLog.EscribirLog(New Exception("No estan llegando regisdtro de respuesta"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
									End If
								End If

							Catch ex As Exception

							End Try

							ObjetorespuestaDoc = RespuestaDocumento
							ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc, obj_variables_globales)
							If Crearlog Then
								RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
							End If
						End If
					Catch ex As Exception

						If RespuestaDocumento.Count = 0 Then

							For Each item As ServicioNomina.Nomina In ListaNominaE

								Dim respuesta As ServicioNomina.DocumentoRespuesta = New ServicioNomina.DocumentoRespuesta
								respuesta.Documento = item.Documento
								respuesta.CodigoRegistro = item.CodigoRegistro
								respuesta.Identificacion = item.DatosTrabajador.Identificacion
								respuesta.IdProceso = 94
								respuesta.IdEstado = 0
								respuesta.Error = New ServicioNomina.Error()
								respuesta.Error.Mensaje = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo"

								RespuestaDocumento.Add(respuesta)

							Next
							If Crearlog Then
								RegistroLog.EscribirLog(New Exception("No se pudo enviar el documento. Proceso envio  " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
							End If
						End If


						ObjetorespuestaDoc = RespuestaDocumento
						If Crearlog Then
							RegistroLog.EscribirLog(New Exception("Se envia para actualizar  " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
						End If
						ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc, obj_variables_globales)
						Throw New ApplicationException(ex.Message)

					End Try


					'RespuestaDocumento = HGInetFeAPI.Ctl_Nomina.Enviar(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), ListaNominaE)
					'ObjetorespuestaDoc = RespuestaDocumento

				Else

					'Aqui todo el proceso del objeto ajuste
					Dim ObjetoAjusteNominaE As ServicioAjusteNomina.NominaAjuste = New ServicioAjusteNomina.NominaAjuste()

					'Se agrega validación por si es happgi integrador grupo sof
					If Not IsNothing(obj_variables_globales) Then
						ObjetoAjusteNominaE.IdentificacionIntegrador = "900802574"
					Else
						ObjetoAjusteNominaE.IdentificacionIntegrador = "811021438"
					End If

					ObjetoAjusteNominaE.NumeroPred = "NP" & DocumentoG.StrDocumento
					ObjetoAjusteNominaE.CUNEPred = DocumentoG.StrNominaECude
					Try
						ObjetoAjusteNominaE.FechaGenPred = DocumentoG.DatFechaEnvio 'DtNominaE.Rows(i)("FechaEnv")
					Catch ex As Exception
						ObjetoAjusteNominaE.FechaGenPred = LibreriaGlobalHGInet.Funciones.Fecha.GetFecha()
					End Try


					ObjetoAjusteNominaE.NumeroResolucion = IdSetDian 'Forma.TxtIdSetDian.EditValue

					ObjetoAjusteNominaE.TipoNota = tipo_doc

					'*****Se debe contar con la forma de saber si se va ajustar una nomina o un ajuste a la nomina
					ObjetoAjusteNominaE.TipoDocPred = 1

					ObjetoAjusteNominaE.DataKey = Ctrl_FacturaE.getSHA512Hash(Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales) & Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales))
					ObjetoAjusteNominaE.CodigoRegistro = DocumentoG.IdSeguridad.ToString()
					ObjetoAjusteNominaE.Moneda = "COP" 'Cl_FuncionesBD.GetTblMonedasCampoString(DocumentoG.StrMoneda, "StrCodigoMonedaIso")
					ObjetoAjusteNominaE.FechaGen = LibreriaGlobalHGInet.Funciones.Fecha.GetFecha()

					'se valida si ya tiene ajuste para, si es asi se envia un numero de prefijo diferente
					If DocumentoG.IntReenvio > 0 Then
						ObjetoAjusteNominaE.Documento = DocumentoG.IntReenvio & DocumentoG.StrDocumento
						ActualizarReenviosDian(DocumentoG.StrEmpleado, DocumentoG.IntContrato, DocumentoG.StrDocumento, DocumentoG.IntReenvio + 1, obj_variables_globales)
					Else
						ObjetoAjusteNominaE.Documento = DocumentoG.StrDocumento
						ActualizarReenviosDian(DocumentoG.StrEmpleado, DocumentoG.IntContrato, DocumentoG.StrDocumento, DocumentoG.IntReenvio + 1, obj_variables_globales)
					End If


					If Not String.IsNullOrWhiteSpace(logo) Then
						Try
							Dim formato As ServicioAjusteNomina.Formato = New ServicioAjusteNomina.Formato()
							Dim formato_campo As ServicioAjusteNomina.FormatoCampo = New ServicioAjusteNomina.FormatoCampo()
							Dim CamposPredeterminados As List(Of ServicioAjusteNomina.FormatoCampo) = New List(Of ServicioAjusteNomina.FormatoCampo)
							formato_campo.Ubicacion = "campo1"
							formato_campo.Valor = logo
							CamposPredeterminados.Add(formato_campo)
							formato.CamposPredeterminados = CamposPredeterminados

							ObjetoAjusteNominaE.DocumentoFormato = formato
						Catch ex As Exception

						End Try
					End If



					'Se obtiene el Empleador
					Dim Tercero As Object = DatosEmpleador(Empleador, tipo_doc, obj_variables_globales)
					If Tercero.Identificacion <> "" Then
						ObjetoAjusteNominaE.DatosEmpleador = Tercero
					Else
						Return False
						Exit Function
					End If

					'se obtiene la tabla de TblEmpleados con los datos del adquiriente
					Dim _trabajador As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleados", DocumentoG.StrEmpleado, 0, obj_variables_globales)
					Trabajador = _trabajador.DataTableToList(Of TblEmpleados)().FirstOrDefault()

					ObjetoAjusteNominaE.DatosTrabajador = ObternerDatosTrabajador(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

					If Crearlog Then
						RegistroLog.EscribirLog(New Exception("se llena la informacion del empleado con los datos del trabajador"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
					End If

					Dim prefijo As String = String.Empty

					If tipo_doc = 1 Then

						'Reemplazar
						prefijo = "R"

						'Se suma uno por que el listado para la DIAN inicia desde 1 y en el erp desde 0
						ObjetoAjusteNominaE.PeriodoNomina = Cl_FuncionesBD.GetEmpresaCampoInteger("IntInTerValo", obj_variables_globales) + 1

						ObjetoAjusteNominaE.DevengadosTotal = Decimal.Round(DocumentoG.intValorPagos, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						ObjetoAjusteNominaE.DeduccionesTotal = Decimal.Round(DocumentoG.intValorDeducciones, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						ObjetoAjusteNominaE.ComprobanteTotal = Decimal.Round(DocumentoG.intValorNetos, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

						If CHKPrestaciones = True Then
							Dim prestaciones As Decimal = DtNominaE.Rows(i)("Cesantias") + DtNominaE.Rows(i)("Intereses") + DtNominaE.Rows(i)("Vacaciones") + DtNominaE.Rows(i)("Prima")
							ObjetoAjusteNominaE.DevengadosTotal += Decimal.Round(prestaciones, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
							ObjetoAjusteNominaE.ComprobanteTotal = ObjetoAjusteNominaE.DevengadosTotal - ObjetoAjusteNominaE.DeduccionesTotal
						End If

						ObjetoAjusteNominaE.FechasPagos = ObternerFechasPago(obj_variables_globales)

						ObjetoAjusteNominaE.DatosPeriodo = ObternerDatosPeriodo(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

						If Trabajador.IntTipoCuenta = 0 Then
							Trabajador.IntTipoCuenta = 2
						End If

						ObjetoAjusteNominaE.DatosPago = New ServicioAjusteNomina.Pago
						ObjetoAjusteNominaE.DatosPago.Forma = 1
						ObjetoAjusteNominaE.DatosPago.Metodo = Trabajador.InTFormaPago
						ObjetoAjusteNominaE.DatosPago.TipoCuenta = Cl_Funciones.GetDatosFijosDescripcion(Cl_Funciones.GetDatosFijos("TipoCuenta"), Trabajador.IntTipoCuenta)

						Try

							Dim banco As DataTable = Cl_FuncionesBD.GetTabla("TblEntidades", Trabajador.StrEntidadF, 0, obj_variables_globales)
							Dim entidad As TblBancos = banco.DataTableToList(Of TblBancos)().FirstOrDefault()

							ObjetoAjusteNominaE.DatosPago.Banco = entidad.StrDescripcion

						Catch ex As Exception

						End Try

						ObjetoAjusteNominaE.DatosDevengados = ObternerDatosConceptosDevengados(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)

						ObjetoAjusteNominaE.DatosDeducciones = ObternerDatosConceptosDeduccion(Trabajador, tipo_doc, DtNominaE.Rows(i)("Contrato"), obj_variables_globales)


					Else
						'Eliminar
						prefijo = "E"

					End If

					ObjetoAjusteNominaE.Prefijo = prefijo + "NP"
					'If (Forma.CboSucursal.TxtClave.EditValue <> "*" )
					'	ObjetoAjusteNominaE.Prefijo = prefijo + Forma.CboSucursal.TxtClave.EditValue
					'Else
					'	ObjetoAjusteNominaE.Prefijo = prefijo + "NP"'string.Empty
					'End If

					ObjetoAjusteNominaE.VersionAplicativo = Cl_Funciones.VersionApl(My.Application.Info, 2)


					ListaAjusteNominaE.Add(ObjetoAjusteNominaE)

					Try
						'valida que el paquete por enviar no sea mayor a 100 si lo es hace envio de paquetes por esa cantidad
						If DtNominaE.Rows.Count > CantidadEnvioDoc Then
							If LotePeticion = CantidadEnvioDoc Then
								'Tipo Factura
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								RespuestaDocumentoAjus = Ctl_AjusteNomina.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaAjusteNominaE)
								ObjetorespuestaDoc = RespuestaDocumentoAjus
								ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc)
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								'se inicializa de nuevo la variable y la lista
								LotePeticion = 0
								ListaAjusteNominaE = New List(Of ServicioAjusteNomina.NominaAjuste)()
							ElseIf i = DtNominaE.Rows.Count - 1 Then
								'Tipo Factura
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
								RespuestaDocumentoAjus = Ctl_AjusteNomina.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaAjusteNominaE)
								ObjetorespuestaDoc = RespuestaDocumentoAjus
								ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc)
								If Crearlog Then
									RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
								End If
							End If
						ElseIf i = DtNominaE.Rows.Count - 1 Then
							'Tipo Factura
							If Crearlog Then
								RegistroLog.EscribirLog(New Exception(String.Format("Se inicia proceso de envio Ruta:{0}", StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
							End If
							RespuestaDocumentoAjus = Ctl_AjusteNomina.Enviar(StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE", obj_variables_globales), Cl_FuncionesBD.GetEmpresaCampoString("StrNit", obj_variables_globales), ListaAjusteNominaE)
							ObjetorespuestaDoc = RespuestaDocumentoAjus
							ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc, obj_variables_globales)
							If Crearlog Then
								RegistroLog.EscribirLog(New Exception("Termina proceso de envio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
							End If
						End If
					Catch ex As Exception

						'If RespuestaDocumentoAjus.Count = 0 Then

						'    For Each item As ServicioAjusteNomina.NominaAjuste In ListaAjusteNominaE

						'        Dim respuesta As ServicioAjusteNomina.DocumentoRespuesta = New ServicioAjusteNomina.DocumentoRespuesta
						'        respuesta.Documento = item.Documento
						'        respuesta.CodigoRegistro = item.CodigoRegistro
						'        respuesta.Identificacion = item.DatosTrabajador.Identificacion
						'        respuesta.IdProceso = 94
						'        respuesta.IdEstado = 0
						'        respuesta.Error = New ServicioAjusteNomina.Error()
						'        respuesta.Error.Mensaje = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo"

						'        RespuestaDocumentoAjus.Add(respuesta)

						'    Next
						If Crearlog Then
							RegistroLog.EscribirLog(New Exception("No se pudo enviar el documento. Proceso envio  " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
						End If
						'End If

						'ObjetorespuestaDoc = RespuestaDocumentoAjus
						' ActualizarNominaDian(ObjetorespuestaDoc, tipo_doc)
						Throw New ApplicationException(ex.Message)

					End Try



				End If


			Next

			Return True

			'System.Threading.Thread.Sleep(9000)
		Catch ex As Exception
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("error en proceso de envio. Proceso Envio " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
			End If

			'Cl_FuncionesForms.MensajeCritico(ex.Message)
			'Return False
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Function


	Public Shared Function ObternerFechasPago(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As List(Of Date)

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim mes As Integer = Cl_VariablesGlobalesNomina.gIntMes
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
			mes = obj_variables_globales.gIntMes
		End If

		'documento Anexo Técnico Documento Soporte de Pago de Nómina Electrónica – Versión 1.0 en la sección 5.5.1
		'Listado -	ERP
		'1 	Semanal - 0
		'2	Decenal - 1
		'3	Catorcenal - 2
		'4	Quincenal - 3
		'5	Mensual - 4
		'6	Otro
		Dim lista_pagos As List(Of Date) = New List(Of Date)

		Dim FechaFin As Date = New Date
		Dim i As Integer = 0


		'obtiene la información del intervalo que tiene la empresa
		Dim dato As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntInTerValo", obj_variables_globales)

		Select Case dato
			Case 0, 1

				For i = (mes * 3) - 2 To mes * 3
					FechaFin = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, i, "DatFechaFinal", obj_variables_globales)
					lista_pagos.Add(FechaFin)
				Next

			Case 3, 2

				For i = (mes * 2) - 1 To mes * 2
					FechaFin = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, i, "DatFechaFinal", obj_variables_globales)
					lista_pagos.Add(FechaFin)
				Next

			Case 4

				FechaFin = Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, mes, "DatFechaFinal", obj_variables_globales)
				lista_pagos.Add(FechaFin)

		End Select

		Return lista_pagos

	End Function

#Region "Datos Empleador"

	Public Shared Function ObternerDatosTblTerceros(ByVal PTercero As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As TblTerceros

		'obtiene la información del Tercero
		Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", PTercero, 0, obj_variables_globales)
		Dim TerceroG As TblTerceros = Nothing
		If TTercero.Rows.Count > 0 Then
			'convierte el DataTable al objeto
			TerceroG = TTercero.DataTableToList(Of TblTerceros)().FirstOrDefault()
			Return TerceroG
		Else
			'Cl_FuncionesForms.MensajeCriticoOk("El tercero " & PTercero & " No se encuentra creado en el sistema")
			Throw New ApplicationException("El tercero " & PTercero & " No se encuentra creado en el sistema")
			Return TerceroG
		End If
	End Function




	''' <summary>
	''' Obtiene los datos del empleador para el envio de la nomina
	''' </summary>
	''' <param name="TerceroG">TblTerceros</param>
	''' <param name="TipoDoc">Tipo Documento: 1-Nomina, 2-Ajuste</param>
	''' <returns>Objeto dinamico con la informacion del tercero empleador</returns>
	''' <remarks></remarks>
	Public Shared Function DatosEmpleador(ByVal TerceroG As TblTerceros, ByVal TipoDoc As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object

		Dim Tercero As Object
		'Dim Tercero As ServicioNomina.Empleador = New ServicioNomina.Empleador()

		If TipoDoc = 0 Then
			Tercero = New ServicioNomina.Empleador()
		Else
			Tercero = New ServicioAjusteNomina.Empleador()
		End If


		Try
			If (TerceroG.StrTipoId = "CC" Or TerceroG.StrTipoId = "NI") Then
				'valida que la identificacion no contenga caracteres especiales
				If (LibreriaGlobalHGInet.Formato.Texto.ValidarExpresion(7, TerceroG.StrIdTercero) = False) Then
					'Cl_FuncionesForms.MensajeCritico(String.Format("La identificación {0} no esta bien formado", TerceroG.StrIdTercero))
					'Tercero.Identificacion = String.Empty
					'Return Tercero
					Throw New ApplicationException(String.Format("La identificación {0} no esta bien formado", TerceroG.StrIdTercero))
				End If

				'valida que no contenga 0 al inicio
				If (LibreriaGlobalHGInet.Formato.Texto.ValidarExpresion(6, TerceroG.StrIdTercero) = False) Then
					'Cl_FuncionesForms.MensajeCritico(String.Format("La identificacion {0} no esta bien formado", TerceroG.StrIdTercero))
					'Tercero.Identificacion = String.Empty
					'Return Tercero
					Throw New ApplicationException(String.Format("La identificacion {0} no esta bien formado", TerceroG.StrIdTercero))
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


			Tercero.DV = TerceroG.IntDv
			Tercero.TipoDocumento = Cl_FuncionesBD.GetTipoDoc(TerceroG.StrTipoId)


			'obtiene la información de la cuidad
			Dim Ciudad As DataTable = Cl_FuncionesBD.GetTabla("TblCiudades", TerceroG.StrCiudad, 0, obj_variables_globales)
			'convierte el DataTable al objeto
			Dim CiudadG As TblCiudades = Ciudad.DataTableToList(Of TblCiudades)().FirstOrDefault()

			If (CiudadG.StrCodigoPaisIso.Equals("CO")) Then
				Tercero.DepartamentoEstado = CiudadG.StrDepartamento
				Tercero.DepartamentoNombre = Cl_FuncionesBD.GetCampoTablaString("Tbldepartamento", "strDescripcion", " where stridCodigo = " & CiudadG.StrDepartamento, obj_variables_globales)
				Tercero.MunicipioCiudad = CiudadG.StrDivipola
				Tercero.CiudadNombre = Cl_FuncionesBD.GetCampoTablaString("TblDivipola", "strDescripcion", " where stridCodigo = " & CiudadG.StrDivipola, obj_variables_globales)
			Else
				Tercero.DepartamentoEstado = String.Empty
				Tercero.DepartamentoNombre = String.Empty
				Tercero.MunicipioCiudad = String.Empty
				Tercero.CiudadNombre = CiudadG.StrDescripcion
			End If

			Tercero.Direccion = TerceroG.StrDireccion
			Tercero.Telefono = TerceroG.StrTelefono
			Tercero.Email = TerceroG.StrMailFE
			Tercero.PaginaWeb = TerceroG.StrWeb
			Tercero.Pais = CiudadG.StrCodigoPaisIso
			Tercero.RazonSocial = TerceroG.StrNombre
			Tercero.PrimerApellido = TerceroG.StrApellido1
			Tercero.SegundoApellido = TerceroG.StrApellido2
			Tercero.PrimerNombre = TerceroG.StrNombre1
			Tercero.OtrosNombres = TerceroG.StrNombre2

		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Información del tercero {0} presenta inconsistencia. {1}", TerceroG.StrIdTercero, ex.Message)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
			End If

			Throw New ApplicationException(mensaje_error, ex.InnerException)

		End Try

		Return Tercero

	End Function
#End Region

	''' <summary>
	''' Obtiene los datos del empleador para el envio de la nomina
	''' </summary>
	''' <param name="empleadobd">TblEmpleados</param>
	''' <param name="TipoDoc">Tipo Documento: 0-Nomina, 1-Ajuste</param>
	''' <returns>Objeto dinamico con la informacion del tercero empleador</returns>
	''' <remarks></remarks>
	Public Shared Function ObternerDatosTrabajador(ByVal empleadobd As TblEmpleados, ByVal TipoDoc As Integer, ByVal contrato_actual As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object

		Dim Empleado As Object
		'Dim Empleado As ServicioNomina.Trabajador = New ServicioNomina.Trabajador()

		If TipoDoc = 0 Then
			Empleado = New ServicioNomina.Trabajador()
		Else
			Empleado = New ServicioAjusteNomina.Trabajador()
		End If


		Try

			If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt", obj_variables_globales) = 1 Then
				Empleado.Identificacion = empleadobd.StrIdentificacion
			Else
				Empleado.Identificacion = empleadobd.StrIdEmpleado
			End If

			Empleado.TipoDocumento = Cl_FuncionesBD.GetTipoDoc(empleadobd.StrTipoId)
			Empleado.PrimerApellido = empleadobd.StrPApellido
			Empleado.SegundoApellido = empleadobd.StrSApellido
			Empleado.PrimerNombre = empleadobd.StrPNombre
			Empleado.OtrosNombres = empleadobd.StrSNombre
			Empleado.Telefono = String.Format("{0} - {1}", empleadobd.StrTelefono1, empleadobd.StrCelular)
			Empleado.Email = empleadobd.StrMail

			'obtiene la información de la cuidad
			Dim Ciudad As DataTable = Cl_FuncionesBD.GetTabla("TblCiudades", empleadobd.StrCiudadLab, 0, obj_variables_globales)
			'convierte el DataTable al objeto
			Dim CiudadG As TblCiudades = Ciudad.DataTableToList(Of TblCiudades)().FirstOrDefault()

			If (CiudadG.StrCodigoPaisIso.Equals("CO")) Then
				Empleado.LugarTrabajoDepartamentoEstado = CiudadG.StrDepartamento
				Empleado.DepartamentoNombre = Cl_FuncionesBD.GetCampoTablaString("Tbldepartamento", "strDescripcion", " where stridCodigo = " & CiudadG.StrDepartamento, obj_variables_globales)
				Empleado.LugarTrabajoMunicipioCiudad = CiudadG.StrDivipola
				Empleado.CiudadNombre = Cl_FuncionesBD.GetCampoTablaString("TblDivipola", "strDescripcion", " where stridCodigo = " & CiudadG.StrDivipola)
			Else
				Empleado.LugarTrabajoDepartamentoEstado = String.Empty
				Empleado.DepartamentoNombre = String.Empty
				Empleado.LugarTrabajoMunicipioCiudad = String.Empty
				Empleado.CiudadNombre = CiudadG.StrDescripcion
			End If

			Empleado.LugarTrabajoDireccion = empleadobd.StrDireccion
			Empleado.LugarTrabajoPais = CiudadG.StrCodigoPaisIso

			'obtiene el contrato actual del empleado
			Dim contrato As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleadosContratos", empleadobd.StrIdEmpleado, contrato_actual, obj_variables_globales)
			Dim contratoG As TblEmpleadosContratos = Nothing
			If contrato.Rows.Count > 0 Then
				'convierte el DataTable al objeto
				contratoG = contrato.DataTableToList(Of TblEmpleadosContratos)().FirstOrDefault()
			Else
				Cl_FuncionesForms.MensajeCriticoOk("El empleado " & empleadobd.StrIdEmpleado & " No tiene un contrato creado en el sistema")
				Throw New ApplicationException("")
			End If

			Empleado.TipoTrabajador = contratoG.StrTipoCotizante

			If empleadobd.IntSubTipoCotizante = 1 Then
				Empleado.SubTipoTrabajador = "01"
			Else
				Empleado.SubTipoTrabajador = "00"
			End If


			If contratoG.IntTipoContrato = 4 Then
				Cl_FuncionesForms.MensajeCriticoOk("El empleado " & empleadobd.StrIdEmpleado & " tiene un tipo de Contrato no soportado por la DIAN")
				Throw New ApplicationException("")
			End If

			Select Case contratoG.IntTipoContrato
				Case 1
					Empleado.TipoContrato = 2
				Case 2
					Empleado.TipoContrato = 1
				Case 3
					Empleado.TipoContrato = 3
				Case 5
					Empleado.TipoContrato = 4
				Case 6
					Empleado.TipoContrato = 5
			End Select

			If empleadobd.IntRiesgoAFP = 1 Then
				Empleado.AltoRiesgoPension = True
			End If

			If empleadobd.IntSalarioIntegral = 1 Then
				Empleado.SalarioIntegral = True
			End If

			Empleado.Sueldo = Decimal.Round(contratoG.IntSalarioActual, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)


		Catch ex As Exception
			Dim mensaje_error As String = String.Format("Información del empleado {0} presenta inconsistencia. {1}", empleadobd.StrIdEmpleado, ex.Message)

			If ex.InnerException IsNot Nothing Then
				mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
			End If

			Throw New ApplicationException(mensaje_error, ex.InnerException)

		End Try

		Return Empleado

	End Function

	Public Shared Function ObternerDatosPeriodo(ByVal empleadobd As TblEmpleados, ByVal TipoDoc As Integer, ByVal contrato_generado As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If

		'Dim Periodo As ServicioNomina.Periodo = New ServicioNomina.Periodo()
		Dim Periodo As New Object

		If TipoDoc = 0 Then
			Periodo = New ServicioNomina.Periodo()
		ElseIf TipoDoc = 1 Then
			Periodo = New ServicioAjusteNomina.Periodo()
		End If

		'obtiene el contrato actual del empleado
		Dim contrato As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleadosContratos", empleadobd.StrIdEmpleado, contrato_generado, obj_variables_globales)
		Dim contratoG As TblEmpleadosContratos = Nothing
		If contrato.Rows.Count > 0 Then
			'convierte el DataTable al objeto
			contratoG = contrato.DataTableToList(Of TblEmpleadosContratos)().FirstOrDefault()
		Else
			'Cl_FuncionesForms.MensajeCriticoOk("El empleado " & empleadobd.StrIdEmpleado & " No tiene un contrato creado en el sistema")
			Throw New ApplicationException("El empleado " & empleadobd.StrIdEmpleado & " No tiene un contrato creado en el sistema")
		End If

		Periodo.FechaIngreso = contratoG.datFecIngreso
		If contratoG.DatFecRetiro IsNot Nothing Then
			Periodo.FechaRetiro = contratoG.DatFecRetiro
		End If
		Periodo.FechaLiquidacionInicio = New DateTime(AgnoActual, MesActual, 1) 'Cl_FuncionesBD.GetCalendarioAdmCampoDate(AgnoActual, MesActual, "DatFechaInicial")
		Periodo.FechaLiquidacionFin = New DateTime(AgnoActual, MesActual, 1).AddMonths(1).AddDays(-1) 'Cl_FuncionesBD.GetCalendarioNomCampoDate(AgnoActual, MesActual, "DatFechaFinal")
		Periodo.TiempoLaborado = contratoG.IntdiasLaborados



		Return Periodo

	End Function

	Public Shared Function ObternerDatosConceptosDevengados(ByVal empleadobd As TblEmpleados, ByVal TipoDoc As Integer, ByVal contratoG As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object

		Dim dt As DataTable = New DataTable()
		Dim SqlNominaE As Cl_EjecutarSQL = New Cl_EjecutarSQL(obj_variables_globales)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim Prestaciones As Boolean = False
		If Not IsNothing(obj_variables_globales) Then
			'SqlNominaE = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
		Else
			Prestaciones = Forma.ChkPrestaciones.Checked
		End If


		Dim Devengado As New Object
		'Dim Devengado As ServicioNomina.Devengados = New ServicioNomina.Devengados()
		Dim i As Integer = 0

		If TipoDoc = 0 Then
			Devengado = New ServicioNomina.Devengados()
		ElseIf TipoDoc = 1 Then
			Devengado = New ServicioAjusteNomina.Devengados()
		End If


		'obtiene el contrato actual del empleado
		'Dim contrato As DataTable = Cl_FuncionesBD.GetTabla("TblEmpleadosContratos", empleadobd.StrIdEmpleado, empleadobd.IntContratoActual)
		'Dim contratoG As TblEmpleadosContratos = Nothing
		'If contrato.Rows.Count > 0 Then
		'    'convierte el DataTable al objeto
		'    contratoG = contrato.DataTableToList(Of TblEmpleadosContratos)().FirstOrDefault()
		'Else
		'    Cl_FuncionesForms.MensajeCriticoOk("El empleado " & empleadobd.StrIdEmpleado & " No tiene un contrato creado en el sistema")
		'    Throw New ApplicationException("")
		'End If

		'Obtengo los conceptos liquidados en el mes al empleado
		dt = ObternerConceptosLiquidados(empleadobd.StrIdEmpleado, 1, contratoG, obj_variables_globales)

		For i = 0 To dt.Rows.Count - 1

			Try

				Select Case dt.Rows(i)("CodDian")

					Case "Anticipo"
						Dim anticipo As Decimal = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Anticipos Is Nothing Then
							Devengado.Anticipos = New List(Of Decimal)
						End If
						Devengado.Anticipos.Add(anticipo)

					Case "ApoyoSost"
						Devengado.ApoyoSostenimiento += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Devengado.DiasTrabajados += dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia

					Case "AuxilioNS"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Auxilios Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Auxilios = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.Auxilios = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.Auxilios = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.Auxilios.Add(aux)

					Case "AuxilioS"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Auxilios Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Auxilios = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.Auxilios = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.Auxilios = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.Auxilios.Add(aux)

					Case "AuxilioTransporte"
						Dim transporte As New Object
						If TipoDoc = 0 Then
							transporte = New ServicioNomina.Transporte()
						ElseIf TipoDoc = 1 Then
							transporte = New ServicioAjusteNomina.Transporte()
						End If
						'Dim transporte As ServicioNomina.Transporte = New ServicioNomina.Transporte
						transporte.AuxilioTransporte = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosTransporte Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosTransporte = New List(Of ServicioNomina.Transporte)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosTransporte = New List(Of ServicioAjusteNomina.Transporte)
							End If
							'Devengado.DatosTransporte = New List(Of ServicioNomina.Transporte)
						End If
						Devengado.DatosTransporte.Add(transporte)

					Case "Basico"
						Dim sueldo As Decimal = dt.Rows(i)("Valor")
						Devengado.SueldoTrabajado += Decimal.Round(sueldo, Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Devengado.DiasTrabajados += dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia

					Case "BonificacionNS"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Bonificaciones Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Bonificaciones = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.Bonificaciones = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.Bonificaciones = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.Bonificaciones.Add(aux)

					Case "BonificacionS"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Bonificaciones Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Bonificaciones = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.Bonificaciones = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.Bonificaciones = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.Bonificaciones.Add(aux)

					Case "BonifRetiro"
						Devengado.BonifRetiro += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Cesantias"
						If Devengado.PagoCesantias Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.PagoCesantias = New ServicioNomina.Cesantias()
							ElseIf TipoDoc = 1 Then
								Devengado.PagoCesantias = New ServicioAjusteNomina.Cesantias()
							End If
							'Devengado.PagoCesantias = New ServicioNomina.Cesantias
						End If
						Devengado.PagoCesantias.Pago += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Comision"
						Dim comision As Decimal = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Comisiones Is Nothing Then
							Devengado.Comisiones = New List(Of Decimal)
						End If
						Devengado.Comisiones.Add(comision)

					Case "CompensacionE"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Compensaciones Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Compensaciones = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.Compensaciones = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.Compensaciones = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.Compensaciones.Add(aux)

					Case "CompensacionO"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Compensaciones Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Compensaciones = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.Compensaciones = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.Compensaciones = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.Compensaciones.Add(aux)

					Case "ConceptoNS"
						Dim aux As New Object
						Dim otro As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
							otro = New ServicioNomina.OtroConcepto()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
							otro = New ServicioAjusteNomina.OtroConcepto()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						'Dim otro As ServicioNomina.OtroConcepto = New ServicioNomina.OtroConcepto
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.OtrosConceptos Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
							ElseIf TipoDoc = 1 Then
								Devengado.OtrosConceptos = New List(Of ServicioAjusteNomina.OtroConcepto)
							End If
							'Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
						End If
						otro.PagoConcepto = aux
						otro.DescripcionConcepto = dt.Rows(i)("Descripcion")
						Devengado.OtrosConceptos.Add(otro)

					Case "ConceptoS"
						Dim aux As New Object
						Dim otro As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
							otro = New ServicioNomina.OtroConcepto()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
							otro = New ServicioAjusteNomina.OtroConcepto()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						'Dim otro As ServicioNomina.OtroConcepto = New ServicioNomina.OtroConcepto
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.OtrosConceptos Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
							ElseIf TipoDoc = 1 Then
								Devengado.OtrosConceptos = New List(Of ServicioAjusteNomina.OtroConcepto)
							End If
							'Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
						End If
						otro.PagoConcepto = aux
						otro.DescripcionConcepto = dt.Rows(i)("Descripcion")
						Devengado.OtrosConceptos.Add(otro)

					Case "Dotacion"
						Devengado.Dotacion += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "HED"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 1
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HEDDF"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 4
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HEN"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 2
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HENDF"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 6
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HRDDF"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 5
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HRN"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 3
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HRNDF"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.Hora()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.Hora()
						End If
						'Dim aux As ServicioNomina.Hora = New ServicioNomina.Hora
						aux.TipoHora = 7
						aux.CodigoConcepto = dt.Rows(i)("CodDian")
						aux.Cantidad = dt.Rows(i)("Cantidad")
						aux.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						aux.Valor = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosHoras Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosHoras = New List(Of ServicioAjusteNomina.Hora)
							End If
							'Devengado.DatosHoras = New List(Of ServicioNomina.Hora)
						End If
						Devengado.DatosHoras.Add(aux)

					Case "HuelgaLegal"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						If Devengado.HuelgaLegal Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.HuelgaLegal = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.HuelgaLegal = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.HuelgaLegal = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.HuelgaLegal.Add(aux)

					Case "IncapacidadC"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 1
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Incapacidades Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Incapacidades = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Incapacidades = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Incapacidades = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Incapacidades.Add(aux)

					Case "IncapacidadL"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 3
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Incapacidades Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Incapacidades = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Incapacidades = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Incapacidades = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Incapacidades.Add(aux)

					Case "IncapacidadP"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 2
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Incapacidades Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Incapacidades = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Incapacidades = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Incapacidades = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Incapacidades.Add(aux)

					Case "Indemnizacion"
						Devengado.Indemnizacion += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "LicenciaMP"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 1
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Licencias Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Licencias = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Licencias = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Licencias = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Licencias.Add(aux)

					Case "LicenciaNR"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 3
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Licencias Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Licencias = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Licencias = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Licencias = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Licencias.Add(aux)

					Case "LicenciaR"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 2
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Licencias Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Licencias = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Licencias = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Licencias = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Licencias.Add(aux)

					Case "PagoAlimentacionNS"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.BonoAlimentacion Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.BonoAlimentacion = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.BonoAlimentacion = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.BonoAlimentacion = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.BonoAlimentacion.Add(aux)

					Case "PagoAlimentacionS"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.BonoAlimentacion Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.BonoAlimentacion = New List(Of ServicioNomina.NovedadSalNoSal)
							ElseIf TipoDoc = 1 Then
								Devengado.BonoAlimentacion = New List(Of ServicioAjusteNomina.NovedadSalNoSal)
							End If
							'Devengado.BonoAlimentacion = New List(Of ServicioNomina.NovedadSalNoSal)
						End If
						Devengado.BonoAlimentacion.Add(aux)

					Case "PagoIntereses"
						If Devengado.PagoCesantias Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.PagoCesantias = New ServicioNomina.Cesantias()
							ElseIf TipoDoc = 1 Then
								Devengado.PagoCesantias = New ServicioAjusteNomina.Cesantias()
							End If
							'Devengado.PagoCesantias = New ServicioNomina.Cesantias
						End If
						Devengado.PagoCesantias.PagoIntereses += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Devengado.PagoCesantias.Porcentaje = 12.0

					Case "PagoNS"
						Dim aux As New Object
						Dim otro As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
							otro = New ServicioNomina.OtroConcepto()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
							otro = New ServicioAjusteNomina.OtroConcepto()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						'Dim otro As ServicioNomina.OtroConcepto = New ServicioNomina.OtroConcepto
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.OtrosConceptos Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
							ElseIf TipoDoc = 1 Then
								Devengado.OtrosConceptos = New List(Of ServicioAjusteNomina.OtroConcepto)
							End If
							'Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
						End If
						otro.PagoConcepto = aux
						otro.DescripcionConcepto = dt.Rows(i)("Descripcion")
						Devengado.OtrosConceptos.Add(otro)

					Case "PagoS"
						Dim aux As New Object
						Dim otro As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
							otro = New ServicioNomina.OtroConcepto()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
							otro = New ServicioAjusteNomina.OtroConcepto()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						'Dim otro As ServicioNomina.OtroConcepto = New ServicioNomina.OtroConcepto
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.OtrosConceptos Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
							ElseIf TipoDoc = 1 Then
								Devengado.OtrosConceptos = New List(Of ServicioAjusteNomina.OtroConcepto)
							End If
							'Devengado.OtrosConceptos = New List(Of ServicioNomina.OtroConcepto)
						End If
						otro.PagoConcepto = aux
						otro.DescripcionConcepto = dt.Rows(i)("Descripcion")
						Devengado.OtrosConceptos.Add(otro)

					Case "PagoTercero"
						Dim pagotercero As Decimal = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.PagosTerceros Is Nothing Then
							Devengado.PagosTerceros = New List(Of Decimal)
						End If
						Devengado.PagosTerceros.Add(pagotercero)

					Case "Prima"
						Dim aux As New Object
						Dim prima As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
							prima = New ServicioNomina.Prima()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
							prima = New ServicioAjusteNomina.Prima()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						'Dim prima As ServicioNomina.Prima = New ServicioNomina.Prima
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.PagoPrima Is Nothing Then
							prima.Pago = aux
							prima.Cantidad += dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
							Devengado.PagoPrima = prima
						Else
							Devengado.PagoPrima.Pago.Pago += aux.Pago
						End If

					Case "PrimaNS"
						Dim aux As New Object
						Dim prima As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadSalNoSal()
							prima = New ServicioNomina.Prima()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadSalNoSal()
							prima = New ServicioAjusteNomina.Prima()
						End If
						'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
						'Dim prima As ServicioNomina.Prima = New ServicioNomina.Prima
						aux.PagoNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.PagoPrima Is Nothing Then
							prima.Pago = aux
							prima.Cantidad += dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
							Devengado.PagoPrima = prima
						Else
							Devengado.PagoPrima.Pago.PagoNS += aux.PagoNS
						End If

					Case "Reintegro"
						Devengado.Reintegro += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Teletrabajo"
						Devengado.Teletrabajo += Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "VacacionesCompensadas"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 2
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Vacaciones Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Vacaciones = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Vacaciones = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Vacaciones = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Vacaciones.Add(aux)

					Case "VacacionesComunes"
						Dim aux As New Object
						If TipoDoc = 0 Then
							aux = New ServicioNomina.NovedadGeneral()
						ElseIf TipoDoc = 1 Then
							aux = New ServicioAjusteNomina.NovedadGeneral()
						End If
						'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
						aux.Tipo = 1
						aux.Cantidad = dt.Rows(i)("Cantidad") / empleadobd.IntHorasDia
						aux.Pago = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.Vacaciones Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.Vacaciones = New List(Of ServicioNomina.NovedadGeneral)
							ElseIf TipoDoc = 1 Then
								Devengado.Vacaciones = New List(Of ServicioAjusteNomina.NovedadGeneral)
							End If
							'Devengado.Vacaciones = New List(Of ServicioNomina.NovedadGeneral)
						End If
						Devengado.Vacaciones.Add(aux)

					Case "ViaticoManuAlojNS"
						Dim transporte As New Object
						If TipoDoc = 0 Then
							transporte = New ServicioNomina.Transporte()
						ElseIf TipoDoc = 1 Then
							transporte = New ServicioAjusteNomina.Transporte()
						End If
						'Dim transporte As ServicioNomina.Transporte = New ServicioNomina.Transporte
						transporte.ViaticoManuAlojNS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosTransporte Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosTransporte = New List(Of ServicioNomina.Transporte)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosTransporte = New List(Of ServicioAjusteNomina.Transporte)
							End If
							'Devengado.DatosTransporte = New List(Of ServicioNomina.Transporte)
						End If
						Devengado.DatosTransporte.Add(transporte)

					Case "ViaticoManuAlojS"
						Dim transporte As New Object
						If TipoDoc = 0 Then
							transporte = New ServicioNomina.Transporte()
						ElseIf TipoDoc = 1 Then
							transporte = New ServicioAjusteNomina.Transporte()
						End If
						'Dim transporte As ServicioNomina.Transporte = New ServicioNomina.Transporte
						transporte.ViaticoManuAlojS = Decimal.Round(dt.Rows(i)("Valor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Devengado.DatosTransporte Is Nothing Then
							If TipoDoc = 0 Then
								Devengado.DatosTransporte = New List(Of ServicioNomina.Transporte)
							ElseIf TipoDoc = 1 Then
								Devengado.DatosTransporte = New List(Of ServicioAjusteNomina.Transporte)
							End If
							'Devengado.DatosTransporte = New List(Of ServicioNomina.Transporte)
						End If
						Devengado.DatosTransporte.Add(transporte)

					Case Else
						'Cl_FuncionesForms.MensajeCriticoOk("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
						Throw New ApplicationException("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
				End Select

			Catch ex As Exception
				'Cl_FuncionesForms.MensajeCriticoOk("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
				Throw New ApplicationException("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
			End Try

		Next

		'Se llena la informacion de las prestaciones liquidadas
		If Prestaciones = True Then

			Dim dt_prestaciones As DataTable = New DataTable()
			Dim strsql As String
			Dim SqlPresta As Cl_EjecutarSQL = New Cl_EjecutarSQL()


			strsql = "select StrEmpleado, IntCesantiasValor, IntCesantiasIntereses, IntVacacionesValor, IntVacacionesDias, IntPrimaValor, IntPrimaDias" & vbCrLf
			strsql += "From TblPrestacionesNominaE P" & vbCrLf
			strsql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			strsql += "And IntAno = " & AgnoActual & vbCrLf
			strsql += "AND IntMes = " & Cl_VariablesGlobalesNomina.gIntMes & vbCrLf
			If Not IsNothing(empleadobd) Then
				strsql += "AND StrEmpleado ='" & empleadobd.StrIdEmpleado & "'" & vbCrLf
			End If

			dt_prestaciones = SqlPresta.SelectSqlDataSet(strsql, "TB1").Tables("TB1")

			For i = 0 To dt_prestaciones.Rows.Count - 1

				'Prima
				If dt_prestaciones.Rows(i)("IntPrimaValor") > 0 Then
					Dim aux As New Object
					Dim prima As New Object
					If TipoDoc = 0 Then
						aux = New ServicioNomina.NovedadSalNoSal()
						prima = New ServicioNomina.Prima()
					ElseIf TipoDoc = 1 Then
						aux = New ServicioAjusteNomina.NovedadSalNoSal()
						prima = New ServicioAjusteNomina.Prima()
					End If
					'Dim aux As ServicioNomina.NovedadSalNoSal = New ServicioNomina.NovedadSalNoSal
					'Dim prima As ServicioNomina.Prima = New ServicioNomina.Prima
					aux.Pago = Decimal.Round(dt_prestaciones.Rows(i)("IntPrimaValor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
					If Devengado.PagoPrima Is Nothing Then
						prima.Pago = aux
						prima.Cantidad += dt_prestaciones.Rows(i)("IntPrimaDias")
						Devengado.PagoPrima = prima
					Else
						'Mensaje que ya tiene liquidado pago
						Devengado.PagoPrima.Pago.Pago += aux.Pago
						Devengado.PagoPrima.Cantidad += dt_prestaciones.Rows(i)("IntPrimaDias")
					End If
				End If

				'Cesantias
				If dt_prestaciones.Rows(i)("IntCesantiasValor") > 0 Then

					If Devengado.PagoCesantias Is Nothing Then
						If TipoDoc = 0 Then
							Devengado.PagoCesantias = New ServicioNomina.Cesantias()
						ElseIf TipoDoc = 1 Then
							Devengado.PagoCesantias = New ServicioAjusteNomina.Cesantias()
						End If
						'Devengado.PagoCesantias = New ServicioNomina.Cesantias
					Else
						'Mensaje que ya tiene liquidado pago
					End If

					Devengado.PagoCesantias.Pago += Decimal.Round(dt_prestaciones.Rows(i)("IntCesantiasValor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
					Devengado.PagoCesantias.PagoIntereses += Decimal.Round(dt_prestaciones.Rows(i)("IntCesantiasIntereses"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
					Devengado.PagoCesantias.Porcentaje = 12.0
				End If

				'Vacaciones
				If dt_prestaciones.Rows(i)("IntVacacionesValor") > 0 Then

					Dim aux As New Object
					If TipoDoc = 0 Then
						aux = New ServicioNomina.NovedadGeneral()
					ElseIf TipoDoc = 1 Then
						aux = New ServicioAjusteNomina.NovedadGeneral()
					End If
					'Dim aux As ServicioNomina.NovedadGeneral = New ServicioNomina.NovedadGeneral
					Dim tipo_vacaciones As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntVacNominaE", obj_variables_globales)

					If tipo_vacaciones = 0 Then
						aux.Tipo = 1
					Else
						aux.Tipo = 2
					End If

					aux.Cantidad = dt_prestaciones.Rows(i)("IntVacacionesDias") '/ empleadobd.IntHorasDia
					aux.Pago = Decimal.Round(dt_prestaciones.Rows(i)("IntVacacionesValor"), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
					If Devengado.Vacaciones Is Nothing Then
						If TipoDoc = 0 Then
							Devengado.Vacaciones = New List(Of ServicioNomina.NovedadGeneral)
						ElseIf TipoDoc = 1 Then
							Devengado.Vacaciones = New List(Of ServicioAjusteNomina.NovedadGeneral)
						End If
						'Devengado.Vacaciones = New List(Of ServicioNomina.NovedadGeneral)
					Else
						'Mensaje que ya tiene liquidado pago
					End If
					Devengado.Vacaciones.Add(aux)

				End If
			Next

		End If

		Return Devengado

	End Function

	''' <summary>
	''' Metodo para obtener los conceptos liquidados por empleado y por tipo para enviar a la DIAN
	''' </summary>
	''' <param name="empleado">identificacion del empleado</param>
	''' <param name="TipoConcepto">1 - Devengado, 2 - Deduccion</param>
	''' <returns></returns>
	Public Shared Function ObternerConceptosLiquidados(ByVal empleado As String, ByVal TipoConcepto As Integer, ByVal contrato As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DataTable

		Dim strsql As String
		Dim dt As DataTable = New DataTable()
		Dim SqlNominaE As Cl_EjecutarSQL = New Cl_EjecutarSQL()
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			SqlNominaE = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			MesActual = obj_variables_globales.MesActual
		End If
		strsql = "select L.StrEmpleado, L.IntContrato,L.StrConcepto, TblConceptosNom.StrDescripcion As Descripcion,  Round(sum (L.Inthoras),2) As Cantidad, Round(Sum(L.Intvalor),2) As Valor, TblConceptosNom.StrCodigoDian As CodDian, TblConceptosNom.IntRecargo As Porcentaje, sum (L.IntBase) as IntBase " & vbCrLf
		strsql += "From TblLiquidacion L" & vbCrLf
		strsql += "inner join TblCalendarioNom C on C.IntEmpresa = L.IntEmpresa and   c.IntAno = L.IntAno and c.IntPeriodo = L.IntPeriodo" & vbCrLf
		strsql += "Inner join TblConceptosNom on l.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		strsql += "WHERE l.IntEmpresa = " & EmpresaActual & vbCrLf
		strsql += "And L.IntAno = " & AgnoActual & vbCrLf
		strsql += "AND C.IntMes = " & MesActual & vbCrLf
		strsql += "AND L.StrEmpleado ='" & empleado & "'" & vbCrLf
		strsql += "AND L.IntContrato = " & contrato & "" & vbCrLf
		strsql += "AND TblConceptosNom.IntTipoConcepto = " & TipoConcepto & "" & vbCrLf
		strsql += "group by l.StrEmpleado,  L.IntContrato , L.StrConcepto, TblConceptosNom.StrDescripcion, TblConceptosNom.StrCodigoDian, TblConceptosNom.IntRecargo" & vbCrLf
		If TipoConcepto = 2 Then
			strsql += " HAVING Sum(L.Intvalor) > 0"
		End If

		dt = SqlNominaE.SelectSqlDataSet(strsql, "TB1").Tables("TB1")

		Return dt

	End Function

	Public Shared Function ObternerDatosConceptosDeduccion(ByVal empleadobd As TblEmpleados, ByVal TipoDoc As Integer, ByVal contratoG As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Object

		Dim dt As DataTable = New DataTable()
		Dim SqlNominaE As Cl_EjecutarSQL = New Cl_EjecutarSQL(obj_variables_globales)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			'SqlNominaE = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			MesActual = obj_variables_globales.MesActual
		End If
		Dim Deduccion As New Object
		'Dim Deduccion As ServicioNomina.Deducciones = New ServicioNomina.Deducciones()
		Dim i As Integer = 0

		If TipoDoc = 0 Then
			Deduccion = New ServicioNomina.Deducciones()
		ElseIf TipoDoc = 1 Then
			Deduccion = New ServicioAjusteNomina.Deducciones()
		End If

		'Obtengo los conceptos liquidados en el mes al empleado
		dt = ObternerConceptosLiquidados(empleadobd.StrIdEmpleado, 2, contratoG, obj_variables_globales)

		For i = 0 To dt.Rows.Count - 1

			Try

				Select Case dt.Rows(i)("CodDian")

					Case "AFC"
						Deduccion.AFC += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Anticipo"
						Dim anticipo As Decimal = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Deduccion.Anticipos Is Nothing Then
							Deduccion.Anticipos = New List(Of Decimal)
						End If
						Deduccion.Anticipos.Add(anticipo)

					Case "Cooperativa"
						Deduccion.Cooperativa += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "DeduccionSP"
						If Deduccion.DatosFondoSP Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.DatosFondoSP = New ServicioNomina.FondoSP()
							ElseIf TipoDoc = 1 Then
								Deduccion.DatosFondoSP = New ServicioAjusteNomina.FondoSP()
							End If
							'Deduccion.DatosFondoSP = New ServicioNomina.FondoSP
						End If
						Deduccion.DatosFondoSP.DeduccionFSP += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Deduccion.DatosFondoSP.Porcentaje = dt.Rows(i)("Porcentaje")

					Case "DeduccionSub"
						If Deduccion.DatosFondoSP Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.DatosFondoSP = New ServicioNomina.FondoSP()
							ElseIf TipoDoc = 1 Then
								Deduccion.DatosFondoSP = New ServicioAjusteNomina.FondoSP()
							End If
							'Deduccion.DatosFondoSP = New ServicioNomina.FondoSP
						End If
						Deduccion.DatosFondoSP.DeduccionSub += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Deduccion.DatosFondoSP.PorcentajeSub = dt.Rows(i)("Porcentaje")

					Case "Deuda"
						Deduccion.Deuda += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Educacion"
						Deduccion.Educacion += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "EmbargoFiscal"
						Deduccion.EmbargoFiscal += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "FondoPension"
						If Deduccion.Pension Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.Pension = New ServicioNomina.NovedadDeduccion()
							ElseIf TipoDoc = 1 Then
								Deduccion.Pension = New ServicioAjusteNomina.NovedadDeduccion()
							End If
							'Deduccion.Pension = New ServicioNomina.NovedadDeduccion
						End If
						Deduccion.Pension.Deduccion += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Deduccion.Pension.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						Deduccion.Pension.ValorBase += Math.Abs(dt.Rows(i)("IntBase"))

					Case "Libranza"
						Dim libranza As New Object
						If TipoDoc = 0 Then
							libranza = New ServicioNomina.Libranza()
						ElseIf TipoDoc = 1 Then
							libranza = New ServicioAjusteNomina.Libranza()
						End If
						'Dim libranza As ServicioNomina.Libranza = New ServicioNomina.Libranza
						libranza.Deduccion = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						libranza.Descripcion = dt.Rows(i)("Descripcion")
						If Deduccion.DatosLibranzas Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.DatosLibranzas = New List(Of ServicioNomina.Libranza)
							ElseIf TipoDoc = 1 Then
								Deduccion.DatosLibranzas = New List(Of ServicioAjusteNomina.Libranza)
							End If
							'Deduccion.DatosLibranzas = New List(Of ServicioNomina.Libranza)
						End If
						Deduccion.DatosLibranzas.Add(libranza)

					Case "OtraDeduccion"
						Dim otraded As Decimal = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Deduccion.OtrasDeducciones Is Nothing Then
							Deduccion.OtrasDeducciones = New List(Of Decimal)
						End If
						Deduccion.OtrasDeducciones.Add(otraded)

					Case "PagoTercero"
						Dim pagotercero As Decimal = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Deduccion.PagosTerceros Is Nothing Then
							Deduccion.PagosTerceros = New List(Of Decimal)
						End If
						Deduccion.PagosTerceros.Add(pagotercero)

					Case "PensionVoluntaria"
						Deduccion.PensionVoluntaria += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "PlanComplementarios"
						Deduccion.PlanComplementarios += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Reintegro"
						Deduccion.Reintegro += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "RetencionFuente"
						Deduccion.RetencionFuente += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)

					Case "Salud"
						If Deduccion.Salud Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.Salud = New ServicioNomina.NovedadDeduccion()
							ElseIf TipoDoc = 1 Then
								Deduccion.Salud = New ServicioAjusteNomina.NovedadDeduccion()
							End If
							'Deduccion.Salud = New ServicioNomina.NovedadDeduccion
						End If
						Deduccion.Salud.Deduccion += Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						Deduccion.Salud.Porcentaje = Decimal.Round(dt.Rows(i)("Porcentaje") * 100, 2, MidpointRounding.AwayFromZero)
						Deduccion.Salud.ValorBase += Math.Abs(dt.Rows(i)("IntBase"))

					Case "SancionPriv"
						Dim sancion As New Object
						If TipoDoc = 0 Then
							sancion = New ServicioNomina.Sancion()
						ElseIf TipoDoc = 1 Then
							sancion = New ServicioAjusteNomina.Sancion()
						End If
						'Dim sancion As ServicioNomina.Sancion = New ServicioNomina.Sancion
						sancion.SancionPriv = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Deduccion.DatosSanciones Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.DatosSanciones = New List(Of ServicioNomina.Sancion)
							ElseIf TipoDoc = 1 Then
								Deduccion.DatosSanciones = New List(Of ServicioAjusteNomina.Sancion)
							End If
							'Deduccion.DatosSanciones = New List(Of ServicioNomina.Sancion)
						End If
						Deduccion.DatosSanciones.Add(sancion)

					Case "SancionPublic"
						Dim sancion As New Object
						If TipoDoc = 0 Then
							sancion = New ServicioNomina.Sancion()
						ElseIf TipoDoc = 1 Then
							sancion = New ServicioAjusteNomina.Sancion()
						End If
						'Dim sancion As ServicioNomina.Sancion = New ServicioNomina.Sancion
						sancion.SancionPublic = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						If Deduccion.DatosSanciones Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.DatosSanciones = New List(Of ServicioNomina.Sancion)
							ElseIf TipoDoc = 1 Then
								Deduccion.DatosSanciones = New List(Of ServicioAjusteNomina.Sancion)
							End If
							'Deduccion.DatosSanciones = New List(Of ServicioNomina.Sancion)
						End If
						Deduccion.DatosSanciones.Add(sancion)

					Case "Sindicato"
						Dim sindicato As New Object
						If TipoDoc = 0 Then
							sindicato = New ServicioNomina.NovedadDeduccion()
						ElseIf TipoDoc = 1 Then
							sindicato = New ServicioAjusteNomina.NovedadDeduccion()
						End If
						'Dim sindicato As ServicioNomina.NovedadDeduccion = New ServicioNomina.NovedadDeduccion
						sindicato.Deduccion = Decimal.Round(Math.Abs(dt.Rows(i)("Valor")), Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesNom", obj_variables_globales), MidpointRounding.AwayFromZero)
						sindicato.Porcentaje = dt.Rows(i)("Porcentaje")
						If Deduccion.DatosSindicatos Is Nothing Then
							If TipoDoc = 0 Then
								Deduccion.DatosSindicatos = New List(Of ServicioNomina.NovedadDeduccion)
							ElseIf TipoDoc = 1 Then
								Deduccion.DatosSindicatos = New List(Of ServicioAjusteNomina.NovedadDeduccion)
							End If
							'Deduccion.DatosSindicatos = New List(Of ServicioNomina.NovedadDeduccion)
						End If
						Deduccion.DatosSindicatos.Add(sindicato)

					Case Else
						'Cl_FuncionesForms.MensajeCriticoOk("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
						Throw New ApplicationException("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
				End Select

			Catch ex As Exception
				'Cl_FuncionesForms.MensajeCriticoOk("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
				Throw New ApplicationException("El concepto " & dt.Rows(i)("StrConcepto") & " No tiene asociado codigo DIAN en el sistema")
			End Try

		Next

		Return Deduccion

	End Function

	Public Shared Function ObternerConceptosLiquidadosNull(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String

		Dim strsql As String
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If
		strsql = "select L.StrConcepto, TblConceptosNom.StrDescripcion As Descripcion, TblConceptosNom.StrCodigoDian As CodDian " & vbCrLf
		strsql += "From TblLiquidacion L" & vbCrLf
		strsql += "inner join TblCalendarioNom C on C.IntEmpresa = L.IntEmpresa and   c.IntAno = L.IntAno and c.IntPeriodo = L.IntPeriodo" & vbCrLf
		strsql += "Inner join TblConceptosNom on l.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
		strsql += "WHERE l.IntEmpresa = " & EmpresaActual & vbCrLf
		strsql += "And L.IntAno = " & AgnoActual & vbCrLf
		strsql += "AND C.IntMes = " & MesActual & vbCrLf
		'Strsql += "AND L.StrEmpleado ='" & empleado & "'" & vbCrLf
		strsql += "AND TblConceptosNom.StrCodigoDian IS NULL" & vbCrLf
		strsql += "OR TblConceptosNom.StrCodigoDian  = ' '" & vbCrLf
		strsql += "group by L.StrConcepto, TblConceptosNom.StrDescripcion, TblConceptosNom.StrCodigoDian" & vbCrLf

		Return strsql

	End Function


	Private Shared Sub ActualizarNominaDian(ByVal Respuesta As Object, ByVal Tipo_doc As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = String.Empty
		Dim versionBD As String
		versionBD = Cl_FuncionesBD.GetRegistroCampoString("IntVersionBd", False, obj_variables_globales)
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If

		Try

			For Each item As Object In Respuesta
				Dim Actualizar As Boolean = False

				Dim NominaDian As DataTable = Cl_FuncionesBD.GetTabla("TblNominaDianActuliza", item.CodigoRegistro, 0, obj_variables_globales)
				Dim prefijo As String = String.Empty

				If (Tipo_doc = 0) Then
					prefijo = "NP"
				ElseIf (Tipo_doc = 1) Then
					prefijo = "RNP"
				ElseIf (Tipo_doc = 2) Then
					prefijo = "ENP"
				End If

				Try
					If (DatosEmpresa.VersionDian = 1) Then
						If item.IdProceso > 2 Then
							Actualizar = True
						End If
					Else
						If (item.IdProceso > 6 And item.IdProceso < 92) And item.Prefijo = prefijo Then
							Actualizar = True
						Else
							If item.IdProceso > 94 And item.Prefijo = prefijo Then
								Actualizar = True
							End If
						End If
					End If

					If Actualizar = False Then
						StrSql = "Update TblNominaDian" & vbCrLf

						If IsNothing(item.Error) Then
							If item.IdProceso = 94 Then
								Actualizar = True
								StrSql += "set IntProceso = " & item.IdProceso & vbCrLf
							ElseIf item.IdProceso < 7 Then
								StrSql += "set IntProceso = " & 0 & vbCrLf
							End If
						Else
							Actualizar = True
							item.Error.Mensaje = item.Error.Mensaje.Replace("'", "")
							StrSql += "Set StrMensaje ='" & item.Error.Mensaje & "'" & vbCrLf
							If (item.IdProceso = 94 Or NominaDian.Rows(0)("IntProceso") = 94) And Tipo_doc = 0 Then
								StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
							ElseIf item.IdProceso < 7 And Tipo_doc = 0 Then
								StrSql += ", IntProceso = " & 0 & vbCrLf
							End If
						End If
					Else

						StrSql = "Update TblNominaDian" & vbCrLf

						''***** Quitar esto cuando se tenga actualizado happgi a esta version.
						'If versionBD.Contains("20213") Then
						Dim FechaR As Date = item.FechaRecepcion
						Dim FechaUP As Date = item.FechaUltimoProceso

						StrSql += "Set DatFechaEnvio ='" & FechaR.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "'" & vbCrLf
						StrSql += ",DatFechaProceso ='" & FechaUP.ToString(LibreriaGlobalHGInet.Funciones.Fecha.formato_fecha_hginet) & "'" & vbCrLf
						StrSql += ",StrNominaDianGuid ='" & item.IdDocumento & "'" & vbCrLf
						StrSql += ",IdSeguridad ='" & item.CodigoRegistro & "'" & vbCrLf
						StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
						StrSql += ",IntEstado = " & item.IdEstado & vbCrLf
						StrSql += ",StrRutaXML ='" & item.UrlXmlUbl & "'" & vbCrLf
						StrSql += ",StrRutaPDF ='" & item.UrlPdf & "'" & vbCrLf
						If String.IsNullOrWhiteSpace(NominaDian.Rows(0)("StrNominaECude").ToString()) Then
							StrSql += ",StrNominaECude ='" & item.CUFE & "'" & vbCrLf
						Else
							If Not NominaDian.Rows(0)("StrNominaECude").ToString().Equals(item.CUFE) Then
								StrSql += ",StrNominaECude ='" & item.CUFE & "'" & vbCrLf
							End If
						End If

						'Else
						'    StrSql += "Set IdSeguridad ='" & item.CodigoRegistro & "'" & vbCrLf
						'    StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
						'    StrSql += ",IntEstado = " & item.IdEstado & vbCrLf
						'    StrSql += ",StrRutaXML ='" & item.UrlXmlUbl & "'" & vbCrLf
						'    StrSql += ",StrRutaPDF ='" & item.UrlPdf & "'" & vbCrLf
						'    If String.IsNullOrWhiteSpace(NominaDian.Rows(0)("StrNominaECude").ToString()) Then
						'        StrSql += ",StrNominaECude ='" & item.CUFE & "'" & vbCrLf
						'    Else
						'        If Not NominaDian.Rows(0)("StrNominaECude").ToString().Equals(item.CUFE) Then
						'            StrSql += ",StrNominaECude ='" & item.CUFE & "'" & vbCrLf
						'        End If
						'    End If
						'End If


						If Not String.IsNullOrEmpty(item.UrlAuditoria) Then
							StrSql += ",StrUrlAuditoria ='" & item.UrlAuditoria & "'" & vbCrLf
						End If

						If Not IsNothing(item.Error.Mensaje) And item.IdProceso <> 92 And item.IdProceso <> 93 Then
							If item.IdProceso > 6 Then
								StrSql += ",StrMensaje = 'Procesado Correctamente.' " & vbCrLf
							Else
								item.Error.Mensaje = item.Error.Mensaje.Replace("'", "")
								StrSql += ",StrMensaje ='" & item.Error.Mensaje & "'" & vbCrLf
							End If
						Else

							If (item.EstadoDian) IsNot Nothing Then
								StrSql += ",StrMensaje ='Respuesta DIAN: " & item.EstadoDian.Descripcion & " - Cod. " & item.EstadoDian.CodigoRespuesta & "'" & vbCrLf
							Else
								If item.IdProceso > 6 Then
									StrSql += ",StrMensaje = 'Procesado Correctamente.' " & vbCrLf
								End If

							End If


						End If
					End If
				Catch ex As Exception
					If Crearlog Then
						RegistroLog.EscribirLog(New Exception(ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
					End If
				End Try

				StrSql += "From TblNominaDian" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += "And IntAno = " & AgnoActual & vbCrLf
				StrSql += "And IntMes = " & MesActual & vbCrLf
				If GetRegistroPorIdExiste(item.CodigoRegistro, obj_variables_globales) Then
					StrSql += "And IdSeguridad = '" & item.CodigoRegistro & "'" & vbCrLf
				Else
					StrSql += "And StrEmpleado = '" & item.Identificacion & "'" & vbCrLf
				End If

				'

				If Actualizar = True Then
					Dim ResActualiza As String = Cl_Funciones.EjecutaInstruccion(StrSql, 0, obj_variables_globales)
					'se valida la respuesta si es diferente se muestra mensaje
					If ResActualiza <> "OK" Then
						'Cl_FuncionesForms.MensajeError(ResActualiza)
						Throw New ApplicationException(ResActualiza)
					End If
				End If


			Next
			If Crearlog Then
				RegistroLog.EscribirLog(New Exception("se actualiza el estado de los documentos en tblNominaDian"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
			End If

		Catch ex As Exception
			'Cl_FuncionesForms.MensajeError(ex.Message)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Sub

	Public Sub ValidaCrearLog()
		If Forma.ChkLog.Checked Then
			Crearlog = True
		Else
			Crearlog = False
		End If
	End Sub

	Public Sub EliminarEnvioHabilitacion(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim StrSql As String = ""
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If
		Try
			StrSql += "Delete from  TblNominaDian" & vbCrLf
			StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & AgnoActual & vbCrLf
			StrSql += "And IntMes = " & MesActual & vbCrLf
			StrSql += "And StrUrlAuditoria LIKE '%habilitacion%'  " & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' se hace la validacion si existe terceros con varios contratos para marcar la novedad
	''' </summary>
	Public Sub MarcarNovedad(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim cmd2 As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim Prestaciones As Boolean = False
		If Not IsNothing(obj_variables_globales) Then
			cmd2 = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			MesActual = obj_variables_globales.MesActual
		Else
			Prestaciones = Forma.ChkPrestaciones.Checked
		End If
		Dim Dt As New DataTable
		Dim i As Integer
		Dim EmpleadoAnterior As String = ""
		Dim StrSql As String
		Dim cambio_chk As Boolean = False

		If Prestaciones = True Then
			cambio_chk = True
			Try
				Forma.ChkPrestaciones.Checked = False
			Catch ex As Exception
			End Try
		End If

		Dt = cmd2.SelectSqlDataSet(SqlDatos(True, True, obj_variables_globales), "TB1", True, obj_variables_globales).Tables(0)
		For i = 0 To Dt.Rows.Count - 1

			If EmpleadoAnterior = Dt.Rows(i)("Empleado") Then
				StrSql = "Update  TblNominaDian set " & vbCrLf
				StrSql += "IntVariacionNomina = 1 " & vbCrLf
				'' StrSql += ", StrDocumento = cast(StrDocumento as varchar) + cast( " & Dt.Rows.Count & "as varchar)" & vbCrLf
				StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += "And IntAno = " & AgnoActual & vbCrLf
				StrSql += "And IntMes = " & MesActual & vbCrLf
				StrSql += "And StrEmpleado = '" & Dt.Rows(i)("Empleado") & "'" & vbCrLf
				StrSql += "And IntContrato = " & Dt.Rows(i)("Contrato") & vbCrLf
				StrSql += "And StrDocumento = " & Dt.Rows(i)("Documento") & vbCrLf
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
			End If
			EmpleadoAnterior = Dt.Rows(i)("Empleado")
		Next

		If cambio_chk = True Then
			Try
				Forma.ChkPrestaciones.Checked = True
			Catch ex As Exception
			End Try
		End If

	End Sub
	''' <summary>
	''' crea los consecutivos para el envio  a la Dian
	''' </summary>
	Public Sub ActualizarConsecutivos(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim cmd2 As New Cl_EjecutarSQL
		Dim cmd3 As New Cl_EjecutarSQL
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
		Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
		Dim GIntDiasCalendario As Short = Cl_VariablesGlobalesNomina.GIntDiasCalendario
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		Dim Prestaciones As Boolean = False
		If Not IsNothing(obj_variables_globales) Then
			cmd2 = New Cl_EjecutarSQL(obj_variables_globales)
			cmd3 = New Cl_EjecutarSQL(obj_variables_globales)
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
			FechaInicial = obj_variables_globales.FechaInicial
			FechaFinal = obj_variables_globales.FechaFinal
			GIntDiasCalendario = obj_variables_globales.GIntDiasCalendario
			MesActual = obj_variables_globales.MesActual
		Else
			Prestaciones = Forma.ChkPrestaciones.Checked
		End If
		Dim Dt As New DataTable
		Dim Dt2 As New DataTable
		Dim i As Integer
		Dim StrSql As String
		Dim cambio_chk As Boolean = False


		If Prestaciones = True Then
			cambio_chk = True
			Try
				'Si es happgi o algun otro proceso externo, no debe usar controles del formulario
				Forma.ChkPrestaciones.Checked = False
			Catch ex As Exception
			End Try
		End If

		Dt = cmd2.SelectSqlDataSet(SqlDatos(True, True, obj_variables_globales), "TB1", True, obj_variables_globales).Tables(0)
		For i = 0 To Dt.Rows.Count - 1
			StrSql = "Update  TblNominaDian set " & vbCrLf
			StrSql += "StrDocumento = cast( " & AgnoActual & "as varchar) +cast( " & MesActual & "as varchar) +cast(" & i & "as varchar)  " & vbCrLf
			StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & AgnoActual & vbCrLf
			StrSql += "And IntMes = " & MesActual & vbCrLf
			StrSql += "And StrEmpleado = '" & Dt.Rows(i)("Empleado") & "'" & vbCrLf
			StrSql += "And IntContrato = " & Dt.Rows(i)("Contrato") & vbCrLf
			StrSql += "and (TblNominaDian.IntProceso < = 2 )"
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Next
		'se hace validacion si existen numeros repetidos
		StrSql = " select count(StrDocumento) , StrDocumento as documento from TblNominaDian " & vbCrLf
		StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
		'StrSql += "And IntAno = " & AgnoActual & vbCrLf
		' StrSql += "And IntMes = " & MesActual & vbCrLf
		StrSql += " Group by StrDocumento 
                    having COUNT(StrDocumento) > 1"
		Dt2 = cmd3.SelectSqlDataSet(StrSql, "TB1", 1, obj_variables_globales).Tables(0)
		'si existen registros se recalcula nuevamente el documento
		If Dt2.Rows.Count > 0 Then
			For i = 0 To Dt2.Rows.Count - 1
				StrSql = "Update  TblNominaDian set " & vbCrLf
				'Se hace validacion para que no repita consecutivo en el año, por que el calculo se hacia diferente
				If AgnoActual < 2023 Then
					StrSql += "StrDocumento = (Select max (convert (numeric, StrDocumento))+1 from  TblNominaDian
                            WHERE IntEmpresa = " & EmpresaActual & vbCrLf
					StrSql += "And IntAno = " & AgnoActual & ")" & vbCrLf
				Else
					StrSql += "StrDocumento = (Select max (convert (numeric, StrDocumento))+1 from  TblNominaDian
                            WHERE IntEmpresa = " & EmpresaActual & vbCrLf
					StrSql += "And IntAno = " & AgnoActual & vbCrLf
					StrSql += "And IntMes = " & MesActual & ")" & vbCrLf
				End If
				StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
				StrSql += "And IntAno = " & AgnoActual & vbCrLf
				StrSql += "And IntMes = " & MesActual & vbCrLf
				StrSql += "And StrDocumento = '" & Dt2.Rows(i)("Documento") & "'" & vbCrLf
				StrSql += "and (TblNominaDian.IntProceso < = 2 )"
				Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)

			Next

		End If

		If cambio_chk = True Then
			Try
				Forma.ChkPrestaciones.Checked = True
			Catch ex As Exception
			End Try
		End If

	End Sub

	Public Sub EliminarRegistrosNull(Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim StrSql As String
			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				MesActual = obj_variables_globales.MesActual
			End If
			StrSql = "Delete from  TblNominaDian" & vbCrLf
			StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & AgnoActual & vbCrLf
			StrSql += "And IntMes = " & MesActual & vbCrLf
			StrSql += " And IntValorPagos Is NULL"

			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Catch ex As Exception

		End Try
	End Sub

	Public Shared Sub ActualizarReenviosDian(ByVal Pstrempleado As String, ByVal Pstrcontrato As Integer, ByVal PstrDocumento As String, ByVal PintEnvio As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try
			Dim StrSql As String
			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				AgnoActual = obj_variables_globales.AgnoActual
				PeriodoActual = obj_variables_globales.PeriodoActual
				MesActual = obj_variables_globales.MesActual
			End If
			StrSql = "Update  TblNominaDian set " & vbCrLf
			StrSql += "IntReenvio = " & PintEnvio & vbCrLf
			StrSql += "WHERE IntEmpresa = " & EmpresaActual & vbCrLf
			StrSql += "And IntAno = " & AgnoActual & vbCrLf
			StrSql += "And IntMes = " & MesActual & vbCrLf
			StrSql += "And StrEmpleado = '" & Pstrempleado & "'" & vbCrLf
			StrSql += "And IntContrato = " & Pstrcontrato & vbCrLf
			StrSql += "And StrDocumento = '" & PstrDocumento & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1, obj_variables_globales)
		Catch ex As Exception

		End Try
	End Sub

	Public Sub ActualizaRegsitrosProceso93(ByVal DtNominaE As DataTable, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Try

			Dim DtDocproceso93 As DataTable = New DataTable
			Try
				DtDocproceso93 = DtNominaE.Select("Proceso = 92 Or Proceso = 93").CopyToDataTable

			Catch ex As Exception

				Exit Sub
			End Try
			'se actualiza la tabla antes de enviar la informacion
			LLenarTabla(True, DtDocproceso93, obj_variables_globales)

		Catch ex As Exception

		End Try
	End Sub
	Public Shared Function GetRegistroPorIdExiste(ByVal PIntIdregistro As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim Strsql As String
		Dim Cantidad As Long
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			MesActual = obj_variables_globales.MesActual
		End If
		Strsql = "Select Count(IdSeguridad)" & vbCrLf
		Strsql += "from TblNominaDian " & vbCrLf
		Strsql += "where IntEmpresa = " & EmpresaActual & vbCrLf
		Strsql += "And IdSeguridad = '" & PIntIdregistro & "'" & vbCrLf

		Try
			Cantidad = Cl_VariablesGlobales.RetornaSql(Strsql, True, obj_variables_globales)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Cantidad = 0
		End Try
		If Cantidad > 0 Then
			Return True
		Else
			Return False
		End If

	End Function


End Class
