using Discord;
using Discord.Interactions;
using JetBrains.Annotations;

namespace PussInBot.Commands;

[UsedImplicitly]
[DefaultMemberPermissions(GuildPermission.Administrator)]
public class AdminModules : InteractionModuleBase<SocketInteractionContext>
{
	[UsedImplicitly]
	[SlashCommand("ping", "Répond avec pong!")]
	public async Task Ping()
	{
		await RespondAsync($"Pong! ({Context.Client.Latency} ms)", ephemeral: true);
	}
	
	[UsedImplicitly]
	[SlashCommand("echo", "Répète le message qui lui est donné.")]
	public async Task Echo(
		string message,
		[Summary("message-id", "ID du message à répondre.")] string? strMessageId = null
	)
	{
		await Context.Channel.SendMessageAsync(
			message,
			messageReference: ulong.TryParse(strMessageId, out var messageId)
					? new MessageReference(messageId)
					: null
		);
		await RespondAsync("C'est à moi, à moi !", ephemeral: true);
	}
}