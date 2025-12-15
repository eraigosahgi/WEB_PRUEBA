Public Class HgiLoockup
    'Inherits DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Inherits DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit

    Sub New()
        MDefecto()
    End Sub

    Public Sub MDefecto()
        

        Me.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F3)
        '     Me.View.OptionsView.ShowAutoFilterRow = True
        '     Me.View.OptionsBehavior.AutoPopulateColumns = True
        'Me.View.OptionsView.ShowColumnHeaders = True
        'Me.ImmediatePopup = True
        'Me.View.OptionsView.ShowHorzLines = True
        'Me.View.OptionsView.ShowVertLines = True
        'Me.View.OptionsView.ShowGroupPanel = False
        'Me.View.OptionsSelection.MultiSelect = False
        'Me.NullText = ""
        '     'Me.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit
        'Me.AutoComplete = True
        '     'Me.AutoHeight = True

        ''No permitir editar
        '     Me.View.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways

        'Me.View.OptionsBehavior.Editable = False
        'Me.View.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False

        ''Panel de filtro
        '     'Me.View.Appearance.FilterPanel.BackColor = Color.White
        '     'Me.View.Appearance.FilterPanel.BackColor2 = Color.LightSteelBlue
        '     'Me.View.Appearance.FilterPanel.Options.UseBackColor = True
        '     'Me.View.Appearance.FilterPanel.BorderColor = Color.LightSteelBlue

        ''Lines de la grid
        '     'Me.View.Appearance.EvenRow.BackColor = System.Drawing.Color.White
        '     'Me.View.Appearance.OddRow.BackColor = System.Drawing.Color.LightSteelBlue
        '     Me.View.Appearance.EvenRow.BackColor = System.Drawing.Color.White
        '     Me.View.Appearance.OddRow.BackColor = System.Drawing.Color.WhiteSmoke
        '     Me.View.Appearance.EvenRow.Options.UseBackColor = True
        '     Me.View.Appearance.OddRow.Options.UseBackColor = True

        ''Panel Group
        '     'Me.View.Appearance.GroupPanel.BackColor = System.Drawing.Color.LightSteelBlue
        '     'Me.View.Appearance.GroupPanel.BackColor2 = System.Drawing.SystemColors.ButtonHighlight
        '     'Me.View.Appearance.GroupPanel.GradientMode = Drawing2D.LinearGradientMode.BackwardDiagonal
        '     'Me.View.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black
        '     'Me.View.Appearance.GroupPanel.Options.UseBackColor = True
        '     'Me.View.Appearance.GroupPanel.Options.UseForeColor = True

        ''Panel del pie
        '     'Me.View.Appearance.FooterPanel.BackColor = System.Drawing.Color.LightSteelBlue
        '     'Me.View.Appearance.FooterPanel.BackColor = System.Drawing.SystemColors.Control
        '     'Me.View.Appearance.FooterPanel.BorderColor = System.Drawing.Color.DarkGray
        '     'Me.View.Appearance.FooterPanel.Options.UseBackColor = True
        '     'Me.View.Appearance.FooterPanel.Options.UseBorderColor = True

        ''Panel de encabezado
        '     'Me.View.Appearance.HeaderPanel.BackColor = System.Drawing.Color.LightSteelBlue
        '     'Me.View.Appearance.HeaderPanel.BackColor2 = System.Drawing.Color.White
        '     'Me.View.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.LightSteelBlue
        '     'Me.View.Appearance.HeaderPanel.BorderColor = Me.View.Appearance.HeaderPanel.BackColor
        '     'Me.View.Appearance.HeaderPanel.Options.UseBackColor = True
        '     'Me.View.Appearance.HeaderPanel.Options.UseBorderColor = True
        '     Me.View.OptionsView.EnableAppearanceEvenRow = True
        '     Me.View.OptionsView.EnableAppearanceOddRow = True

        '     'Fila de filtros

        '     Me.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Default

        '     '    Me.PopupFormSize = New System.Drawing.Size(600, 400)
        '     Me.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F7)



        '     'Me.CloseUpKey = System.Windows.Forms.Keys.F5
        '     '  Me.View.BestFitColumns()

    End Sub
End Class
