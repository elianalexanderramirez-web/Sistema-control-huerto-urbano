using HuertoUrbano.Infrastructure.Context;

namespace HuertoUrbano.Infrastructure.Core
{
    public class BaseRepository
    {
        protected readonly HuertoContext _context;

        public BaseRepository(HuertoContext context)
        {
            _context = context;
        }
    }
}