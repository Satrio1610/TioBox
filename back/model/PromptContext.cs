using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Image_prompt_randomizer;

public partial class PromptContext : DbContext
{
    public PromptContext()
    {
    }

    public PromptContext(DbContextOptions<PromptContext> options)
        : base(options)
    {
    }

    public virtual DbSet<PromptCategory> Promptcategories { get; set; }

    public virtual DbSet<PromptOption> Promptoptions { get; set; }

    public virtual DbSet<StoredPrompt> Storedprompts { get; set; }

    public virtual DbSet<StoredPromptsOption> Storedpromptsoptions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;uid=root;pwd=PerluKerja94!;database=testprompt");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PromptCategory>(entity =>
        {
            
            entity.UseTpcMappingStrategy().ToTable("promptcategory");
            entity.HasKey(e => e.ObjectId).HasName("PRIMARY");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.ObjectId)
                 .HasMaxLength(64)
                 .HasColumnName("ObjectID");
            entity.Property(e => e.CreatedBy).HasMaxLength(64);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Name)
                 .HasMaxLength(200)
                 .HasColumnName("name");
            entity.Property(e=> e.IsActive).HasDefaultValue(true);
            entity.Property(e=> e.IsDeleted).HasDefaultValue(false);

            entity
            .HasOne<PromptCategory>(e => e.Parent)
            .WithOne()
            .HasForeignKey<PromptCategory>(e => e.ParentID);

            entity
            .HasMany<PromptOption>( e=> e.Options)
            .WithOne( e => e.PromptCategory)
            .HasForeignKey(e => e.PromptCategoryId);
            
        }); 

        modelBuilder.Entity<PromptOption>(entity =>
        {
            
            entity.UseTpcMappingStrategy().ToTable("promptoption");
            entity.HasKey(e => e.ObjectId).HasName("PRIMARY");
            entity.Property(e => e.ObjectId)
                 .HasMaxLength(64)
                 .HasColumnName("ObjectID");
            entity.Property(e => e.CreatedBy).HasMaxLength(64);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Name)
                 .HasMaxLength(200)
                 .HasColumnName("name");
            entity.Property(e => e.OptionParentId)
                 .HasMaxLength(64)
                 .HasColumnName("OptionParentID");
            entity.Property(e => e.PromptCategoryId)
                 .HasMaxLength(64)
                 .HasColumnName("PromptCategoryID");

            entity.Property(e=> e.IsActive).HasDefaultValue(true);
            entity.Property(e=> e.IsDeleted).HasDefaultValue(false);

            entity
            .HasOne(e => e.OptionParent)
            .WithOne()
            .HasForeignKey<PromptOption>(e => e.ObjectId)
            .IsRequired(false);

            // entity
            // .HasOne(e => e.PromptCategory)
            // .WithMany(e => e.Options)
            // .HasForeignKey<PromptCategory>(e => e.)
            
        });


        modelBuilder.Entity<StoredPrompt>(entity =>
        {
            
            entity.UseTpcMappingStrategy().ToTable("storedprompts");
            entity.HasKey(e => e.ObjectId).HasName("PRIMARY");


            entity.Property(e => e.ObjectId)
                 .HasMaxLength(64)
                 .HasColumnName("ObjectID");
            entity.Property(e => e.CreatedBy).HasMaxLength(64);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("mediumtext");
            entity.Property(e => e.ImgUrl)
                 .HasMaxLength(500)
                 .HasColumnName("ImgURL");
            entity.Property(e=> e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<StoredPromptsOption>(entity =>
        {
            entity.UseTpcMappingStrategy().ToTable("storedpromptsoption");

            entity.HasKey(e => e.ObjectId).HasName("PRIMARY");

             entity.Property(e => e.ObjectId)
                 .HasMaxLength(64)
                 .HasColumnName("ObjectID");
             entity.Property(e => e.CreatedBy).HasMaxLength(64);
             entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
             entity.Property(e => e.PromptOptionID)
                 .HasMaxLength(64)
                 .HasColumnName("PromptOptionID");
             entity.Property(e => e.StoredPromptID)
                 .HasMaxLength(64)
                 .HasColumnName("StoredPromptID");
            entity.Property(e=> e.IsDeleted).HasDefaultValue(false);

            entity
            .HasOne<PromptOption>( e => e.PromptOption)
            .WithOne()
            .HasForeignKey<StoredPromptsOption>(e => e.PromptOptionID);
            
            entity
            .HasOne<StoredPrompt>( e => e.StoredPrompt)
            .WithOne()
            .HasForeignKey<StoredPromptsOption>(e => e.StoredPromptID);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
