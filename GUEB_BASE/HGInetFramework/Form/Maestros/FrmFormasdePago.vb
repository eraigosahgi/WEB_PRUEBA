Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmFormasdePago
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
        Me.Text = "Maestro de Formas de Pago"
        SQL = "SELECT IntIdFormaPago as Codigo" & vbCrLf
        SQL += ",StrDescripcion as Descripcion" & vbCrLf
        SQL += ",StrIdBancoFPago as BancoFPago" & vbCrLf
        SQL += ", IntFpGrupo as Grupo" & vbCrLf
        SQL += ", IntComision as Comision" & vbCrLf
        SQL += ", IntRetencion as Retencion" & vbCrLf
		SQL += ", IntConsulta as Consulta" & vbCrLf
		SQL += ", IntPos as Pos" & vbCrLf
        SQL += ", IntFpPuntosColombia as FpPuntosColombia" & vbCrLf
        SQL += ", StrCodigoDIAN as FormaDePagoDian" & vbCrLf
        SQL += "FROM TblFormasdePago"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		'Enlace de datos
		CMD.ds.Tables("TB1").Columns("Consulta").DefaultValue = 0
		CMD.ds.Tables("TB1").Columns("Pos").DefaultValue = 0

        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        TblBancoFPago.TxtClave.DataBindings.Add(New Binding("text", LECTOR, "BancoFPago", True))
        TxtComision.DataBindings.Add(New Binding("EditValue", LECTOR, "Comision", True))
        TxtRetencion.DataBindings.Add(New Binding("EditValue", LECTOR, "Retencion", True))
        ChkConsulta.DataBindings.Add(New Binding("Checked", LECTOR, "Consulta", True))
        TblFormasdePagoDian.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "FormaDePagoDian", True))
        ChkPos.DataBindings.Add(New Binding("Checked", LECTOR, "Pos", True))

        With CboGrupo1
            .DataBindings.Add("EditValue", LECTOR, "Grupo")
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("FormaPago")
            .Inicializa1()
            
        End With
		With CboFPPuntos
			.DataBindings.Add("EditValue", LECTOR, "FpPuntosColombia")
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("FormaPagoPColombia")
			.Inicializa1()

		End With


		'Filtro por defecto del buscar
		Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR

        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)

        FormatoGrid()
    End Sub

    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
        HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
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

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TxtDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region

   
  
End Class