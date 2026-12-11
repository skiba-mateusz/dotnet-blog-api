using Blog.Model.Forum;

namespace Blog.AppConfig.Identity;

public class RoleRightMap
{
    private static Dictionary<string, List<string>> _roleRightsMap = new Dictionary<string, List<string>>
    {
        { Roles.Admin, new List<string> { Rights.User.List, Rights.Post.Restore, Rights.User.Block } },
        { Roles.User,
            new List<string> {
                Rights.Thread.List, Rights.Thread.Get, Rights.Thread.Create, Rights.Thread.Update, Rights.Thread.Delete,
                Rights.Post.List, Rights.Post.Get, Rights.Post.Create, Rights.Post.Update, Rights.Post.Delete,
                Rights.Comment.List, Rights.Comment.Get, Rights.Comment.Create, Rights.Comment.Update, Rights.Comment.Delete,
                Rights.User.Me, Rights.User.GetProfile, Rights.User.Update, Rights.User.Delete,
            }
        },
    };

    public static bool HasAcces(string right, List<string> roles)
    {
        foreach (var role in roles)
        {
            if (_roleRightsMap.TryGetValue(role, out var rights))
            {
                if (rights.Contains(right))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
