using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpm.Management.Domain.Entities;
using Wpm.Management.Domain.ValueObjects;

namespace Wpm.Management.Domain
{
    public interface IBreedService
    {
        Breed? GetBreed(Guid id);
    }
    public class FakeBreedService : IBreedService
    {
        public readonly List<Breed> breeds =
       [

            new Breed(Guid.NewGuid(),"Beagle",new WeightRange(10m,20m),new WeightRange(7m,18m)),
               new Breed(Guid.NewGuid(),"Staffordshire",new WeightRange(28m,38m),new WeightRange(20m,30m))
        ];
        public Breed? GetBreed(Guid id)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("Breed is not valid");
            }
            var result=breeds.Find(breeds=>breeds.Id == id);
            return result ?? throw new ArgumentException("Breed was not found.");
        }
    }
}
