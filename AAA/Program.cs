// See https://aka.ms/new-console-template for more information

var PC = new Personas();
PC.Id = 1;
PC.Nombre = "Juan";
PC.Lvehiculos = new List<Vehiculos>();
PC.Lvehiculos.Add(new Carros() { Id = 1, Marca = "BMW", Modelo = "no se", Año = "2016", numero_puertas=4 });
PC.Lvehiculos.Add(new Motos() { Id = 2, Marca = "Yamaha", Modelo = "no se", Año = "2020", Cilindraje=1.6m });

Console.WriteLine("Vehiculos de " + PC.Nombre);
foreach (var i in PC.Lvehiculos)
{
    Console.WriteLine("Id: " + i.Id);
    Console.WriteLine("Marca: " + i.Marca);
    Console.WriteLine("Modelo: " + i.Modelo);
    Console.WriteLine("Año: " + i.Año);
    if (i is Carros carro)
    {
        Console.WriteLine("Numero de puertas: " + carro.numero_puertas);
    }
    else if(i is Motos moto)
    {
        Console.WriteLine("Cilindraje: " + moto.Cilindraje);
    }
}

public class Vehiculos
{
    public int Id = 0;
    public string Marca = "";
    public string Modelo = "";
    public string? Año;
}

public class Carros : Vehiculos
{
    public int numero_puertas = 0;
}

public class Motos : Vehiculos
{
    public decimal Cilindraje = 0m;
}

public class Personas
{
    public int Id = 0;
    public string Nombre = "";
    public List<Vehiculos>? Lvehiculos;
}