using Mapster;

namespace Wegoo.Web.Mapping;

public class MappingConfigurations : IRegister
{
	public void Register(TypeAdapterConfig config)
	{


		////////////////////////
		//config.NewConfig<QuestionRequest, Question>()
		//.Ignore(nameof(Question.Answers));

		config.NewConfig<Post, Post>()
			.Ignore(nameof(Post.User))
			.Ignore(nameof(Post.Comments))
			.Ignore(nameof(Post.Likes))
			.Ignore(nameof(Post.Favourites))
			.Ignore(nameof(Post.Reports));


        config.NewConfig<UpdateProfileVM, ApplicationUser>()
            .Ignore(nameof(ApplicationUser.Posts))
            .Ignore(nameof(ApplicationUser.Comments))
            .Ignore(nameof(ApplicationUser.Likes))
            .Ignore(nameof(ApplicationUser.Favourites))
            .Ignore(nameof(ApplicationUser.Reports))
            .Ignore(nameof(ApplicationUser.Stories));



        config.NewConfig<ApplicationUser, ApplicationUser>()
            .Ignore(nameof(ApplicationUser.Posts))
            .Ignore(nameof(ApplicationUser.Comments))
            .Ignore(nameof(ApplicationUser.Likes))
            .Ignore(nameof(ApplicationUser.Favourites))
            .Ignore(nameof(ApplicationUser.Reports))
            .Ignore(nameof(ApplicationUser.Stories));


		config.NewConfig<UpdateProfileVM, ApplicationUser>()
			.Ignore(nameof(ApplicationUser.Email));


		}
}