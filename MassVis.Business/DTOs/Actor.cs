using MassVis.Data.Enums;

namespace MassVis.Business.DTOs;

public sealed record Actor(string UserId, string Name, UserRole Role, string WorkingLanguage = "sv");
