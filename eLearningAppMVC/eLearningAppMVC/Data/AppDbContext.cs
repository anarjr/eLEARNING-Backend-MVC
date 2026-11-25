using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.Data;

/// <summary>Provides Entity Framework access to application and Identity data.</summary>
public class AppDbContext : IdentityDbContext<AppUser>
{
    /// <summary>Initializes a database context with the configured options.</summary>
    /// <param name="options">The database context options.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets or sets the hero slides.</summary>
    public DbSet<HeroSlide> HeroSlides => Set<HeroSlide>();

    /// <summary>Gets or sets the home page services.</summary>
    public DbSet<Models.Service> Services => Set<Models.Service>();

    /// <summary>Gets or sets the about section.</summary>
    public DbSet<AboutSection> AboutSections => Set<AboutSection>();

    /// <summary>Gets or sets the about section features.</summary>
    public DbSet<AboutFeature> AboutFeatures => Set<AboutFeature>();

    /// <summary>Gets or sets the course categories.</summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>Gets or sets the instructors.</summary>
    public DbSet<Instructor> Instructors => Set<Instructor>();

    /// <summary>Gets or sets the courses.</summary>
    public DbSet<Course> Courses => Set<Course>();

    /// <summary>Gets or sets the testimonials.</summary>
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    /// <summary>Gets or sets the site settings.</summary>
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    /// <summary>Gets or sets the footer links.</summary>
    public DbSet<FooterLink> FooterLinks => Set<FooterLink>();

    /// <summary>Gets or sets the footer gallery images.</summary>
    public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();

    /// <summary>Gets or sets the public section headings.</summary>
    public DbSet<SectionHeading> SectionHeadings => Set<SectionHeading>();

    /// <summary>Gets or sets the newsletter subscribers.</summary>
    public DbSet<Subscriber> Subscribers => Set<Subscriber>();

    /// <summary>Configures entity validation, database constraints, indexes, and relationships.</summary>
    /// <param name="modelBuilder">The builder used to configure the entity model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(user => user.FullName).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<HeroSlide>(entity =>
        {
            entity.Property(slide => slide.SubTitle).IsRequired().HasMaxLength(150);
            entity.Property(slide => slide.Title).IsRequired().HasMaxLength(200);
            entity.Property(slide => slide.Description).IsRequired().HasMaxLength(1000);
            entity.Property(slide => slide.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(slide => slide.PrimaryButtonText).IsRequired().HasMaxLength(100);
            entity.Property(slide => slide.PrimaryButtonLink).IsRequired().HasMaxLength(500);
            entity.Property(slide => slide.SecondaryButtonText).IsRequired().HasMaxLength(100);
            entity.Property(slide => slide.SecondaryButtonLink).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Models.Service>(entity =>
        {
            entity.Property(service => service.Icon).IsRequired().HasMaxLength(100);
            entity.Property(service => service.Title).IsRequired().HasMaxLength(150);
            entity.Property(service => service.Description).IsRequired().HasMaxLength(1000);
        });

        modelBuilder.Entity<AboutSection>(entity =>
        {
            entity.Property(section => section.SectionTitle).IsRequired().HasMaxLength(150);
            entity.Property(section => section.Title).IsRequired().HasMaxLength(200);
            entity.Property(section => section.Paragraph1).IsRequired().HasMaxLength(2000);
            entity.Property(section => section.Paragraph2).IsRequired().HasMaxLength(2000);
            entity.Property(section => section.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(section => section.ButtonText).IsRequired().HasMaxLength(100);
            entity.Property(section => section.ButtonLink).IsRequired().HasMaxLength(500);

            entity.HasMany(section => section.Features)
                .WithOne(feature => feature.AboutSection)
                .HasForeignKey(feature => feature.AboutSectionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AboutFeature>(entity =>
        {
            entity.Property(feature => feature.Text).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(category => category.Name).IsRequired().HasMaxLength(150);
            entity.Property(category => category.ImageUrl).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.Property(instructor => instructor.FullName).IsRequired().HasMaxLength(200);
            entity.Property(instructor => instructor.Designation).IsRequired().HasMaxLength(150);
            entity.Property(instructor => instructor.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(instructor => instructor.FacebookUrl).HasMaxLength(500);
            entity.Property(instructor => instructor.TwitterUrl).HasMaxLength(500);
            entity.Property(instructor => instructor.InstagramUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(course => course.Title).IsRequired().HasMaxLength(250);
            entity.Property(course => course.Price).HasPrecision(18, 2);
            entity.Property(course => course.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(course => course.DurationHours).HasPrecision(18, 2);

            entity.HasOne(course => course.Category)
                .WithMany(category => category.Courses)
                .HasForeignKey(course => course.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(course => course.Instructor)
                .WithMany(instructor => instructor.Courses)
                .HasForeignKey(course => course.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Testimonial>(entity =>
        {
            entity.Property(testimonial => testimonial.ClientName).IsRequired().HasMaxLength(200);
            entity.Property(testimonial => testimonial.Profession).IsRequired().HasMaxLength(150);
            entity.Property(testimonial => testimonial.Message).IsRequired().HasMaxLength(2000);
            entity.Property(testimonial => testimonial.ImageUrl).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<SiteSetting>(entity =>
        {
            entity.Property(setting => setting.SiteName).IsRequired().HasMaxLength(150);
            entity.Property(setting => setting.Address).IsRequired().HasMaxLength(300);
            entity.Property(setting => setting.Phone).IsRequired().HasMaxLength(50);
            entity.Property(setting => setting.Email).IsRequired().HasMaxLength(254);
            entity.Property(setting => setting.TwitterUrl).HasMaxLength(500);
            entity.Property(setting => setting.FacebookUrl).HasMaxLength(500);
            entity.Property(setting => setting.YouTubeUrl).HasMaxLength(500);
            entity.Property(setting => setting.LinkedInUrl).HasMaxLength(500);
            entity.Property(setting => setting.NewsletterText).IsRequired().HasMaxLength(1000);
            entity.Property(setting => setting.CopyrightText).IsRequired().HasMaxLength(300);
        });

        modelBuilder.Entity<FooterLink>(entity =>
        {
            entity.Property(link => link.Title).IsRequired().HasMaxLength(150);
            entity.Property(link => link.Url).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<GalleryImage>(entity =>
        {
            entity.Property(image => image.ImageUrl).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<SectionHeading>(entity =>
        {
            entity.Property(heading => heading.SmallTitle).IsRequired().HasMaxLength(150);
            entity.Property(heading => heading.Title).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Subscriber>(entity =>
        {
            entity.Property(subscriber => subscriber.Email).IsRequired().HasMaxLength(254);
            entity.HasIndex(subscriber => subscriber.Email).IsUnique();
        });
    }
}
