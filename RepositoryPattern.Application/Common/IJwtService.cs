using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryPattern.Domain.Entities;

namespace RepositoryPattern.Application.Common
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
