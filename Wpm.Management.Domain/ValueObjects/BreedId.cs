using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpm.Management.Domain.ValueObjects
{
    public record BreedId
    {
        public Guid Value { get; set; }
        private readonly IBreedService _breedService;
        public BreedId(Guid value, IBreedService breedService)
        {
            _breedService = breedService;
            validateBreed(value);
            Value = value;
        }

        private void validateBreed(Guid value)
        {
            if (_breedService.GetBreed(value) == null)
            {
                throw new ArgumentException("Breed is not valid");
            }
        }
    }
}
