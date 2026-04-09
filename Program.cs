using System;

class Pessoa
{
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }

    public void apresentar()
    {
        Console.WriteLine($"Olá, meu nome é {Nome} e tenho {Idade} anos.");
    }
}

// ====================== CLASSE CARRO (5 atributos) ======================
class Carro
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string Cor { get; set; } = string.Empty;
    public double Preco { get; set; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"🚗 Carro: {Marca} {Modelo} ({Ano})");
        Console.WriteLine($"   Cor: {Cor}");
        Console.WriteLine($"   Preço: R$ {Preco:F2}");
        Console.WriteLine("   -------------------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Exemplos de Orientação a Objetos ===\n");

        // Pessoas
        Pessoa pessoa1 = new Pessoa();
        pessoa1.Nome = "Jaime";
        pessoa1.Idade = 34;
        pessoa1.apresentar();

        Pessoa pessoa2 = new Pessoa();
        pessoa2.Nome = "Guilherme";
        pessoa2.Idade = 36;
        pessoa2.apresentar();

        Console.WriteLine("\n=== Exemplos de Carros ===\n");

        // Carros
        Carro carro1 = new Carro();
        carro1.Marca = "Toyota";
        carro1.Modelo = "Corolla";
        carro1.Ano = 2023;
        carro1.Cor = "Prata";
        carro1.Preco = 125900.00;
        carro1.ExibirInformacoes();

        Carro carro2 = new Carro();
        carro2.Marca = "Honda";
        carro2.Modelo = "Civic";
        carro2.Ano = 2024;
        carro2.Cor = "Preto";
        carro2.Preco = 148000.00;
        carro2.ExibirInformacoes();
    }
}