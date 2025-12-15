Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmOportunidades
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Dim cmdAc As New Cl_EjecutarSQL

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
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
        TblParametro1.titulo = Cl_VariablesGlobales.TerParametro1
        If TblParametro1.titulo = "" Then
            TblParametro1.Visible = False
        End If
        TblParametro2.titulo = Cl_VariablesGlobales.TerParametro2
        If TblParametro2.titulo = "" Then
            TblParametro2.Visible = False
        End If
        TblCrmParametro1.titulo = Cl_VariablesGlobales.CRMParametro1
        If TblCrmParametro1.titulo = "" Then
            TblCrmParametro1.Visible = False
        End If
        TblCrmParametro2.titulo = Cl_VariablesGlobales.CRMParametro2
        If TblCrmParametro2.titulo = "" Then
            TblCrmParametro2.Visible = False
        End If

    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Oportunidades"
        StrSql = "SELECT IdOportunidad as Codigo" & vbCrLf
        StrSql += ",Nombre" & vbCrLf
        StrSql += ",Direccion" & vbCrLf
        StrSql += ",Telefono" & vbCrLf
        StrSql += ",StrCelular as celular" & vbCrLf
        StrSql += ",Email" & vbCrLf
        StrSql += ",Contacto" & vbCrLf
        StrSql += ",Cargo" & vbCrLf
        StrSql += ",Usuario" & vbCrLf
        StrSql += ",Interes" & vbCrLf
        StrSql += ",Fecha" & vbCrLf
        StrSql += ",CierreEst" & vbCrLf
        StrSql += ",PrActual" & vbCrLf
        StrSql += ",Satisfaccion" & vbCrLf
        StrSql += ",Fuente" & vbCrLf
        StrSql += ",Parametro1" & vbCrLf
        StrSql += ",Parametro2" & vbCrLf
        StrSql += ",Vendedor" & vbCrLf
        StrSql += ",Presupuesto" & vbCrLf
        StrSql += ",PrCompetidor" & vbCrLf
        StrSql += ",Estado" & vbCrLf
        StrSql += ",FechaCierre" & vbCrLf
        StrSql += ",Resultado" & vbCrLf
        StrSql += ",Causa" & vbCrLf
        StrSql += ",Observaciones" & vbCrLf
        StrSql += ",Empresa" & vbCrLf
        StrSql += ",Contacto2" & vbCrLf
        StrSql += ",TelContacto2" & vbCrLf
        StrSql += ",StrCrmParametro1 AS CrmParametro1" & vbCrLf
        StrSql += ",StrCrmParametro2 AS CrmParametro2" & vbCrLf
        StrSql += "FROM TblOportunidades" & vbCrLf
        If Cl_VariablesGlobales.Usuario.OtrosUsuarios = 0 Then
            StrSql += "Where Usuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        End If
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        CMD.ds.Tables("TB1").Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
        CMD.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
        CMD.ds.Tables("TB1").Columns("PrActual").DefaultValue = "01"
        CMD.ds.Tables("TB1").Columns("PrCompetidor").DefaultValue = "01"
        CMD.ds.Tables("TB1").Columns("Estado").DefaultValue = "01"
        CMD.ds.Tables("TB1").Columns("Resultado").DefaultValue = "01"
        CMD.ds.Tables("TB1").Columns("Causa").DefaultValue = "01"


        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        Nombre.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
        Direccion.DataBindings.Add(New Binding("Text", LECTOR, "Direccion", True))
        Telefono.DataBindings.Add(New Binding("Text", LECTOR, "Telefono", True))
        TxtCelular.DataBindings.Add(New Binding("Text", LECTOR, "Celular", True))
        Email.DataBindings.Add(New Binding("Text", LECTOR, "Email", True))
        Contacto.DataBindings.Add(New Binding("Text", LECTOR, "Contacto", True))
        TblCargo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Cargo", True))
        Usuario.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Usuario", True))
        Interes.DataBindings.Add(New Binding("Text", LECTOR, "Interes", True))
        Fecha.DataBindings.Add(New Binding("Text", LECTOR, "Fecha", True))
        CierreEstimado.DataBindings.Add(New Binding("Text", LECTOR, "CierreEst", True))
        ProveedorActual.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "PrActual", True))
        Satisfaccion.DataBindings.Add(New Binding("Text", LECTOR, "Satisfaccion", True))
        TblFuente.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Fuente", True))
        TblParametro1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro1", True))
        TblParametro2.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Parametro2", True))
        Vendedor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Vendedor", True))
        Presupuesto.DataBindings.Add(New Binding("Text", LECTOR, "Presupuesto", True, 0, "0", "#,#"))
        'Presupuesto.DataBindings.Add(New Binding("Text", LECTOR, "Presupuesto", True, DataSourceUpdateMode.OnValidation, 0, "#,#"))
        ProveedorCompetidor.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Prcompetidor", True))
        TblEstado.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Estado", True))
        FechaCierre.DataBindings.Add(New Binding("Text", LECTOR, "FechaCierre", True))
        Resultado.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Resultado", True))
        Causa.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Causa", True))
        Observaciones.DataBindings.Add(New Binding("Text", LECTOR, "Observaciones", True))
        Contacto2.DataBindings.Add(New Binding("Text", LECTOR, "Contacto2", True))
        TelContacto2.DataBindings.Add(New Binding("Text", LECTOR, "TelContacto2", True))
        TblCrmParametro1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CrmParametro1", True))
        TblCrmParametro2.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CrmParametro2", True))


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

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

#End Region

    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        Try
            LeerOportunidadAct(False)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub LeerOportunidadAct(ByVal Foco As Boolean)
        Dim StrSql As String
        Dim StrCondicion As String = ""

        Try
            StrCondicion = " Where Oportunidad = '" & HgiText1.Text & "'" & vbCrLf

            StrSql = "Select IdCita,StrTercero,Oportunidad " & vbCrLf
            StrSql += ",StrActividad as Actividad" & vbCrLf
            StrSql += ",StrUsuario as Usuario" & vbCrLf
            StrSql += ",DatInicio as FechaI" & vbCrLf
            StrSql += ",DatFinal as FechaF" & vbCrLf
            StrSql += ",StrObservaciones as Detalle" & vbCrLf
            StrSql += ",IntEstado as Estado" & vbCrLf
            StrSql += ",BitRecordar as Recordar" & vbCrLf
            StrSql += ",BitAgendar as Agendar" & vbCrLf
            StrSql += ",BitvolverRecordar as VRecordar" & vbCrLf
            StrSql += ",IntClasificacion as Clasificacion" & vbCrLf
            StrSql += ",BitTodoDia as TodoDia" & vbCrLf
            StrSql += "From TblCitas" & vbCrLf
            StrSql += StrCondicion & vbCrLf
            StrSql += "Order By DatInicio asc" & vbCrLf

            DgrActi.DataSource = cmdAc.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            cmdAc.ds.Tables(0).Columns("Oportunidad").DefaultValue = HgiText1.Text
            cmdAc.ds.Tables(0).Columns("Usuario").DefaultValue = Cl_VariablesGlobales.Usuario.Usuario
            cmdAc.ds.Tables(0).Columns("StrTercero").DefaultValue = "0"
            cmdAc.ds.Tables(0).Columns("Estado").DefaultValue = 3
            cmdAc.ds.Tables(0).Columns("FechaI").DefaultValue = Now
            cmdAc.ds.Tables(0).Columns("FechaF").DefaultValue = Now
            cmdAc.ds.Tables(0).Columns("Agendar").DefaultValue = True
            cmdAc.ds.Tables(0).Columns("Recordar").DefaultValue = False
            cmdAc.ds.Tables(0).Columns("Clasificacion").DefaultValue = "0"
            cmdAc.ds.Tables(0).Columns("TodoDia").DefaultValue = False
            cmdAc.ds.Tables(0).Columns("VRecordar").DefaultValue = False

            FormatoGridAct()

            If Foco = True Then
                DgrActi.Focus()
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Public Sub FormatoGridAct()
        'With Cl_VariablesGlobales.FmtFecha
        '    .AutoHeight = False
        '    '.DisplayFormat.FormatString = "G"
        '    '.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        '    .Mask.EditMask = "G"
        '    .Mask.MaskType = Mask.MaskType.DateTime
        '    .Mask.UseMaskAsDisplayFormat = True
        '    '.Name = "repositoryItemDateEdit1"
        '    '.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        '    .VistaEditTime = DevExpress.Utils.DefaultBoolean.True
        'End With

        With DgrActi.GridView1
            .Columns("Oportunidad").Visible = False
            .Columns("IdCita").Visible = False
            .Columns("StrTercero").Visible = False
            .Columns("VRecordar").Visible = False
            .Columns("Clasificacion").Visible = False
            .Columns("TodoDia").Visible = False
            .Columns("Actividad").Tag = "TblActividadesOportunidad"
            'DgrAct, False)
            '.Columns("FechaI").Width = 110
            '.Columns("FechaF").Width = 110
            '.Columns("Actividad").Width = 60
            'DgrAct, 600, 600, 5)

            .Columns("FechaI").ColumnEdit = Cl_VariablesGlobales.FmtFecha
            '.Columns("FechaI").DisplayFormat.FormatString = "G"
            '.Columns("FechaI").DisplayFormat.FormatString = Cl_VariablesGlobales.FmtFecha.DisplayFormat.FormatString
            .Columns("FechaF").ColumnEdit = Cl_VariablesGlobales.FmtFecha
            '.Columns("Detalle").ColumnEdit = Me.RepositoryItemMemoEdit1
            .Columns("Estado").ColumnEdit = Cl_Funciones.GetHgiLookup("EstadoCitas", 2)
            .FocusedColumn = .Columns("Actividad")
            .Columns("Detalle").ColumnEdit = Cl_VariablesGlobales.FmtMemo
            .BestFitColumns()
        End With

    End Sub

 Private Function grabarAc() As Boolean
        Dim str As String
        Try
            If cmdAc.ds.HasChanges Then
                str = cmdAc.ActualizarDatosDataSet(cmdAc.ds, "TB1")
                If str = "OK" Then
                    '                Cl_FuncionesForms.MensajeSatisfactorio("El registro se guardo con éxito")
                    LeerOportunidadAct(False)
                    DgrActi.GridView1.MoveLast()
                    Return True
                Else
                    Cl_FuncionesForms.MensajeCritico(str)
                    Return False
                End If
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub DgrAct_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrActi.CambiaColumna
        Dim PRecordar As Boolean
        Dim PstrCampo As String = ""
        Try

            With DgrActi.GridView1
                PstrCampo = e.PrevFocusedColumn.FieldName
                Select Case PstrCampo
                    Case "Recordar"
                        PRecordar = CBool(.GetRowCellValue(.FocusedRowHandle, "Recordar"))
                        .SetRowCellValue(.FocusedRowHandle, "VRecordar", PRecordar)
                End Select
            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DgrAct_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrActi.CambiaFila
        grabarAc()
    End Sub

Public Sub Guardar()
    HgiNavegar1.Guardar()
    grabarAc()
End Sub


    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class