using System.Collections.Concurrent;
using Teste.ScoreAPI.Domain.Entities;
using Teste.ScoreAPI.Domain.Interfaces;

namespace Teste.ScoreAPI.Infrastructure.Repositories;

public sealed class CustomerRepositoryProxy : ICustomerRepository
{
    private readonly CustomerRepository _customerRepository;
    private static readonly ConcurrentDictionary<string, Customer> _customersByCpfCache = new();

    public CustomerRepositoryProxy(CustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        if (_customersByCpfCache.ContainsKey(cpf))
        {
            return true;
        }

        return await _customerRepository.ExistsByCpfAsync(cpf, cancellationToken);
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await _customerRepository.AddAsync(customer, cancellationToken);
        _customersByCpfCache.TryRemove(customer.Cpf, out _);
    }

    public async Task<bool> UpdateByCpfAsync(string cpf, Customer customer, CancellationToken cancellationToken = default)
    {
        var update = await _customerRepository.UpdateByCpfAsync(cpf, customer, cancellationToken);
        if (!update)
        {
            return false;
        }

        _customersByCpfCache.TryRemove(cpf, out _);
        if (!string.Equals(cpf, customer.Cpf, StringComparison.Ordinal))
        {
            _customersByCpfCache.TryRemove(customer.Cpf, out _);
        }

        return true;
    }

    public async Task<Customer?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        if (_customersByCpfCache.TryGetValue(cpf, out var cachedCustomer))
        {
            return cachedCustomer;
        }

        var customer = await _customerRepository.GetByCpfAsync(cpf, cancellationToken);
        if (customer is not null)
        {
            _customersByCpfCache[cpf] = customer;
        }

        return customer;
    }

    public Task<IReadOnlyCollection<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _customerRepository.GetAllAsync(cancellationToken);
    }
}
