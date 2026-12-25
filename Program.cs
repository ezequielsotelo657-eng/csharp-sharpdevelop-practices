using System.Collections;
using System;

namespace terminal2027
{
	class Program
	{
		public static void Main(string[] args)
		{
			
			Terminal terminal = new Terminal("Parada Norte");
			
			int i = 0;
			
			while(i<3){
				Console.Write("====================  MENU DEL OPERARIO ================");
				
				Console.Write("Ingrese el codigo:");
				int codigo = int.Parse(Console.ReadLine());
				
				Console.Write("Ingrese la patente: ");
				string patente = Console.ReadLine();
				
				Console.Write("Ingrese el precio: ");
				int precio = int.Parse(Console.ReadLine());
				
				Console.Write("Ingrese el destino: ");
				string destino = Console.ReadLine();
				
				Console.Write("Ingrese cantidad de cupos libres en este micro: ");
				int cupoLibre = int.Parse(Console.ReadLine());
				
				Console.Write("Ingrese la duracion del viaje: ");
				int duracion = int.Parse(Console.ReadLine());
				
				Micro micro = new Micro(codigo,patente,precio,destino,cupoLibre,duracion);
				
				i++;
			}
			
			Console.ReadKey(true);
		}
	}
	class Terminal{
		//ATRIBUTOS
		private string nombre;
		public ArrayList lista_micros;
		
		
		//CONSTRUCTOR
		public Terminal(string nombre){
			this.nombre = nombre;
			this.lista_micros = new ArrayList();
		}
		
		//PROPIEDADES
		public string Nombre{
			set{this.nombre = value;}
			get{return this.nombre;}
		}
		
		//METODOS
		public void AgregarMicro(Micro micro){
			lista_micros.Add(micro);
		}
	}
	
	class Micro{
		//Atributos
		private int codigo;
		private string patente;
		private int precio;
		private string destino;
		private int cupoLibre;
		private int duracion;
		public ArrayList lista_pasajeros;
		
		
		//CONSTRUCTOR
		public Micro(int codigo, string patente, int precio,string destino,int cupoLibre,int duracion){
			this.codigo = codigo;
			this.patente = patente;
			this.precio = precio;
			this.destino = destino;
			this.cupoLibre = cupoLibre;
			this.duracion = duracion;
			this.lista_pasajeros = new ArrayList();
			
		}
		
		//PROPIEDADES
		public int Codigo{
			set{this.codigo = value;}
			get{return codigo;}
		}
		
		public string Patente{
			set{this.patente = value;}
			get{return patente;}
		}
		
		public int Precio{
			set{this.precio = value;}
			get{return precio;}
		}
		
		public string Destino{
			set{this.destino = value;}
			get{return destino;}
		}
		
		public int CCupoLibre{
			set{this.cupoLibre = value;}
			get{return cupoLibre;}
		}
		
		public int Duracion{
			set{this.duracion = value;}
			get{return duracion;}
		}
		
		//METODOS
	}
	
	class Pasajeros{
		//ATRIBUTOS
		private string apellido;
		private int dni;
		
		//CONSTRUCTOR
		public Pasajeros(string apellido,int dni){
			this.apellido = apellido;
			this.dni = dni;
		}
		//PROPIEDADES
		public string Apellido{
			set{this.apellido = value;}
			get{return apellido;}
		}
		
		public int Dni{
			set{this.dni = value;}
			get{return dni;}
		}
		
		
		//METODOS
		
	}
}