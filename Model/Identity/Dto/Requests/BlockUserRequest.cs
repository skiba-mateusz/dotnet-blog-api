using System.ComponentModel.DataAnnotations;

namespace Blog.Model.Identity.Dto.Requests;

public class BlockUserRequest
{
    [Range(1, 720)]
    public int Hours { get; set; }
}
