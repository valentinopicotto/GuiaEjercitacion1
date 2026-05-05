using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_2026
{
    internal class Ejercicio_B
    {
        //EJ B1
        // Clase abstracta y polimorfismo
        //¿Qué imprime?:
        //Imprime: Color: Rojo Area: 78.5
        //Color: Azul Area: 16
        //¿Por que? Aunque estén declaradas como Figura, cada objeto usa su propia implementación.
        //Entonces cada figura calcula su área según lo que realmente es.

        //EJB2
        //Lista polimórfica con interfaz
        //imprime:Rex dice: guau!
        //misi dice: miau!
        //bobi dice: guau!
        //¿Podría existir un objeto Animal en la lista? ¿Por qué?:
        //No, no podría.
        //Porque la lista es de tipo ISonido y Animal no implementa esa interfaz.
        //Entonces el compilador no te deja agregarlo, ya que no tiene el método HacerSonido().

        //EJB3
        //virtual y override — polimorfismo de herencia
        //Imprime:
        //Ford: Nafta
        //Toyota: Diesel
        //Tesla: Electrico
        //¿Qué pasaría si quitás override de Auto.TipoMotor()?:
        //lo que pasaria es que se imprimiria "nafta" en vez de "diesel" ya que usa el metodo de vehiculo y no de auto.


    }
}
