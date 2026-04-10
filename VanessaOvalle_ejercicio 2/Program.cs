Console.WriteLine("1 Estudiante\n2 Docente\n3 Técnico IT\n4 Visitante");
int rol = int.Parse(Console.ReadLine());

int hora = int.Parse(Console.ReadLine());
int dia = int.Parse(Console.ReadLine());

string carnet = Console.ReadLine();
string autorizacion = Console.ReadLine();

string usb = Console.ReadLine();
string acompanado = "N";

if (usb == "S")
{
    acompanado = Console.ReadLine();
}

if (hora < 0 || hora > 23 || dia < 1 || dia > 7)
{
    Console.WriteLine("Error");
    return;
}

bool acceso = false;
string nivel = "Denegado";

switch (rol)
{
    case 1:
        if (dia <= 5 && hora >= 7 && hora <= 18 && carnet == "S")
        {
            acceso = true;
            nivel = "Básico";
        }
        break;

    case 2:
        acceso = true;
        nivel = "Alto";
        break;

    case 3:
        if (hora < 7 || hora > 18)
        {
            if (autorizacion == "S")
            {
                acceso = true;
                nivel = "Total";
            }
        }
        else
        {
            acceso = true;
            nivel = "Total";
        }
        break;

    case 4:
        if (autorizacion == "S" && acompanado == "S")
        {
            acceso = true;
            nivel = "Limitado";
        }
        break;
}

if (usb == "S")
{
    if (!(autorizacion == "S" && acompanado == "S"))
    {
        acceso = false;
    }
}

Console.WriteLine(acceso ? "Permitido" : "Denegado");
Console.WriteLine(nivel);
