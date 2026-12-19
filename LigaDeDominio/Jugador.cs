using System;
using System.Collections.Generic;
using System.Text;

namespace LigaDeDominio
{
    public class Jugador
    {
      
            // Propiedades automáticas: guardan datos
            public string Nombre { get; set; }
            public int Jugadas { get; set; }
            public int Ganadas { get; set; }

            // Propiedades calculadas: no guardan nada, calculan cada vez que se leen
            public decimal Porcentaje
            {
                get
                {
                    if (Jugadas == 0)
                    {
                        return 0;                       // evita dividir entre cero
                    }
                    return Ganadas * 100m / Jugadas;
                }
            }

            public int Puntos
            {
                get
                {
                    int perdidas = Jugadas - Ganadas;
                    return Ganadas * 3 + perdidas * 1;
                }
            }

            public string Nivel
            {
                get
                {
                    return Porcentaje switch
                    {
                        >= 75m => "Leyenda",
                        >= 50m => "Bueno",
                        >= 25m => "Aprendiz",
                        _ => "Novato"
                    };
                }
            }
        
    }
}
