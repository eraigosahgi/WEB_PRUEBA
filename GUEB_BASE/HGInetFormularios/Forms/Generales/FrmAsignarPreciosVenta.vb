'Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmAsignarPrecioVenta
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Funciones As New Cl_Funciones(Me)
    Dim Semestre As Byte
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Dim PrecioBase As String
        Dim MstrPrecio As String
        'Dim MintUnidad As Integer
        Dim PbytDecimales As Byte
        Dim mPor1 As Double
        Dim StrSet1 As String
        PbytDecimales = CByte(SpnDecimales.Value)
        Try
            Select Case CboPrecio.Text
                Case "Precio 1"
                    MstrPrecio = "IntPrecio1"
                Case "Precio 2"
                    MstrPrecio = "IntPrecio2"
                Case "Precio 3"
                    MstrPrecio = "IntPrecio3"
                Case "Precio 4"
                    MstrPrecio = "IntPrecio4"
                Case "Precio 5"
                    MstrPrecio = "IntPrecio5"
                Case "Precio 6"
                    MstrPrecio = "IntPrecio6"
                Case "Precio 7"
                    MstrPrecio = "IntPrecio7"
                Case "Precio 8"
                    MstrPrecio = "IntPrecio8"
                Case Else
                    Cl_FuncionesForms.MensajeCritico("Debe seleccionar el Precio de Venta a Actualizar")
                    Exit Sub
            End Select
            Select Case CboBase.Text
                Case "Precio 1"
                    PrecioBase = "IntPrecio1"
                Case "Precio 2"
                    PrecioBase = "IntPrecio2"
                Case "Precio 3"
                    PrecioBase = "IntPrecio3"
                Case "Precio 4"
                    PrecioBase = "IntPrecio4"
                Case "Precio 5"
                    PrecioBase = "IntPrecio5"
                Case "Precio 6"
                    PrecioBase = "IntPrecio6"
                Case "Precio 7"
                    PrecioBase = "IntPrecio7"
                Case "Precio 8"
                    PrecioBase = "IntPrecio8"
                Case "Costo"
                    Cl_FuncionesBD.QryTmpProductos(TblBodega)

                    PrecioBase = "TmpProductos.IntValorFinal"

                Case Else
                    Cl_FuncionesForms.MensajeCritico("Debe seleccionar la Base")
                    Exit Sub
            End Select

            'MintUnidad = 1
            'Select Case CboUnidades.Text
            '    Case "Unidades"
            '        MintUnidad = 1
            '    Case "Decenas"
            '        MintUnidad = 10
            '    Case "Centenas"
            '        MintUnidad = 100
            '    Case "Miles"
            '        MintUnidad = 1000
            'End Select

            Select Case RgTipoPorcentaje.EditValue
                Case 0
                    If CDbl(TxtPorcentaje.EditValue) = 0 Then
                        Cl_FuncionesForms.MensajeCritico("Porcentaje Invalido")
                        Exit Sub
                    End If
                    mPor1 = TxtPorcentaje.EditValue
                Case 1

                Case 2


            End Select
            'If gBytFormaCosteo = 0 Then
            '    MStrPorcentaje = " * " & MstrPor
            'Else
            '    MStrPorcentaje = " / (2 - " & MstrPor & ")"
            'End If

            Dim strCondicion As String
            Dim strsql As String




            If Cl_VariablesGlobales.IntFormaCosteo = 0 Then
                StrSet1 = "SET TblProductos." & MstrPrecio & " = Round(" & PrecioBase & " * " & CDec(mPor1) & "," & SpnDecimales.Value & ")"
            Else
                'StrSet1 = "SET TblProductos." & MstrPrecio & " = Round(" & PrecioBase & " / (1.0000001 -" & CDec((mPor1)) & ")," & SpnDecimales.Value & ")"
                StrSet1 = "SET TblProductos." & MstrPrecio & " = Round(" & PrecioBase & " / (1.0000001 -" & CDec((mPor1 - 1)) & ")," & SpnDecimales.Value & ")"

            End If





            strCondicion = "Where StrIdProducto <> '0'" & vbCrLf

            strCondicion += Cl_FuncionesBD.GetCondCombo(TblLinea, "TblProductos.StrLinea") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblGrupo, "TblProductos.StrGrupo") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblProducto, "TblProductos.StrIdProducto") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblTarifaIva, "TblProductos.IntIva") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblUnidad, "TblProductos.StrUnidad") & vbCrLf
            If CboBase.Text = "Costo" Then
                strCondicion += "and TmpProductos.StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
            End If


            strsql = "UPDATE TblProductos" & vbCrLf
            strsql += StrSet1 & vbCrLf
            strsql += "From TblProductos" & vbCrLf
            If CboBase.Text = "Costo" Then
                strsql += "INNER JOIN TmpProductos  ON TblProductos.StrIdProducto = TmpProductos.StrProducto" & vbCrLf
            End If
            strsql += strCondicion

            If MsgBox("Esta Seguro de Actualizar los precios , Esta operación es Irreversible", vbYesNo) = vbYes Then
                If Cl_Funciones.EjecutaInstruccion(strsql, 1) = "OK" Then
                    Cl_FuncionesForms.MensajeSatisfactorio("Los Precios de Venta del Grupo Han Sido Actualizados")
                Else
                    Cl_FuncionesForms.MensajeCritico("Proceso No Generado")
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub CmdExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdExcel.Click
        If MsgBox("Esta Seguro de Actualizar los precios , Esta operación es Irreversible", vbYesNo) = vbYes Then
            Funciones.LeerDeExcel("TblProductos", 0, 0, 0, True)
        End If
    End Sub
    Public Sub XLeerDeExcel()
        Dim dt As DataTable = Nothing
        Dim Tabla1 As String = "TblProductos"
        Dim Archivo As String
        Dim extension As String = "Archivos Excel(*.xls)|*.xls"
        Dim ruta As String = ""
        '        extension = "Arcivos Excel 2003|*.xls|Arcivos Excel 2007|*.xlsx"
        extension = "Archivos Excel 2007|*.xlsx|Archivos Excel 2003|*.xls"

        ruta = Cl_Funciones.MostarDialogoImportar1("", extension)
        Archivo = ruta
        If Archivo = Nothing Then
            Exit Sub

        End If

        Cl_Funciones.IniciarBarrarProgreso("... Importando Datos ...", True, False)
        Try
            Dim StrConexion As String
            Dim MyConnection As System.Data.OleDb.OleDbConnection
            Dim DtSet As System.Data.DataSet
            Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
            StrConexion = "provider=Microsoft.Jet.OLEDB.4.0;"
            StrConexion = "provider=Microsoft.ACE.OLEDB.12.0;"
            StrConexion += "Data Source='" & Archivo & "'; "
            'StrConexion += "Extended Properties=Excel 8.0;"
            StrConexion += "Extended Properties=Excel 12.0;"

            MyConnection = New System.Data.OleDb.OleDbConnection(StrConexion)




            'MyConnection = New System.Data.OleDb.OleDbConnection _
            '("provider=Microsoft.Jet.OLEDB.4.0;" & _
            '" Data Source='" & Archivo & "'; " & _
            '"Extended Properties=Excel 8.0;")


            MyCommand = New System.Data.OleDb.OleDbDataAdapter _
                ("select * from [" & Tabla1 & "$]", MyConnection)
            MyCommand.TableMappings.Add("Table", "TestTable")
            DtSet = New System.Data.DataSet
            Try
                MyCommand.Fill(DtSet)
            Catch ex As Exception
                Cl_Funciones.PararBarraProgreso()
                Cl_Funciones.DesplegarError(ex)
                Exit Sub
            End Try
            Try
                MyConnection.Close()
                dt = DtSet.Tables(0)
            Catch ex As Exception

            End Try


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try



        'Importar los datos a la tabla
        Try
            If dt.Rows.Count Then
                Dim nroreg As Integer = 0 'Nro de registros del archivo
                Dim nroregingresados As Integer = 0 'Nro de registros ingresados
                Dim nroregactualizados As Integer = 0 ' Nro de registros actualizados
                Dim nroregnovalidos As Integer = 0 ' Nro de registros actualizados
                Dim nroColorigen As Integer = 0
                Dim sql As String = ""
                Dim sql2 As String = ""
                Dim i, j As Integer
                Dim campos As String = ""
                Dim valores As String = ""
                Dim fi As String
                Dim tipodato As String = ""
                Dim cmd As New Cl_EjecutarSQL
                Dim camposupd As String = ""
                Dim NCampoClave(0) As String
                Dim Campoclave As String = ""

                'Nro de registros a procesar
                nroreg = dt.Rows.Count
                nroColorigen = dt.Columns.Count


                Cl_Funciones.TablaCampo(Tabla1, NCampoClave, "", "", 0)

                'Armar el encabezado del sql insert con los campos
                For i = 0 To dt.Columns.Count - 1
                    fi = LTrim(RTrim(dt.Columns(i).ColumnName.ToString))
                    If fi <> "IntID" Then
                        campos += fi & ","
                    End If
                Next


                'Armar cada detalle del insert
                i = 0
                j = 0
                For i = 0 To dt.Rows.Count - 1
                    camposupd = ""
                    valores = ""
                    For j = 0 To dt.Columns.Count - 1
                        fi = LTrim(RTrim(dt.Columns(j).ColumnName.ToString))
                        'If fi <> "Foto" Then
                        If fi <> "IntID" Then
                            Try

                                If fi = NCampoClave(0) Then
                                    Campoclave = dt.Rows(i)(j)
                                End If
                                If dt.Columns(j).ColumnName = "Fecha" Then
                                    dt.Rows(i)(j) = CDate(dt.Rows(i)(j))

                                End If


                                If fi <> NCampoClave(0) Then
                                    camposupd += fi & "="
                                    camposupd += "'" & dt.Rows(i)(j) & "'," & vbCrLf
                                End If
                                If Tabla1 = "TblDetalleInformes" And j = 0 Then
                                    valores += Me.Tag & "," & vbCrLf

                                Else
                                    valores += "'" & dt.Rows(i)(j) & "'," & vbCrLf
                                End If

                            Catch ex As Exception
                                Exit For
                            End Try
                        End If
                    Next

                    Try

                        sql = "Insert into " & Tabla1 & vbCrLf
                        sql += "(" & Mid(campos, 1, campos.Length - 1) & ")" & vbCrLf
                        sql += "values(" & Mid(valores, 1, valores.Length - 3) & ")" & vbCrLf

                        sql2 = "Update " & Tabla1 & " set" & vbCrLf
                        sql2 += Mid(camposupd, 1, camposupd.Length - 3) & vbCrLf
                        sql2 += "Where " & NCampoClave(0) & "='" & Campoclave & "'" & vbCrLf


                    Catch ex As Exception
                    End Try
                    If Cl_FuncionesBD.GetProductoValida(Campoclave) Then
                        If cmd.EjecutarSql(sql2) = "OK" Then
                            nroregactualizados += 1
                        Else
                            nroregnovalidos += 1
                        End If
                    Else
                        nroregnovalidos += 1
                    End If




                    'If cmd.EjecutarSql(sql) = "OK" Then
                    '    nroregingresados += 1
                    'Else
                    '    If cmd.EjecutarSql(sql2) = "OK" Then
                    '        nroregactualizados += 1
                    '    Else
                    '        nroregnovalidos += 1
                    '    End If
                    'End If
                Next

                Dim mensaje As String
                Cl_Funciones.PararBarraProgreso()
                mensaje = "Resultado de la importación" & vbCrLf
                mensaje += "Nro de registros procesados: " & nroreg & vbCrLf
                mensaje += "Nro de registros ingresados: " & nroregingresados & vbCrLf
                mensaje += "Nro de registros actualizados: " & nroregactualizados & vbCrLf
                mensaje += "Nro de registros nó validos: " & nroregnovalidos

                Cl_FuncionesForms.MensajeSatisfactorio(mensaje)


            End If


        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



End Class