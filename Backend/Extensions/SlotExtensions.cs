using Backend.DTOs;
using Backend.Models.Entities;

public static class SlotExtensions
{
    public static SlotResponseDTO ToDTO(
        this Slot slot)
    {
        return new SlotResponseDTO
        {
            Id = slot.Id,

            TimeOfStart =
                slot.TimeOfStart,

            DoctorId =
                slot.DoctorId,

            DoctorName =
                slot.doctorEntity!
                    .userEntity!
                    .FullName,

            Specialization =
                slot.doctorEntity!
                    .specializationEntity!
                    .Name,

            Status =
                slot.statusEntity!
                    .Name
        };
    }

    public static GetExtendedSlot ToExtDTO(this Slot slot)
    {
        return new GetExtendedSlot()
        {
            Id =slot.Id,
            TimeOfStart =slot.TimeOfStart,
            DoctorId = slot.DoctorId,
            DoctorName =slot.doctorEntity!.userEntity!.FullName,
            PatientId = slot.patientEntity!.UserId,
            PatientName =slot.patientEntity!.userEntity!.FullName,
            PhoneNumber =slot.patientEntity!.Phone,
            SpecializationId =slot.doctorEntity.specializationEntity!.Id,
            Specialization =slot.doctorEntity.specializationEntity!.Name,
            StatusdId = slot.StatusId,
            Status =slot.statusEntity!.Name,
            OverAll =slot.OverAll
        };
    }
}