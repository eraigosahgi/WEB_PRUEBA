Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmInmuebles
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
    Dim StrSql As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

    Public CmdPropietarios As Cl_EjecutarSQL
    Public CmdFacturacion As Cl_EjecutarSQL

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
    Public Sub Nuevo()
        HgiNavegar1.Nuevo()
        GetFacturacion()
        GetPropietarios()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Locales"
        StrSql = "SELECT StrIdLocal as Codigo,StrDescripcion as Descripcion, IntTipoLocal as TipoLocal"
        StrSql += ",StrArrendatario as Arrendatario"
        StrSql += ",StrPropietario as Propietario"
        StrSql += ",StrAdministrador as Administrador"
        StrSql += ", StrDelegado as Delegado"
        StrSql += ",IntArea1 as Area1"
        StrSql += ",IntArea2 as Area2"
        StrSql += ",IntCoef1 as Coef1"
        StrSql += ",IntCoef2 as Coef2"
        StrSql += ",IntCoef3 as Coef3"
        StrSql += ",IntCoef4 as Coef4"
        StrSql += ",IntCoef5 as Coef5"
        StrSql += ",StrUbicacion as Ubicacion"
        StrSql += ",StrCaracteristicas as Caracteristicas"
        StrSql += ",BloqueaIntereses as BloqueaIntereses"
        StrSql += ",BloqueaDF as BloqueaDF"
        StrSql += ",IntEstadoAsamblea as EstadoAsamblea"
        StrSql += " FROM TblLocales"
        CMD = New Cl_EjecutarSQL(1)
        CmdPropietarios = New Cl_EjecutarSQL(1)

        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()
        With CboTipoInmueble
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoInmueble")
            .Inicializa1()
            
        End With
        CMD.ds.Tables("TB1").Columns("EstadoAsamblea").DefaultValue = 1
        CMD.ds.Tables("TB1").Columns("Arrendatario").DefaultValue = "0"
        CMD.ds.Tables("TB1").Columns("Propietario").DefaultValue = "0"
        CMD.ds.Tables("TB1").Columns("Administrador").DefaultValue = "0"
        CMD.ds.Tables("TB1").Columns("Delegado").DefaultValue = "0"

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        PropietarioPpal.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Propietario", True))
        Arrendatario.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Arrendatario", True))
        Administrador.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Administrador", True))
        Delegado.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Delegado", True))
        CboTipoInmueble.DataBindings.Add("EditValue", LECTOR, "TipoLocal")
        Area1.DataBindings.Add("EditValue", LECTOR, "Area1")
        Area2.DataBindings.Add("EditValue", LECTOR, "Area2")
        Coeficiente1.DataBindings.Add("EditValue", LECTOR, "Coef1")
        Coeficiente2.DataBindings.Add("EditValue", LECTOR, "Coef2")
        Coeficiente3.DataBindings.Add("EditValue", LECTOR, "Coef3")
        Coeficiente4.DataBindings.Add("EditValue", LECTOR, "Coef4")
        Coeficiente5.DataBindings.Add("EditValue", LECTOR, "Coef5")
        Ubicacion.DataBindings.Add("EditValue", LECTOR, "Ubicacion")
        Caracteristicas.DataBindings.Add("EditValue", LECTOR, "Caracteristicas")
        ChkBloqueaIntereses1.DataBindings.Add(New Binding("Checked", LECTOR, "BloqueaIntereses", True))
        ChkBloqueaDF.DataBindings.Add(New Binding("Checked", LECTOR, "BloqueaDF", True))
        ChkEstadoAsamblea.DataBindings.Add(New Binding("Checked", LECTOR, "EstadoAsamblea", True))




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

    Private Sub GetPropietarios()
        Dim Sql As String
        Try

            Sql = "SELECT" & vbCrLf
            Sql += "StrLocal as Codigo," & vbCrLf
            Sql += "StrPropietario as Propietario," & vbCrLf
            Sql += "IntPorcentaje as Porcentaje" & vbCrLf
            Sql += " From TblLocalesPropietarios" & vbCrLf
            Sql += " WHERE StrLocal ='" & HgiText1.Text & "'" & vbCrLf
            Sql += " ORDER BY StrPropietario"
            DgrPropietarios.DataSource = Nothing
            DgrPropietarios.DataSource = CmdPropietarios.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
            CmdPropietarios.ds.Tables(0).Columns("Codigo").DefaultValue = HgiText1.Text
            DgrPropietarios.GridView1.Columns("Codigo").Visible = False
            DgrPropietarios.GridView1.Columns("Propietario").Tag = "TblTerceros"
            DgrPropietarios.Formatogrid(False)
            DgrPropietarios.AltoAnchoGrid(400, 400, 4)
            DgrPropietarios.GridView1.FocusedColumn = DgrPropietarios.GridView1.Columns("Propietario")
            DgrPropietarios.GridView1.MoveLast()
            DgrPropietarios.Focus()
            MostrarPropietarios()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Private Sub GetFacturacion()
        Dim Dgr As HgiGrid
        Dgr = DgrFacturacion
        CmdFacturacion = New Cl_EjecutarSQL(1)
        Dim Strsql As String
        Try

            Strsql = "SELECT StrTercero as Tercero"
            Strsql = Strsql & ",StrProducto as Producto"
            Strsql = Strsql & ",StrLocal as Inmueble"
            Strsql = Strsql & ",StrSerie as Serie"
            Strsql = Strsql & ",IntCantidad as Cantidad"
            Strsql = Strsql & ",IntValor as Valor"
            Strsql = Strsql & ",IntDescuento as Dcto"
            Strsql = Strsql & ",Grupo as Grupo"
            Strsql = Strsql & ",Tipo as TipoFra"

            Strsql = Strsql & ",DatFechaInicial as Desde"
            Strsql = Strsql & ",DatFechaFinal as Hasta"
            Strsql += ",StrDetalle as Detalle"
            Strsql = Strsql & " FROM TblFacturaserie"
            Strsql = Strsql & " WHERE StrLocal ='" & HgiText1.Text & "'" & vbCrLf
            Strsql = Strsql & " ORDER BY StrProducto,StrTercero"

            Dgr.DataSource = Nothing
            Dgr.DataSource = CmdFacturacion.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            CmdFacturacion.ds.Tables(0).Columns("Inmueble").DefaultValue = HgiText1.Text

            Dgr.GridView1.Columns("Inmueble").Visible = False
            Dgr.GridView1.Columns("Serie").Visible = False
            Dgr.GridView1.Columns("Tercero").Tag = "TblTerceros"
            Dgr.GridView1.Columns("Producto").Tag = "TblProductos"


            Dgr.Formatogrid(False)
            Dgr.AltoAnchoGrid(810, 600, 7)
            Dgr.GridView1.Columns("Detalle").Width = 170
            Dgr.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidadPH
            Dgr.PonerFormatoColumna("Dcto", Cl_VariablesGlobales.RepFormatoPorcentaje2)






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Public Sub Guardar()
        Try
            Cl_VariablesGlobales.ValidaCampos = True
            If Cl_VariablesGlobales.ValidaCampos Then
                HgiNavegar1.Guardar()
            Else
                Cl_FuncionesForms.MensajeCritico( "Hay Campos que no cumplen los criterios")
            End If
            GuardarPropietarios()
            GuardarFacturacion()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        GetPropietarios()
        GetFacturacion()



    End Sub

#End Region

    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        If HgiNavegar1.Operacion <> HgiNavegar.Accion.Editar And HgiNavegar1.Operacion <> HgiNavegar.Accion.Nuevo Then
            GetPropietarios()
            GetFacturacion()
        End If

    End Sub

    Private Sub DgrPropietarios_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrFacturacion.CambiaColumna
        Dim Pcampo As String


        With DgrPropietarios.GridView1
            Pcampo = .FocusedColumn.FieldName
            Try
                .SetRowCellValue(.FocusedRowHandle, "Codigo", HgiText1.Text)
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End With
    End Sub
    Private Sub DgrFacturacion_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrFacturacion.CambiaColumna
        Dim Pcampo As String


        With DgrFacturacion.GridView1
            Pcampo = .FocusedColumn.FieldName
            Try
                .SetRowCellValue(.FocusedRowHandle, "Inmueble", HgiText1.Text)
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End With
    End Sub

    Private Sub DgrPropietarios_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrPropietarios.CambiaFila
        Try
            MostrarPropietarios()
        Catch ex As Exception

        End Try
        Try
            GuardarPropietarios()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub DgrFacturacion_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrFacturacion.CambiaFila
        Try
            With DgrFacturacion.GridView1
                TerceroFactura.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Tercero")
                Producto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Producto")
            End With
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try
        Try
            GuardarFacturacion()
        Catch ex As Exception

        End Try


    End Sub
    Private Sub GuardarPropietarios()
        Dim str As String
        Try
            If CmdPropietarios.ds.HasChanges Then
                str = CmdPropietarios.ActualizarDatosDataSet(cmdPropietarios.ds, "TB1")
                If str = "OK" Then
                Else
                    Cl_FuncionesForms.MensajeCritico( str)
                End If
            End If
        Catch ex As Exception
        End Try

    End Sub
    Private Sub GuardarFacturacion()
        CmdFacturacion.GrabarGrid()

    End Sub
    Private Sub MostrarPropietarios()
        With DgrPropietarios.GridView1
            Propietario1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Propietario")
            Representante.TxtClave.Text = Cl_FuncionesBD.GetTerceroCampoString(Propietario1.TxtClave.Text, "StrRepresentante")


        End With
    End Sub


End Class