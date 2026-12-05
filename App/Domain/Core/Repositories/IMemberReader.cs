using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Domain.Core.Repositories {
    public interface IMemberReader {
        public IQueryable<Domain.Core.Entities.Member> Load();
    }
}
