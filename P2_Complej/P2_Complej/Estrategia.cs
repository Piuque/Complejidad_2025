
using System;
using System.Collections.Generic;

namespace P2_Complej
{
	
	public class Estrategia
	{
		/*
		public List<Compuesto> MejorEstrategia (ArbolGeneral<Compuesto> arbol)
		{	float result = 0;
			List<Compuesto> camino = new List<Compuesto>();
			camino.Add(arbol.GetDato());
			
			
			if(arbol.EsHoja()){
			 	return camino;
			}
			else{
			foreach (var hijo in arbol.GetHijos()) {
				result =+ Calculo(hijo.GetDato());
				List<Compuesto> subcamino = MejorEstrategia(hijo);
				
				camino.AddRange(subcamino);
				
				
				}}
			
			Console.WriteLine(result);
			return camino;
			
		}*/
		
		
    public List<Compuesto> MejorEstrategia(ArbolGeneral<Compuesto> arbol)
    {
        
        List<Compuesto> camino = new List<Compuesto>();
        camino.Add(arbol.GetDato());

       
        if (arbol.EsHoja())
        {
            return camino;
        }

        // Variables para guardar el mejor resultado
       
        float mejorResultado = float.MinValue;  // si querés el mínimo poné float.MaxValue

        // Recorro los hijos
        foreach (var hijo in arbol.GetHijos())
        {
           
            List<Compuesto> subCamino = MejorEstrategia(hijo);

            float resultadoActual = 0;
           
            resultadoActual += Calculo(hijo);
            

            // Comparo con el mejor resultado encontrado hasta ahora
            if (resultadoActual > mejorResultado)   // < si querés mínimo
            {
                mejorResultado = resultadoActual;
           
            }
        }

     
            camino.AddRange(subCamino);
        
        Console.WriteLine("Resultado del mejor camino desde este nodo: " + mejorResultado);

        return camino;
    }
		
		
		public float Calculo(Compuesto c){
			float valor = 0;
			if (c == null)   // si el compuesto no existe, devuelvo 0
        	return 0;
			 valor = 0;
			if (c.GetTipo() == "Soft"){
				 valor = 0;
			}
			if (c.GetTipo() == "Med"){
				 valor =(float)(c.GetVueltas()*0.4);
			}
			if (c.GetTipo() == "Hard"){
				 valor =(float)(c.GetVueltas()*0.7);
			}
			return  valor;
		}
	}
}
