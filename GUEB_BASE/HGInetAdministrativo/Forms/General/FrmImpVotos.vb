Imports FworkHgi
Public Class FrmImpVotos
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Public Estado As Boolean = False
    Public TipoFormato As Integer = 9
    Public Destino As Integer
    Public Formato As Integer
    


    Public Sub New(ByRef PFecha As Date, ByRef PAsistente As String, ByRef PVotacion As String, ByRef pTipoFormato As Integer, ByRef pFormato As Integer)
        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        TipoFormato = pTipoFormato
        Formato = pFormato
        'Valores por defecto
        Estado = False
        TblAsistente.TxtClave.Text = PAsistente
        'TblAsistente._EsConsulta = True
        TblVotacion.TxtClave.Text = PVotacion
        'Formato
        EstablecerFormatos()
        CboFormato.EditValue = Formato
        'Destino
        HgiCIDestino.SelectedIndex = 1
        HgiCIDestino.SelectedIndex = Destino

        'TblAsistente.TxtClave.Text = PAsistente.TxtClave.Text
        TblVotacion.CampoClave1 = PFecha

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar que no sea mayor que la anterior
        Estado = True
            Destino = HgiCIDestino.SelectedIndex
        Formato = CboFormato.EditValue


            Me.Close()

    End Sub


    ''' <summary>
    ''' Carga el combo de formatos con los formatos disponibles segun el tipo de documento
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub EstablecerFormatos()
        Dim CMDFOR As New Cl_EjecutarSQL
        Dim SQL As String
        SQL = "Select IntIdFormato as Formato,StrNombre as Nombre from TblFormatosNet where IntTipo=" & TipoFormato
        With CboFormato
            .Properties.DisplayMember = "Formato"
            .Properties.ValueMember = "Formato"
            .Properties.DataSource = Nothing
            .Properties.DataSource = CMDFOR.SelectSql(SQL)
            .Properties.DropDownRows = CMDFOR.dt.Rows.Count
        End With
        
    End Sub


    

    
    Private Sub FrmImpVotos_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
End Class