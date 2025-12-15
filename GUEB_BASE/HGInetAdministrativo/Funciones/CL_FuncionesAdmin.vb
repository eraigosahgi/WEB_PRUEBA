'Option Strict On
Option Explicit On
Imports FworkHgi
Imports Microsoft.VisualBasic

''' <summary>
''' Funciones de Fast-Report
''' </summary>
''' <remarks></remarks>
Public Class CL_FuncionesAdmin
    Dim Forma As Form
    Dim Funcionesbd As Cl_FuncionesBD

    Public Sub MostrarEmpresaYPeriodo1()
        FrmPpalAdmin.Empresa.EditValue = Cl_Funciones.ConsultarDescripcion("TblEmpresas", Cl_VariablesGlobales.EmpresaActual, "", "")

        FrmPpalAdmin.Periodo.EditValue = String.Format("{0} de {1}", Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.AgnoActual)
        'Cl_VariablesGlobales.EstadoPeriodo = Cl_FuncionesBD.GetEstadoAplicacion(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)
        'If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, False) = True Then
        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, True, False) = True Then
            FrmPpalAdmin.HuCerrado.Caption = "Guardar Periodo"
            FrmPpalAdmin.OpcPeriodo.ImageIndex = 82
            FrmPpalAdmin.OpcPeriodo.LargeImageIndex = 82
            FrmPpalAdmin.Periodo.EditValue = Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual & " (Abierto)"
        Else
            FrmPpalAdmin.HuCerrado.Caption = "Abrir Periodo"
            FrmPpalAdmin.OpcPeriodo.ImageIndex = 100
            FrmPpalAdmin.OpcPeriodo.LargeImageIndex = 100
            FrmPpalAdmin.Periodo.EditValue = Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual & " (Guardado)"
        End If
    End Sub






    Public Sub New(PForma As Form)
        Forma = PForma
        Funcionesbd = New Cl_FuncionesBD(Forma)


    End Sub
End Class
