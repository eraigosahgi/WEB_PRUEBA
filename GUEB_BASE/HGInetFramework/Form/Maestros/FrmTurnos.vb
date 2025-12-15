Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmTurnos
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL

    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim SQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource



#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Turnos"
        SQL = "SELECT IntIdTurno as Codigo"
        SQL += ",StrDescripcion as Descripcion "
        SQL += ",IntHoraI as HoraInicial"
        SQL += ",IntHoraF as HoraFinal"
        SQL += ",IntHorasBase as HorasBase"
        SQL += ",IntTrabajaFestivos as TrabajaFestivos"
        SQL += ",IntCompensaFestivos as CompensaFestivos"
        SQL += ",IntTiempo as Tiempo"
        SQL += ",IntBaseFactura as BaseFactura"
        SQL += ",IntDescanso as Descanso"
        SQL += " FROM TblTurnos"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()



        CMD.ds.Tables("TB1").Columns("TrabajaFestivos").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("CompensaFestivos").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("BaseFactura").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("Descanso").DefaultValue = 0
        'Enlace de datos


        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiText2.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        TxtHoraI.DataBindings.Add(New Binding("EditValue", LECTOR, "HoraInicial", True))
        TxtHoraF.DataBindings.Add(New Binding("EditValue", LECTOR, "HoraFinal", True))
        HgiText3.DataBindings.Add(New Binding("Text", LECTOR, "HorasBase", True))
        TxtTiempo.DataBindings.Add(New Binding("Text", LECTOR, "Tiempo", True))
        ChkTrabajaFestivos.DataBindings.Add(New Binding("Checked", LECTOR, "TrabajaFestivos", True))
        ChkCompensaFestivos.DataBindings.Add(New Binding("Checked", LECTOR, "CompensaFestivos", True))
        ChkBaseFactura.DataBindings.Add(New Binding("Checked", LECTOR, "BaseFactura", True))
        ChkDescanso.DataBindings.Add(New Binding("Checked", LECTOR, "Descanso", True))
        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        'HgiGrid1.GridView1.Columns(2).ColumnEdit = Me.RepositoryItemTimeEdit1
        'HgiGrid1.GridView1.Columns(3).ColumnEdit = Me.RepositoryItemTimeEdit1
        'HgiGrid1.GridView1.Columns(5).ColumnEdit = Me.RepositoryItemCheckEdit1
        'HgiGrid1.GridView1.Columns(6).ColumnEdit = Me.RepositoryItemCheckEdit1

        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)
        '
        FormatoGrid()
    End Sub

    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(true)
    End Sub

    Public Sub Guardar()
        If Cl_VariablesGlobales.ValidaCampos Then
            If ValidaDatos() Then
                HgiNavegar1.Guardar()
            End If
        End If

    End Sub
    Private Function ValidaDatos() As Boolean
        Dim Msg As String = ""

        If IsDate(TxtHoraI.EditValue) = False Then
            Msg = "Formato de Hora Inicial no válido"
            Cl_FuncionesForms.MensajeCritico(Msg)
            TxtHoraI.Focus()
            Return False
        End If
        If IsDate(TxtHoraF.EditValue) = False Then
            Msg = "Formato de Hora Final no válido"
            Cl_FuncionesForms.MensajeCritico(Msg)
            TxtHoraF.Focus()
            Return False
        End If
        
        Return True





    End Function


    ''' <summary>
    ''' Ordenar
    ''' </summary>
    ''' <param name="Campo"></param>
    ''' <param name="Asc"></param>
    ''' <remarks></remarks>
    Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
        Dim PAsc As String
        If Asc = 1 Then
            PAsc = " Asc"
        Else
            PAsc = " Desc"
        End If
        LECTOR.Sort = Campo & PAsc
    End Sub

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText2.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub

	Private Sub CmdActualizarE_Click(sender As Object, e As EventArgs) Handles CmdActualizarE.Click
		Dim Strsql As String
		Dim j As Integer
		Dim Actualiza As Boolean = True

		'Se actualiza las horas de todos los empleados que estan asociados al Turno
		Try
			Strsql = "Update tblempleados" & vbCrLf
			Strsql += "Set IntHorasDia = " & HgiText3.Text & vbCrLf
			Strsql += " where IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntTurno = " & HgiText1.Text & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		Catch ex As Exception
			  Actualiza = False
		End Try
		


		Strsql = "select Count(StrIdEmpleado) as Cantidad from tblempleados" & vbCrLf
		Strsql += " where IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntTurno = " & HgiText1.Text & vbCrLf
		Try
           j = CInt(Cl_VariablesGlobales.RetornaSql(Strsql))
        Catch ex As Exception

        End Try

		If Actualiza = True
			 Cl_FuncionesForms.MensajeInforma("Se actualizan " & j & " Empleados asociados a este turno.")
		else
			Cl_FuncionesForms.MensajeCritico("No se pudo actualizar las Horas Diarias en los empleados pertenecientes a este turno.")
		End If
		
        
	End Sub
#End Region



End Class