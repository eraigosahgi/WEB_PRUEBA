Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmNovedades
    Inherits DevExpress.XtraEditors.XtraForm
    Private CtrlForma As Ctrl_FrmNovedades
    Public PTipo As Byte = 1
    Public FuncionesBd As New Cl_FuncionesBD(Me)
    Public Sub New(ByVal Tipo As Byte)
        PTipo = Tipo
        InitializeComponent()
        CtrlForma = New Ctrl_FrmNovedades(Me)
    End Sub
    Private Sub CmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.Guardar()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

		Select Case PTipo
            Case 1
                Me.Text = "Captura de Novedades por Empleado"
                TblPpal.Tabla = "TblEmpleados"
				TblPpal.titulo = "Empleado"

				TblSecu1.Tabla = "TblConceptosNom"
				TblSecu1.titulo = "Concepto"

				CboTurno.Tabla = "TblTurnos"
				CboTurno.titulo = "Turno"

            Case 2
                Me.Text = "Captura de Novedades por Concepto"
                TblPpal.Tabla = "TblConceptosNom"
				TblPpal.titulo = "Concepto"

				TblSecu1.Tabla = "TblEmpleados"
				TblSecu1.titulo = "Empleado"

				CboTurno.Tabla = "TblConceptosNom"
                CboTurno.titulo = "Concepto"

            Case 3
                Me.Text = "Captura de Novedades Concepto/Empleado"
                TblPpal.Visible = False
				CboTurno.Visible = False

				TblSecu1.Tabla = "TblEmpleados"
				TblSecu1.titulo = "Empleado"
				TblSecu2.Tabla = "TblConceptosNom"
				TblSecu2.titulo = "Concepto"

			Case Else


		End Select
		PanelTitulo.Width = 930
		Cl_FuncionesForms.CentrarForma(Me)


		CtrlForma.LeerDetalle(False)

		'Ocultas las pestañas Turno
		If Cl_VariablesGlobales.IdEdicion <= 2 Then
			TabGeneral.TabPages(1).PageVisible = False
		Else
			CtrlForma.LeerDetalleTurno(False)
		End If

		TblPpal.Focus()



    End Sub
    Private Sub OptGeneral_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptGeneral.CheckedChanged
		CtrlForma.LeerDetalle(True)
		CtrlForma.LeerDetalleTurno(True)
    End Sub

    Private Sub OptPeriodo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptPeriodo.CheckedChanged
        Try
            CtrlForma.LeerDetalle(True)
			CtrlForma.LeerDetalleTurno(True)


        Catch

        End Try
    End Sub

	Private Sub XmEmpleado_TeclaEnter1(ByVal Sender As Object) Handles TblPpal.TeclaEnter
		Try
			CtrlForma.LeerDetalle(False)
		Catch
		End Try
	End Sub
    Private Sub HgiGrid1_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Delete Then
            CtrlForma.Guardar()
        End If
    End Sub


	Private Sub HgiGrid1_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles HgiGrid1.CambiaColumna
		'CtrlForma.DatosFijosGrid()
		CtrlForma.CambiaFila()

	End Sub

	Private Sub HgiGrid1_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGrid1.CambiaFila
		CtrlForma.CambiaFila()
		CtrlForma.Guardar()
	End Sub


	Private Sub HgiGrid1_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles HgiGrid1.ValidatingEditor
		Dim Respuesta As Boolean = True
		Dim PStrValor As String
		Dim PstrCampo As String
		Dim PintColumna As Integer
		Dim PstrCondicion As String = ""
        Dim Mensaje As String = ""
        Dim RespuestaValidacion As Byte = 0
        Try

			Respuesta = True
			PStrValor = e.Value.ToString
			PintColumna = HgiGrid1.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = HgiGrid1.GridView1.Columns(PintColumna).FieldName

            ValidaCampos(PstrCampo, RespuestaValidacion, Mensaje, PStrValor, False, True)
            Select Case PstrCampo
				Case "Empleado"
					Try
						With HgiGrid1.GridView1
							.SetRowCellValue(.FocusedRowHandle, "Sucursal", Cl_FuncionesBD.GetEmpleadoCampoString(PStrValor, "StrSucursal"))
							.SetRowCellValue(.FocusedRowHandle, "CCosto", Cl_FuncionesBD.GetEmpleadoCampoString(PStrValor, "StrCCosto"))
							.SetRowCellValue(.FocusedRowHandle, "SubCCosto", Cl_FuncionesBD.GetEmpleadoCampoString(PStrValor, "StrSubCCosto"))
							.SetRowCellValue(.FocusedRowHandle, "Contrato", Cl_FuncionesBD.GetEmpleadoCampoInteger(PStrValor, "IntContratoActual"))



						End With
					Catch ex As Exception
						Cl_Funciones.DesplegarError(ex)
					End Try

					'If Val(PStrValor) > 120 Then
					'    Respuesta = False
					'    PstrCondicion = " No debe ser mayor a 120"
					'End If
			End Select
            If Respuesta = False Then
                e.ErrorText = " El campo " & HgiGrid1.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
                e.Valid = False
            End If
            If RespuestaValidacion = 2 Then
                e.ErrorText = Mensaje
                e.Valid = False
            End If
            DgrTurno.ActualizoColumna = True
        Catch ex As Exception
		End Try
	End Sub
    Private Sub ChkSoloFecha_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkSoloFecha.CheckedChanged
		CtrlForma.LeerDetalle(True)
		CtrlForma.LeerDetalleTurno(True)
    End Sub

    Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
		CtrlForma.LeerDetalle(True)
		CtrlForma.LeerDetalleTurno(True)
    End Sub

	Private Sub HgiGrid1_Guardar(ByVal sender As Object)
		CtrlForma.Guardar()
	End Sub

    Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        CtrlForma.Duplicar()
    End Sub

	Private Sub CboTurno_TeclaEnter(Sender As Object) Handles CboTurno.TeclaEnter
		CtrlForma.LeerDetalleTurno(True)
	End Sub

	Private Sub DgrTurno_Guardar(sender As Object) Handles DgrTurno.Guardar
		CtrlForma.GuardarTurno()
	End Sub

	Private Sub DgrTurno_CambiaColumna(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrTurno.CambiaColumna
		CtrlForma.CambiaFilaTurno()
	End Sub

    Private Sub DgrTurno_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrTurno.CambiaFila
        CtrlForma.CambiaFilaTurno()
        CtrlForma.GuardarTurno()
    End Sub

    Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean) As Boolean

        Dim Valida As Boolean

        Valida = False


        Select Case LCase(PstrCampo)
            Case "concepto"

                If Cl_FuncionesBD.GetConceptoNomCampoByte(PValor, "IntEstado") <> 1 Then
                    Respuesta = 2
                    PMensaje = " Concepto Inactivo"
                End If
        End Select

        Return Valida
    End Function

End Class