using FluentAssertions;
using GestaoDeVendas.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GestaoDeVendas.Tests.Infrastructure
{
    public class InfrastructureModuleTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("chave-com-apenas-31-caracteres-")]
        public void AddInfrastructure_SemJwtKeyValida_DeveImpedirAInicializacao(string? jwtKey)
        {
            var configuration = CriarConfiguration(jwtKey);

            var acao = () => new ServiceCollection().AddInfrastructure(configuration);

            acao.Should().Throw<InvalidOperationException>().WithMessage("*Jwt:Key*");
        }

        [Fact]
        public void AddInfrastructure_ComJwtKeyDe32Caracteres_DeveRegistrarOsServicos()
        {
            var configuration = CriarConfiguration(new string('a', 32));

            var acao = () => new ServiceCollection().AddInfrastructure(configuration);

            acao.Should().NotThrow();
        }

        private static IConfiguration CriarConfiguration(string? jwtKey) =>
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = jwtKey })
                .Build();
    }
}
