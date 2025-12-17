using ProtocolAnalyzer.Core.Enums;

namespace ProtocolAnalyzer.Wpf.ViewModels
{
    public class TriggerStateViewModel : BaseViewModel
    {
        private TriggerState _state = TriggerState.Idle;
        public TriggerState State
        {
            get => _state;
            set
            {
                _state = value;
                OnPropertyChanged();
            }
        }
    }
}
