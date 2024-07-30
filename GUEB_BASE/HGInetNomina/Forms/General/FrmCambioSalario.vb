Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array


Public Class FrmCambioSalario
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL





    Public Sub New()
        InitializeComponent()

    End Sub
    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        'Me.RgTipoIncremento.EditValue = 0
        LtPorcentaje1.Txt.TipoDato = HgiText.TipoDatos.Porcentaje2
        LtValor.Txt.TipoDato = HgiText.TipoDatos.Valor
        LTSalarioI.Txt.TipoDato = HgiText.TipoDatos.Valor
        LTSalarioF.Txt.TipoDato = HgiText.TipoDatos.Valor


    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub













    Private Sub HgiGroup1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiGroup1.Enter

    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        CambiarSalario()
    End Sub
    Private Sub CambiarSalario()
        Dim Strsql As String
        Dim Empleado As String
        Dim Contrato As Byte
        Dim Salario As Double
        'Dim a As String
        Try


            'If Val(LtPorcentaje.Txt.Text) = 0 Then
            '    a = LtPorcentaje.Lbl.Text & " No Puede ser cero"
            '    Cl_FuncionesForms.MensajeCritico( a)

            '    Exit Sub
            'End If
            Strsql = "Select StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",Intcontratoactual as Contrato" & vbCrLf
            Strsql += ",IntSalarioActual as Salario" & vbCrLf
            Strsql += "From TblEmpleados" & vbCrLf
            Strsql += "Inner join TblEmpleadosContratos On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
            Strsql += "Where TblEmpleados.IntEstado = 1" & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblSucursal, "StrSucursal")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblCCosto, "StrCCosto")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblSubCCosto, "StrSubCCosto")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblCargo, "Tblempleadoscontratos.StrCargo")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrIdEmpleado")


            If Val(LTSalarioI.Txt.EditValue) > 0 Then
                Strsql += "And IntSalarioActual >= " & Val(LTSalarioI.Txt.EditValue) & vbCrLf
                Strsql += "And IntSalarioActual <= " & Val(LTSalarioF.Txt.EditValue) & vbCrLf
            End If



            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            Dim J As Integer
            J = 0



            For J = 0 To Lector.Rows.Count - 1
                Try


                    Empleado = Lector.Rows(J)("Empleado")
                    Contrato = Lector.Rows(J)("Contrato")
                    Salario = Lector.Rows(J)("Salario")
                    Call ActualizaSalario(Empleado, Contrato, Salario, RgTipoIncremento.EditValue, LtPorcentaje1.Txt.EditValue, LtValor.Txt.EditValue, 0)

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next J
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")

        Catch ex As Exception

        End Try


    End Sub
    Private Sub ActualizaSalario(ByVal PEmpleado As String, ByVal PContrato As Byte, ByVal PSalario As Double, ByVal PTipo As Byte, ByVal PPorCentaje As Double, ByVal Pvalor1 As Double, ByVal PDecimales As Byte)

        Dim Valor As Double
        Try


            If PTipo = 0 Then
                Valor = PSalario * (1 + PPorCentaje)
            Else
                Valor = PSalario + Pvalor1
            End If
            Valor = Math.Round(Valor, PDecimales)
            'Strsql = "Update TblEmpleados" & vbCrLf
            'Strsql += "Set IntSalarioActual = " & Valor & vbCrLf
            'Strsql += "Where StrIdEmpleado = '" & PEmpleado & "'" & vbCrLf
            'Cl_Funciones.EjecutaInstruccion(StrSql, 1)


            Strsql = "Update TblEmpleadosContratos" & vbCrLf
            Strsql += "Set IntSalarioActual = " & Valor & vbCrLf
            Strsql += "Where StrEmpleado = '" & PEmpleado & "'" & vbCrLf
            Strsql += "And IntContrato = " & PContrato & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            'Inserta un registro en la tabla de Salarios.
            Cl_FuncionesBD.InsertaSalario(PEmpleado, Valor, PContrato)

        Catch ex As Exception

        End Try

    End Sub


End Class
