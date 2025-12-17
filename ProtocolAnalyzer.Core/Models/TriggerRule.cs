using System.Collections.ObjectModel;

namespace ProtocolAnalyzer.Core.Models
{
    public class TriggerRule
    {
        public string Name { get; set; }

        // IF / ELSE IF conditions
        public ObservableCollection<TriggerCondition> Conditions { get; }
            = new ObservableCollection<TriggerCondition>();
    }
}
