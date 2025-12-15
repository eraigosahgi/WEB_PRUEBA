Imports FworkHgi

Public Class Ctrl_FrmPLiquidacion
    Private forma As FrmPLiquidacion
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmPLiquidacion)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub



    ''' <summary>
    ''' obtiene los contratos de los empleados que estan a termino fijo 
    ''' </summary>
    ''' <param name="CboEmpleado">empleados</param>
    ''' <returns>contratos</returns>
    ''' <remarks></remarks>
    Public Shared Function ValidarContratos(ByVal CboEmpleado As HgiComboTabla) As DataTable
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL

        Strsql = "SELECT *" & vbCrLf
        Strsql += "FROM TblEmpleadosContratos " & vbCrLf
        Strsql += "Where IntEstado=1 " & vbCrLf
        Strsql += "AND IntTipoContrato=2 " & vbCrLf
        Strsql += "AND DatVenceContrato Is Not NULL " & vbCrLf
        If CboEmpleado.TxtClave.Text <> "*" Then
            Strsql += "WHERE StrEmpleado='" & CboEmpleado.TxtClave.Text & "'" & vbCrLf
        End If


        ValidarContratos = Cmd.SelectSql(Strsql)

    End Function





End Class
