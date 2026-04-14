
using Microsoft.EntityFrameworkCore;

namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class HiddenPostConfigurations : IEntityTypeConfiguration<HiddenPost>
{
  public void Configure(EntityTypeBuilder<HiddenPost> builder)
  {
      builder.HasIndex(x=> new {x.UserId, x.PostId});
  }
}
