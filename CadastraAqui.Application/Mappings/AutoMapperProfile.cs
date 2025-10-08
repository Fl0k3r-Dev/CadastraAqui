using AutoMapper;
using CadastraAqui.Application.Commands.ProdutoCommands;
using CadastraAqui.Application.DTOs;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastraAqui.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Produto, ProdutoViewModel>();
            CreateMap<ProdutoDTO, Produto>();
            CreateMap<InserirCommand, Produto>();
            CreateMap<EditarCommand, Produto>();
        }
    }
}
