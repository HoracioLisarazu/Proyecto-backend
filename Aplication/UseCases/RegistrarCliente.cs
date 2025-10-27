using Aplication.DTOs;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class RegistrarCliente
    {
        private readonly IClienteRepositorio _repo;
        private readonly IMapper _mapper;

        public RegistrarCliente(IClienteRepositorio repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task Ejecutar(ClienteDTO dto)
        {
            var cliente = _mapper.Map<Cliente>(dto);
            await _repo.Agregar(cliente);
        }
    }
}
