using System;

namespace Proyecto_Final_Homerun_stats
{
    public class Jugador
    {
        // Propiedades de la entidad
        public string Nombre { get; set; }
        public string Posicion { get; set; }
        public int TurnosAlBate { get; set; }
        public int Hits { get; set; }
        public int Dobles { get; set; }
        public int Triples { get; set; }
        public int HomeRuns { get; set; }
        public int Ponches { get; set; }
        public string FotoUrl { get; set; }

        // Constructor vacío
        public Jugador() { }

        
        public Jugador(string nombre, string posicion, int turnos = 0, int hits = 0, int dobles = 0, int triples = 0, int homeRuns = 0, int ponches = 0, string fotoUrl = "")
        {
            Nombre = nombre;
            Posicion = posicion;
            TurnosAlBate = turnos;
            Hits = hits;
            Dobles = dobles;
            Triples = triples;
            HomeRuns = homeRuns;
            Ponches = ponches;
            FotoUrl = fotoUrl;
        }

        
        public double CalcularPromedio()
        {
            if (TurnosAlBate == 0) return 0.000;
            return (double)Hits / TurnosAlBate;
        }

        
        public double CalcularPuntajeMVP()
        {
            if (TurnosAlBate == 0 && Ponches > 0)
            {
                
                return Ponches * 2.0;
            }

            double avg = CalcularPromedio();

            
            if (avg < 0.250 || HomeRuns < 6)
            {
                return 0; // Descalificado
            }

            // Fórmula de ponderación: Impulsada por AVG, Hits extra bases y HRs
            return (avg * 100) + (Hits * 1) + (Dobles * 2) + (Triples * 2) + (HomeRuns * 5);
        }
    }
}