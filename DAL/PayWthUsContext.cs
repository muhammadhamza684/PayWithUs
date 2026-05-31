using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PayWithUs.Models;

namespace PayWithUs.DAL;

public partial class PayWthUsContext : DbContext
{
    public PayWthUsContext()
    {
    }

    public PayWthUsContext(DbContextOptions<PayWthUsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Claim> Claims { get; set; }

    public virtual DbSet<ClaimCharge> ClaimCharges { get; set; }

    public virtual DbSet<InsuranceCompany> InsuranceCompanies { get; set; }

    public virtual DbSet<InsurancePlan> InsurancePlans { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PatientInsurance> PatientInsurances { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-RK55DUC\\HAMZA;Initial Catalog=PayWthUs;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Claims__3214EC0794040EA6");

            entity.HasIndex(e => e.ClaimNo, "UQ__Claims__EF2E7A056A72FEDD").IsUnique();

            entity.Property(e => e.ClaimNo).HasMaxLength(30);
            entity.Property(e => e.ClaimStatus).HasMaxLength(20);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifiedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SubmissionDate).HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Patient).WithMany(p => p.Claims)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Claims__PatientI__5070F446");

            entity.HasOne(d => d.PatientInsurance).WithMany(p => p.Claims)
                .HasForeignKey(d => d.PatientInsuranceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Claims__PatientI__5165187F");
        });

        modelBuilder.Entity<ClaimCharge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ClaimCha__3214EC0798EE2C54");

            entity.Property(e => e.ChargeAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ClaimStatus).HasMaxLength(20);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifiedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaidAmount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Claim).WithMany(p => p.ClaimCharges)
                .HasForeignKey(d => d.ClaimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ClaimChar__Claim__5812160E");
        });

        modelBuilder.Entity<InsuranceCompany>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Insuranc__3214EC077F165D01");

            entity.ToTable("InsuranceCompany");

            entity.HasIndex(e => e.PayerId, "UQ__Insuranc__0ADBE866A49EB0B9").IsUnique();

            entity.Property(e => e.AddressLine1).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InsuranceName).HasMaxLength(100);
            entity.Property(e => e.ModifiedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PayerId).HasMaxLength(20);
            entity.Property(e => e.PhoneNo).HasMaxLength(30);
        });

        modelBuilder.Entity<InsurancePlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Insuranc__3214EC073A5725D1");

            entity.ToTable("InsurancePlan");

            entity.Property(e => e.CoInsurance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Copay).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Deductible).HasColumnType("decimal(18, 2)");
            
            entity.Property(e => e.GroupNumber).HasMaxLength(50);
            entity.Property(e => e.ModifiedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanName).HasMaxLength(100);

            entity.HasOne(d => d.Payer).WithMany(p => p.InsurancePlans)
                .HasForeignKey(d => d.PayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Insurance__Payer__412EB0B6");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Patient__3214EC07C1E036C5");

            entity.ToTable("Patient");

            entity.HasIndex(e => e.MrNumber, "UQ__Patient__7E7896F715FDFEB1").IsUnique();

            entity.Property(e => e.AddressLine1).HasMaxLength(100);
            entity.Property(e => e.AddressLine2).HasMaxLength(100);
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HomePhoneNumber).HasMaxLength(30);
            entity.Property(e => e.MrNumber).HasMaxLength(50);
            entity.Property(e => e.PatientFirstName).HasMaxLength(50);
            entity.Property(e => e.PatientLastName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(30);
            entity.Property(e => e.WorkPhone).HasMaxLength(30);
            entity.Property(e => e.ZipCode).HasMaxLength(20);
        });

        modelBuilder.Entity<PatientInsurance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PatientI__3214EC07E46C0313");

            entity.ToTable("PatientInsurance");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifiedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PolicyNumber).HasMaxLength(50);

            entity.HasOne(d => d.InsurancePlan).WithMany(p => p.PatientInsurances)
                .HasForeignKey(d => d.InsurancePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PatientIn__Insur__47DBAE45");

            entity.HasOne(d => d.Patient).WithMany(p => p.PatientInsurances)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PatientIn__Patie__46E78A0C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
