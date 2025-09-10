
using System;

namespace P2_Complej
{
	
	public class Compuesto
	{	float vueltas;
		string tipo;
		
		public Compuesto(float v,string t)
		{this.vueltas = v;
		 this.tipo = t;
		}
		
		public float GetVueltas(){
			return vueltas;
		}
		public string GetTipo(){
			return tipo;
		}
		public override string ToString()
		{
		    return string.Format("[{0}, {1}]", vueltas, tipo);
		}

	}
}
