using System.Collections.Generic;

namespace RoboConvoy
{
    public class AbilityTargets
    {
        private readonly Convoy _convoy;
        private readonly ConvoyMotion _motion;

        public AbilityTargets(Convoy convoy, ConvoyMotion motion)
        {
            _convoy = convoy;
            _motion = motion;
        }

        public List<int> Front(int count)
        {
            var list = new List<int>(count);
            for (var i = 0; i < _convoy.Total && list.Count < count; i++)
                if (_convoy[i].IsAlive && !_motion.IsBeforeEntry(i)) list.Add(i);
            return list;
        }
    }
}
