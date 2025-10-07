//HintName: GenerateCreateMethodAttribute.cs
using System;
using Microsoft.CodeAnalysis;
namespace ACreator
{
    [AttributeUsage(AttributeTargets.Class), Embedded]
    internal sealed class GenerateCreateMethodAttribute : Attribute
    {
        public GenerateCreateMethodAttribute(string methodName = "Create")
        {
        }
    }
}