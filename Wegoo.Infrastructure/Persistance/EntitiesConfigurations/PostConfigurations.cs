
using Microsoft.EntityFrameworkCore;

namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class PostConfigurations : IEntityTypeConfiguration<Post>
{
  public void Configure(EntityTypeBuilder<Post> builder)
  {

    builder.HasData(
    [


    // USER 1 POSTS
    new Post { Id = 1, Content = @"Today I finally started working on my social media application using ASP.NET
        Core and JavaScript, and honestly it feels amazing to see everything coming together step by step after all the
        planning and learning.🌍", UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b",
      NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27),
      CreatedBy="Admin" ,ImgName="1.jpg"},

        new Post { Id = 2, Content ="My journey in web development has been full of challenges, but every bug I fix and every feature I build makes me more confident and motivated to keep improving my skills."
, UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin",ImgName="2.jpg" },
        new Post { Id = 3, Content = "I spent the whole day debugging an issue in Entity Framework Core, and even though it was frustrating at first, I learned a lot about how relationships and migrations actually work behind the scenes."
, UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin",ImgName="3.jpg" },
        new Post { Id = 4, Content ="Nothing beats the feeling of writing clean code, organizing your project structure properly, and seeing your application run smoothly without errors after hours of hard work."
, UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin" },
        new Post { Id = 5, Content = "Working on both frontend and backend at the same time is not easy, but it really helps me understand how everything connects together in a real-world application."
, UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin" },

        // USER 2 POSTS
        new Post { Id = 6, Content = "Sometimes I feel overwhelmed by the amount of things I need to learn as a developer, but I remind myself that consistency and daily practice will eventually lead me to where I want to be."
, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1",ImgName="4.jpg" },
        new Post { Id = 7, Content = "Today I improved the UI of my application and added some animations, and it made a huge difference in how the app feels and how users might interact with it."
, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", NrOfReports = 0, IsPrivate = false, IsDeleted = false , CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1",ImgName="5.jpg"},
        new Post { Id = 8, Content ="I really enjoy solving complex problems in programming because it pushes me to think differently and explore new approaches that I wouldn’t normally consider.", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1",ImgName="6.jpg" },
        new Post { Id = 9, Content = "Building a full-stack application from scratch is one of the most challenging things I have done, but it is also one of the most rewarding experiences in my learning journey."
, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", NrOfReports = 0, IsPrivate = false, IsDeleted = false , CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1"},
        new Post { Id = 10, Content ="I am trying to focus more on writing maintainable and scalable code instead of just making things work, because I know this will make a big difference in real projects."
, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1" ,ImgName="7.jpg"}

]
    );

        builder.HasMany(x => x.Likes)
          .WithOne(x => x.Post)
          .HasForeignKey(x => x.PostId)
          .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x=>x.Reports)
            .WithOne(x => x.Post)
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.NoAction);
    
    }


}
