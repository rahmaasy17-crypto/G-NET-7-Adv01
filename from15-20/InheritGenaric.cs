using ConsoleApp1.from6_10;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from15_20
{
    // Q19: How can you inherit from a generic class?
//Pattern 1: Inherit and Pass Type Parameter
public class Repository<T> { public T Value; }

   
    public class CachedRepository<T> : Repository<int> { }
    //Pattern 2: Inherit with Concrete Type

public class UserRepository : Repository<Employee> { }
   // Pattern 3: Add New Type Parameter

public class KeyedRepository<TKey, TEntity> : Repository<TEntity> { }
    internal class InheritGenaric
    {
    }
}
