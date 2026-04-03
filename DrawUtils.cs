using SkiaSharp;

namespace PussInBot;

public static class DrawUtils
{
	public static SKFont mainFont;
	
	public static void Init()
	{
		mainFont = new SKFont(SKTypeface.FromStream(File.OpenRead("assets/fonts/bungee.ttf")), 24);
	}
	
	public static MemoryStream GetMemoryStream(SKSurface surface)
	{
		using var image = surface.Snapshot();
		using var data = image.Encode(SKEncodedImageFormat.Png, 100);
		return new MemoryStream(data.ToArray());
	}
	
	public static async Task<SKImage> CreateAvatar(string? url, ushort size = 128)
	{
		var halfSize = size / 2;
		await using var streamUserAvatar = await Bot.http.GetStreamAsync(
			url ?? Bot.client.CurrentUser.GetAvatarUrl()
		);
		using var originalImage = SKImage.FromEncodedData(streamUserAvatar);
		using var resizedBitmap = new SKBitmap(size, size);
		using var resizedCanvas = new SKCanvas(resizedBitmap);
		
		resizedCanvas.DrawImage(originalImage, new SKRect(0, 0, size, size));
		using (var paint = new SKPaint())
		{
			paint.Shader = SKShader.CreateRadialGradient(
				new SKPoint(halfSize, halfSize),
				halfSize,
				[SKColors.Black, SKColors.Transparent],
				[.85f, 1],
				SKShaderTileMode.Clamp
			);
			paint.BlendMode = SKBlendMode.DstIn;
			resizedCanvas.DrawRect(0, 0, size, size, paint);
		}
		
		return SKImage.FromBitmap(resizedBitmap);
	}
	
	public static string BreakTextMeasured(SKPaint paint, string text, int maxWidth)
	{
		paint.BreakText(text, maxWidth, out _, out var measuredText);
		if (text.Length > measuredText.Length)
			measuredText = measuredText[..^2] + "...";
		return measuredText;
	}
}