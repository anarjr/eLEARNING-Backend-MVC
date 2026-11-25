using eLearningAppMVC.Helpers.Enums;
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

        modelBuilder.Entity<HeroSlide>().HasData(
            new HeroSlide
            {
                Id = 1,
                SubTitle = "Best Online Courses",
                Title = "The Best Online Learning Platform",
                Description = "Vero elitr justo clita lorem. Ipsum dolor at sed stet sit diam no. Kasd rebum ipsum et diam justo clita et kasd rebum sea sanctus eirmod elitr.",
                ImageUrl = "img/carousel-1.jpg",
                PrimaryButtonText = "Read More",
                PrimaryButtonLink = "#",
                SecondaryButtonText = "Join Now",
                SecondaryButtonLink = "#",
                Order = 1
            },
            new HeroSlide
            {
                Id = 2,
                SubTitle = "Best Online Courses",
                Title = "Get Educated Online From Your Home",
                Description = "Vero elitr justo clita lorem. Ipsum dolor at sed stet sit diam no. Kasd rebum ipsum et diam justo clita et kasd rebum sea sanctus eirmod elitr.",
                ImageUrl = "img/carousel-2.jpg",
                PrimaryButtonText = "Read More",
                PrimaryButtonLink = "#",
                SecondaryButtonText = "Join Now",
                SecondaryButtonLink = "#",
                Order = 2
            });

        modelBuilder.Entity<Models.Service>().HasData(
            new Models.Service { Id = 1, Icon = "fa-graduation-cap", Title = "Skilled Instructors", Description = "Diam elitr kasd sed at elitr sed ipsum justo dolor sed clita amet diam", Order = 1 },
            new Models.Service { Id = 2, Icon = "fa-globe", Title = "Online Classes", Description = "Diam elitr kasd sed at elitr sed ipsum justo dolor sed clita amet diam", Order = 2 },
            new Models.Service { Id = 3, Icon = "fa-home", Title = "Home Projects", Description = "Diam elitr kasd sed at elitr sed ipsum justo dolor sed clita amet diam", Order = 3 },
            new Models.Service { Id = 4, Icon = "fa-book-open", Title = "Book Library", Description = "Diam elitr kasd sed at elitr sed ipsum justo dolor sed clita amet diam", Order = 4 });

        modelBuilder.Entity<AboutSection>().HasData(
            new AboutSection
            {
                Id = 1,
                SectionTitle = "About Us",
                Title = "Welcome to eLEARNING",
                Paragraph1 = "Tempor erat elitr rebum at clita. Diam dolor diam ipsum sit. Aliqu diam amet diam et eos. Clita erat ipsum et lorem et sit.",
                Paragraph2 = "Tempor erat elitr rebum at clita. Diam dolor diam ipsum sit. Aliqu diam amet diam et eos. Clita erat ipsum et lorem et sit, sed stet lorem sit clita duo justo magna dolore erat amet",
                ImageUrl = "img/about.jpg",
                ButtonText = "Read More",
                ButtonLink = "#"
            });

        modelBuilder.Entity<AboutFeature>().HasData(
            new AboutFeature { Id = 1, AboutSectionId = 1, Text = "Skilled Instructors", Order = 1 },
            new AboutFeature { Id = 2, AboutSectionId = 1, Text = "Online Classes", Order = 2 },
            new AboutFeature { Id = 3, AboutSectionId = 1, Text = "International Certificate", Order = 3 },
            new AboutFeature { Id = 4, AboutSectionId = 1, Text = "Skilled Instructors", Order = 4 },
            new AboutFeature { Id = 5, AboutSectionId = 1, Text = "Online Classes", Order = 5 },
            new AboutFeature { Id = 6, AboutSectionId = 1, Text = "International Certificate", Order = 6 });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Web Design", ImageUrl = "img/cat-1.jpg", Order = 1 },
            new Category { Id = 2, Name = "Graphic Design", ImageUrl = "img/cat-2.jpg", Order = 2 },
            new Category { Id = 3, Name = "Video Editing", ImageUrl = "img/cat-3.jpg", Order = 3 },
            new Category { Id = 4, Name = "Online Marketing", ImageUrl = "img/cat-4.jpg", Order = 4 });

        modelBuilder.Entity<Instructor>().HasData(
            new Instructor { Id = 1, FullName = "Instructor Name", Designation = "Designation", ImageUrl = "img/team-1.jpg", FacebookUrl = "#", TwitterUrl = "#", InstagramUrl = "#" },
            new Instructor { Id = 2, FullName = "Instructor Name", Designation = "Designation", ImageUrl = "img/team-2.jpg", FacebookUrl = "#", TwitterUrl = "#", InstagramUrl = "#" },
            new Instructor { Id = 3, FullName = "Instructor Name", Designation = "Designation", ImageUrl = "img/team-3.jpg", FacebookUrl = "#", TwitterUrl = "#", InstagramUrl = "#" },
            new Instructor { Id = 4, FullName = "Instructor Name", Designation = "Designation", ImageUrl = "img/team-4.jpg", FacebookUrl = "#", TwitterUrl = "#", InstagramUrl = "#" });

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "Web Design & Development Course for Beginners", Price = 149.00m, Rating = 5, ReviewCount = 123, ImageUrl = "img/course-1.jpg", DurationHours = 1.49m, StudentCount = 30, CategoryId = 1, InstructorId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Course { Id = 2, Title = "Web Design & Development Course for Beginners", Price = 149.00m, Rating = 5, ReviewCount = 123, ImageUrl = "img/course-2.jpg", DurationHours = 1.49m, StudentCount = 30, CategoryId = 2, InstructorId = 2, CreatedAt = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Course { Id = 3, Title = "Web Design & Development Course for Beginners", Price = 149.00m, Rating = 5, ReviewCount = 123, ImageUrl = "img/course-3.jpg", DurationHours = 1.49m, StudentCount = 30, CategoryId = 3, InstructorId = 3, CreatedAt = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<Testimonial>().HasData(
            new Testimonial { Id = 1, ClientName = "Client Name", Profession = "Profession", Message = "Tempor erat elitr rebum at clita. Diam dolor diam ipsum sit diam amet diam et eos. Clita erat ipsum et lorem et sit.", ImageUrl = "img/testimonial-1.jpg" },
            new Testimonial { Id = 2, ClientName = "Client Name", Profession = "Profession", Message = "Tempor erat elitr rebum at clita. Diam dolor diam ipsum sit diam amet diam et eos. Clita erat ipsum et lorem et sit.", ImageUrl = "img/testimonial-2.jpg" },
            new Testimonial { Id = 3, ClientName = "Client Name", Profession = "Profession", Message = "Tempor erat elitr rebum at clita. Diam dolor diam ipsum sit diam amet diam et eos. Clita erat ipsum et lorem et sit.", ImageUrl = "img/testimonial-3.jpg" },
            new Testimonial { Id = 4, ClientName = "Client Name", Profession = "Profession", Message = "Tempor erat elitr rebum at clita. Diam dolor diam ipsum sit diam amet diam et eos. Clita erat ipsum et lorem et sit.", ImageUrl = "img/testimonial-4.jpg" });

        modelBuilder.Entity<SiteSetting>().HasData(
            new SiteSetting
            {
                Id = 1,
                SiteName = "eLEARNING",
                Address = "123 Street, New York, USA",
                Phone = "+012 345 67890",
                Email = "info@example.com",
                TwitterUrl = "#",
                FacebookUrl = "#",
                YouTubeUrl = "#",
                LinkedInUrl = "#",
                NewsletterText = "Dolor amet sit justo amet elitr clita ipsum elitr est.",
                CopyrightText = "Your Site Name"
            });

        modelBuilder.Entity<FooterLink>().HasData(
            new FooterLink { Id = 1, Title = "About Us", Url = "#", Order = 1, Group = FooterLinkGroup.QuickLink },
            new FooterLink { Id = 2, Title = "Contact Us", Url = "#", Order = 2, Group = FooterLinkGroup.QuickLink },
            new FooterLink { Id = 3, Title = "Privacy Policy", Url = "#", Order = 3, Group = FooterLinkGroup.QuickLink },
            new FooterLink { Id = 4, Title = "Terms & Condition", Url = "#", Order = 4, Group = FooterLinkGroup.QuickLink },
            new FooterLink { Id = 5, Title = "FAQs & Help", Url = "#", Order = 5, Group = FooterLinkGroup.QuickLink },
            new FooterLink { Id = 6, Title = "Home", Url = "#", Order = 1, Group = FooterLinkGroup.BottomMenu },
            new FooterLink { Id = 7, Title = "Cookies", Url = "#", Order = 2, Group = FooterLinkGroup.BottomMenu },
            new FooterLink { Id = 8, Title = "Help", Url = "#", Order = 3, Group = FooterLinkGroup.BottomMenu },
            new FooterLink { Id = 9, Title = "FQAs", Url = "#", Order = 4, Group = FooterLinkGroup.BottomMenu });

        modelBuilder.Entity<GalleryImage>().HasData(
            new GalleryImage { Id = 1, ImageUrl = "img/course-1.jpg", Order = 1 },
            new GalleryImage { Id = 2, ImageUrl = "img/course-2.jpg", Order = 2 },
            new GalleryImage { Id = 3, ImageUrl = "img/course-3.jpg", Order = 3 },
            new GalleryImage { Id = 4, ImageUrl = "img/course-2.jpg", Order = 4 },
            new GalleryImage { Id = 5, ImageUrl = "img/course-3.jpg", Order = 5 },
            new GalleryImage { Id = 6, ImageUrl = "img/course-1.jpg", Order = 6 });

        modelBuilder.Entity<SectionHeading>().HasData(
            new SectionHeading { Id = 1, Section = SectionType.Categories, SmallTitle = "Categories", Title = "Courses Categories" },
            new SectionHeading { Id = 2, Section = SectionType.Courses, SmallTitle = "Courses", Title = "Popular Courses" },
            new SectionHeading { Id = 3, Section = SectionType.Instructors, SmallTitle = "Instructors", Title = "Expert Instructors" },
            new SectionHeading { Id = 4, Section = SectionType.Testimonials, SmallTitle = "Testimonial", Title = "Our Students Say!" });
    }
}
