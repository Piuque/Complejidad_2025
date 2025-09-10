
using System;
using System.Collections.Generic;


namespace P2_Complej
{
	public class ArbolGeneral<T>
	{	private T  dato;
		private List<ArbolGeneral<T>> hijos;
		
		public ArbolGeneral(T d)
		{this.dato = d;
			this.hijos = new List<ArbolGeneral<T>>();
		}
		public T GetDato(){
			return dato;
		}
		public void AgregarHijo(ArbolGeneral<T> hijo)
    	{
        hijos.Add(hijo);
    	}
		public int Cantidad(){
			return hijos.Count;
		}
		public List<ArbolGeneral<T>> GetHijos(){
			return hijos;
		}
		public bool EsHoja(){
		return hijos.Count == 0;
		}
	}
}
