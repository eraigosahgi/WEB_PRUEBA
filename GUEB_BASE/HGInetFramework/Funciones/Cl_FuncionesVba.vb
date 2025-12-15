Imports Microsoft.Vbe.Interop
Imports Office = Microsoft.Office.Core
Imports VBIDE = Microsoft.Vbe.Interop
Imports Excel = Microsoft.Office.Interop.Excel

''' <summary>
''' ??? Clase con funciones Visual Basic
''' </summary>
''' <remarks></remarks>
Public Module Cl_FuncionesVba
    Dim oExcel As Excel.Application
    Dim oBook As Excel.Workbook

    Dim oModulo1 As VBComponent
    Dim oModulo2 As VBComponent
    Dim VBProj1 As VBProject
    Dim CodeMod As CodeModule
    Dim oCommandBar As Office.CommandBar
    Dim oCommandBarButton As Office.CommandBarControl
    Dim sCodigo As String
    Dim Fname As String = "C:\Tmp\Libro3.xlsm"
    Dim pwd As String = "1"
    Dim Pr1 As Integer

    Dim FDGuardar As New SaveFileDialog()
    Dim FDAbrir As New OpenFileDialog()
    Dim StrArchivos As String = "Archivos de Excel (*.Xlsm)|*.Xlsm|Todos los archivos (*.*)|*.*"

    Dim VersionOffice As Integer ' indica la versión del office - 0: 2003 y 2007  |  1: 2010 y 2013

    ''' <summary>
    ''' Valida si se encuentra instalado Microsoft Office
    ''' </summary>
    ''' <returns>true: instalado, false: no instalado</returns>
    ''' <remarks>Utilidades</remarks>
    Public Function ValidarOffice() As Boolean
        Try

            oExcel = New Excel.Application()

            Return True

        Catch ex As Exception

            Return False
        End Try
    End Function


    ''' <summary>
    ''' Crea un archivo .Xlsm
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <remarks><see>
    '''    Cl_Funciones
    '''    PreparaFile
    ''' </see></remarks>
    Public Sub CrearArchivo()
        Try


            With FDGuardar
                '  .InitialDirectory = Cl_VariablesGlobales.Ruta1
                .DefaultExt = "*.Xlsm"



                .FileName = ""
                .Filter = StrArchivos

                If .ShowDialog() = DialogResult.OK Then
                    Fname = .FileName
                    ' Open the file and use the contents. 
                    'System.Diagnostics.Process.Start(filename)
                Else
                    Exit Sub
                End If
            End With


            oExcel = New Excel.Application()

            ' Versión del Office seleccionado
            VersionOffice = oExcel.Version


            'oBook = oExcel.Workbooks.Open(Fname)
            oBook = oExcel.Workbooks.Add
            'oBook1 = oExcel.ThisWorkbook


            PreparaFile()

            oBook.SaveAs(Fname, 52)
            oBook.Close()


            oCommandBarButton = Nothing
            oCommandBar = Nothing
            oModulo1 = Nothing
            oBook = Nothing
            oExcel = Nothing

            GC.Collect()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Prepara archivo a crear
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <remarks><see>
    '''    DesProtejer
    '''    Protejer
    ''' </see></remarks>
    Private Sub PreparaFile()
        Try
            Pr1 = oBook.VBProject.Protection


        Catch ex As Exception
            Pr1 = 1
        End Try

        If Pr1 = 1 Then
            DesProtejer(oExcel, oBook.Name, pwd)

        End If

        'If oBook.VBProject.Protection = vbext_ProjectProtection.vbext_pp_locked Then
        'DesProtejer(oExcel, oBook.Name, pwd)

        'End If




        For Each oModulo1 In oBook.VBProject.VBComponents



            If oModulo1.Type = vbext_ComponentType.vbext_ct_Document Then
                CodeMod = oModulo1.CodeModule
                With CodeMod
                    .DeleteLines(1, .CountOfLines)

                End With
            Else
                oBook.VBProject.VBComponents.Remove(oModulo1)
            End If
        Next oModulo1








        oModulo1 = oBook.VBProject.VBComponents.Add(VBIDE.vbext_ComponentType.vbext_ct_StdModule)

        sCodigo = Funciones()
        oModulo1.CodeModule.AddFromString(sCodigo)

        Dim strFun As String = ""
        strFun += "Private Sub Workbook_Open()" & vbCrLf
        strFun += "HGINetExcel" & vbCrLf
        strFun += "End Sub" & vbCrLf
        oModulo2 = oBook.VBProject.VBComponents.Item("ThisWorkBook")
        oModulo2.CodeModule.AddFromString(strFun)



        'With CodeMod1
        '    .DeleteLines(1, .CountOfLines)
        '    .InsertLines(1, "Sub NewSub()")
        '    .InsertLines(2, "    MsgBox ""hi from your new sub!""")
        '    .InsertLines(4, "End Sub")
        'End With




        oExcel.Visible = True
        'oExcel.UserControl = True
        oExcel.SendKeys("{F9}")



        oBook.Activate()

        Try
            Protejer(oExcel, oBook.Name, pwd)
        Catch ex As Exception

        End Try


    End Sub

    ''' <summary>
    ''' Selecciona un archivo a abrir
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <returns>???</returns>
    ''' <remarks></remarks>
    Public Function SeleccionarArchivo() As Boolean
        Try


            With FDAbrir
                '.InitialDirectory = Cl_VariablesGlobales.Ruta
                .DefaultExt = "*.Xlsm"



                .FileName = ""
                .Filter = StrArchivos

                If .ShowDialog() = DialogResult.OK Then
                    Fname = .FileName
                    ' Open the file and use the contents. 
                    'System.Diagnostics.Process.Start(filename)
                Else
                    Exit Function
                End If
            End With
            Return Fname
        Catch ex As Exception

        End Try

    End Function

    ''' <summary>
    ''' Abre un archivo Excel
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <remarks><see>
    '''    Cl_Funciones
    ''' </see></remarks>
    Public Sub AbrirArchivo()
        Try





            oExcel = New Excel.Application()

            oBook = oExcel.Workbooks.Open(Fname)
            PreparaFile()
            oExcel.Run("HgiNetExcel")

            'oBook = oExcel.Workbooks.Add


            oBook.Save()






            'oModule = oBook.VBProject.VBComponents.Add(VBIDE.vbext_ComponentType.vbext_ct_StdModule)














            oExcel.Visible = True
            oExcel.UserControl = True
            oExcel.SendKeys("{F9}")



            oBook.Activate()







            oCommandBarButton = Nothing
            oCommandBar = Nothing
            oModulo1 = Nothing
            oBook = Nothing
            oExcel = Nothing




            GC.Collect()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub



    ''' <summary>
    ''' ???
    ''' </summary>
    ''' <param name="OExcel">!!!</param>
    ''' <param name="Libro">!!!</param>
    ''' <param name="passwok">!!!</param>
    ''' <relation>Utilidades</relation>
    ''' <remarks></remarks>
    Sub Protejer(ByRef OExcel As Excel.Application, ByRef Libro As String, ByVal passwok As String)
        Try
            'OExcel.Application.SendKeys("%{f11}^r%hp^{pgdn}{+}{tab}" & passwok & "{tab}" & passwok & "{ENTER}%q")
        Catch ex As Exception

        End Try



    End Sub

    ''' <summary>
    ''' ???
    ''' </summary>
    ''' <param name="OExcel">!!!</param>
    ''' <param name="Libro">!!!</param>
    ''' <param name="passwok1">Password</param>
    ''' <relation>Utilidades</relation>
    ''' <remarks></remarks>
    Sub DesProtejer(ByRef OExcel As Excel.Application, ByRef Libro As String, ByVal passwok1 As String)
        'OExcel.Application.SendKeys("%{f11}{L 4}%q", True)
        'OExcel.Workbooks(Libro).Activate()
        'OExcel.Application.SendKeys("%{f11}^r{down}" & passwok & "{ENTER}%q", True)
        oBook.Unprotect(Password:=passwok1)
    End Sub

    ''' <summary>
    ''' ???
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <returns>???</returns>
    ''' <remarks><see>
    '''    Cl_VariablesGlobales
    ''' </see></remarks>
    Function Funciones() As String
        Dim Scode As String = ""


        ' Masestros


        Scode += "Public Function NombreEmpresa(ByVal Empresa As Integer) As String" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select StrEmpresa From TblEmpresas """ & vbCrLf
        Scode += "Sql = Sql & ""Where IntIdEmpresa = """ & " & Empresa & """ & """" & vbCrLf
        Scode += "NombreEmpresa = GetString(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function NombreTercero(ByVal Tercero As String) As String" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select StrNombre From TblTerceros """ & vbCrLf
        Scode += "Sql = Sql & "" Where StrIdTercero = '""" & " & Tercero & """ & "'""" & vbCrLf
        Scode += "NombreTercero = GetString(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function NombreSucursal(ByVal Sucursal As String) As String" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select StrDescripcion From TblSucursales """ & vbCrLf
        Scode += "Sql = Sql & "" Where StrIdSucursal = '""" & " & Sucursal & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & ""And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Scode += "NombreSucursal = GetString(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function NombreCCosto(ByVal CCosto As String) As String" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select StrDescripcion From TblCCosto """ & vbCrLf
        Scode += "Sql = Sql & "" Where StrIdCCosto = '""" & " & CCosto & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & ""And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Scode += "NombreCCosto = GetString(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function NombreSubCCosto(ByVal SubCCosto As String) As String" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select StrDescripcion From TblSubCCosto """ & vbCrLf
        Scode += "Sql = Sql & "" Where StrIdSubCCosto = '""" & " & SubCCosto & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & ""And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Scode += "NombreSubCCosto = GetString(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function NombreCuenta(ByVal Cuenta As String) As String" & vbCrLf
        Scode += "Dim Sql As String " & vbCrLf
        Scode += "Sql = ""Select StrDescripcion""" & vbCrLf
        'Scode += "Sql = ""Select StrDescripcion + StrIdCuenta + StrDescripcion """ & vbCrLf
        'Scode += "Sql = ""From TblPlanContable""" & vbCrLf
        Scode += "Sql = sql & "" From " & Cl_VariablesGlobales.PlanContable & " as TblPlanContable""" & vbCrLf
        Scode += "Sql = Sql & "" Where StrIdCuenta = '""" & " & cuenta & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & ""And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Scode += "NombreCuenta = GetString(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        ''Documentos
        Scode += "Public Function DocumentosMes(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Transaccion As String = ""*"", ByVal Optional Linea As String = ""*"", ByVal Optional Vendedor As String = ""*"",ByVal Optional Tercero As String = ""*"" ) As Double" & vbCrLf
        Scode += "DocumentosMes = GetDocumentos(Empresa,Ano,Periodo,Vendedor,Tercero,Transaccion,Linea)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf


        ''Ventas
        Scode += "Public Function VentasMes(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Vendedor As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Transaccion As String = ""*"", ByVal Optional Cartera As String = ""*"", ByVal Optional Ciudad As String = ""*"", ByVal Optional Zona As String = ""*"" , ByVal Optional Linea As String = ""*"") As Double" & vbCrLf
        Scode += "VentasMes = GetVentasMes(Empresa,Ano,Periodo,Vendedor,Tercero,Transaccion,Cartera, 0, Ciudad, Zona, Linea)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function ValorBrutoVentas(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Vendedor As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Transaccion As String = ""*"", ByVal Optional Cartera As String = ""*"" , ByVal Optional Ciudad As String = ""*"", ByVal Optional Zona As String = ""*"" , ByVal Optional Linea As String = ""*"") As Double" & vbCrLf
        Scode += "ValorBrutoVentas = GetVentasMes(Empresa,Ano,Periodo,Vendedor,Tercero,Transaccion, Cartera,1, Ciudad, Zona, Linea)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function DescuentoVentas(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Vendedor As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Transaccion As String = ""*"", ByVal Optional Cartera As String = ""*"" , ByVal Optional Ciudad As String = ""*"", ByVal Optional Zona As String = ""*"" , ByVal Optional Linea As String = ""*"") As Double" & vbCrLf
        Scode += "DescuentoVentas = GetVentasMes(Empresa,Ano,Periodo,Vendedor,Tercero,Transaccion,Cartera, 2, Ciudad, Zona, Linea)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function CostoVentas(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Vendedor As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Transaccion As String = ""*"", ByVal Optional Cartera As String = ""*"" , ByVal Optional Ciudad As String = ""*"", ByVal Optional Zona As String = ""*"" , ByVal Optional Linea As String = ""*"") As Double" & vbCrLf
        Scode += "CostoVentas = GetVentasMes(Empresa,Ano,Periodo,Vendedor,Tercero,Transaccion,Cartera,3, Ciudad, Zona, Linea)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function VentasFechas(ByVal Empresa As String,ByVal FechaI As Date,ByVal FechaF As Date,ByVal Vendedor As String,ByVal Tercero As String) As Double" & vbCrLf
        Scode += "VentasFechas = GetVentasFechas(Empresa,FechaI,FechaF,Vendedor,Tercero)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf



        Scode += "Private Function GetVentasMes(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Vendedor As String,ByVal Tercero As String,ByVal Transaccion As String, ByVal Cartera As String,PTipo as byte, ByVal Ciudad As String, ByVal Zona As String, ByVal Linea As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Select Case PTipo" & vbCrLf
        Scode += "Case 0" & vbCrLf
        Scode += "Sql = ""Select Sum((TblDetalleDocumentos.IntValorTotal -TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.IntOperacionDoc)   " & vbCrLf
        Scode += "Case 1" & vbCrLf
        Scode += "Sql = ""Select Sum(TblDetalleDocumentos.IntValorTotal * TblTransacciones.IntOperacionDoc) " & vbCrLf
        Scode += "Case 2" & vbCrLf
        Scode += "Sql = ""Select Sum(TblDetalleDocumentos.IntValorDescuento * TblTransacciones.IntOperacionDoc) " & vbCrLf
        Scode += "Case 3" & vbCrLf
        Scode += "Sql = ""Select Sum(TblDetalleDocumentos.IntValorCosto * TblTransacciones.IntOperacionDoc) " & vbCrLf
        Scode += "End Select" & vbCrLf

        Scode += "Sql = Sql & "" From TblDocumentos" & vbCrLf
        Scode += "Sql = Sql & "" lEFT JOIN TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento " & vbCrLf
        Scode += "Sql = Sql &  "" INNER JOIN    TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf

		'708905 - Se cambia la consulta a la vista por la tabla que es como se tiene en los informes
        'Scode += "If PTipo = 3 then" & vbCrLf
        'Scode += "   Sql = Sql & "" lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion  And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento" & vbCrLf
        'Scode += "End If" & vbCrLf
        Scode += "Sql = Sql & "" INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf

        'se valida si ciudad o Zona viene activo para agregar el INNER con tercero
        Scode += "If Ciudad  <> ""*"" or  Zona  <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Scode += "Sql = Sql & "" INNER JOIN   TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
        Scode += "End If" & vbCrLf


        Scode += "Sql = Sql & "" Where TblDocumentos.IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And TblDocumentos.IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        'Scode += "Sql = Sql & "" And TblDocumentos.IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "If Vendedor <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.StrDVendedor = '""" & " & Vendedor & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Tercero <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And StrTercero = '""" & " & Tercero & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Transaccion <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.IntTransaccion = '""" & " & Transaccion & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If Cartera <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.IntCartera = '""" & " & Cartera & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        'condicion de la Ciudad
        Scode += "If Ciudad <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" AND  TblTerceros.StrCiudad  = '""" & " & Ciudad & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        'condicion de la Zona
        Scode += "If Zona <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" AND  TblCiudades.StrZona  = '""" & " & Zona & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        'condicion de la linea
        Scode += "If Linea <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" AND TblProductos.StrLinea  = '""" & " & Linea & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "Sql = Sql & "" And TblTransacciones.IntFactura = 1" & vbCrLf
        Scode += "GetVentasMes = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        Scode += "Private Function GetVentasFechas(ByVal Empresa As String,ByVal FechaI As Date,ByVal FechaF As Date,ByVal Vendedor As String,ByVal Tercero As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(IntSubtotal * TblTransacciones.IntOperacionDoc) " & vbCrLf
        Scode += "Sql = Sql & "" From TblDocumentos" & vbCrLf
        Scode += "Sql = Sql & "" INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
        Scode += "Sql = Sql & "" Where TblDocumentos.IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And TblDocumentos.DatFecha >= '""" & " & Format(FechaI, ""yyyy-mm-dd"") & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & "" And TblDocumentos.DatFecha <= '""" & " & Format(FechaF, ""yyyy-mm-dd"") & """ & "'""" & vbCrLf
        'Scode += "Sql = Sql & "" And TblDocumentos.StrDVendedor = '""" & " & Vendedor & """ & "'""" & vbCrLf
        Scode += "If Vendedor <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.StrDVendedor = '""" & " & Vendedor & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Tercero <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And StrTercero = '""" & " & Tercero & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf


        Scode += "Sql = Sql & "" And TblTransacciones.IntFactura = 1" & vbCrLf
        Scode += "GetVentasFechas = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        ''Documentos
        Scode += "Private Function GetDocumentos(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Vendedor As String,ByVal Tercero As String,ByVal Transaccion As String, ByVal Linea As String) As Double " & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum((TblDetalleDocumentos.IntValorTotal -TblDetalleDocumentos.IntValorDescuento) * TblTransacciones.IntOperacionDoc)  " & vbCrLf
        Scode += "Sql = Sql & "" From TblDocumentos" & vbCrLf
        Scode += "Sql = Sql & "" lEFT JOIN TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento " & vbCrLf
        Scode += "Sql = Sql &  "" INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
        Scode += "Sql = Sql &  "" INNER JOIN    TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
        Scode += "Sql = Sql & "" Where TblDocumentos.IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And TblDocumentos.IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Vendedor <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.StrDVendedor = '""" & " & Vendedor & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Tercero <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And StrTercero = '""" & " & Tercero & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Transaccion <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblDocumentos.IntTransaccion = '""" & " & Transaccion & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If Linea <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" AND TblProductos.StrLinea  = '""" & " & Linea & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "GetDocumentos = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf


        ''contabilidad
        Scode += "Public Function SaldosConSaldoI(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal Optional CuentaF As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"",ByVal Optional Tercero2 As String = ""*"") As Double" & vbCrLf
        Scode += "SaldosConSaldoI = GetConsaldos(Empresa,Ano,Periodo,CuentaI,CuentaF,Tercero,Sucursal,CCosto,SubCCosto,0,Tercero2)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function SaldosConDebito(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal Optional CuentaF As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"",ByVal Optional Tercero2 As String = ""*"") As Double" & vbCrLf
        Scode += "SaldosConDebito = GetConsaldos(Empresa,Ano,Periodo,CuentaI,CuentaF,Tercero,Sucursal,CCosto,SubCCosto,1,Tercero2)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function SaldosConCredito(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal Optional CuentaF As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"",ByVal Optional Tercero2 As String = ""*"") As Double" & vbCrLf
        Scode += "SaldosConCredito = GetConsaldos(Empresa,Ano,Periodo,CuentaI,CuentaF,Tercero,Sucursal,CCosto,SubCCosto,2,Tercero2)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf


        Scode += "Public Function SaldosConSaldoF(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal Optional CuentaF As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"",ByVal Optional Tercero2 As String = ""*"") As Double" & vbCrLf
        Scode += "SaldosConSaldoF = GetConsaldos(Empresa,Ano,Periodo,CuentaI,CuentaF,Tercero,Sucursal,CCosto,SubCCosto,3,Tercero2)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function SaldosConValor(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal Optional CuentaF As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"",ByVal Optional Tercero2 As String = ""*"") As Double" & vbCrLf
        Scode += "SaldosConValor = GetConsaldos(Empresa,Ano,Periodo,CuentaI,CuentaF,Tercero,Sucursal,CCosto,SubCCosto,4,Tercero2)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function SaldosConBase(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal Optional CuentaF As String = ""*"",ByVal Optional Tercero As String = ""*"",ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"",ByVal Optional Tercero2 As String = ""*"") As Double" & vbCrLf
        Scode += "SaldosConBase = GetConsaldos(Empresa,Ano,Periodo,CuentaI,CuentaF,Tercero,Sucursal,CCosto,SubCCosto,5,Tercero2)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Private Function GetConsaldos(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal CuentaI As String,ByVal CuentaF As String,ByVal Tercero As String,ByVal Sucursal As String,ByVal CCosto As String,ByVal SubCCosto As String,PTipo as byte,ByVal Tercero2 As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Select Case PTipo" & vbCrLf
        Scode += "Case 0" & vbCrLf
        Scode += "Sql = ""Select Sum(IntSaldoAnt) " & vbCrLf
        Scode += "Case 1" & vbCrLf
        Scode += "Sql = ""Select Sum(IntDebito) " & vbCrLf
        Scode += "Case 2" & vbCrLf
        Scode += "Sql = ""Select Sum(IntCredito) " & vbCrLf
        Scode += "Case 3" & vbCrLf
        Scode += "Sql = ""Select Sum(IntSaldo) " & vbCrLf
        Scode += "Case 4" & vbCrLf
        Scode += "Sql = ""Select Sum(IntValor) " & vbCrLf
        Scode += "Case 5" & vbCrLf
        Scode += "Sql = ""Select Sum(IntBase) " & vbCrLf
        Scode += "Case 6" & vbCrLf
        Scode += "Sql = ""Select Sum(IntBase2) " & vbCrLf
        Scode += "Case Else" & vbCrLf
        Scode += "Sql = ""Select Sum(IntSaldo) " & vbCrLf
        Scode += "End Select" & vbCrLf

        'sCode += "Sql = Sql & "" From QryConSaldos" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Scode += "Sql = Sql & "" From QryConSaldosNIIF as QryConSaldos" & vbCrLf
        Else
            Scode += "Sql = Sql & "" From QryConSaldosPCGA as QryConSaldos" & vbCrLf
        End If

        Scode += "Sql = Sql & "" Where IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And IntAno = """ & " & Ano " & vbCrLf
        Scode += "Sql = Sql & "" And IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "If cuentaF <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrCuenta >= '""" & " & cuentaI & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & "" And StrCuenta < '""" & " & cuentaF & """ & "Z'""" & vbCrLf
        Scode += "Else" & vbCrLf
        Scode += "Sql = Sql & "" And StrCuenta >= '""" & " & cuentaI & """ & "'""" & vbCrLf
        Scode += "Sql = Sql & "" And StrCuenta < '""" & " & cuentaI & """ & "Z'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If Tercero <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And StrTercero = '""" & " & Tercero & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If Tercero2 <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And StrTercero2 = '""" & " & Tercero2 & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If Sucursal <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrSucursal = '""" & " & Sucursal & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If CCosto <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrCCosto = '""" & " & CCosto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If SubCCosto <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrSubCCosto = '""" & " & SubCCosto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "GetConsaldos = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        Scode += "Private Function GetString(ByVal PStrSql As String) As String" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Dim cn As Object" & vbCrLf
        Scode += "Dim rst As Object" & vbCrLf
        Scode += "On Error Goto PError" & vbCrLf
        Scode += "Set cn = CreateObject(""ADODB.Connection"")" & vbCrLf
        Scode += "cn.ConnectionString = StringCon" & vbCrLf
        Scode += "cn.Open" & vbCrLf
        Scode += "Set rst = CreateObject(""ADODB.Recordset"")" & vbCrLf
        Scode += "rst.Open PStrSql, cn" & vbCrLf
        Scode += "GetString = rst.Fields(0)" & vbCrLf
        Scode += "rst.Close" & vbCrLf
        Scode += "cn.Close" & vbCrLf
        Scode += "Set cn = Nothing" & vbCrLf
        Scode += "Set rst = Nothing" & vbCrLf
        Scode += "Exit Function" & vbCrLf
        Scode += "PError:" & vbCrLf
        Scode += "Set cn = Nothing" & vbCrLf
        Scode += "Set rst = Nothing" & vbCrLf
        Scode += "GetString = """ & vbCrLf
        Scode += "End Function" & vbCrLf

        Scode += "Private Function GetDouble(ByVal PStrSql As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Dim cn As Object" & vbCrLf
        Scode += "Dim rst As Object" & vbCrLf
        Scode += "On Error Goto PError" & vbCrLf
        Scode += "Set cn = CreateObject(""ADODB.Connection"")" & vbCrLf
        Scode += "cn.ConnectionString = StringCon" & vbCrLf
        Scode += "cn.Open" & vbCrLf
        Scode += "Set rst = CreateObject(""ADODB.Recordset"")" & vbCrLf
        Scode += "rst.Open PStrSql, cn" & vbCrLf
        Scode += "GetDouble = rst.Fields(0)" & vbCrLf
        Scode += "rst.Close" & vbCrLf
        Scode += "cn.Close" & vbCrLf
        Scode += "Set cn = Nothing" & vbCrLf
        Scode += "Set rst = Nothing" & vbCrLf
        Scode += "Exit Function" & vbCrLf
        Scode += "PError:" & vbCrLf
        Scode += "Set cn = Nothing" & vbCrLf
        Scode += "Set rst = Nothing" & vbCrLf
        Scode += "GetDouble = 0" & vbCrLf
        Scode += "End Function" & vbCrLf

        Scode += "Private Function GetPresupuesto(ByVal Empresa As String,ByVal Ano As Integer,ByVal Cuenta As String,ByVal Periodo As Integer,ByVal Sucursal As String,ByVal CCosto As String,ByVal SubCCosto As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(IntValor""" & " & Periodo & """ & ")" & vbCrLf
        Scode += "Sql = Sql & "" From TblPresupuesto" & vbCrLf
        Scode += "Sql = Sql & "" Where IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And IntAno= """ & " & Ano & """ & vbCrLf
        Scode += "Sql = Sql & "" And StrCuenta = '""" & " & Cuenta & """ & "'""" & vbCrLf

        Scode += "If Sucursal <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrSucursal = '""" & " & Sucursal & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If CCosto <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrCCosto = '""" & " & CCosto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If SubCCosto <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrSubCCosto = '""" & " & SubCCosto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "GetPresupuesto = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        Scode += "Private Function GetPresupuestoTotal(ByVal Empresa As String,ByVal Ano As Integer,ByVal Cuenta As String,ByVal Sucursal As String,ByVal CCosto As String,ByVal SubCCosto As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(IntTotal)""" & vbCrLf
        Scode += "Sql = Sql & "" From TblPresupuesto" & vbCrLf
        Scode += "Sql = Sql & "" Where IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And IntAno= """ & " & Ano & """ & vbCrLf
        Scode += "Sql = Sql & "" And StrCuenta = '""" & " & Cuenta & """ & "'""" & vbCrLf

        Scode += "If Sucursal <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrSucursal = '""" & " & Sucursal & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If CCosto <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrCCosto = '""" & " & CCosto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If SubCCosto <> ""*"" then" & vbCrLf
        Scode += "Sql = Sql & "" And StrSubCCosto = '""" & " & SubCCosto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "GetPresupuestoTotal = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf


        Scode += "Public Function ValorPresupuesto(ByVal Empresa As String,ByVal Ano As Integer,ByVal Cuenta As String,ByVal Periodo As Integer,ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"") As Double" & vbCrLf
        Scode += "ValorPresupuesto = GetPresupuesto(Empresa,Ano,Cuenta,Periodo,Sucursal,CCosto,SubCCosto)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function ValorTotalPresupuesto(ByVal Empresa As String,ByVal Ano As Integer,ByVal Cuenta As String,ByVal Optional Sucursal As String = ""*"",ByVal Optional CCosto As String = ""*"",ByVal Optional SubCCosto As String = ""*"") As Double" & vbCrLf
        Scode += "ValorTotalPresupuesto = GetPresupuestoTotal(Empresa,Ano,Cuenta,Sucursal,CCosto,SubCCosto)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf



        Scode += "Private Function StringCon() As String" & vbCrLf
        'sCode += "  StringCon = ""Provider=sqloledb;Data Source=JORGE-VAIO\SQL2008;Initial Catalog=Hgi;Integrated Security=SSPI""" & vbCrLf
        Scode += "  StringCon = ""Provider=sqloledb"
        Scode += ";Data Source=" & Cl_VariablesGlobales.ServidorSQL
        Scode += ";Initial Catalog=" & Cl_VariablesGlobales.BaseDatosSql
        If Cl_VariablesGlobales.ModoAut = 0 Then
            'Scode += ";Integrated Security=True"
            Scode += ";Integrated Security=SSPI""" & vbCrLf

        Else
            Scode += ";User Id=" & Cl_VariablesGlobales.UsrSql
            Scode += ";Password=" & Cl_VariablesGlobales.PwdSql & vbCrLf
        End If
        Scode += "End Function" & vbCrLf

        'Cartera
        Scode += "Public Function CuentasPorCobrar(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer) As Double" & vbCrLf
        Scode += "CuentasPorCobrar = GetCartera(Empresa,Ano,Periodo,0)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Public Function CuentasPorPagar(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer) As Double" & vbCrLf
        Scode += "CuentasPorPagar = GetCartera(Empresa,Ano,Periodo,1)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Private Function GetCartera(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal PTipo As Integer) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(IntSaldoF) " & vbCrLf
        Scode += "Sql = Sql & "" From QryCartera" & vbCrLf
        Scode += "Sql = Sql & "" Where IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "Sql = Sql & "" And IntTransaccion IN (Select IntIdTransaccion From TblTransacciones Where IntEmpresa =""" & " & Empresa " & vbCrLf
        Scode += "Select Case PTipo" & vbCrLf
        Scode += "Case 0" & vbCrLf
        Scode += "Sql = Sql & ""And  IntCxC = 1)" & vbCrLf
        Scode += "Case 1" & vbCrLf
        Scode += "Sql = Sql & ""And  IntCxP = 1)" & vbCrLf
        Scode += "End Select" & vbCrLf
        Scode += "GetCartera = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        'Pedidos
        Scode += "Public Function Pedidos(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Transaccion As String = ""*"") As Double" & vbCrLf
        Scode += "Pedidos = GetPedidos(Empresa,Ano,Periodo, Transaccion)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Private Function GetPedidos(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Transaccion As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum((IntValor * IntSaldoFinal) - (IntValor * IntSaldoFinal) * IntPorDescuento ) " & vbCrLf
        Scode += "Sql = Sql & "" From QrySaldoPedidos" & vbCrLf
        Scode += "Sql = Sql & "" Where IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Transaccion <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And QrySaldoPedidos.IntTransaccion = '""" & " & Transaccion & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "GetPedidos = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        'Invetario
        Scode += "Public Function SaldoInvetarioLinea(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer, ByVal Optional Bodega As String = ""*"", ByVal Optional Linea As String = ""*"") As Double" & vbCrLf
        Scode += "SaldoInvetarioLinea = GetSaldoInvetarioLinea(Empresa,Ano,Periodo,Linea, Bodega)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Private Function GetSaldoInvetarioLinea(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Linea As String, ByVal Bodega As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(IntValorTotalFinal) " & vbCrLf
        Scode += "Sql = Sql & "" From qrySaldosinv" & vbCrLf
        Scode += "Sql = Sql & "" Inner Join tblproductos on TblProductos.StrIdProducto=QrySaldosInv.StrProducto" & vbCrLf
        Scode += "Sql = Sql & "" Inner Join TblLineas on TblProductos.StrLinea=TblLineas.StrIdLinea" & vbCrLf
        Scode += "Sql = Sql & "" Where qrySaldosinv.IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And qrySaldosinv.IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And qrySaldosinv.IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Bodega <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And  qrySaldosinv.IntBodega =  '""" & " & Bodega & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Linea <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblLineas.StrIdLinea = '""" & " & Linea & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "GetSaldoInvetarioLinea = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf


        Scode += "Public Function SaldoInicialInvetarioLinea(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer, ByVal Optional Bodega As String = ""*"",ByVal Optional Linea As String = ""*"") As Double" & vbCrLf
        Scode += "SaldoInicialInvetarioLinea = GetSaldoInicialInvetarioLinea(Empresa,Ano,Periodo, Bodega, Linea)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Private Function GetSaldoInicialInvetarioLinea(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Bodega As String, ByVal Linea As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(VTSaldoI) " & vbCrLf
        Scode += "Sql = Sql & "" From QrySaldosInvSaldoInicial" & vbCrLf
        Scode += "Sql = Sql & "" Inner Join tblproductos on TblProductos.StrIdProducto=QrySaldosInvSaldoInicial.StrProducto" & vbCrLf
        Scode += "Sql = Sql & "" Inner Join TblLineas on TblProductos.StrLinea=TblLineas.StrIdLinea" & vbCrLf
        Scode += "Sql = Sql & "" Where QrySaldosInvSaldoInicial.IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And QrySaldosInvSaldoInicial.IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And QrySaldosInvSaldoInicial.IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Bodega <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And QrySaldosInvSaldoInicial.IntBodega = '""" & " & Bodega & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Linea <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And TblLineas.StrIdLinea = '""" & " & Linea & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "GetSaldoInicialInvetarioLinea = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf

        'saldo inventario producto
        Scode += "Public Function SaldoInvetarioProducto(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal Optional Bodega As String = ""*"",ByVal Optional Producto As String = ""*"", ByVal Optional Lote As String = ""*"", ByVal Optional Talla As String = ""*"",ByVal Optional Color As String = ""*"" ) As Double" & vbCrLf
        Scode += "SaldoInvetarioProducto = GetSaldoInvetarioProducto(Empresa,Ano,Periodo,Bodega,Producto, Lote, Talla, color)" & vbCrLf
        Scode += "End Function" & vbCrLf
        Scode += vbCrLf

        Scode += "Private Function GetSaldoInvetarioProducto(ByVal Empresa As String,ByVal Ano As Integer,ByVal Periodo As Integer,ByVal  Bodega As String ,ByVal Producto As String, ByVal Lote As String ,ByVal Talla As String, ByVal Color As String) As Double" & vbCrLf
        Scode += "Dim Sql As String" & vbCrLf
        Scode += "Sql = ""Select Sum(IntCantidadFinal) " & vbCrLf
        Scode += "Sql = Sql & "" From qrySaldosinv" & vbCrLf
        Scode += "Sql = Sql & "" Where qrySaldosinv.IntEmpresa = """ & " & Empresa " & vbCrLf
        Scode += "Sql = Sql & "" And qrySaldosinv.IntAno = """ & " & Ano " & vbCrLf
        Scode += "If Periodo > 0 then" & vbCrLf
        Scode += "   Sql = Sql & "" And qrySaldosinv.IntPeriodo = """ & " & Periodo " & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Bodega<> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And IntBodega = '""" & " & Bodega & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Producto<> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And  StrProducto = '""" & " & Producto & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Lote <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And  StrLote = '""" & " & Lote & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "If Talla <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And  StrTalla = '""" & " & Talla & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf

        Scode += "If Color <> ""*"" then" & vbCrLf
        Scode += "   Sql = Sql & "" And  StrColor = '""" & " & Color & """ & "'""" & vbCrLf
        Scode += "End If" & vbCrLf
        Scode += "GetSaldoInvetarioProducto = GetDouble(Sql)" & vbCrLf
        Scode += "End Function" & vbCrLf


        ' Registrar Funciones en la Categoria

        Scode += "Public Sub HGINetExcel()" & vbCrLf
        Scode += "Dim NombreFunc As String        'nombre de la función" & vbCrLf
        Scode += "Dim DescFunc As String          'descrición de la función" & vbCrLf
        Scode += "Dim Categoria As String         'categoría de la función" & vbCrLf
        Scode += "Dim DescArg(1 To 11) As String   'descripción de los argumentos" & vbCrLf
        Scode += "Categoria = ""HGINET" & vbCrLf

        '    '

        Scode += "NombreFunc = ""CuentasPorCobrar" & vbCrLf
        Scode += "DescFunc = ""Obtiene el valor de las cuentas por cobrar" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""CuentasPorPagar" & vbCrLf
        Scode += "DescFunc = ""Obtiene el valor de las cuentas por pagar" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += Parametros() & vbCrLf


        Scode += "NombreFunc = ""NombreEmpresa" & vbCrLf
        Scode += "DescFunc = ""Devuelve El Nombre de la Empresa" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""NombreCuenta" & vbCrLf
        Scode += "DescFunc = ""Devuelve El Nombre de la cuenta Contable" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Cuenta" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""NombreTercero" & vbCrLf
        Scode += "DescFunc = ""Devuelve El Nombre del Tercero" & vbCrLf
        Scode += "DescArg(1) = ""Identificación del Tercero" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""NombreSucursal" & vbCrLf
        Scode += "DescFunc = ""Devuelve El Nombre de la Sucursal" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Sucursal" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""NombreCCosto" & vbCrLf
        Scode += "DescFunc = ""Devuelve El Nombre del Centro de Costos" & vbCrLf
        Scode += "DescArg(1) = ""Codigo del Centro de Costos" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""NombreSubCCosto" & vbCrLf
        Scode += "DescFunc = ""Devuelve El Nombre del SubCentro de Costos" & vbCrLf
        Scode += "DescArg(1) = ""Codigo del SubCentro de Costos" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""Pedidos" & vbCrLf
        Scode += "DescFunc = ""Obtiene el valor de los Pedidos" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldosConSaldoI" & vbCrLf
        Scode += "DescFunc = ""Devuelve el Saldo Inicial" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Cuenta Inicial" & vbCrLf
        Scode += "DescArg(5) = ""Cuenta Final" & vbCrLf
        Scode += "DescArg(6) = ""Tercero" & vbCrLf
        Scode += "DescArg(7) = ""Sucursal" & vbCrLf
        Scode += "DescArg(8) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(9) = ""Sub Centro de Costo" & vbCrLf
        Scode += "DescArg(10) = ""Tercero2" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldosConDebito" & vbCrLf
        Scode += "DescFunc = ""Devuelve Los debitos Contables" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Cuenta Inicial" & vbCrLf
        Scode += "DescArg(5) = ""Cuenta Final" & vbCrLf
        Scode += "DescArg(6) = ""Tercero" & vbCrLf
        Scode += "DescArg(7) = ""Sucursal" & vbCrLf
        Scode += "DescArg(8) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(9) = ""Sub Centro de Costo" & vbCrLf
        Scode += "DescArg(10) = ""Tercero2" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldosConCredito" & vbCrLf
        Scode += "DescFunc = ""Devuelve Los Creditos Contables" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Cuenta Inicial" & vbCrLf
        Scode += "DescArg(5) = ""Cuenta Final" & vbCrLf
        Scode += "DescArg(6) = ""Tercero" & vbCrLf
        Scode += "DescArg(7) = ""Sucursal" & vbCrLf
        Scode += "DescArg(8) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(9) = ""Sub Centro de Costo" & vbCrLf
        Scode += "DescArg(10) = ""Tercero2" & vbCrLf
        Scode += Parametros() & vbCrLf


        Scode += "NombreFunc = ""SaldosConSaldoF" & vbCrLf
        Scode += "DescFunc = ""Devuelve el saldo Final" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Cuenta Inicial" & vbCrLf
        Scode += "DescArg(5) = ""Cuenta Final" & vbCrLf
        Scode += "DescArg(6) = ""Tercero" & vbCrLf
        Scode += "DescArg(7) = ""Sucursal" & vbCrLf
        Scode += "DescArg(8) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(9) = ""Sub Centro de Costo" & vbCrLf
        Scode += "DescArg(10) = ""Tercero2" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldosConValor" & vbCrLf
        Scode += "DescFunc = ""Devuelve La deiferencia entre debitos y créditos" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Cuenta Inicial" & vbCrLf
        Scode += "DescArg(5) = ""Cuenta Final" & vbCrLf
        Scode += "DescArg(6) = ""Tercero" & vbCrLf
        Scode += "DescArg(7) = ""Sucursal" & vbCrLf
        Scode += "DescArg(8) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(9) = ""Sub Centro de Costo" & vbCrLf
        Scode += "DescArg(10) = ""Tercero2" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldosConBase" & vbCrLf
        Scode += "DescFunc = ""Devuelve la base" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Cuenta Inicial" & vbCrLf
        Scode += "DescArg(5) = ""Cuenta Final" & vbCrLf
        Scode += "DescArg(6) = ""Tercero" & vbCrLf
        Scode += "DescArg(7) = ""Sucursal" & vbCrLf
        Scode += "DescArg(8) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(9) = ""Sub Centro de Costo" & vbCrLf
        Scode += "DescArg(10) = ""Tercero2" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldoInvetarioLinea" & vbCrLf
        Scode += "DescFunc = ""Obtiene el saldo en valor del inventario por línea" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Bodega" & vbCrLf
        Scode += "DescArg(5) = ""Línea" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldoInicialInvetarioLinea" & vbCrLf
        Scode += "DescFunc = ""Obtiene el saldo en valor del inventario por línea" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Bodega" & vbCrLf
        Scode += "DescArg(5) = ""Línea" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""SaldoInvetarioProducto" & vbCrLf
        Scode += "DescFunc = ""Obtiene el total de cantidades en el inventario por cada producto" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Codigo de la bodega" & vbCrLf
        Scode += "DescArg(5) = ""Producto" & vbCrLf
        Scode += "DescArg(6) = ""Lote Del Producto" & vbCrLf
        Scode += "DescArg(5) = ""Talla del porducto" & vbCrLf
        Scode += "DescArg(5) = ""Color Del porducto" & vbCrLf

        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""DocumentosMes" & vbCrLf
        Scode += "DescFunc = ""Obtiene el subtotal de los documentos del mes" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Transación" & vbCrLf
        Scode += "DescArg(5) = "" indicar el codigo de la Linea" & vbCrLf
        Scode += "DescArg(6) = ""Vendedor" & vbCrLf
        Scode += "DescArg(7) = ""Tercero" & vbCrLf

        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""VentasMes" & vbCrLf
        Scode += "DescFunc = ""Obtiene las Ventas por mes" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Vendedor" & vbCrLf
        Scode += "DescArg(5) = ""Tercero" & vbCrLf
        Scode += "DescArg(6) = ""Transación" & vbCrLf
        Scode += "DescArg(7) = "" 1 si es Credito, 0 si es contado, * ambas" & vbCrLf
        Scode += "DescArg(8) = "" Codigo de la ciudad" & vbCrLf
        Scode += "DescArg(9) = ""codigo de la zona" & vbCrLf
        Scode += "DescArg(10) = "" indicar el codigo de la Linea" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""ValorBrutoVentas" & vbCrLf
        Scode += "DescFunc = ""Obtiene el valor bruto de las ventas" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Vendedor" & vbCrLf
        Scode += "DescArg(5) = ""Tercero" & vbCrLf
        Scode += "DescArg(6) = ""Transación" & vbCrLf
        Scode += "DescArg(7) = "" 1 si es Credito, 0 si es contado, * ambas" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""DescuentoVentas" & vbCrLf
        Scode += "DescFunc = ""Obtiene el valor del descuento de las ventas" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Vendedor" & vbCrLf
        Scode += "DescArg(5) = ""Tercero" & vbCrLf
        Scode += "DescArg(6) = ""Transación" & vbCrLf
        Scode += "DescArg(7) = "" 1 si es Credito, 0 si es contado, * ambas" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""CostoVentas" & vbCrLf
        Scode += "DescFunc = ""Obtiene el valor costo de las ventas" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(4) = ""Vendedor" & vbCrLf
        Scode += "DescArg(5) = ""Tercero" & vbCrLf
        Scode += "DescArg(6) = ""Transación" & vbCrLf
        Scode += "DescArg(7) = "" 1 si es Credito, 0 si es contado, * ambas" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""VentasFechas" & vbCrLf
        Scode += "DescFunc = ""Obtiene las Ventas entre un rango de Fechas" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Fecha Inicial" & vbCrLf
        Scode += "DescArg(3) = ""Fecha Final" & vbCrLf
        Scode += "DescArg(4) = ""Vendedor" & vbCrLf
        Scode += "DescArg(5) = ""Tercero" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""ValorPresupuesto" & vbCrLf
        Scode += "DescFunc = ""Devuelve el valor del Presupuesto" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Cuenta" & vbCrLf
        Scode += "DescArg(4) = ""Periodo de Trabajo" & vbCrLf
        Scode += "DescArg(5) = ""Sucursal" & vbCrLf
        Scode += "DescArg(6) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(7) = ""Sub Centro de Costo" & vbCrLf
        Scode += Parametros() & vbCrLf

        Scode += "NombreFunc = ""ValorTotalPresupuesto" & vbCrLf
        Scode += "DescFunc = ""Devuelve el valor Total del Presupuesto" & vbCrLf
        Scode += "DescArg(1) = ""Codigo de la Empresa" & vbCrLf
        Scode += "DescArg(2) = ""Año de Trabajo" & vbCrLf
        Scode += "DescArg(3) = ""Cuenta" & vbCrLf
        Scode += "DescArg(4) = ""Sucursal" & vbCrLf
        Scode += "DescArg(5) = ""Centro de Costo" & vbCrLf
        Scode += "DescArg(6) = ""Sub Centro de Costo" & vbCrLf
        Scode += Parametros() & vbCrLf


        Scode += "End Sub" & vbCrLf



        Return Scode
    End Function

    ''' <summary>
    ''' Agrega los parámetros adicionales de cada función de la macro
    ''' </summary>
    ''' <relation>Utilidades</relation>
    ''' <returns>Parámetros</returns>
    ''' <remarks></remarks>
    Private Function Parametros()
        Dim Scode As String = ""
        Scode += "Application.MacroOptions _" & vbCrLf
        Scode += "Macro:=NombreFunc, _" & vbCrLf
        Scode += "Description:=DescFunc, _" & vbCrLf
        Scode += "Category:=Categoria, _" & vbCrLf
        Scode += "HasMenu:=True"
        Try
            Dim DescribirParametros As Boolean = False
            Select Case VersionOffice
                Case "7.0"
                    DescribirParametros = False 'Office 95
                Case "8.0"
                    DescribirParametros = False 'Office 97
                Case "9.0"
                    DescribirParametros = False 'Office 2000
                Case "10.0"
                    DescribirParametros = False 'Office 2002
                Case "11.0"
                    DescribirParametros = False 'Office 2003
                Case "12.0"
                    DescribirParametros = False 'Office 2007
                Case "14.0"
                    DescribirParametros = True  'Office 2010
                Case "15.0"
                    DescribirParametros = True  'Office 2013
                Case "16.0"
                    DescribirParametros = True  'Office 2016
                Case Else
                    DescribirParametros = True  'SuPerior a 2016
            End Select

            ' Descripción de argumentos para Office 2010 y 2013
            If DescribirParametros Then
                Scode += ", _" & vbCrLf
                Scode += "ArgumentDescriptions:=DescArg" & vbCrLf

            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return Scode

    End Function

End Module

