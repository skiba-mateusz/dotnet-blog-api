namespace Blog.AppConfig.Versions.V1;

public static class RouteNames
{
    private const string Base = "V1/";
    private const string IdSelector = "/{id:guid}";

    public static class Thread
    {
        private const string Prefix = Base + "Threads";
        public const string List = Prefix;
        public const string Get = Prefix + IdSelector;
        public const string Create = Prefix;
        public const string Update = Prefix + IdSelector;
        public const string Delete = Prefix + IdSelector;

    }
}
