using GestaoDeVendas.Api.Controllers;
using GestaoDeVendas.Application.DTO.Cliente;
using GestaoDeVendas.Application.IServices;
using GestaoDeVendas.Domain.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace GestaoDeVendas.Tests.Api.Controllers
{
    public class ClienteControllerTests
    {
        private readonly Mock<IClienteService> _clienteServiceMock = new();
        private readonly Guid _clienteId = Guid.NewGuid();

        public ClienteControllerTests()
        {
            _clienteServiceMock.Setup(s => s.ObterPorId(_clienteId))
                .Returns(new GetClienteRequest(_clienteId, "João Silva", "joao@email.com", Roles.User, 0m));
        }

        [Fact]
        public void ObterPorId_ShouldReturnOk_WhenUserReadsOwnRecord()
        {
            var result = CriarController(_clienteId, Roles.User).ObterPorId(_clienteId);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void ObterPorId_ShouldReturnForbid_WhenUserReadsAnotherRecord()
        {
            var result = CriarController(Guid.NewGuid(), Roles.User).ObterPorId(_clienteId);

            Assert.IsType<ForbidResult>(result);
            _clienteServiceMock.Verify(s => s.ObterPorId(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public void ObterPorId_ShouldReturnOk_WhenAdminReadsAnotherRecord()
        {
            var result = CriarController(Guid.NewGuid(), Roles.Admin).ObterPorId(_clienteId);

            Assert.IsType<OkObjectResult>(result);
        }

        private ClienteController CriarController(Guid usuarioId, string role)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                new Claim(ClaimTypes.Role, role)
            }, "Teste");

            return new ClienteController(_clienteServiceMock.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
                }
            };
        }
    }
}
