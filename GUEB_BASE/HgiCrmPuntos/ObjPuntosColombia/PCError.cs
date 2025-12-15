using HgiCrmPuntos.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
    public class PCError
    {
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }

    public class PCErrorResult
    {
        public string resultCode { get; set; }
        public string resultMsg { get; set; }
    }

    public class PCErrorEnviaCodigo
    {
        public string resultCode { get; set; }
        public string resultMsg { get; set; }
    }

    //public class PCErrorRedemption
    //{
    //    public ErrorRedemptionPC errorCode { get; set; }
    //    public string errorMsg { get; set; }
    //}

    //public class PCErrorAcumular
    //{
    //    public ErrorAccountBalancePC errorCode { get; set; }
    //    public string errorMsg { get; set; }
    //}


    //public class PCErrorBalance
    //{
    //    public ErrorAccountBalancePC errorCode { get; set; }
    //    public string errorMsg { get; set; }
    //}
}
