Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmGeneradorRep
    Public MiFuncionesForms As New Cl_FuncionesForms(Me)
    'Dim comando As New Cl_EjecutarSQL

    Dim Strsql As String
    Dim LECTORInforme As BindingSource
    Dim cmdInforme As New Cl_EjecutarSQL

    Dim LECTORNotas As BindingSource
    Dim cmdNotas As New Cl_EjecutarSQL

    Dim LookMuestra As New HgiLoockup
    Dim LookValor As New HgiLoockup





    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        LookMuestra = Cl_Funciones.GetHgiLookup("ReporteVis", 2)
        LookValor = Cl_Funciones.GetHgiLookup("ReporteVal", 2)



    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            DgrInforne.Visible = False
            DgrNotas.Visible = False
            HgiArchivosInterfaz.Visible = False
            TblInformeDup.Visible = False
            CmdRenombrar.Visible = False
            BtnEliminar.Visible = False
            If Me.RgrTipo.EditValue = 0 Then
                DgrInforne.Visible = True
                HgiArchivosInterfaz.Visible = True
                TblInformeDup.Visible = True
                CmdRenombrar.Visible = True
                BtnEliminar.Visible = True
                LeerDetalleInforme(True)

            Else
                DgrNotas.Visible = True
                LeerDetalleNotas(True)

            End If




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

     Public Sub LeerDetalleInforme(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            Dim StrCondicion As String
            StrCondicion = "Where IntInforme = " & TblInforme.TxtClave.Text & vbCrLf
            StrCondicion += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntInforme as Informe" & vbCrLf
            StrSql += ",StrLinea as Linea" & vbCrLf
            StrSql += ",StrDescripcion as Descripcion" & vbCrLf
            StrSql += ",StrCInicial as CtaInicial" & vbCrLf
            StrSql += ",StrCFinal as CtaFinal" & vbCrLf
            StrSql += ",StrCInicialNIIF as CtaInicialNIIF" & vbCrLf
            StrSql += ",StrCFinalNIIF as CtaFinalNIIF" & vbCrLf

            StrSql += ",StrNotas as Notas" & vbCrLf

            'StrSql += ",Cast(IntSigno as bit) as CambiaSigno" & vbCrLf
            StrSql += ",IntSigno as CambiaSigno" & vbCrLf
            StrSql += ",IntVer as Muestra" & vbCrLf
            StrSql += ",BitDetalle as Detalle" & vbCrLf
            StrSql += ",IntCreDeb as Valor" & vbCrLf
            StrSql += ",StrFormato as Formato" & vbCrLf
            StrSql += "From TblDetalleInformes " & vbCrLf
            StrSql += StrCondicion
            StrSql += "order by StrLinea" & vbCrLf
            Me.HgiArchivosInterfaz.tabla = "TblDetalleInformes"
            Me.HgiArchivosInterfaz.Condicion = StrCondicion



            DgrInforne.DataSource = cmdInforme.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmdInforme.ds.Tables(0).Columns("Informe").DefaultValue = TblInforme.TxtClave.Text
            cmdInforme.ds.Tables(0).Columns("CambiaSigno").DefaultValue = 0
            cmdInforme.ds.Tables(0).Columns("Muestra").DefaultValue = 1
            cmdInforme.ds.Tables(0).Columns("Detalle").DefaultValue = 0
            cmdInforme.ds.Tables(0).Columns("Valor").DefaultValue = 0

            With DgrInforne
                .GridView1.Columns("Informe").Visible = False
                .GridView1.Columns("Empresa").Visible = False
                .GridView1.Columns("Muestra").ColumnEdit = LookMuestra
                .GridView1.Columns("Valor").ColumnEdit = LookValor
                .GridView1.Columns("CtaInicial").Tag = "TblPlanContablePCGA"
                .GridView1.Columns("CtaInicial").CustomizationCaption = "OK"
                .GridView1.Columns("CtaFinal").Tag = "TblPlanContablePCGA"
                .GridView1.Columns("CtaFinal").CustomizationCaption = "OK"

                .GridView1.Columns("CtaInicialNIIF").Tag = "TblPlanContableNIIF"
                .GridView1.Columns("CtaInicialNIIF").CustomizationCaption = "OK"
                .GridView1.Columns("CtaFinalNIIF").Tag = "TblPlanContableNIIF"
                .GridView1.Columns("CtaFinalNIIF").CustomizationCaption = "OK"


            End With



            'DgrDetalle.GridView1.Columns("Inmueble").Tag = "TblLocales"
            'DgrDetalle.GridView1.Columns("Tercero").Tag = "TblTerceros"
            DgrInforne.Formatogrid(False)
            'DgrDetalle.GridView1.Columns("Fmt").Width = 40
            'Cl_FuncionesForms.PonerTotalGrid(DgrDetalle, "Cantidad", 1)
            DgrInforne.AltoAnchoGrid(2000, 2000, 12)
            'DgrDetalle.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad

            If Foco = True Then
                DgrInforne.Focus()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub LeerDetalleNotas(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            Dim StrCondicion As String
            StrCondicion = " Where IntInforme = " & TblInforme.TxtClave.Text
            StrSql = "Select IntInforme as Informe" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",StrNota as Nota" & vbCrLf
            StrSql += ",StrTitulo as Titulo" & vbCrLf
            StrSql += ",StrDescripcion as Descripcion" & vbCrLf
            StrSql += "From TblNotasEF" & vbCrLf
            StrSql += StrCondicion
            StrSql += "order by StrNota" & vbCrLf


            DgrNotas.DataSource = cmdNotas.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmdNotas.ds.Tables(0).Columns("Informe").DefaultValue = TblInforme.TxtClave.Text
            cmdNotas.ds.Tables(0).Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual

            DgrNotas.GridView1.Columns("Informe").Visible = False
            DgrNotas.GridView1.Columns("Ano").Visible = False
            'DgrDetalle.GridView1.Columns("Inmueble").Tag = "TblLocales"
            'DgrDetalle.GridView1.Columns("Tercero").Tag = "TblTerceros"
            DgrNotas.Formatogrid(False)
            DgrNotas.GridView1.Columns("Descripcion").Width = 400
            DgrNotas.GridView1.Columns("Descripcion").ColumnEdit = RepositoryItemMemoExEdit1
            'Cl_FuncionesForms.PonerTotalGrid(DgrDetalle, "Cantidad", 1)
            DgrNotas.AltoAnchoGrid(2000, 2000, 12)
            'DgrDetalle.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad

            If Foco = True Then
                DgrNotas.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub




    Private Sub TeclaEnter(ByVal Sender As Object) Handles TblInforme.TeclaEnter
        Me.HgiArchivosInterfaz.Tag = TblInforme.TxtClave.Text
        LeerDetalle(True)

    End Sub





    Private Sub DgrNotas_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrInforne.CambiaFila
        Try

            cmdInforme.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrNotas.CambiaFila
        Try

            cmdNotas.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub


    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Dim Strsql As String
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar El Reporte?", False) = DialogResult.Yes Then
            Strsql = "Delete" & vbCrLf
            Strsql += "From TblDetalleInformes" & vbCrLf
            Strsql += "Where IntInforme = " & TblInforme.TxtClave.Text & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            LeerDetalle(True)
        End If
    End Sub

    Private Sub HgiArchivosInterfaz1_Exporto() Handles HgiArchivosInterfaz.Exporto
        ' LeerDetalle(True)
    End Sub

    Private Sub HgiArchivosInterfaz1_Importo() Handles HgiArchivosInterfaz.Importo
        LeerDetalle(True)
    End Sub




    Private Sub CmdRenombrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdRenombrar.Click
        Dim Strsql As String
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de Renombrar El Reporte?", False) = DialogResult.Yes Then
            Strsql = "Update TblDetalleInformes" & vbCrLf
            Strsql += "Set IntInforme =  " & TblInformeDup.TxtClave.Text & vbCrLf
            Strsql += "From TblDetalleInformes " & vbCrLf
            Strsql += "Where IntInforme = " & TblInforme.TxtClave.Text & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            LeerDetalle(True)

        End If
    End Sub

    Private Sub TblInforme_Load(sender As Object, e As EventArgs) Handles TblInforme.Load

    End Sub

    Private Sub RgrTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RgrTipo.SelectedIndexChanged
        LeerDetalle(True)
    End Sub
    
End Class