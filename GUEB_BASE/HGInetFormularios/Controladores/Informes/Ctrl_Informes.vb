Imports FworkHgi

Public Class Ctrl_Informes


    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PTipoInforme"></param>
    ''' <param name="PInforme"></param>
    ''' <param name="PPlantilla"></param>
    ''' <param name="PDestino">0: vista previa, 2: Pdf, 3 y 4: Email</param>
    ''' <param name="PBolImprimir"></param>
    ''' <param name="Usuario">Usuario de la Tarea del Crons</param>
    ''' <remarks></remarks>
    Public Shared Sub GenerarInforme(PTipoInforme As String, PInforme As String, PPlantilla As String, ByRef PDestino As Integer, Optional PBolImprimir As Boolean = True, Optional PUsuariosDestino() As String = Nothing, Optional PTercerosDestino() As String = Nothing, Optional Usuario As String = "")

        Dim RutaExp As String

        Try

            If PTipoInforme.ToLower().Equals("inventarios") Then
                If Not String.IsNullOrEmpty(Usuario) Then
                    Cl_VariablesGlobales.Usuario.Usuario = Usuario
                End If
                ' Nombre del archivo que debe generar el PDF
                Cl_VariablesGlobales.NombreInforme = Cl_VariablesGlobales.Usuario.Usuario & "-" & PPlantilla


                ' Formulario de consulta de informes de Inventario
                Dim Forma = New FrmIInventario
                Forma.Show()
                Forma.Visible = False


                ' Valores de informe y plantilla del usuario
                Forma.Informe.CboInforme.Text = PInforme
                Forma.Informe.CboPlantilla.Text = PPlantilla


                ' Carga los filtros del informe
                Forma.Informe.CargarPlantilla(PPlantilla)

                ' Genera el informe de inventario
                Dim CtrForma = New Ctrl_Inventarios(Forma)
                CtrForma.GenerarInforme(PDestino)

                ' Indica que el destino es Email
                If PDestino = 3 Then
                    RutaExp = Cl_VariablesGlobales.RutaTempo & Cl_VariablesGlobales.NombreInforme & ".pdf"

                    Dim PCamposMail As New Cl_VariablesGlobales.CamposMail
                    PCamposMail.Asunto = "Adjunto Informe de Inventarios " & PInforme


                    Dim Mensaje As String = "Se generó el informe en la ruta " & RutaExp

                    mail.Enviar(PCamposMail, False, Mensaje, False, RutaExp, PUsuariosDestino, PTercerosDestino)

                End If


            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub


End Class