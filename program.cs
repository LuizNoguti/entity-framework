// -----------------------------------------------------------------
// ARQUIVO ÚNICO: Program.cs
// -----------------------------------------------------------------

// 1. USING STATEMENTS GLOBAIS
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations; // Para [Key]
using System.Text.Json.Serialization;     // Para JsonStringEnumConverter

// 2. NAMESPACE ÚNICO PARA AS CLASSES DA APLICAÇÃO
namespace MeuProjetoApi
{
    // -----------------
    // MODELOS
    // -----------------
    
    public enum EnumStatusTarefa
    {
        Pendente,
        Finalizado
    }

    public class Tarefa
    {
        [Key]
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime Data { get; set; }
        public EnumStatusTarefa Status { get; set; }
    }

    // -----------------
    // CONTEXTO DO BANCO DE DADOS
    // -----------------

    public class OrganizadorContext : DbContext
    {
        // Construtor que recebe as opções de DbContext
        public OrganizadorContext(DbContextOptions<OrganizadorContext> options) : base(options)
        {
        }

        // DbSet que representa a tabela "Tarefas"
        public DbSet<Tarefa> Tarefas { get; set; }
    }

    // -----------------
    // CONTROLLER
    // -----------------

    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly OrganizadorContext _context;

        public TarefaController(OrganizadorContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            // TODO: Buscar no banco o Id informado
            var tarefa = _context.Tarefas.Find(id);

            // TODO: Validar o tipo de retorno
            if (tarefa == null)
                return NotFound();
            
            return Ok(tarefa);
        }

        [HttpGet("ObterTodos")]
        public IActionResult ObterTodos()
        {
            // TODO: Buscar todas as tarefas no banco
            var tarefas = _context.Tarefas.ToList();
            return Ok(tarefas);
        }

        [HttpGet("ObterPorTitulo")]
        public IActionResult ObterPorTitulo(string titulo)
        {
            // TODO: Buscar tarefas por título
            var tarefas = _context.Tarefas.Where(t => t.Titulo.Contains(titulo));
            return Ok(tarefas);
        }

        [HttpGet("ObterPorData")]
        public IActionResult ObterPorData(DateTime data)
        {
            // TODO: Buscar tarefas por data
            var tarefa = _context.Tarefas.Where(x => x.Data.Date == data.Date);
            return Ok(tarefa);
        }

        [HttpGet("ObterPorStatus")]
        public IActionResult ObterPorStatus(EnumStatusTarefa status)
        {
            // TODO: Buscar tarefas por status
            var tarefa = _context.Tarefas.Where(x => x.Status == status);
            return Ok(tarefa);
        }

        [HttpPost]
        public IActionResult Criar(Tarefa tarefa)
        {
            // TODO: Validar se a Data é válida
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            // TODO: Adicionar a tarefa e salvar
            _context.Add(tarefa);
            _context.SaveChanges();
            
            return CreatedAtAction(nameof(ObterPorId), new { id = tarefa.Id }, tarefa);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Tarefa tarefa)
        {
            // TODO: Buscar a tarefa no banco pelo Id
            var tarefaBanco = _context.Tarefas.Find(id);

            // TODO: Validar se a tarefa existe
            if (tarefaBanco == null)
                return NotFound();

            // TODO: Validar se a Data é válida
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            // TODO: Atualizar as propriedades
            tarefaBanco.Titulo = tarefa.Titulo;
            tarefaBanco.Descricao = tarefa.Descricao;
            tarefaBanco.Data = tarefa.Data;
            tarefaBanco.Status = tarefa.Status;

            // TODO: Atualizar no EF e salvar
            _context.Tarefas.Update(tarefaBanco);
            _context.SaveChanges();

            return Ok(tarefaBanco);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            // TODO: Buscar a tarefa no banco pelo Id
            var tarefaBanco = _context.Tarefas.Find(id);

            // TODO: Validar se a tarefa existe
            if (tarefaBanco == null)
                return NotFound();

            // TODO: Remover a tarefa
            _context.Tarefas.Remove(tarefaBanco);
            _context.SaveChanges();

            return NoContent();
        }
    }
}


// -----------------------------------------------------------------
// 3. CONFIGURAÇÃO DA APLICAÇÃO (LÓGICA DO PROGRAM.CS)
// -----------------------------------------------------------------

// Importa o namespace que criamos acima para que o builder encontre as classes
using MeuProjetoApi;

var builder = WebApplication.CreateBuilder(args);

// 1. Adicionar conexão com o banco de dados
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

builder.Services.AddDbContext<OrganizadorContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Adicionar Controllers
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Adiciona suporte para Enums como strings no Swagger/JSON
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


// 3. Adicionar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Configurar o pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Informa à aplicação para usar os Controllers (como o TarefaController)
app.MapControllers();

app.Run();


/*
// -----------------------------------------------------------------
// ARQUIVOS ADICIONAIS (NÃO SÃO C#)
// -----------------------------------------------------------------

// 1. appsettings.json (COLOQUE ESTE CONTEÚDO NA RAIZ DO PROJETO)
//
// {
//   "Logging": {
//     "LogLevel": {
//       "Default": "Information",
//       "Microsoft.AspNetCore": "Warning"
//     }
//   },
//   "AllowedHosts": "*",
//   "ConnectionStrings": {
//     "ConexaoPadrao": "Server=(localdb)\\mssqllocaldb;Database=DbTarefas;Trusted_Connection=True;"
//   }
// }


// 2. MeuProjetoApi.csproj (ARQUIVO DE PROJETO)
//    (Adicione as dependências do Entity Framework e Swagger)
//
// <Project Sdk="Microsoft.NET.Sdk.Web">
// 
//   <PropertyGroup>
//     <TargetFramework>net8.0</TargetFramework> //     <Nullable>enable</Nullable>
//     <ImplicitUsings>enable</ImplicitUsings>
//   </PropertyGroup>
// 
//   <ItemGroup>
//     <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="8.0.0" />
//     <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0">
//       <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
//       <PrivateAssets>all</PrivateAssets>
//     </PackageReference>
//     <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
//     <PackageReference Include="Swashbuckle.AspNetCore" Version="6.4.0" />
//   </ItemGroup>
// 
// </Project>


// 3. COMANDOS DO ENTITY FRAMEWORK (Para executar no terminal)
//
//    # Instalar a ferramenta (apenas uma vez)
//    dotnet tool install --global dotnet-ef
//
//    # Criar a migration (o "SQL" em C#)
//    dotnet ef migrations add CriacaoTabelaTarefa
//
//    # Aplicar a migration ao banco (criar o banco e a tabela)
//    dotnet ef database update
//
*/
