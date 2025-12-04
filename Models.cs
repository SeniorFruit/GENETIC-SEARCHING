using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace TextProcessing
{
    public interface IToken { }

    [XmlType(TypeName = "Word")]
    public class Word : IToken
    {
        public Word() { }
        public Word(string value) => Value = value;

        [XmlAttribute]
        public string Value { get; set; } = string.Empty;

        public int Length => Value.Length;

        public override string ToString() => Value;
    }

    [XmlType(TypeName = "Punctuation")]
    public class Punctuation : IToken
    {
        public Punctuation() { }
        public Punctuation(string symbol) => Symbol = symbol;

        [XmlAttribute]
        public string Symbol { get; set; } = string.Empty;

        public int Length => Symbol.Length;

        public override string ToString() => Symbol;
    }

    [XmlType(TypeName = "Sentence")]
    public class Sentence
    {
        public Sentence() { }

        [XmlArray("Tokens")]
        [XmlArrayItem(typeof(Word))]
        [XmlArrayItem(typeof(Punctuation))]
        public List<IToken> Tokens { get; set; } = new List<IToken>();

        [XmlIgnore]
        public IEnumerable<Word> Words => Tokens.OfType<Word>();

        [XmlIgnore]
        public IEnumerable<Punctuation> Punctuations => Tokens.OfType<Punctuation>();

        [XmlIgnore]
        public bool IsQuestion =>
            Punctuations.LastOrDefault()?.Symbol.Contains("?") == true;

        [XmlIgnore]
        public int WordCount => Words.Count();

        [XmlIgnore]
        public int CharLength =>
            Tokens.Sum(t => t is Word w ? w.Length : (t as Punctuation)!.Length);

        public override string ToString()
        {
            // Восстановление строки: пробелы между словами, без пробелов перед пунктуацией
            var result = new List<string>();
            string? prev = null;
            foreach (var token in Tokens)
            {
                if (token is Word w)
                {
                    if (prev is Word || prev is null) result.Add(w.Value);
                    else result.Add(" " + w.Value);
                    prev = "Word";
                }
                else if (token is Punctuation p)
                {
                    result.Add(p.Symbol);
                    prev = "Punct";
                }
            }
            return string.Join("", result);
        }
    }

    [XmlRoot("Text")]
    public class Text
    {
        public Text() { }

        [XmlArray("Sentences")]
        [XmlArrayItem(typeof(Sentence))]
        public List<Sentence> Sentences { get; set; } = new List<Sentence>();

        public override string ToString() => string.Join(Environment.NewLine, Sentences.Select(s => s.ToString()));
    }
}
