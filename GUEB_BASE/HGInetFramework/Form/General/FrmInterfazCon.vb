Imports FworkHgi
Imports System.IO

Public Class FrmInterfazCon
    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)

    End Sub
    Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Generar.Click
        ProcesarHgi(RgrTipo.EditValue)

    End Sub
    Private Sub ProcesarHgi(ByVal PDestino As Byte)
        Dim Ptransaccion As String
        Dim PFechaI As String
        Dim PFechaF As String

        Try



            Cl_Funciones.IniciarBarrarProgreso(" ... Generando Interfaz Contable ... ", True, False)
            Dim VArchivo As String
            VArchivo = ArcArchivo.TxtArchivo.Text

            If PDestino = 0 Then
                Cl_FuncionesArchivos.EliminarArchivo(VArchivo)
            Else
                VArchivo = "sdf"
                VArchivo = Cl_VariablesGlobales.RutaTempo & "\Exp.txt"

            End If
            Dim VPlano As StreamWriter = Nothing
            Try
                VPlano = New StreamWriter(VArchivo)
            Catch ex As Exception

            End Try

            Ptransaccion = TblTransaccion.TxtClave.Text

            Select Case Intervalo.OptIntervalo.EditValue
                Case "Periodo"
                    PFechaI = Cl_VariablesGlobales.FechaInicial
                    PFechaF = Cl_VariablesGlobales.FechaFinal
                Case "Rango"
                    PFechaI = Intervalo.FechaI.Text
                    PFechaF = Intervalo.FechaF.Text
                Case "Fecha"
                    PFechaI = Intervalo.FechaI.Text
                    PFechaF = Intervalo.FechaI.Text
            End Select

            Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, TblTransaccion, 0, "0", Nothing, Nothing, Nothing, Nothing, 1, 0, TxtGrupo.EditValue, Now.Date, PDestino, 0, 0, 0, 0, VPlano, 0, PFechaI, PFechaF)




            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
            Try
                VPlano.Close()
            Catch ex As Exception

            End Try

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Private Sub RgrTipo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgrTipo.SelectedIndexChanged
        If RgrTipo.EditValue = 1 Then
            ArcArchivo.Enabled = False
            Intervalo.Visible = True
        Else
            ArcArchivo.Enabled = True
            Intervalo.Visible = False
            Intervalo.OptIntervalo.EditValue = "Periodo"
        End If
    End Sub
End Class