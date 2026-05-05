using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_2026
{
    internal class EjercicioC
    {
        //Seccion c 
        //C1
        //codigo de problematica
        /*
         abstract class Forma
{
 public abstract double Calcular();
}
class Rectangulo : Forma
{
 public double Ancho { get; private set; }
 public double Alto { get; private set; }
 public Rectangulo(double ancho, double alto)
 {
 Ancho = ancho;
 Alto = alto;
 }
 public double Calcular() // ← algo está mal acá
 {
 return Ancho * Alto;
 }
}
         */
        //¿Cual es el error?:n El error esta en que a la hora de escribir la subclase falta la palbra clave "override", por que la funcion Calcular es abstracta, entoce si la subclase no contiene override el recompilador no lo reconoce.
        //¿Cómo se corrige?: public overrride double Calcular()
        //{....}


        //C2
        //Codigo de problematica
        /*
         class CuentaBancaria
{
 private decimal saldo;
 public CuentaBancaria(decimal saldoInicial)
 {
 saldo = saldoInicial;
 }
 public decimal ObtenerSaldo() { return saldo; }
}
class CuentaCorriente : CuentaBancaria
{
 public CuentaCorriente(decimal saldoInicial) : base(saldoInicial) {}
 public void Depositar(decimal monto)
 {
 saldo = saldo + monto; // ← algo está mal acá
 }
}

         */
        //¿Cuál es el error?: el error es que la subclase de cuentacorriente no puede entrar a la variable monto ya que esta declarada como private.
        //¿Cómo se corrige? (hay más de una forma válida): una posibilidad de corregir "private decimal saldo;" A "PROTECTED decimal saldo;" 


        // C3
        /*
         interface IGuardable
{
 void Guardar();
 void Cargar();
 bool EstaGuardado();
        }
class Documento : IGuardable
{
 public string Titulo { get; private set; }
 public Documento(string titulo) { Titulo = titulo; }
 public void Guardar()
 {
 Console.WriteLine(Titulo + " guardado.");
 }
 // fin de la clase
}
         */
        //¿Cual es el error?el error esta en que Iguardable contiene guardar(), cargar() y Estaguardado(), lo cual la funcion solamente llama a Gardar().
        //¿Qué necesita agregar Documento para compilar?: lo que se encesita es crear dos funciones que llamen al metodo Cargar() y Estaguardado()
        //




    }
}
