Imports System.IO
Imports System.Management
Imports System.Data.SqlClient


''' <summary>
''' Clase con métodos para el manejo de archivos
''' </summary>
''' <remarks></remarks>

Public Class Cl_FuncionesArchivos
    Dim Forma As Form
    Dim FuncionesForms As Cl_FuncionesForms

    ''' <summary>
	''' Valida si un archivo existe
    ''' </summary>
    ''' <param name="pstrArchivo">Archivo</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el archivo existe</returns>
    ''' <remarks></remarks>
    Public Shared Function ValidarArchivo(ByVal PStrArchivo As String, PMensaje As Boolean) As Boolean
        Dim lreturn As Boolean
        lreturn = False
        Try
            'Verificar que la variable no venga vacia
            If Not Len(PStrArchivo) = 0 Then
                If System.IO.File.Exists(PStrArchivo) Then
                    lreturn = True
                End If
            End If
            If lreturn = False And PMensaje = True Then
                Cl_FuncionesForms.MensajeCritico("No se encontró el archivo: " & PStrArchivo)

            End If
            Return lreturn

        Catch ex As Exception
            Return False
        End Try

    End Function


    ''' <summary>
	''' Abre un archivo
    ''' </summary>
	''' <param name="archivo">Archivo</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
    Public Shared Sub AbrirArchivo(ByVal archivo As String)
        Try
            System.Diagnostics.Process.Start(archivo)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

	''' <summary>
	''' Abre un archivo en un formulario
	''' </summary>
	''' <param name="Parchivo">Archivo</param>
	''' <param name="PTipo">Tipo</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    ValidarArchivo
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
    Public Shared Sub AbrirArchivoNavegador(ByVal Parchivo As String, PTipo As Byte)
        Try
            Dim frmnav As New FrmNavegador
            Dim Navegar As Boolean = True
            frmnav.HgiTextDireccion.Text = Parchivo
            frmnav.dir = Parchivo
            If PTipo = 1 Then
                frmnav.Text = "Visor de Documentos"
                frmnav.PanelControl1.Visible = False
                Navegar = ValidarArchivo(Parchivo, False)

            Else
                Navegar = True
            End If
            If Navegar Then
                Dim forma As Form = Nothing
                forma = frmnav
                forma.MdiParent = Cl_VariablesGlobales.FormaPpal
                forma.Show()

            End If




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



	''' <summary>
	''' !!! Copia un archivo de una ruta específica o otra ruta específica o puede sobreescribirlo
	''' </summary>
	''' <param name="POrigen">Archivo origen</param>
	''' <param name="PDestino">Archivo destino</param>
	''' <param name="PSobreescribir">True o False</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el archivo se copió o sobreescribió correctamente</returns>
	''' <remarks></remarks>
    Public Shared Function CopiarArchivo(ByVal POrigen As String, PDestino As String, PSobreescribir As Boolean) As Boolean
        Try
            'Verificar que la variable no venga vacia
            System.IO.File.Copy(POrigen, PDestino, PSobreescribir)
            Return True




        Catch ex As Exception
            Cl_VariablesGlobales.Resultado = ex.Message

            Return False
        End Try

	End Function
    Public Shared Function ValidarCarpetaTempo()
        If Cl_FuncionesArchivos.ValidarCarpeta(Cl_VariablesGlobales.RutaTempo, True, "Por Favor Validar la Configuración de la Ruta de Archivos temporales") = False Then
            Return False
        End If
        Return True

    End Function
    ''' <summary>
    ''' Valida si una carpeta existe
    ''' </summary>
    ''' <param name="PCarpeta">Carpeta</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>True si la carpeta existe</returns>
    ''' <remarks></remarks>
    Public Shared Function ValidarCarpeta(ByVal PCarpeta As String, PMensaje As Boolean, PStrMensaje2 As String) As Boolean
        Dim lreturn As Boolean
        Dim StrMensaje As String
        lreturn = False
        Try

            'Verificar que la variable no venga vacia
            If Not Len(PCarpeta) = 0 Then

                If System.IO.Directory.Exists(PCarpeta) Then
                    lreturn = True
                End If
            End If
            If lreturn = False And PMensaje = True Then
                StrMensaje = "No se encontró La Carpeta: " & vbCrLf
                StrMensaje += PCarpeta & vbCrLf
                StrMensaje += PstrMensaje2

                Cl_FuncionesForms.MensajeCritico(StrMensaje)

            End If
            Return lreturn

        Catch ex As Exception
            Return False
        End Try

    End Function

	''' <summary>
	''' Obtiene directorio carpeta
	''' </summary>
	''' <param name="pvstrArchivo">Archivo</param>
	''' <relation>Utilidades</relation>
	''' <returns>Directorio archivo</returns>
	''' <remarks></remarks>
    Public Shared Function GetCarpetaArchivo(ByVal pvstrArchivo As String) As String
        Try
			Return System.IO.Path.GetDirectoryName(pvstrArchivo)

        Catch ex As Exception
            Return ""
        End Try

	End Function

	''' <summary>
	''' Crea una carpeta
	''' </summary>
	''' <param name="PCarpeta">Carpeta</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si la carpeta se creó correctamente</returns>
	''' <remarks></remarks>
    Public Shared Function CreaCarpeta(ByVal PCarpeta As String) As Boolean
        Try
            System.IO.Directory.CreateDirectory(PCarpeta)
            Return True


        Catch ex As Exception
            Return False
        End Try

	End Function

	''' <summary>
	''' Obtiene un archivo de imagen con el logo de la empresa
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <returns>Image con el logo de la empresa</returns>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Shared Function GetLogoEmpresa(ByVal PLogo As Byte, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Image
		'Dim rarchivo As String
		Dim oImg As Image
		oImg = Nothing
		'rarchivo = My.Application.Info.DirectoryPath & "\Logos\Logohgi.png"

		'If Cl_FuncionesArchivos.ValidarArchivo(rarchivo) Then
		'    oImg = Image.FromFile(rarchivo)
		'Else
		'    Cl_FuncionesForms.MensajeCritico( "El archivo de logo no existe")
		'End If
		oImg = Cl_FuncionesBD.GetEmpresaLogo(PLogo, obj_variables_globales)


		Return oImg
	End Function

	''' <summary>
	''' Obtiene un archivo de imagen
	''' </summary>
	''' <param name="Pruta">Ruta</param>
	''' <relation>Utilidades</relation>
	''' <returns>Archivo de imagen</returns>
	''' <remarks><see>
	'''    Cl_FuncionesArchivos
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Shared Function GetImagendeArchivo(ByVal Pruta As String) As Image
        Dim rarchivo As String
        Dim oImg As Image
        oImg = Nothing
        rarchivo = Pruta


        If Cl_FuncionesArchivos.ValidarArchivo(rarchivo, True) Then
            oImg = Image.FromFile(rarchivo)
        End If

        Return oImg
    End Function


    ''' <summary>
	''' Lee cualquier archivo
    ''' </summary>
	''' <param name="fileName">Archivo</param>
	''' <relation>Utilidades</relation>
	''' <returns>Array de bytes</returns>
	''' <remarks></remarks>
    Public Shared Function LeerArchivos1(ByVal fileName As String) As Byte()

        ' Si no existe el archivo, abandono la función.
        '
        If Not System.IO.File.Exists(fileName) Then Return Nothing

        Try
            ' Creamos un objeto Stream para poder leer el archivo especificado.
            '
            Dim fs As New FileStream(fileName, FileMode.Open, FileAccess.Read)

            ' Creamos un array de bytes, cuyo límite superior se corresponderá
            ' con la longitud en bytes de la secuencia.
            '
            Dim data() As Byte = New Byte(Convert.ToInt32(fs.Length)) {}

            ' Al leer la secuencia, se rellenará la matriz.
            '
            fs.Read(data, 0, Convert.ToInt32(fs.Length))

            ' Cerramos la secuencia.
            '
            fs.Close()

            ' Devolvemos el array de bytes.
            '
            Return data

        Catch ex As Exception
            ' Cualquier excepción producida, hace que la
            ' función devuelva el valor Nothing.
            '
            Return Nothing

        End Try

    End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Forma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
    Public Sub GuardarArchivosSql(Forma As Form)
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim sql As String = "SELECT * FROM conFotos"
        Dim ds As DataSet

        Try
            ds = cmd.SelectSqlDataSet(sql, "tb1")

            ' Añadimos un nuevo registro.
            ' 
            Dim row As DataRow = ds.Tables("tb1").NewRow()

            With row
                ' Campo que contiene el tipo de dato Image o varbinary(max).
                ' Leemos el archivo de Word.
                .Item("Archivo") = LeerArchivos1("C:\ReporteJK.repx")
            End With

            ' Añadimos la fila a la colección Rows.
            ds.Tables("tb1").Rows.Add(row)

            ' Actualizamos la base de datos.
            cmd.ActualizarDatosDataSet(ds, "tb1")
            'da.Update(ds, "Documentos")

            Cl_FuncionesForms.MensajeSatisfactorio("Se ha grabado el documento satisfactoriamente.")


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            'MessageBox.Show(ex.Message)
        End Try

    End Sub

    ''' <summary>
	''' !!! Referencias: AbrirArchivosSql(que no es usado)
    ''' </summary>
    ''' <param name="aByte">Archivo en Byte</param>
	''' <param name="fileName">Ruta con el nombre de archivo de destino</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
    Public Shared Sub GuardarArchivos(ByVal aByte() As Byte, _
                            ByVal fileName As String)

        ' El procedimiento creará un archivo con la secuencia de bytes
        ' especificada en el argumento.

        ' Compruebo los distintos parámetros pasados a la función.
        '
        If (aByte Is Nothing) OrElse (fileName = "") Then Return

        Try
            ' Compruebo si existe el archivo especificado.
            '
            If System.IO.File.Exists(fileName) Then
                'If MessageBox.Show(Cl_VariablesGlobales.FormaActual,"Ya existe un archivo con el mismo nombre. " & _
                '                   "¿Desea sobrescribirlo?", _
                '                   "Grabar archivo", _
                '                   MessageBoxButtons.YesNo, _
                '                   MessageBoxIcon.Question) = _
                '    Windows.Forms.DialogResult.No Then Return

                ' Elimino el archivo
                System.IO.File.Delete(fileName)
            End If

            ' Número de bytes que se van a escribir
            Dim data As Int64 = aByte.Length

            ' Obtengo el nombre de un archivo temporal, donde
            ' primeramente se guardará el documento.
            '
            Dim tempFileName As String = System.IO.Path.GetTempFileName

            ' Abrimos o creamos el archivo.
            Dim fs As New FileStream(tempFileName, FileMode.OpenOrCreate)

            ' Crea el escritor para los datos.
            Dim bw As New BinaryWriter(fs)

            ' Escribimos en el archivo los datos realmente leídos.
            bw.Write(aByte, 0, Convert.ToInt32(data))

            ' Borra todos los búferes del sistema de escritura actual y hace
            ' que todos los datos almacenados en el búfer se escriban en el
            ' dispositivo subyacente. 
            bw.Flush()

            ' Cerramos los distintos objetos.
            bw.Close()
            fs.Close()
            bw = Nothing
            fs = Nothing

            ' Muevo el archivo a la ruta indicada.
            System.IO.File.Move(tempFileName, fileName)


            ' MessageBox.Show(Cl_VariablesGlobales.FormaActual,"archivo guradado")

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Grabar archivo", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
    Public Shared Sub AbrirArchivosSql()

        Try
            ' Seleccionamos únicamente el campo que contiene
            ' los documentos, filtrándolo mediante su
            ' correspondiente campo identificador.
            '
            Dim sql As String = "SELECT Archivo FROM confotos WHERE Id = 19"

            ' Creamos un comando.
            Dim cmd As New Cl_EjecutarSQL(1)

            ' Abrimos la conexión.
            'cnn.Open()

            ' Creamos un DataReader
            Dim dt As DataTable
            dt = cmd.SelectSql(sql)

            cmd.AbrirConexionSQL(True)
            Dim dr As SqlDataReader = _
                cmd.commandoSQL.ExecuteReader(CommandBehavior.CloseConnection)

            ' Leemos el registro.
            dr.Read()

            ' El tamaño del búfer debe ser el adecuado para poder
            ' escribir en el archivo todos los datos leídos.
            '
            ' Si el parámetro 'buffer' lo pasamos como Nothing, obtendremos
            ' la longitud del campo en bytes.
            '
            Dim bufferSize As Int32 = Convert.ToInt32(dr.GetBytes(0, 0, Nothing, 0, 0))

            ' Creamos el array de bytes. Como el índice está
            ' basado en cero, la longitud del array será la
            ' longitud del campo menos una unidad.
            Dim aByte(bufferSize - 1) As Byte

            ' Leemos el campo.

            dr.GetBytes(0, 0, aByte, 0, bufferSize)

            ' Cerramos el objeto DataReader, e implícitamente la conexión.
            dr.Close()

            ' Procedemos a crear el archivo, en el ejemplo
            ' un documento de Microsoft Word.
            '
            GuardarArchivos(aByte, "C:\TmpReporte.repx")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
        End Try
    End Sub

	''' <summary>
	''' Elimina un archivo
	''' </summary>
	''' <param name="pvstrArchivo">Archivo</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el archivo se eliminó correctamente</returns>
	''' <remarks></remarks>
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



	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PForma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
    Public Sub New(PForma As Form)
        Forma = PForma
        FuncionesForms = New Cl_FuncionesForms(Forma)

    End Sub
End Class
