Imports FworkHgi
Public Class FrmEstadoCaja
    Dim FuncionesPos As New CL_FuncionesPOS(Me)
    Public idcaja As String
    Public Origen As Byte


    Public Sub New(ByVal pidcaja As String, ByVal POrigen As Byte)
        idcaja = pidcaja
        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Origen = POrigen

    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Me.Close()
    End Sub

    Private Sub FrmSeleccionarCaja_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GetEstadoCaja()
    End Sub


    ''' <summary>
    ''' Estado y datos de la caja actual
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetEstadoCaja()
        Dim CMDCajas As Cl_EjecutarSQL
        CMDCajas = New Cl_EjecutarSQL(1)
        Dim dtcajas As DataTable
        Try

            dtcajas = Nothing
            FuncionesPOS.SetEstadoCaja(idcaja, Origen)
            dtcajas = FuncionesPOS.GetEstadoCaja(idcaja)
            If dtcajas.Rows.Count > 0 Then
                With dtcajas
                    HgiTextBase.Text = .Rows(0)("Base").ToString
                    HgiTextVentas.Text = .Rows(0)("Ventas").ToString
                    TxtRecaudos.Text = .Rows(0)("Recaudos").ToString
                    TxtRetiros.Text = .Rows(0)("Retiros").ToString
					TextCreditos.Text = .Rows(0)("VentasCredito").ToString
                    HgiTextSaldo.Text = .Rows(0)("Saldo").ToString
                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

End Class