namespace Backend.Models.Entities;

public class Medicine
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required double Dosage { get; set; }
    public required string RulesOfTaking { get; set; }

    public List<SlotMedicine> slotMedicinesEntity { get; set; } = new List<SlotMedicine>();
}