Imports FworkHgi
Imports HGInetFormularios
Public Class Cl_GeneralGanadero

    Public Shared Sub EjecutarOpcion(ByVal popcion As String, ByVal FrmParent As Form)
        'Verificar sie le perfil y usuario tiene esta opción
        Dim opcion As Boolean = True ' variable para guardar si la opcion pasa o no
        Dim forma As Form = Nothing
        Dim Formadesplegue As Integer = 0

        Try
            'Si tiene permisos pasa si no 
            If opcion Then

                Select Case popcion
                    Case "AAnimales"
                        'forma = FrmMAnimales
                        'forma.MdiParent = FrmPpalGan
                        'forma.Show()

                        forma = New FrmMAnimales

                    Case "MProduccion", "MDocumentos"
                        forma = New FrmProduccion
                        
                    Case "IInventario"
                        'forma = New FrmReportes
                        forma = New FrmIInformes
                        
                    Case "IGraficos"
                        'forma = New FrmReportes
                        forma = New FrmGrafico(0)
                        
                    Case "HUsuarios"
                        'forma = New FrmReportes
                        forma = New FrmUsuarios
                    Case "UFVisorGerencial"
                        forma = New FrmGrafico(6)
                    Case "BtnCambiarPeriodo"
                        forma = New FrmCambioPeriodo




                End Select
                Try
                    forma.Tag = popcion
                    'Dim Barra As New HgiNavegar
                    'If Cl_Versiones.ActivarOperacionesBarra(Barra, popcion) = True Then
                    If Formadesplegue = 1 Then
                        Formadesplegue = 0
                        forma.ShowDialog()
                    Else
                        forma.MdiParent = FrmParent
                        forma.Show()
                    End If
                    'End If
                Catch ex As Exception
                    'Cl_Funciones.DesplegarError(ex)
                End Try
            Else
                Cl_FuncionesForms.MensajeCritico("No tiene permisos necesarios para esta opción")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Shared Function ProduccionFechaAnimal(ByVal PFechaI As Date, ByVal PFechaF As Date, Panimal As String, ByVal Ptipo As Byte) As String
        Dim StrSql As String = ""
        Dim cmd As New Cl_EjecutarSQL
        Select Case Ptipo
            Case 1
                StrSql = "SELECT Sum(TblProduccion.Peso1 + TblProduccion.Peso2) AS SumaDePeso" & vbCrLf
            Case 2
                StrSql = "SELECT avg(TblProduccion.Peso1 + TblProduccion.Peso2) AS SumaDePeso" & vbCrLf
            Case 3
                StrSql = "SELECT count(TblProduccion.Peso1 + TblProduccion.Peso2) AS SumaDePeso" & vbCrLf

        End Select

        StrSql += "FROM TblProduccion " & vbCrLf
        StrSql += "WHERE TblProduccion.Fecha>='" & PFechaI & "'" & vbCrLf
        StrSql += "And TblProduccion.Fecha<='" & PFechaF & "'" & vbCrLf
        If Panimal <> "*" Then
            StrSql += "And TblProduccion.Animal='" & Panimal & "'" & vbCrLf

        End If


        Try
            Return cmd.SelectSqlString(StrSql, True)
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Shared Sub ActivarOperacionesBarra(ByRef BarraNavegacion As FworkHgi.HgiNavegar, ByVal nopcion As String)
        'Verificar las opciones que tiene activa tanto en grupos como en usuarios
        Dim cmd As New Cl_EjecutarSQL
        Dim dt As DataTable
        Dim sql As String = ""
        Dim i, n, editar, ingresar, eliminar As Integer
        Dim ncontrol As String = ""
        sql += "SELECT TblOpcXPerfil.Editar as Editar,TblOpcXPerfil.Ingresar as Ingresar,TblOpcXPerfil.Eliminar as Eliminar" & vbCrLf
        sql += "FROM TblOpciones" & vbCrLf
        sql += "INNER JOIN TblOpcXPerfil ON TblOpciones.IdOpcion = TblOpcXPerfil.Opcion" & vbCrLf
        sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcXPerfil.Perfil = TblUsuariosXPerfil.Perfil" & vbCrLf
        sql += "WHERE TblUsuariosXPerfil.Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND TblOpcXPerfil.Activado=1" & vbCrLf
        sql += "And TblOpciones.IdOpcion=" & nopcion
        sql += "UNION" & vbCrLf
        sql += "SELECT TblOpcXUsuario.Editar as Editar,TblOpcXUsuario.Ingresar as Ingresar,TblOpcXUsuario.Eliminar as Eliminar" & vbCrLf
        sql += "FROM TblOpcXUsuario" & vbCrLf
        sql += "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
        sql += "WHERE Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & " AND Activado=1" & vbCrLf
        sql += "And TblOpciones.IdOpcion='" & nopcion & "'"
        dt = cmd.SelectSql(sql)
        n = dt.Rows.Count
        If n > 0 Then
            For i = 0 To n - 1
                editar = dt.Rows(i).Item("Editar")
                ingresar = dt.Rows(i).Item("ingresar")
                eliminar = dt.Rows(i).Item("Eliminar")

                'Validar los botones
                Try
                    'Editar
                    If editar = -1 Then
                        BarraNavegacion.CmdEditar.Enabled = True
                        BarraNavegacion.OpcEditar = 1
                    Else
                        BarraNavegacion.CmdEditar.Enabled = False
                        BarraNavegacion.OpcEditar = 0
                    End If

                    'Ingresar
                    If ingresar = -1 Then
                        BarraNavegacion.CmdNuevo.Enabled = True
                        BarraNavegacion.OpcNuevo = 1
                    Else
                        BarraNavegacion.CmdNuevo.Enabled = False
                        BarraNavegacion.OpcNuevo = 0
                    End If

                    'Eliminar
                    If eliminar = -1 Then
                        BarraNavegacion.CmdEliminar.Enabled = True
                        BarraNavegacion.OpcEliminar = 1
                    Else
                        BarraNavegacion.CmdEliminar.Enabled = False
                        BarraNavegacion.OpcEliminar = 0
                    End If

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next
        End If
    End Sub

End Class
