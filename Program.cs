using NotificacionFinContrato.Nomina;
using NotificacionFinContrato.Reporte;
using NotificacionFinContrato.Seguridad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Configuration;

namespace NotificacionFinContrato
{
    internal class Program
    {
        //OLD:
        //static string nombreCadenaConexion = "CONSOL";
        //NEW:
        static string nombreCadenaConexion = ConfigurationManager.AppSettings["NombreConexion"];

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


                //**********************INICIO NOTIFICACION 1: PERIODO DE PRUEBA POR CADUCARSE************************
                string enviarDiaFinPrueba = "N";
                string detalleCorreoFinPerPrueba = "*";
                int desdeQueDiaEnviar = 0;
                int CantidadEnviar = 0;

                DataSet dtsConfigEnt = seguridad.TraerConfiguracionPorCodigo("FINDIAPRU", nombreCadenaConexion);

                if (dtsConfigEnt.Tables[0].Rows.Count > 0)
                {
                    enviarDiaFinPrueba = dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString();
                    detalleCorreoFinPerPrueba = dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR4"].ToString();
                    desdeQueDiaEnviar = Convert.ToInt32(dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR2"]);
                    CantidadEnviar = Convert.ToInt32(dtsConfigEnt.Tables[0].Rows[0]["AS_CG_VALOR1"]);
                }
                else
                {
                    string[] StrdatosV1 = { "*", "NO EXISTE CONFIGURACION", "CODIGO: FINDIAPRU" };
                    DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);
                }

                //ENVIAR NOTIFICACION:
                if (enviarDiaFinPrueba.Equals("S"))
                {
                    string[] Strdatos3 = { "*", "Inicio Accion Periodo Prueba", "Email de fin periodo prueba" };
                    DataSet dtsError3 = nomina.IngresarErrorEmail(Strdatos3, nombreCadenaConexion);

                    ejemplo.LeerAccionFinPeriodoPrueba(detalleCorreoFinPerPrueba, desdeQueDiaEnviar, CantidadEnviar);

                    string[] Strdatos4 = { "*", "Fin Accion Periodo Prueba", "Email de fin periodo prueba" };
                    DataSet dtsError4 = nomina.IngresarErrorEmail(Strdatos4, nombreCadenaConexion);
                }
                else
                {
                    string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "EL INDICADOR ESTA APAGADO: " + enviarDiaFinPrueba };
                    DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);
                }
                //**********************FIN NOTIFICACION 1: PERIODO DE PRUEBA POR CADUCARSE************************


                //**********************INICIO NOTIFICACION 2: PERIODO DE CONTRATO POR CADUCARSE************************
                string enviarFinContrato = "N";
                string detalleCorreoFinPerContrato = "*";
                int desdeQueDiaEnviarCon = 0;
                int CantidadEnviarCon = 0;

                DataSet dtsConfigCon = seguridad.TraerConfiguracionPorCodigo("FINPERCON", nombreCadenaConexion);

                if (dtsConfigCon.Tables[0].Rows.Count > 0)
                {
                    enviarFinContrato = dtsConfigCon.Tables[0].Rows[0]["AS_CG_VALOR3"].ToString();
                    detalleCorreoFinPerContrato = dtsConfigCon.Tables[0].Rows[0]["AS_CG_VALOR4"].ToString();
                    desdeQueDiaEnviarCon = Convert.ToInt32(dtsConfigCon.Tables[0].Rows[0]["AS_CG_VALOR2"]);
                    CantidadEnviarCon = Convert.ToInt32(dtsConfigCon.Tables[0].Rows[0]["AS_CG_VALOR1"]);
                }
                else
                {
                    string[] StrdatosCon = { "*", "NO EXISTE CONFIGURACION", "CODIGO: FINPERCON" };
                    DataSet dtsErrorCon = nomina.IngresarErrorEmail(StrdatosCon, nombreCadenaConexion);
                }

                //ENVIAR NOTIFICACION:
                if (enviarFinContrato.Equals("S"))
                {
                    string[] Strdatos3 = { "*", "Inicio Accion Periodo Contrato", "*" };
                    DataSet dtsError3 = nomina.IngresarErrorEmail(Strdatos3, nombreCadenaConexion);

                    ejemplo.LeerAccionFinPeriodoContrato(detalleCorreoFinPerContrato, desdeQueDiaEnviarCon, CantidadEnviarCon);

                    string[] Strdatos4 = { "*", "Fin Accion Periodo Contrato", "*" };
                    DataSet dtsError4 = nomina.IngresarErrorEmail(Strdatos4, nombreCadenaConexion);
                }
                else
                {
                    string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "EL INDICADOR ESTA APAGADO: " + enviarFinContrato };
                    DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);
                }
                //**********************FIN NOTIFICACION 2: PERIODO DE CONTRATO POR CADUCARSE************************


                string[] StrdatosI = { "*", "Fin Notificaciones", "Fin Notif." };
                DataSet dtsErrorI = nomina.IngresarErrorEmail(StrdatosI, nombreCadenaConexion);

                Console.WriteLine("-------- FIN -------");
            }
            catch (Exception ex)
            {
                Console.WriteLine("-------- Catch -------");

                string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: " + ex };
                DataSet dtsErrorE = nomina.IngresarErrorEmail(StrdatosE, nombreCadenaConexion);
            }
        }

        public static class Global
        {
            public static string codigoCompania;
        }

        public void LeerAccionFinPeriodoContrato(string detalleCorreo, int desdeQueDiaEnviar, int cantidadEnviar)
        {
            ServicioMantenimientoSeguridad seguridad = new ServicioMantenimientoSeguridad();
            DataSet dtsCompanias = seguridad.TraerTodoCompania(nombreCadenaConexion);

            if (dtsCompanias.Tables[0].Rows.Count > 0)
            {
                string compania = "";
                string nombreCompania = "";

                foreach (DataRow row in dtsCompanias.Tables[0].Rows)
                {
                    compania = row["AS_CO_CODIGO"].ToString();
                    nombreCompania = row["AS_CO_NOMBRE"].ToString();
                    Global.codigoCompania = compania;

                    Console.WriteLine("-------- LEYENDO COMPANIA - PERIODO CONTRATO-------");
                    Console.WriteLine(compania);
                    string[] Strdatos = { compania, "", "Leyendo Cia" };
                    DataSet dtsError = nomina.IngresarErrorEmail(Strdatos, nombreCadenaConexion);

                    string NomVisTab = "VINOTFINCONT";
                    string SqlQueryDatos = "Select * from " + NomVisTab + " WHERE DIAS_CONTRATO > 0 AND DIAS_RESTANTES_CONTRATO <= " + desdeQueDiaEnviar + " " +
                        " AND DIAS_RESTANTES_CONTRATO > 0 AND CODCIA = '" + compania + "' ";

                    DataSet dtsConsulta1 = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatos, NomVisTab, nombreCadenaConexion);

                    string Message = "";
                    int contador = 0;

                    if (dtsConsulta1.Tables[0].Rows.Count > 0)
                    {
                        string[] StrdatosV1 = { "*", "*", "ARMANDO CORREO PARA EL ENVIO" };
                        DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);

                        //TABLA PARA GUARDAR LOS DATOS NECESARIOS PARA LUEGO INSERTAR EN LA TABLA HISTORICA DE NOTIFICACIONES
                        DataTable dtDatosHis = new DataTable();

                        dtDatosHis.Columns.Add("CODTRA");
                        dtDatosHis.Columns.Add("DIARES");
                        dtDatosHis.Columns.Add("NUMENV");

                        Message = Message + "<table>";
                        Message = Message + "<tr><td width=200px height=70px><img  src=" + "cid:encabezado.jpg" + " alt=" + "encabezado" + "> </td></tr></table>";
                        Message = Message + "<table ><tr><td colspan = 9></td></tr>";
                        Message = Message + "<tr><td colspan = 4></td></tr>";
                        Message = Message + "<tr><td colspan = 4> " + detalleCorreo + " </td></tr>";
                        Message = Message + "<tr width=\"100%\" style=\"font-weight: bold;\">";
                        Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">CÉDULA</td>";
                        Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">COLABORADOR</td>";
                        Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">TIPO CONTRATO</td>";
                        Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">FECHA INGRESO</td>";
                        Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">DÍAS DE CONTRATO</td>";
                        Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">DÍAS RESTANTES</td></tr>";

                        for (int fila = 0; fila < dtsConsulta1.Tables[0].Rows.Count; fila++)
                        {
                            string codTra = dtsConsulta1.Tables[0].Rows[fila]["CODTRA"].ToString();
                            string nomTra = dtsConsulta1.Tables[0].Rows[fila]["NOMTRA"].ToString();

                            //VALIDAR VECES ENVIADAS
                            string NomVis = "NONOTHIS";
                            string SqlQueryDatos2 = "SELECT COUNT(*) AS TOTAL FROM " + NomVis + " WHERE CODTRA = '" + codTra + "' AND TIPNOT = 'FINCON' ";
                            DataSet dtsConsultaH = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatos2, NomVis, nombreCadenaConexion);

                            int vecesEnviadas = Convert.ToInt32(dtsConsultaH.Tables[0].Rows[0]["TOTAL"]);

                            if (vecesEnviadas < cantidadEnviar)
                            {
                                //VALIDAR QUE SE ENVIE 1 NOTIFICACION POR DIA:
                                string NomVisF = "NONOTHIS";
                                string SqlQueryDatosF = "SELECT COUNT(*) AS TOTAL FROM " + NomVisF + " WHERE CODTRA = '" + codTra + "' AND TIPNOT = 'FINCON' " +
                                    " AND CAST(FECENV AS DATE) = CAST(GETDATE() AS DATE) ";
                                DataSet dtsConsultaF = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatosF, NomVisF, nombreCadenaConexion);

                                int enviadosHoy = Convert.ToInt32(dtsConsultaF.Tables[0].Rows[0]["TOTAL"]);

                                //SI EL CONTEO ES 0 ES POR QUE AUN NO SE ENVIO UNA NOTIFICACION HOY DIA
                                if (enviadosHoy == 0)
                                {
                                    //DATOS
                                    string cedciu = dtsConsulta1.Tables[0].Rows[fila]["CEDCIU"].ToString();
                                    string fechaIngreso = dtsConsulta1.Tables[0].Rows[fila]["FECING"].ToString();
                                    string diasContrato = dtsConsulta1.Tables[0].Rows[fila]["DIAS_CONTRATO"].ToString();
                                    string diasRestantesContrato = dtsConsulta1.Tables[0].Rows[fila]["DIAS_RESTANTES_CONTRATO"].ToString();
                                    string tipoContrato = dtsConsulta1.Tables[0].Rows[fila]["TIPO_CONTRATO"].ToString();
                                    DateTime fechaIngreso1 = Convert.ToDateTime(fechaIngreso);

                                    //AGREGAR:
                                    DataRow dr = dtDatosHis.NewRow();

                                    dr["CODTRA"] = codTra;
                                    dr["DIARES"] = diasRestantesContrato;
                                    dr["NUMENV"] = vecesEnviadas + 1;

                                    dtDatosHis.Rows.Add(dr);

                                    //LOG:
                                    string[] Strdatos1 = { codTra, nomTra, "Leyendo Empleado" };
                                    DataSet dtsError1 = nomina.IngresarErrorEmail(Strdatos1, nombreCadenaConexion);

                                    //ARMADO DE CORREO:
                                    Message = Message + "<tr><td style=\"border: 1px solid black; padding: 8px;\">" + cedciu + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + nomTra + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + tipoContrato + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + fechaIngreso1.ToShortDateString() + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + diasContrato + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + diasRestantesContrato + "</td>";

                                    contador = contador + 1;
                                }
                                else
                                {
                                    string[] StrdatosEh = { "*", "NOTIFICACION ENVIADA", " LA NOTIFICACION YA FUE ENVIADA EL DIA DE HOY DEL COLABORADOR: " + codTra + " - " + nomTra };
                                    DataSet dtsErrorEh = nomina.IngresarErrorEmail(StrdatosEh, nombreCadenaConexion);
                                }
                            }
                            else
                            {
                                string[] StrdatosV2 = { "*", "NOTIFICACION COMPLETA", " SE COMPLETO EL NUMERO DE VECES ENVIADOS PARA EL COLABORADOR: " + codTra + " - " + nomTra + ", CANTIDAD DE NOTIFICACIONES ENVIADAS: " + vecesEnviadas };
                                DataSet dtsErrorV2 = nomina.IngresarErrorEmail(StrdatosV2, nombreCadenaConexion);
                            }
                        }

                        //FUERA DEL FOR PARA ENVIAR EN CONJUNTO:
                        if (contador > 0)
                        {
                            Message = Message + "</table>";
                            Message = Message + "<br><br>";
                            Message = Message + "<table>";
                            Message = Message + "<tr><td width=100px height=70px><img  src=" + "cid:logo.jpg" + " alt=" + "logo" + "> </td></tr></table>";

                            string emailrrhh = "*";
                            string emailCopia = "*";

                            DataSet dtsEmail = nomina.traerConfigEmailParam("EMAIL", "RHPC", nombreCadenaConexion);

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
                                        Console.WriteLine("No existe una configuración de correo para la Compania: " + Global.codigoCompania + " - " + compania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'RHPC' y en el campo AS_DT_VALOR5 el codigo de la compania");

                                        string[] StrdatosVc = { "*", "NO SE ENVIO EL CORREO", "No existe una configuración de correo para la Compania: " + Global.codigoCompania + " - " + compania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'RHPC' y en el campo AS_DT_VALOR5 el codigo de la compania" };
                                        DataSet dtsErrorVc = nomina.IngresarErrorEmail(StrdatosVc, nombreCadenaConexion);
                                    }
                                }

                                string[] Strdatos3 = { "*", "CORREO A ENVIAR", "CORREO: " + emailrrhh + ", NUMERO DE COLABORADORES: " + contador.ToString() };
                                DataSet dtsError3 = nomina.IngresarErrorEmail(Strdatos3, nombreCadenaConexion);

                                enviarEmailGeneral(emailrrhh, compania, Message, "TITEMAFPC", "EMAPC", dtDatosHis, "FINCON", emailCopia);
                            }
                            else
                            {
                                string[] StrdatosV4 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTE EL REGISTRO DE DEFINICION DE CORREO, REFERENCIA: RHPC" };
                                DataSet dtsErrorV4 = nomina.IngresarErrorEmail(StrdatosV4, nombreCadenaConexion);
                            }
                        }
                    }
                    else
                    {
                        string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTEN COLABORADORES CON DIAS PROXIMOS A CADUCAR EL PERIODO DE CONTRATO PARA LA COMPANIA: " + nombreCompania };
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

        public void LeerAccionFinPeriodoPrueba(string detalleCorreo, int desdeQueDiaEnviar, int cantidadEnviar)
        {
            ServicioMantenimientoSeguridad seguridad = new ServicioMantenimientoSeguridad();
            DataSet dtsCompanias = seguridad.TraerTodoCompania(nombreCadenaConexion);

            if (dtsCompanias.Tables[0].Rows.Count > 0)
            {
                string compania = "";
                string nombreCompania = "";

                foreach (DataRow row in dtsCompanias.Tables[0].Rows)
                {
                    compania = row["AS_CO_CODIGO"].ToString();
                    nombreCompania = row["AS_CO_NOMBRE"].ToString();
                    Global.codigoCompania = compania;

                    Console.WriteLine("-------- LEYENDO COMPANIA - PERIODO PRUEBA -------");
                    Console.WriteLine(compania);
                    string[] Strdatos = { compania, "", "Leyendo Cia" };
                    DataSet dtsError = nomina.IngresarErrorEmail(Strdatos, nombreCadenaConexion);

                    string NomVisTab = "VINOTFINCONT";
                    string SqlQueryDatos = "Select * from " + NomVisTab + " WHERE DIAS_PRUEBA > 0 AND DIAS_RESTANTES_PRUEBA <= " + desdeQueDiaEnviar + " " +
                        " AND DIAS_RESTANTES_PRUEBA > 0 AND CODCIA = '" + compania + "' ";

                    DataSet dtsConsulta1 = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatos, NomVisTab, nombreCadenaConexion);

                    string Message = "";
                    int contador = 0;

                    if (dtsConsulta1.Tables[0].Rows.Count > 0)
                    {
                        string[] StrdatosV1 = { "*", "*", "ARMANDO CORREO PARA EL ENVIO" };
                        DataSet dtsErrorV1 = nomina.IngresarErrorEmail(StrdatosV1, nombreCadenaConexion);

                        //TABLA PARA GUARDAR LOS DATOS NECESARIOS PARA LUEGO INSERTAR EN LA TABLA HISTORICA DE NOTIFICACIONES
                        DataTable dtDatosHis = new DataTable();

                        dtDatosHis.Columns.Add("CODTRA");
                        dtDatosHis.Columns.Add("DIARES");
                        dtDatosHis.Columns.Add("NUMENV");

                        Message = Message + "<table>";
                        Message = Message + "<tr><td width=200px height=70px><img  src=" + "cid:encabezado.jpg" + " alt=" + "encabezado" + "> </td></tr></table>";
                        Message = Message + "<table ><tr><td colspan = 9></td></tr>";
                        Message = Message + "<tr><td colspan = 4></td></tr>";
                        Message = Message + "<tr><td colspan = 4> " + detalleCorreo + " </td></tr>";
                        Message = Message + "<tr width=\"100%\" style=\"font-weight: bold;\">";
                        Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">CÉDULA</td>";
                        Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">COLABORADOR</td>";
                        Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">TIPO CONTRATO</td>";
                        Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">FECHA INGRESO</td>";
                        Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">DÍAS DE PRUEBA</td>";
                        Message = Message + "<td  style=\"border: 1px solid black; padding: 8px;\">DÍAS RESTANTES</td></tr>";

                        for (int fila = 0; fila < dtsConsulta1.Tables[0].Rows.Count; fila++)
                        {
                            string codTra = dtsConsulta1.Tables[0].Rows[fila]["CODTRA"].ToString();
                            string nomTra = dtsConsulta1.Tables[0].Rows[fila]["NOMTRA"].ToString();

                            //VALIDAR VECES ENVIADAS
                            string NomVis = "NONOTHIS";
                            string SqlQueryDatos2 = "SELECT COUNT(*) AS TOTAL FROM " + NomVis + " WHERE CODTRA = '" + codTra + "' AND TIPNOT = 'FINPRU' ";
                            DataSet dtsConsultaH = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatos2, NomVis, nombreCadenaConexion);

                            int vecesEnviadas = Convert.ToInt32(dtsConsultaH.Tables[0].Rows[0]["TOTAL"]);

                            if (vecesEnviadas < cantidadEnviar)
                            {
                                //VALIDAR QUE SE ENVIE 1 NOTIFICACION POR DIA:
                                string NomVisF = "NONOTHIS";
                                string SqlQueryDatosF = "SELECT COUNT(*) AS TOTAL FROM " + NomVisF + " WHERE CODTRA = '" + codTra + "' AND TIPNOT = 'FINPRU' " +
                                    " AND CAST(FECENV AS DATE) = CAST(GETDATE() AS DATE) ";
                                DataSet dtsConsultaF = serviciorep.TraerTodoQueryReporteLis(SqlQueryDatosF, NomVisF, nombreCadenaConexion);

                                int enviadosHoy = Convert.ToInt32(dtsConsultaF.Tables[0].Rows[0]["TOTAL"]);

                                //SI EL CONTEO ES 0 ES POR QUE AUN NO SE ENVIO UNA NOTIFICACION HOY DIA
                                if (enviadosHoy == 0)
                                {
                                    //DATOS
                                    string cedciu = dtsConsulta1.Tables[0].Rows[fila]["CEDCIU"].ToString();
                                    string fechaIngreso = dtsConsulta1.Tables[0].Rows[fila]["FECING"].ToString();
                                    string diasPrueba = dtsConsulta1.Tables[0].Rows[fila]["DIAS_PRUEBA"].ToString();
                                    string diasRestantesReales = dtsConsulta1.Tables[0].Rows[fila]["DIAS_RESTANTES_PRUEBA"].ToString();
                                    string tipoContrato = dtsConsulta1.Tables[0].Rows[fila]["TIPO_CONTRATO"].ToString();
                                    DateTime fechaIngreso1 = Convert.ToDateTime(fechaIngreso);

                                    //AGREGAR:
                                    DataRow dr = dtDatosHis.NewRow();

                                    dr["CODTRA"] = codTra;
                                    dr["DIARES"] = diasRestantesReales;
                                    dr["NUMENV"] = vecesEnviadas + 1;

                                    dtDatosHis.Rows.Add(dr);

                                    //LOG:
                                    string[] Strdatos1 = { codTra, nomTra, "Leyendo Empleado" };
                                    DataSet dtsError1 = nomina.IngresarErrorEmail(Strdatos1, nombreCadenaConexion);

                                    //ARMADO DE CORREO:
                                    Message = Message + "<tr><td style=\"border: 1px solid black; padding: 8px;\">" + cedciu + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + nomTra + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + tipoContrato + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + fechaIngreso1.ToShortDateString() + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + diasPrueba + "</td>";
                                    Message = Message + "<td style=\"border: 1px solid black; padding: 8px;\">" + diasRestantesReales + "</td>";

                                    contador = contador + 1;
                                }
                                else
                                {
                                    string[] StrdatosEh = { "*", "NOTIFICACION ENVIADA", " LA NOTIFICACION YA FUE ENVIADA EL DIA DE HOY DEL COLABORADOR: " + codTra + " - " + nomTra };
                                    DataSet dtsErrorEh = nomina.IngresarErrorEmail(StrdatosEh, nombreCadenaConexion);
                                }
                            }
                            else
                            {
                                string[] StrdatosV2 = { "*", "NOTIFICACION COMPLETA", " SE COMPLETO EL NUMERO DE VECES ENVIADOS PARA EL COLABORADOR: " + codTra + " - " + nomTra + ", CANTIDAD DE NOTIFICACIONES ENVIADAS: " + vecesEnviadas };
                                DataSet dtsErrorV2 = nomina.IngresarErrorEmail(StrdatosV2, nombreCadenaConexion);
                            }
                        }

                        //FUERA DEL FOR PARA ENVIAR EN CONJUNTO:
                        if (contador > 0)
                        {
                            Message = Message + "</table>";
                            Message = Message + "<br><br>";
                            Message = Message + "<table>";
                            Message = Message + "<tr><td width=100px height=70px><img  src=" + "cid:logo.jpg" + " alt=" + "logo" + "> </td></tr></table>";

                            string emailrrhh = "*";
                            string emailCopia = "*";

                            DataSet dtsEmail = nomina.traerConfigEmailParam("EMAIL", "RHCO", nombreCadenaConexion);
                            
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
                                        Console.WriteLine("No existe una configuración de correo para la Compania: " + Global.codigoCompania + " - " + compania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'RHCO' y en el campo AS_DT_VALOR5 el codigo de la compania");

                                        string[] StrdatosVc = { "*", "NO SE ENVIO EL CORREO", "No existe una configuración de correo para la Compania: " + Global.codigoCompania + " - " + compania + " Debe existir un registro en Datos Generales de Seguridad(AS_DATOS) con el campo AS_DT_REFERE = 'RHCO' y en el campo AS_DT_VALOR5 el codigo de la compania" };
                                        DataSet dtsErrorVc = nomina.IngresarErrorEmail(StrdatosVc, nombreCadenaConexion);
                                    }
                                }

                                string[] Strdatos3 = { "*", "CORREO A ENVIAR", "CORREO: " + emailrrhh + ", NUMERO DE COLABORADORES: " + contador.ToString() };
                                DataSet dtsError3 = nomina.IngresarErrorEmail(Strdatos3, nombreCadenaConexion);

                                enviarEmailGeneral(emailrrhh, compania, Message, "TITEMAFPP", "EMAFP", dtDatosHis, "FINPRU", emailCopia);
                            }
                            else
                            {
                                string[] StrdatosV4 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTE EL REGISTRO DE DEFINICION DE CORREO, REFERENCIA: RHCO" };
                                DataSet dtsErrorV4 = nomina.IngresarErrorEmail(StrdatosV4, nombreCadenaConexion);
                            }
                        }
                    }
                    else
                    {
                        string[] StrdatosV1 = { "*", "CORREO NO FUE ENVIADO", "NO EXISTEN COLABORADORES CON DIAS PROXIMOS A CADUCAR EL PERIODO DE PRUEBA PARA LA COMPANIA: " + nombreCompania };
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

        public void enviarEmailGeneral(string email, string codcia, string mensaje, string codAsunto, string codRuta, DataTable dtDatos, string tipNot, string emailCopia)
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
                    String subject = "Notificación de Conclusión de Periodo.";

                    DataSet dsSubject = seguridad.TraerConfiguracionPorCodigo(codAsunto, nombreCadenaConexion);
                    if (dsSubject.Tables[0].Rows.Count > 0)
                    {
                        subject = (string)dsSubject.Tables[0].Rows[0]["AS_CG_VALOR3"];
                    }

                    string result = enviarCorreoGeneral(usuario, empleado, subject, Message, usuario, password, servidor, puerto, copia, "*", "*", "*", codcia, codRuta);

                    string respuesta = "";

                    if (result.Equals(""))
                    {
                        respuesta = respuesta + "Mensaje Enviado: " + subject;

                        string[] StrdatosA = { "*", "*", respuesta };
                        ServicioNominaMantenimiento nomina = new ServicioNominaMantenimiento();
                        DataSet dtsError = nomina.IngresarErrorEmail(StrdatosA, nombreCadenaConexion);

                        //SI EL CORREO FUE ENVIADO REGISTRO EL HISTORIAL DE NOTIFICACION - RECORRO DE TODOS LOS QUE FUE ENVIADO:
                        //
                        for (int i = 0; i < dtDatos.Rows.Count; i++)
                        {
                            string codTraHist = dtDatos.Rows[i]["CODTRA"].ToString();
                            string diaResHist = dtDatos.Rows[i]["DIARES"].ToString();
                            string numEnvHist = dtDatos.Rows[i]["NUMENV"].ToString();
                            //
                            string NomTbl = "NONOTHIS";
                            string sqlInsert = "INSERT INTO " + NomTbl + "(CODTRA,TIPNOT,FECENV,DIARES,NUMENV,ESTADO,AS_USUARIO,AS_FECHA) " +
                                " VALUES('" + codTraHist + "','" + tipNot + "',GETDATE()," + diaResHist + "," + numEnvHist + ",'S','ADMIN',GETDATE()) ";
                            DataSet dtsConsultaF = serviciorep.TraerTodoQueryReporteLis(sqlInsert, NomTbl, nombreCadenaConexion);
                        }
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
            string jefe, string rrhh, string ccfo, string codcia, string codRuta)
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


                DataSet dtsFotos = seguridad.traerAsDatosCodigoUbicacion(codRuta, "1", nombreCadenaConexion);
                if (dtsFotos.Tables[0].Rows.Count > 0)
                {
                    Email.Headers.Add("X-Deliverator", "Terminator");

                    string foto1 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR3"].ToString();
                    string foto2 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString();
                    string foto3 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR5"].ToString();
                    string foto4 = dtsFotos.Tables[0].Rows[0]["AS_DT_VALOR6"].ToString();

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

                }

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
                return ex.Message.ToString();
            }
        }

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
                                password = this.decrypt(dtsMD5.Tables[0].Rows[0]["AS_CG_VALOR4"].ToString(), dtsConfigEmail.Tables[0].Rows[0]["AS_DT_VALOR4"].ToString());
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
                        Console.WriteLine("Error al leer la configuración de envió del email2" + ex.Message.ToString());
                        string[] StrdatosE = { "*", "ERROR", "DETALLE DEL ERROR: " + ex };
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

    }
}
