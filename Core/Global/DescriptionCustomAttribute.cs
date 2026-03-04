using System;
using System.Globalization;

namespace SwimGo.Core.Global
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class DescriptionCustomAttribute : Attribute
    {
        public string English { get; }
        public string Arabic { get; }

        public DescriptionCustomAttribute(string english, string arabic)
        {
            English = english;
            Arabic = arabic;
        }
    }
}
