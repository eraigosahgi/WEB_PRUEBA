Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmImpNovedades
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim BolDetalle As String
    Dim StrComprobanteAnt As String
    Dim IntDocumentoAnt As Long
    Dim FuncionesBd As New Cl_FuncionesBD(Me)

    Dim Ano As Integer
    Dim Periodo As Integer
    Dim Empleado As String
    Dim Concepto As String
    Dim Documento As String
    Dim Sucursal As String
    Dim CCosto As String
    Dim SubCCosto As String
    Dim Horas As Double
    Dim Valor As Double
	Dim Valida As Boolean
	Dim Fecha As Date
	Dim FechaI As Date
	Dim FechaF As Date
	Dim Origen As Double


	Dim PosAno As Byte = 0
	Dim PosPeriodo As Byte = 0
	Dim PosEmpleado As Byte = 0
	Dim PosConcepto As Byte = 0
	Dim PosDocumento As Byte = 0
	Dim PosSucursal As Byte = 0
	Dim PosCCosto As Byte = 0
	Dim PosSubCCosto As Byte = 0
	Dim PosHoras As Byte = 0
	Dim PosValor As Byte = 0
	Dim PosFecha As Byte = 0
	Dim PosFechaI As Byte = 0
	Dim PosFechaF As Byte = 0
	Dim PosOrigen As Byte = 0

	Dim Campo As String = ""



	Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		Cl_FuncionesForms.CentrarForma(Me)
	End Sub



	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
		If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
			Exit Sub
		End If
		Cl_Funciones.IniciarBarrarProgreso("... Importando datos", True, False)
		'Strsql = "Delete From TblInterfaz"
		'Strsql = Strsql & " Where StrUsuario= '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
		'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
		ImpMovimiento(HgiArchivo.TxtArchivo.Text)

		Cl_Funciones.PararBarraProgreso()

	End Sub
	Private Sub ImpMovimiento(ByVal ArchivoCsv As String)
		Dim SDelimitador As String = ","
		Dim AEncabezado() As String = {"Ano", "Periodo", "Empleado", "Concepto", "Documento", "Sucursal", "CCosto", "SubCCosto", "IntHoras", "IntValor", "DatFechaInicial", "DatFechaFinal", "IntOrigen", "DatFecha"}
		Dim NroRegLeidos As Integer = 0
		Dim NroRegProcesados As Integer = 0
		Dim NroRegIgnorados As Integer = 0
		Dim VPlano As StreamWriter
		Dim CreaNovedad As String = ""

		Dim PArchivo As String = Cl_VariablesGlobales.GstrLogProceso
		Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
		VPlano = New StreamWriter(PArchivo, True, System.Text.Encoding.Default)


		Try
			If File.Exists(ArchivoCsv) = False Then
				MsgBox("No se encontró el archivo: " & ArchivoCsv)
				Exit Sub
			End If
			For i As Integer = 0 To UBound(AEncabezado)
				Try


					Campo = AEncabezado(i)
					Select Case Campo
						Case "Ano"
							PosAno = i
						Case "Periodo"
							PosPeriodo = i
						Case "Empleado"
							PosEmpleado = i
						Case "Concepto"
							PosConcepto = i
						Case "Documento"
							PosDocumento = i
						Case "Sucursal"
							PosSucursal = i
						Case "CCosto"
							PosCCosto = i
						Case "SubCCosto"
							PosSubCCosto = i
						Case "IntHoras"
							PosHoras = i
						Case "IntValor"
							PosValor = i
						Case "DatFechaInicial"
							PosFechaI = i
						Case "DatFechaFinal"
							PosFechaF = i
						Case "IntOrigen"
							PosOrigen = i
						Case "DatFecha"
							PosFecha = i

					End Select
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
					'Cl_Funciones.DesplegarError(ex)

				End Try

			Next

			Dim sr As New StreamReader(ArchivoCsv)
			Dim aDatos() As String ' vector para el cvs   

			Do While (sr.Peek >= 0)
				Try


					aDatos = sr.ReadLine.Split(SDelimitador)
					NroRegLeidos += 1


					Ano = Trim(aDatos(PosAno).ToString)
					Periodo = Trim(aDatos(PosPeriodo).ToString)
					Empleado = Trim(aDatos(PosEmpleado).ToString)
					Concepto = Trim(aDatos(PosConcepto).ToString)
					Documento = Trim(aDatos(PosDocumento).ToString)
					Sucursal = Trim(aDatos(PosSucursal).ToString)
					CCosto = Trim(aDatos(PosCCosto).ToString)
					SubCCosto = Trim(aDatos(PosSubCCosto).ToString)
					Horas = Trim(aDatos(PosHoras).ToString)
					Valor = Trim(aDatos(PosValor).ToString)


					'se controla si la fechaI no esta en el archivo plano para ya que no es oblogatoria
					Try
						FechaI = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFechaI).ToString, """", ""))
					Catch ex As Exception

					End Try
					'se controla si la fechaF no esta en el archivo plano para ya que no es oblogatoria
					Try
						FechaF = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFechaF).ToString, """", ""))
					Catch ex As Exception

					End Try

					'se controla si la Origen no esta en el archivo plano para ya que no es oblogatoria
					Try
						Origen = Trim(aDatos(PosOrigen).ToString)
					Catch ex As Exception
						Origen = 2
					End Try

					'se controla si la fecha no esta en el archivo plano para ya que no es oblogatoria
					Try
						Fecha = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", ""))
					Catch ex As Exception

					End Try

					If Ano = Cl_VariablesGlobales.AgnoActual And Periodo = Cl_VariablesGlobales.PeriodoActual Then
						Valida = True
					Else
						Valida = False


					End If
					If Valida Then

						If RGModoNovedad.EditValue = 0 Then
                            CreaNovedad = Cl_FuncionesBD.CrearNovedadP(Empleado, Concepto, Documento, 1, Sucursal, CCosto, SubCCosto, Horas, Valor, Origen, Fecha, FechaI, FechaF, 1, 0)
                            If CreaNovedad = "OK" Then
								NroRegProcesados += 1
							Else
								NroRegIgnorados += 1
								VPlano.WriteLine("Registro " & NroRegLeidos & ": " & CreaNovedad & ": " & NroRegLeidos)
								VPlano.Flush()
							End If
						Else
							CreaNovedad = Cl_FuncionesBD.CrearNovedadG(Empleado, Concepto, Documento, Sucursal, CCosto, SubCCosto, Horas, Valor, Origen, Fecha, FechaI, FechaF, 1, 0)
							If CreaNovedad = "OK" Then
								NroRegProcesados += 1
							Else
								NroRegIgnorados += 1
								VPlano.WriteLine("Registro " & NroRegLeidos & ": " & CreaNovedad & ": " & NroRegLeidos)
								VPlano.Flush()

							End If
						End If


					Else
						NroRegIgnorados += 1
						VPlano.WriteLine("Registro " & NroRegLeidos & ": " & "Periodo No Valido" & ": " & NroRegLeidos)
						VPlano.Flush()
					End If



					Cl_VariablesGlobales.BarraProgresoMensaje2 = NroRegLeidos & " Registros"
				Catch ex As Exception

				End Try


			Loop
			sr.Close() ' cierra el streamReader   
			Dim Msg As String
			Cl_Funciones.PararBarraProgreso()
			Msg = "Registros Leidos " & NroRegLeidos & vbCrLf
			Msg += "Registros Ingresados " & NroRegProcesados & vbCrLf
			Msg += "Registros Ignorados " & NroRegIgnorados & vbCrLf
			Cl_FuncionesForms.MensajeSatisfactorio(Msg)

			If NroRegIgnorados > 0 Then
				If Cl_FuncionesForms.MensajeInterrogacion("Desea ver los registros Ignorados", False) = DialogResult.Yes Then
					Cl_FuncionesArchivos.AbrirArchivo(PArchivo)
				End If
			End If

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			MsgBox("Formato no Compatible")
		End Try
	End Sub







    Private Sub CmdExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdExportar.Click
        Dim Archivo As String
        Cl_Funciones.IniciarBarrarProgreso("... Exportando datos", True, False)
        Strsql = "Delete From TblInterfaz"
        Strsql = Strsql & " Where StrUsuario= '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Try
            Archivo = HgiArchivo.TxtArchivo.Text
            Cl_Funciones.IniciarBarrarProgreso("Generando Archivo Plano", True, False)
            Cl_FuncionesArchivos.EliminarArchivo(Archivo)
            Dim VPlano As New StreamWriter(Archivo, True, System.Text.Encoding.Default)
            Cl_Contabilizacion.ExportarMvto(TblComprobante, TxtDocI.EditValue, TxtDocF.EditValue)
            Cl_Contabilizacion.InsertaDocumentosPlano(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, VPlano, Nothing, Nothing, Nothing, Nothing)



            VPlano.Close()
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
            If ChkEditar.Checked Then
                Shell("notepad " & Archivo, vbMaximizedFocus)
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try
        Cl_Funciones.PararBarraProgreso()
    End Sub


    Private Sub HgiLabel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiLabel1.Click

    End Sub
End Class