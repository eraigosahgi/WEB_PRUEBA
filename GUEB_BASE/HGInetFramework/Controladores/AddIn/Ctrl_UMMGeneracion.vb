Imports System.IO

Public Class Ctrl_UMMGeneracion
    Private Forma As FrmUMMGeneracion
    Dim Formato, Concepto, Envio, Version As New Cl_FuncionesTexto.CampoPlano
    Dim a As String
    Dim PrIntValorW As Double
    Dim PrIntValorT As Double
    Dim PrIntCantidad As Double
    Dim PstrConcepto As String
    Dim PTercero1 As String
    Dim PTercero2 As String
    Dim IntValor1 As Double
    Dim IntValor2 As Double
    Dim IntValor3 As Double
    Dim IntValor4 As Double
    Dim IntValor5 As Double
    Dim IntValor6 As Double
    Dim IntValor7 As Double
    Dim IntValor8 As Double
    Dim IntValor9 As Double
    Dim IntValor10 As Double
    Dim IntValor11 As Double
    Dim IntValor12 As Double
    Dim IntValor13 As Double
    Dim IntValor14 As Double
    Dim IntValor15 As Double
    Dim IntValor16 As Double
    Dim IntValor17 As Double
    Dim IntValor18 As Double
    Dim IntValor19 As Double
    Dim IntValor20 As Double
    Dim IntValor21 As Double
    Dim IntValor22 As Double
    Dim IntValor23 As Double
    Dim IntValor24 As Double
    Dim IntValor25 As Double
    Dim IntValor26 As Double
	Dim IntValor27 As Double
    Dim IntValor28 As Double
    Dim IntValor29 As Double
    Dim IntValor30 As Double
    Dim IntValor31 As Double
    Dim IntValor32 As Double
    Dim IntValor33 As Double
    Dim IntValor34 As Double


    Dim PrIntTope As Long
    Dim PrStrTipoDocumento As String
    Dim PrStrTipoDocumento2A As String
    Dim PstrTipoDoc1 As String
    Dim PstrTipoDoc2 As String
    Dim PIntTipoPersona1 As Byte
    Dim PIntTipoPersona2 As Byte
    Dim Pstrnid1 As String
    Dim Pstrnid2 As String
    Dim PstrDV1 As String
    Dim PstrDV2 As String
    Dim PstrPapl1 As String
    Dim PstrPapl2 As String
    Dim PstrSapl1 As String
    Dim PstrSapl2 As String
    Dim PstrPnom1 As String
    Dim PstrPnom2 As String
    Dim PstrSNom1 As String
    Dim PstrSNom2 As String
    Dim Pstrraz1 As String
    Dim Pstrraz2 As String
    Dim Pstrdir1a As String
    Dim Pstrdir2 As String
    Dim Pstrdpto1 As String
    Dim Pstrdpto2 As String
    Dim Pstrmun1 As String
    Dim Pstrmun2 As String
    Dim Pstrpais1 As String
    Dim Pstrpais2 As String
    Dim PstrEmail1 As String
    Public Sub New(ByVal form As FrmUMMGeneracion)
        Forma = form
    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = FormatoSql(False)

            If StrSql = "" Then
                Exit Sub

            End If

            With Forma.DgrDetalle1
                .DataSource = Forma.cmd1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                Forma.cmd1.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                Forma.cmd1.ds.Tables("TB1").Columns("Formato").DefaultValue = Forma.TblFormato.TxtClave.Text
                Try
                    .GridView1.Columns("Id").Visible = False
                Catch ex As Exception

                End Try

                .GridView1.Columns("Empresa").Visible = False
                .GridView1.Columns("Formato").Visible = False
                Try
                    .GridView1.Columns("ValTotal").Visible = False
                Catch ex As Exception

                End Try
                If Forma.TblFormato.TxtClave.Text = "2276" Then
                    .GridView1.Columns("entinfo").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                Else
                    Try
                        .GridView1.Columns("Concepto").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                    Catch ex As Exception
                    End Try

                End If

                Try
                    .GridView1.Columns("TDoc").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                Catch ex As Exception
                End Try


                Try
                    .GridView1.Columns("Nit").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                Catch ex As Exception
                End Try

                Forma.DgrDetalle1.Formatogrid(False)
                .GridView1.BestFitColumns()

                FormatoGridFormato()
                Forma.DgrDetalle1.AltoAnchoGrid(800, 800, 11)

                If Foco = True Then
                    .Focus()
                End If

            End With

            LeerDetalleEncabezado()
        Catch ex As NullReferenceException
            Cl_FuncionesForms.MensajeCritico("Es necesario Cerrar la ventana y volver a cargar el formato")


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub LeerDetalleEncabezado()
        Try
            Dim Strsql As String = String.Empty
            Dim dt As DataTable = New DataTable()
            Dim enca As New Cl_EjecutarSQL()

            Strsql = "Select * from TblMMDatosEnca" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And StrFormato = '" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            dt = enca.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            If dt.Rows.Count > 0 Then
                If dt.Rows(0)("IntEstado") = 0 Then
                    Forma.DgrDetalle1.Enabled = True
                Else
                    Forma.DgrDetalle1.Enabled = False
                End If
            Else
                Strsql = "INSERT INTO TblMMDatosEnca (IntEmpresa,IntAno,StrFormato,IntEstado)" & vbCrLf
                Strsql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += ",'" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
                Strsql += ",0" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub NombreArchivo()

        Formato.Valor = Forma.TblFormato.TxtClave.Text
        Envio.Valor = Val(Forma.TxtEnvio.Text)
        Version.Valor = Val(Forma.TxtVersion.Text)
        Concepto.Alin = 1
        Concepto.Relleno = "0"
        Concepto.Tamano = 2
        Formato.Alin = 1
        Formato.Relleno = "0"
        Formato.Tamano = 5

        Version.Alin = 1
        Version.Relleno = "0"
        Version.Tamano = 2

        Envio.Alin = 1
        Envio.Relleno = "0"
        Envio.Tamano = 8

        Concepto.Valor = 1
        Select Case Forma.CboConcepto.Text
            Case "Inserción"
                Concepto.Valor = 1
            Case "Reemplazo"
                Concepto.Valor = 2

        End Select

        a = Forma.Ruta
        a = a & "\Dmuisca_"
        a = a & Cl_FuncionesTexto.FormateaCampo(Concepto)
        a = a & Cl_FuncionesTexto.FormateaCampo(Formato)
        a = a & Cl_FuncionesTexto.FormateaCampo(Version)

        a = a & Cl_VariablesGlobales.AgnoActual
        a = a & Cl_FuncionesTexto.FormateaCampo(Envio)
        If Forma.RgSalida.EditValue = 2 Then
            a = a & ".xls"
        Else
            a = a & ".xml"
        End If
        Forma.TxtArchivo.Text = a
    End Sub
    Private Function FormatoSql(ByVal PTotal As Boolean) As String
        Dim Strsql As String
        Strsql = "Select IntId as Id" & vbCrLf
        Strsql += ",IntEmpresa as Empresa" & vbCrLf
        Strsql += ",StrFormato as Formato" & vbCrLf
        Select Case Forma.TblFormato.TxtClave.Text
            Case "1005", "1006", "1010", "1054", "1055", "1585", "1586", "2278", "2276"
            Case Else
                Strsql += ",StrConcepto as Concepto" & vbCrLf
        End Select

        Select Case Forma.TblFormato.TxtClave.Text
            Case "0000"
                Strsql += Sql0000(PTotal)
            Case "1001"
                Strsql += Sql1001(PTotal)
                'Case "1002"
                '   Strsql += Sql1002()
            Case "1003"
                Strsql += Sql1003(PTotal)
            Case "1004"
                Strsql += Sql1004(PTotal)
            Case "1005"
                Strsql += Sql1005(PTotal)
            Case "1006"
                Strsql += Sql1006(PTotal)
            Case "1007"
                Strsql += Sql1007(PTotal)
            Case "1008"
                Strsql += Sql1008(PTotal)
            Case "1009"
                Strsql += Sql1009(PTotal)
            Case "1010"
                Strsql += Sql1010(PTotal)
            Case "1011"
                Strsql += Sql1011(PTotal)
            Case "1012"
                Strsql += Sql1012(PTotal)
            Case "1016"
                Strsql += Sql1016(PTotal)
            Case "1017"
                Strsql += Sql1017(PTotal)
            Case "1018"
                Strsql += Sql1018(PTotal)
            Case "1027"
                Strsql += Sql1027(PTotal)
            Case "1043"
                Strsql += Sql1043(PTotal)
            Case "1045"
                Strsql += Sql1045(PTotal)
            Case "1054"
                Strsql += Sql1054(PTotal)
            Case "1055"
                Strsql += Sql1055(PTotal)
            Case "1585"
                Strsql += Sql1585(PTotal)
            Case "1586"
                Strsql += Sql1586(PTotal)
            Case "1587"
                Strsql += Sql1587(PTotal)
            Case "1588"
                Strsql += Sql1588(PTotal)
            Case "1647"
                Strsql += Sql1647(PTotal)
            Case "2275"
                Strsql += Sql2275(PTotal)
            Case "2276"
                Strsql += Sql2276(PTotal)
            Case "2278"
                Strsql += Sql2278(PTotal)
            Case Else
                Forma.TblFormato.TxtClave.Text = Forma.TblFormato.TxtClave.Text
                Strsql = ""
                Cl_FuncionesForms.MensajeCritico("Formato No Soportado")
                Return Strsql
        End Select

        Strsql += "From TblMMDatos" & vbCrLf
        Strsql += "Where TblMMDatos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And StrFormato = '" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
        Return Strsql
    End Function

    Private Function Sql0000(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Debito" & vbCrLf
        Strsql += ",IntValor2 as Credito" & vbCrLf
        Strsql += ",IntValor3 as Base" & vbCrLf
        Strsql += ",IntValor4 as Saldo" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Return Strsql
    End Function
    Private Function Sql1001(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Pago" & vbCrLf
        Strsql += ",IntValor2 as PNDed" & vbCrLf
        Strsql += ",IntValor3 as IDed" & vbCrLf
        Strsql += ",IntValor4 as INDed" & vbCrLf
        Strsql += ",IntValor5 as RetP" & vbCrLf
        Strsql += ",IntValor6 as RetA" & vbCrLf
        Strsql += ",IntValor7 as Comun" & vbCrLf
        If Cl_VariablesGlobales.AgnoActual >= 2018 Then
            Strsql += ",IntValor9 as NDom" & vbCrLf
        Else
            Strsql += ",IntValor8 as Simp" & vbCrLf
            Strsql += ",IntValor9 as NDom" & vbCrLf
            Strsql += ",IntValor10 as Rcree" & vbCrLf
            Strsql += ",IntValor11 as Rasumc" & vbCrLf
        End If

        If PTotal Then
            Strsql += ",StrConcepto as ValTotal" & vbCrLf
        End If

        Return Strsql
    End Function
    Private Function XSql1002() As String
        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntBase as Base" & vbCrLf
        Strsql += ",IntValor as Valor" & vbCrLf
        Return Strsql
    End Function
    Private Function Sql1003(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        'Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Valor" & vbCrLf
        Strsql += ",IntValor2 as Ret" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor2 as ValTotal" & vbCrLf
        End If
        Return Strsql

    End Function
    Private Function Sql1004(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero1004()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",StrEmail as Email" & vbCrLf
        'Strsql += ",IntValor1 as VPag" & vbCrLf
        Strsql += ",IntValor2 as VDes" & vbCrLf
        Strsql += ",IntValor3 as vdescol" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor2 as ValTotal" & vbCrLf
        End If
        Return Strsql

    End Function
    Private Function Sql1005(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",IntValor1 as VImp" & vbCrLf
        Strsql += ",IntValor2 as IvaDe" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Return Strsql

    End Function
    Private Function Sql1006(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",IntValor1 as Imp" & vbCrLf
        Strsql += ",IntValor2 as Iva" & vbCrLf
        Strsql += ",IntValor3 as Icon" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Return Strsql

    End Function
    Private Function Sql1007(ByVal PTotal As Boolean) As String
        Dim Strsql As String

        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()

        Strsql += ",StrPais as Pais" & vbCrLf
        If Cl_VariablesGlobales.AgnoActual >= 2018 Then
            Strsql += ",IntValor1 as ibru" & vbCrLf
            Strsql += ",IntValor7 as dred" & vbCrLf
            If PTotal Then
                Strsql += ",StrConcepto as ValTotal" & vbCrLf
            End If
        Else
            Strsql += ",IntValor1 as IPro" & vbCrLf
            Strsql += ",IntValor2 as ICon" & vbCrLf
            Strsql += ",IntValor3 as IMan" & vbCrLf
            Strsql += ",IntValor4 as IExp" & vbCrLf
            Strsql += ",IntValor5 as IFid" & vbCrLf
            Strsql += ",IntValor6 as ITer" & vbCrLf
            Strsql += ",IntValor7 as Dev" & vbCrLf
            If PTotal Then
                Strsql += ",IntValor1 as ValTotal" & vbCrLf
            End If
        End If

        Return Strsql
    End Function
    Private Function Sql1008(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        'Strsql += ",IntValor as Valor" & vbCrLf
        Strsql += ",IntValor1 as Sal" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Return Strsql
    End Function
    Private Function Sql1009(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Sal" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Return Strsql

    End Function

    Private Function Sql1010(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Val" & vbCrLf
        Strsql += ",IntValor2 as Por" & vbCrLf
        Strsql += ",IntValor3 as Dec" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If

        Return Strsql

    End Function

    Private Function Sql1011(ByVal PTotal As Boolean) As String
        Dim Strsql As String
        Strsql = ",IntValor1 as Sal" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If

        Return Strsql

    End Function
    Private Function Sql1012(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Val" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If

        Return Strsql


    End Function
    Private Function Sql1016(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Pag" & vbCrLf
        Strsql += ",IntValor2 as Iva" & vbCrLf
        Strsql += ",IntValor3 as Prac" & vbCrLf
        Strsql += ",IntValor4 as Asum" & vbCrLf
        Strsql += ",IntValor5 as Comun" & vbCrLf
        Strsql += ",IntValor6 as Simp" & vbCrLf
        Strsql += ",IntValor7 as NDom" & vbCrLf
        Strsql += ",IntValor8 as Rcree" & vbCrLf
        Strsql += ",IntValor9 as Rasumc" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(False)

        Return Strsql
    End Function
    Private Function Sql1017(ByVal PTotal As Boolean) As String
        Dim Strsql As String

        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Ing" & vbCrLf
        Strsql += ",IntValor2 as Des" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(True)
        Return Strsql
    End Function
    Private Function Sql1018(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Sal" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(True)
        Return Strsql
    End Function

    Private Function Sql1027(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Sal" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(True)
        Return Strsql


    End Function
    Private Function Sql1043(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Pag" & vbCrLf
        Strsql += ",IntValor2 as Iva" & vbCrLf
        Strsql += ",IntValor3 as Pract" & vbCrLf
        Strsql += ",IntValor4 as Asum" & vbCrLf
        Strsql += ",IntValor5 as Comun" & vbCrLf
        Strsql += ",IntValor6 as Simpl" & vbCrLf
        Strsql += ",IntValor7 as Nodom" & vbCrLf
        Strsql += ",IntValor8 as Rcree" & vbCrLf
        Strsql += ",IntValor9 as Rasumc" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += ",StrNit2 as Nit2" & vbCrLf


        Return Strsql
    End Function
    Private Function Sql1045(ByVal PTotal As Boolean) As String

        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Ing" & vbCrLf
        Strsql += ",IntValor2 as Dev" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += ",StrNit2 as Nit2" & vbCrLf


        Return Strsql
    End Function
    Private Function Sql1054(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",IntValor1 as Impd" & vbCrLf
        Strsql += ",IntValor2 as Ivar" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(True)
        Return Strsql

    End Function
    Private Function Sql1055(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",IntValor1 as Igen" & vbCrLf
        Strsql += ",IntValor2 as Irec" & vbCrLf
        Strsql += ",IntValor3 as Icon" & vbCrLf

        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(True)
        Return Strsql

    End Function
    Private Function Sql1585(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",IntValor1 as Des" & vbCrLf
        Strsql += ",IntValor2 as Iva" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += ",StrNit2 as Nit2" & vbCrLf
        Return Strsql

    End Function
    Private Function Sql1586(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",IntValor1 as Gene" & vbCrLf
        Strsql += ",IntValor2 as Iva" & vbCrLf
        Strsql += ",IntValor3 as Icon" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += ",StrNit2 as Nit2" & vbCrLf
        Return Strsql

    End Function
    Private Function Sql1587(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Cobrar" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += ",StrNit2 as Nit2" & vbCrLf
        Return Strsql

    End Function
    Private Function Sql1588(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Pagar" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += ",StrNit2 as Nit2" & vbCrLf
        Return Strsql

    End Function
    Private Function Sql1647(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",IntValor1 as Total" & vbCrLf
        Strsql += ",IntValor2 as Ing" & vbCrLf
        Strsql += ",IntValor3 as Ret" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If
        Strsql += ",StrTipoDoc2 as TDoc2" & vbCrLf
        Strsql += SqlTercero2(True)
        Strsql += ",StrDireccion2 as Direccion2" & vbCrLf
        Strsql += ",StrDpto2 as Dpto2" & vbCrLf
        Strsql += ",StrMunicipio2 as Municipio2" & vbCrLf
        Strsql += ",StrPais2 as Pais2" & vbCrLf

        Return Strsql


    End Function
    Private Function Sql2275(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",StrEmail as Email" & vbCrLf
        Strsql += ",IntValor2 as Renta" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor1 as ValTotal" & vbCrLf
        End If

        Return Strsql


    End Function
    Private Function Sql2276(ByVal PTotal As Boolean) As String


        Dim Strsql As String

        Strsql = ",StrConcepto as entinfo" & vbCrLf

        Strsql += ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()

        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf

        Strsql += ",IntValor1 as pasa" & vbCrLf
        Strsql += ",IntValor2 as paec" & vbCrLf
		Strsql += ",IntValor20 as pabop" & vbCrLf
		Strsql += ",IntValor22 as vaex" & vbCrLf
        Strsql += ",IntValor3 as paho" & vbCrLf
        Strsql += ",IntValor4 as pase" & vbCrLf
        Strsql += ",IntValor5 as paco" & vbCrLf
        Strsql += ",IntValor6 as papre" & vbCrLf
        Strsql += ",IntValor7 as pavia" & vbCrLf
        Strsql += ",IntValor8 as paga" & vbCrLf
        Strsql += ",IntValor9 as patra" & vbCrLf
		Strsql += ",IntValor21 as vapo" & vbCrLf
        Strsql += ",IntValor10 as potro" & vbCrLf
        Strsql += ",IntValor11 as cein" & vbCrLf
		Strsql += ",IntValor27 as ceco" & vbCrLf
		Strsql += ",IntValor28 as auce" & vbCrLf
        Strsql += ",IntValor12 as peju" & vbCrLf
        Strsql += ",IntValor13 as tingbtp" & vbCrLf
        Strsql += ",IntValor14 as apos" & vbCrLf
        Strsql += ",IntValor15 as apof" & vbCrLf
		Strsql += ",IntValor29 as aprais" & vbCrLf
        Strsql += ",IntValor16 as apov" & vbCrLf
        Strsql += ",IntValor17 as apafc" & vbCrLf
        Strsql += ",IntValor18 as apavc" & vbCrLf
        Strsql += ",IntValor19 as vare" & vbCrLf
		Strsql += ",IntValor30 as ivav" & vbCrLf
		Strsql += ",IntValor31 as rfiva" & vbCrLf
		Strsql += ",IntValor23 as pagahuvt" & vbCrLf
		Strsql += ",IntValor32 as vilap" & vbCrLf
		Strsql += ",IntValor33 as tdocde" & vbCrLf
		Strsql += ",IntValor34 as nitde" & vbCrLf
		Strsql += ",IntValor24 as identfc" & vbCrLf
        Strsql += ",IntValor25 as tdocpcc" & vbCrLf
        Strsql += ",IntValor26 as nitpcc" & vbCrLf
        If PTotal Then
            Strsql += ",StrTipoDoc as ValTotal" & vbCrLf
        End If
        Return Strsql


    End Function
    Private Function Sql2278(ByVal PTotal As Boolean) As String


        Dim Strsql As String
        Strsql = ",StrTipoDoc as TDoc" & vbCrLf
        Strsql += SqlTercero()
        Strsql += ",StrDireccion as Direccion" & vbCrLf
        Strsql += ",StrDpto as Dpto" & vbCrLf
        Strsql += ",StrMunicipio as Municipio" & vbCrLf
        Strsql += ",StrPais as Pais" & vbCrLf
        Strsql += ",StrEmail as Email" & vbCrLf
        Strsql += ",IntValor1 as Clase" & vbCrLf
        Strsql += ",IntValor2 as VTotal" & vbCrLf
        If PTotal Then
            Strsql += ",IntValor2 as ValTotal" & vbCrLf
        End If
        Return Strsql
    End Function

    Public Function SqlTercero() As String
        Dim Strsql As String
        Strsql = ",StrNit as Nit" & vbCrLf
        'Se Valida los Formatos y el año para no cargar el DV en el excel
        If Formato.Valor = 1001 Or Formato.Valor = 1007 Then
            If Cl_VariablesGlobales.AgnoActual < 2018 Then
                Strsql += ",StrDv as Dv" & vbCrLf
            End If
        Else
            Strsql += ",StrDv as Dv" & vbCrLf
        End If

        Strsql += ",StrPApellido as PApellido" & vbCrLf
        Strsql += ",StrSApellido as SApellido" & vbCrLf
        Strsql += ",StrPNombre as PNombre" & vbCrLf
        Strsql += ",StrSNombre as SNombre" & vbCrLf
        Strsql += ",StrRazSocial as RazSocial" & vbCrLf
        Return Strsql
    End Function

    Public Function SqlTercero1004() As String
        Dim Strsql As String
        Strsql = ",StrNit as Nit" & vbCrLf

        Strsql += ",StrPApellido as PApellido" & vbCrLf
        Strsql += ",StrSApellido as SApellido" & vbCrLf
        Strsql += ",StrPNombre as PNombre" & vbCrLf
        Strsql += ",StrSNombre as SNombre" & vbCrLf
        Strsql += ",StrRazSocial as RazSocial" & vbCrLf
        Return Strsql
    End Function
    Public Function SqlTercero2(ByVal Pdv As Boolean) As String
        Dim Strsql As String
        Strsql = ",StrNit2 as Nit2" & vbCrLf
        If Pdv Then
            Strsql += ",StrDv2 as Dv2" & vbCrLf
        End If

        Strsql += ",StrPApellido2 as PApellido2" & vbCrLf
        Strsql += ",StrSApellido2 as SApellido2" & vbCrLf
        Strsql += ",StrPNombre2 as PNombre2" & vbCrLf
        Strsql += ",StrSNombre2 as SNombre2" & vbCrLf
        Strsql += ",StrRazSocial2 as RazSocial2" & vbCrLf
        Return Strsql
    End Function
    Private Sub FormatoGridFormato()
        Select Case Forma.TblFormato.TxtClave.Text
            Case "0000"
                FormatoGrid0000()
            Case "1001"
                FormatoGrid1001()
            Case "1003"
                FormatoGrid1003()
            Case "1004"
                FormatoGrid1004()
            Case "1005"
                FormatoGrid1005()
            Case "1006"
                FormatoGrid1006()
            Case "1007"
                FormatoGrid1007()
            Case "1008"
                FormatoGrid1008()
            Case "1009"
                FormatoGrid1009()
            Case "1010"
                FormatoGrid1010()
            Case "1011"
                FormatoGrid1011()
            Case "1012"
                FormatoGrid1012()
            Case "1016"
                FormatoGrid1016()
            Case "1017"
                FormatoGrid1017()
            Case "1018"
                FormatoGrid1018()
            Case "1027"
                FormatoGrid1027()
            Case "1043"
                FormatoGrid1043()
            Case "1045"
                FormatoGrid1045()
            Case "1054"
                FormatoGrid1054()
            Case "1055"
                FormatoGrid1055()
            Case "1585"
                FormatoGrid1585()
            Case "1586"
                FormatoGrid1586()
            Case "1587"
                FormatoGrid1587()
            Case "1588"
                FormatoGrid1588()
            Case "1647"
                FormatoGrid1647()
            Case "2275"
                FormatoGrid2275()
            Case "2276"
                FormatoGrid2276()
            Case "2278"
                FormatoGrid2278()
            Case Else
                Forma.TblFormato.TxtClave.Text = Forma.TblFormato.TxtClave.Text
                Cl_FuncionesForms.MensajeCritico("Formato No Soportado")
        End Select
    End Sub
    Private Sub FormatoGrid0000()
        PonerFormatoValorCampo("Debito")
        PonerFormatoValorCampo("Credito")
        PonerFormatoValorCampo("Base")
        PonerFormatoValorCampo("Saldo")

    End Sub
    Private Sub FormatoGrid1001()

        PonerFormatoValorCampo("Pago")
        PonerFormatoValorCampo("PNDed")
        PonerFormatoValorCampo("IDed")
        PonerFormatoValorCampo("INDed")
        PonerFormatoValorCampo("RetP")
        PonerFormatoValorCampo("RetA")
        PonerFormatoValorCampo("Comun")
        If Cl_VariablesGlobales.AgnoActual >= 2018 Then
            PonerFormatoValorCampo("NDom")
        Else
            PonerFormatoValorCampo("Simp")
            PonerFormatoValorCampo("NDom")
            PonerFormatoValorCampo("Rcree")
            PonerFormatoValorCampo("Rasumc")
        End If
        'PonerFormatoValorCampo("Simp")
        PonerFormatoValorCampo("NDom")
        'PonerFormatoValorCampo("Rcree")
        'PonerFormatoValorCampo("Rasumc")
        ''Strsql += ",IntValor3 as IDed" & vbCrLf
        ''Strsql += ",IntValor4 as INDed" & vbCrLf
        ''Strsql += ",IntValor5 as RetP" & vbCrLf
        ''Strsql += ",IntValor6 as RetA" & vbCrLf
        ''Strsql += ",IntValor7 as Comun" & vbCrLf
        ''Strsql += ",IntValor8 as Simp" & vbCrLf
        ''Strsql += ",IntValor9 as NDom" & vbCrLf

    End Sub
    Private Sub FormatoGrid1003()
        PonerFormatoValorCampo("Valor")
        PonerFormatoValorCampo("Ret")

    End Sub
    Private Sub FormatoGrid1004()
        PonerFormatoValorCampo("vdescol")
        PonerFormatoValorCampo("VDes")

    End Sub
    Private Sub FormatoGrid1005()
        PonerFormatoValorCampo("VImp")
        PonerFormatoValorCampo("IvaDe")
    End Sub
    Private Sub FormatoGrid1006()
        PonerFormatoValorCampo("Imp")
        PonerFormatoValorCampo("Iva")
        PonerFormatoValorCampo("Icon")

    End Sub
    Private Sub FormatoGrid1007()
        If Cl_VariablesGlobales.AgnoActual >= 2018 Then
            PonerFormatoValorCampo("ibru")
            PonerFormatoValorCampo("dred")
        Else
            PonerFormatoValorCampo("IPro")
            PonerFormatoValorCampo("ICon")
            PonerFormatoValorCampo("IMan")
            PonerFormatoValorCampo("IExp")
            PonerFormatoValorCampo("IFid")
            PonerFormatoValorCampo("ITer")
            PonerFormatoValorCampo("Dev")
        End If

    End Sub
    Private Sub FormatoGrid1008()
        PonerFormatoValorCampo("Sal")

    End Sub
    Private Sub FormatoGrid1009()
        PonerFormatoValorCampo("Sal")

    End Sub
    Private Sub FormatoGrid1010()
        PonerFormatoValorCampo("Val")
        PonerFormatoValorCampo("Por")
        PonerFormatoValorCampo("Dec")

    End Sub
    Private Sub FormatoGrid1011()
        PonerFormatoValorCampo("Sal")

    End Sub
    Private Sub FormatoGrid1012()
        PonerFormatoValorCampo("Val")

    End Sub
    Private Sub FormatoGrid1016()

        PonerFormatoValorCampo("Pag")
        PonerFormatoValorCampo("Iva")
        PonerFormatoValorCampo("Prac")
        PonerFormatoValorCampo("Asum")
        PonerFormatoValorCampo("Comun")
        PonerFormatoValorCampo("Simp")
        PonerFormatoValorCampo("NDom")
        PonerFormatoValorCampo("Rcree")
        PonerFormatoValorCampo("Rasumc")

    End Sub
    Private Sub FormatoGrid1017()
        PonerFormatoValorCampo("Ing")
        PonerFormatoValorCampo("Des")

    End Sub
    Private Sub FormatoGrid1018()
        PonerFormatoValorCampo("Sal")
    End Sub
    Private Sub FormatoGrid1027()
        PonerFormatoValorCampo("Sal")
    End Sub
    Private Sub FormatoGrid1043()
        PonerFormatoValorCampo("Pag")
        PonerFormatoValorCampo("Iva")
        PonerFormatoValorCampo("Pract")
        PonerFormatoValorCampo("Asum")
        PonerFormatoValorCampo("Comun")
        PonerFormatoValorCampo("Simpl")
        PonerFormatoValorCampo("Nodom")
        PonerFormatoValorCampo("Rcree")
        PonerFormatoValorCampo("Rasumc")
    End Sub
    Private Sub FormatoGrid1045()
        PonerFormatoValorCampo("Ing")
        PonerFormatoValorCampo("Dev")

    End Sub
    Private Sub FormatoGrid1054()
        PonerFormatoValorCampo("Impd")
        PonerFormatoValorCampo("Ivar")
    End Sub
    Private Sub FormatoGrid1055()
        PonerFormatoValorCampo("Igen")
        PonerFormatoValorCampo("Irec")
        PonerFormatoValorCampo("Icon")
    End Sub
    Private Sub FormatoGrid1585()
        PonerFormatoValorCampo("Des")
        PonerFormatoValorCampo("Iva")
    End Sub
    Private Sub FormatoGrid1586()
        PonerFormatoValorCampo("Gene")
        PonerFormatoValorCampo("Iva")
        PonerFormatoValorCampo("Icon")
    End Sub
    Private Sub FormatoGrid1587()
        PonerFormatoValorCampo("Cobrar")
    End Sub
    Private Sub FormatoGrid1588()
        PonerFormatoValorCampo("Pagar")
    End Sub
    Private Sub FormatoGrid1647()
        PonerFormatoValorCampo("Total")
        PonerFormatoValorCampo("Ing")
        PonerFormatoValorCampo("Ret")

    End Sub
    Private Sub FormatoGrid2275()
        'PonerFormatoValorCampo("Total")
        PonerFormatoValorCampo("Renta")
    End Sub
    Private Sub FormatoGrid2276()
        PonerFormatoValorCampo("pasa")
        PonerFormatoValorCampo("paec")
        PonerFormatoValorCampo("paho")
        PonerFormatoValorCampo("pase")
        PonerFormatoValorCampo("paco")
        PonerFormatoValorCampo("papre")
        PonerFormatoValorCampo("pavia")
        PonerFormatoValorCampo("paga")
        PonerFormatoValorCampo("patra")
        PonerFormatoValorCampo("potro")
        PonerFormatoValorCampo("cein")
        PonerFormatoValorCampo("peju")
        PonerFormatoValorCampo("tingbtp")
        PonerFormatoValorCampo("apos")
        PonerFormatoValorCampo("apof")
        PonerFormatoValorCampo("apov")
        PonerFormatoValorCampo("apafc")
        PonerFormatoValorCampo("apavc")
        PonerFormatoValorCampo("vare")
        PonerFormatoValorCampo("pabop")
        PonerFormatoValorCampo("vapo")
        PonerFormatoValorCampo("vaex")
        PonerFormatoValorCampo("identfc")
        PonerFormatoValorCampo("tdocpcc")
        PonerFormatoValorCampo("nitpcc")
        PonerFormatoValorCampo("ceco")
        PonerFormatoValorCampo("auce")
        PonerFormatoValorCampo("aprais")
        PonerFormatoValorCampo("ivav")
        PonerFormatoValorCampo("rfiva")
        PonerFormatoValorCampo("vilap")
        PonerFormatoValorCampo("tdocde")
        PonerFormatoValorCampo("nitde")


        With Forma.DgrDetalle1.GridView1
            .Columns("RazSocial").Visible = False
        End With
    End Sub
    Private Sub FormatoGrid2278()
        'PonerFormatoValorCampo("Clase")
        PonerFormatoValorCampo("VTotal")


    End Sub
    Public Sub PonerFormatoValorCampo(ByVal PCampo As String)
        With Forma.DgrDetalle1
            .GridView1.Columns(PCampo).Width = 80
            .GridView1.Columns(PCampo).ToolTip = Cl_FuncionesBD.GetMMFormatosValorCampoString(Forma.TblFormato.TxtClave.Text, PCampo, "StrDescripcion")
            .PonerTotalGrid(PCampo, 1)
        End With
    End Sub
    Public Sub GenerarXml()
        Dim Genera As Boolean = True
        Dim StrSql As String
        Try

            Cl_Funciones.IniciarBarrarProgreso(" ... Generando Archivo ...", True, False)
            StrSql = FormatoSql(True)




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            'Printvalor = 0
            'PrIntCantidad = 0
            For J = 0 To Lector.Rows.Count - 1
                PrIntValorW = Math.Abs(Int(Lector.Rows(J)("ValTotal")))
                PrIntValorT = PrIntValorT + PrIntValorW
                PrIntCantidad = PrIntCantidad + 1
            Next J

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            J = 0



            Dim VArchivo As String
            VArchivo = Forma.TxtArchivo.Text
            Cl_FuncionesArchivos.EliminarArchivo(VArchivo)

            Dim VPlano As New StreamWriter(VArchivo)

            'fso = CreateObject("scripting.filesystemobject")
            'Archivo = fso.CreateTextFile(TxtArchivo.Text)

            '  Pfec = Format(Now, "YYYY-MM-DDTHH:MM:SS")

            'VPlano.WriteLine(Linea)
            'VPlano.Flush()
            VPlano.WriteLine("<?xml version='1.0' encoding='ISO-8859-1'?>")
            VPlano.WriteLine("<mas xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'")
            VPlano.WriteLine("xsi:noNamespaceSchemaLocation='" & Forma.TblFormato.TxtClave.Text & ".xsd'>")
            VPlano.WriteLine("<Cab>")
            VPlano.WriteLine("<Ano>" & Cl_VariablesGlobales.AgnoActual & "</Ano>")
            VPlano.WriteLine("<CodCpt>" & Concepto.Valor & "</CodCpt>")
            VPlano.WriteLine("<Formato>" & Formato.Valor & "</Formato>")
            VPlano.WriteLine("<Version>" & Version.Valor & "</Version>")
            VPlano.WriteLine("<NumEnvio>" & Envio.Valor & "</NumEnvio>")
            'VPlano.WriteLine("<FecEnvio>" & Format(Now.Date, "YYYY-MM-DDTHH:MM:SS") & "</FecEnvio>")
            VPlano.WriteLine("<FecEnvio>" & Cl_FuncionesFecha.Fecha(Now) & "T" & Cl_FuncionesFecha.Hora(Now) & "</FecEnvio>")
            VPlano.WriteLine("<FecInicial>" & Forma.DatFechaI.EditValue & "</FecInicial>")
            VPlano.WriteLine("<FecFinal>" & Forma.DatFechaF.EditValue & "</FecFinal>")
            VPlano.WriteLine("<ValorTotal>" & PrIntValorT & "</ValorTotal>")
            VPlano.WriteLine("<CantReg>" & PrIntCantidad & "</CantReg>")
            VPlano.WriteLine("</Cab>")


            PrIntValorT = 0
            PrIntCantidad = 0

            For J = 0 To Lector.Rows.Count - 1

                Select Case Forma.TblFormato.TxtClave.Text
                    Case "1001"
                        Formato1001(Lector, J)
                        'Case "1002"
                        '   Formato1002(Lector, J)
                    Case "1003"
                        Formato1003(Lector, J)
                    Case "1004"
                        Formato1004(Lector, J)
                    Case "1005"
                        Formato1005(Lector, J)
                    Case "1006"
                        Formato1006(Lector, J)
                    Case "1007"
                        Formato1007(Lector, J)
                    Case "1008"
                        Formato1008(Lector, J)
                    Case "1009"
                        Formato1009(Lector, J)
                    Case "1010"
                        Formato1010(Lector, J)
                    Case "1011"
                        Formato1011(Lector, J)
                    Case "1012"
                        Formato1012(Lector, J)
                    Case "1016"
                        Formato1016(Lector, J)
                    Case "1017"
                        Formato1017(Lector, J)
                    Case "1018"
                        Formato1018(Lector, J)
                    Case "1027"
                        Formato1027(Lector, J)
                    Case "1043"
                        Formato1043(Lector, J)
                    Case "1045"
                        Formato1045(Lector, J)
                    Case "1054"
                        Formato1054(Lector, J)
                    Case "1055"
                        Formato1055(Lector, J)
                    Case "1585"
                        Formato1585(Lector, J)
                    Case "1586"
                        Formato1586(Lector, J)
                    Case "1587"
                        Formato1587(Lector, J)
                    Case "1588"
                        Formato1588(Lector, J)
                    Case "1647"
                        Formato1647(Lector, J)
                    Case "2275"
                        Formato2275(Lector, J)
                    Case "2276"
                        Formato2276(Lector, J)
                    Case "2278"
                        Formato2278(Lector, J)
                    Case Else
                        Forma.TblFormato.TxtClave.Text = Forma.TblFormato.TxtClave.Text
                        'Cl_FuncionesForms.MensajedeInconsistencia("", "El Archivo debe ser Generado en Excel", False)
                        Cl_Funciones.PararBarraProgreso()
                        Cl_FuncionesForms.MensajeCritico("El Archivo debe ser Generado en Excel")
                        J = Lector.Rows.Count
                        Genera = False
                End Select
                VPlano.WriteLine(a)
            Next J

            VPlano.WriteLine("</mas>")

            VPlano.Close()
            Cl_Funciones.PararBarraProgreso()
            If Genera Then
                Cl_FuncionesForms.MensajeSatisfactorio("Archivo Generado")
            End If

        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1001(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<pagos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " pago='" & Lector.Rows(J)("Pago") & "'"
            a = a & " pnded='" & Lector.Rows(J)("Pnded") & "'"
            a = a & " ided='" & Lector.Rows(J)("ided") & "'"
            a = a & " inded='" & Lector.Rows(J)("inded") & "'"
            a = a & " retp='" & Lector.Rows(J)("retp") & "'"
            a = a & " reta='" & Lector.Rows(J)("reta") & "'"
            a = a & " comun='" & Lector.Rows(J)("comun") & "'"
            If Cl_VariablesGlobales.AgnoActual >= 2018 Then
                a = a & " ndom='" & Lector.Rows(J)("ndom") & "'"
            Else
                a = a & " simp='" & Lector.Rows(J)("simp") & "'"
                a = a & " ndom='" & Lector.Rows(J)("ndom") & "'"
                a = a & " rcree='" & Lector.Rows(J)("Rcree") & "'"
                a = a & " rasumc='" & Lector.Rows(J)("Rasumc") & "'"
            End If

            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub XFormato1002(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<rets "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TipoDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " vabo='" & Lector.Rows(J)("Base") & "'"
            a = a & " vret='" & Lector.Rows(J)("Valor") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1003(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<rets "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mcpo='" & Lector.Rows(J)("Municipio") & "'"
            'a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " valor='" & Lector.Rows(J)("Valor") & "'"
            a = a & " ret='" & Lector.Rows(J)("Ret") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1004(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<descuentos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            TerceroNew(Lector, J)
            a = a & " vdes='" & Lector.Rows(J)("VDes") & "'"
            a = a & " vdescol='" & Lector.Rows(J)("vdescol") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1005(ByVal Lector As DataTable, ByVal J As Integer)

        Try
            a = "<impventas "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " vimp='" & Lector.Rows(J)("VImp") & "'"
            a = a & " ivade='" & Lector.Rows(J)("IvaDe") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1006(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<impoventas "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " imp='" & Lector.Rows(J)("Imp") & "'"
            a = a & " iva='" & Lector.Rows(J)("Iva") & "'"
            a = a & " icon='" & Lector.Rows(J)("Icon") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1007(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<ingresos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"

            If Cl_VariablesGlobales.AgnoActual >= 2018 Then
                a = a & " ibru='" & Lector.Rows(J)("ibru") & "'"
                a = a & " dred='" & Lector.Rows(J)("dred") & "'"
            Else
                a = a & " ipro='" & Lector.Rows(J)("IPro") & "'"
                a = a & " icon='" & Lector.Rows(J)("ICon") & "'"
                a = a & " iman='" & Lector.Rows(J)("IMan") & "'"
                a = a & " iexp='" & Lector.Rows(J)("IExp") & "'"
                a = a & " ifid='" & Lector.Rows(J)("IFid") & "'"
                a = a & " iter='" & Lector.Rows(J)("ITer") & "'"
                a = a & " dev='" & Lector.Rows(J)("Dev") & "'"
            End If

            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1008(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<saldoscc "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " sal='" & Lector.Rows(J)("Sal") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1009(ByVal Lector As DataTable, ByVal J As Integer)

        Try
            a = "<saldoscp "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " sal='" & Lector.Rows(J)("Sal") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1010(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<socios "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " val='" & Lector.Rows(J)("Val") & "'"
            a = a & " por='" & Lector.Rows(J)("Por") & "'"
            a = a & " dec='" & Lector.Rows(J)("Dec") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1011(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<decl "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " sal='" & Lector.Rows(J)("Sal") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1012(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<dectri "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " val='" & Lector.Rows(J)("Val") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1016(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<pagos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " pag='" & Lector.Rows(J)("Pag") & "'"
            a = a & " iva='" & Lector.Rows(J)("Iva") & "'"
            a = a & " prac='" & Lector.Rows(J)("Prac") & "'"
            a = a & " asum='" & Lector.Rows(J)("Asum") & "'"
            a = a & " comun='" & Lector.Rows(J)("Comun") & "'"
            a = a & " simp='" & Lector.Rows(J)("Simp") & "'"
            a = a & " ndom='" & Lector.Rows(J)("ndom") & "'"
            a = a & " rcree='" & Lector.Rows(J)("Rcree") & "'"
            a = a & " rasumc='" & Lector.Rows(J)("Rasumc") & "'"
            a = a & " tdocm='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nitm='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1m='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2m='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1m='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2m='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razm='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1017(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<ingresos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " ing='" & Lector.Rows(J)("Ing") & "'"
            a = a & " des='" & Lector.Rows(J)("Des") & "'"
            a = a & " tdocm='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nitm='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1m='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2m='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1m='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2m='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razm='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1018(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<pagos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " sal='" & Lector.Rows(J)("Sal") & "'"
            a = a & " tdocm='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nitm='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1m='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2m='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1m='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2m='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razm='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1027(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<salcp "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " sal='" & Lector.Rows(J)("Sal") & "'"
            a = a & " tdocm='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nitm='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1m='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2m='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1m='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2m='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razm='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1043(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<pagos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " pag='" & Lector.Rows(J)("Pag") & "'"
            a = a & " iva='" & Lector.Rows(J)("iva") & "'"
            a = a & " pract='" & Lector.Rows(J)("Pract") & "'"
            a = a & " asum='" & Lector.Rows(J)("Asum") & "'"
            a = a & " comun='" & Lector.Rows(J)("comun") & "'"
            a = a & " simpl='" & Lector.Rows(J)("simpl") & "'"
            a = a & " nodom='" & Lector.Rows(J)("nodom") & "'"
            a = a & " rcree='" & Lector.Rows(J)("Rcree") & "'"
            a = a & " rasumc='" & Lector.Rows(J)("Rasumc") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2='" & Lector.Rows(J)("Nit2") & "'"

            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1045(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<ingresos "
            a = a & "cpt='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " ing='" & Lector.Rows(J)("Ing") & "'"
            a = a & " dev='" & Lector.Rows(J)("Dev") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2='" & Lector.Rows(J)("Nit2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1054(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<impoventas "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " impd='" & Lector.Rows(J)("Impd") & "'"
            a = a & " ivar='" & Lector.Rows(J)("Ivar") & "'"
            a = a & " tdocm='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nitm='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1m='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2m='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1m='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2m='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razm='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1055(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<impoventas "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " igen='" & Lector.Rows(J)("Igen") & "'"
            a = a & " irec='" & Lector.Rows(J)("Irec") & "'"
            a = a & " icon='" & Lector.Rows(J)("Icon") & "'"
            a = a & " tdocm='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nitm='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1m='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2m='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1m='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2m='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razm='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Formato1585(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<impuestos "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " desc='" & Lector.Rows(J)("Des") & "'"
            a = a & " iva='" & Lector.Rows(J)("Iva") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2='" & Lector.Rows(J)("Nit2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1586(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<impuestos "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " gene='" & Lector.Rows(J)("Gene") & "'"
            a = a & " iva='" & Lector.Rows(J)("Iva") & "'"
            a = a & " icon='" & Lector.Rows(J)("Icon") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2='" & Lector.Rows(J)("Nit2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1587(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<saldos "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " cobrar='" & Lector.Rows(J)("Cobrar") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2='" & Lector.Rows(J)("Nit2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1588(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<saldos "
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " pagar='" & Lector.Rows(J)("Pagar") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2='" & Lector.Rows(J)("Nit2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato1647(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<ingresos "
            a = a & " con='" & Lector.Rows(J)("Concepto") & "'"
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            Tercero(Lector, J)
            'a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            'a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            'a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " vtotal='" & Lector.Rows(J)("Total") & "'"
            a = a & " ving='" & Lector.Rows(J)("Ing") & "'"
            a = a & " vret='" & Lector.Rows(J)("Ret") & "'"
            a = a & " tdoc2='" & Lector.Rows(J)("TDoc2") & "'"
            a = a & " nid2i='" & Lector.Rows(J)("Nit2") & "'"
            a = a & " apl1i='" & Lector.Rows(J)("PApellido2") & "'"
            a = a & " apl2i='" & Lector.Rows(J)("SApellido2") & "'"
            a = a & " nom1i='" & Lector.Rows(J)("PNombre2") & "'"
            a = a & " nom2i='" & Lector.Rows(J)("SNombre2") & "'"
            a = a & " razi='" & Lector.Rows(J)("RazSocial2") & "'"
            a = a & " dir='" & Lector.Rows(J)("Direccion2") & "'"
            a = a & " cdpt='" & Lector.Rows(J)("Dpto2") & "'"
            a = a & " cmcp='" & Lector.Rows(J)("Municipio2") & "'"
            a = a & " paist='" & Lector.Rows(J)("Pais2") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato2275(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<ingresos "
            a = a & " cpt='" & Lector.Rows(J)("Concepto") & "'"
            TerceroNew(Lector, J)
            a = a & " vrenta='" & Lector.Rows(J)("Renta") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato2276(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<rentra "
            a = a & " entinfo='" & Lector.Rows(J)("entinfo") & "'"
            Terceroe(Lector, J)
            a = a & " pasa='" & Lector.Rows(J)("pasa") & "'"
            a = a & " paec='" & Lector.Rows(J)("paec") & "'"
            a = a & " paho='" & Lector.Rows(J)("paho") & "'"
            a = a & " pase='" & Lector.Rows(J)("pase") & "'"
            a = a & " paco='" & Lector.Rows(J)("paco") & "'"
            a = a & " papre='" & Lector.Rows(J)("papre") & "'"
            a = a & " pavia='" & Lector.Rows(J)("pavia") & "'"
            a = a & " paga='" & Lector.Rows(J)("paga") & "'"
            a = a & " patra='" & Lector.Rows(J)("patra") & "'"
            a = a & " potro='" & Lector.Rows(J)("potro") & "'"
            a = a & " cein='" & Lector.Rows(J)("cein") & "'"
            a = a & " peju='" & Lector.Rows(J)("peju") & "'"
            a = a & " tingbtp='" & Lector.Rows(J)("tingbtp") & "'"
            a = a & " apos='" & Lector.Rows(J)("apos") & "'"
            a = a & " apof='" & Lector.Rows(J)("apof") & "'"
            a = a & " apov='" & Lector.Rows(J)("apov") & "'"
            a = a & " apafc='" & Lector.Rows(J)("apafc") & "'"
            a = a & " apavc='" & Lector.Rows(J)("apavc") & "'"
            a = a & " vare='" & Lector.Rows(J)("vare") & "'"
			a = a & " pabop='" & Lector.Rows(J)("pabop") & "'"
			a = a & " vapo='" & Lector.Rows(J)("vapo") & "'"
			a = a & " vaex='" & Lector.Rows(J)("vaex") & "'"
            a = a & " pagahuvt='" & Lector.Rows(J)("pagahuvt") & "'"
            a = a & " identfc='" & Lector.Rows(J)("identfc") & "'"
            a = a & " tdocpcc='" & Lector.Rows(J)("tdocpcc") & "'"
            a = a & " nitpcc='" & Lector.Rows(J)("nitpcc") & "'"
			If Cl_VariablesGlobales.AgnoActual >= 2022 Then
				a = a & " ceco='" & Lector.Rows(J)("ceco") & "'"
				a = a & " auce='" & Lector.Rows(J)("auce") & "'"
				a = a & " aprais='" & Lector.Rows(J)("aprais") & "'"
				a = a & " ivav='" & Lector.Rows(J)("ivav") & "'"
				a = a & " rfiva='" & Lector.Rows(J)("rfiva") & "'"
				a = a & " vilap='" & Lector.Rows(J)("vilap") & "'"
				a = a & " tdocde='" & Lector.Rows(J)("tdocde") & "'"
				a = a & " nitde='" & Lector.Rows(J)("nitde") & "'"
			End If

            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub Formato2278(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = "<comprabonos "
            a = a & " tdocb='" & Lector.Rows(J)("TDoc") & "'"
            a = a & " nitb='" & Lector.Rows(J)("Nit") & "'"
            a = a & " pap='" & Lector.Rows(J)("PApellido") & "'"
            a = a & " sap='" & Lector.Rows(J)("SApellido") & "'"
            a = a & " pno='" & Lector.Rows(J)("PNombre") & "'"
            a = a & " ono='" & Lector.Rows(J)("SNombre") & "'"
            a = a & " raz='" & Lector.Rows(J)("RazSocial") & "'"
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " email='" & Lector.Rows(J)("Email") & "'"
            a = a & " clasebn='" & Lector.Rows(J)("Clase") & "'"
            a = a & " vtotal='" & Lector.Rows(J)("VTotal") & "'"
            a = a & "/>"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub Tercero(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = a & " nid='" & Lector.Rows(J)("Nit") & "'"
            'se valida el formato para saber si carga el Dv en el xml
            Select Case Forma.TblFormato.TxtClave.Text
                Case "1001", "1007"
                    If Cl_VariablesGlobales.AgnoActual < 2018 Then
                        If Len(Lector.Rows(J)("Dv")) > 0 Then
                            a = a & " dv='" & Lector.Rows(J)("Dv") & "'"
                        End If
                    End If
                Case Else
                    If Len(Lector.Rows(J)("Dv")) > 0 Then
                        a = a & " dv='" & Lector.Rows(J)("Dv") & "'"
                    End If
            End Select

            a = a & " apl1='" & Lector.Rows(J)("PApellido") & "'"
            a = a & " apl2='" & Lector.Rows(J)("SApellido") & "'"
            a = a & " nom1='" & Lector.Rows(J)("PNombre") & "'"
            a = a & " nom2='" & Lector.Rows(J)("SNombre") & "'"
            a = a & " raz='" & Lector.Rows(J)("RazSocial") & "'"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub TerceroNew(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = a & " tdoc='" & Lector.Rows(J)("TDoc") & "'"
            a = a & " nit='" & Lector.Rows(J)("Nit") & "'"
            a = a & " pap='" & Lector.Rows(J)("PApellido") & "'"
            a = a & " sap='" & Lector.Rows(J)("SApellido") & "'"
            a = a & " pno='" & Lector.Rows(J)("PNombre") & "'"
            a = a & " ono='" & Lector.Rows(J)("SNombre") & "'"
            a = a & " raz='" & Lector.Rows(J)("RazSocial") & "'"
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            a = a & " email='" & Lector.Rows(J)("Email") & "'"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub Terceroe(ByVal Lector As DataTable, ByVal J As Integer)
        Try
            a = a & " tdocb='" & Lector.Rows(J)("TDoc") & "'"
            a = a & " nitb='" & Lector.Rows(J)("Nit") & "'"
            a = a & " pap='" & Lector.Rows(J)("PApellido") & "'"
            a = a & " sap='" & Lector.Rows(J)("SApellido") & "'"
            a = a & " pno='" & Lector.Rows(J)("PNombre") & "'"
            a = a & " ono='" & Lector.Rows(J)("SNombre") & "'"
            a = a & " dir='" & Lector.Rows(J)("Direccion") & "'"
            a = a & " dpto='" & Lector.Rows(J)("Dpto") & "'"
            a = a & " mun='" & Lector.Rows(J)("Municipio") & "'"
            a = a & " pais='" & Lector.Rows(J)("Pais") & "'"
            'a = a & " email='" & Lector.Rows(J)("Email") & "'"
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Public Sub Consultar(ByVal PIncTercero2 As Boolean)

        Dim StrSql As String
        Dim TerceroDef As String
        Dim J As Integer

        Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, True)

        Try

            Cl_Funciones.IniciarBarrarProgreso(" ... Cargando Datos ...", True, False)
            TerceroDef = "222222222"
            StrSql = "Delete from TblMMTemporal "
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            StrSql = "Delete from TblMMDatos " & vbCrLf
            StrSql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And StrFormato ='" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            LeerDetalle(True)

            StrSql = "SELECT TblMMParametros.StrConcepto as Concepto" & vbCrLf
            'valida si toma el tercero o el tercero 2
            If Forma.ChkTercero2.Checked Then
                StrSql += ",StrTercero2 as Tercero" & vbCrLf
            Else
                StrSql += ",StrTercero as Tercero" & vbCrLf
            End If

            If PIncTercero2 Then
                StrSql += ",StrTercero2 as Tercero2" & vbCrLf
            Else
                StrSql += ",0 as Tercero2" & vbCrLf
            End If
            For J = 1 To 34
                StrSql += ",CASE TblMMParametros.IntCol  When " & J & " THEN " & vbCrLf
                StrSql += "CASE TblMMParametros.IntTipo " & vbCrLf
                StrSql += "When 0 THEN Sum(TblConSaldos.IntSaldo)  " & vbCrLf
                StrSql += "End" & vbCrLf
                StrSql += "ELSE 0 END AS Valor" & J & vbCrLf
            Next
            StrSql += ",CASE TblMMParametros.IntTipo " & vbCrLf
            'StrSql += ",CASE TblMMParametros.IntVrTope " & vbCrLf
            StrSql += "When 0 THEN Sum(TblConSaldos.IntSaldo)  " & vbCrLf
            StrSql += "ELSE 0 END AS Total" & vbCrLf
            StrSql += ",TblMMParametros.IntTope as Tope" & vbCrLf

            StrSql += ",TblMMParametros.BitCambiaSigno as CambiaSigno" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += "FROM QryConSaldosNIIF as TblConSaldos " & vbCrLf
                'StrSql += "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            Else
                StrSql += "FROM QryConSaldosPCGA as TblConSaldos " & vbCrLf
                'StrSql += "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            End If

            StrSql += "INNER JOIN TblMMParametros  ON TblConSaldos.IntEmpresa = TblMMParametros.IntEmpresa and TblConSaldos.StrCuenta >= TblMMParametros.StrCuenta and TblConSaldos.StrCuenta <= TblMMParametros.StrCuentaF" & vbCrLf
            'StrSql += "INNER JOIN TblMMParametros  ON  TblPlanContable.StrIdCuenta >= TblMMParametros.StrCuenta and TblPlanContable.StrIdCuenta <= TblMMParametros.StrCuentaF" & vbCrLf
            StrSql += "Where TblConSaldos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "AND TblConSaldos.IntPeriodo=12" & vbCrLf
            StrSql += "AND TblConSaldos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "AND TblConSaldos.IntSaldo<>0 " & vbCrLf
            StrSql += "AND TblMMParametros.StrFormato='" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            StrSql += "AND TblMMParametros.inttipo=0" & vbCrLf
            'StrSql += "AND TblConSaldos.StrTercero<> '" & Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDian") & "'" & vbCrLf
            StrSql += "AND TblMMParametros.BitActiva=1" & vbCrLf
            StrSql += "GROUP BY TblMMParametros.StrConcepto  " & vbCrLf
            'valida si agrupa por el  tercero o el tercero 2
            If Forma.ChkTercero2.Checked Then
                StrSql += ",StrTercero2"
            Else
                StrSql += ", StrTercero" & vbCrLf
            End If

            If PIncTercero2 Then
                StrSql += ",StrTercero2"
            End If
            StrSql += ",TblMMParametros.IntTope,TblMMParametros.IntCol,TblMMParametros.IntTipo,TblMMParametros.BitCambiaSigno" & vbCrLf
            'StrSql += ",TblMMParametros.IntVrTope " & vbCrLf
            StrSql += "Union all" & vbCrLf
            StrSql += "SELECT TblMMParametros.StrConcepto as Concepto" & vbCrLf
            'StrSql += ", TblTerceros.StrIdTercero as Tercero" & vbCrLf

            'valida si toma el tercero o el tercero 2
            If Forma.ChkTercero2.Checked Then
                StrSql += ",StrTercero2 as Tercero" & vbCrLf
            Else
                StrSql += ",StrTercero as Tercero" & vbCrLf
            End If

            If PIncTercero2 Then
                StrSql += ",StrTercero2 as Tercero2" & vbCrLf
            Else
                StrSql += ",0 as Tercero2" & vbCrLf

            End If
            For J = 1 To 34
                StrSql += ",CASE TblMMParametros.IntCol  When " & J & " THEN " & vbCrLf
                StrSql += "CASE TblMMParametros.IntTipo " & vbCrLf
                StrSql += "When 0 THEN 0  " & vbCrLf
                StrSql += "When 1 THEN Sum(TblConSaldos.IntDebito)  " & vbCrLf
                StrSql += "When 2 THEN Sum(TblConSaldos.IntCredito)  " & vbCrLf
                StrSql += "When 3 THEN Sum(TblConSaldos.IntValor)  " & vbCrLf
                StrSql += "When 4 THEN Sum(TblConSaldos.IntBase)  " & vbCrLf
                StrSql += "When 5 THEN Sum(TblConSaldos.IntBase2)  " & vbCrLf
                StrSql += "End" & vbCrLf
                StrSql += "ELSE 0 END AS Valor" & J & vbCrLf
            Next
            StrSql += ",CASE TblMMParametros.IntTipo " & vbCrLf
            'StrSql += ",CASE TblMMParametros.IntVrTope " & vbCrLf
            StrSql += "When 0 THEN 0  " & vbCrLf
            StrSql += "When 1 THEN Sum(TblConSaldos.IntDebito)  " & vbCrLf
            StrSql += "When 2 THEN Sum(TblConSaldos.IntCredito)  " & vbCrLf
            StrSql += "When 3 THEN Sum(TblConSaldos.IntValor)  " & vbCrLf
            StrSql += "When 4 THEN Sum(TblConSaldos.IntBase)  " & vbCrLf
            StrSql += "When 5 THEN Sum(TblConSaldos.IntBase2)  " & vbCrLf
            StrSql += "ELSE 0 END AS Total" & vbCrLf
            StrSql += ",TblMMParametros.IntTope as Tope" & vbCrLf
            StrSql += ",TblMMParametros.BitCambiaSigno as CambiaSigno" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += "FROM QryConDetalleDocumentosNIIF as TblConSaldos " & vbCrLf
                'StrSql += "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            Else
                StrSql += "FROM QryConDetalleDocumentosPCGA as TblConSaldos " & vbCrLf
                'StrSql += "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            End If
            'StrSql += "INNER JOIN TblMMParametros  ON  TblPlanContable.StrIdCuenta >= TblMMParametros.StrCuenta and TblPlanContable.StrIdCuenta <= TblMMParametros.StrCuentaF" & vbCrLf
            StrSql += "INNER JOIN TblMMParametros  ON TblConSaldos.IntEmpresa = TblMMParametros.IntEmpresa and TblConSaldos.StrCuenta >= TblMMParametros.StrCuenta and TblConSaldos.StrCuenta <= TblMMParametros.StrCuentaF" & vbCrLf
            StrSql += "Where TblConSaldos.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "AND TblConSaldos.IntPeriodo<=12" & vbCrLf
            StrSql += "AND TblConSaldos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            'StrSql += "AND TblConSaldos.IntSaldo<>0 " & vbCrLf
            StrSql += "AND TblMMParametros.StrFormato='" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            StrSql += "AND TblConSaldos.StrTercero<> '" & Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDian") & "'" & vbCrLf
            StrSql += "AND TblMMParametros.BitActiva= 1" & vbCrLf
            StrSql += "AND TblMMParametros.inttipo<>0" & vbCrLf
            StrSql += "GROUP BY TblMMParametros.StrConcepto, StrTercero" & vbCrLf
            If PIncTercero2 Then
                StrSql += ",StrTercero2"
            End If
            StrSql += ",TblMMParametros.IntTope,TblMMParametros.IntCol,TblMMParametros.IntTipo,TblMMParametros.BitCambiaSigno" & vbCrLf
            'StrSql += ",TblMMParametros.IntVrTope " & vbCrLf


            Cl_FuncionesBD.ActualizaConsulta("QryMMDatos1", StrSql)

            StrSql = "select Concepto" & vbCrLf
            StrSql += ",Tercero" & vbCrLf
            StrSql += ",Tercero2" & vbCrLf
            For J = 1 To 34
                StrSql += ",CASE cambiasigno" & vbCrLf
                StrSql += "When 1 THEN Valor" & J & " * -1" & vbCrLf
                StrSql += "ELSE Valor" & J & " END AS Valor" & J & vbCrLf

            Next
            StrSql += ",CASE cambiasigno" & vbCrLf
            StrSql += "When 1 THEN total * -1" & vbCrLf
            StrSql += "ELSE Total END AS Total" & vbCrLf
            StrSql += ",Tope" & vbCrLf
            StrSql += "From QryMMDatos1" & vbCrLf

            Cl_FuncionesBD.ActualizaConsulta("QryMMDatos", StrSql)



            StrSql = "select Concepto,Tercero" & vbCrLf
            StrSql += ",Max(ABS(Total)) as Valor" & vbCrLf
            StrSql += ",Max(tope) as Tope" & vbCrLf
            StrSql += "from QryMMdatos" & vbCrLf
            StrSql += "Group by  Concepto,Tercero" & vbCrLf
            Cl_FuncionesBD.ActualizaConsulta("QryMMTopes", StrSql)


            StrSql = "select Concepto" & vbCrLf
            StrSql += ",Tercero " & vbCrLf
            StrSql += ",Tercero2 " & vbCrLf
            StrSql += ",Sum(Valor1) as Valor1" & vbCrLf
            StrSql += ",Sum(Valor2) as Valor2" & vbCrLf
            StrSql += ",Sum(Valor3) as Valor3" & vbCrLf
            StrSql += ",Sum(Valor4) as Valor4" & vbCrLf
            StrSql += ",Sum(Valor5) as Valor5" & vbCrLf
            StrSql += ",Sum(Valor6) as Valor6" & vbCrLf
            StrSql += ",Sum(Valor7) as Valor7" & vbCrLf
            StrSql += ",Sum(Valor8) as Valor8" & vbCrLf
            StrSql += ",Sum(Valor9) as Valor9" & vbCrLf
            StrSql += ",Sum(Valor10) as Valor10" & vbCrLf
            StrSql += ",Sum(Valor11) as Valor11" & vbCrLf
            StrSql += ",Sum(Valor12) as Valor12" & vbCrLf
            StrSql += ",Sum(Valor13) as Valor13" & vbCrLf
            StrSql += ",Sum(Valor14) as Valor14" & vbCrLf
            StrSql += ",Sum(Valor15) as Valor15" & vbCrLf
            StrSql += ",Sum(Valor16) as Valor16" & vbCrLf
            StrSql += ",Sum(Valor17) as Valor17" & vbCrLf
            StrSql += ",Sum(Valor18) as Valor18" & vbCrLf
            StrSql += ",Sum(Valor19) as Valor19" & vbCrLf
            StrSql += ",Sum(Valor20) as Valor20" & vbCrLf
            StrSql += ",Sum(Valor21) as Valor21" & vbCrLf
            StrSql += ",Sum(Valor22) as Valor22" & vbCrLf
            StrSql += ",Sum(Valor23) as Valor23" & vbCrLf
            StrSql += ",Sum(Valor24) as Valor24" & vbCrLf
            StrSql += ",Sum(Valor25) as Valor25" & vbCrLf
            StrSql += ",Sum(Valor26) as Valor26" & vbCrLf
			StrSql += ",Sum(Valor27) as Valor27" & vbCrLf
            StrSql += ",Sum(Valor28) as Valor28" & vbCrLf
            StrSql += ",Sum(Valor29) as Valor29" & vbCrLf
            StrSql += ",Sum(Valor30) as Valor30" & vbCrLf
            StrSql += ",Sum(Valor31) as Valor31" & vbCrLf
            StrSql += ",Sum(Valor32) as Valor32" & vbCrLf
            StrSql += ",Sum(Valor33) as Valor33" & vbCrLf
            StrSql += ",Sum(Valor34) as Valor34" & vbCrLf

            StrSql += ",Sum(Tope) as Tope" & vbCrLf
            StrSql += "from qrymmdatos" & vbCrLf
            'StrSql += "Where abs(Total) > 0" & vbCrLf
            StrSql += "Where Total > 0" & vbCrLf

            StrSql += "And Cast(Concepto as Varchar) + '-' + cast(Tercero as Varchar) In(" & vbCrLf
            StrSql += "select Cast(Concepto as Varchar) + '-' + cast(Tercero as Varchar) from qrymmtopes" & vbCrLf
            StrSql += "Where valor >= tope)" & vbCrLf


            StrSql += "Group by Concepto,Tercero,Tercero2 " & vbCrLf

            StrSql += "Union All" & vbCrLf

            StrSql += "select Concepto" & vbCrLf
            StrSql += ",'" & TerceroDef & "' As Tercero" & vbCrLf
            StrSql += ",'" & 0 & "' As Tercero2" & vbCrLf

            StrSql += ",Sum(Valor1) as Valor1" & vbCrLf
            StrSql += ",Sum(Valor2) as Valor2" & vbCrLf
            StrSql += ",Sum(Valor3) as Valor3" & vbCrLf
            StrSql += ",Sum(Valor4) as Valor4" & vbCrLf
            StrSql += ",Sum(Valor5) as Valor5" & vbCrLf
            StrSql += ",Sum(Valor6) as Valor6" & vbCrLf
            StrSql += ",Sum(Valor7) as Valor7" & vbCrLf
            StrSql += ",Sum(Valor8) as Valor8" & vbCrLf
            StrSql += ",Sum(Valor9) as Valor9" & vbCrLf
            StrSql += ",Sum(Valor10) as Valor10" & vbCrLf
            StrSql += ",Sum(Valor11) as Valor11" & vbCrLf
            StrSql += ",Sum(Valor12) as Valor12" & vbCrLf
            StrSql += ",Sum(Valor13) as Valor13" & vbCrLf
            StrSql += ",Sum(Valor14) as Valor14" & vbCrLf
            StrSql += ",Sum(Valor15) as Valor15" & vbCrLf
            StrSql += ",Sum(Valor16) as Valor16" & vbCrLf
            StrSql += ",Sum(Valor17) as Valor17" & vbCrLf
            StrSql += ",Sum(Valor18) as Valor18" & vbCrLf
            StrSql += ",Sum(Valor19) as Valor19" & vbCrLf
            StrSql += ",Sum(Valor20) as Valor20" & vbCrLf
            StrSql += ",Sum(Valor21) as Valor21" & vbCrLf
            StrSql += ",Sum(Valor22) as Valor22" & vbCrLf
            StrSql += ",Sum(Valor23) as Valor23" & vbCrLf
            StrSql += ",Sum(Valor24) as Valor24" & vbCrLf
            StrSql += ",Sum(Valor25) as Valor25" & vbCrLf
            StrSql += ",Sum(Valor26) as Valor26" & vbCrLf
			StrSql += ",Sum(Valor27) as Valor27" & vbCrLf
            StrSql += ",Sum(Valor28) as Valor28" & vbCrLf
            StrSql += ",Sum(Valor29) as Valor29" & vbCrLf
            StrSql += ",Sum(Valor30) as Valor30" & vbCrLf
            StrSql += ",Sum(Valor31) as Valor31" & vbCrLf
            StrSql += ",Sum(Valor32) as Valor32" & vbCrLf
            StrSql += ",Sum(Valor33) as Valor33" & vbCrLf
            StrSql += ",Sum(Valor34) as Valor34" & vbCrLf
            StrSql += ",Sum(Tope) as Tope" & vbCrLf
            StrSql += "from qrymmdatos" & vbCrLf
            'StrSql += "Where abs(Total) > 0 " & vbCrLf
            StrSql += "Where Total > 0 " & vbCrLf

            StrSql += "And Cast(Concepto as Varchar) + '-' + cast(Tercero as Varchar) Not In(" & vbCrLf
            StrSql += "select Cast(Concepto as Varchar) + '-' + cast(Tercero as Varchar) from qrymmtopes" & vbCrLf
            StrSql += "Where valor >= tope)" & vbCrLf
            StrSql += "Group by Concepto " & vbCrLf
            Cl_FuncionesBD.ActualizaConsulta("QryTercerosVal", StrSql)
            Dim Strsql1 As String


            Strsql1 = "select cast(tercero as varchar) as tercero" & vbCrLf
            Strsql1 += "from Qrytercerosval" & vbCrLf
            Strsql1 += "union" & vbCrLf
            Strsql1 += "Select cast(tercero2 as varchar) as tercero" & vbCrLf
            Strsql1 += "from Qrytercerosval" & vbCrLf
            Cl_FuncionesBD.ActualizaConsulta("QryTercerosValD", Strsql1)


            Dim StrMsg As String
            Strsql1 = "select stridtercero as Tercero" & vbCrLf
            Strsql1 += ",StrNombre as Nombre" & vbCrLf
            Strsql1 += ",StrDireccion as Direccion" & vbCrLf
            Strsql1 += ",Strmail as Mail" & vbCrLf
            Strsql1 += "from TblTerceros" & vbCrLf
            Strsql1 += "INNER JOIN QryTercerosvalD on TblTerceros.StrIdTercero = QryTercerosvalD.tercero" & vbCrLf
            Strsql1 += "WHERE StrNombre LIKE '%''%'" & vbCrLf
            Strsql1 += "or StrMail LIKE '%''%'" & vbCrLf
            Strsql1 += "or StrDireccion LIKE '%''%'" & vbCrLf

            StrMsg = "Los Siguientes Terceros Poseen Comilla simple en algunos campos" & vbCrLf & vbCrLf
            StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Cargar el Formato" & vbCrLf
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.IniciarBarrarProgreso(" ... Cargando Datos ...", True, True)
            If Cl_FuncionesForms.MensajedeInconsistencia(Strsql1, StrMsg) = True Then
                Dim Cmd As New Cl_EjecutarSQL(1)
                Dim Lector As New DataTable
                Cmd = New Cl_EjecutarSQL(1)
                Lector = New DataTable
                Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                J = 0
                For J = 0 To Lector.Rows.Count - 1
                    PstrConcepto = Lector.Rows(J)("Concepto")
                    PTercero1 = Lector.Rows(J)("Tercero")
                    PTercero2 = Lector.Rows(J)("Tercero2")
                    'IntValor1 = Int(Math.Abs(Lector.Rows(J)("Valor1")))
                    'IntValor2 = Int(Math.Abs(Lector.Rows(J)("Valor2")))
                    'IntValor3 = Int(Math.Abs(Lector.Rows(J)("Valor3")))
                    'IntValor4 = Int(Math.Abs(Lector.Rows(J)("Valor4")))
                    'IntValor5 = Int(Math.Abs(Lector.Rows(J)("Valor5")))
                    'IntValor6 = Int(Math.Abs(Lector.Rows(J)("Valor6")))
                    'IntValor7 = Int(Math.Abs(Lector.Rows(J)("Valor7")))
                    'IntValor8 = Int(Math.Abs(Lector.Rows(J)("Valor8")))
                    'IntValor9 = Int(Math.Abs(Lector.Rows(J)("Valor9")))


                    IntValor1 = Int(Lector.Rows(J)("Valor1"))
                    IntValor2 = Int(Lector.Rows(J)("Valor2"))
                    IntValor3 = Int(Lector.Rows(J)("Valor3"))
                    IntValor4 = Int(Lector.Rows(J)("Valor4"))
                    IntValor5 = Int(Lector.Rows(J)("Valor5"))
                    IntValor6 = Int(Lector.Rows(J)("Valor6"))
                    IntValor7 = Int(Lector.Rows(J)("Valor7"))
                    IntValor8 = Int(Lector.Rows(J)("Valor8"))
                    IntValor9 = Int(Lector.Rows(J)("Valor9"))
                    IntValor10 = Int(Lector.Rows(J)("Valor10"))
                    IntValor11 = Int(Lector.Rows(J)("Valor11"))
                    IntValor12 = Int(Lector.Rows(J)("Valor12"))
                    IntValor13 = Int(Lector.Rows(J)("Valor13"))
                    IntValor14 = Int(Lector.Rows(J)("Valor14"))
                    IntValor15 = Int(Lector.Rows(J)("Valor15"))
                    IntValor16 = Int(Lector.Rows(J)("Valor16"))
                    IntValor17 = Int(Lector.Rows(J)("Valor17"))
                    IntValor18 = Int(Lector.Rows(J)("Valor18"))
                    IntValor19 = Int(Lector.Rows(J)("Valor19"))
                    IntValor20 = Int(Lector.Rows(J)("Valor20"))
                    IntValor21 = Int(Lector.Rows(J)("Valor21"))
                    IntValor22 = Int(Lector.Rows(J)("Valor22"))
                    IntValor23 = Int(Lector.Rows(J)("Valor23"))
                    IntValor24 = Int(Lector.Rows(J)("Valor24"))
                    IntValor25 = Int(Lector.Rows(J)("Valor25"))
                    IntValor26 = Int(Lector.Rows(J)("Valor26"))
					IntValor27 = Int(Lector.Rows(J)("Valor27"))
                    IntValor28 = Int(Lector.Rows(J)("Valor28"))
                    IntValor29 = Int(Lector.Rows(J)("Valor29"))
                    IntValor30 = Int(Lector.Rows(J)("Valor30"))
                    IntValor31 = Int(Lector.Rows(J)("Valor31"))
                    IntValor32 = Int(Lector.Rows(J)("Valor32"))
                    IntValor33 = Int(Lector.Rows(J)("Valor33"))
                    IntValor34 = Int(Lector.Rows(J)("Valor34"))

                    PrIntTope = Lector.Rows(J)("Tope")

                    Call DetalleMM(PIncTercero2)
                    Cl_VariablesGlobales.BarraProgresoMensaje1 = "Cargando Datos" & J & " De " & Lector.Rows.Count & " Registros"


                Next J
                Cl_Funciones.PararBarraProgreso()

                Dim StrMsg1 As String
                StrSql = "select Concepto,Tercero,Total as Valor "
                StrSql += "From QryMMdatos" & vbCrLf
                StrSql += "Where cast(total as numeric) < 0 " & vbCrLf

                StrMsg1 = "Los Siguientes Registros Poseen Valores Negativos que no serán Reportados" & vbCrLf & vbCrLf
                StrMsg1 += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Cargar el Formato" & vbCrLf

                If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg1) = False Then
                End If
            End If
            LeerDetalle(True)


        Catch ex As Exception

        End Try
        Cl_Funciones.PararBarraProgreso()
    End Sub
    Private Sub DetalleMM(ByVal PIncTercero2 As Boolean)
        'Dim PbolValidaTercero As Boolean
        Dim PCiudad1 As String
        Dim PCiudad2 As String
        Try

            PrStrTipoDocumento = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrTipoId")
			
			If Cl_VariablesGlobales.AgnoActual < 2022
				PstrTipoDoc1 = Cl_FuncionesBD.GetTipoDoc(PrStrTipoDocumento)
			Else
				PstrTipoDoc1 = Cl_FuncionesBD.GetTipoDoc(PrStrTipoDocumento, true)
			End If
            

            PIntTipoPersona1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "IntTipoPersona")
            Pstrnid1 = PTercero1
            PstrPapl1 = ""
            PstrSapl1 = ""
            PstrPnom1 = ""
            PstrSNom1 = ""
            Pstrraz1 = ""
            Select Case PIntTipoPersona1
                Case 1 'Persona Natural
                    PstrPapl1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrApellido1")
                    PstrSapl1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrApellido2")
                    PstrPnom1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrNombre1")
                    PstrSNom1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrNombre2")
                    'Pstrraz1 = " "
                Case 2 'Persona Juridica
                    Pstrraz1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrNombre")
                Case Else
                    'a = "Tipo de Persona Invalido " & PrStrTercero
                    'Cl_FuncionesForms.MensajeCritico( a)
            End Select
            PCiudad1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrCiudad")
            PstrDV1 = Cl_FuncionesBD.GetTerceroCampoByte(PTercero1, "IntDv")
            Pstrdir1a = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "StrDireccion")
            PstrEmail1 = Cl_FuncionesBD.GetTerceroCampoString(PTercero1, "Strmail")
            Pstrpais1 = Cl_FuncionesBD.GetCiudadCampoString(PCiudad1, "StrPais")
            Pstrdpto1 = Cl_FuncionesBD.GetCiudadCampoString(PCiudad1, "StrDepartamento")
            Pstrmun1 = Cl_FuncionesBD.GetCiudadCampoString(PCiudad1, "StrMunicipio")


            PrStrTipoDocumento = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrTipoId")

			If Cl_VariablesGlobales.AgnoActual < 2022
				PstrTipoDoc2 = Cl_FuncionesBD.GetTipoDoc(PrStrTipoDocumento)
			Else
				PstrTipoDoc2 = Cl_FuncionesBD.GetTipoDoc(PrStrTipoDocumento, true)
			End If

            PIntTipoPersona2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "IntTipoPersona")
            Pstrnid2 = PTercero2
            PstrPapl2 = ""
            PstrSapl2 = ""
            PstrPnom2 = ""
            PstrSNom2 = ""
            Pstrraz2 = ""
            Select Case PIntTipoPersona2
                Case 1 'Persona Natural
                    PstrPapl2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrApellido1")
                    PstrSapl2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrApellido2")
                    PstrPnom2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrNombre1")
                    PstrSNom2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrNombre2")
                    Pstrraz2 = ""
                Case 2 'Persona Juridica
                    PstrPapl2 = ""
                    PstrSapl2 = ""
                    PstrPnom2 = ""
                    PstrSNom2 = ""
                    Pstrraz2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrNombre")
                Case Else
                    'a = "Tipo de Persona Invalido " & PrStrTercero
                    'Cl_FuncionesForms.MensajeCritico( a)
            End Select
            PCiudad2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrCiudad")
            If Forma.TblFormato.TxtClave.Text = "2276" Then
                PCiudad2 = Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad")

            End If
            If Forma.TblFormato.TxtClave.Text = "2278" Then
                IntValor1 = CDbl(PstrConcepto)

            End If
            PstrDV2 = Cl_FuncionesBD.GetTerceroCampoByte(PTercero2, "IntDv")
            Pstrdir2 = Cl_FuncionesBD.GetTerceroCampoString(PTercero2, "StrDireccion")
            Pstrpais2 = Cl_FuncionesBD.GetCiudadCampoString(PCiudad2, "StrPais")
            Pstrdpto2 = Cl_FuncionesBD.GetCiudadCampoString(PCiudad2, "StrDepartamento")
            Pstrmun2 = Cl_FuncionesBD.GetCiudadCampoString(PCiudad2, "StrMunicipio")

            CreaFormato(PIncTercero2)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CreaFormato(ByVal PIncTercero2 As Boolean)
        Dim Strsql As String
        ' Dim a As String
        Try

            a = Cl_VariablesGlobales.EmpresaActual
            a += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            a += ",'" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            a += ",'" & PstrConcepto & "'" & vbCrLf
            a += ",'" & PstrTipoDoc1 & "'" & vbCrLf
            CreaTercero1()
            a += ",'" & Pstrdir1a & "'" & vbCrLf
            a += ",'" & Pstrdpto1 & "'" & vbCrLf
            a += ",'" & Pstrmun1 & "'" & vbCrLf
            a += ",'" & Pstrpais1 & "'" & vbCrLf
            a += ",'" & PstrEmail1 & "'" & vbCrLf
            a += "," & IntValor1 & vbCrLf
            a += "," & IntValor2 & vbCrLf
            a += "," & IntValor3 & vbCrLf
            a += "," & IntValor4 & vbCrLf
            a += "," & IntValor5 & vbCrLf
            a += "," & IntValor6 & vbCrLf
            a += "," & IntValor7 & vbCrLf
            a += "," & IntValor8 & vbCrLf
            a += "," & IntValor9 & vbCrLf
            a += "," & IntValor10 & vbCrLf
            a += "," & IntValor11 & vbCrLf
            a += "," & IntValor12 & vbCrLf
            a += "," & IntValor13 & vbCrLf
            a += "," & IntValor14 & vbCrLf
            a += "," & IntValor15 & vbCrLf
            a += "," & IntValor16 & vbCrLf
            a += "," & IntValor17 & vbCrLf
            a += "," & IntValor18 & vbCrLf
            a += "," & IntValor19 & vbCrLf
            a += "," & IntValor20 & vbCrLf
            a += "," & IntValor21 & vbCrLf
            a += "," & IntValor22 & vbCrLf
            a += "," & IntValor23 & vbCrLf
            a += "," & IntValor24 & vbCrLf
            a += "," & IntValor25 & vbCrLf
            a += "," & IntValor26 & vbCrLf
			a += "," & IntValor27 & vbCrLf
            a += "," & IntValor28 & vbCrLf
            a += "," & IntValor29 & vbCrLf
            a += "," & IntValor30 & vbCrLf
            a += "," & IntValor31 & vbCrLf
            a += "," & IntValor32 & vbCrLf
            a += "," & IntValor33 & vbCrLf
            a += "," & IntValor34 & vbCrLf

            a += ",'" & Forma.DatFechaI.EditValue & "'" & vbCrLf
            a += ",'" & Forma.DatFechaF.EditValue & "'" & vbCrLf
            a += ",'" & Now.Date & "'" & vbCrLf
            If PIncTercero2 Then
                a += ",'" & PstrTipoDoc2 & "'" & vbCrLf
                CreaTercero2()
                a += ",'" & Pstrdir2 & "'" & vbCrLf
            End If
            a += ",'" & Pstrdpto2 & "'" & vbCrLf
            a += ",'" & Pstrmun2 & "'" & vbCrLf
            a += ",'" & Pstrpais2 & "'" & vbCrLf


            Strsql = "Insert into TblMMDatos(IntEmpresa,IntAno,StrFormato,StrConcepto,StrTipoDoc,StrNit,StrDv,StrPApellido,StrSApellido,StrPNombre,StrSNombre,StrRazSocial,StrDireccion,StrDpto,StrMunicipio,StrPais,StrEmail,IntValor1,IntValor2,IntValor3,IntValor4,IntValor5,IntValor6,IntValor7,IntValor8,IntValor9,IntValor10,IntValor11,IntValor12,IntValor13, IntValor14, IntValor15, IntValor16, IntValor17, IntValor18, IntValor19, IntValor20, IntValor21, IntValor22, IntValor23, IntValor24,IntValor25, IntValor26, IntValor27, IntValor28, IntValor29, IntValor30, IntValor31, IntValor32,IntValor33, IntValor34, DatFecha1,DatFecha2,DatFecha3"
            If PIncTercero2 Then
                Strsql += ",StrTipoDoc2,StrNit2,StrDv2,StrPApellido2,StrSApellido2,StrPNombre2,StrSNombre2,StrRazSocial2,StrDireccion2"

            End If
            Strsql += ",StrDpto2,StrMunicipio2,StrPais2"
            Strsql += ")" & vbCrLf
            Strsql += "Select " & a
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception

        End Try

    End Sub
    Private Sub CreaTercero1()
        a += ",'" & Pstrnid1 & "'" & vbCrLf
        If PstrTipoDoc1 = "31" Then
            a += ",'" & PstrDV1 & "'" & vbCrLf
        Else
            a += ",'" & "" & "'" & vbCrLf
        End If
        a += ",'" & PstrPapl1 & "'" & vbCrLf
        a += ",'" & PstrSapl1 & "'" & vbCrLf
        a += ",'" & PstrPnom1 & "'" & vbCrLf
        a += ",'" & PstrSNom1 & "'" & vbCrLf
        a += ",'" & Pstrraz1 & "'" & vbCrLf
    End Sub
    Private Sub CreaTercero2()
        a += ",'" & Pstrnid2 & "'" & vbCrLf
        If PstrTipoDoc2 = "31" Then
            a += ",'" & PstrDV2 & "'" & vbCrLf
        Else
            a += ",'" & "" & "'" & vbCrLf
        End If
        a += ",'" & PstrPapl2 & "'" & vbCrLf
        a += ",'" & PstrSapl2 & "'" & vbCrLf
        a += ",'" & PstrPnom2 & "'" & vbCrLf
        a += ",'" & PstrSNom2 & "'" & vbCrLf
        a += ",'" & Pstrraz2 & "'" & vbCrLf
    End Sub
    Public Function ValidarDv() As Boolean
        Dim StrMsg As String
        Dim StrSql As String
        Dim Tercero As String
        Dim DvC As Byte
        Dim StrCondicion As String
        Dim StrCampos As String
        Dim Caracteres As String
        Dim StrFrom As String
        Try
            StrSql = "select StrIdTercero as Tercero"
            StrSql += ",IntDvc as DvC" & vbCrLf

            StrSql += "from TblTerceros" & vbCrLf
            StrSql += "Where StrIdTercero in(Select StrNit From TblMMDatos" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And StrFormato = '" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            StrSql += ")" & vbCrLf


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1
                Tercero = Lector.Rows(J)("Tercero")
                DvC = Cl_FuncionesTexto.Dv(Tercero)
                If Tercero = "71001363-4" Then
                    Tercero = Tercero
                End If
                If Lector.Rows(J)("DvC") <> DvC Then
                    Lector.Rows(J)("DvC") = DvC
                End If
            Next J
            Cmd.ActualizarDatosDataSet2("TB1")


            Caracteres = "%[<>$#&]"
            StrFrom = "from TblTerceros" & vbCrLf
            StrCondicion = "Where StrIdTercero in(Select StrNit From TblMMDatos" & vbCrLf
            StrCondicion += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And StrFormato = '" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
            StrCondicion += ")" & vbCrLf



            StrCampos = "select StrIdTercero as Tercero,StrNombre as Nombre"
            StrSql = StrCampos
            StrSql += ",'Dv' as Campo "
            StrSql += ",cast(TblTerceros.intDv as Nvarchar) as Dato"
            StrSql += ",'Digito de Verificación no Valido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "And TblTerceros.intDv <> TblTerceros.IntDVc" & vbCrLf


            StrSql += "Union" & vbCrLf
            StrSql += StrCampos
            StrSql += ",'Nombre1' as Campo ,StrNombre1 as Dato,'Caracter Invalido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "And StrNombre1  LIKE '" & Caracteres & "'" & vbCrLf

            StrSql += "Union" & vbCrLf
            StrSql += StrCampos
            StrSql += ",'Nombre2' as Campo ,StrNombre2 as Dato,'Caracter Invalido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "And StrNombre2  LIKE '" & Caracteres & "'" & vbCrLf

            StrSql += "Union" & vbCrLf
            StrSql += StrCampos
            StrSql += ",'Apellido1' as Campo ,StrApellido1 as Dato,'Caracter Invalido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "And StrApellido1  LIKE '" & Caracteres & "'" & vbCrLf

            StrSql += "Union" & vbCrLf
            StrSql += StrCampos
            StrSql += ",'Apellido2' as Campo ,StrApellido2 as Dato,'Caracter Invalido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "And StrApellido2  LIKE '" & Caracteres & "'" & vbCrLf

            StrSql += "Union" & vbCrLf
            StrSql += StrCampos
            StrSql += ",'Razon Social' as Campo ,StrNombre as Dato,'Caracter Invalido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "And StrNombre  LIKE '" & Caracteres & "'" & vbCrLf

            StrSql += "Union" & vbCrLf
            StrSql += StrCampos & vbCrLf
            StrSql += ",'TipoDoc' as Campo ,strTipoId as Dato,'Las Personas juridicas no deben tener como tipo de documento una cedula' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += StrCondicion & vbCrLf
            StrSql += "and IntTipoPersona = 2 And strTipoId = 'CC'" & vbCrLf

            StrSql += "Union" & vbCrLf
            StrSql += StrCampos & vbCrLf
            StrSql += ",'Departamento' as Campo ,cast(StrDepartamento as Nvarchar) as Dato,'Codigo dpto no valido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += "Inner join TblCiudades on TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
            StrSql += StrCondicion & vbCrLf
            StrSql += "And len(StrDepartamento) <> 2 " & vbCrLf
            StrSql += "Union" & vbCrLf
            StrSql += StrCampos & vbCrLf
            StrSql += ",'Municipio' as Campo ,cast(StrMunicipio as Nvarchar) as Dato,'Codigo Municipio no valido' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += "Inner join TblCiudades on TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
            StrSql += StrCondicion & vbCrLf
            StrSql += "And len(StrMunicipio) <> 3 " & vbCrLf
            StrSql += "Union" & vbCrLf
            StrSql += StrCampos & vbCrLf
            StrSql += ",'Direccion' as Campo ,cast(StrDireccion as Nvarchar) as Dato,'Dirección no valida' as Error" & vbCrLf
            StrSql += StrFrom
            StrSql += "Inner join TblCiudades on TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
            StrSql += StrCondicion & vbCrLf
            StrSql += "And len(StrDireccion) < 8 " & vbCrLf
            StrSql += "And StrPais = '169' " & vbCrLf
            StrSql += "Order by StrIdTercero" & vbCrLf


            StrMsg = "Los Siguientes Registros Poseen inconsistencias para generar el medio Magnetico" & vbCrLf & vbCrLf
            StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Cargar el Formato" & vbCrLf
            If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg) = False Then
                Return False
            End If
            If Cl_Funciones.EjecutaInstruccion(StrSql, 0) = "OK" Then

                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Function
    Public Function Validar() As Boolean
        Dim StrSql As String
        Dim Msg As String
        Dim StrCondicion As String
        Dim StrCampos As String
        Dim Caracteres As String
        Dim StrFrom As String
        StrFrom = "from TblMMDatos" & vbCrLf
        StrFrom += "inner join tblterceros on TblMMDatos.StrNit = tblTerceros.StrIdTercero" & vbCrLf
        Caracteres = "%[<>$#&]%"
        StrCondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And StrFormato = '" & Forma.TblFormato.TxtClave.Text & "'" & vbCrLf
        StrCampos = "select StrConcepto as Concepto,StrNit as Nit"
        StrSql = StrCampos
        StrSql += ",'PNombre' as Campo ,StrPNombre as Dato,'Caracter Invalido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And TblMMDatos.StrPNombre  LIKE '" & Caracteres & "'" & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'SNombre' as Campo ,TblMMDatos.StrSNombre as Dato,'Caracter Invalido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And TblMMDatos.StrSNombre  LIKE '" & Caracteres & "'" & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'PApellido' as Campo ,TblMMDatos.StrPApellido as Dato,'Caracter Invalido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And TblMMDatos.StrPApellido  LIKE '" & Caracteres & "'" & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'SApellido' as Campo ,TblMMDatos.StrSApellido as Dato,'Caracter Invalido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And TblMMDatos.StrSApellido  LIKE '" & Caracteres & "'" & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'Razon Social' as Campo ,TblMMDatos.StrRazSocial as Dato,'Caracter Invalido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And TblMMDatos.StrRazSocial  LIKE '" & Caracteres & "'" & vbCrLf


        StrSql += "Union" & vbCrLf
        StrSql += StrCampos & vbCrLf
        StrSql += ",'TipoDoc' as Campo ,strTipoDoc as Dato,'Las Personas juridicas no deben tener como tipo de documento una cedula' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "and IntTipoPersona = 2 And strTipoDoc = 13" & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'PApellido' as Campo ,TblMMDatos.StrPApellido as Dato,'Campo Obligatorio Para el Tipo de Documento Indicado' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "and strTipoDoc = 13" & vbCrLf
        StrSql += "And len(StrPApellido) = 0 " & vbCrLf


        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'PNombre' as Campo ,TblMMDatos.StrPNombre as Dato,'Campo Obligatorio Para el Tipo de Documento Indicado' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "and strTipoDoc = 13" & vbCrLf
        StrSql += "And len(StrPNombre) = 0 " & vbCrLf


        StrSql += "Union" & vbCrLf
        StrSql += StrCampos
        StrSql += ",'Razon Social' as Campo ,TblMMDatos.StrRazSocial as Dato,'Campo Obligatorio Para el Tipo de Documento Indicado' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "and strTipoDoc = 31" & vbCrLf
        StrSql += "And len(StrRazSocial) = 0 " & vbCrLf



        '    StrSql += "Union" & vbCrLf
        '   StrSql += StrCampos & vbCrLf
        '  StrSql += ",'TipoDoc' as Campo ,strTipoDoc as Dato,'Nit Invalido Para Tipo de Persona' as Error" & vbCrLf
        ' StrSql += StrFrom
        ' StrSql += StrCondicion & vbCrLf
        ''StrSql += "AND  Cast(strNit as BigInt ) <> 222222222"
        ''StrSql += "and ((IntTipoPersona = 1 " & vbCrLf
        ''StrSql += "And Cast(strNit as BigInt) BETWEEN 800000000 AND 999900000)" & vbCrLf
        ''StrSql += "Or (IntTipoPersona = 2 " & vbCrLf
        ''StrSql += "And Cast(strNit as BigInt) not BETWEEN 800000000 AND 999900000))" & vbCrLf

        'StrSql += "AND  strNit <> '222222222'"
        'StrSql += "and ((IntTipoPersona = 1 " & vbCrLf
        'StrSql += "And strNit BETWEEN '800000000' AND '999900000')" & vbCrLf
        'StrSql += "Or (IntTipoPersona = 2 " & vbCrLf
        'StrSql += "And strNit  not BETWEEN '800000000' AND '999900000'))" & vbCrLf


        Select Case Forma.TblFormato.TxtClave.Text
            Case "1002"
                StrSql += "Union" & vbCrLf
                StrSql += StrCampos & vbCrLf
                StrSql += ",'Base' as Campo ,cast(IntBase as Nvarchar) as Dato,'Base No Valida' as Error" & vbCrLf
                StrSql += StrFrom
                StrSql += StrCondicion & vbCrLf
                StrSql += "and intBase < IntValor" & vbCrLf
        End Select



        StrSql += "Union" & vbCrLf
        StrSql += StrCampos & vbCrLf
        StrSql += ",'Departamento' as Campo ,cast(StrDpto as Nvarchar) as Dato,'Codigo dpto no valido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And len(strDpto) <> 2 " & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos & vbCrLf
        StrSql += ",'Municipio' as Campo ,cast(StrMunicipio as Nvarchar) as Dato,'Codigo Municipio no valido' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And len(StrMunicipio) <> 3 " & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos & vbCrLf
        StrSql += ",'Direccion' as Campo ,cast(TblMMDatos.StrDireccion as Nvarchar) as Dato,'Dirección no valida' as Error" & vbCrLf
        StrSql += StrFrom
        StrSql += StrCondicion & vbCrLf
        StrSql += "And len(TblMMDatos.StrDireccion) < 8 " & vbCrLf
        StrSql += "And StrPais = '169' " & vbCrLf

        StrSql += "Union" & vbCrLf
        StrSql += StrCampos & vbCrLf
        StrSql += ",'Nit' as Campo ,cast(Strnit as Nvarchar) as Dato,'Nit Invalido' as Error" & vbCrLf
        StrSql += StrFrom & vbCrLf
        StrSql += StrCondicion & vbCrLf
        StrSql += "And IsNumeric(strnit) = 0"




        Msg = "Los Siguientes Registros Poseen inconsistencias para generar el medio Magnetico" & vbCrLf
        Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, Msg) = False Then
            Return False
        End If

        If Cl_Funciones.EjecutaInstruccion(StrSql, 0) = "OK" Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Sub GeneraParticipacion()
        Dim Strsql As String
        Dim Valor1 As Double
        Dim ValorTotal As Double
        Dim Porcentaje As Double
        Dim PorcentajeEnt As Double
        Dim PorcentajeDec As Double
        Try

            Strsql = "SELECT Sum(IntValor1)" & vbCrLf
            Strsql += "FROM TblMMDatos" & vbCrLf
            Strsql += "Where StrFormato='" & Forma.TblFormato.TxtClave.EditValue & "'" & vbCrLf
            ValorTotal = Cl_VariablesGlobales.RetornaSql(Strsql)

            Strsql = "SELECT *" & vbCrLf
            Strsql += "FROM TblMMDatos" & vbCrLf
            Strsql += "Where StrFormato='" & Forma.TblFormato.TxtClave.EditValue & "'" & vbCrLf


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim j As Integer
            j = 0
            For j = 0 To Lector.Rows.Count - 1
                Valor1 = Lector.Rows(j)("IntValor1")
                Porcentaje = Valor1 / ValorTotal
                PorcentajeEnt = Int(Porcentaje * 100)
                PorcentajeDec = (Porcentaje * 100) - PorcentajeEnt
                PorcentajeDec = Int(PorcentajeDec * 100)
                Lector.Rows(j)("IntValor2") = PorcentajeEnt
                Lector.Rows(j)("IntValor3") = PorcentajeDec


            Next j
            Cmd.ActualizarDatosDataSet2("TB1")

            LeerDetalle(True)
        Catch ex As Exception

        End Try
    End Sub
End Class
