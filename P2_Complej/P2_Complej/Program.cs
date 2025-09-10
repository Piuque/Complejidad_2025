
using System;
using System.Collections.Generic;

namespace P2_Complej
{
	class Program
	{
		public static void Main(string[] args)
		{
			ArbolGeneral<Compuesto> raiz = new ArbolGeneral<Compuesto>(null);
			
			ArbolGeneral<Compuesto> nodo1 = new ArbolGeneral<Compuesto>(new Compuesto(10 , "Soft"));
			ArbolGeneral<Compuesto> nodo1_1 = new ArbolGeneral<Compuesto>(new Compuesto(10 , "Soft"));
			ArbolGeneral<Compuesto> nodo1_1_2 = new ArbolGeneral<Compuesto>(new Compuesto(30 , "Hard"));
			raiz.AgregarHijo(nodo1);
			nodo1.AgregarHijo(nodo1_1);
			nodo1_1.AgregarHijo(nodo1_1_2);
			
			ArbolGeneral<Compuesto> nodo2 = new ArbolGeneral<Compuesto>(new Compuesto(20 , "Hard"));
			ArbolGeneral<Compuesto> nodo2_1 = new ArbolGeneral<Compuesto>(new Compuesto(30, "Hard"));
			raiz.AgregarHijo(nodo2);
			nodo2.AgregarHijo(nodo2_1);
			
			ArbolGeneral<Compuesto> nodo3 = new ArbolGeneral<Compuesto>(new Compuesto(20, "Hard"));
        	ArbolGeneral<Compuesto> nodo3_1 = new ArbolGeneral<Compuesto>(new Compuesto(15, "Med"));
        	ArbolGeneral<Compuesto> nodo3_1_2 = new ArbolGeneral<Compuesto>(new Compuesto(15, "Med"));
			raiz.AgregarHijo(nodo3);
			nodo3.AgregarHijo(nodo3_1);
			nodo3_1.AgregarHijo(nodo3_1_2);
			
        	ArbolGeneral<Compuesto> nodo4 = new ArbolGeneral<Compuesto>(new Compuesto(35, "Hard"));
            ArbolGeneral<Compuesto> nodo4_1 = new ArbolGeneral<Compuesto>(new Compuesto(15, "Soft"));
			raiz.AgregarHijo(nodo4);
			nodo4.AgregarHijo(nodo4_1);
			
			Estrategia est = new Estrategia();
			
			
			var resultado = est.MejorEstrategia(raiz);

				Console.WriteLine("Lista devuelta al Main:");
				foreach (var item in resultado)
				{
				    Console.WriteLine(item);  // acá sí usa tu ToString() de Compuesto
				}



		
			
            
            Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	}
}