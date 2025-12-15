Imports FworkHgi
Public Class Ctrl_FrmInicio
    'variables de la clase
    Public sql As String = ""
    Public Archivoconfig1 As String = "Error"
    Public ObjFrmInicio As FrmInicio
    Public dt As DataTable
    Public Lector As BindingSource

    Public Sub New(ByRef oforma As FrmInicio)
        ObjFrmInicio = oforma
    End Sub

    ''' <summary>
    ''' Carga las compañias en el comboInicial
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CargarCompanias()
        'Validar que el archivo de registro exita y leerlo
        If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, False) Then
            Archivoconfig1 = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 1)

            Try
                Cl_VariablesGlobales.ModoControlSerial = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 9)
            Catch ex As Exception
                Cl_VariablesGlobales.ModoControlSerial = "0"
            End Try

            If Archivoconfig1 <> "Error" Then
                'Validar que exista el archivo de compañias
                If Cl_FuncionesArchivos.ValidarArchivo(Archivoconfig1 & Cl_VariablesGlobales.archivoDatosCia, False) Then
                    Try
                        Cl_VariablesGlobales.rutaBaseCompania = Archivoconfig1
                        Dim cmd As New Cl_EjecutarSQL(2)
                        'Cargar compañias
                        sql += "SELECT * From tblCompanias" & vbCrLf
                        sql += "ORDER BY STRIdCompania "
                        dt = cmd.SelectSqlOLEDB(sql)
                        Lector = New BindingSource
                        Lector.DataSource = dt

                        ObjFrmInicio.CboCompania.DataSource = dt
                        ObjFrmInicio.CboCompania.DisplayMember = "StrCompania"
                        ObjFrmInicio.CboCompania.ValueMember = "StrIdCompania"

                        'Cargar consultas
                        ObjFrmInicio.Cboconsulta.DataSource = dt
                        ObjFrmInicio.Cboconsulta.DisplayMember = "StrIdCompania"
                        ObjFrmInicio.Cboconsulta.ValueMember = "StrIdCompania"
                        ObjFrmInicio.TxtCompania.Text = ObjFrmInicio.CboCompania.SelectedValue
                        ObjFrmInicio.Refresh()
                        Cl_FuncionesForms.CentrarForma(ObjFrmInicio)
                        Dim StringConexAdo As String = Cl_EjecutarSQL.StringConeccionCia(Cl_VariablesGlobales.rutaBaseCompania)
                    Catch ex As Exception
                        Cl_FuncionesForms.MensajeCritico("Problemas con el archivo de configuración")
                        End
                    End Try
                Else
                    Cl_FuncionesForms.MensajeCritico("El archivo de base de datos: " & Archivoconfig1 & " no existe")
                    End
                End If
            Else
                Cl_FuncionesForms.MensajeCritico("No se encuentra la Ruta de la base de Datos en el archivo de configuración: " & vbCrLf & My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro)
                End
            End If
        Else
            Cl_FuncionesForms.MensajeCritico("No se encuentra el archivo de configuración: " & vbCrLf & My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro)
            End
        End If
    End Sub

    ''' <summary>
    ''' Ingresar a la compañia
    ''' </summary>
    ''' <param name="Idcompañia"></param>
    ''' <remarks></remarks>
    Public Sub Ingresar(ByVal Idcompañia As String)
        Dim posicion As Integer
        Dim registro As DataRowView
        Dim ClaveAcceso As String
        Dim NitEmpresa As String
        Try
            posicion = Lector.Find("StrIdCompania", Idcompañia)
            If posicion > -1 Then
                Lector.Position = posicion
                registro = Lector.Current
                NitEmpresa = registro.Item("StrNit")
                'ClaveAcceso = Cl_FuncionesTexto.Encripta(NitEmpresa & Idcompañia)
                ClaveAcceso = ObtenerRUC()
                'desarrollo If ClaveAcceso = ObjFrmInicio.txtClave.Text Or ObjFrmInicio.txtClave.Text = "JK" Then
                If ClaveAcceso = ObjFrmInicio.txtClave.Text Then
                    ObjFrmInicio.Timer1.Enabled = False
                    ObjFrmInicio.Hide()
                    Dim frmprogramas As New FrmRegistrarProgramas
                    Cl_VariablesGlobalesRegistro.IdCompania = Idcompañia
                    FrmRegistrarProgramas.Show()
                Else
                    'ObjFrmInicio.txtClave.Text = ClaveAcceso
                    Cl_FuncionesForms.MensajeCritico("La clave es inválida")
                    ObjFrmInicio.txtClave.Focus()
                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Public Sub Crearcompania()
        Dim ObjCC As New FrmNuevaCompania
        ObjCC.Show()
        ObjFrmInicio.Close()
    End Sub


    Private Function ObtenerRUC() As String
        Dim ruc As String = "0"
        Dim cmd As New Cl_EjecutarSQL
        ruc = cmd.SelectSqlStringOLDB("select StrRUC from TBlRUC")
        Return ruc

    End Function


End Class
