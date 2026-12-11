namespace Blog.AppConfig.Identity;

public static class Rights
{
    public static class Thread
    {
        public const string List = "thread.list";
        public const string Get = "thread.get";
        public const string Create = "thread.Create";
        public const string Delete = "thread.Delete";
        public const string Update = "thread.Update";
    }

    public static class Post
    {
        public const string List = "post.list";
        public const string Get = "post.get";
        public const string Create = "post.Create";
        public const string Delete = "post.Delete";
        public const string Update = "post.Update";
        public const string Restore = "post.restore";

    }

    public static class Comment
    {
        public const string List = "comment.list";
        public const string Get = "comment.get";
        public const string Create = "comment.Create";
        public const string Delete = "comment.Delete";
        public const string Update = "comment.Update";
    }

    public static class User
    {
        public const string List = "user.list";
        public const string GetProfile = "user.getProfile";
        public const string Me = "user.me";
        public const string Create = "user.Create";
        public const string Delete = "user.Delete";
        public const string Update = "user.Update";
        public const string Block = "user.block";
    }
}
