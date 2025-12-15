Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmTiposEvento
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDDet As Cl_EjecutarSQL
    Public CMDActividades As Cl_EjecutarSQL
    Public CMDEstados As Cl_EjecutarSQL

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

    ''' <summary>
    ''' Variable para validar todos los campos
    ''' </summary>
    ''' <remarks></remarks>
    Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Tipos de Evento"
        SQL = "SELECT StrIdTipo as Codigo"
		SQL += ",StrDescripcion as Descripcion "
		SQL += ",IntVisibilidad as Visible" & vbCrLf
		SQL += ",IntEstado as Estado" & vbCrLf
        SQL += "FROM TblTiposEvento"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
		TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
		ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
		ChkVisible.DataBindings.Add(New Binding("Checked", LECTOR, "Visible", True))

        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        HgiNavegar1.frm = Me
        HgiNavegar1.asignarforma()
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
    Private Sub GetAlertas()
        CMDDet = New Cl_EjecutarSQL(1)



        Try
            If HgiText1.Text <> "" Then
                SQL = "SELECT " & vbCrLf
                SQL += "StrTipoEvento as Tipo" & vbCrLf
                SQL += ",IntNivel as Nivel" & vbCrLf
                SQL += ",IntEstado as Estado" & vbCrLf
                SQL += ",StrUsuario as Usuario" & vbCrLf
                SQL += ",BolMail as Mail " & vbCrLf
                SQL += ",BolAlerta as Alerta " & vbCrLf
                SQL += ",BolTercero as 'Mail Tercero' " & vbCrLf

                SQL += " From TblEventosAlerta" & vbCrLf
                SQL += " Where StrTipoEvento ='" & HgiText1.Text & "'" & vbCrLf
                With DgrDetalle
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDDet.SelectSqlDataSet(SQL, "TB1").Tables(0)

                    CMDDet.ds.Tables(0).Columns("Tipo").DefaultValue = HgiText1.Text

                    .GridView1.Columns("Tipo").Visible = False
                    .GridView1.Columns("Nivel").Tag = "TblNivelEvento"
                    .GridView1.Columns("Usuario").Tag = "TblUsuarios"
                    .GridView1.Columns("Estado").Tag = "TblEstado"

                    '.GridView1.Columns("Tipo").Visible = False


                    DgrDetalle.Formatogrid(False)

                    DgrDetalle.AltoAnchoGrid(600, 600, 7)



                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Private Sub GetActividades()
        CMDActividades = New Cl_EjecutarSQL(1)



        Try
            If HgiText1.Text <> "" Then
                SQL = "SELECT " & vbCrLf
                SQL += "StrTipoEvento as Tipo" & vbCrLf
                SQL += ",StrActividad as Actividad" & vbCrLf
                SQL += ",IntOrden as Orden" & vbCrLf


                SQL += " From TblActividadTipoEvento" & vbCrLf
                SQL += " Where StrTipoEvento ='" & HgiText1.Text & "'" & vbCrLf
                With DgrActividades
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDActividades.SelectSqlDataSet(SQL, "TB1").Tables(0)

                    CMDActividades.ds.Tables(0).Columns("Tipo").DefaultValue = HgiText1.Text

                    .GridView1.Columns("Tipo").Visible = False
                    .GridView1.Columns("Actividad").Tag = "TblActividades"

                    '.GridView1.Columns("Tipo").Visible = False


                    DgrActividades.Formatogrid(False)

                    DgrActividades.AltoAnchoGrid(600, 600, 7)



                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub


    Private Sub GetEstados()
        CMDEstados = New Cl_EjecutarSQL(1)



        Try
            If HgiText1.Text <> "" Then
                SQL = "SELECT " & vbCrLf
                SQL += "StrTipoEvento as Tipo" & vbCrLf
                SQL += ",StrEstado as Estado" & vbCrLf
                SQL += ",IntOrden as Orden" & vbCrLf
                SQL += " From TblEstadosXTipoEvento" & vbCrLf
                SQL += " Where StrTipoEvento ='" & HgiText1.Text & "'" & vbCrLf
                SQL += "order by  IntOrden" & vbCrLf
                With DgrEstados
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDEstados.SelectSqlDataSet(SQL, "TB1").Tables(0)

                    CMDEstados.ds.Tables(0).Columns("Tipo").DefaultValue = HgiText1.Text

                    .GridView1.Columns("Tipo").Visible = False
                    .GridView1.Columns("Estado").Tag = "TblEstado"

                    DgrEstados.Formatogrid(False)

                    DgrEstados.AltoAnchoGrid(600, 600, 7)



                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

#End Region

#Region "Eventos Propios de la forma"

    Private Sub HgiText1_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        GetAlertas()
        GetActividades()
        GetEstados()
    End Sub
    
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

#End Region

  
    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CMDDet.GrabarGrid()
    End Sub

    Private Sub DgrActividades_Guardar(ByVal sender As Object) Handles DgrActividades.Guardar
        CMDActividades.GrabarGrid()
    End Sub

    Private Sub DgrEstados_Guardar(sender As Object) Handles DgrEstados.Guardar
        CMDEstados.GrabarGrid()
    End Sub
End Class