using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{

    #region TipoContrato
    public enum TipoContratoEmpleado
    {
        [Description("Indefinido")]
        Indefinido = 1,

        [Description("Fijo")]
        Fijo = 2,

        [Description("Terminación de Obra")]
        Terminacion = 3,

        [Description("Convenio ejecución sindical")]
        Convenio = 4,

    }
    #endregion

    #region TipoCotizante
    public enum TipoCotizanteEmpleado
    {
        [Description("Dependiente")]
        Depediente = 01,

        [Description("Empleada Doméstica")]
        Empleada = 02,

        [Description("Independiente")]
        Independiente = 03,

        [Description("Madre Comunitaria")]
        MadreComunitaria = 04,

        [Description("Aprendices del Sena en étapa lectiva")]
        AprendicesEtapaLectiva = 12,

        [Description("Desempleado con subsidio de caja de compensación")]
        Desempleado = 15,

        [Description("Independiente agremiado o asociado")]
        IndependienteAgremiado = 16,

        [Description("Afiliado con requisitos cumplidos para pensión")]
        AfiliadoPension = 17,

        [Description("Funcionarios públicos sin tome máximo en el IBC")]
        FuncionariosIBC = 18,

        [Description("Aprendices del Sena en étapa productiva")]
        AprendicesEtapaPractica = 19,

        [Description("Estudiantes (Régimen especial-Ley 789/2002)")]
        EstudiantesEspecialLey = 20,

        [Description("Estudiantes de prosgrado en salud.")]
        EstudiantesProsgradoSalud = 21,

        [Description("Profesor")]
        Profesor = 22,

        [Description("Estudiante decreto 055/2015")]
        EstudianteDecreto = 23,

        [Description("Dependiente entidades o universidades públicas con régimen")]
        DepedienteEntidadesUniversidadesPublicas = 30,

        [Description("Cooperados o precooperativas de trabajo asociado")]
        CooperadosPrecooperativas = 31,

        [Description("Cotizante miembro de la carrera diplomática")]    
        CotizanteDiplomatica = 32,

        [Description("Beneficiario del fondo de solidaridad pensional")]
        BeneficiarioSolidaridadPensional = 33,

        [Description("Concejal amparado por póliza de salud")]
        Concejal = 34,

        [Description("Beneficiario UPC adicional")]
        BeneficiarioUPC = 40,

        [Description("Cotizante independiente sin ingresos con pago por un tercero")]
        CotizanteIndependiente = 41,

        [Description("Cotizante pago solo salud")]
        CotizantePagoSalud = 42,

        [Description("Cotizante independiente no obligado a cotizar a pensiones con pago por tercero")]
        CotizanteIndependienteNoObligado = 43,

        [Description("Cotizante dependiente del empleado de emergencia mayor a un mes")]
        CotizanteDependienteMayorMes = 44,

        [Description("Cotizante dependiente del empleado de emergencia menor a un mes")]
        CotizanteDependienteMenorMes = 45,

        [Description("Trabajador dependiente de entidad beneficiaria del SGP")]
        TrabajadorDependiente = 47,

        [Description("Trabajador de tiempo Decreto 2616 de 2013 afiliado al régimen subsidiado en salud")]
        TrabajadorDecreto = 51,

        [Description("Beneficiario del mecanismo de protección al cesante")]
        BeneficiarioProtección = 52,

        [Description("Afiliado participe")]
        AfiliadoParticipe = 53,

        [Description("Prepensionado de entidad en liquidación")]
        Prepensionado = 54,

        [Description("Afiliado participe dependiente")]
        AfiliadoParticipeDependiente = 55,


    }
    #endregion

}
