#region Task1 Doctor
Doctor d1 = new Doctor("John Doe", 35, " johndoe@hospital.com", "Washington");
Doctor d2 = new Doctor("Jane Smith", 40, " janesmith@hospital.com", "New York");
Doctor d3 = new Doctor("Bob Johnson", 50, " bobjohnson@hospital.com", "Los Angeles");

DoctorService service = new DoctorService();
service.Doctors = new Doctor[] { d1, d2, d3 };

Console.WriteLine("Butun hekimler:");
service.GetAll();

Console.WriteLine("Axtaris:");
service.SearchByFullName("Jane Smith");

Console.WriteLine("Yasa gore siralama:");
service.SortByAge();
service.GetAll();

Console.WriteLine($"Orta yas: {service.GetAverageByAge()}");

public class Doctor
{
    public string FullName;
    public int Age;
    public string Email;
    public string Address;
    public Doctor(string fullName, int age, string email, string address)
    {
        FullName = fullName;
        Age = age;
        Email = email;
        Address = address;
    }
    public void ShowInfo()
      {
         Console.WriteLine($"Full Name: {FullName}, Age: {Age}, Email: {Email}, Address: {Address}");
      }
}
public class DoctorService 
{
    public Doctor[] Doctors;
    public void GetAll()
    {
        for (int i = 0; i < Doctors.Length; i++)
        {
            Doctors[i].ShowInfo();
        }
    }
    public void SearchByFullName(string fullName)
    {
        bool tapildi = false;
        for (int i = 0; i < Doctors.Length; i++)
        {
            if (Doctors[i].FullName == fullName)
            {
                Doctors[i].ShowInfo();
                tapildi = true;
            }
                  
        }
        if (tapildi == false)
        {
            Console.WriteLine("Hekim tapilmadi");
        }
    }
    public void SortByAge()
    {
        for (int i = 0; i < Doctors.Length - 1; i++)
        {
            for (int j = 0; j < Doctors.Length - 1 - i; j++)
            {
                if (Doctors[j].Age > Doctors[j + 1].Age)
                {
                    Doctor temp = Doctors[j];
                    Doctors[j] = Doctors[j + 1];
                    Doctors[j + 1] = temp;
                }
            }
        }
    }
    public double GetAverageByAge()
    {
        double sum = 0;
        for (int i = 0; i < Doctors.Length; i++)
        {
            sum += Doctors[i].Age;
        }
        return sum / Doctors.Length;
    }
}
#endregion







