using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using ImagePreviewerCover = AtomUI.Desktop.Controls.ImagePreviewerCover;
using AtomImagePreviewer = AtomUI.Desktop.Controls.ImagePreviewer;
using AtomImageGroupPreviewer = AtomUI.Desktop.Controls.ImageGroupPreviewer;
using ImagePreviewItem = AtomUI.Desktop.Controls.ImagePreviewItem;
using ImageSource = AtomUI.Controls.ImageSource;

namespace AtomUI.Performance;

internal static partial class Program
{
    // ImagePreviewer API 演进：ItemsSource 从 string[] 变为 IEnumerable<ImagePreviewItem>，
    // 图片地址需通过 ImageSource.Parse 包装；FallbackImageSrc / CoverImageSrc 已移除，
    // 分别由 ImagePreviewItem.FallbackSource / ThumbnailSource 取代。
    private static readonly ImagePreviewItem[] ImagePreviewerDefaultImages =
        CreateImagePreviewerItems(GetImagePreviewerAssetUri("1.png"));

    private static readonly ImagePreviewItem[] ImagePreviewerThreeImages =
        CreateImagePreviewerItems(
            GetImagePreviewerAssetUri("4.webp"),
            GetImagePreviewerAssetUri("5.webp"),
            GetImagePreviewerAssetUri("6.webp"));

    private static readonly ImagePreviewItem[] ImagePreviewerTwoImages =
        CreateImagePreviewerItems(
            GetImagePreviewerAssetUri("2.svg"),
            GetImagePreviewerAssetUri("3.svg"));

    private static readonly string ImagePreviewerFallbackImage = GetImagePreviewerAssetUri("Fallback.png");
    private static readonly string ImagePreviewerBlurImage = GetImagePreviewerAssetUri("Blur.png");

    private static IReadOnlyList<PerfScenario> CreateImagePreviewerScenarios()
    {
        return
        [
            new PerfScenario("ImagePreviewer.Basic", _ => CreateBasicImagePreviewer())
            {
                CreateWindow = static () => CreateImagePreviewerWindow(1)
            },
            new PerfScenario("ImagePreviewer.Fallback", _ => CreateFallbackImagePreviewer())
            {
                CreateWindow = static () => CreateImagePreviewerWindow(1)
            },
            new PerfScenario("ImagePreviewer.MultiSource", _ => CreateMultiSourceImagePreviewer())
            {
                CreateWindow = static () => CreateImagePreviewerWindow(1)
            },
            new PerfScenario("ImagePreviewer.CustomCover", _ => CreateCustomCoverImagePreviewer())
            {
                CreateWindow = static () => CreateImagePreviewerWindow(1)
            },
            new PerfScenario("ImageGroupPreviewer.TwoSvg", _ => CreateImageGroupPreviewer())
            {
                CreateWindow = static () => CreateImagePreviewerWindow(2)
            },
            new PerfScenario("ImagePreviewer.GalleryShape", _ => CreateImagePreviewerGalleryShape())
            {
                CreateWindow = static () => CreateImagePreviewerWindow(6)
            }
        ];
    }

    private static Window CreateImagePreviewerWindow(int coversPerRoot)
    {
        var window = new Window();
        // The shared runner drains the dispatcher, but SVG decoding may still be in flight.
        // Finish every cover in both warm-up and measurement before the batch can close.
        window.Opened += (_, _) =>
        {
            window.UpdateLayout();
            var expected = ((Panel)window.Content!).Children.Count * coversPerRoot;
            var covers = window.GetVisualDescendants().OfType<ImagePreviewerCover>().ToArray();
            if (expected == 0 || covers.Length != expected)
            {
                throw new InvalidOperationException($"Expected {expected} preview covers, found {covers.Length}.");
            }

            static bool IsReady(ImagePreviewerCover cover) =>
                cover.ImageSource is not null && !cover.IsLoading && !cover.IsFailed;

            if (!WaitUntil(() => Array.TrueForAll(covers, IsReady), "preview cover load"))
            {
                throw new TimeoutException($"Only {covers.Count(IsReady)} of {expected} covers loaded.");
            }
        };
        return window;
    }

    private static ImagePreviewItem[] CreateImagePreviewerItems(params string[] sources)
    {
        return sources
            .Select(source => new ImagePreviewItem(ImageSource.Parse(source)))
            .ToArray();
    }

    private static AtomImagePreviewer CreateBasicImagePreviewer()
    {
        return new AtomImagePreviewer
        {
            Width       = 200,
            ItemsSource = ImagePreviewerDefaultImages
        };
    }

    private static AtomImagePreviewer CreateFallbackImagePreviewer()
    {
        // FallbackImageSrc 已移除：回退图改为 ImagePreviewItem.FallbackSource
        return new AtomImagePreviewer
        {
            Width       = 200,
            ItemsSource = new[]
            {
                new ImagePreviewItem(ImageSource.Parse(GetImagePreviewerAssetUri("1.png")))
                {
                    FallbackSource = ImageSource.Parse(ImagePreviewerFallbackImage)
                }
            }
        };
    }

    private static AtomImagePreviewer CreateMultiSourceImagePreviewer()
    {
        return new AtomImagePreviewer
        {
            Width       = 200,
            ItemsSource = ImagePreviewerThreeImages
        };
    }

    private static AtomImagePreviewer CreateCustomCoverImagePreviewer()
    {
        // CoverImageSrc 已移除：自定义封面改为 ImagePreviewItem.ThumbnailSource
        return new AtomImagePreviewer
        {
            Width       = 200,
            ItemsSource = new[]
            {
                new ImagePreviewItem(ImageSource.Parse(GetImagePreviewerAssetUri("1.png")))
                {
                    ThumbnailSource = ImageSource.Parse(ImagePreviewerBlurImage)
                }
            }
        };
    }

    private static AtomImageGroupPreviewer CreateImageGroupPreviewer()
    {
        return new AtomImageGroupPreviewer
        {
            CoverWidth  = 200,
            CoverHeight = 200,
            ItemsSource = ImagePreviewerTwoImages
        };
    }

    private static Control CreateImagePreviewerGalleryShape()
    {
        return new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing     = 20,
            Children =
            {
                CreateBasicImagePreviewer(),
                CreateFallbackImagePreviewer(),
                CreateMultiSourceImagePreviewer(),
                CreateCustomCoverImagePreviewer(),
                CreateImageGroupPreviewer()
            }
        };
    }

    private static string GetImagePreviewerAssetUri(string fileName)
    {
        var path = Path.GetFullPath(Path.Combine(
            "controlgallery",
            "AtomUIGallery",
            "Assets",
            "ImagePreviewerShowCase",
            fileName));
        return new Uri(path).AbsoluteUri;
    }
}
