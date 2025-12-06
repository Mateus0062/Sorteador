using System;
using System.Collections.Generic;

public class Program
{   
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public bool JaSorteou { get; set; }
    }

    public class Nomes
    {
        public string? nomeLista { get; set; }
        public bool JaFoiSorteado { get; set; }
    }

    public static void Main(string[] args)
    {

        List<Nomes> listaDeNomes = new List<Nomes>();

        User user = new User
        {
            Id = 1,
            Username = "usuario1",
            Email = "email@gmail.com",
            Password = "senha123",
            JaSorteou = false
        };

        Random r = new Random();

        int op = -1;

        while (op != 0)
        {
            Console.WriteLine("\n--- Sistema de Sorteio ---");
            Console.WriteLine($"Usuário atual: {user.Username}. Já sorteou: {(user.JaSorteou ? "Sim" : "Não")}");
            Console.WriteLine($"Nomes disponíveis para sorteio: {listaDeNomes.Count(n => !n.JaFoiSorteado)} de {listaDeNomes.Count}");
            Console.WriteLine("1. Adicionar Nome à Lista");
            Console.WriteLine("2. Realizar Sorteio");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    AdicionarNome(listaDeNomes);
                    break;
                case 2:
                    RealizarSorteio(user, listaDeNomes, r);
                    break;
                case 0:
                    Console.WriteLine("Encerrando a aplicação");
                    break;
                default:
                    Console.WriteLine("Opção nao reconhecida");
                    break;
            }
        }
    }

    public static void AdicionarNome(List<Nomes> listadeNomes)
    {
        string NomeAdc;
        int op = 1;
        
        while (op == 1)
        {
            Console.WriteLine("Digite o nome para ser adicionado à lista");
            NomeAdc = Console.ReadLine();
            listadeNomes.Add(new Nomes { nomeLista = NomeAdc, JaFoiSorteado = false });

            Console.WriteLine("Deseja adicionar um outro nome à lista? (Digite 1 para adicionar. Digite qualquer tecla para sair)");
            op = int.Parse(Console.ReadLine());

            if (op != 1)
            {
                op = 0;
                break;
            }
        }
    }

    public static void RealizarSorteio(User user, List<Nomes> listaDeNomes, Random random)
    {
        if (user.JaSorteou)
        {
            Console.WriteLine($"O usuário '{user.Username}' já realizou o sorteio.");
            return;
        }

        if (listaDeNomes.Count == 0)
        {
            Console.WriteLine("Não há nomes disponíveis para sortear");
            return;
        }

        int indiceSorteio = random.Next(0, listaDeNomes.Count);

        Nomes nomeSorteado = listaDeNomes[indiceSorteio];

        nomeSorteado.JaFoiSorteado = true;
        user.JaSorteou = true;

        Console.WriteLine($"O usuário {user.Username} Sorteou o nome: {nomeSorteado.nomeLista}");
    }
}