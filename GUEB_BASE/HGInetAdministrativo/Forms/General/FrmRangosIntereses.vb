Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmRangosIntereses
    'Dim comando As New Cl_EjecutarSQL
    'Dim LECTOR As BindingSource
    'Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    'Dim DatFecha As Date
    'Dim StrTexto As String
    'Dim IntDocumento As String
    'Dim IntValor As Double
    'Dim IntDeposito As Double
    'Dim IntRetiro As Double
    'Dim StrDetalle As String
    'Dim IntTipo As Integer = 0

    'Dim PosFecha As Byte = 0
    'Dim PosDocumento As Byte = 0
    'Dim PosValor As Byte = 0
    'Dim PosDeposito As Byte = 0
    'Dim PosRetiro As Byte = 0
    'Dim PosDetalle As Byte = 0
    'Dim PosTipo As Byte = 0
    'Dim PosCD As Byte = 0
    'Dim Campo As String = ""



    Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        

        Cl_FuncionesForms.CentrarForma(Me)
        With CboIntervaloCuotas
            '.DataBindings.Add("EditValue", forma.LectorDoc, "IntervaloCuotas")
            .Properties.DisplayMember = "Descripcion"
            '.Properties.DisplayMember = "Codigo"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("IntervaloCuotas")
            .Inicializa1()
            

        End With
        CboIntervaloCuotas.EditValue = 0
    End Sub



    
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntIntervalo as Intervalo" & vbCrLf
            StrSql += ",IntCuota as Cuota" & vbCrLf
            StrSql += ",IntPorcentaje as Interes" & vbCrLf
            StrSql += "From TblInteresesRangos" & vbCrLf
            StrSql += "Where IntIntervalo = " & CboIntervaloCuotas.EditValue & vbCrLf
            
            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Intervalo").DefaultValue = CboIntervaloCuotas.EditValue
            
            With DgrDetalle.GridView1
                .Columns("Intervalo").Visible = False
                DgrDetalle.Formatogrid(False)
                '.Columns("Valor").Width = 100
                DgrDetalle.AltoAnchoGrid(2000, 2000, 15)
                DgrDetalle.PonerFormatoColumna("Interes", Cl_VariablesGlobales.RepFormatoPorcentaje2)
            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub


    


    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        cmd.GrabarGrid()
    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGrid()
    End Sub

    

    Private Sub CboIntervaloCuotas_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboIntervaloCuotas.EditValueChanged
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
End Class