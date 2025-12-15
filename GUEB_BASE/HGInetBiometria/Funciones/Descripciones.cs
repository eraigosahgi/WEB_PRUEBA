

namespace HGInetBiometria
{
    public class Descripciones
    {
        private string respuesta = "";

        public string Descripcion(int operacion)
        {
            switch (operacion)
            {
                case 0:
                    this.respuesta = "Power on";
                    break;
                case 1:
                    this.respuesta = "Power off";
                    break;
                case 3:
                    this.respuesta = "Alarm";
                    break;
                case 4:
                    this.respuesta = "Enter menu";
                    break;
                case 5:
                    this.respuesta = "Change setting";
                    break;
                case 6:
                    this.respuesta = "Register a fingerprint";
                    break;
                case 7:
                    this.respuesta = "Register a password";
                    break;
                case 8:
                    this.respuesta = "Register an ID card";
                    break;
                case 9:
                    this.respuesta = "Delete a user";
                    break;
                case 10:
                    this.respuesta = "Delete a fingerprint";
                    break;
                case 11:
                    this.respuesta = "Delete a password";
                    break;
                case 12:
                    this.respuesta = "Delete an ID card";
                    break;
                case 13:
                    this.respuesta = "Clear data";
                    break;
                case 14:
                    this.respuesta = "Create an MF card";
                    break;
                case 15:
                    this.respuesta = "Register an MF card";
                    break;
                case 16:
                    this.respuesta = "Register an MF card";
                    break;
                case 17:
                    this.respuesta = "Unregister an MFcard";
                    break;
                case 18:
                    this.respuesta = "Clear MF card data";
                    break;
                case 19:
                    this.respuesta = "Move registration data from the device to the MF card";
                    break;
                case 20:
                    this.respuesta = "Copy data from the MF card to the device";
                    break;
                case 21:
                    this.respuesta = "Setting time";
                    break;
                case 22:
                    this.respuesta = "Restore factory setting";
                    break;
                case 23:
                    this.respuesta = "Delete all attendance records from the device";
                    break;
                case 24:
                    this.respuesta = "Clear administrator privileges";
                    break;
                case 25:
                    this.respuesta = "Modify access control group settings";
                    break;
                case 26:
                    this.respuesta = "Modify access control settings of a user";
                    break;
                case 27:
                    this.respuesta = "Modify access control time slot";
                    break;
                case 28:
                    this.respuesta = "Modify open door combination";
                    break;
                case 29:
                    this.respuesta = "Open door operation";
                    break;
                case 30:
                    this.respuesta = "Enroll a new user";
                    break;
                case 31:
                    this.respuesta = "Change fingerprint attribute";
                    break;
                case 32:
                    this.respuesta = "Threatened alarm";
                    break;
                case 33:
                    this.respuesta = "Verification failure";
                    break;
                case 34:
                    this.respuesta = "Anti-pass back";
                    break;
            }
            return this.respuesta;
        }

        public string DescipcionParametro1(int parametro1)
        {
            switch (parametro1)
            {
                case 20:
                    this.respuesta = "password.";
                    break;
                case 21:
                    this.respuesta = "fingerprint.";
                    break;
                case 22:
                    this.respuesta = "ID card.";
                    break;
                case 23:
                    this.respuesta = "PIN.";
                    break;
                case 24:
                    this.respuesta = "Mifare card.";
                    break;
                case 25:
                    this.respuesta = "iclass card.";
                    break;
                case 53:
                    this.respuesta = "Exit button alarm.";
                    break;
                case 54:
                    this.respuesta = "Door entry alarm.";
                    break;
                case 55:
                    this.respuesta = "Tamper alarm.";
                    break;
                case 58:
                    this.respuesta = "False alarm.";
                    break;
                case (int)ushort.MaxValue:
                    this.respuesta = "Alarm off.";
                    break;
            }
            return this.respuesta;
        }

        public string DescipcionAcceso(int modo)
        {
            switch (modo)
            {
                case 0:
                    this.respuesta = "Entrada";
                    break;
                case 1:
                    this.respuesta = "Salida";
                    break;
                case 2:
                    this.respuesta = "Salida Interna";
                    break;
                case 3:
                    this.respuesta = "Entrada Interna";
                    break;
                case 4:
                    this.respuesta = "Sin Definir";
                    break;
            }
            return this.respuesta;
        }
    }
}
