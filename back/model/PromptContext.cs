using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using  Microsoft.EntityFrameworkCore.Proxies;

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

    public virtual DbSet<PromptSet> PromptSets {get; set;}
    
    public virtual DbSet<PromptSetCategory> PromptSetCategories {get; set;}

    public virtual DbSet<PromptSetOption> PromptSetOptions{get; set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder
        .UseLazyLoadingProxies()
        .UseMySQL("server=localhost;uid=root;pwd=PerluKerja94!;database=testprompt");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaseModel>(entity =>
        {
            entity.UseTpcMappingStrategy();
            entity.HasKey(e => e.ObjectId).HasName("PRIMARY");
            
            entity.Property(e => e.ObjectId)
                    .HasColumnName("ObjectID");

            entity.Property(e => e.ClientID)
                    .HasMaxLength(200);
            
            entity.Property(e => e.CreatedBy)
                    .HasMaxLength(64);

            entity.Property(e => e.CreatedDateTime)
                    .HasColumnType("datetime");
                    
            entity.Property(e => e.ModifiedBy)
                    .HasMaxLength(64);
            
            entity.Property(e => e.ModifiedDateTime)
                    .HasColumnType("datetime");

            entity.Property(e => e.IsDeleted)
                    .HasDefaultValue(false);
        });

        modelBuilder.Entity<PromptCategory>(entity =>
        {
            
            entity.ToTable("promptcategory");

            entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("name");

            entity.Property(e => e.ParentID)
                .IsRequired(false);

            entity
            .HasOne<PromptCategory>(e => e.Parent)
            .WithOne()
            .HasForeignKey<PromptCategory>(e => e.ParentID)
            .IsRequired(false);

            entity
            .HasMany<PromptOption>(e => e.Options)
            .WithOne()
            .HasForeignKey(e => e.PromptCategoryId)
            .IsRequired(false);

        });

        modelBuilder.Entity<PromptOption>(entity =>
        {

            entity.ToTable("promptoption");
            entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("name");

            entity.Property(e => e.OptionParentId)
                    .HasMaxLength(64)
                    .HasColumnName("OptionParentID")
                    .IsRequired(false);

            entity.Property(e => e.PromptCategoryId)
                    .HasMaxLength(64)
                    .HasColumnName("PromptCategoryID")
                    .IsRequired(false);

            //entity.Property(e=> e.IsActive).HasDefaultValue(true);
 
            entity
            .HasOne(e => e.OptionParent)
            .WithOne()
            .HasForeignKey<PromptOption>(e => e.OptionParentId)
            .IsRequired(false);

            // entity
            // .HasOne(e => e.PromptCategory)
            // .WithMany(e => e.Options)
            // .HasForeignKey<PromptCategory>(e => e.)

        });


        modelBuilder.Entity<StoredPrompt>(entity =>
        {

            entity.ToTable("storedprompts");

            entity.Property(e => e.Description).HasColumnType("mediumtext");
            entity.Property(e => e.ImgUrl)
                    .HasMaxLength(500)
                    .HasColumnName("ImgURL");

            entity
            .HasMany<StoredPromptsOption>(e => e.StoredPromptsOptions)
            .WithOne()
            .HasForeignKey(e => e.StoredPromptID);
        });

        modelBuilder.Entity<StoredPromptsOption>(entity =>
        {
            entity.ToTable("storedpromptsoption");

            entity.Property(e => e.IsSelected)
                .HasDefaultValue(false);

            entity.Property(e => e.PromptOptionID)
            .HasMaxLength(64)
            .HasColumnName("PromptOptionID");

            entity.Property(e => e.StoredPromptID)
            .HasMaxLength(64)
            .HasColumnName("StoredPromptID");

            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity
            .HasOne(e => e.PromptOption)
            .WithOne()
            .HasForeignKey<StoredPromptsOption>(e => e.PromptOptionID);
        });


        
        modelBuilder.Entity<PromptSet>(entity =>
        {
            entity.ToTable("promptset");
            
             entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("name");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity
            .HasMany<PromptSetCategory>(e => e.SetCategories)
            .WithOne()
            .HasForeignKey(e => e.PromptSetID);
        });

        modelBuilder.Entity<PromptSetCategory>( entity =>
        {
            entity.ToTable("PromptSetCategory");
            
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.PromptCategoryID)
            .HasMaxLength(64)
            .HasColumnName("PromptCategoryID");
            
            entity.Property(e => e.PromptSetID)
            .HasMaxLength(64)
            .HasColumnName("PromptSetID");
            
            entity.Property(e => e.ParentFilterID)
            .HasMaxLength(64)
            .HasColumnName("ParentFilterID");
            

            entity
            .HasMany(e => e.PromptSetOptions)
            .WithOne()
            .HasForeignKey(e => e.PromptSetCategoryID);
        });


        modelBuilder.Entity<PromptSetOption>(entity =>
        {
            entity.ToTable("promptsetoptions");
            
            entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("name");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);
            
            entity.Property(e => e.PromptOptionID)
                .IsRequired(false);

            entity
            .HasOne<PromptOption>(e => e.PromptOption)
            .WithOne() 
            .HasForeignKey<PromptSetOption>(e => e.ObjectId);           
            
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
