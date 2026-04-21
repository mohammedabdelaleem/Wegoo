using System.Security.Claims;
using System.Text.RegularExpressions;
using Wegoo.Utilities.Abstractions.RegEx;

namespace Wegoo.Utilities.Extensions;

public static class HashtagExtenstions
{
    public static List<string> GetHashtags(this string postContent)
    {
        // this is the #first  and #second #third #first.
        var hastagPattern = new Regex(RegexPatterns.Hashtag);
        var matches = hastagPattern.Matches(postContent)
            .Select(match => match.Value.TrimEnd('.', ',', '?', '!').ToLower()) /// 
            .Distinct()
            .ToList();

        return matches;
    }

}
