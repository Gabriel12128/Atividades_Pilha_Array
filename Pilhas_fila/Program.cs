using System;
using System.Linq;
using System.Collections.Generic;

namespace Pilhas_fila
{
    public class Program()
    {
        static void Main(string[] args)
        {
            /*List<string> inimigos = new List<string>();
            inimigos.Add("goku black");
            inimigos.Add("meruem");
            inimigos.Add("pitou");
            inimigos.Add("hisoka");
            inimigos.Add("bills");

            Console.WriteLine("Total: " + inimigos.Count);


            string primeiro = inimigos[0];

            Console.WriteLine("Antes de remover: " + primeiro);


            inimigos.Remove(primeiro);

            foreach (string inimigo in inimigos)
            {
                Console.WriteLine(inimigo);
            }
            */

            //Program.StackInverter();
            Program.StackParenteses();
        }


        
        public void ArrayJogosFavoritos()
        {

            string[] Jogos = new string[] { "outlast", "resident evil 4", "Super mario world", "Super mario bros 3" };

            for (int i = 0; i < Jogos.Length; i++)
            {
                Console.WriteLine(Jogos[i]);
            }
        
        }

        public void ArrayOrdemNumeros()
        {
            int[] numeros = new int[] { 6, 3, 10, 38 };
            int maior = numeros[0];

            for (int i = 1;i < numeros.Length;i++)
            {
                if(numeros[i] > maior) maior = numeros[i];
            }

            Console.WriteLine("O maior é: " + maior);
        }

        public void ArrayInverterNUmeros()
        {
            int[] numeros = new int[] { 1,2,3,4,5 };

            Array.Reverse(numeros);

            foreach (int n in numeros)
            {
                Console.WriteLine(n);
            }
        }

        public static void ListaInventario()
        {
            List<string> inventario = new List<string>();
            inventario.Add("espada");
            inventario.Add("escudo");
            inventario.Add("arco");
            inventario.Add("lança");
            inventario.Add("clava");
            inventario.Remove("escudo");

            foreach(string n in inventario)
            { 
                Console.WriteLine(n); 
            }
        }

        public static void ListaHighScore()
        {
            List<int> Score = new List<int>() { 1, 2, 3, 4, 5 };
            Score.Sort();
            Score.Reverse();
            foreach (int n in Score)
            {
                Console.WriteLine(n);
            }
        }
           
        public static void StackInverter()
        {
            Stack<char> letras = new Stack<char>();
            letras.Push('j');
            letras.Push('o');
            letras.Push('g');
            letras.Push('o');
            letras.Push('s');

            letras.Reverse();

            foreach(char l in letras)
            {
                Console.Write(l);
            }

        }

        public static void StackParenteses()
        {
            Stack<char> parenteses = new Stack<char>();
           
            parenteses.Push(')');
            parenteses.Push(')');
            parenteses.Push(')');
            parenteses.Push(')');
            parenteses.Push('(');
            parenteses.Push('(');
            parenteses.Push('(');
            parenteses.Push('(');

            parenteses.Pop();
            parenteses.Pop();
            parenteses.Pop();
            parenteses.Pop();
            parenteses.Pop();
            parenteses.Pop();
            parenteses.Pop();
            parenteses.Pop();

            foreach (char p in parenteses)
            {
                Console.Write(p);
            }

        }




    }
}

   



