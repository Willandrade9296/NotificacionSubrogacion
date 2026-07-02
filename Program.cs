using NotificacionSubrogacion.Nomina;
using NotificacionSubrogacion.Reporte;
using NotificacionSubrogacion.Seguridad;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace NotificacionSubrogacion
{
    internal class Program
    {
        //OLD:
        //static string nombreCadenaConexion = "CONSOL";
        //NEW:
        static string nombreCadenaConexion = ConfigurationManager.AppSettings["NombreConexion"];
        static string dirDatalife = ConfigurationManager.AppSettings["RutaSistema"];

        String para = "";
        int puerto = 0;
        string servidor = "";
        string usuario = "";
        string password = "";
        String Message = "";
        string rrhh = "";
        string sistemas = "";
        static ServicioMantenimientoSeguridad seguridad = new ServicioMantenimientoSeguridad();
        static ServicioNominaMantenimiento nomina = new ServicioNominaMantenimiento();
        static ServicioNominaReporte serviciorep = new ServicioNominaReporte();


        public static class Global
        {
            public static string codigoCompania;
        }


        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("-------- INICIO -------");

                ServicioMantenimientoSeguridad seguridad = new ServicioMantenimientoSeguridad();
                ServicioNominaMantenimiento nomina = new ServicioNominaMantenimiento();
                Program ejemplo = new Program();


                DataSet dtsEmail = nomina.deleteErrorEmail(nombreCadenaConexion);

                string[] Strdatosf = { "*", "Inicio Notificaciones", "Inicio Notif." };
                DataSet dtsErrorf = nomina.IngresarErrorEmail(Strdatosf, nombreCadenaConexion);

                #region Envio Notificacion Subrogacion
                //**********************INICIO NOTIFICACION: SUBROGACION************************
                string enviarNotifSubrog = "N";
                string detalleCorreo = "*";
                int desdeQueDiaEnviar = 0;
                int CantidadEnviar = 0;

                DataSet dtsConfigEnt = seguridad.TraerConfiguracionPorCodigo("PAREMAISRG", nombreCadenaConexion);

                if (dtsConfigEnt.Tables[0].Rows.Count > 0)
                {
                    CantidadEnviar = Convert.ToInt32(dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR1"]);
                    desdeQueDiaEnviar = Convert.ToInt32(dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR2"]);
                    enviarNotifSubrog = dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString();
                    detalleCorreo = dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR4"].ToString();
                   
                }
                else
                {
                    string[] StrdatosV1 = { "*", "NO EXISTE CONFIGURACION", "CODIGO: PAREMAISRG" };
                    DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);
                }

                //ENVIAR NOTIFICACION:
                if (enviarNotifSubrog.Equals("S"))
                {
                    string[] Strdatos3 = { "*", "Inicio Accion SUBROGACION", "Email de SUBROGACION" };
                    DataSet dtsError3 = nomina.IngresarErrorEmail(Strdatos3, nombreCadenaConexion);

                    ejemplo.LeerAccion(detalleCorreo, desdeQueDiaEnviar, CantidadEnviar,"SRG");

                    string[] Strdatos4 = { "*", "Fin Accion SUBROGACION", "Email de SUBROGACION" };
                    DataSet dtsError4 = nomina.IngresarErrorEmail(Strdatos4, nombreCadenaConexion);
                }
                else
                {
                    string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "EL INDICADOR ESTA APAGADO: " + enviarNotifSubrog };
                    DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);
                }
                //**********************FIN NOTIFICACION : SUBROGACION************************
                #endregion Envio Notificacion Subrogacion


                Console.WriteLine("-------- FIN -------");
            }
            catch (Exception ex)
            {
                Console.WriteLine("-------- Catch -------");

                string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: " + ex };
                DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
            }
        }

      

        
        public void LeerAccion(string detalleCorreo, int desdeQueDiaEnviar, int cantidadEnviar, string tipo)
        {
            try
            {
                ServicioMantenimientoSeguridad seguridad = new ServicioMantenimientoSeguridad();
                DataSet dtsCompanias = seguridad.TraerTodoCompania(nombreCadenaConexion);

                if (dtsCompanias.Tables[0].Rows.Count > 0)
                {
                    string compania = "";
                    string nombreCompania = "";

                    #region Configuración de imagenes encabezado y pie

                    string[] imgs = { "1","EMAFO"};

                    string encabezado = "";
                    string pie = "";
                    DataSet dtImagenes = seguridad.TraerTodoAS_DATOS1(imgs, nombreCadenaConexion);


                    if (dtImagenes.Tables[0].Rows.Count > 0)
                    {
                        string[] encabezados = dtImagenes.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString().Split('/');
                        encabezado = encabezados[encabezados.Length-1];

                        string[] pies = dtImagenes.Tables[0].Rows[0]["AS_DT_VALOR3"].ToString().Split('/');
                        pie = pies[pies.Length - 1];
                    }
                    else
                    {
                        encabezado = "encabezado.jpg";
                        pie = "logo.jpg";
                    }

                    #endregion Configuración de imagenes encabezado y pie

                    foreach (DataRow row in dtsCompanias.Tables[0].Rows)
                        {
                            compania = row["AS_CO_CODIGO"].ToString();
                            nombreCompania = row["AS_CO_NOMBRE"].ToString();
                            Global.codigoCompania = compania;

                            Console.WriteLine("-------- LEYENDO COMPANIA -------COD. COMPANIA: " + compania);

                            string[] Strdatos = { compania, "", "Leyendo Cia " + compania };
                            DataSet dtsError = nomina.IngresarErrorEmail(Strdatos, nombreCadenaConexion);

                            string NomVisTab = "VINOTSRGCONT";

                            string SqlQueryDatos = $"SELECT * FROM {NomVisTab} WHERE CODCIA = '{compania}'";


                            DataSet dtsConsulta1 = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatos, NomVisTab, nombreCadenaConexion);

                            string Message = "";
                            int contador = 0;

                            if (dtsConsulta1.Tables[0].Rows.Count > 0)
                            {
                                string[] StrdatosV1 = { "*", "*", "ARMANDO CORREO PARA EL ENVIO" };
                                DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);

                                Message = Message + "<table>";
                                Message = Message + "<tr><td width=200px height=70px><img  src=" + "cid:"+ encabezado +  " alt=" + "encabezado" + "> </td></tr></table>";
                                Message = Message + "<table ><tr><td colspan = 9></td></tr>";
                                Message = Message + "<tr><td colspan = 4></td></tr>";
                                Message = Message + "<tr><td colspan = 4> " + detalleCorreo + " </td></tr>";
                                Message = Message + "<tr><td colspan = 4></td></tr>";
                                Message = Message + "<tr><td colspan = 4> Compania: " + nombreCompania + " </td></tr>";
                                Message = Message + "<tr width=\"100%\" style=\"font-weight: bold;\">";
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">CÉDULA</td>";
                                Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">COLABORADOR</td>";
                                Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">ACCIÓN</td>";
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">FECHA INI</td>";
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">FECHA FIN</td>";
                                
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">CIA. ORIGEN</td>";
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">CIA. DESTINO</td>";
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">NOTA</td>";
                                Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">OBSERVACIÓN</td>";


                                string reportado = "*";
                            for (int fila = 0; fila < dtsConsulta1.Tables[0].Rows.Count; fila++)
                            {
                                reportado = dtsConsulta1.Tables[0].Rows[fila]["TIPPER"].ToString();

                                if (reportado.Equals("*")) {
                                    string cedciu = dtsConsulta1.Tables[0].Rows[fila]["CEDCIU"].ToString();
                                    string codtra = dtsConsulta1.Tables[0].Rows[fila]["CODTRA"].ToString();
                                    string nomTra = dtsConsulta1.Tables[0].Rows[fila]["NOMTRA"].ToString();
                                    string accion = dtsConsulta1.Tables[0].Rows[fila]["NOLNOV"].ToString();
                                    string fechaAccion1 = dtsConsulta1.Tables[0].Rows[fila]["FECINV"].ToString();
                                    string fechaAccion2 = dtsConsulta1.Tables[0].Rows[fila]["FECFIV"].ToString();
                                    // string fechaRegistro = dtsConsulta1.Tables[0].Rows[fila]["FECREG"].ToString();
                                    string anterior = dtsConsulta1.Tables[0].Rows[fila]["ANTERIOR"].ToString();
                                    string actual = dtsConsulta1.Tables[0].Rows[fila]["ACTUAL"].ToString();

                                    string Nota = dtsConsulta1.Tables[0].Rows[fila]["NOTNOV"].ToString();
                                    string Observ = dtsConsulta1.Tables[0].Rows[fila]["OBSERV"].ToString();



                                    string condicion = codtra + "'  AND FECINV = '" + DateTime.Parse(fechaAccion1).ToString("yyyy/MM/dd") + "' and codnov = '" + tipo + "' AND INDICNOV = 'A";
                                    string[] StrReportada = { "NOTRANVD", "TIPPER", "V2", condicion, "SI", "CODTRA", "ADMIN", compania };

                                    DataSet dtsReportada = nomina.actualizarCampoTabla(StrReportada, nombreCadenaConexion);


                                  

                                    //LOG:
                                    string[] Strdatos1 = { codtra, nomTra, "Leyendo Empleado" };
                                    DataSet dtsError1 = nomina.IngresarErrorEmail(Strdatos1, nombreCadenaConexion);

                                    //ARMADO DE CORREO:
                                    Message = Message + "<tr><td style=\"border: 1px solid black; padding: 8px;\">" + cedciu + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + nomTra + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + accion + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + fechaAccion1 + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + fechaAccion2 + "</td>";

                                    //  Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + fechaRegistro + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + anterior + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + actual + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + Nota + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + Observ + "</td>";


                                    contador = contador + 1;

                                }

                                
                            }

                            //FUERA DEL FOR PARA ENVIAR EN CONJUNTO:
                            if (contador > 0)
                            {
                                Message = Message + "</table>";
                                Message = Message + "<br><br>";
                                Message = Message + "<table>";
                                Message = Message + "<tr><td width=100px height=70px><img  src=" + "cid:" + pie + "  alt=" + "logo" + "> </td></tr></table>";

                                string emailrrhh = "*";
                                string emailCopia = "*";

                                DataSet dtsEmail = nomina.traerConfigEmailParam("EMAIL", "RHSRG", nombreCadenaConexion);

                                if (dtsEmail.Tables[0].Rows.Count > 0)
                                {
                                    //PARA CUANDO SOLO ESTA CONFIGURADO PARA SOLA COMPANIA:
                                    if (dtsEmail.Tables[0].Rows.Count == 1)
                                    {
                                        emailrrhh = dtsEmail.Tables[0].Rows[0]["AS_DT_VALOR3"].ToString();
                                        emailCopia = dtsEmail.Tables[0].Rows[0]["AS_DT_VALOR6"].ToString();
                                    }
                                    else
                                    {
                                        //PARA CUANDO ESTA CONFIGURADO PARA VARIAS COMPANIAS EN ESTE CASO SE BUSCA A QUE COMPANIA ENVIAR
                                        string[] StrDatosCpc = { "N", "AS_DT_VALOR5", "'" + Global.codigoCompania + "'" };
                                        DataView dtvConfig = BusquedaGeneral(dtsEmail, StrDatosCpc);
                                        if (dtvConfig.Count > 0)
                                        {
                                            emailrrhh = dtvConfig[0]["AS_DT_VALOR3"].ToString();
                                            emailCopia = dtvConfig[0]["AS_DT_VALOR6"].ToString();
                                        }
                                        else
                                        {
                                            Console.WriteLine("No existe una configuración de correo para la Compania: " + Global.codigoCompania + " - " + compania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'RHSRG' y en el campo AS_DT_VALOR5 el codigo de la compania");

                                            string[] StrdatosVc = { "*", "NO SE ENVIO EL CORREO", "No existe una configuración de correo para la Compania: " + Global.codigoCompania + " - " + compania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'RHSRG' y en el campo AS_DT_VALOR5 el codigo de la compania" };
                                            DataSet dtsErrorVc = nomina.IngresarErrorEmail(StrdatosVc, nombreCadenaConexion);
                                        }
                                    }

                                    string[] Strdatos3 = { "*", "CORREO A ENVIAR", "CORREO: " + emailrrhh + ", NUMERO DE COLABORADORES: " + contador.ToString() };
                                    DataSet dtsError3 = nomina.IngresarErrorEmail(Strdatos3, nombreCadenaConexion);

                                    enviarEmailGeneral(emailrrhh, compania, Message, "TITEMASRG", "EMAFO", "SRG", emailCopia, encabezado, pie);
                                }
                                else
                                {
                                    string[] StrdatosV4 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTE EL REGISTRO DE DEFINICION DE CORREO, REFERENCIA: RHSRG" };
                                    DataSet dtsErrorV4 = nomina.IngresarErrorEmail(StrdatosV4, nombreCadenaConexion);
                                }
                            }


                        }
                            else
                            {
                                string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTEN COLABORADORES CON ACCIÓN DE SUBROGACIÓN PARA LA COMPANIA: " + nombreCompania };
                                DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);
                            }
                        }
                }
                else
                {
                    string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTEN COMPANIAS" };
                    DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);

                    Console.WriteLine("-------- NO EXISTEN COMPANIAS, EN LA CADENA DE CONEXION  -------" + nombreCadenaConexion);
                }
            }
            catch (Exception ex)
            {
                string[] StrdatosD = { "*", "ERROR ENVIO CORREO LEER ACCIÓN", "DETALLE: " + ex };
                DataSet dtsError = nomina.IngresarErrorEmail(StrdatosD, nombreCadenaConexion);
            }
        }

        #region Configuracion para envio de email
        public void enviarEmailGeneral(string email, string codcia, string mensaje, string codAsunto, string codRuta, string tipNot, string emailCopia,string encabezado, string pie)
        {
            try
            {
                ConfigEmail(ref puerto, ref servidor, ref usuario, ref password, ref rrhh, ref sistemas);

                string empleado = email;
                string copia = emailCopia;

                Boolean emailempleado = this.email_bien_escrito(empleado);

                if (emailempleado == true)
                {
                    this.Message = "";
                    Message = mensaje;

                    //TITULO DEL EMAIL
                    String subject = "NOTIFICACIÓN DE SUBROGACIONES";

                    DataSet dsSubject = seguridad.TraerConfiguracionPorCodigo(codAsunto, nombreCadenaConexion);
                    if (dsSubject.Tables[0].Rows.Count > 0)
                    {
                        subject = (string)dsSubject.Tables[0].Rows[0]["AS_CG_VALOR3"];
                    }
                    

                        string result = enviarCorreoGeneral(usuario, empleado, subject, Message, usuario, password, servidor, puerto, copia, "*", "*", "*", codcia, codRuta,encabezado,pie);

                    string respuesta = "";

                    if (result.Equals(""))
                    {
                        respuesta = respuesta + "Mensaje Enviado: " + subject;

                        string[] StrdatosA = { "*", "*", respuesta };
                        ServicioNominaMantenimiento nomina = new ServicioNominaMantenimiento();
                        DataSet dtsError = nomina.IngresarErrorEmail(StrdatosA, nombreCadenaConexion);

                    }
                    else
                    {
                        if (result.Length > 195)
                        {
                            result = result.Substring(0, 195);
                        }
                        string[] StrdatosB = { "*", "*", result };
                        DataSet dtsError = nomina.IngresarErrorEmail(StrdatosB, nombreCadenaConexion);
                    }
                }
                else
                {
                    string[] StrdatosC = { "*", "*", "Email encuentra incorrecto: " + empleado };
                    DataSet dtsError = nomina.IngresarErrorEmail(StrdatosC, nombreCadenaConexion);
                }
            }
            catch (Exception ex)
            {
                string[] StrdatosD = { "*", "ERROR ENVIO CORREO", "DETALLE: " + ex };
                DataSet dtsError = nomina.IngresarErrorEmail(StrdatosD, nombreCadenaConexion);
            }
        }

        public string enviarCorreoGeneral(string de, string Para, string asunto, string mensaje, string user, string password, string servidor, int puerto, string empleado,
            string jefe, string rrhh, string ccfo, string codcia, string codRuta,string encabezado, string pie)
        {
            try
            {
                ServicioMantenimientoSeguridad seguridad = new ServicioMantenimientoSeguridad();
                //Declarando Variables
                string From;
                string To;
                string Message;
                string Subject;
                string copias;
                System.Net.Mail.MailMessage Email;

                //Aplicando los campos a cada variable
                From = de;
                To = Para;
                Message = mensaje;
                Subject = asunto;

                string[] StrdatosE2 = { "*", "INICIO FUNCION", "" };
                DataSet dtsErrorE2 = nomina.IngresarErrorEmail(StrdatosE2, nombreCadenaConexion);

                //Establesco El Email
                Email = new System.Net.Mail.MailMessage(From, To, Subject, Message);
                if (!empleado.Equals("*"))
                {
                    Email.CC.Add(empleado);
                }
                if (!jefe.Equals("*"))
                {
                    Email.CC.Add(jefe);
                }
                if (!rrhh.Equals("*"))
                {
                    Email.CC.Add(rrhh);
                }
                if (!ccfo.Equals("*"))
                {
                    Email.CC.Add(ccfo);
                }
                Email.IsBodyHtml = true;


             



                /* DataSet dtsFotos = seguridad.traerAsDatosCodigoUbicacion(codRuta, "1", nombreCadenaConexion);
                 if (dtsFotos.Tables[0].Rows.Count > 0)
                 { */
                Email.Headers.Add("X-Deliverator", "Terminator");

                /*  string foto1 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR3"].ToString();
                  string foto2 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString();
                  string foto3 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR5"].ToString();
                  string foto4 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR6"].ToString();  */

                string foto1 = dirDatalife+encabezado;
                string foto2 = dirDatalife+pie;
                string foto3 = "";
                string foto4 = "";

                string[] StrdatosE = { "*", "imagen", foto1 };
                DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);

                if (!foto1.Equals(""))
                    {
                        string archivo1 = foto1;
                        Attachment attachFile1 = new Attachment(archivo1);
                        Email.Attachments.Add(attachFile1);
                    }
                    if (!foto2.Equals(""))
                    {
                        string archivo2 = foto2;
                        Attachment attachFile2 = new Attachment(archivo2);
                        Email.Attachments.Add(attachFile2);
                    }
                    if (!foto3.Equals(""))
                    {
                        string archivo3 = foto3;
                        Attachment attachFile3 = new Attachment(archivo3);
                        Email.Attachments.Add(attachFile3);
                    }
                    if (!foto4.Equals(""))
                    {
                        string archivo4 = foto4;
                        Attachment attachFile4 = new Attachment(archivo4);
                        Email.Attachments.Add(attachFile4);
                    }

                //}
              

                System.Net.Mail.SmtpClient smtpMail = new System.Net.Mail.SmtpClient(servidor);

                string usaSSL = "N";
                DataSet dtsSSL = nomina.TraerConfiguracionPorCodigo("SSL", nombreCadenaConexion);
                if (dtsSSL.Tables[0].Rows.Count > 0)
                {
                    usaSSL = dtsSSL.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString();
                }

                if (usaSSL.Equals("S"))
                {
                    smtpMail.EnableSsl = true;//para ssl como gmail poner en true caso contrario false
                }
                else
                {
                    smtpMail.EnableSsl = false;//para ssl como gmail poner en true caso contrario false
                }


                string usaSSL3 = "N";
                DataSet dtsSSL3 = nomina.TraerConfiguracionPorCodigo("SSL3", nombreCadenaConexion);
                if (dtsSSL3.Tables[0].Rows.Count > 0)
                {
                    usaSSL3 = dtsSSL3.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString();
                }

                if (usaSSL3.Equals("S"))
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;

                    ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate,
                   X509Chain chain, SslPolicyErrors sslPolicyErrors)
                    { return true; };
                }


                string usaTLS12 = "N";
                DataSet dtsTLS12 = nomina.TraerConfiguracionPorCodigo("TLS12", nombreCadenaConexion);
                if (dtsTLS12.Tables[0].Rows.Count > 0)
                {
                    usaTLS12 = dtsTLS12.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString();
                }

                if (usaTLS12.Equals("S"))
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                    ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate,
                    X509Chain chain, SslPolicyErrors sslPolicyErrors)
                    { return true; };
                }



                //ESTA OPCION HAY QUE DESHABILITARLA EN LOS CLIENTES 

                smtpMail.UseDefaultCredentials = false;

                //smtpMail.Port = 587;
                smtpMail.Port = Convert.ToInt32(puerto);
                smtpMail.Credentials = new System.Net.NetworkCredential(user, password);

                smtpMail.Send(Email);
                return "";

            }
            catch (Exception ex)
            {
                string[] StrdatosE = { "*", "ERROR ENVIO1", ex.Message.ToString() };
                DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
                return ex.Message.ToString();
            }
        }

        #endregion Configuracion para envio de email

        #region Validaciones Envio Email
        public Boolean email_bien_escrito(String email)
        {
            try
            {
                String expresion;
                expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
                if (Regex.IsMatch(email, expresion))
                {
                    if (Regex.Replace(email, expresion, String.Empty).Length == 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al validar: " + ex.Message);

                string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: " + ex };
                DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);

                return false;
            }
        }

        private void ConfigEmail(ref int puerto, ref string servidor, ref string usuario, ref string password, ref string rrhh, ref string sistemas)
        {
            try
            {
                ServicioNominaMantenimiento nomina = new ServicioNominaMantenimiento();
                DataSet dtsConfigEmail = nomina.traerConfigEmail(nombreCadenaConexion);

                if (dtsConfigEmail.Tables[0].Rows.Count > 0)
                {
                    try
                    {
                        if (dtsConfigEmail.Tables[0].Rows.Count == 1)
                        {
                            servidor = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_NOMBRE"].ToString();
                            double puerto1 = Convert.ToDouble(dtsConfigEmail.Tables[0].Rows[0]["AS_DT_valor1"].ToString());
                            puerto = Convert.ToInt32(puerto1);
                            usuario = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR3"].ToString();
                            password = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString();
                            rrhh = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR5"].ToString();
                            sistemas = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR6"].ToString();
                        }
                        else
                        {
                            string[] StrDatos = { "N", "AS_DT_VALOR5", "'" + Global.codigoCompania + "'" };
                            DataView dtvConfig = BusquedaGeneral(dtsConfigEmail, StrDatos);
                            if (dtvConfig.Count > 0)
                            {
                                servidor = dtvConfig[0]["AS_DT_NOMBRE"].ToString();
                                double puerto1 = Convert.ToDouble(dtvConfig[0]["AS_DT_valor1"].ToString());
                                puerto = Convert.ToInt32(puerto1);
                                usuario = dtvConfig[0]["AS_DT_VALOR3"].ToString();
                                password = dtvConfig[0]["AS_DT_VALOR4"].ToString();
                            }
                            else
                            {
                                Console.WriteLine("No existe una configuración de correo para la Compania " + Global.codigoCompania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'S' y en el campo AS_DT_VALOR5 el codigo de la compania");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error al leer la configuración de envió del email1: " + ex.Message.ToString());
                        string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: " + ex };
                        DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
                    }

                    try
                    {
                        DataSet dtsMD5 = seguridad.TraerConfiguracionPorCodigo("MD5", nombreCadenaConexion);
                        if (dtsMD5.Tables[0].Rows.Count > 0)
                        {
                            if (dtsMD5.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString().Equals("S"))
                            {

                                /* string[] StrdatosE = { "*", "ERROR1", "DETALLE DEL ERROR: " + dtsMD5.Tables[0].Rows[0]["AS_CG_VALOR4"].ToString() + " " + dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString() };
                                 DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
                                */
                                if (EsBase64(dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString()))
                                {
                                    password = this.decrypt(dtsMD5.Tables[0].Rows[0]["AS_CG_VALOR4"].ToString(), dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString());
                                }
                                else
                                {
                                    password = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString();
                                }
                               /* string[] StrdatosE1 = { "*", "ERROR2", "DETALLE DEL ERROR: "  };
                                DataSet dtsErrorE1 = nomina.IngresarErrorEmail(StrdatosE1, nombreCadenaConexion); */
                            }
                            else
                            {
                                password = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString();
                            }
                        }
                        else
                        {
                            password = dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error al leer la configuración de envió del email en MD5" + ex.Message.ToString());
                        string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: Error al leer la configuración de envió del email en MD5" + ex };

                        DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer la configuración de envió del email" + ex.Message.ToString());
                string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: " + ex };
                DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
            }
        }


        public static bool EsBase64(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            texto = texto.Trim();

            try
            {
                Convert.FromBase64String(texto);
                return true;
            }
            catch
            {
                return false;
            }
        }
        private string decrypt(string simm, string palabra)
        {
            string hash = "datalife";
            byte[] data = Convert.FromBase64String(palabra);
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(simm));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateDecryptor();
                    byte[] results = transform.TransformFinalBlock(data, 0, data.Length);
                    //  txtresultado.Text = UTF8Encoding.UTF8.GetString(results);
                    return (UTF8Encoding.UTF8.GetString(results));
                }
            }
        }

        public DataView BusquedaGeneral(DataSet dsDatos, string[] parametros)
        {
            String filtro = "";
            switch (parametros[0].ToUpper())
            {
                case "S"://busqueda por código
                    filtro = String.Format(parametros[1] + " LIKE '{0}%'", parametros[2]);
                    break;
                case "N"://busqueda por nombre
                    filtro = String.Format(parametros[1] + " = {0}", parametros[2]);
                    break;
                case "S1"://filtra el dataset session quitando el trabajador elegido de la lista de garantes
                    filtro = String.Format(parametros[1] + " <> '{0}'", parametros[2]);
                    break;
                case "IN"://filtra el dataset de regiones para mostrar solo las regiones con permisos
                    filtro = String.Format(parametros[1] + " IN ({0})", parametros[2]);
                    break;
            }
            DataTable dtabla = dsDatos.Tables[0];
            DataView dtResultado = new DataView();
            dtResultado = dtabla.DefaultView;
            dtResultado.RowFilter = filtro;
            dtResultado.Sort = parametros[1];
            return dtResultado;
        }


        #endregion Validaciones Envio Email
    }
}
