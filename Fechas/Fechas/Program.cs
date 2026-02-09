using TrinidadDb;
using System.Data;
using System.IO;


// See https://aka.ms/new-console-template for more information
var inicioChar = "";
var cantidadDeAñosChar = "";
int cantidadDeAños = 0;
string iSQL;
string nombreArchivo = "Script_Fechas_";
string mensaje;

nombreArchivo += DateTime.Now.ToString("u") + ".sql";
nombreArchivo = nombreArchivo.Replace(":", "_");

//Connection cn;
DateTime fechaInicio;
DateTime fechaFin;
DateTime fechaTrabajo;
StreamWriter sw = new StreamWriter("c:\\Temp\\" + nombreArchivo);


Console.WriteLine("Hello, World!");
Console.WriteLine("Ingrese Año Inicio:");
inicioChar = Console.ReadLine();
Console.WriteLine("Ingrese cantida de años:");
cantidadDeAñosChar = Console.ReadLine();

cantidadDeAños = System.Convert.ToInt32(cantidadDeAñosChar);

if (inicioChar is null)
    throw new Exception("");

fechaInicio = new DateTime(System.Convert.ToInt32(inicioChar), 1, 1);
fechaFin = new DateTime(System.Convert.ToInt32(inicioChar), 12, 31);
if (cantidadDeAños > 1)
    fechaFin = fechaFin.AddYears(cantidadDeAños);

fechaTrabajo = fechaInicio;

int dia;
int mes;
int año;
int semana = 1;
int cuatrimestre = 1;
int trimestre = 1;
int nroDia = 1;
int semestre = 1;
string nombreDia;

//cn = new Connection();
//cn.ConnectionStringBuilder();
//cn.Open();

while (fechaTrabajo <= fechaFin)
{
    dia = fechaTrabajo.Day;
    mes = fechaTrabajo.Month;
    año = fechaTrabajo.Year;
    nombreDia = fechaTrabajo.DayOfWeek.ToString();
    nroDia = fechaTrabajo.DayOfYear;

    if (dia == 1)
    {
        switch (mes)
        {
            case 1:
                semana = 1;
                semestre = 1;
                trimestre = 1;
                cuatrimestre = 1;
                break;
            case 4:
                trimestre = 2;
                break;
            case 5:
                cuatrimestre = 2;
                break;
            case 7:
                trimestre = 3;
                semestre = 2;
                break;
            case 9:
                cuatrimestre = 3;
                break;
            case 10:
                trimestre = 4;
                break;
            default:
                break;
        }
    }


    //mensaje = fechaTrabajo.ToString("yyyy-MM-dd") + "|";
    //mensaje += dia.ToString() + "|";
    //mensaje += mes.ToString() + "|";
    //mensaje += año.ToString() + "|";
    //mensaje += nombreDia + "|";
    //mensaje += nroDia.ToString() + "|";
    //mensaje += semana.ToString() + "|";
    //mensaje += trimestre.ToString() + "|";
    //mensaje += cuatrimestre.ToString() + "|";
    //mensaje += semestre.ToString() + "|";
    //Console.WriteLine(mensaje);

    iSQL = "INSERT INTO Fechas VALUES('";
    iSQL += fechaTrabajo.ToString("yyyy-MM-dd") + "', ";
    iSQL += dia.ToString() + ", ";
    iSQL += mes.ToString() + ", ";
    iSQL += año.ToString() + ", ";
    iSQL += cuatrimestre.ToString() + ", ";
    iSQL += trimestre.ToString() + ", ";
    iSQL += semestre.ToString() + ", ";
    iSQL += semana.ToString() + ", ";
    iSQL += nroDia.ToString() + ", 'false' ,'";
    iSQL += nombreDia + "')";
    Console.WriteLine(iSQL);

    sw.WriteLine(iSQL);
    //cn.ExecuteNonQuery(iSQL);

    fechaTrabajo = fechaTrabajo.AddDays(1);

    if (fechaTrabajo.DayOfWeek == DayOfWeek.Monday)
        semana++;
}

sw.Close();
//cn.Close();


/* q 
 * 1-1-2022 al 30-4-2022
 * 1-5-2022 al 31-8-2022
 * 1-9-2022 al 31-12-2022
 */


/* t 
 * 1-1-2022 al 31-3-2022
 * 1-4-2022 al 30-6-2022
 * 1-7-2022 al 30-9-2022
 * 1-10-2022 al 31-12-2022
 */
