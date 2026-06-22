using DesignPatterns.Models;

namespace DesignPatterns.ModelBuilders
{
    /// <summary>
    /// Implementación del patrón Builder.
    /// Se encarga de construir objetos 'Car' paso a paso. Previene el antipatrón 
    /// Telescoping Constructor al encapsular la complejidad de la inicialización.
    /// </summary>
    public class CarBuilder
    {
        // Atributos privados con valores por defecto. 
        // Preparados para absorber las 20 nuevas propiedades del próximo sprint.
        private string color = "red";
        private string model = "Mustang";
        private string brand = "Ford";

        /// <summary>
        /// Métodos de configuración que aplican una Interfaz Fluida (Fluent Interface).
        /// Al retornar 'this', permiten encadenar métodos (ej. builder.setColor("x").setBrand("y")).
        /// </summary>
        public CarBuilder setColor(string color)
        {
            this.color = color;
            return this;
        }

        public CarBuilder setBrand(string brand)
        {
            this.brand = brand;
            return this;
        }

        public CarBuilder setModel(string model)
        {
            this.model = model;
            return this;
        }
        
        /// <summary>
        /// Ensambla y retorna el objeto final.
        /// Garantiza que el objeto se instancie con los parámetros en el orden correcto de la clase base.
        /// </summary>
        public Vehicle Build()
        {
            return new Car(color, brand, model);
        }
    }
}