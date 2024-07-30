Option Explicit On
'Option Strict On
Imports System.Threading
Imports System.Globalization
Imports HgiLibrerias
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports LibreriaGlobalHGInet.HgiNet.Controladores
Imports LibreriaGlobalHGInet.Funciones
Imports LibreriaGlobalHGInet.Error
Imports System.Data.Sql
Imports LibreriaGlobalHGInet.General
Imports LibreriaGlobalHGInet.Enumerables.ValidacionesLicencia
Imports LibreriaGlobalHGInet.RegistroLog

''' <summary>
''' Clase controladora del FrmClave
''' </summary>
''' <remarks></remarks>
Public Class Ctrl_FrmClave
    'variables de la clase
    'Public FormaClave As frmClave
    Dim Versiones As New Cl_Versiones(Cl_VariablesGlobales.objfrmClave)
    Public Shared Permisos As CL_Permisos = New CL_Permisos()

    Public sql As String = ""
    Public Archivoconfig As String = "Error"
    Public dt As DataTable
    Public Lector As BindingSource
    Public NitEmpresa() As String
    Public Shared TrdEliminaAuditoria As Thread


    Public Sub New(ByRef oforma As frmClave)
        'Cl_VariablesGlobales.objfrmClave = oforma
    End Sub
    ''' <summary>
    ''' Carga todas las variables globales de la aplicacion
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub PropiedadesAplicacion()
        'Validar que el archivo de registro exita y leerlo
        Try
            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, False) Then
                Archivoconfig = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 1)
                If Archivoconfig <> "Error" Then
                    Cl_VariablesGlobales.objfrmClave.txtUsuario.Text = Cl_Funciones.UsuarioWindows
                    'valida el modo control del serial




                    Try
                        Cl_VariablesGlobales.ModoControlSerial = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 9)
                    Catch ex As Exception
                        Cl_VariablesGlobales.ModoControlSerial = "0"
                    End Try

					If Cl_VariablesGlobales.ModoControlSerial = 3	Then
						Cl_VariablesGlobales.ModoControlSerial = 0
						Cl_VariablesGlobales.ModoHGIPrint = 1
					End If

                    'Validar que exista el archivo
                    If Cl_FuncionesArchivos.ValidarArchivo(Archivoconfig & Cl_VariablesGlobales.archivoDatosCia, False) Then
                        Try
                            Cl_VariablesGlobales.rutaBaseCompania = Archivoconfig
                            Dim cmd As New Cl_EjecutarSQL(2)

                            If Cl_VariablesGlobales.ModoControlSerial = 2 Or Cl_VariablesGlobales.ModoControlSerial = 4 Then
                                NitEmpresa = Cl_VariablesGlobales.objfrmClave.txtUsuario.Text.Split("_")
								If Cl_VariablesGlobales.ModoControlSerial = 4
									Cl_VariablesGlobales.ModoControlSerial = 2
									Cl_VariablesGlobales.ModoHGIPrint = 0
								Else
									Cl_VariablesGlobales.ModoHGIPrint = 1
								End If
								
                            End If


                            'Cargar compañias
                            sql = "SELECT TblCompanias.StrIdCompania" & vbCrLf
                            sql += ",TblCompanias.IntCodLicencia" & vbCrLf
                            sql += ",TblCompanias.StrCompania" & vbCrLf
                            sql += ",TblCompanias.StrServidor" & vbCrLf
                            sql += ",TblCompanias.StrBaseDatos" & vbCrLf
                            sql += ",TblCompanias.intAutenticacion" & vbCrLf
                            'sql += ",TblCompanias.StrUsr" & vbCrLf
                            'sql += ",TblCompanias.StrPwd" & vbCrLf
                            sql += ",TblCompanias.StrNit" & vbCrLf
                            sql += ",TblProgramas.IntIdPrograma" & vbCrLf
                            sql += ",TblProgramas.IdAplicacion" & vbCrLf
                            sql += ",TblProgramas.IdEdicion" & vbCrLf
                            sql += ",TblProgramas.IntNroCompanias" & vbCrLf
                            sql += ",TblProgramas.IntNroEmpresas" & vbCrLf
                            sql += "From TblCompanias" & vbCrLf
                            sql += "INNER JOIN TblProgramas" & vbCrLf
                            sql += "ON TblCompanias.StrIdCompania = TblProgramas.StrIdCompania " & vbCrLf
                            sql += "Where IdAplicacion=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
                            'sql += "And TblCompanias.intActiva=1" & vbCrLf
                            If Cl_VariablesGlobales.ModoControlSerial = 2 Then
                                sql += "And TblCompanias.StrNit ='" & NitEmpresa(0) & "'" & vbCrLf
                            End If
                            sql += "ORDER BY TblCompanias.intActiva Desc" & vbCrLf
                            sql += ",TblCompanias.StrIdCompania" & vbCrLf
                            dt = cmd.SelectSqlOLEDB(sql)

                            'Validar que hayan compañias registradas en el archivo de compañias
                            If dt.Rows.Count > 0 Then
                                Lector = New BindingSource
                                Lector.DataSource = dt
                                With Cl_VariablesGlobales.objfrmClave


                                    .CboCompania.DataSource = dt
                                    .CboCompania.DisplayMember = "StrCompania"
                                    .CboCompania.ValueMember = "StrIdCompania"
                                    'Cargar consultas
                                    .Cboconsulta.DataSource = dt
                                    .Cboconsulta.DisplayMember = "StrIdCompania"
                                    .Cboconsulta.ValueMember = "StrIdCompania"
                                    .TxtCompania.Text = .CboCompania.SelectedValue
                                    Cl_Versiones.Forma = Cl_VariablesGlobales.objfrmClave

                                    Cl_Versiones.EstablecerAplicacion(Cl_VariablesGlobales.IdAplicativo, dt.Rows(0).Item("IdEdicion"))


                                    .LblServidor.Text = "Servidor Sql: " & dt.Rows(0).Item("StrServidor") & "--Base Datos:" & dt.Rows(0).Item("StrBaseDatos")
                                    .LblIdentificacion.Text = dt.Rows(0).Item("StrNit")

                                    .LblAutorizadoA.Text = dt.Rows(0).Item("StrCompania")
                                    .Refresh()
                                End With
                                Cl_FuncionesForms.CentrarForma(Cl_VariablesGlobales.objfrmClave)
                                Dim StringConexAdo As String = Cl_EjecutarSQL.StringConeccionCia(Cl_VariablesGlobales.rutaBaseCompania)
                                Me.EstablecerParametrosConexion(Cl_VariablesGlobales.objfrmClave.TxtCompania.Text)
                            Else
                                'se hace control para si es cloud no muestre el mensaje de que no hay compañias registradas
                                If Cl_VariablesGlobales.ModoControlSerial <> 2 Then
                                    If Cl_FuncionesForms.MensajeInterrogacion("No existen compañias registradas, Desea registrarlas ahora?", True) = DialogResult.Yes Then
                                        Cl_FuncionesArchivos.AbrirArchivo(My.Application.Info.DirectoryPath & "\HgiRegistro.exe")
                                        'End
                                    Else
                                        'End
                                    End If
                                End If

                            End If
                        Catch ex As Exception
                            Cl_FuncionesForms.MensajeError("Problemas con el archivo de configuración")
                            'End
                        End Try
                    Else
                        Cl_FuncionesForms.MensajeError("El archivo de base de datos: " & Archivoconfig & " no existe")
                        'End
                    End If
                Else
                    Cl_FuncionesForms.MensajeError("No se encuentra la Ruta de la base de Datos en el archivo de configuración: " & vbCrLf & My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro)
                    'End
                End If
            Else
                Cl_FuncionesForms.MensajeError("No se encuentra el archivo de configuración: " & vbCrLf & My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro)
                'End
            End If
            If Cl_VariablesGlobales.ModoControlSerial = 2 Then
                Cl_VariablesGlobales.objfrmClave.BtnRegistrar.Visible = False
            End If

        Catch ex As Exception

            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' Ingreso a a la aplicación
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub IngresarAplicacion()
        Dim clave As String
        Dim sql As String
        Dim dt As DataTable
        Dim IntLicencia As Integer


        Try

            Cl_VariablesGlobales.BarraProgresoMensaje1 = "Validando Cambios"
            Cl_Funciones.PararBarraProgreso()

            HGIDataMigraciones.Migracion.ValidarCambios(Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.ServidorSQL, Cl_VariablesGlobales.BaseDatosSql, Cl_VariablesGlobales.UsrSql, Cl_VariablesGlobales.PwdSql, Cl_VariablesGlobales.IdAplicativo, Cl_VariablesGlobales.IdEdicion, Cl_VariablesGlobales.objfrmClave.txtUsuario.Text, Cl_VariablesGlobales.ModoControlSerial)

            Dim cmd As New Cl_EjecutarSQL(1)
            Dim cmdCia As New Cl_EjecutarSQL(2)
            'Validar que el registro no sea adulterado.
            If Not Cl_Versiones.ValidarRegistroProducto Then
                'Cl_FuncionesForms.MensajeError("El registro del producto no ha pasado la validación, es posible que hayan manipulado el archivo de registro," & _
                '                             "Adulterando los valores licenciados, favor verificar la configuración de la compañía o comuníquese con nuestro " & _
                '                             "servicio técnico para validar el error")
                'End
            End If
            IntLicencia = cmdCia.SelectSqlOLDBInt("Select IntCodLicencia From TblCompanias Where StrIdCompania = '" & Cl_VariablesGlobales.objfrmClave.TxtCompania.Text & "'")
            If Not Cl_Versiones.ValidarNroCompanias(IntLicencia) Then
                'Cl_FuncionesForms.MensajeError("El Numero de Compañias no esta soportado en la licencia")
                Cl_FuncionesForms.MensajeCritico("El Número de Compañías no está soportado en la licencia")
                'End
                Exit Sub
            End If


            If Not Cl_Versiones.ValidarNroEmpresas(0) Then
                Cl_FuncionesForms.MensajeCritico("El Número de Empresas no está soportado en la licencia")
                'End
                Exit Sub
            End If





            'Validar que la estación este registrada.
            If Not Cl_Versiones.ValidarEstacion Then
                If Cl_FuncionesForms.MensajeInterrogacion("Esta estación no esta registrada,desea registrarla ahora?", True) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(My.Application.Info.DirectoryPath & "\HgiRegistro.exe")
                    'End
                    Exit Sub
                Else
                    Exit Sub
                End If

            End If

            sql = Cl_Versiones.SqlUsuario(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text)
            'Abrir conexion con el servidor y establecer parametros iniciales
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "Conectándose al servidor: " & Cl_VariablesGlobales.ServidorSQL
            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
            dt = cmd.SelectSql(sql)
            If dt.Columns.Count = 0 Then
                Exit Sub

            End If
            If dt.Rows.Count > 0 Then
                Cl_Funciones.PararBarraProgreso()
                Cl_VariablesGlobales.VersionSQl = cmd.VersionSql

                'Verificar que no haya error en la conexion
                If Not Cl_VariablesGlobales.HayError Then
                Else
                    Cl_VariablesGlobales.HayError = False
                    Exit Sub
                End If

                'Validar Usuario y Clave 
                If dt.Rows(0).Item("EstadoUsuario") = 0 Then
                    Cl_FuncionesForms.MensajeCriticoOk("El usuario Esta Bloqueado")
                    Cl_VariablesGlobales.objfrmClave.txtUsuario.Focus()
                    Exit Sub
                End If
                clave = Cl_SeguridadLocal.DesEncripta(dt.Rows(0).Item("Clave"))
                'Validar Usuario y Clave 
                If clave = Cl_VariablesGlobales.objfrmClave.TxtClave.Text Or Cl_VariablesGlobales.objfrmClave.TxtClave.Text = Cl_Funciones.ClaveSoporte(1) Then
                Else
                    Cl_FuncionesForms.MensajeCriticoOk("El usuario o la contraseña no son válidos")
                    Cl_VariablesGlobales.objfrmClave.txtUsuario.Focus()
                    Exit Sub
                End If

                Cl_VariablesGlobales.EmpresaActual = dt.Rows(0).Item("IntEmpresa")

                'Si la empresa maneja seguridad en contraseñas, se valida la vigencia
                If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntSeguridadContraseñas") = True Then
                    If validarVigencia(dt.Rows(0).Item("StrIdUsuario"), clave) = False Then
                        Exit Sub
                    End If
                End If

                If Cl_VariablesGlobales.IdAplicativo <> 6 Then




                    'Verificar si el ingreso a la aplicación es desde la misma ubicacion de registro leyendo el mismo archivo hginet.dat
                    Dim RutaSistema As Object


                    RutaSistema = cmd.SelectSqlString("Select StrRutaC from TblRegistro", True)

                    If IsDBNull(RutaSistema) Or Cl_VariablesGlobales.ModoControlSerial = 2 Then
                        'Actualizar la ruta del sistema con la ruta nueva
                        cmd.EjecutarSql("Update TblRegistro set StrRutaC='" & Archivoconfig & "'")
                    Else
                        Dim msg2 As String = ""
                        If Not CStr(UCase(RutaSistema)) = UCase(Archivoconfig) Then
                            'Verificar si es usuario administrador
                            If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text) Then
                                msg2 = "El archivo de registro esta siendo direccionado desde diferentes ubicaciones, se presume incumplimiento de los términos" & vbCrLf
                                msg2 += "de la licencia, o reconfiguración del archivo de compañías, desea cambiar la ruta de registro del sistema?" & vbCrLf
                                msg2 += "Desconectará a todos los usuarios activos" & vbCrLf
                                If Cl_FuncionesForms.MensajeInterrogacion(msg2, True) = DialogResult.Yes Then
                                    'Actualizar el estado del usuarios 
                                    Cl_FuncionesBD.DesconectarUsuarios()
                                    'valida si el Nit de la base de datos es la misma del registro en base de datos
                                    If Cl_VariablesGlobales.IdNitEmpresa = cmd.SelectSqlString("Select StrNit from TblRegistro", True) Then
                                        'Actualizar la ruta del sistema con la ruta nueva
                                        cmd.EjecutarSql("Update TblRegistro set StrRutaC='" & Archivoconfig & "'")
                                    Else
                                        msg2 = "No se pudo realizar la actualización del registro." & vbCrLf
                                        msg2 += "Se presume incumplimiento de los términos de la licencia " & vbCrLf
                                        msg2 += "o reconfiguración del archivo de compañías. " & vbCrLf
                                        msg2 += "su licencia esta registrada para el Nit: " & Cl_VariablesGlobales.IdNitEmpresa & " y esta tratando de ingresar al Nit: " & cmd.SelectSqlString("Select StrNit from TblRegistro", True) & vbCrLf
                                        Cl_FuncionesForms.MensajeError(msg2)
                                        Exit Sub

                                    End If

                                Else
                                    Exit Sub
                                End If
                            Else
                                msg2 = "El archivo de registro esta siendo direccionado desde diferentes ubicaciones, se presume incumplimiento de los términos" & vbCrLf
                                msg2 += "de la licencia, o reconfiguración del archivo de compañias, comuniquesé con el administrador del sistema"
                                Cl_FuncionesForms.MensajeError(msg2)
                                'End
                                Exit Sub
                            End If

                        End If
                    End If


                    If Cl_Funciones.ValidarConexionInternet() Then
                        Try

                            ' Valida la licencia del aplicativo en el registro original de HGI por servicio REST.
                            Dim respuesta_lic As RespuestaLicenciamiento = ValidacionLicencia()

                            If respuesta_lic.DatosAdicionales.LicenciaValida = False Then
                                '	Valida si la notificación tiene contenido
                                If respuesta_lic.Notificacion IsNot Nothing Then
                                    Cl_FuncionesForms.MensajeError(respuesta_lic.Notificacion.Mensaje)
                                End If
                            End If
                        Catch ex As Exception

                            RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                            If ex.Message.Contains("Error al establecer la conexión con:") Then
                            Else
                                Cl_FuncionesForms.MensajeCritico(ex.Message)
                            End If

                        End Try
                    End If
                End If


                'Verificar que el usuario que va a ingresar no este ya en el sistema
                If dt.Rows(0).Item("IntEstado") = 0 Then

                Else
                    Dim msg As String
                    msg = "El usuario: " & UCase(dt.Rows(0).Item("StrIdUsuario")) & " Ya ingreso al sistema" & vbCrLf
                    msg += "Fecha: " & dt.Rows(0).Item("FechaI") & vbCrLf
                    msg += "Estación: " & dt.Rows(0).Item("Estacion") & vbCrLf
                    msg += "Desea Bloquear esta sesión e ingresar al sistema?"
                    If Cl_FuncionesForms.MensajeInterrogacion(msg, True) = DialogResult.No Then
                        Exit Sub
                    End If
                    Cl_VariablesGlobales.IngresoBloqueandoUsuario = True
                End If

                'Se valida si es un aplicativo cloud propio de HGI
                '704171 - 704313
                If Cl_VariablesGlobales.ModoControlSerial <> 2 Then
                    'Validar que tenga accesos disponibles y que el usuario no haya ingresado al sistema antes. 
                    If Not Cl_Versiones.ValidarNroConexiones() And Not Cl_VariablesGlobales.IngresoBloqueandoUsuario Then
                        clave = Cl_SeguridadLocal.DesEncripta(Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text, "StrClave"))

                        ' Se valida que el usuario sea administrador y la contraseña sea correcta
                        If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text) Then
                            If clave = Cl_VariablesGlobales.objfrmClave.TxtClave.Text Or Cl_VariablesGlobales.objfrmClave.TxtClave.Text = Cl_Funciones.ClaveSoporte(1) Then

                                DesconectarUsuario()
                                Exit Sub
                            Else
                                Cl_FuncionesForms.MensajeCriticoOk("Ha sobrepasado el número de accesos licenciados para esta estación." & vbCrLf & vbCrLf & "Por favor ingrese con un usuario administrador y sus respectivas credenciales para liberar los accesos.")
                                Exit Sub
                            End If
                        Else
                            'Cl_FuncionesForms.MensajeCritico("Ha sobrepasado el número de accesos licenciados para esta estación, favor comuníquese con el administrador del sistema")
                            Cl_FuncionesForms.MensajeCriticoOk("Ha sobrepasado el número de accesos licenciados para esta estación, favor comuníquese con el administrador del sistema")
                            Exit Sub
                        End If

                    End If

                Else
                    Dim NroAccesosSerial As Integer = Cl_Versiones.ObtenerAccesosSerial()
                    sql = Cl_Versiones.SqlUsuariosConectados(False)
                    'Se crean Datatable para guardar informacion del princiapl dt, cuando ejecuta el sql resetea el dt
                    Dim dt2 As DataTable
                    Dim dt3 As DataTable
                    dt3 = dt.Copy
                    dt2 = cmd.SelectSql(sql)
                    Dim Validar_conexion As Boolean = False

                    If dt2.Rows.Count > 0 And dt2.Rows.Count >= NroAccesosSerial Then

                        Dim DtUsuSele As DataTable = New DataTable

                        Try
                            Try
                                DtUsuSele = dt2.Select("strIdUsuario =" & "'" & Cl_VariablesGlobales.objfrmClave.txtUsuario.Text & "'").CopyToDataTable
                            Catch ex As Exception

                            End Try

                            If DtUsuSele.Rows.Count > 0 Then
                                Dim msg As String
                                msg = "El usuario:" & DtUsuSele.Rows(0).Item("StrIdUsuario") & " Ya ingreso al sistema" & vbCrLf
                                'msg += "Fecha: " & DtUsuSele.Rows(0).Item("DatUaAd") & vbCrLf
                                'msg += "Estación: " & DtUsuSele.Rows(0).Item("StrEstacionAd") & vbCrLf
                                msg += "Desea Bloquear esta sesión e ingresar al sistema?"
                                If Cl_FuncionesForms.MensajeInterrogacion(msg, True) = DialogResult.No Then
                                    Exit Sub
                                End If
                                Cl_Versiones.ResetearEstaciones(False)
                                Cl_VariablesGlobales.IngresoBloqueandoUsuario = True
                            Else
                                clave = Cl_SeguridadLocal.DesEncripta(Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text, "StrClave"))
                                ' Se valida que el usuario sea administrador y la contraseña sea correcta
                                If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text) Then


                                    If clave = Cl_VariablesGlobales.objfrmClave.TxtClave.Text Or Cl_VariablesGlobales.objfrmClave.TxtClave.Text = Cl_Funciones.ClaveSoporte(1) Then
                                        DesconectarUsuario()
                                        Exit Sub
                                    Else
                                        Cl_FuncionesForms.MensajeCriticoOk("Ha sobrepasado el número de accesos licenciados para esta estación." & vbCrLf & vbCrLf & "Por favor ingrese con un usuario administrador y sus respectivas credenciales para liberar los accesos.")
                                        Exit Sub
                                    End If

                                Else
                                    'Cl_FuncionesForms.MensajeCritico("Ha sobrepasado el número de accesos licenciados para esta estación, favor comuníquese con el administrador del sistema")
                                    Cl_FuncionesForms.MensajeCriticoOk("Ha sobrepasado el número de accesos licenciados para este aplicativo, favor comuníquese con el administrador del sistema")
                                    Exit Sub
                                End If

                            End If
                        Catch ex As Exception

                        End Try
                    Else
                        dt = dt3.Copy
                    End If

                End If

                'Iniciar Variables
                Cl_VariablesGlobales.Usuario.Usuario = dt.Rows(0).Item("StrIdUsuario")
                'Cl_VariablesGlobales.Usuario.Pwd1 = clave

                'Cl_VariablesGlobales.Usuario.Usuario = dt.Rows(0).Item("StrIdUsuario")
                'Cl_VariablesGlobales.UsuarioPwd = clave
                Cl_VariablesGlobales.EmpresaActual = dt.Rows(0).Item("IntEmpresa")
                Dim PEmpresas As String
                PEmpresas = Cl_Versiones.PermisosEmpresa()

                If PEmpresas <> "NO" Then
                    Dim CodPEmpresas() As String = PEmpresas.Split(",")
                    Dim PermisoEmpresa As Boolean
                    Dim i As Integer
                    ' CodPEmpresas.Length
                    For i = 0 To CodPEmpresas.Length - 1
                        If Cl_VariablesGlobales.EmpresaActual = CInt(Replace(CodPEmpresas(i), "'", "")) Then
                            PermisoEmpresa = True
                        End If

                    Next
                    If PermisoEmpresa = False Then
                        Cl_VariablesGlobales.EmpresaActual = CInt(Replace(CodPEmpresas(0), "'", ""))
                    End If


                End If

                Cl_VariablesGlobales.AgnoActual = dt.Rows(0).Item("IntAno")
                Cl_VariablesGlobales.PeriodoActual = dt.Rows(0).Item("IntPeriodo")
                Cl_VariablesGlobales.ValorUVT = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntUVT")
                Try
                    Cl_VariablesGlobales.ModoActual = dt.Rows(0).Item("Modo")
                Catch ex As Exception

                End Try
                If Cl_FuncionesBD.EmpresaValidaApl(Cl_VariablesGlobales.EmpresaActual) = 0 Then
                    Cl_FuncionesForms.MensajeCritico("Empresa " & Cl_VariablesGlobales.EmpresaActual & " No Configurada para el Aplicativo")
                    Exit Sub
                End If




                'Cl_VariablesGlobales.MesActual = dt.Rows(0).Item("IntMes")
                'Mes = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntMes")
                Try

                    Cl_VariablesGlobales.MesActual = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntMes")

                Catch ex As Exception

                End Try

                '[731363]
                If Cl_FuncionesBD.GetEmpresaCampoBoolean("bitEliminaAuditoria") And Cl_VariablesGlobales.IdAplicativo < 23 Then
                    TrdEliminarAuditoria()
                End If

                If ValidaCopia(Cl_VariablesGlobales.Usuario.Usuario) Then

                    'Registrar ingreso a la aplicacion
                    Cl_Versiones.RegistrarIngresoAplicación()


                    'Establece parametrso app
                    Versiones.SetParametrosApliacion()
                    Cl_FuncionesBD.CrearTriggersBlBd()
					'750721 - Se agrega que actualice las vistas siempre que se ingrese
					'2024.1 Rev.2 se quita esti porque migracion ya tiene el proceso para actualizar las vistas
					'Cl_FuncionesBD.TrCreaQryBd(True)



                    Cl_VariablesGlobales.objfrmClave.Timer1.Enabled = False
                    'ObjfrmClave.FrmPpal1.TopMost = True
                    'ObjfrmClave.FrmPpal1.ShowDialog()
                    Cl_VariablesGlobales.objfrmClave.Dispose()
                    Cl_VariablesGlobales.objfrmClave.Hide()
                    Cl_VariablesGlobales.objfrmClave.Close()
                    Cl_VariablesGlobales.FormaPpal.ShowDialog()
                Else
                End If
            Else
                    Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("El usuario o la contraseña no son válidos")
                Cl_VariablesGlobales.objfrmClave.txtUsuario.Focus()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' Carga la versión del Sistema
    ''' </summary>
    ''' <param name="Idcompañia"></param>
    ''' <remarks></remarks>
    Public Sub CargarVersion(ByVal Idcompañia As Integer)
        Dim IdAplicacion As Integer
        Dim IdEdicion As Integer
        Dim posicion As Integer
        Dim registro As DataRowView
        Try
            posicion = Lector.Find("StrIdCompania", Idcompañia)
            If posicion > -1 Then
                Lector.Position = posicion
                registro = Lector.Current
                IdAplicacion = registro.Item("IdAplicacion")
                IdEdicion = registro.Item("IdEdicion")
                Cl_VariablesGlobales.Idprograma = registro.Item("IntIdPrograma")
                Cl_VariablesGlobales.IdAplicativo = registro.Item("IdAplicacion")
                Cl_VariablesGlobales.IdEdicion = registro.Item("IdEdicion")
                Cl_VariablesGlobales.IdNitEmpresa = registro.Item("StrNit")
                Cl_VariablesGlobales.IdLicencia = registro.Item("IntCodLicencia")
                Cl_VariablesGlobales.DatLic = Cl_Versiones.DatosLicencia(Idcompañia, IdAplicacion)




                Cl_Versiones.Forma = Cl_VariablesGlobales.objfrmClave
                Cl_Versiones.EstablecerAplicacion(IdAplicacion, IdEdicion)
                Cl_VariablesGlobales.objfrmClave.LblServidor.Text = "Servidor SQL: " & registro.Item("StrServidor") & " --Base Datos:" & registro.Item("StrBaseDatos")
                Cl_VariablesGlobales.objfrmClave.LblIdentificacion.Text = registro.Item("StrNit")

                Cl_VariablesGlobales.objfrmClave.LblAutorizadoA.Text = registro.Item("StrCompania")
                'Establecer parámetros de la aplicación -Servidor - Base de Datos  - Autenticación
                Me.EstablecerParametrosConexion(registro.Item("StrIdCompania").ToString)



            Else

                Cl_FuncionesForms.MensajeAdvertencia("Font was not found.")
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' Establecer parámetos de conexióon
    ''' </summary>
    ''' <param name="Idcompañia"></param>
    ''' <remarks></remarks>
    Public Sub EstablecerParametrosConexion(ByVal Idcompañia As String)
        Dim posicion As Integer = Lector.Find("StrIdCompania", Idcompañia)
        Dim registro As DataRowView
        Try
            If posicion > -1 Then
                Lector.Position = posicion
                registro = Lector.Current
                Cl_VariablesGlobales.Compania = Idcompañia
                Try
                    Cl_VariablesGlobales.ServidorSQL = registro.Item("StrServidor")
                Catch ex As Exception

                End Try
                Try
                    Cl_VariablesGlobales.BaseDatosSql = registro.Item("StrBaseDatos")
                    Cl_VariablesGlobales.TablaAU1 = "SysAudit"
                    Cl_VariablesGlobales.BaseDatosAU = Cl_VariablesGlobales.BaseDatosSql & "AU.Dbo." & Cl_VariablesGlobales.TablaAU1

                Catch ex As Exception

                End Try
                Try
                    Cl_VariablesGlobales.ModoAut = registro.Item("IntAutenticacion")
                Catch ex As Exception
                    Cl_VariablesGlobales.ModoAut = 0
                End Try



                ' Try
                'Cl_VariablesGlobales.UsrSql1 = registro.Item("StrUsr")
                'Catch ex As Exception
                'Cl_VariablesGlobales.UsrSql1 = "Hgi"
                'End Try
                'Try
                '    Cl_VariablesGlobales.PwdSql = registro.Item("StrPwd")
                'Catch ex As Exception
                '    Cl_VariablesGlobales.PwdSql = "Hgi"
                'End Try




                Cl_VariablesGlobales.TiempoConexion = 0
            Else
                Cl_FuncionesForms.MensajeCritico("compañia no encontrada.")

            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Function ValidaCopia(ByVal Usuario As String) As Boolean
        Dim DiasValidacion As Integer = 0
        Dim Dias As Integer = 0
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim cmdP As New Cl_EjecutarSQL
        Dim dtP As DataTable = New DataTable()
        Dim Strsql As String = ""


        Try
            If Cl_VariablesGlobales.ModoControlSerial = 2 Then
                Return True
                Exit Function
            End If
            sql = Cl_Versiones.SqlUsuario(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text)
            dt = cmd.SelectSql(sql)

            'Cl_VariablesGlobales.EmpresaActual = dt.Rows(0).Item("IntEmpresa")
            Cl_VariablesGlobales.Usuario.Usuario = Usuario
            Dim Forma As Form = New FrmCopiaSeguridad

            DiasValidacion = Cl_FuncionesBD.GetEmpresaCampoInteger("IntDiasCopia")
            Dias = Cl_FuncionesFecha.DiasEntreFechas(Cl_FuncionesBD.GetFechaUltimaCopia, Date.Now, 0)
            If DiasValidacion > 0 Then
                'Validacion de la fecha de la ultima copia
                If Dias >= DiasValidacion Then

                    Cl_FuncionesForms.MensajeCritico("Favor Realice la Copia de Seguridad, Hace " & Dias & " Días Que no Realiza Este Proceso")

                    'Valida permiso por aplicativo
                    Select Case Cl_VariablesGlobales.IdAplicativo
                        'Administrativo
                        Case 1
                            Try
                                Strsql = CL_Permisos.GetPermisos("10538", 1)
                                dtP = cmdP.SelectSql(Strsql)

                            Catch ex As Exception

                            End Try

                            'Contable
                        Case 2
                            Try
                                Strsql = CL_Permisos.GetPermisos("20538", 1)
                                dtP = cmdP.SelectSql(Strsql)

                            Catch ex As Exception

                            End Try

                            'Nomina
                        Case 3
                            Try
                                Strsql = CL_Permisos.GetPermisos("30538", 1)
                                dtP = cmdP.SelectSql(Strsql)

                            Catch ex As Exception

                            End Try

                            'Pos
                        Case 4
                            Try
                                Strsql = CL_Permisos.GetPermisos("40538", 1)
                                dtP = cmdP.SelectSql(Strsql)

                            Catch ex As Exception

                            End Try

                    End Select

                    If dtP.Rows.Count > 0 Then
                        Forma.ShowDialog()
                    Else
                        Dim Msg As String

                        Msg = "El Usuario no cuenta con los permisos para hacer la copia de seguridad." & vbCrLf
                        Msg += "Para ingresar es necesario realizar este Proceso." & vbCrLf & vbCrLf
                        Msg += "Favor contacte el administrador del sistema"
                        Cl_FuncionesForms.MensajeCritico(Msg)
                    End If

                    Return False
                    Exit Function
                End If
                Return True
            End If
            Return True
        Catch ex As Exception
            Throw ex
        End Try

    End Function

    ''' <summary>
    ''' Valida la licencia del aplicativo en el registro original de HGI por servicio REST.
    ''' </summary>
    ''' <returns></returns>
    Public Function ValidacionLicencia() As RespuestaLicenciamiento

        Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
        Dim respuesta_licencia As RespuestaLicenciamiento = New RespuestaLicenciamiento()
        Dim cmd_lic As New Cl_EjecutarSQL(2)

        Dim pin_estacion As String

        'Obtiene el pin de la estación..
        pin_estacion = Cl_Versiones.PinEstacion(Cl_VariablesGlobales.IdAplicativo)

        'SE DEBE OBTENER LA INFORMACIÓN DEL DAT EN TBLPROGRAMAS CAMPOS StrValidacionCRM (fecha vencimiento validación.)- StrUltVerificacionCRM (fecha de la última verificación)
        '	Obtiene los datos de la estación.
        sql = "SELECT * FROM TblLicencias" & vbCrLf
        sql += "INNER JOIN TblProgramas  On TblProgramas.IntIdPrograma = TblLicencias.IntIdPrograma" & vbCrLf
        sql += "WHERE StrPIN='" & pin_estacion & "'" & vbCrLf

        If Cl_VariablesGlobales.ModoControlSerial = 2 Then
            sql += "And tblprogramas.stridcompania='" & Cl_VariablesGlobales.Compania & "'" & vbCrLf
        Else
            sql += "And tblprogramas.stridcompania='" & 1 & "'" & vbCrLf
        End If

        Dim dt_TblLicencias As DataTable = cmd_lic.SelectSqlOLEDB(sql)

        Dim realiza_validacion As Boolean = True

        Try
            'valida si se debe realizar la consulta de la licencia (True: consulta - False: no consulta)
            realiza_validacion = clase_licenciamiento.VerificarLicencia(dt_TblLicencias.Rows(0).Item("StrUltValidacion").ToString(), dt_TblLicencias.Rows(0).Item("StrVigenciaValidacion").ToString(), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.IdAplicativo)
        Catch ex As Exception
            Try
                RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
            Catch ex_log As Exception
            End Try

            Throw ex
        End Try

        'Si debe validar, construye el objeto de envío y consume el api
        If realiza_validacion Then



            Dim objeto_peticion As Peticion = New Peticion()
            Dim objeto_licencia As ValidarLicencia = New ValidarLicencia()

            '***************************************** VALIDACIÓN LICENCIA DESDE HGI ***************************************** 
            Try
                '	Datos de la petición principal.
                objeto_peticion.CodigoAplicativo = Cl_VariablesGlobales.DatLic.Aplicativo
                objeto_peticion.IdentificacionEmpresa = Cl_VariablesGlobales.IdNitEmpresa
                objeto_peticion.PinEstacion = pin_estacion
                objeto_peticion.EdicionAplicativo = Cl_VariablesGlobales.DatLic.Edicion

                '	Datos de la licencia.
                objeto_licencia.CodigoAplicativo = Cl_VariablesGlobales.DatLic.Aplicativo
                objeto_licencia.EdicionAplicativo = Cl_VariablesGlobales.DatLic.Edicion
                objeto_licencia.FechaConsulta = Fecha.GetFecha
                objeto_licencia.IdentificacionEmpresa = Cl_VariablesGlobales.IdNitEmpresa
                objeto_licencia.NumeroCiasRegistro = Cl_VariablesGlobales.DatLic.Companias
                objeto_licencia.PinEstacion = pin_estacion
                objeto_licencia.SerialAplicativo = Cl_VariablesGlobales.DatLic.SerialAplicacion

                objeto_licencia.NumeroAccesos = dt_TblLicencias.Rows(0).Item("IntNroAccesos")

                Try

                    If Not String.IsNullOrEmpty(dt_TblLicencias.Rows(0).Item("StrCodigoActivacion")) Then
                        objeto_licencia.SerialEstacion = dt_TblLicencias.Rows(0).Item("StrCodigoActivacion")
                    Else
                        objeto_licencia.SerialEstacion = Cl_Versiones.SerialEstacion(pin_estacion, Cl_VariablesGlobales.DatLic.Licencia, Cl_VariablesGlobales.DatLic.Identificacion, Cl_VariablesGlobales.DatLic.Aplicativo, Cl_VariablesGlobales.DatLic.Edicion,
                    Cl_VariablesGlobales.DatLic.Companias, Cl_VariablesGlobales.DatLic.Empresas, Cl_VariablesGlobales.DatLic.Estaciones, Cl_VariablesGlobales.DatLic.Accesos)

                        If String.IsNullOrEmpty(objeto_licencia.SerialEstacion) Then
                            Throw New ApplicationException("Serial de Activación no encontrado.")
                        End If
                    End If

                Catch ex As Exception
                    Try
                        RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                    Catch ex_log As Exception
                    End Try

                    Throw New ApplicationException(String.Format("Error al obtener el serial de activación de la estación. {0}", ex.Message))
                End Try

                objeto_licencia.Version = Cl_Funciones.VersionApl(My.Application.Info, 0) 'My.Application.Info.Version.Major & My.Application.Info.Version.Minor & My.Application.Info.Version.Build & My.Application.Info.Version.Revision

                '	Datos del SQL
                Dim datos_sql As Sql = New Sql()

                Try
                    'Obtiene la información del servidor sql
                    Dim clase_server As ServerConexiones = New ServerConexiones()
                    Dim data_sql As List(Of Propiedad) = clase_server.ObtenerDataServer(Cl_VariablesGlobales.ServidorSQL, Cl_VariablesGlobales.UsrSql, Cl_VariablesGlobales.PwdSql, "", Cl_VariablesGlobales.ModoAut)

                    datos_sql.Instancia = Cl_VariablesGlobales.ServidorSQL
                    datos_sql.Nombre = Cl_VariablesGlobales.BaseDatosSql
                    datos_sql.InfoPropiedades = data_sql

                Catch ex As Exception
                    Try
                        RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                    Catch ex_log As Exception
                    End Try

                    datos_sql.Notificacion = ex.Message
                End Try

                objeto_licencia.Sql = datos_sql

                Try
                    objeto_licencia.Impresoras = Cl_Impresoras.GetInfoImpresoras()
                Catch ex As Exception
                    Try
                        RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                    Catch ex_log As Exception
                    End Try
                End Try

                Try
                    objeto_licencia.InfoSistemaOperativo = InfoConfiguracionServer.GetOsInfo()
                Catch ex As Exception
                    Try
                        RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                    Catch ex_log As Exception
                    End Try
                End Try

                Try
                    objeto_licencia.Frameworks = InfoConfiguracionServer.Frameworks()
                Catch ex As Exception

                End Try


                '	Metódo para el consumo de la api de validación de la licencia.
                Try
                    respuesta_licencia = clase_licenciamiento.ValidarLicencia(objeto_peticion, objeto_licencia, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))
                Catch ex As Exception
                    Try
                        RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                    Catch ex_log As Exception
                    End Try

                    Throw ex
                End Try

                'llave para la encripción de las fechas de actualización para el dat
                Dim llave_maestra As String = String.Format("{0}#{1}", LibreriaGlobalHGInet.HgiNet.Aplicativo.ObtenerNombreAplicacion(Cl_VariablesGlobales.IdAplicativo).Replace(" ", ""), Cl_VariablesGlobales.IdNitEmpresa)

                'si la licencia no es valida,se valida el tipo de bloqueo para actualizar el dat.
                'si la licencia es valida, actualiza las fechas en la estación (TblLicencias)

                'Valida el tipo de bloqueo generado, para la respectiva actualización de datos en el .dat
                If respuesta_licencia.ValidacionBloqueo.GetHashCode() = TipoBloqueo.Licencia.GetHashCode() Then
                    'Actualiza el campo StrSerialAplicacion en 0 
                    'Actualiza los campos StrValidacionCrm y StrUltVerificacionCrm con fecha anterior a la fecha actual en TblProgramas.

                    Dim fecha_inferior As String = Seguridad.Encriptar(Fecha.GetFecha().Date.AddDays(-1).ToString(Fecha.formato_fecha_hginet), llave_maestra)

                    'ACTUALIZA LAS FECHAS DE VALIDACIÓN EN EL DAT.
                    sql = "UPDATE TblProgramas" & vbCrLf
                    sql += "SET StrSerialAplicacion='" & 0 & "'" & vbCrLf
                    sql += ",StrValidacionCrm='" & fecha_inferior & "'" & vbCrLf
                    sql += ",StrUltVerificacionCrm='" & fecha_inferior & "'" & vbCrLf
                    sql += "WHERE IntIdPrograma=" & Cl_VariablesGlobales.Idprograma & "" & vbCrLf

                    If Cl_VariablesGlobales.ModoControlSerial = 2 Then
                        sql += "And tblprogramas.stridcompania='" & Cl_VariablesGlobales.Compania & "'" & vbCrLf
                    Else
                        sql += "And tblprogramas.stridcompania='" & 1 & "'" & vbCrLf
                    End If

                    cmd_lic.EjecutarSqlOldb(sql)

                ElseIf respuesta_licencia.ValidacionBloqueo.GetHashCode() = TipoBloqueo.Estacion.GetHashCode() Then
                    'Actualiza el campo StrCodigoActivacion en 0 
                    'Actualiza los campos StrUltValidacion y StrVigenciaValidacion con fecha anterior a la fecha actual en TblLicencias.
                    'Encripción de la fecha de la última verificación.

                    Dim fecha_inferior As String = Seguridad.Encriptar(Fecha.GetFecha().Date.AddDays(-1).ToString(Fecha.formato_fecha_hginet), llave_maestra)

                    'ACTUALIZA LAS FECHAS DE VALIDACIÓN EN EL DAT.
                    sql = "UPDATE TblLicencias" & vbCrLf
                    sql += "SET StrCodigoActivacion='" & 0 & "'" & vbCrLf
                    sql += ",StrUltValidacion='" & fecha_inferior & "'" & vbCrLf
                    sql += ",StrVigenciaValidacion='" & fecha_inferior & "'" & vbCrLf
                    sql += "WHERE StrPIN='" & pin_estacion & "'" & vbCrLf
                    cmd_lic.EjecutarSqlOldb(sql)


                Else
                    'Encripción de la fecha de la última verificación.
                    Dim fecha_validacion As String = Seguridad.Encriptar(Fecha.GetFecha().Date.ToString(Fecha.formato_fecha_hginet), llave_maestra)

                    'Constuye la fecha de vigencia de la validación de licencia.
                    Dim fecha_validacion_nueva As Date = Fecha.GetFecha().AddMonths(1)
                    fecha_validacion_nueva = New DateTime(fecha_validacion_nueva.Year, fecha_validacion_nueva.Month, 1)

                    'Encripción de la fecja de la vigencia de la validación de la licencia.
                    Dim vigencia_validacion As String = Seguridad.Encriptar(fecha_validacion_nueva.Date.ToString(Fecha.formato_fecha_hginet), llave_maestra)

                    'ACTUALIZA LAS FECHAS DE VALIDACIÓN EN EL DAT.
                    sql = "UPDATE TblLicencias" & vbCrLf
                    sql += "SET StrUltValidacion='" & fecha_validacion & "'" & vbCrLf
                    sql += ",StrVigenciaValidacion='" & vigencia_validacion & "'" & vbCrLf
                    sql += "WHERE StrPIN='" & pin_estacion & "'" & vbCrLf
                    cmd_lic.EjecutarSqlOldb(sql)

                End If


            Catch ex As Exception
                Try
                    RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
                Catch ex_log As Exception
                End Try

                Throw ex
            End Try

            EnvioConfiguracion()

        Else

            Dim objeto_peticion As InformacionAdicional = New InformacionAdicional()
            objeto_peticion.LicenciaValida = True
            respuesta_licencia.DatosAdicionales = objeto_peticion
        End If

        ValidarRegistroServidor()
        Return respuesta_licencia

    End Function


    Public Sub ValidarRegistroServidor()
        Try

            Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
            Dim datos_peticion As PeticionServidor = New PeticionServidor()
            Dim respuesta_peticion As InformacionServidor = New InformacionServidor()

            datos_peticion.BaseDatos = Cl_VariablesGlobales.BaseDatosSql
            datos_peticion.CodigoCompania = Cl_VariablesGlobales.Compania.ToString()
            datos_peticion.CodigoLicencia = Cl_VariablesGlobales.IdLicencia.ToString()
            datos_peticion.IdentificacionEmpresa = Cl_VariablesGlobales.IdNitEmpresa
            datos_peticion.Servidor = Cl_VariablesGlobales.ServidorSQL
            datos_peticion.NuevoRegistro = False

            respuesta_peticion = clase_licenciamiento.ValidarRegistroServidor(datos_peticion, Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode))

        Catch ex As Exception
            Try
                RegistroLog.EscribirLog(ex, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
            Catch ex_log As Exception
            End Try

            Throw ex
        End Try
    End Sub



    Public Sub EnvioConfiguracion()
        Try

            Dim clase_licenciamiento As Ctl_ValidacionesLicencia = New Ctl_ValidacionesLicencia()
            Dim datos_peticion As PeticionServidor = New PeticionServidor()
            Dim respuesta_peticion As Boolean


            Dim Archivoconfig1 As String = Cl_Funciones.LeerArchConfiguracion(My.Application.Info.DirectoryPath & Cl_VariablesGlobales.archivoDeRegistro, 1)
            Archivoconfig1 = Archivoconfig1 & Cl_VariablesGlobales.archivoDatosCia

            respuesta_peticion = clase_licenciamiento.ProcesarArchivoDat(Cl_Funciones.ObtenerUrlPS(1, LibreriaGlobalHGInet.HgiNet.AmbientesUrl.HGInetLicencia.GetHashCode), Archivoconfig1, Cl_VariablesGlobales.IdNitEmpresa)

        Catch ex As Exception

        End Try
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Function validarVigencia(ByVal PUsuario As String, ByVal PClave As String)
        Dim DTParametros As DataTable = Cl_FuncionesBD.GetTabla("TblParametrosContraseña", Cl_VariablesGlobales.EmpresaActual)
        Dim clave As String = Cl_Seguridad.Encripta(PClave)
        Dim fechaCreacion As Date
        Dim fechaVigencia As Date
        Dim Vigencia As Boolean
        Dim AlertaVigencia As Boolean
        Dim DiasVigencia As Integer
        Dim DiasAlerta As Integer
        Dim DiasDesdeCreacion As Integer
        Dim DiasRestantes As Integer

        If DTParametros.Rows.Count > 0 Then
            Vigencia = DTParametros.Rows(0).ItemArray(5)
            DiasVigencia = DTParametros.Rows(0).ItemArray(6)
            AlertaVigencia = DTParametros.Rows(0).ItemArray(7)
            DiasAlerta = DTParametros.Rows(0).ItemArray(8)
        End If

        If Vigencia = True Then

            'Si la contraseña no se encuentra registrada en TblUsuariosContraseñas, se registra en la tabla
            If Cl_FuncionesBD.GetContraseñaUsuario(clave, PUsuario) = Nothing Then
                Cl_FuncionesBD.GuardarContraseña(clave, PUsuario)
            End If

            'Se busca la fecha de creacion de la clave
            fechaCreacion = Cl_FuncionesBD.GetCampoTablaString("TblUsuariosContraseñas", "DatFechaCreacion", "Where  strclave = '" & clave & "'and StrUsuario = '" & PUsuario & "'" & " ORDER BY DatFechaCreacion DESC")

            'Se calculan los dias que lleva vigente la contraseña
            DiasDesdeCreacion = Cl_FuncionesFecha.DiasEntreFechas(fechaCreacion, Date.Now(), 0)

            If DiasDesdeCreacion >= DiasVigencia Then
                If Cl_FuncionesForms.MensajeOkCancelar("La contraseña expiró, debe cambiarla para poder ingresar al sistema." & vbCrLf & " " & vbCrLf & "¿Quiere cambiar la contraseña?") = DialogResult.OK Then
                    Dim frm As New FrmCambioClave
                    frm.HgiTextBox1.ReadOnly = True
                    frm.HgiTextBox1.Enabled = False
                    frm.TxtUsuario.Text = PUsuario
                    frm.HgiTextBox1.Text = PClave
                    frm.GBRecomendación.Visible = False
                    frm.Show()
                End If

                Return False
            End If

            'Se calculan los dias restantes para el vencimiento de la contraseña
            fechaVigencia = fechaCreacion.AddDays(-(DiasDesdeCreacion - DiasVigencia))
            DiasRestantes = Cl_FuncionesFecha.DiasEntreFechas(fechaCreacion, fechaVigencia, 0)

            If AlertaVigencia = True Then
                If DiasRestantes <= DiasAlerta Then
                    Cl_FuncionesForms.MensajeInforma("Su contraseña expirará en " & DiasRestantes & " días.")
                End If

            End If
        End If
        Return True
    End Function

    Private Sub DesconectarUsuario()
        Dim FrmDesconectar As New FrmDesconectarUsr(Cl_VariablesGlobales.objfrmClave.txtUsuario.Text, 1)

        FrmDesconectar.ShowDialog()
    End Sub

    Public Shared Sub Eliminarauditoria()
        Dim FechaCorte As Date = Date.Now.Date
        Dim permiso As String = ""
        FechaCorte = FechaCorte.AddMonths(-Cl_FuncionesBD.GetEmpresaCampoInteger("IntMesesEliminacionAu"))

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                permiso = "10535"
            Case 2
                permiso = "20535"
            Case 3
                permiso = "30535"
            Case 4
                permiso = "40535"
        End Select

        'Si no tiene permiso para eliminar o de gestion en auditoria no realiza el proceso
        Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, permiso)
        If CBool(Permisos.Eliminar.Tag) = False Then
            TrdEliminaAuditoria.Abort()
        End If

        'Se valida si existe un registro con la fecha actual para no ejecutar el proceso
        If Not IsNothing(Cl_FuncionesBD.GetCampoTablaString("TblAuditoriaEliminacion", "StrUsuario", "WHERE DatFechaInicio = CAST(GETDATE() AS DATE);")) Then
            TrdEliminaAuditoria.Abort()
        End If

        Try
            Cl_FuncionesBD.ActualizaFechaEliminaAuditoria(Date.Now.ToString("yyyy-MM-dd"), 1)
            Cl_FuncionesBD.EliminarAuditoria(FechaCorte.ToString("yyyy-MM-dd"))
            Cl_FuncionesBD.ActualizaFechaEliminaAuditoria(Date.Now.ToString("yyyy-MM-dd"), 2)
        Catch ex As Exception
        End Try

        TrdEliminaAuditoria.Abort()
    End Sub

    Public Shared Sub TrdEliminarAuditoria()
        TrdEliminaAuditoria = New Thread(DirectCast(Sub() Eliminarauditoria(), ThreadStart))
        TrdEliminaAuditoria.IsBackground = True
        TrdEliminaAuditoria.Start()
    End Sub
End Class
