using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MonteAFrase
{
    public class Mesa
    {
        static private Mesa instancia;
        public Mesa() { }
        public static Mesa Instancia => instancia ??= new Mesa();
        public int altura = 18;
        public int largura = 100;
        public char[,] mesa;
        public char[] seq;
        public char[] simbolos;
        public static char[] ordem1 = new char[] { 'R', 'L', 'G', 'X', 'Q', 'C', 'T', 'N' };
        public static char[] ordem2=  new char[] { 'F', 'D', 'H', 'S', 'B', 'Z', 'P', 'M'};
        public List<Cartas> listacartas;
        public List<int> esconde = [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0];
        public int y = 1;
        public string frase1 = string.Join(" ",ordem1);
        public string frase2 = string.Join(" ",ordem2);
        public string mao1 = string.Join(" ", Menu.Instancia.player1.deck);
        public string mao2 = string.Join(" ",Menu.Instancia.player2.deck);

        public void SetValores()
        {
            seq = new char[] { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' };
            simbolos = new char[] { 'F', 'R', 'G', 'H', 'B', 'Q', 'T', 'P', 'M', 'N', 'C', 'Z', 'S', 'X', 'L', 'D'};
        }
        public void IniciarMesa()
        {

            Console.SetCursorPosition(0, 0);
            Console.Write($"""
                                                                                                              -----
                                                                                                              | {seq[0]} | - 1
                                                                                                              | {seq[1]} | - 2
                                                                                                              | {seq[2]} | - 3
                                                                                                              | {seq[3]} | - 4
                                                                                                              | {seq[4]} | - 5
                                                                                                              | {seq[5]} | - 6
                                                                                                              | {seq[6]} | - 7
                                                                                                              | {seq[7]} | - 8
                                                                                                              | {seq[8]} | - 9
                                                                                                              | {seq[9]} | - 10
                                                                                                              | {seq[10]} | - 11
                                                                                                              | {seq[11]} | - 12
                                                                                                              | {seq[12]} | - 13
                                                                                                              | {seq[13]} | - 14
                                                                                                              | {seq[14]} | - 15
                                                                                                              | {seq[15]} | - 16
                                                                                                              -----
            """);
            Console.SetCursorPosition(0, 0);
            Console.Write($"""
                Player 1: {Menu.Instancia.player1.nome}
                Mão:      {mao1}
                Pontos1:  {Menu.Instancia.player1.pontos}


                Player 2: {Menu.Instancia.player2.nome}
                Mão:      {mao2}
                Pontos2:  {Menu.Instancia.player2.pontos}
                """);
        }



        public void DesenharMesa()
        {

            
            //Console.SetCursorPosition(0, 0);
            /*for (int y = 0; y < altura; y++)
            {
                for (int x = 0; x < largura; x++)
                {
                    Console.Write(mesa[x, y]);
                }
                Console.WriteLine();
            }*/
        }
        public void CriarCartas()
        {
            int y = 1;
            listacartas = new List<Cartas>();
            for (int i = 0; i < simbolos.Length - 1; i++)
            {
                Cartas cartas = new Cartas(simbolos[i], 100, y);
                listacartas.Add(cartas);
                y++;
            }
        }

        public void Jogador1()
        {
            Console.SetCursorPosition(0, 20);
            Console.WriteLine($"{Menu.Instancia.player1.nome} sua vez!");
            Console.WriteLine();
            string tecla = Console.ReadLine();
            switch (tecla)
            {
                case "1":
                    seq[0] = simbolos[0];
                    Menu.Instancia.player1.deck.Add(simbolos[0]);
                    break;
                case "2":
                    seq[1] = simbolos[1];
                    Menu.Instancia.player1.deck.Add(simbolos[1]);
                    break;
                case "3":
                    seq[2] = simbolos[2];
                    Menu.Instancia.player1.deck.Add(simbolos[2]);
                    break;
                case "4":
                    seq[3] = simbolos[3];
                    Menu.Instancia.player1.deck.Add(simbolos[3]);
                    break;
                case "5":
                    seq[4] = simbolos[4];
                    Menu.Instancia.player1.deck.Add(simbolos[4]);
                    break;
                case "6":
                    seq[5] = simbolos[5];
                    Menu.Instancia.player1.deck.Add(simbolos[5]);
                    break;
                case "7":
                    seq[6] = simbolos[6];
                    Menu.Instancia.player1.deck.Add(simbolos[6]);
                    break;
                case "8":
                    seq[7] = simbolos[7];
                    Menu.Instancia.player1.deck.Add(simbolos[7]);
                    break;
                case "9":
                    seq[8] = simbolos[8];
                    Menu.Instancia.player1.deck.Add(simbolos[8]);
                    break;
                case "10":
                    seq[9] = simbolos[9];
                    Menu.Instancia.player1.deck.Add(simbolos[9]);
                    break;
                case "11":
                    seq[10] = simbolos[10];
                    Menu.Instancia.player1.deck.Add(simbolos[10]);
                    break;
                case "12":
                    seq[11] = simbolos[11];
                    Menu.Instancia.player1.deck.Add(simbolos[11]);
                    break;
                case "13":
                    seq[12] = simbolos[12];
                    Menu.Instancia.player1.deck.Add(simbolos[12]);
                    break;
                case "14":
                    seq[13] = simbolos[13];
                    Menu.Instancia.player1.deck.Add(simbolos[13]);
                    break;
                case "15":
                    seq[14] = simbolos[14];
                    Menu.Instancia.player1.deck.Add(simbolos[14]);
                    break;
                case "16":
                    seq[15] = simbolos[15];
                    Menu.Instancia.player1.deck.Add(simbolos[15]);
                    break;
                default:
                    Console.WriteLine("ERRADO");
                    break;
            }
            Console.Clear();
            IniciarMesa();
        }
        public void Jogador2()
        {
            Console.SetCursorPosition(0, 20);
            Console.WriteLine($"{Menu.Instancia.player2.nome} sua vez!");
            Console.WriteLine();
            string tecla = Console.ReadLine();
            switch (tecla)
            {
                case "1":
                    seq[0] = simbolos[0];
                    Menu.Instancia.player2.deck.Add(simbolos[0]);
                    break;
                case "2":
                    seq[1] = simbolos[1];
                    Menu.Instancia.player2.deck.Add(simbolos[1]);
                    break;
                case "3":
                    seq[2] = simbolos[2];
                    Menu.Instancia.player2.deck.Add(simbolos[2]);
                    break;
                case "4":
                    seq[3] = simbolos[3];
                    Menu.Instancia.player2.deck.Add(simbolos[3]);
                    break;
                case "5":
                    seq[4] = simbolos[4];
                    Menu.Instancia.player2.deck.Add(simbolos[4]);
                    break;
                case "6":
                    seq[5] = simbolos[5];
                    Menu.Instancia.player2.deck.Add(simbolos[5]);
                    break;
                case "7":
                    seq[6] = simbolos[6];
                    Menu.Instancia.player2.deck.Add(simbolos[6]);
                    break;
                case "8":
                    seq[7] = simbolos[7];
                    Menu.Instancia.player2.deck.Add(simbolos[7]);
                    break;
                case "9":
                    seq[8] = simbolos[8];
                    Menu.Instancia.player2.deck.Add(simbolos[8]);
                    break;
                case "10":
                    seq[9] = simbolos[9];
                    Menu.Instancia.player2.deck.Add(simbolos[9]);
                    break;
                case "11":
                    seq[10] = simbolos[10];
                    Menu.Instancia.player2.deck.Add(simbolos[10]);
                    break;
                case "12":
                    seq[11] = simbolos[11];
                    Menu.Instancia.player2.deck.Add(simbolos[11]);
                    break;
                case "13":
                    seq[12] = simbolos[12];
                    Menu.Instancia.player2.deck.Add(simbolos[12]);
                    break;
                case "14":
                    seq[13] = simbolos[13];
                    Menu.Instancia.player2.deck.Add(simbolos[13]);
                    break;
                case "15":
                    seq[14] = simbolos[14];
                    Menu.Instancia.player2.deck.Add(simbolos[14]);
                    break;
                case "16":
                    seq[15] = simbolos[15];
                    Menu.Instancia.player2.deck.Add(simbolos[15]);
                    break;
                default:
                    Console.WriteLine("ERRADO");
                    break;
            }
            Console.Clear();
            IniciarMesa();
        }
    }
}

