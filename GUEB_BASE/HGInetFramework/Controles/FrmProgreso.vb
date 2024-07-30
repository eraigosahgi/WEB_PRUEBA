Imports System.Threading
Imports VB = Microsoft.VisualBasic

'Imports System.Threading
Public Class FrmProgreso
    'Public trd As Thread
    Dim stp As Integer
    Dim newval As Integer
    Dim Total As Integer
    Dim Parcial As Integer
    Dim vfrm1 As Form
    Dim rnd As New Random()
    Dim tiempo As Integer = 0
    Dim ControlBarra As Boolean = True
    Dim HoraI As DateTime = Date.Now
    Dim HoraF As DateTime = Date.Now
    Dim trdBarraCont As Thread
    Private Delegate Sub SetValueDelegate(ByVal prvalue As Integer)
    Private Delegate Sub SetCerrarform(ByRef frm As Form)

    Private Sub FrmProgreso_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Me.Dispose()
    End Sub

    Private Sub FrmProgreso_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Try



            LblTitulo1.Text = Cl_VariablesGlobales.BarraProgresoMensaje1
            LblTitulo2.Text = Cl_VariablesGlobales.BarraProgresoMensaje2
            ControlBarra = Cl_VariablesGlobales.BarraProgresoControl1
            Barra.Value = 0

            If ControlBarra Then
                Barra.Style = ProgressBarStyle.Continuous

                Barra.Maximum = Cl_VariablesGlobales.BarraProgresoMaximo
                Barra.Value = Cl_VariablesGlobales.BarraProgresoValor
            End If


            trdBarraCont = Nothing
            trdBarraCont = New Thread(AddressOf llenarBarra)
            trdBarraCont.IsBackground = True
            trdBarraCont.Start()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub llenarBarra()
        Do
            With Barra
                stp = .Step * rnd.Next(-1, 2)
                newval = .Value + stp
                If newval > .Maximum Then
                    newval = .Maximum
                ElseIf newval < .Minimum Then
                    newval = .Minimum
                End If
            End With

            If ControlBarra Then

                newval = Cl_VariablesGlobales.BarraProgresoValor

            End If
            SetValueBprogreso(newval)

            Thread.Sleep(100)

            'Preguntar si necesitan parar la barra
            If Cl_VariablesGlobales.EstadoBarra = 0 Then
                Exit Do
            End If
        Loop
        vfrm1 = Me
        SetValueCerrarform1(vfrm1)
    End Sub

    Private Sub SetValueBprogreso(ByVal hecho As Integer)
        If (Barra.InvokeRequired) Then
            Dim delegado As SetValueDelegate = New SetValueDelegate(AddressOf SetValueBprogreso)
            Barra.Invoke(delegado, New Object() {newval})

        Else
            Barra.Value = newval

        End If
    End Sub

    Private Sub SetValueCerrarform1(ByRef frm As Form)
        Try

        
            If (Me.InvokeRequired) Then
                Dim delegado As SetCerrarform = New SetCerrarform(AddressOf SetValueCerrarform1)
                Me.Invoke(delegado, New Object() {vfrm1})
            Else
                Me.Close()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimTiempo.Tick

        Dim hora As TimeSpan
        HoraF = Date.Now

        hora = HoraF.Subtract(HoraI)
        'Lbltiempo.Text = Format(hora, "{h:mm:tt}")
        LblTiempo.Text = VB.Left(hora.ToString, 8)





        'Dim total As Double
        'Dim Segundos As Integer
        'tiempo += 1


        'If tiempo > 60 Then
        '    total = tiempo \ 60
        '    Segundos = tiempo Mod 60


        '    If tiempo > 120 Then
        '        LblTiempo1.Text = total & " minutos - " & Segundos & " segundos"
        '    Else
        '        LblTiempo1.Text = total & " minuto - " & Segundos & " segundos"
        '    End If

        'Else
        '    LblTiempo1.Text = tiempo & " segundos"
        'End If

        LblTitulo1.Text = Cl_VariablesGlobales.BarraProgresoMensaje1
        LblTitulo2.Text = Cl_VariablesGlobales.BarraProgresoMensaje2

    End Sub

    Private Sub LblTitulo2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LblTitulo2.Click

    End Sub
End Class