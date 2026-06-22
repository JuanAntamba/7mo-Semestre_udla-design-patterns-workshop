using DesignPatterns.Models;
using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;

namespace DesignPatterns.Infraestructure.Singleton
{
    /// <summary>
    /// Implementación del patrón Singleton para manejar la persistencia en memoria.
    /// Garantiza que exista una única instancia de la colección de vehículos durante 
    /// todo el ciclo de vida de la aplicación, resolviendo la falta de base de datos.
    /// </summary>
    public class MemoryCollection
    {
        // Propiedad que almacena la lista de vehículos, actuando como nuestra tabla temporal de base de datos.
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

        // Campo estático privado que almacenará la única instancia permitida de esta clase.
        private static MemoryCollection _instance;

        // Constructor privado: Oculta el constructor para evitar que otras clases 
        // puedan crear nuevas instancias usando la palabra clave 'new'.
        private MemoryCollection() { }

        // Propiedad estática pública que proporciona el punto de acceso global a la instancia.
        public static MemoryCollection Instance
        {
            get
            {
                // Lazy Initialization (Inicialización diferida): 
                // La instancia solo se crea la primera vez que alguien la solicita.
                if (_instance == null)
                {
                    _instance = new MemoryCollection();
                }
                
                // Si ya existe, simplemente retorna la instancia guardada en memoria.
                return _instance;
            }
        }
    }
}