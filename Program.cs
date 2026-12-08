//1 kesz
//2 kesz
using System.ComponentModel;
using System.Runtime.InteropServices.Marshalling;
using ToltoApp;

List<Toltoallomas> lista = new List<Toltoallomas>();



foreach (var sor in File.ReadAllLines("toltok.txt").Skip(1))
{
    List<string> data = new List<string>(sor.Split('|'));
    Toltoallomas toltoallomas = new Toltoallomas(data[0], data[1], data[2], int.Parse(data[3]), int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6]));
    lista.Add(toltoallomas);

    
}

foreach(var i in lista)
{
    Console.WriteLine(i);//3.1 kesz? nem tudom mi a baja
}
List<Toltoallomas> Uzemel150pluszKW = new List<Toltoallomas>( lista.Where(x => x.Uzemel = true));
Console.WriteLine("////////////////////////////////////////////////////////");
foreach(var i in Uzemel150pluszKW)
{
    Console.WriteLine(i);//3.2
}

List<Toltoallomas> ismedlodesNelkul = new List<Toltoallomas>(lista.Distinct(x => x.tipus));