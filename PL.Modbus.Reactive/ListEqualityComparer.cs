using System.Collections.Generic;
using System.Linq;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Compares lists by their elements instead of by reference, so that Rx's DistinctUntilChanged can detect
    /// unchanged memory area contents across the separately-allocated List instances returned by each read.
    /// </summary>
    /// <typeparam name="T">The type of the list elements.</typeparam>
    internal sealed class ListEqualityComparer<T> : IEqualityComparer<List<T>>
    {
        public static readonly ListEqualityComparer<T> Instance = new ListEqualityComparer<T>();

        private ListEqualityComparer() { }

        public bool Equals(List<T> x, List<T> y) => ReferenceEquals(x, y) || (x != null && y != null && x.SequenceEqual(y));

        public int GetHashCode(List<T> obj)
        {
            unchecked
            {
                int hash = 17;
                foreach (var item in obj)
                    hash = hash * 31 + EqualityComparer<T>.Default.GetHashCode(item);
                return hash;
            }
        }
    }
}
