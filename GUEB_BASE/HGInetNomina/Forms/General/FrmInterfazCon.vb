Imports FworkHgi
'Imports System.Array
Imports System.IO

Public Class FrmInterfazCon
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
		Dim NroEmpresas As Integer	= Cl_FuncionesBD.EmpresasInstaladas()
        DatFecha.EditValue = Cl_FuncionesBD.GetCalendarioNomCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")
        Documento.Text = Cl_VariablesGlobales.AgnoActual & Cl_VariablesGlobales.PeriodoActual
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntIdentificacionAlt") = 1 Then
            'ChkActualiza1.Enabled = False
        End If

		If NroEmpresas > 1 And Cl_VariablesGlobales.EmpresaActual <> 1
			ChkIntEmp1.Enabled = True
		End If


    End Sub
    Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Generar.Click
        
        If Cl_FuncionesBD.ValidaComprobante(Comprobante.TxtClave.Text) Then
            Procesar(RgDestino.EditValue)
        Else
            Comprobante.Focus()

        End If

    End Sub
    Private Sub Procesar(ByVal PDestino As Byte)

        Try
            Cl_Funciones.IniciarBarrarProgreso(" ... Generando Interfaz Contable ... ", True, False)

            Dim VArchivo1 As String
			Dim Empresa_Actual = Cl_VariablesGlobales.EmpresaActual
            VArchivo1 = ArcArchivo.TxtArchivo.Text
            Dim VPlano As StreamWriter

            If PDestino = 0 Then
                Cl_FuncionesArchivos.EliminarArchivo(VArchivo1)
                VPlano = New StreamWriter(VArchivo1)
            Else
                VArchivo1 = "sdf"
                VPlano = Nothing
            End If

			If ChkIntEmp1.Checked = True
				Cl_VariablesGlobales.EmpresaActual = 1
			End If


            Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.MesActual, Me.Comprobante, Documento.Text, "0", TblSucursal, TblCCosto, TblSubCCosto, TblEmpleados1, 3, RgTipo.EditValue, 1, Me.DatFecha.EditValue, PDestino, 1, ChkGeneral.EditValue, ChkVacaciones.EditValue, ChkRetirados.EditValue, VPlano)

			If ChkIntEmp1.Checked = True And Empresa_Actual <> Cl_VariablesGlobales.EmpresaActual
				Cl_VariablesGlobales.EmpresaActual = Empresa_Actual
			End If
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As DirectoryNotFoundException
            Cl_Funciones.DesplegarError(ex)
        Catch ex As ArgumentException
            Cl_Funciones.DesplegarError(ex)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub



    Private Sub RgDestino_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgDestino.SelectedIndexChanged
        If RgDestino.EditValue = 1 Then
            ArcArchivo.Enabled = False
        Else
            ArcArchivo.Enabled = True

        End If
    End Sub

    Private Sub CmdEmpleados_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEmpleados.Click
        FuncionesBd.ActualizaTercerosdeEmpleados(TblEmpleados, ChkActualizaEmp.Checked)
    End Sub

End Class