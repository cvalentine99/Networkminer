using System.Collections.Generic;

namespace NetworkMiner {
    public interface IKeywordFilterControl<T> {
        void Add(T item);
        int AddRange(IEnumerable<T> items);
        void Clear();

    }
}