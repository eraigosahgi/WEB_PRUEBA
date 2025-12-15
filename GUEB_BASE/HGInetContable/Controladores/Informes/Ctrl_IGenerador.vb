Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IGenerador
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure

    Private Forma As FrmIGenerador
    Dim StrCondicion1 As String = ""
    Dim StrCondicion2a As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim StrPeriodo As String
    Dim Nivel As Integer
    Dim DigitosNivel As Integer
    Dim LineaAV1 As String
    



    Sub New(ByVal _forma As FrmIGenerador)
        Forma = _forma
    End Sub



    ''' <summary>
    ''' Generar el respectivo informe
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub GenerarInforme()
        Dim Strsql As String = ""
        Dim StrsqlAv As String = ""
        Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Dim Pinforme As String
        




        
        
        Try


            'Dim PCampo1 As Byte


            Pinforme = Cl_Funciones.ConsultarCodigo("TblInformes", Forma.Informe.CboInforme.Text, "", "", "StrDescripcion")

            If Pinforme = "" Then
                Cl_FuncionesForms.MensajeCritico("Debe Seleccionar un Informe")
                Forma.Informe.CboInforme.Focus()
                Exit Sub
            End If

            DigitosNivel = Cl_FuncionesBD.GetInformeCampoString(Pinforme, "IntDigitos")
            LineaAV1 = Cl_FuncionesBD.GetInformeCampoString(Pinforme, "StrLineaPor")
            Nivel = CInt(Forma.CboNivel.Text) * DigitosNivel

            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            IntExpresado = 1
            Select Case Forma.ExpresadoEn.Text
                Case "Miles"
                    IntExpresado = 1000
                Case "Millones"
                    IntExpresado = 1000000
            End Select

            Dim Campo1 As Cl_FuncionesBD.CampoInfo
            Dim Campo2 As Cl_FuncionesBD.CampoInfo
            Campo1.Muestra = Forma.ChkColumna1.Checked
            Campo1.Ano = Forma.CboAno1.EditValue
            Campo1.Periodo = Forma.CboPeriodo1.EditValue
            Campo1.PerAcum = Forma.CboPA1.Text
            Campo1.Fuente = Forma.CboFuente1A.Text

            Campo2.Muestra = Forma.ChkColumna2.Checked
            Campo2.Ano = Forma.CboAno2.EditValue
            Campo2.Periodo = Forma.CboPeriodo2.EditValue
            Campo2.PerAcum = Forma.CboPA2.Text
            Campo2.Fuente = Forma.CboFuente2A.Text



            Try
                If Forma.RgTipoInforme.EditValue = 1 Then
                    Dim Periodos(2) As String
            




                    Periodos(1) = Forma.CboAno1.Text & Forma.CboPeriodo1.Text
                    Periodos(2) = Forma.CboAno2.Text & Forma.CboPeriodo2.Text
                    Cl_FuncionesBD.CargarDatosInforme(Pinforme, 1, Forma.CboIntervalo.EditValue, Forma.RgAgrupacion.EditValue, Forma.ChkSucursal.Checked, Forma.ChkCcosto.Checked, Forma.ChkSubCcosto.Checked, Forma.TblSucursal, Forma.TblCcosto, Forma.TblSubCCosto, False, Date.Now, Date.Now, Campo1, Campo2, True, Forma.TblIndicador1.TxtClave.Text)
                    SqlInformePeriodos(Strsql, StrsqlAv, Forma.RgAgrupacion.EditValue, Forma.ChkSucursal.Checked, Forma.ChkCcosto.Checked, Forma.ChkSubCcosto.Checked, Forma.TblSucursal, Periodos, Forma.TblIndicador1.TxtClave.Text)
                    ImprimirInformePeriodos(Pinforme, Strsql, StrsqlAv, Forma.RgAgrupacion.EditValue, Forma.ChkSucursal.Checked, Forma.ChkCcosto.Checked, Forma.ChkSubCcosto.Checked, Forma.TblSucursal, Fuente, Tamano, Periodos)

                Else
                    

                    Dim Periodos(12) As String
                    For j = 1 To 12
                        Periodos(j) = j
                    Next
                    Campo1.Periodo = 0
                    Cl_FuncionesBD.CargarDatosInforme(Pinforme, 2, Forma.CboIntervalo.EditValue, Forma.RgAgrupacion.EditValue, Forma.ChkSucursal.Checked, Forma.ChkCcosto.Checked, Forma.ChkSubCcosto.Checked, Forma.TblSucursal, Forma.TblCcosto, Forma.TblSubCCosto, True, Forma.CboAno1.Text & "-01-01", Forma.CboAno1.Text & "-12-31", Campo1, Campo2, True, Forma.TblIndicador1.TxtClave.Text)
                    Strsql = SqlInformeAno(Forma.RgAgrupacion.EditValue, Forma.ChkSucursal.Checked, Forma.ChkCcosto.Checked, Forma.ChkSubCcosto.Checked, Forma.TblSucursal, Periodos, Forma.TblIndicador1.TxtClave.Text)
                    ImprimirInformeAno(Pinforme, Strsql, Forma.RgAgrupacion.EditValue, Forma.ChkSucursal.Checked, Forma.ChkCcosto.Checked, Forma.ChkSubCcosto.Checked, Forma.TblSucursal, Fuente, Tamano, Periodos)
                End If

            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Catch ex As Exception

        End Try
    End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Select Case Pinforme
            Case "Balance de Prueba"
                Grupo.AGrupoRep(1).Campo = "Nivel1"
                Grupo.AGrupoRep(1).Muestra = True
                Grupo.AGrupoRep(1).Texto = "*"

                Grupo.AGrupoRep(2).Campo = "Nivel2"
                Grupo.AGrupoRep(2).Muestra = True
                Grupo.AGrupoRep(2).Texto = "*"

                Grupo.AGrupoRep(3).Campo = "Nivel3"
                Grupo.AGrupoRep(3).Muestra = True
                Grupo.AGrupoRep(3).Texto = "*"

                Grupo.AGrupoRep(4).Campo = "Cuenta"
                Grupo.AGrupoRep(4).Muestra = True
                Grupo.AGrupoRep(4).Texto = "*"

            Case "Auxiliar"
                Grupo.AGrupoRep(1).Campo = "Nivel1"
                Grupo.AGrupoRep(1).Muestra = True
                Grupo.AGrupoRep(1).Texto = "*"

                Grupo.AGrupoRep(2).Campo = "Nivel2"
                Grupo.AGrupoRep(2).Muestra = True
                Grupo.AGrupoRep(2).Texto = "*"

                Grupo.AGrupoRep(3).Campo = "Nivel3"
                Grupo.AGrupoRep(3).Muestra = True
                Grupo.AGrupoRep(3).Texto = "*"

                Grupo.AGrupoRep(4).Campo = "Cuenta"
                Grupo.AGrupoRep(4).Muestra = True
                Grupo.AGrupoRep(4).Texto = "*"

                Grupo.AGrupoRep(5).Campo = "Tercero"
                Grupo.AGrupoRep(5).Muestra = True
                Grupo.AGrupoRep(5).Texto = "*"

                Grupo.AGrupoRep(6).Campo = "Documento"
                Grupo.AGrupoRep(6).Muestra = True
                Grupo.AGrupoRep(6).Texto = "*"




        End Select
    End Sub
    Private Sub ImprimirInformePeriodos(ByVal Pinforme As Integer, ByVal PStrSql As String, ByVal PStrSqlAv As String, ByVal PAgrupado As Integer, ByVal PSucursal As Boolean, ByVal PCcosto As Boolean, ByVal PSubCcosto As Boolean, ByVal pCombo As HgiComboTabla, ByVal PFuente As String, ByVal PTamano As Double, ByVal Pperiodos() As String)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim LonDes As Integer
        Dim LonCol1 As Integer = 0
        Dim LonCol2 As Integer = 0
        Dim LonAV1 As Integer = 0
        Dim LonAV2 As Integer = 0
        Dim LonAh1 As Integer = 0
        Dim LonVar As Integer = 0
        Dim LonNota As Integer = 0
        Dim ColumnaValor As Integer = 0

        Try



            LonDes = 800
            LonNota = 0
            If Forma.ChkColumna1.Checked Then
                LonCol1 = 100
                LonDes = LonDes - 100
            End If
            If Forma.ChkColumna2.Checked Then
                LonCol2 = 100
                LonDes = LonDes - 100
            End If
            If Forma.ChkAH.Checked Then
                LonAh1 = 100
                LonDes = LonDes - 100
            End If
            If Forma.ChkAV1.Checked Then
                LonAV1 = 60
                LonDes = LonDes - 60
            End If
            If Forma.ChkAV2.Checked Then
                LonAV2 = 60
                LonDes = LonDes - 60
            End If
            If Forma.ChkVariacion.Checked Then
                LonVar = 100
                LonDes = LonDes - 100
            End If

            If Forma.ChkMuestraNotas.Checked Then
                LonNota = 50
            End If


            LonDes = LonDes - LonNota


            Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
            Dim VCamposT(3) As Cl_VariablesGlobales.CamposInf
            Dim VCamposNotas(3) As Cl_VariablesGlobales.CamposInf
            Informe.SetAnchoCampo(VCampos, 1, 0)
            Informe.SetAnchoCampo(VCampos, 2, LonDes)
            Informe.SetAnchoCampo(VCampos, 3, LonNota)
            Informe.SetAnchoCampo(VCampos, 4, LonCol1)
            Informe.SetAnchoCampo(VCampos, 5, LonAV1)
            Informe.SetAnchoCampo(VCampos, 6, LonCol2)
            Informe.SetAnchoCampo(VCampos, 7, LonAV2)
            Informe.SetAnchoCampo(VCampos, 8, LonAh1)
            Informe.SetAnchoCampo(VCampos, 9, LonVar)

            VCamposT(0).Izquierda = 0
            VCamposT(0).Ancho = Forma.SpnMargen.EditValue

            Informe.SetAnchoCampo(VCamposT, 1, Forma.SpnAncho.EditValue)
            Informe.SetAnchoCampo(VCamposT, 2, Forma.SpnAncho.EditValue)
            Informe.SetAnchoCampo(VCamposT, 3, Forma.SpnAncho.EditValue)

            Informe.SetAnchoCampo(VCamposNotas, 1, 780)
            Informe.SetAnchoCampo(VCamposNotas, 2, 200)
            Informe.SetAnchoCampo(VCamposNotas, 3, 200)









            PstrInforme = Forma.Informe.Titulo.Text
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            If IntExpresado > 1 Then
                PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
            End If
            PstrInforme = UCase(PstrInforme)
            PstrCaracteristicas = UCase(PstrCaracteristicas)





            Dim Cmd1 As Cl_EjecutarSQL
            Dim CmdAV As Cl_EjecutarSQL
            Dim CmdNotas As Cl_EjecutarSQL
            Dim SqlNotas As String

            Dim Lector As DataTable
            Dim LectorAv As DataTable
            Dim LectorNotas As DataTable

            SqlNotas = "Select StrNota as Nota" & vbCrLf
            SqlNotas += ",StrTitulo as Titulo" & vbCrLf
            SqlNotas += ",StrDescripcion as Descripcion" & vbCrLf
            SqlNotas += "From TblNotasEF" & vbCrLf
            SqlNotas += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            SqlNotas += "And  IntInforme = " & Pinforme


            Cmd1 = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd1.SelectSql(PStrSql)

            CmdNotas = New Cl_EjecutarSQL(1)
            LectorNotas = New DataTable
            LectorNotas = CmdNotas.SelectSql(SqlNotas)


            CmdAV = New Cl_EjecutarSQL(1)
            LectorAv = New DataTable
            LectorAv = CmdAV.SelectSql(PStrSqlAv)
            Dim J As Integer
            Dim Codigo As String
            Dim Descripcion1 As String
            Dim Valor1a As String
            Dim Valor2 As String
            Dim Valor3 As String
            Dim Valor4 As String
            Dim Valor5 As String
            Dim Valor6 As String
            Dim Pnegrilla As Boolean = False
            Dim SucursalDes As String = ""
            Dim Sucursal As String
            Dim SucursalAnt As String = ""

            Dim ccosto As String = ""
            Dim ccostoAnt As String = ""
            Dim ccostoDes As String = ""

            Dim subccosto As String = ""
            Dim SubCccostoAnt As String = ""
            Dim SubCcostoDes As String = ""
            Dim AgrupaPpal As Integer

            Dim PValor1 As Double
            Dim PValor2 As Double
            Dim PValor3 As Double
            Dim PValor4 As Double
            Dim PValAV1a As Double
            Dim PValAV2 As Double
            Dim PValor5a As Double
            Dim PValor6 As Double
            Dim FormatoI As String
            Dim FormatoL, Formato As String
            Dim Notas As String
            Dim ColorLinea As System.Drawing.Color = Cl_VariablesGlobales.ColorIFondo
            Dim ColorPar As System.Drawing.Color = Cl_VariablesGlobales.ColorIFondo





            FormatoI = Cl_FuncionesBD.GetInformeCampoString(Pinforme, "StrFormato")

            If PCcosto = True Then
                ColumnaValor += 1
            End If

            If PSubCcosto = True Then
                ColumnaValor += 1
            End If

            J = 0
            For J = 0 To LectorAv.Rows.Count - 1
                'Sucursal = LectorAv.Rows(J)("Sucursal")
                'Codigo = LectorAv.Rows(J)("Linea")
                'Descripcion = LectorAv.Rows(J)("Descripcion")
                'FormatoL = LectorAv.Rows(J)("Formato")
                Try
                    PValAV1a = LectorAv.Rows(J)(5 + ColumnaValor)
                Catch ex As Exception
                    PValAV1a = 0
                End Try

                Try
                    PValAV2 = LectorAv.Rows(J)(6 + ColumnaValor)
                Catch ex As Exception
                    PValAV2 = 0
                End Try
            Next J

            ColumnaValor -= ColumnaValor

            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Try
                    Sucursal = "0"

                    If PSubCcosto = True Then
                        Sucursal = Lector.Rows(J)("SubCcosto")
                    End If

                    If PCcosto = True Then
                        Sucursal = Lector.Rows(J)("Ccosto")
                    End If

                    If PSucursal = True Then
                        Sucursal = Lector.Rows(J)("Sucursal")
                    End If

                    If Sucursal <> SucursalAnt Then
                        If SucursalAnt <> "" Then
                            If Forma.ChkFirmas.Checked Then
                                PintArr = PintArr + Forma.SpnEspacio.EditValue

                                Informe.LlenarArr(VCamposT(1), Forma.TxtFirma1.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                                Informe.LlenarArr(VCamposT(2), Forma.TxtFirma2A.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                                If Forma.ChkRevFiscal.Checked Then
                                    Informe.LlenarArr(VCamposT(3), Forma.TxtFirma3.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                                End If


                            End If
                            Informe.CrearDetalle1("Detalle", True, Informe.ACampos)
                            Informe.MostrarInformeSimple()
                        End If
                        Informe.CrearInforme("", PstrInforme)


                        Array.Resize(Informe.ACampos, 0)
                        PintAlto = 15
                        PintArr = 82


                        '    Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, colorlineaTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(3), "NOTAS", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        If Forma.ChkColumna1.Checked Then
                            Informe.LlenarArr(VCampos(4), Forma.CboFuente1A.Text & "/" & Left(Forma.CboPA1.Text, 3), PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkAV1.Checked Then
                            Informe.LlenarArr(VCampos(5), "ANALISIS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkColumna2.Checked Then
                            Informe.LlenarArr(VCampos(6), Forma.CboFuente2A.Text & "/" & Left(Forma.CboPA2.Text, 3), PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkAV2.Checked Then
                            Informe.LlenarArr(VCampos(7), "ANALISIS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkAH.Checked Then
                            Informe.LlenarArr(VCampos(8), "ANALISIS HOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkVariacion.Checked Then
                            Informe.LlenarArr(VCampos(9), "VARIACION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If

                        PintArr = PintArr + 15

                        Informe.LlenarArr(VCampos(2), Forma.CboIntervalo.Text, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                        If Forma.ChkColumna1.Checked Then
                            Informe.LlenarArr(VCampos(4), Forma.CboPeriodo1.Text & " DE " & Forma.CboAno1.Text, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkAV1.Checked Then
                            Informe.LlenarArr(VCampos(5), "VERT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkColumna2.Checked Then
                            Informe.LlenarArr(VCampos(6), Forma.CboPeriodo2.Text & " DE " & Forma.CboAno2.Text, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkAV2.Checked Then
                            Informe.LlenarArr(VCampos(7), "VERT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                        If Forma.ChkAH.Checked Then
                            Informe.LlenarArr(VCampos(8), UCase(Forma.RgAh.Properties.Items(Forma.RgAh.SelectedIndex).Description), PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If

                        Informe.CrearEnc("Encabezado", 10, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

                        Array.Resize(Informe.ACampos, 0)
                        PintAlto = 15
                        PintArr = 0

                        If Forma.ChkTrama.Checked Then
                            ColorPar = Cl_VariablesGlobales.ColorIFondoPar
                        End If


                        If PAgrupado = 2 Then

                            If PSubCcosto = True Then
                                SucursalDes = "SUB C.COSTO " & "  " & Sucursal & "  " & Cl_FuncionesBD.GetSubCCostoCampoString(Sucursal, "StrDescripcion")
                                AgrupaPpal = 3
                            End If

                            If PCcosto = True Then
                                SucursalDes = "C.COSTO " & "  " & Sucursal & "  " & Cl_FuncionesBD.GetCCostoCampoString(Sucursal, "StrDescripcion")
                                AgrupaPpal = 2
                            End If

                            If PSucursal = True Then
                                SucursalDes = "SUCURSAL " & "  " & Sucursal & "  " & Cl_FuncionesBD.GetSucursalCampoString(Sucursal, "StrDescripcion")
                                AgrupaPpal = 1
                            End If

                            Informe.LlenarArr(VCampos(2), SucursalDes, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 1, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            PintArr = PintArr + 15
                            ccostoAnt = ""
                        End If
                    End If
                    SucursalAnt = Sucursal

                    If PAgrupado = 2 Then

                        If PCcosto = True And AgrupaPpal <> 2 Then
                            ccosto = Lector.Rows(J)("CCosto")

                            If ccosto <> ccostoAnt Then
                                PintArr = PintArr + 15
                                ccostoDes = "C.COSTO " & "  " & ccosto & "  " & Cl_FuncionesBD.GetCCostoCampoString(ccosto, "StrDescripcion")
                                Informe.LlenarArr(VCampos(2), ccostoDes, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 1, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                                If PSubCcosto = True Then
                                    PintArr = PintArr + 15
                                End If
                                SubCccostoAnt = ""
                            End If
                        End If

                        If PSubCcosto = True And AgrupaPpal <> 3 Then
                            subccosto = Lector.Rows(J)("SubCCosto")

                            If subccosto <> SubCccostoAnt Then
                                PintArr = PintArr + 15
                                SubCcostoDes = "SUB C.COSTO " & "  " & subccosto & "  " & Cl_FuncionesBD.GetSubCCostoCampoString(subccosto, "StrDescripcion")
                                Informe.LlenarArr(VCampos(2), SubCcostoDes, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 1, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            End If
                        End If

                    End If

                    If ColorLinea = ColorPar Then
                        ColorLinea = Cl_VariablesGlobales.ColorIFondo
                    Else
                        ColorLinea = ColorPar
                    End If
                    Pnegrilla = False
                    Codigo = Lector.Rows(J)("Linea")
                    Descripcion1 = Lector.Rows(J)("Descripcion")
                    Try
                        Notas = Lector.Rows(J)("Notas")
                    Catch ex As Exception
                        Notas = ""
                    End Try

                    FormatoL = Lector.Rows(J)("Formato")

                    If PCcosto = True Then
                        ColumnaValor += 1
                    End If

                    If PSubCcosto = True Then
                        ColumnaValor += 1
                    End If

                    Try
                        PValor1 = Lector.Rows(J)(5 + ColumnaValor)
                    Catch ex As Exception
                        PValor1 = 0
                    End Try
                    Try
                        PValor2 = Lector.Rows(J)(6 + ColumnaValor)
                    Catch ex As Exception
                        PValor2 = 0
                    End Try

                    ColumnaValor -= ColumnaValor

                    PValor4 = PValor2 - PValor1
                    Try
                        If Forma.RgAh.EditValue = 1 Then
                            PValor3 = Math.Abs(PValor4 / PValor1)
                            'PValor3 = (PValor4 / PValor1)
                        Else
                            PValor3 = (PValor2 / PValor1)
                        End If
                        If PValor4 < 0 Then
                            PValor3 = PValor3 * -1
                        End If
                        If PValAV1a <> 0 Then
                            PValor5a = (PValor1 / PValAV1a)
                        Else
                            PValor5a = 0
                        End If

                        If PValAV2 <> 0 Then
                            PValor6 = (PValor2 / PValAV2)
                        Else
                            PValor6 = 0
                        End If



                    Catch ex As Exception
                        PValor3 = 0
                    End Try
                    If PValor1 = 0 Then
                        PValor3 = 0
                    End If

                    'If PValor1 = 0 And PValor2 = 0 Then
                    'PValor3a = 0
                    'End If

                    If Len(FormatoL) > 0 Then
                        Formato = FormatoL
                    Else
                        Formato = FormatoI

                    End If


                    'Valor1 = Format(PValor1, "#,###.00")
                    'Valor2 = Format(PValor2, "#,###.00")
                    'Valor3 = Format(PValor3, "#,###.00")
                    'Valor4 = Format(PValor4, "#,###.00")

                    Valor1a = Format(PValor1, Formato)
                    Valor2 = Format(PValor2, Formato)
                    Valor3 = Format(PValor3, "p2")
                    Valor4 = Format(PValor4, Formato)
                    Valor5 = Format(PValor5a, "p2")
                    Valor6 = Format(PValor6, "p2")
                    If PValor1 = 0 Or PValor2 = 0 Then
                        Valor3 = ""
                    End If



                    If Len(Codigo) < Nivel Then
                        If Len(Codigo) < 4 * DigitosNivel Then
                            PintArr = PintArr + 15
                            Pnegrilla = True
                            ColorLinea = ColorPar
                        End If

                    End If

                    Descripcion1 = Space(Len(Codigo)) & Descripcion1
                    '       Informe.LlenarArr(VCampos(1), Codigo, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, colorlinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(2), Descripcion1, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(3), Notas, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    If Forma.ChkColumna1.Checked Then
                        Informe.LlenarArr(VCampos(4), Valor1a, PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                    End If
                    If Forma.ChkAV1.Checked Then
                        Informe.LlenarArr(VCampos(5), Valor5, PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    End If
                    If Forma.ChkColumna2.Checked Then
                        Informe.LlenarArr(VCampos(6), Valor2, PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    End If
                    If Forma.ChkAV2.Checked Then
                        Informe.LlenarArr(VCampos(7), Valor6, PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    End If
                    If Forma.ChkAH.Checked Then
                        Informe.LlenarArr(VCampos(8), Valor3, PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    End If
                    If Forma.ChkVariacion.Checked Then
                        Informe.LlenarArr(VCampos(9), Valor4, PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    End If
                    PintArr = PintArr + 15
                    SubCccostoAnt = subccosto
                    ccostoAnt = ccosto
                Catch ex As Exception

                End Try
            Next J
            If Lector.Rows.Count > 0 Then
                If Forma.ChkFirmas.Checked Then
                    PintArr = PintArr + Forma.SpnEspacio.EditValue
                    Informe.LlenarArr(VCamposT(1), Forma.TxtFirma1.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                    Informe.LlenarArr(VCamposT(2), Forma.TxtFirma2A.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                    If Forma.ChkRevFiscal.Checked Then
                        Informe.LlenarArr(VCamposT(3), Forma.TxtFirma3.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                    End If
                End If


                If Forma.ChkIncluyeNotas.Checked Then




                    Dim NumNota As String
                    Dim TitNota As String
                    Dim DesNota As String



                    If LectorNotas.Rows.Count > 0 Then
                        PintArr = PintArr + 15
                        Informe.LlenarArr(VCamposNotas(1), "SALTO DE PAGINA", PintArr, PintAlto, 10, 0, 4, 0, PFuente, PTamano, True, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCamposNotas(1), "NOTAS A LOS ESTADOS FINANCIEROS ", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        PintArr = PintArr + 30
                    End If
                    J = 0
                    For J = 0 To LectorNotas.Rows.Count - 1
                        Try


                            NumNota = LectorNotas.Rows(J)("Nota")
                            TitNota = LectorNotas.Rows(J)("Titulo")
                            DesNota = LectorNotas.Rows(J)("Descripcion")


                            PintArr = PintArr + 15

                            Informe.LlenarArr(VCamposNotas(1), "NOTA  " & NumNota & "   " & TitNota, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            PintArr = PintArr + 15
                            Informe.LlenarArr(VCamposNotas(1), DesNota, PintArr, PintAlto, 0, 0, 3, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, True, True)

                            PintArr = PintArr + 15

                        Catch ex As Exception

                        End Try
                    Next J

                End If


                Informe.CrearDetalle1("Detalle", True, Informe.ACampos)
                Informe.MostrarInformeScript()

            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Function SqlInformePeriodos(ByRef Psql As String, ByRef PSqlAV As String, ByVal PAgrupado As Integer, ByVal PSucursal As Boolean, ByVal PCcosto As Boolean, ByVal PSubCcosto As Boolean, ByVal pCombo As HgiComboTabla, ByVal Pperiodos() As String, Pindicador As String) As String
        Dim Strsql As String
        Dim Intervalo1 As Byte = 1
        Dim Valor1 As String = "Valor1"
        Dim Valor2 As String = "Valor2"
        Dim Ano1 As Integer = 0
        Dim Periodo1 As Integer = 0
        Dim StrHav As String = ""
        Dim Variable1 As Integer = 1
        Dim Variable2 As Integer = 1


        Intervalo1 = Forma.CboIntervalo.EditValue
        If Pindicador <> "0" Then
            Strsql = "select sum(Valor) from TmpInforme2" & vbCrLf
            Strsql += "Where tipo = 1" & vbCrLf
            Strsql += "and usuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            Variable1 = Cl_FuncionesBD.GetSql(Strsql)
            Strsql = "select sum(Valor) from TmpInforme2" & vbCrLf
            Strsql += "Where tipo = 2" & vbCrLf
            Strsql += "and usuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            Variable2 = Cl_FuncionesBD.GetSql(Strsql)

        End If




        StrCondicion1 = " Where TmpInforme.Usuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        '731304 - Se sube a 5 para que se tome en cuenta el nivel 4 del informe
        If Nivel < 4 * DigitosNivel Then
            StrCondicion1 += "And len(TmpInforme.Linea) <= " & Nivel & vbCrLf
        End If
        'StrCondicion += "And (TmpInforme.Visible = 2  or (TmpInforme.Visible = 1 and (Valor <> 0 or ValorA <> 0)))" & vbCrLf






        Strsql = "SELECT TmpInforme.Usuario" & vbCrLf
        Strsql += ",TmpInforme.Linea as Linea" & vbCrLf

        If PSucursal = True Then
            Strsql += ",TmpInforme.Sucursal as Sucursal" & vbCrLf
        Else
            Strsql += ",'0' as Sucursal" & vbCrLf
        End If

        If PCcosto = True Then
            Strsql += ",TmpInforme.CCosto as Ccosto" & vbCrLf
        End If

        If PSubCcosto = True Then
            Strsql += ",TmpInforme.SubCCosto as SubCCosto" & vbCrLf
        End If


        Strsql += ",TmpInforme.Descripcion as Descripcion" & vbCrLf
        Strsql += ",TmpInforme.Formato as Formato" & vbCrLf


        Select Case Forma.CboPA1.Text
            Case "Periodo"
                Select Case Forma.CboFuente1A.Text
                    Case "Real", "Pcga"
                        Valor1 = "Valor1"
                    Case "Ppto"
                        Valor1 = "Ppto"
                    Case Else



                End Select

            Case "Acumulado"
                Select Case Forma.CboFuente1A.Text
                    Case "Real"
                        Valor1 = "Valor1"
                    Case "PPto"
                        Valor1 = "PptoA"

                End Select



        End Select


        Select Case Forma.CboPA2.Text
            Case "Periodo"
                Select Case Forma.CboFuente2A.Text
                    Case "Real", "Pcga"
                        Valor2 = "Valor1"
                    Case "Presupuesto"
                        Valor2 = "Ppto"
                    Case Else
                End Select

            Case "Acumulado"
                Select Case Forma.CboFuente2A.Text
                    Case "Real", "Pcga"
                        Valor2 = "Valor1"
                    Case "Presupuesto"
                        Valor2 = "PptoA"
                    Case Else
                End Select
                If Forma.ChkColumna2.Checked Then
                    'Ano = Mid(Pperiodos(2), 1, 4)
                    'Periodo = Mid(Pperiodos(2), 5)
                    'Periodo = Intervalo * Periodo
                    'Intervalo = 1
                    'Pperiodos(2) = Ano & Periodo
                End If
        End Select
        Valor1 = "Valor1"
        Valor2 = "Valor2"
        StrCondicion2a = "And (TmpInforme.Visible = 2  or (TmpInforme.Visible = 1 and (" & Valor1 & " <> 0 or " & Valor2 & " <> 0)))" & vbCrLf
        Valor1 = Valor1 & " / " & IntExpresado
        Valor2 = Valor2 & " / " & IntExpresado
        Strsql += ",case when LEFT(ci,1) not IN('?') then Sum(" & Valor1 & ") / " & Variable1 & " else Sum(" & Valor1 & ")   END as '" & Pperiodos(1) & "'" & vbCrLf
        Strsql += ",case when LEFT(ci,1) not IN('?') then Sum(" & Valor2 & ") / " & Variable2 & " else Sum(" & Valor2 & ")   END as '" & Pperiodos(2) & "'" & vbCrLf
        Strsql += ",Sum(" & Valor2 & ") / " & Variable2 & " as '" & Pperiodos(2) & "'" & vbCrLf
        'Strsql += ",Sum(" & Valor1 & ") / " & Variable1 & " as '" & Pperiodos(1) & "'" & vbCrLf
        'Strsql += ",Sum(" & Valor2 & ") / " & Variable2 & " as '" & Pperiodos(2) & "'" & vbCrLf
        Strsql += ",TmpInforme.StrNotas as Notas" & vbCrLf
        Strsql += "From TmpInforme" & vbCrLf
        Strsql += StrCondicion1 & vbCrLf
        Psql = Strsql & StrCondicion2a
        PSqlAV = Strsql
        PSqlAV += "And Linea = '" & LineaAV1 & "'" & vbCrLf
        Strsql = "GROUP BY Usuario,Linea,Descripcion,Formato,Ci,StrNotas" & vbCrLf

        If PSucursal = True Then
            Strsql += ",Sucursal" & vbCrLf
        End If

        If PCcosto = True Then
            Strsql += ",CCosto" & vbCrLf
        End If

        If PSubCcosto = True Then
            Strsql += ",SubCCosto" & vbCrLf
        End If

        Strsql += StrHav
        Strsql += "ORDER BY Usuario" & vbCrLf

        If PSucursal = True Then
            Strsql += ",Sucursal" & vbCrLf
        End If

        If PCcosto = True Then
            Strsql += ",CCosto" & vbCrLf
        End If

        If PSubCcosto = True Then
            Strsql += ",SubCCosto" & vbCrLf
        End If

        Strsql += ",Linea" & vbCrLf
        'Strsql += "having  Sum(Var1) <> 0" & vbCrLf
        'Psql += StrHav
        Psql += Strsql


        PSqlAV += Strsql

        Return Strsql

    End Function

    Private Sub ImprimirInformeAno(ByVal Pinforme As Integer, ByVal PStrSql As String, ByVal PAgrupado As Integer, ByVal PSucursal As Boolean, ByVal PCcosto As Boolean, ByVal PSubccosto As Boolean, ByVal pCombo As HgiComboTabla, ByVal PFuente As String, ByVal PTamano As Double, ByVal Pperiodos() As String)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim LonDes As Integer
        Dim LonCol As Integer = 0
        'Dim I, J As Integer
        Dim ContR As Integer
        Dim ContP As Integer

        Dim Valor(13) As String
        Dim PValor(13) As Double
        Dim Periodos As Integer = 12
        Dim Ancho As Integer

        Try

            Periodos = (12 / Forma.CboIntervalo.EditValue) + 1

            LonDes = 200
            LonCol = 70
            LonCol = 600 / Periodos
            If LonCol < 65 Then
                LonCol = 65
            End If
            If LonCol > 80 Then
                LonCol = 80
                LonDes = 800 - (LonCol * Periodos)

            End If




            Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
            Dim VCamposT(3) As Cl_VariablesGlobales.CamposInf
            Informe.SetAnchoCampo(VCampos, 1, LonDes)
            Ancho = LonDes
            For J = 2 To Periodos
                Informe.SetAnchoCampo(VCampos, J, LonCol)
                Ancho = Ancho + LonCol

            Next


            VCamposT(0).Izquierda = 0
            VCamposT(0).Ancho = Forma.SpnMargen.EditValue

            Informe.SetAnchoCampo(VCamposT, 1, Forma.SpnAncho.EditValue)
            Informe.SetAnchoCampo(VCamposT, 2, Forma.SpnAncho.EditValue)
            Informe.SetAnchoCampo(VCamposT, 3, Forma.SpnAncho.EditValue)
            Informe.SetAnchoCampo(VCampos, 14, 70)

            'Informe.SetAnchoCampo(VCampos, J, LonCol)







            PstrInforme = Forma.Informe.Titulo.Text
            PstrCaracteristicas = "AÑO " & Forma.CboAno1.Text
            PstrCaracteristicas += "   INTERVALO " & Forma.CboIntervalo.Text
            PstrCaracteristicas += "   " & Forma.CboFuente1A.Text
            PstrCaracteristicas += "   " & Forma.CboPA1.Text


            If IntExpresado > 1 Then
                PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
            End If
            PstrInforme = UCase(PstrInforme)
            PstrCaracteristicas = UCase(PstrCaracteristicas)





            Dim Cmd As Cl_EjecutarSQL
            Dim Lector As DataTable

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSql(PStrSql)
            Dim Codigo As String
            Dim Descripcion As String
            Dim Pnegrilla As Boolean = False
            Dim SucursalDes As String = ""
            Dim Sucursal As String
            Dim SucursalAnt As String = ""

            Dim CcostoDes As String = ""
            Dim Ccosto As String = "0"
            Dim CcostoAnt As String = ""

            Dim SubCcostoDes As String = ""
            Dim SubCcosto As String = "0"
            Dim SubCcostoAnt As String = ""

            Dim AgrupaPpal As String = ""
            Dim FormatoI, FormatoL, Formato As String
            Dim ColorLinea As System.Drawing.Color = Cl_VariablesGlobales.ColorIFondo
            Dim ColorPar As System.Drawing.Color = Cl_VariablesGlobales.ColorIFondo




            FormatoI = Cl_FuncionesBD.GetInformeCampoString(Pinforme, "StrFormato")






            For ContR = 0 To Lector.Rows.Count - 1

                Sucursal = "0"

                If PSubccosto = True Then
                    Sucursal = Lector.Rows(ContR)("SubCcosto")
                End If

                If PCcosto = True Then
                    Sucursal = Lector.Rows(ContR)("Ccosto")
                End If

                If PSucursal = True Then
                    Sucursal = Lector.Rows(ContR)("Sucursal")
                End If

                If Sucursal <> SucursalAnt Then
                    If SucursalAnt <> "" Then
                        If Forma.ChkFirmas.Checked Then
                            PintArr = PintArr + Forma.SpnEspacio.EditValue
                            Informe.LlenarArr(VCamposT(1), Forma.TxtFirma1.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                            Informe.LlenarArr(VCamposT(2), Forma.TxtFirma2A.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                            If Forma.ChkRevFiscal.Checked Then
                                Informe.LlenarArr(VCamposT(3), Forma.TxtFirma3.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                            End If
                        End If
                        Informe.CrearDetalle1("Detalle", True, Informe.ACampos)
                        Informe.MostrarInformeSimple()
                    End If

                    Informe.CrearInforme("", PstrInforme)
                    If Ancho > 800 Then
                        Informe.Horizontal(True)
                    End If


                    Array.Resize(Informe.ACampos, 0)
                    PintAlto = 15
                    PintArr = 82


                    Informe.LlenarArr(VCampos(1), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    For ContP = 2 To Periodos
                        If Forma.CboIntervalo.Text = "Mes" Then
                            Informe.LlenarArr(VCampos(ContP), UCase(MonthName(ContP - 1)), PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Else
                            Informe.LlenarArr(VCampos(ContP), UCase(Left(Forma.CboIntervalo.Text, 4)) & "  " & ContP - 1, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If

                    Next ContP
                    Informe.LlenarArr(VCampos(Periodos + 1), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                    PintArr = PintArr + 15
                    Informe.CrearEnc("Encabezado", 10, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

                    Array.Resize(Informe.ACampos, 0)
                    PintAlto = 15
                    PintArr = 0

                    If Forma.ChkTrama.Checked Then
                        ColorPar = Cl_VariablesGlobales.ColorIFondoPar
                    End If


                    If PAgrupado = 2 Then

                        If PSubccosto = True Then
                            SucursalDes = "SUB C.COSTO " & "  " & Sucursal & "  " & Cl_FuncionesBD.GetSubCCostoCampoString(Sucursal, "StrDescripcion")
                            AgrupaPpal = 3
                        End If

                        If PCcosto = True Then
                            SucursalDes = "C.COSTO " & "  " & Sucursal & "  " & Cl_FuncionesBD.GetCCostoCampoString(Sucursal, "StrDescripcion")
                            AgrupaPpal = 2
                        End If

                        If PSucursal = True Then
                            SucursalDes = "SUCURSAL " & "  " & Sucursal & "  " & Cl_FuncionesBD.GetSucursalCampoString(Sucursal, "StrDescripcion")
                            AgrupaPpal = 1
                        End If


                        Informe.LlenarArr(VCampos(1), SucursalDes, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 1, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        PintArr = PintArr + 15
                        CcostoAnt = ""
                    End If
                End If
                SucursalAnt = Sucursal
                If ColorLinea = ColorPar Then
                    ColorLinea = Cl_VariablesGlobales.ColorIFondo
                Else
                    ColorLinea = ColorPar
                End If
                Pnegrilla = False
                Codigo = Lector.Rows(ContR)("Linea")
                Descripcion = Lector.Rows(ContR)("Descripcion")
                FormatoL = Lector.Rows(ContR)("Formato")

                If PAgrupado = 2 Then

                    If PCcosto = True And AgrupaPpal <> 2 Then
                        Ccosto = Lector.Rows(ContR)("CCosto")

                        If Ccosto <> CcostoAnt Then
                            PintArr = PintArr + 30
                            CcostoDes = "C.COSTO " & "  " & Ccosto & "  " & Cl_FuncionesBD.GetCCostoCampoString(Ccosto, "StrDescripcion")
                            Informe.LlenarArr(VCampos(1), CcostoDes, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 1, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            PintArr = PintArr + 15
                            SubCcostoAnt = ""
                            'If PSubccosto = True Then
                            '    PintArr = PintArr + 15
                            'End If

                        End If
                    End If

                    If PSubccosto = True And AgrupaPpal <> 3 Then
                        SubCcosto = Lector.Rows(ContR)("SubCCosto")

                        If SubCcosto <> SubCcostoAnt Then
                            PintArr = PintArr + 30
                            SubCcostoDes = "SUB C.COSTO " & "  " & SubCcosto & "  " & Cl_FuncionesBD.GetSubCCostoCampoString(SubCcosto, "StrDescripcion")
                            Informe.LlenarArr(VCampos(1), SubCcostoDes, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 1, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End If
                    End If

                End If

                Try
                    PValor(13) = 0
                    For I = 1 To Periodos - 1
                        PValor(I) = Lector.Rows(ContR)(3 + I)
                        If Forma.CboPA1.Text = "Acum" Then
                            PValor(13) = PValor(I)
                        Else
                            PValor(13) = PValor(13) + PValor(I)

                        End If
                    Next

                Catch ex As Exception
                    PValor(ContR) = 0
                End Try
                If Len(FormatoL) > 0 Then
                    Formato = FormatoL
                Else
                    Formato = FormatoI

                End If

                For I = 1 To 13
                    Try
                        Valor(I) = Format(PValor(I), Formato)
                    Catch ex As Exception

                    End Try

                Next




                If Len(Codigo) < Nivel Then
                    If Len(Codigo) < 4 * DigitosNivel Then
                        PintArr = PintArr + 15
                        Pnegrilla = True
                        ColorLinea = ColorPar
                    End If

                End If

                Descripcion = Space(Len(Codigo)) & Descripcion
                Informe.LlenarArr(VCampos(1), Descripcion, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                For I = 2 To Periodos
                    Informe.LlenarArr(VCampos(I), Valor(I - 1), PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Next I
                Informe.LlenarArr(VCampos(Periodos + 1), Valor(13), PintArr, PintAlto, 0, 1, 1, 1, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


                PintArr = PintArr + 15

                CcostoAnt = Ccosto
                SubCcostoAnt = SubCcosto

            Next ContR
            If Forma.ChkFirmas.Checked Then
                PintArr = PintArr + Forma.SpnEspacio.EditValue
                Informe.LlenarArr(VCamposT(1), Forma.TxtFirma1.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCamposT(2), Forma.TxtFirma2A.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                If Forma.ChkRevFiscal.Checked Then
                    Informe.LlenarArr(VCamposT(3), Forma.TxtFirma3.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                End If
            End If
            Informe.CrearDetalle1("Detalle", True, Informe.ACampos)
            Informe.MostrarInformeScript()
        Catch ex As Exception

        End Try
    End Sub
    Public Function SqlInformeAno(ByVal PAgrupado As Integer, ByVal PSucursal As Boolean, ByVal PCcosto As Boolean, ByVal PSubccosto As Boolean, ByVal pComboSucursal As HgiComboTabla, ByVal Pperiodos() As String, Pindicador As String) As String
        Dim Strsql As String
        Dim Intervalo As Byte = 1
        Dim Valor As String = ""
        Dim Ano As Integer = 0
        Dim Periodo As Integer = 0
        Intervalo = Forma.CboIntervalo.EditValue


        StrCondicion1 = " Where TmpInforme.Usuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        StrCondicion1 += "And TmpInforme.Visible > 0 " & vbCrLf
        StrCondicion1 += "And (TmpInforme.Visible = 2  or (TmpInforme.Visible = 1 and (Valor1 <> 0 )))" & vbCrLf

        If Nivel < 4 * DigitosNivel Then
            StrCondicion1 += " And len(TmpInforme.Linea) <= " & Nivel & vbCrLf
        End If

        Strsql = "SELECT TmpInforme.Usuario "
        Strsql = Strsql & ",TmpInforme.Linea as Linea "
        Strsql = Strsql & ",TmpInforme.Descripcion as Descripcion "
        Strsql = Strsql & ",TmpInforme.Formato as Formato "

        Select Case Forma.CboPA1.Text
            Case "Per"
                Select Case Forma.CboFuente1A.Text
                    Case "Pcga"
                        Valor = "Valor1"
                    Case "Presupuesto"
                        Valor = "Ppto"
                    Case Else


                End Select

            Case "Acum"
                Select Case Forma.CboFuente1A.Text
                    Case "Real"
                        Valor = "ValorA"
                    Case "Presupuesto"
                        Valor = "PptoA"

                End Select

                For J = 1 To 12
                    Periodo = Pperiodos(J)
                    Periodo = Intervalo * Periodo
                    Pperiodos(J) = Periodo
                Next
                Intervalo = 1


        End Select
        Valor = "Valor1"
        If Pindicador <> "0" Then

            Valor = "(Valor1 / TmpInforme2.Valor)"
        End If
        Valor = Valor & " / " & IntExpresado
        For j = 1 To 12
            Strsql += ",Sum (CASE cast(floor((Datepart(mm,TmpInforme.Fecha) - 1) / " & Intervalo & ") + 1  as varchar)  When  " & Pperiodos(j) & " THEN  (" & Valor & ") ELSE 0 END) AS V" & j & vbCrLf

        Next

        If PSucursal = True Then
            Strsql += ",TmpInforme.Sucursal as Sucursal" & vbCrLf
        Else
            Strsql += ",'0' as Sucursal" & vbCrLf
        End If

        If PCcosto = True Then
            Strsql += ",TmpInforme.CCosto as Ccosto" & vbCrLf
        End If

        If PSubccosto = True Then
            Strsql += ",TmpInforme.SubCCosto as SubCCosto" & vbCrLf
        End If



        Strsql += "From TmpInforme" & vbCrLf
        If Pindicador <> "0" Then
            Strsql += "inner join TmpInforme2 on TmpInforme.IdInforme = TmpInforme2.IdInforme" & vbCrLf
            Strsql += "and TmpInforme.Fecha = TmpInforme2.Fecha" & vbCrLf
            Strsql += "and TmpInforme.usuario = TmpInforme2.usuario" & vbCrLf
            Strsql += "and TmpInforme.Sucursal = TmpInforme2.Sucursal" & vbCrLf
            Strsql += "and TmpInforme.CCosto = TmpInforme2.CCosto" & vbCrLf
            Strsql += "and TmpInforme.SubCCosto = TmpInforme2.SubCCosto" & vbCrLf
        End If

        Strsql += StrCondicion1 & vbCrLf
        If Pindicador <> "0" Then
            Strsql += "And TmpInforme2.Tipo = 1" & vbCrLf

        End If

        Strsql += "GROUP BY TmpInforme.Usuario,TmpInforme.Linea,TmpInforme.Descripcion,TmpInforme.Formato" & vbCrLf

        If PSucursal = True Then
            Strsql += ",Sucursal" & vbCrLf
        End If

        If PCcosto = True Then
            Strsql += ",CCosto" & vbCrLf
        End If

        If PSubccosto = True Then
            Strsql += ",SubCCosto" & vbCrLf
        End If

        Strsql += "ORDER BY Usuario" & vbCrLf

        If PSucursal = True Then
            Strsql += ",Sucursal" & vbCrLf
        End If

        If PCcosto = True Then
            Strsql += ",CCosto" & vbCrLf
        End If

        If PSubccosto = True Then
            Strsql += ",SubCCosto" & vbCrLf
        End If

        Strsql += ",Linea" & vbCrLf
        Return Strsql
    End Function
End Class
