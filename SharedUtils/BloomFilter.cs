using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace SharedUtils {
    //http://en.wikipedia.org/wiki/Bloom_filter
    public class BloomFilter {
        private readonly BitArray bitArray;
        private readonly int nHashFunctions;
        private readonly int indexMask;

        public bool CaseSensitive { get; }
        public long WordCount { get; private set; }

        public BloomFilter(ICollection<string> wordList, bool caseSensitive = false, int bitsPerElement = 15) : this(wordList.Count, caseSensitive, bitsPerElement) {
            foreach (string s in wordList)
                this.AddWord(s);
        }

        public BloomFilter(long wordListSizeEstimate, bool caseSensitive = false, int bitsPerElement = 15) {
            this.CaseSensitive = caseSensitive;
            this.WordCount = 0;
            //to acheive 1% error we need "array size"/"#elements" = 9.6
            int indexValueBits = 0;
            //while(1<<indexValueBits < 9.6*wordList.Count)
            while (1 << indexValueBits < bitsPerElement * wordListSizeEstimate)//14*wordList.Count gives 0.1% of false positives
                indexValueBits++;
            indexValueBits++;//since we started with one bit...
            int indexSize = 1 << (indexValueBits - 1);
            this.indexMask = indexSize - 1;

            this.bitArray = new BitArray(indexSize, false);//2^24 bits = 16MByte
            if (wordListSizeEstimate == 0)
                this.nHashFunctions = 1;
            else
                this.nHashFunctions = (int)(0.7 * indexSize / wordListSizeEstimate);
        }

        public virtual bool HasWord(string word) {
            int[] indexes = this.GetIndexes(word);
            foreach (int index in indexes)
                if (!this.bitArray[index])
                    return false;
            return true;
        }

        private int[] GetIndexes(string word) {
            if (!this.CaseSensitive)
                word = word.ToLower();

            int[] indexes = new int[nHashFunctions];

            //simple hash method
            for (int i = 0; i < indexes.Length; i++) {
                int hash = (word + i.ToString()).GetHashCode();
                indexes[i] = (hash * i * 7) & this.indexMask;
            }
            return indexes;
        }

        public virtual void AddWord(string word) {
            int[] indexes= this.GetIndexes(word);
            foreach (int index in indexes)
                this.bitArray[index] = true;
            this.WordCount++;
        }

        public virtual void Clear() {
            this.bitArray.SetAll(false);
            this.WordCount = 0;
        }


    }
}
