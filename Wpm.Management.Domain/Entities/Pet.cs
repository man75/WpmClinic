using Wpm.Management.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Management.Domain.Entities;
public class Pet : Entity
{
    public string Name { get; init; }
    public int Age { get; init; }
    public string Color { get; set; }
    public SharedKernel.Weight Weight { get; set; }
    public WeightClass WeightClass { get; set; }
    public SexOfPet SexOfPet { get; set; }
    public BreedId BreedId { get; set; }
    public Pet(
        Guid id,
        string name,
        int age,
        string color,
        SexOfPet sexOfPet,
        BreedId breedId)
    {
        Id = id;
        Name = name;
        Age = age;
        Color = color;
        SexOfPet = sexOfPet;
        BreedId = breedId;
    }
    public void SetWeight(Weight weight,IBreedService breedService)
    {
        Weight = weight;
        setWeightClass(breedService);
    }
    private void setWeightClass(IBreedService breedService)
    {
        var desiredBreed=breedService.GetBreed(BreedId.Value);
        var (from, to) = SexOfPet switch
        {
            SexOfPet.Male=>(desiredBreed.MaleIdealWeight.From,desiredBreed.MaleIdealWeight.To),
            SexOfPet.Female => (desiredBreed.FemaleIdealWeight.From, desiredBreed.FemaleIdealWeight.To),
            _=>throw new NotImplementedException()
        };
        WeightClass = Weight.Value switch
        {
            _ when Weight.Value < from => WeightClass.UnderWeight,
            _ when Weight.Value > to => WeightClass.OverWeight,
            _ => WeightClass.Ideal
        };
    }
}
public enum SexOfPet
{
    Male,
    Female
}
public enum WeightClass
{
    Unknown,
    Ideal,
    UnderWeight,
    OverWeight
}
