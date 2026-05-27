using apbd_cw12.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw12.Data;

public class HospitalContext : DbContext
{
    public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Admission> Admissions { get; set; }
    public DbSet<BedAssignment> BedAssignments { get; set; }
    public DbSet<BedType> BedTypes { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Ward> Wards { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Pesel);
            entity.Property(e => e.Pesel).HasMaxLength(11).IsFixedLength();
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<Ward>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(300);
        });

        modelBuilder.Entity<BedType>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(300);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(4);
            entity.HasOne(e => e.Ward)
                .WithMany(e => e.Rooms)
                .HasForeignKey(e => e.WardId)
                .HasConstraintName("Room_Ward");
        });

        modelBuilder.Entity<Bed>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RoomId).HasMaxLength(4);
            entity.HasOne(e => e.Room)
                .WithMany(e => e.Beds)
                .HasForeignKey(e => e.RoomId)
                .HasConstraintName("Beds_Rooms");
            entity.HasOne(e => e.BedType)
                .WithMany(e => e.Beds)
                .HasForeignKey(e => e.BedTypeId)
                .HasConstraintName("Beds_BedTypes");
        });

        modelBuilder.Entity<Admission>(entity =>
        {
            entity.HasOne(e => e.Patient)
                .WithMany(e => e.Admissions)
                .HasForeignKey(e => e.PatientPesel)
                .HasConstraintName("Admissions_Patients");
            entity.HasOne(e => e.Ward)
                .WithMany(e => e.Admissions)
                .HasForeignKey(e => e.WardId)
                .HasConstraintName("Admissions_Wards");
        });

        modelBuilder.Entity<BedAssignment>(entity =>
        {
            entity.Property(e => e.From).HasColumnName("From");
            entity.Property(e => e.To).HasColumnName("To");
            entity.HasOne(e => e.Patient)
                .WithMany(e => e.BedAssignments)
                .HasForeignKey(e => e.PatientPesel)
                .HasConstraintName("BedAssignments_Patients");
            entity.HasOne(e => e.Bed)
                .WithMany(e => e.BedAssignments)
                .HasForeignKey(e => e.BedId)
                .HasConstraintName("BedAssignments_Beds");
        });
    }
}
