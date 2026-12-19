using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .StartWithClassicDesktopLifetime(args);

class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = CriarJanela();
        }
        base.OnFrameworkInitializationCompleted();
    }

    private static Window CriarJanela()
    {
        var fundoJanela = new SolidColorBrush(Color.Parse("#14181F"));
        var fundoCampo = new SolidColorBrush(Color.Parse("#1E2530"));
        var bordaCampo = new SolidColorBrush(Color.Parse("#334155"));
        var textoClaro = new SolidColorBrush(Color.Parse("#F3F6FA"));
        var textoSecundario = new SolidColorBrush(Color.Parse("#9AA6B8"));
        var corAtivo = new SolidColorBrush(Color.Parse("#16A34A"));
        var corInativo = new SolidColorBrush(Color.Parse("#263040"));

        string formatoSelecionado = "jpg";

        var janela = new Window
        {
            Title = "Conversor de Imagem",
            Width = 580,
            Height = 400,
            MinWidth = 450,
            MinHeight = 350,
            Background = fundoJanela
        };

        var lblTitulo = new TextBlock
        {
            Text = "Conversor de Imagem",
            FontSize = 20,
            FontWeight = FontWeight.Bold,
            Foreground = textoClaro
        };

        var lblSubtitulo = new TextBlock
        {
            Text = "Converta arquivos entre JPG, JPEG, PNG e WEBP.",
            FontSize = 13,
            Foreground = textoSecundario
        };

        var lblPasso1 = new TextBlock
        {
            Text = "1. Imagem de origem",
            FontWeight = FontWeight.SemiBold,
            Foreground = textoClaro
        };

        var txtCaminho = new TextBox
        {
            Watermark = "Ex.: /home/pedro/Downloads/Santos.png",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Background = fundoCampo,
            Foreground = textoClaro,
            BorderBrush = bordaCampo,
            Padding = new Thickness(10, 8)
        };

        var btnEscolher = new Button
        {
            Content = "Procurar arquivo...",
            Padding = new Thickness(14, 8),
            Background = corInativo,
            Foreground = textoClaro,
            BorderBrush = bordaCampo,
            Margin = new Thickness(8, 0, 0, 0)
        };

        var linhaArquivo = new DockPanel
        {
            LastChildFill = true
        };
        DockPanel.SetDock(btnEscolher, Dock.Right);
        linhaArquivo.Children.Add(btnEscolher);
        linhaArquivo.Children.Add(txtCaminho);

        var lblPasso2 = new TextBlock
        {
            Text = "2. Escolha o formato de saída (selecionado: jpg)",
            FontWeight = FontWeight.SemiBold,
            Foreground = textoClaro
        };

        string[] formatos = { "jpg", "jpeg", "png", "webp" };
        var botoesFormato = new Dictionary<string, Button>();
        var linhaFormatos = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8
        };

        void AtualizarVisualFormatos()
        {
            lblPasso2.Text = $"2. Escolha o formato de saída (selecionado: {formatoSelecionado})";
            foreach (var par in botoesFormato)
            {
                bool estaSelecionado = par.Key == formatoSelecionado;
                par.Value.Background = estaSelecionado ? corAtivo : corInativo;
                par.Value.BorderBrush = estaSelecionado
                    ? new SolidColorBrush(Color.Parse("#4ADE80"))
                    : bordaCampo;
            }
        }

        foreach (string fmt in formatos)
        {
            var btnFmt = new Button
            {
                Content = fmt.ToUpperInvariant(),
                Padding = new Thickness(14, 8),
                Foreground = textoClaro,
                BorderThickness = new Thickness(1)
            };

            btnFmt.Click += (_, _) =>
            {
                formatoSelecionado = fmt;
                AtualizarVisualFormatos();
            };

            botoesFormato[fmt] = btnFmt;
            linhaFormatos.Children.Add(btnFmt);
        }

        AtualizarVisualFormatos();

        var btnConverter = new Button
        {
            Content = "Converter imagem",
            Padding = new Thickness(18, 10),
            FontWeight = FontWeight.SemiBold,
            Background = new SolidColorBrush(Color.Parse("#2563EB")),
            Foreground = textoClaro
        };

        var lblStatus = new TextBlock
        {
            Text = "Escolha a imagem, clique no formato desejado (JPG, JPEG, PNG ou WEBP) e clique em Converter imagem.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = new SolidColorBrush(Color.Parse("#CBD5E1")),
            FontSize = 13
        };

        var cartaoStatus = new Border
        {
            Background = fundoCampo,
            BorderBrush = bordaCampo,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12),
            Child = lblStatus
        };

        btnEscolher.Click += async (_, _) =>
        {
            var arquivos = await janela.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Selecione uma imagem",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("Imagens")
                    {
                        Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.webp" }
                    }
                }
            });

            if (arquivos.Count > 0)
            {
                string? caminhoLocal = arquivos[0].TryGetLocalPath();
                if (!string.IsNullOrWhiteSpace(caminhoLocal))
                {
                    txtCaminho.Text = caminhoLocal;
                    lblStatus.Text = $"Imagem carregada. Formato atual: {formatoSelecionado.ToUpperInvariant()}.";
                    lblStatus.Foreground = new SolidColorBrush(Color.Parse("#86EFAC"));
                }
            }
        };

        btnConverter.Click += async (_, _) =>
        {
            btnConverter.IsEnabled = false;
            btnEscolher.IsEnabled = false;
            lblStatus.Text = $"Convertendo para {formatoSelecionado.ToUpperInvariant()}...";
            lblStatus.Foreground = new SolidColorBrush(Color.Parse("#93C5FD"));

            var resultado = await ConversorService.ConverterAsync(txtCaminho.Text, formatoSelecionado);

            lblStatus.Text = resultado.Mensagem;
            lblStatus.Foreground = resultado.Ok
                ? new SolidColorBrush(Color.Parse("#86EFAC"))
                : new SolidColorBrush(Color.Parse("#FCA5A5"));

            btnConverter.IsEnabled = true;
            btnEscolher.IsEnabled = true;
        };

        var painel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 12,
            Children =
            {
                lblTitulo,
                lblSubtitulo,
                lblPasso1,
                linhaArquivo,
                lblPasso2,
                linhaFormatos,
                btnConverter,
                cartaoStatus
            }
        };

        janela.Content = painel;
        return janela;
    }
}
