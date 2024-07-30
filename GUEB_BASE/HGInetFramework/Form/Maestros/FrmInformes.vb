Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmInformes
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

#End Region

#Region "Eventos Básicos que se deben implementar"

    Private Sub FrmPlanContable_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Leave
        'Call ActualizaNivelCuentas("0")

    End Sub

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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


            Me.Text = "Informes"
            SQL = "SELECT IntEmpresa as Empresa" & vbCrLf
            SQL += ",IntIdInforme as Codigo" & vbCrLf
            SQL += ",StrDescripcion as Descripcion " & vbCrLf
            'SQL += ",StrLineaPor as LineaPor " & vbCrLf
            SQL += ",IntDigitos as Digitos " & vbCrLf
            SQL += ",StrFormato as Formato " & vbCrLf
            SQL += ",StrLineaPor as LineaAV " & vbCrLf


            SQL += "FROM TblInformes" & vbCrLf
            SQL += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            CMD = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
            LECTOR.MoveFirst()

            CMD.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

            'Enlace de datos
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
            SpnDigitos.DataBindings.Add(New Binding("Text", LECTOR, "Digitos", True))
            TxtFormato.DataBindings.Add(New Binding("Text", LECTOR, "Formato", True))
            TxtLineaAV.DataBindings.Add(New Binding("Text", LECTOR, "LineaAV", True))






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
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 2, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)

    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region


    Private Sub ChkSucursal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub



    Private Sub HgiLabel3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub





    Public Function XActualizaNivelCuentas1(ByVal Pstrcuenta As String) As Boolean
        Dim Strsql As String
        Dim LonCuenta As Integer
        XActualizaNivelCuentas1 = True
        Strsql = " UPDATE TblPlanContable SET TblPlanContable.IntNivel = 1"
        Strsql = Strsql & " WHERE Len(tblplancontable.StridCuenta) = 1"
        Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        Strsql = " UPDATE TblPlanContable SET TblPlanContable.IntNivel = 2"
        Strsql = Strsql & " WHERE Len(tblplancontable.StridCuenta) = 2"
        Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        Strsql = " UPDATE TblPlanContable SET TblPlanContable.IntNivel = 3"
        Strsql = Strsql & " WHERE Len(tblplancontable.StridCuenta)=4"
        Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        Strsql = " UPDATE TblPlanContable SET TblPlanContable.IntNivel = 4"
        Strsql = Strsql & " WHERE Len(tblplancontable.StridCuenta)>4"
        Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)


        Dim PrstrCuenta As String

        Strsql = "SELECT Stridcuenta As Cuenta from tblplancontable"
        Strsql = Strsql & " Where StridCuenta <> '0' "
        Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Pstrcuenta <> "0" Then
            Strsql = Strsql & " And stridcuenta = '" & Pstrcuenta & "'"
        End If


        Strsql = Strsql & " order by stridcuenta"
        Dim a As String





        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1

            PrstrCuenta = CStr(Lector.Rows(J)("Cuenta"))
            If InStr(1, PrstrCuenta, " ") > 0 Then
                a = "Cuenta: " & PrstrCuenta & " Posee caracteres en blanco"
                Cl_FuncionesForms.MensajeCritico( a)
            End If
            LonCuenta = Len(PrstrCuenta)
            If NumeroPar(LonCuenta) = False And LonCuenta > 1 Then
                a = "Cuenta: " & PrstrCuenta & " No puede ser de  " & LonCuenta & " Digitos"
                Cl_FuncionesForms.MensajeCritico( a)
            End If
            If IsNumeric(PrstrCuenta) = False Then
                a = "Cuenta: " & PrstrCuenta & " Posee Caracteres no numericos"
                Cl_FuncionesForms.MensajeCritico( a)
            End If
            ActualizaNivelCuenta(PrstrCuenta)
        Next J
    End Function

    Public Sub ActualizaNivelCuenta(ByVal Pstrcuenta As String)
        Dim Strsql As String
        If ValidaCuentaDetalle(Pstrcuenta) = False Then
            Strsql = "update tblplancontable set intnivel = 9"
            Strsql = Strsql & " where StrIdcuenta = '" & Pstrcuenta & "'"
            Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        End If
    End Sub

    Public Function ValidaCuentaDetalle(ByVal Pstrcuenta As String) As Boolean
        Dim Strsql As String
        Pstrcuenta = Trim(Pstrcuenta)

        ValidaCuentaDetalle = False
        Strsql = "select strdescripcion  from tblPlanContable "
        Strsql = Strsql & " where StrIdCuenta > '" & Pstrcuenta & "0'"
        Strsql = Strsql & " and StrIdCuenta <= '" & Pstrcuenta & "Z'"
        Strsql += " And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf



        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            ValidaCuentaDetalle = True


        Next J


    End Function
    Public Function NumeroPar(ByVal PintNumero As Long) As Boolean
        Dim res As Integer
        NumeroPar = False
        res = CInt(PintNumero Mod 2)
        If res = 0 Then
            NumeroPar = True
        Else
            NumeroPar = False
        End If



    End Function



    Private Sub LblBase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LblBase.Click

    End Sub
End Class