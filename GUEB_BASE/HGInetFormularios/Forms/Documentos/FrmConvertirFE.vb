Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetControladores
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports HgiCrmPuntos.PuntosColombia
Imports HgiCrmPuntos.Enumerables
Imports ConexionDatosHGInet

Public Class FrmConvertirFE

    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesPos As New CL_FuncionesPOS(Me)
    Public FormPadre As Form
#Region "Variables Básicas"
    'Public StrSql As String
    Dim Usuario As String
    Dim Caja As String
    Dim Turno As Integer
    Public BolCancelar As Boolean
    Public Documento As Double
    Public Transaccion As String
	Public FormOrigen As Integer
	Public CerrarForm As Boolean = False
    'Dim Origen As Byte
#End Region

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="PUsuario">Usuario Actual</param>
    ''' <param name="PCaja">Caja</param>
    ''' <param name="FrmParent">Formulario desde donde se invoca</param>
    ''' <param name="PDocumento">Documento Original(Desde donde fue invocado)</param>
    ''' <param name="PTransaccion">Transaccion Original(Desde donde fue invocado)</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal PUsuario As String, ByVal PCaja As String, ByVal PTurno As Integer, ByVal FrmParent As Form, ByVal PDocumento As Double, ByVal Ptransaccion As String)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Usuario = PUsuario
        Caja = PCaja
        Turno = PTurno
        FormPadre = FrmParent
        Documento = PDocumento
        Transaccion = Ptransaccion
    End Sub

    Private Sub FrmConvertirFE_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Me.Close()

		CrearDocumento()

        
    End Sub

	Public Sub CrearDocumento()

		Dim TransaccionG As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones
        Dim DocumentoG As ConexionDatosHGInet.TblDocumentos = New ConexionDatosHGInet.TblDocumentos
        
		'obtiene la información de la transacción original
        Dim TransaccionDt As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion)
        Dim DocumentoDt As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", Transaccion, CInt(Documento))
        
        'convierte el DataTable al objeto
        TransaccionG = TransaccionDt.DataTableToList(Of TblTransacciones)().FirstOrDefault()
        DocumentoG = DocumentoDt.DataTableToList(Of TblDocumentos)().FirstOrDefault()

		If IsNothing(DocumentoG) Then
            Cl_FuncionesForms.MensajeCritico(String.Format("Documento {0} origen invalido.", Documento))
            CerrarForm = True
            Exit Sub
        End If

		'obtiene la información de la transacción Nueva
		Dim TransaccionN As ConexionDatosHGInet.TblTransacciones = New ConexionDatosHGInet.TblTransacciones
		Dim TransaccionNDt As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", TblTransaccionFE.TxtClave.Text)
		TransaccionN = TransaccionNDt.DataTableToList(Of TblTransacciones)().FirstOrDefault()

		If TransaccionN.IntTipoDocumentoElectronico <> 1 Then
            Cl_FuncionesForms.MensajeCritico(String.Format("Transacción {0} no configurada para facturación electrónica.", TransaccionN.IntIdTransaccion))
			CerrarForm = True
			Exit Sub
        End If

        If TransaccionN.IntActualizaConsecutivo = 0 Then
            Documento = Cl_FuncionesBD.GetDocumentoConsecutivo(TransaccionN.IntIdTransaccion) + 1
        End If
		
		'Se crea el documento y se elimina el original: 0 - Documento, 1 - POS
		If FormOrigen = 1 And TransaccionN.IntPuntoVenta = 1 Then
			Dim FrmDocPos As New FrmDocumentosPos(Caja, Turno, Transaccion)
			FrmDocPos.PTransaccionG = TransaccionG
			FrmDocPos.PDocumentoG = DocumentoG
			FrmDocPos.TblTransaccion.TxtClave.Text = TblTransaccionFE.TxtClave.Text
			FrmDocPos.TxtDocumento.Text = Documento.ToString()
			FrmDocPos.CargarDocumento(True)
			If FrmDocPos.CtrlForma.ProcesoConvertirFE = False
				CerrarForm = True
			End If
				    
		Else
			FormOrigen = 0
			Dim FrmDoc As New FrmDocumentos(TblTransaccionFE.TxtClave.Text, CLng(Documento))
			FrmDoc.TransaccionG = TransaccionG
			FrmDoc.DocumentoG = DocumentoG
			FrmDoc.TblTransaccion.TxtClave.Text = TblTransaccionFE.TxtClave.Text
			FrmDoc.TxtDocumento.Text = Documento.ToString()
			FrmDoc.CargarDocumento(True)
			If FrmDoc.CtrlForma.ProcesoConvertirFE = False
				CerrarForm = True
			End If
				
		End If

	End Sub

    Private Sub HgiBtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnCancelar.Click
		CerrarForm = True
        Me.Close()

    End Sub
    Private Sub Salir()
		CerrarForm = True
        Me.Close()
    End Sub
    Private Sub TblTransaccionFE_Load(sender As Object, e As EventArgs) Handles TblTransaccionFE.Load

    End Sub

    Private Sub TblTransaccionFE_Leave(sender As Object, e As EventArgs) Handles TblTransaccionFE.Leave

        If BolCancelar = True Then
            BolCancelar = False
            Exit Sub
        End If

        If Cl_FuncionesBD.GetTransaccionCampoInteger(TblTransaccionFE.TxtClave.Text, "IntTipoDocumentoElectronico") <> 1 Then
            Cl_FuncionesForms.MensajeCritico("Transacción no configurada para facturación electrónica.")
            TblTransaccionFE.Focus()
        End If
    End Sub

    Private Sub HgiBtnCancelar_MouseEnter(sender As Object, e As EventArgs) Handles HgiBtnCancelar.MouseEnter
        BolCancelar = True
    End Sub

    Private Sub HgiBtnCancelar_MouseLeave(sender As Object, e As EventArgs) Handles HgiBtnCancelar.MouseLeave
        BolCancelar = False
    End Sub
End Class