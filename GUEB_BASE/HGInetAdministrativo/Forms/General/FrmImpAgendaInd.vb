Public Class FrmImpAgendaInd

Public Desde As Date
Public Hasta As Date
Public TipoInf As Integer
Public Respuesta As Boolean

''' <summary>
''' Constructor por defecto
''' </summary>
''' <param name="pDesde"></param>
''' <param name="pHasta"></param>
''' <remarks></remarks>
Public Sub New(ByRef pDesde As Date, ByRef pHasta As Date, ByRef Tinf As Integer, ByVal pRespuesta As Boolean)
   'Llamada necesaria para el Diseñador de Windows Forms.
    InitializeComponent()
   'Agregue cualquier inicialización después de la llamada a InitializeComponent().
    Desde = pDesde
    Hasta = pHasta
    TipoInf = Tinf
    Finicio.DateTime = Desde
    FFin.DateTime = Hasta
    HInicio.Time = DateTime.MinValue.AddTicks(Desde.TimeOfDay.Ticks)
    HFin.Time = DateTime.MinValue.AddTicks(Hasta.TimeOfDay.Ticks)

End Sub

Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
   Desde = Now
   Hasta = Now
   Respuesta = False
   TipoInf = RadioGroupTipoCita.EditValue
   Me.Close()
End Sub

Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
   'Validar que no sea mayor que la anterior
   If Finicio.EditValue > FFin.EditValue Then
            MessageBox.Show("El rango de fechas no es válido", "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Warning)
      Finicio.Focus()
   Else
     Desde = Me.Finicio.DateTime.Date + Me.HInicio.Time.TimeOfDay
     Hasta = Me.FFin.DateTime.Date + Me.HFin.Time.TimeOfDay
     TipoInf = RadioGroupTipoCita.EditValue
     Respuesta = True
     Me.Close()
   End If
End Sub

End Class