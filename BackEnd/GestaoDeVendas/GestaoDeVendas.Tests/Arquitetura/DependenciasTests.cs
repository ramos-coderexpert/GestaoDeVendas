using System.Reflection;
using FluentAssertions;
using GestaoDeVendas.Application;
using GestaoDeVendas.Domain.Entity;
using GestaoDeVendas.Infrastructure;
using Xunit;

namespace GestaoDeVendas.Tests.Arquitetura
{
    public class DependenciasTests
    {
        [Fact]
        public void Domain_NaoDeveDependerDeOutrasCamadas() =>
            CamadasReferenciadas(typeof(Cliente).Assembly).Should().BeEmpty();

        [Fact]
        public void Application_DeveDependerApenasDoDomain() =>
            CamadasReferenciadas(typeof(ApplicationModule).Assembly).Should().Equal("GestaoDeVendas.Domain");

        [Fact]
        public void Infrastructure_DeveDependerApenasDoDomain() =>
            CamadasReferenciadas(typeof(InfrastructureModule).Assembly).Should().Equal("GestaoDeVendas.Domain");

        [Fact]
        public void DomainEApplication_NaoDevemDependerDoAspNetCore()
        {
            var referencias = new[] { typeof(Cliente).Assembly, typeof(ApplicationModule).Assembly }
                .SelectMany(a => a.GetReferencedAssemblies())
                .Select(a => a.Name);

            referencias.Should().NotContain(nome => nome!.Contains("AspNetCore"));
        }

        private static IEnumerable<string> CamadasReferenciadas(Assembly assembly) =>
            assembly.GetReferencedAssemblies()
                .Select(a => a.Name!)
                .Where(nome => nome.StartsWith("GestaoDeVendas."));
    }
}
