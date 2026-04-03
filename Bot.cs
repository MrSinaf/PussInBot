using System.Reflection;
using System.Timers;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Newtonsoft.Json.Linq;
using SkiaSharp;
using Timer = System.Timers.Timer;

namespace PussInBot;

public class Bot
{
	public static HttpClient http { get; } = new ();
	public static DiscordSocketClient client { get; private set; } = null!;
	
	private static readonly Lock lockObj = new ();
	private readonly string[] welcomeMessages;
	private readonly string[] statusMessages;
	
	private readonly InteractionService interactions;
	
	private Bot()
	{
		DrawUtils.Init();
		
		client = new DiscordSocketClient(
			new DiscordSocketConfig
			{
				UseInteractionSnowflakeDate = false,
				GatewayIntents = GatewayIntents.GuildMessages | GatewayIntents.Guilds
			}
		);
		interactions = new InteractionService(client);
		interactions.Log += ClientOnLog;
		
		
		var messages = JObject.Parse(File.ReadAllText("assets/messages.json"));
		welcomeMessages = messages["Welcome"]?.ToObject<string[]>() ?? [""];
		statusMessages = messages["Statut"]?.ToObject<string[]>() ?? [""];
		
		client.Log += ClientOnLog;
		client.Ready += ClientOnReady;
		client.UserJoined += ClientOnUserJoined;
		client.InteractionCreated += ClientOnInteractionCreated;
	}
	
	public static async Task Start(string token)
	{
		_ = new Bot();
		await client.LoginAsync(TokenType.Bot, token);
		await client.StartAsync();
		
		await Task.Delay(-1);
	}
	
	#region ClientEvents
	
	private async Task ClientOnUserJoined(SocketGuildUser user)
	{
		using var background = SKImage.FromEncodedData("assets/images/welcome.png");
		using var surface = SKSurface.Create(background.Info);
		using var canvas = surface.Canvas;
		canvas.DrawImage(background, 0, 0);
		
		var font = DrawUtils.mainFont;
		using (var paint = new SKPaint())
		{
			paint.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, .35f);
			paint.IsAntialias = true;
			
			font.Size = 38;
			paint.Color = new SKColor(140, 158, 255);
			canvas.DrawText(
				DrawUtils.BreakTextMeasured(paint, user.Username.ToUpper(), 440),
				350,
				88,
				SKTextAlign.Center,
				font,
				paint
			);
			
			font.Size = 16;
			paint.Color = SKColors.White;
			canvas.DrawText(
				welcomeMessages[Random.Shared.Next(welcomeMessages.Length)],
				557,
				122,
				SKTextAlign.Right,
				font,
				paint
			);
		}
		
		using var avatar = await DrawUtils.CreateAvatar(user.GetAvatarUrl(), 78);
		canvas.DrawImage(avatar, 24, 36);
		
		await using var memoryStream = DrawUtils.GetMemoryStream(surface);
		var channel = await client.Rest.GetChannelAsync(Ids.MAIN_CHAT) as ITextChannel;
		await channel.SendFileAsync(memoryStream, $"welcome_{user.Username}.png");
	}
	
	private async Task ClientOnInteractionCreated(SocketInteraction interaction)
	{
		var context = new SocketInteractionContext(client, interaction);
		await interactions.ExecuteCommandAsync(context, null);
	}
	
	private async Task ClientOnReady()
	{
		await interactions.AddModulesAsync(Assembly.GetEntryAssembly(), null);
		await interactions.RegisterCommandsGloballyAsync();
		
		ChangeStatus(null, null);
		var timer = new Timer(120_000);	// 2 minutes
		timer.Elapsed += ChangeStatus;
		timer.Start();
	}
	
	private void ChangeStatus(object? state, ElapsedEventArgs? args)
		=> client.SetCustomStatusAsync(statusMessages[Random.Shared.Next(statusMessages.Length)]);
	
	private static Task ClientOnLog(LogMessage logMessage)
	{
		lock (lockObj)
		{
			var currentDate = DateTime.Now;
			var (type, color) = logMessage.Severity switch
			{
				LogSeverity.Critical => ("CRI", ConsoleColor.DarkMagenta),
				LogSeverity.Error    => ("ERR", ConsoleColor.Red),
				LogSeverity.Warning  => ("WAR", ConsoleColor.Yellow),
				LogSeverity.Info     => ("INF", ConsoleColor.Green),
				LogSeverity.Verbose  => ("VER", ConsoleColor.White),
				_                    => ("DEB", ConsoleColor.Blue)
			};
			Console.ResetColor();
			Console.Write($"[{currentDate:HH:mm:ss.fff} ");
			Console.ForegroundColor = color;
			Console.Write(type);
			Console.ResetColor();
			Console.Write($"] {logMessage.Message}\n{logMessage.Exception}");
		}
		
		return Task.CompletedTask;
	}
	
	#endregion
}