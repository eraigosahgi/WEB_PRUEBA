Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmMAnimales
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDPartos As New Cl_EjecutarSQL
    Public CMDLactancias As New Cl_EjecutarSQL
    Public CMDProduccion As New Cl_EjecutarSQL
    Public CMDServicios As New Cl_EjecutarSQL
    Dim PartoActual As Byte
    ''' <summary>
    ''' Sql de la maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim StrSQL As String
    ''' <summary>
    ''' Binding source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource
    

#End Region

#Region "Eventos Básicos que se deben implementar"
    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadForma(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CL_FuncionesGanadero.ActualizaDatosAnimales()
        EnlazarDatos()
        'Activar opciones de barra
        'Cl_GeneralGanadero.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
    End Sub
    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Cl_VariablesGlobales.RePFormatoValorTot.DisplayFormat.FormatString = "n"
        Me.Text = "Maestro de Animales"
        StrSQL = "SELECT Idanimal as Animal"
        StrSQL += ", Nombre"
        StrSQL += ", Padre"
        StrSQL += ", Madre"
        StrSQL += ", Raza"
        StrSQL += ", Sexo"
        StrSQL += ", Hierro"
        StrSQL += ", TipoAnimal"
        StrSQL += ",FechaNacimiento"
        StrSQL += ", PesoNacimiento"
        StrSQL += ", FechaDestete"
        StrSQL += ", PesoDestete"
        StrSQL += ", Fecha1Servicio"
        StrSQL += ",Peso1Servicio"
        StrSQL += ", Fecha1Parto"
        StrSQL += ", Peso1Parto"
        StrSQL += ", FechaCompra"
        StrSQL += ", PesoCompra"
        StrSQL += ", Fechabaja"
        StrSQL += ", PesoBaja"
        StrSQL += ", MotivoBaja"
        StrSQL += ", Finalidad"
        StrSQL += ", Registro"
        StrSQL += ", MicroShip"
        StrSQL += ", Color"
        StrSQL += ", Procedencia"
        StrSQL += ", Origen                      "
        StrSQL += ",PrecioCompra"
        StrSQL += ", CondicionesCompra"
        StrSQL += ", Estado"
        StrSQL += ", Edad"
        StrSQL += ", PrecioVenta"
        StrSQL += ", Prenada"
        StrSQL += ", FechaPrenes"
        StrSQL += ", FechaParir"
        StrSQL += ", Potrero"
        StrSQL += ", OtroOrigen"
        StrSQL += ", BolMuestra"
        StrSQL += ", Lactancia"
        StrSQL += ", FechaLActancia"
        StrSQL += ", StrLote as Lote"
        StrSQL += ", Grupo1"
        StrSQL += ", Grupo2"
        StrSQL += ", FechaUltimoParto"
        StrSQL += ", FechaUltimoServicio"
        StrSQL += ", DiasUltimoParto"
        StrSQL += ", DiasUltimoServicio"
        StrSQL += " FROM TblAnimales"
        'StrSQL += " Where Estado = 1"

        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()
        TblTipo.TxtClave.P_HgiNavegar = HgiNavegar1
        TblLote.TxtClave.P_HgiNavegar = HgiNavegar1


        CMD.ds.Tables("TB1").Columns("FechaNacimiento").DefaultValue = Date.Now.Date
        CMD.ds.Tables("TB1").Columns("Estado").DefaultValue = 1
        CMD.ds.Tables("TB1").Columns("Sexo").DefaultValue = 2
        CMD.ds.Tables("TB1").Columns("FechaDestete").DefaultValue = "1900-01-01"
        CMD.ds.Tables("TB1").Columns("Fecha1Servicio").DefaultValue = "1900-01-01"
        CMD.ds.Tables("TB1").Columns("Fecha1Parto").DefaultValue = "1900-01-01"
        CMD.ds.Tables("TB1").Columns("FechaCompra").DefaultValue = "1900-01-01"
        CMD.ds.Tables("TB1").Columns("FechaBaja").DefaultValue = "1900-01-01"
        CMD.ds.Tables("TB1").Columns("Lote").DefaultValue = "01"
        CMD.ds.Tables("TB1").Columns("Grupo1").DefaultValue = "01"
        CMD.ds.Tables("TB1").Columns("Grupo2").DefaultValue = "01"

        'CMD.ds.Tables("TB1").Columns("TipoTercero").DefaultValue = Val(Cl_FuncionesBD.GetDefectoTabla(TblTipoTercero1.Tabla))
        'CMD.ds.Tables("TB1").Columns("TipoId").DefaultValue = "NI"



        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Animal", True))
        TxtNombre.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
        TblPadre.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Padre", True))
        XMadre.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Madre", True))
        XRaza.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Raza", True))
        RdgSexo.DataBindings.Add(New Binding("EditValue", LECTOR, "Sexo", True))
        RdgEstado.DataBindings.Add(New Binding("EditValue", LECTOR, "Estado", True))
        TxtHierro.DataBindings.Add(New Binding("Text", LECTOR, "Hierro", True))
        TblTipo.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TipoAnimal", True))
        DatFecNac.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaNacimiento", True))
        TxtPesoNac.DataBindings.Add(New Binding("Text", LECTOR, "PesoNacimiento", True))
        DatFecDestete.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaDestete", True))
        TxtPesoDestete.DataBindings.Add(New Binding("Text", LECTOR, "PesoDestete", True))
        DatFec1Servicio.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha1Servicio", True))
        TxtPeso1Servicio.DataBindings.Add(New Binding("Text", LECTOR, "Peso1Servicio", True))
        DatFec1Parto.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha1Parto", True))
        TxtPeso1Parto.DataBindings.Add(New Binding("Text", LECTOR, "Peso1Parto", True))
        DatFecCompra.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaCompra", True))
        TxtPesoCompra.DataBindings.Add(New Binding("Text", LECTOR, "PesoCompra", True))
        DatFecBaja.DataBindings.Add(New Binding("EditValue", LECTOR, "FechaBaja", True))
        TxtPesoBaja.DataBindings.Add(New Binding("Text", LECTOR, "PesoBaja", True))
        TxtMotivoBaja.DataBindings.Add(New Binding("Text", LECTOR, "MotivoBaja", True))
        TxtRegistro.DataBindings.Add(New Binding("Text", LECTOR, "Registro", True))
        TxtMicroship.DataBindings.Add(New Binding("Text", LECTOR, "MicroShip", True))
        TxtColor.DataBindings.Add(New Binding("Text", LECTOR, "Color", True))
        TxtProcedencia.DataBindings.Add(New Binding("Text", LECTOR, "Procedencia", True))
        TxtOrigen.DataBindings.Add(New Binding("Text", LECTOR, "Origen", True))
        TxtPrecioCompra.DataBindings.Add(New Binding("Text", LECTOR, "PrecioCompra", True))
        TxtPrecioVenta.DataBindings.Add(New Binding("Text", LECTOR, "PrecioVenta", True))
        TblLote.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Lote", True))
        XGrupo1.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Grupo1", True))
        XGrupo2.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Grupo2", True))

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
    ''' Funcion que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        With HgiGrid1.GridView1
            .OptionsView.ShowFooter = False
            .OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
            HgiGrid1.Formatogrid(True)
            HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)



        End With
    End Sub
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


    Private Sub HgiText1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HgiText1.TextChanged, HgiText1.TextChanged
        LeerPartos(HgiText1.Text)
        LeerLactancias(HgiText1.Text)
        'LeerProduccion(HgiText1.Text)
        TxtCrias1.Text = CStr(CriasAnimal(HgiText1.Text, 0))
        TxtMachos.Text = CStr(CriasAnimal(HgiText1.Text, 1))
        TxtHembras.Text = CStr(CriasAnimal(HgiText1.Text, 2))
        Try
            TxtEdad.Text = EdadAFecha(Cl_FuncionesBD.GetAnimalCampoFecha(HgiText1.Text, "FechaNacimiento"))

        Catch ex As Exception

        End Try

    End Sub

    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating, HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TxtNombre.Validating, TxtNombre.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub










    Private Sub LeerPartos(ByVal PstrCodigo As String)
        Try

            Dim StrSql1 As String

            CMDPartos = New Cl_EjecutarSQL
            StrSql1 = "Select Animal as Animal" & vbCrLf
            StrSql1 += ",Parto" & vbCrLf
            StrSql1 += ",FechaParto" & vbCrLf
            StrSql1 += ",Cria" & vbCrLf
            StrSql1 += ",FechaProgSecado" & vbCrLf
            StrSql1 += ",FechaSecado" & vbCrLf
            StrSql1 += ",Observaciones" & vbCrLf
            StrSql1 += "From TblPartos" & vbCrLf
            StrSql1 += "Where Animal = '" & PstrCodigo & "'" & vbCrLf
            StrSql1 += "Order by Parto" & vbCrLf
            'DgrPartos.DataSource = ""
            'DgrPartos.DataSource = CMDPartos.SelectSqlDataSet(StrSql1, "TB1").Tables(0)
            DgrPartos.DataSource = CMDPartos.SelectSqlDataSet(StrSql1, "TB1").Tables("TB1")

            DgrPartos.GridView1.Columns("Animal").Visible = False

            DgrPartos.Formatogrid(False)
            DgrPartos.AltoAnchoGrid(500, 500, 5)
            LeerServicios(HgiText1.Text, 0)

        Catch ex As Exception
            'mostramos el error
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Private Sub LeerLactancias(ByVal PstrCodigo As String)
        Try
            Dim StrSql1 As String
            CMDLactancias = New Cl_EjecutarSQL
            StrSql1 = "select Parto as Lactancia,Sum(Peso1 + Peso2) as Total,count(Peso1) as Dias,Avg(Peso1 + Peso2) as Promedio" & vbCrLf
            StrSql1 += "From tblproduccion" & vbCrLf
            StrSql1 += "Where Animal = '" & PstrCodigo & "'" & vbCrLf
            StrSql1 += "And (Peso1 + Peso2) > 0" & vbCrLf
            StrSql1 += "Group by Animal,Parto" & vbCrLf
            StrSql1 += "order by Animal,Parto" & vbCrLf


            DgrLactancias.DataSource = CMDLactancias.SelectSqlDataSet(StrSql1, "TB1").Tables("TB1")
            'DgrLactancias.GridView1.Columns("Animal").Visible = False

            DgrLactancias.Formatogrid(False)
            DgrLactancias.AltoAnchoGrid(680, 680, 8)
            DgrLactancias.PonerTotalGrid("Total", 1)
            DgrLactancias.PonerTotalGrid("Promedio", 3)



        Catch ex As Exception
            'mostramos el error
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub LeerProduccion(ByVal PstrCodigo As String, ByVal PLactancia As Integer)
        Try
            Dim StrSql1 As String
            CMDProduccion = New Cl_EjecutarSQL
            StrSql1 = "select Animal" & vbCrLf
            StrSql1 += ",Fecha" & vbCrLf
            StrSql1 += ",CAST(dialactancia as integer) as Dia" & vbCrLf
            'StrSql1 += ",(Peso1 + Peso2) as Peso" & vbCrLf
            StrSql1 += ",(Peso1 ) as Am" & vbCrLf
            StrSql1 += ",(Peso2 ) as Pm" & vbCrLf
            StrSql1 += ",(Peso1 + Peso2 ) as Total" & vbCrLf

            StrSql1 += "From tblproduccion" & vbCrLf
            StrSql1 += "Where Animal = '" & PstrCodigo & "'" & vbCrLf
            StrSql1 += "And Parto = " & PLactancia & vbCrLf
            StrSql1 += "And (Peso1 + Peso2) > 0" & vbCrLf
            StrSql1 += "order by Fecha" & vbCrLf


            DgrProduccion.DataSource = CMDProduccion.SelectSqlDataSet(StrSql1, "TB1").Tables("TB1")
            DgrProduccion.GridView1.Columns("Animal").Visible = False

            DgrProduccion.Formatogrid(False)
            DgrProduccion.AltoAnchoGrid(340, 340, 10)
            DgrProduccion.GridView1.Columns("Dia").Width = 40
            DgrProduccion.GridView1.Columns("Am").Width = 50
            DgrProduccion.GridView1.Columns("Pm").Width = 50
            DgrProduccion.GridView1.Columns("Total").Width = 70


        Catch ex As Exception
            'mostramos el error
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub LeerServicios(ByVal PstrCodigo As String, ByVal PParto As Byte)
        Try
            Dim StrSql1 As String
            CMDServicios = New Cl_EjecutarSQL

            PartoActual = PParto
            StrSql1 = "Select Animal" & vbCrLf
            StrSql1 += ",Parto" & vbCrLf
            StrSql1 += ",Servicio" & vbCrLf
            StrSql1 += ",FechaServicio" & vbCrLf
            StrSql1 += ",Reproductor" & vbCrLf
            StrSql1 += ",Tipo" & vbCrLf
            StrSql1 += ",FechaPalpacion" & vbCrLf
            StrSql1 += ",Resultado" & vbCrLf
            StrSql1 += ",Peso" & vbCrLf
            StrSql1 += ",FechaPParto" & vbCrLf
            StrSql1 += ",Observaciones" & vbCrLf
            StrSql1 += "From TblServicios" & vbCrLf
            StrSql1 += "Where Animal = '" & PstrCodigo & "'" & vbCrLf
            StrSql1 += "And Parto = " & PParto & vbCrLf
            'DgrServicios.DataSource = ""
            DgrServicios.DataSource = CMDServicios.SelectSqlDataSet(StrSql1, "TB1").Tables("TB1")
            Try
                DgrServicios.GridView1.Columns("Animal").Visible = False
            Catch ex As Exception

            End Try

            DgrServicios.GridView1.Columns("Parto").Visible = False
            DgrServicios.GridView1.Columns("Reproductor").Tag = "TblAnimales"
            DgrServicios.Formatogrid(False)
            DgrServicios.AltoAnchoGrid(680, 680, 5)

        Catch ex As Exception
            'mostramos el error
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub Guardar()
        Try
            Cl_VariablesGlobales.ValidaCampos = True
            Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)

            If Cl_VariablesGlobales.ValidaCampos Then
                HgiNavegar1.Guardar()
            Else
                Cl_FuncionesForms.MensajeCritico("Hay Campos que no cumplen los criterios")
            End If
            CMDPartos.ActualizarDatosDataSet2("TB1")
            CMDServicios.ActualizarDatosDataSet2("TB1")
            CL_FuncionesGanadero.ActualizaDatosAnimales()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try




    End Sub








    Private Function Sumafecha1(ByVal Pfecha As Date, ByVal Pvalor As Integer) As Date

        Try
            Sumafecha1 = DateAdd("d", Pvalor, Pfecha)



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Function

    Private Function CriasAnimal(ByVal PAnimal As String, ByVal PSexo As Integer) As Integer
        Dim StrSql As String
        Dim CmdCrias As New Cl_EjecutarSQL
        StrSql = "SELECT     COUNT(TblAnimales.IdAnimal) AS Expr1"
        StrSql = StrSql & " FROM TblAnimales INNER JOIN"
        StrSql = StrSql & " TblPartos ON TblAnimales.Idanimal = TblPartos.Animal INNER JOIN"
        StrSql = StrSql & " TblAnimales AS TblAnimales_1 ON TblPartos.Cria = TblAnimales_1.IdAnimal"
        StrSql = StrSql & " WHERE     TblAnimales.IdAnimal = '" & PAnimal & "'"
        If PSexo > 0 Then
            StrSql = StrSql & " and     TblAnimales_1.Sexo = " & PSexo
        End If
        CriasAnimal = CInt(CmdCrias.SelectSqlString(StrSql, True))

    End Function
    Private Function EdadAFecha(ByVal PFecha As Date) As String
        Dim IntBase As Double
        Dim IntAnos As Double
        Dim IntMeses As Integer

        IntBase = DateDiff("m", PFecha, Date.Today)
        IntAnos = IntBase / 12
        ' = CLng(Cl_FuncionesValores.RedondearABase(CDec(IntAnos), 1, 1))
        IntAnos = Int(IntAnos)

        IntMeses = CInt(IntBase Mod 12)
        EdadAFecha = ""
        If IntAnos > 0 Then
            EdadAFecha = EdadAFecha & IntAnos & " A "
        End If
        If IntMeses > 0 Then
            EdadAFecha = EdadAFecha & IntMeses & " M "
        End If


    End Function









    Private Sub DgrServicios_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        'Dim Dias As Double
        If e.KeyCode = Keys.F8 Then
            'Select Case DgrServicios.CurrentCell.ColumnIndex
            '    Case 3, 7
            '        Dias = InputBox("Meses", , 0)
            '        DgrServicios.Rows(DgrServicios.CurrentCellAddress.Y).Cells(3).Value = Sumafecha(DgrServicios.Rows(DgrServicios.CurrentCellAddress.Y).Cells(6).Value, -(Dias * 30))
            '    Case 9
            '        DgrServicios.Rows(DgrServicios.CurrentCellAddress.Y).Cells(9).Value = Sumafecha(DgrServicios.Rows(DgrServicios.CurrentCellAddress.Y).Cells(3).Value, +270)

            'End Select

        End If
    End Sub



    Private Sub DgrPartos_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrPartos.CambiaColumna
        Dim DatFecha As Date = Nothing
        With DgrPartos.GridView1
            Try
                .SetRowCellValue(.FocusedRowHandle, "Animal", HgiText1.Text)
                '.SetRowCellValue(.FocusedRowHandle, "FechaProgSecado", HgiText1.Text)
                Try
                    DatFecha = CDate(.GetRowCellDisplayText(.FocusedRowHandle, "FechaProgSecado"))
                Catch ex As Exception
                    ActualizaFechaPSecado()
                End Try

            Catch ex As Exception
            End Try
        End With



    End Sub

    Private Sub DgrPartos_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrPartos.CambiaFila
        CMDPartos.GrabarGrid()
        With DgrPartos.GridView1
            Try
                LeerServicios(HgiText1.Text, CByte(.GetRowCellDisplayText(.FocusedRowHandle, "Parto")))
            Catch ex As Exception
            End Try
        End With
    End Sub


    Private Sub DgrServicios_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrServicios.CambiaColumna
        With DgrServicios.GridView1
            Try
                .SetRowCellValue(.FocusedRowHandle, "Animal", DgrPartos.GridView1.GetRowCellDisplayText(DgrPartos.GridView1.FocusedRowHandle, "Animal"))
                .SetRowCellValue(.FocusedRowHandle, "Parto", DgrPartos.GridView1.GetRowCellDisplayText(DgrPartos.GridView1.FocusedRowHandle, "Parto"))

                Try
                    'DatFecha = CDate(.GetRowCellDisplayText(.FocusedRowHandle, "FechaPparto"))
                Catch ex As Exception
                    'ActualizaFechaPParto()
                End Try
                ActualizaFechaPParto()

            Catch ex As Exception
            End Try
        End With

    End Sub

#End Region



    Private Sub DatFecNac_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)


    End Sub




    Private Sub DgrServicios_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrServicios.CambiaFila
        CMDServicios.GrabarGrid()
    End Sub

    

    Private Sub DgrServicios_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrServicios.KeyDown, DgrServicios.EditorKeyDown
        If e.KeyCode = Keys.F8 Then
            ActualizaFechaPParto()
        End If
    End Sub
    Private Sub DgrPartos1_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrPartos.KeyDown, DgrPartos.EditorKeyDown
        If e.KeyCode = Keys.F8 Then
            ActualizaFechaPSecado()
        End If
    End Sub
    Private Sub ActualizaFechaPParto()
        Dim DatFecha As Date
        Try
            With DgrServicios.GridView1
                Try
                    DatFecha = CDate(.GetRowCellDisplayText(.FocusedRowHandle, "FechaPParto"))
                Catch ex As Exception
                End Try
                'DatFecha = CDate(.GetRowCellDisplayText(.FocusedRowHandle, "FechaServicio"))
                DatFecha = CDate(.GetRowCellValue(.FocusedRowHandle, "FechaServicio"))
                DatFecha = Cl_FuncionesFecha.SumaFecha(DatFecha, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasGestacion)
                .SetRowCellValue(.FocusedRowHandle, "FechaPParto", DatFecha)

            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ActualizaFechaPSecado()
        Dim DatFecha As Date
        Try
            With DgrPartos.GridView1
                Try
                    DatFecha = CDate(.GetRowCellDisplayText(.FocusedRowHandle, "FechaProgSecado"))
                Catch ex As Exception

                End Try



                DatFecha = CDate(.GetRowCellDisplayText(.FocusedRowHandle, "FechaParto"))
                DatFecha = Cl_FuncionesFecha.SumaFecha(DatFecha, DateInterval.Day, Cl_VariablesGlobalesGanadero.GintDiasLactancia)
                .SetRowCellValue(.FocusedRowHandle, "FechaProgSecado", CStr(DatFecha))

            End With
        Catch ex As Exception

        End Try
    End Sub


    Private Sub DgrLactancias_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrLactancias.CambiaFila
        With DgrLactancias.GridView1
            Try
                LeerProduccion(HgiText1.Text, CInt(.GetRowCellDisplayText(.FocusedRowHandle, "Lactancia")))
            Catch ex As Exception
            End Try
        End With
    End Sub


End Class