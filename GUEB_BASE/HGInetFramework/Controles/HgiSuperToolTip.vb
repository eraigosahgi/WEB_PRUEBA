Public Class HgiSuperToolTip
    Inherits DevExpress.Utils.SuperToolTip
    Public Titulo As DevExpress.Utils.ToolTipTitleItem
    Public Detalle As DevExpress.Utils.ToolTipItem

    Public Sub New()
        Titulo = New DevExpress.Utils.ToolTipTitleItem
        Detalle = New DevExpress.Utils.ToolTipItem


        'Titulo
        Titulo.Appearance.Image = Global.FworkHgi.My.Resources.Resources.information_32
        Titulo.Appearance.Options.UseImage = True
        'ToolTipTitulo.Text = "HgiNet"

        Detalle.LeftIndent = 6



        'Me.Appearance.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Appearance.BackColor = Color.White
        Me.Appearance.BorderColor = Color.Black
        Me.Appearance.Options.UseBackColor = True
        Me.Items.Add(Titulo)
        Me.Items.Add(Detalle)


    End Sub
End Class
