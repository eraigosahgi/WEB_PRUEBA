using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.Enumerables
{
    public enum ResultCodePC
    {
        [Description("COMMON_SYSTEM_ERROR")]
        COMMON_SYSTEM_ERROR = 0,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_BAD_GATEWAY = 1,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_INVALID_REQUEST = 2,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_FIELD_MANDATORY = 3,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_FIELD_INVALID_VALUE = 4,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_FIELD_FORBIDDEN = 5,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_FIELD_LANG_VALUE_MANDATORY = 6,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        INVALID_DATA_BODY = 7,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_METHOD_NOT_ALLOWED = 8,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_BUSINESS_ERROR = 9,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_PARTNER_NOT_FOUND = 10,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        COMMON_COMMERCIAL_NOT_FOUND = 11,

        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_AMBIGUOUS_DOCUMENT_NO = 12,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_CUSTOMER_NOT_FOUND = 13,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_LOCATION_NOT_FOUND = 14,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_LOCATION_NOT_OF_PARTNER = 15,
        [Description("Aún no estás registrado, te invitamos a visitar www.puntoscolombia.com y registrarte.")]
        POS_IDENTIFIER_NOT_FOUND_OR_CLOSED = 16,
        

    }



    public enum ErrorRedemptionPC
    {
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_AMBIGUOUS_DOCUMENT_NO = 0,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_CUSTOMER_NOT_FOUND = 1,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_DUPLICATE_TRANSACTION = 2,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_LOCATION_NOT_FOUND = 3,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_LOCATION_NOT_OF_PARTNER = 4,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_PRICE_PLAN_NOT_FOUND = 5,
        [Description("El Código ingresado no es correcto, Por favor, inténtelo de nuevo.")]
        PROCESSA_USER_OR_PASSWORD_INVALID = 5,
    }
    
    public enum ErrorAccountBalancePC
    {
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_AMBIGUOUS_DOCUMENT_NO = 0,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro.")]
        POS_CUSTOMER_NOT_FOUND = 1,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_LOCATION_NOT_FOUND = 2,
        [Description("No podemos procesar la solicitud en este momento. Por favor, inténtelo de nuevo en unos instantes.")]
        POS_LOCATION_NOT_OF_PARTNER = 3,
        [Description("Verifique que la identificación de la empresa realmente este registrada en Puntos Colombia")]
        COMMON_PARTNER_NOT_FOUND = 4,
        [Description("Te invitamos a visitar www.puntoscolombia.com.co y finalizar exitosamente el registro")]
        POS_IDENTIFIER_WRONG_STATUS = 5,
        
    }

    public enum ErrorCancelPC
    {
        [Description("El identificador de la transacción ya existe.")]
        POS_DUPLICATE_TRANSACTION = 0,
        [Description("El código de la tienda no pertenece al aliado.")]
        POS_LOCATION_NOT_OF_PARTNER = 1,
        [Description("El identificador de la transacción original no existe.")]
        POS_TRANSACTION_NOT_FOUND = 2,
        [Description("La transacción no puede ser cancelada.")]
        POS_WRONG_TRANSACTION_TYPE = 3,
    }

}
