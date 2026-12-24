using GestaoDeVendas.Application.Services;
using GestaoDeVendas.Application.Validators.Cliente;
using GestaoDeVendas.Domain.Constants;
using GestaoDeVendas.Domain.Entity;
using GestaoDeVendas.Domain.Exceptions;
using GestaoDeVendas.Domain.IRepositories;
using GestaoDeVendas.Domain.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace GestaoDeVendas.Tests.Application.Services
{
    public class AdminInicialServiceTests
    {
        private readonly Mock<IClienteRepository> _clienteRepositoryMock = new();
        private readonly Mock<IAuthService> _authServiceMock = new();
        private readonly AdminInicialService _service;

        public AdminInicialServiceTests()
        {
            _authServiceMock.Setup(a => a.ComputeSha256Hash("senha123")).Returns("hash");

            _service = new AdminInicialService(
                _clienteRepositoryMock.Object,
                _authServiceMock.Object,
                new AddClienteRequestValidator(),
                NullLogger<AdminInicialService>.Instance);
        }

        [Fact]
        public void CriarSeNaoExistir_ShouldCreateAdmin_WhenThereIsNone()
        {
            var criado = _service.CriarSeNaoExistir("admin@email.com", "senha123");

            Assert.True(criado);
            _clienteRepositoryMock.Verify(r => r.Add(It.Is<Cliente>(c =>
                c.Email == "admin@email.com" &&
                c.Password == "hash" &&
                c.Role == Roles.Admin &&
                c.Saldo == 0m)), Times.Once);
            _clienteRepositoryMock.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void CriarSeNaoExistir_ShouldDoNothing_WhenAdminAlreadyExists()
        {
            _clienteRepositoryMock.Setup(r => r.ExisteAdminAtivo()).Returns(true);

            Assert.False(_service.CriarSeNaoExistir("admin@email.com", "senha123"));
            _clienteRepositoryMock.Verify(r => r.Add(It.IsAny<Cliente>()), Times.Never);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("admin@email.com", "")]
        [InlineData("", "senha123")]
        public void CriarSeNaoExistir_ShouldDoNothing_WhenNotConfigured(string? email, string? senha)
        {
            Assert.False(_service.CriarSeNaoExistir(email!, senha!));
            _clienteRepositoryMock.Verify(r => r.Add(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public void CriarSeNaoExistir_ShouldThrow_WhenPasswordIsTooShort()
        {
            Assert.Throws<ClienteInvalidoException>(() => _service.CriarSeNaoExistir("admin@email.com", "123"));
            _clienteRepositoryMock.Verify(r => r.Add(It.IsAny<Cliente>()), Times.Never);
        }
    }
}
