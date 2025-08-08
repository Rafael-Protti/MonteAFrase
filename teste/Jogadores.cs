using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonteAFrase
{
    public class Jogadores
    {
        public string nome;
        public int pontos;
        public int num_jogador;
        public List<char> deck = new List<char> {};
        public char cartas;
        public Jogadores(int num_jogador)
        { 
            this.num_jogador = num_jogador; 
            EscreverNome();
        }
        public void EscreverNome()
        {
            
            Console.Clear();
            Console.WriteLine($"Nome do jogador {num_jogador}:");
            nome = Console.ReadLine();
        }

        public void Escolha(char cartas)
        {
            deck.Add(cartas);
        }

        public void Array()
        {
            string mao = string.Join(" ",deck);
            Console.WriteLine(mao);
        }
    }
}
