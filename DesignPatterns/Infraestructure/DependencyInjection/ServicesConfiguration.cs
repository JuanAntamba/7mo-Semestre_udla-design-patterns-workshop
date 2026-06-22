using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Infraestructure.DependencyInjection
{
    /// <summary>
    /// Clase encargada de configurar el contenedor de Inyección de Dependencias (IoC).
    /// Centraliza el registro de los servicios y repositorios de la aplicación.
    /// </summary>
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Principio de Inversión de Dependencias (DIP): Los controladores dependerán
            // de la abstracción (IVehicleRepository) y no de las implementaciones concretas.

            // NOTA FUTURA: Usar DBVehicleRepository al integrar el esquema de Base de datos.
            // Esto evidencia el Principio Abierto/Cerrado (OCP): para cambiar de entorno,
            // solo se descomentará esta línea sin alterar el resto de la aplicación.
            //services.AddTransient<IVehicleRepository, DBVehicleRepository>();

            // Registro temporal (Mocking): Se inyecta el repositorio en memoria para permitir 
            // al equipo de QA probar las operaciones CRUD inmediatamente.
            // AddTransient indica que se proporcionará una nueva instancia del repositorio 
            // cada vez que un controlador la solicite.
            services.AddTransient<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}