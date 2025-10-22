namespace EMC.Infrastructure.Configuration.MongoConfigurations
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
                throw new ArgumentException("La cadena de conexión de MongoDb no puede estar vacía.");

            if (string.IsNullOrWhiteSpace(DatabaseName))
                throw new ArgumentException("El nombre de la base de datos de MongoDb no puede estar vacío.");
        }
    }
}
