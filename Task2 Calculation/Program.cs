Console.WriteLine("Birinci ededi daxil edin:");
string a = Console.ReadLine();
Console.WriteLine("Ikinci ededi daxil edin:");
string b = Console.ReadLine();
Console.WriteLine("Emeliyyati daxil edin (+, -, *, /):");
string op = Console.ReadLine();

Calculation calc = new Calculation();
calc.Calculator(a, b, op);

public class Calculation
{
    public void Calculator(string birinci, string ikinci, string emeliyyat)
    {
        double x;
        double y;

        if (double.TryParse(birinci, out x) == false)
        {
            Console.WriteLine("Birinci daxil edilen reqem deyil");
            return;
        }

        if (double.TryParse(ikinci, out y) == false)
        {
            Console.WriteLine("Ikinci daxil edilen reqem deyil");
            return;
        }

        if (emeliyyat == "+")
        {
            Console.WriteLine("Netice: " + (x + y));
        }
        else if (emeliyyat == "-")
        {
            Console.WriteLine("Netice: " + (x - y));
        }
        else if (emeliyyat == "*")
        {
            Console.WriteLine("Netice: " + (x * y));
        }
        else if (emeliyyat == "/")
        {
            if (y == 0)
            {
                Console.WriteLine("Sifira bolmek olmaz");
            }
            else
            {
                Console.WriteLine("Netice: " + (x / y));
            }
        }
        else
        {
            Console.WriteLine("Yanlis emeliyyat");
        }
    }
}
