using Microsoft.EntityFrameworkCore;
using App.DB;
using App.Domain.Core.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Infrastructure {
    public class DBMemberReader : IMemberReader {
        private readonly SampleDbContext _dbContext;
        public DBMemberReader(SampleDbContext context) {
            _dbContext = context;
        }
        public IQueryable<Domain.Core.Entities.Member> Load() {
            return  _dbContext.Members.AsNoTracking();
        }
    }
}
