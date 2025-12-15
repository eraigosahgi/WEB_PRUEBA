Imports FworkHgi
'Imports System.Array
'Imports System.IO

Public Class FrmConciliacionAdm
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim StrCondicion As String = ""
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure

    Dim PTercero As Relaciones
    Sub New()
        InitializeComponent()
        GrupoReporte.frm = Me
    End Sub




    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GrupoReporte.frm = Me

        PonerCuentas()

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub







    
    Public Sub Imprimir(ByVal Pintforme As Byte)
        Dim sql As String = ""
        Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        GrupoReporte.GetParametros()

        Try
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            Select Case Pintforme
                Case 1

                    'ImprimirConciliacionAdm(Fuente, Tamano)
                    ImprimirConciliacionAdm(GrupoReporte, Fuente, Tamano, 1)

            End Select

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    
    Private Sub ImprimirConciliacionAdm(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal POpcion As Byte)
        Dim PstrInforme As String = ""
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Me)
        Dim StrSql As String
        GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
        StrSql = SqlConciliacionAdm(GrupoReporte, POpcion)


        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 400)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.CrearInforme(StrSql, "Conciliacion Administrativa")
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "CONTABLE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "ADMINISTRATIVO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)


        Dim i As Integer
        If PGrupoReporte.VUltimo > 0 Then
            LlenarCamposConciliacionAdm(Informe, PGrupoReporte, PGrupoReporte.VUltimo, PintArr, PintAlto, PFuente, PTamano, VCampos, POpcion)
        End If
        For j = 1 To PGrupoReporte.VUltimo - 1
            i = PGrupoReporte.VUltimo - j
            LlenarCamposConciliacionAdm(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, POpcion)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15

        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "SaldoC", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "SaldoA", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Diferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)




        Informe.MostrarInformeSimple()
    End Sub
    
    Public Function SqlConciliacionAdm(ByVal PGruponivel As GruposReporte, ByVal POpcion As Byte) As String
        Dim Strsql As String
        
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblConAdm.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        StrCondicion = StrCondicion & GrupoReporte.GetCondicion



        Strsql = "SELECT TblConAdm.IntEmpresa"
        Strsql = Strsql & ",Sum(IntSaldoC) as SaldoC"
        Strsql = Strsql & ",Sum(IntSaldoA) as SaldoA"
        Strsql = Strsql & ",Sum(IntDiferencia) as Diferencia"





        Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 1) & vbCrLf

        Strsql = Strsql & " From TblConAdm"
        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        If Me.ChkSoloDiferencias.Checked = True Then
            Strsql = Strsql & " And IntDiferencia <> 0"
        End If

        Strsql = Strsql & " GROUP BY TblConAdm.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function


    Private Sub Comparar()
        
        Dim Pstrcuenta As String = ""
        Dim PstrTercero As String
        Dim PstrReferencia As String
        Dim PIntValor As Double
        Dim Strsql As String
        'Dim PFecha1 As Date
        Try

        

            Cl_Funciones.IniciarBarrarProgreso("Comparando Datos", False, False)



            Strsql = "Delete  from tblconAdm"
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)




            Strsql = "SELECT TblConSaldos.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",TblConSaldos.IntAno as Ano " & vbCrLf
            Strsql += ",TblConSaldos.IntPeriodo as Periodo" & vbCrLf
            Strsql += ",TblConSaldos.StrTercero as Tercero" & vbCrLf
            Strsql += ",TblConSaldos.StrReferencia as Referencia" & vbCrLf
            'Strsql += ",TblConSaldos.DatFecha as Fecha" & vbCrLf
            Strsql += ",Sum(TblConSaldos.IntSaldo) as Saldo" & vbCrLf
            'Strsql += "FROM TblPlanContable" & vbCrLf
            'Strsql += "INNER JOIN QryConSaldos as TblConSaldos ON TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "FROM QryConSaldosNIIF as TblConSaldos" & vbCrLf
                Strsql += "INNER JOIN TblPlanContableNIIF as TblPlanContable" & vbCrLf
            Else
                Strsql += "FROM QryConSaldosPCGA as TblConSaldos" & vbCrLf
                Strsql += "INNER JOIN TblPlanContablePCGA as TblPlanContable" & vbCrLf
            End If
            Strsql += "ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            Strsql += "Where Tblconsaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And StrCuenta >= '" & TblCuentaDesde.TxtClave.Text & "'" & vbCrLf
            Strsql += "And StrCuenta <= '" & TblCuentaHasta.TxtClave.Text & "'" & vbCrLf
            'Strsql = Strsql & " And TblPlanContable.intnivel = 9"
            Strsql += "GROUP BY TblConSaldos.IntEmpresa, TblConSaldos.IntAno, TblConSaldos.IntPeriodo, TblConSaldos.StrTercero, TblConSaldos.StrReferencia" & vbCrLf
            ', TblConSaldos.DatFecha" & vbCrLf
            Strsql += "Order BY TblConSaldos.StrTercero, TblConSaldos.StrReferencia" & vbCrLf




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Pstrcuenta = 0
                PstrTercero = Lector.Rows(J)("Tercero")
                If PstrTercero = "900236277" Then
                    PstrTercero = PstrTercero

                End If
                PstrReferencia = Lector.Rows(J)("Referencia")
                PIntValor = Lector.Rows(J)("Saldo")
                'PFecha = Lector.Rows(J)("Fecha")
                If ChkSigno.Checked Then
                    PIntValor = PIntValor * -1
                End If
                If ValidarComp(Pstrcuenta, PstrTercero, PstrReferencia) = True Then
                    Call ActualizarCompC(Pstrcuenta, PstrTercero, PstrReferencia, PIntValor, 0)
                Else
                    Call CrearCompC(Pstrcuenta, PstrTercero, PstrReferencia, PIntValor, 0)
                End If

            Next J






            Strsql = "SELECT TblCartera.IntEmpresa as Empresa" & vbCrLf
            Strsql += ", TblCartera.IntAno as Ano" & vbCrLf
            Strsql += ", TblCartera.IntPeriodo as Periodo" & vbCrLf
            'Strsql += ", TblCartera.IntTransaccion as Transaccion" & vbCrLf
            Strsql += ", TblDocumentos.StrTercero as Tercero" & vbCrLf
            Strsql += ", TblCartera.IntDocumento as Documento" & vbCrLf
            Strsql += ", Sum(TblCartera.IntSaldoF) AS Saldo" & vbCrLf
            Strsql += "From QryCartera as TblCartera" & vbCrLf
            Strsql += "inner JOIN TblDocumentos ON tblcartera.IntEmpresa = TblDocumentos.IntEmpresa and tblcartera.Inttransaccion = TblDocumentos.Inttransaccion and tblcartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf & vbCrLf

            Strsql += "Where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblCartera.Inttransaccion in (select IntIdTransaccion From TblTransacciones" & vbCrLf
            Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            If CboItem.Text = "Cartera" Then
                Strsql += "And IntCxc =1" & vbCrLf
            End If
            If CboItem.Text = "CxP" Then
                Strsql += "And IntCxp =1" & vbCrLf
            End If
            Strsql += "And IntVisible =1)" & vbCrLf

            Strsql += "GROUP BY TblCartera.IntEmpresa" & vbCrLf
            Strsql += ",TblCartera.IntAno" & vbCrLf
            Strsql += ",TblCartera.IntPeriodo" & vbCrLf
            'Strsql += ",TblCartera.IntTransaccion" & vbCrLf
            Strsql += ",TblDocumentos.StrTercero" & vbCrLf
            Strsql += ",TblCartera.IntDocumento" & vbCrLf


            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                PstrTercero = Lector.Rows(J)("Tercero")
                
                PstrReferencia = Lector.Rows(J)("Documento")
                PIntValor = Lector.Rows(J)("Saldo")
                If PstrTercero = "811000374" Then
                    PIntValor = PIntValor
                End If
                If ValidarComp(Pstrcuenta, PstrTercero, PstrReferencia) = True Then
                    Call ActualizarCompC(Pstrcuenta, PstrTercero, PstrReferencia, PIntValor, 1)
                Else
                    Call CrearCompC(Pstrcuenta, PstrTercero, PstrReferencia, PIntValor, 1)
                End If

            Next J


            Strsql = "Update TblConAdm "
            Strsql = Strsql & " set IntDiferencia = (IntSaldoC - IntSaldoA)"
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            Strsql = "Delete From TblConAdm "
            Strsql = Strsql & " Where IntSaldoC = 0"
            Strsql = Strsql & " And IntSaldoA = 0"
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            If ChkSoloDiferencias.Checked Then
                Strsql = "Delete From TblConAdm "
                Strsql = Strsql & " Where IntDiferencia = 0"
                'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            End If
            Cl_Funciones.PararBarraProgreso()

        Catch ex As Exception

        End Try


    End Sub

    Private Function ValidarComp(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrReferencia As String) As Boolean
        ValidarComp = False
        Dim Strsql As String
        
        Strsql = "Select * from TblConAdm "
        Strsql = Strsql & " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Strsql = Strsql & " And IntAno = " & Cl_VariablesGlobales.AgnoActual
        Strsql = Strsql & " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
        'Strsql = Strsql & " And StrCuenta = '" & Pstrcuenta & "'"
        Strsql = Strsql & " And StrTercero = '" & PstrTercero & "'"
        Strsql = Strsql & " And StrReferencia = '" & PstrReferencia & "'"



        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            ValidarComp = True

        Next J



    End Function
    Private Function ActualizarCompC(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrReferencia As String, ByVal PIntValor As Double, ByVal PbytTipo As Byte) As Boolean
        Dim Strsql As String

        Strsql = "Update TblConAdm" & vbCrLf
        If PbytTipo = 0 Then
            Strsql += "set IntSaldoC = " & PIntValor & vbCrLf
        Else
            Strsql += "set IntSaldoA = " & PIntValor & vbCrLf
        End If
        'Strsql += ",IntSaldoA = " & PIntValor & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And StrTercero = '" & PstrTercero & "'" & vbCrLf
        Strsql += "And StrReferencia = '" & PstrReferencia & "'" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)



    End Function

    Private Function CrearCompC(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrReferencia As String, ByVal PIntValor As Double, ByVal PbytTipo As Byte) As Boolean
        Dim Strsql As String
        '  Pstrcuenta = 0

        Strsql = "INSERT INTO TblConAdm ( IntEmpresa, IntAno, IntPeriodo, StrCuenta, StrTercero, StrReferencia, IntSaldoC, IntSaldoA  )"
        Strsql = Strsql & " SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
        Strsql = Strsql & Cl_VariablesGlobales.AgnoActual & " AS Expr2,"
        Strsql = Strsql & Cl_VariablesGlobales.PeriodoActual & " AS Expr3,"
        Strsql = Strsql & "'" & Pstrcuenta & "' AS Expr4,"
        Strsql = Strsql & "'" & PstrTercero & "' As Expr5,"
        Strsql = Strsql & "'" & PstrReferencia & "' AS Expr6, "
        If PbytTipo = 0 Then
            Strsql = Strsql & PIntValor & " AS Expr7,"
            Strsql = Strsql & 0 & " AS Expr8"
        Else
            Strsql = Strsql & 0 & " AS Expr7,"
            Strsql = Strsql & PIntValor & " AS Expr8"
        End If

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)



    End Function



    
    Private Sub CboItem_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboItem.SelectedIndexChanged
        PonerCuentas()
    End Sub
    Private Sub PonerCuentas()
        'With GrupoReporte
        '    .VItems = 2
        '    CargarComboLista()
        '    GrupoReporte.LlenarLista()


        '    .AGrupoRep(1).Campo = "Tercero"
        '    .AGrupoRep(1).Muestra = True
        '    .AGrupoRep(1).Texto = "*"
        '    .AGrupoRep(1).Alto = 15

        '    .AGrupoRep(2).Campo = "Referencia"
        '    .AGrupoRep(2).Muestra = True
        '    .AGrupoRep(2).Texto = "*"
        '    .AGrupoRep(2).Alto = 15

        '    GrupoReporte.SetParametros()
        'End With
        Select Case CboItem.Text
            Case "Cartera"
                With GrupoReporte
                    .Niveles = 2
                    CargarComboLista(1)
                    GrupoReporte.LlenarLista()
                    .AGrupoRep(1).Campo = "Tercero"
                    .AGrupoRep(1).Muestra = True
                    .AGrupoRep(1).Texto = "*"
                    .AGrupoRep(1).Alto = 15

                    .AGrupoRep(2).Campo = "Referencia"
                    .AGrupoRep(2).Muestra = False
                    .AGrupoRep(2).Texto = "*"
                    .AGrupoRep(2).Alto = 15


                    GrupoReporte.SetParametros()
                End With
                TblCuentaDesde.TxtClave.Text = "13050501"
                TblCuentaHasta.TxtClave.Text = "13050501"
            Case "CxP"
                With GrupoReporte
                    .Niveles = 1
                    CargarComboLista(0)
                    GrupoReporte.LlenarLista()


                    .AGrupoRep(1).Campo = "Tercero"
                    .AGrupoRep(1).Muestra = True
                    .AGrupoRep(1).Texto = "*"
                    .AGrupoRep(1).Alto = 15


                    GrupoReporte.SetParametros()
                End With
                TblCuentaDesde.TxtClave.Text = "220501"
                TblCuentaHasta.TxtClave.Text = "233599"

        End Select
    End Sub
    Private Sub QuitaRelaciones()
        PTercero.BolRelacion = False
    End Sub
    Private Sub SetRelaciones()
        PTercero.StrRelacion = " INNER JOIN TblTerceros on TblConAdm.StrTercero = TblTerceros.StridTercero"
        
    End Sub
    Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
        EvaluarCampos(PGrupoNivel)
        
    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        
        If PTercero.BolRelacion Then
            Strsql = Strsql & PTercero.StrRelacion
        End If
        
        Return Strsql

    End Function
    Private Sub LlenarCamposConciliacionAdm(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf, ByVal Popcion As Byte)
        Dim Pnivel As NivelReporte = Nothing
        Dim StrCampo1 As String = ""
        Dim StrCampo2 As String = ""
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        
        Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Dim Campo(9) As String

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

        If Len(Pnivel.CboNivel.Text) = 0 Then
            Exit Sub
        End If
        
        StrCampo = Pnivel.CboNivel.Text
        StrCampo1 = StrCodigo
        StrCampo2 = StrDescripcion
        
        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue

        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "SaldoC", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "SaldoA", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Diferencia", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        'Informe.ImprimeSeccionAnt(PGruposReporte, PintNivel, VCampos, StrCampo1, StrCampo2, Pnivel, pBolNegrilla, True)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)





    End Sub
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        Try


            For j = 1 To PGrupoReporte.VItems
                PGrupoReporte.LimpiarCampos(j)
                If PGrupoReporte.AGrupoRep(j).Campo <> "" Then

                    With PGrupoReporte.ACampos(j)
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Tercero"
                                .StrCampoC = " TblTerceros.StrIdTercero "
                                .StrCampoD = " TblTerceros.StrNombre "
                                PTercero.BolRelacion = True
                            Case "Referencia"
                                .StrCampoC = " TblConAdm.StrReferencia "


                            Case Else
                                Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                        End Select

                    End With
                End If

            Next
        Catch ex As Exception

        End Try

    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)



        Try


            Pnivel.Combo.TxtClave.Text = "*"
            Pnivel.Combo.CboDatos.Visible = True
            Pnivel.Combo.Tabla = ""
            Pnivel.Combo.LblNombre.Text = ""

            'Pnivel.Combo.txtalto.text = 15

            Pnivel.CboOrdenC.Properties.Items.Clear()
            Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
            Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")

            Select Case Pnivel.CboNivel.Text

                Case "Tercero"
                    Pnivel.Combo.Tabla = "TblTerceros"
                    Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                Case "Referencia"
                    Pnivel.Combo.Tabla = ""
                    Pnivel.Combo.LblNombre.Text = "TblConAdm.StrReferencia"
                    Pnivel.Combo.CboDatos.Visible = False

                Case ""

                Case Else
                    Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)
            End Select



        Catch ex As Exception

        End Try

    End Sub
    Public Sub CargarComboLista(ByVal PItems As Integer)
        ReDim GrupoReporte.ALista(PItems)
        GrupoReporte.ALista(0) = "Tercero"
        If PItems > 0 Then
            GrupoReporte.ALista(1) = "Referencia"
        End If


    End Sub

    Private Sub CmdConciliar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConciliar.Click
        Comparar()
    End Sub

    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        If ChkRecalcula.Checked Then
            Comparar()
        End If

        Imprimir(1)
    End Sub
End Class