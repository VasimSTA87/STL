using System.Text;

namespace STL.LIb
{
    internal class ArrayValue : Value
    {
        private readonly Value[] elements;

        public ArrayValue(Value[] elements)
        {
            this.elements = elements;
        }

        public ArrayValue(int size)
        {
            elements = new Value[size];
        }

        public ArrayValue(ArrayValue array)
        {
            elements = new Value[array.elements.Length];
            array.elements.CopyTo(elements, 0);
        }

        public ArrayValue(string text)
        {
            elements = new StringValue[text.Length];
            for(int i = 0; i < text.Length; i++)
                elements[i] = new StringValue(text[i].ToString());
        }
        public int Length()
        {
            return elements.Length;
        }
        public Value GetValue(int index)
        {
            return elements[index];
        }

        public void Set(int index, Value value)
        {
            elements[index] = value;
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (Value item in elements)
            {
                stringBuilder.Append(item.ToString());
            }
            return stringBuilder.ToString();
        }
        public bool ToBool()
        {
            throw new System.NotImplementedException();
        }

        public byte ToByte()
        {
            throw new System.NotImplementedException();
        }

        public double ToDouble()
        {
            throw new System.NotImplementedException();
        }

        public int ToInt()
        {
            throw new System.NotImplementedException();
        }

        public long ToLong()
        {
            throw new System.NotImplementedException();
        }

        public short ToShort()
        {
            throw new System.NotImplementedException();
        }

        public ArrayValue ToArray()
        {
            return this;
        }

        public StructValue ToStruct()
        {
            throw new System.NotImplementedException();
        }
    }
}
