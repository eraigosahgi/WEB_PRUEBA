Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmPlanContable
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
    Dim StrSql As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource

#End Region
    Dim Origen As Byte
    Dim ModoPlan As Byte
    Public Sub New(ByVal POrigen As Byte)
        Origen = POrigen
        InitializeComponent()


    End Sub
#Region "Eventos Básicos que se deben implementar"

    Private Sub FrmPlanContable_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Leave
        Call Cl_FuncionesBD.ActualizaNivelCuentas(Me, "0")

    End Sub

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        

        HgiText1.P_Tabla = Cl_VariablesGlobales.PlanContable
        TblCuentaEquivalente.titulo = Cl_VariablesGlobales.TitCuentaAux
        TblCuentaEquivalente.Tabla = Cl_VariablesGlobales.PlanContableAux

        Select Case Origen
            Case 0
                ModoPlan = Cl_VariablesGlobales.ModoActual

                HgiText1.P_Tabla = "TblPlanContablePCGA"
                TblCuentaEquivalente.titulo = "CtaNIIF"
                TblCuentaEquivalente.Tabla = "TblPlanContableNIIF"
            Case 1
                ModoPlan = 1

                HgiText1.P_Tabla = "TblPlanContableNIIF"
                TblCuentaEquivalente.titulo = "CtaPCGA"
                TblCuentaEquivalente.Tabla = "TblPlanContablePCGA"

            Case Else
                ModoPlan = 0

        End Select
        ModoPlan = Origen

        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Try

            
            Me.Text = "Plan de Cuentas "
            If ModoPlan = 1 Then
                Me.Text += "NIIF"
            Else
                Me.Text += "PCGA"

            End If

            StrSql = "SELECT StrIdCuenta as Codigo" & vbCrLf
            StrSql += ",StrDescripcion as Descripcion " & vbCrLf
            StrSql += ",IntSucursal as Sucursal" & vbCrLf
            StrSql += ",IntCCosto as CCosto" & vbCrLf
            StrSql += ",IntSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",IntTercero as Tercero" & vbCrLf
            StrSql += ",IntSaldoTercero as SaldoTercero" & vbCrLf
            StrSql += ",IntTercero2 as Tercero2" & vbCrLf
            StrSql += ",IntSaldoTercero2 as SaldoTercero2" & vbCrLf
            StrSql += ",IntReferencia as DocRef" & vbCrLf
            StrSql += ",IntSaldoRef as SaldoDocRef" & vbCrLf
            'StrSql += ",IntReferencia2 as DocRef2" & vbCrLf
            'StrSql += ",IntSaldoRef2 as SaldoDocRef2" & vbCrLf
            StrSql += ",IntActivoFijo as Activo" & vbCrLf
            StrSql += ",IntBase as Base" & vbCrLf
            StrSql += ",IntPorcentaje as Porcentaje" & vbCrLf
            StrSql += ",IntBase2 as Base2" & vbCrLf
            StrSql += ",IntEstado as Estado" & vbCrLf
            StrSql += ",StrCuentaEQ as CuentaEQ" & vbCrLf
            StrSql += ",IntEmpresa as Empresa" & vbCrLf
            If ModoPlan = 1 Then
                StrSql += "FROM TblPlanContableNIIF" & vbCrLf

            Else
                StrSql += "FROM TblPlanContablePCGA" & vbCrLf

            End If


            StrSql += "Where StrIdCuenta <> '0'" & vbCrLf
            StrSql += "And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "Order by  StrIdCuenta" & vbCrLf
            CMD = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            CMD.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            CMD.ds.Tables(0).Columns("Tercero").DefaultValue = 0
            'CMD.ds.Tables(0).Columns("Estado").DefaultValue = 1
            CMD.ds.Tables("TB1").Columns("Sucursal").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("CCosto").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Tercero").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("SaldoTercero").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Tercero2").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("SaldoTercero2").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("DocRef").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("SaldoDocRef").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Activo").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Base").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Porcentaje").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Base2").DefaultValue = 0
            CMD.ds.Tables("TB1").Columns("Estado").DefaultValue = 1
            CMD.ds.Tables("TB1").Columns("CuentaEQ").DefaultValue = "0"

            'Enlace de datos
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
            ChkSucursal.DataBindings.Add(New Binding("Checked", LECTOR, "Sucursal", True))
            ChkCCosto.DataBindings.Add(New Binding("Checked", LECTOR, "CCosto", True))
            ChkSubCCosto.DataBindings.Add(New Binding("Checked", LECTOR, "SubCCosto", True))
            ChkTercero.DataBindings.Add(New Binding("Checked", LECTOR, "Tercero", True))
            ChkSaldoTercero.DataBindings.Add(New Binding("Checked", LECTOR, "SaldoTercero", True))
            ChkTercero2.DataBindings.Add(New Binding("Checked", LECTOR, "Tercero2", True))
            ChkSaldoTercero2.DataBindings.Add(New Binding("Checked", LECTOR, "SaldoTercero2", True))
            ChkDocRef1.DataBindings.Add(New Binding("Checked", LECTOR, "DocRef", True))
            ChkSaldoDocRef1.DataBindings.Add(New Binding("Checked", LECTOR, "SaldoDocRef", True))
            'ChkDocRef2.DataBindings.Add(New Binding("Checked", LECTOR, "DocRef2", True))
            'ChkSaldoDocRef2.DataBindings.Add(New Binding("Checked", LECTOR, "SaldoDocRef2", True))
            ChkActivo.DataBindings.Add(New Binding("Checked", LECTOR, "Activo", True))
            ChkBase.DataBindings.Add(New Binding("Checked", LECTOR, "Base", True))
            TxtPorcentaje.DataBindings.Add(New Binding("EditValue", LECTOR, "Porcentaje", True))
            ChkBase2.DataBindings.Add(New Binding("Checked", LECTOR, "Base2", True))
            ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
            TblCuentaEquivalente.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaEQ", True))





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

    Dim a As System.EventArgs
#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        If Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos) Then
            ValidarCuentaPadre(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
        End If

        CambiaBase(ChkBase, a)
        CambiaTercero(ChkTercero, a)
        CambiaTercero2(ChkTercero2, a)
        CambiaDocRef(ChkDocRef1, a)
        'CambiaDocRef2(ChkDocRef2, a)

    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region


    Private Sub CambiaBase(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkBase.CheckedChanged

        TxtPorcentaje.Enabled = ChkBase.Checked
        LblBase.Enabled = ChkBase.Checked
        If ChkBase.Checked = False Then
            If CByte(TxtPorcentaje.EditValue) > 0 Then
                TxtPorcentaje.EditValue = 0
                'TxtPorcentaje1.Text = 0
            End If
        End If
    End Sub

    Private Sub CambiaTercero(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkTercero.CheckedChanged
        ChkSaldoTercero.Enabled = ChkTercero.Checked
        If ChkTercero.Checked = False Then
            ChkSaldoTercero.Checked = False

        End If
    End Sub
    Private Sub CambiaTercero2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkTercero2.CheckedChanged
        ChkSaldoTercero2.Enabled = ChkTercero2.Checked
        If ChkTercero2.Checked = False Then
            ChkSaldoTercero2.Checked = False

        End If
    End Sub
    Private Sub CambiaDocRef(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkDocRef1.CheckedChanged
        ChkSaldoDocRef1.Enabled = ChkDocRef1.Checked
        If ChkDocRef1.Checked = False Then
            ChkSaldoDocRef1.Checked = False

        End If
    End Sub
    


    Public Sub Guardar()
        ' Call Cl_FuncionesBD.ActualizaNivelCuentas("0")
        Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)
        If Cl_VariablesGlobales.ValidaCampos Then
            HgiNavegar1.Guardar()

        Else
            ' Cl_FuncionesForms.MensajeCritico( "Hay Campos que no cumplen los criterios")
        End If
    End Sub

    

    

    Public Sub ValidarCuentaPadre(ByRef control As BaseEdit, ByVal Posicion As Byte, ByRef DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, ByRef hginavegar1 As HgiNavegar, ByVal cmd As Cl_EjecutarSQL, ByRef BolValidar As Boolean)
        Dim CuentaPadre As String = ""
        BolValidar = True

        DxErrorProvider1.SetError(control, "")
        DxErrorProvider1.SetIconAlignment(control, ErrorIconAlignment.BottomRight)

        If Len(control.Text) = 1 Then
            Exit Sub

        End If
        If Len(control.Text) = 2 Then
            CuentaPadre = Microsoft.VisualBasic.Left(control.Text, Len(control.Text) - 1)
        End If

        If Len(control.Text) >= 3 Then
            CuentaPadre = Microsoft.VisualBasic.Left(control.Text, Len(control.Text) - 2)

        End If

        'StrSql = "select strdescripcion  from tblPlanContable where StrIdCuenta = '" & CuentaPadre & "'"
        If Cl_FuncionesBD.GetPlanContableCampoString(CuentaPadre, "StrIdCuenta", ModoPlan) <> CuentaPadre Then
            DxErrorProvider1.SetError(control, "Cuenta de nivel anterior no valida", ErrorType.Critical)
            control.Focus()
            BolValidar = False
            Exit Sub
        End If


        'If hginavegar1.Operacion = HgiNavegar.Accion.Editar Or hginavegar1.Operacion = HgiNavegar.Accion.Nuevo Then
        '    Dim busq As Integer
        '    busq = hginavegar1.Lector.Find(cmd.datos(Posicion).nombre, CuentaPadre)
        '    If busq = -1 Then
        '        DxErrorProvider1.SetError(control, "Cuenta de nivel Anterior no existe", ErrorType.Critical)
        '        control.Focus()
        '        BolValidar = False
        '    End If
        'End If

    End Sub



    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class