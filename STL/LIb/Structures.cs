using System;
using System.Collections.Generic;

namespace STL.LIb
{
    internal class Structures
    {
        private static Dictionary<string, Dictionary<string, Value>> structures = new Dictionary<string, Dictionary<string, Value>>();

        public static bool IsExistsStructure(string name)
        {
            return structures.ContainsKey(name);
        }

        public static bool IsExistsValue(string structName, string valueName)
        {
            return structures.ContainsKey(structName) && structures[structName].ContainsKey(valueName);
        }

        public static Value GetValue(string structName, string valueName)
        {
            if (!IsExistsStructure(structName)) throw new Exception("0c80000 >> variable dont exists " + valueName);
            return structures[structName][valueName];
        }

        public static Dictionary<string, Value> GetStructure(string structName)
        {
            if (!IsExistsStructure(structName)) throw new Exception("0c80000 >> variable dont exists " + structName);
            return structures[structName];
        }

        public static void SetValue(string structName, string valueName, Value value)
        {
            if (IsExistsValue(structName, valueName))
            {
                structures[structName][valueName] = value;
                return;
            }
            structures[structName].Add(valueName, value);
        }

        public static void SetStructure(string structName, Dictionary<string, Value> values)
        {
            if (IsExistsStructure(structName)) return;
            structures.Add(structName, values);
        }
    }
}
