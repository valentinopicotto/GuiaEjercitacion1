using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_2026
{
    internal class EjercicioA
    {

        // Ejercicio A1
        //¿Cuál es la diferencia principal entre  private y protected?
        //A) private solo es accesible dentro de la clase; protected también es accesible en las subclases.

        //Ejercicio A2 
        //¿Qué ocurre si una clase concreta hereda de una clase abstracta y NO implementa todos sus métodos abstractos?
        //c) La subclase también debe declararse como abstract, o el compilador da error.

        //Ejercicio A3
        //¿Cuántas clases puede heredar una clase en C# mediante : NombreClase?
        //c) Solo una clase base (herencia simple).

        //Ejercicio A4
        //¿Cuál es la diferencia entre un método virtual y uno abstract?
        //a) virtual tiene implementación y permite override; abstract no tiene cuerpo y lo exige.

        //ejercicio A5
        //¿Cuántas interfaces puede implementar una clase en C#?
        //c) Ilimitadas — una clase puede firmar tantos contratos como necesite.

        //ejercicio A6
        //¿Qué hace exactamente el operador is en C#?
        //b) Verifica si un objeto es de cierto tipo o implementa una interfaz en tiempo de ejecución.

        //Ejercicio A7
        //¿Qué sucede si intentás escribir new Vehiculo() siendo Vehiculo una clase abstracta?
        //d) Error de compilación — las clases abstractas no pueden instanciarse directamente.

        //EjercicioA8
        //¿Qué método Presentarse() ejecuta el siguiente código si Alumno hereda de Persona con override?
        //b) El de Alumno, porque el objeto real en memoria es un Alumno.

        //Ejercicio A9
        //Una clase tiene un campo declarado como private int edad. ¿Cuál de estas afirmaciones es CORRECTA?
        // b) Solo la misma clase puede acceder a edad directamente.

        //EjercicioA10
        //¿Qué hace : base(nombre, edad) en el constructor de una subclase?
        //c) Llama al constructor de la clase padre pasando los parámetros, antes de ejecutar el cuerpo del constructor hijo.






    }
}
