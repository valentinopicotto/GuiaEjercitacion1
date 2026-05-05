using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Veterinaria vet = new Veterinaria();

            Perro p1 = new Perro("Rex");
            Perro p2 = new Perro("Bobi");
            Gato g1 = new Gato("Misi");

            vet.AgregarAnimal(p1);
            vet.AgregarAnimal(p2);
            vet.AgregarAnimal(g1);

            vet.MostrarPacientes();
            vet.VacunarTodos("Antirrábica");

            p1.Entrenar("Sentarse");
            p1.Entrenar("Dar la pata");
            p2.Entrenar("Buscar pelota");
            Console.ReadKey();
        }
    }
}
