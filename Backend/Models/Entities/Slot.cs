namespace Backend.Models.Entities;

public class Slot
{
    public Guid Id { get; set; }
    public Guid? PatientId { get; set; }
    public required Guid DoctorId { get; set; }
    public required DateTime TimeOfStart { get; set; }
    public required Guid StatusId { get; set; }
    public required string OverAll { get; set; }

    public Patient? patientEntity { get; set; }
    public Doctor? doctorEntity { get; set; }
    public Status? statusEntity { get; set; }
    public List<Notification> notificationsEntities { get; set; } = new List<Notification>();
    public List<SlotMedicine> slotMedicinesEntity { get; set; } = new List<SlotMedicine>();
}