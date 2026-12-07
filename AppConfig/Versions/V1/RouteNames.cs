namespace Blog.AppConfig.Versions.V1;

public static class RouteNames
{
    private const string Base = "V1/";
    private const string IdSelector = "/{id:guid}";
    private const string ThreadIdSelector = "/{threadId:guid}";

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

    }
}
