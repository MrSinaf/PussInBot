using Discord;
using Discord.Interactions;
using JetBrains.Annotations;
using PussInBot.Data.Entities;
using SkiaSharp;

namespace PussInBot.Commands;

[UsedImplicitly]
public class UserModule : InteractionModuleBase<SocketInteractionContext>
{
	[UsedImplicitly]
	[SlashCommand("check", "Affiche les informations d'un utilisateur ⊙﹏⊙∥.")]
	public async Task Check(
		[Summary("user", "Utilisateur cible pour afficher ses informations.")] IUser? target = null
	)
	{
		await DeferAsync();
		target ??= Context.User;
		if (target.IsBot)
		{
			await RespondAsync("Impossible de check un bot.", ephemeral: true);
			return;
		}
		
		using var background = SKImage.FromEncodedData("assets/images/check.png");
		using var surface = SKSurface.Create(background.Info);
		using var canvas = surface.Canvas;
		canvas.DrawImage(background, 0, 0);
		
		var user = await User.GetInDB(target.Id);
		var font = DrawUtils.mainFont;
		using (var paint = new SKPaint())
		{
			paint.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, .35f);
			paint.Color = SKColors.White;
			paint.IsAntialias = true;
			
			font.Size = 14;
			canvas.DrawText(
				$"{user.Money:### ##0.##}",
				468,
				76,
				SKTextAlign.Right,
				font,
				paint
			);
			canvas.DrawText($"{user.Insects:### ##0}", 468, 97, SKTextAlign.Right, font, paint);
			
			font.Size = 12;
			canvas.DrawText($"{user.LevelXp} xp", 465, 115, SKTextAlign.Right, font, paint);
			canvas.DrawText($"Niv {user.Level}", 36, 115, SKTextAlign.Left, font, paint);
			
			font.Size = 35;
			paint.Color = new SKColor(140, 158, 255);
			canvas.DrawText(
				DrawUtils.BreakTextMeasured(paint, target.GlobalName.ToUpper(), 455),
				250,
				49,
				SKTextAlign.Center,
				font,
				paint
			);
			
			paint.MaskFilter = null;
			canvas.DrawRect(
				33,
				120,
				(float)user.LevelXp / User.XP_PER_LEVEL * 429,
				12,
				paint
			);
		}
		
		using var avatar = await DrawUtils.CreateAvatar(target.GetAvatarUrl(), 84);
		canvas.DrawImage(avatar, 495, 21);
		
		var emotes = (await Context.Client.GetApplicationEmotesAsync()).ToArray();
		var emoteUrl = emotes[Random.Shared.Next(emotes.Length)].Url;
		
		await using var streamEmoji = await Bot.http.GetStreamAsync(emoteUrl);
		using var emoteImage = SKImage.FromEncodedData(streamEmoji);
		canvas.DrawImage(emoteImage, new SKRect(521, 92, 553, 124));
		
		await using var memoryStream = DrawUtils.GetMemoryStream(surface);
		await FollowupWithFileAsync(memoryStream, $"check_{target.Username}.png");
	}
}