using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Callbacks;
using Assembly = System.Reflection.Assembly;

namespace HaiitoCorp.LittleTypeReference.Editor
{
    internal static class TypeReferenceEditorUtility
    {
        public static List<Type> ReferenceableTypes { get; private set; } = new List<Type>();
        public static string[] ReferenceableTypeNames { get; private set; } = Array.Empty<string>();
        
        [DidReloadScripts]
        private static void FindReferenceableClassTypes()
        {
            ReferenceableTypes.Clear();
            
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies().Where(a => !IsAssemblyExcluded(a.GetName().Name)).ToArray();
            
            foreach (Assembly assembly in assemblies)
            {
                foreach (Type type in assembly.GetTypes())
                {
                    if(!type.IsClass || type.IsAbstract || type.Name.StartsWith('<') || type.Name.StartsWith('_') ) continue;
                    
                    ReferenceableTypes.Add(type);
                }
            }

            List<string> referenceableTypesNamesList = ReferenceableTypes.Select(a => a.Name).ToList();
            referenceableTypesNamesList.Sort();
            
            ReferenceableTypeNames = new string[referenceableTypesNamesList.Count];

            for (int i = 0; i < referenceableTypesNamesList.Count; i++)
            {
                ReferenceableTypeNames[i] = referenceableTypesNamesList[i];
            }
            
            ReferenceableTypeNames.ToList().Sort();
        }

        private static bool IsAssemblyExcluded(string assemblyName)
        {
            return assemblyName.StartsWith("mscorlib") ||
                   assemblyName.StartsWith("JetBrains") ||
                   assemblyName.StartsWith("Mono") ||
                   assemblyName.StartsWith("I18N") ||
                   assemblyName.StartsWith("Anonymously") ||
                   assemblyName.StartsWith("log4net") ||
                   assemblyName.StartsWith("netstandard");
        }
    }
}
