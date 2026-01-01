using Wpm.Clinic.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Clinic.Domain
{
    public class Consultation : AggregateRoot
    {
        private readonly List<DrugAdministration> administeredDrugs = [];
        private readonly List<VitalSigns> _vitalSigns = [];
        public DateTime StartedAt { get; init; }
        public DateTime? EndedAt { get; private set; }
        public Text Diagnosis { get; private set; }
        public Text Treatment { get; private set; }
        public PatientId PatientId { get; init; }
        public Weight CurrentWeight { get; private set; }
        public ConsultationStatus Status { get; private set; }
        public IReadOnlyCollection<DrugAdministration> AdministeredDrugs => administeredDrugs;
        public IReadOnlyCollection<VitalSigns> VitalSigns => _vitalSigns;
        public Consultation(PatientId patientId)
        {
            Id = Guid.NewGuid();
            PatientId = patientId;
            Status = ConsultationStatus.Open;
            StartedAt = DateTime.Now;
        }
        public void RegisterVitalSigns(IEnumerable<VitalSigns> vitalSigns)
        {
            ValidateConsultationStatus();
            _vitalSigns.AddRange(vitalSigns);
        }
        public void AdministerDrug(DrugId drugId, Dose dose)
        {
            ValidateConsultationStatus();
            var newDrugAdminstration = new DrugAdministration(drugId, dose);
            administeredDrugs.Add(newDrugAdminstration);
        }
        public void End()
        {
            ValidateConsultationStatus();
            if (Diagnosis == null || Treatment == null || CurrentWeight == null)
            {
                throw new InvalidOperationException("The consultation cannot be ended.");
            }
            Status = ConsultationStatus.Closed;
            EndedAt = DateTime.Now;
        }
        public void SetWeight(Weight weight)
        {
            ValidateConsultationStatus();
            this.CurrentWeight = weight;
        }
        public void SetTreatment(Text treatment)
        {
            ValidateConsultationStatus();
            Treatment = treatment;
        }
        public void SetDiagnosis(Text diagnosis)
        {
            ValidateConsultationStatus();
            Diagnosis = diagnosis;
        }

        private void ValidateConsultationStatus()
        {
            if (Status == ConsultationStatus.Closed)
            {
                throw new InvalidOperationException("The consultation is already closed.");
            }
        }
    }
    public enum ConsultationStatus
    {
        Open,
        Closed
    }
}
