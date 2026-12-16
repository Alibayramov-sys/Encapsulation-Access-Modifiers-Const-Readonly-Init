User u1 = new User("alibayramov", 20, "Salam2026");
u1.ShowInfo();

User u2 = new User("murad", -5, "qisa");
u2.ShowInfo();

User u3 = new User("leyla", 22, "parolsuzreqem");
u3.ShowInfo();

public class User
{
    private string _username;
    private int _age;
    private string _password;

    public string Username
    {
        get { return _username; }
        set
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Username bos ola bilmez");
            }
            else
            {
                _username = value;
            }
        }
    }

    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Yas menfi ola bilmez");
            }
            else
            {
                _age = value;
            }
        }
    }

    public string Password
    {
        get { return _password; }
        set
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Password bos ola bilmez");
                return;
            }

            if (value.Length < 8)
            {
                Console.WriteLine("Password en az 8 simvol olmalidir");
                return;
            }

            bool boyukHerf = false;
            bool reqem = false;

            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsUpper(value[i]))
                {
                    boyukHerf = true;
                }
                if (char.IsDigit(value[i]))
                {
                    reqem = true;
                }
            }

            if (boyukHerf == false)
            {
                Console.WriteLine("Password-da en az bir boyuk herf olmalidir");
                return;
            }

            if (reqem == false)
            {
                Console.WriteLine("Password-da en az bir reqem olmalidir");
                return;
            }

            _password = value;
        }
    }

    public User(string username, int age, string password)
    {
        Username = username;
        Age = age;
        Password = password;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Username: {Username}, Age: {Age}, Password: {Password}");
    }
}
