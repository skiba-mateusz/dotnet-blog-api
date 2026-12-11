namespace Blog.Model.Identity.Dto.Requests;

public interface IRegisterUserRequest
{
   string Username { get; set; }
   string Email { get; set;  }
   string Password { get; set;  }
}
