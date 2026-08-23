using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder.Models
{
    public enum EntityType
    {
        Character,
        Equipment
    }
    public class Entity
    {
        
        public string Name { get; set; }
        public List<Stat> BaseStats { get; set; }= new List<Stat>();
        public EntityType EType { get; set; }
        public override string ToString()
        {
            return Name;
        }

    }
}
