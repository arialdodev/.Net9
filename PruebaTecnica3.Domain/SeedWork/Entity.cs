using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica3.Domain.SeedWork
{
    public abstract class Entity
    {
        public int Id { get; private set; }
        public DateTime CreateDate { get; private set; }
        public DateTime UpdateDate { get; private set; }

        protected Entity()
        {
            CreateDate = DateTime.Now;
            UpdateDate = DateTime.Now;
        }
        public void SetUpdateDate()
        {
            UpdateDate = DateTime.Now;
        }
    }
}
