namespace Blog.AppConfig.Versions.V1;

public static class RouteNames
{
    private const string Base = "V1/";
    private const string IdSelector = "/{id:guid}";
    private const string ThreadIdSelector = "/{threadId:guid}";
    private const string PostIdSelector = "/{postId:guid}";

    public static class Thread
    {
        private const string Prefix = Base + "Threads";
        public const string List = Prefix;
        public const string Get = Prefix + IdSelector;
        public const string Create = Prefix;
        public const string Update = Prefix + IdSelector;
        public const string Delete = Prefix + IdSelector;
    }

    public static class Post
    {
        private const string ThreadPrefix = Base + "Threads" + ThreadIdSelector + "/Posts";
        private const string Prefix = Base + "Posts";
        public const string List = ThreadPrefix;
        public const string Get = Prefix + IdSelector;
        public const string Create = ThreadPrefix;
        public const string Update = Prefix + IdSelector;
        public const string Delete = Prefix + IdSelector;
        public const string Restore = Prefix + IdSelector + "/Restore";

    }

    public static class Comment
    {
        private const string PostPrefix = Base + "Posts" + PostIdSelector + "/Comments";
        private const string Prefix = Base + "Comments";
        public const string List = PostPrefix;
        public const string Get = Prefix + IdSelector;
        public const string Create = PostPrefix;
        public const string Update = Prefix + IdSelector;
        public const string Delete = Prefix + IdSelector;
    }

    public static class User
    {
        private const string Prefix = Base + "Users";
        public const string List = Prefix;
        public const string GetProfile = Prefix + IdSelector + "/Profile";
        public const string Me = Prefix + "/Me";
        public const string Update = Prefix + IdSelector;
        public const string Delete = Prefix + IdSelector;
        public const string Block = Prefix + IdSelector + "/Block";
        public const string Unblock = Prefix + IdSelector + "/Unblock";
    }

    public static class Auth
    {
        private const string Prefix = Base + "Auth";
        public const string Login = Prefix + "/Login";
        public const string Register = Prefix + "/Register";

    }
}
