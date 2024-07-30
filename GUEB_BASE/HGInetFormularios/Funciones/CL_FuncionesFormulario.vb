Imports System.IO
Imports FworkHgi
Imports System.Windows.Forms
Imports HGInetLibreriaDTOs.Modelos
Imports DevExpress.XtraEditors.DXErrorProvider
Imports DevExpress.XtraEditors

Public Class CL_FuncionesFormulario


    Public Shared Sub TblTercero_MostrarMaestro(ByVal Ptercero As String)
        Cl_Funciones.IniciarBarrarProgreso("... Iniciando Maestro...", True, False)
        Dim frm As Object = Nothing
        Dim POpcion As String

        If Cl_VariablesGlobales.IdAplicativo = 4 And Cl_VariablesGlobales.BolMuestraTerceroF11 = False Then
            frm = New FrmTercerosSimple
        Else
            frm = New FrmTerceros
        End If
        Try

            POpcion = frm.Tag.ToString
        Catch ex As Exception
            POpcion = ""
        End Try
        Dim HgiNavegar1 As New HgiNavegar
        If Cl_Versiones.ActivarOperacionesBarra(HgiNavegar1, POpcion) = True Then
            Cl_VariablesGlobales.PCodigo = Ptercero

            If Cl_Funciones.ChequeaForma() = 1 Then
                frm.ShowDialog()
            Else
                frm.MdiParent = Cl_VariablesGlobales.FormaPpal
                frm.Show()
            End If

            If Len(Ptercero) > 0 Then
                If Cl_VariablesGlobales.CampoActual = "Codigo" Then
                    frm.hginavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Ptercero & "'"

                Else
                    frm.hginavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '%" & Ptercero & "%'"
                End If
                frm.hginavegar1.buscar(False)
            End If
        End If
    End Sub
    Public Shared Sub TblProductos_MostrarMaestro(ByVal Producto As String)
		Dim frm As Object = Nothing
		Dim POpcion As String

		frm = New FrmProductos
		Try

			POpcion = frm.Tag.ToString
		Catch ex As Exception
			POpcion = ""
		End Try
		Dim HgiNavegar1 As New HgiNavegar
		If Cl_Versiones.ActivarOperacionesBarra(HgiNavegar1, POpcion) = True Then
			Cl_VariablesGlobales.PCodigo = Producto

			If Cl_Funciones.ChequeaForma() = 1 Then

                frm.Show()
            Else
				frm.MdiParent = Cl_VariablesGlobales.FormaPpal
				frm.Show()
			End If

			If Len(Producto) > 0 Then
				If Cl_VariablesGlobales.CampoActual = "Codigo" Then
					frm.hginavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Producto & "'"

				Else
					frm.hginavegar1.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '%" & Producto & "%'"
				End If
				frm.hginavegar1.buscar(False)
			End If
		End If
	End Sub
End Class
