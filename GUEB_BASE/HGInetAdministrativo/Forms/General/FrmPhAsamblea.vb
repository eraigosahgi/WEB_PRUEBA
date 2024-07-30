Option Explicit On
Imports FworkHgi
Imports HGInetFormularios
Imports DevExpress.XtraReports.UI
Imports System.Threading
Imports System.IO
Imports HGIFe

Public Class FrmPhAsamblea
    'Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim cmdAsistentes As New Cl_EjecutarSQL
    Dim Pid As Integer
    Dim PTipo As Byte
    Public CmdDetalle1 As New Cl_EjecutarSQL
    Public CmdSugerida As New Cl_EjecutarSQL


    Public Reporte As XtraReport
    'Public XDestino As Integer
    Public SeparaDoc As Boolean
    Public IntFormato As Integer
    Public FormatoCargado As Boolean = False
    Public trd As Thread
    Public IntTipoFormato As Integer
    Dim TipoAsistente As String = "propietario"
    Dim BolSoloLectura As Boolean = False
    Public IntDecVotos As Integer
    Public StrSql1 As String = ""


    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoVotosPh")
        Me.DatFecha.EditValue = Now.Date
        EstablecerFormato()
        Dim Tamano As System.Drawing.Size = New System.Drawing.Size(0, 300)
        With CboTipoInmueble
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoInmueble")
            .Inicializa1()
            .Properties.PopupFormMinSize = Tamano
            .Properties.AutoHeight = True

        End With

        IntDecVotos = Cl_FuncionesBD.GetEmpresaCampoInteger("IntDecimalesVotos")



    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'GrabarAsamblea()
        LeerAsamblea(DatFecha.EditValue, True)
    End Sub
    Private Sub GrabarAsamblea(ByVal PFecha As Date)
        Dim StrSql As String
        StrSql = "Insert Into TblAsambleas(DatIdFecha)" & vbCrLf
        StrSql += "Select '" & PFecha & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        StrSql = "Update TblAsambleas" & vbCrLf
        StrSql += "Set StrDescripcion = '" & TxtAsamblea.Text & "'" & vbCrLf
        StrSql += ",IntQuorum = " & TxtQuorumReq.EditValue & vbCrLf
        StrSql += ",IntTipo = " & CboTipoInmueble.EditValue & vbCrLf
        StrSql += ",IntVotaciones = 0" & vbCrLf

        StrSql += "Where DatIdFecha = '" & PFecha & "'" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

    End Sub


    Private Sub DatFecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatFecha.EditValueChanged
        'LeerAsamblea(DatFecha.EditValue, True)
    End Sub
    Public Sub LeerAsamblea(ByVal PFecha As Date, ByVal PFoco As Boolean)
        Dim VActivar1 As Boolean = True
        BolSoloLectura = False
        If Cl_FuncionesBD.GetAsambleaCampoDate(DatFecha.EditValue, "DatCierre") > Cl_FuncionesBD.GetAsambleaCampoDate(DatFecha.EditValue, "DatApertura") Then
            BolSoloLectura = True

        End If

        Try

            If ValidaAsamblea(PFecha) Then
                MostrarDatos(PFecha)



            Else
                'MostrarPago(PTransaccion, PDocumento, PFoco)
                'LimpiarDatos()


            End If

            LeerAsambleaDetalle(PFecha, 0)
            MostrarAsistentes(PFecha)
            'MostrarAusentes()


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Shared Function ValidaAsamblea(ByVal PFecha As Date) As Boolean
        Dim Strsql As String
        Dim Registros As Integer

        Strsql = "select Count(*)" & vbCrLf
        Strsql += "from TblAsambleas" & vbCrLf
        Strsql += "where DatIdFecha = '" & PFecha & "'" & vbCrLf


        Try
            Registros = Cl_VariablesGlobales.RetornaSql(Strsql)
            If Registros > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub MostrarDatos(ByVal PFecha As Date)
        TxtAsamblea.Properties.ReadOnly = BolSoloLectura
        TxtQuorumReq.Properties.ReadOnly = BolSoloLectura
        TxtAsamblea.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "StrDescripcion")
        TxtQuorumReq.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "IntQuorum")
        CboTipoInmueble.EditValue = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "IntTipo")

        'TxtVotaciones.Text = Cl_FuncionesBD.GetAsambleaCampoString(PFecha, "IntVotaciones")
        'pQueryReq = Val(LarrRegistro(3))
    End Sub

    Private Sub LeerAsambleaDetalle(ByVal PFecha As Date, ByVal POrden As Byte)


        'MostrarAsistentes()
        'MostrarAusentes()



        DgrDetalle.SoloLectura = BolSoloLectura
        Dim StrSql As String
        Dim StrCondicion As String = ""
        Try

            StrSql = "SELECT DatFecha as Fecha" & vbCrLf
            StrSql += ",StrLocal as Inmueble" & vbCrLf
            StrSql += ",StrAsistente as Asistente" & vbCrLf
            StrSql += ",StrTipo as Tipo" & vbCrLf
            StrSql += ",IntVotos as Votos" & vbCrLf
            StrSql += ",IntCoef as Coef" & vbCrLf
            StrSql += ",DatLLegada as Llegada" & vbCrLf
            StrSql += "FROM TblAsambleasDetalle" & vbCrLf
            StrSql += "Where TblAsambleasDetalle.DatFecha = '" & PFecha & "'" & vbCrLf
            StrSql += "Order By DatLlegada" & vbCrLf
            'StrSql += "Order By StrAsistente" & vbCrLf

            DgrDetalle.DataSource = CmdDetalle1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            CmdDetalle1.ds.Tables("TB1").Columns("Fecha").DefaultValue = PFecha
            '            CmdDetalle.ds.Tables("TB1").Columns("llegada").DefaultValue = Cl_FuncionesFecha.Hora(Date.Now)

            With DgrDetalle.GridView1
                '.BestFitColumns()
                .OptionsView.ShowFooter = True
                .Columns("Inmueble").Tag = "TblLocales"
                .Columns("Asistente").Tag = "TblTerceros"
                .Columns("Fecha").Visible = False
                '.Columns("FPago").Tag = "TblFormasdePago"
                DgrDetalle.Formatogrid(False)
                DgrDetalle.PonerFormatoColumna("Coef", Cl_VariablesGlobales.RepFormatoCantidad)
                DgrDetalle.PonerFormatoColumna("Votos", Cl_VariablesGlobales.RepFormatoVotos)
                .Columns("Coef").Visible = False
                .BestFitColumns()
                DgrDetalle.AltoAnchoGrid(400, 400, 10)

                'DgrDetalle.PonerTotalGrid("Inmueble", 2)

                DgrDetalle.PonerTotalGrid("Votos", 1)
                'DgrDetalle.PonerTotalGrid("Coef", 1)
            End With
            'If PFoco Then
            'DgrDetalle.Focus()
            'DgrDetalle.GridView1.MoveLast()
            'End If
            'forma.DgrBanco.Refresh()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
        LeerAsamblea(DatFecha.EditValue, True)
    End Sub

    Private Sub TblInmueble_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblInmueble.Enter
        PTipo = 1
        LblBusqueda.Text = "Busqueda por Local"
    End Sub


    Private Sub TblInmueble_TeclaEnter(ByVal Sender As Object) Handles TblInmueble.TeclaEnter
        EvaluarPr(1)



    End Sub
    Private Sub EvaluarPr(ByVal POrigen As Byte)
        Dim PintOpcion As Byte
        Dim PstrTercero As String = ""
        Select Case POrigen
            Case 0
                DgrDetalle.Focus()
            Case 1
                PstrTercero = TblInmueble.TxtClave.Text
                Select Case RgrTipo1.EditValue
                    Case 1
                        PintOpcion = 4
                    Case 2
                        PintOpcion = 5
                    Case 3
                        PintOpcion = 6
                End Select
                Call LeerSugerido(PintOpcion, PstrTercero)
                LeerAsambleaDetalle(DatFecha.EditValue, 0)
            Case 2
                PstrTercero = TblAsistente.TxtClave.Text
                Select Case RgrTipo1.EditValue
                    Case 1
                        PintOpcion = 1
                    Case 2
                        PintOpcion = 2
                    Case 3
                        PintOpcion = 3
                End Select
                Call LeerSugerido(PintOpcion, PstrTercero)
                LeerAsambleaDetalle(DatFecha.EditValue, 0)


        End Select



    End Sub

    Private Sub LeerSugerido(ByVal PbytOpcion As Byte, ByVal PstrTercero As String)

        Select Case PbytOpcion
            Case 1
                StrSql1 = "SELECT StrLocal as Local"
                StrSql1 += ",StrPropietario as Tercero" & vbCrLf
                StrSql1 += "FROM TblLocalesPropietarios" & vbCrLf
                StrSql1 += "Where StrPropietario = '" & PstrTercero & "'" & vbCrLf
                StrSql1 += "And StrLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf
            Case 2


                ' ojo Representante del los propietarios

                StrSql1 = "SELECT StrLocal as Local"
                StrSql1 += ",TblTerceros.StrRepresentante as Tercero" & vbCrLf
                StrSql1 += "FROM TblLocalesPropietarios" & vbCrLf
                StrSql1 += "Inner Join TblTerceros On TblLocalesPropietarios.StrPropietario = TblTerceros.StrIdTercero" & vbCrLf
                StrSql1 += "Where TblTerceros.StrRepresentante = '" & PstrTercero & "'" & vbCrLf
                StrSql1 += "And StrLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf

                'StrSql1 = "SELECT StrLocal as Local"
                'StrSql1 += ",StrPropietario as Tercero" & vbCrLf
                'StrSql1 += "FROM TblLocalesPropietarios" & vbCrLf
                'StrSql1 += "Where StrPropietario = '" & PstrTercero & "'" & vbCrLf




            Case 3
                StrSql1 = "SELECT StrIdLocal as Local"
                StrSql1 += ",StrDelegado as Tercero" & vbCrLf
                StrSql1 += "FROM TblLocales" & vbCrLf
                StrSql1 += "Where StrDelegado = '" & PstrTercero & "'" & vbCrLf
                StrSql1 += "And StrIdLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf
                StrSql1 += "And StrIdLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf

                '    ' ojo Representante del tercero

                '    Strsql = "SHAPE {SELECT StrIdtercero"
                '    Strsql = Strsql & " From TblTerceros"
                '    Strsql = Strsql & " Where StrRepresentante = '" & PstrTercero & "'"
                '    Strsql = Strsql & " } AS ParentCMD APPEND ({SELECT IntLocal,StrPropietario"
                '    Strsql = Strsql & " FROM TblLocalesPropietarios"
                '    Strsql = Strsql & " } AS ChildCMD RELATE StrIdTercero TO StrPropietario) AS ChildCMD"



                'Case 2
                '    Strsql = "SHAPE {SELECT StrIdTercero"
                '    Strsql = Strsql & " From TblTerceros"
                '    Strsql = Strsql & " Where StrIdTercero = '" & PstrTercero & "'"
                '    Strsql = Strsql & " } AS ParentCMD APPEND ({SELECT IntIdLocal,StrDelegado"
                '    Strsql = Strsql & " FROM TblLocales"
                '    Strsql = Strsql & " } AS ChildCMD RELATE StridTercero TO StrDelegado) AS ChildCMD"
            Case 4
                StrSql1 = "SELECT StrLocal as Local"
                StrSql1 += ",StrPropietario as Tercero" & vbCrLf
                StrSql1 += "FROM TblLocalesPropietarios" & vbCrLf
                StrSql1 += "Where StrLocal = '" & PstrTercero & "'" & vbCrLf
                StrSql1 += "And StrLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf
            Case 5
                StrSql1 = "SELECT StrIdLocal as Local"
                StrSql1 += ",StrRepresentante as Tercero" & vbCrLf
                StrSql1 += "FROM TblLocales" & vbCrLf
                StrSql1 += "Where StrIdLocal = '" & PstrTercero & "'" & vbCrLf
                StrSql1 += "And StrIdLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf
            Case 6
                StrSql1 = "SELECT StrIdLocal as Local"
                StrSql1 += ",StrDelegado as Tercero" & vbCrLf
                StrSql1 += "FROM TblLocales" & vbCrLf
                StrSql1 += "Where StrIdLocal = '" & PstrTercero & "'"
                StrSql1 += "And StrIdLocal  not in (" & vbCrLf
                StrSql1 += " select StrLocal FROM TblAsambleasDetalle" & vbCrLf
                StrSql1 += "Where TblAsambleasDetalle.DatFecha = '" & DatFecha.EditValue & "')" & vbCrLf
                'Case 5
                '    Strsql = "SHAPE {SELECT TblLocales.IntIdLocal"
                '    Strsql = Strsql & " From TblLocales"
                '    Strsql = Strsql & " Where TblLocales.Intidlocal = '" & XMLocal.Inmueble & "'"
                '    Strsql = Strsql & " } AS ParentCMD APPEND ({SELECT IntIdLocal,StrDelegado"
                '    Strsql = Strsql & " FROM TblLocales"
                '    Strsql = Strsql & " } AS ChildCMD RELATE IntIdlocal TO intidlocal) AS ChildCMD"
        End Select

        CargarDatosGritDgrSugerida(StrSql1)


        ' End If
    End Sub

    ''' <summary>
    ''' Carga el grit DgrSugerida mediante el sql que se entrega
    ''' </summary>
    ''' <param name="PStrSql1"></param>
    Private Sub CargarDatosGritDgrSugerida(ByVal PStrSql1 As String)

        DgrSugerida.DataSource = CmdSugerida.SelectSqlDataSet(PStrSql1, "TB1").Tables("TB1")
        'cmdSugerida.ds.Tables("TB1").Columns("Fecha").DefaultValue = PFecha

        With DgrSugerida.GridView1
            '.BestFitColumns()
            .OptionsView.ShowFooter = True
            '.Columns("Fecha").Visible = False
            '.Columns("FPago").Tag = "TblFormasdePago"
            DgrSugerida.Formatogrid(False)
            ' DgrDetalle.PonerFormatoColumna("Valor", Cl_VariablesGlobales.FormatoValor)
            '.BestFitColumns()
            DgrSugerida.AltoAnchoGrid(500, 500, 10)
            'DgrDetalle.PonerTotalGrid("Votos", 1)
        End With
    End Sub


    Private Sub RgrTipo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgrTipo1.SelectedIndexChanged
        Select Case RgrTipo1.EditValue
            Case 1
                TipoAsistente = "propietario"
            Case 2
                TipoAsistente = "Representante"
            Case 3
                TipoAsistente = "Delegado"

        End Select
        EvaluarPr(PTipo)
    End Sub



    Private Sub TblAsistente_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblAsistente.Enter
        PTipo = 2
        LblBusqueda.Text = "Busqueda por Tercero"
    End Sub

    Private Sub DgrSugerida_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrSugerida.DoubleClick
        GrabarDet(DatFecha.EditValue, DgrSugerida.GridView1.FocusedRowHandle)
        CargarDatosGritDgrSugerida(StrSql1)
    End Sub
    Private Sub DgrSugerida_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrSugerida.Enter
        ' PTipo = 2
    End Sub
    Public Sub MostrarAsistentes(ByVal PFecha As Date)
        Dim PintPorcentaje As Single
        'Dim PdatLlegada As String
        Dim VotosTotales As Double
        Dim Actual As Double
        Dim Strsql As String
        Dim Votos As Double



        VotosTotales = 0
        Actual = 0
        VotosTotales = Cl_FuncionesBD.GetLocalesVotos()
        VotosTotales = Math.Round(VotosTotales, IntDecVotos)

        'LstAsistentes.ListItems.Clear()
        Strsql = "SELECT TblLocales.StrIdLocal as Local" & vbCrLf
        Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
        Strsql += ",TblAsambleasDetalle.IntVotos as Votos" & vbCrLf
        Strsql += ",TblAsambleasDetalle.DatLlegada as Llegada" & vbCrLf
        Strsql += "FROM TblAsambleasDetalle" & vbCrLf
        Strsql += "INNER JOIN TblLocales ON  TblAsambleasDetalle.StrLocal = TblLocales.StrIdLocal" & vbCrLf
        Strsql += "INNER JOIN TblTerceros ON TblAsambleasDetalle.StrAsistente = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "Where TblAsambleasdetalle.datfecha = '" & PFecha & "'" & vbCrLf

        'Strsql += StrOrdenLleg


        cmdAsistentes = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = cmdAsistentes.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            'Cantidad = Lector.Rows(J)("Cantidad")
            '    pstrlocal = LarrRegistro1(1)
            '    PStrDescripcion = LarrRegistro1(2)
            Votos = Lector.Rows(J)("Votos")
            '    PdatLlegada = LarrRegistro1(4)
            '    ItemP = LstAsistentes.ListItems.Add(, , pstrlocal)
            '    ItemP.SubItems(1) = PStrDescripcion
            '    ItemP.SubItems(2) = Format(PintFactor, "#,###")
            '    ItemP.SubItems(3) = PdatLlegada
            Actual = Actual + Votos
            Actual = Math.Round(Actual, IntDecVotos)

        Next J




        PintPorcentaje = (Actual / (VotosTotales + 0.00000001)) ' * 100
        TxtTotalVotos.EditValue = VotosTotales
        TxtTotalVotos.Properties.Mask.EditMask = "n" & Cl_VariablesGlobales.FormatoVotos

        TxtActual.EditValue = Actual
        TxtActual.Properties.Mask.EditMask = "n" & Cl_VariablesGlobales.FormatoVotos

        TxtFaltan.EditValue = (VotosTotales - Actual)
        TxtFaltan.Properties.Mask.EditMask = "n" & Cl_VariablesGlobales.FormatoVotos

        TxtPorcentaje.EditValue = PintPorcentaje

        With Barra


            .Properties.ProgressViewStyle = DevExpress.XtraEditors.Controls.ProgressViewStyle.Solid
            .Properties.PercentView = False

            .Properties.ShowTitle = True
            .Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Horizontal
            .ForeColor = Color.Black
            .EditValue = PintPorcentaje * 100
            If TxtPorcentaje.EditValue >= TxtQuorumReq.EditValue Then
                .Properties.StartColor = Color.Green
                .Properties.EndColor = Color.Green
            Else
                .Properties.StartColor = Color.Red
                .Properties.EndColor = Color.Red

            End If
            If 1 = 1 Then
                .Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Vertical
                .Top = DgrDetalle.Top
                .Left = DgrDetalle.Left + DgrDetalle.Width + 2
                .MinimumSize = New System.Drawing.Size(20, DgrDetalle.Height)
                .Width = 20
                .Height = DgrDetalle.Height

            Else
                .Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Horizontal
                .Top = DgrDetalle.Top + DgrDetalle.Height + 2
                .Left = DgrDetalle.Left
                .MinimumSize = New System.Drawing.Size(DgrDetalle.Width, 20)
                .Width = DgrDetalle.Width
                .Height = 20
            End If






        End With





    End Sub


    Private Sub GrabarDet(ByVal PFecha As Date, PFila As Integer)

        Dim Tercero As String
        Dim Local As String
        Dim PdatFecha As String
        PdatFecha = Cl_FuncionesFecha.Hora(Date.Now)
        If BolSoloLectura Then
            Exit Sub

        End If


        With DgrSugerida.GridView1
            Local = .GetRowCellDisplayText(PFila, "Local")
            Tercero = .GetRowCellDisplayText(PFila, "Tercero")
        End With

        If Cl_FuncionesBD.ValidaLocalAsamblea(PFecha, Local, CboTipoInmueble.EditValue) = False Then
            Dim StrSql1 As String
            'StrSql1 = "insert Into TblAsambleasDetalle(DatFecha,StrLocal,StrAsistente,StrTipo,IntVotos,DatLlegada)" & vbCrLf
            StrSql1 = "Select '" & PFecha & "'" & vbCrLf
            StrSql1 += ",'" & Local & "'" & vbCrLf
            StrSql1 += ",'" & Tercero & "'" & vbCrLf
            StrSql1 += ",'" & TipoAsistente & "'" & vbCrLf
            StrSql1 += "," & Cl_FuncionesBD.GetLocalCampoDouble(Local, "IntVotos") & vbCrLf
            StrSql1 += ",'" & PdatFecha & "'" & vbCrLf
            StrSql1 += "," & Cl_FuncionesBD.GetLocalCampoDouble(Local, "IntFactor1") & vbCrLf

            Cl_FuncionesBD.TblAsambleasDetalleInsertar(StrSql1, 1, 1, 1, 1, 1, 1, 1)

        Else
            Cl_FuncionesForms.MensajeCritico("Inmueble ya está Registrado o no Aplica")
        End If
        LeerAsambleaDetalle(PFecha, 0)
        MostrarAsistentes(PFecha)
        'MostrarAusentes()


    End Sub








    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CmdDetalle1.GrabarGrid()
        LeerAsamblea(DatFecha.EditValue, True)
    End Sub

    Private Sub BtnGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGrabar.Click
        GrabarAsamblea(DatFecha.EditValue)
        LeerAsamblea(DatFecha.EditValue, True)
    End Sub
    Private Sub CalcularVotos()
        Dim Local As String
        Dim Votos As Double
        Dim TotalVotos As Double

        Dim Factor As Double
        Dim TotalFactor As Double
        Dim StrSql As String
        Dim IntCoef As Byte

        Try
            TotalFactor = 0

            Try
                IntCoef = Val(InputBox("Coeficiente a Aplicar", , 1))
            Catch ex As Exception
                Cl_FuncionesForms.MensajeCritico("El Coeficiente deber entre 1 y 5")
                Exit Sub
            End Try

            If IntCoef < 1 Or IntCoef > 5 Then
                Cl_FuncionesForms.MensajeCritico("El Coeficiente deber entre 1 y 5")
                Exit Sub
            End If

            TotalFactor = Cl_FuncionesBD.GetLocalesCoef(CboTipoInmueble.EditValue, IntCoef)
            If TotalFactor = 0 Then
                Cl_FuncionesForms.MensajeCritico("El Factor total es Cero")
                'Exit Sub
            End If
            TotalVotos = Val(InputBox("Votos Totales", , TotalFactor))
            If TotalVotos = 0 Then
                Cl_FuncionesForms.MensajeCritico("Los Votos deben ser mayor que cero")
                Exit Sub
            End If

            StrSql = "UPDATE Tbllocales SET IntVotos=0 ,IntFactor1 =0 " & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            StrSql = "SELECT StrIdLocal as Local" & vbCrLf
            'StrSql += ",IntFactor as Factor" & vbCrLf
            StrSql += ",IntCoef" & IntCoef & " as Factor" & vbCrLf
            StrSql += ",IntVotos as Votos" & vbCrLf
            StrSql += ",IntFactor1 " & vbCrLf
            StrSql += "FROM Tbllocales" & vbCrLf
            StrSql += "Where IntEstadoAsamblea = 1" & vbCrLf
            If CboTipoInmueble.EditValue <> 0 Then
                StrSql += "And IntTipoLocal = " & CboTipoInmueble.EditValue & vbCrLf
            End If



            Dim cmdVotos As New Cl_EjecutarSQL(1)
            'cmdAsistentes = New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            'Lector = cmdVotos.SelectSql(Strsql)
            Lector = cmdVotos.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1
                Try

                    Local = Lector.Rows(J)("Local")
                    If Local = "0" Then
                        Factor = Lector.Rows(J)("Factor")
                    End If
                    Factor = Lector.Rows(J)("Factor")
                    Votos = (Factor / TotalFactor) * TotalVotos
                    Votos = Math.Round(Votos, IntDecVotos)
                    Lector.Rows(J)("votos") = Votos
                    Lector.Rows(J)("IntFactor1") = Factor
                    cmdVotos.ActualizarDatosDataSet2("TB1", True)

                Catch ex As Exception

                End Try


            Next J






            Cl_FuncionesForms.MensajeSatisfactorio("Votos Distribuidos")
        Catch ex As Exception

        End Try


    End Sub

    Private Sub BtnVotos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnVotos.Click
        CalcularVotos()
    End Sub

    Private Sub BtnIQuorum_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnIQuorum.Click
        ImprimirQuorum()
    End Sub
    Private Sub ImprimirQuorum()
        'Sql = SqlInformePeriodos(Forma.RgAgrupacion.EditValue, Forma.RgTipo.EditValue, Forma.TblSucursal, Periodos)
        ImprimirInformeQuorum()
    End Sub
    Private Sub ImprimirInformeQuorum()
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Porcentaje As Double
        Dim Informe As New Cl_Informes(Me)
        Dim PFuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim PTamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")

        Try



            Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
            Dim VCamposT(2) As Cl_VariablesGlobales.CamposInf
            Informe.SetAnchoCampo(VCampos, 1, 200)
            Informe.SetAnchoCampo(VCampos, 2, 100)
            Informe.SetAnchoCampo(VCampos, 3, 100)

            VCamposT(0).Izquierda = 0
            VCamposT(0).Ancho = 0

            Informe.SetAnchoCampo(VCamposT, 1, 0)
            Informe.SetAnchoCampo(VCamposT, 2, 0)







            PstrInforme = "Reporte de Quorum "
            PstrCaracteristicas = DatFecha.EditValue & "    " & TxtAsamblea.Text
            PstrInforme = UCase(PstrInforme)
            PstrCaracteristicas = UCase(PstrCaracteristicas)





            'Dim Cmd1 As Cl_EjecutarSQL
            'Dim Lector1 As DataTable

            'Cmd1 = New Cl_EjecutarSQL(1)
            'Lector1 = New DataTable
            'Lector1 = cmd.SelectSql(Strsql1)

            Dim Descripcion As String = "to"
            Dim LblValor As String
            Dim LblPorcentaje As String = "yy"
            Dim Pnegrilla As Boolean = False
            Dim IntValor As Double

            Dim ColorLinea As System.Drawing.Color = Cl_VariablesGlobales.ColorIFondo
            Dim ColorPar As System.Drawing.Color = Cl_VariablesGlobales.ColorIFondo





            Informe.CrearInforme("", PstrInforme)


            Array.Resize(Informe.ACampos, 0)
            PintAlto = 15
            PintArr = 82

            Informe.LlenarArr(VCampos(1), "REUMEN DE QUORUM", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "CANTIDAD", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "PORCENTAJE", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            PintArr = PintArr + 15
            Informe.CrearEnc("Encabezado", 10, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

            Array.Resize(Informe.ACampos, 0)
            PintAlto = 15
            PintArr = 0

            'If Forma.ChkTrama.Checked Then
            '    ColorPar = Cl_VariablesGlobales.ColorIFondoPar
            'End If


            Descripcion = "Votos Posibles"
            LblValor = Format(TxtTotalVotos.EditValue, "n")
            LblPorcentaje = Format(1, "p2")
            Informe.LlenarArr(VCampos(1), Descripcion, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), LblValor, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n", False)
            Informe.LlenarArr(VCampos(3), LblPorcentaje, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False)
            PintArr = PintArr + 15

            IntValor = (TxtTotalVotos.EditValue * TxtQuorumReq.EditValue) + 1
            Descripcion = "Quorum"
            LblValor = Format(IntValor, "n")
            LblPorcentaje = "50% + 1"
            Porcentaje = TxtQuorumReq.EditValue
            LblPorcentaje = Format(Porcentaje, "p2") & " +1"
            Informe.LlenarArr(VCampos(1), Descripcion, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), LblValor, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n", False)
            Informe.LlenarArr(VCampos(3), LblPorcentaje, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False)
            PintArr = PintArr + 15

            IntValor = (TxtTotalVotos.EditValue * TxtQuorumReq.EditValue) + 1
            Descripcion = "Asistencia"
            LblValor = Format(TxtActual.EditValue, "n")
            LblPorcentaje = Format(TxtPorcentaje.EditValue, "p2")
            Informe.LlenarArr(VCampos(1), Descripcion, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), LblValor, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n", False)
            Informe.LlenarArr(VCampos(3), LblPorcentaje, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, Pnegrilla, 0, ColorLinea, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False)
            PintArr = PintArr + 15



            'If Lector1.Rows.Count >= 0 Then
            'If Forma.ChkFirmas.Checked Then
            '    PintArr = PintArr + Forma.SpnEspacio.EditValue

            '    Informe.LlenarArr(VCamposT(1), Forma.TxtFirma1.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
            '    Informe.LlenarArr(VCamposT(2), Forma.TxtFirma2.Text, PintArr, PintAlto, 8, 0, 0, 0, PFuente, PTamano, Pnegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

            'End If
            Informe.CrearDetalle1("Detalle", True, Informe.ACampos)
            Informe.MostrarInformeScript()
            'End If
        Catch ex As Exception

        End Try
    End Sub




    Private Sub ImprVotos()


        Dim PTipoFormato As Integer
        Dim PFormato As Integer
        Dim PAsistente As HgiComboTabla
        Dim PEstado As Boolean
        Dim PVotacion As New HgiComboTabla
        PVotacion.TxtClave.Text = "*"



        Dim frm As New FrmImpVotos(DatFecha.EditValue, TblAsistente.TxtClave.Text, "*", 9, IntFormato)
        Dim resp As DialogResult = frm.ShowDialog
        Dim Destino As Integer
        If resp = DialogResult.OK Then
        End If
        PTipoFormato = frm.TipoFormato
        PFormato = frm.Formato
        If PFormato <> IntFormato Then
            IntFormato = PFormato
            EstablecerFormato()


        End If

        PAsistente = frm.TblAsistente
        PVotacion.TxtClave.Text = frm.TblVotacion.TxtClave.Text
        PEstado = frm.Estado



        If PEstado Then

            'Verificar que el formato este cargado si no esperar a que se carge
            Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
            Do While FormatoCargado = False
            Loop
            Dim Informe As New Cl_Informes(Me)
            Try
                'Cl_FuncionesBD.SetDocPagoCampoInteger(forma.Transaccion.TxtClave.Text, forma.Documento.Text, "Impresiones", Cl_FuncionesBD.GetDocPagosCampoInteger(forma.Transaccion.TxtClave.Text, forma.Documento.Text, "Impresiones") + 1)
                Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimeVotos(DatFecha.EditValue, PAsistente, PVotacion), Reporte, False, 0, Destino, "", "1")

            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        End If
    End Sub
    Private Sub ImprimirAsistencia(ByVal PFecha As Date, ByVal PAsistente As HgiComboTabla)
        Dim PstrCaracteristicas As String
        Dim PstrInforme As String = ""
        Dim Informe As New Cl_Informes(Me)
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PBolNegrilla As Integer = True
        Dim PBolEstilo As Boolean = False
        Dim StrSql As String
        Dim PFuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim PTamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")


        Dim VCampos(12) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 120)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 11, 300)


        StrSql = SqlAsistencia(DatFecha.EditValue, TblAsistente.TxtClave.Text)

        PstrInforme = "Reporte de Asistencia "
        PstrCaracteristicas = DatFecha.EditValue & "    " & TxtAsamblea.Text

        'Informe.CrearInforme(StrSql, "Informe Detalle de Documentos")
        Informe.CrearInforme(StrSql, PstrInforme)
        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Dim Asistio As String
        Asistio = "Asistió: " & "  "
        Asistio += TblAsistente.TxtClave.Text & "  "
        Asistio += TblAsistente.CboDatos.Text & "  "

        Informe.LlenarArr(VCampos(11), Asistio, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 30

        Informe.LlenarArr(VCampos(1), "Local", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "En Calidad de", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Votos", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)







        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        PBolNegrilla = False
        Informe.LlenarArr(VCampos(1), "Local", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "Tipo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Votos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearDetalle("Detalle", "StrCodigo", 5, 1, True, False, False, 1)


        PBolNegrilla = True
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "Local", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Votos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        PintArr = PintArr + 60

        Informe.LlenarArr(VCampos(11), "_________________________________________", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr = PintArr + 20
        Informe.LlenarArr(VCampos(11), TblAsistente.CboDatos.Text, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr = PintArr + 15
        Informe.LlenarArr(VCampos(11), "Firma", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeSimple()
    End Sub
    Private Sub ImprimirVotos(ByVal PFecha As Date, ByVal PAsistente As HgiComboTabla)
        Dim PstrCaracteristicas As String
        Dim PstrInforme As String = ""
        Dim Informe As New Cl_Informes(Me)
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PBolNegrilla As Integer = True
        Dim PBolEstilo As Boolean = False
        Dim StrSql As String

        Dim PFuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim PTamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Dim votaciones As Integer


        Dim VCampos(30) As Cl_VariablesGlobales.CamposInf
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 10)
        Informe.SetAnchoCampo(VCampos, 3, 280)
        Informe.SetAnchoCampo(VCampos, 11, 20)
        Informe.SetAnchoCampo(VCampos, 12, 300)

        Informe.SetAnchoCampo(VCampos, 21, 20)
        Informe.SetAnchoCampo(VCampos, 22, 10)
        Informe.SetAnchoCampo(VCampos, 23, 80)
        Informe.SetAnchoCampo(VCampos, 24, 100)

        'votaciones1 = CInt(TxtVotaciones.EditValue)
        StrSql = "SELECT top " & votaciones & vbCrLf
        StrSql += "ROW_NUMBER() OVER(order by (SELECT 1)) as Fila from TblTerceros" & vbCrLf

        PstrInforme = "Reporte de Aistencia "
        PstrCaracteristicas = DatFecha.EditValue & "    " & TxtAsamblea.Text

        'Informe.CrearInforme(StrSql, "Informe Detalle de Documentos")
        Informe.CrearInforme(StrSql, PstrInforme)
        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        PBolNegrilla = False


        Dim j As Integer = 1



        'Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, Ptamano)


        Array.Resize(Informe.ACampos, 0)
        'For j = 1 To 6

        PintArr = 0


        PintAlto = 200

        Informe.LlenarArr(VCampos(12), "", PintArr, PintAlto, 5, 5, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintAlto = 15

        Informe.LlenarArr(VCampos(3), Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa"), PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        Informe.LlenarArr(VCampos(3), TxtAsamblea.Text, PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        PintArr += 15
        Informe.LlenarArr(VCampos(3), "FECHA" & "  " & DatFecha.EditValue, PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 45
        Informe.LlenarArr(VCampos(23), "Votacion Nro", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(24), "Fila", PintArr, PintAlto, 1, 1, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 30
        Informe.LlenarArr(VCampos(3), PAsistente.CboDatos.Text, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 15
        Informe.LlenarArr(VCampos(3), "Votos   " & Cl_FuncionesBD.GetAsambleaDetalleVotos(PFecha, PAsistente.TxtClave.Text), PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 45
        Informe.LlenarArr(VCampos(3), "Firma", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 2, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr += 60
        Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearDetalle("Detalle", "StrCodigo", 5, 1, True, False, False, 2)


        PBolNegrilla = True
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        'Informe.LlenarArr(VCampos(2), "Local", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(3), "Votos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)
        If votaciones > 0 Then

            Informe.MostrarInformeSimple()
        End If

    End Sub
    Private Sub XDImprimirVotosFormato(ByVal PFecha As Date, ByVal PAsistente As HgiComboTabla, ByVal PVotacion As HgiComboTabla)
        Dim Destino As Integer


        'Verificar que el formato este cargado si no esperar a que se carge
        Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
        Do While FormatoCargado = False
        Loop
        Dim Informe As New Cl_Informes(Me)
        Try
            'Cl_FuncionesBD.SetDocPagoCampoInteger(forma.Transaccion.TxtClave.Text, forma.Documento.Text, "Impresiones", Cl_FuncionesBD.GetDocPagosCampoInteger(forma.Transaccion.TxtClave.Text, forma.Documento.Text, "Impresiones") + 1)
            Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimeVotos(DatFecha.EditValue, PAsistente, PVotacion), Reporte, False, 0, Destino, "", "1")
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Public Function SqlAsistencia(ByVal PFecha As Date, ByVal PAsistente As String) As String
        Dim StrSql As String = ""

        StrSql = "SELECT StrLocal as Local" & vbCrLf
        StrSql += ",StrAsistente as Asistente" & vbCrLf
        StrSql += ",StrTipo as Tipo" & vbCrLf
        StrSql += ",IntVotos as Votos" & vbCrLf
        StrSql += ",IntCoef" & vbCrLf
        StrSql += "From TblAsambleasDetalle" & vbCrLf
        StrSql += "Where DatFecha = '" & PFecha & "'" & vbCrLf
        StrSql += "And StrAsistente = '" & PAsistente & "'" & vbCrLf


        Return StrSql
    End Function

    Private Sub TblAsistente_TeclaEnter(ByVal Sender As Object) Handles TblAsistente.TeclaEnter
        On Error Resume Next
        EvaluarPr(2)
    End Sub
    Private Sub CambiarDatos()
        Try


            With DgrSugerida.GridView1
                TblInmueble.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Local")
                TblAsistente.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub



    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        EliminarAsamblea()
    End Sub
    Private Sub EliminarAsamblea()
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar la Asamblea?", False) = DialogResult.Yes Then
            Dim StrSql As String
            StrSql = "Delete from TblAsambleas" & vbCrLf
            StrSql += "Where DatIdFecha = '" & DatFecha.EditValue & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        End If
    End Sub

    Private Sub DgrSugerida_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrSugerida.Click
        CambiarDatos()
    End Sub

    Private Sub gridView1_CustomDrawCell(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs)
        'Dim view As GridView = TryCast(sender, GridView)
        'If e.Column.FieldName <> "Amount" Then
        '    Return
        'End If
        'Dim v As Integer = Convert.ToInt32(e.CellValue)
        'v = v * e.Bounds.Width / 100
        'Dim rect As Rectangle = New Rectangle(e.Bounds.X, e.Bounds.Y, v, e.Bounds.Height)
        'If (v > 80) Then
        '    e.Graphics.FillRectangle(Brushes.Red, rect)
        'Else
        '    e.Graphics.FillRectangle(Brushes.Green, rect)
        'End If
        'e.Handled = True
    End Sub

    Private Sub DgrDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrDetalle.Click
        CambiarDatosAsistencia()

    End Sub
    Private Sub CambiarDatosAsistencia()
        Try


            With DgrDetalle.GridView1
                TblInmueble.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Local")
                TblAsistente.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Asistente")
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub
    Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


        'Dim IntFormato As Integer
        Dim Pformato As Byte()
        Reporte = New XtraReport

        Try

            If FormatoDestinoRuta Then
                'Destino
                'Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")



                'Separa Doc
                SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")


            End If

            'Informe Ppal
            Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")

            'IntTipoFormato = 8

            'Crar memory strem a partir de array de bytes
            Dim Pstrem1 As New MemoryStream(Pformato)
            Reporte.LoadLayout(Pstrem1)


            'Terminar hilo
            trd.Abort()
        Catch ex As ArgumentNullException
            FormatoCargado = True
        Catch ex As ThreadAbortException
            FormatoCargado = True

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
        FormatoCargado = False
        trd = New Thread(AddressOf EstablecerFormatoImpresion)
        trd.CurrentCulture = Application.CurrentCulture.Clone
        trd.IsBackground = True
        trd.Start()
    End Sub
    Public Function GetSqlImprimeVotos(ByVal PFecha As Date, ByVal PAsistente As HgiComboTabla, ByVal PVotacion As HgiComboTabla) As String

        Try

            Return Cl_FuncionesFormatos.GetSqlVotos(PFecha, PAsistente, PVotacion, True)

        Catch ex As Exception
            Return ""
        End Try
    End Function

    Private Sub CmdVotaciones_Click(sender As Object, e As EventArgs) Handles CmdVotaciones.Click
        Dim Strsql As String
        Strsql = "SELECT DatFecha as Fecha" & vbCrLf
        Strsql += ",IntIdVotacion as Nro" & vbCrLf
        Strsql += ",StrVotacion as Votacion" & vbCrLf
        Strsql += "From TblVotaciones" & vbCrLf
        Strsql += "Where DatFecha = '" & Me.DatFecha.EditValue & "'" & vbCrLf
        Strsql += "Order By IntIdVotacion" & vbCrLf

        Dim frmVotaciones As New FrmGrillaAct("Votaciones", Strsql, DatFecha.EditValue)
        frmVotaciones.ShowDialog()
    End Sub

    Private Sub CmdCargar_Click(sender As Object, e As EventArgs) Handles CmdCargar.Click
        'Dim TipoAsistente As String = "propietario"
        ' Dim Tercero As String
        ' Dim Local As String
        Dim PdatFecha As String
        Dim PFecha As Date
        Dim TipoAsistente As String = "propietario"
        Dim CTipoAsistente As String = "StrPropietario"

        PdatFecha = Cl_FuncionesFecha.Hora(Date.Now)
        PFecha = Me.DatFecha.EditValue


        Select Case RgrTipo1.EditValue
            Case 1
                CTipoAsistente = "StrPropietario"
            Case 2
                CTipoAsistente = "StrRepresentante"
            Case 3
                CTipoAsistente = "StrDelegado"

        End Select



        Dim StrSql1 As String
        'StrSql1 = "insert Into TblAsambleasDetalle(DatFecha,StrLocal,StrAsistente,StrTipo,IntVotos,DatLlegada)" & vbCrLf
        StrSql1 = "Select '" & PFecha & "'" & vbCrLf
        StrSql1 += ",StrIdLocal" & vbCrLf
        StrSql1 += "," & CTipoAsistente & vbCrLf
        StrSql1 += ",'" & TipoAsistente & "'" & vbCrLf
        StrSql1 += ",intvotos" & vbCrLf
        StrSql1 += ",'" & PdatFecha & "'" & vbCrLf
        StrSql1 += ",IntFactor1" & vbCrLf
        StrSql1 += "From TblLocales" & vbCrLf
        StrSql1 += "Where IntVotos > 0" & vbCrLf
        StrSql1 += "And IntEstadoAsamblea =1" & vbCrLf
        If CboTipoInmueble.EditValue <> 0 Then
            StrSql1 += "And IntTipoLocal = " & CboTipoInmueble.EditValue & vbCrLf
        End If

        If BolSoloLectura = False Then
            Cl_FuncionesBD.TblAsambleasDetalleInsertar(StrSql1, 1, 1, 1, 1, 1, 1, 1)
        End If

        LeerAsambleaDetalle(PFecha, 0)
        MostrarAsistentes(PFecha)
    End Sub

    Private Sub CmdIniciar_Click(sender As Object, e As EventArgs) Handles CmdIniciar.Click
        Dim PFecha As Date
        Dim StrSql As String
        PFecha = Me.DatFecha.EditValue
        Dim mensaje As String
        mensaje = "Va a dar inicio a la asamble," & vbCrLf
        mensaje += "¿desea Continuar ?" & vbCrLf
        If MsgBox(mensaje, vbYesNo + vbDefaultButton2) = vbYes Then
            StrSql = "Delete From TblAsambleasDetalle" & vbCrLf
            StrSql += "Where DatFecha =  '" & PFecha & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            StrSql = "Update TblAsambleas" & vbCrLf
            StrSql += "Set DatApertura =  '" & Date.Now & "'" & vbCrLf
            StrSql += ",DatCierre =  0" & vbCrLf
            StrSql += "Where DatIdFecha =  '" & PFecha & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            LeerAsamblea(PFecha, False)
        End If


        'LeerAsambleaDetalle(PFecha, 0)
        'MostrarAsistentes(PFecha)
    End Sub


    Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Byte = 0
        Dim PStrValor As String
        Dim Campo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            With DgrDetalle



                Respuesta = 0
                PStrValor = e.Value
                If PStrValor Is Nothing Then
                    Exit Sub
                End If
                PintColumna = .GridView1.FocusedColumn.AbsoluteIndex
                Campo = LCase(.GridView1.Columns(PintColumna).FieldName)
                ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
                If Respuesta = 1 Then
                    .GridView1.SetColumnError(.GridView1.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)

                End If
                If Respuesta = 2 Then
                    e.ErrorText = Mensaje
                    e.Valid = False
                End If
                .ActualizoColumna = True
            End With
        Catch ex As Exception

            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean)
        Dim Inmueble As String = ""
        Dim Valida As Boolean
        Dim PFecha As Date




        Valida = False
        'PValid = True
        Try

            With DgrDetalle



                Try
                    Inmueble = .GridView1.GetRowCellValue(.GridView1.FocusedRowHandle, "Inmueble")
                Catch ex As Exception

                End Try

                Select Case LCase(PstrCampo)
                    Case "inmueble"
                        If PValid Then
                            Respuesta = 0
                            If PValor.Length > 0 Then
                                Inmueble = PValor
                            Else
                                PValor = Inmueble
                            End If
                            If PValor.Length = 0 Then
                                PValor = PValor
                            End If

                            If PValid Then
                                PFecha = Date.Now
                                PTipo = 0

                                If Respuesta = 0 Then

                                    .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "inmueble", Inmueble)
                                    .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "Votos", Cl_FuncionesBD.GetLocalCampoDouble(Inmueble, "IntVotos"))
                                    .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "Coef", Cl_FuncionesBD.GetLocalCampoDouble(Inmueble, "IntFactor1"))
                                    .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "Asistente", Cl_FuncionesBD.GetLocalCampoString(Inmueble, "StrPropietario"))
                                    .GridView1.SetRowCellValue(.GridView1.FocusedRowHandle, "Llegada", Cl_FuncionesFecha.Hora(Date.Now))

                                End If
                            End If
                        End If
                        Try

                        Catch ex As Exception

                        End Try
                        If Cl_FuncionesBD.GetAsistenciaLocalAsamblea(Inmueble, DatFecha.EditValue) Then
                            Respuesta = 2
                            PMensaje = " El Inmueble ya está registrado"
                        End If







                End Select

                If Len(Inmueble) = 0 Then
                    .GridView1.FocusedColumn = .GridView1.Columns("inmueble")
                    Valida = False
                    Return Valida
                    Exit Function

                End If

                If PactivarError Then
                    Select Case Respuesta
                        Case 1
                            .GridView1.SetColumnError(.GridView1.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                        Case 2
                            .GridView1.SetColumnError(.GridView1.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
                    End Select


                End If
                If PValid = False Then

                    Valida = False

                End If
            End With

            Return Valida
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Sub DgrDetalle_TeclaEnter(sender As Object, e As KeyEventArgs) Handles DgrDetalle.TeclaEnter
        Dim Campo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try

            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            Campo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)
            Select Case Campo
                Case "asistente"
                    With DgrDetalle.GridView1
                        .SetRowCellValue(.FocusedRowHandle, "Tipo", TipoAsistente)

                    End With


                    System.Windows.Forms.SendKeys.Send("{Enter}")
                    System.Windows.Forms.SendKeys.Send("{Enter}")
                    System.Windows.Forms.SendKeys.Send("{Enter}")

            End Select

        Catch ex As Exception

            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdImpAsistencia1_Click(sender As Object, e As EventArgs) Handles CmdImpAsistencia.Click
        ImprimirAsistencia(DatFecha.EditValue, TblAsistente)
    End Sub

    Private Sub CmdImpVotos_Click(sender As Object, e As EventArgs) Handles CmdImpVotos.Click
        ImprVotos()


    End Sub

    Private Sub CmdCierre_Click(sender As Object, e As EventArgs) Handles CmdCierre.Click
        Dim PFecha As Date
        Dim StrSql As String
        PFecha = Me.DatFecha.EditValue
        StrSql = "Update TblAsambleas" & vbCrLf
        StrSql += "Set DatCierre =  '" & Date.Now & "'" & vbCrLf
        StrSql += ",IntVotosT =  " & TxtTotalVotos.EditValue & vbCrLf
        StrSql += "Where DatIdFecha =  '" & PFecha & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        LeerAsamblea(PFecha, False)
        Cl_FuncionesForms.MensajeInforma("Asamblea Cerrada Correctamente")
    End Sub

    ''' <summary>
    ''' Cargar los registros que se seleccionaron en la grid de DgrSugerida.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarRegistrosSeleleccionados()
        Try
            Dim j As Integer
            Dim i As Integer

            Dim registros As List(Of Integer) = New List(Of Integer)

            With DgrSugerida.GridView1

                For j = 0 To .RowCount - 1
                    'Obtiene los registros seleccionados.
                    If .IsRowSelected(j) = True Then
                        registros.Add(j)
                    End If
                Next j
                'Valida cuantos registros fueron seleccionado
                If registros.Count > 0 Then
                    For i = 0 To registros.Count - 1
                        If i = 0 Then
                            GrabarDet(DatFecha.EditValue, registros(i))
                        Else
                            GrabarDet(DatFecha.EditValue, registros(i))
                        End If
                        .MoveFirst()

                    Next

                End If
                .MoveFirst()
            End With

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub DgrSugerida_KeyDown(sender As Object, e As KeyEventArgs) Handles DgrSugerida.KeyDown
        If e.KeyCode = Keys.F8 Then
            CargarRegistrosSeleleccionados()
            CargarDatosGritDgrSugerida(StrSql1)
        End If
    End Sub


End Class