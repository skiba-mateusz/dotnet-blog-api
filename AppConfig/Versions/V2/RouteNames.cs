namespace Blog.AppConfig.Versions.V2;

public static class RouteNames
{
    private const string Base = "V2/";

    public static class Auth
    {
        private const string Prefix = Base + "Auth";
        public const string Register = Prefix + "/Register";
        public const string Login = Prefix + "/Login";

    }
}
