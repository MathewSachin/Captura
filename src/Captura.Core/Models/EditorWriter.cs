using System;
using System.IO;
using System.Threading.Tasks;
using Captura.Loc;

namespace Captura.Models
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class EditorWriter : NotifyPropertyChanged, IImageWriterItem
    {
        readonly IMessageProvider _messageProvider;
        readonly ILocalizationProvider _loc;

        public EditorWriter(IMessageProvider MessageProvider, ILocalizationProvider Loc)
        {
            _messageProvider = MessageProvider;
            _loc = Loc;
        }

        public Task Save(IBitmapImage Image, ImageFormats Format, string FileName)
        {
            try
            {
                if (!File.Exists(FileName))
                {
                    Image.Save(FileName, Format);
                }

                var winserv = ServiceProvider.Get<IMainWindow>();
                winserv.EditImage(FileName);
            }
            catch (Exception e)
            {
                _messageProvider.ShowException(e, _loc.ErrorOccurred);
            }

            return Task.CompletedTask;
        }

        public string Display => "Editor";

        bool _active;

        public bool Active
        {
            get => _active;
            set => Set(ref _active, value);
        }

        public override string ToString() => Display;
    }
}