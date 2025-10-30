using Domain;

namespace Service
{
    public interface IRelatorioService
    {
        Task<string?> GetAsync(string key);
        Task<string?> GetValorTotalAsync(string key, Produto produto, MovimentacaoEstoque movimentacaoEstoque);
        Task<string?> GetLessThanMinimumAsync(string key, Produto produto, MovimentacaoEstoque movimentacaoEstoque);
        Task DeleteAsync(string key);
        Task<bool> KeyExistsAsync(string key);
        Task<bool> SetExpiryAsync(string key, TimeSpan expiry);
    }
}