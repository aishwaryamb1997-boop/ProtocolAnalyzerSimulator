using System;
using System.Collections.ObjectModel;
using ProtocolAnalyzer.Core.Enums;
using ProtocolAnalyzer.Core.Models;
using ProtocolAnalyzer.Core.Services;
using ProtocolAnalyzer.Wpf.Commands;

namespace ProtocolAnalyzer.Wpf.ViewModels
{
    public class TriggerRuleBuilderViewModel : BaseViewModel
    {
        // =========================
        // Private Fields
        // =========================
        private readonly Action<TriggerRule> _runTrigger;

        // =========================
        // Rule Collection
        // =========================
        public ObservableCollection<TriggerRule> Rules { get; }
            = new ObservableCollection<TriggerRule>();

        private TriggerRule _selectedRule;
        public TriggerRule SelectedRule
        {
            get => _selectedRule;
            set
            {
                _selectedRule = value;
                OnPropertyChanged();
            }
        }

        // =========================
        // Trigger Result (STEP 8)
        // =========================
        private string _triggerResult;
        public string TriggerResult
        {
            get => _triggerResult;
            set
            {
                _triggerResult = value;
                OnPropertyChanged();
            }
        }

        // =========================
        // Commands
        // =========================
        public RelayCommand AddRuleCommand { get; }
        public RelayCommand RemoveRuleCommand { get; }

        public RelayCommand AddIfConditionCommand { get; }
        public RelayCommand AddElseIfConditionCommand { get; }

        public RelayCommand SimulateTriggerCommand { get; }

        // =====================================================
        // 1️⃣ PARAMETERLESS CONSTRUCTOR (DESIGN-TIME SAFE)
        // =====================================================
        public TriggerRuleBuilderViewModel()
        {
            AddRuleCommand = new RelayCommand(_ => AddRule());
            RemoveRuleCommand = new RelayCommand(
                _ => RemoveRule(),
                _ => SelectedRule != null);

            AddIfConditionCommand = new RelayCommand(
                _ => AddCondition(ConditionGroupType.If),
                _ => SelectedRule != null);

            AddElseIfConditionCommand = new RelayCommand(
                _ => AddCondition(ConditionGroupType.ElseIf),
                _ => SelectedRule != null);

            // Fallback simulation (local only)
            SimulateTriggerCommand = new RelayCommand(
                _ => SimulateTrigger(),
                _ => SelectedRule != null);
        }

        // =====================================================
        // 2️⃣ RUNTIME CONSTRUCTOR (EXECUTION WIRED)
        // =====================================================
        public TriggerRuleBuilderViewModel(Action<TriggerRule> runTrigger)
            : this()
        {
            _runTrigger = runTrigger;

            // Override simulate command to execute real trigger flow
            SimulateTriggerCommand = new RelayCommand(
                _ => _runTrigger?.Invoke(SelectedRule),
                _ => SelectedRule != null);
        }

        // =========================
        // Rule Methods
        // =========================
        private void AddRule()
        {
            var rule = new TriggerRule
            {
                Name = $"Rule {Rules.Count + 1}"
            };

            Rules.Add(rule);
            SelectedRule = rule;
        }

        private void RemoveRule()
        {
            if (SelectedRule == null)
                return;

            Rules.Remove(SelectedRule);
            SelectedRule = null;
        }

        // =========================
        // Condition Methods
        // =========================
        private void AddCondition(ConditionGroupType type)
        {
            SelectedRule?.Conditions.Add(new TriggerCondition
            {
                GroupType = type,
                PacketCategory = PacketCategory.TLP,
                LogicalOperator = LogicalOperator.And
            });
        }

        // =========================
        // Local Trigger Simulation (STEP 8)
        // =========================
        public bool SimulateTriggerHit()
        {
            if (SelectedRule == null)
                return false;

            var evaluator = new TriggerEvaluator();

            var packet = new PciePacket
            {
                PacketCategory = PacketCategory.TLP,
                SequenceNumber = 100
            };

            return evaluator.Evaluate(SelectedRule, packet);
        }

        private void SimulateTrigger()
        {
            bool hit = SimulateTriggerHit();

            TriggerResult = hit
                ? "TRIGGER HIT"
                : "NO TRIGGER";
        }
    }
}
