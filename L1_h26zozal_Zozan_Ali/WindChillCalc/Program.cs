// Wind chill-Calculator

using System.Security.Principal;

Console.WriteLine("Wind chill-Kalkylator");
Console.WriteLine();


// Be om att ange sektion
Console.Write("Ange utetemperaturen i Celcius: ");
double temperatur = double.Parse(Console.ReadLine());


Console.WriteLine();
Console.Write("Ange vindhastighetens enhet (km/h eller m/s): ");
string enhet = Console.ReadLine();


Console.WriteLine();
Console.Write("Ange vindhastigheten: ");
double vindhastighet = double.Parse(Console.ReadLine());


//  m/s * 3.6 = k/h
if (enhet == "m/s")
{
    vindhastighet = vindhastighet * 3.6;
}


// Beräkna WCT
double wct = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(vindhastighet, 0.16) + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

Console.WriteLine();
Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");
Console.ReadLine();


bool run = true;

while (run)
{
    Console.WriteLine("Wind chill-kalkylator");
    Console.WriteLine();
    Console.WriteLine("1. Beräkna Wind chill-faktor");
    Console.WriteLine("2. Avsluta");
    Console.Write("Välj ett alternativ: ");

    string val = Console.ReadLine();

    switch (val)
    {
        case "1":
            {
                Console.Write("Ange utetemperaturen i Celcius: ");
                double temperatur2 = double.Parse(Console.ReadLine());

                Console.Write("Ange vindhastighetens enhet (km/h eller m/s): ");
                string enhet2 = Console.ReadLine();

                Console.Write("Ange vindhastigheten: ");
                double vindhastighet2 = double.Parse(Console.ReadLine());


                if (enhet2 == "m/s")
                {
                    vindhastighet2 = vindhastighet * 3.6;
                }

                double wct2 = 13.12 + 0.6215 * temperatur2 - 11.37 * Math.Pow(vindhastighet2, 0.16) + 0.3965 * temperatur2 * Math.Pow(vindhastighet2, 0.16);

                Console.WriteLine();
                Console.WriteLine("Wind chill-faktorn är " + wct2.ToString("F1") + " grader.");



                // Klassicificering 

                if (wct2 > -25)
                {
                    Console.WriteLine("Kallt");
                }

                else if (wct2 >= -35)
                {
                    Console.WriteLine("Mycket kallt");
                }

                else if (wct2 >= -60)
                {
                    Console.WriteLine("Risk för frostskada");
                }

                else
                {
                    Console.WriteLine("Stor risk för frostskada");
                }

                break;
            }

        

        case "2":
            Console.WriteLine("Programmet avslutas.");
            run = false;
            break;

        default:
            Console.WriteLine("Ogiltigt val. Försök igen");
            break;

    }
}

