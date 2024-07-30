Imports FworkHgi
Imports LibreriaGlobalHGInet.ObjetosComunes.Licenciamiento
Imports LibreriaGlobalHGInet.RegistroLog
Imports Newtonsoft.Json

Partial Public Class CtrlInterfazCloud


	''' <summary>
	''' Actualiza la lista de Maestros de los servicios del cliente
	''' </summary>
	''' <returns>true</returns>
	Function ActualizarMaestros(Maestros As String, fecha_actualizacion As Date) As Integer
		Dim numero_de_registros_insertados As Integer = 0
		Dim numero_de_registros_actualizados As Integer = 0
		Dim StrSql As String
		Try


			For i = 0 To 10
				Forma.MaestrosDT.Rows(i)("Resultado") = String.Empty
			Next

            Dim Consulta As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of Obj_Maestros_Interfaz)(String.Format("{1}api/InterfazContable/Consultar?Maestros={0}", Maestros, Forma.respuesta_licencia.IP), 1, Forma.respuesta_autenticacion.JwtToken)

            Dim lista_de_maestros As Obj_Maestros_Interfaz = Consulta.GET()
            If Consulta.CodHttp = 500 Then
                Throw New ApplicationException("")
            Else



#Region "TblTiposTercero"
                For Each tipos_tercero As TblTiposTercero In lista_de_maestros.TblTiposTercero

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblTiposTercero (IntIdTipoTercero,StrDescripcion) VALUES ({0},'{1}')", tipos_tercero.IntIdTipoTercero, tipos_tercero.StrDescripcion)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblTiposTercero SET StrDescripcion='{1}' WHERE IntIdTipoTercero={0}", tipos_tercero.IntIdTipoTercero, tipos_tercero.StrDescripcion)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If


                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblTiposTercero") Then
                    Forma.MaestrosDT.Rows(1)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblTerParametro1"
                For Each tipos_tercero As TblTerParametro1 In lista_de_maestros.TblTerParametro1

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblTerParametro1 (StrIdParametro,StrDescripcion) VALUES ({0},'{1}')", tipos_tercero.StrIdParametro, tipos_tercero.StrDescripcion)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblTerParametro1 SET StrDescripcion='{1}' WHERE StrIdParametro={0}", tipos_tercero.StrIdParametro, tipos_tercero.StrDescripcion)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblTerParametro1") Then
                    Forma.MaestrosDT.Rows(2)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblSucursales"
                For Each sucursal As TblSucursales In lista_de_maestros.TblSucursales

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblSucursales (StrIdSucursal,StrDescripcion,IntEstado) VALUES ('{0}','{1}',{2})", sucursal.StrIdSucursal, sucursal.StrDescripcion, sucursal.IntEstado)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblSucursales SET StrDescripcion='{1}',IntEstado ={2}  WHERE StrIdSucursal='{0}'", sucursal.StrIdSucursal, sucursal.StrDescripcion, sucursal.IntEstado)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblSucursales") Then
                    Forma.MaestrosDT.Rows(3)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblCCosto"
                For Each CCosto As TblCCosto In lista_de_maestros.TblCCosto

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblCCosto (StrIdCCosto,StrDescripcion,IntEstado) VALUES ('{0}','{1}',{2})", CCosto.StrIdCCosto, CCosto.StrDescripcion, CCosto.IntEstado)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblCCosto SET StrDescripcion='{1}',IntEstado ={2}  WHERE StrIdCCosto='{0}'", CCosto.StrIdCCosto, CCosto.StrDescripcion, CCosto.IntEstado)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblCCosto") Then
                    Forma.MaestrosDT.Rows(4)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblSubCCosto"
                For Each SubCCosto As TblSubCCosto In lista_de_maestros.TblSubCCosto

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblSubCCosto (StrIdSubCCosto,StrDescripcion,IntEstado) VALUES ('{0}','{1}',{2})", SubCCosto.StrIdSubCCosto, SubCCosto.StrDescripcion, SubCCosto.IntEstado)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblSubCCosto SET StrDescripcion='{1}',IntEstado ={2}  WHERE StrIdSubCCosto='{0}'", SubCCosto.StrIdSubCCosto, SubCCosto.StrDescripcion, SubCCosto.IntEstado)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblSubCCosto") Then
                    Forma.MaestrosDT.Rows(5)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblClases"
                For Each Clases As TblClases In lista_de_maestros.TblClases

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblClases (StrIdClase,StrDescripcion) VALUES ('{0}','{1}')", Clases.StrIdClase, Clases.StrDescripcion)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblClases SET StrDescripcion='{1}' WHERE StrIdClase='{0}'", Clases.StrIdClase, Clases.StrDescripcion)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblClases") Then
                    Forma.MaestrosDT.Rows(6)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblIvas"
                For Each Ivas As TblIvas In lista_de_maestros.TblIvas

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblIvas (IntIdIva,StrDescripcion,intValor,intValor2) VALUES ('{0}','{1}',{2},{3})", Ivas.IntIdIva, Ivas.StrDescripcion, Ivas.intValor, Ivas.intValor2)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblIvas SET StrDescripcion='{1}',intValor={2},intValor2={3} WHERE IntIdIva='{0}'", Ivas.IntIdIva, Ivas.StrDescripcion, Ivas.intValor, Ivas.intValor2)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblIvas") Then
                    Forma.MaestrosDT.Rows(7)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblImpuesto1"
                For Each Impuesto1 As TblImpuesto1 In lista_de_maestros.TblImpuesto1

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblImpuesto1 (IntIdCodigo,StrDescripcion,intValor) VALUES ({0},'{1}',{2})", Impuesto1.IntIdCodigo, Impuesto1.StrDescripcion, Impuesto1.intValor)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblImpuesto1 SET StrDescripcion='{1}',intValor={2} WHERE IntIdCodigo={0}", Impuesto1.IntIdCodigo, Impuesto1.StrDescripcion, Impuesto1.intValor)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblImpuesto1") Then
                    Forma.MaestrosDT.Rows(8)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblRetencionFte"
                For Each RetencionFte As TblRetencionFte In lista_de_maestros.TblRetencionFte

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblRetencionFte (IntIdRetencion,StrDescripcion) VALUES ({0},'{1}')", RetencionFte.IntIdRetencion, RetencionFte.StrDescripcion)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblRetencionFte SET StrDescripcion='{1}'  WHERE IntIdRetencion={0}", RetencionFte.IntIdRetencion, RetencionFte.StrDescripcion)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblRetencionFte") Then
                    Forma.MaestrosDT.Rows(9)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region

#Region "TblFormasdePago"
                For Each FormasdePago As TblFormasdePago In lista_de_maestros.TblFormasdePago

                    Try
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblFormasdePago (IntIdFormaPago,StrDescripcion) VALUES ({0},'{1}')", FormasdePago.IntIdFormaPago, FormasdePago.StrDescripcion)
                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblFormasdePago SET StrDescripcion='{1}'  WHERE IntIdFormaPago={0}", FormasdePago.IntIdFormaPago, FormasdePago.StrDescripcion)
                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    End Try


                Next
                If Maestros.Contains("TblFormasdePago") Then
                    Forma.MaestrosDT.Rows(10)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                    'Se reinician las variables de conteo				
                    numero_de_registros_insertados = 0
                    numero_de_registros_actualizados = 0
                End If
#End Region


            End If


#Region "Terceros"
            'Actualizacion de terceros
            If Maestros.Contains("TblTerceros") Then
                Dim ListaTerceros As List(Of TblTerceros) = New List(Of TblTerceros)()
                Dim ListaLocal As List(Of TblTerceros) = New List(Of TblTerceros)()
                Dim desde = 0
                Dim hasta = 20000
                Do
                    Dim ConsultaTerceros As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of List(Of TblTerceros))(String.Format("{3}api/InterfazContable/ConsultarTerceros?desde={0}&hasta={1}&fecha_actualizacion={2}", desde, hasta, fecha_actualizacion, Forma.respuesta_licencia.IP), 1, Forma.respuesta_autenticacion.JwtToken)

                    ListaLocal = ConsultaTerceros.GET()
                    If Consulta.CodHttp = 500 Then
                        'Throw New ApplicationException("")
                        RegistroLog.EscribirLog(New ApplicationException("Error sincronizando terceros"), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)
                    Else
                        ListaTerceros.AddRange(ListaLocal)
                        desde = ListaTerceros.Count()
                    End If


                Loop While ListaLocal.Count() > 0


                For Each tercero As TblTerceros In ListaTerceros

                    Try

                        'numero_de_registros_insertados += 1
                        Dim Ejecuta As String = ""

                        StrSql = String.Format("INSERT INTO TblTerceros (StrIdTercero       , StrNombre       , StrTipoId         ,IntDv         ,StrApellido1         ,StrApellido2         ,StrNombre1         ,StrNombre2        ,StrDireccion          ,StrCodPostal         ,StrTelefono         ,StrCelular         ,IntTipoTercero         ,StrCiudad         ,IntTipoPersona         ,IntRegimen         ,IntRegimenFiscal         ,IntResp05         ,IntResp07         ,IntResp09         ,IntResp35         ,IntAutoRetenedor         ,IntGranContribuyente        ,StrMail          ,StrMailFE         ,StrParametro1         ,IdSeguridad) VALUES (
																		'{0}'               ,'{1}'            ,'{2}'              ,{3}           ,'{4}'                ,'{5}'                ,'{6}'              ,'{7}'             ,'{8}'                 ,'{9}'                ,'{10}'              ,'{11}'             ,'{12}'                 ,'{13}'            ,{14}                   ,{15}               ,{16}                     ,{17}              ,{18}              ,{19}              ,'{20}'            ,{21}                     ,{22}                         ,'{23}'          ,'{24}'            ,'{25}'                ,'{26}')",
                                                                        tercero.StrIdTercero, tercero.StrNombre, tercero.StrTipoId, tercero.IntDv, tercero.StrApellido1, tercero.StrApellido2, tercero.StrNombre1, tercero.StrNombre2, tercero.StrDireccion, tercero.StrCodPostal, tercero.StrTelefono, tercero.StrCelular, tercero.IntTipoTercero, tercero.StrCiudad, tercero.IntTipoPersona, tercero.IntRegimen, tercero.IntRegimenFiscal, tercero.IntResp05, tercero.IntResp07, tercero.IntResp09, tercero.IntResp35, tercero.IntAutoRetenedor, tercero.IntGranContribuyente, tercero.StrMail, tercero.StrMailFE, tercero.StrParametro1, tercero.IdSeguridad)

                        Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                        If Ejecuta <> "OK" Then
                            If (Forma.actualizar_existentes) Then
                                StrSql = String.Format("UPDATE TblTerceros SET StrNombre = '{0}', StrTipoId ='{1}',IntDv ={2}  ,StrApellido1 ='{3}' ,StrApellido2='{4}'   ,StrNombre1='{5}'   ,StrNombre2='{6}'    ,StrDireccion='{7}'   ,StrCodPostal ='{8}'  ,StrTelefono='{9}'   ,StrCelular='{10}'  ,IntTipoTercero={11}    ,StrCiudad='{12}'   ,IntTipoPersona={13}    ,IntRegimen={14}    ,IntRegimenFiscal={15}    ,IntResp05={16}    ,IntResp07={17}    ,IntResp09={18}    ,IntResp35={19}    ,IntAutoRetenedor={20}    ,IntGranContribuyente={21}    ,StrMail='{22}'  ,StrMailFE='{23}'  ,StrParametro1='{24}'  ,IdSeguridad='{25}' WHERE StrIdTercero = '{26}'",
                                                                        tercero.StrNombre, tercero.StrTipoId, tercero.IntDv, tercero.StrApellido1, tercero.StrApellido2, tercero.StrNombre1, tercero.StrNombre2, tercero.StrDireccion, tercero.StrCodPostal, tercero.StrTelefono, tercero.StrCelular, tercero.IntTipoTercero, tercero.StrCiudad, tercero.IntTipoPersona, tercero.IntRegimen, tercero.IntRegimenFiscal, tercero.IntResp05, tercero.IntResp07, tercero.IntResp09, tercero.IntResp35, tercero.IntAutoRetenedor, tercero.IntGranContribuyente, tercero.StrMail, tercero.StrMailFE, tercero.StrParametro1, tercero.IdSeguridad, tercero.StrIdTercero)

                                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                                numero_de_registros_actualizados += 1
                            End If
                        Else
                            numero_de_registros_insertados += 1
                        End If

                    Catch ex As Exception
                        RegistroLog.EscribirLog(New ApplicationException(ex.Message), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.actualizacion)

                    End Try


                Next
                Forma.MaestrosDT.Rows(0)("Resultado") = String.Format("Total Registros nuevos: {0}, Total Registros actualizados: {1}", numero_de_registros_insertados, numero_de_registros_actualizados)
                'Se reinician las variables de conteo
                numero_de_registros_insertados = 0
                numero_de_registros_actualizados = 0
            End If
#End Region


            Forma.HgiGridMaestros.GridView1.Columns("Resultado").Visible = True


            Forma.HgiGridMaestros.DataSource = Forma.MaestrosDT

        Catch ex As Exception
            Dim mensaje_error As String = String.Format("Error al establecer la conexión con:{0}. {1}", Cl_VariablesGlobales.StrUrlRutaCloudServices, ex.Message)

            If ex.InnerException IsNot Nothing Then
                mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
            End If
            'Cl_FuncionesForms.MensajeCritico(mensaje_error)
            RegistroLog.EscribirLog(New ApplicationException(mensaje_error), MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.consulta)
            Try
                Cl_FuncionesForms.MensajeError(ex.Message)
            Catch e As Exception
                Cl_FuncionesForms.MensajeError(ex.Message)
            End Try
        End Try

        Return 0
    End Function

    ''' <summary>
    ''' Carga grid con la lista de maestros
    ''' </summary>
    ''' <param name="estado">estado Marcado o Desmarcado</param>
    Public Sub cargarGridMaestros(estado As Boolean)

        Try

            Forma.MaestrosDT.Clear()
            Forma.MaestrosDT.Columns.Clear()

            Dim colBoolean = New DataColumn("Actualizar")
            colBoolean.DataType = System.Type.GetType("System.Boolean")

            Forma.MaestrosDT.Columns.Add(colBoolean)

            Forma.MaestrosDT.Columns.Add("Maestro")
            Forma.MaestrosDT.Columns.Add("Resultado")
            Forma.MaestrosDT.Columns.Add("Tabla")


            For index = 1 To 11
                Dim Registro As DataRow = Forma.MaestrosDT.NewRow()
                Registro("Actualizar") = estado
                Registro("Resultado") = ""

                Select Case index
                    Case 1
                        Registro("Maestro") = "Terceros"
                        Registro("Tabla") = "TblTerceros"
                    Case 2
                        Registro("Maestro") = "Tipos de Tercero"
                        Registro("Tabla") = "TblTiposTercero"
                    Case 3
                        Registro("Maestro") = "Terceros Parametro1"
                        Registro("Tabla") = "TblTerParametro1"
                    Case 4
                        Registro("Maestro") = "Sucursales"
                        Registro("Tabla") = "TblSucursales"
                    Case 5
                        Registro("Maestro") = "Centros de Costo"
                        Registro("Tabla") = "TblCCosto"
                    Case 6
                        Registro("Maestro") = "Sub Centros de Costo"
                        Registro("Tabla") = "TblSubCCosto"
                    Case 7
                        Registro("Maestro") = "Clases"
                        Registro("Tabla") = "TblClases"
                    Case 8
                        Registro("Maestro") = "Tarifas de Ivas"
                        Registro("Tabla") = "TblIvas"
                    Case 9
                        Registro("Maestro") = "Impuesto1"
                        Registro("Tabla") = "TblImpuesto1"
                    Case 10
                        Registro("Maestro") = "Tarifas de Retencion Fte"
                        Registro("Tabla") = "TblRetencionFte"
                    Case 11
                        Registro("Maestro") = "Formas de Pago"
                        Registro("Tabla") = "TblFormasdePago"

                End Select
                Forma.MaestrosDT.Rows.Add(Registro)

            Next


            Forma.HgiGridMaestros.DataSource = Forma.MaestrosDT
            Forma.HgiGridMaestros.GridView1.Columns("Actualizar").Width = 50
            Forma.HgiGridMaestros.GridView1.Columns("Maestro").Width = 150


            Forma.HgiGridMaestros.GridView1.Columns("Resultado").Visible = False
            Forma.HgiGridMaestros.GridView1.Columns("Resultado").Width = 400
            Forma.HgiGridMaestros.GridView1.Columns("Tabla").Visible = False


        Catch ex As Exception
            Dim mensaje = ex.Message
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

    Public Sub EnviarPlanContables(PCGA As List(Of ConexionDatosHGInet.TblPlanContablePCGA), ByVal NIIF As List(Of ConexionDatosHGInet.TblPlanContableNIIF))

        Try

            Dim peticion1 As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of List(Of ConexionDatosHGInet.TblPlanContablePCGA))(String.Format("{0}api/InterfazContable/ImportarPlanContablePCGA", Forma.respuesta_licencia.IP), 1, Forma.respuesta_autenticacion.JwtToken)

            Dim Datos As Object = peticion1.POST(PCGA)
            If peticion1.CodHttp <> 200 Then
                Throw New ApplicationException("No se pudo sincronizar el Plan Contable PCGA en los servicios del Cliente")
            End If

        Catch ex As Exception
            RegistroLog.EscribirLog(ex, MensajeCategoria.Conexion, MensajeTipo.Sincronizacion, MensajeAccion.creacion, "Inconsistencia sincronizando Plan Contable PCGA")
        End Try

        Try
            Dim peticion2 As New LibreriaGlobalHGInet.Peticiones.ClienteRest(Of List(Of ConexionDatosHGInet.TblPlanContableNIIF))(String.Format("{0}api/InterfazContable/ImportarPlanContableNIIF", Forma.respuesta_licencia.IP), 1, Forma.respuesta_autenticacion.JwtToken)

            Dim Datos2 As Object = peticion2.POST(NIIF)
			If peticion2.CodHttp <> 200 Then
				Throw New ApplicationException("No se pudo sincronizar el Plan Contable NIIF en los servicios del Cliente")
			End If

		Catch ex As Exception
			RegistroLog.EscribirLog(ex, MensajeCategoria.Conexion, MensajeTipo.Sincronizacion, MensajeAccion.creacion, "Inconsistencia sincronizando Plan Contable NIIF")
		End Try

	End Sub




#Region "Objetos de Interfaz"






	Public Class Obj_Maestros_Interfaz
		Public Property TblTiposTercero As List(Of TblTiposTercero)
		Public Property TblTerParametro1 As List(Of TblTerParametro1)
		Public Property TblSucursales As List(Of TblSucursales)
		Public Property TblCCosto As List(Of TblCCosto)
		Public Property TblSubCCosto As List(Of TblSubCCosto)
		Public Property TblClases As List(Of TblClases)
		Public Property TblIvas As List(Of TblIvas)
		Public Property TblImpuesto1 As List(Of TblImpuesto1)
		Public Property TblRetencionFte As List(Of TblRetencionFte)
		Public Property TblFormasdePago As List(Of TblFormasdePago)
	End Class
	Public Class TblTiposTercero
		Public Property IntIdTipoTercero As Integer
		Public Property StrDescripcion As String
	End Class
	Public Class TblTerParametro1
		Public Property StrIdParametro As String
		Public Property StrDescripcion As String
	End Class
	Public Class TblSucursales
		Public Property StrIdSucursal As String
		Public Property StrDescripcion As String
		Public Property IntEstado As Integer
	End Class
	Public Class TblCCosto
		Public Property StrIdCCosto As String
		Public Property StrDescripcion As String
		Public Property IntEstado As Integer
	End Class
	Public Class TblSubCCosto
		Public Property StrIdSubCCosto As String
		Public Property StrDescripcion As String
		Public Property IntEstado As Integer
	End Class
	Public Class TblClases
		Public Property StrIdClase As String
		Public Property StrDescripcion As String
	End Class
	Public Class TblIvas
		Public Property IntIdIva As String
		Public Property StrDescripcion As String
		Public Property intValor As String
		Public Property intValor2 As String

	End Class
	Public Class TblImpuesto1
		Public Property IntIdCodigo As String
		Public Property StrDescripcion As String
		Public Property intValor As String

	End Class
	Public Class TblRetencionFte
		Public Property IntIdRetencion As String
		Public Property StrDescripcion As String

	End Class
	Public Class TblFormasdePago
		Public Property IntIdFormaPago As String
		Public Property StrDescripcion As String

	End Class


	Public Class TblTerceros
		Public Property StrIdTercero As String
		Public Property StrNombre As String
		Public Property StrTipoId As String
		Public Property IntDv As Integer
		Public Property StrApellido1 As String
		Public Property StrApellido2 As String
		Public Property StrNombre1 As String
		Public Property StrNombre2 As String
		Public Property StrDireccion As String
		Public Property StrCodPostal As String
		Public Property StrTelefono As String
		Public Property StrCelular As String
		Public Property IntTipoTercero As Integer
		Public Property StrCiudad As String
		Public Property IntTipoPersona As Integer
		Public Property IntRegimen As Integer
		Public Property IntRegimenFiscal As Integer
		Public Property IntResp05 As Integer
		Public Property IntResp07 As Integer
		Public Property IntResp09 As Integer
		Public Property IntResp35 As Integer
		Public Property IntAutoRetenedor As Integer
		Public Property IntGranContribuyente As Integer
		Public Property StrMail As String
		Public Property StrMailFE As String
		Public Property StrParametro1 As String
		Public Property IdSeguridad As Guid

	End Class

#End Region

End Class
