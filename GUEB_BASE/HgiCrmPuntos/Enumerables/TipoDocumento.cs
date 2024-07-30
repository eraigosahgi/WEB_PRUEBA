using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.Enumerables
{
    public enum TipoDocumento
    {

        //Se debe validar cual es el equivalente entre Puntos colombia y HGI
        //// 1	Carnet Diplomático
        ////2	Cédula de ciudadanía
        ////3	Cédula de extranjería
        ////4	Pasaporte
        ////5	NIT
        ////6	Tarjeta de identidad
        ////7	Id Extranjero PN No Residente En Colombia
        ////8	Id Extranjero PJ No Residente En Colombia
        ////10	Registro Civil
        ////11	Grupo
        [Description("CD")]
        Carnet_Diplomatico = 1,

        [Description("CC")]
        Cédula_de_ciudadania = 2,

        [Description("CE")]
        Cedula_de_Extranjeria = 3,

        [Description("PA")]
        Pasaporte = 4,

        [Description("NI")]
        NIT = 5,

        [Description("TI")]
        Tarjeta_de_identidad = 6,

        //[Description("Id Extranjero PN No Residente En Colombia")]
        //Id_Extranjero_PN_No_Residente_En_Colombia = 7,

        //[Description("Id Extranjero PJ No Residente En Colombia")]
        //Id_Extranjero_PJ_No_Residente_En_Colombia = 8,

        [Description("RC")]
        Registro_Civil = 10,

        [Description("Grupo")]
        Grupo = 11

        //datos(4) = New Cl_Tabla("TE", "TE - Tarjeta de Extranjería", 0)
        //datos(8) = New Cl_Tabla("DE", "DE - Tipo de Documento Extranjero", 0)
        //datos(9) = New Cl_Tabla("DI", "DI - Uso definido por la DIAN", 0)
        //datos(10) = New Cl_Tabla("PE", "PE - Permiso Especial de Permanencia", 0)        
    }
}
