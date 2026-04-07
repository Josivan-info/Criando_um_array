using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;


namespace Criando_um_array
{
    internal class Program
    {
        static void Main(string[] args) {

            //Criando um array de Primeira Dimessao//

            int[] MeuArray1 = new int[3];
            MeuArray1 [0] = 1;
            MeuArray1 [1] = 10;
            MeuArray1 [2] = 100;
            Console.WriteLine(MeuArray1[0]);
            Console.WriteLine(MeuArray1[1]);
            Console.WriteLine(MeuArray1[2]);

            //usando o array para  acessa duas dimessao//

            string[,] MeuArray4 = new string[2, 3];
            MeuArray4[0, 0] = "1";
            MeuArray4[0, 1] = "2";
            MeuArray4[0, 2] = "3";
            MeuArray4[0, 0] = "11";
            MeuArray4[0, 1] = "12";
            MeuArray4[0, 2] = "13";

            Console.WriteLine(MeuArray4[0, 0]);
            Console.WriteLine(MeuArray4[0, 1]);
            Console.WriteLine(MeuArray4[0, 2]);


            Console.WriteLine(MeuArray4[1,0]);
            Console.WriteLine(MeuArray4[1,1]);
            Console.WriteLine(MeuArray4[1,2]);

            //OUTRAS MANEIRAS DE INICIALIZAR UM ARRAY DE DUAS DIMESSOES

            string[,] MeuArray5 = { { "1", "2", "3" } ,  {"11", "12" , "13"} };
            Console.Write(MeuArray5[0, 0]);

            Console.WriteLine(MeuArray5[0, 0]);
            Console.WriteLine(MeuArray5[0, 1]);
            Console.WriteLine(MeuArray5[0, 2]);


            Console.WriteLine(MeuArray5[1, 0]);
            Console.WriteLine(MeuArray5[1, 1]);
            Console.WriteLine(MeuArray5[1, 2]);

            string[,] MeuArray6 = new string[,] { { "1", "2", "3" }, { "11", "12", "13" } };

            Console.WriteLine(MeuArray6[0, 0]);
            Console.WriteLine(MeuArray6[0, 1]);
            Console.WriteLine(MeuArray6[0, 2]);


            Console.WriteLine(MeuArray6[1, 0]);
            Console.WriteLine(MeuArray6[1, 1]);
            Console.WriteLine(MeuArray6[1, 2]);
           
            // UMA FORMA DE VERIFICAR A QUANTIDADE DE ELEMENTOS NO ARRAY SERA DESSA FORMA !//

            int tamanho1 = MeuArray6.GetLength(0);
            int tamanho2 = MeuArray6.GetLength(1);
            Console.WriteLine("A primeira dimensao do MeuArray6 possui: " +  tamanho1 +  "  Elementos ");
            Console.WriteLine("A Segunda dimensao do MeuArray6  possui: " + tamanho2 +   "  Elementos ");
            
            Console.ReadKey();

        }




    }
}