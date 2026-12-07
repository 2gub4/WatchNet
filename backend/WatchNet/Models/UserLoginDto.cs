using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Models;

public record UserLoginDto(long Id, string UserId, DateTime LoginTime, LoginMethod Method)
{
    public static readonly Expression<Func<UserLogin, UserLoginDto>> Projection =
        e => new UserLoginDto(e.Id, e.UserId, e.LoginTime, e.Method);

    public static UserLoginDto FromEntity(UserLogin entity) =>
        new(entity.Id, entity.UserId, entity.LoginTime, entity.Method);

    public UserLogin ToEntity() =>
        new()
        {
            Id = Id,
            UserId = UserId,
            LoginTime = LoginTime,
            Method = Method
        };

    public override string ToString() =>
        $"{LoginTime.ToUniversalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC";

    public string ToHtmlString() => $"<li>{WebUtility.HtmlEncode(ToString())}</li>";

    public TemplateValue ToTemplateValue() =>
        TemplateValue.FromFragments(ToHtmlString(), $"\u2022 {ToString()}");
}
