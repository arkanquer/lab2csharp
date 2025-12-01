using System.Collections.Generic;
using Lab.Models;

namespace Lab.Strategies
{
    public interface Strategy
    {
        List<ParliamentMember> Search(SearchFilter filter, string filePath);
    }
}
