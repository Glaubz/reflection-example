using reflection_dotnet.api.Interfaces;

namespace reflection_dotnet.api.Services;

public class ReflectionExampleService : IReflectionExample
{
    private readonly IConfiguration _configuration;

    public ReflectionExampleService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> ShowReflection()
    {
        Pai? pai = _configuration.GetRequiredSection("Pai")
                                 .Get<Pai>();

        return "Valor de variável Filho: " + pai!.Filho;
    }

    public class Pai
    {
        public string? Filho { get; set; }
    }
}