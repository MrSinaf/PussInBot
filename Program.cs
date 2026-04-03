using PussInBot;

var token = Environment.GetEnvironmentVariable("TOKEN");
if (token == null)
	throw new Exception("Missing 'TOKEN' environment variable (╯▔皿▔)╯");

await Bot.Start(token);