Imports FworkHgi
'Imports System.Array
'Imports System.IO

Public Class FrmIntTesoreria
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim Contabilizacion As New Cl_Contabilizacion(Me)
    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        DatFecha.EditValue = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")
        'Documento.Text = Cl_VariablesGlobales.AgnoActual & Cl_VariablesGlobales.PeriodoActual


    End Sub
    Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Generar.Click
        'If Cl_FuncionesBD.ValidaComprobante(TblTransaccion.TxtClave.Text) Then
        Procesar()
        'Else
        'TblTransaccion.Focus()

        'End If

    End Sub
    Private Sub Procesar()

        Cl_Funciones.IniciarBarrarProgreso(" ... Generando Comprobante ... ", True, False)
        Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.MesActual, TblTransaccion, TxtDocumento.Text, TblConcepto.TxtClave.Text, TblSucursal, TblCCosto, TblSubCCosto, TblEmpleados1, 3, 1, 1, Me.DatFecha.EditValue, 2, 2, ChkGeneral.EditValue, ChkVacaciones.EditValue, ChkRetirados.EditValue, Nothing, TblTercero.TxtClave.Text)
        Cl_Funciones.PararBarraProgreso()
        Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
    End Sub



    Private Sub TblTransaccion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblTransaccion.Load

    End Sub

    Private Sub TblTransaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
        'TxtDocumento.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccion.TxtClave.Text) + 1
        TxtDocumento.EditValue = Cl_FuncionesBD.GetDocPagosConsecutivo(TblTransaccion.TxtClave.Text) + 1
    End Sub

    Private Sub CmdEmpleados_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEmpleados.Click
        FuncionesBD.ActualizaTercerosdeEmpleados(TblEmpleados, ChkActualiza.Checked)
    End Sub

    Private Sub HgiGroup2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiGroup2.Enter

    End Sub

    Private Sub HgiLabel3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiLabel3.Click

    End Sub
End Class