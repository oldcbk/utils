using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine.Assertions;

namespace oldcbk.Utils
{
	public static class Extensions
	{
		public static SerializedProperty GetParentSerializedProperty(this SerializedProperty property)
		{
			var path = property.propertyPath;
			if (string.IsNullOrEmpty(path) || !path.Contains('.')) return null;
			var pathParent = path[..path.LastIndexOf('.')];
			if (pathParent.Last() == ']')
			{
				pathParent = pathParent[..pathParent.LastIndexOf(".Array.data[")];
			}
			return property.serializedObject.FindProperty(pathParent);
		}
		public static object GetObject(this SerializedProperty property)
		{
			const BindingFlags bindingFlags = BindingFlags.Instance
				| BindingFlags.Public | BindingFlags.NonPublic;
			Assert.IsNotNull(property);
			object rootObj = property.serializedObject.targetObject;
			var paths = property.propertyPath.Replace(".Array.data[", "[").Split('.');
			var obj = rootObj;
			var type = obj.GetType();
			for (int i = 0; i < paths.Length; ++i)
			{
				var path = paths[i];
				if (path.Contains('['))
				{
					var fieldName = path[..path.IndexOf('[')];
					var index = Convert.ToInt32(path[path.IndexOf('[')..].Trim('[', ']'));
					var fieldInfo = type.GetField(fieldName, bindingFlags);
					Assert.IsNotNull(fieldInfo);
					if (fieldInfo.GetValue(obj) is not IList list) throw new Exception();
					obj = list[index]; // 可能越界
					type = obj?.GetType();
				}
				else
				{
					var fieldInfo = type.GetField(path, bindingFlags);
					Assert.IsNotNull(fieldInfo);
					obj = fieldInfo.GetValue(obj);
					type = fieldInfo.FieldType;
				}
			}
			return obj;
		}
	}
}
