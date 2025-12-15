using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class balances
	{
		public string pointsTypeCode { get; set; }
		public string pointsTypeName { get; set; }
		public long pointsAmount { get; set; }		
		public long pointsEarned { get; set; }
		public int bonusPointsEarned { get; set; }
		public long pointsBurned { get; set; }       
        public string expirationDate { get; set; }
        public int expiringPoints { get; set; }
        public int pointsMoneyRatio { get; set; }
        public int pointsValueInMoney { get; set; }


    }
}




