using Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RelatorioService : IRelatorioService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _database;
        private readonly ILogger<RelatorioService> _logger;

        public RelatorioService(IConfiguration configuration, ILogger<RelatorioService> logger)
        {
            _logger = logger;

            var redisConnectionString = configuration.GetConnectionString("RedisConnection") ?? "localhost:6379";

            try
            {
                _redis = ConnectionMultiplexer.Connect(redisConnectionString);
                _database = _redis.GetDatabase();
                _logger.LogInformation("Conectado ao Redis com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao conectar ao Redis: {ConnectionString}", redisConnectionString);
            }
        }

        public async Task<string?> GetAsync(string key)
        {
            try
            {
                var value = await _database.StringGetAsync(key);
                return value.HasValue ? value.ToString() : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar chave {Key} no Redis", key);
                return null;
            }
        }

        public async Task<string?> GetValorTotalAsync(string key, Produto produto, MovimentacaoEstoque movimentacaoEstoque)
        {
            try
            {
                var value = await _database.StringGetAsync(key);
                var valorTotal = produto.Preco * movimentacaoEstoque.Quantidade;
                _logger.LogInformation("O valor total é: {valorTotal}", valorTotal);
                return value.HasValue ? value.ToString() : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar chave {Key} no Redis", key);
                return null;
            }
        }
        public async Task<string?> GetLessThanMinimumAsync(string key, Produto produto, MovimentacaoEstoque movimentacaoEstoque)
        {
            try
            {
                if (produto.QtdMin > movimentacaoEstoque.Quantidade)
                {
                    var value = await _database.StringGetAsync(key);
                    return value.HasValue ? value.ToString() : null;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar chave {Key} no Redis", key);
                return null;
            }
        }

        public async Task DeleteAsync(string key)
        {
            try
            {
                await _database.KeyDeleteAsync(key);
                _logger.LogDebug("Chave {Key} removida do Redis com sucesso", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover chave {Key} do Redis", key);
                throw;
            }
        }

        public async Task<bool> KeyExistsAsync(string key)
        {
            try
            {
                return await _database.KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar existência da chave {Key} no Redis", key);
                return false;
            }
        }

        public async Task<bool> SetExpiryAsync(string key, TimeSpan expiry)
        {
            try
            {
                return await _database.KeyExpireAsync(key, expiry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao definir expiração da chave {Key} no Redis", key);
                return false;
            }
        }

        public void Dispose()
        {
            _redis?.Dispose();
        }
    }
}
