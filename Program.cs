using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Xml;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Gerador de Senhas ===");

        int size = LerInteiro("Digite o tamanho da senha (mínimo 4 caracteres): ", min: 4, max: 256);
        bool includeNumbers = LerSimNao("Incluir números? (s/n): ");
        bool includeSymbols = LerSimNao("Incluir símbolos? (s/n): ");

        string senha = GerarSenha(size, includeNumbers, includeSymbols);
        Console.WriteLine($"\nSenha gerada: {senha}");
    }

    static int LerInteiro(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out int valor) && valor >= min && valor <= max)
                return valor;

            Console.WriteLine($"Valor inválido. Digite um número entre {min} e {max}");
        }
    }

    static bool LerSimNao(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var resp = (Console.ReadLine() ?? "").Trim().ToLower();
            if (resp == "s" || resp == "sim") return true;
            if (resp == "n" || resp == "nao" || resp == "nao") return false;
            Console.WriteLine("Digite 's' para sim ou 'n' para não");
        }
    }

    static string GerarSenha(int size, bool includeNumbers, bool includeSymbols) {
        const string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string numbers = "0123456789";
        const string symbols = "!@#$%^&*()-_=+[]{};:,.<>?";

        var pool = new List<char>(letters);
        var obrigatorios = new List<char>();

        //garante pelo menos 1 de cada conjunto escolhido
        obrigatorios.Add(Escolher(letters));
        if (includeNumbers) { pool.AddRange(numbers); obrigatorios.Add(Escolher(numbers)); }
        if (includeSymbols) { pool.AddRange(symbols); obrigatorios.Add(Escolher(symbols)); }

        var password = new char[size];
        int i = 0;

                foreach (var c in obrigatorios)
        {
            if (i >= size) break;
            password[i++] = c;
        }

        for (; i < size; i++)
        {
            password[i] = Escolher(pool);
        }

        Embaralhar(password);
        return new string(password);
    }

    static char Escolher(string fonte) => fonte[RandomNumberGenerator.GetInt32(fonte.Length)];
    static char Escolher(IList<char> fonte) => fonte[RandomNumberGenerator.GetInt32(fonte.Count)];

    static void Embaralhar(char[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}