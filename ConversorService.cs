using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;

static class ConversorService
{
    public static async Task<(bool Ok, string Mensagem)> ConverterAsync(string? entrada, string? formato)
    {
        string? caminhoLimpo = entrada?.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(caminhoLimpo) || !File.Exists(caminhoLimpo))
            return (false, "Arquivo de entrada não encontrado.");

        string? fmt = formato?.Trim().ToLowerInvariant();
        if (!TryObterEncoder(fmt, out IImageEncoder? encoder, out string extensao) || encoder is null)
            return (false, "Formato inválido. Use: jpg, jpeg, png ou webp.");

        string pasta = Path.GetDirectoryName(caminhoLimpo) ?? ".";
        string nomeSemExtensao = Path.GetFileNameWithoutExtension(caminhoLimpo);
        string saida = Path.Combine(pasta, $"{nomeSemExtensao}_convertida{extensao}");

        try
        {
            using Image imagem = await Image.LoadAsync(caminhoLimpo);
            await imagem.SaveAsync(saida, encoder);
            return (true, $"Salvo em: {saida}");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao converter: {ex.Message}");
        }
    }

    private static bool TryObterEncoder(string? formato, out IImageEncoder? encoder, out string extensao)
    {
        switch (formato)
        {
            case "jpg":
            case "jpeg":
                encoder = new JpegEncoder { Quality = 85 };
                extensao = $".{formato}";
                return true;

            case "png":
                encoder = new PngEncoder();
                extensao = ".png";
                return true;

            case "webp":
                encoder = new WebpEncoder { Quality = 85 };
                extensao = ".webp";
                return true;

            default:
                encoder = null;
                extensao = string.Empty;
                return false;
        }
    }
}
