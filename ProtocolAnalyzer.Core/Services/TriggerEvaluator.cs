using System.Linq;
using ProtocolAnalyzer.Core.Enums;
using ProtocolAnalyzer.Core.Models;

namespace ProtocolAnalyzer.Core.Services
{
    public class TriggerEvaluator
    {
        public bool Evaluate(TriggerRule rule, PciePacket packet)
        {
            // IF conditions first, then ELSE IF
            var orderedConditions = rule.Conditions
                                        .OrderBy(c => c.GroupType)
                                        .ToList();

            foreach (var condition in orderedConditions)
            {
                bool match = EvaluateCondition(condition, packet);

                if (match)
                {
                    // Trigger fires on first match
                    return true;
                }
            }

            return false;
        }

        private bool EvaluateCondition(TriggerCondition condition, PciePacket packet)
        {
            bool categoryMatch = packet.PacketCategory == condition.PacketCategory;

            bool seqMatch = true;
            if (condition.SequenceGreaterThan.HasValue)
            {
                seqMatch = packet.SequenceNumber > condition.SequenceGreaterThan.Value;
            }

            switch (condition.LogicalOperator)
            {
                case LogicalOperator.And:
                    return categoryMatch && seqMatch;

                case LogicalOperator.Or:
                    return categoryMatch || seqMatch;

                default:
                    return false;
            }
        }
    }
}
