using ProtocolAnalyzer.Core.Enums;

namespace ProtocolAnalyzer.Core.Models
{
    public class TriggerCondition
    {
        public ConditionGroupType GroupType { get; set; } = ConditionGroupType.If;

        public PacketCategory PacketCategory { get; set; }

        public LogicalOperator LogicalOperator { get; set; } = LogicalOperator.And;

        public int? SequenceGreaterThan { get; set; }
    }
}
