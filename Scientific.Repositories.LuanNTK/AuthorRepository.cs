using Scientific.Entities.LuanNTK.Models;

namespace Scientific.Repositories.LuanNTK
{
    public class AuthorRepository : GenericRepository<AuthorsBaoTg>
    {
        public AuthorRepository() : base()
        {
        }

        public AuthorRepository(ScientificJournalTrendDBContext context) : base(context)
        {
        }

        // Viết các phương thức đặc thù cho Author ở đây
    }
}