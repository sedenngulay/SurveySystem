using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Entities;

namespace SurveySystem.Infrastructure.Persistence;

public class SurveyDbContext : DbContext
{
    public SurveyDbContext(DbContextOptions<SurveyDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<AnswerTemplate> AnswerTemplates => Set<AnswerTemplate>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Survey> Surveys => Set<Survey>();
    public DbSet<SurveyQuestion> SurveyQuestions => Set<SurveyQuestion>();
    public DbSet<SurveyAssignment> SurveyAssignments => Set<SurveyAssignment>();
    public DbSet<SurveyResponse> SurveyResponses => Set<SurveyResponse>();
    public DbSet<SurveyAnswer> SurveyAnswers => Set<SurveyAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // USER
        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Email).IsRequired().HasMaxLength(256);
            b.HasIndex(x => x.Email).IsUnique();
            b.Property(x => x.PasswordHash).IsRequired();
            b.Property(x => x.Role).IsRequired();
        });

        // ANSWER TEMPLATE
        modelBuilder.Entity<AnswerTemplate>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);

            b.HasMany<AnswerOption>()
             .WithOne()
             .HasForeignKey(x => x.AnswerTemplateId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ANSWER OPTION
        modelBuilder.Entity<AnswerOption>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Text).IsRequired().HasMaxLength(200);
            b.Property(x => x.Order).IsRequired();
        });

        //QUESTION
        modelBuilder.Entity<Question>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Text).IsRequired().HasMaxLength(500);

            b.HasOne(x => x.AnswerTemplate)
             .WithMany()
             .HasForeignKey(x => x.AnswerTemplateId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.AnswerTemplateId);
        });

        //SURVEY
        modelBuilder.Entity<Survey>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).IsRequired().HasMaxLength(200);
            b.Property(x => x.Description).HasMaxLength(2000);
            b.Property(x => x.StartDate).IsRequired();
            b.Property(x => x.EndDate).IsRequired();
            b.Property(x => x.IsActive).IsRequired();

            b.HasMany(x => x.Questions)
                .WithOne()
                .HasForeignKey(x => x.SurveyId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.Assignments)
                .WithOne()
                .HasForeignKey(x => x.SurveyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        //SURVEYQUESTION
        modelBuilder.Entity<SurveyQuestion>(b =>
        {
            b.HasKey(x => new { x.SurveyId, x.QuestionId });
            b.Property(x => x.Order).IsRequired();
            b.HasIndex(x => new { x.SurveyId, x.Order }).IsUnique();

            b.HasOne<Question>()
                .WithMany()
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        //SURVEYASSIGNMENT
        modelBuilder.Entity<SurveyAssignment>(b =>
        {
            b.HasKey(x => new { x.SurveyId, x.UserId });
            b.Property(x => x.AssignedAt).IsRequired();

            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        //SURVEYRESPONSE
        modelBuilder.Entity<SurveyResponse>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.SurveyId).IsRequired();
            b.Property(x => x.UserId).IsRequired();
            b.Property(x => x.SubmittedAt).IsRequired();

            b.HasIndex(x => new { x.SurveyId, x.UserId }).IsUnique();

            b.HasMany(x => x.Answers)
             .WithOne()
             .HasForeignKey(x => x.SurveyResponseId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne<Survey>()
             .WithMany()
             .HasForeignKey(x => x.SurveyId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne<User>()
             .WithMany()
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        //SURVEYANSWER
        modelBuilder.Entity<SurveyAnswer>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.QuestionId).IsRequired();
            b.Property(x => x.SelectedOptionId).IsRequired();

            b.HasOne<Question>()
             .WithMany()
             .HasForeignKey(x => x.QuestionId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne<AnswerOption>()
             .WithMany()
             .HasForeignKey(x => x.SelectedOptionId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.SurveyResponseId, x.QuestionId }).IsUnique();
        });
    }
}