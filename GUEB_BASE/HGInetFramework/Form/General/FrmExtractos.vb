Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmExtractos
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim DatFecha As Date
    Dim StrTexto As String
    Dim IntDocumento As String
    Dim IntValor As Double
    Dim IntDeposito As Double
    Dim IntRetiro As Double
    Dim StrConcepto As String = "0"
    Dim StrDetalle As String
    Dim StrCuenta As String
    Dim StrTipo As String
    Dim IntTipo As Integer = 0

    Dim PosFecha As Byte = 0
    Dim PosDocumento As Byte = 0
    Dim PosValor As Byte = 0
    Dim PosDeposito As Byte = 0
    Dim PosRetiro As Byte = 0
    Dim PosDetalle As Byte = 0
    Dim PosTipo As Byte = 0
    Dim LonTipo As Byte = 0
    Dim PosCD As Byte = 0
    Dim PosCuenta As Byte = 0
    Dim LonCuenta As Byte = 0


    Dim Campo As String = ""



    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        With CboFormato
            .Properties.Items.Clear()
            .Properties.Items.Add("Bancolombia")
            .Properties.Items.Add("BancolombiaLeg")
            .Properties.Items.Add("BancolombiaMov")
            .Properties.Items.Add("Bogota")
            .Properties.Items.Add("Caja Social")
            .Properties.Items.Add("Popular")
            .Properties.Items.Add("Bbva")
			.Properties.Items.Add("Davivienda")
			.Properties.Items.Add("Occidente")


        End With
        

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        'Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando impresión en lote ... " & vbCrLf & "de " & DocInicio & " a " & DocFinal
        Cl_Funciones.IniciarBarrarProgreso("Importando Extracto", True, False)

        Strsql = "Delete From TblExtracto" & vbCrLf
        Strsql += "Where IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno= " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo= " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And StrBanco= '" & Banco.TxtClave.Text & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Select Case Me.CboFormato.Text
            Case "Bancolombia"
                ImpBancolombia(HgiArchivo1.TxtArchivo.Text)
            Case "BancolombiaLeg"
                ImpBancolombiaLeg(HgiArchivo1.TxtArchivo.Text)
            Case "BancolombiaMov"
                ImpBancolombiaMov(HgiArchivo1.TxtArchivo.Text)
            Case "Bogota"
                'ImpBogota(HgiArchivo1.TxtArchivo.Text)
                ImpBogotaPlano(HgiArchivo1.TxtArchivo.Text)
            Case "Caja Social"
                ImpCajaSocial(HgiArchivo1.TxtArchivo.Text)
            Case "Popular"
                ImpPopular(HgiArchivo1.TxtArchivo.Text)
            Case "Bbva"

                ImpBbva(HgiArchivo1.TxtArchivo.Text)
            Case "Davivienda"
				ImpDavivienda(HgiArchivo1.TxtArchivo.Text)
			Case "Occidente"
				ImpOccidente(HgiArchivo1.TxtArchivo.Text)
            Case Else
                CboFormato.Text = CboFormato.Text

        End Select
        Cl_Funciones.PararBarraProgreso()



        LeerDetalle(True)
    End Sub

    Private Sub ImpBancolombia(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Fecha", "Cuenta", "Consecutivo", "1", "Oficina", "Tipo", "Descripcion", "Documento", "Valor", "Oficina2", "C/D"}





        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                aDatos = sr.ReadLine.Split(SDelimitador)
                DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)
                IntDocumento = LTrim(aDatos(PosDocumento).ToString)
                IntValor = LTrim(aDatos(PosValor).ToString)
                'IntValor = IntValor / 100
                'IntValor = Cl_FuncionesTexto.Redondear1(IntValor, 1, Decimales.Text)
                IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
                StrDetalle = LTrim(aDatos(PosDetalle).ToString)
                StrConcepto = LTrim(aDatos(PosTipo).ToString)
                If StrConcepto <> "0" Then
                    GrabaExtracto()
                End If


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As IOException
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpBancolombiaLeg(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Fecha", "Cuenta", "Consecutivo", "1", "Oficina", "Documento", "Descripcion", "Descripcion1", "0", "Valor", "Oficina2", "C/D", "Valor2"}


        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                aDatos = sr.ReadLine.Split(SDelimitador)
                DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 3)
                IntDocumento = LTrim(aDatos(PosDocumento).ToString)
                IntValor = LTrim(aDatos(PosValor).ToString)
                'IntValor = IntValor / 100
                'IntValor = Cl_FuncionesTexto.Redondear(IntValor, 1, Decimales.Text)
                IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
                StrDetalle = LTrim(aDatos(PosDetalle).ToString)
                StrConcepto = LTrim(aDatos(PosTipo).ToString)
                If IntDocumento <> "0" Then
                    GrabaExtracto()

                End If


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpBancolombiaMov(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Cuenta", "Oficina", "1", "Fecha", "Espacio1", "Valor", "Documento", "Descripcion", "Descripcion1"}


        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                aDatos = sr.ReadLine.Split(SDelimitador)
                DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)
                IntDocumento = LTrim(aDatos(PosDocumento).ToString)
                IntValor = LTrim(aDatos(PosValor).ToString)
                'IntValor = IntValor / 100
                'IntValor = Cl_FuncionesTexto.Redondear(IntValor, 1, Decimales.Text)
                IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
                StrDetalle = LTrim(aDatos(PosDetalle).ToString)
                'IntTipo = LTrim(aDatos(PosTipo).ToString)
                If IntDocumento <> "0" Then
                    GrabaExtracto()

                End If


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpBogota(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Fecha", "Descripcion", "Documento", "Deposito", "Retiro", "Oficina", "Ciudad"}


        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Deposito"
                        PosDeposito = i
                    Case "Retiro"
                        PosRetiro = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                    Case "TipoCta", "Transaccion", "Cuenta"
                    Case Else
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                Try


                    aDatos = sr.ReadLine.Split(SDelimitador)
                    'DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 3)
                    IntDocumento = LTrim(aDatos(PosDocumento).ToString)
                    IntDeposito = LTrim(aDatos(PosDeposito).ToString)
                    'IntValor = IntValor / 100
                    IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))



                    StrDetalle = LTrim(aDatos(PosDetalle).ToString)
                    StrTipo = LTrim(aDatos(PosTipo).ToString)
                    If IntDocumento <> "0" Then
                        GrabaExtracto()

                    End If
                Catch ex As Exception

                End Try


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpCajaSocial(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Cuenta", "Fecha", "Descripcion", "Documento", "Oficina", "Valor", "Oficina2", "C/D"}


        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                aDatos = sr.ReadLine.Split(SDelimitador)
                StrTexto = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", "")
                If StrTexto = "" Then
                    IntTipo = 0

                Else
                    IntTipo = 1
                    DatFecha = Cl_FuncionesFecha.FechaDeTexto(StrTexto, 2)
                End If

                IntDocumento = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosDocumento).ToString, """", "")
                IntValor = LTrim(aDatos(PosValor).ToString)
                If LTrim(aDatos(PosCD).ToString) = "D" Then
                    IntValor = IntValor * -1
                End If
                IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
                StrDetalle = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosDetalle).ToString, """", "")
                ' IntTipo = LTrim(aDatos(PosTipo).ToString)
                If IntTipo > 0 Then
                    GrabaExtracto()

                End If


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpPopular(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Fecha", "Hora", "FechaTr", "Transaccion", "Causal", "Descripcion", "Documento", "Origen", "Valor", "ValorE", "ValorCh", "C/D"}


        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)

                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                aDatos = sr.ReadLine.Split(SDelimitador)
                DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)
                IntDocumento = LTrim(aDatos(PosDocumento).ToString)
                IntValor = LTrim(aDatos(PosValor).ToString)

                If LTrim(aDatos(PosCD).ToString) = "D" Then
                    IntValor = IntValor * -1
                End If
                IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
                StrDetalle = LTrim(aDatos(PosDetalle).ToString)
                'IntTipo = LTrim(aDatos(PosTipo).ToString)
                IntTipo = 1
                If IntTipo > 0 Then
                    GrabaExtracto()

                End If


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpBbva(ByVal ArchivoCsv As String)

        Dim SDelimitador As String = ","
        Dim AEncabezado() As String = {"Tipo", "Banco", "Oficina", "FechaOp", "FechaVal", "Concepto", "ConceptoBbva", "C/D", "valor", "Documento", "Referencia", "Libre"}


        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Descripcion"
                        PosDetalle = i
                    Case "Tipo"
                        PosTipo = i
                    Case "C/D"
                        PosCD = i
                    Case Else

                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            'Dim aDatos() As String ' vector para el cvs   
            Dim linea As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                'aDatos = sr.ReadLine.Split(SDelimitador)
                linea = sr.ReadLine

                PosTipo = 1
                LonTipo = 2
                IntTipo = 0
                StrTipo = Mid(linea, PosTipo, LonTipo)
                If StrTipo = "22" Then
                    IntTipo = 1


                    StrTexto = Mid(linea, 11, 6)
                    DatFecha = Cl_FuncionesFecha.FechaDeTexto(StrTexto, 4)

                    StrTexto = Mid(linea, 43, 10)
                    IntDocumento = StrTexto

                    StrTexto = Mid(linea, 29, 14)
                    IntValor = StrTexto
                    IntValor = IntValor / 100
                    IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))

                    StrTexto = Mid(linea, 53, 25)
                    StrDetalle = StrTexto

                    StrTexto = Mid(linea, 28, 1)
                    IntTipo = StrTexto

                    If IntTipo = 1 Then
                        IntValor = IntValor * -1
                    End If

                    GrabaExtracto()



                End If






            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpBogotaPlano(ByVal ArchivoCsv As String)

        Dim StrDC As String
        Dim Linea As String
        Dim Posicion As Integer
        Dim Longitud As Integer
        Dim Fecha As String



        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If

            Dim sr As New StreamReader(ArchivoCsv)


            Do While (sr.Peek >= 0)
                'aDatos = sr.ReadLine.Split(SDelimitador)
                linea = sr.ReadLine

                IntTipo = 0

                Posicion = 18
                Longitud = 8
                Fecha = Mid(Linea, Posicion, Longitud)
                DatFecha = Cl_FuncionesFecha.FechaDeTexto(Fecha, 1)

                Posicion = 26
                Longitud = 10
                IntDocumento = Mid(Linea, Posicion, Longitud)

                Posicion = 36
                Longitud = 15
                IntValor = Mid(Linea, Posicion, Longitud)

                Posicion = 53
                Longitud = 30
                StrDetalle = Mid(Linea, Posicion, Longitud)

                Posicion = 150
                Longitud = 1
                StrDC = Mid(Linea, Posicion, Longitud)

                'Posicion = 121
                'Longitud = 50
                'StrDetalle = Mid(Linea, Posicion, Longitud)

                IntTipo = 1
                Select Case StrDC
                    Case "D", "d"
                        IntValor = IntValor * -1
                    Case "C", "c"
                        IntValor = IntValor
                    Case Else
                        IntTipo = 0
                End Select


                If IntTipo > 0 Then
                    GrabaExtracto()

                End If









            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpDavivienda(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ";"
        Dim AEncabezado() As String = {"Tipo", "FechaP", "Cuenta", "Fecha", "Hora", "Terminal", "Documento", "ValorCheque", "Valor", "Espacio1", "Oficina", "Motivo", "Referencia1", "Referencia2", "Saldo", "IndExcento", "VrExcento", "Canal", "CausalD", "Jornada"}





        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If
            For i As Integer = 0 To UBound(AEncabezado)
                Campo = AEncabezado(i)
                Select Case Campo
                    Case "Fecha"
                        PosFecha = i
                    Case "Documento"
                        PosDocumento = i
                    Case "Valor"
                        PosValor = i
                    Case "Motivo"
                        PosDetalle = i
                        'Case "Tipo"
                        '   PosTipo = i
                        'Case "C/D"
                        'PosCD = i
                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)
            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                Try

                    aDatos = sr.ReadLine.Split(SDelimitador)
                    Try
                        DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)
                    Catch ex As Exception

                    End Try

                    IntDocumento = LTrim(aDatos(PosDocumento).ToString)
                    IntValor = LTrim(aDatos(PosValor).ToString)
                    IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
                    StrDetalle = LTrim(aDatos(PosDetalle).ToString)
                    Select Case StrDetalle
                        Case "0001"
                            StrDetalle = "CHEQUE DEVUELTO"
                        Case "0006"
                            StrDetalle = "TRASLADO DE FONDOS"
                        Case "0020"
                            StrDetalle = "COBRO EMPRESARIAL"
                        Case "0028"
                            StrDetalle = "PAGO DE NOMINA"
                        Case "0064"
                            StrDetalle = "COBRO DEPOSITOS LOCALES"
                        Case "0065"
                            StrDetalle = "COBRO PROCESO DE NOMINA"
                        Case "0067"
                            StrDetalle = "COBRO DNR"
                        Case "0068"
                            StrDetalle = "COBRO CONEXION PANTALLA"
                        Case Else
                            StrDetalle = StrDetalle

                    End Select
                    StrConcepto = LTrim(aDatos(PosTipo).ToString)
                    If StrConcepto <> "9999" Then
                        GrabaExtracto()
                    End If
                Catch ex As Exception

                End Try

            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As IOException
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
	End Sub
	''' <summary>
	''' Importación del archivo plano del Banco de Occidente
	''' </summary>
	''' <param name="ArchivoCsv">Ruta del archivo plano.</param>
	''' <remarks></remarks>
	Private Sub ImpOccidente(ByVal ArchivoCsv As String)

		Dim SDelimitador As String = ";"
		Dim aDatos() As String ' vector para el cvs   

		Try
			If File.Exists(ArchivoCsv) = False Then
				MsgBox("No se encontró el archivo: " & ArchivoCsv)
				Exit Sub
			End If

			Dim sr As New StreamReader(ArchivoCsv)


			Do While (sr.Peek >= 0)

				aDatos = sr.ReadLine.Split(SDelimitador)

				IntTipo = 0

				Dim Fecha1 As String = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(3).ToString, ".", "")
				DatFecha = Cl_FuncionesFecha.FechaDeTexto(Fecha1, 3)
				IntDocumento = LTrim(aDatos(16).ToString)
				IntValor = LTrim(aDatos(10).ToString)
				IntValor = Math.Round(IntValor, CInt(Decimales.EditValue))
				StrDetalle = LTrim(aDatos(24).ToString)

				IntTipo = 1

				If IntTipo > 0 Then
					GrabaExtracto()

				End If
			Loop
			sr.Close() ' cierra el streamReader   
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			MsgBox("Formato no Compatible")
		End Try
	End Sub

    Private Sub GrabaExtracto()

        Strsql = "INSERT INTO TblExtracto(IntEmpresa,IntAno,IntPeriodo,StrBanco,DatFecha,StrDocumento,StrConcepto,IntValor,StrDetalle)" & vbCrLf
        Strsql += " Values(" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += ",'" & Banco.TxtClave.Text & "'" & vbCrLf
        Strsql += ",'" & DatFecha & "'" & vbCrLf
        Strsql += ",'" & IntDocumento & "'" & vbCrLf
        Strsql += ",'" & StrConcepto & "'" & vbCrLf
        Strsql += "," & IntValor & vbCrLf
        Strsql += ",'" & StrDetalle & "'" & vbCrLf
        Strsql += ")" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub


    Private Sub Banco_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Banco.Load

    End Sub

    Private Sub Banco_TeclaEnter(ByVal Sender As Object) Handles Banco.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id"
            StrSql = StrSql & ",IntEmpresa as Empresa"
            StrSql = StrSql & ",IntAno as Ano"
            StrSql = StrSql & ",IntPeriodo as Periodo"
            StrSql = StrSql & ",StrBanco as Banco"
            StrSql = StrSql & ",DatFecha as Fecha"
            StrSql = StrSql & ",StrDocumento as Documento"
            'StrSql = StrSql & ",StrConcepto as Concepto"
            StrSql = StrSql & ",IntValor as Valor"
            StrSql = StrSql & ",StrDetalle as Detalle"
            StrSql = StrSql & " From TblExtracto "
            StrSql = StrSql & " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSql = StrSql & " And IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrSql = StrSql & " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
            StrSql = StrSql & " And StrBanco = '" & Banco.TxtClave.Text & "'"
            StrSql = StrSql & " Order By DatFecha"


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmd.ds.Tables("TB1").Columns("Banco").DefaultValue = Banco.TxtClave.Text
            With DgrDetalle.GridView1
                .Columns("Id").Visible = False
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Banco").Visible = False

                DgrDetalle.Formatogrid(False)

                .Columns("Valor").Width = 100
                .Columns("Detalle").Width = 250

                DgrDetalle.AltoAnchoGrid(560, 560, 15)
                '.Columns("Valor").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoValor1
                DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)
                DgrDetalle.PonerTotalGrid("Valor", 1)

            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub


    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        'cmd.GrabarGrid(DgrDetalle)
    End Sub

    Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        If e.KeyCode = Keys.F2 Then
            cmd.GrabarGrid()
        End If
    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        cmd.GrabarGrid()
    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGrid()
    End Sub

    Private Sub Formato_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboFormato.SelectedIndexChanged
        Select Case CboFormato.Text
            Case "Bancolombia", "BancolombiaLeg", "Bogota"
                HgiArchivo1.Archivos = "Separador por coma (*.csv)|*.csv|Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*"
            Case Else
                HgiArchivo1.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*"
        End Select
    End Sub
    
    Private Sub HgiArchivo1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiArchivo1.Load

    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class