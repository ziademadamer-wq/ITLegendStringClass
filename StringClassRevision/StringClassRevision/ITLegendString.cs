using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace StringClassRevision
{
    public class ITLegendString :IEnumerable<char>
    {
        #region Constructors
        public ITLegendString(char c, int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            _Characters = new string(c, count).ToCharArray();
        }
        public ITLegendString(IEnumerable<char> Value)
        {
            ArgumentNullException.ThrowIfNull(Value);
            
            _Characters = Value.ToArray();
        }

        //we can add more constructors
        #endregion

        #region Properties
        public int Length => _Characters.Length;   //it allow you to get it only
        private char[] _Characters;
        #endregion

        #region Indexer
        public char this[int index]
        {
            get
            {
                if (index < 0 || index >= Length)
                    throw new ArgumentOutOfRangeException();

                return _Characters[index];
            }
            //we didn't put 'set' because String class at .Net is immutable 
        } 
        #endregion

        #region Indexing
        public int IndexOf(char c)
        {
            for (int i = 0; i < Length; i++)
            {
                if (_Characters[i] == c) return i;
            }
            return -1;
        }
        public int LastIndexOf(char c)
        {
            for (int i = Length - 1; i >= 0; i--)
            {
                if (_Characters[i] == c) return i;
            }
            return -1;
        }
        #endregion

        #region Modifications
        #region SubString
        public ITLegendString SubString(int start, int length)
        {
            if (start < 0 || start >= Length || start + length > Length || length <= 0)
                throw new ArgumentOutOfRangeException();

            char[] chars = new char[length];

            for (int i = 0; i < length; i++)
                chars[i] = _Characters[i + start];

            return new ITLegendString(chars);
        }
        public ITLegendString SubStringBefore(string delimiter)
        {
            int delimiterIndex = SearchString(delimiter);

            return (delimiterIndex > -1) ? SubString(0, delimiterIndex) : new ITLegendString(_Characters);
        }
        public ITLegendString SubStringAfter(string delimiter)
        {
            int delimiterIndex = SearchString(delimiter);

            return (delimiterIndex > -1) ? SubString(delimiterIndex + delimiter.Length,
                     this.Length - (delimiterIndex + delimiter.Length))
                     : new ITLegendString(_Characters);
        } 
        #endregion
        public ITLegendString Replace (char OldChar , char NewChar)
        {   
            char[] result = new char[Length];
           
            for (int i = 0; i < Length; i++)
               result[i] = (_Characters[i] == OldChar) ? NewChar : _Characters[i];
          
            return new ITLegendString(result);
        }
        public ITLegendString ReplaceSubString(string OldWord, string NewWord)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(OldWord);
            ArgumentNullException.ThrowIfNullOrEmpty(NewWord);

            ITLegendString result = new ITLegendString(_Characters);

            int StartIndex = 0;

            int index = result.SearchString(OldWord, StartIndex);

            while (index > -1)
            {  
                StartIndex = index + NewWord.Length;

                result = result.Remove(index, OldWord.Length);

                result = result.Insert(index, NewWord);

                index = result.SearchString(OldWord, StartIndex);
            }
            return result ;
        }

        #region Split
        public ITLegendString[] Split(char delimeter)
        {
            List<ITLegendString> Parts = new List<ITLegendString>();
            int StartIndex = 0;

            for (int i = 0; i <= Length; i++)
            {
                if (i != Length && _Characters[i] != delimeter)
                    continue;

                char[] Items = new char[i - StartIndex];

                for (int j = 0; j < i - StartIndex; j++)
                    Items[j] = _Characters[j + StartIndex];

                StartIndex = i + 1;

                Parts.Add(new ITLegendString(Items));
            }
            return Parts.ToArray();
        }
        public ITLegendString[] SplitByLength(int length)
        {
            if (length <= 0)
                throw new ArgumentOutOfRangeException();

            List<ITLegendString> Parts = new List<ITLegendString>();

            for (int i = 0; i < Length; i += length)
            {
                int rest = Math.Min(Length - i, length);
                Parts.Add(this.SubString(i, length));
            }

            return Parts.ToArray();
        }
        public ITLegendString[] SplitByDelimiter(char Delimiter)
        {
            List<ITLegendString> Words = new List<ITLegendString>();

            StringBuilder word = new StringBuilder();

            for (int i = 0; i < Length; i++)
            {
                if (_Characters[i] != Delimiter)
                    word.Append(_Characters[i]);
                else if (_Characters[i] == Delimiter && word.Length != 0)
                {
                    Words.Add(word.ToString());
                    word.Clear();
                }
            }
            //If a number of words remain at the end
            Words.Add(word.ToString());

            return Words.ToArray();
        }
        public ITLegendString[] SplitByDelimiter(string Delimiter)
        {
            List<ITLegendString> Words = new List<ITLegendString>();

            ITLegendString Text = this.Trim();

            int startIndex = 0;
            int index =Text.SearchString(Delimiter, startIndex);

            while (index > -1)
            { 
                if(index!=0)    //if delimiter is existed at the start
                 Words.Add(Text.SubString(startIndex, index - startIndex));

                startIndex = index + Delimiter.Length;        //Next Start index
                index = Text.SearchString(Delimiter, startIndex);  //Next index
            }
            //If a number of words remain at the end
            if (startIndex < Text.Length)
                Words.Add(Text.SubString(startIndex, Text.Length - startIndex));

            return Words.ToArray();
        }
        public ITLegendString[] SplitLines(char Delimiter)
        {
            return SplitByDelimiter('\n');
        } 
        #endregion

        #region Trim
        public ITLegendString TrimStart()
        {
            int nStart = 0;

            for (int i = 0; i < Length; i++)
                if (_Characters[i] != ' ')
                {
                    nStart = i;
                    break;
                }
            char[] chars = new char[Length - nStart];

            for (int i = 0; i < Length - nStart; i++)
                chars[i] = _Characters[i + nStart];

            return new ITLegendString(chars);
        }
        public ITLegendString TrimEnd()
        {
            int nEnd = Length - 1;
            for (int i = Length - 1; i >= 0; i--)
                if (_Characters[i] != ' ')
                {
                    nEnd = i;
                    break;
                }

            char[] chars = new char[nEnd + 1];

            for (int i = 0; i < nEnd + 1; i++)
                chars[i] = _Characters[i];

            return new ITLegendString(chars);
        }
        public ITLegendString Trim()
        {
            int nStart = 0;
            int nEnd = Length - 1;

            for (int i = 0; i < Length; i++)
                if (_Characters[i] != ' ')
                {
                    nStart = i;
                    break;
                }
            for (int i = Length - 1; i >= 0; i--)
                if (_Characters[i] != ' ')
                {
                    nEnd = i;
                    break;
                }

            char[] chars = new char[nEnd - nStart + 1];

            for (int i = 0; i < nEnd - nStart + 1; i++)
                chars[i] = _Characters[i + nStart];

            return new ITLegendString(chars);
        }
        #endregion

        public ITLegendString Reverse()
        {
            char[] newArray = new char[Length];

            for (int i = 0; i < Length; i++)
                newArray[i] = _Characters[Length - 1 - i];

            return new ITLegendString(newArray);
        }
        public ITLegendString Truncate (int length,string ellipsis)
        {
            if (length <= 0 || string.IsNullOrEmpty(ellipsis)) return new ITLegendString(_Characters);

            int _length = length - ellipsis.Length;

            return this.SubString(0, _length).ToString() + ellipsis ;                      
        }
        public ITLegendString Normalize ()
        {
            StringBuilder builder = new StringBuilder();

            bool isSpace = false;

            for(int i =0;i<Length;i++)
            {
                if (_Characters[i] == ' ')
                {
                    if (!isSpace)
                       builder.Append(_Characters[i]);

                    isSpace = true;
                }
                else 
                {
                    builder.Append(_Characters[i]);
                    isSpace = false;
                }
            }
            return new ITLegendString(builder.ToString());
        }
        public ITLegendString ToTitleCase()
        {
            StringBuilder builder = new StringBuilder();

            bool isLetter = false;

            for(int i=0;i<Length;i++)
            {
                if (_Characters[i] == ' ')
                {
                    isLetter = false;
                    builder.Append(_Characters[i]);
                }
                else if (!isLetter)
                {
                    builder.Append(_Characters[i].ToString().ToUpper());
                    isLetter = true;
                }
                else
                    builder.Append(_Characters[i]);
            }
            return new ITLegendString(builder.ToString());
        }
      
        #endregion

        #region Operators and conversion
        public static implicit operator ITLegendString(string Text)
        {
            return new ITLegendString(Text);
        }

        #region operator +
        public static ITLegendString operator +(ITLegendString string1, ITLegendString string2)
        {
            string result = string1.ToString() + string2.ToString();

            return new ITLegendString(result);
        }
        
        #endregion

        #region operator==
        public static bool operator ==(ITLegendString string1, ITLegendString string2)
        {
            if (string1 is null || string2 is null) return false;
            if (string1.Length == 0 || string2.Length == 0) return false;

            return string1.Equals(string2);
        }
        public static bool operator !=(ITLegendString string1, ITLegendString string2)
        {
            if (string1 is null || string2 is null) return false;
            if (string1.Length == 0 || string2.Length == 0) return false;

            return !(string1.Equals(string2));
        }

        #endregion

        #endregion
        public int CompareTo(ITLegendString other)
        {
            ArgumentNullException.ThrowIfNull(other);
            ArgumentNullException.ThrowIfNullOrEmpty(other.ToString());

            int length = Math.Min(this.Length, other.Length);

            for (int i = 0; i < length; i++)
            { 
                if (this[i] < other[i]) return -1;
                else if (this[i] > other[i]) return 1;
            }

            if (this.Length > other.Length) return 1;
            else if(this.Length < other.Length) return 1;
            else return 0;
        }
        public static ITLegendString Join(string separator,IEnumerable<ITLegendString> Parts)
        {
            if (Parts == null || Parts.Count() == 0)
                return new ITLegendString("");

            List<ITLegendString> _List =  Parts.ToList();

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < Parts.Count(); i++)
            {
                ArgumentNullException.ThrowIfNull(_List[i]);
                ArgumentNullException.ThrowIfNullOrEmpty(_List[i].ToString());

                builder.Append(_List[i].ToString());

                if(i!=Parts.Count()-1)
                   builder.Append(separator);
            }
            return new ITLegendString(builder.ToString());
        }

        #region Search
        public bool StartWith(string Word)
        {
            if (string.IsNullOrEmpty(Word)) return false;

            if (this.Length < Word.Length) return false;

            for (int i = 0; i < Word.Length; i++)
            {
                if (_Characters[i] != Word[i])
                    return false;
            }
            return true;
        }
        public bool EndWith(string Word)
        {
            if (string.IsNullOrEmpty(Word)) return false;

            if (this.Length < Word.Length) return false;

            int StartIndex = this.Length - Word.Length;

            for (int i = 0; i < Word.Length; i++)
            {
                if (_Characters[i + StartIndex] != Word[i])
                    return false;
            }
            return true;
        }
        public bool Contains(string Word)
        {
          return SearchString(Word) > -1;
        }
        int SearchString(string Word,int startIndex=0)
        {
            ArgumentException.ThrowIfNullOrEmpty(Word);

            if (this.Length + startIndex < Word.Length) return -1;

            for (int i = startIndex; i <= Length - Word.Length; i++)
            {
                if (_Characters[i] == Word[0])
                {
                    bool IsEqual = true;
                    for (int j = 1; j < Word.Length; j++)
                    {
                        if (_Characters[j + i] != Word[j])
                        {
                            IsEqual = false;
                            break;
                        }
                    }
                    if (IsEqual) return i;
                }
            }
            return -1;
        }
        #endregion
        public ITLegendString [] GetWords ()
        {
            return SplitByDelimiter(' ');
        }       
        public ITLegendString Insert(int index, string value)
        {
            if (index < 0 || index > Length)
                throw new ArgumentOutOfRangeException();

            ArgumentException.ThrowIfNullOrEmpty(value);

            int _Length = Length + value.Length;

            char[] chars = new char[_Length];

            for(int i=0;i < index ;i++)
            {
               chars[i] = _Characters[i];
            }
            for (int j = 0; j < value.Length; j++)
            {
                chars[j + index] = value[j];
            }
            for (int j = index; j < Length; j++)
            {
                chars[j + value.Length] = _Characters[j];
            }
            return new ITLegendString(chars);
        }
        public ITLegendString Remove(int index, int length)
        {
            if (index < 0 || index >= Length || length < 0 || length+index > Length)
                throw new ArgumentOutOfRangeException();

            int _Length = Length - length;

            char[] chars = new char[_Length];

            for (int i = 0; i < index; i++)
            {
                chars[i] = _Characters[i];
            }
            for(int i = index ;i<_Length;i++)
            {
                chars[i] = _Characters[i+length];
            }
            return new ITLegendString(chars);
        }
        public ITLegendString PadLeft (int totalWidth , char paddingChar)
        {
            if (totalWidth < 0) throw new ArgumentOutOfRangeException();

            if (totalWidth <= Length) return new ITLegendString(_Characters);

            int paddingWidth = totalWidth - Length;

            char[] chars = new char[totalWidth];

            for(int i=0;i<paddingWidth;i++)
            {
                chars[i] = paddingChar;
            }

            for(int i=0;i<Length;i++)
            {
                chars[i + paddingWidth] = _Characters[i];
            }

            return new ITLegendString(chars);
        }
        public ITLegendString PadRight(int totalWidth, char paddingChar)
        {
            if (totalWidth < 0) throw new ArgumentOutOfRangeException();

            if (totalWidth <= Length) return new ITLegendString(_Characters); 

            char[] chars = new char[totalWidth];

            for (int i = 0; i < Length; i++)
            {
                chars[i] = _Characters[i];
            }

            for (int i = Length; i < totalWidth; i++)
            {
                chars[i] = paddingChar;
            }

            return new ITLegendString(chars);
        }
        public int CountOccurences (char c)
        {
            int Count = 0;
            foreach(char a in _Characters)
            {
                if (a == c) Count++;
            }
            return Count;
        }
        public ITLegendString Clone ()
        {
            char[] chars = new char[Length];

            for (int i = 0; i < Length; i++)
                chars[i] = _Characters[i];

            return new ITLegendString(chars);
        }
        public bool EqualsIgnoreCase(ITLegendString other)
        {
            if (other is null || other.Length == 0) return false;

            return (this.ToString().ToLower()) == (other.ToString().ToLower());
        }
        public static bool IsNullOrEmpty(ITLegendString value)
        {
            return (value is null || value.Length == 0);         
        }
        public static bool IsNullOrWhiteSpace(ITLegendString value)
        {   
           if (value is null || value.Length == 0)
                return true;

            foreach (char c in value)
                if (c != ' ') return false;

            return true;
        }


        #region Overrides
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (obj is not ITLegendString other) return false;
            if (other is null || other.Length == 0) return false;
            if (other.Length != this.Length) return false;
            for (int i = 0; i < this.Length; i++)
            {
                if (other[i] != this[i])
                    return false;
            }
            return true;
        }
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
        public override string ToString()
        {
            return new string(_Characters);
        }
        public IEnumerator<char> GetEnumerator()
        {
            foreach (char c in _Characters)
            {
                yield return c;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        } 
        #endregion
    }
}
