using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonteAFrase
{
    public class Menu
    {
        static private Menu instancia;
        private Menu(){}
        public static Menu Instancia => instancia ??= new Menu();
        public Jogadores player1;
        public Jogadores player2;
        public void MenuPrincipal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("""
                 NOME   DO   JOGO


                 Jogar     [E]
                 Créditos  [C]
                 Sair      [S]
                """);
            Console.ResetColor();
            Botoes();
        }

        public void Botoes()
        {
            var botao = Console.ReadKey(true).Key;
            switch (botao)
            {
                case ConsoleKey.E:
                    Jogar();
                    break;
                case ConsoleKey.S:
                    Sair();
                    break;
                case ConsoleKey.C:
                    Creditos();
                    break;
            }
        }

        public void Jogar()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            player1 = new Jogadores(1);
            Console.ForegroundColor = ConsoleColor.Red;
            player2 = new Jogadores(2);
            Console.ResetColor ();
            Console.Clear();
            MostrarSequencia();
            bool jogando = true;
            Mesa.Instancia.SetValores();
            Mesa.Instancia.IniciarMesa();
            while (jogando)
            {
                Console.SetCursorPosition(0, 0);
                Mesa.Instancia.Jogador1();
                Mesa.Instancia.Jogador2();
            }
        }

        public void MostrarSequencia()
        {
            Console.WriteLine($"{player2.nome}, não olhe para a tela!");
            Console.WriteLine($"{player1.nome}, decore a ordem:");
            Console.WriteLine();
            Console.WriteLine("Aperte qualquer tecla quando estiverem prontos.");
            Console.WriteLine();
            Console.ReadKey(true);
            Console.Write(Mesa.Instancia.frase2);
            Console.WriteLine();
            Console.WriteLine("Aperte qualquer tecla para continuar.");
            Console.ReadKey(true);
            Console.Clear();
            Console.WriteLine($"{player1.nome}, não olhe para a tela!");
            Console.WriteLine($"{player2.nome}, decore a ordem:");
            Console.WriteLine();
            Console.WriteLine("Aperte qualquer tecla quando estiverem prontos.");
            Console.WriteLine();
            Console.ReadKey(true);
            Console.Write(Mesa.Instancia.frase1);
            Console.WriteLine();
            Console.WriteLine("Aperte qualquer tecla para continuar.");
            Console.ReadKey(true);
            Console.Clear();
        }

        public void Creditos()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("""
                SENAC SÃO CARLOS - SP 
                PROGRAMAÇÃO DE JOGOS DIGITAIS - GAMEJAM UC4:
                """);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Criadores:");
            Console.Write("\x1b[38;2;128;186;212m");
            Console.WriteLine(" -> Gustavo");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" -> Protti");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Agradecimentos especiais: -> NICOLAS CAGE");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Aperta uma tecla para voltar.");
            Console.ReadKey(true);
            MenuPrincipal();
        }

        public void Sair()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Obrigado por jogar!");
            Console.ResetColor();
        }
    }
    
}
