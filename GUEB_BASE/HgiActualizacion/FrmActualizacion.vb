Imports System.IO
Imports System.Text

'el siguiente código lo pondríamos dentro del evento de un botón.

Public Class FrmActualizacion

    Const ArchivoRegistroHgi As String = "\Hgi.ini"
    Const ArchivoHgiAdministrativo As String = "HgiNetAdministrativo.exe"
    Public RutaActualizacionOrigen As String = ""
    Public RutaActualizacionDestino As String = ""

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSalir.Click
		'Al terminar de actualizar los archivos se elimina Archivo que indica que esta actualizando
		Dim Nom_Proceso_actualizacion As String = "\Actualizando.txt"
		Dim Elimina_archivo As Boolean = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)

		While Elimina_archivo = False
			Elimina_archivo = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)
		End While
		End
    End Sub

    Private Sub BtnActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnActualizar.Click
        Actualizar()
        End
    End Sub

    Private Sub Actualizar()
        'Leer ruta de actualizacion
        Try
			'Se da un tiempo de 1 minuto y medio para que los demas cierren
			'Threading.Thread.Sleep(90000)

            If DetenerProceso(ArchivoHgiAdministrativo) And DetenerProceso("FworkHgi.exe") Then
				
                RutaActualizacionOrigen = LeerArchConfiguracion(My.Application.Info.DirectoryPath & ArchivoRegistroHgi, 5)
                RutaActualizacionDestino = My.Application.Info.DirectoryPath
                If RutaActualizacionOrigen <> "Error" Then
                    My.Computer.FileSystem.CopyDirectory(RutaActualizacionOrigen, RutaActualizacionDestino, True)
					Try
						'Al terminar de actualizar los archivos se elimina Archivo que indica que esta actualizando
						Dim Nom_Proceso_actualizacion As String = "\Actualizando.txt"
						Dim Elimina_archivo As Boolean = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)

						While Elimina_archivo = False
							Elimina_archivo = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)
						End While
					Catch ex As Exception

					End Try
                    MessageBox.Show("El sistema se actualizó correctamente, ahora puede ingresar nuevamente", "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Try
						' System.Diagnostics.Process.Start(My.Application.Info.DirectoryPath & "\" & ArchivoHgiAdministrativo)
					Catch ex As Exception
                        MessageBox.Show(ex.Message)
                    End Try
                Else
                    MessageBox.Show("El archivo de configuracion no existe", "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                End If

            End If
        Catch ex As Exception
			'Al terminar de actualizar los archivos se elimina Archivo que indica que esta actualizando
			Dim Nom_Proceso_actualizacion As String = "\Actualizando.txt"
			Dim Elimina_archivo As Boolean = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)

			While Elimina_archivo = False
				Elimina_archivo = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)
			End While
            MessageBox.Show(ex.Message, "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End
        End Try
    End Sub

    Public Function LeerArchConfiguracion(ByVal Pstrarchivo As String, ByVal Posicion As String) As String
        Dim lreturn As String = "Error"
        Dim j As Integer
        Dim fileReader As System.IO.StreamReader
        fileReader = My.Computer.FileSystem.OpenTextFileReader(Pstrarchivo)
        Try
            If ValidarArchivo(Pstrarchivo) Then
                For j = 1 To Posicion
                    lreturn = fileReader.ReadLine()
                Next
                fileReader.Close()
                lreturn = Mid(lreturn, InStr(lreturn, "=") + 1)
            Else
                lreturn = "Error"
            End If
            Return lreturn
        Catch ex As Exception
            fileReader.Close()
            lreturn = "Error"
            Return lreturn
        End Try
    End Function


    Public Function ValidarArchivo(ByVal pvstrArchivo As String) As Boolean
        Dim lreturn As Boolean
        lreturn = False
        Try
            'Verificar que la variable no venga vacia
            If Not Len(pvstrArchivo) = 0 Then
                If System.IO.File.Exists(pvstrArchivo) Then
                    lreturn = True
                End If
            End If
            Return lreturn

        Catch ex As Exception
            Return False
        End Try

    End Function

    Public Shared Function DetenerProceso(ByVal NombreProceso As String) As Boolean
        'Obtener un proceso por nombre
        Dim ps() As Process = Process.GetProcessesByName(NombreProceso)
        If ps.Length > 0 Then
            'MessageBox.Show(ps(0).TotalProcessorTime.Duration.TotalHours)
            Try
                ps(0).CloseMainWindow()
                If ps(0).HasExited = False Then
                    ps(0).Kill()
                    ps(0).Close()
                    Return True
                End If

            Catch ex As Exception
                MessageBox.Show("Error al detener el proceso:" & vbCrLf & ex.Message)
                Return False
            End Try
        End If
        Return True
    End Function

	 Public Shared Function EliminarArchivo(ByVal pvstrArchivo As String) As Boolean
        Dim lreturn As Boolean
        lreturn = False
        Try
            'Verificar que la variable no venga vacia
            If Not Len(pvstrArchivo) = 0 Then
                If System.IO.File.Exists(pvstrArchivo) Then
                    System.IO.File.Delete(pvstrArchivo)
                    lreturn = True
                End If
            End If
            Return lreturn

        Catch ex As Exception
            Return False
        End Try

    End Function

	Private Sub FrmActualizacion_Closed(sender As Object, e As EventArgs) Handles Me.Closed
	   
		'Al terminar de actualizar los archivos se elimina Archivo que indica que esta actualizando
		Dim Nom_Proceso_actualizacion As String = "\Actualizando.txt"
		Dim Elimina_archivo As Boolean = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)

		While Elimina_archivo = False
			Elimina_archivo = EliminarArchivo(My.Application.Info.DirectoryPath & Nom_Proceso_actualizacion)
		End While
	End Sub

	Private Sub TmrActualizacion_Tick(sender As Object, e As EventArgs) Handles TmrActualizacion.Tick
		TmrActualizacion.Enabled = False
		Actualizar()
		End
	End Sub

	'Private Sub FrmActualizacion_Activated(sender As Object, e As EventArgs) Handles Me.Activated
	'	Actualizar()
	'       End
	'End Sub
End Class