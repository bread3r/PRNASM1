using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scientific.Entities.LuanNTK.Models;


namespace Scientific.Services.LuanNTK
{
    public interface IJournalsMinhPvService : IGenericService<JournalsMinhPv>
    {
        Task<JournalsMinhPv> GetAllasyn(int id);
    }
}
