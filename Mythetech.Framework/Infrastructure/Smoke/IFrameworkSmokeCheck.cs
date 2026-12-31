namespace Mythetech.Framework.Infrastructure.Smoke;

/// <summary>
/// A general Framework check for a part that Mythetech.Framework doesn't contain. That part registers it, and
/// <see cref="FrameworkSmokeChecks"/> returns it only in an app that called AddSmokeChecks().
/// </summary>
internal interface IFrameworkSmokeCheck : ISmokeCheck;
