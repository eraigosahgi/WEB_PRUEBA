Imports System.Text
Imports DevExpress.XtraEditors.DXErrorProvider
Imports DevExpress.XtraEditors
Imports VB = Microsoft.VisualBasic
Imports LibreriaGlobalHGInet
''' <summary>
''' Clase con funciones con cadenas de texto
''' </summary>
''' <remarks></remarks>

Public Class Cl_FuncionesTexto
    Public Structure CampoPlano
        Dim Valor As String
        Dim Tamano As Integer
        Dim Alin As Byte
        Dim Relleno As String
    End Structure

    ''' <summary>
    ''' !!! Funcion que encripta una cadena de caracteres
    ''' </summary>
    ''' <param name="Pass">String a convertir</param>
    ''' <relation></relation>
    ''' <returns>Cadena encriptada</returns> 
    ''' <remarks></remarks>
    Public Shared Function XEncripta(ByVal Pass As String) As String
        Dim Clave As String, i As Integer, Pass2 As String
        Dim CAR As String, Codigo As String
        Clave = "%*&/@#$A"
        'Clave = "@#$A"
        Pass2 = ""
        For i = 1 To Len(Pass)
            CAR = Mid(Pass, i, 1)
            Codigo = Mid(Clave, ((i - 1) Mod Len(Clave)) + 1, 1)
            Pass2 = Pass2 & Right("0" & Hex(Asc(Codigo) Xor Asc(CAR)), 2)
        Next i
        Return Pass2
    End Function

    ''' <summary>
    ''' !!! Función  para desencriptar una cadena de texto
    ''' </summary>
    ''' <param name="Pass">Cadena a desencriptar</param>
    ''' <relation></relation>
    ''' <returns>cadena desencriptada</returns>
    ''' <remarks></remarks>
    Public Shared Function XDesEncripta(ByVal Pass As String) As String
        Dim Clave As String, i As Integer, Pass2 As String
        Dim CAR As String, Codigo As String
        Dim j As Integer
        Clave = "%*&/@#$A"
        'Clave = "@#$A"
        Pass2 = ""
        j = 1
        For i = 1 To Len(Pass) Step 2
            CAR = Mid(Pass, i, 2)
            Codigo = Mid(Clave, ((j - 1) Mod Len(Clave)) + 1, 1)
            Pass2 = Pass2 & Chr(Asc(Codigo) Xor Val("&h" + CAR))
            j = j + 1
        Next i
        Return Pass2
    End Function

    ''' <summary>
    ''' !!! Funcion para validar que dos campos esten llenos
    ''' </summary>
    ''' <param name="campo1">Texto del campo 1</param>
    ''' <param name="campo2">Texto de campo 2</param>
    ''' <relation></relation>
    ''' <returns>bolean true o false</returns>
    ''' <remarks></remarks>
    Public Shared Function EstanLlenosCampos(ByVal campo1 As String, ByVal campo2 As String) As Boolean
        EstanLlenosCampos = True
        If Len(campo1) = 0 Or Len(campo2) = 0 Then
            EstanLlenosCampos = False
        ElseIf campo1 = "" Or campo2 = "" Then
            EstanLlenosCampos = False
        End If
    End Function

    ''' <summary>
	''' Extrae una palabra de un texto
    ''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <param name="PNumero">Número</param>
	''' <relation>Utilidades</relation>
	''' <returns>Palabra</returns>
    ''' <remarks></remarks>
    Public Shared Function ExtraerPalabra(ByVal PTexto As String, ByVal PNumero As Byte) As String
        Dim Palabra As String
        Dim j As Byte
        Dim Posicion As Byte
        Dim Palabras As Byte = 0
        Palabra = PTexto
        For j = 1 To PNumero - 1
            Posicion = InStr(Palabra, ",")
            If Posicion > 0 Then
                Palabra = Mid(Palabra, Posicion + 1)
                Palabras += 1
            End If
        Next
        Posicion = InStr(Palabra, ",")
        If Posicion > 0 Then
            Palabra = Mid(Palabra, 1, Posicion - 1)

        End If

        If Palabras = PNumero - 1 Then
            Return Palabra
        Else
            Return ""
        End If

    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PTexto"></param>
    ''' <param name="PNumero"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function XExtraerPalabra(ByVal PTexto As String, ByVal PNumero As Byte) As String
        Dim Palabra As String
        Dim j As Byte
        Dim Posicion As Byte
        Dim Palabras As Byte = 0
        Palabra = PTexto
        If PNumero = 1 Then
            Posicion = InStr(Palabra, ",")
            If Posicion > 0 Then
                Palabra = Mid(Palabra, 1, Posicion - 1)

            End If
        Else

            For j = 1 To PNumero
                Posicion = InStr(Palabra, ",")
                If Posicion > 0 Then
                    Palabra = Mid(Palabra, Posicion + 1)
                    Palabras += 1
                End If
            Next
        End If

        If Palabras = PNumero - 1 Then
            Return Palabra
        Else
            Return ""
        End If

    End Function

    ''' <summary>
	''' Valida que el campo tenga algo
    ''' </summary>
	''' <param name="campo1">Campo</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el campo tiene algo</returns>
    ''' <remarks></remarks>
    Public Shared Function EstallenoCampo(ByVal campo1 As String) As Boolean
        EstallenoCampo = True
        If Len(campo1) = 0 Then
            EstallenoCampo = False
        ElseIf campo1 = "" Then
            EstallenoCampo = False
        ElseIf campo1.Trim().Length = 0 Then
            EstallenoCampo = False
        End If
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="campo1"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function TieneEspaciosBlanco(ByVal campo1 As String) As Boolean
        TieneEspaciosBlanco = False
        If InStr(campo1, " ") > 0 Then
            TieneEspaciosBlanco = True
        End If
    End Function

    ''' <summary>
    ''' !!! Referencias: ValidarClavePpal(que no es usado)
    ''' </summary>
    ''' <param name="Ptexto"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function TieneEspaciosPf(ByVal PTexto As String) As Boolean
        TieneEspaciosPf = False
        If LTrim(RTrim(PTexto)) <> PTexto Then
            TieneEspaciosPf = True

        End If

    End Function
    Public Shared Function QuitaEspaciosPF(ByVal PTexto As String) As String

        QuitaEspaciosPF = LTrim(RTrim(PTexto))

    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="control"></param>
    ''' <param name="PPosicion"></param>
    ''' <param name="DxErrorProvider1"></param>
    ''' <param name="hginavegar1"></param>
    ''' <param name="cmd"></param>
    ''' <param name="BolValidar"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ValidarClavePpal(ByRef control As BaseEdit, ByVal PPosicion As Byte, ByRef DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, ByRef hginavegar1 As HgiNavegar, ByVal cmd As Cl_EjecutarSQL, ByRef BolValidar As Boolean) As Boolean
        ValidarClavePpal = False
        BolValidar = True
        Try
            DxErrorProvider1.SetError(control, "")
            DxErrorProvider1.SetIconAlignment(control, ErrorIconAlignment.BottomRight)
            If Cl_FuncionesTexto.TieneEspaciosPf(control.Text) Then
                DxErrorProvider1.SetError(control, "El campo no puede comenzar ni terminar con espacios en blanco", ErrorType.Critical)
                control.Focus()
                BolValidar = False
                Exit Function
            End If
            If Cl_FuncionesTexto.EstallenoCampo(control.Text) = False Then
                DxErrorProvider1.SetError(control, "El campo no puede estar vacio", ErrorType.Critical)
                control.Focus()
                BolValidar = False
                Exit Function
            End If

            If hginavegar1.Operacion = HgiNavegar.Accion.Editar Or hginavegar1.Operacion = HgiNavegar.Accion.Nuevo Then
                Dim busq As Integer
                busq = hginavegar1.Lector.Find(cmd.datos(PPosicion).nombre, control.Text)
                If busq >= 0 And hginavegar1.Lector.Position <> busq Then
                    DxErrorProvider1.SetError(control, "El registro ya existe", ErrorType.Critical)
                    control.Focus()
                    BolValidar = False
                End If
            End If
            ValidarClavePpal = BolValidar
        Catch ex As Exception


        End Try
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="control"></param>
    ''' <param name="DxErrorProvider1"></param>
    ''' <param name="BolValidar"></param>
    ''' <relation></relation>
    ''' <remarks></remarks>
    Public Shared Sub ValidarTexto(ByRef control As BaseEdit, ByRef DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, ByRef BolValidar As Boolean)

        BolValidar = True
        DxErrorProvider1.SetError(control, "")
        DxErrorProvider1.SetIconAlignment(control, ErrorIconAlignment.BottomRight)
        If Cl_FuncionesTexto.EstallenoCampo(control.Text) = False Then
            DxErrorProvider1.SetError(control, "El campo no puede estar vacio", ErrorType.Critical)
            control.Focus()
            BolValidar = False
            Exit Sub

        End If

        If control.Text.Contains(ChrW(31)) Then
            DxErrorProvider1.SetError(control, "No se puede usar caracter especial", ErrorType.Critical)
            control.Focus()
        End If
    End Sub

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="control"></param>
    ''' <param name="DxErrorProvider1"></param>
    ''' <param name="PStrTabla"></param>
    ''' <param name="PStrValor"></param>
    ''' <param name="PStrValor1"></param>
    ''' <param name="BolValidar"></param>
    ''' <param name="PBolConsulta"></param>
    ''' <param name="PBolGrid"></param>
    ''' <relation></relation>
    ''' <remarks></remarks>
    Public Shared Sub ValidarComboTabla(ByRef control As BaseEdit, ByRef DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, ByRef PStrTabla As String, ByVal PStrValor As String, ByVal PStrValor1 As String, ByRef BolValidar As Boolean, ByVal PBolConsulta As Boolean, ByVal PBolGrid As Boolean, ByVal PStrFormulario As String)
        Dim StrMsg As String = ""
        Dim Simbolo As String
        DxErrorProvider1.SetError(control, "")
        DxErrorProvider1.SetIconAlignment(control, ErrorIconAlignment.BottomRight)
        Dim Des As String = "Ok"
        Dim busq As Integer
        Dim bolMsjDefecto As Boolean

        'Select Case PStrTabla
        '    Case "TblPlanContable"
        '        If Cl_VariablesGlobales.ModoActual = 1 Then
        '            PStrTabla = "TblPlanContableNIIF"
        '        Else
        '            PStrTabla = "TblPlanContablePCGA"

        '        End If
        'End Select

        Des = Cl_Funciones.NombrexClave(PStrTabla, PStrValor, PStrValor1, "0", "")

        busq = Len(Des)
        If PStrValor = "0" Then
            If Cl_VariablesGlobales.BytPermiteDatoCeroTbl = 0 Then
                busq = 0
            End If
        End If

        If Len(PStrTabla) = 0 Then
            busq = 1

        End If

        If busq = 0 Then
            StrMsg = "Código No existe o no tiene permisos"
        End If

        Simbolo = Left(PStrValor, 1)
        If PBolConsulta Then
            'If Simbolo = "*" Or Simbolo = "?" Or Simbolo = "*V" Or Simbolo = "-" Then
            Select Case Simbolo
                Case "*", "*V", "(", ")", "-", ".", "=", ":"
                    BolValidar = True
                    Exit Sub
            End Select

        End If
        If PBolGrid Then
            BolValidar = True
            Exit Sub
        End If
        If PBolConsulta = False And busq > 0 Then
            Select Case PStrTabla
                Case "TblBodegas"
                    If Cl_FuncionesBD.GetBodegaCampoInteger(PStrValor, "intEstado") = 2 Then
                        StrMsg = "Bodega Inactiva"
                        busq = 0
                    End If
                Case "TblCCosto"
                    If Cl_FuncionesBD.GetCCostoCampoByte(PStrValor, "intEstado") = 0 Then
                        StrMsg = "Centro de Costo Inactivo"
                        busq = 0
                    End If

                Case "TblProductos"
                    If Cl_FuncionesBD.GetProductoCampoByte(PStrValor, "IntVigente") = 0 Then
                        StrMsg = "Producto Inactivo"
                        busq = 0
                    End If

                Case "TblSubCCosto"
                    If Cl_FuncionesBD.GetSubCCostoCampoByte(PStrValor, "intEstado") = 0 Then
                        StrMsg = "SubCentro de Costo Inactivo"
                        busq = 0
                    End If
                Case "TblSucursales"
                    If Cl_FuncionesBD.GetSucursalCampoByte(PStrValor, "intEstado") = 0 Then
                        StrMsg = "Sucursal Inactiva"
                        busq = 0
                    End If
                Case "TblTerceros"
                    If Cl_FuncionesBD.GetTerceroCampoByte(PStrValor, "intTEstado") = 0 Then
                        StrMsg = "Tercero Inactivo"
                        busq = 0
                    End If
                Case "TblVendedores"
                    If Cl_FuncionesBD.GetVendedorCampoByte(PStrValor, "intEstado") = 0 Then
                        StrMsg = "Vendedor Inactivo"
                        busq = 0
                    End If
                Case "TblVinculados"
                    If Cl_FuncionesBD.GetVinculadoCampoDouble(PStrValor1, PStrValor, "IntEstado") = 0 Then
                        StrMsg = "Dependencia Inactiva"
                        busq = 0
                    End If

            End Select
            bolMsjDefecto = True
        End If

        If PStrFormulario = "FrmImpLote" Then

            If PStrValor = "*" Then
                Exit Sub
            End If

            Dim TipoDoc As String = Cl_FuncionesBD.GetTransaccionCampoString(PStrValor, "IntCausacion")

            If TipoDoc <> 1 And Not IsNothing(TipoDoc) Then
                If busq = 0 Then
                    StrMsg = "La Transacción no es tipo Documento"
                End If
            End If

        End If
        If busq = 0 Then
            'Se valida el formulario en el que esta el campo y si esta marcado el parametro general
            If bolMsjDefecto = False Then
                If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntCreaMaestroPV") = True And (PStrFormulario = "FrmDocumentosPos" Or (PStrFormulario = "FrmDocumentos" And Cl_VariablesGlobales.IdAplicativo = 4)) Then
                    bolMsjDefecto = False
                ElseIf Cl_FuncionesBD.GetEmpresaCampoBoolean("IntCreaMaestroDoc") = True And (PStrFormulario = "FrmDocumentos" Or PStrFormulario = "FrmCausaciones") Then
                    bolMsjDefecto = False
                Else
                    bolMsjDefecto = True
                End If
            End If

            'Cuando el campo este vacio no se mostrara la opcion de crear el maestro
            If PStrValor = String.Empty Then
                bolMsjDefecto = True
                StrMsg = "Este campo no puede estar vacío"
            End If

            'Campos que no se pueden crear desde el documento
            Dim tablasNoValidas As String() = {
            "TblTransacciones",
            "TblFormasDePagoDian",
            "TblConceptosNotasDIAN",
            "TblConceptosDocAdicionalDIAN",
            "TblLocales",
            "TblTiposEvento"
            }

            If Array.IndexOf(tablasNoValidas, PStrTabla) >= 0 Then
                bolMsjDefecto = True
            End If

            'Se valida si se mostrará la opcion de crear el registro
            If bolMsjDefecto = False Then
                If Cl_FuncionesForms.MensajeInterrogacion("El registro " & PStrValor & " no existe." & vbCrLf & "¿Desea crearlo?", False) = DialogResult.Yes Then
                    Cl_VariablesGlobales.BolCrearMaestro = True
                    Select Case PStrTabla
                        Case "TblTerceros", "TblTercerosAux"
                            HGInetFormularios.CL_FuncionesFormulario.TblTercero_MostrarMaestro(PStrValor)

                        Case "TblVinculados"
                            Cl_FuncionesForms.MensajeAdvertencia("Las dependencias se deben crear desde el Maestro de Terceros.")

                        Case Else
                            Cl_Funciones.MostrarMaestro(PStrTabla, PStrValor)

                    End Select
                    Cl_VariablesGlobales.BolCrearMaestro = False
                    control.Text = 0
                    control.Text = PStrValor
                Else
                    control.Text = String.Empty
                End If
                control.Focus()
            Else
                DxErrorProvider1.SetError(control, StrMsg, ErrorType.Critical)
                control.Focus()
                BolValidar = False
            End If
        End If
    End Sub

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="Valor"></param>
    ''' <param name="esCorto"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function MontoEscrito1(ByVal Valor As Int64, Optional ByVal esCorto As Boolean = False) As String

        REM aUnidades  ' Unidades
        REM a1DecenasL ' Decenas Largo 10
        REM a1DecenasC ' Decenas Corto 10
        REM a2DecenasE ' Decenas Exact 20-90
        REM a2DecenasL ' Decenas Largo 20-90
        REM a2DecenasC ' Decenas Corto 20-90
        REM aCentenas  ' Centenas
        REM aMillares  ' Millares

        Dim aUnidades As String() = {"", "UNO", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE", "OCHO", "NUEVE"}
        Dim a1DecenasL As String() = {"DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE", "DIEZ Y SEIS", "DIEZ Y SIETE", "DIEZ Y OCHO", "DIEZ Y NUEVE"}
        Dim a1DecenasC As String() = {"DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE", "DIECISEIS", "DIECISIETE", "DIECIOCHO", "DIECINUEVE"}
        Dim a2DecenasE As String() = {"", "->ERROR<-", " VEINTE", " TREINTA", " CUARENTA", " CINCUENTA", " SESENTA", " SETENTA", " OCHENTA", " NOVENTA"}
        Dim a2DecenasL As String() = {"", " ->ERROR<-", " VEINTE Y ", " TREINTA Y ", " CUARENTA Y ", " CINCUENTA Y ", " SESENTA Y ", " SETENTA Y ", " OCHENTA Y ", " NOVENTA Y "}
        Dim a2DecenasC As String() = {"", " ->ERROR<-", " VEINTI", " TREINTI", " CUARENTI", " CINCUENTI", " SESENTI", " SETENTI", " OCHENTI", " NOVENTI"}
        Dim aCentenas As String() = {"", " CIENTO", " DOSCIENTOS", " TRESCIENTOS", " CUATROCIENTOS", " QUINIENTOS", " SEISCIENTOS", " SETECIENTOS", " OCHOCIENTOS", " NOVECIENTOS"}
        Dim aMillares As String() = {"", " MIL ", " MILLONES ", " MIL MILLONES ", " BILLONES ", " MIL BILLONES ", " TRILLONES ", " MIL TRILLONES ", " ->ERROR<-", " ->ERROR<-"}
        Dim aMoneda As String = " PESOS M/L"


        Dim CadenaFinal As String = ""
        Dim CadenaTemp As String = ""

        Dim Numero As Int64 = Valor
        Dim Millon As Integer = 0

        Dim Unidades As Integer
        Dim Decenas As Integer
        Dim Centenas As Integer

        Do While Numero > 0
            CadenaTemp = ""

            Unidades = CInt(Numero Mod 10)
            Decenas = CInt((Numero \ 10) Mod 10)
            Centenas = CInt((Numero \ 100) Mod 10)

            'Centenas
            If Centenas <> 0 Then
                If Centenas = 1 And Decenas + Unidades = 0 Then
                    CadenaTemp &= "CIEN"
                ElseIf Decenas + Unidades = 0 Then
                    CadenaTemp &= aCentenas(Centenas)
                Else
                    CadenaTemp &= aCentenas(Centenas) & " "
                End If
            End If

            'Decenas
            If Decenas <> 0 Then
                If esCorto Then
                    If Decenas = 1 Then
                        CadenaTemp &= a1DecenasC(Unidades)
                    ElseIf Unidades > 0 Then
                        CadenaTemp &= a2DecenasC(Decenas)
                    Else
                        CadenaTemp &= a2DecenasE(Decenas)
                    End If
                Else
                    If Decenas = 1 Then
                        CadenaTemp &= a1DecenasL(Unidades)
                    ElseIf Unidades > 0 Then
                        CadenaTemp &= a2DecenasL(Decenas)
                    Else
                        CadenaTemp &= a2DecenasE(Decenas)
                    End If
                End If
            End If

            'Unidades
            If Unidades <> 0 Then
                If Decenas <> 1 Then
                    If Unidades = 1 And Millon <> 0 Then
                        CadenaTemp &= "UN"
                    Else
                        CadenaTemp &= aUnidades(Unidades)
                    End If
                End If
            End If

            'Millares
            If Centenas + Decenas + Unidades <> 0 Then
                If Centenas + Decenas = 0 And Unidades = 1 And (Millon = 2 Or Millon = 4 Or Millon = 6) Then
                    Select Case Millon
                        Case Is = 2
                            CadenaTemp &= " MILLON "
                        Case Is = 4
                            CadenaTemp &= " BILLON "
                        Case Is = 6
                            CadenaTemp &= " TRILLON "
                    End Select
                Else
                    CadenaTemp &= aMillares(Millon)
                End If
            End If

            CadenaFinal = CadenaTemp & CadenaFinal
            Numero \= 1000
            Millon += 1
        Loop

        Return CadenaFinal & aMoneda
    End Function

    ''' <summary>
    ''' Calcula el dígito de verificación(DV) de un NIT
    ''' </summary>
    ''' <param name="PstrNit">NIT</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>Número dígito de verificación</returns>
    ''' <remarks></remarks>
    Public Shared Function Dv(ByVal PstrNit As String) As Byte
        Dim Pdigitos As Byte
        Dim j As Integer
        Pdigitos = 11
        Dim LarrNit(Pdigitos) As Object
        Dim MintValor1 As Double
        Dim MintValor2 As Double
        Dim MintValor3 As Double
        Dim MintValor4 As Double
        Dim MintValor5 As Double
        Dim MintValor6 As Double
        Dim LArrValores(Pdigitos) As Object
        If Len(PstrNit) > Pdigitos Then
            Dv = 0
            Exit Function
        End If
        If IsNumeric(PstrNit) = False Then
            Dv = 0
            Exit Function
        End If

        PstrNit = New String("0", Pdigitos - Len(PstrNit)) & PstrNit
        For j = 1 To Pdigitos
            LarrNit(j) = Val(Mid(PstrNit, j, 1))
        Next j
        LArrValores(1) = LarrNit(1) * 47
        LArrValores(2) = LarrNit(2) * 43
        LArrValores(3) = LarrNit(3) * 41
        LArrValores(4) = LarrNit(4) * 37
        LArrValores(5) = LarrNit(5) * 29
        LArrValores(6) = LarrNit(6) * 23
        LArrValores(7) = LarrNit(7) * 19
        LArrValores(8) = LarrNit(8) * 17
        LArrValores(9) = LarrNit(9) * 13
        LArrValores(10) = LarrNit(10) * 7
        LArrValores(11) = LarrNit(11) * 3
        MintValor1 = 0
        For j = 1 To 11
            MintValor1 = MintValor1 + LArrValores(j)
        Next j
        MintValor2 = MintValor1 / 11
        MintValor3 = Int(MintValor2)
        MintValor4 = MintValor3 * 11
        MintValor5 = MintValor1 - MintValor4
        Select Case MintValor5
            Case 0
                MintValor6 = 0
            Case 1
                MintValor6 = 1
            Case Else
                MintValor6 = 11 - MintValor5
        End Select
        Dv = MintValor6
    End Function


    ''' <summary>
    ''' Reemplaza un caracter por otro
    ''' </summary>
    ''' <param name="PstrDato">Texto</param>
    ''' <param name="PstrCaracter">Caracter a buscar</param>
    ''' <param name="PstrCambiarPor">Caracter a cambiar</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>Caracteres reemplazados</returns>
    ''' <remarks></remarks>
    Public Shared Function ReemplazaCaracter(ByVal PstrDato As String, ByVal PstrCaracter As String, ByVal PstrCambiarPor As String) As String
        ReemplazaCaracter = Nothing
        If Len(PstrDato) > 0 Then
            Try
                ReemplazaCaracter = Replace(PstrDato, PstrCaracter, PstrCambiarPor)
            Catch ex As Exception

            End Try

        End If
    End Function

    ''' <summary>
    ''' Quita saltos de línea de un texto
    ''' </summary>
    ''' <param name="texto">Texto</param>
    ''' <param name="caracterReemplazar">Caracter a reemplazar</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>Texto sin saltos de línea</returns>
    ''' <remarks></remarks>
    Public Shared Function quitarSaltosLinea(ByVal texto As String, ByVal caracterReemplazar As String) As String
        quitarSaltosLinea = Replace(Replace(texto, Chr(10), caracterReemplazar), Chr(13), caracterReemplazar)
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PstrDato"></param>
    ''' <param name="PstrCaracter"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function QuitaCaracteres(ByVal PstrDato As String, ByVal PstrCaracter() As String) As String
        QuitaCaracteres = Nothing
        Dim j As Integer
        For j = 0 To UBound(PstrCaracter)
            If Len(PstrDato) > 0 Then
                Try
                    PstrDato = Replace(PstrDato, PstrCaracter(j), "")
                Catch ex As Exception

                End Try

            End If
        Next j
        QuitaCaracteres = PstrDato
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PstrDato"></param>
    ''' <param name="PstrCaracter"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function BuscaCaracter(ByVal PstrDato As String, ByVal PstrCaracter As String) As Boolean

        Dim Posicion As Integer = 0
        If Len(PstrDato) > 0 Then
            Try
                Posicion = InStr(PstrDato, PstrCaracter)
            Catch ex As Exception

            End Try

        End If
        If Posicion > 0 Then
            Return True
        Else
            Return False

        End If
    End Function

    ''' <summary>
    ''' Obtiene los primeros nueve números del lado derecho de un texto
    ''' </summary>
    ''' <param name="PTexto">Texto</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>Nueve números</returns>
    ''' <remarks></remarks>
    Public Shared Function Solo9Numeros(ByVal PTexto As String) As String
        Dim VTexto
        Dim i As Integer
        Dim Car As String
        VTexto = ""
        For i = 1 To Len(PTexto)
            Car = Mid(PTexto, i, 1)

            If IsNumeric(Car) Then
                VTexto = VTexto & Car
            End If


        Next i
        Return Right(VTexto, 9)
    End Function

    ''' <summary>
    ''' Obtiene un valor double  de un texto
    ''' </summary>
    ''' <param name="PTexto">Texto</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>Nueve números</returns>
    ''' <remarks></remarks>
    Public Shared Function SoloValor(ByVal PTexto As String) As Double
        Dim VTexto
        Dim i As Integer
        Dim Car As String
        VTexto = ""
        For i = 1 To Len(PTexto)
            Car = Mid(PTexto, i, 1)

            If IsNumeric(Car) Then
                VTexto = VTexto & Car
            End If

            If Car = "." Then
                VTexto = VTexto & Car
            End If


        Next i
        Return CDbl(VTexto)
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PTexto"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function SoloNumerosYLetras(ByVal PTexto As String) As String
        Dim VTexto
        Dim i As Integer
        Dim Car As String
        VTexto = ""
        For i = 1 To Len(PTexto)
            Car = Mid(PTexto, i, 1)
            If Char.IsLetterOrDigit(Car) Then
                VTexto = VTexto & Car
            Else
            End If
        Next i
        Return Right(VTexto, 9)
    End Function

    ''' <summary>
    ''' Evalúa caracteres especiales de un texto
    ''' </summary>
    ''' <param name="PTexto">Texto</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>True si el texto posee caracteres especiales ("-", "/", ".")</returns>
    ''' <remarks><see>
    '''    Cl_Funciones
    ''' </see></remarks>
    Public Shared Function TieneCaracteresEspeciales(ByVal PTexto As String) As Boolean
        Dim i As Integer
        Dim Car As String
        Dim caracteres() As String = {"-", "/", "."}

        Try
            TieneCaracteresEspeciales = False
            For i = 1 To Len(PTexto)
                Car = Mid(PTexto, i, 1)
                If Char.IsLetterOrDigit(Car) Then
                Else

                    If Array.IndexOf(caracteres, Car) >= 0 Then
                    Else
                        TieneCaracteresEspeciales = True
                    End If

                End If


            Next i
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try






    End Function
    Public Shared Function ValidaTextoEnArray(ByVal PTexto As String, PArray As String()) As Boolean


        Dim Posicion As Integer
        Posicion = Array.IndexOf(PArray, PTexto)
        If Posicion < 0 Then
            ValidaTextoEnArray = False
        Else
            ValidaTextoEnArray = True
        End If





    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="Pcampo"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FormateaCampoSimple(ByVal Pcampo As CampoPlano) As String
        Dim Palabra As String = Pcampo.Valor
        Dim LongPalabra As Integer = Pcampo.Tamano
        If Len(Palabra) >= LongPalabra Then
            Palabra = Mid(Palabra, 1, LongPalabra)
        End If
        Return Palabra


    End Function

    ''' <summary>
    ''' ??? Formatea campo
    ''' </summary>
    ''' <param name="Pcampo">Campo</param>
    ''' <relation>Utilidades</relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FormateaCampo(ByVal Pcampo As CampoPlano) As String
        Dim llenado As String = ""
        Dim i As Integer
        Dim Palabra As String = Pcampo.Valor
        Dim LongPalabra As Integer = Pcampo.Tamano
        Dim Caracter As String
        Dim Alineacion As Byte = Pcampo.Alin
        If LongPalabra = 0 Then
            Return Palabra

        End If
        If Len(Palabra) >= LongPalabra Then
            Palabra = Mid(Palabra, 1, LongPalabra)
            Return Palabra
        End If
        If Palabra Is Nothing Then
            Palabra = ""


        End If
        If Pcampo.Relleno = "" Then
            Caracter = "0"
            Select Case Pcampo.Alin
                Case 0, 2
                    Caracter = " "
                Case 1
                    Caracter = "0"
            End Select

        Else
            Caracter = Pcampo.Relleno
        End If

        For i = 1 To LongPalabra - Len(Palabra)
            llenado = llenado & Caracter
        Next i
        Select Case Alineacion
            Case 0
                Palabra = Palabra & llenado
            Case 1, 2
                Palabra = llenado & Palabra
        End Select

        Return Palabra

    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="sEntrada"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function CadenaSinCeros(ByVal sEntrada As String) As String
        Dim j As Integer
        Dim sIntermedio As String = ""
        For j = 1 To Len(sEntrada)
            If Mid(sEntrada, j, 1) <> "0" Then
                sIntermedio = Mid(sEntrada, j)
                Exit For
            End If
        Next
        CadenaSinCeros = sIntermedio
    End Function
    ''' <summary>
    ''' Se valida el email con la funcion de libreria global
    ''' </summary>
    ''' <param name="email"></param>
    ''' <returns></returns>
    Public Shared Function ValidaEmail(ByVal email As String) As Boolean

        Return Formato.Texto.ValidarExpresion(Enumerables.TipoExpresion.Email, email)

    End Function

    'Public Shared Function ValidaEmail(ByVal email As String) As Boolean
    '    Dim Pr As String
    '    Pr = "^[\w._%-]+@[\w.-]+\.[a-zA-Z]{2,4}$"
    '    'Pr = "^(?<user>[^@]+)@(?<host>.+)$"
    '    Dim emailRegex As New System.Text.RegularExpressions.Regex(Pr)
    '    Dim emailMatch As System.Text.RegularExpressions.Match = emailRegex.Match(email)
    '    Return emailMatch.Success
    'End Function

End Class
