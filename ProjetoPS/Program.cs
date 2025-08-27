using System;
using System.Collections.Generic;
using System.IO;

namespace ProjetoPS
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Digite o caminho da pasta: ");
            string caminhoPasta = Console.ReadLine();

            string[] pasta = Directory.GetDirectories(caminhoPasta);
            List<string> pastasRe = new List<string>(pasta);

            List<string> nomesRenomeados = new List<string>();
          
            while (pastasRe.Count > 0)
            {
                string pastaAtual = pastasRe[0];
                pastasRe.RemoveAt(0);

                string nomePasta = Path.GetFileName(pastaAtual);
                string[] linha = nomePasta.Split('-');

                List<string> partes = new List<string>(linha);
                partes.RemoveAt(0);
                partes.RemoveAt(0);

                for(int i = 0; i < partes.Count; i++)
                {
                    string nome = partes[i];
                    if (nome.Length > 0)
                    {
                        partes[i] = char.ToUpper(nome[0]) + nome.Substring(1).ToLower();
                    }
                }

                string novoNome = string.Join(" ", partes);
                string caminhoNovo = Path.Combine(caminhoPasta, novoNome);

                if (Directory.Exists(caminhoNovo))
                {
                    Console.WriteLine($"Pasta já existente, pulando: {caminhoNovo}");
                    nomesRenomeados.Add(novoNome);
                    continue;
                }


                Directory.Move(pastaAtual, caminhoNovo);

                nomesRenomeados.Add(novoNome);

            }
            nomesRenomeados.Sort();

            string caminhoArquivo = Path.Combine(caminhoPasta, "Todos_Nomes.txt");

            using (StreamWriter sw = new StreamWriter(caminhoArquivo))
            {
                foreach(string nome in nomesRenomeados)
                {
                    sw.WriteLine(nome);
                }
            }

            Console.WriteLine();

            Console.WriteLine("Todos nomes foram salvos em ");
            Console.WriteLine(caminhoArquivo);
            Console.WriteLine();
        }
    }
}
