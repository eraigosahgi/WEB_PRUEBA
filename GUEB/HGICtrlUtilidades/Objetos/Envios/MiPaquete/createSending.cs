using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Objetos.Envios
{
	/*
	 {
    "sender": {
    "name": "HGI",
    "surname": "S.A.S",
    "cellPhone": "3216836060",
    "prefix": "+57",
    "email": "tic@hgi.com.co",
    "pickupAddress": "calle 48 #77c-06",
    "nit": "811021438",
    "nitType": "NIT"
  },
  "receiver": {
    "name": "Ana",
    "surname": "Tamayo",
    "email": "atamayo@hgi.com.co",
    "prefix": "+57",
    "cellPhone": "3216836060",
    "destinationAddress": "calle 102 #76-47",
    "nit": "1152708377",
    "nitType": "CC"
  },
  "productInformation": {
    "quantity": 1,
    "width": 25,
    "large": 30,
    "height": 40,
    "weight": 3,
    "forbiddenProduct": true,
    "productReference": "JEAN A17",
    "declaredValue": 50000
  },
  "locate": {
    "originDaneCode": "05001000",
    "destinyDaneCode": "05001000"
  },
  "channel": "POSTMAN",
  "deliveryCompany": "5ca22d9587981510092322f6",
  "description": "JEANS",
  "comments": "comentarios adicionales",
  "paymentType": 101,
  "valueCollection": 0,
  "requestPickup": false,
  "adminTransactionData": {
    "saleValue": 200000
  }
}*/
	public class createSending
	{
		/// <summary>
		/// Remitente
		/// </summary>
		public sender sender { get; set; }

		/// <summary>
		/// Receptor
		/// </summary>
		public receiver receiver { get; set; }

		/// <summary>
		/// Información de producto
		/// </summary>
		public productInformation productInformation { get; set; }
		public locate locate { get; set; }
		public string channel { get; set; }
		public string deliveryCompany { get; set; }
		public string description { get; set; }
		public string comments { get; set; }
		public decimal paymentType { get; set; }
		public decimal valueCollection { get; set; }
		public bool requestPickup { get; set; }
		public adminTransactionData adminTransactionData { get; set; }
	}

	/// <summary>
	/// Remitente
	/// </summary>
	public class sender
	{
		public string name { get; set; }
		public string surname { get; set; }
		public string cellPhone { get; set; }
		public string prefix { get; set; }
		public string email { get; set; }
		public string pickupAddress { get; set; }
		public string nit { get; set; }
		public string nitType { get; set; }
	}

	/// <summary>
	/// Receptor
	/// </summary>
	public class receiver
	{
		public string name { get; set; }
		public string surname { get; set; }
		public string email { get; set; }
		public string prefix { get; set; }
		public string cellPhone { get; set; }
		public string destinationAddress { get; set; }
		public string nit { get; set; }
		public string nitType { get; set; }
	}

	/// <summary>
	/// Información de producto
	/// </summary>
	public class productInformation
	{
		public decimal quantity { get; set; }
		public decimal width { get; set; }
		public decimal large { get; set; }
		public decimal height { get; set; }
		public decimal weight { get; set; }
		public bool forbiddenProduct { get; set; }

		/// <summary>
		/// Referencia del producto
		/// </summary>
		public string productReference { get; set; }

		/// <summary>
		/// Valor declarado de producto
		/// </summary>
		public decimal declaredValue { get; set; }
	}
	public class locate
	{
		/// <summary>
		/// Código dame origen
		/// </summary>
		public string originDaneCode { get; set; }

		/// <summary>
		/// Código dane destino
		/// </summary>
		public string destinyDaneCode { get; set; }
	}
	public class adminTransactionData
	{
		public decimal saleValue { get; set; }
	}

	public class createSendingResponse
	{
		/*		 {
    "mpCode": 1086244,
    "message": "Envio generado correctamente"
	} */

		/// <summary>
		/// Código de envio
		/// </summary>
		public string mpCode { get; set; }

		/// <summary>
		/// Mensaje respuesta de envío
		/// </summary>
		public string message { get; set; }
	}
}
