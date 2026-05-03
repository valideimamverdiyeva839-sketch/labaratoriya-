using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class insan
{
    public int id { get; set; }
    public string name { get; set; }
    public string surname { get; set; }

}
public class student : insan
{
    public double ortalama { get; set; }
    public string ixtisas { get; set; }
}
public class muellim : insan
{
    public string fenn { get; set; }
    public decimal gelir { get; set; }
}
class Program
{
    static void Main(string[] args)
    {
        List<student> students = new List<student>();
        {
            new student { id = 1, name = "Valide", surname = "Imamverdiyeva", ixtisas = "IT", ortalama = 86 };
            new student { id = 2, name = "Fatime", surname = "Abbasova", ixtisas = "IT", ortalama = 78 };
        }
        List<muellim> muellimler = new List<muellim>();
        {
            new muellim { id = 1, name = "Gulshen", surname = "Settarova", fenn = "MPD", gelir = 1200 };
            new muellim { id = 2, name = "Nazile", surname = "Rehimova", fenn = "MPD", gelir = 2000 };
        }
        Console.WriteLine(students);
        {
            foreach (var s in students) ;
            {
                Console.WriteLine("{ s.id } { s.name} { s.surname} {s.ixtisas} {s.ortalama}");
            }

        }
        Console.WriteLine(muellimler);
        {
            foreach (var m in muellimler) ;
            {
                Console.WriteLine("{m.id} {m.name} {m.surname} {m.fenn} {m.gelir}");
            }
        }
    }
}

