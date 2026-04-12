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
	}
}