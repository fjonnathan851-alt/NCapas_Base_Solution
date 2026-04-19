using Domain_Layer.Cooperativa.Criteria;
using Domain_Layer.Cooperativa.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Domain_Layer.Cooperativa.Interfaces.Repositories
{
    public interface IPersonaRepository
    {
        public Task<Persona?> GetByIdAsync(long id);
        public Task<List<Persona>> GetListByFiltroAsync(PersonaFiltro filtro);
        public Task AddAsync(Persona persona);
        public Task UpdateAsync(Persona persona);
        public Task DeleteAsync(long id);
        public Task<bool> ExistsAsync(long id);
    }
}
