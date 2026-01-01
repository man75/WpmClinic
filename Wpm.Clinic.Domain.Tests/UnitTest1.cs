namespace Wpm.Clinic.Domain.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Consultation_should_be_open()
        {
            var c=new Consultation(Guid.NewGuid());
            Assert.True(c.Status==ConsultationStatus.Open);
        }
        [Fact]
        public void Consultation_should_not_have_ended_timestamp()
        {
            var c = new Consultation(Guid.NewGuid());
            Assert.Null(c.EndedAt);
        }
        [Fact]
        public void Consultation_should_not_be_end_when_missing_data()
        {
            var c = new Consultation(Guid.NewGuid());
            Assert.Throws<InvalidOperationException>(c.End);
        }
        [Fact]
        public void Consultation_should_end_with_complete_data()
        {
            var c = new Consultation(Guid.NewGuid());
            c.SetTreatment("Treatment");
            c.SetDiagnosis("Diagnosis");
            c.SetWeight(18.5m);
            c.End();
            Assert.Throws<InvalidOperationException>(c.End);
        }
    }
}
