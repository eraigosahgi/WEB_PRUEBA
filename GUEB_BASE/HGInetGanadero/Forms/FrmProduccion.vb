Option Strict On
Option Explicit On
Imports FworkHgi
Public Class FrmProduccion
    Private CtrlForma As Ctrl_FrmProduccion

    Public Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_FrmProduccion(Me)
        CL_FuncionesGanadero.ActualizaDatosAnimales()


    End Sub


    Private Sub CmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.guardar()
    End Sub

    
    

    



    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DatFecha.DateTime = Cl_VariablesGlobales.FechaInicial
        DatDesde.DateTime = Cl_VariablesGlobales.FechaInicial
        DatHasta.DateTime = Cl_VariablesGlobales.FechaFinal
        Cl_FuncionesForms.CentrarForma(Me)
        DgrDetalle.SoloLectura = False
        'CtrlForma.LeerDetalle(True)

    End Sub

    
    Private Sub Xfecha_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Asc(e.KeyChar) = 13 Then
            CtrlForma.LeerDetalle(True)
        End If


    End Sub


    Private Sub DgrDetalle_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        CtrlForma.DatosFijosGrid()

    End Sub


    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        InsertarFechas()
        If CtrlForma.PorAnimal Then
            CtrlForma.LeerDetalleAnimal(True, False)

        End If

    End Sub
    Private Sub InsertarFechas()
        Dim fecha As Date
        
        fecha = Cl_FuncionesFecha.Fecha(DatDesde.DateTime.Date)

        Do While Cl_FuncionesFecha.Fecha(DatDesde.DateTime.Date) <= Cl_FuncionesFecha.Fecha(DatHasta.DateTime.Date)
            InsertaProduccionFecha(DatFecha.DateTime.Date, DatDesde.DateTime.Date)
            DatDesde.EditValue = DateAdd("d", 1, DatDesde.DateTime.Date)


        Loop

    End Sub
    Private Sub InsertaProduccionFecha(ByVal PFecha As Date, ByVal PFechades As Date)
        Dim StrSql As String

        StrSql = "INSERT INTO TblProduccion ( Animal, Parto, Fecha, Peso1,Peso2, Proteina, Grasa )" & vbCrLf
        StrSql += "SELECT TblProduccion.Animal, TblProduccion.Parto, '" & PFechades & "' AS Expr1, TblProduccion.Peso1,TblProduccion.Peso2, TblProduccion.Proteina, TblProduccion.Grasa" & vbCrLf
        StrSql += "FROM TblProduccion" & vbCrLf
        StrSql += "WHERE TblProduccion.Fecha='" & PFecha & "'" & vbCrLf
        If CtrlForma.PorAnimal Then
            StrSql += "And TblProduccion.Animal='" & TblAnimal.TxtClave.Text & "'" & vbCrLf

        End If
        StrSql += "Order By IntId" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

    End Sub
    

    Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        CtrlForma.DatosFijosGrid()
    End Sub

    

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        CtrlForma.CambiaCelda()

    End Sub

    Private Sub DgrDetalle_KeyDown(sender As Object, e As KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        CtrlForma.ValidaTecla(e)
    End Sub


    Private Sub TblAnimal_TeclaEnter(Sender As Object) Handles TblAnimal.TeclaEnter
        CtrlForma.LeerDetalleAnimal(True, True)

    End Sub

    Private Sub TblAnimal_Load(sender As Object, e As EventArgs) Handles TblAnimal.Load

    End Sub

    Private Sub DatFecha_TeclaEnter(Sender As Object) Handles DatFecha.TeclaEnter
        CtrlForma.LeerDetalle(True)
    End Sub

    Private Sub DgrDetalle_DoubleClick(sender As Object, e As EventArgs) Handles DgrDetalle.DoubleClick

        With DgrDetalle.GridView1
            
            DatFecha.EditValue = .GetRowCellValue(.FocusedRowHandle, "Fecha")
            DatDesde.EditValue = Cl_FuncionesFecha.SumaFecha(DatFecha.DateTime.Date, DateInterval.Day, 1)


        End With
    End Sub

    Private Sub DatFecha_EditValueChanged(sender As Object, e As EventArgs) Handles DatFecha.EditValueChanged

    End Sub
End Class