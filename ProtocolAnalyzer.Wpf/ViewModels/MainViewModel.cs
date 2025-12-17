using System;
using System.Threading.Tasks;
using ProtocolAnalyzer.Core.Enums;
using ProtocolAnalyzer.Core.Models;
using ProtocolAnalyzer.Core.Services;
using ProtocolAnalyzer.Wpf.Commands;

namespace ProtocolAnalyzer.Wpf.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        // =========================
        // Private Fields
        // =========================
        private BaseViewModel _currentView;
        private readonly TriggerController _triggerController;

        private readonly Action<TriggerRule> _runTrigger;


        // =========================
        // Public Properties
        // =========================
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public TriggerStateViewModel TriggerStateVM { get; }

        // =========================
        // Navigation Commands
        // =========================
        public RelayCommand ShowDashboardCommand { get; }
        public RelayCommand ShowTriggerRulesCommand { get; }
        public RelayCommand ShowPacketTraceCommand { get; }
        public RelayCommand ShowTimelineCommand { get; }
        public RelayCommand ShowTriggerStateCommand { get; }

        // =========================
        // Trigger Commands
        // =========================
        public RelayCommand ArmTriggerCommand { get; }

        // =========================
        // Constructor
        // =========================
        public MainViewModel()
        {
            // Initialize trigger engine
            _triggerController = new TriggerController(preTrigger: 5, postTrigger: 5);

            // Shared Trigger State ViewModel
            TriggerStateVM = new TriggerStateViewModel();

            // -------------------------
            // Navigation
            // -------------------------
            ShowDashboardCommand = new RelayCommand(
                _ => CurrentView = new DashboardViewModel());

            ShowTriggerRulesCommand = new RelayCommand(_ =>
            {
                CurrentView = new TriggerRuleBuilderViewModel(rule =>
                {
                    // Arm trigger
                    _triggerController.Arm();
                    TriggerStateVM.State = TriggerState.Armed;

                    // Start packet simulation
                    StartPacketSimulation(rule);
                });
            });

            ShowPacketTraceCommand = new RelayCommand(
                _ => CurrentView = new PacketTraceViewModel());

            ShowTimelineCommand = new RelayCommand(
                _ => CurrentView = new TimelineViewModel());

            ShowTriggerStateCommand = new RelayCommand(
                _ => CurrentView = TriggerStateVM);

            // -------------------------
            // Trigger Control
            // -------------------------
            ArmTriggerCommand = new RelayCommand(_ =>
            {
                _triggerController.Arm();
                TriggerStateVM.State = TriggerState.Armed;
            });

            // Default view
            CurrentView = new DashboardViewModel();
        }

        // =========================
        // Packet Stream Simulation
        // =========================
        private async void StartPacketSimulation(TriggerRule rule)
        {
            for (int i = 0; i < 20; i++)
            {
                var packet = new PciePacket
                {
                    PacketCategory = i == 10 ? PacketCategory.TLP : PacketCategory.DLLP,
                    SequenceNumber = i * 10
                };

                _triggerController.ProcessPacket(rule, packet);

                // Update trigger state UI
                TriggerStateVM.State = _triggerController.State;

                if (_triggerController.State == TriggerState.Complete)
                    {
                    var packetTraceVM = new PacketTraceViewModel();

                    packetTraceVM.LoadPackets(
                        _triggerController.PreTriggerPackets,
                        _triggerController.PostTriggerPackets);

                    CurrentView = packetTraceVM;
                    break;
                }


                await Task.Delay(800);
            }
        }

    }
}
