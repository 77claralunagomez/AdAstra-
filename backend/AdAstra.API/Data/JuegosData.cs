using AdAstra.Core.Models;

namespace AdAstra.Infrastructure.Data
{
    public static class JuegosData
    {
        public static List<Juego> Juegos = new List<Juego>
        {
            // ============================
            // SECCIÓN 1 — 5 AÑOS
            // ============================

            // Matemática
            new Juego { JuegoId = 1, Titulo = "Números del 0 al 10", Categoria = "Matemática", Tema = "Numeración", SeccionEdadId = 5 },
            new Juego { JuegoId = 2, Titulo = "Números del 10 al 20", Categoria = "Matemática", Tema = "Numeración", SeccionEdadId = 5 },
            new Juego { JuegoId = 3, Titulo = "Muchos y Pocos", Categoria = "Matemática", Tema = "Cantidad", SeccionEdadId = 5 },
            new Juego { JuegoId = 4, Titulo = "Sumas Visuales Básicas", Categoria = "Matemática", Tema = "Sumas", SeccionEdadId = 5 },

            // Lengua
            new Juego { JuegoId = 5, Titulo = "Vocales A E I O U", Categoria = "Lengua", Tema = "Vocales", SeccionEdadId = 5 },
            new Juego { JuegoId = 6, Titulo = "Consonantes M, P, L, S, T", Categoria = "Lengua", Tema = "Consonantes", SeccionEdadId = 5 },
            new Juego { JuegoId = 7, Titulo = "Formar Sílabas", Categoria = "Lengua", Tema = "Sílabas", SeccionEdadId = 5 },
            new Juego { JuegoId = 8, Titulo = "Letras de tu Nombre", Categoria = "Lengua", Tema = "Nombre", SeccionEdadId = 5 },


            // ============================
            // SECCIÓN 2 — 6 AÑOS (PRIMER GRADO)
            // ============================

            // Matemática
            new Juego { JuegoId = 9, Titulo = "Numeración 1–100", Categoria = "Matemática", Tema = "Numeración", SeccionEdadId = 6 },
            new Juego { JuegoId = 10, Titulo = "Sumas Simples", Categoria = "Matemática", Tema = "Sumas", SeccionEdadId = 6 },
            new Juego { JuegoId = 11, Titulo = "Restas Simples", Categoria = "Matemática", Tema = "Restas", SeccionEdadId = 6 },
            new Juego { JuegoId = 12, Titulo = "Problemas Cortos", Categoria = "Matemática", Tema = "Problemas", SeccionEdadId = 6 },
            new Juego { JuegoId = 13, Titulo = "Mayor, Menor e Igual", Categoria = "Matemática", Tema = "Comparación", SeccionEdadId = 6 },
            new Juego { JuegoId = 14, Titulo = "Ordenar Números", Categoria = "Matemática", Tema = "Ordenar", SeccionEdadId = 6 },

            // Lengua
            new Juego { JuegoId = 15, Titulo = "Sílabas Simples", Categoria = "Lengua", Tema = "Sílabas", SeccionEdadId = 6 },
            new Juego { JuegoId = 16, Titulo = "Singular y Plural", Categoria = "Lengua", Tema = "Gramatica", SeccionEdadId = 6 },
            new Juego { JuegoId = 17, Titulo = "Clasificación Semántica / Morfológica", Categoria = "Lengua", Tema = "Semántica", SeccionEdadId = 6 },


            // ============================
            // SECCIÓN 2 — 7 AÑOS (SEGUNDO GRADO)
            // ============================

            // Matemática
            new Juego { JuegoId = 18, Titulo = "Tablas 1 al 5", Categoria = "Matemática", Tema = "Multiplicación", SeccionEdadId = 7 },
            new Juego { JuegoId = 19, Titulo = "Series Avanzadas", Categoria = "Matemática", Tema = "Series", SeccionEdadId = 7 },
            new Juego { JuegoId = 20, Titulo = "Problemas Complejos", Categoria = "Matemática", Tema = "Problemas", SeccionEdadId = 7 },

            // Lengua
            new Juego { JuegoId = 21, Titulo = "Comprensión Lectora Simple", Categoria = "Lengua", Tema = "Lectura", SeccionEdadId = 7 },
            new Juego { JuegoId = 22, Titulo = "Sílabas Trabadas", Categoria = "Lengua", Tema = "Sílabas", SeccionEdadId = 7 },
            new Juego { JuegoId = 23, Titulo = "Fábula · Leyenda · Cuento Tradicional", Categoria = "Lengua", Tema = "Textos", SeccionEdadId = 7 },
            new Juego { JuegoId = 24, Titulo = "Sustantivo, Adjetivo y Verbo", Categoria = "Lengua", Tema = "Gramática", SeccionEdadId = 7 },
            new Juego { JuegoId = 25, Titulo = "Clasificación Semántica / Morfológica", Categoria = "Lengua", Tema = "Semántica", SeccionEdadId = 7 },


            // ============================
            // SECCIÓN 3 — 8 AÑOS (TERCER GRADO)
            // ============================

            // Matemática
            new Juego { JuegoId = 26, Titulo = "Multiplicación Inicial", Categoria = "Matemática", Tema = "Multiplicación", SeccionEdadId = 8 },
            new Juego { JuegoId = 27, Titulo = "División Básica", Categoria = "Matemática", Tema = "División", SeccionEdadId = 8 },
            new Juego { JuegoId = 28, Titulo = "Tablas 5 al 10", Categoria = "Matemática", Tema = "Multiplicación", SeccionEdadId = 8 },
            new Juego { JuegoId = 29, Titulo = "Sumas y Restas con Dificultad", Categoria = "Matemática", Tema = "SumasRestas", SeccionEdadId = 8 },
            new Juego { JuegoId = 30, Titulo = "Situaciones Problemáticas", Categoria = "Matemática", Tema = "Problemas", SeccionEdadId = 8 },

            // Lengua
            new Juego { JuegoId = 31, Titulo = "Lecturas con Preguntas", Categoria = "Lengua", Tema = "Lectura", SeccionEdadId = 8 },
            new Juego { JuegoId = 32, Titulo = "Tipos de Oraciones", Categoria = "Lengua", Tema = "Oraciones", SeccionEdadId = 8 },
            new Juego { JuegoId = 33, Titulo = "Clasificación Semántica / Morfológica", Categoria = "Lengua", Tema = "Semántica", SeccionEdadId = 8 },


            // ============================
            // SECCIÓN 3 — 9 AÑOS (CUARTO GRADO)
            // ============================

            // Matemática
            new Juego { JuegoId = 34, Titulo = "Multiplicaciones Largas", Categoria = "Matemática", Tema = "Multiplicación", SeccionEdadId = 9 },
            new Juego { JuegoId = 35, Titulo = "División por Una Cifra", Categoria = "Matemática", Tema = "División", SeccionEdadId = 9 },

            // Lengua
            new Juego { JuegoId = 36, Titulo = "Sujeto / Verbo / Adjetivo", Categoria = "Lengua", Tema = "Gramática", SeccionEdadId = 9 },
            new Juego { JuegoId = 37, Titulo = "Análisis Sintáctico", Categoria = "Lengua", Tema = "Sintaxis", SeccionEdadId = 9 },
            new Juego { JuegoId = 38, Titulo = "Clasificación Semántica / Morfológica", Categoria = "Lengua", Tema = "Semántica", SeccionEdadId = 9 }
        };
    }
}
