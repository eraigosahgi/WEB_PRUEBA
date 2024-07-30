Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmBodegas
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDPreciosBodega As Cl_EjecutarSQL
    Dim SQL As String
    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim StrSql As String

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
    Private Sub FrmLoad(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        'Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
        HgiNavegar1.Iniciar()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Bodegas"
        StrSql = "SELECT IntIdBodega as Codigo" & vbCrLf
        StrSql += ",StrBodega as Descripcion" & vbCrLf
        StrSql += ",StrDireccion as Direccion" & vbCrLf
		StrSql += ",StrTelefono as Telefono" & vbCrLf
		StrSql += ",StrCiudad as Ciudad" & vbCrLf
		StrSql += ",StrResponsable as Responsable" & vbCrLf
        StrSql += ",StrTercero as Tercero" & vbCrLf
        StrSql += ",IntEstado as Estado" & vbCrLf
        StrSql += ",IntEcommerce as Ecommerce" & vbCrLf
        StrSql += ",IntListaPrecio as ListaPrecio" & vbCrLf
        StrSql += "FROM TblBodegas"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        HgiTextDireccion.DataBindings.Add(New Binding("Text", LECTOR, "Direccion", True))
		TxtTelefono.DataBindings.Add(New Binding("Text", LECTOR, "Telefono", True))
		TblCiudad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Ciudad", True))
		HgiTextResponsable.DataBindings.Add(New Binding("Text", LECTOR, "Responsable", True))
        HgiCTTer.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Tercero"))
        RgrEstado.DataBindings.Add(New Binding("EditValue", LECTOR, "Estado", True))
        ChkEcommerce.DataBindings.Add(New Binding("Checked", LECTOR, "Ecommerce", True))

        With CboListaPrecios
            .DataBindings.Add("EditValue", LECTOR, "ListaPrecio")
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("ListaPrecios")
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
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region

    Private Sub GetPreciosBodega()
        CMDPreciosBodega = New Cl_EjecutarSQL(1)
        Try
            If HgiText1.Text <> "" Then
                Sql = "SELECT " & vbCrLf
                SQL += " IntBodega as Bodega" & vbCrLf
                SQL += ",IntTipoTercero as TipoTercero" & vbCrLf
                SQL += ",StrProducto as Producto" & vbCrLf
                SQL += ",IntListaPrecios as ListaPrecio" & vbCrLf
                SQL += ",IntValorUnitario as ValorUnitario" & vbCrLf
                SQL += " From TblPreciosXBodegas" & vbCrLf
                SQL += " WHERE IntBodega='" & HgiText1.Text & "'" & vbCrLf

                With DgrListaPrecios
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDPreciosBodega.SelectSqlDataSet(SQL, "TB1").Tables(0)

                    CMDPreciosBodega.ds.Tables(0).Columns("Bodega").DefaultValue = HgiText1.Text
                    CMDPreciosBodega.ds.Tables(0).Columns("TipoTercero").DefaultValue = "0"
                    .GridView1.Columns("Bodega").Visible = False
                    .GridView1.Columns("TipoTercero").Tag = "TblTiposTercero"
                    .GridView1.Columns("Producto").Tag = "TblProductos"
                    .GridView1.Columns("ListaPrecio").ColumnEdit = Cl_Funciones.GetHgiLookup("ListaPrecios", 2)

                End With
                DgrListaPrecios.PonerFormatoColumna("ValorUnitario", Cl_VariablesGlobales.RepFormatoPrecio1)

            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' si se cambia el codigo de la bodega carga los precios 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub HgiText1_EditValueChanged(sender As Object, e As EventArgs) Handles HgiText1.EditValueChanged
        GetPreciosBodega()
    End Sub

    Public Sub Guardar()

        HgiNavegar1.Guardar()
        CMDPreciosBodega.GrabarGrid()
    End Sub
End Class