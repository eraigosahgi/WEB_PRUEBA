Option Explicit On
Imports FworkHgi

Public Class FrmUMMDefinicion
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim Pid As Integer
    Dim LookColumna As New HgiLoockup
    Dim LookValor As New HgiLoockup
    'Friend WithEvents FormatoBtn As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit




    

    


    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'FormatoBtn = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
        'FormatoBtn.AllowGrayed = False



        Strsql = "Update tblmmparametros" & vbCrLf
        Strsql += "Set strcuentaf = strcuenta" & vbCrLf
        Strsql += "where strcuentaf Is null" & vbCrLf
        Try


            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            Cl_FuncionesForms.CentrarForma(Me)
            UrlResolucion.Direccion = "https://www.dian.gov.co/normatividad/Normatividad/Resoluci%C3%B3n%20000162%20de%2031-10-2023.pdf"
            UrlResolucion.Text = "Actualizado según Resolución 000162 del 31 de octubre de 2023"
            LookValor = Cl_Funciones.GetHgiLookup("ReporteVal", 2)





        Catch ex As Exception

        End Try
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String

            TxtVersion.Text = Cl_FuncionesBD.GetFormatoMMVersion(TblFormato.TxtClave.Text)
            If TxtVersion.Text <> "0" Then

                LookColumna = Cl_Funciones.GetHgiLookup("TblMMFormatosValor", 2, , , True, "Where StrFormato = '" & TblFormato.TxtClave.Text & "'")


                StrSql = "Select  IntEmpresa  as Empresa " & vbCrLf
                StrSql += ", StrFormato as Formato" & vbCrLf
                If TblFormato.TxtClave.Text = "2276" Then
                    StrSql += ",StrConcepto as entinfo" & vbCrLf
                Else
                    StrSql += ",StrConcepto as Concepto" & vbCrLf
                End If

                StrSql += ",IntCol as Col" & vbCrLf
                StrSql += ",StrCuenta as CuentaInicial" & vbCrLf
                StrSql += ",StrCuentaF as CuentaFinal" & vbCrLf
                StrSql += ",IntTipo as Valor" & vbCrLf
                StrSql += ",IntTope as Tope" & vbCrLf
                'StrSql += ",IntVrTope as ValorTope" & vbCrLf
                StrSql += ",BitCambiaSigno as CSigno" & vbCrLf
                StrSql += ",BitActiva as Activa" & vbCrLf
                StrSql += "From TblMMParametros" & vbCrLf
                StrSql += "Where StrFormato = '" & TblFormato.TxtClave.Text & "'" & vbCrLf
                StrSql += "And IntEmpresa = '" & Cl_VariablesGlobales.EmpresaActual & "'" & vbCrLf
                StrSql += "order by StrConcepto,IntCol,StrCuenta" & vbCrLf

                DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                With cmd
                    .ds.Tables(0).Columns("Formato").DefaultValue = TblFormato.TxtClave.Text
                    .ds.Tables(0).Columns("Col").DefaultValue = 1
                    .ds.Tables(0).Columns("Valor").DefaultValue = 0
                    .ds.Tables(0).Columns("Tope").DefaultValue = 0
                    .ds.Tables(0).Columns("CSigno").DefaultValue = 0
                    .ds.Tables(0).Columns("Activa").DefaultValue = 1
                    .ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

                End With
                With DgrDetalle

                    .GridView1.Columns("Formato").Visible = False
                    .GridView1.Columns("Empresa").Visible = False
                    If TblFormato.TxtClave.Text = "2276" Then
                        .GridView1.Columns("entinfo").Tag = "TblMMConceptos"
                    Else
                        .GridView1.Columns("Concepto").Tag = "TblMMConceptos"
                    End If

                    .GridView1.Columns("CuentaInicial").Tag = "TblPlanContable"
					.GridView1.Columns("CuentaFinal").Tag = "TblPlanContable"
                    .GridView1.Columns("Valor").ColumnEdit = LookValor
                    'DgrDetalle.GridView1.Columns("ValorTope").ColumnEdit = LookValor
                    .GridView1.Columns("Col").ColumnEdit = LookColumna
                    'DgrDetalle.PonerFormatoColumna("Activa", FormatoBtn)
                    .Formatogrid(False)
                    .GridView1.BestFitColumns()
                    .PonerFormatoColumna("Tope", Cl_VariablesGlobales.RePFormatoValorTot)
                    If TblFormato.TxtClave.Text = "2276" Then

                    Else
                        .GridView1.Columns("Concepto").ToolTip = "Concepto a Informar"
                    End If

                    .GridView1.Columns("Col").ToolTip = "Valor que se va a Informar "
                    'DgrDetalle.GridView1.Columns("Valor").ToolTip = "Origen del Valor a Informar "
                    Dim StrTValor As String
                    StrTValor = "Valor que se va a informar" & vbCrLf & vbCrLf
                    StrTValor += "Saldo: Indica el saldo entre el rango de Cuentas al periodo 12 del año Informado" & vbCrLf
                    StrTValor += "Débito: Indica la sumatoria de débitos entre el rango de Cuentas del año Informado" & vbCrLf
                    StrTValor += "Crédito: Indica la sumatoria de créditos entre el rango de Cuentas del año Informado" & vbCrLf
                    StrTValor += "Valor: Indica la Diferencia de la sumatoria entre débitos y créditos entre el rango de Cuentas del año Informado" & vbCrLf
                    StrTValor += "Base: Base del rango de Cuentas del año Informado" & vbCrLf
                    .GridView1.Columns("Valor").ToolTip = StrTValor
                    .GridView1.Columns("Tope").ToolTip = "Valor mínimo a reportar por cada Tercero "
                    'Cl_FuncionesForms.PonerTotalGrid(DgrDetalle, "Tope", 1)
                    .GridView1.Columns("Col").Width = 60
                    .GridView1.Columns("Col").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                    .GridView1.Columns("Valor").Width = 60
                    .GridView1.Columns("Valor").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                    .GridView1.Columns("Tope").Width = 80
                    .GridView1.Columns("CSigno").ToolTip = "Indica si el Valor reportado debe cambiar el signo"

                    DgrDetalle.AltoAnchoGrid(600, 600, 10)
                    DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("Concepto")

                End With

                If Foco = True Then

                    DgrDetalle.Focus()
                End If
            Else
                TblFormato.Focus()
            End If



        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico("Es necesario Cerrar la ventana y volver a cargar el formato")
        End Try


    End Sub





    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try

            cmd.GrabarGrid()
            With DgrDetalle.GridView1
                TblConcepto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Concepto")
                TblCuentaInicial.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "CuentaInicial")
                TblCuentaFinal.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "CuentaFinal")
            End With



        Catch ex As Exception

        End Try
    End Sub




    Private Sub Cargar(ByVal Sender As Object) Handles TblFormato.TeclaEnter
        Cl_VariablesGlobales.CampoActual = TblFormato.TxtClave.Text
        LeerDetalle(True)
    End Sub






    
    
    Private Sub UrlResolucion_Click(sender As Object, e As EventArgs) Handles UrlResolucion.Click

    End Sub

    Private Sub TblFormato_Load(sender As Object, e As EventArgs) Handles TblFormato.Load

    End Sub
End Class