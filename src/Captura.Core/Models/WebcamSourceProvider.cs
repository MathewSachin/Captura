using System.Threading.Tasks;
using Captura.Loc;
using Captura.Video;
using Captura.Windows.Gdi;

namespace Captura.Webcam
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class WebcamSourceProvider : NotifyPropertyChanged, IVideoSourceProvider
    {
        readonly ILocalizationProvider _loc;
        readonly WebcamModel _webcamModel;

        public WebcamSourceProvider(ILocalizationProvider Loc,
            IIconSet Icons,
            WebcamModel WebcamModel)
        {
            _loc = Loc;
            _webcamModel = WebcamModel;
            Icon = Icons.Webcam;
            Source = new WebcamVideoItem(WebcamModel);

            Loc.LanguageChanged += L => RaisePropertyChanged(nameof(Name));
        }

        public string Name => _loc.WebCam;

        public string Description { get; } = "Record Webcam only";
        public string Icon { get; }

        public IVideoItem Source { get; }

        public bool SupportsStepsMode => false;

        public IBitmapImage Capture(bool IncludeCursor)
        {
            var webcamCapture = _webcamModel.InitCapture();

            try
            {
                return webcamCapture.Value?.Capture(GraphicsBitmapLoader.Instance);
            }
            finally
            {
                _webcamModel.ReleaseCapture();
            }
        }

        /// <summary>
        /// Captures an image, waiting for the Webcam to start and adjust its exposure.
        /// </summary>
        public async Task<IBitmapImage> CaptureAsync()
        {
            const int maxAttempts = 50;
            const int retryDelay = 100;
            const int exposureDelay = 1500;

            var webcamCapture = _webcamModel.InitCapture();

            try
            {
                for (var i = 0; i < maxAttempts && webcamCapture.Value != null; ++i)
                {
                    using (var firstFrame = webcamCapture.Value.Capture(GraphicsBitmapLoader.Instance))
                    {
                        if (firstFrame != null)
                            break;
                    }

                    await Task.Delay(retryDelay);
                }

                // First few frames are dark
                await Task.Delay(exposureDelay);

                return webcamCapture.Value?.Capture(GraphicsBitmapLoader.Instance);
            }
            finally
            {
                _webcamModel.ReleaseCapture();
            }
        }

        public bool OnSelect() => true;

        public void OnUnselect()
        {
        }

        public string Serialize() => "";

        public bool Deserialize(string Serialized) => true;

        public bool ParseCli(string Arg) => Arg == "webcam";
    }
}