using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    /// <summary>
    /// Creador abstracto para el patrón Factory Method.
    /// Cumple con el Principio Abierto/Cerrado (OCP), definiendo un contrato estricto
    /// para que el sistema pueda escalar al introducir nuevos modelos de autos en el futuro.
    /// </summary>
    public abstract class CarFactory
    {
        // Método fábrica que delega la responsabilidad de instanciación a las subclases concretas.
        public abstract Car Create();
    }
}