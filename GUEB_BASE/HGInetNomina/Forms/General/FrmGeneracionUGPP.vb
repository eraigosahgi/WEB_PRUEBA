Imports FworkHgi
Imports System.IO

Public Class FrmGeneracionUGPP
	Public FuncionesForms As New Cl_FuncionesForms(Me)
	Dim Control As New Ctrl_FrmGeneracionUGPP()
	Dim LectorSaldos As DataTable = New DataTable
	Dim PagosNoIncluidos As DataTable = New DataTable
	Dim LectorCargarCompensaciones As DataTable = New DataTable

    Private Sub FrmGeneracionUGPP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim fecha(3) As String
        DatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        DatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        DatFechaICom.EditValue = Cl_VariablesGlobales.FechaInicial
        DatFechaFCom.EditValue = Cl_VariablesGlobales.FechaFinal
        Cl_FuncionesForms.CentrarForma(Me)
        ArcArchivo.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\7000_" & Cl_FuncionesBD.GetEmpresaCampoString("StrNit") & "_" & fechaSinGuiones(Cl_VariablesGlobales.FechaFinal) & ".xlsx"
        ArcArchivoCom.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\7000_" & Cl_FuncionesBD.GetEmpresaCampoString("StrNit") & "_" & fechaSinGuiones(Cl_VariablesGlobales.FechaFinal) & ".xlsx"
    End Sub


    Private Sub CmdCargarSalarios_Click(sender As Object, e As EventArgs) Handles CmdCargarSalarios.Click
        Try
            If Cl_FuncionesFecha.Ano4(DatFechaI.EditValue) = Cl_FuncionesFecha.Ano4(DatFechaF.EditValue) Then
                Try
                    Cl_Funciones.IniciarBarrarProgreso("...Cargando Datos...", True, False)
                    LectorSaldos = Control.CargarSaldos(DatFechaI.EditValue, DatFechaF.EditValue)
                    DgrDatosSalario.DataSource = LectorSaldos
                    DgrDatosSalario.GridView1.Columns("Id").Visible = False
                    DgrDatosSalario.GridView1.Columns("Contrato").Visible = False
                    DgrDatosSalario.GridView1.Columns("IntEmpresa").Visible = False
                    Cl_Funciones.PararBarraProgreso()
                Catch ex As Exception

                    Cl_Funciones.PararBarraProgreso()
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Else
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("El rango de fechas debe estar en el mismo año.")
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

	Private Sub BtnCargarCom_Click(sender As Object, e As EventArgs) Handles BtnCargarCom.Click
		If Cl_FuncionesFecha.Ano4(DatFechaICom.EditValue) = Cl_FuncionesFecha.Ano4(DatFechaFCom.EditValue) Then
			Try
                Cl_Funciones.IniciarBarrarProgreso("...Generando Datos...", True, False)
                LectorCargarCompensaciones = Control.CargarCompensaciones(DatFechaICom.EditValue, DatFechaFCom.EditValue)
				DgrDatosCom.DataSource = LectorCargarCompensaciones
				DgrDatosCom.GridView1.Columns("contrato").Visible = False
				Cl_Funciones.PararBarraProgreso()
			Catch ex As Exception
                Cl_Funciones.PararBarraProgreso()
                Cl_Funciones.DesplegarError(ex)
			End Try
        Else
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico("El rango de fechas debe estar en el mismo año.")
		End If

	End Sub

	Private Sub BtnGenerarSalarios_Click(sender As Object, e As EventArgs) Handles BtnGenerarSalarios.Click
		Try

			Dim mensaje As String

			mensaje = "HGInet Nómina. Ofrece la opción de generar el archivo como mera herramienta para facilitar el proceso de elaboración y envío de la información." & vbCrLf & vbCrLf
			mensaje += "Los datos generados dependerán de la parametrización de los conceptos y la liquidación de nómina." & vbCrLf & vbCrLf
			mensaje += "La calidad y veracidad de la información reportada es de TOTAL responsabilidad del usuario." & vbCrLf & vbCrLf
			mensaje += "Si está de acuerdo presione Aceptar, de lo contrario cancele el proceso."

            If Cl_FuncionesForms.MensajeOkCancelar(mensaje) = DialogResult.Cancel Then
                Exit Sub
            End If

            Cl_Funciones.IniciarBarrarProgreso("...Generando Excel...", True, False)

			If LectorSaldos.Rows.Count > 0 Then
				Control.ExportarDataTableAExcelnomina(LectorSaldos, ArcArchivo.TxtArchivo.Text)
                'Control.ExportarDataTableAExcelHoja2(PagosNoIncluidos, ArcArchivo.TxtArchivo.Text)
                Cl_Funciones.PararBarraProgreso()

			Else
				Cl_Funciones.PararBarraProgreso()
				Cl_FuncionesForms.MensajeCritico("Debe de cargar primero la información a generar.")
			End If
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	Private Sub BtnGenerarCom_Click(sender As Object, e As EventArgs) Handles BtnGenerarCom.Click
		Try
			Cl_Funciones.IniciarBarrarProgreso("...Generando Excel...", True, False)
			If LectorCargarCompensaciones.Rows.Count > 0 Then
				Control.ExportarDataTableAExcelCompensacion(LectorCargarCompensaciones, ArcArchivoCom.TxtArchivo.Text)
				Cl_Funciones.PararBarraProgreso()
            Else
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Debe de cargar primero la información a generar.")
			End If
		Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

    Private Sub DatFechaF_EditValueChanged(sender As Object, e As EventArgs) Handles DatFechaF.EditValueChanged
        If DatFechaF.Text <> vbNullString Then
            ArcArchivo.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\7000_" & Cl_FuncionesBD.GetEmpresaCampoString("StrNit") & "_" & fechaSinGuiones(DatFechaF.Text) & ".xlsx"
            ArcArchivoCom.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\7000_" & Cl_FuncionesBD.GetEmpresaCampoString("StrNit") & "_" & fechaSinGuiones(DatFechaF.Text) & ".xlsx"
            Cl_VariablesGlobales.FechaFinal = DatFechaF.Text
        End If
    End Sub

    Function fechaSinGuiones(ByVal Fecha As Date)
        Dim fechaF = CStr(Fecha)
        Dim arrFecha(3) As String

        arrFecha = Split(fechaF, "-")

        Return arrFecha(0) + arrFecha(1) + arrFecha(2)
    End Function
End Class