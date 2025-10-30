namespace Checkpoint_5___Microservice_and_Web_Engineering.Controllers
{
    using Domain;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Repository;
    using Service;
    using System.Net;

    namespace performance_cache.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class MovimentacaoController : ControllerBase
        {
            private const string cacheKey = "movimentacoes-cache";
            private readonly Produto produto;
            private readonly MovimentacaoEstoque movimentacaoEstoque;
            private readonly IMovimentacaoRepository vehicleRepository;
            private readonly IMovimentacaoService cacheService;
            private readonly ILogger<MovimentacaoController> logger;

            public MovimentacaoController(IMovimentacaoRepository vehicleRepository, IMovimentacaoService cacheService, ILogger<MovimentacaoController> logger)
            {
                this.vehicleRepository = vehicleRepository;
                this.cacheService = cacheService;
                this.logger = logger;
            }

            // GET: api/vehicle
            [HttpGet]
            public async Task<IActionResult> Get()
            {
                try
                {
                    logger.LogInformation("Iniciando busca de veículos");

                    // Tentar buscar do cache Redis
                    try
                    {
                        await cacheService.SetExpiryAsync(cacheKey, TimeSpan.FromMinutes(20));
                        string? cachedVehicles = await cacheService.GetAsync(cacheKey);

                        if (!string.IsNullOrEmpty(cachedVehicles))
                        {
                            logger.LogInformation("Veículos encontrados no cache Redis");
                            return Ok(cachedVehicles);
                        }
                    }
                    catch (Exception redisEx)
                    {
                        logger.LogWarning(redisEx, "Erro ao acessar cache Redis, continuando sem cache");
                    }

                    // Buscar do banco de dados
                    var vehicleList = await vehicleRepository.GetAllMovimentacoesAsync();

                    if (vehicleList == null || !vehicleList.Any())
                    {
                        logger.LogInformation("Nenhum veículo encontrado no banco de dados");
                        return Ok(new List<MovimentacaoEstoque>());
                    }

                    // Tentar salvar no cache
                    try
                    {
                        var vehicleListJson = JsonConvert.SerializeObject(vehicleList);
                        await cacheService.SetAsync(movimentacaoEstoque, produto, cacheKey, vehicleListJson, TimeSpan.FromMinutes(20));
                        logger.LogInformation("Dados salvos no cache Redis");
                    }
                    catch (Exception cacheEx)
                    {
                        logger.LogWarning(cacheEx, "Erro ao salvar no cache Redis, mas dados foram retornados");
                    }

                    logger.LogInformation("Retornando {Count} veículos", vehicleList.Count());
                    return Ok(vehicleList);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro interno ao buscar veículos");
                    return StatusCode((int)HttpStatusCode.InternalServerError,
                        new { message = "Erro interno do servidor ao buscar veículos", timestamp = DateTime.UtcNow });
                }
            }

            // POST: api/vehicle
            [HttpPost]
            public async Task<IActionResult> Post([FromBody] MovimentacaoEstoque vehicle)
            {
                try
                {
                    if (vehicle == null)
                    {
                        logger.LogWarning("Tentativa de criar veículo com dados nulos");
                        return BadRequest(new { message = "Dados do veículo são obrigatórios", timestamp = DateTime.UtcNow });
                    }

                    logger.LogInformation("Criando nova Movimentação");

                    var newVehicle = await vehicleRepository.AddMovimentacaoAsync(vehicle);

                    if (newVehicle == null)
                    {
                        logger.LogError("Falha ao criar veículo - repository retornou null");
                        return StatusCode((int)HttpStatusCode.InternalServerError,
                            new { message = "Erro interno ao criar veículo", timestamp = DateTime.UtcNow });
                    }

                    await InvalidateCache();
                    logger.LogInformation("Veículo criado com sucesso - ID: {Id}", newVehicle);

                    return CreatedAtAction(nameof(Get), new { id = newVehicle }, newVehicle);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro interno ao criar veículo");
                    return StatusCode((int)HttpStatusCode.InternalServerError,
                        new { message = "Erro interno do servidor ao criar veículo", timestamp = DateTime.UtcNow });
                }
            }

            // PUT: api/vehicle/{id}
            [HttpPut("{id}")]
            public async Task<IActionResult> Put(int id, [FromBody] MovimentacaoEstoque vehicle)
            {
                try
                {
                    if (id <= 0)
                    {
                        logger.LogWarning("Tentativa de atualizar veículo com ID inválido: {Id}", id);
                        return BadRequest(new { message = "ID do veículo deve ser maior que zero", timestamp = DateTime.UtcNow });
                    }

                    if (vehicle == null)
                    {
                        logger.LogWarning("Tentativa de atualizar veículo com dados nulos para ID: {Id}", id);
                        return BadRequest(new { message = "Dados do veículo são obrigatórios", timestamp = DateTime.UtcNow });
                    }

                    vehicle.Codigo = id;
                    logger.LogInformation("Atualizando movimentação");

                    await vehicleRepository.UpdateMovimentacaoAsync(vehicle);

                    await InvalidateCache();
                    logger.LogInformation("Veículo atualizado com sucesso - ID: {Id}", id);
                    return NoContent();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro interno ao atualizar veículo ID: {Id}", id);
                    return StatusCode((int)HttpStatusCode.InternalServerError,
                        new { message = "Erro interno do servidor ao atualizar veículo", timestamp = DateTime.UtcNow });
                }
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                try
                {
                    if (id <= 0)
                    {
                        logger.LogWarning("Tentativa de excluir veículo com ID inválido: {Id}", id);
                        return BadRequest(new { message = "ID do veículo deve ser maior que zero", timestamp = DateTime.UtcNow });
                    }

                    logger.LogInformation("Excluindo veículo ID: {Id}", id);

                    await vehicleRepository.DeleteMovimentacaoAsync(id);

                    await InvalidateCache();
                    logger.LogInformation("Veículo excluído com sucesso - ID: {Id}", id);
                    return NoContent();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro interno ao excluir veículo ID: {Id}", id);
                    return StatusCode((int)HttpStatusCode.InternalServerError,
                        new { message = "Erro interno do servidor ao excluir veículo", timestamp = DateTime.UtcNow });
                }
            }

            private async Task InvalidateCache()
            {
                try
                {
                    await cacheService.DeleteAsync(cacheKey);
                    logger.LogInformation("Cache invalidado com sucesso");
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Erro ao invalidar cache Redis, mas operação continuará");
                }
            }
        }
    }

}
