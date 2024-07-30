Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmVendedores
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>

    Public CMD As Cl_EjecutarSQL
    Public CMDComVentas As Cl_EjecutarSQL
    Public CMDComFPago As Cl_EjecutarSQL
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
    Dim RepTipoComision As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    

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
        HgiNavegar1.Iniciar()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Vendedores"
        StrSql = "SELECT StrIdVendedor as Codigo" & vbCrLf
        StrSql += ",StrNombre as Nombre" & vbCrLf
        StrSql += ",StrCargo as Cargo" & vbCrLf
        StrSql += ",StrSupervisor as Supervisor" & vbCrLf
        StrSql += ",IntListaPrecios as Lista" & vbCrLf
        StrSql += ",StrReferencia as Referencia" & vbCrLf
        StrSql += ",StrPwd as Pwd" & vbCrLf
        StrSql += ",IntEstado as Estado" & vbCrLf
        StrSql += ",StrVendDato1 as VendDato1" & vbCrLf
        StrSql += ",StrSucursal as Sucursal" & vbCrLf
        StrSql += "FROM TblVendedores" & vbCrLf
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos

        CMD.ds.Tables(0).Columns("Estado").DefaultValue = 1

        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
        Cargo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Cargo", True))
        Supervisor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Supervisor", True))
        ListaPr.DataBindings.Add(New Binding("Text", LECTOR, "Lista", True))
        TblReferencia.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Referencia", True))
        TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Pwd", True))
        TxtDato1.DataBindings.Add(New Binding("Text", LECTOR, "VendDato1", True))

        ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
        TblSucursal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Sucursal", True))



        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR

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

    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        GetComVentas()
        'GetComRecaudos()
        GetComFpago()
    End Sub
    Private Sub GetComVentas()
        CMDComVentas = New Cl_EjecutarSQL(1)
        Try
            If HgiText1.Text <> "" Then
                StrSql = "SELECT " & vbCrLf
                StrSql += "StrVendedor  as Vendedor" & vbCrLf
                StrSql += ",IntNro  as Nro" & vbCrLf
                StrSql += ",StrTipo  as Tipo" & vbCrLf
                StrSql += ",IntValorVenta  as VrVenta" & vbCrLf
                StrSql += ",IntComVenta as ComVenta" & vbCrLf
                StrSql += ",IntValorRecaudo as VrRecaudo" & vbCrLf
                Dim j As Integer
				For j = 1 To 7
					StrSql += ",IntRango" & j & "  as Rango" & j & vbCrLf
					StrSql += ",IntComRecaudo" & j & "  as ComRecaudo" & j & vbCrLf

				Next

                StrSql += " From tblparametrosComisiones" & vbCrLf
                StrSql += " WHERE StrVendedor ='" & HgiText1.Text & "'" & vbCrLf
                With DgrComVentas
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDComVentas.SelectSqlDataSet(StrSql, "TB1").Tables(0)


                    CMDComVentas.ds.Tables(0).Columns("Vendedor").DefaultValue = HgiText1.Text
                    .GridView1.Columns("Vendedor").Visible = False
                    .GridView1.Columns("Tipo").Tag = "TblTipos"


                    DgrComVentas.Formatogrid(False)
                    DgrComVentas.PonerFormatoColumna("VrVenta", Cl_VariablesGlobales.RePFormatoValorTot)
                    CMDComVentas.ds.Tables(0).Columns("VrVenta").DefaultValue = 0
                    DgrComVentas.PonerFormatoColumna("VrRecaudo", Cl_VariablesGlobales.RePFormatoValorTot)
                    CMDComVentas.ds.Tables(0).Columns("VrRecaudo").DefaultValue = 0
                    DgrComVentas.PonerFormatoColumna("ComVenta", Cl_VariablesGlobales.RepFormatoPorcentaje3)
                    CMDComVentas.ds.Tables(0).Columns("ComVenta").DefaultValue = 0

                    
					For j = 1 To 7
						CMDComVentas.ds.Tables(0).Columns("ComRecaudo" & j).DefaultValue = 0
						DgrComVentas.PonerFormatoColumna("ComRecaudo" & j, Cl_VariablesGlobales.RepFormatoPorcentaje3)
						CMDComVentas.ds.Tables(0).Columns("Rango" & j).DefaultValue = 0
						.GridView1.Columns("Rango" & j).DisplayFormat.FormatString = "n"


					Next
                    .GridView1.BestFitMaxRowCount = 4
                    .GridView1.BestFitColumns()

                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Private Sub DgrComVentas_Guardar(ByVal sender As Object) Handles DgrComVentas.Guardar
        CMDComVentas.GrabarGrid()
    End Sub

    Private Sub GetComFpago()
        CMDComFPago = New Cl_EjecutarSQL(1)

        With RepTipoComision
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
            .DataSource = Cl_Funciones.GetDatosFijos("TipoComisionFormadePago")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try

        End With
        Try
            If HgiText1.Text <> "" Then
                StrSql = "SELECT " & vbCrLf
                StrSql += "StrVendedor  as Vendedor" & vbCrLf
                StrSql += ",StrTipo  as Tipo" & vbCrLf
                StrSql += ",IntFormaPago  as FormaPago " & vbCrLf
                StrSql += ",IntComision as Comision" & vbCrLf
                StrSql += " From TblParametrosComisionFPago" & vbCrLf
                StrSql += " WHERE StrVendedor ='" & HgiText1.Text & "'" & vbCrLf
                With DgrComFpago
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDComFPago.SelectSqlDataSet(StrSql, "TB1").Tables(0)

                    CMDComFPago.ds.Tables(0).Columns("Vendedor").DefaultValue = HgiText1.Text
                    .GridView1.Columns("Vendedor").Visible = False
                    .GridView1.Columns("Tipo").ColumnEdit = RepTipoComision
                    .GridView1.Columns("FormaPago").Tag = "TblFormasdePago"
                    DgrComFpago.PonerFormatoColumna("Comision", Cl_VariablesGlobales.RepFormatoPorcentaje3)
                    CMDComFPago.ds.Tables(0).Columns("Comision").DefaultValue = 0
                    

                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Private Sub DgrComFpago_Guardar(ByVal sender As Object) Handles DgrComFpago.Guardar
        CMDComFPago.GrabarGrid()
    End Sub


    Public Sub Guardar()

        If Cl_VariablesGlobales.ValidaCampos Then
            Dim vendedor As New LibreriaValidacionesHGInet.Terceros.Vendedor

            vendedor.Codigo = HgiText1.Text
            vendedor.Nombre = HgiTextDescripcion.Text
            vendedor.ListaPrecio = CShort(ListaPr.EditValue)

            Try
                vendedor.Validar()
                CMDComVentas.GrabarGrid()
                HgiNavegar1.Guardar()
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try


            

        Else
            ' Cl_FuncionesForms.MensajeCritico( "Hay Campos que no cumplen los criterios")
        End If
    End Sub

End Class