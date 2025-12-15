Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array


Public Class FrmCambioEmpresaEmpl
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
        

    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub













    Private Sub HgiGroup1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiGroup1.Enter

    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        CambiarEmpresa()
    End Sub
    Private Sub CambiarEmpresa()
        Dim Strsql As String
        Dim Empleado As String
        Try

            Strsql = "Select StrIdEmpleado as Empleado" & vbCrLf
            Strsql += "From TblEmpleados" & vbCrLf
            'Strsql += "Inner join TblEmpleadosContratos On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado and TblEmpleadosContratos.IntContrato = TblEmpleados.IntContratoActual " & vbCrLf
            Strsql += "Where TblEmpleados.IntEstado = 1" & vbCrLf
            ''Strsql += "And TblEmpleados.IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblSucursal, "StrSucursal")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblCCosto, "StrCCosto")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblSubCCosto, "StrSubCCosto")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblCargo, "Tblempleadoscontratos.StrCargo")
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrIdEmpleado")


            


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            Dim J As Integer
            J = 0



            For J = 0 To Lector.Rows.Count - 1
                Try


                    Empleado = Lector.Rows(J)("Empleado")
                    Call ActualizaEmpresa(Empleado, TblEmpresa.TxtClave.Text)

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next J
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")

        Catch ex As Exception

        End Try


    End Sub
    Private Sub ActualizaEmpresa(ByVal PEmpleado As String, ByVal PEmpresa As Integer)
        Try


            Strsql = "Update TblEmpleados" & vbCrLf
            Strsql += "Set IntEmpresaE = " & PEmpresa & vbCrLf
            Strsql += "Where StrIdEmpleado = '" & PEmpleado & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Catch ex As Exception

        End Try

    End Sub


End Class
