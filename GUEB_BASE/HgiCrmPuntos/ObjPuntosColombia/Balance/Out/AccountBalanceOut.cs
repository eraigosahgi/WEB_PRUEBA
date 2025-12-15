using HgiCrmPuntos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class AccountBalanceOut
	{
		public string documentNo { get; set; }
		public string documentType { get; set; }
		public string name { get; set; }
		public ContactInfo contactInfo { get; set; }
		public Statuses statuses { get; set; }
		public List<string> segments { get; set; }
		public MainBalance mainBalance { get; set; }
        public List<balances> balances { get; set; }
        public string habeasDataDate { get; set; }
        public bool habeasData { get; set; }
        public PointsStatistics pointsStatistics { get; set; }
        public string hasPassword { get; set; }
        //public bool hasPassword { get; set; }

    }
    //Existe otro objeto Balace, pero esta dentro de la respuesta de acumulacion
    public class MainBalance
    {
        public int pointsAmount { get; set; }
        public string expirationDate { get; set; }
        public int expiringPoints { get; set; }
        public int pointsMoneyRatio { get; set; }
        public int pointsValueInMoney { get; set; }

    }

}



public class PointsStatistics
{
    public int pointsAccumulatedCurrentMonth { get; set; }
    public int pointsAccumulatedPreviousMonth { get; set; }
    public int pointsAdjustedPreviousMonth { get; set; }
    public int pointsAdjustedCurrentMonth { get; set; }
    public int pointsExpiredPreviousMonth { get; set; }
    public int pointsExpiringCurrentMonth { get; set; }
    public int pointsExpiringNextMonth { get; set; }

}

