using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesignPatterns.Infraestructure.Singleton;

namespace DesignPatterns.Repositories
{
    /// <summary>
    /// Implementación concreta del patrón Repository para la entidad Vehicle.
    /// Encapsula la lógica de acceso a datos, aislando a los controladores de la 
    /// forma en que los vehículos se almacenan temporalmente en memoria.
    /// </summary>
    public class MyVehiclesRepository : IVehicleRepository
    {
        // Se obtiene la instancia única del Singleton que actúa como nuestra base de datos en memoria.
        // La palabra reservada 'readonly' asegura que esta referencia no se pueda sobreescribir accidentalmente.
        private readonly MemoryCollection _memoryCollection = MemoryCollection.Instance;

        // Constructor vacío (las dependencias ya se resuelven al instanciar el Singleton en la propiedad superior)
        public MyVehiclesRepository()
        {
        }

        /// <summary>
        /// Agrega un nuevo vehículo a la colección en memoria.
        /// </summary>
        /// <param name="vehicle">El objeto vehículo (instanciado vía Builder o Factory) a guardar.</param>
        public void AddVehicle(Vehicle vehicle)
        {
            _memoryCollection.Vehicles.Add(vehicle);
        }

        /// <summary>
        /// Busca y retorna un vehículo específico basado en su identificador único.
        /// </summary>
        /// <param name="id">El ID del vehículo en formato string.</param>
        /// <returns>El objeto Vehicle si se encuentra; de lo contrario, retorna null.</returns>
        public Vehicle Find(string id)
        {
            // Utiliza LINQ (FirstOrDefault) para buscar en la colección.
            // Se convierte el string recibido a un tipo Guid para poder compararlo con el ID de la entidad.
            return _memoryCollection.Vehicles.FirstOrDefault(v => v.ID.Equals(new Guid(id)));
        }

        /// <summary>
        /// Recupera todos los vehículos almacenados actualmente en la sesión.
        /// </summary>
        /// <returns>Una colección con todos los vehículos.</returns>
        public ICollection<Vehicle> GetVehicles()
        {
            return _memoryCollection.Vehicles;
        }
    }
}