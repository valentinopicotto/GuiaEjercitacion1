using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_2026
{
    // ============================================
    // SECCIÓN E — Sistema de Veterinaria
    // ============================================

    public interface IVacunable
    {
        bool EstaVacunado { get; }
        void Vacunar(string vacuna);
    }

    public interface IEntrenable
    {
        int NivelEntrenamiento { get; }
        void Entrenar(string ejercicio);
    }

    public abstract class Animal
    {
        public string Nombre { get; private set; }
        public string Especie { get; private set; }

        public Animal(string nombre, string especie)
        {
            Nombre = nombre;
            Especie = especie;
        }

        public abstract void Hablar();

        public virtual void Descripcion()
        {
            Console.WriteLine("Animal: " + Nombre + " | Especie: " + Especie);
        }
    }

    public class Perro : Animal, IVacunable, IEntrenable
    {
        public bool EstaVacunado { get; private set; }
        public int NivelEntrenamiento { get; private set; }

        public Perro(string nombre) : base(nombre, "Perro")
        {
            EstaVacunado = false;
            NivelEntrenamiento = 0;
        }

        public override void Hablar()
        {
            Console.WriteLine(Nombre + " dice: Guau!");
        }

        public void Vacunar(string vacuna)
        {
            EstaVacunado = true;
            Console.WriteLine(Nombre + " fue vacunado con " + vacuna);
        }

        public void Entrenar(string ejercicio)
        {
            NivelEntrenamiento++;
            Console.WriteLine(Nombre + " entrenó: " + ejercicio +
                " | Nivel: " + NivelEntrenamiento);
        }
    }

    public class Gato : Animal, IVacunable
    {
        public bool EstaVacunado { get; private set; }

        public Gato(string nombre) : base(nombre, "Gato")
        {
            EstaVacunado = false;
        }

        public override void Hablar()
        {
            Console.WriteLine(Nombre + " dice: Miau!");
        }

        public void Vacunar(string vacuna)
        {
            EstaVacunado = true;
            Console.WriteLine(Nombre + " fue vacunado con " + vacuna);
        }
    }

    public class Veterinaria
    {
        private List<Animal> pacientes = new List<Animal>();

        public void AgregarAnimal(Animal a)
        {
            pacientes.Add(a);
            Console.WriteLine(a.Nombre + " agregado a la veterinaria.");
        }

        public void MostrarPacientes()
        {
            Console.WriteLine("\n--- Pacientes ---");
            foreach (Animal a in pacientes)
            {
                a.Descripcion();
                a.Hablar();
            }
        }

        public void VacunarTodos(string vacuna)
        {
            Console.WriteLine("\n--- Vacunando a todos ---");
            foreach (Animal a in pacientes)
            {
                if (a is IVacunable)
                {
                    IVacunable v = (IVacunable)a;
                    v.Vacunar(vacuna);
                }
            }
        }
    }
}
