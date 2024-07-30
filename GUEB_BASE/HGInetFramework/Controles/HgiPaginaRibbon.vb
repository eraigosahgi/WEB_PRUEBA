Public Class HgiPaginaRibbon
    Inherits DevExpress.XtraBars.Ribbon.RibbonPage
    Private imagen As Image
    Property Imagen2() As Image
        Get
            Return imagen
        End Get
        Set(ByVal value As Image)
            imagen = value
        End Set
    End Property
End Class
