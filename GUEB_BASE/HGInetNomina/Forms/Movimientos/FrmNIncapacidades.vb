'Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmNIncapacidades
    Inherits DevExpress.XtraEditors.XtraForm
    Private CtrlForma As Ctrl_FrmNIncapacidades
    Public Contrato As Integer

    Public Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_FrmNIncapacidades(Me)
    End Sub
    Private Sub CmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.guardar()
    End Sub
    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Text = "Incapacidades"
        Cl_FuncionesForms.CentrarForma(Me)
        TblEmpleado.TxtClave.Text = "*"
        Cl_FuncionesLiquidar.LeerAcumuladoMes(TblEmpleado, False, True, 1)
        'LeerAcumuladoMes(CboEmpleado, False, True, 1)
        CtrlForma.LeerDetalle()
    End Sub
    




    Private Sub HgiGrid1_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Delete Then
            CtrlForma.guardar()
        End If
    End Sub

    

    Private Sub HgiGrid1_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CtrlForma.guardar()
    End Sub

    Private Sub TblEmpleado_TeclaEnter(ByVal Sender As Object) Handles TblEmpleado.TeclaEnter
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim PAno As Integer
        Dim Pmes As Integer

        Contrato = Cl_FuncionesBD.GetEmpleadoCampoByte(TblEmpleado.TxtClave.Text, "IntContratoActual")
        'se capturan 
        PAno = Cl_VariablesGlobales.AgnoActual
        Pmes = Cl_VariablesGlobalesNomina.gIntMes
        Pmes = CShort(Pmes - 1)
        If Pmes = 0 Then
            PAno = PAno - 1
            Pmes = 12
        End If

        PDatFechaI = CDate(PAno & "-" & Pmes & "-01")
        PDatFechaF = CDate(PAno & "-" & Pmes & "-" & Cl_FuncionesFecha.DiasMes(Pmes))

        Ctrl_GeneralNomina.LeerAcumulados(TblEmpleado, 0, False, 0, 1, PDatFechaI, PDatFechaF, True, 0)
        CtrlForma.LeerDetalle()
    End Sub

    Private Sub HgiGrid1_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim PstrCondicion As String = ""
        Dim Fondo As String
        Dim empleado As String
        Try
            Respuesta = True
            PStrValor = CStr(e.Value)
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            If TblEmpleado.TxtClave.Text = "*" Then

                Exit Sub

            End If
            With DgrDetalle
                PintColumna = .GridView1.FocusedColumn.AbsoluteIndex
                PstrCampo = LCase(.GridView1.Columns(PintColumna).FieldName)

                empleado = .GridView1.GetRowCellValue(.GridView1.FocusedRowHandle, "Empleado")
                's valida si el empleado esta en *
                If empleado = "*" Or empleado Is Nothing Then
                    CtrlForma.LeerDetalle()
                    Exit Sub

                End If

                Select Case PstrCampo
                    Case "tipo"


                        Respuesta = True
                        PstrCondicion = ""
                        Select Case PStrValor
                            Case 0, 1
                                Fondo = Cl_FuncionesBD.GetEmpleadoCampoString(TblEmpleado.TxtClave.Text, "StrFondoSalud")
                            Case 4
                                Fondo = Cl_FuncionesBD.GetEmpresaCampoString("StrArp")
                            Case Else
                                Fondo = "0"

                        End Select




                        .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "Fondo", Fondo)
                    Case "fechafinal"
                        Dim FechaInicial As Date
                        Dim FechaFinal As Date
                        Dim dias As Short
                        Try
                            FechaInicial = .GridView1.GetRowCellValue(.GridView1.FocusedRowHandle, "FechaInicial")
                            FechaFinal = PStrValor
                            If FechaInicial > FechaFinal Then
                                Cl_FuncionesForms.MensajeCritico("La fecha inicial no puede ser posterior a la fecha Final")
                                Exit Sub
                            End If
                            dias = Cl_FuncionesFecha.DiasEntreFechas(FechaInicial, FechaFinal, 1)
                            .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "Dias", dias)
                        Catch ex As Exception
                        End Try


                    Case Else
                        'TxtPromedio.EditValue = Cl_FuncionesBD.GetAcumuladoCampoDouble(TblEmpleado.TxtClave.Text, Contrato, "IntValor3")




                End Select
                If Respuesta = False Then
                    e.ErrorText = PstrCondicion
                    e.Valid = False
                End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetalle_TeclaEnter(sender As Object, e As KeyEventArgs) Handles DgrDetalle.TeclaEnter
        Dim PstrCampo As String = ""
        Dim PintColumna As Integer
        Dim FechaInicial As String
        Dim FechaFinal As String

        With DgrDetalle
            Try
                PintColumna = .GridView1.FocusedColumn.AbsoluteIndex
                PstrCampo = LCase(.GridView1.Columns(PintColumna).FieldName)

                FechaInicial = .GridView1.GetRowCellValue(.GridView1.FocusedRowHandle, "FechaInicial")
                FechaFinal = .GridView1.GetRowCellValue(.GridView1.FocusedRowHandle, "FechaFinal")

                Select Case PstrCampo
                    Case "fechafinal"
                        If FechaInicial > FechaFinal Then
                            Cl_FuncionesForms.MensajeCritico("La fecha inicial no puede ser posterior a la fecha Final")
                            Exit Sub
                        End If
                        Dim nuevos_dias As Short = Cl_FuncionesFecha.DiasEntreFechas(FechaInicial, FechaFinal, 1)
                        .GridView1.SetFocusedRowCellValue("Dias", nuevos_dias)
                End Select
            Catch ex As Exception
            End Try

        End With
    End Sub
End Class