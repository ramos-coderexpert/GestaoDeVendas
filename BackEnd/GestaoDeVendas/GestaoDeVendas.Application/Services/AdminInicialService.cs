using FluentValidation;
using GestaoDeVendas.Application.DTO.Cliente;
using GestaoDeVendas.Application.IServices;
using GestaoDeVendas.Domain.Constants;
using GestaoDeVendas.Domain.Entity;
using GestaoDeVendas.Domain.Exceptions;
using GestaoDeVendas.Domain.IRepositories;
using GestaoDeVendas.Domain.Services;
using Microsoft.Extensions.Logging;

namespace GestaoDeVendas.Application.Services
{
    public class AdminInicialService : IAdminInicialService
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IAuthService _authService;
        private readonly IValidator<AddClienteRequest> _validator;
        private readonly ILogger<AdminInicialService> _logger;

        public AdminInicialService(
            IClienteRepository clienteRepository,
            IAuthService authService,
            IValidator<AddClienteRequest> validator,
            ILogger<AdminInicialService> logger)
        {
            _clienteRepository = clienteRepository;
            _authService = authService;
            _validator = validator;
            _logger = logger;
        }

        public bool CriarSeNaoExistir(string email, string senha)
        {
            if (_clienteRepository.ExisteAdminAtivo())
                return false;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                _logger.LogWarning("Nenhum admin cadastrado. Configure AdminInicial:Email e AdminInicial:Senha para criar o primeiro.");
                return false;
            }

            var request = new AddClienteRequest("Administrador", email, senha);
            var validationResult = _validator.Validate(request);

            if (!validationResult.IsValid)
                throw new ClienteInvalidoException($"Admin inicial inválido: {string.Join("; ", validationResult.Errors)}");

            var admin = new Cliente(request.nome, request.email, _authService.ComputeSha256Hash(request.password), Roles.Admin, 0m);

            _clienteRepository.Add(admin);
            _clienteRepository.SaveChanges();

            _logger.LogInformation("Admin inicial criado. ID: {ClienteId}", admin.Id);

            return true;
        }
    }
}
