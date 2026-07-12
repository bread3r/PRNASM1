using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scientific.Entities.LuanNTK.Models;
using Scientific.Repositories.LuanNTK;

namespace Scientific.Services.LuanNTK
{
    public class JournalsMinhPvService : IJournalsMinhPvService
    {
        private readonly JournalRepository _journalsMinhPvRepository;

        public JournalsMinhPvService()
            => _journalsMinhPvRepository = new JournalRepository();

        public List<JournalsMinhPv> GetAll() => _journalsMinhPvRepository.GetAll();
        public async Task<List<JournalsMinhPv>> GetAllAsync() => await _journalsMinhPvRepository.GetAllAsync();
        public void Create(JournalsMinhPv entity) => _journalsMinhPvRepository.Create(entity);
        public async Task<int> CreateAsync(JournalsMinhPv entity) => await _journalsMinhPvRepository.CreateAsync(entity);
        public void Update(JournalsMinhPv entity) => _journalsMinhPvRepository.Update(entity);
        public async Task<int> UpdateAsync(JournalsMinhPv entity) => await _journalsMinhPvRepository.UpdateAsync(entity);
        public bool Remove(JournalsMinhPv entity) => _journalsMinhPvRepository.Remove(entity);
        public async Task<bool> RemoveAsync(JournalsMinhPv entity) => await _journalsMinhPvRepository.RemoveAsync(entity);
        public JournalsMinhPv GetById(int id) => _journalsMinhPvRepository.GetById(id);
        public async Task<JournalsMinhPv> GetByIdAsync(int id) => await _journalsMinhPvRepository.GetByIdAsync(id);
        public JournalsMinhPv GetById(string code) => _journalsMinhPvRepository.GetById(code);
        public async Task<JournalsMinhPv> GetByIdAsync(string code) => await _journalsMinhPvRepository.GetByIdAsync(code);
        public JournalsMinhPv GetById(Guid code) => _journalsMinhPvRepository.GetById(code);
        public async Task<JournalsMinhPv> GetByIdAsync(Guid code) => await _journalsMinhPvRepository.GetByIdAsync(code);

        public async Task<JournalsMinhPv> GetAllasyn(int id) { 

            try
            {
                return await _journalsMinhPvRepository.GetAllasyn(id);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new ApplicationException("An error occurred while retrieving the journal.", ex);
            }
        }

        Task<JournalsMinhPv> IJournalsMinhPvService.GetAllasyn(int id)
        {
            throw new NotImplementedException();
        }

        List<JournalsMinhPv> IGenericService<JournalsMinhPv>.GetAll()
        {
            throw new NotImplementedException();
        }

        Task<List<JournalsMinhPv>> IGenericService<JournalsMinhPv>.GetAllAsync()
        {
            throw new NotImplementedException();
        }

      

        JournalsMinhPv IGenericService<JournalsMinhPv>.GetById(int id)
        {
            throw new NotImplementedException();
        }

        Task<JournalsMinhPv> IGenericService<JournalsMinhPv>.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        JournalsMinhPv IGenericService<JournalsMinhPv>.GetById(string code)
        {
            throw new NotImplementedException();
        }

        Task<JournalsMinhPv> IGenericService<JournalsMinhPv>.GetByIdAsync(string code)
        {
            throw new NotImplementedException();
        }

        JournalsMinhPv IGenericService<JournalsMinhPv>.GetById(Guid code)
        {
            throw new NotImplementedException();
        }

        Task<JournalsMinhPv> IGenericService<JournalsMinhPv>.GetByIdAsync(Guid code)
        {
            throw new NotImplementedException();
        }
    }
}
