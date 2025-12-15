Imports FworkHgi
Imports System.Threading
Imports System.IO
Imports HGIFe

Public Class Ctrl_FrmPSaldoContable
	Private forma As FrmPSaldoContable
	Private cmd As Cl_EjecutarSQL
	Public trd As Thread

	Public Sub New(ByVal form As FrmPSaldoContable)
		forma = form
		cmd = New Cl_EjecutarSQL()
	End Sub

	Public Sub LeerDatos(ByRef CboSucursal As HgiComboTabla, ByRef CboCCosto As HgiComboTabla, ByRef CboSubCCosto As HgiComboTabla, ByRef CboEmpleado As HgiComboTabla, ByRef Cbocuenta As HgiComboTabla)
		Dim Strsql As String
		Dim StrCondicion As String

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado") & vbCrLf
		StrCondicion += Cl_FuncionesBD.GetCondCombo(Cbocuenta, "TblPlanContable.strIdCuenta") & vbCrLf



		Strsql = "SELECT TblEmpleados.StrIdEmpleado AS Empleado" & vbCrLf
		Strsql += ",Abs(Sum(TblConSaldos.IntSaldo)) AS Valor" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal AS Sucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto AS CCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto AS SubCCosto" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += "From QryConsaldosNIIF as TblConsaldos" & vbCrLf
            Strsql += "LEFT JOIN QryConsaldosNIIF as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
        Else
			Strsql += "From QryConsaldosPCGA as TblConsaldos" & vbCrLf
            Strsql += "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
        End If
		Strsql += "LEFT JOIN TblEmpleados ON TblConsaldos.StrTercero = TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += "Where TblConSaldos.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		Strsql += StrCondicion & vbCrLf

		Strsql += "And TblConSaldos.IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And TblConSaldos.IntPeriodo =" & Cl_VariablesGlobales.MesActual & vbCrLf
		Strsql += "GROUP BY TblEmpleados.StrIdEmpleado" & vbCrLf
		Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
		Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
		Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf

		forma.HgiGrid1.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
		With forma.HgiGrid1.GridView1
			.Columns("Sucursal").Visible = False
			.Columns("CCosto").Visible = False
			.Columns("SubCCosto").Visible = False
		End With

		forma.HgiGrid1.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorDet)
	End Sub

	Public Sub CreaNovedad()
		Dim i As Integer = 0
		Dim Strsql As String


		If forma.HgiGrid1.GridView1.RowCount > 1 Then
			Dim dv As DataView = forma.HgiGrid1.GridView1.DataSource()
			For i = 0 To dv.Count - 1

				Strsql = "Delete From TblNovedadesP" & vbCrLf
				Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Strsql += "And IntDocumento = 0" & vbCrLf
				Strsql += "And StrEmpleado = '" & dv.Item(i).Item("Empleado") & "'" & vbCrLf
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                Cl_FuncionesBD.CrearNovedadP(dv.Item(i).Item("Empleado"), forma.TblConcepto.TxtClave.Text, 0, 1, dv.Item(i).Item("Sucursal"), dv.Item(i).Item("CCosto"), dv.Item(i).Item("SubCCosto"), 0, dv.Item(i).Item("Valor"), 1, New Date(), New Date(), New Date(), 0, 0)
            Next
		End If
	End Sub
	Public Function GetSqlImprimePlanilla(ByRef CboSucursal As HgiComboTabla, ByRef CboCCosto As HgiComboTabla, ByRef CboSubCCosto As HgiComboTabla, ByRef CboEmpleado As HgiComboTabla, ByRef Cbocuenta As HgiComboTabla) As String

		Try

			Return Cl_FuncionesFormatos.GetSqlSaldosContables(CboEmpleado, CboSucursal, CboCCosto, CboSubCCosto, Cbocuenta)

		Catch ex As Exception
			Return ""
		End Try
	End Function
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		forma.FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = CType(Application.CurrentCulture.Clone, Globalization.CultureInfo)
		trd.IsBackground = True
		trd.Start()
	End Sub
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)
		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		'Reporte = New XtraReport
		forma.Reporte = New DevExpress.XtraReports.UI.XtraReport
		Try
			If FormatoDestinoRuta Then
				forma.IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoSaldoContable")
			End If

			If FormatoDestinoRuta Then
				'Destino
				'Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")



				'Separa Doc
				forma.SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(forma.IntFormato, "BitSeparaDoc")


			End If

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(forma.IntFormato, "ByteFormato")

			forma.IntTipoFormato = 2

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			forma.Reporte.LoadLayout(Pstrem1)


			'Terminar hilo
			trd.Abort()
			forma.FormatoCargado = True
		Catch ex As ArgumentNullException
			forma.FormatoCargado = True
		Catch ex As ThreadAbortException
			forma.FormatoCargado = True

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub ImprimirPlanillaLote(PFormato As Integer, ByVal PDestino As Integer)

		'Verificar que el formato este cargado si no esperar a que se carge
		Do While forma.FormatoCargado = False
		Loop
		Try


			Dim Informe As New Cl_Informes(forma)
			Dim i As Integer = 0
			Dim Ndoc As Integer = 0
			Dim SqlDoc(1) As String
			Dim Empleado As String
			Dim Strsql As String = String.Empty
			Dim Envio As Integer
			Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
			ReporteW = forma.Reporte



			Select Case PDestino
				Case 2

					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
				Case 4

					'Strsql = GetSqlImprimePlanilla("", True, True)

					Strsql = "select Distinct Empleado,Nombre,Mail from (" & GetSqlImprimePlanilla(forma.XmSucursal, forma.XmCCosto, forma.TblSubCCosto, forma.TblEmpleados, forma.TblCuenta) & ") T"
					Cl_FuncionesBD.ValidaEmail(Strsql, 1)
					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf

			End Select


			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)




			Strsql = GetSqlImprimePlanilla(forma.XmSucursal, forma.XmCCosto, forma.TblSubCCosto, forma.TblEmpleados, forma.TblCuenta)

			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

			Envio = Cl_FuncionesBD.GetCorreoEnvio
			Dim J As Integer
			J = 0
			Array.Resize(SqlDoc, Lector.Rows.Count)
			For J = 0 To Lector.Rows.Count - 1
				Empleado = CStr(Lector.Rows(J)("Empleado"))
				Dim PEmpleado As HgiComboTabla = New HgiComboTabla()
				PEmpleado.TxtClave.Text = Empleado
				Strsql = GetSqlImprimePlanilla(forma.XmSucursal, forma.XmCCosto, forma.TblSubCCosto, PEmpleado, forma.TblCuenta)
				Informe.ImprimeDocumentoSinSubReporte(PFormato, Strsql, ReporteW, True, Envio, PDestino, Empleado, "3")
			Next J
			Cl_Funciones.PararBarraProgreso()
			If PDestino = 2 Then
				Dim Pmensaje As String
				Pmensaje = "Proceso Finalizado" & vbCrLf
				Pmensaje += "Documento(s) Genenerados en " & Cl_VariablesGlobales.RutaTempo
				Cl_FuncionesForms.MensajeSatisfactorio(Pmensaje)
			Else
				Informe.FinalizaImpresionLote(PDestino, Envio)
			End If

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
End Class
