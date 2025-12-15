Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmMedicion
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim look As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit


    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        look.DisplayMember = "Descripcion"
        look.ValueMember = "Codigo"
        look.DataSource = Cl_Funciones.GetDatosFijos("TipoAccion")
        look.PopulateColumns()
        look.Columns(0).Visible = False
        look.Columns(2).Visible = False



        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Private Sub Banco_TeclaEnter(ByVal Sender As Object) Handles TblIndicador.TeclaEnter
        Try
            LeerDetalle(True)
        Catch
        End Try
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Dim StrSql As String = ""

        Try
            StrSql = "SELECT IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",IntVariable as Indicador" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",StrReferencia as Referencia" & vbCrLf
            StrSql += ",IntPresupuesto as Ppto" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql += ",StrAnalisisCausa as Analisis" & vbCrLf
            StrSql += ",StrPropuesta as Propuesta" & vbCrLf
            StrSql += ",BolCumple as Cumple" & vbCrLf
            StrSql += ",BolReqAccion as RAccion" & vbCrLf
            StrSql += ",IntAccion as Accion" & vbCrLf




            StrSql += "FROM TblVariablesDetalle" & vbCrLf
            StrSql += "Where intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And intAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            'StrSql = StrSql & " And intPeriodo = " & Cl_VariablesGlobales.PeriodoActual
            StrSql += "And intVariable = " & TblIndicador.TxtClave.Text & vbCrLf
            StrSql += "Order By intPeriodo " & vbCrLf


            cmd = New Cl_EjecutarSQL()
            'LeerProductosComando(cmd)
            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            'cmd.ds.Tables("TB1").Columns("ProductoE").DefaultValue = TblProducto.TxtClave.Text
            With DgrDetalle.gridview1
                cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
                'cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
                cmd.ds.Tables("TB1").Columns("Indicador").DefaultValue = TblIndicador.TxtClave.Text
                .Columns("Sucursal").Tag = "TblSucursales"
                .Columns("CCosto").Tag = "TblCCosto"
                .Columns("SubCCosto").Tag = "TblSubCCosto"
                .Columns("Referencia").Tag = "TblReferencias"
                .Columns("Indicador").Tag = "TblVariables"
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Indicador").Visible = False
                .Columns("Analisis").ColumnEdit = Cl_VariablesGlobales.FmtMemo
                '.Columns("Analisis").ColumnEdit = FmtMemo
                .Columns("Propuesta").ColumnEdit = Cl_VariablesGlobales.FmtMemo
                If Cl_VariablesGlobales.IdAplicativo = 2 Then
                    .Columns("Analisis").Visible = False
                    .Columns("Propuesta").Visible = False
                    .Columns("Cumple").Visible = False
                    .Columns("RAccion").Visible = False
                    .Columns("Accion").Visible = False

                End If
    




                DgrDetalle.PonerTotalGrid("Valor", 1)
                DgrDetalle.PonerTotalGrid("Ppto", 1)
                DgrDetalle.Formatogrid(False)
                DgrDetalle.AltoAnchoGrid(900, 900, 12)

                If Foco = True Then
                    'DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("ProductoE")
                    DgrDetalle.Focus()
                End If
            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub





    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        cmd.GrabarGrid()
        'cmd.ActualizarDatosVariasTablas()
    End Sub

End Class