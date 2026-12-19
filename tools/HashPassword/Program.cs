using Microsoft.AspNetCore.Identity;

var password = args.Length > 0 ? args[0] : "test";
var hasher = new PasswordHasher<object>();
Console.Write(hasher.HashPassword(new object(), password));
