
using Microsoft.EntityFrameworkCore;

namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class PostConfigurations : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {


        builder.HasMany(x => x.Likes)
          .WithOne(x => x.Post)
          .HasForeignKey(x => x.PostId)
          .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Reports)
            .WithOne(x => x.Post)
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.NoAction);





        builder.HasData(
   [


   // USER 1 POSTS
   new Post { Id = 1, Content = @"Today I finally started working on my social media application using ASP.NET
        Core and JavaScript, and honestly it feels amazing to see everything coming together step by step after all the
        planning and learning.🌍", UserId = DefaultUsers.AdminId,
      NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27),
      CreatedBy="Admin" ,ImgName="1.jpg"},

        new Post { Id = 2, Content ="My journey in web development has been full of challenges, but every bug I fix and every feature I build makes me more confident and motivated to keep improving my skills."
, UserId = DefaultUsers.AdminId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin",ImgName="2.jpg" },
        new Post { Id = 3, Content = "I spent the whole day debugging an issue in Entity Framework Core, and even though it was frustrating at first, I learned a lot about how relationships and migrations actually work behind the scenes."
, UserId = DefaultUsers.AdminId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin",ImgName="3.jpg" },
        new Post { Id = 4, Content ="Nothing beats the feeling of writing clean code, organizing your project structure properly, and seeing your application run smoothly without errors after hours of hard work."
, UserId = DefaultUsers.AdminId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin" },
        new Post { Id = 5, Content = "Working on both frontend and backend at the same time is not easy, but it really helps me understand how everything connects together in a real-world application."
, UserId = DefaultUsers.AdminId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="Admin" },

        // USER 2 POSTS
        new Post { Id = 6, Content = "Sometimes I feel overwhelmed by the amount of things I need to learn as a developer, but I remind myself that consistency and daily practice will eventually lead me to where I want to be."
, UserId = DefaultUsers.UserId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1",ImgName="4.jpg" },
        new Post { Id = 7, Content = "Today I improved the UI of my application and added some animations, and it made a huge difference in how the app feels and how users might interact with it."
, UserId = DefaultUsers.UserId, NrOfReports = 0, IsPrivate = false, IsDeleted = false , CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1",},
        new Post { Id = 8, Content ="I really enjoy solving complex problems in programming because it pushes me to think differently and explore new approaches that I wouldn’t normally consider.", UserId = DefaultUsers.UserId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1"},
        new Post { Id = 9, Content = "Building a full-stack application from scratch is one of the most challenging things I have done, but it is also one of the most rewarding experiences in my learning journey."
, UserId = DefaultUsers.UserId, NrOfReports = 0, IsPrivate = false, IsDeleted = false , CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1"},
        new Post { Id = 10, Content ="I am trying to focus more on writing maintainable and scalable code instead of just making things work, because I know this will make a big difference in real projects."
, UserId = DefaultUsers.UserId, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 27), CreatedBy="User1" ,},



        // USER 3 POSTS
new Post { Id = 11, Content = "Learning Docker has completely changed how I think about deploying applications and managing development environments.", UserId = DefaultUsers.UserId1, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 28), CreatedBy="User2" },
new Post { Id = 12, Content = "Today I spent some time optimizing database queries and the performance improvement was more noticeable than I expected.", UserId = DefaultUsers.UserId1, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 28), CreatedBy="User2" },
new Post { Id = 13, Content = "Every project teaches me something new, and that is one of the reasons I enjoy software development so much.", UserId = DefaultUsers.UserId1, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 28), CreatedBy="User2" },
new Post { Id = 14, Content = "Understanding design patterns has helped me write cleaner and more maintainable code in large projects.", UserId = DefaultUsers.UserId1, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 28), CreatedBy="User2" },
new Post { Id = 15, Content = "I enjoy collaborating with other developers because it exposes me to different perspectives and solutions.", UserId = DefaultUsers.UserId1, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 28), CreatedBy="User2" },

// USER 4 POSTS
new Post { Id = 16, Content = "Small improvements every day eventually lead to significant progress over time.", UserId = DefaultUsers.UserId2, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 29), CreatedBy="User3" },
new Post { Id = 17, Content = "Today I practiced building APIs and learned several new techniques for handling errors properly.", UserId = DefaultUsers.UserId2, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 29), CreatedBy="User3" },
new Post { Id = 18, Content = "Writing automated tests gives me confidence that my application will continue working after future changes.", UserId = DefaultUsers.UserId2, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 29), CreatedBy="User3" },
new Post { Id = 19, Content = "One of my goals this year is to become better at system design and software architecture.", UserId = DefaultUsers.UserId2, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 29), CreatedBy="User3" },
new Post { Id = 20, Content = "I like reviewing old code because it helps me see how much I have improved over time.", UserId = DefaultUsers.UserId2, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 29), CreatedBy="User3" },

// USER 5 POSTS
new Post { Id = 21, Content = "Today I learned more about authentication and authorization in web applications.", UserId = DefaultUsers.UserId3, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 30), CreatedBy="User4" },
new Post { Id = 22, Content = "The more I practice coding, the more comfortable I become with solving unfamiliar problems.", UserId = DefaultUsers.UserId3, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 30), CreatedBy="User4" },
new Post { Id = 23, Content = "Building side projects is one of the best ways to gain practical experience.", UserId = DefaultUsers.UserId3, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 30), CreatedBy="User4" },
new Post { Id = 24, Content = "I spent time refactoring code today and the project became much easier to understand.", UserId = DefaultUsers.UserId3, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 30), CreatedBy="User4" },
new Post { Id = 25, Content = "Continuous learning is one of the most important parts of being a developer.", UserId = DefaultUsers.UserId3, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 30), CreatedBy="User4" },

// USER 6 POSTS
new Post { Id = 26, Content = "I started exploring cloud technologies and it opened up many new possibilities for deployment.", UserId = DefaultUsers.UserId4, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 31), CreatedBy="User5" },
new Post { Id = 27, Content = "Debugging can be frustrating, but it often teaches the most valuable lessons.", UserId = DefaultUsers.UserId4, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 31), CreatedBy="User5" },
new Post { Id = 28, Content = "Today I improved the accessibility of my application to make it more user friendly.", UserId = DefaultUsers.UserId4, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 31), CreatedBy="User5" },
new Post { Id = 29, Content = "Good documentation can save hours of confusion for future developers.", UserId = DefaultUsers.UserId4, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 31), CreatedBy="User5" },
new Post { Id = 30, Content = "Today I learned a useful shortcut that significantly improved my productivity.", UserId = DefaultUsers.UserId4, NrOfReports = 0, IsPrivate = false, IsDeleted = false, CreatedDate = new DateTime(2026, 3, 31), CreatedBy="User5" },
// USER 7 POST
new Post
{
    Id = 31,
    Content = "Today I learned more about distributed systems and how load balancing helps improve application reliability and scalability.",
    UserId = DefaultUsers.UserId5,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 1),
    CreatedBy = "User6",

},

// USER 8 POST
new Post
{
    Id = 32,
    Content = "I spent some time studying software architecture patterns and gained a better understanding of how large applications are structured.",
    UserId = DefaultUsers.UserId6,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 1),
    CreatedBy = "User7"
},

// USER 9 POST
new Post
{
    Id = 33,
    Content = "Building projects from scratch continues to be the best way for me to apply concepts and improve my development skills.",
    UserId = DefaultUsers.UserId7,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 2),
    CreatedBy = "User8",
},

// USER 10 POST
new Post
{
    Id = 34,
    Content = "Today I explored caching techniques and learned how they can significantly improve application performance.",
    UserId = DefaultUsers.UserId8,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 2),
    CreatedBy = "User9"
},

// USER 11 POST
new Post
{
    Id = 35,
    Content = "One thing I enjoy about programming is that there is always something new to learn and experiment with.",
    UserId = DefaultUsers.UserId9,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 3),
    CreatedBy = "User10",
},

// USER 12 POST
new Post
{
    Id = 36,
    Content = "I worked on improving the responsiveness of my application's user interface and the experience feels much smoother now.",
    UserId = DefaultUsers.UserId10,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 3),
    CreatedBy = "User11"
},

// USER 13 POST
new Post
{
    Id = 37,
    Content = "Reading code written by experienced developers has helped me discover better practices and coding techniques.",
    UserId = DefaultUsers.UserId11,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 4),
    CreatedBy = "User12",
},

// USER 14 POST
new Post
{
    Id = 38,
    Content = "Today I focused on writing cleaner and more maintainable code instead of rushing to complete features.",
    UserId = DefaultUsers.UserId12,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 4),
    CreatedBy = "User13"
},

// USER 15 POST
new Post
{
    Id = 39,
    Content = "Consistency is one of the most important factors in learning software development, and I try to practice every day.",
    UserId = DefaultUsers.UserId13,
    NrOfReports = 0,
    IsPrivate = false,
    IsDeleted = false,
    CreatedDate = new DateTime(2026, 4, 5),
    CreatedBy = "User14",
 
},
]
   );

    }


}
