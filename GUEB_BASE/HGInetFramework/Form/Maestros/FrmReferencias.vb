Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmReferencias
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
    Dim SQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

    ''' <summary>
    ''' Variable para validar todos los campos
    ''' </summary>
    ''' <remarks></remarks>
    Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()

        'Activar opciones de barra
        'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
        HgiNavegar1.Iniciar()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Try

                Me.Text = "Maestro de Referencias"
            SQL = "SELECT StrIdReferencia as Codigo" & vbCrLf
            SQL += ",StrDescripcion as Descripcion " & vbCrLf
            SQL += ",StrMarca as Marca" & vbCrLf
            SQL += ",StrLinea as Linea" & vbCrLf
            SQL += ",StrModelo as Modelo" & vbCrLf
            SQL += ",StrSerie as Serie" & vbCrLf
            SQL += ",StrMotor as Motor" & vbCrLf
            SQL += ",StrChasis as Chasis" & vbCrLf
            SQL += ",StrCapacidad as Capacidad" & vbCrLf
            SQL += ",StrMastil as Mastil" & vbCrLf
            SQL += ",IntControl as Control" & vbCrLf
            SQL += ",IntControlActual as CActual" & vbCrLf
            SQL += ",StrTipoCombustible as TComb" & vbCrLf
            SQL += ",DatFecha as Fecha" & vbCrLf
            SQL += ",DatFecha1 as Fecha1" & vbCrLf
            SQL += ",DatFecha2 as Fecha2" & vbCrLf
            SQL += ",DatFecha3 as Fecha3" & vbCrLf
            SQL += ",DatFecha4 as Fecha4" & vbCrLf
            SQL += ",StrProveedor as Tercero" & vbCrLf
            SQL += ",IntValidacion as Validacion" & vbCrLf
            SQL += ",IntMarcado as Marcado" & vbCrLf

            SQL += " FROM TblReferencias" & vbCrLf
            CMD = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
            LECTOR.MoveFirst()

            CMD.ds.Tables("TB1").Columns("Marca").DefaultValue = "0"
            CMD.ds.Tables("TB1").Columns("Linea").DefaultValue = "0"
            CMD.ds.Tables("TB1").Columns("Validacion").DefaultValue = "1"
            'Enlace de datos
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
            TblMarcaRef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Marca", True))
            TblLineaRef.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Linea", True))
            LblTxtModelo.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Modelo", True))
            LblTxtSerie.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Serie", True))
            LblTxtChasis.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Chasis", True))
            LblTxtMotor.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Motor", True))
            LblTxtCapacidad.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Capacidad", True))
            LblTxtControl.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Control", True))
            LblTxtControlActual.Txt.DataBindings.Add(New Binding("Text", LECTOR, "CActual", True))
            LblTxtTComb.Txt.DataBindings.Add(New Binding("Text", LECTOR, "TComb", True))
            LblTxtMastil.Txt.DataBindings.Add(New Binding("Text", LECTOR, "Mastil", True))
            DatFecha.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha", True))
            DatFecha1.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha1", True))
            DatFecha2.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha2", True))
            DatFecha3.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha3", True))
            DatFecha4.DataBindings.Add(New Binding("EditValue", LECTOR, "Fecha4", True))
            TblTercero.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Tercero", True))
            ChkMarcado.DataBindings.Add(New Binding("Checked", LECTOR, "Marcado", True))
            ' Personalizacion
            With CboValidacion
                .DataBindings.Add("EditValue", LECTOR, "Validacion")
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("ValidacionReferenciasCrm")
                .Inicializa1()
            End With


            'Filtro por defecto del buscar
            Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

            'Enlazar grid
            HgiGrid1.DataSource = LECTOR
            HgiNavegar1.frm = Me
            HgiNavegar1.AsignarForma()
            Cl_FuncionesForms.CentrarForma(Me)
            '
            FormatoGrid()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub
    Public Sub Guardar()
        If ChkConcatena.Checked Then
            TxtDescripcion.Text = TblMarcaRef.CboDatos.Text
            TxtDescripcion.Text += "  " & TblLineaRef.CboDatos.Text
            TxtDescripcion.Text += "  " & LblTxtModelo.Txt.Text
        End If
        HgiNavegar1.Guardar()
        
    End Sub
    
    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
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

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class