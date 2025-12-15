Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array
Imports System.IO
Imports vb = Microsoft.VisualBasic
Imports HGInetControladores
Imports HGIFe

Public Class FrmWap
    Dim FuncionesBD As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Public Structure DatosPlanoWap
        Dim Codigo As CampoPlano
        Dim Codigo1 As CampoPlano

        Public Sub New(ByVal PDestino As String)
            Select Case PDestino
                Case "Osd"
                    Codigo.Tamano = 10

            End Select
        End Sub
    End Structure
    Dim Datos As String
    Dim Remoto As String
    Dim Item As System.Windows.Forms.ListViewItem
    Dim Formato As Byte = 0
    Public CmdWap As Cl_EjecutarSQL



    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Formato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntWapFormato")
        'Me.Recibir.PageVisible = False
        Me.RecRemoto.PageVisible = False
        Select Case Formato
            Case 2
                'Me.Recibir.PageVisible = True
                Me.RecRemoto.PageVisible = True
                ConectarRemota()
        End Select


        DatFecha.EditValue = Now.Date


        Cl_FuncionesForms.CentrarForma(Me)
        CmdWap = New Cl_EjecutarSQL(1)
        GetDatosWap()
    End Sub

    Private Sub EnviarEnsamble()
        Dim StrSql As String

        Dim ProductoPPal As String = ""
        Dim ProductoSec As String = ""
        Dim Cantidad As Double


        StrSql = " DELETE from Ensamble" & vbCrLf
        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)




        StrSql = "SELECT StrProductoPpal as ProductoPpal" & vbCrLf
        StrSql += ",StrProductoSecundario as ProductoSec" & vbCrLf
        StrSql += ",IntCantidad as Cantidad" & vbCrLf
        StrSql += " From TblEnsamble " & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Try


                ProductoPPal = Lector.Rows(J)("ProductoPpal")
                ProductoSec = Lector.Rows(J)("ProductoSec")
                Cantidad = Lector.Rows(J)("Cantidad")



            Catch ex As Exception

            End Try

            StrSql = " Insert into Ensamble (Cod_ppal,Cod_Sec,Cantidad)"
            StrSql = StrSql & " Select '" & ProductoPPal & "'"
            StrSql = StrSql & ",'" & ProductoSec & "'"
            StrSql = StrSql & "," & Cantidad
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)


        Next J




    End Sub
    Private Sub EnviarVinculados()
        Dim StrSql As String

        Dim Tercero As String = ""
        Dim Vinculado As String = ""


        StrSql = " DELETE from Vinculados" & vbCrLf
        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)




        StrSql = "SELECT StrTercero as Tercero" & vbCrLf
        StrSql += ",IntIdVinculado as Vinculado" & vbCrLf
        StrSql += " From TblVinculados " & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Try


                Tercero = Lector.Rows(J)("Tercero")
                Vinculado = Lector.Rows(J)("Vinculado")




            Catch ex As Exception

            End Try

            StrSql = " Insert into Vinculados (CodigoPPal,Codigosec)"
            StrSql = StrSql & " Select '" & Tercero & "'"
            StrSql = StrSql & ",'" & Vinculado & "'"
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)


        Next J




    End Sub
    Private Sub XEnviarProductos()
        Dim StrSql As String

        Dim Producto As String = ""
        Dim Descripcion As String = ""
        Dim auxiliar As String = ""
        Dim CodAlterno As String = ""
        Dim Iva As Double
        Dim Precio1 As String = ""
        Dim Precio2 As Double
        Dim Precio3 As Double
        Dim Precio4 As Double
        Dim Linea As String = ""
        Dim Cantidad As Double
        Dim Grupo As String = ""



        StrSql = "DELETE from [Referencias02]" & vbCrLf
        'StrSql += "Where Codigo = '10005'" & vbCrLf
        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)




        StrSql = "SELECT StrIdProducto as Producto" & vbCrLf
        StrSql += ",left(isnull(StrDescripcion,''),30) as Descripcion" & vbCrLf
        StrSql += ",isnull(Strauxiliar,'') as Auxiliar" & vbCrLf
        StrSql += ",isnull(StrCodAlterno,'') as CodAlterno" & vbCrLf
        StrSql += ",IntIva as Iva" & vbCrLf
        StrSql += ",IntPrecio1 as Precio1" & vbCrLf
        StrSql += ",IntPrecio2 as Precio2" & vbCrLf
        StrSql += ",IntPrecio3 as Precio3" & vbCrLf
        StrSql += ",IntPrecio4 as Precio4" & vbCrLf
        StrSql += ",isnull(StrLinea,'') as Linea" & vbCrLf
        StrSql += ",IntCantidad as Cantidad" & vbCrLf
        StrSql += ",isnull(StrGrupo,'') as Grupo" & vbCrLf




        StrSql += "From Tblproductos " & vbCrLf
        'StrSql += "Where IntMarcado = 1" & vbCrLf
        'StrSql += "Where StrIdPRoducto = '10005'" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Try


                Producto = Lector.Rows(J)("Producto")
                Descripcion = Lector.Rows(J)("Descripcion")
                auxiliar = Lector.Rows(J)("auxiliar")
                CodAlterno = Lector.Rows(J)("CodAlterno")

                Iva = Lector.Rows(J)("Iva")
                Precio1 = Lector.Rows(J)("Precio1")
                Precio2 = Lector.Rows(J)("Precio2")
                Precio3 = Lector.Rows(J)("Precio3")
                Precio4 = Lector.Rows(J)("Precio4")
                Linea = Lector.Rows(J)("Linea")
                Cantidad = Lector.Rows(J)("Cantidad")
                Grupo = Lector.Rows(J)("Grupo")







            Catch ex As Exception

            End Try

            StrSql = " Insert into [Referencias02] (CODIGO,DESCRIPCIO,CODBARRAS,Cod_Aux,IVA,PRECIO1,PRECIOA,PRECIOB,PRECIOC,CODLINEA,EXISTENCIA,CODLINEA2)"
            StrSql += " Select '" & Producto & "'"
            StrSql += ",'" & Descripcion & "'" & vbCrLf
            StrSql += ",'" & auxiliar & "'" & vbCrLf
            StrSql += ",'" & CodAlterno & "'" & vbCrLf
            StrSql += ",'" & Iva & "'" & vbCrLf
            StrSql += "," & Precio1 & vbCrLf
            StrSql += "," & Precio2 & vbCrLf
            StrSql += "," & Precio3 & vbCrLf
            StrSql += "," & Precio4 & vbCrLf
            StrSql += ",'" & Linea & "'" & vbCrLf
            StrSql += "," & Cantidad & vbCrLf
            StrSql += ",'" & Grupo & "'" & vbCrLf

            Cl_Funciones.EjecutaInstruccionWap(StrSql, 0)
        Next J
        Cl_Funciones.EjecutaInstruccionWap("Exec SP_INVENTARIO", 1)
    End Sub
    Private Sub EnviarProductos1()
        Dim StrSql As String

        Dim Producto As String = ""
        Dim Descripcion As String = ""
        Dim auxiliar As String = ""
        Dim CodAlterno As String = ""
        Dim Iva As Double
        Dim Precio1 As String = ""
        Dim Precio2 As Double
        Dim Precio3 As Double
        Dim Precio4 As Double
        Dim Linea As String = ""
        Dim Cantidad As Double
        Dim Grupo As String = ""



        StrSql = "DELETE from [Referencias02]" & vbCrLf
        'StrSql += "Where Codigo = '10005'" & vbCrLf
        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)




        StrSql = "SELECT StrIdProducto as Producto" & vbCrLf
        StrSql += ",left(isnull(StrDescripcion,''),30) as Descripcion" & vbCrLf
        StrSql += ",isnull(Strauxiliar,'') as Auxiliar" & vbCrLf
        StrSql += ",isnull(StrCodAlterno,'') as CodAlterno" & vbCrLf
        StrSql += ",IntIva as Iva" & vbCrLf
        StrSql += ",IntPrecio1 as Precio1" & vbCrLf
        StrSql += ",IntPrecio2 as Precio2" & vbCrLf
        StrSql += ",IntPrecio3 as Precio3" & vbCrLf
        StrSql += ",IntPrecio4 as Precio4" & vbCrLf
        StrSql += ",isnull(StrLinea,'') as Linea" & vbCrLf
        StrSql += ",IntCantidad as Cantidad" & vbCrLf
        StrSql += ",isnull(StrGrupo,'') as Grupo" & vbCrLf




        StrSql += "From Tblproductos " & vbCrLf
        'StrSql += "Where IntMarcado = 1" & vbCrLf
        'StrSql += "Where StrIdPRoducto = '10005'" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0



        For J = 0 To Lector.Rows.Count - 1
            Try


                Producto = Lector.Rows(J)("Producto")
                Descripcion = Lector.Rows(J)("Descripcion")
                auxiliar = Lector.Rows(J)("auxiliar")
                CodAlterno = Lector.Rows(J)("CodAlterno")

                Iva = Lector.Rows(J)("Iva")
                Precio1 = Lector.Rows(J)("Precio1")
                Precio2 = Lector.Rows(J)("Precio2")
                Precio3 = Lector.Rows(J)("Precio3")
                Precio4 = Lector.Rows(J)("Precio4")
                Linea = Lector.Rows(J)("Linea")
                Cantidad = Lector.Rows(J)("Cantidad")
                Grupo = Lector.Rows(J)("Grupo")







            Catch ex As Exception

            End Try

            StrSql = " Insert into [Referencias02] (CODIGO,DESCRIPCIO,CODBARRAS,Cod_Aux,IVA,PRECIO1,PRECIOA,PRECIOB,PRECIOC,CODLINEA,EXISTENCIA,CODLINEA2)"
            StrSql += " Select '" & Producto & "'"
            StrSql += ",'" & Descripcion & "'" & vbCrLf
            StrSql += ",'" & auxiliar & "'" & vbCrLf
            StrSql += ",'" & CodAlterno & "'" & vbCrLf
            StrSql += ",'" & Iva & "'" & vbCrLf
            StrSql += "," & Precio1 & vbCrLf
            StrSql += "," & Precio2 & vbCrLf
            StrSql += "," & Precio3 & vbCrLf
            StrSql += "," & Precio4 & vbCrLf
            StrSql += ",'" & Linea & "'" & vbCrLf
            StrSql += "," & Cantidad & vbCrLf
            StrSql += ",'" & Grupo & "'" & vbCrLf

            Cl_Funciones.EjecutaInstruccionWap(StrSql, 0)
        Next J
        Cl_Funciones.EjecutaInstruccionWap("Exec SP_INVENTARIO", 1)
    End Sub
    Private Sub EnviarTerceros1()
        Dim StrSql As String



        StrSql = "DELETE from [02Clientes]" & vbCrLf
        'Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)


        StrSql = " Insert into " & Remoto & ".dbo.[02Clientes](CODIGO,RAZONSOCI,DIRECCION,TELEFONOS,NIT,VENDEDOR,BARRIO,Dias,MUNICIPIO,ZONA,REPRESENTA)" & vbCrLf
        StrSql += "SELECT IntIdVinculado as Tercero" & vbCrLf
        StrSql += ",isnull(tblterceros.StrNombre,'') as Nombre" & vbCrLf
        StrSql += ",isnull(tblterceros.StrDireccion,'') as Direccion" & vbCrLf
        StrSql += ",isnull(tblterceros.StrTelefono,'') as Telefono" & vbCrLf
        StrSql += ",IntIdentificacion as Identificacion" & vbCrLf
        StrSql += ",tblterceros.StrVendedor as Vendedor" & vbCrLf
        StrSql += ",StrBarrio as Barrio" & vbCrLf
        StrSql += ",IntPlazo as Plazo" & vbCrLf
        StrSql += ",StrCiudad as Ciudad" & vbCrLf
        StrSql += ",StrSector as Sector" & vbCrLf
        StrSql += ",isnull(StrDato1,'') as Dato1" & vbCrLf
        StrSql += "From TblVinculados" & vbCrLf
        StrSql += "INNER JOIN  TblTerceros On TblVinculados.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        StrSql += "where inttipotercero in (1,2,3)" & vbCrLf



        StrSql = " Insert into " & Remoto & ".dbo.[02Clientes](CODIGO,RAZONSOCI,DIRECCION,TELEFONOS,NIT,VENDEDOR,BARRIO,Dias,MUNICIPIO,ZONA,REPRESENTA)" & vbCrLf
        StrSql += "SELECT IntIdVinculado as Tercero" & vbCrLf
        StrSql += ",isnull(tblterceros.StrNombre,'') as Nombre" & vbCrLf
        StrSql += ",isnull(tblterceros.StrDireccion,'') as Direccion" & vbCrLf
        StrSql += ",isnull(tblterceros.StrTelefono,'') as Telefono" & vbCrLf
        StrSql += ",IntIdentificacion as Identificacion" & vbCrLf
        StrSql += ",tblterceros.StrVendedor as Vendedor" & vbCrLf
        StrSql += ",StrBarrio as Barrio" & vbCrLf
        StrSql += ",IntPlazo as Plazo" & vbCrLf
        StrSql += ",StrCiudad as Ciudad" & vbCrLf
        StrSql += ",StrSector as Sector" & vbCrLf
        StrSql += ",isnull(StrDato1,'') as Dato1" & vbCrLf
        StrSql += "From " & Datos & ".Dbo.TblVinculados" & vbCrLf
        StrSql += "INNER JOIN  TblTerceros On TblVinculados.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        StrSql += "where inttipotercero in (1,2,3)" & vbCrLf

        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)





    End Sub
    Private Sub BorrarTerceros(ByVal PTodos As Boolean)
        Dim StrSql As String

        Dim Vinculado As String = ""


        If PTodos Then
            StrSql = "DELETE from [02Clientes]" & vbCrLf
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)
            Exit Sub

        End If





        StrSql = "SELECT TblVinculados.IntIdVinculado as Vinculado" & vbCrLf
        StrSql += ",left(isnull(TblTerceros.StrNombre,''),30) as Nombre" & vbCrLf
        StrSql += ",isnull(TblTerceros.StrDireccion,'') as Direccion" & vbCrLf
        StrSql += ",isnull(TblTerceros.StrTelefono,'') as Telefono" & vbCrLf
        StrSql += ",TblTerceros.StrIdTercero as Identificacion" & vbCrLf
        StrSql += ",TblTerceros.StrVendedor as Vendedor" & vbCrLf
        StrSql += ",TblTerceros.StrBarrio as Barrio" & vbCrLf
        StrSql += ",TblTerceros.IntPlazo as Plazo" & vbCrLf
        StrSql += ",TblTerceros.StrCiudad as Ciudad" & vbCrLf
        StrSql += ",TblTerceros.StrSector as Sector" & vbCrLf
        StrSql += ",isnull(TblTerceros.StrDato1,'') as Dato1" & vbCrLf
        StrSql += "From TblVinculados " & vbCrLf
        StrSql += "INNER JOIN  TblTerceros on TblVinculados.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
        StrSql += "where TblTerceros.inttipotercero in (1,2,3)" & vbCrLf
        StrSql += "And TblTerceros.intMarcado = 1" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0


        StrSql = ""
        For J = 0 To Lector.Rows.Count - 1
            Try

                Vinculado = Lector.Rows(J)("Vinculado")
                Vinculado = Microsoft.VisualBasic.Left(Vinculado, 10)

                StrSql += "Delete From [02Clientes]" & vbCrLf
                StrSql += "Where Codigo = '" & Vinculado & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)

            Catch ex As Exception

            End Try





        Next J




    End Sub
    Private Sub DesactivaTerceros(ByVal PTodos As Boolean)
        Dim StrSql As String
        Dim Vinculado As String = ""
        StrSql = "Update TblTerceros" & vbCrLf
        StrSql += "Set IntMarcado = 0" & vbCrLf
        StrSql += "Where IntMarcado = 1" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub
    Private Sub EnviarTercerosAnt()
        Dim StrSql As String

        Dim Vinculado As String = ""
        Dim Nombre As String = ""
        Dim Direccion As String = ""
        Dim Telefono As String = ""
        Dim Identificacion As String = ""
        Dim Vendedor As String = ""
        Dim Barrio As String = ""
        Dim Plazo1 As String = ""
        Dim Ciudad As String = ""
        Dim Sector As String = ""
        Dim Dato1 As String = ""



        StrSql = "DELETE from [02Clientes]" & vbCrLf
        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)




        StrSql = "SELECT TblVinculados.IntIdVinculado as Vinculado" & vbCrLf
        StrSql += ",left(isnull(TblTerceros.StrNombre,''),30) as Nombre" & vbCrLf
        StrSql += ",isnull(TblTerceros.StrDireccion,'') as Direccion" & vbCrLf
        StrSql += ",isnull(TblTerceros.StrTelefono,'') as Telefono" & vbCrLf
        StrSql += ",TblTerceros.StrIdTercero as Identificacion" & vbCrLf
        StrSql += ",TblTerceros.StrVendedor as Vendedor" & vbCrLf
        StrSql += ",TblTerceros.StrBarrio as Barrio" & vbCrLf
        StrSql += ",TblTerceros.IntPlazo as Plazo" & vbCrLf
        StrSql += ",TblTerceros.StrCiudad as Ciudad" & vbCrLf
        StrSql += ",TblTerceros.StrSector as Sector" & vbCrLf
        StrSql += ",isnull(TblTerceros.StrDato1,'') as Dato1" & vbCrLf
        StrSql += "From TblVinculados " & vbCrLf
        StrSql += "INNER JOIN  TblTerceros on TblVinculados.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
        StrSql += "where TblTerceros.inttipotercero in (1,2,3)" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0


        StrSql = ""
        For J = 0 To Lector.Rows.Count - 1
            Try

                Vinculado = Lector.Rows(J)("Vinculado")
                Nombre = Lector.Rows(J)("Nombre")
                Direccion = Lector.Rows(J)("Direccion")
                Telefono = Lector.Rows(J)("Telefono")
                Identificacion = Lector.Rows(J)("Identificacion")
                Vendedor = Lector.Rows(J)("Vendedor")
                Barrio = Lector.Rows(J)("Barrio")
                Plazo1 = Lector.Rows(J)("Plazo")
                Ciudad = Lector.Rows(J)("Ciudad")
                Sector = Lector.Rows(J)("Sector")
                Dato1 = Lector.Rows(J)("Dato1")


                Vinculado = Microsoft.VisualBasic.Left(Vinculado, 10)
                Nombre = Microsoft.VisualBasic.Left(Nombre, 35)
                Direccion = Microsoft.VisualBasic.Left(Nombre, 30)
                Telefono = Microsoft.VisualBasic.Left(Telefono, 10)

                Identificacion = Microsoft.VisualBasic.Left(Identificacion, 15)
                Vendedor = Microsoft.VisualBasic.Left(Vendedor, 2)
                Barrio = Microsoft.VisualBasic.Left(Barrio, 25)
                Plazo1 = Microsoft.VisualBasic.Left(Plazo1, 25)
                Ciudad = Microsoft.VisualBasic.Left(Ciudad, 50)
                Sector = Microsoft.VisualBasic.Left(Sector, 4)
                Dato1 = Microsoft.VisualBasic.Left(Dato1, 35)




            Catch ex As Exception

            End Try

            StrSql += "Insert into [02Clientes] (CODIGO,RAZONSOCI,DIRECCION,TELEFONOS,NIT,VENDEDOR,BARRIO,Dias,MUNICIPIO,ZONA,REPRESENTA)" & vbCrLf
            StrSql += " Select '" & Vinculado & "'"
            StrSql += ",'" & Nombre & "'" & vbCrLf
            StrSql += ",'" & Direccion & "'" & vbCrLf
            StrSql += ",'" & Telefono & "'" & vbCrLf
            StrSql += ",'" & Identificacion & "'" & vbCrLf
            StrSql += ",'" & Vendedor & "'" & vbCrLf
            StrSql += ",'" & Barrio & "'" & vbCrLf
            StrSql += ",'" & Plazo1 & "'" & vbCrLf
            StrSql += ",'" & Ciudad & "'" & vbCrLf
            StrSql += ",'" & Sector & "'" & vbCrLf
            StrSql += ",'" & Dato1 & "'" & vbCrLf
            If Len(StrSql) > 1000 Then
                If Cl_Funciones.EjecutaInstruccionWap(StrSql, 1) <> "OK" Then
                    StrSql = StrSql
                End If
                StrSql = ""
            End If

        Next J


        Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)

    End Sub
    Private Sub EnviarTerceros()
        Dim StrSql As String

        Try

            Cl_Funciones.IniciarBarrarProgreso("Enviando Terceros", True, False)
            StrSql = "DELETE from [02Clientes]" & vbCrLf
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)

            StrSql = "SELECT left(TblVinculados.IntIdVinculado,10) as Codigo" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrNombre,''),35) as RazonSoci" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrDato1,''),35) as Representa" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrDireccion,''),30) as Direccion" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrTelefono,''),10) as Telefonos" & vbCrLf
            StrSql += ",left(TblTerceros.StrIdTercero,15) as Nit" & vbCrLf
            StrSql += ",left(TblTerceros.StrSector,4) as Zona" & vbCrLf
            StrSql += ",left(TblTerceros.StrVendedor,2) as Vendedor" & vbCrLf
            StrSql += ",left(TblTerceros.StrBarrio,25) as Barrio" & vbCrLf
            StrSql += ",left(TblTerceros.StrCiudad,50) as Municipio" & vbCrLf
            StrSql += ",left(cast(TblTerceros.IntPlazo as NVarchar),25) as Dias" & vbCrLf



            StrSql += "From TblVinculados " & vbCrLf
            StrSql += "INNER JOIN  TblTerceros on TblVinculados.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            StrSql += "where TblTerceros.inttipotercero in (1,2,3)" & vbCrLf

            Dim CmdLocal As New Cl_EjecutarSQL(1)
            Dim LectorLocal As New DataTable
            LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")










            StrSql = "SELECT  Codigo" & vbCrLf
            StrSql += ",RazonSoci" & vbCrLf
            StrSql += ",Representa" & vbCrLf
            StrSql += ",Direccion" & vbCrLf
            StrSql += ",Telefonos" & vbCrLf
            StrSql += ",Nit" & vbCrLf
            StrSql += ",Zona" & vbCrLf
            StrSql += ",Vendedor" & vbCrLf
            StrSql += ",Barrio" & vbCrLf
            StrSql += ",Municipio" & vbCrLf
            StrSql += ",Dias" & vbCrLf



            StrSql += "From [02Clientes] " & vbCrLf

            Dim CmdW As New Cl_EjecutarSQL(3)
            Dim LectorW As New DataTable
            LectorW = CmdW.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            Dim drRemoto As DataRow
            For Each drRemoto In LectorLocal.DataSet.Tables(0).Rows
                Try
                    LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)

                Catch ex As Exception

                End Try

            Next
            Dim Msg As String


            Msg = CmdW.ActualizarDatosDataSet2("TB1")
            If Msg <> "OK" Then
                Cl_FuncionesForms.MensajeCritico(Msg)
            End If

            Cl_Funciones.PararBarraProgreso()





        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub

    Private Sub EnviaTercerosMerge()
        Dim StrSql As String

        Try


            Cl_Funciones.IniciarBarrarProgreso("Enviando Terceros", True, False)
            'BorrarTerceros(False)
            StrSql = "DELETE from [02Clientes]" & vbCrLf
            'Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)




            StrSql = "SELECT left(TblVinculados.IntIdVinculado,10) as Codigo" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrNombre,''),35) as RazonSoci" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrDato1,''),35) as Representa" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrDireccion,''),30) as Direccion" & vbCrLf
            StrSql += ",left(isnull(TblTerceros.StrTelefono,''),10) as Telefonos" & vbCrLf
            StrSql += ",left(TblTerceros.StrIdTercero,15) as Nit" & vbCrLf
            StrSql += ",left(TblTerceros.StrSector,4) as Zona" & vbCrLf
            StrSql += ",left(TblTerceros.StrVendedor,2) as Vendedor" & vbCrLf
            StrSql += ",left(TblTerceros.StrBarrio,25) as Barrio" & vbCrLf
            'StrSql += ",left(TblTerceros.StrCiudad,50) as Municipio" & vbCrLf
            StrSql += ",left(cast(TblTerceros.IntPlazo as NVarchar),25) as Dias" & vbCrLf



            StrSql += "From TblVinculados " & vbCrLf
            StrSql += "INNER JOIN  TblTerceros on TblVinculados.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            StrSql += "where TblTerceros.inttipotercero in (1,2,3)" & vbCrLf
            'StrSql += "And TblTerceros.intMarcado = 1" & vbCrLf

            Dim CmdLocal As New Cl_EjecutarSQL(1)
            Dim LectorLocal As New DataTable
            LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Clave1(0) As DataColumn
            Clave1(0) = LectorLocal.Columns("Codigo")
            LectorLocal.PrimaryKey = Clave1









            StrSql = "SELECT  Codigo" & vbCrLf
            StrSql += ",RazonSoci" & vbCrLf
            StrSql += ",Representa" & vbCrLf
            StrSql += ",Direccion" & vbCrLf
            StrSql += ",Telefonos" & vbCrLf
            StrSql += ",Nit" & vbCrLf
            StrSql += ",Zona" & vbCrLf
            StrSql += ",Vendedor" & vbCrLf
            StrSql += ",Barrio" & vbCrLf
            'StrSql += ",Municipio" & vbCrLf
            StrSql += ",Dias" & vbCrLf



            StrSql += "From [02Clientes] " & vbCrLf

            Dim CmdW As New Cl_EjecutarSQL(3)
            Dim LectorW As New DataTable
            LectorW = CmdW.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Clave2(0) As DataColumn
            Clave2(0) = LectorW.Columns("Codigo")
            LectorW.PrimaryKey = Clave2


            ' LectorW.Merge(LectorLocal, False, MissingSchemaAction.AddWithKey)
            'If LectorW.DataSet.Tables(0).Rows(0).RowState = DataRowState.Unchanged Then
            'LectorW.DataSet.Tables(0).Rows(0).SetAdded()
            ''LectorW.DataSet.Tables(0).Rows(0).SetModified()
            'End If




            'LectorW.DataSet.RemotingFormat = SerializationFormat.Binary
            'LectorW.RemotingFormat = SerializationFormat.Binary


            'CmdW.ActualizarDatosDataSet2("TB1")








            'For Each drRemoto In LectorLocal.DataSet.Tables(0).Rows
            '    Try

            '        vAL1 = LectorLocal.DataSet.Tables(0).Rows(0).Item(0)
            '        fILA = LectorW.Rows.Find(vAL1)
            '        If fILA Is Nothing Then
            '            LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
            '        Else
            '            'LectorW.DataSet.Tables(0).Rows(0).Item(1) = "DSD"
            '            LectorW.Rows(0)("RazonSoci") = "FCV"

            '        End If





            '    Catch ex As Exception

            '    End Try

            'Next

            Dim J As Integer

            Dim vAL1 As String
            Dim fILA As DataRow

            Dim drRemoto As DataRow
            Dim Col As Integer

            J = 0


            For J = 0 To LectorLocal.Rows.Count - 1
                'Vendedor = Lector.Rows(J)("Vendedor")
                Try

                    Dim POS As Integer
                    Dim Campo As String

                    vAL1 = LectorLocal.DataSet.Tables(0).Rows(J).Item(0)
                    fILA = LectorW.Rows.Find(vAL1)




                    If fILA Is Nothing Then
                        drRemoto = LectorLocal.Rows(J)
                        LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
                    Else
                        'LectorW.DataSet.Tables(0).Rows(0).Item(1) = "DSD"
                        POS = LectorW.Rows.IndexOf(fILA)
                        For Col = 1 To LectorLocal.Columns.Count - 1
                            Campo = LectorW.Columns(Col).ColumnName
                            If LectorW.Rows(POS)(Campo) <> LectorLocal.Rows(J)(Col) Then
                                LectorW.Rows(POS)(Campo) = LectorLocal.Rows(J)(Col)
                            End If
                        Next


                    End If
                Catch ex As Exception

                End Try

            Next J

            Dim Msg As String
            Dim Actual As DataTable
            Actual = LectorW.GetChanges
            'MessageBox.Show(Actual.Rows.Count)
            Msg = CmdW.ActualizarDatosDataSet2("TB1")
            If Msg <> "OK" Then
                Cl_FuncionesForms.MensajeCritico(Msg)
            End If


            'DesactivaTerceros(False)
            Cl_Funciones.PararBarraProgreso()





        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub EnviaMaestroSupi(ByVal PTabla As String)
        Dim StrSql As String

        Try

            If ChkEliminarExistentes.Checked = True Then
                Select Case PTabla
                    Case "Lineas"
                        StrSql = "DELETE from [02Lineas]" & vbCrLf
                    Case "Productos"
                        StrSql = "DELETE from [Referencias02]" & vbCrLf
                    Case "Clientes"
                        StrSql = "DELETE from [02Clientes]" & vbCrLf
                    Case "Vendedores1"
                        StrSql = "DELETE from [02Ips]" & vbCrLf
                    Case "Vendedores2"
                        StrSql = "DELETE from [02Vendedores]" & vbCrLf
                    Case "Vendedores1"
                        StrSql = "DELETE from [02Ips]" & vbCrLf
                    Case "Cartera"
                        StrSql = "DELETE from [02Cartera]" & vbCrLf

                    Case Else
                        StrSql = ""
                End Select
                If Len(StrSql) > 0 Then

                    Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)
                End If


            End If

            Select Case PTabla
                Case "Productos"
                    'Dim Proceso As New CL_FuncionesAdmin
                    'Proceso.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 1, 1, 1, 0, Date.Now.Date, "0", 0, 0, )

            End Select

            Cl_Funciones.IniciarBarrarProgreso("Enviando " & PTabla, True, False)
            StrSql = SqlTablaLocal0(PTabla)
            If StrSql = "" Then
                Cl_Funciones.PararBarraProgreso()
                Exit Sub

            End If

            Dim CmdLocal As New Cl_EjecutarSQL(1)
            Dim LectorLocal As New DataTable
            LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Clave1(0) As DataColumn
            Clave1(0) = LectorLocal.Columns("Codigo")
            LectorLocal.PrimaryKey = Clave1








            StrSql = SqlTablaRemota0(PTabla)
            If StrSql = "" Then
                Cl_Funciones.PararBarraProgreso()
                Exit Sub

            End If

            Dim CmdRemota As New Cl_EjecutarSQL(3)
            Dim LectorRemota As New DataTable
            LectorRemota = CmdRemota.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Clave2(0) As DataColumn
            Clave2(0) = LectorRemota.Columns("Codigo")
            LectorRemota.PrimaryKey = Clave2
            Dim J As Integer
            Dim Clave As String
            Dim FILA As DataRow
            Dim drRemoto As DataRow
            Dim Col As Integer
            J = 0
            For J = 0 To LectorLocal.Rows.Count - 1
                Try

                    Dim POS As Integer
                    Dim Campo As String

                    Clave = LectorLocal.DataSet.Tables(0).Rows(J).Item(0)
                    FILA = LectorRemota.Rows.Find(Clave)
                    If FILA Is Nothing Then
                        drRemoto = LectorLocal.Rows(J)
                        LectorRemota.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)
                    Else
                        POS = LectorRemota.Rows.IndexOf(FILA)
                        For Col = 1 To LectorLocal.Columns.Count - 1
                            Campo = LectorRemota.Columns(Col).ColumnName
                            If Campo = "Cantidad" Then
                                Campo = Campo

                            End If
                            Try
                                If LectorRemota.Rows(POS)(Campo) <> LectorLocal.Rows(J)(Col) Then
                                    LectorRemota.Rows(POS)(Campo) = LectorLocal.Rows(J)(Col)
                                End If
                            Catch ex As Exception
                                LectorRemota.Rows(POS)(Campo) = LectorLocal.Rows(J)(Col)

                            End Try

                        Next


                    End If
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try

            Next J

            Dim Msg As String
            Dim Actual As DataTable
            Try
                Actual = LectorRemota.GetChanges
                If Actual Is Nothing Then

                Else
                    Cl_VariablesGlobales.BarraProgresoMensaje2 = "Actualizando " & Actual.Rows.Count & " Registros"
                End If

            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try


            Msg = CmdRemota.ActualizarDatosDataSet2("TB1")

            If Msg <> "OK" Then
                Cl_FuncionesForms.MensajeCritico(Msg)
            End If
            CmdRemota.CerrarConexionSQL()
            CmdRemota = Nothing
            Cl_Funciones.PararBarraProgreso()





        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub
    Private Sub XEnviaMaestro1(ByVal PTabla As String)
        Dim Codigo As String
        Dim StrSql As String
        Dim Archivo As String = "a.csv"
        Dim VPlano As New StreamWriter(Archivo, True, System.Text.Encoding.Default)

        Try




            Cl_Funciones.IniciarBarrarProgreso("Enviando " & PTabla, True, False)
            StrSql = SqlTablaLocal0(PTabla)

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim j As Integer
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")







            j = 0
            For j = 0 To Lector.Rows.Count - 1
                Try




                    Codigo = Lector.Rows(j)("Codigo")

                    Dim Linea As String
                    Dim MiRegistro As DatosPlanoWap
                    MiRegistro = New DatosPlanoWap(1)
                    With MiRegistro
                        .Codigo.Valor = Codigo
                        '.Espacio1.Valor = ""
                        Linea = ""
                        Linea += FormateaCampo(.Codigo)
                        'Linea += FormateaCampo(.Espacio1)
                        VPlano.WriteLine(Linea)
                        VPlano.Flush()
                    End With

                Catch ex As Exception

                End Try
            Next j




            Cl_Funciones.PararBarraProgreso()





        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Public Sub EnviaMaestro1(ByVal PTabla As String)
        Dim Strsql As String
        Dim Linea As String
        Dim Archivo As String = Cl_VariablesGlobales.RutaTempo & "\" & PTabla & ".csv"
        Dim Plano As New StreamWriter(Archivo, False, System.Text.Encoding.Default)

        Dim MiRegistro As DatosPlanoWap
        Dim Separador As String = ","
        Separador = Global.Microsoft.VisualBasic.ChrW(9)
        Separador = "\t"
        Separador = ","
        'TxtPwdM1.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Try


            MiRegistro = New DatosPlanoWap("osd")
            Strsql = SqlTablaLocal(PTabla)

            Dim Cmd As Cl_EjecutarSQL
            Dim Lector As DataTable
            Dim J As Integer
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSql(Strsql)
            J = 0
            'Cl_Funciones.IniciarBarrarProgreso(" ... Generando Plano Contable ... ", True)
            For J = 0 To Lector.Rows.Count - 1
                With MiRegistro
                    Try
                        Linea = ""
                        For i = 0 To Lector.Columns.Count - 1
                            If Len(Linea) > 0 Then
                                Linea += Separador & Lector.Rows(J)(i)
                            Else
                                Linea += Lector.Rows(J)(i)
                            End If
                        Next i
                        Plano.WriteLine(Linea)
                        Plano.Flush()
                        Cl_VariablesGlobales.BarraProgresoMensaje2 = J & " Registros"
                    Catch ex As Exception
                    End Try
                End With


            Next J
            Plano.Close()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try






    End Sub


    Private Sub EnviaCartera0(ByVal PTabla As String, ByVal PbolCartera As Boolean)
        Dim StrSql As String

        Try


            If PbolCartera Then
                Cl_Funciones.IniciarBarrarProgreso("Enviando" & PTabla, True, False)
            Else
                Cl_Funciones.IniciarBarrarProgreso("Enviando Datos", True, False)
            End If



            StrSql = "DELETE from [02Cartera]" & vbCrLf
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)

            StrSql = SqlTablaLocal0(PTabla)

            Dim CmdLocal As New Cl_EjecutarSQL(1)
            Dim LectorLocal As New DataTable
            LectorLocal = CmdLocal.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Clave1(0) As DataColumn
            Clave1(0) = LectorLocal.Columns("Codigo")
            'LectorLocal.PrimaryKey = Clave1








            StrSql = SqlTablaRemota0(PTabla)

            Dim CmdW As New Cl_EjecutarSQL(3)
            Dim LectorW As New DataTable
            LectorW = CmdW.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            Dim Clave2(0) As DataColumn
            Clave2(0) = LectorW.Columns("Codigo")
            'LectorW.PrimaryKey = Clave2
            Dim J As Integer
            Dim drRemoto As DataRow
            J = 0
            For J = 0 To LectorLocal.Rows.Count - 1
                Try
                    drRemoto = LectorLocal.Rows(J)
                    LectorW.DataSet.Tables(0).Rows.Add(drRemoto.ItemArray)

                Catch ex As Exception

                End Try

            Next J

            Dim Msg As String
            Dim Actual As DataTable
            Try
                Actual = LectorW.GetChanges
                'MessageBox.Show(Actual.Rows.Count)
            Catch ex As Exception

            End Try


            Msg = CmdW.ActualizarDatosDataSet2("TB1")
            If Msg <> "OK" Then
                Cl_FuncionesForms.MensajeCritico(Msg)
            End If
            Cl_Funciones.PararBarraProgreso()





        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Sub
    Private Sub EnviarEntregasEnc0(ByVal PTransaccion As String, ByVal PdocI As Long, ByVal Pdocf As Long)
        Dim StrSql As String

        Dim Documento As Long
        Dim Tercero As String = ""
        Dim Fecha As Date
        Dim SubTotal As Double
        Dim Iva As Double
        Dim Total As Double
        StrSql = "SELECT IntTransaccion as Transaccion" & vbCrLf
        StrSql += ",IntDocumento as Documento" & vbCrLf
        StrSql += ",left(StrTercero,6) as Tercero" & vbCrLf
        StrSql += ",DatFecha as Fecha" & vbCrLf
        StrSql += ",IntSubtotal as SubTotal" & vbCrLf
        StrSql += ",IntIva as Iva" & vbCrLf
        StrSql += ",IntTotal as Total" & vbCrLf
        StrSql += "From TblDocumentos " & vbCrLf
        StrSql += "where intTransaccion = '" & PTransaccion & "'"
        StrSql += "And intDocumento >= " & PdocI
        StrSql += "And intDocumento <= " & Pdocf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0


        StrSql = ""
        For J = 0 To Lector.Rows.Count - 1
            Try


                Documento = Lector.Rows(J)("Documento")
                Tercero = Lector.Rows(J)("Tercero")
                Fecha = Lector.Rows(J)("Fecha")
                SubTotal = Lector.Rows(J)("Subtotal")
                Iva = Lector.Rows(J)("Iva")
                Total = Lector.Rows(J)("Total")



            Catch ex As Exception

            End Try

            StrSql = "Insert into [02EntregaEncabezado] (CODIGO,NumeroDoc,FechaTrans,TipoTrans,Costo,Iva,MontoFact,NroFactura)" & vbCrLf

            StrSql += " Select '" & Tercero & "'"
            StrSql += "," & Documento & vbCrLf
            StrSql += ",'" & Fecha & "'" & vbCrLf
            StrSql += ",'F'" & vbCrLf
            StrSql += "," & SubTotal & vbCrLf
            StrSql += "," & Iva & vbCrLf
            StrSql += "," & Total & vbCrLf
            StrSql += "," & Documento & vbCrLf
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)
        Next J
    End Sub
    Private Sub EnviarEntregasDet0(ByVal PTransaccion As String, ByVal PdocI As Long, ByVal Pdocf As Long)
        Dim StrSql As String

        Dim Documento As Long
        Dim Producto As String = ""
        Dim Fecha As Date
        Dim Cantidad As Double
        Dim Descuento As Double
        Dim Iva As Double
        Dim Total As Double

        StrSql = "SELECT TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
        StrSql += ",TblDocumentos.IntDocumento as Documento" & vbCrLf
        StrSql += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
        StrSql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
        StrSql += ",TblDetalleDocumentos.IntCantidad as Cantidad" & vbCrLf
        StrSql += ",TblDetalleDocumentos.IntValorDescuento as Descuento" & vbCrLf
        StrSql += ",IntValorIva as Iva" & vbCrLf
        StrSql += ",IntValorTotal as Total" & vbCrLf
        StrSql += "From TblDocumentos " & vbCrLf
        StrSql += "INNER JOIN  TblDetalleDocumentos " & vbCrLf
        StrSql += "on  (TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa " & vbCrLf
        StrSql += "And  TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
        StrSql += "And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento )" & vbCrLf


        StrSql += "where TblDocumentos.intTransaccion = '" & PTransaccion & "'"
        StrSql += "And TblDocumentos.intDocumento >= " & PdocI
        StrSql += "And TblDocumentos.intDocumento <= " & Pdocf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0


        StrSql = ""
        For J = 0 To Lector.Rows.Count - 1
            Try


                Documento = Lector.Rows(J)("Documento")
                Fecha = Lector.Rows(J)("Fecha")
                Producto = Lector.Rows(J)("Producto")

                Cantidad = Lector.Rows(J)("Cantidad")
                Descuento = Lector.Rows(J)("Descuento")
                Iva = Lector.Rows(J)("Iva")
                Total = Lector.Rows(J)("Total")



            Catch ex As Exception

            End Try

            StrSql = "Insert into [02EntregaDetalle] (NumDoc,Fecha,CodigoRef,Precio,TarifaIva,DescuentoRenglon,cantidad,NumeroFactura)" & vbCrLf

            StrSql += " Select " & vbCrLf
            StrSql += "" & Documento & vbCrLf
            StrSql += ",'" & Fecha & "'" & vbCrLf
            StrSql += ",'" & Producto & "'" & vbCrLf
            StrSql += "," & Total & vbCrLf
            StrSql += "," & Iva & vbCrLf
            StrSql += "," & Descuento & vbCrLf
            StrSql += "," & Cantidad & vbCrLf

            StrSql += "," & Documento & vbCrLf
            Cl_Funciones.EjecutaInstruccionWap(StrSql, 1)
        Next J
    End Sub
    'Private Sub DtsProductosN(ByVal PbytNuevos As Byte)

    '    Dim lobjdatos As ClsDatos
    '    Dim LarrRegistro()
    '    Dim Strsql As String
    '    Dim PstrProducto As String
    '    Dim PStrDescripcion As String
    '    Dim PintPrecio As Double
    '    Dim PintCosto As Double
    '    Dim PintCantidad As Double
    '    Dim PintIva As Double
    '    Dim PintPrecio2 As Double
    '    Dim PintPrecio3 As Double
    '    Dim PintPrecio4 As Double
    '    Dim PstrLinea As String
    '    Dim PstrAuxiliar As String
    '    Dim PStrGrupo As String


    '    GStrConexionWap = ConeccionWap
    '    If lobjadoconexionWap.objADOConexion.State = 1 Then
    '        lobjadoconexionWap.Desconectar()
    '    End If
    '    If (lobjadoconexionWap.Conectar(GStrConexionWap, 30) = 0) Then
    '    Else
    '        MensajeCritico(lobjadoconexionWap.strError)
    '        Exit Sub
    '    End If
    '    If PbytNuevos = 0 Then
    '        Strsql = "Delete From Referencias02"
    '        Call EjecutaInstruccionWap(Strsql, 1)
    '    End If

    '    Strsql = "SELECT StrIdProducto,StrDescripcion,IntPrecio1,IntUltimoCosto,IntCantidad,IntIva,IntPrecio2,IntPrecio3,IntPrecio4,IntLinea,StrAuxiliar,IntGrupo "
    '    Strsql = Strsql & " From TblProductos "
    '    If PbytNuevos = 1 Then
    '        Strsql = Strsql & " Where IntMarcado = 1 "
    '    End If
    '    lobjdatos = New ClsDatos
    '    If (lobjdatos.AbrirQ(Strsql, lobjadoconexion, 1) = "0") Then
    '    End If
    '    Do Until lobjdatos.EOF
    '        lobjdatos.LeerRegistro(LarrRegistro)
    '        PstrProducto = LarrRegistro(1)
    '        PStrDescripcion = Left(LarrRegistro(2), 35)
    '        PintPrecio = LarrRegistro(3)
    '        PintCosto = LarrRegistro(4)
    '        PintCantidad = LarrRegistro(5)
    '        PintIva = LarrRegistro(6)
    '        PintPrecio2 = LarrRegistro(7)
    '        PintPrecio3 = LarrRegistro(8)
    '        PintPrecio4 = LarrRegistro(9)
    '        PstrLinea = LarrRegistro(10)
    '        PstrAuxiliar = LarrRegistro(11)
    '        PStrGrupo = LarrRegistro(12)
    '        Strsql = "Insert into Referencias02 (Codigo,Descripcio,Precio1,Costo,Existencia,Iva,Precioa,Preciob,PrecioC,CodLinea,CodBarras,Codlinea2)"
    '        Strsql = Strsql & " Select '" & PstrProducto & "'"
    '        Strsql = Strsql & ",'" & PStrDescripcion & "'"
    '        Strsql = Strsql & "," & PintPrecio
    '        Strsql = Strsql & "," & PintCosto
    '        Strsql = Strsql & "," & PintCantidad
    '        Strsql = Strsql & "," & PintIva
    '        Strsql = Strsql & "," & PintPrecio2
    '        Strsql = Strsql & "," & PintPrecio3
    '        Strsql = Strsql & "," & PintPrecio4
    '        Strsql = Strsql & ",'" & PstrLinea & "'"
    '        Strsql = Strsql & ",'" & PstrAuxiliar & "'"
    '        Strsql = Strsql & ",'" & PStrGrupo & "'"
    '        If EjecutaInstruccionWap(Strsql, 0) <> "0" Then


    '            Strsql = "update Referencias02"
    '            Strsql = Strsql & " Set Descripcio = '" & PStrDescripcion & "'"
    '            Strsql = Strsql & ",Precio1 = " & PintPrecio
    '            Strsql = Strsql & ",Costo = " & PintCosto
    '            Strsql = Strsql & ",Existencia = " & PintCantidad
    '            Strsql = Strsql & ",Iva = " & PintIva
    '            Strsql = Strsql & ",PrecioA = " & PintPrecio2
    '            Strsql = Strsql & ",PrecioB = " & PintPrecio3
    '            Strsql = Strsql & ",PrecioC = " & PintPrecio4
    '            Strsql = Strsql & ",CodLinea = '" & PstrLinea & "'"
    '            Strsql = Strsql & ",CodBarras = '" & PstrAuxiliar & "'"
    '            Strsql = Strsql & ",Codlinea2 = '" & PStrGrupo & "'"
    '            Strsql = Strsql & " Where Codigo = '" & PstrProducto & "'"
    '            Call EjecutaInstruccionWap(Strsql, 1)
    '        End If
    '        lobjdatos.Siguiente()

    '    Loop
    '    lobjdatos.Cerrar()
    '    lobjdatos = Nothing
    'End Sub

    'Private Sub DtsClientesN(ByVal PbytNuevos As Byte)

    '    Dim lobjdatos As ClsDatos
    '    Dim LarrRegistro()
    '    Dim Strsql As String
    '    Dim PStrIdTercero As String
    '    Dim PstrNombre As String
    '    Dim PIntIdentificacion As String
    '    Dim Pstrdireccion As String
    '    Dim PStrTelefono As String
    '    Dim PIntPlazo As String
    '    Dim PstrVendedor As String
    '    Dim PstrCiudad As String
    '    Dim PStrBarrio As String

    '    GStrConexionWap = ConeccionWap
    '    If lobjadoconexionWap.objADOConexion.State = 1 Then
    '        lobjadoconexionWap.Desconectar()
    '    End If
    '    If (lobjadoconexionWap.Conectar(GStrConexionWap, 30) = 0) Then
    '    Else
    '        MensajeCritico(lobjadoconexionWap.strError)
    '        Exit Sub
    '    End If
    '    If PbytNuevos = 0 Then
    '        Strsql = "Delete From [02clientes]"
    '        Call EjecutaInstruccionWap(Strsql, 1)
    '    End If

    '    Strsql = "SELECT StrIdTercero,StrNombre,IntIdentificacion,StrDireccion,StrTelefono,IntPlazo,StrVendedor,StrCiudad,StrBarrio "
    '    Strsql = Strsql & " From TblTerceros "
    '    If PbytNuevos = 1 Then
    '        Strsql = Strsql & " Where IntMarcado = 1 "
    '    End If
    '    lobjdatos = New ClsDatos
    '    If (lobjdatos.AbrirQ(Strsql, lobjadoconexion, 1) = "0") Then
    '    End If
    '    Do Until lobjdatos.EOF
    '        lobjdatos.LeerRegistro(LarrRegistro)
    '        PStrIdTercero = LarrRegistro(1)
    '        PstrNombre = Left(LarrRegistro(2), 35)
    '        PIntIdentificacion = LarrRegistro(3)
    '        Pstrdireccion = Left(LarrRegistro(4), 30)
    '        PStrTelefono = Left(LarrRegistro(5), 8)
    '        PIntPlazo = LarrRegistro(6)
    '        PstrVendedor = Left(LarrRegistro(7), 2)
    '        PstrCiudad = LarrRegistro(8)
    '        PStrBarrio = LarrRegistro(9)

    '        Strsql = "Insert into [02clientes] (Codigo,RazonSoci,Nit,Direccion,Telefonos,Dias,Vendedor,Municipio,Barrio)"
    '        Strsql = Strsql & " Select '" & PStrIdTercero & "'"
    '        Strsql = Strsql & ",'" & PstrNombre & "'"
    '        Strsql = Strsql & ",'" & PIntIdentificacion & "'"
    '        Strsql = Strsql & ",'" & Pstrdireccion & "'"
    '        Strsql = Strsql & ",'" & PStrTelefono & "'"
    '        Strsql = Strsql & ",'" & PIntPlazo & "'"
    '        Strsql = Strsql & ",'" & PstrVendedor & "'"
    '        Strsql = Strsql & ",'" & PstrCiudad & "'"
    '        Strsql = Strsql & ",'" & PStrBarrio & "'"
    '        If EjecutaInstruccionWap(Strsql, 0) <> "0" Then


    '            Strsql = "update [02clientes]"
    '            Strsql = Strsql & " Set RazonSoci = '" & PstrNombre & "'"
    '            Strsql = Strsql & ",Nit = '" & PIntIdentificacion & "'"
    '            Strsql = Strsql & ",Direccion = '" & Pstrdireccion & "'"
    '            Strsql = Strsql & ",Telefonos = '" & PStrTelefono & "'"
    '            Strsql = Strsql & ",Dias = '" & PIntPlazo & "'"
    '            Strsql = Strsql & ",Vendedor = '" & PstrVendedor & "'"
    '            Strsql = Strsql & ",Municipio = '" & PstrCiudad & "'"
    '            Strsql = Strsql & ",Barrio = '" & PStrBarrio & "'"
    '            Strsql = Strsql & " Where Codigo = '" & PStrIdTercero & "'"
    '            Call EjecutaInstruccionWap(Strsql, 1)
    '        End If
    '        lobjdatos.Siguiente()

    '    Loop
    '    lobjdatos.Cerrar()
    '    Strsql = "UPDATE [02CLIENTES] SET LISTAPRECIOS=1"
    '    Call EjecutaInstruccionWap(Strsql, 1)
    '    Strsql = "UPDATE [02CLIENTES] SET FP='CREDITO' WHERE DIAS>0"
    '    Call EjecutaInstruccionWap(Strsql, 1)
    '    Strsql = "UPDATE [02CLIENTES] SET FP='CONTADO' WHERE DIAS=0"
    '    Call EjecutaInstruccionWap(Strsql, 1)


    '    If PbytNuevos = 1 Then
    '        Strsql = " update TblTerceros "
    '        Strsql = Strsql & " Set IntMarcado = 0"
    '        Strsql = Strsql & " Where IntMarcado = 1 "
    '        Call EjecutaLaInstruccion(Strsql, 1)
    '    End If


    '    lobjdatos = Nothing
    'End Sub


    Private Sub CmdEnviar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEnviar.Click
        EnviarDatos()
    End Sub
    Private Sub EnviarDatos()
        Try

            If ChkVendedores.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Vendedores")
                    Case 2
                        EnviaMaestroSupi("Vendedores1")
                        EnviaMaestroSupi("Vendedores2")

                End Select
            End If
            If ChkClientes.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Terceros")
                    Case 2
                        If Cl_FuncionesBD.ValidaVinculados1 Then
                            EnviaMaestroSupi("Terceros")
                        End If


                End Select

            End If


            If ChkLineas.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Lineas")
                    Case 2
                        EnviaMaestroSupi("Lineas")

                End Select
            End If

            If ChkProductos.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Saldos")
                    Case 2
                        EnviaMaestroSupi("Productos")
                        Cl_Funciones.EjecutaInstruccionWap("Exec SP_INVENTARIO", 1)


                End Select

            End If

            If ChkZonas.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Zonas")
                    Case 2
                        EnviaMaestroSupi("Zonas")
                End Select
            End If


            If ChkVentas.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Ventas")
                    Case 2
                        EnviaMaestroSupi("Ventas")
                End Select
            End If
            If ChkCartera.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Cartera")
                    Case 2
                        EnviaMaestroSupi("Cartera")


                End Select
            End If
            If ChkInventario.Checked Then
                Select Case Formato
                    Case 0, 1
                        EnviaMaestro1("Inventario")

                    Case 2
                        EnviaMaestroSupi("Inventario")

                End Select
            End If
            If ChkHistorico.Checked Then
                Select Case Formato
                    Case 0, 1
                        'EnviaMaestro1("Cartera")
                    Case 2
                        EnviaMaestroSupi("Cartera")
                End Select
            End If
            Select Case Formato

                Case 0, 1
                    'EnviarEntregasEnc1(TblTransaccionEnv.TxtClave.Text, SpnDocI.EditValue, SpnDocF.EditValue)
                    'EnviarEntregasDet1(TblTransaccionEnv.TxtClave.Text, SpnDocI.EditValue, SpnDocF.EditValue)
                Case 2
                    'EnviarEntregasEnc0(TblTransaccionEnv.TxtClave.Text, SpnDocI.EditValue, SpnDocF.EditValue)
                    'EnviarEntregasDet0(TblTransaccionEnv.TxtClave.Text, SpnDocI.EditValue, SpnDocF.EditValue)

            End Select
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico("Proceso No Finalizado")
        End Try
    End Sub



    Private Sub DatFecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatFechaEnv.EditValueChanged
        SpnDocI.EditValue = Cl_FuncionesBD.GetDocumentoDocI(TblTransaccionEnv.TxtClave.Text, DatFechaEnv.EditValue)
        SpnDocF.EditValue = Cl_FuncionesBD.GetDocumentoDocF(TblTransaccionEnv.TxtClave.Text, DatFechaEnv.EditValue)
        'MsgBox(Cl_FuncionesBD.GetDocumentoDocI(TblTransaccionEnv.TxtClave.Text, DatFechaEnv.EditValue))
        'MsgBox(Cl_FuncionesBD.GetDocumentoDocF(TblTransaccionEnv.TxtClave.Text, DatFechaEnv.EditValue))

    End Sub

    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta.Click
        Consulta()
    End Sub
    Private Sub Consulta()
        Dim Strsql As String
        LstDato.Items.Clear()
        LblRegistros1.Text = ""
        LblRegistros1.Refresh()



        Strsql = "select cast(left(FechaTrans,11) as datetime)  as fecha" & vbCrLf
        Strsql += ",Usuario as Usuario" & vbCrLf
        Strsql += ",count(MontoFact) as Cantidad" & vbCrLf
        Strsql += ",Sum(MontoFact) as Valor" & vbCrLf
        Strsql += "from [02Encabezado]" & vbCrLf
        Strsql += "Where Sincronizado = 0" & vbCrLf
        'Strsql += "Where NumeroDoc = 2305391 " & vbCrLf
        Strsql += "Group By cast(left(FechaTrans,11) as datetime)  ,Usuario" & vbCrLf
        Strsql += "Order By cast(left(FechaTrans,11) as datetime)   ,Usuario " & vbCrLf





        Dim Cmd As New Cl_EjecutarSQL(3)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

        Dim J As Integer
        J = 0
        Dim Fecha As Date
        Dim Usuario As String
        Dim Cantidad As Double
        Dim Valor As Double
        Dim a As Integer


        For J = 0 To Lector.Rows.Count - 1
            Fecha = Lector.Rows(J)("Fecha")
            Usuario = Lector.Rows(J)("Usuario")
            Cantidad = Lector.Rows(J)("Cantidad")
            Valor = Lector.Rows(J)("Valor")
            Item = LstDato.Items.Add(Fecha)
            If Item.SubItems.Count > 1 Then
                Item.SubItems(1).Text = Usuario
            Else
                Item.SubItems.Insert(1, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Usuario))
            End If
            If Item.SubItems.Count > 2 Then
                Item.SubItems(1).Text = Cantidad
            Else
                Item.SubItems.Insert(2, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Format(Cantidad, "#,###")))
            End If
            If Item.SubItems.Count > 3 Then
                Item.SubItems(1).Text = Valor
            Else
                Item.SubItems.Insert(3, New System.Windows.Forms.ListViewItem.ListViewSubItem(Nothing, Format(Valor, "#,###")))
            End If

            'LstDato.Items(LstDato.Items.Count - 1).Selected = True
            'LstDato.Items(LstDato.Items.Count - 1).Focused = True
            'LstDato.FocusedItem.EnsureVisible()


            LblRegistros1.Visible = True

            a = a + 1
            LblRegistros1.Text = a & " Items"
            LblRegistros1.Refresh()




        Next J



    End Sub

    Private Sub CmdRecibir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRecibir.Click

        Select Case Formato

            Case 0
                Imp()
            Case 1
                ImpAnyWErp()
            Case 2
                ImpSupi(True)

        End Select

        GetDatosWap()

    End Sub
    Private Sub ImpSupi(ByVal PactualizaFecha As Boolean)
        Dim Strsql As String
        Dim PdatFecha As Date
        Dim PstrVendedor As String
        Dim Msg As String
        LstDato.Focus()



        If Cl_FuncionesBD.GetTablaRegistros("TblWap", False) > 0 Then
            Msg = "Existen Documentos Pendientes, Deben ser Procesados"
            Cl_FuncionesForms.MensajeCritico(Msg)
            Exit Sub
        End If




        For j = 0 To LstDato.Items.Count - 1
            Try
                LstDato.Items(j).Checked = False
                LstDato.Refresh()
            Catch ex As Exception

            End Try

            'LstDatos.Items(j).Bold = False
        Next j

        For j = 0 To LstDato.Items.Count - 1
            If LstDato.Items(j).Selected = True Then
                PdatFecha = LstDato.Items(j).Text
                PstrVendedor = LstDato.Items(j).SubItems(1).Text

                If BajarDatosWap(PdatFecha, PstrVendedor) = True Then
                    If PactualizaFecha Then
                        Call ActualizaFecha(PdatFecha, PstrVendedor)
                    End If
                    LstDato.Items(j).Checked = True
                Else
                    BorrarDatos(PdatFecha, PstrVendedor)

                End If
                LstDato.Refresh()
                'LstDato.Items(j).Selected = True
                'LstDato.Items(j).Focused = True
                'LstDato.FocusedItem.EnsureVisible()

            End If

        Next j



        Strsql = " Update TblWap" & vbCrLf
        Strsql += "Set StrProducto = tblproductos.strcodalterno" & vbCrLf
        Strsql += ",IntCambio = 1" & vbCrLf
        Strsql += "from TblWap" & vbCrLf
        Strsql += "inner join tblproductos on TblWap.StrProducto = tblproductos.stridproducto" & vbCrLf
        Strsql += "Where Len(tblproductos.strcodalterno) > 0" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Strsql = "select Count(*)" & vbCrLf
        Strsql += "From (select StrDocumento from tblwap" & vbCrLf
        Strsql += "Group by StrDocumento) t" & vbCrLf

        Msg = "Documentos : " & Cl_FuncionesBD.GetSql(Strsql) & vbCrLf
        Msg += "Registros : " & Cl_FuncionesBD.GetTablaRegistros("TblWap", False) & vbCrLf

        Cl_FuncionesForms.MensajeSatisfactorio(Msg)
    End Sub




    Private Sub ActualizaFecha(ByVal PdatFecha As Date, ByVal PstrVendedor As String)
        Dim Strsql As String
        Strsql = "Update [02Encabezado]"
        Strsql = Strsql & " Set Sincronizado = 1"
        Strsql = Strsql & " Where [02Encabezado].Sincronizado = 0"
        Strsql = Strsql & " And cast(left(FechaTrans,11) as datetime)  ='" & PdatFecha & "'"
        Strsql = Strsql & " And usuario ='" & PstrVendedor & "'"
        Cl_Funciones.EjecutaInstruccionWap(Strsql, 1)




    End Sub
    Private Function BajarDatosWap(ByVal PFecha As Date, ByVal PVendedor As String) As Boolean
        Try
            Dim Bajar As Boolean

            Bajar = True

            If BajarDatosSupi(PFecha, PVendedor) = True Then
                Bajar = True
            Else
                Bajar = False
            End If
            Return Bajar





        Catch ex As Exception
            Return False

        End Try

    End Function
    Private Function BajarDatosSupi(ByVal PFecha As Date, ByVal PVendedor As String) As Boolean
        Dim StrSql As String
        Dim StrTercero As String = ""
        Dim StrDocumento As String = ""
        Dim DatFecha As Date
        Dim IntDescuentoPie As Double
        Dim StrVendedor As String = ""
        Dim StrObservaciones As String = ""
        Dim StrProducto As String = ""
        Dim IntCantidad As Double
        Dim IntPrecio As Double
        Dim IntDescuento As Double
        StrSql = "SELECT [02Encabezado].Codigo as Tercero" & vbCrLf
        StrSql += ",[02Encabezado].NumeroDoc as Documento" & vbCrLf
        StrSql += ",cast(left([02Encabezado].FechaTrans,11) as DateTime ) as Fecha" & vbCrLf
        StrSql += ",Isnull([02Encabezado].Desc2,0) as DescuentoPie" & vbCrLf
        StrSql += ",Isnull([02Encabezado].Usuario,0) as Vendedor" & vbCrLf
        StrSql += ",isnull([02Encabezado].observacion,'') as Observaciones" & vbCrLf
        StrSql += ",[02Detalle].CodigoRef as Producto" & vbCrLf
        StrSql += ",isnull([02Detalle].Cantidad,0) as Cantidad" & vbCrLf
        StrSql += ",isnull([02Detalle].Precio,0) as Precio" & vbCrLf
        StrSql += ",isnull([02Detalle].DescuentoRenglon,0) as Descuento" & vbCrLf






        StrSql += "FROM [02Detalle]" & vbCrLf
        StrSql += "INNER JOIN [02Encabezado] On [02Detalle].NumDoc = [02Encabezado].NumeroDoc" & vbCrLf
        StrSql += "Where [02Encabezado].SinCronizado = 0" & vbCrLf
        StrSql += "And cast(left([02Encabezado].FechaTrans,11) as DateTime ) ='" & PFecha & "'" & vbCrLf
        StrSql += "And [02Encabezado].usuario ='" & PVendedor & "'" & vbCrLf



        Dim Cmd As New Cl_EjecutarSQL(3)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        Dim J As Integer
        For J = 0 To Lector.Rows.Count - 1
            Try
                StrTercero = Lector.Rows(J)("Tercero")
                StrDocumento = Lector.Rows(J)("Documento")
                DatFecha = Lector.Rows(J)("Fecha")
                IntDescuentoPie = Lector.Rows(J)("DescuentoPie")
                StrVendedor = Lector.Rows(J)("Vendedor")
                StrObservaciones = Lector.Rows(J)("Observaciones")
                StrProducto = Lector.Rows(J)("Producto")
                IntCantidad = Lector.Rows(J)("Cantidad")
                IntPrecio = Lector.Rows(J)("Precio")
                IntDescuento = Lector.Rows(J)("Descuento")

            Catch ex As Exception
            End Try

            'StrSql = " Insert into TblWap ("
            'StrSql += "StrDocumento"
            'StrSql += ",StrTercero"
            ''StrSql += ",StrVinculado"
            'StrSql += ",DatFecha"
            'StrSql += ",StrVendedor"
            'StrSql += ",IntDescuentoPie"
            'StrSql += ",StrObservaciones"
            'StrSql += ",StrProducto"
            'StrSql += ",IntCantidad"
            'StrSql += ",IntPrecio"
            'StrSql += ",IntDescuento"
            'StrSql += ")" & vbCrLf

            'StrSql += " Select '" & StrDocumento & "'" & vbCrLf
            'StrSql += ",'" & StrTercero & "'" & vbCrLf
            ''StrSql += ",'" & StrVinculado & "'" & vbCrLf
            'StrSql += ",'" & DatFecha & "'" & vbCrLf
            'StrSql += ",'" & StrVendedor & "'" & vbCrLf
            'StrSql += "," & IntDescuentoPie & vbCrLf
            'StrSql += ",'" & StrObservaciones & "'" & vbCrLf
            'StrSql += ",'" & StrProducto & "'" & vbCrLf
            'StrSql += "," & IntCantidad & vbCrLf
            'StrSql += "," & IntPrecio & vbCrLf
            'StrSql += "," & IntDescuento & vbCrLf


            StrSql = " Select '" & StrDocumento & "'" & vbCrLf
            StrSql += ",'" & StrTercero & "'" & vbCrLf
            'StrSql += ",'" & StrVinculado & "'" & vbCrLf
            StrSql += ",'0'" & vbCrLf
            StrSql += ",'" & DatFecha & "'" & vbCrLf
            StrSql += ",'" & StrVendedor & "'" & vbCrLf
            StrSql += "," & IntDescuentoPie & vbCrLf
            StrSql += ",'" & StrObservaciones & "'" & vbCrLf
            StrSql += ",'" & StrProducto & "'" & vbCrLf
            StrSql += "," & IntCantidad & vbCrLf
            StrSql += "," & IntPrecio & vbCrLf
            StrSql += "," & IntDescuento & vbCrLf

            Cl_FuncionesBD.TblWapInsertar(StrSql)


        Next J
        Return True
    End Function

    Private Function BorrarDatos(ByVal PFecha As Date, ByVal PVendedor As String) As Boolean
        Dim StrSql As String

        StrSql = "Delete" & vbCrLf
        StrSql += "FROM TblWap" & vbCrLf
        StrSql += "Where DatFecha ='" & PFecha & "'" & vbCrLf
        StrSql += "And StrVendedor ='" & PVendedor & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

    End Function

    Private Sub cmdProcesar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProcesar.Click
        CargarDocumentos()
    End Sub
    Private Sub CargarDocumentos()
        Dim a As Boolean
        Try


            If ValidarDatosWap() = False Then
                Exit Sub

            End If



            a = SincronizaWap(TblTransaccion.TxtClave.Text, TblBodega.TxtClave.Text, ChkFechaDetalle.EditValue, ChkDocDetalle.EditValue)
            'If Cl_VariablesGlobales.KardexAutomatico Then
            'Dim procesoInv As New CL_FuncionesInv
            '    Call procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 0, 0, 0, Date.Now.Date, "0", 0, 0, True)
            'End If
            If a = True Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finzalizado")
            Else
                Cl_FuncionesForms.MensajeCritico("Proceso Ignorado")
            End If
        Catch ex As Exception

        End Try


    End Sub
    Private Function SincronizaWap(ByVal PTransaccion As String, ByVal PBodega As String, PFechaDetalle As Boolean, PDocDetalle As Boolean) As Boolean
        Dim Strsql As String
        Dim PVinculado As String = "0"
        Dim StrTercero As String = "0"
        Dim PPedido As Integer
        Dim Fecha As Date
        Dim DatVence As Date
        Dim PbytCartera As Byte
        Dim StrVendedor As String
        Dim StrCCosto As String
        Dim StrObservaciones As String
        Dim IntDescuentoPie1 As Double
        Dim IntDocumento As Long
        Dim Msg As String = ""


        Strsql = "SELECT StrTercero as Tercero" & vbCrLf
        Strsql += ",StrCCosto as CCosto" & vbCrLf
        Strsql += ",StrDocumento as Documento" & vbCrLf
        Strsql += ",DatFecha as Fecha" & vbCrLf
        Strsql += ",StrVendedor as Vendedor" & vbCrLf
        Strsql += ",IntDescuentoPie as DescuentoPie" & vbCrLf
        Strsql += ",StrObservaciones as Observaciones" & vbCrLf
        Strsql += "From TblWap" & vbCrLf

        Strsql += "Group By StrTercero" & vbCrLf
        Strsql += ",StrCCosto" & vbCrLf
        Strsql += ",StrDocumento" & vbCrLf
        Strsql += ",DatFecha" & vbCrLf
        Strsql += ",StrVendedor" & vbCrLf
        Strsql += ",IntDescuentoPie" & vbCrLf
        Strsql += ",StrObservaciones" & vbCrLf
        Strsql += "Order by StrVendedor,StrDocumento" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        For J = 0 To Lector.Rows.Count - 1
            Try
                Select Case Formato
                    Case 0, 1
                        PVinculado = "0"
                        StrTercero = Lector.Rows(J)("Tercero")
                    Case 2
                        PVinculado = Lector.Rows(J)("Tercero")
                        StrTercero = Cl_FuncionesBD.GetVinculadoTercero(PVinculado)


                End Select




                If PDocDetalle Then
                    IntDocumento = CInt(Lector.Rows(J)("Documento"))
                    PPedido = 0
                Else
                    IntDocumento = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(PTransaccion) + 1, String)
                    Try
                        PPedido = CInt(Lector.Rows(J)("Documento"))
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try

                End If
                StrVendedor = "0"
                StrCCosto = "0"
                IntDescuentoPie1 = 0
                StrObservaciones = ""
                Try
                    StrVendedor = Lector.Rows(J)("Vendedor")
                Catch ex As Exception

                End Try

                Try
                    StrCCosto = Lector.Rows(J)("CCosto")
                Catch ex As Exception

                End Try

                Try
                    StrObservaciones = Lector.Rows(J)("Observaciones")
                Catch ex As Exception

                End Try
                Try
                    IntDescuentoPie1 = Lector.Rows(J)("DescuentoPie")
                Catch ex As Exception

                End Try


                If PFechaDetalle Then
                    Fecha = Lector.Rows(J)("Fecha")
                Else
                    Fecha = DatFecha.EditValue

                End If

                If Cl_VariablesGlobales.CarteraPlazoMayor0 = 1 Then
                    If Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo") = 0 Then
                        DatVence = Fecha
                        PbytCartera = 0
                    Else
                        DatVence = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo"))
                        PbytCartera = 1
                    End If
                Else
                    DatVence = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(StrTercero, "IntPlazo"))
                    PbytCartera = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntDefaultCartera")
                End If

                If PFechaDetalle = False Then


                    If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecha.Text, True) = False Then
                        DatFecha.Focus()
                        Return False
                    End If
                End If
                FuncionesBD.EliminaDocumento(PTransaccion, IntDocumento, False)
                If Cl_FuncionesBD.CreaDocumento(1, Msg, PTransaccion, IntDocumento, Fecha, DatVence, "0", "0", 0, PPedido, StrTercero, PVinculado, StrVendedor, 0, "0", "0", "0", "0", "0", "0", StrCCosto, "0", "0", "0", "0", PBodega, "0", 0, PbytCartera, 1, 1, StrObservaciones, "0", Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now.Date) Then
                    SincDetalleWap(PTransaccion, IntDocumento, PPedido, StrTercero, PBodega, PDocDetalle)
                    Cl_FuncionesDoc.TotalizaDocumento(PTransaccion, IntDocumento, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
                End If

                'Dim procesoInv As New CL_FuncionesInv
                'procesoInv.KardexDocumento(PTransaccion, PDocumento)


                If PbytCartera = 1 Then
                    'Call CreaCartera(PintTransaccion, PintTransaccion, PintDocumento, 1, 0, 0)
                End If


            Catch ex As Exception
            End Try

        Next J

        Strsql = "Delete From TblWap"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        GetDatosWap()

        Return True



    End Function

    Private Function SincDetalleWap(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PintPedido As Long, ByVal PstrTercero As String, ByVal PBodega As String, PDocDetalle As Boolean) As Boolean
        Dim Strsql As String
        Dim PstrProducto As String
        Dim Cantidad As Double
        Dim ValorU As Double
        Dim Descuento As Double
        Dim IntConsecutivo As Integer
        Dim Cambio As Byte
        Dim DocControl As Long
        Dim Msg As String = ""
        DocControl = PintPedido
        If PDocDetalle Then
            DocControl = PDocumento

        End If
        SincDetalleWap = True
        Strsql = "SELECT StrProducto as Producto" & vbCrLf
        Strsql += ",IntCantidad as Cantidad" & vbCrLf
        Strsql += ",IntPrecio as Precio" & vbCrLf
        Strsql += ",IntDescuento as Descuento" & vbCrLf
        Strsql += ",IntCambio as Cambio" & vbCrLf
        Strsql += "From TblWap" & vbCrLf
        Strsql += "Where StrDocumento = " & DocControl & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer
        For J = 0 To Lector.Rows.Count - 1
            Try

                PstrProducto = Lector.Rows(J)("Producto")
                Cantidad = Lector.Rows(J)("Cantidad")
                ValorU = Lector.Rows(J)("Precio")
                Descuento = Lector.Rows(J)("Descuento")
                Cambio = Lector.Rows(J)("Cambio")
                IntConsecutivo = IntConsecutivo + 1

                Dim PstrUnidad As String
                Dim PIntCantidadInv As Double
                PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstrProducto, "strUnidad")
                PIntCantidadInv = Cantidad

                Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, PstrProducto, PstrUnidad, "0", "0", "0", "0", "0", Cantidad, PIntCantidadInv, ValorU, Str(IntConsecutivo), "0", "0", "0", 1, Now.Date, Now.Date, PBodega, False, Descuento, 0, "0", "0", "0", "0", "0", Cambio, 0, "", True, 1, Msg)



            Catch ex As Exception
            End Try

        Next J




    End Function



    Private Sub TblTransaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
        TxtConsecutivo.Text = CType(Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text) + 1, String)
        TblBodega.TxtClave.Text = Cl_FuncionesBD.GetTransaccionCampoString(TblTransaccion.TxtClave.Text, "StrBodegaDef")

    End Sub
    Private Function SqlTablaLocal0(ByVal PTabla As String) As String
        Dim StrSql As String
        Select Case PTabla
            Case "Cartera"
                StrSql = "SELECT min(TblVinculados.IntIdVinculado) as Vinculado" & vbCrLf
                StrSql += ",Min(TblTerceros.IntCupo) as Cupo" & vbCrLf
                StrSql += ",Min(TblTerceros.IntPlazo) as Dias" & vbCrLf
                StrSql += ",avg(TblCartera.IntVrDocumento) Total" & vbCrLf
                StrSql += ",(TblCartera.IntDocumento) as Codigo" & vbCrLf
                StrSql += ",avg(TblCartera.IntSaldoF) as Saldo" & vbCrLf
                StrSql += ",Min(TblCartera.IntEdadDoc) as DiasFactura" & vbCrLf
                StrSql += ",1 as Activa" & vbCrLf
                StrSql += ",Min(TblDocumentos.StrDVendedor) AS Vendedor" & vbCrLf
                StrSql += "FROM QryCartera as TblCartera" & vbCrLf
                StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
                StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                StrSql += "INNER JOIN TblVinculados ON TblTerceros.StrIdTercero = tblVinculados.strtercero" & vbCrLf
                StrSql += "WHERE TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += "and TblCartera.IntSaldoF <> 0" & vbCrLf
                StrSql += "And TblCartera.IntTransaccion in (Select IntIdtransaccion From TblTransacciones Where IntCxC = 1)" & vbCrLf
                StrSql += "And TblTerceros.IntTipoTercero IN (1, 2, 3)" & vbCrLf
                StrSql += "Group by TblCartera.IntDocumento" & vbCrLf


            Case "Terceros"
                StrSql = "SELECT left(TblVinculados.IntIdVinculado,10) as Codigo" & vbCrLf
                StrSql += ",left(isnull(TblTerceros.StrNombre,''),35) as RazonSoci" & vbCrLf
                StrSql += ",left(isnull(TblTerceros.StrDato1,''),35) as Representa" & vbCrLf
                StrSql += ",left(isnull(TblTerceros.StrDireccion,''),30) as Direccion" & vbCrLf
                StrSql += ",left(isnull(TblTerceros.StrTelefono,''),10) as Telefonos" & vbCrLf
                StrSql += ",left(TblTerceros.StrIdTercero,15) as Nit" & vbCrLf
                StrSql += ",left(TblTerceros.StrSector,4) as Zona" & vbCrLf
                StrSql += ",left(TblTerceros.StrVendedor,2) as Vendedor" & vbCrLf
                StrSql += ",left(TblTerceros.StrBarrio,25) as Barrio" & vbCrLf
                StrSql += ",left(TblTerceros.StrCiudad,50) as Municipio" & vbCrLf
                StrSql += ",left(cast(TblTerceros.IntPlazo as NVarchar),25) as Dias" & vbCrLf



                StrSql += "From TblVinculados " & vbCrLf
                StrSql += "INNER JOIN  TblTerceros on TblVinculados.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
                StrSql += "Where TblTerceros.inttipotercero in (1,2,3)" & vbCrLf
                StrSql += "And TblVinculados.IntIdVinculado <> '0'" & vbCrLf
            Case "Lineas"
                StrSql = "SELECT left(StrIdLinea,6) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrDescripcion,''),30) as Descripcion" & vbCrLf
                StrSql += "From TblLineas " & vbCrLf

            Case "Productos"
                Dim Bodega As New HgiComboTabla
                'Bodega.TxtClave.Text = "*"
                Bodega.Tabla = "TblBodegas"
                Bodega.TxtClave.Text = "$0"

                Cl_FuncionesBD.QryTmpProductos(Bodega)

                StrSql = "SELECT left(StrIdProducto,6) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrDescripcion,''),35) as Descripcion" & vbCrLf
                StrSql += ",left(isnull(Strauxiliar,''),13) as Auxiliar" & vbCrLf
                StrSql += ",isnull(StrCodAlterno,'') as CodAlterno" & vbCrLf
                StrSql += ",IntIva as Iva" & vbCrLf
                StrSql += ",IntPrecio1 as Precio1" & vbCrLf
                StrSql += ",IntPrecio2 as Precio2" & vbCrLf
                StrSql += ",IntPrecio3 as Precio3" & vbCrLf
                StrSql += ",IntPrecio4 as Precio4" & vbCrLf
                StrSql += ",isnull(StrLinea,'') as Linea" & vbCrLf
                StrSql += ",isnull(StrGrupo,'') as Grupo" & vbCrLf
                StrSql += ",isnull(TmpProductos.IntCantidadFinal,0) as Cantidad" & vbCrLf

                StrSql += "From TblProductos" & vbCrLf
                'StrSql += "Left join QryProductos" & Cl_VariablesGlobales.Usuario.Usuario & " as QryProductos on  TblProductos.StrIdProducto = QryProductos.StrProducto" & vbCrLf
                StrSql += "Left join TmpProductos on  TblProductos.StrIdProducto = TmpProductos.StrProducto" & vbCrLf
                StrSql += "Where TblPRODUCTOS.IntVigente = 1 " & vbCrLf
                StrSql += "And TblPRODUCTOS.IntMarcado = 1 " & vbCrLf
            Case "Saldos"
                StrSql = "SELECT left(StrIdProducto,6) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrDescripcion,''),35) as Descripcion" & vbCrLf
                StrSql += ",left(isnull(Strauxiliar,''),13) as Auxiliar" & vbCrLf
                StrSql += ",isnull(StrCodAlterno,'') as CodAlterno" & vbCrLf
                StrSql += ",IntIva as Iva" & vbCrLf
                StrSql += ",IntPrecio1 as Precio1" & vbCrLf
                StrSql += ",IntPrecio2 as Precio2" & vbCrLf
                StrSql += ",IntPrecio3 as Precio3" & vbCrLf
                StrSql += ",IntPrecio4 as Precio4" & vbCrLf
                StrSql += ",isnull(StrLinea,'') as Linea" & vbCrLf
                StrSql += ",isnull(StrGrupo,'') as Grupo" & vbCrLf
                StrSql += ",(QrySaldosInv.IntCantidadFinal) as Cantidad" & vbCrLf

                StrSql += "From QrySaldosInv" & vbCrLf
                StrSql += "INNER JOIN TblProductos ON QrySaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                StrSql += "Where QrySaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And QrySaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "and IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += "and IntBodega = '1'" & vbCrLf & vbCrLf
                StrSql += "And TblPRODUCTOS.IntVigente = 1 " & vbCrLf
                StrSql += "And TblPRODUCTOS.IntMarcado = 1 " & vbCrLf




            Case "Vendedores1"
                StrSql = "SELECT left(StrIdVendedor,15) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrNombre,''),60) as Descripcion" & vbCrLf
                StrSql += ",left(isnull(StrPwd,''),15) as Clave" & vbCrLf
                StrSql += ",left(StrIdVendedor,15) as Ruta" & vbCrLf
                StrSql += ",1 as Vendedor" & vbCrLf
                StrSql += ",1 as Tipo" & vbCrLf
                StrSql += "From TblVendedores " & vbCrLf
                StrSql += "Where IntEstado = 1 " & vbCrLf
            Case "Vendedores2"
                StrSql = "SELECT left(StrIdVendedor,15) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrNombre,''),30) as Descripcion" & vbCrLf
                StrSql += ",IntListaPrecios as Precios" & vbCrLf
                StrSql += ",1 as Tipo" & vbCrLf
                StrSql += "From TblVendedores " & vbCrLf
                StrSql += "Where IntEstado = 1 " & vbCrLf
            Case Else
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Tabla " & PTabla & " por Configurar")
                StrSql = ""
        End Select

        Return StrSql
    End Function
    Private Function SqlTablaLocal(ByVal PTabla As String) As String
        Dim StrSql As String
        Select Case PTabla
            Case "Cartera"
                StrSql = "select TblDocumentos.StrTercero as Tercero" & vbCrLf
                StrSql += ",Sum(TblCartera.IntSaldoF) as Saldo" & vbCrLf
                StrSql += ",TblCartera.IntDocumento as Factura" & vbCrLf
                StrSql += ",TblCartera.DatVencimiento as Fecha" & vbCrLf
                StrSql += ",TblDocumentos.StrDVendedor as Vendedor" & vbCrLf
                StrSql += "FROM QryCartera as TblCartera" & vbCrLf
                StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
                StrSql += "WHERE TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += "and TblCartera.IntSaldoF <> 0" & vbCrLf
                StrSql += "And TblCartera.IntTransaccion in (Select IntIdtransaccion From TblTransacciones Where IntCxC = 1)" & vbCrLf
                'StrSql += "And TblTerceros.IntTipoTercero IN (1, 2, 3)" & vbCrLf
                StrSql += "Group by TblDocumentos.StrTercero" & vbCrLf
                StrSql += ",TblCartera.IntDocumento" & vbCrLf
                StrSql += ",TblCartera.DatVencimiento" & vbCrLf
                StrSql += ",TblDocumentos.StrDVendedor" & vbCrLf

            Case "Ventas"
                StrSql = "select TblDocumentos.StrDVendedor as Vendedor" & vbCrLf
                StrSql += ",Sum(TblDocumentos.IntTotal) as Total" & vbCrLf
                StrSql += "FROM TblDocumentos" & vbCrLf
                StrSql += "WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += "And TblDocumentos.IntTransaccion in (Select IntIdtransaccion From TblTransacciones Where IntFactura = 1)" & vbCrLf
                StrSql += "Group by TblDocumentos.StrDVendedor" & vbCrLf
            Case "Inventario"
                StrSql = "select StrProducto as Producto" & vbCrLf
                StrSql += ",Sum(IntCantidadFinal) as Cantidad" & vbCrLf
                StrSql += "FROM QrySaldosInv as TblSaldosInv" & vbCrLf
                StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += "Group by StrProducto" & vbCrLf


            Case "Terceros"
                StrSql = "SELECT StrIdTercero as Codigo" & vbCrLf
                StrSql += ",TblTerceros.StrIdTercero as Codigo1" & vbCrLf
                StrSql += ",TblTerceros.StrDireccion as Direccion" & vbCrLf
                StrSql += ",TblTerceros.StrTelefono as Telefono" & vbCrLf
                StrSql += ",TblTerceros.StrFax as Telefono2" & vbCrLf
                StrSql += ",TblTerceros.StrCiudad as Ciudad" & vbCrLf
                StrSql += ",TblTerceros.StrSector as Zona" & vbCrLf
                StrSql += ",TblTerceros.IntCupo as Cupo" & vbCrLf
                StrSql += ",TblTerceros.IntCupo as CupoD" & vbCrLf
                StrSql += ",TblTerceros.IntDescuento as Descuento" & vbCrLf
                StrSql += ",0 as DescuentoPP" & vbCrLf
                StrSql += ",TblTerceros.DatFechaIngreso as FechaI" & vbCrLf
                StrSql += ",TblTerceros.IntPlazo as Plazo" & vbCrLf
                StrSql += ",0 as FormaPago" & vbCrLf
                StrSql += ",0 as Canal" & vbCrLf





                StrSql += "From TblTerceros " & vbCrLf
                StrSql += "where TblTerceros.IntTEstado =1" & vbCrLf
                'StrSql += "where TblTerceros.inttipotercero in (1,2,3)" & vbCrLf
            Case "Lineas"
                StrSql = "SELECT left(StrIdLinea,6) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrDescripcion,''),30) as Descripcion" & vbCrLf
                StrSql += "From TblLineas " & vbCrLf

            Case "Productos"
                StrSql = "SELECT StrIdProducto as Codigo" & vbCrLf
                StrSql += ",StrIdProducto as Codigo2" & vbCrLf
                StrSql += ",StrDescripcion as Descripcion" & vbCrLf
                StrSql += ",StrCodAlterno as Referencia" & vbCrLf
                StrSql += ",StrUnidad as Unidad" & vbCrLf
                StrSql += ",0 as Proveedor" & vbCrLf
                StrSql += ",IntPrecio1 as Precio1" & vbCrLf
                StrSql += ",IntPrecio2 as Precio2" & vbCrLf
                StrSql += ",IntPrecio3 as Precio3" & vbCrLf
                StrSql += ",IntPrecio4 as Precio4" & vbCrLf
                StrSql += ",IntIva as Iva" & vbCrLf
                StrSql += ",0 as StockMin" & vbCrLf
                StrSql += ",0 as StockMax" & vbCrLf
                StrSql += ",0 as StockAnt" & vbCrLf
                StrSql += ",0 as Entradas" & vbCrLf
                StrSql += ",0 as Salidas" & vbCrLf
                StrSql += ",0 as Stock" & vbCrLf
                StrSql += ",1 as UnidadesXCaja" & vbCrLf
                StrSql += ",0 as PromocionC" & vbCrLf
                'StrSql += ",IntDescPromocion as PromocionS" & vbCrLf
                StrSql += ",0 as MaxCantidad" & vbCrLf
                'StrSql += ",DatFechaIPromocion as FechaC" & vbCrLf
                'StrSql += ",DatFechaIPromocion as FechaM" & vbCrLf










                StrSql += "From TblProductos" & vbCrLf
                StrSql += "Where TblPRODUCTOS.IntVigente = 1 " & vbCrLf
            Case "Saldos"
                StrSql = "SELECT left(StrIdProducto,6) as Codigo" & vbCrLf
                StrSql += ",left(isnull(StrDescripcion,''),35) as Descripcion" & vbCrLf
                StrSql += ",left(isnull(Strauxiliar,''),13) as Auxiliar" & vbCrLf
                StrSql += ",isnull(StrCodAlterno,'') as CodAlterno" & vbCrLf
                StrSql += ",IntIva as Iva" & vbCrLf
                StrSql += ",IntPrecio1 as Precio1" & vbCrLf
                StrSql += ",IntPrecio2 as Precio2" & vbCrLf
                StrSql += ",IntPrecio3 as Precio3" & vbCrLf
                StrSql += ",IntPrecio4 as Precio4" & vbCrLf
                StrSql += ",isnull(StrLinea,'') as Linea" & vbCrLf
                StrSql += ",isnull(StrGrupo,'') as Grupo" & vbCrLf
                StrSql += ",(QrySaldosInv.IntCantidadFinal) as Cantidad" & vbCrLf

                StrSql += "From QrySaldosInv" & vbCrLf
                StrSql += "INNER JOIN TblProductos ON QrySaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                StrSql += "Where QrySaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And QrySaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "and IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += "and IntBodega = '1'" & vbCrLf & vbCrLf
                StrSql += "And TblPRODUCTOS.IntVigente = 1 " & vbCrLf
                StrSql += "And TblPRODUCTOS.IntMarcado = 1 " & vbCrLf




            Case "Vendedores"
                StrSql = "SELECT StrIdVendedor as Codigo" & vbCrLf
                StrSql += ",StrNombre as Descripcion" & vbCrLf
                StrSql += "From TblVendedores " & vbCrLf
                StrSql += "Where IntEstado = 1 " & vbCrLf
            Case "Zonas"
                StrSql = "SELECT StrIdZona as Codigo" & vbCrLf
                StrSql += ",StrDescripcion as Descripcion" & vbCrLf
                StrSql += "From TblZonas " & vbCrLf

            Case Else
                StrSql = ""
        End Select

        Return StrSql
    End Function
    Private Function SqlTablaRemota0(ByVal PTabla As String) As String
        Dim StrSql As String
        Select Case PTabla
            Case "Cartera"
                StrSql = "SELECT  Codigo as Vinculado" & vbCrLf
                StrSql += ",Cupo" & vbCrLf
                StrSql += ",Dias" & vbCrLf
                StrSql += ",Total" & vbCrLf
                StrSql += ",Factura as Codigo" & vbCrLf
                StrSql += ",Saldo" & vbCrLf
                StrSql += ",DiasFactura" & vbCrLf
                StrSql += ",Activa" & vbCrLf
                StrSql += ",Vendedor" & vbCrLf
                StrSql += "From [02Cartera] " & vbCrLf
            Case "Terceros"
                StrSql = "SELECT  Codigo" & vbCrLf
                StrSql += ",RazonSoci" & vbCrLf
                StrSql += ",Representa" & vbCrLf
                StrSql += ",Direccion" & vbCrLf
                StrSql += ",Telefonos" & vbCrLf
                StrSql += ",Nit" & vbCrLf
                StrSql += ",Zona" & vbCrLf
                StrSql += ",Vendedor" & vbCrLf
                StrSql += ",Barrio" & vbCrLf
                StrSql += ",Municipio" & vbCrLf
                StrSql += ",Dias" & vbCrLf
                StrSql += "From [02Clientes] " & vbCrLf
            Case "Lineas"
                StrSql = " Select CODIGO as Codigo" & vbCrLf
                StrSql += ",DESCRIP as Descripcion" & vbCrLf
                StrSql += "From [02LIneas] " & vbCrLf
            Case "Productos"
                StrSql = " Select CODIGO as Codigo" & vbCrLf
                StrSql += ",DESCRIPCIO as Descripcion" & vbCrLf
                StrSql += ",CODBARRAS as Auxiliar" & vbCrLf
                StrSql += ",Cod_Aux as CodAlterno" & vbCrLf
                StrSql += ",IVA  as Iva" & vbCrLf
                StrSql += ",PRECIO1 as Precio1" & vbCrLf
                StrSql += ",PRECIOA as Precio2" & vbCrLf
                StrSql += ",PRECIOB as Precio3" & vbCrLf
                StrSql += ",PRECIOC as Precio4" & vbCrLf
                StrSql += ",CODLINEA  as Linea" & vbCrLf
                StrSql += ",CODLINEA2  as Grupo" & vbCrLf
                'StrSql += ",EXISTENCIA  as Cantidad" & vbCrLf
                StrSql += ",CONTEO1  as Cantidad" & vbCrLf

                StrSql += "From [Referencias02] " & vbCrLf
            Case "Vendedores1"
                StrSql = "SELECT Codigo as Codigo" & vbCrLf
                StrSql += ",Nombre as Descripcion" & vbCrLf
                StrSql += ",Clave as Clave" & vbCrLf
                StrSql += ",Ruta as Ruta" & vbCrLf
                StrSql += ",Vendedor as Vendedor" & vbCrLf
                StrSql += ",Tipo as Tipo" & vbCrLf
                StrSql += "From [02Ips] " & vbCrLf
            Case "Vendedores2"
                StrSql = "SELECT Codigo as Codigo" & vbCrLf
                StrSql += ",Nombre as Descripcion" & vbCrLf
                StrSql += ",Precios as Precios" & vbCrLf
                StrSql += ",Tipo as Tipo" & vbCrLf
                StrSql += "From [02Vendedores] " & vbCrLf
            Case Else
                StrSql = ""
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Tabla " & PTabla & " por Configurar")
                StrSql = ""
        End Select

        Return StrSql
    End Function
    Private Sub GetDatosWap()
        Dim StrSql As String
        Try
            StrSql = "SELECT" & vbCrLf
            StrSql += "StrDocumento as Documento" & vbCrLf
            StrSql += ",IntId as Id" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",StrVendedor as Vendedor" & vbCrLf
            StrSql += ",IntDescuentoPie as DescuentoPie" & vbCrLf
            StrSql += ",StrProducto as Producto" & vbCrLf
            StrSql += ",IntCantidad as Cantidad" & vbCrLf
            StrSql += ",IntPrecio as Precio" & vbCrLf
            StrSql += ",IntDescuento as Descuento" & vbCrLf
            StrSql += "From TblWap" & vbCrLf
            'StrSql += "WHERE StrEmpleado ='" & HgiText1.Text & "'" & vbCrLf
            'StrSql += "AND IntContrato =" & HgiTextContratoActual.Text & vbCrLf

            'StrSql += "ORDER BY IntAno desc,IntPeriodo desc"
            DgrWap1.DataSource = Nothing
            DgrWap1.DataSource = CmdWap.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            DgrWap1.GridView1.Columns("Id").Visible = False
            DgrWap1.Formatogrid(False)
            DgrWap1.AltoAnchoGrid(540, 540, 10)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Private Sub ConectarRemota()
        Dim Strsql As String

        Datos = "[" & Cl_VariablesGlobales.ServidorSQL & "].[" & Cl_VariablesGlobales.BaseDatosSql & "]"
        Remoto = "[" & Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto") & "].[" & Cl_FuncionesBD.GetEmpresaCampoString("StrBdRemota") & "]"

        Strsql = "sp_addlinkedserver " & "[" & Cl_VariablesGlobales.ServidorSQL & "]"
        Cl_Funciones.EjecutaInstruccion(Strsql, 0)
        Cl_Funciones.EjecutaInstruccionWap(Strsql, 0)
        Strsql = "sp_addlinkedserver " & "[" & Cl_FuncionesBD.GetEmpresaCampoString("StrServidorRemoto") & "]"
        Cl_Funciones.EjecutaInstruccion(Strsql, 0)
        Cl_Funciones.EjecutaInstruccionWap(Strsql, 0)
    End Sub
    Private Function ValidarDatosWap() As Boolean
        Dim StrSql As String
        Dim StrMsg As String

        ValidarDatosWap = True
        Select Case Formato
            Case 0, 1
                StrSql = "Select StrTercero" & vbCrLf
                StrSql += "From TblWap" & vbCrLf
                StrSql += "Where StrTercero not in (Select StrIdTercero From TblTerceros)" & vbCrLf
                StrSql += "Group By StrTercero" & vbCrLf
                StrMsg = "Los Siguientes Terceros No han sido Creados " & vbCrLf & vbCrLf
                StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Realizar el Proceso" & vbCrLf
                If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg) = False Then
                    ValidarDatosWap = False
                End If
            Case 2


                StrSql = "Select StrTercero" & vbCrLf
                StrSql += "From TblWap" & vbCrLf
                StrSql += "Where StrTercero not in (Select intIdVinculado From TblVinculados)" & vbCrLf
                StrMsg = "Los Siguientes Codigos No han sido Creados Como Vinculados" & vbCrLf & vbCrLf
                StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Realizar el Proceso" & vbCrLf
                If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg) = False Then
                    ValidarDatosWap = False
                End If

        End Select







        StrSql = "Select StrDocumento as Documento" & vbCrLf
        StrSql += ",StrVendedor as Vendedor" & vbCrLf
        StrSql += "From TblWap" & vbCrLf
        StrSql += "Where StrVendedor not in (Select StrIdVendedor From TblVendedores)" & vbCrLf
        StrSql += "Group By StrDocumento,StrVendedor" & vbCrLf
        StrMsg = "Los Siguientes Vendedores no han sido Creados " & vbCrLf & vbCrLf
        StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Realizar el Proceso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg) = False Then
            ValidarDatosWap = False
        End If

        StrSql = "Select StrDocumento as Documento" & vbCrLf
        StrSql += ",StrCCosto as CCosto" & vbCrLf
        StrSql += "From TblWap" & vbCrLf
        StrSql += "Where StrCCosto not in (Select StrIdCCosto From TblCCosto Where Intempresa = " & Cl_VariablesGlobales.EmpresaActual & " )" & vbCrLf
        StrSql += "Group By StrDocumento,StrCCosto" & vbCrLf
        StrMsg = "Los Siguientes Centros de costo no han sido Creados " & vbCrLf & vbCrLf
        StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Realizar el Proceso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg) = False Then
            ValidarDatosWap = False
        End If


        StrSql = "Select StrProducto" & vbCrLf
        StrSql += "From TblWap" & vbCrLf
        StrSql += "Where StrProducto not in (Select StrIdProducto From TblProductos)" & vbCrLf
        StrSql += "Group By StrProducto" & vbCrLf
        StrMsg = "Los Siguientes Codigos de producto No han sido Creados " & vbCrLf & vbCrLf
        StrMsg += "Favor Revisar,Realizar las correcciones del caso y Proceder nuevamente a Realizar el Proceso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(StrSql, StrMsg) = False Then
            ValidarDatosWap = False
        End If


    End Function
    Private Sub Imp()

        Dim StrSql As String = ""
        Dim Campo As String = ""
        Dim StrDocumento As String
        Dim PosDocumento As Integer
        Dim PDatFecha As Date
        Dim PosFecha As Integer

        Dim StrTercero As String
        Dim PosTercero As Integer

        Dim StrCCosto As String
        Dim PosCCosto As Integer

        Dim StrVendedor As String
        Dim PosVendedor As Integer

        Dim StrProducto As String
        Dim PosProducto As Integer

        Dim IntCantidad As Double
        Dim PosCantidad As Integer

        Dim IntPrecio As Double
        Dim PosPrecio As Integer

        Dim IntDescuento As Double
        Dim PosDescuento As Integer

        Dim IntDescuentoPie As Double
        Dim StrObservaciones As String = ""
        'Dim PosObservaciones As Integer

        'Dim SDelimitador As String = ","
        Dim SDelimitador1 As String = "\t"
        Dim AEncabezado() As String = {"Documento", "Fecha", "Tercero", "Vendedor", "Producto", "Cantidad", "Precio", "Descuento", "CCosto"}

        SDelimitador1 = Chr(9)
        SDelimitador1 = ","

        Dim FDAbrir As New OpenFileDialog()
        Dim StrArchivos As String = "Archivos de Csv (*.Csv)|*.Csv|Todos los archivos (*.*)|*.*"
        Dim ArchivoCsv As String
        With FDAbrir
            '.InitialDirectory = Cl_VariablesGlobales.Ruta1
            .DefaultExt = "*.Csv"



            .FileName = ""
            .Filter = StrArchivos

            If .ShowDialog() = DialogResult.OK Then
                ArchivoCsv = .FileName
            Else
                Exit Sub
            End If
        End With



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
                    Case "Tercero"
                        PosTercero = i
                    Case "Vendedor"
                        PosVendedor = i
                    Case "Producto"
                        PosProducto = i
                    Case "Cantidad"
                        PosCantidad = i
                    Case "Precio"
                        PosPrecio = i
                    Case "Descuento"
                        PosDescuento = i
                    Case "CCosto"
                        PosCCosto = i
                    Case Else


                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)

            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                Try


                    aDatos = sr.ReadLine.Split(SDelimitador1)
                    'aDatos = sr.ReadLine.Split(Chr(9))
                    StrDocumento = 1
                    PDatFecha = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", ""))
                    StrDocumento = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosDocumento).ToString, """", "")
                    StrTercero = LTrim(aDatos(PosTercero).ToString)
                    Try
                        StrCCosto = LTrim(aDatos(PosCCosto).ToString)
                    Catch ex As Exception
                        StrCCosto = "0"
                    End Try

                    StrVendedor = LTrim(aDatos(PosVendedor).ToString)
                    StrProducto = LTrim(aDatos(PosProducto).ToString)

                    IntCantidad = LTrim(aDatos(PosCantidad).ToString)
                    'IntValor = Cl_FuncionesTexto.Redondear(IntValor, 1, Decimales.Text)
                    IntPrecio = LTrim(aDatos(PosPrecio).ToString)
                    IntDescuento = LTrim(aDatos(PosDescuento).ToString)

                    StrSql = " Select '" & StrDocumento & "'" & vbCrLf
                    StrSql += ",'" & StrTercero & "'" & vbCrLf
                    'StrSql += ",'" & StrVinculado & "'" & vbCrLf
                    StrSql += ",'" & StrCCosto & "'" & vbCrLf

                    StrSql += ",'" & PDatFecha & "'" & vbCrLf
                    StrSql += ",'" & StrVendedor & "'" & vbCrLf
                    StrSql += "," & IntDescuentoPie & vbCrLf
                    StrSql += ",'" & StrObservaciones & "'" & vbCrLf
                    StrSql += ",'" & StrProducto & "'" & vbCrLf
                    StrSql += "," & IntCantidad & vbCrLf
                    StrSql += "," & IntPrecio & vbCrLf
                    StrSql += "," & IntDescuento & vbCrLf

                    Cl_FuncionesBD.TblWapInsertar(StrSql)

                Catch ex As Exception

                End Try


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub ImpAnyWErp()

        Dim StrSql As String = ""



        Dim Campo As String = ""

        Dim StrDocumento As String
        Dim PosDocumento As Integer

        Dim PDatFecha As Date
        Dim PosFecha As Integer

        Dim StrTercero As String
        Dim PosTercero As Integer

        Dim StrVendedor As String
        Dim PosVendedor As Integer

        Dim StrProducto As String
        Dim PosProducto As Integer

        Dim IntCantidad As Double
        Dim PosCantidad As Integer

        Dim IntPrecio As Double
        Dim PosPrecio As Integer

        Dim IntDescuento As Double
        Dim PosDescuento As Integer

        Dim IntDescuentoPie As Double
        Dim StrObservaciones As String = ""
        Dim PosObservaciones As Integer

        'Dim SDelimitador As String = ","
        Dim SDelimitador1 As String = "\t"
        Dim AEncabezado() As String = {"Fecha", "Tercero", "1", "2", "Vendedor", "3", "Producto", "Cantidad", "Precio", "FPago", "Lista", "Observaciones", "FechaEntrega", "Descuento", "Documento"}

        SDelimitador1 = Chr(9)
        SDelimitador1 = ","

        Dim FDAbrir As New OpenFileDialog()
        Dim StrArchivos As String = "Archivos de Csv (*.Csv)|*.Csv|Todos los archivos (*.*)|*.*"
        Dim ArchivoCsv As String
        With FDAbrir
            '.InitialDirectory = Cl_VariablesGlobales.Ruta1
            .DefaultExt = "*.Csv"



            .FileName = ""
            .Filter = StrArchivos

            If .ShowDialog() = DialogResult.OK Then
                ArchivoCsv = .FileName
                ' Open the file and use the contents. 
                'System.Diagnostics.Process.Start(filename)
            Else
                Exit Sub
            End If
        End With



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
                    Case "Tercero"
                        PosTercero = i
                    Case "Vendedor"
                        PosVendedor = i
                    Case "Producto"
                        PosProducto = i
                    Case "Cantidad"
                        PosCantidad = i
                    Case "Precio"
                        PosPrecio = i
                    Case "Descuento"
                        PosDescuento = i
                    Case "Observaciones"
                        PosObservaciones = i
                    Case "1", "2", "3", "4", "5", "6"
                    Case "FPago", "Lista", "FechaEntrega"

                    Case Else


                End Select

            Next

            Dim sr As New StreamReader(ArchivoCsv)

            Dim aDatos() As String ' vector para el cvs   

            Do While (sr.Peek >= 0)
                Try


                    aDatos = sr.ReadLine.Split(SDelimitador1)
                    'aDatos = sr.ReadLine.Split(Chr(9))
                    StrDocumento = 1
                    'PDatFecha = Cl_FuncionesFecha.FechaDeTexto(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", ""), 1)
                    PDatFecha = Cl_FuncionesFecha.Fecha(Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosFecha).ToString, """", ""))
                    StrDocumento = Cl_FuncionesTexto.ReemplazaCaracter(aDatos(PosDocumento).ToString, """", "")
                    StrTercero = LTrim(aDatos(PosTercero).ToString)
                    StrVendedor = LTrim(aDatos(PosVendedor).ToString)
                    StrProducto = LTrim(aDatos(PosProducto).ToString)

                    IntCantidad = LTrim(aDatos(PosCantidad).ToString)
                    'IntValor = Cl_FuncionesTexto.Redondear(IntValor, 1, Decimales.Text)
                    IntPrecio = LTrim(aDatos(PosPrecio).ToString)
                    IntDescuento = LTrim(aDatos(PosDescuento).ToString)

                    StrSql = " Select '" & StrDocumento & "'" & vbCrLf
                    StrSql += ",'" & StrTercero & "'" & vbCrLf
                    'StrSql += ",'" & StrVinculado & "'" & vbCrLf
                    StrSql += ",'0'" & vbCrLf
                    StrSql += ",'" & PDatFecha & "'" & vbCrLf
                    StrSql += ",'" & StrVendedor & "'" & vbCrLf
                    StrSql += "," & IntDescuentoPie & vbCrLf
                    StrSql += ",'" & StrObservaciones & "'" & vbCrLf
                    StrSql += ",'" & StrProducto & "'" & vbCrLf
                    StrSql += "," & IntCantidad & vbCrLf
                    StrSql += "," & IntPrecio & vbCrLf
                    StrSql += "," & IntDescuento & vbCrLf

                    Cl_FuncionesBD.TblWapInsertar(StrSql)

                Catch ex As Exception

                End Try


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub



    Private Sub DgrWap_Guardar(ByVal sender As Object) Handles DgrWap1.Guardar
        CmdWap.GrabarGrid()
    End Sub
End Class