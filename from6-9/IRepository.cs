using ConsoleApp1.from6_10;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ConsoleApp1.from6_10
{
    //Q6: What is a generic interface? Write IRepository<T>. 
    // generic interface is a contruct with type parameters . The class which will implement interface specify the actual types
    internal interface IRepository<T>
    {
        T GetById(int id);
    }

    public class Product {
        public int _id;
        public Product(int id) { _id = id; }
        public override string ToString()
        {
            return $"ID is {_id}";
        }
    }
    public class ProductRepository : IRepository<Product>
    {
        public Product GetById(int id) { return new Product(id); }
      
    }
}


