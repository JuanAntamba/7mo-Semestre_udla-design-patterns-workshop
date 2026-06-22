using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    /// <summary>
    /// Implementación concreta del Factory Method para la familia de vehículos "Ford Escape".
    /// Encapsula las reglas de negocio y los valores de configuración específicos de este modelo.
    /// </summary>
    public class FordEscapeFactory : CarFactory
    {
        /// <summary>
        /// Sobrescribe el método de creación para devolver un vehículo preconfigurado.
        /// </summary>
        public override Car Create()
        {
            // Instancia el objeto inyectando directamente los valores fijos ("Magic Strings").
            // Mantiene el desacoplamiento al evitar que el controlador conozca estos detalles de creación.
            return new Car("red", "Ford", "Escape");        
        }
    }
}