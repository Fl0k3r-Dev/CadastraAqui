using CadastraAqui.Application.Handlers.ProdutoHandler;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Core.Notifications;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using CadastraAqui.Infra.Data;
using CadastraAqui.Infra.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CadastraAqui.Api.Configurations
{
    public static class InfraConfiguration
    {
        public static IServiceCollection AddInfra(this IServiceCollection services)
        {
            services.AddDbContext<MyDbContext>(options =>
                options.UseInMemoryDatabase("CadastraAquiDB"));


            services.AddScoped<IRequestHandler<ObterPaginadoQuery, PagedResult<ProdutoViewModel>>, ObterProdutoPaginadoQueryHandler>();
            //services.AddScoped<IRequestHandler<InserirCommand, ProdutoViewModel>>, InserirProdutoHandler>();
            //services.AddScoped<IRequestHandler<EditarCommand, ProdutoViewModel>>, EditarProdutoHandler>();
            //services.AddScoped<IRequestHandler<DeletarCommand, ProdutoViewModel>>, DeletarProdutoHandler>();

            services.AddScoped<INotificationService, NotificationService>();

            services.AddScoped<IProdutoRepository, ProdutoRepository>();

            return services;
        }
    }
}
